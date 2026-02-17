using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.TX;

using CALCustomPayer.DAC;

using static CALCustomPayer.Constants;

namespace CALCustomPayer.Attributes
{
    /// <summary>
    /// Custom payer authorization line tax category attribute.
    /// </summary>
    [PXDBString(TaxCategory.taxCategoryID.Length, IsUnicode = true)]
    [PXUIField(DisplayName = Messages.Fields.TaxCategory, Visibility = PXUIVisibility.SelectorVisible)]
    [PXRestrictor(
        typeof(Where<TaxCategory.active, Equal<True>>),
        Messages.Exceptions.TaxCategoryInvalidStatus
    )]
    [PXSelector(typeof(Search<TaxCategory.taxCategoryID>),
        typeof(TaxCategory.descr), typeof(TaxCategory.exempt), typeof(TaxCategory.active)
    )]
    public sealed class TaxCategoryAttribute : PXEntityAttribute
    {
        /// <summary>
        /// Custom payer authorization line tax category attribute.
        /// </summary>
        public TaxCategoryAttribute()
        {
            this.DisplayName = Messages.Fields.TaxCategory;
        }
    }
}
