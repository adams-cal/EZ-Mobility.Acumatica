// Decompiled with JetBrains decompiler
// Type: IGLMQuickProcess.IGLMMessages
// Assembly: IGLMQuickProcess, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Common;

namespace CALQuickProcess
{
    [PXLocalizable]
    public static class Messages
    {
        /// <summary>
        /// Error messages.
        /// </summary>
        [PXLocalizable]
        public static class Exceptions
        {
            /// <summary>Contact is linked to another business account.</summary>
            public const String ContactIsLinkedToAnotherBussinessAccount = "Contact linked to another business account.";
            public const String OpenEmployeeBoardInvalidStatus = "This action is invalid for the current service order status.";
            public const String NoServicesToSchedule = "Current document does not have services to schedule.";
            public const String FieldCannotBeEmptyWithValue = "{0} cannot be empty.";
            public const String BusinessAccountAlreadyExists = "Business Account already exists";
        }

        /// <summary>
        /// UI field display names.
        /// </summary>
        public static class Fields
        {
            /// <summary>Quick process button caption.</summary>
            public const String QuickProcess = "Quick Process";
        }
    }
}
