using System;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CM;
using PX.Objects.CR;
using PX.Objects.FS;
using PX.Objects.SO;

using CALCustomPayer.DAC;

using static PX.Data.Events;
using PX.Objects.CS;

namespace CALCustomPayer
{
    public class SOInvoiceEntryExt : PXGraphExtension<SOInvoiceEntry>, ISupportsCustomPayer
    {
        public static Boolean IsActive()
            => CALTPP_SOSetup.IsActive();

        /*****************************************************************************************************************************************************************************************************/

        [PXHidden]
        [PXViewName(Messages.Cache.ViewCustomPayerChild)]
        public
            SelectFrom<CALTPP_CustomPayerDetails>.
            Where<
                CALTPP_CustomPayerDetails.sourceInvoiceType.IsEqual<ARInvoice.docType.FromCurrent>.
                And<CALTPP_CustomPayerDetails.sourceInvoiceNbr.IsEqual<ARInvoice.refNbr.FromCurrent>>>.
            View.ReadOnly CustomPayerChildren;

        [PXHidden]
        [PXViewName(Messages.Cache.ViewCustomPayerMaster)]
        public
            SelectFrom<CALTPP_CustomPayerDetails>.
            Where<
                CALTPP_CustomPayerDetails.invoiceType.IsEqual<ARInvoice.docType.FromCurrent>.
                And<CALTPP_CustomPayerDetails.invoiceNbr.IsEqual<ARInvoice.refNbr.FromCurrent>>>.
            View.ReadOnly CustomPayerMaster;

        [PXViewName(Messages.Cache.ViewCustomPayerRelations)]
        public SelectFrom<CALTPP_CustomPayerDetails>.View.ReadOnly relation;

        public PXAction<ARInvoice> viewInvoice;

        /*****************************************************************************************************************************************************************************************************/

        Int32? ISupportsCustomPayer.CustomerID
        { get => this.Base.CurrentDocument.Current?.CustomerID; }

        PXSelectBase<CALTPP_CustomPayerDetails> ISupportsCustomPayer.CustomPayer
        { get => this.relation; }

        PXGraph ISupportsCustomPayer.Graph
        { get => this.Base; }

        /*****************************************************************************************************************************************************************************************************/

        protected void _(RowDeleted<ARInvoice> e)
        {
            if (e.Row is null)
                return;

            this.SyncCustomPayerDetail(default(ARInvoice), reset: true);
        }

        protected void _(RowSelected<ARInvoice> e)
        {
            if (e.Row is null)
                return;

            SetUIState(e.Row, e.Cache, PXEntryStatus.Modified);
        }

        /*****************************************************************************************************************************************************************************************************/

        protected virtual IEnumerable Relation()
        {
            var children = this.CustomPayerChildren.Select();

            if (children.Count != 0)
                return children
                    .RowCast<CALTPP_CustomPayerDetails>()
                    .Select(x =>
                    {
                        x.Description = Messages.Data.CustomPayerInvoiceDescription;
                        return x;
                    })
                    .ToArray()
                ;

            var master = this.CustomPayerMaster.Select()
                .TopFirst
            ;
            if (master != null)
            {
                var arInvoice = ARInvoice.PK.Find(this.Base, master.SourceInvoiceType, master.SourceInvoiceNbr);

                if (arInvoice != null)
                {
                    var customer = ARInvoice.FK.Customer.FindParent(this.Base, arInvoice);

                    master.SelfPay = true;
                    master.BAccountID = customer.BAccountID;
                    master.Amount = arInvoice.CuryDocBal;
                    master.InvoiceNbr = arInvoice.RefNbr;
                    master.InvoiceType = arInvoice.DocType;
                    master.Description = Messages.Data.CustomPayerSourceInvoiceDescription;

                    return new[] { master };
                }
            }
            return new CALTPP_CustomPayerDetails[0];
        }

