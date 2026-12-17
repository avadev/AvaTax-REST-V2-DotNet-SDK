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
    /// Represents the scheduling options of a single node in a custom rule, used to guide selection of the node's `run` policy.
    ///  
    /// Each list contains execution step names, the same names used by `executionPlan[].step`, listed in order of execution.
    /// `validSteps` is always a subset of `possibleSteps`, which is always a subset of `executableSteps`.
    ///  
    /// Step names are not `run` policy names. Each `run` policy corresponds to the following steps:
    /// - `OnRequest`: `OnRequest`
    /// - `AfterAddressValidation`: `AfterAddressValidation`
    /// - `AfterProfile`: `AfterSourcing`
    /// - `AfterCalc`: `AfterDetails`, `OnResponse`
    /// - `AfterSave`: `OnResponse`
    ///  
    /// A `run` policy can be selected for the node without a scheduling error when any of its steps is listed in `validSteps`.
    ///  
    /// If the rule cannot be scheduled (for example, due to conflicting `run` policies), these lists are still returned
    /// on a best-effort basis alongside the validation error.
    /// </summary>
    public class CustomRuleValidationNodeModel
    {
        /// <summary>
        /// The identifier of the condition or action node these options describe.
        /// </summary>
        public String node { get; set; }

        /// <summary>
        /// The steps this node's own contents allow it to execute in, ignoring its position in the rule and its own `run` policy.
        /// </summary>
        public List<String> executableSteps { get; set; }

        /// <summary>
        /// The steps this node may be scheduled in within the rule if no node in the rule had a `run` policy.
        /// Steps listed here but not in `validSteps` require changing the `run` policy of another node first.
        /// </summary>
        public List<String> possibleSteps { get; set; }

        /// <summary>
        /// The steps this node may be scheduled in within the rule, respecting the `run` policies of other nodes but ignoring its own.
        /// Setting the node's `run` policy to one allowing any of these steps will not produce a scheduling error.
        /// </summary>
        public List<String> validSteps { get; set; }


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
