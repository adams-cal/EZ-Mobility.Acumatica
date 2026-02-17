// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.DAC.IGLCROpportunityExt
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.AR;
using PX.Objects.CR;
using PX.Objects.CS;

namespace CALQuickProcess.DAC
{
    [Serializable]
    public sealed class CALQPC_CROpportunity : PXCacheExtension<CROpportunity>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        [PXDBString(15, BqlField = typeof(Standalone.CALQPC_CROpportunity.salesPersonCD), IsUnicode = true)]
        [PXUIField(DisplayName = "Salesperson")]
        [PXSelector(typeof(SalesPerson.salesPersonCD), new Type[] { typeof(SalesPerson.salesPersonCD), typeof(SalesPerson.descr) }, SubstituteKey = typeof(SalesPerson.descr))]
        public String SalesPersonCD { get; set; }
        public abstract class salesPersonCD : BqlString.Field<salesPersonCD> { }

        [PXBool]
        public Boolean? EnabledExtendBAccountToCustomer { get; set; }
        public abstract class enabledExtendBAccountToCustomer : BqlBool.Field<enabledExtendBAccountToCustomer> { }

        [PXBool]
        public Boolean? EnabledCreateServiceOrder { get; set; }
        public abstract class enabledCreateServiceOrder : BqlBool.Field<enabledCreateServiceOrder> { }

        [PXBool]
        public Boolean? EnabledLinkContactToAccount { get; set; }
        public abstract class enabledLinkContactToAccount : BqlBool.Field<enabledLinkContactToAccount> { }
    }
}
