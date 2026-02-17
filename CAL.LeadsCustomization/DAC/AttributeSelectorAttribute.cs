using PX.Data;
using PX.Data.BQL;
using PX.Objects.CS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAL.LeadsCustomization.DAC
{

    public class AttributeSelectorAttribute : PXCustomSelectorAttribute
    {
        /// <summary>
        /// Holds the attribute ID to select from
        /// </summary>
        private string __attributeID { get; set; }

        /// <summary>
        /// Runs a selector of the attribute values based on the attribute ID passed in.
        /// </summary>
        /// <param name="attributeID">Name of attribute ID field</param>
        /// <param name="showValueId">Show the ValueID in the field rather than the Description.</param>
        public AttributeSelectorAttribute(string attributeID, bool showValueId = false) : base(
            typeof(
                Search<CSAttributeDetail.valueID,
                    Where<CSAttributeDetail.disabled.IsNotEqual<True>
                        .And<CSAttributeDetail.attributeID.IsEqual<@P.AsString>>>,
                    OrderBy<CSAttributeDetail.sortOrder.Asc>>),
            new Type[]
            {
                typeof(CSAttributeDetail.valueID),
                typeof(CSAttributeDetail.description),
            })
        {
            if (!showValueId)
                this.SubstituteKey = typeof(CSAttributeDetail.description);
            this.__attributeID = attributeID;
        }

        /// <summary>
        /// Gets the records for the current <seealso cref="__attributeID"/>
        /// </summary>
        /// <returns></returns>
        public IEnumerable GetRecords()
        {
            var cmd = this.GetSelect();

            PXView view = new PXView(_Graph, false, cmd);
            foreach (var rec in view.SelectMulti(__attributeID))
            {
                yield return rec;
            }
        }
    }

}
