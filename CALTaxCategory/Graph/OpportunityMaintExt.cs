// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMOpportunityMaintExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.CS;

using CALTaxCategory.DAC;

using static PX.Data.Events;

namespace CALTaxCategory
{
    public class OpportunityMaintExt : PXGraphExtension<OpportunityMaint>
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowInserted<CROpportunityProducts> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.OpportunityMaintenance);
        }

        protected void _( RowPersisted<CROpportunity> e )
        {
            if ( e.Row is null )
                return;

            UpdateRelatedDocuments(e.Row, e.Cache, ScreenID.OpportunityMaintenance);
        }

        protected void _( RowUpdated<CROpportunityProducts> e )
        {
            if ( e.Row is null )
                return;

            if ( e.OldRow.InventoryID != e.Row.InventoryID )
                SetTaxCategory(e.Row, e.Cache, ScreenID.OpportunityMaintenance);
        }

        protected void _( FieldUpdated<CROpportunity, CALTXC_CROpportunity.prescriptionProvided> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.OpportunityMaintenance);
        }

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>
        /// Assigns tax category to detail item.
        /// </summary>
        /// <param name="row">Opportunity detail.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( CROpportunityProducts row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var opportunityExt = this.Base.OpportunityCurrent.Current.GetExtension<CALTXC_CROpportunity>();
            var taxCatID = HelperMethods.GetTaxCategoryID(this.Base, row.InventoryID);

            if ( opportunityExt.PrescriptionProvided == true )
                taxCatID = HelperMethods.GetAltTaxCategoryID(this.Base, row.InventoryID);

            if ( row.TaxCategoryID != taxCatID )
                cache.SetValueExt<CROpportunityProducts.taxCategoryID>(row, taxCatID);
        }

        /// <summary>
        /// Assigns tax category to all detail items.
        /// </summary>
        /// <param name="row">Target opportunity.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( CROpportunity row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var products = this.Base.Products
                .Select()
                .RowCast<CROpportunityProducts>()
            ;
            foreach ( var product in products ) {
                SetTaxCategory(product, this.Base.Products.Cache);
                this.Base.Products.Update(product);
            }
        }

        /// <summary>
        /// Updates related documents' header.
        /// </summary>
        /// <param name="row">Target quote row.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void UpdateRelatedDocuments( CROpportunity row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var quoteExt = this.Base.PrimaryQuoteQuery.Current.GetExtension<CALTXC_CRQuote>();
            var opportunityExt = this.Base.OpportunityCurrent.Current.GetExtension<CALTXC_CROpportunity>();

            if ( quoteExt is null )
                return;

            if ( quoteExt.PrescriptionProvided != opportunityExt.PrescriptionProvided ) {
                var graph = PXGraph.CreateInstance<QuoteMaint>();

                quoteExt.PrescriptionProvided = opportunityExt.PrescriptionProvided;

                graph.Quote.Update(this.Base.PrimaryQuoteQuery.Current);
                graph.Persist();
            }
        }
    }
}
