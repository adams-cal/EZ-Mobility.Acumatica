// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMAppointmentEntryExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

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
    public class AppointmentEntryExt : PXGraphExtension<AppointmentEntry>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowPersisting<FSServiceOrder> e, PXRowPersisting baseEvent )
        {
            baseEvent?.Invoke(e.Cache, e.Args);

            if ( ( e.Operation & PXDBOperation.Command ) != PXDBOperation.Insert )
                return;

            var orderExt = e.Row.GetExtension<CALTXC_FSServiceOrder>();
            var appointmentExt = this.Base.AppointmentRecords.Current.GetExtension<CALTXC_FSAppointment>();

            if ( orderExt.PrescriptionProvided != appointmentExt.PrescriptionProvided )
                e.Cache.SetValue<CALTXC_FSServiceOrder.prescriptionProvided>(e.Row, appointmentExt.PrescriptionProvided);
        }

        protected void _( RowUpdated<FSAppointmentDet> e )
        {
            if ( e.Row is null )
                return;

            if ( e.OldRow.InventoryID != e.Row.InventoryID )
                SetTaxCategory(e.Row, e.Cache, ScreenID.AppointmentEntry);
        }

        protected void _( FieldUpdated<FSAppointment, FSAppointment.soRefNbr> e )
        {
            if ( e.Row is null )
                return;

            var orderExt = this.Base.ServiceOrderRelated.Current.GetExtension<CALTXC_FSServiceOrder>();
            var appointmentExt = e.Row.GetExtension<CALTXC_FSAppointment>();

            if ( appointmentExt.PrescriptionProvided != orderExt.PrescriptionProvided )
                e.Cache.SetValue<CALTXC_FSAppointment.prescriptionProvided>(e.Row, orderExt.PrescriptionProvided);
        }

        protected void _( FieldUpdated<FSAppointment, CALTXC_FSAppointment.prescriptionProvided> e )
        {
            if ( e.Row is null )
                return;

            SetTaxCategory(e.Row, e.Cache, ScreenID.AppointmentEntry);
        }

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>
        /// Assigns tax category to all detail items.
        /// </summary>
        /// <param name="row">Target appointment.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        public virtual void SetTaxCategory( FSAppointmentDet row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var appointmentExt = this.Base.AppointmentRecords.Current.GetExtension<CALTXC_FSAppointment>();
            var taxCatID = HelperMethods.GetTaxCategoryID(this.Base, row.InventoryID);

            if ( appointmentExt.PrescriptionProvided == true )
                taxCatID = HelperMethods.GetAltTaxCategoryID(this.Base, row.InventoryID);

            if ( row.TaxCategoryID != taxCatID )
                cache.SetValueExt<FSAppointmentDet.taxCategoryID>(row, taxCatID);
        }

        /// <summary>
        /// Assigns tax category to all detail items.
        /// </summary>
        /// <param name="row">Target appointment order.</param>
        /// <param name="cache">Row cache object reference.</param>
        /// <param name="forScreenID">Optional identifiers of applicable site map screens.</param>
        private void SetTaxCategory( FSAppointment row, PXCache cache, params String[] forScreenID )
        {
            if ( !PXSiteMap.CurrentScreenID.IsIn(forScreenID) )
                return;

            var details = this.Base.AppointmentDetails
                .Select()
                .RowCast<FSAppointmentDet>()
            ;
            foreach ( var detail in details ) {
                SetTaxCategory(detail, this.Base.AppointmentDetails.Cache);
                this.Base.AppointmentDetails.Update(detail);
            }
        }
    }
}
