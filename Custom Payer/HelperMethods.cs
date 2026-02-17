using System;
using System.Collections.Generic;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;
using PX.Objects.SO;

using CALCustomPayer.DAC;

namespace CALCustomPayer
{
    /// <summary>
    /// Static helper and extension methods.
    /// </summary>
    public static class HelperMethods
    {
        /// <summary>
        /// Consolidates custom payers by aggregating payment amounts by paying customer.
        /// Also, removes self-pay records and those with zero payment amount.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        public static void ConsolidatePayers( this ISupportsCustomPayer @this )
        {
            if ( @this?.CustomPayer is null )
                return;

            var items = new List<CALTPP_CustomPayerDetails>();
            var ignore = new List<CALTPP_CustomPayerDetails>();

            foreach ( var payer in @this.GetPayers() ) {
                if ( payer.BAccountID == @this.CustomerID ) {
                    @this.CustomPayer.Delete(payer);
                }
                else if ( payer.Amount <= 0M ) {
                    @this.CustomPayer.Delete(payer);
                }
                else {
                    var existing = items.FirstOrDefault(x => x.BAccountID == payer.BAccountID);

                    if ( existing != null ) {
                        existing.Amount += payer.Amount;
                        @this.CustomPayer.Update(existing);
                        @this.CustomPayer.Delete(payer);
                    }
                    else
                        items.Add(payer);
                }
            }
        }

        /// <summary>
        /// Locates service order from related opportunity.
        /// </summary>
        /// <param name="this">Opportunity.</param>
        /// <param name="graph">Current graph reference.</param>
        public static FSServiceOrder FindServiceOrder( this CROpportunity @this, PXGraph graph )
        {
            if ( !PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>() )
                return default;

            if ( @this is null )
                return default;

            return SelectFrom<FSServiceOrder>.View
                .Select(graph)
                .RowCast<FSServiceOrder>()
                .FirstOrDefault(x => x.SourceType == DocumentTypeField.Opportunities && x.SourceRefNbr == @this.OpportunityID)
            ;
        }

        /// <summary>
        /// Locates service order from related sales order.
        /// </summary>
        /// <param name="this">Sales order entry graph.</param>
        /// <param name="graph">Current graph reference.</param>
        public static FSServiceOrder FindServiceOrder( this SOOrderEntry @this )
        {
            if ( !PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>() )
                return default;

            if ( @this is null )
                return default;

            return @this.Transactions
                .Select()
                .RowCast<SOLine>()
                .Select(x => x.GetExtension<FSxSOLine>())
                .Where(x => x != null)
                .Select(x => FSServiceOrder.PK.Find(@this, x.SrvOrdType, x.ServiceOrderRefNbr))
                .FirstOrDefault(x => x != null)
            ;
        }

        /// <summary>
        /// Locates service order from related sales order.
        /// </summary>
        /// <param name="this">Sales order.</param>
        /// <param name="graph">Current graph reference.</param>
        /// <param name="serviceOrder">When successful, receive located service order.</param>
        public static Boolean FindServiceOrder( this SOOrder @this, PXGraph graph, out FSServiceOrder serviceOrder )
        {
            serviceOrder = default;

            if ( !PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>() )
                return false;

            if ( @this is null )
                return false;

            serviceOrder = SelectFrom<SOLine>.Where<SOLine.orderType.IsEqual<@P.AsString>.And<SOLine.orderNbr.IsEqual<@P.AsString>>>.View
                .Select(graph, @this.OrderType, @this.OrderNbr)
                .RowCast<SOLine>()
                .Select(x => x.GetExtension<FSxSOLine>())
                .Where(x => x != null)
                .Select(x => FSServiceOrder.PK.Find(graph, x.SrvOrdType, x.ServiceOrderRefNbr))
                .FirstOrDefault(x => x != null)
            ;
            return serviceOrder != default;
        }

