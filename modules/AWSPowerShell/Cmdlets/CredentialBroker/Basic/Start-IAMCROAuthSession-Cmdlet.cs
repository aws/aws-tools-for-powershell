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
using Amazon.CredentialBroker;
using Amazon.CredentialBroker.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAMCR
{
    /// <summary>
    /// Starts a consent session so an end user can authorize the broker to obtain tokens
    /// on their behalf. Returns a URL to send the user's browser to, and a handle identifying
    /// the session.
    /// 
    ///  
    /// <para>
    /// Call this when GetOAuthToken returns no token for a provider that requires user consent.
    /// When a valid token is already available, this returns it directly and no consent is
    /// needed.
    /// </para><para>
    /// The operation is not idempotent and takes no idempotency token: it is an OAuth consent-flow
    /// step rather than durable resource creation. A replayed session is rejected by <c>CompleteOAuthSessionBinding</c>
    /// with <c>SESSION_STATE_CONFLICT</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Start", "IAMCROAuthSession", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CredentialBroker.Model.StartOAuthSessionResponse")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker StartOAuthSession API operation.", Operation = new[] {"StartOAuthSession"}, SelectReturnType = typeof(Amazon.CredentialBroker.Model.StartOAuthSessionResponse))]
    [AWSCmdletOutput("Amazon.CredentialBroker.Model.StartOAuthSessionResponse",
        "This cmdlet returns an Amazon.CredentialBroker.Model.StartOAuthSessionResponse object containing multiple properties."
    )]
    public partial class StartIAMCROAuthSessionCmdlet : AmazonCredentialBrokerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Audience
        /// <summary>
        /// <para>
        /// <para>Audience values (RFC 8693) naming the intended recipients of this token. Omit unless
        /// the authorization server requires them.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Audiences")]
        public System.String[] Audience { get; set; }
        #endregion
        
        #region Parameter CredentialProviderArn
        /// <summary>
        /// <para>
        /// <para>Amazon Resource Name of the credential provider the user is granting consent for.</para>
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
        public System.String CredentialProviderArn { get; set; }
        #endregion
        
        #region Parameter CustomParameter
        /// <summary>
        /// <para>
        /// <para>Extra parameters to include in the request to the authorization server, for vendor
        /// extensions. Added to the standard OAuth parameters; they never override them.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CustomParameters")]
        public System.Collections.Hashtable CustomParameter { get; set; }
        #endregion
        
        #region Parameter CustomState
        /// <summary>
        /// <para>
        /// <para>An opaque string of your own that is sent back to your session-binding URL unchanged.
        /// Use it to tie the response to the request you issued, so your handler can reject a
        /// response it did not initiate.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CustomState { get; set; }
        #endregion
        
        #region Parameter Resource
        /// <summary>
        /// <para>
        /// <para>Resource indicators (RFC 8707) naming the APIs this token is for. Omit unless the
        /// authorization server requires them.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Resources")]
        public System.String[] Resource { get; set; }
        #endregion
        
        #region Parameter Scope
        /// <summary>
        /// <para>
        /// <para>The OAuth scopes to request from the authorization server.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Scopes")]
        public System.String[] Scope { get; set; }
        #endregion
        
        #region Parameter SessionBindingUrl
        /// <summary>
        /// <para>
        /// <para>The URL the end user's browser is returned to once they have responded to the consent
        /// prompt. Must match one of the session-binding URLs allowed on the provider.</para>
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
        public System.String SessionBindingUrl { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBroker.Model.StartOAuthSessionResponse).
        /// Specifying the name of a property of type Amazon.CredentialBroker.Model.StartOAuthSessionResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.CredentialProviderArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Start-IAMCROAuthSession (StartOAuthSession)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBroker.Model.StartOAuthSessionResponse, StartIAMCROAuthSessionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Audience != null)
            {
                context.Audience = new List<System.String>(this.Audience);
            }
            context.CredentialProviderArn = this.CredentialProviderArn;
            #if MODULAR
            if (this.CredentialProviderArn == null && ParameterWasBound(nameof(this.CredentialProviderArn)))
            {
                WriteWarning("You are passing $null as a value for parameter CredentialProviderArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.CustomParameter != null)
            {
                context.CustomParameter = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.CustomParameter.Keys)
                {
                    context.CustomParameter.Add((String)hashKey, (System.String)(this.CustomParameter[hashKey]));
                }
            }
            context.CustomState = this.CustomState;
            if (this.Resource != null)
            {
                context.Resource = new List<System.String>(this.Resource);
            }
            if (this.Scope != null)
            {
                context.Scope = new List<System.String>(this.Scope);
            }
            context.SessionBindingUrl = this.SessionBindingUrl;
            #if MODULAR
            if (this.SessionBindingUrl == null && ParameterWasBound(nameof(this.SessionBindingUrl)))
            {
                WriteWarning("You are passing $null as a value for parameter SessionBindingUrl which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            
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
            var request = new Amazon.CredentialBroker.Model.StartOAuthSessionRequest();
            
            if (cmdletContext.Audience != null)
            {
                request.Audiences = cmdletContext.Audience;
            }
            if (cmdletContext.CredentialProviderArn != null)
            {
                request.CredentialProviderArn = cmdletContext.CredentialProviderArn;
            }
            if (cmdletContext.CustomParameter != null)
            {
                request.CustomParameters = cmdletContext.CustomParameter;
            }
            if (cmdletContext.CustomState != null)
            {
                request.CustomState = cmdletContext.CustomState;
            }
            if (cmdletContext.Resource != null)
            {
                request.Resources = cmdletContext.Resource;
            }
            if (cmdletContext.Scope != null)
            {
                request.Scopes = cmdletContext.Scope;
            }
            if (cmdletContext.SessionBindingUrl != null)
            {
                request.SessionBindingUrl = cmdletContext.SessionBindingUrl;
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
        
        private Amazon.CredentialBroker.Model.StartOAuthSessionResponse CallAWSServiceOperation(IAmazonCredentialBroker client, Amazon.CredentialBroker.Model.StartOAuthSessionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker", "StartOAuthSession");
            try
            {
                return client.StartOAuthSessionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> Audience { get; set; }
            public System.String CredentialProviderArn { get; set; }
            public Dictionary<System.String, System.String> CustomParameter { get; set; }
            public System.String CustomState { get; set; }
            public List<System.String> Resource { get; set; }
            public List<System.String> Scope { get; set; }
            public System.String SessionBindingUrl { get; set; }
            public System.Func<Amazon.CredentialBroker.Model.StartOAuthSessionResponse, StartIAMCROAuthSessionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
