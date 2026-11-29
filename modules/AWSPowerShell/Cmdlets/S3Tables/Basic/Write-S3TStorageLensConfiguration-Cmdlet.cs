/*******************************************************************************
 *  Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *  Licensed under the Apache License, Version 2.0 (the "License"). You may not use
 *  this file except in compliance with the License. A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 *  or in the "license" file accompanying this file.
 *  This file is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the License for the
 *  specific language governing permissions and limitations under the License.
 * *****************************************************************************
 *
 *  AWS Tools for Windows (TM) PowerShell (TM)
 *
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Text;
using Amazon.PowerShell.Common;
using Amazon.Runtime;
using System.Threading;
using Amazon.S3Tables;
using Amazon.S3Tables.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.S3T
{
    /// <summary>
    /// Creates a new Amazon S3 Storage Lens for Tables configuration, or replaces an existing
    /// configuration that has the same ID. A configuration reports daily metrics about how
    /// the data in your table buckets is stored, accessed, and maintained. For more information,
    /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
    /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
    /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
    /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
    /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
    /// User Guide</i>.
    /// 
    ///  
    /// <para>
    /// The Amazon Web Services Region that you send the request to becomes the configuration's
    /// home Region, and you can't change it later. You can create a configuration only in
    /// a supported home Region.
    /// </para><dl><dt>Permissions</dt><dd><para>
    /// To use this operation, you must have the following permissions:
    /// </para><ul><li><para><c>s3tables:PutStorageLensConfiguration</c></para></li><li><para><c>s3tables:TagResource</c> – Required if you specify <c>tags</c>.
    /// </para></li><li><para><c>s3tables:UntagResource</c> – Required if the request removes tags from an existing
    /// configuration.
    /// </para></li><li><para><c>s3tables:CreateTableBucket</c> and <c>s3tables:PutTableBucketPolicy</c> – Required
    /// if you enable <c>storageLensTableDestination</c>. S3 Storage Lens uses them to create
    /// the Amazon Web Services managed table bucket <c>aws-s3</c> in your account.
    /// </para></li><li><para><c>organizations:DescribeOrganization</c> and <c>organizations:ListAWSServiceAccessForOrganization</c>
    /// – Required if you specify <c>awsOrg</c>.
    /// </para></li><li><para><c>organizations:ListDelegatedAdministrators</c> – Required if you specify <c>awsOrg</c>
    /// in a delegated administrator account.
    /// </para></li><li><para><c>iam:CreateServiceLinkedRole</c> – Required if you specify <c>awsOrg</c> and the
    /// service-linked role <c>AWSServiceRoleForS3StorageLens</c> doesn't exist in your account.
    /// </para></li></ul><para>
    /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
    /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
    /// Service User Guide</i>.
    /// </para></dd></dl>
    /// </summary>
    [Cmdlet("Write", "S3TStorageLensConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Amazon S3 Tables PutStorageLensConfiguration API operation.", Operation = new[] {"PutStorageLensConfiguration"}, SelectReturnType = typeof(Amazon.S3Tables.Model.PutStorageLensConfigurationResponse))]
    [AWSCmdletOutput("System.String or Amazon.S3Tables.Model.PutStorageLensConfigurationResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.S3Tables.Model.PutStorageLensConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteS3TStorageLensConfigurationCmdlet : AmazonS3TablesClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_AccountId
        /// <summary>
        /// <para>
        /// <para>The ID of the account that owns the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_DataExport_S3BucketDestination_AccountId { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_AdvancedMetricsCategory
        /// <summary>
        /// <para>
        /// <para>The metrics categories that S3 Storage Lens collects advanced metrics for. Every configuration
        /// includes the basic storage metrics. Advanced metrics are optional and incur charges.
        /// To collect only the basic storage metrics, specify an empty list. Each category can
        /// appear in the list only once. Valid values:</para><ul><li><para><c>StorageMetrics</c> - How much data your tables store, such as meterable bytes
        /// and file counts by Apache Iceberg file type (data files, delete files, metadata files,
        /// and manifest files), and each table's maintenance settings. Specify this category
        /// to collect the advanced storage metrics in addition to the basic storage metrics.</para></li><li><para><c>ActivityMetrics</c> - How your tables are accessed, such as request counts by
        /// request type, bytes uploaded and downloaded, error counts by status code, and request
        /// latency.</para></li><li><para><c>MaintenanceMetrics</c> - What managed table maintenance did, such as the outcomes
        /// of compaction, unreferenced file removal, and snapshot expiration, including the files
        /// that each operation removed and any errors that occurred.</para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("StorageLensConfiguration_AdvancedMetricsCategories")]
        public System.String[] StorageLensConfiguration_AdvancedMetricsCategory { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_AwsOrg_Arn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Amazon Web Services organization that your account
        /// belongs to, such as <c>arn:aws:organizations::111122223333:organization/o-exampleorgid</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_AwsOrg_Arn { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_Arn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the bucket, such as <c>arn:aws:s3:::amzn-s3-demo-bucket</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_DataExport_S3BucketDestination_Arn { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_Format
        /// <summary>
        /// <para>
        /// <para>The format of the export files.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Tables.StorageLensOutputFormat")]
        public Amazon.S3Tables.StorageLensOutputFormat StorageLensConfiguration_DataExport_S3BucketDestination_Format { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_Id
        /// <summary>
        /// <para>
        /// <para>The ID of the S3 Storage Lens configuration. In a <c>PutStorageLensConfiguration</c>
        /// request, it must match <c>storageLensId</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String StorageLensConfiguration_Id { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether the feature is enabled.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether the export to tables is enabled. When set to <c>true</c>, S3 Storage
        /// Lens exports metrics to tables in addition to any other destinations that you configure.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_IsEnabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether the S3 Storage Lens configuration is enabled.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Boolean? StorageLensConfiguration_IsEnabled { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the KMS key to use for encryption. This field is
        /// required only when <c>sseAlgorithm</c> is set to <c>aws:kms</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the KMS key to use for encryption. This field is
        /// required only when <c>sseAlgorithm</c> is set to <c>aws:kms</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion
        /// <summary>
        /// <para>
        /// <para>The schema version of the export files.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Tables.StorageLensOutputSchemaVersion")]
        public Amazon.S3Tables.StorageLensOutputSchemaVersion StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_Prefix
        /// <summary>
        /// <para>
        /// <para>The prefix in the bucket where S3 Storage Lens delivers the export files.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_DataExport_S3BucketDestination_Prefix { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_Exclude_Region
        /// <summary>
        /// <para>
        /// <para>The Regions, such as <c>us-east-1</c>, up to 50. A configuration can report on table
        /// buckets in Regions other than its home Region.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("StorageLensConfiguration_Exclude_Regions")]
        public System.String[] StorageLensConfiguration_Exclude_Region { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_Include_Region
        /// <summary>
        /// <para>
        /// <para>The Regions, such as <c>us-east-1</c>, up to 50. A configuration can report on table
        /// buckets in Regions other than its home Region.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("StorageLensConfiguration_Include_Regions")]
        public System.String[] StorageLensConfiguration_Include_Region { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm
        /// <summary>
        /// <para>
        /// <para>The server-side encryption algorithm to use. Valid values are <c>AES256</c> for S3-managed
        /// encryption keys, or <c>aws:kms</c> for Amazon Web Services KMS-managed encryption
        /// keys. If you choose SSE-KMS encryption you must grant the S3 Tables maintenance principal
        /// access to your KMS key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Tables.SSEAlgorithm")]
        public Amazon.S3Tables.SSEAlgorithm StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm
        /// <summary>
        /// <para>
        /// <para>The server-side encryption algorithm to use. Valid values are <c>AES256</c> for S3-managed
        /// encryption keys, or <c>aws:kms</c> for Amazon Web Services KMS-managed encryption
        /// keys. If you choose SSE-KMS encryption you must grant the S3 Tables maintenance principal
        /// access to your KMS key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Tables.SSEAlgorithm")]
        public Amazon.S3Tables.SSEAlgorithm StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_StorageLensArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the S3 Storage Lens configuration, such as <c>arn:aws:s3tables:us-east-1:111122223333:storage-lens/example-configuration</c>.
        /// This property is read-only. S3 Storage Lens ignores it in a <c>PutStorageLensConfiguration</c>
        /// request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StorageLensConfiguration_StorageLensArn { get; set; }
        #endregion
        
        #region Parameter StorageLensId
        /// <summary>
        /// <para>
        /// <para>The ID of the S3 Storage Lens configuration. It must match the <c>id</c> in <c>storageLensConfiguration</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String StorageLensId { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_Exclude_TableBucket
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Names (ARNs) of the table buckets, up to 50.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("StorageLensConfiguration_Exclude_TableBuckets")]
        public System.String[] StorageLensConfiguration_Exclude_TableBucket { get; set; }
        #endregion
        
        #region Parameter StorageLensConfiguration_Include_TableBucket
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Names (ARNs) of the table buckets, up to 50.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("StorageLensConfiguration_Include_TableBuckets")]
        public System.String[] StorageLensConfiguration_Include_TableBucket { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>A map of user-defined tags that you would like to apply to the S3 Storage Lens configuration.
        /// A tag is a key-value pair that you apply to your resources. Tags can help you organize,
        /// track costs for, and control access to resources. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html">Tagging
        /// for cost allocation or attribute-based access control (ABAC)</a>.</para><para>If you specify <c>tags</c> for an existing configuration, they replace all of its
        /// tags. To remove all of its tags, specify an empty map. If you don't specify <c>tags</c>,
        /// the existing tags don't change. A configuration can have up to 50 tags.</para><note><para>You must have the <c>s3tables:TagResource</c> permission in addition to the <c>s3tables:PutStorageLensConfiguration</c>
        /// permission to apply tags. To remove tags from an existing configuration, you must
        /// also have the <c>s3tables:UntagResource</c> permission.</para></note><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Arn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.S3Tables.Model.PutStorageLensConfigurationResponse).
        /// Specifying the name of a property of type Amazon.S3Tables.Model.PutStorageLensConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Arn";
        #endregion
        
        #region Parameter Force
        /// <summary>
        /// This parameter overrides confirmation prompts to force 
        /// the cmdlet to continue its operation. This parameter should always
        /// be used with caution.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter Force { get; set; }
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.StorageLensId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-S3TStorageLensConfiguration (PutStorageLensConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.S3Tables.Model.PutStorageLensConfigurationResponse, WriteS3TStorageLensConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.StorageLensConfiguration_AdvancedMetricsCategory != null)
            {
                context.StorageLensConfiguration_AdvancedMetricsCategory = new List<System.String>(this.StorageLensConfiguration_AdvancedMetricsCategory);
            }
            #if MODULAR
            if (this.StorageLensConfiguration_AdvancedMetricsCategory == null && ParameterWasBound(nameof(this.StorageLensConfiguration_AdvancedMetricsCategory)))
            {
                WriteWarning("You are passing $null as a value for parameter StorageLensConfiguration_AdvancedMetricsCategory which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.StorageLensConfiguration_AwsOrg_Arn = this.StorageLensConfiguration_AwsOrg_Arn;
            context.StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled = this.StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_AccountId = this.StorageLensConfiguration_DataExport_S3BucketDestination_AccountId;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_Arn = this.StorageLensConfiguration_DataExport_S3BucketDestination_Arn;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn = this.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm = this.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_Format = this.StorageLensConfiguration_DataExport_S3BucketDestination_Format;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion = this.StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion;
            context.StorageLensConfiguration_DataExport_S3BucketDestination_Prefix = this.StorageLensConfiguration_DataExport_S3BucketDestination_Prefix;
            context.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn = this.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn;
            context.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm = this.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm;
            context.StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled = this.StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled;
            if (this.StorageLensConfiguration_Exclude_Region != null)
            {
                context.StorageLensConfiguration_Exclude_Region = new List<System.String>(this.StorageLensConfiguration_Exclude_Region);
            }
            if (this.StorageLensConfiguration_Exclude_TableBucket != null)
            {
                context.StorageLensConfiguration_Exclude_TableBucket = new List<System.String>(this.StorageLensConfiguration_Exclude_TableBucket);
            }
            context.StorageLensConfiguration_Id = this.StorageLensConfiguration_Id;
            #if MODULAR
            if (this.StorageLensConfiguration_Id == null && ParameterWasBound(nameof(this.StorageLensConfiguration_Id)))
            {
                WriteWarning("You are passing $null as a value for parameter StorageLensConfiguration_Id which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.StorageLensConfiguration_Include_Region != null)
            {
                context.StorageLensConfiguration_Include_Region = new List<System.String>(this.StorageLensConfiguration_Include_Region);
            }
            if (this.StorageLensConfiguration_Include_TableBucket != null)
            {
                context.StorageLensConfiguration_Include_TableBucket = new List<System.String>(this.StorageLensConfiguration_Include_TableBucket);
            }
            context.StorageLensConfiguration_IsEnabled = this.StorageLensConfiguration_IsEnabled;
            #if MODULAR
            if (this.StorageLensConfiguration_IsEnabled == null && ParameterWasBound(nameof(this.StorageLensConfiguration_IsEnabled)))
            {
                WriteWarning("You are passing $null as a value for parameter StorageLensConfiguration_IsEnabled which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.StorageLensConfiguration_StorageLensArn = this.StorageLensConfiguration_StorageLensArn;
            context.StorageLensId = this.StorageLensId;
            #if MODULAR
            if (this.StorageLensId == null && ParameterWasBound(nameof(this.StorageLensId)))
            {
                WriteWarning("You are passing $null as a value for parameter StorageLensId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            // create request
            var request = new Amazon.S3Tables.Model.PutStorageLensConfigurationRequest();
            
            
             // populate StorageLensConfiguration
            var requestStorageLensConfigurationIsNull = true;
            request.StorageLensConfiguration = new Amazon.S3Tables.Model.StorageLensConfiguration();
            List<System.String> requestStorageLensConfiguration_storageLensConfiguration_AdvancedMetricsCategory = null;
            if (cmdletContext.StorageLensConfiguration_AdvancedMetricsCategory != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_AdvancedMetricsCategory = cmdletContext.StorageLensConfiguration_AdvancedMetricsCategory;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_AdvancedMetricsCategory != null)
            {
                request.StorageLensConfiguration.AdvancedMetricsCategories = requestStorageLensConfiguration_storageLensConfiguration_AdvancedMetricsCategory;
                requestStorageLensConfigurationIsNull = false;
            }
            System.String requestStorageLensConfiguration_storageLensConfiguration_Id = null;
            if (cmdletContext.StorageLensConfiguration_Id != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Id = cmdletContext.StorageLensConfiguration_Id;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Id != null)
            {
                request.StorageLensConfiguration.Id = requestStorageLensConfiguration_storageLensConfiguration_Id;
                requestStorageLensConfigurationIsNull = false;
            }
            System.Boolean? requestStorageLensConfiguration_storageLensConfiguration_IsEnabled = null;
            if (cmdletContext.StorageLensConfiguration_IsEnabled != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_IsEnabled = cmdletContext.StorageLensConfiguration_IsEnabled.Value;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_IsEnabled != null)
            {
                request.StorageLensConfiguration.IsEnabled = requestStorageLensConfiguration_storageLensConfiguration_IsEnabled.Value;
                requestStorageLensConfigurationIsNull = false;
            }
            System.String requestStorageLensConfiguration_storageLensConfiguration_StorageLensArn = null;
            if (cmdletContext.StorageLensConfiguration_StorageLensArn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_StorageLensArn = cmdletContext.StorageLensConfiguration_StorageLensArn;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_StorageLensArn != null)
            {
                request.StorageLensConfiguration.StorageLensArn = requestStorageLensConfiguration_storageLensConfiguration_StorageLensArn;
                requestStorageLensConfigurationIsNull = false;
            }
            Amazon.S3Tables.Model.StorageLensAwsOrg requestStorageLensConfiguration_storageLensConfiguration_AwsOrg = null;
            
             // populate AwsOrg
            var requestStorageLensConfiguration_storageLensConfiguration_AwsOrgIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_AwsOrg = new Amazon.S3Tables.Model.StorageLensAwsOrg();
            System.String requestStorageLensConfiguration_storageLensConfiguration_AwsOrg_storageLensConfiguration_AwsOrg_Arn = null;
            if (cmdletContext.StorageLensConfiguration_AwsOrg_Arn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_AwsOrg_storageLensConfiguration_AwsOrg_Arn = cmdletContext.StorageLensConfiguration_AwsOrg_Arn;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_AwsOrg_storageLensConfiguration_AwsOrg_Arn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_AwsOrg.Arn = requestStorageLensConfiguration_storageLensConfiguration_AwsOrg_storageLensConfiguration_AwsOrg_Arn;
                requestStorageLensConfiguration_storageLensConfiguration_AwsOrgIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_AwsOrg should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_AwsOrgIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_AwsOrg = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_AwsOrg != null)
            {
                request.StorageLensConfiguration.AwsOrg = requestStorageLensConfiguration_storageLensConfiguration_AwsOrg;
                requestStorageLensConfigurationIsNull = false;
            }
            Amazon.S3Tables.Model.StorageLensScope requestStorageLensConfiguration_storageLensConfiguration_Exclude = null;
            
             // populate Exclude
            var requestStorageLensConfiguration_storageLensConfiguration_ExcludeIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_Exclude = new Amazon.S3Tables.Model.StorageLensScope();
            List<System.String> requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_Region = null;
            if (cmdletContext.StorageLensConfiguration_Exclude_Region != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_Region = cmdletContext.StorageLensConfiguration_Exclude_Region;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_Region != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Exclude.Regions = requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_Region;
                requestStorageLensConfiguration_storageLensConfiguration_ExcludeIsNull = false;
            }
            List<System.String> requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_TableBucket = null;
            if (cmdletContext.StorageLensConfiguration_Exclude_TableBucket != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_TableBucket = cmdletContext.StorageLensConfiguration_Exclude_TableBucket;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_TableBucket != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Exclude.TableBuckets = requestStorageLensConfiguration_storageLensConfiguration_Exclude_storageLensConfiguration_Exclude_TableBucket;
                requestStorageLensConfiguration_storageLensConfiguration_ExcludeIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_Exclude should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_ExcludeIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Exclude = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Exclude != null)
            {
                request.StorageLensConfiguration.Exclude = requestStorageLensConfiguration_storageLensConfiguration_Exclude;
                requestStorageLensConfigurationIsNull = false;
            }
            Amazon.S3Tables.Model.StorageLensScope requestStorageLensConfiguration_storageLensConfiguration_Include = null;
            
             // populate Include
            var requestStorageLensConfiguration_storageLensConfiguration_IncludeIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_Include = new Amazon.S3Tables.Model.StorageLensScope();
            List<System.String> requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_Region = null;
            if (cmdletContext.StorageLensConfiguration_Include_Region != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_Region = cmdletContext.StorageLensConfiguration_Include_Region;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_Region != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Include.Regions = requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_Region;
                requestStorageLensConfiguration_storageLensConfiguration_IncludeIsNull = false;
            }
            List<System.String> requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_TableBucket = null;
            if (cmdletContext.StorageLensConfiguration_Include_TableBucket != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_TableBucket = cmdletContext.StorageLensConfiguration_Include_TableBucket;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_TableBucket != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Include.TableBuckets = requestStorageLensConfiguration_storageLensConfiguration_Include_storageLensConfiguration_Include_TableBucket;
                requestStorageLensConfiguration_storageLensConfiguration_IncludeIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_Include should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_IncludeIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_Include = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_Include != null)
            {
                request.StorageLensConfiguration.Include = requestStorageLensConfiguration_storageLensConfiguration_Include;
                requestStorageLensConfigurationIsNull = false;
            }
            Amazon.S3Tables.Model.StorageLensDataExport requestStorageLensConfiguration_storageLensConfiguration_DataExport = null;
            
             // populate DataExport
            var requestStorageLensConfiguration_storageLensConfiguration_DataExportIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_DataExport = new Amazon.S3Tables.Model.StorageLensDataExport();
            Amazon.S3Tables.Model.StorageLensConfigurationItem requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics = null;
            
             // populate CloudWatchMetrics
            var requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetricsIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics = new Amazon.S3Tables.Model.StorageLensConfigurationItem();
            System.Boolean? requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics_storageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics_storageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled = cmdletContext.StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled.Value;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics_storageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics.IsEnabled = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics_storageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled.Value;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetricsIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetricsIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport.CloudWatchMetrics = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_CloudWatchMetrics;
                requestStorageLensConfiguration_storageLensConfiguration_DataExportIsNull = false;
            }
            Amazon.S3Tables.Model.StorageLensTableDestination requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination = null;
            
             // populate StorageLensTableDestination
            var requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestinationIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination = new Amazon.S3Tables.Model.StorageLensTableDestination();
            System.Boolean? requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled = cmdletContext.StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled.Value;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination.IsEnabled = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled.Value;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestinationIsNull = false;
            }
            Amazon.S3Tables.Model.EncryptionConfiguration requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption = null;
            
             // populate Encryption
            var requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_EncryptionIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption = new Amazon.S3Tables.Model.EncryptionConfiguration();
            System.String requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn = cmdletContext.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption.KmsKeyArn = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_EncryptionIsNull = false;
            }
            Amazon.S3Tables.SSEAlgorithm requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm = cmdletContext.StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption.SseAlgorithm = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_EncryptionIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_EncryptionIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination.Encryption = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination_storageLensConfiguration_DataExport_StorageLensTableDestination_Encryption;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestinationIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestinationIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport.StorageLensTableDestination = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_StorageLensTableDestination;
                requestStorageLensConfiguration_storageLensConfiguration_DataExportIsNull = false;
            }
            Amazon.S3Tables.Model.S3BucketDestination requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination = null;
            
             // populate S3BucketDestination
            var requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination = new Amazon.S3Tables.Model.S3BucketDestination();
            System.String requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_AccountId = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_AccountId != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_AccountId = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_AccountId;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_AccountId != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination.AccountId = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_AccountId;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = false;
            }
            System.String requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Arn = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Arn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Arn = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Arn;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Arn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination.Arn = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Arn;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = false;
            }
            Amazon.S3Tables.StorageLensOutputFormat requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Format = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Format != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Format = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Format;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Format != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination.Format = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Format;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = false;
            }
            Amazon.S3Tables.StorageLensOutputSchemaVersion requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination.OutputSchemaVersion = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = false;
            }
            System.String requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Prefix = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Prefix != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Prefix = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Prefix;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Prefix != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination.Prefix = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Prefix;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = false;
            }
            Amazon.S3Tables.Model.EncryptionConfiguration requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption = null;
            
             // populate Encryption
            var requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_EncryptionIsNull = true;
            requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption = new Amazon.S3Tables.Model.EncryptionConfiguration();
            System.String requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption.KmsKeyArn = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_EncryptionIsNull = false;
            }
            Amazon.S3Tables.SSEAlgorithm requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm = null;
            if (cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm = cmdletContext.StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption.SseAlgorithm = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_storageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_EncryptionIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_EncryptionIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination.Encryption = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination_storageLensConfiguration_DataExport_S3BucketDestination_Encryption;
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestinationIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination != null)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport.S3BucketDestination = requestStorageLensConfiguration_storageLensConfiguration_DataExport_storageLensConfiguration_DataExport_S3BucketDestination;
                requestStorageLensConfiguration_storageLensConfiguration_DataExportIsNull = false;
            }
             // determine if requestStorageLensConfiguration_storageLensConfiguration_DataExport should be set to null
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExportIsNull)
            {
                requestStorageLensConfiguration_storageLensConfiguration_DataExport = null;
            }
            if (requestStorageLensConfiguration_storageLensConfiguration_DataExport != null)
            {
                request.StorageLensConfiguration.DataExport = requestStorageLensConfiguration_storageLensConfiguration_DataExport;
                requestStorageLensConfigurationIsNull = false;
            }
             // determine if request.StorageLensConfiguration should be set to null
            if (requestStorageLensConfigurationIsNull)
            {
                request.StorageLensConfiguration = null;
            }
            if (cmdletContext.StorageLensId != null)
            {
                request.StorageLensId = cmdletContext.StorageLensId;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
            CmdletOutput output;
            
            // issue call
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            try
            {
                var response = CallAWSServiceOperation(client, request);
                object pipelineOutput = null;
                pipelineOutput = cmdletContext.Select(response, this);
                output = new CmdletOutput
                {
                    PipelineOutput = pipelineOutput,
                    ServiceResponse = response
                };
            }
            catch (Exception e)
            {
                output = new CmdletOutput { ErrorResponse = e };
            }
            
            return output;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.S3Tables.Model.PutStorageLensConfigurationResponse CallAWSServiceOperation(IAmazonS3Tables client, Amazon.S3Tables.Model.PutStorageLensConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon S3 Tables", "PutStorageLensConfiguration");
            try
            {
                return client.PutStorageLensConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
            }
            catch (AmazonServiceException exc)
            {
                var webException = exc.InnerException as System.Net.WebException;
                if (webException != null)
                {
                    throw new Exception(Utils.Common.FormatNameResolutionFailureMessage(client.Config, webException.Message), webException);
                }
                throw;
            }
        }
        
        #endregion
        
        internal partial class CmdletContext : ExecutorContext
        {
            public List<System.String> StorageLensConfiguration_AdvancedMetricsCategory { get; set; }
            public System.String StorageLensConfiguration_AwsOrg_Arn { get; set; }
            public System.Boolean? StorageLensConfiguration_DataExport_CloudWatchMetrics_IsEnabled { get; set; }
            public System.String StorageLensConfiguration_DataExport_S3BucketDestination_AccountId { get; set; }
            public System.String StorageLensConfiguration_DataExport_S3BucketDestination_Arn { get; set; }
            public System.String StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_KmsKeyArn { get; set; }
            public Amazon.S3Tables.SSEAlgorithm StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm { get; set; }
            public Amazon.S3Tables.StorageLensOutputFormat StorageLensConfiguration_DataExport_S3BucketDestination_Format { get; set; }
            public Amazon.S3Tables.StorageLensOutputSchemaVersion StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion { get; set; }
            public System.String StorageLensConfiguration_DataExport_S3BucketDestination_Prefix { get; set; }
            public System.String StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_KmsKeyArn { get; set; }
            public Amazon.S3Tables.SSEAlgorithm StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm { get; set; }
            public System.Boolean? StorageLensConfiguration_DataExport_StorageLensTableDestination_IsEnabled { get; set; }
            public List<System.String> StorageLensConfiguration_Exclude_Region { get; set; }
            public List<System.String> StorageLensConfiguration_Exclude_TableBucket { get; set; }
            public System.String StorageLensConfiguration_Id { get; set; }
            public List<System.String> StorageLensConfiguration_Include_Region { get; set; }
            public List<System.String> StorageLensConfiguration_Include_TableBucket { get; set; }
            public System.Boolean? StorageLensConfiguration_IsEnabled { get; set; }
            public System.String StorageLensConfiguration_StorageLensArn { get; set; }
            public System.String StorageLensId { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.S3Tables.Model.PutStorageLensConfigurationResponse, WriteS3TStorageLensConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Arn;
        }
        
    }
}
