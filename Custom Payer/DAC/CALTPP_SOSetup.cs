using System;

using PX.Data;
using PX.Data.ReferentialIntegrity.Attributes;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.GL;
using PX.Objects.SO;
using PX.Objects.TX;

namespace CALCustomPayer.DAC
{
    /// <summary>
    /// Sales Order Preferences extensions for 3rd party payer support.
    /// </summary>
    [PXTable(IsOptional = true)]
    [PXCacheName(Messages.Cache.TableCustomPayerSetup)]
    [Serializable]
    public class CALTPP_SOSetup : PXCacheExtension<SOSetup>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>Foreign key definitions.</summary>
        public static class FK
        {
            /// <summary>Locates GL account.</summary>
            public class Account : PX.Objects.GL.Account.PK.ForeignKeyOf<CALTPP_SOSetup>.By<clearAcctID> { }
            /// <summary>Locates GL sub-account.</summary>
            public class SubAccount : PX.Objects.GL.Sub.PK.ForeignKeyOf<CALTPP_SOSetup>.By<clearSubID> { }
            /// <summary>Locates tax category.</summary>
            public class TaxCategory : PX.Objects.TX.TaxCategory.PK.ForeignKeyOf<CALTPP_CustomPayerDetails>.By<taxCategoryID> { }
        }

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>Authorization transaction GL account.</summary>
        [Account(DisplayName = Messages.Fields.ClearAccount, Visibility = PXUIVisibility.SelectorVisible, DescriptionField = typeof(Account.description), AvoidControlAccounts = true)]
        public virtual Int32? ClearAcctID { get; set; }
        /// <summary>Authorization transaction GL account.</summary>
        public abstract class clearAcctID : BqlInt.Field<clearAcctID> { }

        /// <summary>Authorization transaction GL sub-account.</summary>
        [SubAccount(typeof(clearAcctID), DisplayName = Messages.Fields.ClearSubAccount, DescriptionField = typeof(Sub.description))]
        public virtual Int32? ClearSubID { get; set; }
        /// <summary>Authorization transaction GL sub-account.</summary>
        public abstract class clearSubID : BqlInt.Field<clearSubID> { }

        /// <summary>Authorization transaction tax category identifier.</summary>
        [Attributes.TaxCategory]
        public virtual String TaxCategoryID { get; set; }
        /// <summary>Authorization transaction tax category identifier.</summary>
        public abstract class taxCategoryID : BqlString.Field<taxCategoryID> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public virtual Byte[] tstamp { get; set; }
        public abstract class Tstamp : BqlByteArray.Field<Tstamp> { }
        #endregion
    }
}
