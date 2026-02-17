using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections;

using PX.Common;
using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.IN;
using PX.Objects.FS;

using static PX.Data.Events;
using CAL.QuoteToServiceOrder.DAC;

namespace CAL.QuoteToServiceOrderLink
{
    public class OpportunityMaintExt : PXGraphExtension<OpportunityMaint>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>Primary view.</summary>
        public PXSelect<CROpportunity> Opportunities;

        /// <summary>Synchronizes line items between opportunity's quote and related service order.</summary>
        public PXDBAction<CROpportunity> copyToServiceOrder;

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowSelected<CROpportunity> e )
        {
            if ( e.Row == null )
                return;

            SetUIState(e.Row, e.Cache);
        }

        /*****************************************************************************************************************************************************************************************************/

        [PXUIField(DisplayName = "Run Sale", MapEnableRights = PXCacheRights.Select, MapViewRights = PXCacheRights.Select)]
        [PXButton(DisplayOnMainToolbar = true, Tooltip = "Transfer quote items to Service Order.")]
        public void CopyToServiceOrder()
        {
            PXLongOperation.StartOperation(this.Base, () =>
            {
                TransferItems(this.Opportunities.Current);
                PXProcessing.SetProcessed<CROpportunity>();
            });
        }

        /*****************************************************************************************************************************************************************************************************/

        private String GetEquipmentAction( InventoryItem item )
        {
            var model = item.GetExtension<FSxEquipmentModel>();

            switch ( model?.EquipmentItemClass ) {
                case "ME":
                    return "ST";

                case "OI":
                    return "NO";

                default:
                    return null;
            }
        }

        private String GetLineTypeFromInventoryItem( InventoryItem inventoryItemRow )
            => inventoryItemRow.StkItem == true
                ? ID.LineType_ALL.INVENTORY_ITEM
                : inventoryItemRow.ItemType == INItemTypes.ServiceItem
                    ? ID.LineType_ALL.SERVICE
                    : ID.LineType_ALL.NONSTOCKITEM
            ;

        private void SetActivationDate( OpportunityMaint graph, DateTime date )
        {
            var attribute = graph.Answers.Search<CSAnswers.attributeID>("ACTIVATION")?.TopFirst;

            if ( attribute != null ) {
                attribute.Value = date.Date.ToString("yyyy-MM-dd 00:00:00.000");
                graph.Answers.Update(attribute);
            }
        }

        private void SetLostDate( OpportunityMaint graph )
        {
            var attribute = graph.Answers.Search<CSAnswers.attributeID>("LOSTDATE")?.TopFirst;

            if ( attribute != null ) {
                attribute.Value = null;
                graph.Answers.Update(attribute);
            }
        }

        /// <summary>
        /// Sets state of UI components for specified row based on state.
        /// </summary>
        /// <param name="row">Selected row.</param>
        /// <param name="cache">Row cache reference.</param>
        private void SetUIState( CROpportunity row, PXCache cache )
        {
            var isValidStatus = row.Status.IsIn(OpportunityStatus.New, OpportunityStatus.Open);

            this.copyToServiceOrder.SetEnabled(isValidStatus);
        }

        /// <summary>
        /// Synchronizes line items between opportunity's quote and related service order.
        /// </summary>
        /// <param name="opportunity">Opportunity for which to synchronize line items.</param>
        private void TransferItems( CROpportunity opportunity )
        {
            var grfOpportunityMaint = PXGraph.CreateInstance<OpportunityMaint>();

            var quote =
                SelectFrom<CRQuote>.
                Where<
                    CRQuote.opportunityID.IsEqual<@P.AsString>.
                    And<CRQuote.quoteID.IsEqual<CRQuote.defQuoteID>>>.
                View
                .SelectSingleBound(grfOpportunityMaint, null, opportunity.OpportunityID)?.TopFirst
            ;
            if ( quote == null )
                throw new PXException(QuoteToServiceOrder.Messages.Exceptions.PrimaryQuoteNotFound);

            var extFSxCROpportunity = opportunity.GetExtension<FSxCROpportunity>();
            
            var order =
                SelectFrom<FSServiceOrder>.
                Where<
                    FSServiceOrder.refNbr.IsEqual<@P.AsString>.
                    And<FSServiceOrder.srvOrdType.IsEqual<@P.AsString>>>
                .View
                .SelectSingleBound(grfOpportunityMaint, null, extFSxCROpportunity.ServiceOrderRefNbr, extFSxCROpportunity.SrvOrdType)
                .Where(x => x.GetItem<FSServiceOrder>().SourceType == ID.SourceType_ServiceOrder.OPPORTUNITY)
                .RowCast<FSServiceOrder>()
                .FirstOrDefault()
            ;
            if ( order == null )
                throw new PXException(QuoteToServiceOrder.Messages.Exceptions.ServiceOrderNotFound);

            var lines =
                SelectFrom<FSSODet>.
                Where<FSSODet.sOID.IsEqual<@P.AsInt>>
                .View
                .Select(grfOpportunityMaint, order.SOID)
                .RowCast<FSSODet>()
                .ToArray()
            ;
            var products =
                SelectFrom<CROpportunityProducts>.
                Where<CROpportunityProducts.quoteID.IsEqual<@P.AsGuid>>
                .View
                .Select(grfOpportunityMaint, quote.QuoteID)
                .RowCast<CROpportunityProducts>()
                .Where(x => x.InventoryID != null && !lines.Any(i => i.InventoryID == x.InventoryID))
                .ToArray()
            ;
            if ( products.Length == 0 )
                throw new PXOperationCompletedWithWarningException(QuoteToServiceOrder.Messages.Exceptions.NoNewQualifiedItems, quote.QuoteNbr);

            var grfSvcOrderEntry = PXGraph.CreateInstance<ServiceOrderEntry>();
            var crSetup = this.Base.Setup.SelectSingle();

            grfSvcOrderEntry.CurrentServiceOrder.Current = order;

            foreach ( var product in products ) {
                var inventoryItem =
                    SelectFrom<InventoryItem>.
                    Where<InventoryItem.inventoryID.IsEqual<@P.AsInt>>
                    .View.ReadOnly
                    .SelectSingleBound(grfOpportunityMaint, null, product.InventoryID)?.TopFirst
                ;
                if ( inventoryItem == null )
                    throw new PXException(QuoteToServiceOrder.Messages.Exceptions.ItemNotFound, product.InventoryID);

                if ( inventoryItem.StkItem == true && grfSvcOrderEntry.ServiceOrderTypeSelected.Current.PostTo == ID.SrvOrdType_PostTo.ACCOUNTS_RECEIVABLE_MODULE )
                    throw new PXInvalidOperationException(TX.Error.STOCKITEM_NOT_HANDLED_BY_SRVORDTYPE, inventoryItem.InventoryCD);
            }
            foreach ( var product in products ) {
                UpdateServiceOrderDetail(grfSvcOrderEntry, this.Base.Products.Cache, crSetup, opportunity, product);
            }
            PXNoteAttribute.CopyNoteAndFiles(
                src_cache: grfOpportunityMaint.Opportunity.Cache,
                src_row: opportunity,
                dst_cache: grfSvcOrderEntry.CurrentServiceOrder.Cache,
                dst_row: order,
                copyNotes: false,
                copyFiles: true
            );
            grfSvcOrderEntry.Save.Press();

            opportunity.ClosingDate = Base.Accessinfo.BusinessDate;
            opportunity.Status = OpportunityStatus.Won;

            CROpportunityClass oppClass = SelectFrom<CROpportunityClass>
                            .Where<CROpportunityClass.cROpportunityClassID.IsEqual<@P.AsString>>
                            .View.Select(Base, opportunity.ClassID);
            var oppClassExt = oppClass?.GetExtension<CROpportunityClassExt>();

            if(!string.IsNullOrWhiteSpace(oppClassExt?.UsrRunSaleStageID))
                opportunity.StageID = oppClassExt.UsrRunSaleStageID;

            grfOpportunityMaint.Opportunity.Update(opportunity);
            SetActivationDate(grfOpportunityMaint, DateTime.Now);
            SetLostDate(grfOpportunityMaint);
            grfOpportunityMaint.Save.Press();
            grfSvcOrderEntry.Save.Press();
        }

        public virtual void UpdateServiceOrderDetail( ServiceOrderEntry graph, PXCache linesCache, CRSetup crSetup, CROpportunity opportunity, CROpportunityProducts product )
        {
            var line = (DBoxDetails)product;
            var inventoryItem = SharedFunctions.GetInventoryItemRow(graph, line.InventoryID);
            var inventoryItemRow = SharedFunctions.GetInventoryItemRow(this.Base, line.InventoryID);
            var extProduct = Base.Products.Cache.GetExtension<FSxCROpportunityProducts>(product);
            var extService = product.GetExtension<FSxService>();
            var srvOrdLine = new FSSODet();
            var soDetCache = graph.ServiceOrderDetails.Cache;

            line.LineType = GetLineTypeFromInventoryItem(inventoryItemRow);
            line.BillingRule = extProduct.BillingRule;
            line.EstimatedDuration = extProduct.EstimatedDuration;
            line.POVendorLocationID = extProduct.VendorLocationID;
            line.EstimatedDuration = extService?.EstimatedDuration ?? 0;

            srvOrdLine.SourceNoteID = line.SourceNoteID;
            soDetCache.Current = srvOrdLine = (FSSODet)soDetCache.Insert(srvOrdLine);
            srvOrdLine = (FSSODet)soDetCache.CreateCopy(srvOrdLine);

            srvOrdLine.LineType = line.LineType;
            srvOrdLine.InventoryID = line.InventoryID;
            srvOrdLine.IsFree = line.IsFree;

            soDetCache.Current = srvOrdLine = (FSSODet)soDetCache.Update(srvOrdLine);
            srvOrdLine = (FSSODet)soDetCache.CreateCopy(srvOrdLine);

            srvOrdLine.BillingRule = line.BillingRule;
            srvOrdLine.TranDesc = line.TranDesc;

            if ( line.SiteID != null )
                srvOrdLine.SiteID = line.SiteID;

            srvOrdLine.EquipmentAction = GetEquipmentAction(inventoryItem);
            srvOrdLine.EstimatedDuration = line.EstimatedDuration;
            srvOrdLine.EstimatedQty = line.EstimatedQty;
            srvOrdLine = (FSSODet)soDetCache.Update(srvOrdLine);
            srvOrdLine = (FSSODet)soDetCache.CreateCopy(srvOrdLine);

            srvOrdLine.CuryUnitPrice = line.CuryUnitPrice;
            srvOrdLine.ManualPrice = line.ManualPrice;

            srvOrdLine.ProjectID = line.ProjectID;
            srvOrdLine.ProjectTaskID = line.ProjectTaskID;
            srvOrdLine.CostCodeID = line.CostCodeID;

            srvOrdLine.ManualCost = line.EnablePO;

            if ( srvOrdLine.ManualCost == true )
                srvOrdLine.CuryUnitCost = line.CuryUnitCost;

            srvOrdLine.EnablePO = line.EnablePO;
            srvOrdLine.POVendorID = line.POVendorID;
            srvOrdLine.POVendorLocationID = line.POVendorLocationID;

            srvOrdLine.TaxCategoryID = line.TaxCategoryID;

            srvOrdLine.DiscPct = line.DiscPct;
            srvOrdLine.CuryDiscAmt = line.CuryDiscAmt;
            srvOrdLine.CuryBillableExtPrice = line.CuryBillableExtPrice;

            soDetCache.Current = srvOrdLine = (FSSODet)soDetCache.Update(srvOrdLine);

            SharedFunctions.CopyNotesAndFiles(
                srcCache: linesCache,
                dstCache: graph.ServiceOrderDetails.Cache,
                srcObj: line.sourceLine,
                dstObj: srvOrdLine,
                copyNotes: crSetup.CopyNotes,
                copyFiles: crSetup.CopyFiles
            );
        }
    }
}
