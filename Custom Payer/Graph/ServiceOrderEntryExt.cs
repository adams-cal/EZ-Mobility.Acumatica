using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;
using PX.Objects.SO;

using CALCustomPayer.DAC;

using static PX.Data.Events;

namespace CALCustomPayer
{
    public class ServiceOrderEntryExt : PXGraphExtension<ServiceOrderEntry>, ISupportsCustomPayer
    {
        public static Boolean IsActive()
            => CALTPP_SOSetup.IsActive() && PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        [PXViewName(Messages.Cache.ViewCustomPayer)]
        public SelectFrom<CALTPP_CustomPayerDetails>.
               Where<
                   CALTPP_CustomPayerDetails.serviceOrderType.IsEqual<FSServiceOrder.srvOrdType.FromCurrent>.
                   And<CALTPP_CustomPayerDetails.serviceOrderNbr.IsEqual<FSServiceOrder.refNbr.FromCurrent>>>.
               View CustomPayer;

        /*****************************************************************************************************************************************************************************************************/

        Int32? ISupportsCustomPayer.CustomerID
        { get => this.Base.ServiceOrderRecords.Current?.CustomerID; }

        PXSelectBase<CALTPP_CustomPayerDetails> ISupportsCustomPayer.CustomPayer
        { get => this.CustomPayer; }

        PXGraph ISupportsCustomPayer.Graph
        { get => this.Base; }

        /*****************************************************************************************************************************************************************************************************/

        [PXMergeAttributes(Method = MergeMethod.Append)]
        [PXDBDefault(typeof(FSServiceOrder.refNbr), DefaultForUpdate = false)]
        protected void _( CacheAttached<CALTPP_CustomPayerDetails.serviceOrderNbr> e )
        { }

        [PXMergeAttributes(Method = MergeMethod.Append)]
        [PXDBDefault(typeof(FSServiceOrder.srvOrdType), DefaultForUpdate = false)]
        protected void _( CacheAttached<CALTPP_CustomPayerDetails.serviceOrderType> e )
        { }

        protected void _( RowDeleted<FSServiceOrder> e )
        {
            if ( e.Row is null )
                return;

            this.SyncCustomPayerDetail(default(FSServiceOrder), reset: true);
            this.SyncCustomPayerDetail(default(SOOrder), reset: true);
            this.SyncCustomPayerDetail(default(ARInvoice), reset: true);
        }

        protected void _( RowSelected<FSServiceOrder> e )
        {
            if ( e.Row is null )
                return;

            SetUIState(e.Row, e.Cache);
        }

        protected void _( RowPersisting<FSServiceOrder> e )
        {
            if ( e.Row is null )
                return;

            var isCustom = e.Row.GetExtension<CALTPP_FSServiceOrder>()?.ThirdPartyPayer;

            if ( isCustom is null ) {
                return;
            }
            else if ( isCustom == true ) {
                this.ConsolidatePayers();
                this.SyncCustomPayerDetail(e.Row);
            }
            else /*if ( isCustom == false )*/{
                this.RemoveAllPayers();
            }
        }

        protected void _( FieldUpdated<FSServiceOrder, CALTPP_FSServiceOrder.thirdPartyPayer> e )
        {
            if ( e.Row is null )
                return;
        }

        protected void _( FieldDefaulting<CALTPP_CustomPayerDetails, CALTPP_CustomPayerDetails.amount> e )
        {
            if ( e.Row is null || this.Base.ServiceOrderRecords.Current is null )
                return;

            var current = this.Base.ServiceOrderRecords.Current;
            var maxAmount = current.CuryDocTotal.GetValueOrDefault();

            e.NewValue = this.GetAvailablePayerAmount(maxAmount);
        }

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public void Persist( Action baseMethod )
        {
            var current = this.Base.ServiceOrderRecords.Current;
            if(current == null)
            {
                baseMethod();
                return;
            }
            var cache = this.Base.ServiceOrderRecords.Cache;
            var status = cache.GetStatus(current);
            var amount = current.CuryDocTotal;
            var isChecked = current.GetExtension<CALTPP_FSServiceOrder>().ThirdPartyPayer == true;
            var isCustom = this.HasCustomPayers();
            var isOpen = current.Status.IsIn(ListField.ServiceOrderStatus.Initial, ListField.ServiceOrderStatus.Open);

            // Validations
            if ( !isCustom && isChecked ) {
                cache.SetValue<CALTPP_FSServiceOrder.thirdPartyPayer>(current, null);
                isCustom = false;
                isChecked = false;
            }
            if ( isCustom && isOpen ) {
                if ( !this.ValidateCustomPayerSetup(out var exception) ) {
                    cache.RaiseExceptionHandling<FSServiceOrder.refNbr>(current, null, exception);
                    throw exception;
                }
            }
            if ( isCustom && isOpen ) {
                if ( !this.ValidateCustomPayerAmounts(amount, out var exception) ) {
                    cache.RaiseExceptionHandling<FSServiceOrder.refNbr>(current, null, exception);
                    throw exception;
                }
            }
            baseMethod();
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

            var extension = row.GetExtension<CALTPP_FSServiceOrder>();
            var isUndetermined = extension.ThirdPartyPayer is null;
            var isAllowed = isUndetermined || extension.ThirdPartyPayer.GetValueOrDefault();
            var isOpen = row.Status.IsIn(ListField.ServiceOrderStatus.Initial, ListField.ServiceOrderStatus.Open);
            var isCustom = this.HasCustomPayers();

            if ( !rowStatus.IsIn(PXEntryStatus.Deleted) && isUndetermined ) {
                isAllowed = isCustom;
                extension.ThirdPartyPayer = isAllowed;
            }
            this.CustomPayer.Cache.AllowSelect = isAllowed;
            this.CustomPayer.Cache.AllowInsert = isAllowed && isOpen;
            this.CustomPayer.Cache.AllowUpdate = isAllowed && isOpen;
            this.CustomPayer.Cache.AllowDelete = isAllowed && isOpen;

            PXUIFieldAttribute.SetEnabled<CALTPP_FSServiceOrder.thirdPartyPayer>(cache, row, isOpen && !isCustom);
        }
    }
}