        /// <summary>
        /// Locates opportunity from related service order.
        /// </summary>
        /// <param name="this">Service order.</param>
        /// <param name="graph">Current graph reference.</param>
        public static CROpportunity FindOpportunity( this FSServiceOrder @this, PXGraph graph )
            => @this?.SourceType != DocumentTypeField.Opportunities ? default : CROpportunity.PK.Find(graph, @this.SourceRefNbr);

        /// <summary>
        /// Locates sales order from related service order.
        /// <para>Very expensive!</para>
        /// </summary>
        /// <param name="this">Service order.</param>
        /// <param name="graph">Current graph reference.</param>
        public static SOOrder FindSalesOrder( this FSServiceOrder @this, PXGraph graph )
        {
            if ( !PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>() )
                return default;

            if ( @this is null )
                return default;

            return SelectFrom<SOLine>.View
                .Select(graph)
                .RowCast<SOLine>()
                .Select(x => new
                {
                    Line = x,
                    Extension = x.GetExtension<FSxSOLine>()
                })
                .Where(x => x.Extension?.ServiceOrderRefNbr == @this.RefNbr && x.Extension?.SrvOrdType == @this.SrvOrdType)
                .Select(x => SOOrder.PK.Find(graph, x.Line.OrderType, x.Line.OrderNbr))
                .FirstOrDefault()
            ;
        }

        /// <summary>
        /// Locates sales order from related opportunity.
        /// </summary>
        /// <param name="this">Opportunity.</param>
        /// <param name="graph">Current graph reference.</param>
        public static SOOrder FindSalesOrder( this CROpportunity @this, PXGraph graph )
            => @this is null ? default : @this.FindServiceOrder(graph).FindSalesOrder(graph);

        /// <summary>
        /// Locates sales order line for the service order.
        /// </summary>
        /// <param name="this">Sales oerder.</param>
        /// <param name="graph">Graph instance.</param>
        public static SOLine FindServiceOrderLine( this SOOrder @this, PXGraph graph, out FSxSOLine fsxSOLine )
        {
            fsxSOLine = default;

            var lines =
                SelectFrom<SOLine>.
                Where<
                    SOLine.orderType.IsEqual<@P.AsString>.
                    And<SOLine.orderNbr.IsEqual<@P.AsString>>>.
                View.ReadOnly
                .Select(graph, @this.OrderType, @this.OrderNbr)
                .RowCast<SOLine>()
            ;
            foreach ( var line in lines ) {
                fsxSOLine = line.GetExtension<FSxSOLine>();

                if ( fsxSOLine?.SrvOrdType != null )
                    return line;
            }
            return default;
        }

        /// <summary>
        /// Filters the collection of custom payers by record status.
        /// <para>When no status is specified, returns all but deleted rows.</para>
        /// </summary>
        /// <param name="this">Custom payer collection.</param>
        /// <param name="status">Record status filter. When none is specified, all but deleted records will be returned.</param>
        public static IEnumerable<CALTPP_CustomPayerDetails> Get( this PXSelectBase<CALTPP_CustomPayerDetails> @this, params PXEntryStatus[] status )
        {
            if ( status.Length == 0 )
                status = new PXEntryStatus[]{
                    PXEntryStatus.Inserted,
                    PXEntryStatus.Modified,
                    PXEntryStatus.Notchanged,
                    PXEntryStatus.Updated
                };

            return @this
                .Select()
                .RowCast<CALTPP_CustomPayerDetails>()
                .Where(x => @this.Cache.GetStatus(x).IsIn(status))
            ;
        }

        /// <summary>
        /// Determines the amount available to custom payer.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="maxAmount">Maximum document amount.</param>
        public static Decimal GetAvailablePayerAmount( this ISupportsCustomPayer @this, Decimal maxAmount )
        {
            if ( @this is null )
                return maxAmount;

            var sum = @this.GetPayers()
                .Sum(x => x.Amount) ?? 0M;

            var newValue = maxAmount - sum;

            return newValue > 0
                ? newValue
                : 0
            ;
        }

