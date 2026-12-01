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
using Amazon.AmplifyGen3;
using Amazon.AmplifyGen3.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AMPG3
{
    /// <summary>
    /// Updates the identity provider configuration for a Gen 3 app.
    /// </summary>
    [Cmdlet("Write", "AMPG3IdentityProviderConfig", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 PutIdentityProviderConfig API operation.", Operation = new[] {"PutIdentityProviderConfig"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse))]
    [AWSCmdletOutput("Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse",
        "This cmdlet returns an Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse object containing multiple properties."
    )]
    public partial class WriteAMPG3IdentityProviderConfigCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppName
        /// <summary>
        /// <para>
        /// <para>The name of the app.</para>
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
        public System.String AppName { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_AuthorizationEndpoint
        /// <summary>
        /// <para>
        /// <para>The authorization endpoint of the OpenID Connect (OIDC) provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_Oidc_AuthorizationEndpoint { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_AuthorizeRequestParam
        /// <summary>
        /// <para>
        /// <para>Additional parameters to include in the authorization request.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("IdentityProviderConfig_Oidc_AuthorizeRequestParams")]
        public System.Collections.Hashtable IdentityProviderConfig_Oidc_AuthorizeRequestParam { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_ClientId
        /// <summary>
        /// <para>
        /// <para>The client ID for the identity provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_Oidc_ClientId { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_ClientSecret
        /// <summary>
        /// <para>
        /// <para>The client secret for the identity provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_Oidc_ClientSecret { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_GrantType
        /// <summary>
        /// <para>
        /// <para>The OAuth grant type used to obtain tokens.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.AccessControlGrantType")]
        public Amazon.AmplifyGen3.AccessControlGrantType IdentityProviderConfig_Oidc_GrantType { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_IamIdentityCenter_GroupId
        /// <summary>
        /// <para>
        /// <para>The ID of the IAM Identity Center group that is granted access.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_IamIdentityCenter_GroupId { get; set; }
        #endregion
        
        #region Parameter IdentityProviderName
        /// <summary>
        /// <para>
        /// <para>The name of the identity provider.</para>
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
        public System.String IdentityProviderName { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_IamIdentityCenter_InstanceArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the IAM Identity Center instance.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_IamIdentityCenter_InstanceArn { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_IssuerUrl
        /// <summary>
        /// <para>
        /// <para>The issuer URL for the OpenID Connect (OIDC) provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_Oidc_IssuerUrl { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_RefreshTokenStrategy
        /// <summary>
        /// <para>
        /// <para>The strategy used to obtain refresh tokens.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.RefreshTokenStrategy")]
        public Amazon.AmplifyGen3.RefreshTokenStrategy IdentityProviderConfig_Oidc_RefreshTokenStrategy { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_TokenEndpoint
        /// <summary>
        /// <para>
        /// <para>The token endpoint of the OpenID Connect (OIDC) provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfig_Oidc_TokenEndpoint { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_TokenRequestParam
        /// <summary>
        /// <para>
        /// <para>Additional parameters to include in the token request.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("IdentityProviderConfig_Oidc_TokenRequestParams")]
        public System.Collections.Hashtable IdentityProviderConfig_Oidc_TokenRequestParam { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_TokenType
        /// <summary>
        /// <para>
        /// <para>The type of token used to authorize requests.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.AccessControlTokenType")]
        public Amazon.AmplifyGen3.AccessControlTokenType IdentityProviderConfig_Oidc_TokenType { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfig_Oidc_TokenValidation
        /// <summary>
        /// <para>
        /// <para>The validations applied to tokens.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("IdentityProviderConfig_Oidc_TokenValidations")]
        public System.String[] IdentityProviderConfig_Oidc_TokenValidation { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.IdentityProviderConfig_IamIdentityCenter_GroupId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-AMPG3IdentityProviderConfig (PutIdentityProviderConfig)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse, WriteAMPG3IdentityProviderConfigCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.IdentityProviderConfig_IamIdentityCenter_GroupId = this.IdentityProviderConfig_IamIdentityCenter_GroupId;
            context.IdentityProviderConfig_IamIdentityCenter_InstanceArn = this.IdentityProviderConfig_IamIdentityCenter_InstanceArn;
            context.IdentityProviderConfig_Oidc_AuthorizationEndpoint = this.IdentityProviderConfig_Oidc_AuthorizationEndpoint;
            if (this.IdentityProviderConfig_Oidc_AuthorizeRequestParam != null)
            {
                context.IdentityProviderConfig_Oidc_AuthorizeRequestParam = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.IdentityProviderConfig_Oidc_AuthorizeRequestParam.Keys)
                {
                    context.IdentityProviderConfig_Oidc_AuthorizeRequestParam.Add((String)hashKey, (System.String)(this.IdentityProviderConfig_Oidc_AuthorizeRequestParam[hashKey]));
                }
            }
            context.IdentityProviderConfig_Oidc_ClientId = this.IdentityProviderConfig_Oidc_ClientId;
            context.IdentityProviderConfig_Oidc_ClientSecret = this.IdentityProviderConfig_Oidc_ClientSecret;
            context.IdentityProviderConfig_Oidc_GrantType = this.IdentityProviderConfig_Oidc_GrantType;
            context.IdentityProviderConfig_Oidc_IssuerUrl = this.IdentityProviderConfig_Oidc_IssuerUrl;
            context.IdentityProviderConfig_Oidc_RefreshTokenStrategy = this.IdentityProviderConfig_Oidc_RefreshTokenStrategy;
            context.IdentityProviderConfig_Oidc_TokenEndpoint = this.IdentityProviderConfig_Oidc_TokenEndpoint;
            if (this.IdentityProviderConfig_Oidc_TokenRequestParam != null)
            {
                context.IdentityProviderConfig_Oidc_TokenRequestParam = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.IdentityProviderConfig_Oidc_TokenRequestParam.Keys)
                {
                    context.IdentityProviderConfig_Oidc_TokenRequestParam.Add((String)hashKey, (System.String)(this.IdentityProviderConfig_Oidc_TokenRequestParam[hashKey]));
                }
            }
            context.IdentityProviderConfig_Oidc_TokenType = this.IdentityProviderConfig_Oidc_TokenType;
            if (this.IdentityProviderConfig_Oidc_TokenValidation != null)
            {
                context.IdentityProviderConfig_Oidc_TokenValidation = new List<System.String>(this.IdentityProviderConfig_Oidc_TokenValidation);
            }
            context.IdentityProviderName = this.IdentityProviderName;
            #if MODULAR
            if (this.IdentityProviderName == null && ParameterWasBound(nameof(this.IdentityProviderName)))
            {
                WriteWarning("You are passing $null as a value for parameter IdentityProviderName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AmplifyGen3.Model.PutIdentityProviderConfigRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate IdentityProviderConfig
            var requestIdentityProviderConfigIsNull = true;
            request.IdentityProviderConfig = new Amazon.AmplifyGen3.Model.IdentityProviderConfigRequest();
            Amazon.AmplifyGen3.Model.IamIdentityCenterConfig requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter = null;
            
             // populate IamIdentityCenter
            var requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenterIsNull = true;
            requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter = new Amazon.AmplifyGen3.Model.IamIdentityCenterConfig();
            System.String requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_GroupId = null;
            if (cmdletContext.IdentityProviderConfig_IamIdentityCenter_GroupId != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_GroupId = cmdletContext.IdentityProviderConfig_IamIdentityCenter_GroupId;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_GroupId != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter.GroupId = requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_GroupId;
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenterIsNull = false;
            }
            System.String requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_InstanceArn = null;
            if (cmdletContext.IdentityProviderConfig_IamIdentityCenter_InstanceArn != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_InstanceArn = cmdletContext.IdentityProviderConfig_IamIdentityCenter_InstanceArn;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_InstanceArn != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter.InstanceArn = requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter_identityProviderConfig_IamIdentityCenter_InstanceArn;
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenterIsNull = false;
            }
             // determine if requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter should be set to null
            if (requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenterIsNull)
            {
                requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter = null;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter != null)
            {
                request.IdentityProviderConfig.IamIdentityCenter = requestIdentityProviderConfig_identityProviderConfig_IamIdentityCenter;
                requestIdentityProviderConfigIsNull = false;
            }
            Amazon.AmplifyGen3.Model.OidcConfig requestIdentityProviderConfig_identityProviderConfig_Oidc = null;
            
             // populate Oidc
            var requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = true;
            requestIdentityProviderConfig_identityProviderConfig_Oidc = new Amazon.AmplifyGen3.Model.OidcConfig();
            System.String requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizationEndpoint = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_AuthorizationEndpoint != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizationEndpoint = cmdletContext.IdentityProviderConfig_Oidc_AuthorizationEndpoint;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizationEndpoint != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.AuthorizationEndpoint = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizationEndpoint;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            Dictionary<System.String, System.String> requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizeRequestParam = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_AuthorizeRequestParam != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizeRequestParam = cmdletContext.IdentityProviderConfig_Oidc_AuthorizeRequestParam;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizeRequestParam != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.AuthorizeRequestParams = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_AuthorizeRequestParam;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            System.String requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientId = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_ClientId != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientId = cmdletContext.IdentityProviderConfig_Oidc_ClientId;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientId != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.ClientId = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientId;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            System.String requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientSecret = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_ClientSecret != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientSecret = cmdletContext.IdentityProviderConfig_Oidc_ClientSecret;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientSecret != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.ClientSecret = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_ClientSecret;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            Amazon.AmplifyGen3.AccessControlGrantType requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_GrantType = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_GrantType != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_GrantType = cmdletContext.IdentityProviderConfig_Oidc_GrantType;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_GrantType != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.GrantType = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_GrantType;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            System.String requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_IssuerUrl = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_IssuerUrl != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_IssuerUrl = cmdletContext.IdentityProviderConfig_Oidc_IssuerUrl;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_IssuerUrl != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.IssuerUrl = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_IssuerUrl;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            Amazon.AmplifyGen3.RefreshTokenStrategy requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_RefreshTokenStrategy = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_RefreshTokenStrategy != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_RefreshTokenStrategy = cmdletContext.IdentityProviderConfig_Oidc_RefreshTokenStrategy;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_RefreshTokenStrategy != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.RefreshTokenStrategy = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_RefreshTokenStrategy;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            System.String requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenEndpoint = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_TokenEndpoint != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenEndpoint = cmdletContext.IdentityProviderConfig_Oidc_TokenEndpoint;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenEndpoint != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.TokenEndpoint = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenEndpoint;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            Dictionary<System.String, System.String> requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenRequestParam = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_TokenRequestParam != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenRequestParam = cmdletContext.IdentityProviderConfig_Oidc_TokenRequestParam;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenRequestParam != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.TokenRequestParams = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenRequestParam;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            Amazon.AmplifyGen3.AccessControlTokenType requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenType = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_TokenType != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenType = cmdletContext.IdentityProviderConfig_Oidc_TokenType;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenType != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.TokenType = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenType;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
            List<System.String> requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenValidation = null;
            if (cmdletContext.IdentityProviderConfig_Oidc_TokenValidation != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenValidation = cmdletContext.IdentityProviderConfig_Oidc_TokenValidation;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenValidation != null)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc.TokenValidations = requestIdentityProviderConfig_identityProviderConfig_Oidc_identityProviderConfig_Oidc_TokenValidation;
                requestIdentityProviderConfig_identityProviderConfig_OidcIsNull = false;
            }
             // determine if requestIdentityProviderConfig_identityProviderConfig_Oidc should be set to null
            if (requestIdentityProviderConfig_identityProviderConfig_OidcIsNull)
            {
                requestIdentityProviderConfig_identityProviderConfig_Oidc = null;
            }
            if (requestIdentityProviderConfig_identityProviderConfig_Oidc != null)
            {
                request.IdentityProviderConfig.Oidc = requestIdentityProviderConfig_identityProviderConfig_Oidc;
                requestIdentityProviderConfigIsNull = false;
            }
             // determine if request.IdentityProviderConfig should be set to null
            if (requestIdentityProviderConfigIsNull)
            {
                request.IdentityProviderConfig = null;
            }
            if (cmdletContext.IdentityProviderName != null)
            {
                request.IdentityProviderName = cmdletContext.IdentityProviderName;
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
        
        private Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.PutIdentityProviderConfigRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "PutIdentityProviderConfig");
            try
            {
                return client.PutIdentityProviderConfigAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AppName { get; set; }
            public System.String ClientToken { get; set; }
            public System.String IdentityProviderConfig_IamIdentityCenter_GroupId { get; set; }
            public System.String IdentityProviderConfig_IamIdentityCenter_InstanceArn { get; set; }
            public System.String IdentityProviderConfig_Oidc_AuthorizationEndpoint { get; set; }
            public Dictionary<System.String, System.String> IdentityProviderConfig_Oidc_AuthorizeRequestParam { get; set; }
            public System.String IdentityProviderConfig_Oidc_ClientId { get; set; }
            public System.String IdentityProviderConfig_Oidc_ClientSecret { get; set; }
            public Amazon.AmplifyGen3.AccessControlGrantType IdentityProviderConfig_Oidc_GrantType { get; set; }
            public System.String IdentityProviderConfig_Oidc_IssuerUrl { get; set; }
            public Amazon.AmplifyGen3.RefreshTokenStrategy IdentityProviderConfig_Oidc_RefreshTokenStrategy { get; set; }
            public System.String IdentityProviderConfig_Oidc_TokenEndpoint { get; set; }
            public Dictionary<System.String, System.String> IdentityProviderConfig_Oidc_TokenRequestParam { get; set; }
            public Amazon.AmplifyGen3.AccessControlTokenType IdentityProviderConfig_Oidc_TokenType { get; set; }
            public List<System.String> IdentityProviderConfig_Oidc_TokenValidation { get; set; }
            public System.String IdentityProviderName { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.PutIdentityProviderConfigResponse, WriteAMPG3IdentityProviderConfigCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
