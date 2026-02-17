// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMSOOrderEntryExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Common;
using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;
using PX.Objects.SO;

using CALTaxCategory.DAC;

using static PX.Data.Events;

namespace CALTaxCategory
{
    public class SOOrderEntryExt : PXGraphExtension<SOOrderEntry>
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowInserted<SOLine> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.SalesOrderEntry);
        }

        protected void _( RowUpdated<SOLine> e )
        {
            if ( e.Row is null )
                return;

            if ( e.OldRow.InventoryID != e.Row.InventoryID )
                SetTaxCategory(e.Row, e.Cache, ScreenID.SalesOrderEntry);
        }

        protected void _( FieldUpdated<SOOrder.branchID> e )
        {
            if ( e.Row is null )
                return;

            e.Cache.SetDefaultExt<CALTXC_SOOrder.taxZoneID>(e.Row);
        }

        protected void _( FieldUpdated<SOOrder.customerLocationID> e )
        {
            if ( e.Row is null )
                return;

            e.Cache.SetDefaultExt<CALTXC_SOOrder.taxZoneID>(e.Row);
        }

        protected void _( FieldUpdated<SOOrder.customerID> e )
        {
            if ( e.Row is null )
                return;

            e.Cache.SetDefaultExt<CALTXC_SOOrder.taxZoneID>(e.Row);
        }

        protected void _( FieldUpdated<SOOrder, CALTXC_SOOrder.prescriptionProvided> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.SalesOrderEntry);
        }

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>
        /// Assigns tax category to detail item.
        /// </summary>
        /// <param name="row">Sales order detail row.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( SOLine row, PXCache cache, params String[] screenIDs )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(screenIDs) )
                return;

            var orderExt = this.Base.Document.Current.GetExtension<CALTXC_SOOrder>();
            var taxCatID = HelperMethods.GetTaxCategoryID(this.Base, row.InventoryID);

            if ( orderExt.PrescriptionProvided == true )
                taxCatID = HelperMethods.GetAltTaxCategoryID(this.Base, row.InventoryID);

            if ( row.TaxCategoryID != taxCatID )
                cache.SetValueExt<SOLine.taxCategoryID>(row, taxCatID);
        }

        /// <summary>
        /// Assigns tax category to all detail items.
        /// </summary>
        /// <param name="row">Target sales order row.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="screenIDs">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( SOOrder row, PXCache cache, params String[] screenIDs )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(screenIDs) )
                return;

            var lines = this.Base.Transactions
                .Select()
                .RowCast<SOLine>()
            ;
            foreach ( var line in lines ) {
                SetTaxCategory(line, this.Base.Transactions.Cache);
                this.Base.Transactions.Update(line);
            }
        }
    }
}
