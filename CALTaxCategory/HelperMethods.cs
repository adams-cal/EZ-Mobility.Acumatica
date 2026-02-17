// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.Descriptor.IGLMHelperMethods
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;
using System.Linq;

using PX.Common;
using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.FS;
using PX.Objects.IN;
using PX.Objects.SO;
using PX.Objects.TX;

using CALTaxCategory.DAC;

namespace CALTaxCategory
{
    /// <summary>
    /// Static helper and extension methods.
    /// </summary>
    internal static class HelperMethods
    {
        /// <summary>
        /// Retrieves item's alternate category identifier.
        /// <para>When an alternate tax category is not found or set, the item's assigned tax category identifier will be returned instead.</para>
        /// </summary>
        /// <param name="graph">Current graph instance.</param>
        /// <param name="inventoryID">Inventory item identifier.</param>
        public static String GetAltTaxCategoryID( PXGraph graph, Int32? inventoryID )
        {
            var view =
                (PXResult<InventoryItem, TaxCategory>)
                SelectFrom<InventoryItem>.
                InnerJoin<TaxCategory>.
                    On<InventoryItem.taxCategoryID.IsEqual<TaxCategory.taxCategoryID>>.
                Where<InventoryItem.inventoryID.IsEqual<@P.AsInt>>.
                View
                .Select(graph, inventoryID)
            ;
            if ( view is null )
                return null;

            var item = (InventoryItem)view;
            var category = (TaxCategory)view;
            var taxCatID = category.GetExtension<CALTXC_TaxCategory>().AlternateTaxCategoryID ?? item.TaxCategoryID;

            return taxCatID;
        }

        /// <summary>
        /// Retrieves inventory item's default tax category identifier.
        /// </summary>
        /// <param name="graph">Current graph instance.</param>
        /// <param name="inventoryID">Inventory item identifier.</param>
        public static String GetTaxCategoryID( PXGraph graph, Int32? inventoryID )
            =>
                SelectFrom<InventoryItem>.
                Where<InventoryItem.inventoryID.IsEqual<@P.AsInt>>.
                View
                .SelectSingleBound(graph, null, inventoryID)
                .TopFirst?.TaxCategoryID
            ;

        /// <summary>
        /// Checks whether a string value matches any of those specified.
        /// <para>Match is case-sensitive.</para>
        /// </summary>
        /// <param name="this">String value.</param>
        /// <param name="values">Collection of possible values to check against. Elements may include <see langword="null"/> and empty string.</param>
        public static Boolean IsIn( this String @this, params String[] values )
            => values.Length == 0 || values.Any(v => v == @this);

        /// <summary>
        /// Checks whether an enum value matches any of those specified.
        /// </summary>
        /// <param name="this">Enumeration value.</param>
        /// <param name="values">Collection of possible values to check against.</param>
        public static Boolean IsIn<TEnum>( this TEnum @this, params TEnum[] values )
            where TEnum : Enum
            => values.Length == 0 || values.Any(v => Equals(v, @this));
    }
}
