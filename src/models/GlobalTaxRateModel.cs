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
    /// The tax rate model for data sourced from the AvaTaxGlobal database.
    /// </summary>
    public class GlobalTaxRateModel
    {
        /// <summary>
        /// The unique id of the rate.
        /// </summary>
        public Int32? taxRateId { get; set; }

        /// <summary>
        /// The tax rate.
        /// </summary>
        public Decimal? rate { get; set; }

        /// <summary>
        /// The id of the jurisdiction.
        /// </summary>
        public Int32? jurisdictionId { get; set; }

        /// <summary>
        /// The id of the tax region.
        /// </summary>
        public Int32? taxRegionId { get; set; }

        /// <summary>
        /// The date this rate starts to take effect.
        /// </summary>
        public DateTime? effDate { get; set; }

        /// <summary>
        /// The date this rate is no longer active.
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// The rate type.
        /// </summary>
        public String rateTypeId { get; set; }

        /// <summary>
        /// The tax type.
        /// </summary>
        public String taxTypeId { get; set; }

        /// <summary>
        /// The name of the tax.
        /// </summary>
        public String taxName { get; set; }

        /// <summary>
        /// The unit of basis.
        /// </summary>
        public Int64? unitOfBasisId { get; set; }

        /// <summary>
        /// The rate type tax type mapping id.
        /// </summary>
        public Int32? rateTypeTaxTypeMappingId { get; set; }

        /// <summary>
        /// The date this rate was created (UTC).
        /// </summary>
        public DateTime? createDate { get; set; }

        /// <summary>
        /// The source.
        /// </summary>
        public String source { get; set; }

        /// <summary>
        /// The currency code.
        /// </summary>
        public String currencyCode { get; set; }

        /// <summary>
        /// The unit of measure id.
        /// </summary>
        public Int32? uomId { get; set; }

        /// <summary>
        /// The date this rate was last modified (UTC).
        /// </summary>
        public DateTime? modifiedDate { get; set; }

        /// <summary>
        /// The country (ISO-2) of the tax region this rate belongs to. Not a column on TaxRate itself;
        /// projected via a join to TaxRegion so callers can scope results with $filter=Country eq 'CA'.
        /// AvaTaxGlobal is not Canada-only, so this is null only if the referenced tax region is missing.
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