        [PXUIField(DisplayName = "View Invoice", MapEnableRights = PXCacheRights.Select, MapViewRights = PXCacheRights.Select)]
        [PXEditDetailButton]
        protected void ViewInvoice()
        {
            var current = this.relation.Current;
            var graph = PXGraph.CreateInstance<SOInvoiceEntry>();

            graph.Document.Current = ARInvoice.PK.Find(graph, current?.InvoiceType, current?.InvoiceNbr);

            if (graph.Document.Current != null)
                throw new PXRedirectRequiredException(graph, true, String.Empty);
        }

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public virtual void InvoiceOrder(InvoiceOrderArgs args)
        {
            if (args.List.Count == 0 || this.Base.CurrentDocument.Current is null)
                return;

            var payers = new
                SelectFrom<CALTPP_CustomPayerDetails>.
                Where<
                    CALTPP_CustomPayerDetails.salesOrderType.IsEqual<@P.AsString>.
                    And<CALTPP_CustomPayerDetails.salesOrderNbr.IsEqual<@P.AsString>>>.
                View(this.Base)
                .Select(args.SOOrder.OrderType, args.SOOrder.OrderNbr)
            ;
            if (payers.Count == 0)
                return;

            var graph = PXGraph.CreateInstance<SOInvoiceEntry>();
            var arInvoice = this.Base.CurrentDocument.Current;
            var soSetup = PXCache<SOSetup>.GetExtension<CALTPP_SOSetup>(PXSetup<SOSetup>.Select(this.Base));
            var soOrder = args.SOOrder;
            var soLine = soOrder.FindServiceOrderLine(this.Base, out var fsxSOLine);
            var customer = ARInvoice.FK.Customer.FindParent(this.Base, arInvoice);

            Address billAddress = Address.PK.Find(graph, customer.DefBillAddressID);
            ARContact billContact = ARContact.PK.Find(graph, customer.DefBillContactID);
            Address shipAddress = Address.PK.Find(graph, customer.DefAddressID);
            ARContact shipContact = ARContact.PK.Find(graph, customer.DefContactID);

            foreach (var payer in payers.RowCast<CALTPP_CustomPayerDetails>())
            {
                var payerName = CALTPP_CustomPayerDetails.FK.Payer.FindParent(this.Base, payer).AcctName;

                // Custom payer invoice
                var pyInvoice = graph.Document.Insert(new ARInvoice());
                {
                    pyInvoice.CuryDiscTot = 0;
                    pyInvoice.CustomerID = payer.BAccountID;
                    pyInvoice.CustomerLocationID = customer.DefLocationID;
                    pyInvoice.DocDesc = arInvoice.DocDesc;
                    pyInvoice.DocType = arInvoice.DocType;
                    pyInvoice.InvoiceNbr = arInvoice.InvoiceNbr;
                }
                graph.Document.Cache.RaiseFieldUpdated<ARInvoice.customerID>(pyInvoice, null);
                
                pyInvoice.TermsID = arInvoice.TermsID;
                pyInvoice.DiscDate = arInvoice.DiscDate;
                pyInvoice.DueDate = arInvoice.DueDate;

                pyInvoice.TaxZoneID = soOrder.TaxZoneID;
                pyInvoice.TaxCalcMode = soOrder.TaxCalcMode;
                pyInvoice.ExternalTaxExemptionNumber = soOrder.ExternalTaxExemptionNumber;
                pyInvoice.AvalaraCustomerUsageType = soOrder.AvalaraCustomerUsageType;
                pyInvoice.SalesPersonID = soOrder.SalesPersonID;
                pyInvoice.DocDesc = soOrder.OrderDesc;
                pyInvoice.InvoiceNbr = soOrder.CustomerOrderNbr;
                pyInvoice.CuryID = soOrder.CuryID;
                pyInvoice.ProjectID = soOrder.ProjectID ?? PX.Objects.PM.ProjectDefaultAttribute.NonProject();
                pyInvoice.DisableAutomaticTaxCalculation = soOrder.DisableAutomaticTaxCalculation;

                var pyTran = graph.Transactions.Insert(new ARTran());
                {
                    pyTran.AccountID = soSetup.ClearAcctID;
                    pyTran.CuryUnitPrice = payer.Amount;
                    pyTran.Qty = 1;
                    pyTran.TaxCategoryID = soSetup.TaxCategoryID;
                    pyTran.TranDesc = soOrder.OrderDesc ?? String.Format(Messages.Data.CustomPayerOwnTransactionDescriptionWithValue, customer.AcctName, soOrder.OrderNbr);
                    pyTran.SalesPersonID = soLine?.SalesPersonID;
                    pyTran.SubID = soSetup.ClearSubID;
                };
                //if (fsxSOLine != null)
                //{
                //    var fsTran = FSARTran.PK.Find(graph, pyTran.TranType, pyTran.RefNbr, pyTran.LineNbr);

                //    if (fsTran != null)
                //    {
                //        fsTran.SrvOrdType = fsxSOLine.SrvOrdType;
                //        fsTran.ServiceOrderRefNbr = fsxSOLine.ServiceOrderRefNbr;
                //        fsTran.ServiceOrderLineNbr = fsxSOLine.ServiceOrderLineNbr;
                //    }
                //}
                graph.Document.Update(pyInvoice);
                graph.Transactions.Update(pyTran);

                AddressAttribute.CopyRecord<ARInvoice.billAddressID>(graph.Document.Cache, pyInvoice, billAddress, true);
                if (billAddress?.IsValidated == true && Base.Billing_Address.Current != null)
                    Base.Billing_Address.Current.IsValidated = true;
                ContactAttribute.CopyRecord<ARInvoice.billContactID>(graph.Document.Cache, pyInvoice, billContact, true);

                AddressAttribute.CopyRecord<SOOrder.shipAddressID>(graph.Document.Cache, pyInvoice, shipAddress, true);
                if (shipAddress != null && shipAddress.IsValidated == true && graph.Shipping_Address.Current != null)
                    graph.Shipping_Address.Current.IsValidated = shipAddress.IsValidated;
                ARShippingContactAttribute.CopyRecord<ARInvoice.shipContactID>(graph.Document.Cache, pyInvoice, shipContact, true);

                graph.Persist();

                // Master invoice offset transaction
                var arTran = this.Base.Transactions.Insert(new ARTran());
                {
                    arTran.AccountID = soSetup.ClearAcctID;
                    arTran.CuryUnitPrice = -payer.Amount;
                    arTran.Qty = 1;
                    arTran.TaxCategoryID = soSetup.TaxCategoryID;
                    arTran.TranDesc = String.Format(Messages.Data.CustomPayerAuthTransactionDescriptionWithName, payerName);
                    arTran.SalesPersonID = soLine?.SalesPersonID;
                    arTran.SubID = soSetup.ClearSubID;
                }
                this.Base.Transactions.Update(arTran);
                this.SyncCustomPayerDetail(payer, pyTran);
                this.SyncCustomPayerDetail(payer, arInvoice);
                this.Base.Persist();
            }
        }

        /// <summary>
        /// Sets the screen UI elements for selected row.
        /// </summary>
        /// <param name="row">Selected row.</param>
        /// <param name="cache">Row's cache object reference.</param>
        /// <param name="forRowStatus">Optional row entry status limit filter. When row status does not match (any) of those specified this method has not effect.</param>
        private void SetUIState(ARInvoice row, PXCache cache, params PXEntryStatus[] forRowStatus)
        {
            var rowStatus = cache.GetStatus(row);

            if (!rowStatus.IsIn(forRowStatus))
                return;

            var isCustom = this.CustomPayerMaster.Select().Count > 0 || this.CustomPayerChildren.Select().Count > 0;

            this.relation.Cache.AllowSelect = isCustom;
        }
    }
}
