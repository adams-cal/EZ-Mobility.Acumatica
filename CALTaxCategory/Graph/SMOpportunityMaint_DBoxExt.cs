// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMSM_OpportunityMaint_DBoxExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;
using System.Collections.Generic;

using PX.Data;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;

using CALTaxCategory.DAC;

namespace CALTaxCategory
{
    public class SMOpportunityMaint_DBoxExt : PXGraphExtension<SM_OpportunityMaint, SM_OpportunityMaint_DBox, OpportunityMaint.Discount, OpportunityMaint>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>CreateDocument base method for PXOverride.</summary>
        public delegate FSServiceOrder CreateDocumentDelegate( ServiceOrderEntry srvOrdGraph, AppointmentEntry apptGraph, String sourceDocumentEntity, String sourceDocType, String sourceDocRefNbr, Int32? sourceDocID, PXCache headerCache, PXCache linesCache, DBoxHeader header, List<DBoxDetails> details, Boolean createAppointment );

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public virtual FSServiceOrder CreateDocument( ServiceOrderEntry srvOrdGraph, AppointmentEntry apptGraph, String sourceDocumentEntity, String sourceDocType, String sourceDocRefNbr, Int32? sourceDocID, PXCache headerCache, PXCache linesCache, DBoxHeader header, List<DBoxDetails> details, Boolean createAppointment, CreateDocumentDelegate baseMethod )
        {
            var svcOrder = baseMethod(srvOrdGraph, apptGraph, sourceDocumentEntity, sourceDocType, sourceDocRefNbr, sourceDocID, headerCache, linesCache, header, details, createAppointment);
            var opportunityExt = this.Base.Opportunity.Current.GetExtension<CALTXC_CROpportunity>();

            if ( svcOrder != null && opportunityExt?.PrescriptionProvided == true ) {
                srvOrdGraph.ServiceOrderRecords.Cache.SetValue<CALTXC_FSServiceOrder.prescriptionProvided>(svcOrder, opportunityExt.PrescriptionProvided);
                srvOrdGraph.ServiceOrderRecords.Update(svcOrder);
                srvOrdGraph.Persist();
            }
            return svcOrder;
        }
    }
}
