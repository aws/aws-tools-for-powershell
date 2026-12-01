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
    /// Updates an agent context's configuration.
    /// </summary>
    [Cmdlet("Update", "CTXAgentContext", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.UpdateAgentContextResponse")]
    [AWSCmdlet("Calls the AWS Context UpdateAgentContext API operation.", Operation = new[] {"UpdateAgentContext"}, SelectReturnType = typeof(Amazon.Context.Model.UpdateAgentContextResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.UpdateAgentContextResponse",
        "This cmdlet returns an Amazon.Context.Model.UpdateAgentContextResponse object containing multiple properties."
    )]
    public partial class UpdateCTXAgentContextCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context to update, by its ID or ARN.</para>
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
        public System.String AgentContextId { get; set; }
        #endregion
        
        #region Parameter ConnectionMapping
        /// <summary>
        /// <para>
        /// <para>The connection mappings for this agent context, 0–20 entries. If you provide a list,
        /// it replaces the stored set: AWS Context removes entries that are not in the list,
        /// adds new entries, and overwrites retained entries with exactly the values that you
        /// provide, without merging fields. An empty list removes all connection links. If you
        /// omit this member, the existing links are unchanged.</para><para>Each newly referenced connection must exist, be owned by your account, and be <c>ACTIVE</c>.
        /// Order is significant. When several connections reach the same AWS Glue Data Catalog
        /// table, AWS Context tries the connection mapped first, with its own access, and then
        /// the next.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ConnectionMappings")]
        public Amazon.Context.Model.ConnectionMapping[] ConnectionMapping { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The new description. Absent leaves the description unchanged. An empty string removes
        /// it.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter TraceAnalysisConfig_IncludeContextAgentTrace
        /// <summary>
        /// <para>
        /// <para>Specifies whether trace analysis includes traces from the agents built into AWS Context,
        /// such as the retrieval agent. Uses <c>traceAnalysisRole</c> and takes effect only while
        /// <c>status</c> is <c>ENABLED</c>. An agent context that has never set it reads <c>ENABLED</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TraceAnalysisConfig_IncludeContextAgentTraces")]
        [AWSConstantClassSource("Amazon.Context.ContextAgentTracesStatus")]
        public Amazon.Context.ContextAgentTracesStatus TraceAnalysisConfig_IncludeContextAgentTrace { get; set; }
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
        
        #region Parameter WorkforceSignInConfig_SignInUrl
        /// <summary>
        /// <para>
        /// <para>The URL that starts a sign-in to your AWS application at the identity provider. For
        /// example, an Okta application link, a Microsoft Entra My Apps link, or an IAM Identity
        /// Center access portal URL. HTTPS only, a single line with no whitespace, 9 to 2048
        /// characters. Sent alone, it replaces the stored URL and turns sign-in ENABLED. It cannot
        /// be sent together with <c>status</c> DISABLED in the same request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkforceSignInConfig_SignInUrl { get; set; }
        #endregion
        
        #region Parameter EntityResolutionConfig_Status
        /// <summary>
        /// <para>
        /// <para>Specifies whether entity resolution and AWS Glue Data Catalog grounding run. A resource
        /// that has never set it reads ENABLED. DISABLED stops new runs. A run already started
        /// finishes its current step, and a grounding pass that spans several steps stops at
        /// the next one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.EntityResolutionStatus")]
        public Amazon.Context.EntityResolutionStatus EntityResolutionConfig_Status { get; set; }
        #endregion
        
        #region Parameter TraceAnalysisConfig_Status
        /// <summary>
        /// <para>
        /// <para>Specifies whether you allow AWS Context to use <c>traceAnalysisRole</c> to analyze
        /// this agent context's agent traces, and to capture its own agents' traces as <c>includeContextAgentTraces</c>
        /// specifies. Defaults to <c>ENABLED</c> when you set <c>traceAnalysisConfig</c> on CreateAgentContext.
        /// Setting it to <c>ENABLED</c> requires <c>traceAnalysisRole</c>. Setting it to <c>DISABLED</c>
        /// removes the role. An agent context that has never set it reads <c>ENABLED</c> when
        /// it has a <c>traceAnalysisRole</c>, and <c>DISABLED</c> otherwise.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.TraceAnalysisStatus")]
        public Amazon.Context.TraceAnalysisStatus TraceAnalysisConfig_Status { get; set; }
        #endregion
        
        #region Parameter WorkforceSignInConfig_Status
        /// <summary>
        /// <para>
        /// <para>Whether workforce sign-in is on. Reads ENABLED while a <c>signInUrl</c> is stored,
        /// DISABLED otherwise. On Create, a config with a <c>signInUrl</c> defaults to ENABLED.
        /// On Update, DISABLED removes the stored <c>signInUrl</c>. ENABLED requires a <c>signInUrl</c>,
        /// supplied in the same request or already stored on the resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.WorkforceSignInStatus")]
        public Amazon.Context.WorkforceSignInStatus WorkforceSignInConfig_Status { get; set; }
        #endregion
        
        #region Parameter TraceAnalysisConfig_TraceAnalysisRole
        /// <summary>
        /// <para>
        /// <para>The IAM role that AWS Context assumes to access the agent context's connected source
        /// data when it analyzes agent traces. The role must be in the same account as the agent
        /// context. Its trust policy must allow the AWS Context service principal, with <c>aws:SourceArn</c>
        /// set to the agent context's ARN and <c>aws:SourceAccount</c> set to its account. You
        /// must have <c>iam:PassRole</c> permission on the role to pass it to AWS Context. Otherwise,
        /// the request fails with <c>AccessDeniedException</c>. Required to set <c>status</c>
        /// to <c>ENABLED</c>. You can't set it while <c>status</c> is <c>DISABLED</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TraceAnalysisConfig_TraceAnalysisRole { get; set; }
        #endregion
        
        #region Parameter TrustedIdentitySource
        /// <summary>
        /// <para>
        /// <para>Identity sources to trust in addition to your account. A present list replaces the
        /// stored list, <c>[]</c> clears it so only your account is trusted, and an absent field
        /// leaves it unchanged. Order is not significant: a list with the stored entries in another
        /// order changes nothing. A change takes effect within about a minute.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TrustedIdentitySources")]
        public Amazon.Context.Model.TrustedIdentitySource[] TrustedIdentitySource { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.UpdateAgentContextResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.UpdateAgentContextResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentContextId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-CTXAgentContext (UpdateAgentContext)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.UpdateAgentContextResponse, UpdateCTXAgentContextCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.ConnectionMapping != null)
            {
                context.ConnectionMapping = new List<Amazon.Context.Model.ConnectionMapping>(this.ConnectionMapping);
            }
            context.Description = this.Description;
            context.EntityResolutionConfig_Status = this.EntityResolutionConfig_Status;
            context.Name = this.Name;
            context.TraceAnalysisConfig_IncludeContextAgentTrace = this.TraceAnalysisConfig_IncludeContextAgentTrace;
            context.TraceAnalysisConfig_Status = this.TraceAnalysisConfig_Status;
            context.TraceAnalysisConfig_TraceAnalysisRole = this.TraceAnalysisConfig_TraceAnalysisRole;
            if (this.TrustedIdentitySource != null)
            {
                context.TrustedIdentitySource = new List<Amazon.Context.Model.TrustedIdentitySource>(this.TrustedIdentitySource);
            }
            context.WorkforceSignInConfig_SignInUrl = this.WorkforceSignInConfig_SignInUrl;
            context.WorkforceSignInConfig_Status = this.WorkforceSignInConfig_Status;
            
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
            var request = new Amazon.Context.Model.UpdateAgentContextRequest();
            
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            if (cmdletContext.ConnectionMapping != null)
            {
                request.ConnectionMappings = cmdletContext.ConnectionMapping;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate EntityResolutionConfig
            var requestEntityResolutionConfigIsNull = true;
            request.EntityResolutionConfig = new Amazon.Context.Model.EntityResolutionConfig();
            Amazon.Context.EntityResolutionStatus requestEntityResolutionConfig_entityResolutionConfig_Status = null;
            if (cmdletContext.EntityResolutionConfig_Status != null)
            {
                requestEntityResolutionConfig_entityResolutionConfig_Status = cmdletContext.EntityResolutionConfig_Status;
            }
            if (requestEntityResolutionConfig_entityResolutionConfig_Status != null)
            {
                request.EntityResolutionConfig.Status = requestEntityResolutionConfig_entityResolutionConfig_Status;
                requestEntityResolutionConfigIsNull = false;
            }
             // determine if request.EntityResolutionConfig should be set to null
            if (requestEntityResolutionConfigIsNull)
            {
                request.EntityResolutionConfig = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate TraceAnalysisConfig
            var requestTraceAnalysisConfigIsNull = true;
            request.TraceAnalysisConfig = new Amazon.Context.Model.TraceAnalysisConfig();
            Amazon.Context.ContextAgentTracesStatus requestTraceAnalysisConfig_traceAnalysisConfig_IncludeContextAgentTrace = null;
            if (cmdletContext.TraceAnalysisConfig_IncludeContextAgentTrace != null)
            {
                requestTraceAnalysisConfig_traceAnalysisConfig_IncludeContextAgentTrace = cmdletContext.TraceAnalysisConfig_IncludeContextAgentTrace;
            }
            if (requestTraceAnalysisConfig_traceAnalysisConfig_IncludeContextAgentTrace != null)
            {
                request.TraceAnalysisConfig.IncludeContextAgentTraces = requestTraceAnalysisConfig_traceAnalysisConfig_IncludeContextAgentTrace;
                requestTraceAnalysisConfigIsNull = false;
            }
            Amazon.Context.TraceAnalysisStatus requestTraceAnalysisConfig_traceAnalysisConfig_Status = null;
            if (cmdletContext.TraceAnalysisConfig_Status != null)
            {
                requestTraceAnalysisConfig_traceAnalysisConfig_Status = cmdletContext.TraceAnalysisConfig_Status;
            }
            if (requestTraceAnalysisConfig_traceAnalysisConfig_Status != null)
            {
                request.TraceAnalysisConfig.Status = requestTraceAnalysisConfig_traceAnalysisConfig_Status;
                requestTraceAnalysisConfigIsNull = false;
            }
            System.String requestTraceAnalysisConfig_traceAnalysisConfig_TraceAnalysisRole = null;
            if (cmdletContext.TraceAnalysisConfig_TraceAnalysisRole != null)
            {
                requestTraceAnalysisConfig_traceAnalysisConfig_TraceAnalysisRole = cmdletContext.TraceAnalysisConfig_TraceAnalysisRole;
            }
            if (requestTraceAnalysisConfig_traceAnalysisConfig_TraceAnalysisRole != null)
            {
                request.TraceAnalysisConfig.TraceAnalysisRole = requestTraceAnalysisConfig_traceAnalysisConfig_TraceAnalysisRole;
                requestTraceAnalysisConfigIsNull = false;
            }
             // determine if request.TraceAnalysisConfig should be set to null
            if (requestTraceAnalysisConfigIsNull)
            {
                request.TraceAnalysisConfig = null;
            }
            if (cmdletContext.TrustedIdentitySource != null)
            {
                request.TrustedIdentitySources = cmdletContext.TrustedIdentitySource;
            }
            
             // populate WorkforceSignInConfig
            var requestWorkforceSignInConfigIsNull = true;
            request.WorkforceSignInConfig = new Amazon.Context.Model.WorkforceSignInConfig();
            System.String requestWorkforceSignInConfig_workforceSignInConfig_SignInUrl = null;
            if (cmdletContext.WorkforceSignInConfig_SignInUrl != null)
            {
                requestWorkforceSignInConfig_workforceSignInConfig_SignInUrl = cmdletContext.WorkforceSignInConfig_SignInUrl;
            }
            if (requestWorkforceSignInConfig_workforceSignInConfig_SignInUrl != null)
            {
                request.WorkforceSignInConfig.SignInUrl = requestWorkforceSignInConfig_workforceSignInConfig_SignInUrl;
                requestWorkforceSignInConfigIsNull = false;
            }
            Amazon.Context.WorkforceSignInStatus requestWorkforceSignInConfig_workforceSignInConfig_Status = null;
            if (cmdletContext.WorkforceSignInConfig_Status != null)
            {
                requestWorkforceSignInConfig_workforceSignInConfig_Status = cmdletContext.WorkforceSignInConfig_Status;
            }
            if (requestWorkforceSignInConfig_workforceSignInConfig_Status != null)
            {
                request.WorkforceSignInConfig.Status = requestWorkforceSignInConfig_workforceSignInConfig_Status;
                requestWorkforceSignInConfigIsNull = false;
            }
             // determine if request.WorkforceSignInConfig should be set to null
            if (requestWorkforceSignInConfigIsNull)
            {
                request.WorkforceSignInConfig = null;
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
        
        private Amazon.Context.Model.UpdateAgentContextResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.UpdateAgentContextRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "UpdateAgentContext");
            try
            {
                return client.UpdateAgentContextAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AgentContextId { get; set; }
            public List<Amazon.Context.Model.ConnectionMapping> ConnectionMapping { get; set; }
            public System.String Description { get; set; }
            public Amazon.Context.EntityResolutionStatus EntityResolutionConfig_Status { get; set; }
            public System.String Name { get; set; }
            public Amazon.Context.ContextAgentTracesStatus TraceAnalysisConfig_IncludeContextAgentTrace { get; set; }
            public Amazon.Context.TraceAnalysisStatus TraceAnalysisConfig_Status { get; set; }
            public System.String TraceAnalysisConfig_TraceAnalysisRole { get; set; }
            public List<Amazon.Context.Model.TrustedIdentitySource> TrustedIdentitySource { get; set; }
            public System.String WorkforceSignInConfig_SignInUrl { get; set; }
            public Amazon.Context.WorkforceSignInStatus WorkforceSignInConfig_Status { get; set; }
            public System.Func<Amazon.Context.Model.UpdateAgentContextResponse, UpdateCTXAgentContextCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
