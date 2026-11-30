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
    /// Represents the JSON pass-through duty quote envelope for an item: a small set of typed, stable
    /// fields plus the raw quoting/MTCC response body carried verbatim in Avalara.ItemMasterCoreService.Models.v2.ItemHSDutyDetailModel.payload.
    /// </summary>
    public class ItemHSDutyDetailModel
    {
        /// <summary>
        /// The unique ID of the item. Sourced from the URL path, not the request body — callers should
        /// not (and per the generated spec, cannot) set this here.
        /// </summary>
        public Int64? itemId { get; set; }

        /// <summary>
        /// The unique ID of the company. Sourced from the URL path, not the request body — callers
        /// should not (and per the generated spec, cannot) set this here.
        /// </summary>
        public Int32? companyId { get; set; }

        /// <summary>
        /// The country of import (ISO 3166-1 alpha-2).
        /// </summary>
        public String countryOfImport { get; set; }

        /// <summary>
        /// The country of export (ISO 3166-1 alpha-2).
        /// </summary>
        public String countryOfExport { get; set; }

        /// <summary>
        /// The country of origin (ISO 3166-1 alpha-2).
        /// </summary>
        public String countryOfOrigin { get; set; }

        /// <summary>
        /// The date this row was first created.
        /// </summary>
        public DateTime? createdDate { get; set; }

        /// <summary>
        /// The raw quoting/MTCC duty quote response, carried verbatim. Its internal fields are owned by
        /// quoting/MTCC, not IMCS, and are not validated or typed by this service.
        /// </summary>
        public object payload { get; set; }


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
