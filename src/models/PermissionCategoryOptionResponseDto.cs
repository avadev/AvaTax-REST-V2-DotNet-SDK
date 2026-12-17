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
    /// Response DTO for Permission Category Option that includes associated permissions
    /// This is used for API responses that need the full permission category option with its permissions
    /// </summary>
    public class PermissionCategoryOptionResponseDto
    {
        /// <summary>
        /// The fixed key of the permission category option, such as "transaction_read"
        /// </summary>
        public String permissionCategoryOptionId { get; set; }

        /// <summary>
        /// The module this option belongs to (e.g. "Transactions"). Shared across every option row for the same module.
        /// </summary>
        public String categoryName { get; set; }

        /// <summary>
        /// The option/tier label within the module (e.g. "View Only", "View & Edit", "Full Access").
        /// </summary>
        public String permissionOption { get; set; }

        /// <summary>
        /// Arbitrary structured metadata for this option.
        /// </summary>
        public object metadata { get; set; }

        /// <summary>
        /// The display text that describes what this option grants.
        /// </summary>
        public String description { get; set; }

        /// <summary>
        /// List of permissions associated with this category option
        /// NOTE: This property does NOT exist in the database entity (EntityPermissionCategoryOption)
        /// It is populated by joining with the Permission table via dbo.PermissionCategoryOptionMatrix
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