        /// <summary>
        /// Retrieves the collection of custom payers by record status.
        /// <para>When no status is specified, returns all but deleted rows.</para>
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="status">Record status filter. When none is specified, all but deleted records will be returned.</param>
        public static IEnumerable<CALTPP_CustomPayerDetails> GetPayers( this ISupportsCustomPayer @this, params PXEntryStatus[] status )
        {
            if ( @this?.CustomPayer is null )
                yield break;

            foreach ( var payer in Get(@this.CustomPayer, status) )
                yield return payer;
        }

        /// <summary>
        /// Returns value indicating whether any custom payer details are available.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        public static Boolean HasCustomPayers( this ISupportsCustomPayer @this )
            => @this?.CustomPayer.Get().Any() ?? false;

        /// <summary>
        /// Checks whether a string value matches any of those specified.
        /// <para>Match is case-sensitive.</para>
        /// </summary>
        /// <param name="this">String value.</param>
        /// <param name="values">Collection of possible values to check against. Elements may include <see langword="null"/> and empty string.</param>
        public static Boolean IsIn( this String @this, params String[] values )
            => values.Length == 0 || values.Any(v => v == @this);

        /// <summary>
        /// Checks whether an enum value matches any of those specified.
        /// </summary>
        /// <param name="this">Enumeration value.</param>
        /// <param name="values">Collection of possible values to check against.</param>
        public static Boolean IsIn<TEnum>( this TEnum @this, params TEnum[] values )
            where TEnum : Enum
            => values.Length == 0 || values.Any(v => Equals(v, @this));

        /// <summary>
        /// Removes all existing custom payers.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        public static Boolean RemoveAllPayers( this ISupportsCustomPayer @this )
        {
            if ( @this?.CustomPayer is null )
                return false;

            var any = false;

            foreach ( var payer in @this.GetPayers() ) {
                @this.CustomPayer.Delete(payer);
                any = true;
            }
            return any;
        }

        /// <summary>
        /// Removes custom payer detail record if no more document relations found.
        /// </summary>
        /// <param name="this">Custom payer record.</param>
        private static Boolean RemovePayer( this CALTPP_CustomPayerDetails @this )
        {
            return PXDatabase.Delete<CALTPP_CustomPayerDetails>(
                new PXDataFieldRestrict<CALTPP_CustomPayerDetails.recordID>(@this.RecordID),
                new PXDataFieldRestrict<CALTPP_CustomPayerDetails.opportunityID>(null),
                new PXDataFieldRestrict<CALTPP_CustomPayerDetails.serviceOrderNbr>(null),
                new PXDataFieldRestrict<CALTPP_CustomPayerDetails.salesOrderNbr>(null));
        }

        /// <summary>
        /// Updates key reference fields for all custom payer records.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="data">Document referenced by this custom payer record.</param>
        /// <param name="reset">When <paramref name="data"/> parameter is <see langword="null"/>, setting this parameter to <see langword="true"/> will remove the key reference, while <see langword="false"/> will cause the method to have no effect and return <see langword="false"/>.
        /// <para>This parameter is ignored when <paramref name="data"/> is other than <see langword="null"/>.</para>
        /// </param>
        /// <typeparam name="TTable">The type describing linked to custom payers document. Supported types:
        /// <code><see cref="T:PX.Objects.CR.CROpportunity"/>, <see cref="T:PX.Objects.FS.FSServiceOrder"/>, <see cref="T:PX.Objects.SO.SOOrder"/>, <see cref="T:PX.Objects.AR.ARTran"/>, <see cref="T:PX.Objects.AR.ARInvoice"/>.</code>
        /// </typeparam>
        /// <exception cref="T:PX.Data.PXNotSupportedException">The generic type parameter is not supported.</exception>
        public static void SyncCustomPayerDetail<TTable>( this ISupportsCustomPayer @this, TTable data, Boolean reset = false )
            where TTable : class, IBqlTable
        {
            if ( @this?.CustomPayer is null )
                return;

            foreach ( var payer in @this.GetPayers() )
                SyncCustomPayerDetail(@this, payer, data, reset);
        }

