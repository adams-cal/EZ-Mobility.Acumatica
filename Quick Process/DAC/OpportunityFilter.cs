// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.DAC.IGLMFSQuickProcessOpportunityFilter
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.CR.MassProcess;
using PX.Objects.FS;
using PX.Objects.IN;

namespace CALQuickProcess.DAC
{
    [PXCacheName("Opportunity Quick Process Filter")]
    [Serializable]
    public class OpportunityFilter : PXBqlTable, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        private string _eMail;

        /*****************************************************************************************************************************************************************************************************/

        [PXBool]
        [PXUIField(DisplayName = "Create Business Account")]
        public virtual Boolean? CreateBAccount { get; set; }
        public abstract class createBAccount : BqlBool.Field<createBAccount> { }

        [PXUnboundDefault]
        [PXString]
        [PXDimension("BIZACCT")]
        [PXUIField(DisplayName = "Business Account ID", Required = true)]
        [PXUIRequired(typeof(Where<createBAccount.FromCurrent.IsEqual<True>>))]
        public virtual String BAccountID { get; set; }
        public abstract class bAccountID : BqlString.Field<bAccountID> { }

        [PXUnboundDefault]
        [PXString(60, IsUnicode = true)]
        [PXUIField(DisplayName = "Business Account Name", Required = true)]
        [PXUIRequired(typeof(Where<createBAccount.FromCurrent.IsEqual<True>>))]
        [PXUIEnabled(typeof(Where<createBAccount.FromCurrent.IsEqual<True>>))]
        public virtual String AccountName { get; set; }
        public abstract class accountName : BqlString.Field<accountName> { }

        [PXUnboundDefault(typeof(CRSetup.defaultCustomerClassID))]
        [PXString(10, IsUnicode = true, InputMask = ">aaaaaaaaaa")]
        [PXUIField(DisplayName = "Business Account Class", Required = true)]
        [PXSelector(typeof(CRCustomerClass.cRCustomerClassID), DescriptionField = typeof(CRCustomerClass.description))]
        [PXUIEnabled(typeof(Where<createBAccount.FromCurrent.IsEqual<True>>))]
        public virtual String AccountClass { get; set; }
        public abstract class accountClass : BqlString.Field<accountClass> { }

        [PXBool]
        [PXUnboundDefault(true)]
        [PXUIField(DisplayName = "Link Contact to Account")]
        [PXUIVisible(typeof(Where<CROpportunity.contactID.FromCurrent.IsNotNull>))]
        public virtual Boolean? LinkContactToAccount { get; set; }
        public abstract class linkContactToAccount : BqlBool.Field<linkContactToAccount> { }

        [PXDefault]
        [PXDBString(60, IsUnicode = true)]
        [PXUIField(DisplayName = "Last Name", Required = true)]
        [PXUIRequired(typeof(Where<createBAccount.FromCurrent.IsEqual<True>>))]
        [PXUIEnabled(typeof(Where<createBAccount.FromCurrent.IsEqual<True>>))]
        public virtual String LastName { get; set; }
        public abstract class lastName : BqlString.Field<lastName> { }

        [PXBool]
        [PXUIField(DisplayName = "Extend Business Account As Customer")]
        public virtual Boolean? ExtendBAccountToCustomer { get; set; }
        public abstract class extendBAccountToCustomer : BqlBool.Field<extendBAccountToCustomer> { }

        [PXDBEmail]
        [PXUIField(DisplayName = "Email", Visibility = PXUIVisibility.SelectorVisible)]
        [PXMassMergableField]
        [PXDefault(PersistingCheck = PXPersistingCheck.Nothing)]
        [PXPersonalDataField]
        [PXUIEnabled(typeof(Where<createBAccount.FromCurrent.IsEqual<True>.Or<extendBAccountToCustomer.FromCurrent.IsEqual<True>>>))]
        public virtual String EMail { get => this._eMail; set => this._eMail = value?.Trim(); }
        public abstract class eMail : BqlString.Field<eMail> { }

