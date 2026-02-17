// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.IGLMOpportunityMaintExt
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using PX.Common;
using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CS;
using PX.Objects.CR;
using PX.Objects.CR.Extensions.CRCreateActions;
using PX.Objects.CR.OpportunityMaint_Extensions;
using PX.Objects.FS;

using static PX.Data.Events;

namespace CALQuickProcess
{
    public class OpportunityMaintExt : PXGraphExtension<OpportunityMaint>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        [PXViewName("Opportunity Quick Process")]
        [PXCopyPasteHiddenView]
        public PXFilter<DAC.OpportunityFilter> QuickProcessOpportunityFilter;
        [PXCopyPasteHiddenView]
        public PXFilter<DAC.OpportunityBranchFilter> ConfirmOpportunityBranchFilter;
        [PXCopyPasteHiddenView]
        public PXFilter<AccountsFilter> CreateAccountsFilter;
        [PXCopyPasteHiddenView]
        public PXFilter<ContactFilter> CreateContactFilter;
        [PXCopyPasteHiddenView]
        public PXFilter<FSCreateServiceOrderFilter> CreateServiceOrderFilter;

        [PXHidden]
        public SelectFrom<FSSetup>.View FSSetupRecord;
        [PXHidden]
        public SelectFrom<CRSetup>.View CRSetupRecord;

        public PXAction<CROpportunity> quickProcess;

        /*****************************************************************************************************************************************************************************************************/

        private ServiceOrderEntry _serviceOrderEntry;

        /*****************************************************************************************************************************************************************************************************/

        protected void _( RowSelected<CROpportunity> e )
        {
            if ( e.Row is null )
                return;

            var extCROpportunity = e.Row.GetExtension<DAC.CALQPC_CROpportunity>();
            var enabled1 = extCROpportunity?.EnabledExtendBAccountToCustomer == true;
            var enabled2 = extCROpportunity?.EnabledCreateServiceOrder == true;
            var enabled3 = e.Row.BAccountID is null;

            this.quickProcess.SetEnabled(enabled1 | enabled2 | enabled3);

            var cache = this.QuickProcessOpportunityFilter.Cache;

            PXUIFieldAttribute.SetEnabled<DAC.OpportunityFilter.createBAccount>(cache, null, enabled3);
            PXUIFieldAttribute.SetEnabled<DAC.OpportunityFilter.createServiceOrder>(cache, null, enabled2);
            PXUIFieldAttribute.SetEnabled<DAC.OpportunityFilter.extendBAccountToCustomer>(cache, null, !enabled3 && enabled1);
            PXUIFieldAttribute.SetEnabled<DAC.OpportunityFilter.bAccountID>(cache, null, !IsDimensionAutonumbered(this.Base, BAccountRawAttribute.DimensionName) && enabled3);
            PXUIFieldAttribute.SetEnabled<DAC.OpportunityFilter.linkContactToAccount>(cache, null, extCROpportunity.EnabledLinkContactToAccount == true);
        }

        protected void _(RowSelecting<CROpportunity> e)
        {
            if (e.Row is null)
                return;

            EnableDisableQuickProcessFields(e.Cache, e.Row);
        }

        protected void _(FieldSelecting<CROpportunity, CROpportunity.opportunityID> e)
        {
            if (e.Row is null)
                return;

            EnableDisableQuickProcessFields(e.Cache, e.Row);
        }

        //protected void _(Events.FieldUpdated<CROpportunity.opportunityID> e)
        //{
        //    var row = e.Row as CROpportunity;
        //    if (row is null)
        //        return;

        //    EnableDisableQuickProcessFields(e.Cache, row);
        //}

        protected void _( FieldSelecting<DAC.OpportunityFilter, DAC.OpportunityFilter.extendBAccountToCustomer> e )
        {
            if ( e.Row?.CreateBAccount != true )
                return;

            e.ReturnState = true;
        }

        protected void _( FieldSelecting<DAC.OpportunityFilter, DAC.OpportunityFilter.linkContactToAccount> e )
        {
            if ( e.Row is null || this.Base.Opportunity.Current?.ContactID is null )
                return;

            var contact = this.Base.Contacts.Current ?? this.Base.Contacts.SelectSingle();

            if ( contact is null ) {
                e.ReturnState = false;
            }
            else if ( contact.BAccountID != null ) {
                PXUIFieldAttribute.SetWarning<DAC.OpportunityFilter.linkContactToAccount>(e.Cache, e.Row, Messages.Exceptions.ContactIsLinkedToAnotherBussinessAccount);

                e.ReturnState = false;
            }
            else
                e.ReturnState = true;
        }

