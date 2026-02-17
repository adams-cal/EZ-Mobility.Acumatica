using System;

using PX.Common;

namespace CALCustomPayer
{
    /// <summary>
    /// Application message constants.
    /// </summary>
    [PXLocalizable]
    public static class Messages
    {
        /// <summary>
        /// Error messages.
        /// </summary>
        [PXLocalizable]
        public static class Exceptions
        {
            /// <summary>Total custom payer amount exceeds document total.</summary>
            public const String CustomPayerTotalExceeded = "Total amount for 3rd party payer(s) exceeds document total.";
            /// <summary>Total custom payer amount exceeds document total {0}.</summary>
            public const String CustomPayerTotalExceededWithValue = "Total amount for 3rd party payer(s) exceeds document total of {0:N2}.";
            /// <summary>Invalid custom payer amount.</summary>
            public const String CustomPayerAmountInvalid = "Invalid amount.";
            /// <summary>Selected in setup GL account is inactive.</summary>
            public const String GLAccountIsInactive = "Selected GL account is inactive.";
            /// <summary>Selected in setup tax category is inactive.</summary>
            public const String TaxCategoryIsInactive = "Selected tax category  is inactive.";
            /// <summary>Incomplete custom payer setup.</summary>
            public const String CustomPayerSetupIncompleteAccount = "Sales Orders Preferences' 3rd Party Payer setup is incomplete. {0} is not provided.";
            /// <summary>Invalid customer status.</summary>
            public const String CustomerInvalidStatusWithValue = "The customer status is '{0}'";
            /// <summary>Invalid tax category status.</summary>
            public const String TaxCategoryInvalidStatus = "The tax categor is not active.";
            /// <summary>Invalid payer table type was passed in. Parameter 1 = nameof(SyncCustomPayerDetail), Parameter 2 = typeof(TTable).FullName</summary>
            public const string InvalidPayerType = "Invalid data passed to {0} method. The type {1} is not supported.";
            /// <summary>Critical failure updating payer details</summary>
            public const string UpdatePayerCriticalFailure = "Critical Failure! Unable to update payer details.";
        }

        /// <summary>
        /// UI field display names.
        /// </summary>
        public static class Fields
        {
            /// <summary>3rd party payer checkbox caption.</summary>
            public const String CustomPayerCheckbox = "3rd Party Payer";
            /// <summary>3rd party payer clearing account field caption.</summary>
            public const String ClearAccount = "Clearing Account";
            /// <summary>3rd party payer clearing sub account field caption.</summary>
            public const String ClearSubAccount = "Sub Account";
            /// <summary>3rd party payer tax category field caption.</summary>
            public const String TaxCategory = "Tax Category";
        }

        /// <summary>
        /// Various data value constants.
        /// </summary>
        public static class Data
        {
            /// <summary>Description for custom payer offset transaction line on the master AR invoice.</summary>
            public const String CustomPayerAuthTransactionDescriptionWithName = "Less authorization from {0}";
            /// <summary>Related invoice description for 3rd party payer invoice.</summary>
            public const String CustomPayerInvoiceDescription = "3rd party payer invoice";
            /// <summary>Related invoice description for 3rd party payer's source invoice.</summary>
            public const String CustomPayerSourceInvoiceDescription = "Master/Source invoice";
            /// <summary>Custom payer invoice transaction line desccription.</summary>
            public const String CustomPayerOwnTransactionDescriptionWithValue = "{0} order {1} payment.";
        }

        /// <summary>
        /// Cache-related object constants.
        /// </summary>
        public static class Cache
        {
            /// <summary>View display name constant.</summary>
            public const String ViewCustomPayer = "Custom Payers";
            /// <summary>View display name constant.</summary>
            public const String ViewCustomPayerMaster = "Custom Payers' Master";
            /// <summary>View display name constant.</summary>
            public const String ViewCustomPayerChild = "Custom Payers";
            /// <summary>View display name constant.</summary>
            public const String ViewCustomPayerRelations = "Custom Payer Relations";
            /// <summary><see cref="T:CALCustomPayer.DAC.CALTPP_CustomPayerDetails"/> table display name constant.</summary>
            public const String TableCustomPayerDetail = "Custom Payer Detail";
            /// <summary><see cref="T:CALCustomPayer.DAC.CALTPP_SOSetup"/> table display name constant.</summary>
            public const String TableCustomPayerSetup = "3rd Party Payer Setup";
        }
    }
}