        /// <summary>
        /// Updates custom payer record's document key reference fields.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="payer">Custom payer record.</param>
        /// <param name="data">Document referenced by this custom payer record.</param>
        /// <param name="reset">When <paramref name="data"/> parameter is <see langword="null"/>, setting this parameter to <see langword="true"/> will remove the key reference, while <see langword="false"/> will cause the method to have no effect and return <see langword="false"/>.
        /// <para>This parameter is ignored when <paramref name="data"/> is other than <see langword="null"/>.</para>
        /// </param>
        /// <typeparam name="TTable">The type describing linked to custom payers document. Supported types:
        /// <code><see cref="T:PX.Objects.CR.CROpportunity"/>, <see cref="T:PX.Objects.FS.FSServiceOrder"/>, <see cref="T:PX.Objects.SO.SOOrder"/>, <see cref="T:PX.Objects.AR.ARTran"/>, <see cref="T:PX.Objects.AR.ARInvoice"/>.</code>
        /// </typeparam>
        /// <exception cref="T:PX.Data.PXNotSupportedException">The generic type parameter is not supported.</exception>
        public static void SyncCustomPayerDetail<TTable>( this ISupportsCustomPayer @this, PXResult<CALTPP_CustomPayerDetails> payer, TTable data, Boolean reset = false )
            => SyncCustomPayerDetail(@this, (CALTPP_CustomPayerDetails)payer, data, reset);

        /// <summary>
        /// Updates custom payer record's document key reference fields.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="payer">Custom payer record.</param>
        /// <param name="data">Document referenced by this custom payer record.</param>
        /// <param name="reset">When <paramref name="data"/> parameter is <see langword="null"/>, setting this parameter to <see langword="true"/> will remove the key reference, while <see langword="false"/> will cause the method to have no effect and return <see langword="false"/>.
        /// <para>This parameter is ignored when <paramref name="data"/> is other than <see langword="null"/>.</para>
        /// </param>
        /// <typeparam name="TTable">The type describing linked to custom payers document. Supported types:
        /// <code><see cref="T:PX.Objects.CR.CROpportunity"/>, <see cref="T:PX.Objects.FS.FSServiceOrder"/>, <see cref="T:PX.Objects.SO.SOOrder"/>, <see cref="T:PX.Objects.AR.ARTran"/>, <see cref="T:PX.Objects.AR.ARInvoice"/>.</code>
        /// </typeparam>
        /// <exception cref="T:PX.Data.PXNotSupportedException">The generic type parameter is not supported.</exception>
        public static void SyncCustomPayerDetail<TTable>( this ISupportsCustomPayer @this, CALTPP_CustomPayerDetails payer, TTable data, Boolean reset = false )
        {
            if ( @this is null || payer is null )
                return;

            var isUpdated = false;

            if ( typeof(TTable) == typeof(CROpportunity) ) {
                isUpdated = SyncCustomPayerDetail(payer, opportunity: data as CROpportunity, reset);
            }
            else if ( typeof(TTable) == typeof(FSServiceOrder) ) {
                isUpdated = SyncCustomPayerDetail(payer, serviceOrder: data as FSServiceOrder, reset);
            }
            else if ( typeof(TTable) == typeof(SOOrder) ) {
                isUpdated = SyncCustomPayerDetail(payer, salesOrder: data as SOOrder, reset);
            }
            else if ( typeof(TTable) == typeof(ARTran) ) {
                isUpdated = SyncCustomPayerDetail(payer, transaction: data as ARTran, reset);
            }
            else if ( typeof(TTable) == typeof(ARInvoice) ) {
                isUpdated = SyncCustomPayerDetail(payer, invoice: data as ARInvoice, reset);
            }
            else {
                throw new PXNotSupportedException(Messages.Exceptions.InvalidPayerType, nameof(SyncCustomPayerDetail), typeof(TTable).FullName);
            }
            if ( isUpdated ) {
                if ( reset ) {
                    if ( RemovePayer(payer) )
                        @this.CustomPayer.Cache.Remove(payer);
                }
                else
                    @this.CustomPayer.Cache.Update(payer);
            }
        }

