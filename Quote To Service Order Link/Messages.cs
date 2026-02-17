using PX.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAL.QuoteToServiceOrder
{
    public class Messages
    {
        [PXLocalizable]
        public class Exceptions
        {
            public const string PrimaryQuoteNotFound = "Unable to transfer items. Primary quote not found for this opportunity.";
            public const string ServiceOrderNotFound = "Unable to transfer items. Service order not found for this opportunity.";
            public const string NoNewQualifiedItems = "No new qualified items exist on this opportunity's primary quote [{0}].";
            public const string ItemNotFound = "Unable to transfer items. Inventory item [{0}] not found.";
        }
    }
}
