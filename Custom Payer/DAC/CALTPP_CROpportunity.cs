using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CR;

namespace CALCustomPayer.DAC
{
    [Serializable]
    public sealed class CALTPP_CROpportunity : PXCacheExtension<CROpportunity>, IBqlTable
    {
        public static Boolean IsActive()
            => CALTPP_CustomPayerDetails.IsActive();

        /*****************************************************************************************************************************************************************************************************/

        [PXBool]
        [PXUIField(DisplayName = Messages.Fields.CustomPayerCheckbox)]
        public Boolean? ThirdPartyPayer { get; set; }
        public abstract class thirdPartyPayer : BqlBool.Field<thirdPartyPayer> { }
    }
}
