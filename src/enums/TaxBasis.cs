using System;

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
    /// Indicates which tax figure was chosen as authoritative during tax
    ///  reconciliation (comparing the tax the customer collected against the tax
    ///  AvaTax recalculated). Numeric values must match the seed rows of the
    ///  dbo.TaxBasis lookup table in the AvaTaxAccount database.
    /// </summary>
    public enum TaxBasis
    {
        /// <summary>
        /// The collected tax was used as the final tax to remit.
        /// </summary>
        Collected = 0,

        /// <summary>
        /// The AvaTax-recalculated tax was used as the final tax to remit.
        /// </summary>
        Recalculated = 1,

        /// <summary>
        /// Collected and recalculated tax matched; no variance.
        /// </summary>
        NoVariance = 2,

    }
}
