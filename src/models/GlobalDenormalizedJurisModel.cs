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
    /// Represents a single legal taxing jurisdiction within a specific tax region, sourced from the
    /// AvaTaxGlobal database.
    /// </summary>
    public class GlobalDenormalizedJurisModel
    {
        /// <summary>
        /// The jurisdiction's id.
        /// </summary>
        public Int32? jurisdictionId { get; set; }

        /// <summary>
        /// The jurisdiction's code.
        /// </summary>
        public String jurisdictionCode { get; set; }

        /// <summary>
        /// The jurisdiction's type, for example `CNT`, `STA`, `CTY` or `CIT`.
        /// </summary>
        public String jurisdictionTypeId { get; set; }

        /// <summary>
        /// The jurisdiction's full name.
        /// </summary>
        public String longName { get; set; }

        /// <summary>
        /// The jurisdiction's abbreviated name.
        /// </summary>
        public String shortName { get; set; }

        /// <summary>
        /// Name or ISO 3166 code identifying the country of this jurisdiction.
        /// </summary>
        public String country { get; set; }

        /// <summary>
        /// Name or ISO 3166 code identifying the region within the country.
        /// </summary>
        public String state { get; set; }

        /// <summary>
        /// The name of the county.
        /// </summary>
        public String county { get; set; }

        /// <summary>
        /// The name of the city.
        /// </summary>
        public String city { get; set; }

        /// <summary>
        /// The date the jurisdiction starts to take effect within the tax region.
        /// </summary>
        public DateTime? effDate { get; set; }

        /// <summary>
        /// The date the jurisdiction stops to take effect within the tax region.
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// The signature code of the jurisdiction within the tax region.
        /// </summary>
        public String signatureCode { get; set; }

        /// <summary>
        /// The level at which this jurisdiction is reported within the tax region.
        /// </summary>
        public Int32? reportLevel { get; set; }

        /// <summary>
        /// The date this jurisdiction was created (UTC).
        /// </summary>
        public DateTime? createDate { get; set; }

        /// <summary>
        /// The date this jurisdiction was last modified (UTC).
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
