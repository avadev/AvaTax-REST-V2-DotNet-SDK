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
    /// The tax region jurisdiction model for data sourced from the AvaTaxGlobal database.
    /// </summary>
    public class GlobalTaxRegionJurisdictionModel
    {
        /// <summary>
        /// The id of the jurisdiction. Part of the composite key.
        /// </summary>
        public Int32? jurisdictionId { get; set; }

        /// <summary>
        /// The id of the tax region. Part of the composite key.
        /// </summary>
        public Int32? taxRegionId { get; set; }

        /// <summary>
        /// The date this tax region jurisdiction starts to take effect. Part of the composite key.
        /// </summary>
        public DateTime? effDate { get; set; }

        /// <summary>
        /// The date this tax region jurisdiction stops to take effect.
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// The signature code of this tax region jurisdiction relationship.
        /// </summary>
        public String signatureCode { get; set; }

        /// <summary>
        /// The report level of this tax region jurisdiction relationship.
        /// </summary>
        public Int32? reportLevel { get; set; }

        /// <summary>
        /// The date this tax region jurisdiction was created (UTC).
        /// </summary>
        public DateTime? createDate { get; set; }

        /// <summary>
        /// The date this tax region jurisdiction was last modified (UTC).
        /// </summary>
        public DateTime? modifiedDate { get; set; }

        /// <summary>
        /// The country (ISO-2) of the tax region this relationship belongs to. Not a column on
        /// TaxRegionJurisdiction itself; projected via a join to TaxRegion so callers can scope results
        /// with $filter=Country eq 'CA'. AvaTaxGlobal is not Canada-only, so this is null only if the
        /// referenced tax region is missing.
        /// </summary>
        public String country { get; set; }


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
