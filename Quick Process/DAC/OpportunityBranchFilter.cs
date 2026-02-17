// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.DAC.IGLMCRConfirmOpportunityBranchFilter
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CR;
using PX.Objects.CR.Standalone;
using PX.Objects.CS;
using PX.Objects.GL;

namespace CALQuickProcess.DAC
{
    [PXCacheName("Confirm Branch Filter")]
    [Serializable]
    public class OpportunityBranchFilter : PXBqlTable, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        [Branch(typeof(AccessInfo.branchID), null, true, true, true, IsDetail = false, TabOrder = 0, BqlField = typeof(CROpportunityRevision.branchID))]
        public virtual Int32? BranchID { get; set; }
        public abstract class branchID : BqlInt.Field<branchID> { }
    }
}
