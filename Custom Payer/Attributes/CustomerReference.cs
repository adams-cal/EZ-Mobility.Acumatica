using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.ReferentialIntegrity.Attributes;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;

using CALCustomPayer.DAC;

namespace CALCustomPayer.Attributes
{
    /// <summary>
    /// Customer identifier referential integrity check attribute.
    /// </summary>
    public sealed class CustomerReference : PXForeignReferenceAttribute
    {
        /// <summary>
        /// Customer identifier referential integrity check attribute.
        /// </summary>
        public CustomerReference() :
            base(typeof(Field<CALTPP_CustomPayerDetails.bAccountID>.IsRelatedTo<BAccount.bAccountID>))
        { }
    }
}
