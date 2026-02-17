// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.DAC.IGLMCROpportunityStandaloneExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;

namespace CALTaxCategory.DAC.Standalone
{
    [PXTable(typeof(PX.Objects.CR.Standalone.CROpportunity.opportunityID), IsOptional = true)]
    [Serializable]
    public class CALTXC_CROpportunity : PXCacheExtension<PX.Objects.CR.Standalone.CROpportunity>, IBqlTable
    {
        public static Boolean IsActive()
            => DAC.CALTXC_CROpportunity.IsActive();

        /*****************************************************************************************************************************************************************************************************/

        [PXDBBool]
        [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = Messages.Fields.PrescriptionProvided)]
        public Boolean? PrescriptionProvided { get; set; }
        public abstract class prescriptionProvided : BqlBool.Field<prescriptionProvided> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public virtual Byte[] Tstamp { get; set; }
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }
        #endregion
    }
}
