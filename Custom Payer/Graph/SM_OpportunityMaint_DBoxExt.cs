using System;
using System.Collections.Generic;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;

using CALCustomPayer.DAC;

namespace CALCustomPayer
{
    public class SM_OpportunityMaint_DBoxExt : PXGraphExtension<SM_OpportunityMaint, SM_OpportunityMaint_DBox, OpportunityMaint.Discount, OpportunityMaint>
    {
        public static Boolean IsActive()
            => CALTPP_SOSetup.IsActive() && PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        public delegate FSServiceOrder CreateDocumentDelegate( ServiceOrderEntry srvOrdGraph, AppointmentEntry apptGraph, String sourceDocumentEntity, String sourceDocType, String sourceDocRefNbr, Int32? sourceDocID, PXCache headerCache, PXCache linesCache, DBoxHeader header, List<DBoxDetails> details, Boolean createAppointment );

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public virtual FSServiceOrder CreateDocument( ServiceOrderEntry srvOrdGraph, AppointmentEntry apptGraph, String sourceDocumentEntity, String sourceDocType, String sourceDocRefNbr, Int32? sourceDocID, PXCache headerCache, PXCache linesCache, DBoxHeader header, List<DBoxDetails> details, Boolean createAppointment, CreateDocumentDelegate baseMethod )
        {
            var serviceOrder = baseMethod(srvOrdGraph, apptGraph, sourceDocumentEntity, sourceDocType, sourceDocRefNbr, sourceDocID, headerCache, linesCache, header, details, createAppointment);

            if ( serviceOrder is null )
                return serviceOrder;

            var payers =
                SelectFrom<CALTPP_CustomPayerDetails>.
                Where<CALTPP_CustomPayerDetails.opportunityID.IsEqual<@P.AsString>>.
                View
                .Select(srvOrdGraph, this.Base.Opportunity.Current.OpportunityID)
            ;
            if ( payers.Count > 0 ) {
                var extension = (ISupportsCustomPayer)srvOrdGraph.GetExtension<ServiceOrderEntryExt>();

                foreach ( var payer in payers ) {
                    extension.SyncCustomPayerDetail(payer, serviceOrder);
                    extension.CustomPayer.Update(payer);
                }

                var tppExt = serviceOrder.GetExtension<CALTPP_FSServiceOrder>();
                tppExt.ThirdPartyPayer = true;

                srvOrdGraph.Persist();
            }
            return serviceOrder;
        }
    }
}