        protected void _( FieldUpdated<DAC.OpportunityFilter, DAC.OpportunityFilter.createServiceOrder> e )
        {
            if ( e.Row is null )
                return;

            e.Cache.SetValue<DAC.OpportunityFilter.createEvaluationServiceLine>(e.Row, e.Row.CreateServiceOrder.GetValueOrDefault());
        }

        /*****************************************************************************************************************************************************************************************************/

        [PXButton(Category = "Processing", DisplayOnMainToolbar = true, Tooltip = "Opportunity Quick Process", CommitChanges = true)]
        [PXUIField(DisplayName = Messages.Fields.QuickProcess)]
        public virtual IEnumerable QuickProcess( PXAdapter adapter )
        {
            var crOpportunityList = adapter.Get<CROpportunity>().ToList();
            var opportunity = this.Base.Opportunity.Current;

            if ( opportunity != null ) {

                if ( PXAccess.FeatureInstalled<FeaturesSet.branch>() && this.QuickProcessOpportunityFilter.View.Answer != WebDialogResult.OK ) {
                    if ( this.ConfirmOpportunityBranchFilter.AskExt(( graphBranch, view ) => SetDefaultValuesConfirmBranchFields(opportunity, this.ConfirmOpportunityBranchFilter.Current), true) != WebDialogResult.OK || ValidateBranchField(opportunity, this.ConfirmOpportunityBranchFilter.Current) )
                        return crOpportunityList;

                    UpdateOpportunityBranch(opportunity, this.ConfirmOpportunityBranchFilter.Current);
                }
                if ( this.QuickProcessOpportunityFilter.View.Answer == WebDialogResult.Cancel ) {
                    this.QuickProcessOpportunityFilter.Cache.Clear();
                    ( this.QuickProcessOpportunityFilter.Cache.Insert() as DAC.OpportunityFilter ).LinkContactToAccount = true;

                    this.CreateAccountsFilter.Cache.Clear();
                    this.CreateContactFilter.Cache.Clear();

                    var accountsFilter = (AccountsFilter)this.CreateAccountsFilter.Cache.Insert();
                    var contactFilter = (ContactFilter)this.CreateContactFilter.Cache.Insert();

                    this.CreateServiceOrderFilter.Cache.Clear();

                    var serviceOrderFilter = (FSCreateServiceOrderFilter)this.CreateServiceOrderFilter.Cache.Insert();
                }
                if ( this.QuickProcessOpportunityFilter.AskExt(( graph, view ) =>
                    {
                        ClearFiltersQuickProcess(graph, view, this.CreateAccountsFilter, this.CreateContactFilter, this.CreateServiceOrderFilter, this.ConfirmOpportunityBranchFilter);
                        SetDefaultValuesQuickProcessFields(opportunity, this.QuickProcessOpportunityFilter.Current);
                    }, true) != WebDialogResult.OK || ValidateQuickProcessFields(opportunity, this.QuickProcessOpportunityFilter.Current) )
                    return crOpportunityList;
            }
            this.Base.Save.Press();
            PXLongOperation.WaitCompletion(this.Base.UID);
            PXLongOperation.StartOperation(this.Base.UID, _QuickProcess);

            return crOpportunityList;

            /*- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -*/

            void _QuickProcess()
            {
                var grfOpportunityMaint = PXGraph.CreateInstance<OpportunityMaint>();
                var extOpportunityMaint = grfOpportunityMaint.GetExtension<OpportunityMaintExt>();

                foreach ( var crOpportunity in crOpportunityList ) {
                    var extFSxCROpportunity = PXCache<CROpportunity>.GetExtension<FSxCROpportunity>(crOpportunity);

                    grfOpportunityMaint.Opportunity.Current = crOpportunity;

                    if ( this.QuickProcessOpportunityFilter.Current.CreateBAccount == true ) {
                        this.CreateAccountsFilter.Current.BAccountID = this.QuickProcessOpportunityFilter.Current.BAccountID;
                        this.CreateAccountsFilter.Current.AccountName = this.QuickProcessOpportunityFilter.Current.AccountName;
                        this.CreateAccountsFilter.Current.AccountClass = this.QuickProcessOpportunityFilter.Current.AccountClass;
                        this.CreateAccountsFilter.Current.LinkContactToAccount = this.QuickProcessOpportunityFilter.Current.LinkContactToAccount;
                        this.CreateContactFilter.Current.LastName = this.QuickProcessOpportunityFilter.Current.LastName;
                        this.CreateContactFilter.Current.Email = this.QuickProcessOpportunityFilter.Current.EMail;
                        this.CreateContactFilter.Current.ContactClass = null;
                    }
                    if ( this.QuickProcessOpportunityFilter.Current.CreateServiceOrder == true ) {
                        extFSxCROpportunity.SDEnabled = true;
                        extFSxCROpportunity.BranchLocationID = this.QuickProcessOpportunityFilter.Current.BranchLocationID;
                        extFSxCROpportunity.SrvOrdType = this.QuickProcessOpportunityFilter.Current.SrvOrdType;
                        this.CreateServiceOrderFilter.Current.BranchLocationID = this.QuickProcessOpportunityFilter.Current.BranchLocationID;
                        this.CreateServiceOrderFilter.Current.SrvOrdType = this.QuickProcessOpportunityFilter.Current.SrvOrdType;
                    }
                    extOpportunityMaint.QuickProcessOpportunityFilter.Current = this.QuickProcessOpportunityFilter.Current;
                    extOpportunityMaint.CreateAccountsFilter.Current = this.CreateAccountsFilter.Current;
                    extOpportunityMaint.CreateContactFilter.Current = this.CreateContactFilter.Current;
                    extOpportunityMaint.CreateServiceOrderFilter.Current = this.CreateServiceOrderFilter.Current;

                    using ( var trxScope = new PXTransactionScope() ) {
                        if ( this.QuickProcessOpportunityFilter.Current.CreateBAccount == true ) {
                            extOpportunityMaint.ConvertToAccount(grfOpportunityMaint, this.CreateAccountsFilter.Current, this.CreateContactFilter.Current);
                            extOpportunityMaint.ExtendToCustomer(crOpportunity, this.QuickProcessOpportunityFilter.Current);
                        }
                        if ( this.QuickProcessOpportunityFilter.Current.ExtendBAccountToCustomer == true ) {
                            extOpportunityMaint.ExtendToCustomer(crOpportunity, this.QuickProcessOpportunityFilter.Current);
                        }
                        if ( this.QuickProcessOpportunityFilter.Current.CreateServiceOrder == true ) {
                            extOpportunityMaint.CreateServiceOrder(grfOpportunityMaint, crOpportunity, this.QuickProcessOpportunityFilter.Current, this.CreateServiceOrderFilter.Current);
                        }
                        trxScope.Complete();

                        if ( IsUseMobiWork(grfOpportunityMaint, crOpportunity.BranchID) ) {
                            extOpportunityMaint.LaunchMobiWork(extOpportunityMaint._serviceOrderEntry);
                        }
                        else
                            extOpportunityMaint.LaunchCalendarBoard(extOpportunityMaint._serviceOrderEntry);
                    }
                }
            }
        }

