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
    /// A failed row of a `BulkUpdateItems` call.
    /// </summary>
    public class ItemBulkUpdateErrorModel
    {
        /// <summary>
        /// 0-based position of the item in the `items` array.
        /// </summary>
        public Int32? rowIndex { get; set; }

        /// <summary>
        /// The request value, or the resolved id when the item was found by `itemCode`. Omitted when not known.
        /// </summary>
        public Int64? itemId { get; set; }

        /// <summary>
        /// The request value, or the resolved code when the item was found by `itemId`. Omitted when not known.
        /// </summary>
        public String itemCode { get; set; }

        /// <summary>
        /// Error messages for the row.
        /// </summary>
        public List<String> errors { get; set; }

        /// <summary>
        /// Code of the first error for the row. Known values include `EntityNotFoundError`, `ValueRequiredError`,
        /// `InvalidTaxCodeRecommendationStatusUpdate` and `InvalidTaxCodeIdInRecommendationStatusUpdate`.
        /// New values may be added at any time, so clients must handle values they do not recognize.
        /// </summary>
        public String errorCode { get; set; }

        /// <summary>
        /// Human-readable detail: the first error message for the row.
        /// </summary>
        public String detail { get; set; }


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
