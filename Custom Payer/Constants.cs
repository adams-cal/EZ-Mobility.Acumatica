using System;

using PX.Data.BQL;

namespace CALCustomPayer
{
    public class Constants
    {
        /// <summary>
        /// Decimal zero BQL constant.
        /// </summary>
        public class DecimalZero : BqlDecimal.Constant<DecimalZero>
        {
            /// <summary>Constant value.</summary>
            public const Decimal Constant = 0M;
            /// <summary>Constant value string.</summary>
            public const String String = "0.0";
            /// <summary>Decimal zero BQL constant.</summary>
            public DecimalZero() : base(Constant) { }
            /// <summary>Returns constant value.</summary>
            public static Decimal GetValue() => Constant;
        }

        /// <summary>
        /// CAL customer status (Credit Hold).
        /// </summary>
        public class CustomerStatusCalCreditHold : BqlString.Constant<CustomerStatusCalCreditHold>
        {
            /// <summary>Constant value.</summary>
            public const String Constant = "Z";
            /// <summary>CAL customer status (Credit Hold).</summary>
            public CustomerStatusCalCreditHold() : base(Constant) { }
            /// <summary>Returns constant value.</summary>
            public static String GetValue() => Constant;
        }
    }
}
