using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CR;
using PX.Objects.FS;
using PX.Objects.GL;
using PX.Objects.SO;

using CALCustomPayer.DAC;

using static PX.Data.Events;

namespace CALCustomPayer
{
    public class SOOrderEntryExt : PXGraphExtension<SOOrderEntry>, ISupportsCustomPayer
    {
        public static Boolean IsActive()
            => CALTPP_SOSetup.IsActive();

        /*****************************************************************************************************************************************************************************************************/

        [PXViewName(Messages.Cache.ViewCustomPayer)]
        public SelectFrom<CALTPP_CustomPayerDetails>.
               Where<
                   CALTPP_CustomPayerDetails.salesOrderType.IsEqual<SOOrder.orderType.FromCurrent>
                   .And<CALTPP_CustomPayerDetails.salesOrderNbr.IsEqual<SOOrder.orderNbr.FromCurrent>>>.
               View CustomPayer;

        /*****************************************************************************************************************************************************************************************************/

        Int32? ISupportsCustomPayer.CustomerID
        { get => this.Base.CurrentDocument.Current?.CustomerID; }

        PXSelectBase<CALTPP_CustomPayerDetails> ISupportsCustomPayer.CustomPayer
        { get => this.CustomPayer; }

        PXGraph ISupportsCustomPayer.Graph
        { get => this.Base; }

        /*****************************************************************************************************************************************************************************************************/

        [PXMergeAttributes(Method = MergeMethod.Append)]
        [PXDBDefault(typeof(SOOrder.orderNbr), DefaultForUpdate = false)]
        protected void _( CacheAttached<CALTPP_CustomPayerDetails.salesOrderNbr> e )
        { }

        [PXMergeAttributes(Method = MergeMethod.Append)]
        [PXDBDefault(typeof(SOOrder.orderType), DefaultForUpdate = false)]
        protected void _( CacheAttached<CALTPP_CustomPayerDetails.salesOrderType> e )
        { }

        protected void _( RowDeleted<SOOrder> e )
        {
            if ( e.Row is null )
                return;

            this.SyncCustomPayerDetail(default(SOOrder), reset: true);
            this.SyncCustomPayerDetail(default(ARInvoice), reset: true);
        }

        protected void _( RowSelected<SOOrder> e )
        {
            if ( e.Row is null )
                return;

            SetUIState(e.Row, e.Cache);
        }

        protected void _( RowSelected<CALTPP_CustomPayerDetails> e )
        {
            if ( e.Row is null )
                return;
        }

