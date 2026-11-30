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
    /// Nested tax-reconciliation input block. Presence of this node signals that the transaction
    /// should be reconciled against a previously collected tax amount.
    /// </summary>
    public class TaxReconciliationModel
    {
        /// <summary>
        /// Tax collected at booking on the original transaction, in the transaction currency.
        /// Required whenever this block is present.
        /// </summary>
        public Decimal collectedTax { get; set; }

        /// <summary>
        /// The original transaction date reported by the caller. Reported and persisted only; does not
        /// affect calculation.
        /// </summary>
        public DateTime? originalTransactionDate { get; set; }

        /// <summary>
        /// Transaction code of the original transaction being reconciled.
        /// </summary>
        public String originalTransactionCode { get; set; }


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
