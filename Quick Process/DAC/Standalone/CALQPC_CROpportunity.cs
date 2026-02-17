// Decompiled with JetBrains decompiler
// Type: PX.Objects.CR.CROpportunityStandaloneExt
// Assembly: TSLifeWayCustomization, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CS;

namespace CALQuickProcess.DAC.Standalone
{
    [PXTable(typeof(PX.Objects.CR.Standalone.CROpportunity.opportunityID), IsOptional = true)]
    [Serializable]
    public sealed class CALQPC_CROpportunity : PXCacheExtension<PX.Objects.CR.Standalone.CROpportunity>, IBqlTable
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Salesperson")]
        public String SalesPersonCD { get; set; }
        public abstract class salesPersonCD : BqlString.Field<salesPersonCD> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public Byte[] Tstamp { get; set; }
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }
        #endregion
    }
}
