// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMServiceOrderEntryExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;

using CALTaxCategory.DAC;

using static PX.Data.Events;

namespace CALTaxCategory
{
    public class ServiceOrderEntryExt : PXGraphExtension<ServiceOrderEntry>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowInserted<FSSODet> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.ServiceOrderEntry);
        }

        protected void _( RowSelected<FSServiceOrder> e )
        {
            if ( e.Row is null )
                return;

            SetUIState(e.Row, e.Cache);
        }

        protected void _( RowUpdated<FSSODet> e )
        {
            if ( e.Row is null )
                return;

            if ( e.OldRow.InventoryID != e.Row.InventoryID )
                SetTaxCategory(e.Row, e.Cache, ScreenID.ServiceOrderEntry);
        }

        protected void _( FieldUpdated<FSServiceOrder, CALTXC_FSServiceOrder.prescriptionProvided> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.ServiceOrderEntry);
        }

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>
        /// Assigns tax category to detail item.
        /// </summary>
        /// <param name="row">Service order detail.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( FSSODet row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var orderExt = this.Base.ServiceOrderRecords.Current.GetExtension<CALTXC_FSServiceOrder>();
            var taxCatID = HelperMethods.GetTaxCategoryID(this.Base, row.InventoryID);

            if ( orderExt.PrescriptionProvided == true )
                taxCatID = HelperMethods.GetAltTaxCategoryID(this.Base, row.InventoryID);

            if ( row.TaxCategoryID != taxCatID )
                cache.SetValueExt<FSSODet.taxCategoryID>(row, taxCatID);
        }

        /// <summary>
        /// Assigns tax category to all detail items.
        /// </summary>
        /// <param name="row">Target service order.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( FSServiceOrder row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var details = this.Base.ServiceOrderDetails
                .Select()
                .RowCast<FSSODet>()
            ;
            foreach ( var detail in details ) {
                SetTaxCategory(detail, this.Base.ServiceOrderDetails.Cache);
                this.Base.ServiceOrderDetails.Update(detail);
            }
        }

        /// <summary>
        /// Sets the screen UI elements for selected row.
        /// </summary>
        /// <param name="row">Selected row.</param>
        /// <param name="cache">Row's cache object reference.</param>
        /// <param name="forRowStatus">Optional row entry status limit filter. When row status does not match (any) of those specified this method has not effect.</param>
        private void SetUIState( FSServiceOrder row, PXCache cache, params PXEntryStatus[] forRowStatus )
        {
            var rowStatus = cache.GetStatus(row);

            if ( !rowStatus.IsIn(forRowStatus) )
                return;

            var isOpen = row.Status.IsIn(ListField.ServiceOrderStatus.Initial, ListField.ServiceOrderStatus.Open, ListField.ServiceOrderStatus.Hold);

            PXUIFieldAttribute.SetEnabled<CALTXC_FSServiceOrder.prescriptionProvided>(cache, row, isOpen);
        }
    }
}
