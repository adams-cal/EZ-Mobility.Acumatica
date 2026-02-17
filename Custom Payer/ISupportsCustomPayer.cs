using System;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.SO;

using CALCustomPayer.DAC;

namespace CALCustomPayer
{
    /// <summary>
    /// Provides custom payer management support functions.
    /// </summary>
    public interface ISupportsCustomPayer
    {
        /// <summary>Current document master customer idedntifier.</summary>
        Int32? CustomerID
        { get; }

        /// <summary>Primary custom payers view.</summary>
        PXSelectBase<CALTPP_CustomPayerDetails> CustomPayer
        { get; }

        /// <summary>Graph instance for the document.</summary>
        PXGraph Graph
        { get; }
    }
}
