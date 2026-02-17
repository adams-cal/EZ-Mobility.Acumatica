using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.AR;
using PX.Objects.CR;

using static CALCustomPayer.Constants;

namespace CALCustomPayer.Attributes
{
    /// <summary>
    /// Active customer selector attribute.
    /// </summary>
    [CustomerOrOrganizationRestrictor]
    [PXRestrictor(typeof(
        Where<
            Customer.status, IsNull,
            Or<Customer.status, Equal<CustomerStatus.active>,
            Or<Customer.status, Equal<CustomerStatusCalCreditHold>,
            Or<Customer.status, Equal<CustomerStatus.oneTime>>>>>
        ),
        Messages.Exceptions.CustomerInvalidStatusWithValue,
        typeof(Customer.status)
    )]
    [CustomerReference]
    [PXDefault]
    public sealed class CustomerActiveAttribute : CustomerAttribute
    {
        /// <summary>
        /// Active customer selector attribute.
        /// </summary>
        public CustomerActiveAttribute() :
            base(typeof(Search<BAccountR.bAccountID>),
                typeof(Customer.acctCD), typeof(Customer.acctName), typeof(Customer.status), typeof(Address.addressLine1), typeof(Address.city), typeof(Address.state))
        {
            this.DisplayName = "Payer Account";
            this.Visibility = PXUIVisibility.SelectorVisible;
            this.DescriptionField = typeof(Customer.acctName);
            this.Filterable = true;
            this.ValidateValue = true;
            this.Required = true;
        }
    }
}