        [PXBool]
        [PXUIField(DisplayName = "Create Service Order")]
        public virtual Boolean? CreateServiceOrder { get; set; }
        public abstract class createServiceOrder : BqlBool.Field<createServiceOrder> { }

        [PXString(4, IsFixed = true, InputMask = ">AAAA")]
        [PXDefault(typeof(SelectFrom<FSSetup>.SearchFor<CALQPC_FSSetup.srvOrdType>), PersistingCheck = PXPersistingCheck.Nothing)]
        [FSSelectorActiveSrvOrdType]
        [PXUIField(DisplayName = "Service Order Type", Required = true)]
        [PXUIRequired(typeof(Where<createServiceOrder.FromCurrent.IsEqual<True>>))]
        [PXUIEnabled(typeof(Where<createServiceOrder.FromCurrent.IsEqual<True>>))]
        public virtual String SrvOrdType { get; set; }
        public abstract class srvOrdType : BqlString.Field<srvOrdType> { }

        [PXInt]
        [PXDefault(typeof(SelectFrom<FSSetup>.SearchFor<CALQPC_FSSetup.branchLocationID>), PersistingCheck = PXPersistingCheck.Nothing)]
        [PXSelector(typeof(
            SelectFrom<FSBranchLocation>.
            Where<FSBranchLocation.branchID.IsEqual<CROpportunity.branchID.FromCurrent>>.
            SearchFor<FSBranchLocation.branchLocationID>
            ),
            SubstituteKey = typeof(FSBranchLocation.branchLocationCD), DescriptionField = typeof(FSBranchLocation.descr)
        )]
        [PXUIField(DisplayName = "Branch Location", Required = true)]
        [PXUIRequired(typeof(Where<createServiceOrder.FromCurrent.IsEqual<True>>))]
        [PXUIEnabled(typeof(Where<createServiceOrder.FromCurrent.IsEqual<True>>))]
        public virtual Int32? BranchLocationID { get; set; }
        public abstract class branchLocationID : BqlInt.Field<branchLocationID> { }

        [PXBool]
        [PXUIField(DisplayName = "Create EVALUATION Service Line")]
        [PXUIEnabled(typeof(Where<createServiceOrder.FromCurrent.IsEqual<True>>))]
        public virtual Boolean? CreateEvaluationServiceLine { get; set; }
        public abstract class createEvaluationServiceLine : BqlBool.Field<createEvaluationServiceLine> { }

        [PXDefault(typeof(SelectFrom<FSSetup>.SearchFor<CALQPC_FSSetup.evaluationSrvLineID>), PersistingCheck = PXPersistingCheck.NullOrBlank)]
        [AnyInventory(typeof(
            SelectFrom<InventoryItem>.
            Where<
                InventoryItem.stkItem.IsEqual<False>.
                And<InventoryItem.itemType.IsEqual<INItemTypes.serviceItem>.
                And<Match<AccessInfo.userName.FromCurrent>>>>.
            SearchFor<InventoryItem.inventoryID>
            ),
            typeof(InventoryItem.inventoryCD), typeof(InventoryItem.descr), DisplayName = "Non-Stock Service Item", Required = true
        )]
        [PXUIRequired(typeof(Where<createEvaluationServiceLine.FromCurrent.IsEqual<True>>))]
        [PXUIEnabled(typeof(Where<createEvaluationServiceLine.FromCurrent.IsEqual<True>>))]
        public virtual Int32? NonStockSrvItemID { get; set; }
        public abstract class nonStockSrvItemID : BqlInt.Field<nonStockSrvItemID> { }

        [PXDBString(10, IsUnicode = true)]
        [PXUIField(DisplayName = "Tax Zone")]
        public virtual String TaxZoneID { get; set; }
        public abstract class taxZoneID : BqlString.Field<taxZoneID> { }
    }
}
