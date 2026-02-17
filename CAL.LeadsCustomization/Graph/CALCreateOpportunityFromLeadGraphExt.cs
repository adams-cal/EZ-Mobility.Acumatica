using CAL.LeadsCustomization.DAC;
using PX.Data;
using PX.Objects.CR;
using PX.Objects.CR.Extensions.CRCreateActions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PX.Objects.CR.LeadMaint;

namespace CAL.LeadsCustomization.Graph
{
    public class CALCreateOpportunityFromLeadGraphExt : PXGraphExtension<CreateOpportunityFromLeadGraphExt, LeadMaint>
    {
        public static bool IsActive() => true;

        public delegate CROpportunity CreateMasterDelegate(OpportunityMaint graph, OpportunityConversionOptions options);
        [PXOverride]
        public virtual CROpportunity CreateMaster(OpportunityMaint graph, OpportunityConversionOptions options, CreateMasterDelegate baseMethod)
        {
            var opportunity = baseMethod(graph, options);
            var contactExt = graph.Leads.Current.GetExtension<ContactExt>();
            var opportunityExt = opportunity.GetExtension<CROpportunityExt>();

            opportunityExt.UsrMarketArea = contactExt.UsrMarketArea;
            opportunityExt.UsrEvaluationType = contactExt.UsrEvaluationType;

            return opportunity;
        }
    }

    [PXProtectedAccess]
    public abstract class CALCreateOpportunityFromLeadGraphProtectedExt : PXGraphExtension<CALCreateOpportunityFromLeadGraphExt, LeadMaint>
    {
        [PXProtectedAccess(typeof(CreateOpportunityFromLeadGraphExt))]
        protected abstract CROpportunity CreateMaster(OpportunityMaint graph, OpportunityConversionOptions options);
    }
}