        public void ClearFiltersQuickProcess( PXGraph graph, String view, PXFilter<AccountsFilter> createAccountsFilter, PXFilter<ContactFilter> createContactFilter, PXFilter<FSCreateServiceOrderFilter> createServiceOrderFilter, PXFilter<DAC.OpportunityBranchFilter> confirmOpportunityBranchFilter )
        {
            graph.Views[view].Cache.Clear();

            createAccountsFilter.Cache.ClearQueryCacheObsolete();
            createAccountsFilter.View.Clear();
            createAccountsFilter.Cache.Clear();

            createContactFilter.Cache.ClearQueryCacheObsolete();
            createContactFilter.View.Clear();
            createContactFilter.Cache.Clear();

            createServiceOrderFilter.Cache.ClearQueryCacheObsolete();
            createServiceOrderFilter.View.Clear();
            createServiceOrderFilter.Cache.Clear();

            confirmOpportunityBranchFilter.Cache.ClearQueryCacheObsolete();
            confirmOpportunityBranchFilter.View.Clear();
            confirmOpportunityBranchFilter.Cache.Clear();
            confirmOpportunityBranchFilter.View.ClearDialog();
        }

        public virtual void ConvertToAccount( OpportunityMaint graph, AccountsFilter accountsFilter, ContactFilter contactFilter )
        {
            var extnsion = graph.GetExtension<OpportunityMaint.CreateBothAccountAndContactFromOpportunityGraphExt>();

            extnsion.AccountExt.AccountInfo.Current = accountsFilter;
            extnsion.ContactExt.ContactInfo.Current = contactFilter;

            extnsion.DoConvert(false);
        }

