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
    /// Nested tax-reconciliation response block. Returned whenever the request carried a
    /// Avalara.AvaTax.AccountServices.Models.Actions.TaxReconciliationModel.
    /// </summary>
    public class TaxReconciliationOutputModel
    {
        /// <summary>
        /// Tax collected at booking on the original transaction, echoed from the request.
        /// </summary>
        public Decimal? collectedTax { get; set; }

        /// <summary>
        /// Response-only tax the engine calculated for the reconciled transaction. Derived at
        /// response-build time; not persisted.
        /// </summary>
        public Decimal? calculatedTax { get; set; }

        /// <summary>
        /// Response-only final tax amount to remit, chosen per Avalara.AvaTax.AccountServices.Models.v2.TaxReconciliationOutputModel.finalTaxBasis.
        /// Derived at response-build time; not persisted.
        /// </summary>
        public Decimal? finalTaxToRemit { get; set; }

        /// <summary>
        /// The basis on which Avalara.AvaTax.AccountServices.Models.v2.TaxReconciliationOutputModel.finalTaxToRemit was chosen.
        /// </summary>
        public TaxBasis? finalTaxBasis { get; set; }

        /// <summary>
        /// The absolute difference between Avalara.AvaTax.AccountServices.Models.v2.TaxReconciliationOutputModel.calculatedTax and Avalara.AvaTax.AccountServices.Models.v2.TaxReconciliationOutputModel.collectedTax.
        /// </summary>
        public Decimal? taxVariance { get; set; }

        /// <summary>
        /// The original transaction date reported by the caller, echoed from the request. Reported and
        /// persisted only; does not affect calculation.
        /// </summary>
        public DateTime? originalTransactionDate { get; set; }

        /// <summary>
        /// Transaction code of the original transaction being reconciled, echoed from the request.
        /// </summary>
        public String originalTransactionCode { get; set; }

        /// <summary>
        /// Human-readable explanation of the variance-resolution decision.
        /// </summary>
        public String varianceResolutionReason { get; set; }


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
