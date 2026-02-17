// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.DAC.IGLMFSSetupExt
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.FS;
using PX.Objects.IN;
using PX.SM;

namespace CALQuickProcess.DAC
{
    [PXTable(IsOptional = true)]
    [Serializable]
    public sealed class CALQPC_FSSetup : PXCacheExtension<FSSetup>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        [PXDBString(4, IsFixed = true, InputMask = ">AAAA")]
        [PXUIField(DisplayName = "Service Order Type", Required = true)]
        [PXDefault(PersistingCheck = PXPersistingCheck.Nothing)]
        [FSSelectorActiveSrvOrdType]
        public String SrvOrdType { get; set; }
        public abstract class srvOrdType : BqlString.Field<srvOrdType> { }

        [PXDBInt]
        [PXDefault(typeof(
            SelectFrom<UserPreferences>.
            Where<
                UserPreferences.userID.IsEqual<AccessInfo.userID.FromCurrent>.
                And<UserPreferences.defBranchID.IsEqual<FSServiceOrder.branchID.FromCurrent>>>.
            SearchFor<FSxUserPreferences.dfltBranchLocationID>
            ),
            PersistingCheck = PXPersistingCheck.Nothing
        )]
        [PXSelector(typeof(
            SelectFrom<FSBranchLocation>.
            Where<FSBranchLocation.branchID.IsEqual<AccessInfo.branchID.FromCurrent>>.
            SearchFor<FSBranchLocation.branchLocationID>
            ),
            SubstituteKey = typeof(FSBranchLocation.branchLocationCD), DescriptionField = typeof(FSBranchLocation.descr)
        )]
        [PXUIField(DisplayName = "Branch Location", Required = true)]
        public Int32? BranchLocationID { get; set; }
        public abstract class branchLocationID : BqlInt.Field<branchLocationID> { }

        [AnyInventory(typeof(
            SelectFrom<InventoryItem>.
            Where<
                InventoryItem.stkItem.IsEqual<False>.
                And<InventoryItem.itemType.IsEqual<INItemTypes.serviceItem>>.
                And<Match<AccessInfo.userName.FromCurrent>>>.
            SearchFor<InventoryItem.inventoryID>
            ),
            typeof(InventoryItem.inventoryCD), typeof(InventoryItem.descr), DisplayName = "Service Order Service Line"
        )]
        public Int32? EvaluationSrvLineID { get; set; }
        public abstract class evaluationSrvLineID : BqlInt.Field<evaluationSrvLineID> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public Byte[] Tstamp { get; set; }
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }
        #endregion
    }
}