        public void CreateServiceOrder( OpportunityMaint graphOpportunityMaint, CROpportunity opportunity, DAC.OpportunityFilter filter, FSCreateServiceOrderFilter fsCreateServiceOrderFilter )
        {
            if ( graphOpportunityMaint is null || opportunity is null || fsCreateServiceOrderFilter is null || String.IsNullOrEmpty(filter.SrvOrdType) || !filter.BranchLocationID.HasValue )
                return;

            var grfServiceOrderEntry = PXGraph.CreateInstance<ServiceOrderEntry>();
            var grfAppointmentEntry = PXGraph.CreateInstance<AppointmentEntry>();
            var extSM_OpportunityMaint_DBox = graphOpportunityMaint.GetExtension<SM_OpportunityMaint_DBox>();
            var extCROpportunity = opportunity.GetExtension<DAC.CALQPC_CROpportunity>();
            var header = (DBoxHeader)PrepareDBoxDefaults(graphOpportunityMaint, opportunity, filter);
            var details = new List<DBoxDetails>();

            extSM_OpportunityMaint_DBox.PrepareHeaderAndDetails(header, details);

            var opportunityId = graphOpportunityMaint.Opportunity.Current?.OpportunityID;
            var fsServiceOrder = extSM_OpportunityMaint_DBox.CreateDocument(grfServiceOrderEntry, grfAppointmentEntry, DocumentTypeField.Opportunities, null, opportunityId, null, graphOpportunityMaint.Opportunity.Cache, graphOpportunityMaint.Products.Cache, header, details, header.CreateAppointment == true);

            grfServiceOrderEntry.ServiceOrderRecords.Current = fsServiceOrder;

            if ( !String.IsNullOrEmpty(extCROpportunity?.SalesPersonCD) ) {
                var salesPerson = SalesPerson.UK.Find(grfServiceOrderEntry, extCROpportunity.SalesPersonCD);

                if ( salesPerson != null ) {
                    fsServiceOrder.SalesPersonID = salesPerson.SalesPersonID;
                    grfServiceOrderEntry.ServiceOrderRecords.Update(fsServiceOrder);
                }
            }
            if ( filter.CreateEvaluationServiceLine == true && filter.NonStockSrvItemID.HasValue ) {
                var fssoDet = new FSSODet
                {
                    InventoryID = filter.NonStockSrvItemID
                };
                grfServiceOrderEntry.ServiceOrderDetails.Insert(fssoDet);
            }
            FSSODetLinesInserted(grfServiceOrderEntry, graphOpportunityMaint);

            this._serviceOrderEntry = grfServiceOrderEntry;

            grfServiceOrderEntry.Save.Press();
        }

        public void EnableDisableQuickProcessFields( PXCache cache, CROpportunity opportunity )
        {
            var extCROpportunity = opportunity.GetExtension<DAC.CALQPC_CROpportunity>();
            var extFSxCROpportunity = opportunity.GetExtension<FSxCROpportunity>();
            var fsServiceOrder = CRExtensionHelper.GetRelatedServiceOrder(this.Base, cache, opportunity, extFSxCROpportunity.ServiceOrderRefNbr, extFSxCROpportunity.SrvOrdType);

            extCROpportunity.EnabledCreateServiceOrder = GetFSSetup() != null && opportunity != null && fsServiceOrder is null;
            extCROpportunity.EnabledExtendBAccountToCustomer = GetBAccountType(opportunity);

            if ( opportunity.ContactID is null )
                return;

            var contact = this.Base.Contacts?.Current ?? this.Base.Contacts?.SelectSingle();

            if ( contact is null ) {
                extCROpportunity.EnabledLinkContactToAccount = false;
            }
            else if ( contact.BAccountID is null )
                extCROpportunity.EnabledLinkContactToAccount = true;
        }

