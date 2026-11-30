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
    /// Represents an input model of a single item for tax code recommendation batches (both synchronous and asynchronous).
    /// </summary>
    public class ItemTaxcodeRecommendationBatchesInputModel
    {
        /// <summary>
        /// The primary key of an existing item within this company.
        /// Required when X-Avalara-Client is AVATAXUI (case-insensitive; only the portion before the first semicolon is evaluated);
        /// optional and ignored for all other callers. When provided by an AVATAXUI caller, the recommendation is persisted against the item.
        /// </summary>
        public Int64? itemId { get; set; }

        /// <summary>
        /// A brief description of the item.
        /// </summary>
        public String description { get; set; }

        /// <summary>
        /// The category of the item.
        /// For example: "Home > Kitchen > Mugs"
        /// </summary>
        public String category { get; set; }

        /// <summary>
        /// The type of item. (optional)
        /// Examples: "Physical", "Digital", "Service", "Freight"
        /// </summary>
        public String itemType { get; set; }

        /// <summary>
        /// The Universal Product Code (UPC) associated with the item. (optional)
        /// </summary>
        public String upc { get; set; }

        /// <summary>
        /// A summary or detailed description of the item. (optional)
        /// </summary>
        public String summary { get; set; }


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
