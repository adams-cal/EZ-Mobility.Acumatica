// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.DAC.IGLMBranchBAccountExt
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CS;

namespace CALQuickProcess.DAC
{
    //[PXTable(typeof(PX.Objects.CR.BAccount.acctCD), IsOptional = true)]
    [Serializable]
    public sealed class CALQPC_BranchBAccount : PXCacheExtension<BranchMaint.BranchBAccount>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        #region BranchID
        public abstract class branchID : PX.Data.IBqlField
        {
        }
        [PXDBInt(BqlField = typeof(PX.Objects.GL.Branch.branchID))]
        [PXUIField(DisplayName = "Branch ID", Visibility = PXUIVisibility.Invisible)]
        public int? BranchID { get; set; }

        #endregion

        /*****************************************************************************************************************************************************************************************************/

        [PXDBBool(BqlField = typeof(CALQPC_Branch.useMobiWork))]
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
