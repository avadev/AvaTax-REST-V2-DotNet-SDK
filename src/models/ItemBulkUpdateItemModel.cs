using System;
using System.Collections.Generic;
using Newtonsoft.Json;

/*
 * AvaTax API Client Library
 *
 * (c) 2004-2023 Avalara, Inc.
 *
 * For the full copyright and license information, please view the LICENSE
 * file that was distributed with this source code.
 *
 * @author Jonathan Wenger <jonathan.wenger@avalara.com>
 * @author Sachin Baijal <sachin.baijal@avalara.com>
 * Swagger name: AvaTaxClient
 */

namespace Avalara.AvaTax.RestClient
{
    /// <summary>
    /// A partial item. `itemId` or `itemCode` identifies the item, and at least one of the other fields
    /// must be supplied with a value; an item with identity only (status only) is a failed row. Omitted, null or
    /// empty fields are left unchanged, so a field cannot be cleared. Any other field in the object (for example
    /// `classifications`, `parameters`, `customParameters`, `properties` or an unknown field) is ignored.
    /// </summary>
    public class ItemBulkUpdateItemModel
    {
        /// <summary>
        /// The ID of the existing item to update. Either `itemId` or `itemCode` is required; 0 or omitted
        /// means not provided. When both are sent the lookup is by `itemId` and `itemCode` must match the stored code.
        /// </summary>
        public Int64? itemId { get; set; }

        /// <summary>
        /// The code of the existing item to update, used when `itemId` is not sent. When both are sent it must
        /// match the stored code; this endpoint never renames an item.
        /// </summary>
        public String itemCode { get; set; }

        /// <summary>
        /// Description of the item. Omitted, null or empty leaves the stored value unchanged.
        /// </summary>
        public String description { get; set; }

        /// <summary>
        /// Tax code to set. Must be valid for the company. Also keeps the Avalara-system classification of the item
        /// in step, as UpdateItem does. With a recommendation status flag set, the item needs `taxCode` or
        /// `taxCodeId`; a tax code already stored on the item is not enough.
        /// </summary>
        public String taxCode { get; set; }

        /// <summary>
        /// ID of the tax code to set, as an alternative to `taxCode`. Must be valid for the company; 0 or omitted
        /// means not provided. When both are sent they must name the same tax code. Counts as the tax code a
        /// recommendation status flag needs.
        /// </summary>
        public Int32? taxCodeId { get; set; }

        /// <summary>
        /// Item type.
        /// </summary>
        public String itemType { get; set; }

        /// <summary>
        /// Item group.
        /// </summary>
        public String itemGroup { get; set; }

        /// <summary>
        /// Category of the item (e.g., "Home > Kitchen > Mugs").
        /// </summary>
        public String category { get; set; }

        /// <summary>
        /// Source of the item.
        /// </summary>
        public String source { get; set; }

        /// <summary>
        /// Identifier of the item in the source system.
        /// </summary>
        public String sourceEntityId { get; set; }


        /// <summary>
        /// Convert this object to a JSON string of itself
        /// </summary>
        /// <returns>A JSON string of this object</returns>
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings() { Formatting = Formatting.Indented });
        }
    }
}
