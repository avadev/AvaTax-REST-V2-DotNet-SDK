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
    /// One recommended tax code (code, level, and Indix description) for bulk tax code recommendation responses.
    /// </summary>
    public class ItemTaxcodeRecommendationBaseBatchOutputModel
    {
        /// <summary>
        /// Recommended TaxCode
        /// </summary>
        public String taxCode { get; set; }

        /// <summary>
        /// Confidence level of the recommendation (H/M/L)
        /// </summary>
        public String level { get; set; }

        /// <summary>
        /// Recommended TaxCode description (from Indix)
        /// </summary>
        public String taxCodeDescription { get; set; }

        /// <summary>
        /// Data quality label. Returned only to certain clients, with the same value as the item-level dqLabel.
        /// </summary>
        public String dqLabel { get; set; }

        /// <summary>
        /// Data quality issues. Returned only to certain clients, with the same values as the item-level dqIssues.
        /// </summary>
        public List<DataQualityIssueModel> dqIssues { get; set; }

        /// <summary>
        /// When this recommendation response was generated.
        /// Returned only to certain clients, with the same value as the item-level modifiedDate.
        /// </summary>
        public DateTime? modifiedDate { get; set; }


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