        public void ExtendToCustomer( CROpportunity opportunity, DAC.OpportunityFilter filter )
        {
            if ( !GetBAccountType(opportunity?.BAccountID, out var account) )
                return;

            var grfBusinessAccountMaint = PXGraph.CreateInstance<BusinessAccountMaint>();
            var grfCustomerMaint = PXGraph.CreateInstance<CustomerMaint>();
            var extExtendToCustomer = grfBusinessAccountMaint.GetExtension<BusinessAccountMaint.ExtendToCustomer>();

            grfBusinessAccountMaint.BAccount.Insert(account);
            grfBusinessAccountMaint.BAccount.Current = account;
            grfBusinessAccountMaint.BAccount.Cache.SetStatus(grfBusinessAccountMaint.BAccount.Current, PXEntryStatus.Updated);

            var current = extExtendToCustomer.Accounts.Current;

            grfCustomerMaint.TimeStamp = this.Base.TimeStamp;
            account.Status = CustomerStatus.Active;

            if ( account.Type != BAccountType.VendorType || account.VOrgBAccountID == 0 )
                account.BaseCuryID = null;

            var customer = (Customer)grfCustomerMaint.BAccount.Cache.Extend(account);

            grfCustomerMaint.BAccount.Cache.SetDefaultExt<Customer.cOrgBAccountID>(customer);
            grfCustomerMaint.BAccount.Cache.SetDefaultExt<Customer.curyID>(customer);
            grfCustomerMaint.BAccount.Cache.SetDefaultExt<Customer.allowOverrideCury>(customer);
            grfCustomerMaint.BAccount.Cache.SetDefaultExt<Customer.curyRateTypeID>(customer);
            grfCustomerMaint.BAccount.Cache.SetDefaultExt<Customer.allowOverrideRate>(customer);

            grfCustomerMaint.BAccount.Current = customer;
            customer.NoteID = current.NoteID;
            customer.CreatedByID = account.CreatedByID;
            customer.Type = current.Type == BAccountType.VendorType ? BAccountType.CombinedType : BAccountType.CustomerType;
            customer.LocaleName = current?.LocaleName;

            var locationType = current.Type == BAccountType.VendorType ? BAccountType.CombinedType : BAccountType.CustomerType;
            var extDefLocation = grfCustomerMaint.GetExtension<CustomerMaint.DefLocationExt>();
            var defLocation = (PX.Objects.CR.Standalone.Location)extDefLocation.DefLocation.Select();

            extDefLocation.DefLocation.Cache.RaiseRowSelected(defLocation);

            if ( defLocation.CTaxZoneID is null || account.IsBranch == true )
                extDefLocation.DefLocation.Cache.SetDefaultExt<PX.Objects.CR.Standalone.Location.cTaxZoneID>(defLocation);

            if ( account.IsBranch != true && defLocation != null && defLocation.VTaxZoneID != null )
                extDefLocation.DefLocation.Cache.SetValueExt<Location.cTaxZoneID>(defLocation, defLocation.VTaxZoneID);

            extDefLocation.InitLocation(defLocation, locationType, account.IsBranch == true);

            if ( account.IsBranch == true && defLocation != null )
                extDefLocation.DefLocation.Cache.SetDefaultExt<PX.Objects.CR.Standalone.Location.cBranchID>(defLocation);

            defLocation = extDefLocation.DefLocation.Update(defLocation);

            var extLocationDetails = grfCustomerMaint.GetExtension<CustomerMaint.LocationDetailsExt>();

            foreach ( PX.Objects.CR.Standalone.Location locationDet in extLocationDetails.Locations.Select() ) {

                if ( locationDet.LocationID != defLocation.LocationID ) {
                    extDefLocation.InitLocation(locationDet, locationType, account.IsBranch == true);
                    extLocationDetails.Locations.Update(locationDet);
                }
            }
            var extDefContactAddress = grfCustomerMaint.GetExtension<CustomerMaint.DefContactAddressExt>();
            var defAddress = (Address)extDefContactAddress.DefAddress.Select();
            var defContact = (Contact)extDefContactAddress.DefContact.Select();

            if ( String.IsNullOrEmpty(defLocation.CTaxZoneID) )
                defLocation.CTaxZoneID = opportunity?.TaxZoneID ?? filter?.TaxZoneID;

            defLocation.Descr = defAddress.City + ", " + defAddress.State;
            defContact.EMail = filter.EMail;

            extDefLocation.DefLocation.Update(defLocation);
            extDefContactAddress.DefContact.Update(defContact);

            UDFHelper.CopyAttributes(extExtendToCustomer.Accounts.Cache, current, grfCustomerMaint.BAccount.Cache, grfCustomerMaint.BAccount.Current, customer.ClassID);
            grfCustomerMaint.Caches[typeof(CSAnswers)].Clear();
            grfCustomerMaint.Caches[typeof(CSAnswers)].ClearQueryCache();

            var note = (Object)PXNoteAttribute.GetNote(grfCustomerMaint.BAccount.Cache, customer);

            grfCustomerMaint.BAccount.Cache.RaiseFieldUpdating("NoteText", customer, ref note);
            grfCustomerMaint.Save.Press();
        }

        public virtual void FSSODetLinesInserted( ServiceOrderEntry graphServiceOrderEntry, OpportunityMaint graphOpportunityMaint )
        { }

        public Boolean GetBAccountType( CROpportunity opportunity )
            => opportunity?.BAccountID != null &&
                SelectFrom<BAccount>.
                LeftJoin<Contact>.
                    On<Contact.contactID.IsEqual<BAccount.defContactID>>.
                Where<BAccount.bAccountID.IsEqual<CROpportunity.bAccountID.FromCurrent>>.
                View.ReadOnly
                .Select(this.Base)
                .RowCast<BAccount>()
                .Where(x => x.Type == BAccountType.ProspectType)
                .Any()
            ;

