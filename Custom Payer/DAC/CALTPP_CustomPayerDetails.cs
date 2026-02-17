using System;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Data.ReferentialIntegrity.Attributes;
using PX.Objects.AR;
using PX.Objects.CM;
using PX.Objects.CR;
using PX.Objects.FS;
using PX.Objects.SO;

using static CALCustomPayer.Constants;

namespace CALCustomPayer.DAC
{
    /// <summary>
    /// Provides custom payer detail records.
    /// </summary>
    [PXCacheName(Messages.Cache.TableCustomPayerDetail)]
    [Serializable]
    public class CALTPP_CustomPayerDetails : PXBqlTable, IBqlTable
    {
        public static Boolean IsActive()
            => CALTPP_SOSetup.IsActive();

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>Primary key definition.</summary>
        public class PK : PrimaryKeyOf<CALTPP_CustomPayerDetails>.By<recordID>
        {
            /// <summary>Locates custom payer detail record.</summary>
            /// <param name="graph">Target graph instance.</param>
            /// <param name="recordID">Custom payer record identifier.</param>
            public static CALTPP_CustomPayerDetails Find( PXGraph graph, Int32? recordID )
                => FindBy(graph, recordID);
        }

        /// <summary>Foreign key definitions.</summary>
        public static class FK
        {
            /// <summary>Locates custom payer's customer record.</summary>
            public class Payer : Customer.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<bAccountID> { }
            /// <summary>Locates custom payer's invoice.</summary>
            public class PayerInvoice : ARInvoice.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<invoiceType, invoiceNbr> { }
            /// <summary>Locates master customer invoice.</summary>
            public class MasterInvoice : ARInvoice.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<sourceInvoiceType, sourceInvoiceNbr> { }
            /// <summary>Locates associated sales order.</summary>
            public class SalesOrder : SOOrder.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<salesOrderType, salesOrderNbr> { }
            /// <summary>Locates associated service order.</summary>
            public class ServiceOrder : FSServiceOrder.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<serviceOrderType, serviceOrderNbr> { }
            /// <summary>Locates associated opportunity.</summary>
            public class Opportunity : CROpportunity.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<opportunityID> { }
        }

