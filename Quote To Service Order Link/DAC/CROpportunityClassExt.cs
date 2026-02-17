using PX.Data;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Standalone = PX.Objects.CR.Standalone.CROpportunity;

namespace CAL.QuoteToServiceOrder.DAC
{
    public class CROpportunityClassExt : PXCacheExtension<CROpportunityClass>
    {
        public static bool IsActive() => true;

        [PXDBLocalizableString(50, IsUnicode = true, BqlField = typeof(usrRunSaleStageID))]
        [PXUIField(DisplayName = "Run Sale Next Stage")]
        [PXSelector(typeof(Search2<CROpportunityProbability.stageCode,
                InnerJoin<CROpportunityClassProbability,
                        On<CROpportunityClassProbability.stageID.IsEqual<CROpportunityProbability.stageCode>
                            .And<CROpportunityClassProbability.classID.IsEqual<CROpportunityClass.cROpportunityClassID.FromCurrent>>>>>),
            typeof(CROpportunityProbability.stageCode),
            typeof(CROpportunityProbability.name),
            DescriptionField = typeof(CROpportunityProbability.name))]
        public virtual String UsrRunSaleStageID { get; set; }
        public abstract class usrRunSaleStageID : PX.Data.BQL.BqlString.Field<usrRunSaleStageID> { }
    }
}