        public Boolean GetBAccountType( Int32? bAccountID, out BAccount account )
        {
            account =
                SelectFrom<BAccount>.
                LeftJoin<Contact>.
                    On<Contact.contactID.IsEqual<BAccount.defContactID>>.
                Where<
                    BAccount.bAccountID.IsEqual<@P.AsInt>.
                    And<BAccount.type.IsEqual<BAccountType.prospectType>>>.
                View.ReadOnly
                .SelectSingleBound(this.Base, null, bAccountID)
                .TopFirst
            ;
            return account != null;
        }

        public CRSetup GetCRSetup()
            => this.CRSetupRecord?.Current ?? this.CRSetupRecord?.Select();

        public virtual String GetDimensionAutonumberingNewValue( PXGraph graph, String dimension )
        {
            var bql = (Numbering)
                SelectFrom<Dimension>.
                LeftJoin<Numbering>.
                    On<Dimension.numberingID.IsEqual<Numbering.numberingID>>.
                Where<
                    Dimension.dimensionID.IsEqual<@P.AsString>
                    .And<Numbering.userNumbering.IsNotEqual<True>>>.
                View
                .SelectSingleBound<PXResultset<Dimension, Numbering>>(graph, null, dimension)
            ;
            return bql?.NewSymbol ?? " <NEW>";
        }

        public FSSetup GetFSSetup()
            => this.FSSetupRecord?.Current ?? this.FSSetupRecord?.Select();

        public virtual Boolean IsDimensionAutonumbered( PXGraph graph, String dimension )
            =>
                SelectFrom<Segment>.
                Where<Segment.dimensionID.IsEqual<@P.AsString>>.
                View
                .Select(graph, dimension)
                .RowCast<Segment>()
                .All(s => s.AutoNumber == true)
            ;

        public virtual Boolean IsUseMobiWork( PXGraph graph, Int32? branchID )
        {
            var branch = PX.Objects.GL.Branch.PK.Find(graph, branchID);

            if ( branch is null )
                return false;

            var extBranch = PXCache<PX.Objects.GL.Branch>.GetExtension<DAC.CALQPC_Branch>(branch);
            return extBranch?.UseMobiWork == true;
        }

        public void LaunchCalendarBoard( ServiceOrderEntry graph )
        {
            if ( graph is null || SharedFunctions.isThisAProspect(graph, graph.ServiceOrderRecords.Current.CustomerID) )
                return;

            graph.SkipTaxCalcAndSave();
            OpenEmployeeBoard(graph, graph.ServiceOrderRecords.Current);
        }

        public virtual void LaunchMobiWork( ServiceOrderEntry graph )
            => graph?.Actions["CreateWorkOrder"].Press();

        public virtual void OpenEmployeeBoard( ServiceOrderEntry graph, FSServiceOrder serviceOrder )
        {
            if ( serviceOrder is null )
                return;

            if ( serviceOrder.OpenDoc != true )
                throw new PXException(Messages.Exceptions.OpenEmployeeBoardInvalidStatus);

            var resultSet = new PXResultset<FSSODet>();

            graph.GetPendingLines(graph, serviceOrder.SOID, ref resultSet);

            if ( resultSet.Count > 0 )
                throw new PXRedirectToBoardRequiredException("pages/fs/calendars/MultiEmpDispatch/FS300300.aspx", graph.GetServiceOrderUrlArguments(serviceOrder));

            throw new PXException(Messages.Exceptions.NoServicesToSchedule);
        }

        public virtual DBoxDocSettings PrepareDBoxDefaults( OpportunityMaint graph, CROpportunity opportunity, DAC.OpportunityFilter filter )
        {
            var extSM_OpportunityMaint_DBox = graph.GetExtension<SM_OpportunityMaint_DBox>();
            var current = extSM_OpportunityMaint_DBox.DocumentSettings.Current;

            if ( current != null ) {
                current.CustomerID = opportunity.BAccountID;
                current.SrvOrdType = filter.SrvOrdType;

                extSM_OpportunityMaint_DBox.DocumentSettings.Cache.SetValueExt<DBoxDocSettings.branchID>(current, opportunity.BranchID);
                extSM_OpportunityMaint_DBox.DocumentSettings.Cache.SetValueExt<DBoxDocSettings.branchLocationID>(current, filter.BranchLocationID);
                extSM_OpportunityMaint_DBox.DocumentSettings.Cache.SetValueExt<DBoxDocSettings.projectID>(current, opportunity.ProjectID);

                current.OrderDate = opportunity.CloseDate;
                current.Description = opportunity.Subject;
                current.LongDescr = opportunity.Details;
                current.ScheduledDateTimeBegin = opportunity.CloseDate;
            }
            return current;
        }