        /// <summary>Unique key definitions.</summary>
        public static class UK
        {
            /// <summary>Locates payer invoice.</summary>
            public class ByPayerInvoice : PrimaryKeyOf<CALTPP_CustomPayerDetails>.By<bAccountID, invoiceType, invoiceNbr>
            {
                /// <summary>Locates payer invoice detail record.</summary>
                /// <param name="graph">Target graph instance.</param>
                /// <param name="bAccountID">Payer customer account identifier.</param>
                /// <param name="docType">AR invoice document type from <see cref="F:PX.Objects.AR.ARInvoiceType.Values"/>.</param>
                /// <param name="refNbr">AR invoice number.</param>
                public static CALTPP_CustomPayerDetails Find( PXGraph graph, Int32? bAccountID, String docType, String refNbr )
                    => FindBy(graph, bAccountID, docType, refNbr);
            }
        }

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>Record identifier.</summary>
        [PXDBIdentity(IsKey = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual Int32? RecordID { get; set; }
        public abstract class recordID : BqlInt.Field<recordID> { }

        /// <summary>Indicates mater invoice record for virtual instance.</summary>
        [Attributes.SelfPay]
        public virtual Boolean? SelfPay { get; set; }
        /// <summary>Indicates mater invoice record for virtual instance.</summary>
        public abstract class selfPay : BqlBool.Field<selfPay> { }

        /// <summary>Invoice description/note for relations grid display.</summary>
        [PXString(255, IsUnicode = true)]
        [PXDefault(Messages.Data.CustomPayerInvoiceDescription, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Description", IsReadOnly = true)]
        public virtual String Description { get; set; }
        /// <summary>Invoice description/note for relations grid display.</summary>
        public abstract class description : BqlString.Field<description> { }

        /// <summary>Custom payer's account identifier.</summary>
        [Attributes.CustomerActive]
        public virtual Int32? BAccountID { get; set; }
        /// <summary>Custom payer's account identifier.</summary>
        public abstract class bAccountID : BqlInt.Field<bAccountID> { }

        /// <summary>Custom payer's invoice payment amount.</summary>
        [Attributes.PayerAmount]
        public virtual Decimal? Amount { get; set; }
        /// <summary>Custom payer's invoice payment amount.</summary>
        public abstract class amount : BqlDecimal.Field<amount> { }

        /// <summary>Custom payer's AR invoice number.</summary>
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Invoice Nbr", IsReadOnly = true)]
        public virtual String InvoiceNbr { get; set; }
        /// <summary>Custom payer's AR invoice number.</summary>
        public abstract class invoiceNbr : BqlString.Field<invoiceNbr> { }

        /// <summary>Custom payer's AR invoice type.</summary>
        [PXDBString(3, IsFixed = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String InvoiceType { get; set; }
        /// <summary>Custom payer's AR invoice type.</summary>
        public abstract class invoiceType : BqlString.Field<invoiceType> { }

        /// <summary>Primary AR invoice number.</summary>
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String SourceInvoiceNbr { get; set; }
        /// <summary>Primary AR invoice number.</summary>
        public abstract class sourceInvoiceNbr : BqlString.Field<sourceInvoiceNbr> { }

        /// <summary>Primary AR invoice type.</summary>
        [PXDBString(3, IsFixed = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String SourceInvoiceType { get; set; }
        /// <summary>Primary AR invoice type.</summary>
        public abstract class sourceInvoiceType : BqlString.Field<sourceInvoiceType> { }

        /// <summary>Related opportunity document identifier.</summary>
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String OpportunityID { get; set; }
        /// <summary>Related opportunity document identifier.</summary>
        public abstract class opportunityID : BqlString.Field<opportunityID> { }

        /// <summary>Related service order document type.</summary>
        [PXDBString(4, IsFixed = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String ServiceOrderType { get; set; }
        /// <summary>Related service order document type.</summary>
        public abstract class serviceOrderType : BqlString.Field<serviceOrderType> { }

        /// <summary>Related service order number.</summary>
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String ServiceOrderNbr { get; set; }
        /// <summary>Related service order number.</summary>
        public abstract class serviceOrderNbr : BqlString.Field<serviceOrderNbr> { }

        /// <summary>Related sales order document type.</summary>
        [PXDBString(2, IsFixed = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String SalesOrderType { get; set; }
        /// <summary>Related sales order document type.</summary>
        public abstract class salesOrderType : BqlString.Field<salesOrderType> { }

        /// <summary>Related sales order document number.</summary>
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(Visible = false, IsReadOnly = true)]
        public virtual String SalesOrderNbr { get; set; }
        /// <summary>Related sales order document number.</summary>
        public abstract class salesOrderNbr : BqlString.Field<salesOrderNbr> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBCreatedByID]
        public virtual Guid? CreatedByID { get; set; }
        public abstract class createdByID : BqlGuid.Field<createdByID> { }

        [PXDBCreatedByScreenID]
        public virtual String CreatedByScreenID { get; set; }
        public abstract class createdByScreenID : BqlString.Field<createdByScreenID> { }

        [PXDBCreatedDateTime]
        public virtual DateTime? CreatedDateTime { get; set; }
        public abstract class createdDateTime : BqlDateTime.Field<createdDateTime> { }

        [PXDBLastModifiedByID]
        public virtual Guid? LastModifiedByID { get; set; }
        public abstract class lastModifiedByID : BqlGuid.Field<lastModifiedByID> { }

        [PXDBLastModifiedByScreenID]
        public virtual String LastModifiedByScreenID { get; set; }
        public abstract class lastModifiedByScreenID : BqlString.Field<lastModifiedByScreenID> { }

        [PXDBLastModifiedDateTime]
        public virtual DateTime? LastModifiedDateTime { get; set; }
        public abstract class lastModifiedDateTime : BqlDateTime.Field<lastModifiedDateTime> { }

        [PXDBTimestamp]
        public virtual Byte[] tstamp { get; set; }
        public abstract class Tstamp : BqlByteArray.Field<Tstamp> { }

        [PXNote]
        public virtual Guid? NoteID { get; set; }
        public abstract class noteID : BqlGuid.Field<noteID> { }
        #endregion
    }
}
