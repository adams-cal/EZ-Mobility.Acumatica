// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.DAC.IGLMBranchExt
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.GL;

namespace CALQuickProcess.DAC
{
    [PXTable(typeof(Branch.branchID), IsOptional = true)]
    [Serializable]
    public sealed class CALQPC_Branch : PXCacheExtension<Branch>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        [PXDBBool]
        [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Use MobiWork")]
        public Boolean? UseMobiWork { get; set; }
        public abstract class useMobiWork : BqlBool.Field<useMobiWork> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public Byte[] Tstamp { get; set; }
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }
        #endregion
    }

}