        public void SetDefaultValuesConfirmBranchFields( CROpportunity opportunity, DAC.OpportunityBranchFilter filter )
        {
            if ( opportunity is null || filter is null )
                return;

            if ( opportunity.BranchID.HasValue )
                filter.BranchID = opportunity.BranchID;
        }

        public void SetDefaultValuesQuickProcessFields( CROpportunity opportunity, DAC.OpportunityFilter filter )
        {
            if ( opportunity is null || filter is null )
                return;

            var extFSxCROpportunity = PXCache<CROpportunity>.GetExtension<FSxCROpportunity>(opportunity);
            var relatedServiceOrder = CRExtensionHelper.GetRelatedServiceOrder(this.Base, this.Base.Opportunity.Cache, opportunity, extFSxCROpportunity.ServiceOrderRefNbr, extFSxCROpportunity.SrvOrdType);
            var extFSSetup = PXCache<FSSetup>.GetExtension<DAC.CALQPC_FSSetup>(PXSetup<FSSetup>.Select(this.Base));
            var crContact = this.Base.Opportunity_Contact.SelectSingle();
            var fsBranchLocation =
                SelectFrom<FSBranchLocation>.
                Where<FSBranchLocation.branchID.IsEqual<CROpportunity.branchID.FromCurrent>>.
                View.ReadOnly
                .SelectSingleBound(this.Base, null)
                .TopFirst
            ;
            filter.CreateBAccount = opportunity?.BAccountID is null;

            if ( opportunity.BAccountID != null ) {
                var baccount =
                    SelectFrom<BAccount>.
                    Where<BAccount.bAccountID.IsEqual<@P.AsInt>>.
                    View.ReadOnly
                    .SelectSingleBound(this.Base, null, opportunity.BAccountID)
                    .TopFirst
                ;
                if ( baccount != null )
                    filter.BAccountID = baccount.AcctCD;
            }
            else if ( IsDimensionAutonumbered(this.Base, BAccountRawAttribute.DimensionName) ) {
                filter.BAccountID = GetDimensionAutonumberingNewValue(this.Base, BAccountRawAttribute.DimensionName);
            }
            filter.AccountName = crContact?.FullName ?? String.Empty;

            var opportunityClass =
                SelectFrom<CROpportunityClass>.
                Where<CROpportunityClass.cROpportunityClassID.IsEqual<@P.AsString>>.
                View.ReadOnly
                .SelectSingleBound(this.Base, null, opportunity.ClassID)
                .TopFirst
            ;
            if ( opportunityClass != null ) {
                if ( opportunityClass.TargetBAccountClassID is null ) {
                    if ( this.Base.Opportunity.Cache.Graph.Caches<Contact>().Current is Contact current ) {
                        var customerClass =
                            SelectFrom<CRCustomerClass>.
                            Where<CRCustomerClass.cRCustomerClassID.IsEqual<@P.AsString>>.
                            View.ReadOnly
                            .SelectSingleBound(this.Base, null, current.ClassID)
                            .TopFirst
                        ;
                        if ( customerClass != null )
                            filter.AccountClass = customerClass.CRCustomerClassID;
                    }
                }
                else
                    filter.AccountClass = opportunityClass.TargetBAccountClassID;
            }
            filter.LastName = crContact?.LastName ?? String.Empty;
            filter.ExtendBAccountToCustomer = GetBAccountType(opportunity);

            if ( opportunity.ContactID != null ) {
                var contact = this.Base.Contacts?.Current ?? this.Base.Contacts?.SelectSingle();

                if ( contact is null || contact.BAccountID != null )
                    filter.LinkContactToAccount = false;
            }
            filter.EMail = crContact?.Email ?? String.Empty;
            filter.CreateServiceOrder = GetFSSetup() != null && opportunity != null && relatedServiceOrder is null;
            filter.SrvOrdType = extFSSetup.SrvOrdType;

            if ( opportunity.BranchID is null ) {
                filter.BranchLocationID = extFSSetup.BranchLocationID;
            }
            else if ( fsBranchLocation != null ) {
                filter.BranchLocationID = fsBranchLocation.BranchLocationID;
            }
            filter.CreateEvaluationServiceLine = filter.CreateServiceOrder == true;
            filter.NonStockSrvItemID = extFSSetup.EvaluationSrvLineID;
            filter.TaxZoneID = opportunity.TaxZoneID;
        }

