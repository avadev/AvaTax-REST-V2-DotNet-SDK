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
    /// AP Config Setting Response Model
    /// </summary>
    public class APConfigSettingSuccessResponseModel
    {
        /// <summary>
        /// The Rule Id
        /// </summary>
        public Int64? ruleId { get; set; }

        /// <summary>
        /// CompanyId to which the rule belongs
        /// </summary>
        public Int32? companyId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public TaxProfileMetaDataModel meta { get; set; }

        /// <summary>
        /// The Amount Threshold To Ignore Transaction
        /// Stored, but ignored for non-US rules.
        /// </summary>
        public Decimal? amount { get; set; }

        /// <summary>
        /// The Amount Threshold To Mark Transaction For Manual Review
        /// Stored, but ignored for non-US rules.
        /// </summary>
        public Decimal? amountToMarkForReview { get; set; }

        /// <summary>
        /// Ignore threshold when Vendor Charged Tax is zero
        /// Stored, but ignored for non-US rules.
        /// </summary>
        public Boolean? ignoreThresholdWhenVCTZero { get; set; }

        /// <summary>
        /// The Variance For Ignore
        /// </summary>
        public Decimal? varianceForIgnore { get; set; }

        /// <summary>
        /// The Variance For Accrue
        /// </summary>
        public Decimal? varianceForAccrue { get; set; }

        /// <summary>
        /// The Variance Percent
        /// Stored, but ignored for non-US rules.
        /// </summary>
        public Decimal? variancePercent { get; set; }

        /// <summary>
        /// The Ap Config Tolerance Type
        /// BATCH or REALTIME
        /// </summary>
        public ApConfigToleranceType? apConfigToleranceType { get; set; }

        /// <summary>
        /// How the variance is compared with the thresholds: Amount (default), Percentage,
        /// AmountAndPercentage (a step applies when the variance is within both its amount and percentage limits)
        /// or AmountOrPercentage (a step applies when the variance is within either limit). The percentage is the
        /// variance as a percentage of the calculated tax. For the last two types, each step that is set needs both its
        /// amount and its percentage.
        /// </summary>
        public TaxVarianceThresholdType? taxVarianceThresholdType { get; set; }

        /// <summary>
        /// Pay Billed Do Not Accrue
        /// </summary>
        public Decimal? payAsBilledNoAccrual { get; set; }

        /// <summary>
        /// Pay Billed Do Not Accrue Percent
        /// </summary>
        public Decimal? payAsBilledNoAccrualPercent { get; set; }

        /// <summary>
        /// Pay Billed Accrue
        /// </summary>
        public Decimal? payAsBilledAccrueUndercharge { get; set; }

        /// <summary>
        /// Pay Billed Accrue Percent
        /// </summary>
        public Decimal? payAsBilledAccrueUnderchargePercent { get; set; }

        /// <summary>
        /// ShortPay Items UnderCharge
        /// </summary>
        public Decimal? shortPayItemsAccrueUndercharge { get; set; }

        /// <summary>
        /// ShortPay Items UnderCharge Percent
        /// </summary>
        public Decimal? shortPayItemsAccrueUnderchargePercent { get; set; }

        /// <summary>
        /// Review UnderCharge
        /// </summary>
        public Decimal? markForReviewUndercharge { get; set; }

        /// <summary>
        /// Review UnderCharge Percent
        /// </summary>
        public Decimal? markForReviewUnderchargePercent { get; set; }

        /// <summary>
        /// Reject UnderCharge
        /// </summary>
        public Decimal? rejectUndercharge { get; set; }

        /// <summary>
        /// Reject UnderCharge Percent
        /// </summary>
        public Decimal? rejectUnderchargePercent { get; set; }

        /// <summary>
        /// Pay As BilledOvercharge
        /// </summary>
        public Decimal? payAsBilledOvercharge { get; set; }

        /// <summary>
        /// Pay As BilledOvercharge Percent
        /// </summary>
        public Decimal? payAsBilledOverchargePercent { get; set; }

        /// <summary>
        /// Short Pay Avalara CalculatedTax
        /// </summary>
        public Decimal? shortPayAvalaraCalculated { get; set; }

        /// <summary>
        /// Short Pay Avalara CalculatedTax Percent
        /// </summary>
        public Decimal? shortPayAvalaraCalculatedPercent { get; set; }

        /// <summary>
        /// Short Pay Items
        /// </summary>
        public Decimal? shortPayItemsAccrueOvercharge { get; set; }

        /// <summary>
        /// Short Pay Items Percent
        /// </summary>
        public Decimal? shortPayItemsAccrueOverchargePercent { get; set; }

        /// <summary>
        /// Review OverCharge
        /// </summary>
        public Decimal? markForReviewOvercharge { get; set; }

        /// <summary>
        /// Review OverCharge Percent
        /// </summary>
        public Decimal? markForReviewOverchargePercent { get; set; }

        /// <summary>
        /// Reject OverCharge
        /// </summary>
        public Decimal? rejectOvercharge { get; set; }

        /// <summary>
        /// Reject OverCharge Percent
        /// </summary>
        public Decimal? rejectOverchargePercent { get; set; }

        /// <summary>
        /// Is Active
        /// </summary>
        public Boolean? isActive { get; set; }

        /// <summary>
        /// Country the rule applies to: an ISO 3166-1 alpha-2 code, or * for the default rule of countries without
        /// their own rule (the default rule never applies to US, CA or IN). Defaults to US when not sent. CA is not allowed.
        /// </summary>
        public String country { get; set; }

        /// <summary>
        /// Currency of the amount thresholds (ISO 4217). Optional; a rule without a currency is treated as USD.
        /// For every rule, US included, amount thresholds are converted to the document currency at the document date;
        /// percentage thresholds are never converted.
        /// </summary>
        public String currencyCode { get; set; }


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
