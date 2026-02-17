using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CM;
using PX.Objects.SO;

using CALCustomPayer.DAC;

using static CALCustomPayer.Constants;

namespace CALCustomPayer.Attributes
{
    /// <summary>
    /// Custom payer amount attribute.
    /// </summary>
    [PXDBCurrency(typeof(SOOrder.curyInfoID), typeof(CALTPP_CustomPayerDetails.amount))]
    [PXDefault(TypeCode.Decimal, DecimalZero.String)]
    [PXUIVerify(typeof(Where<CALTPP_CustomPayerDetails.amount.FromCurrent.IsGreaterEqual<DecimalZero>>),
        PXErrorLevel.Error,
        Messages.Exceptions.CustomPayerAmountInvalid,
        CheckOnInserted = false
    )]
    public sealed class PayerAmountAttribute : PXEntityAttribute
    {
        /// <summary>
        /// Custom payer amount attribute.
        /// </summary>
        public PayerAmountAttribute()
        {
            this.DisplayName = "Payer Account";
        }
    }
}
