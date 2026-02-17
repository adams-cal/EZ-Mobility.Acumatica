// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.DAC.IGLMCROpportunityExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CR;

namespace CALTaxCategory.DAC
{
    [Serializable]
    public class CALTXC_CROpportunity : PXCacheExtension<CROpportunity>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        [PXDBBool(BqlField = typeof(Standalone.CALTXC_CROpportunity.prescriptionProvided))]
        [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = Messages.Fields.PrescriptionProvided)]
        public Boolean? PrescriptionProvided { get; set; }
        public abstract class prescriptionProvided : BqlBool.Field<prescriptionProvided> { }
    }
}
