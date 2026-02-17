using System;
using System.Collections.Generic;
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
    public class OpportunityMaintExt : PXGraphExtension<OpportunityMaint>, ISupportsCustomPayer
    {
        public static Boolean IsActive()
            => CALTPP_SOSetup.IsActive();

        /*****************************************************************************************************************************************************************************************************/

        [PXViewName(Messages.Cache.ViewCustomPayer)]
        public SelectFrom<CALTPP_CustomPayerDetails>.
               Where<CALTPP_CustomPayerDetails.opportunityID.IsEqual<CROpportunity.opportunityID.FromCurrent>>.
               View CustomPayer;

        /*****************************************************************************************************************************************************************************************************/

        Int32? ISupportsCustomPayer.CustomerID
        { get => this.Base.OpportunityCurrent.Current?.BAccountID; }

        PXSelectBase<CALTPP_CustomPayerDetails> ISupportsCustomPayer.CustomPayer
        { get => this.CustomPayer; }

        PXGraph ISupportsCustomPayer.Graph
        { get => this.Base; }

        /*****************************************************************************************************************************************************************************************************/

        [PXMergeAttributes(Method = MergeMethod.Append)]
        [PXDBDefault(typeof(CROpportunity.opportunityID), DefaultForUpdate = false)]
        protected void _( CacheAttached<CALTPP_CustomPayerDetails.opportunityID> e )
        { }

        protected void _( RowDeleted<CROpportunity> e )
        {
            if ( e.Row is null )
                return;

            this.SyncCustomPayerDetail(default(CROpportunity), reset: true);
            this.SyncCustomPayerDetail(default(FSServiceOrder), reset: true);
            this.SyncCustomPayerDetail(default(SOOrder), reset: true);
            this.SyncCustomPayerDetail(default(ARInvoice), reset: true);
        }

        protected void _( RowSelected<CROpportunity> e )
        {
            if ( e.Row is null )
                return;

            SetUIState(e.Row, e.Cache);
        }

        protected void _( RowPersisting<CROpportunity> e )
        {
            if ( e.Row is null )
                return;

            var isCustom = e.Row.GetExtension<CALTPP_CROpportunity>()?.ThirdPartyPayer;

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

        protected void _( RowUpdated<CROpportunity> e )
        {
            if ( e.Row is null )
                return;

            var isCustom = e.Row.GetExtension<CALTPP_FSServiceOrder>()?.ThirdPartyPayer;

            if ( isCustom is null ) {
                return;
            }
        }

        protected void _( FieldUpdated<CROpportunity, CALTPP_CROpportunity.thirdPartyPayer> e )
        {
            if ( e.Row is null )
                return;
        }

        protected void _( FieldDefaulting<CALTPP_CustomPayerDetails, CALTPP_CustomPayerDetails.amount> e )
        {
            if ( e.Row is null || this.Base.OpportunityCurrent.Current is null )
                return;

            var current = this.Base.OpportunityCurrent.Current;
            var maxAmount = current.CuryAmount.GetValueOrDefault();

            e.NewValue = this.GetAvailablePayerAmount(maxAmount);
        }

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public void Persist( Action baseMethod )
        {
            var current = this.Base.Opportunity.Current;
            if (current != null)
            {
                var cache = this.Base.Opportunity.Cache;
                var status = cache.GetStatus(current);
                var amount = current.CuryAmount;
                var isChecked = current.GetExtension<CALTPP_CROpportunity>().ThirdPartyPayer == true;
                var isCustom = this.HasCustomPayers();
                var isOpen = current.Status.IsIn(OpportunityStatus.New, OpportunityStatus.Open);

                // Validations
                if (!isCustom && isChecked)
                {
                    cache.SetValue<CALTPP_CROpportunity.thirdPartyPayer>(current, null);
                    isCustom = false;
                    isChecked = false;
                }
                if (isCustom && isOpen)
                {
                    if (!this.ValidateCustomPayerSetup(out var exception))
                    {
                        throw exception;
                    }
                }
                if (isCustom && isOpen)
                {
                    if (!this.ValidateCustomPayerAmounts(amount, out var exception))
                    {
                        cache.RaiseExceptionHandling<CROpportunity.opportunityID>(current, null, exception);
                        throw exception;
                    }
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
        private void SetUIState( CROpportunity row, PXCache cache, params PXEntryStatus[] forRowStatus )
        {
            var rowStatus = cache.GetStatus(row);

            if ( !rowStatus.IsIn(forRowStatus) )
                return;

            var extension = row.GetExtension<CALTPP_CROpportunity>();
            var isUndetermined = extension.ThirdPartyPayer is null;
            var isAllowed = isUndetermined || extension.ThirdPartyPayer.Value;
            var isOpen = row.Status.IsIn(OpportunityStatus.New, OpportunityStatus.Open);
            var isCustom = this.HasCustomPayers();

            if ( !rowStatus.IsIn(PXEntryStatus.Deleted) && isUndetermined ) {
                isAllowed = isCustom;
                extension.ThirdPartyPayer = isAllowed;
            }
            this.CustomPayer.Cache.AllowSelect = isAllowed;
            this.CustomPayer.Cache.AllowInsert = isAllowed && isOpen;
            this.CustomPayer.Cache.AllowUpdate = isAllowed && isOpen;
            this.CustomPayer.Cache.AllowDelete = isAllowed && isOpen;

            PXUIFieldAttribute.SetEnabled<CALTPP_CROpportunity.thirdPartyPayer>(cache, row, isOpen && !isCustom);
        }
    }
}