        private static Boolean SyncCustomPayerDetail( CALTPP_CustomPayerDetails payer, CROpportunity opportunity, Boolean reset )
        {
            var isUpdated =
                ( opportunity != null || reset ) &&
                ( payer.OpportunityID != opportunity?.OpportunityID )
            ;
            if ( isUpdated ) {
                payer.OpportunityID = opportunity?.OpportunityID;
            }
            return isUpdated;
        }

        private static Boolean SyncCustomPayerDetail( CALTPP_CustomPayerDetails payer, FSServiceOrder serviceOrder, Boolean reset )
        {
            var isUpdated =
                ( serviceOrder != null || reset ) &&
                ( payer.ServiceOrderNbr != serviceOrder?.RefNbr || payer.ServiceOrderType != serviceOrder?.SrvOrdType )
            ;
            if ( isUpdated ) {
                payer.ServiceOrderNbr = serviceOrder?.RefNbr;
                payer.ServiceOrderType = serviceOrder?.SrvOrdType;
            }
            return isUpdated;
        }

        private static Boolean SyncCustomPayerDetail( CALTPP_CustomPayerDetails payer, SOOrder salesOrder, Boolean reset )
        {
            var isUpdated =
                ( salesOrder != null || reset ) &&
                ( payer.SalesOrderNbr != salesOrder?.OrderNbr || payer.SalesOrderType != salesOrder?.OrderType )
            ;
            if ( isUpdated ) {
                payer.SalesOrderNbr = salesOrder?.OrderNbr;
                payer.SalesOrderType = salesOrder?.OrderType;
            }
            return isUpdated;
        }

        /// <summary>
        /// Updates custom payer's AR invoice key reference field.
        /// </summary>
        /// <param name="payer">Custom payer record to synchronize.</param>
        /// <param name="transaction">Document referenced by this custom payer record.</param>
        /// <param name="reset">When <paramref name="transaction"/> parameter is <see langword="null"/>, setting this parameter to <see langword="true"/> will remove the key reference, while <see langword="false"/> will cause the method to have no effect and return <see langword="false"/>.
        /// <para>This parameter is ignored when <paramref name="transaction"/> is other than <see langword="null"/>.</para>
        /// </param>
        private static Boolean SyncCustomPayerDetail( this CALTPP_CustomPayerDetails payer, ARTran transaction, Boolean reset )
        {
            var isUpdated =
                ( transaction != null || reset ) &&
                ( payer.InvoiceNbr != transaction?.RefNbr || payer.InvoiceType != transaction.TranType )
            ;
            if ( isUpdated ) {
                payer.InvoiceNbr = transaction?.RefNbr;
                payer.InvoiceType = transaction?.TranType;
            }
            return isUpdated;
        }

        /// <summary>
        /// Updates master/source AR invoice key reference field.
        /// </summary>
        /// <param name="payer">Custom payer record to synchronize.</param>
        /// <param name="invoice">Document referenced by this custom payer record.</param>
        /// <param name="reset">When <paramref name="invoice"/> parameter is <see langword="null"/>, setting this parameter to <see langword="true"/> will remove the key reference, while <see langword="false"/> will cause the method to have no effect and return <see langword="false"/>.
        /// <para>This parameter is ignored when <paramref name="invoice"/> is other than <see langword="null"/>.</para>
        /// </param>
        private static Boolean SyncCustomPayerDetail( this CALTPP_CustomPayerDetails payer, ARInvoice invoice, Boolean reset )
        {
            if ( reset )
                return SyncCustomPayerDetail(payer, invoice);

            var isUpdated =
                ( invoice != null ) &&
                ( payer.SourceInvoiceNbr != invoice?.RefNbr || payer.SourceInvoiceType != invoice?.DocType )
            ;
            if ( isUpdated ) {
                payer.SourceInvoiceNbr = invoice?.RefNbr;
                payer.SourceInvoiceType = invoice?.DocType;
            }
            return isUpdated;
        }

