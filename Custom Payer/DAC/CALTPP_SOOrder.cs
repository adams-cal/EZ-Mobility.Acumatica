using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.SO;

namespace CALCustomPayer.DAC
{
    [Serializable]
    public sealed class CALTPP_SOOrder : PXCacheExtension<SOOrder>, IBqlTable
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
