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
using Amazon.Context;
using Amazon.Context.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CTX
{
    /// <summary>
    /// Creates a connection to a data source, such as an AWS Glue Data Catalog, an Amazon
    /// Bedrock knowledge base, or a third-party data catalog through an AWS Glue connection.
    /// GetConnection returns the connection's status.
    /// </summary>
    [Cmdlet("New", "CTXConnection", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.CreateConnectionResponse")]
    [AWSCmdlet("Calls the AWS Context CreateConnection API operation.", Operation = new[] {"CreateConnection"}, SelectReturnType = typeof(Amazon.Context.Model.CreateConnectionResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.CreateConnectionResponse",
        "This cmdlet returns an Amazon.Context.Model.CreateConnectionResponse object containing multiple properties."
    )]
    public partial class NewCTXConnectionCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Acknowledgement
        /// <summary>
        /// <para>
        /// <para>The conditions that you acknowledge AWS Context can't honor. Specify <c>CUSTOMER_MANAGED_KEY</c>
        /// when the knowledge base is encrypted with an AWS KMS customer managed key and you
        /// accept that AWS Context stores the ingested data under AWS owned keys. If you omit
        /// it, creating a connection to such a knowledge base fails with <c>ValidationException</c>.
        /// An unknown or repeated value also fails with <c>ValidationException</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Acknowledgements")]
        public System.String[] Acknowledgement { get; set; }
        #endregion
        
        #region Parameter DataSource_Location_Arn
        /// <summary>
        /// <para>
        /// <para>The ARN of the data source. Its account segment must be your account when you create
        /// the connection.</para>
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
        public System.String DataSource_Location_Arn { get; set; }
        #endregion
        
        #region Parameter SyncSchedule_CronExpression
        /// <summary>
        /// <para>
        /// <para>Not supported. Catalog synchronization doesn't support cron schedules, so publishing
        /// a connection with this member returns <c>ValidationException</c>. Use <c>frequency</c>
        /// instead.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyncSchedule_CronExpression { get; set; }
        #endregion
        
        #region Parameter SyncSchedule_Frequency
        /// <summary>
        /// <para>
        /// <para>How often catalog synchronization runs. AWS Glue determines the schedule's start time.
        /// Valid values:</para><ul><li><para><c>HOURLY</c> - Every 60 minutes.</para></li><li><para><c>DAILY</c> - Every 1,440 minutes.</para></li><li><para><c>WEEKLY</c> - Not supported. You can save this value on a connection created with
        /// <c>publish</c> set to <c>false</c>, but publishing the connection with this value
        /// returns <c>ValidationException</c>.</para></li><li><para><c>MONTHLY</c> - Not supported. You can save this value on a connection created with
        /// <c>publish</c> set to <c>false</c>, but publishing the connection with this value
        /// returns <c>ValidationException</c>.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.SyncFrequency")]
        public Amazon.Context.SyncFrequency SyncSchedule_Frequency { get; set; }
        #endregion
        
        #region Parameter GlueConnectionMapping
        /// <summary>
        /// <para>
        /// <para>The AWS Glue connection to use for each <c>redshiftNamespace</c>, each <c>rdsInstance</c>
        /// and <c>rdsDatabase</c> pair, or each <c>snowflakeDatabase</c> in <c>scope</c>, keyed
        /// by <c>path</c>. Optional. You can specify 0–20 entries. The following rules apply:</para><ul><li><para>Once an entry names a level, every resource of that level in <c>scope</c> needs an
        /// entry. While an entry names <c>rdsInstance</c>, every selector that names an <c>rdsInstance</c>
        /// must also name its <c>rdsDatabase</c>.</para></li><li><para><c>redshiftNamespace</c> and <c>rdsInstance</c> entries require <c>dataSource</c>
        /// to be an AWS Glue Data Catalog ARN. <c>accessConfig.iamRole</c> is optional.</para></li><li><para><c>snowflakeDatabase</c> entries require <c>dataSource</c> to be an AWS Glue connection
        /// ARN.</para></li><li><para>While any entry is present, <c>scope</c> cannot contain a selector that names only
        /// a catalog or a <c>glueService</c>, because such a selector covers every resource of
        /// the catalog or service. Otherwise, a selector with a <c>glueService</c> segment follows
        /// these rules as it would without that segment. An entry's <c>path</c> never names <c>glueService</c>.</para></li><li><para>A selector that names only <c>glueService</c><c>REDSHIFT</c> or <c>RDS</c>, with
        /// no namespace or instance, cannot be combined with any entry. Such a connection reads
        /// only the service's metadata, and you cannot query its data.</para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("GlueConnectionMappings")]
        public Amazon.Context.Model.GlueConnectionMapping[] GlueConnectionMapping { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the connection. Required. You can change it later with UpdateConnection.
        /// Starts with a letter and contains 3–63 ASCII letters, digits, and hyphens.</para>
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
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Publish
        /// <summary>
        /// <para>
        /// <para>Specifies whether to configure catalog synchronization and wait for it to be provisioned
        /// during this call. If you omit it, the default is <c>true</c>. For a <c>DATABRICKS</c>
        /// or <c>SNOWFLAKE</c> connection, <c>false</c> validates only the AWS Glue connection.
        /// The connection is returned as <c>CREATING</c> with <c>subStatus</c><c>GLUE_CONNECTION_VALIDATED</c>,
        /// and you publish it later by calling UpdateConnection with <c>publish</c> set to <c>true</c>.
        /// Ignored for <c>GLUE_DATA_CATALOG</c> and <c>BEDROCK_KNOWLEDGE_BASE</c> connections,
        /// which have no sync job.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Publish { get; set; }
        #endregion
        
        #region Parameter AccessConfig_IamRole_RoleArn
        /// <summary>
        /// <para>
        /// <para>The IAM role that AWS Context assumes to read this connection's data source. The role
        /// must be in your account. AWS Context rejects a role in another account. It has the
        /// same format as <c>ingestionConfig.roleArn</c>. You must have <c>iam:PassRole</c> permission
        /// on the role to pass it to AWS Context. Otherwise, CreateConnection and UpdateConnection
        /// fail with <c>AccessDeniedException</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AccessConfig_IamRole_RoleArn { get; set; }
        #endregion
        
        #region Parameter IngestionConfig_RoleArn
        /// <summary>
        /// <para>
        /// <para>The IAM role in your account that a data producer assumes to push data into this connection's
        /// agent contexts. Your account must own the role.</para>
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
        public System.String IngestionConfig_RoleArn { get; set; }
        #endregion
        
        #region Parameter Scope_Selector
        /// <summary>
        /// <para>
        /// <para>The selectors describing which parts of the data source are in scope.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Scope_Selectors")]
        public Amazon.Context.Model.ResourceSelector[] Scope_Selector { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to add to the connection when you create it: up to 200 in the request, of which
        /// at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags, you also
        /// need <c>context:TagResource</c> permission on the new connection. If you specify more
        /// than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>, as
        /// on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>.</para><para />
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
        
        #region Parameter DataSource_Type
        /// <summary>
        /// <para>
        /// <para>The kind of data source.</para><para>Valid values:</para><ul><li><para><c>GLUE_DATA_CATALOG</c> - An AWS Glue Data Catalog, or an AWS Glue connection that
        /// fronts a federated AWS data source.</para></li><li><para><c>BEDROCK_KNOWLEDGE_BASE</c> - An Amazon Bedrock knowledge base.</para></li><li><para><c>DATABRICKS</c> - A Databricks third-party catalog.</para></li><li><para><c>SNOWFLAKE</c> - A Snowflake third-party catalog.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Context.ConnectionType")]
        public Amazon.Context.ConnectionType DataSource_Type { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A client idempotency token. It is optional, so the AWS SDKs can generate it automatically
        /// and reuse it on retries. A retry with an identical request returns the original connection.
        /// A different request returns <c>ValidationException</c>. <c>acknowledgements</c>, <c>tags</c>
        /// and, once the connection is <c>ACTIVE</c>, <c>publish</c> are not compared with the
        /// original request. A create refused for a missing acknowledgement records no token.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.CreateConnectionResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.CreateConnectionResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Name), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CTXConnection (CreateConnection)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.CreateConnectionResponse, NewCTXConnectionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AccessConfig_IamRole_RoleArn = this.AccessConfig_IamRole_RoleArn;
            if (this.Acknowledgement != null)
            {
                context.Acknowledgement = new List<System.String>(this.Acknowledgement);
            }
            context.ClientToken = this.ClientToken;
            context.DataSource_Location_Arn = this.DataSource_Location_Arn;
            #if MODULAR
            if (this.DataSource_Location_Arn == null && ParameterWasBound(nameof(this.DataSource_Location_Arn)))
            {
                WriteWarning("You are passing $null as a value for parameter DataSource_Location_Arn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DataSource_Type = this.DataSource_Type;
            #if MODULAR
            if (this.DataSource_Type == null && ParameterWasBound(nameof(this.DataSource_Type)))
            {
                WriteWarning("You are passing $null as a value for parameter DataSource_Type which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.GlueConnectionMapping != null)
            {
                context.GlueConnectionMapping = new List<Amazon.Context.Model.GlueConnectionMapping>(this.GlueConnectionMapping);
            }
            context.IngestionConfig_RoleArn = this.IngestionConfig_RoleArn;
            #if MODULAR
            if (this.IngestionConfig_RoleArn == null && ParameterWasBound(nameof(this.IngestionConfig_RoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter IngestionConfig_RoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Publish = this.Publish;
            if (this.Scope_Selector != null)
            {
                context.Scope_Selector = new List<Amazon.Context.Model.ResourceSelector>(this.Scope_Selector);
            }
            context.SyncSchedule_CronExpression = this.SyncSchedule_CronExpression;
            context.SyncSchedule_Frequency = this.SyncSchedule_Frequency;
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
            var request = new Amazon.Context.Model.CreateConnectionRequest();
            
            
             // populate AccessConfig
            var requestAccessConfigIsNull = true;
            request.AccessConfig = new Amazon.Context.Model.AccessConfig();
            Amazon.Context.Model.IamRoleAccess requestAccessConfig_accessConfig_IamRole = null;
            
             // populate IamRole
            var requestAccessConfig_accessConfig_IamRoleIsNull = true;
            requestAccessConfig_accessConfig_IamRole = new Amazon.Context.Model.IamRoleAccess();
            System.String requestAccessConfig_accessConfig_IamRole_accessConfig_IamRole_RoleArn = null;
            if (cmdletContext.AccessConfig_IamRole_RoleArn != null)
            {
                requestAccessConfig_accessConfig_IamRole_accessConfig_IamRole_RoleArn = cmdletContext.AccessConfig_IamRole_RoleArn;
            }
            if (requestAccessConfig_accessConfig_IamRole_accessConfig_IamRole_RoleArn != null)
            {
                requestAccessConfig_accessConfig_IamRole.RoleArn = requestAccessConfig_accessConfig_IamRole_accessConfig_IamRole_RoleArn;
                requestAccessConfig_accessConfig_IamRoleIsNull = false;
            }
             // determine if requestAccessConfig_accessConfig_IamRole should be set to null
            if (requestAccessConfig_accessConfig_IamRoleIsNull)
            {
                requestAccessConfig_accessConfig_IamRole = null;
            }
            if (requestAccessConfig_accessConfig_IamRole != null)
            {
                request.AccessConfig.IamRole = requestAccessConfig_accessConfig_IamRole;
                requestAccessConfigIsNull = false;
            }
             // determine if request.AccessConfig should be set to null
            if (requestAccessConfigIsNull)
            {
                request.AccessConfig = null;
            }
            if (cmdletContext.Acknowledgement != null)
            {
                request.Acknowledgements = cmdletContext.Acknowledgement;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate DataSource
            var requestDataSourceIsNull = true;
            request.DataSource = new Amazon.Context.Model.DataSourceReference();
            Amazon.Context.ConnectionType requestDataSource_dataSource_Type = null;
            if (cmdletContext.DataSource_Type != null)
            {
                requestDataSource_dataSource_Type = cmdletContext.DataSource_Type;
            }
            if (requestDataSource_dataSource_Type != null)
            {
                request.DataSource.Type = requestDataSource_dataSource_Type;
                requestDataSourceIsNull = false;
            }
            Amazon.Context.Model.DataSourceLocation requestDataSource_dataSource_Location = null;
            
             // populate Location
            var requestDataSource_dataSource_LocationIsNull = true;
            requestDataSource_dataSource_Location = new Amazon.Context.Model.DataSourceLocation();
            System.String requestDataSource_dataSource_Location_dataSource_Location_Arn = null;
            if (cmdletContext.DataSource_Location_Arn != null)
            {
                requestDataSource_dataSource_Location_dataSource_Location_Arn = cmdletContext.DataSource_Location_Arn;
            }
            if (requestDataSource_dataSource_Location_dataSource_Location_Arn != null)
            {
                requestDataSource_dataSource_Location.Arn = requestDataSource_dataSource_Location_dataSource_Location_Arn;
                requestDataSource_dataSource_LocationIsNull = false;
            }
             // determine if requestDataSource_dataSource_Location should be set to null
            if (requestDataSource_dataSource_LocationIsNull)
            {
                requestDataSource_dataSource_Location = null;
            }
            if (requestDataSource_dataSource_Location != null)
            {
                request.DataSource.Location = requestDataSource_dataSource_Location;
                requestDataSourceIsNull = false;
            }
             // determine if request.DataSource should be set to null
            if (requestDataSourceIsNull)
            {
                request.DataSource = null;
            }
            if (cmdletContext.GlueConnectionMapping != null)
            {
                request.GlueConnectionMappings = cmdletContext.GlueConnectionMapping;
            }
            
             // populate IngestionConfig
            var requestIngestionConfigIsNull = true;
            request.IngestionConfig = new Amazon.Context.Model.IngestionConfig();
            System.String requestIngestionConfig_ingestionConfig_RoleArn = null;
            if (cmdletContext.IngestionConfig_RoleArn != null)
            {
                requestIngestionConfig_ingestionConfig_RoleArn = cmdletContext.IngestionConfig_RoleArn;
            }
            if (requestIngestionConfig_ingestionConfig_RoleArn != null)
            {
                request.IngestionConfig.RoleArn = requestIngestionConfig_ingestionConfig_RoleArn;
                requestIngestionConfigIsNull = false;
            }
             // determine if request.IngestionConfig should be set to null
            if (requestIngestionConfigIsNull)
            {
                request.IngestionConfig = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Publish != null)
            {
                request.Publish = cmdletContext.Publish.Value;
            }
            
             // populate Scope
            var requestScopeIsNull = true;
            request.Scope = new Amazon.Context.Model.DataSourceScope();
            List<Amazon.Context.Model.ResourceSelector> requestScope_scope_Selector = null;
            if (cmdletContext.Scope_Selector != null)
            {
                requestScope_scope_Selector = cmdletContext.Scope_Selector;
            }
            if (requestScope_scope_Selector != null)
            {
                request.Scope.Selectors = requestScope_scope_Selector;
                requestScopeIsNull = false;
            }
             // determine if request.Scope should be set to null
            if (requestScopeIsNull)
            {
                request.Scope = null;
            }
            
             // populate SyncSchedule
            var requestSyncScheduleIsNull = true;
            request.SyncSchedule = new Amazon.Context.Model.SyncSchedule();
            System.String requestSyncSchedule_syncSchedule_CronExpression = null;
            if (cmdletContext.SyncSchedule_CronExpression != null)
            {
                requestSyncSchedule_syncSchedule_CronExpression = cmdletContext.SyncSchedule_CronExpression;
            }
            if (requestSyncSchedule_syncSchedule_CronExpression != null)
            {
                request.SyncSchedule.CronExpression = requestSyncSchedule_syncSchedule_CronExpression;
                requestSyncScheduleIsNull = false;
            }
            Amazon.Context.SyncFrequency requestSyncSchedule_syncSchedule_Frequency = null;
            if (cmdletContext.SyncSchedule_Frequency != null)
            {
                requestSyncSchedule_syncSchedule_Frequency = cmdletContext.SyncSchedule_Frequency;
            }
            if (requestSyncSchedule_syncSchedule_Frequency != null)
            {
                request.SyncSchedule.Frequency = requestSyncSchedule_syncSchedule_Frequency;
                requestSyncScheduleIsNull = false;
            }
             // determine if request.SyncSchedule should be set to null
            if (requestSyncScheduleIsNull)
            {
                request.SyncSchedule = null;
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
        
        private Amazon.Context.Model.CreateConnectionResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.CreateConnectionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "CreateConnection");
            try
            {
                return client.CreateConnectionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AccessConfig_IamRole_RoleArn { get; set; }
            public List<System.String> Acknowledgement { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DataSource_Location_Arn { get; set; }
            public Amazon.Context.ConnectionType DataSource_Type { get; set; }
            public List<Amazon.Context.Model.GlueConnectionMapping> GlueConnectionMapping { get; set; }
            public System.String IngestionConfig_RoleArn { get; set; }
            public System.String Name { get; set; }
            public System.Boolean? Publish { get; set; }
            public List<Amazon.Context.Model.ResourceSelector> Scope_Selector { get; set; }
            public System.String SyncSchedule_CronExpression { get; set; }
            public Amazon.Context.SyncFrequency SyncSchedule_Frequency { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.Context.Model.CreateConnectionResponse, NewCTXConnectionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
