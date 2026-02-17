using System;

using PX.Common;

namespace CALTaxCategory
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
        public static class Exceptions
        {
            /// <summary>Inactive tax category selected.</summary>
            public const String InactiveTaxCategoryWithValue = "Tax catogory '{0}' is inactive.";
        }

        /// <summary>
        /// UI field display names.
        /// </summary>
        public static class Fields
        {
            /// <summary>Prescription Provided checkbox field caption.</summary>
            public const String PrescriptionProvided = "Prescription Provided";
        }
    }
}
