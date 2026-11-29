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
    /// Retrieves an OAuth access token from a credential provider. The broker authenticates
    /// to the provider's authorization server with the client credentials configured on the
    /// provider, obtains a token, and returns it — so your workload never handles the provider's
    /// client secret.
    /// 
    ///  
    /// <para>
    /// The broker caches the access token it obtains until that token expires, or for up
    /// to one hour when the token's own lifetime is longer than an hour. A call made while
    /// a cached token is still valid returns that token instead of requesting a new one;
    /// set <c>forceAuthentication</c> to bypass the cache and force a fresh request to the
    /// authorization server.
    /// </para><para>
    /// The grant type you name must be one the provider allows. CLIENT_CREDENTIALS returns
    /// a token representing the workload itself; TOKEN_EXCHANGE returns a token that preserves
    /// the identity of the caller the workload is acting for; AUTHORIZATION_CODE returns
    /// a token representing an end user who granted consent, and requires a consent session
    /// that user has already completed, named in <c>sessionUri</c>; JWT_AUTHORIZATION_GRANT
    /// presents a signed JWT as the grant, so no client secret is sent on the token request.
    /// Of the supported vendors, only Microsoft Entra ID accepts this grant today: Entra
    /// implements on-behalf-of delegation with the RFC 7523 JWT bearer grant (<c>urn:ietf:params:oauth:grant-type:jwt-bearer</c>),
    /// where other authorization servers use RFC 8693 token exchange.
    /// </para>
    /// </summary>
    [Cmdlet("Get", "IAMCROAuthToken")]
    [OutputType("Amazon.CredentialBroker.Model.GetOAuthTokenResponse")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker GetOAuthToken API operation.", Operation = new[] {"GetOAuthToken"}, SelectReturnType = typeof(Amazon.CredentialBroker.Model.GetOAuthTokenResponse))]
    [AWSCmdletOutput("Amazon.CredentialBroker.Model.GetOAuthTokenResponse",
        "This cmdlet returns an Amazon.CredentialBroker.Model.GetOAuthTokenResponse object containing multiple properties."
    )]
    public partial class GetIAMCROAuthTokenCmdlet : AmazonCredentialBrokerClientCmdlet, IExecutor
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
        /// <para>Amazon Resource Name of the credential provider to obtain the token from. The provider
        /// must be an OAuth provider and must be READY.</para>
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
        
        #region Parameter ForceAuthentication
        /// <summary>
        /// <para>
        /// <para>Request a new token from the authorization server even when the broker already holds
        /// a valid one for this provider. Defaults to false, which returns the held token when
        /// one is available.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ForceAuthentication { get; set; }
        #endregion
        
        #region Parameter GrantType
        /// <summary>
        /// <para>
        /// <para>How the token is obtained. Must be one of the grant types the provider allows; a grant
        /// the provider does not allow is rejected.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CredentialBroker.GrantType")]
        public Amazon.CredentialBroker.GrantType GrantType { get; set; }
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
        
        #region Parameter SessionUri
        /// <summary>
        /// <para>
        /// <para>Return the token obtained for a consent session that a user has already completed.
        /// Supply the handle returned when the session was started.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SessionUri { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBroker.Model.GetOAuthTokenResponse).
        /// Specifying the name of a property of type Amazon.CredentialBroker.Model.GetOAuthTokenResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBroker.Model.GetOAuthTokenResponse, GetIAMCROAuthTokenCmdlet>(Select) ??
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
            context.ForceAuthentication = this.ForceAuthentication;
            context.GrantType = this.GrantType;
            #if MODULAR
            if (this.GrantType == null && ParameterWasBound(nameof(this.GrantType)))
            {
                WriteWarning("You are passing $null as a value for parameter GrantType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Resource != null)
            {
                context.Resource = new List<System.String>(this.Resource);
            }
            if (this.Scope != null)
            {
                context.Scope = new List<System.String>(this.Scope);
            }
            context.SessionUri = this.SessionUri;
            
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
            var request = new Amazon.CredentialBroker.Model.GetOAuthTokenRequest();
            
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
            if (cmdletContext.ForceAuthentication != null)
            {
                request.ForceAuthentication = cmdletContext.ForceAuthentication.Value;
            }
            if (cmdletContext.GrantType != null)
            {
                request.GrantType = cmdletContext.GrantType;
            }
            if (cmdletContext.Resource != null)
            {
                request.Resources = cmdletContext.Resource;
            }
            if (cmdletContext.Scope != null)
            {
                request.Scopes = cmdletContext.Scope;
            }
            if (cmdletContext.SessionUri != null)
            {
                request.SessionUri = cmdletContext.SessionUri;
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
        
        private Amazon.CredentialBroker.Model.GetOAuthTokenResponse CallAWSServiceOperation(IAmazonCredentialBroker client, Amazon.CredentialBroker.Model.GetOAuthTokenRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker", "GetOAuthToken");
            try
            {
                return client.GetOAuthTokenAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Boolean? ForceAuthentication { get; set; }
            public Amazon.CredentialBroker.GrantType GrantType { get; set; }
            public List<System.String> Resource { get; set; }
            public List<System.String> Scope { get; set; }
            public System.String SessionUri { get; set; }
            public System.Func<Amazon.CredentialBroker.Model.GetOAuthTokenResponse, GetIAMCROAuthTokenCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
