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
    /// Represents a bulk update response model.
    /// </summary>
    public class ItemBulkUpdateOutputModel
    {
        /// <summary>
        /// Number of items in the request. Successes are `total` minus the number of `failed` rows; updated
        /// items and items with nothing to change are both successes and are not listed.
        /// </summary>
        public Int32 total { get; set; }

        /// <summary>
        /// Only the items that failed, in request order. Empty when all succeeded. At most one row per item in the request.
        /// </summary>
        public List<ItemBulkUpdateErrorModel> failed { get; set; }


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
