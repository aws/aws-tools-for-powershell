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
    /// Creates an agent context over one or more connections. Creation is asynchronous. GetAgentContext
    /// returns its status.
    /// </summary>
    [Cmdlet("New", "CTXAgentContext", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.CreateAgentContextResponse")]
    [AWSCmdlet("Calls the AWS Context CreateAgentContext API operation.", Operation = new[] {"CreateAgentContext"}, SelectReturnType = typeof(Amazon.Context.Model.CreateAgentContextResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.CreateAgentContextResponse",
        "This cmdlet returns an Amazon.Context.Model.CreateAgentContextResponse object containing multiple properties."
    )]
    public partial class NewCTXAgentContextCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ConnectionMapping
        /// <summary>
        /// <para>
        /// <para>The connection mappings for this agent context, up to 20. CreateAgentContext requires
        /// at least one: an empty list returns <c>ValidationException</c>. Each entry binds a
        /// connection to one or more ontologies, optionally scoped by a data filter, extraction
        /// depth, and path segments. Each referenced connection must exist, be owned by your
        /// account, and be <c>ACTIVE</c>. Order is significant. When several connections reach
        /// the same AWS Glue Data Catalog table, AWS Context tries the connection mapped first,
        /// with its own access, and then the next.</para><para />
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
        [Alias("ConnectionMappings")]
        public Amazon.Context.Model.ConnectionMapping[] ConnectionMapping { get; set; }
        #endregion
        
        #region Parameter CurationPolicyId
        /// <summary>
        /// <para>
        /// <para>Curation policies to associate with the new agent context, as IDs or ARNs, instead
        /// of the default curation policies. If you omit it or the list is empty, AWS Context
        /// associates the default curation policies. Each policy must be <c>ACTIVE</c> and owned
        /// by your account, and you need <c>context:AssociateCurationPolicy</c> permission on
        /// each. AWS Context checks both again on a <c>clientToken</c> retry. If a policy doesn't
        /// exist, the request fails with <c>ResourceNotFoundException</c>. If one has been deleted,
        /// it fails with <c>ConflictException</c>. Change the policies later with AssociateCurationPolicy
        /// and DisassociateCurationPolicy.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CurationPolicyIds")]
        public System.String[] CurationPolicyId { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>Optional human-readable description of the agent context. An empty string is the same
        /// as none.</para>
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
        /// <para>Optional. The name of the agent context. If you omit it, the name is <c>default</c>.
        /// You can change it later with UpdateAgentContext.</para>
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
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to add to the agent context when you create it: up to 200 in the request, of
        /// which at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags,
        /// you also need <c>context:TagResource</c> permission on the new agent context. If you
        /// specify more than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>,
        /// as on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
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
        /// <para>Optional identity sources to trust in addition to your account. At most 100 unique
        /// entries, each with exactly one member. Order is not significant. An empty list and
        /// an absent member are the same value: only your account is trusted. You can change
        /// it with UpdateAgentContext.</para><para />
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
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>Client idempotency token. The AWS SDKs generate one when it is absent. An identical
        /// request with the same token returns the existing agent context. The same token with
        /// a different request returns ValidationException. <c>trustedIdentitySources</c> with
        /// the same entries in another order is the same request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.CreateAgentContextResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.CreateAgentContextResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CTXAgentContext (CreateAgentContext)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.CreateAgentContextResponse, NewCTXAgentContextCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            if (this.ConnectionMapping != null)
            {
                context.ConnectionMapping = new List<Amazon.Context.Model.ConnectionMapping>(this.ConnectionMapping);
            }
            #if MODULAR
            if (this.ConnectionMapping == null && ParameterWasBound(nameof(this.ConnectionMapping)))
            {
                WriteWarning("You are passing $null as a value for parameter ConnectionMapping which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.CurationPolicyId != null)
            {
                context.CurationPolicyId = new List<System.String>(this.CurationPolicyId);
            }
            context.Description = this.Description;
            context.EntityResolutionConfig_Status = this.EntityResolutionConfig_Status;
            context.Name = this.Name;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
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
            var request = new Amazon.Context.Model.CreateAgentContextRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.ConnectionMapping != null)
            {
                request.ConnectionMappings = cmdletContext.ConnectionMapping;
            }
            if (cmdletContext.CurationPolicyId != null)
            {
                request.CurationPolicyIds = cmdletContext.CurationPolicyId;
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
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.Context.Model.CreateAgentContextResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.CreateAgentContextRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "CreateAgentContext");
            try
            {
                return client.CreateAgentContextAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public List<Amazon.Context.Model.ConnectionMapping> ConnectionMapping { get; set; }
            public List<System.String> CurationPolicyId { get; set; }
            public System.String Description { get; set; }
            public Amazon.Context.EntityResolutionStatus EntityResolutionConfig_Status { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public Amazon.Context.ContextAgentTracesStatus TraceAnalysisConfig_IncludeContextAgentTrace { get; set; }
            public Amazon.Context.TraceAnalysisStatus TraceAnalysisConfig_Status { get; set; }
            public System.String TraceAnalysisConfig_TraceAnalysisRole { get; set; }
            public List<Amazon.Context.Model.TrustedIdentitySource> TrustedIdentitySource { get; set; }
            public System.String WorkforceSignInConfig_SignInUrl { get; set; }
            public Amazon.Context.WorkforceSignInStatus WorkforceSignInConfig_Status { get; set; }
            public System.Func<Amazon.Context.Model.CreateAgentContextResponse, NewCTXAgentContextCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
