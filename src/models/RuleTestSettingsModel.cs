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
    /// Settings used by the Test Transaction endpoint to control which rules execute on a single
    /// test transaction. The default values correspond to executing all production rules exactly
    /// the same way they would execute on a real transaction.
    /// </summary>
    public class RuleTestSettingsModel
    {
        /// <summary>
        /// Whether to execute legacy Advanced Rules on this test transaction. Defaults to `true`.
        /// </summary>
        public Boolean? includeAdvancedRules { get; set; }

        /// <summary>
        /// Force the Custom Rules with the given IDs to be skipped on this transaction regardless
        /// of their draft status or filtering thereof. Higher priority than `includeCustomRuleIds`.
        /// </summary>
        public List<Int32> excludeCustomRuleIds { get; set; }

        /// <summary>
        /// Force the Custom Rules with the given IDs to execute on this transaction regardless of
        /// their draft status or filtering thereof.
        /// </summary>
        public List<Int32> includeCustomRuleIds { get; set; }

        /// <summary>
        /// Whether to execute Custom Rules that are enabled (not marked as draft) for live transactions. Defaults to `true`.
        /// </summary>
        public Boolean? includeEnabledCustomRules { get; set; }

        /// <summary>
        /// Whether to execute Custom Rules marked as draft. Defaults to `false`.
        /// </summary>
        public Boolean? includeDraftCustomRules { get; set; }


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