        /// <summary>
        /// Resets master/source and payer AR invoice key reference field.
        /// </summary>
        /// <param name="payer">Custom payer record to synchronize.</param>
        /// <param name="invoice">Document referenced by this custom payer record.</param>
        private static Boolean SyncCustomPayerDetail( this CALTPP_CustomPayerDetails payer, ARInvoice invoice )
        {
            var isUpdated =
                ( invoice is null ) &&
                ( payer.SourceInvoiceNbr != null || payer.SourceInvoiceType != null || payer.InvoiceNbr != null || payer.InvoiceType != null )
            ;
            if ( isUpdated ) {
                payer.InvoiceNbr = null;
                payer.InvoiceType = null;
                payer.SourceInvoiceNbr = null;
                payer.SourceInvoiceType = null;
            }
            return isUpdated;
        }

        /// <summary>
        /// Verifies that the sum of custom payer amounts is less than or equal to the document total amount.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="maxAmount">Maximum document amount.</param>
        public static Boolean ValidateCustomPayerAmounts( this ISupportsCustomPayer @this, Decimal? maxAmount, out PXException exception )
        {
            exception = null;

            if ( @this?.CustomPayer is null )
                return true;

            var items = @this.GetPayers().ToArray();
            var result = items.Sum(x => x.Amount.GetValueOrDefault()) <= maxAmount.GetValueOrDefault();

            if ( !result ) {
                var item = items.First();
                exception = new PXSetPropertyException(Messages.Exceptions.CustomPayerTotalExceededWithValue, PXErrorLevel.RowError, maxAmount);
                @this.CustomPayer.Cache.RaiseExceptionHandling<CALTPP_CustomPayerDetails.bAccountID>(item, item.BAccountID, exception);
            }
            return exception is null;
        }

        /// <summary>
        /// Ensures that the custom payer setup is complete.
        /// </summary>
        /// <param name="this">Current graph extension instance.</param>
        /// <param name="exception">When not successful, contains exception to be thrown.</param>
        public static Boolean ValidateCustomPayerSetup( this ISupportsCustomPayer @this, out PXException exception )
        {
            exception = null;

            var soSetup = PXCache<SOSetup>.GetExtension<CALTPP_SOSetup>(PXSetup<SOSetup>.Select(@this.Graph));

            if ( soSetup.ClearAcctID is null ) {
                exception = new PXSetPropertyException(soSetup, Messages.Exceptions.CustomPayerSetupIncompleteAccount, PXErrorLevel.RowError, Messages.Fields.ClearAccount);
            }
            else if ( soSetup.ClearSubID is null ) {
                exception = new PXSetPropertyException(soSetup, Messages.Exceptions.CustomPayerSetupIncompleteAccount, PXErrorLevel.RowError, Messages.Fields.ClearSubAccount);
            }
            else if ( soSetup.TaxCategoryID is null ) {
                exception = new PXSetPropertyException(soSetup, Messages.Exceptions.CustomPayerSetupIncompleteAccount, PXErrorLevel.RowError, Messages.Fields.TaxCategory);
            }
            if ( exception != null ) {
                var item = @this.GetPayers().First();
                @this.CustomPayer.Cache.RaiseExceptionHandling<CALTPP_CustomPayerDetails.bAccountID>(item, item.BAccountID, exception);
            }
            return exception is null;
        }
    }
}
