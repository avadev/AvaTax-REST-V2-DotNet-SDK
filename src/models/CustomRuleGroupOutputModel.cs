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
    /// A Rule Group groups custom rules and determines the order in which they execute.
    /// Groups execute in ascending position order; every company also has a virtual default group
    /// (ID 0) which contains all rules that are not assigned to a group.
    /// </summary>
    public class CustomRuleGroupOutputModel
    {
        /// <summary>
        /// Unique integer ID for this group. The default group has ID 0.
        /// </summary>
        public Int32? id { get; set; }

        /// <summary>
        /// The ID of the company this group belongs to.
        /// </summary>
        public Int32? companyId { get; set; }

        /// <summary>
        /// The name of the group. Unique within a company.
        /// </summary>
        public String name { get; set; }

        /// <summary>
        /// The 1-based position of this group in the company's group execution order.
        /// Use the group order endpoint to change it.
        /// </summary>
        public Int32? position { get; set; }

        /// <summary>
        /// Whether this is the default group. The default group cannot be edited or deleted.
        /// </summary>
        public Boolean? isDefault { get; set; }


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
