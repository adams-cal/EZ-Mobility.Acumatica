using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CS;
using PX.Objects.FS;

namespace CALCustomPayer.DAC
{
    [Serializable]
    public sealed class CALTPP_FSServiceOrder : PXCacheExtension<FSServiceOrder>, IBqlTable
    {
        public static Boolean IsActive()
            => CALTPP_CustomPayerDetails.IsActive() && PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        [PXBool]
        [PXUIField(DisplayName = Messages.Fields.CustomPayerCheckbox)]
        public Boolean? ThirdPartyPayer { get; set; }
        public abstract class thirdPartyPayer : BqlBool.Field<thirdPartyPayer> { }
    }
}
