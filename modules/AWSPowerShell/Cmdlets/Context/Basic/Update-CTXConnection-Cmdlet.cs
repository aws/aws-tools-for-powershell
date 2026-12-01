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
    /// Updates a connection's configuration.
    /// </summary>
    [Cmdlet("Update", "CTXConnection", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.UpdateConnectionResponse")]
    [AWSCmdlet("Calls the AWS Context UpdateConnection API operation.", Operation = new[] {"UpdateConnection"}, SelectReturnType = typeof(Amazon.Context.Model.UpdateConnectionResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.UpdateConnectionResponse",
        "This cmdlet returns an Amazon.Context.Model.UpdateConnectionResponse object containing multiple properties."
    )]
    public partial class UpdateCTXConnectionCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ConnectionId
        /// <summary>
        /// <para>
        /// <para>The connection to update, by its ID (which starts with <c>conn-</c>) or its ARN.</para>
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
        public System.String ConnectionId { get; set; }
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
        /// <para>The AWS Glue connection for each <c>redshiftNamespace</c>, and for each <c>rdsInstance</c>
        /// and <c>rdsDatabase</c> pair, in <c>scope</c>. If you omit it, the stored list is kept.
        /// A list replaces the stored list, and an empty list clears it. If the update changes
        /// <c>scope</c>, or changes the role of a connection to another account's catalog, AWS
        /// Context validates the kept list again. The rules are those of <c>CreateConnectionRequest.glueConnectionMappings</c>.
        /// You can't change the list of a <c>SNOWFLAKE</c> connection, which is keyed by <c>snowflakeDatabase</c>:
        /// omit it or send it unchanged.</para><para />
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
        /// <para>The new name. If you omit it, the name is unchanged.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Publish
        /// <summary>
        /// <para>
        /// <para>Specifies whether to publish a third-party connection created with <c>publish: false</c>.
        /// If <c>true</c>, AWS Context configures catalog synchronization. The connection moves
        /// to ACTIVE when AWS Glue finishes provisioning the managed crawler. This has no effect
        /// on an ACTIVE connection. <c>false</c> is not accepted, because a connection can't
        /// be unpublished. Delete the connection instead.</para>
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.UpdateConnectionResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.UpdateConnectionResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ConnectionId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-CTXConnection (UpdateConnection)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.UpdateConnectionResponse, UpdateCTXConnectionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AccessConfig_IamRole_RoleArn = this.AccessConfig_IamRole_RoleArn;
            context.ConnectionId = this.ConnectionId;
            #if MODULAR
            if (this.ConnectionId == null && ParameterWasBound(nameof(this.ConnectionId)))
            {
                WriteWarning("You are passing $null as a value for parameter ConnectionId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            context.Publish = this.Publish;
            if (this.Scope_Selector != null)
            {
                context.Scope_Selector = new List<Amazon.Context.Model.ResourceSelector>(this.Scope_Selector);
            }
            context.SyncSchedule_CronExpression = this.SyncSchedule_CronExpression;
            context.SyncSchedule_Frequency = this.SyncSchedule_Frequency;
            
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
            var request = new Amazon.Context.Model.UpdateConnectionRequest();
            
            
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
            if (cmdletContext.ConnectionId != null)
            {
                request.ConnectionId = cmdletContext.ConnectionId;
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
        
        private Amazon.Context.Model.UpdateConnectionResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.UpdateConnectionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "UpdateConnection");
            try
            {
                return client.UpdateConnectionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ConnectionId { get; set; }
            public List<Amazon.Context.Model.GlueConnectionMapping> GlueConnectionMapping { get; set; }
            public System.String IngestionConfig_RoleArn { get; set; }
            public System.String Name { get; set; }
            public System.Boolean? Publish { get; set; }
            public List<Amazon.Context.Model.ResourceSelector> Scope_Selector { get; set; }
            public System.String SyncSchedule_CronExpression { get; set; }
            public Amazon.Context.SyncFrequency SyncSchedule_Frequency { get; set; }
            public System.Func<Amazon.Context.Model.UpdateConnectionResponse, UpdateCTXConnectionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