        protected void _( RowPersisting<SOOrder> e )
        {
            if ( e.Row is null )
                return;

            var isCustom = e.Row.GetExtension<CALTPP_SOOrder>()?.ThirdPartyPayer;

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

        protected void _( FieldDefaulting<CALTPP_CustomPayerDetails, CALTPP_CustomPayerDetails.amount> e )
        {
            if ( e.Row is null || this.Base.CurrentDocument.Current is null )
                return;

            var current = this.Base.CurrentDocument.Current;
            var maxAmount = current.CuryOrderTotal.GetValueOrDefault();

            e.NewValue = this.GetAvailablePayerAmount(maxAmount);
        }

        protected void _( FieldUpdated<SOOrder, CALTPP_SOOrder.thirdPartyPayer> e )
        {
            if ( e.Row is null )
                return;
        }

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public void Persist( Action baseMethod )
        {
            var current = this.Base.Document.Current;
            if(current == null)
            {
                baseMethod();
                return;
            }

            var cache = this.Base.Document.Cache;
            var status = cache.GetStatus(current);
            var amount = current.CuryOrderTotal;
            var isChecked = current.GetExtension<CALTPP_SOOrder>().ThirdPartyPayer == true;
            var isCustom = this.HasCustomPayers();
            var isOpen = current.Status.IsIn(SOOrderStatus.Initial, SOOrderStatus.Open);
            var isNew = status == PXEntryStatus.Inserted;

            // Validations
            if ( !isCustom && isChecked ) {
                cache.SetValue<CALTPP_SOOrder.thirdPartyPayer>(current, null);
                isCustom = false;
                isChecked = false;
            }
            if ( isCustom && isOpen ) {
                if ( !this.ValidateCustomPayerSetup(out var exception) ) {
                    cache.RaiseExceptionHandling<SOOrder.orderNbr>(current, null, exception);
                    throw exception;
                }
            }
            if ( isCustom && isOpen ) {
                if ( !this.ValidateCustomPayerAmounts(amount, out var exception) ) {
                    cache.RaiseExceptionHandling<SOOrder.orderNbr>(current, null, exception);
                    throw exception;
                }
            }
            baseMethod();

            if ( isNew )
                UpdateFromServiceOrder(current, cache, PXEntryStatus.Notchanged);
        }

        /// <summary>
        /// Sets the screen UI elements for selected row.
        /// </summary>
        /// <param name="row">Selected row.</param>
        /// <param name="cache">Row's cache object reference.</param>
        /// <param name="forRowStatus">Optional row entry status limit filter. When row status does not match (any) of those specified this method has not effect.</param>
        private void SetUIState( SOOrder row, PXCache cache, params PXEntryStatus[] forRowStatus )
        {
            var rowStatus = cache.GetStatus(row);

            if ( !rowStatus.IsIn(forRowStatus) )
                return;

            var extension = row.GetExtension<CALTPP_SOOrder>();
            var isUndetermined = extension.ThirdPartyPayer is null;
            var isAllowed = isUndetermined || extension.ThirdPartyPayer.Value;
            var isOpen = row.Status.IsIn(SOOrderStatus.Initial, SOOrderStatus.Open);
            var isCustom = this.HasCustomPayers();

            if ( !rowStatus.IsIn(PXEntryStatus.Deleted) && isUndetermined ) {
                isAllowed = isCustom;
                extension.ThirdPartyPayer = isAllowed;
            }
            this.CustomPayer.Cache.AllowSelect = isAllowed;
            this.CustomPayer.Cache.AllowInsert = isAllowed && isOpen;
            this.CustomPayer.Cache.AllowUpdate = isAllowed && isOpen;
            this.CustomPayer.Cache.AllowDelete = isAllowed && isOpen;

            PXUIFieldAttribute.SetEnabled<CALTPP_SOOrder.thirdPartyPayer>(cache, row, isOpen && !isCustom);
        }

        /// <summary>
        /// For newly created SO order (from billing) updates custom payer key references.
        /// <para>This method performs direct database updates.</para>
        /// </summary>
        /// <param name="soOrder">Target SO order.</param>
        /// <param name="cache">Target cache instance.</param>
        /// <param name="status">Optional allowed SO order record state.</param>
        /// <exception cref="T:PX.Data.PXException">Database update failed.</exception>
        private Boolean UpdateFromServiceOrder( SOOrder soOrder, PXCache cache, params PXEntryStatus[] status )
        {
            var rowStatus = cache.GetStatus(soOrder);

            if ( !rowStatus.IsIn(status) )
                return false;

            if ( this.HasCustomPayers() )
                return false;

            if ( !soOrder.FindServiceOrder(this.Base, out var serviceOrder) )
                return false;

            var payers = new
                SelectFrom<CALTPP_CustomPayerDetails>.
                Where<
                    CALTPP_CustomPayerDetails.serviceOrderType.IsEqual<@P.AsString>.
                    And<CALTPP_CustomPayerDetails.serviceOrderNbr.IsEqual<@P.AsString>>.
                    And<CALTPP_CustomPayerDetails.salesOrderNbr.IsNull>>.
                View(this.Base)
                .Select(serviceOrder.SrvOrdType, serviceOrder.RefNbr)
            ;
            if ( payers.Count == 0 )
                return false;

            foreach ( var payer in payers.RowCast<CALTPP_CustomPayerDetails>() ) {
                if ( !PXDatabase.Update<CALTPP_CustomPayerDetails>(
                    new PXDataFieldAssign<CALTPP_CustomPayerDetails.salesOrderType>(soOrder.OrderType),
                    new PXDataFieldAssign<CALTPP_CustomPayerDetails.salesOrderNbr>(soOrder.OrderNbr),
                    new PXDataFieldRestrict<CALTPP_CustomPayerDetails.recordID>(payer.RecordID)
                ) )
                    throw new PXException(Messages.Exceptions.UpdatePayerCriticalFailure);
            }
            return true;
        }
    }
}
