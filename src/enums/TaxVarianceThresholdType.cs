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
    /// AP tax variance threshold evaluation type.
    /// </summary>
    public enum TaxVarianceThresholdType
    {
        /// <summary>
        /// Evaluate tax variance using amount thresholds only.
        /// </summary>
        Amount = 0,

        /// <summary>
        /// Evaluate tax variance using percentage thresholds only.
        /// </summary>
        Percentage = 1,

        /// <summary>
        /// Evaluate tax variance using both the amount and the percentage thresholds.
        /// </summary>
        AmountAndPercentage = 2,

        /// <summary>
        /// Evaluate tax variance using either the amount or the percentage threshold.
        /// </summary>
        AmountOrPercentage = 3,

    }
}
