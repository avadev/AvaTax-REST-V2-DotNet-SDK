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
    /// The tax region model for data sourced from the AvaTaxGlobal database.
    /// </summary>
    public class GlobalTaxRegionModel
    {
        /// <summary>
        /// The id of the tax region.
        /// </summary>
        public Int32? taxRegionId { get; set; }

        /// <summary>
        /// Name or ISO 3166 code identifying the country of this tax region.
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
        /// The name of the tax region.
        /// </summary>
        public String taxRegionName { get; set; }

        /// <summary>
        /// The tax region signature code.
        /// </summary>
        public String taxRegionSignatureCode { get; set; }

        /// <summary>
        /// The date this tax region starts to take effect.
        /// </summary>
        public DateTime? effDate { get; set; }

        /// <summary>
        /// The date this tax region stops to take effect.
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// The date this tax region was created (UTC).
        /// </summary>
        public DateTime? createDate { get; set; }

        /// <summary>
        /// List of jurisdictions associated with this tax region. Only populated when
        /// `$include=Jurisdictions` is requested.
        /// </summary>
        public List<GlobalDenormalizedJurisModel> jurisdictions { get; set; }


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
