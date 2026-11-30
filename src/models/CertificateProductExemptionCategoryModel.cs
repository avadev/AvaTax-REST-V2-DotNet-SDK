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
    /// A product exemption category groups the tax codes an exemption certificate can be limited to.
    /// A certificate limited to one or more categories is only exempt for transaction lines whose tax
    /// code belongs to one of those categories.
    ///  
    /// Categories are configured in the exemption certificate management portal and are identified by name.
    /// The full list can be obtained by calling the `ListCertificateProductExemptionCategories` API.
    ///  
    /// When creating or updating a certificate, only `name` is used; `taxCodes` is ignored.
    /// </summary>
    public class CertificateProductExemptionCategoryModel
    {
        /// <summary>
        /// The name of the product exemption category. Names are matched exactly.
        /// </summary>
        public String name { get; set; }

        /// <summary>
        /// The tax codes covered by this product exemption category. Ignored when creating or updating a certificate.
        /// </summary>
        public List<CertificateProductExemptionTaxCodeModel> taxCodes { get; set; }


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
