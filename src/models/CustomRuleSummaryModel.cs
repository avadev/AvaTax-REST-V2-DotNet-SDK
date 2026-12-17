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
    /// Provides a unified, normalized summary of a custom rule, independent of its underlying type.
    /// It surfaces the common identifying and applicability fields - such as name, status, jurisdictions,
    /// tax types, and effective dates - so that a company's rules can be listed, filtered, and reviewed together.
    /// </summary>
    public class CustomRuleSummaryModel
    {
        /// <summary>
        /// The unique identifier for this custom rule.
        /// </summary>
        public String id { get; set; }

        /// <summary>
        /// The company ID that the custom rule belongs to.
        /// </summary>
        public Int32? companyId { get; set; }

        /// <summary>
        /// The name of the custom rule.
        /// </summary>
        public String name { get; set; }

        /// <summary>
        /// The status of the custom rule.
        /// </summary>
        public CustomRuleStatus? status { get; set; }

        /// <summary>
        /// The type of rule entity which this custom rule is.
        /// </summary>
        public CustomRuleType? type { get; set; }

        /// <summary>
        /// The subtypes (categories or actions) of the custom rule.
        /// </summary>
        public List<String> subtype { get; set; }

        /// <summary>
        /// The description of the subtypes of the custom rule.
        /// </summary>
        public List<String> subtypeDescription { get; set; }

        /// <summary>
        /// Name or ISO 3166 codes identifying the country or countries where this rule will apply.
        /// </summary>
        public List<String> country { get; set; }

        /// <summary>
        /// Name or ISO 3166 code identifying the region or regions where this rule will apply.
        /// </summary>
        public List<String> region { get; set; }

        /// <summary>
        /// The type(s) of the jurisdiction(s) to which this rule applies.
        /// </summary>
        public JurisdictionType? jurisdictionTypeId { get; set; }

        /// <summary>
        /// The name(s) of the jurisdiction(s) to which this rule applies.
        /// </summary>
        public List<String> jurisName { get; set; }

        /// <summary>
        /// The code(s) of the jurisdiction(s) to which this rule applies.
        /// </summary>
        public List<String> jurisCode { get; set; }

        /// <summary>
        /// For rules that apply to a specific tax code only, this specifies which tax code is affected by this rule.
        /// </summary>
        public List<String> taxCode { get; set; }

        /// <summary>
        /// Indicates the codes of the tax type that this rule applies to.
        /// </summary>
        public List<String> taxType { get; set; }

        /// <summary>
        /// Indicates the codes of the tax sub types that this rule applies to.
        /// </summary>
        public List<String> taxSubType { get; set; }

        /// <summary>
        /// Indicates the rate types that this rule applies to.
        /// </summary>
        public List<String> rateTypeCode { get; set; }

        /// <summary>
        /// The entity use code to which this rule applies.
        /// </summary>
        public List<String> entityUseCode { get; set; }

        /// <summary>
        /// The company location codes to which this rule is associated with.
        /// </summary>
        public List<String> companyLocationCode { get; set; }

        /// <summary>
        /// The index order of the rule's execution relative to other rules. Advanced Rules are
        /// numbered first (in their AvaTax-defined execution order), followed by Custom Rules
        /// (ordered by rule group, then effective date, then name). Not applicable to Tax Rules.
        /// </summary>
        public Int32? order { get; set; }

        /// <summary>
        /// The ID of the rule group a Custom Rule runs in, or 0 for the default group. A rule whose group
        /// was deleted runs in the default group and reports 0. Null for other rule types and for Custom Taxes.
        /// </summary>
        public Int32? ruleGroupId { get; set; }

        /// <summary>
        /// The execution position of the rule relative to tax calculation ("Before", "After", or "Both").
        /// Only applicable to Advanced Rules; null for Custom Rules and Tax Rules.
        /// </summary>
        public String executionPosition { get; set; }

        /// <summary>
        /// The first date at which this rule applies. If null, this rule will apply to all dates prior to the end date.
        /// </summary>
        public DateTime? effectiveDate { get; set; }

        /// <summary>
        /// The last date for which this rule applies. If null, this rule will apply to all dates after the effective date.
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// The date the rule was last modified.
        /// </summary>
        public DateTime? modifiedDate { get; set; }

        /// <summary>
        /// The date the rule was created.
        /// </summary>
        public DateTime? createdDate { get; set; }

        /// <summary>
        /// The rule entity data, which can be either a TaxRuleModel, a CustomRuleOutputModel, or an AdvancedRuleExecutionModel.
        /// </summary>
        public object ruleEntity { get; set; }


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
