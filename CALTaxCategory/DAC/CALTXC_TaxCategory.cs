// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.DAC.IGLMTaxCategoryExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.TX;

namespace CALTaxCategory.DAC
{
    [PXTable(typeof(TaxCategory.taxCategoryID), IsOptional = true)]
    [Serializable]
    public class CALTXC_TaxCategory : PXCacheExtension<TaxCategory>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        [PXDBString(TaxCategory.taxCategoryID.Length, IsUnicode = true)]
        [PXUIField(DisplayName = "Alternate Tax Category ID")]
        [PXSelector(typeof(
            SelectFrom<TaxCategory>.
            Where<TaxCategory.taxCategoryID.IsNotEqual<TaxCategory.taxCategoryID.FromCurrent>>.
            SearchFor<TaxCategory.taxCategoryID>
        ))]
        public String AlternateTaxCategoryID { get; set; }
        public abstract class alternateTaxCategoryID : BqlString.Field<alternateTaxCategoryID> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public virtual Byte[] Tstamp { get; set; }
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }
        #endregion
    }
}