        public void UpdateOpportunityBranch( CROpportunity opportunity, DAC.OpportunityBranchFilter filter )
        {
            if ( filter?.BranchID is null || opportunity?.BranchID == filter.BranchID )
                return;

            opportunity.BranchID = filter.BranchID;
            this.Base.Opportunity.Update(opportunity);
        }

        public Boolean ValidateBranchField( CROpportunity opportunity, DAC.OpportunityBranchFilter filter )
        {
            if ( filter.BranchID.HasValue )
                return false;

            var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityBranchFilter.branchID>(this.Base.Opportunity.Cache);
            var fName = nameof(DAC.OpportunityBranchFilter.branchID);

            if ( this.ConfirmOpportunityBranchFilter.Cache.RaiseExceptionHandling<DAC.OpportunityBranchFilter.branchID>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                throw new PXRowPersistingException(nameof(DAC.OpportunityBranchFilter.branchID), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

            return true;
        }

        public Boolean ValidateQuickProcessFields( CROpportunity opportunity, DAC.OpportunityFilter filter )
        {
            if ( filter.CreateBAccount == true ) {
                if ( opportunity.TaxZoneID is null ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<CROpportunity.taxZoneID>(this.Base.Opportunity.Cache);
                    var fName = nameof(CROpportunity.taxZoneID);

                    if ( this.Base.Opportunity.Cache.RaiseExceptionHandling<CROpportunity.taxZoneID>(opportunity, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(CROpportunity.taxZoneID), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( BAccount.UK.Find(this.Base, this.QuickProcessOpportunityFilter.Current.BAccountID) != null ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.bAccountID>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.bAccountID);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.bAccountID>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.BusinessAccountAlreadyExists)) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.bAccountID), null, Messages.Exceptions.BusinessAccountAlreadyExists);

                    return true;
                }
                if ( String.IsNullOrWhiteSpace(filter?.BAccountID) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.bAccountID>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.bAccountID);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.bAccountID>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.bAccountID), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( String.IsNullOrWhiteSpace(filter?.AccountName) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.accountName>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.accountName);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.accountName>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.accountName), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( String.IsNullOrWhiteSpace(filter?.AccountClass) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.accountClass>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.accountClass);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.accountClass>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.accountClass), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( String.IsNullOrWhiteSpace(filter?.EMail) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.eMail>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.eMail);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.eMail>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.eMail), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( String.IsNullOrWhiteSpace(filter?.LastName) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.lastName>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.lastName);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.lastName>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.lastName), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
            }
            if ( filter.ExtendBAccountToCustomer == true && filter.CreateBAccount == false ) {
                if ( opportunity.TaxZoneID is null ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<CROpportunity.taxZoneID>(this.Base.Opportunity.Cache);
                    var fName = nameof(CROpportunity.taxZoneID);

                    if ( this.Base.Opportunity.Cache.RaiseExceptionHandling<CROpportunity.taxZoneID>(opportunity, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(CROpportunity.taxZoneID), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( String.IsNullOrEmpty(filter?.EMail?.Trim()?.ToString()) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.eMail>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.eMail);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.eMail>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.eMail), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
            }
            if ( filter.CreateServiceOrder == true ) {
                if ( String.IsNullOrWhiteSpace(filter?.SrvOrdType) ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.srvOrdType>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.srvOrdType);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.srvOrdType>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.srvOrdType), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( filter.BranchLocationID is null ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.branchLocationID>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.branchLocationID);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.branchLocationID>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.branchLocationID), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
                if ( filter.CreateEvaluationServiceLine == true && filter.NonStockSrvItemID is null ) {
                    var dName = PXUIFieldAttribute.GetDisplayName<DAC.OpportunityFilter.nonStockSrvItemID>(this.Base.Opportunity.Cache);
                    var fName = nameof(DAC.OpportunityFilter.nonStockSrvItemID);

                    if ( this.QuickProcessOpportunityFilter.Cache.RaiseExceptionHandling<DAC.OpportunityFilter.nonStockSrvItemID>(filter, null, new PXSetPropertyException(opportunity, Messages.Exceptions.FieldCannotBeEmptyWithValue, $"[{fName}]")) )
                        throw new PXRowPersistingException(nameof(DAC.OpportunityFilter.nonStockSrvItemID), null, Messages.Exceptions.FieldCannotBeEmptyWithValue, dName);

                    return true;
                }
            }
            return false;
        }
    }
}
