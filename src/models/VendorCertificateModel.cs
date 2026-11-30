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
    /// Represents a certificate document for vendors.
    /// This model inherits all properties from CertificateModel and adds vendor-specific functionality.
    /// </summary>
    public class VendorCertificateModel
    {
        /// <summary>
        /// The unique ID number of the document type for this vendor certificate.
        /// </summary>
        public Int32? documentTypeId { get; set; }

        /// <summary>
        /// The name of the document type for this vendor certificate.
        /// </summary>
        public String documentTypeName { get; set; }

        /// <summary>
        /// The description of the document type for this vendor certificate.
        /// </summary>
        public String documentTypeDescription { get; set; }

        /// <summary>
        /// Indicates whether this document type is for outgoing documents.
        /// </summary>
        public Boolean? documentTypeOutgoing { get; set; }

        /// <summary>
        /// The unique ID number of this certificate.
        /// </summary>
        public Int32? id { get; set; }

        /// <summary>
        /// The unique ID number of the AvaTax company that recorded this certificate.
        /// </summary>
        public Int32? companyId { get; set; }

        /// <summary>
        /// The date when this certificate was signed.
        /// </summary>
        public DateTime signedDate { get; set; }

        /// <summary>
        /// Expiration date when this certificate will no longer be valid.
        /// </summary>
        public DateTime? expirationDate { get; set; }

        /// <summary>
        /// File name for the image of this certificate.
        ///  
        /// When creating a certificate, if you do not upload a PDF or JPG image, you must specify the filename
        /// of the certificate as it is tracked in your repository.
        ///  
        /// To create a certificate, you must provide one of the following fields: either a `filename`, a `pdf` file,
        /// or an array of JPG `pages`. The API will return an error if you omit these fields or if you attempt to
        /// put values in more than one of them.
        /// </summary>
        public String filename { get; set; }

        /// <summary>
        /// The name of the file as it was originally uploaded by the customer, when available.
        /// This is read-only and is null for certificates that were not uploaded with a captured
        /// original file name.
        /// </summary>
        public String originalFilename { get; set; }

        /// <summary>
        /// This value is true if there exists scanned PDF copy of this certificate or the PDF version of the form that the customer filled via the CertCapture wizard on S3 bucket.
        /// </summary>
        public Boolean? documentExists { get; set; }

        /// <summary>
        /// True if this certificate is marked as valid. A valid certificate can be considered for exemption purposes.
        /// When a certificate is marked invalid, it will no longer be considered when calculating exemption for
        /// a customer.
        /// </summary>
        public Boolean? valid { get; set; }

        /// <summary>
        /// This value is true if the certificate has gone through the certificate validation process.
        /// For more information on the certificate validation process, please see the Avalara Help Center.
        /// </summary>
        public Boolean? verified { get; set; }

        /// <summary>
        /// If this certificate provides exemption from transactional taxes, what percentage of the transaction
        /// is considered exempt?
        ///  
        /// For a fully exempt certificate, this percentage should be 100.
        /// </summary>
        public Decimal? exemptPercentage { get; set; }

        /// <summary>
        /// This value is true if this certificate is a single (or standalone) certificate. This value is set
        /// during the audit stage of the certificate validation process.
        /// </summary>
        public Boolean? isSingleCertificate { get; set; }

        /// <summary>
        /// Indicates the tax number passed in for the certificate.
        /// </summary>
        public String exemptionNumber { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ExemptionReasonModel validatedExemptionReason { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ExemptionReasonModel exemptionReason { get; set; }

        /// <summary>
        /// The status of the certificate.
        /// Possible values for status COMPLETE,PENDING,PENDING-FUTURE,PENDING-MULTI,PENDING-SINGLE,REVOKED
        /// </summary>
        public String status { get; set; }

        /// <summary>
        /// The status of the certificate as displayed on https://exemptions.avalara.com. The values in `CertificateEcmStatus` include all the possible status values.
        /// </summary>
        public CertificateEcmStatus? ecmStatus { get; set; }

        /// <summary>
        /// The date/time when this record was created.
        /// </summary>
        public DateTime? createdDate { get; set; }

        /// <summary>
        /// The date/time when this record was last modified.
        /// </summary>
        public DateTime? modifiedDate { get; set; }

        /// <summary>
        /// The tax number type for the certificate. For example, `FEIN`, `Social Security Number`, or `Employer Identification Number`.
        /// </summary>
        public String taxNumberType { get; set; }

        /// <summary>
        /// Description of business for the certificate. For example, `Retail trade`, `Professional services`, or `Construction`.
        /// </summary>
        public String businessNumberType { get; set; }

        /// <summary>
        /// The number of pages contained within this certificate.
        /// </summary>
        public Int32? pageCount { get; set; }

        /// <summary>
        /// A list of customers to which this certificate applies. You can fetch this data by specifying
        /// `$include=customers` when calling a certificate fetch API.
        /// </summary>
        public List<CustomerModel> customers { get; set; }

        /// <summary>
        /// A list of purchase order numbers that are valid for use with this certificate.
        ///  
        /// If this certificate is applicable for all purchase order numbers, this field will be empty.
        ///  
        /// You can fetch this data by specifying `$include=po_numbers` when calling a certificate fetch API.
        /// </summary>
        public List<PoNumberModel> poNumbers { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ExposureZoneModel exposureZone { get; set; }

        /// <summary>
        /// The name of the exposure zone where this certificate is valid.
        /// This is a computed property for filtering purposes.
        /// </summary>
        public String exposureZoneName { get; set; }

        /// <summary>
        /// A list of jurisdictions associated with this certificate, indicating the tax authority
        /// regions where the certificate applies. A certificate can have one or more jurisdictions.
        ///  
        /// You can fetch this data by specifying `$include=jurisdictions` when calling a certificate fetch API.
        ///  
        /// This collection itself is not filterable; use the sub-fields `jurisdictions.type_id`,
        /// `jurisdictions.name`, or `jurisdictions.code` (exposed via the computed properties below)
        /// to filter certificates by jurisdiction.
        /// </summary>
        public List<CertificateJurisdictionModel> jurisdictions { get; set; }

        /// <summary>
        /// A list of certificate attributes that apply to this certificate.
        ///  
        /// You can fetch this data by specifying `$include=attributes` when calling a certificate fetch API.
        /// </summary>
        public List<CertificateAttributeModel> attributes { get; set; }

        /// <summary>
        /// A list of update histories for this certificate.
        ///  
        /// You can fetch this data by specifying `$include=histories` when calling a certificate fetch API.
        /// </summary>
        public List<HistoryModel> histories { get; set; }

        /// <summary>
        /// The jobs (and their phases / tasks) associated with this certificate.
        ///  
        /// On POST / PUT: supply the `id` of each existing job — and optionally nested phase /
        /// task `id`s — to link them to this certificate. All other fields on each entry
        /// (`name`, `jobNumber`, `isExplicit`, etc.) are server-computed and ignored
        /// on input.
        ///  
        /// On GET: populated when `$include=jobs` is specified. Use `$include=jobs.phases`
        /// to also expand the phases within each job, and `$include=jobs.tasks` to expand the
        /// tasks within each phase (which implies `jobs` and `jobs.phases`).
        /// </summary>
        public List<CertificateJobModel> jobs { get; set; }

        /// <summary>
        /// A list of logs for this certificate.
        ///  
        /// You can fetch this data by specifying `$include=logs` when calling a certificate fetch API.
        /// </summary>
        public List<CertificateLogModel> logs { get; set; }

        /// <summary>
        /// For a certificate with an invalid status, this lists the reasons why the certificate is invalid.
        ///  
        /// You can fetch this data by specifying `$include=invalid_reasons` when calling a certificate fetch API.
        /// </summary>
        public List<CertificateInvalidReasonModel> invalidReasons { get; set; }

        /// <summary>
        /// A list of custom defined fields for this certificate.
        ///  
        /// You can fetch this data by specifying `$include=custom_fields` when calling a certificate fetch API.
        /// </summary>
        public List<CustomFieldModel> customFields { get; set; }

        /// <summary>
        /// The product exemption categories this certificate is limited to. When this list is not empty,
        /// the certificate is only exempt for transaction lines whose tax code belongs to one of these
        /// categories. An empty list means the certificate is not limited to any category.
        ///  
        /// You can fetch this data by specifying `$include=product_exemptions` when calling a certificate fetch API.
        /// The categories defined for a company can be listed with the `ListCertificateProductExemptionCategories` API.
        ///  
        /// On create / update, identify each category by its exact `name` (`taxCodes` is ignored);
        /// each category applies all of its tax codes:
        ///  
        /// * Omitted or `null` - no change; on update the existing categories are kept.
        /// * `[]` - the certificate is not limited to any category; on update all categories are removed.
        /// * A list - the certificate is limited to exactly these categories; on update they replace the existing ones.
        ///  
        /// Unknown names are rejected. Requires the company's "Use exempt product categories" setting
        /// in the exemption certificate management portal.
        /// </summary>
        public List<CertificateProductExemptionCategoryModel> productExemptionCategories { get; set; }

        /// <summary>
        /// The unique ID number of current AvaTax Exemption Certificate that refers this certificate.
        /// </summary>
        public Int32? ecmsId { get; set; }

        /// <summary>
        /// The status of current AvaTax Exemption Certificate that refers to this certificate.
        /// </summary>
        public String ecmsStatus { get; set; }

        /// <summary>
        /// This field is available for input only. To retrieve the image after creation, use the
        /// `DownloadCertificateImage` API.
        ///  
        /// When creating a certificate, you may optionally provide a PDF image in Base64 URLEncoded format.
        /// PDFs are automatically parsed into individual page JPG images and can be retrieved back
        /// later as either the original PDF or the individual pages.
        ///  
        /// To create a certificate, you must provide one of the following fields: either a `filename`, a `pdf` file,
        /// or an array of JPG `pages`. The API will return an error if you omit these fields or if you attempt to
        /// put values in more than one of them.
        /// </summary>
        public String pdf { get; set; }

        /// <summary>
        /// This field is available for input only. To retrieve the image after creation, use the
        /// `DownloadCertificateImage` API.
        ///  
        /// When creating a certificate, you may optionally provide a list of JPG images, one per page, in
        /// Base64 URLEncoded format. These JPG images are automatically combined into a single downloadable
        /// PDF and can be retrieved back later as either the original JPG images or the combined PDF.
        ///  
        /// To create a certificate, you must provide one of the following fields: either a `filename`, a `pdf` file,
        /// or an array of JPG `pages`. The API will return an error if you omit these fields or if you attempt to
        /// put values in more than one of them.
        /// </summary>
        public List<String> pages { get; set; }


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
