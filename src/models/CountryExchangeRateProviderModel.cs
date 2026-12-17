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
    /// The system-default exchange-rate provider assigned to a country.
    /// </summary>
    public class CountryExchangeRateProviderModel
    {
        /// <summary>
        /// The provider code, for example BOC or SNB.
        /// </summary>
        public String providerCode { get; set; }

        /// <summary>
        /// The provider display name.
        /// </summary>
        public String providerName { get; set; }

        /// <summary>
        /// The assigned rate refresh frequency.
        /// </summary>
        public String frequency { get; set; }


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
