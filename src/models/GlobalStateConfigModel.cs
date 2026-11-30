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
    /// A flattened model for State Config sourced from the AvaTaxGlobal database.
    /// </summary>
    public class GlobalStateConfigModel
    {
        /// <summary>
        /// Short name of the state/region. Part of the composite key.
        /// </summary>
        public String state { get; set; }

        /// <summary>
        /// The name of the state/region.
        /// </summary>
        public String stateName { get; set; }

        /// <summary>
        /// The country (ISO-2) the state/region belongs to. Part of the composite key.
        /// </summary>
        public String country { get; set; }

        /// <summary>
        /// The effective date of this configuration. Part of the composite key.
        /// </summary>
        public DateTime? effDate { get; set; }

        /// <summary>
        /// The end date of this configuration.
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// Whether the state/region has boundary data.
        /// </summary>
        public Boolean? hasBoundary { get; set; }

        /// <summary>
        /// The date this record was created (UTC).
        /// </summary>
        public DateTime? createDate { get; set; }

        /// <summary>
        /// The date this record was last modified (UTC).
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
