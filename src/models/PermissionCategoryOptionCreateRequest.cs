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
    /// Request model for creating a new Permission Category Option
    /// </summary>
    public class PermissionCategoryOptionCreateRequest
    {
        /// <summary>
        /// The fixed key of the new option: a lower case resource, an underscore and an action, such as "transaction_read"
        /// </summary>
        public String permissionCategoryOptionId { get; set; }

        /// <summary>
        /// Name of the module this option belongs to
        /// </summary>
        public String categoryName { get; set; }

        /// <summary>
        /// The option/tier label within the module (e.g. "View Only", "View & Edit")
        /// </summary>
        public String permissionOption { get; set; }

        /// <summary>
        /// Arbitrary structured metadata for this option. Defaults to {} if omitted.
        /// </summary>
        public object metadata { get; set; }

        /// <summary>
        /// The display text that describes what this option grants
        /// </summary>
        public String description { get; set; }

        /// <summary>
        /// List of permissions to associate with this option
        /// </summary>
        public List<PermissionCategoryOptionPermissionDto> permissions { get; set; }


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
