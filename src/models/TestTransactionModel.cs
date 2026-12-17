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
    /// Request body for the `POST /api/v2/transactions/testrules` endpoint.
    ///  
    /// Wraps a standard `CreateTransactionModel` with test settings used to, for example,
    /// control which rules are evaluated, and an opt-in flag that allows the caller to submit an
    /// Invoice document type. By default the endpoint refuses Invoice types because test transactions
    /// must never persist to the document store.
    /// </summary>
    public class TestTransactionModel
    {
        /// <summary>
        /// 
        /// </summary>
        public CreateTransactionModel createTransactionModel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public RuleTestSettingsModel ruleTestSettings { get; set; }

        /// <summary>
        /// Whether to allow the caller to submit an Invoice document type. When `false`
        /// (the default), the endpoint returns 400 BadRequest if any Invoice variant is supplied.
        /// When `true`, the endpoint converts the Invoice type to its corresponding
        /// Order type before calculation and adds an informational warning to the response.
        /// </summary>
        public Boolean? allowInvoice { get; set; }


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
