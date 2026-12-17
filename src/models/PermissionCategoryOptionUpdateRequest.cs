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
    /// Request model for updating a Permission Category Option
    /// </summary>
    public class PermissionCategoryOptionUpdateRequest
    {
        /// <summary>
        /// Name of the module this option belongs to
        /// </summary>
        public String categoryName { get; set; }

        /// <summary>
        /// The option/tier label within the module (e.g. "View Only", "View & Edit")
        /// </summary>
        public String permissionOption { get; set; }

        /// <summary>
        /// Arbitrary structured metadata for this option
        /// </summary>
        public object metadata { get; set; }

        /// <summary>
        /// The display text that describes what this option grants. Omitted leaves it unchanged.
        /// </summary>
        public String description { get; set; }

        /// <summary>
        /// List of permissions to associate with this option. Omitted or null leaves the option's permissions unchanged;
        /// an empty list removes all of them; a list replaces them with exactly that list.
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
