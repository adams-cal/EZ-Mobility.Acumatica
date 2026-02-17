using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CR;
using PX.Objects.SO;

namespace CALCustomPayer.Attributes
{
    /// <summary>
    /// Customer selector restrictor attribute.
    /// </summary>
    public sealed class CustomerOrOrganizationRestrictorAttribute : PXRestrictorAttribute
    {
        /// <summary>
        /// Customer selector restrictor attribute.
        /// </summary>
        public CustomerOrOrganizationRestrictorAttribute() :
            base(
                typeof(Where<Customer.type, IsNotNull,
                    Or<BAccountR.type, In3<BAccountType.branchType, BAccountType.organizationType>>>),
                PX.Objects.AR.Messages.CustomerOrOrganization)
        { }

        /// <summary>
        /// Customer selector restrictor attribute.
        /// </summary>
        /// <param name="shipmentTypeField">Shipment type field.</param>
        public CustomerOrOrganizationRestrictorAttribute( Type shipmentTypeField )
            : base(BqlTemplate.OfCondition<
                    Where<Current<BqlPlaceholder.A>, NotEqual<SOShipmentType.transfer>,
                            And<Customer.type, IsNotNull,
                        Or<Current<BqlPlaceholder.A>, Equal<SOShipmentType.transfer>,
                            And<Where<BAccountR.type, In3<BAccountType.branchType, BAccountType.organizationType>,
                            Or<BAccountR.isBranch, Equal<True>>>>>>>>
                    .Replace<BqlPlaceholder.A>(shipmentTypeField)
                    .ToType(),
                PX.Objects.AR.Messages.CustomerOrOrganizationDependingOnShipmentType)
        { }
    }
}
