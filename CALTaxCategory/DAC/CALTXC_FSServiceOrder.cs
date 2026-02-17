// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.DAC.IGLMFSServiceOrderExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CS;
using PX.Objects.FS;

namespace CALTaxCategory.DAC
{
    [PXTable(typeof(FSServiceOrder.srvOrdType), typeof(FSServiceOrder.refNbr), IsOptional = true)]
    [Serializable]
    public class CALTXC_FSServiceOrder : PXCacheExtension<FSServiceOrder>, IBqlTable
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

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
