// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMQuoteMaintExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;

using CALTaxCategory.DAC;

using static PX.Data.Events;

namespace CALTaxCategory
{
    public class QuoteMaintExt : PXGraphExtension<QuoteMaint>
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowInserted<CRQuote> e )
        {
            if ( e.Row is null )
                return;

            var current = this.Base.CurrentOpportunity.Current ?? CROpportunity.PK.Find(this.Base, e.Row.OpportunityID);
            var opportunityExt = current.GetExtension<CALTXC_CROpportunity>();

            e.Cache.SetValue<CALTXC_CRQuote.prescriptionProvided>(e.Row, opportunityExt?.PrescriptionProvided);
        }

        protected void _( RowInserted<CROpportunityProducts> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.QuoteMaintenance);
        }

        protected void _( RowPersisted<CRQuote> e )
        {
            if ( e.Row is null )
                return;

            UpdateRelatedDocuments(e.Row, e.Cache, ScreenID.QuoteMaintenance);
        }

        protected void _( RowUpdated<CROpportunityProducts> e )
        {
            if ( e.Row is null )
                return;

            if ( e.OldRow.InventoryID != e.Row.InventoryID )
                SetTaxCategory(e.Row, e.Cache, ScreenID.QuoteMaintenance);
        }

        protected void _( FieldUpdated<CRQuote, CALTXC_CRQuote.prescriptionProvided> e )
        {
            if ( e.Row is null || !e.ExternalCall )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.QuoteMaintenance);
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

            var quoteExt = this.Base.QuoteCurrent.Current.GetExtension<CALTXC_CRQuote>();
            var taxCatID = HelperMethods.GetTaxCategoryID(this.Base, row.InventoryID);

            if ( quoteExt.PrescriptionProvided == true )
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
        private void SetTaxCategory( CRQuote row, PXCache cache, params String[] forScreenID )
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
        /// <param name="row">Target quote.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void UpdateRelatedDocuments( CRQuote row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            PX.Objects.CR.Standalone.CROpportunity opp = SelectFrom<PX.Objects.CR.Standalone.CROpportunity>.Where<PX.Objects.CR.Standalone.CROpportunity.opportunityID.IsEqual<@P.AsString>>.View.Select(Base, row.OpportunityID);

            var quoteExt = row.GetExtension<CALTXC_CRQuote>();
            var opportunityExt = opp.GetExtension<DAC.Standalone.CALTXC_CROpportunity>();

            if ( quoteExt.PrescriptionProvided != opportunityExt.PrescriptionProvided ) {
                var graph = PXGraph.CreateInstance<OpportunityMaint>();

                opportunityExt.PrescriptionProvided = quoteExt.PrescriptionProvided;

                graph.Opportunity.Update(this.Base.CurrentOpportunity.Current);
                graph.Persist();
            }
        }
    }
}
