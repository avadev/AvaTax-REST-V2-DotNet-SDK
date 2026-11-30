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
    /// Represents a single Avalara permission as a structured object with
    /// identifier, service, operation, name and description.
    /// </summary>
    public class AuthorizationPermissionModel
    {
        /// <summary>
        /// The unique identifier of this permission.
        /// </summary>
        public Int32? permissionId { get; set; }

        /// <summary>
        /// The service that owns this permission (e.g. "AccountSvc").
        /// </summary>
        public String service { get; set; }

        /// <summary>
        /// The underlying operation code for this permission (e.g. "PermissionFetch").
        /// This is `dbo.Permission.Operation` verbatim, independent of Avalara.AvaTax.AccountServices.Models.v2.AuthorizationPermissionModel.Name.
        /// </summary>
        public String operation { get; set; }

        /// <summary>
        /// The display name of this permission (e.g. "PermissionFetch"). Falls back to
        /// Avalara.AvaTax.AccountServices.Models.v2.AuthorizationPermissionModel.Operation when the entity has no separate display name.
        /// </summary>
        public String name { get; set; }

        /// <summary>
        /// A human-readable description of this permission.
        /// </summary>
        public String description { get; set; }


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
