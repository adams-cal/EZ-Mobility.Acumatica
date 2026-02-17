using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;

namespace CALCustomPayer.Attributes
{
    /// <summary>
    /// Self-Pay payer attribute.
    /// </summary>
    [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
    [PXUIField(DisplayName = "Master Invoice", Enabled = false, IsReadOnly = true)]
    public sealed class SelfPayAttribute : PXBoolAttribute
    {
        /// <summary>
        /// Active customer selector attribute.
        /// </summary>
        public SelfPayAttribute()
        { }
    }
}
