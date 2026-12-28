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
using Amazon.KiroAdmin;
using Amazon.KiroAdmin.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.KIROA
{
    /// <summary>
    /// Creates a Kiro profile, which you can then use to give the users and groups of an
    /// identity source access to Kiro. Creation is asynchronous: the profile status is `CREATING`
    /// until it is `ACTIVE` or `CREATE_FAILED`. An account can have one profile.
    /// </summary>
    [Cmdlet("New", "KIROAProfile", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Kiro Admin CreateProfile API operation.", Operation = new[] {"CreateProfile"}, SelectReturnType = typeof(Amazon.KiroAdmin.Model.CreateProfileResponse))]
    [AWSCmdletOutput("System.String or Amazon.KiroAdmin.Model.CreateProfileResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.KiroAdmin.Model.CreateProfileResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewKIROAProfileCmdlet : AmazonKiroAdminClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey
        /// <summary>
        /// <para>
        /// The name of the claim that holds the application's
        /// client ID. Must be `aud`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey { get; set; }
        #endregion
        
        #region Parameter IdentitySource_ExternalIdentitySource_ClientId
        /// <summary>
        /// <para>
        /// The client ID of the application you registered
        /// for Kiro in the identity provider.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_ExternalIdentitySource_ClientId { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A description of the profile.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter IdentitySource_SsoIdentitySource_InstanceArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM
        /// Identity Center instance.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_SsoIdentitySource_InstanceArn { get; set; }
        #endregion
        
        #region Parameter IdentitySource_ExternalIdentitySource_IssuerUrl
        /// <summary>
        /// <para>
        /// The issuer URL of the identity provider. For
        /// Microsoft Entra ID and Okta, Kiro reads the user claims without extra configuration.
        /// For other providers, specify `oidcClaimKeys` and set `subscriptionStartType` to `JUST_IN_TIME`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_ExternalIdentitySource_IssuerUrl { get; set; }
        #endregion
        
        #region Parameter IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN)
        /// of the IAM role that Kiro assumes to subscribe users when they first sign in. Required
        /// when `subscriptionStartType` is `JUST_IN_TIME`, and not allowed otherwise. You need
        /// `iam:PassRole` permission for this role.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of a customer
        /// managed AWS KMS key that Kiro uses to encrypt the profile's data. Specify a key ARN,
        /// not a key ID, alias name, or alias ARN. If you don't specify a key, Kiro uses an AWS
        /// owned key.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter Profile
        /// <summary>
        /// <para>
        /// The name of the profile.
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
        public System.String Profile { get; set; }
        #endregion
        
        #region Parameter ReferenceTrackerConfiguration_RecommendationsWithReference
        /// <summary>
        /// <para>
        /// Whether Kiro returns code
        /// suggestions that match public code and include a reference to it. - `ALLOW` - Return
        /// these suggestions, with their references. - `BLOCK` - Don't return these suggestions.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("ReferenceTrackerConfiguration_RecommendationsWithReferences")]
        [AWSConstantClassSource("Amazon.KiroAdmin.RecommendationsWithReferencesPreference")]
        public Amazon.KiroAdmin.RecommendationsWithReferencesPreference ReferenceTrackerConfiguration_RecommendationsWithReference { get; set; }
        #endregion
        
        #region Parameter IdentitySource_SsoIdentitySource_SsoRegion
        /// <summary>
        /// <para>
        /// The AWS Region of the IAM Identity Center instance.
        /// Required when you create a profile.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_SsoIdentitySource_SsoRegion { get; set; }
        #endregion
        
        #region Parameter IdentitySource_ExternalIdentitySource_SubscriptionStartType
        /// <summary>
        /// <para>
        /// How users get a Kiro subscription.
        /// The default is `ADMIN`. - `ADMIN` - You subscribe users and groups with CreateAssignment.
        /// - `JUST_IN_TIME` - Users are subscribed the first time they sign in. Requires `jitSubscriptionRoleArn`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.SubscriptionStartType")]
        public Amazon.KiroAdmin.SubscriptionStartType IdentitySource_ExternalIdentitySource_SubscriptionStartType { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// The tags to attach to the profile. Each tag is a
        /// key-value pair.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.KiroAdmin.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey
        /// <summary>
        /// <para>
        /// The name of the claim that holds the token's
        /// unique ID.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey { get; set; }
        #endregion
        
        #region Parameter IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey
        /// <summary>
        /// <para>
        /// The name of the claim that holds the user's
        /// ID, such as `sub`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// A unique, case-sensitive identifier that you
        /// provide to ensure the idempotency of the request. If you retry a request with the
        /// same client token within 8 hours, Kiro returns the profile that the first request
        /// created. If you reuse the token with a different identity source, profile name, or
        /// reference tracker configuration, the request fails with a `ConflictException`. If
        /// you don't specify a client token, the AWS SDK generates one.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'ProfileArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.KiroAdmin.Model.CreateProfileResponse).
        /// Specifying the name of a property of type Amazon.KiroAdmin.Model.CreateProfileResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "ProfileArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Profile), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-KIROAProfile (CreateProfile)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.KiroAdmin.Model.CreateProfileResponse, NewKIROAProfileCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.IdentitySource_ExternalIdentitySource_ClientId = this.IdentitySource_ExternalIdentitySource_ClientId;
            context.IdentitySource_ExternalIdentitySource_IssuerUrl = this.IdentitySource_ExternalIdentitySource_IssuerUrl;
            context.IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn = this.IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn;
            context.IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey = this.IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey;
            context.IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey = this.IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey;
            context.IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey = this.IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey;
            context.IdentitySource_ExternalIdentitySource_SubscriptionStartType = this.IdentitySource_ExternalIdentitySource_SubscriptionStartType;
            context.IdentitySource_SsoIdentitySource_InstanceArn = this.IdentitySource_SsoIdentitySource_InstanceArn;
            context.IdentitySource_SsoIdentitySource_SsoRegion = this.IdentitySource_SsoIdentitySource_SsoRegion;
            context.KmsKeyArn = this.KmsKeyArn;
            context.Profile = this.Profile;
            #if MODULAR
            if (this.Profile == null && ParameterWasBound(nameof(this.Profile)))
            {
                WriteWarning("You are passing $null as a value for parameter Profile which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ReferenceTrackerConfiguration_RecommendationsWithReference = this.ReferenceTrackerConfiguration_RecommendationsWithReference;
            #if MODULAR
            if (this.ReferenceTrackerConfiguration_RecommendationsWithReference == null && ParameterWasBound(nameof(this.ReferenceTrackerConfiguration_RecommendationsWithReference)))
            {
                WriteWarning("You are passing $null as a value for parameter ReferenceTrackerConfiguration_RecommendationsWithReference which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.KiroAdmin.Model.Tag>(this.Tag);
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
            var request = new Amazon.KiroAdmin.Model.CreateProfileRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate IdentitySource
            var requestIdentitySourceIsNull = true;
            request.IdentitySource = new Amazon.KiroAdmin.Model.IdentitySource();
            Amazon.KiroAdmin.Model.SSOIdentitySource requestIdentitySource_identitySource_SsoIdentitySource = null;
            
             // populate SsoIdentitySource
            var requestIdentitySource_identitySource_SsoIdentitySourceIsNull = true;
            requestIdentitySource_identitySource_SsoIdentitySource = new Amazon.KiroAdmin.Model.SSOIdentitySource();
            System.String requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_InstanceArn = null;
            if (cmdletContext.IdentitySource_SsoIdentitySource_InstanceArn != null)
            {
                requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_InstanceArn = cmdletContext.IdentitySource_SsoIdentitySource_InstanceArn;
            }
            if (requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_InstanceArn != null)
            {
                requestIdentitySource_identitySource_SsoIdentitySource.InstanceArn = requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_InstanceArn;
                requestIdentitySource_identitySource_SsoIdentitySourceIsNull = false;
            }
            System.String requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_SsoRegion = null;
            if (cmdletContext.IdentitySource_SsoIdentitySource_SsoRegion != null)
            {
                requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_SsoRegion = cmdletContext.IdentitySource_SsoIdentitySource_SsoRegion;
            }
            if (requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_SsoRegion != null)
            {
                requestIdentitySource_identitySource_SsoIdentitySource.SsoRegion = requestIdentitySource_identitySource_SsoIdentitySource_identitySource_SsoIdentitySource_SsoRegion;
                requestIdentitySource_identitySource_SsoIdentitySourceIsNull = false;
            }
             // determine if requestIdentitySource_identitySource_SsoIdentitySource should be set to null
            if (requestIdentitySource_identitySource_SsoIdentitySourceIsNull)
            {
                requestIdentitySource_identitySource_SsoIdentitySource = null;
            }
            if (requestIdentitySource_identitySource_SsoIdentitySource != null)
            {
                request.IdentitySource.SsoIdentitySource = requestIdentitySource_identitySource_SsoIdentitySource;
                requestIdentitySourceIsNull = false;
            }
            Amazon.KiroAdmin.Model.ExternalIdentitySource requestIdentitySource_identitySource_ExternalIdentitySource = null;
            
             // populate ExternalIdentitySource
            var requestIdentitySource_identitySource_ExternalIdentitySourceIsNull = true;
            requestIdentitySource_identitySource_ExternalIdentitySource = new Amazon.KiroAdmin.Model.ExternalIdentitySource();
            System.String requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_ClientId = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_ClientId != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_ClientId = cmdletContext.IdentitySource_ExternalIdentitySource_ClientId;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_ClientId != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource.ClientId = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_ClientId;
                requestIdentitySource_identitySource_ExternalIdentitySourceIsNull = false;
            }
            System.String requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_IssuerUrl = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_IssuerUrl != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_IssuerUrl = cmdletContext.IdentitySource_ExternalIdentitySource_IssuerUrl;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_IssuerUrl != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource.IssuerUrl = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_IssuerUrl;
                requestIdentitySource_identitySource_ExternalIdentitySourceIsNull = false;
            }
            System.String requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_JitSubscriptionRoleArn = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_JitSubscriptionRoleArn = cmdletContext.IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_JitSubscriptionRoleArn != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource.JitSubscriptionRoleArn = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_JitSubscriptionRoleArn;
                requestIdentitySource_identitySource_ExternalIdentitySourceIsNull = false;
            }
            Amazon.KiroAdmin.SubscriptionStartType requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_SubscriptionStartType = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_SubscriptionStartType != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_SubscriptionStartType = cmdletContext.IdentitySource_ExternalIdentitySource_SubscriptionStartType;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_SubscriptionStartType != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource.SubscriptionStartType = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_SubscriptionStartType;
                requestIdentitySource_identitySource_ExternalIdentitySourceIsNull = false;
            }
            Amazon.KiroAdmin.Model.OIDCClaimKeys requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys = null;
            
             // populate OidcClaimKeys
            var requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeysIsNull = true;
            requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys = new Amazon.KiroAdmin.Model.OIDCClaimKeys();
            System.String requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey = cmdletContext.IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys.AppClaimKey = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey;
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeysIsNull = false;
            }
            System.String requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey = cmdletContext.IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys.TokenIdClaimKey = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey;
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeysIsNull = false;
            }
            System.String requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey = null;
            if (cmdletContext.IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey = cmdletContext.IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys.UserIdClaimKey = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys_identitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey;
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeysIsNull = false;
            }
             // determine if requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys should be set to null
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeysIsNull)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys = null;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys != null)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource.OidcClaimKeys = requestIdentitySource_identitySource_ExternalIdentitySource_identitySource_ExternalIdentitySource_OidcClaimKeys;
                requestIdentitySource_identitySource_ExternalIdentitySourceIsNull = false;
            }
             // determine if requestIdentitySource_identitySource_ExternalIdentitySource should be set to null
            if (requestIdentitySource_identitySource_ExternalIdentitySourceIsNull)
            {
                requestIdentitySource_identitySource_ExternalIdentitySource = null;
            }
            if (requestIdentitySource_identitySource_ExternalIdentitySource != null)
            {
                request.IdentitySource.ExternalIdentitySource = requestIdentitySource_identitySource_ExternalIdentitySource;
                requestIdentitySourceIsNull = false;
            }
             // determine if request.IdentitySource should be set to null
            if (requestIdentitySourceIsNull)
            {
                request.IdentitySource = null;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.Profile != null)
            {
                request.ProfileName = cmdletContext.Profile;
            }
            
             // populate ReferenceTrackerConfiguration
            var requestReferenceTrackerConfigurationIsNull = true;
            request.ReferenceTrackerConfiguration = new Amazon.KiroAdmin.Model.ReferenceTrackerConfiguration();
            Amazon.KiroAdmin.RecommendationsWithReferencesPreference requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference = null;
            if (cmdletContext.ReferenceTrackerConfiguration_RecommendationsWithReference != null)
            {
                requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference = cmdletContext.ReferenceTrackerConfiguration_RecommendationsWithReference;
            }
            if (requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference != null)
            {
                request.ReferenceTrackerConfiguration.RecommendationsWithReferences = requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference;
                requestReferenceTrackerConfigurationIsNull = false;
            }
             // determine if request.ReferenceTrackerConfiguration should be set to null
            if (requestReferenceTrackerConfigurationIsNull)
            {
                request.ReferenceTrackerConfiguration = null;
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
        
        private Amazon.KiroAdmin.Model.CreateProfileResponse CallAWSServiceOperation(IAmazonKiroAdmin client, Amazon.KiroAdmin.Model.CreateProfileRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Kiro Admin", "CreateProfile");
            try
            {
                return client.CreateProfileAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.String IdentitySource_ExternalIdentitySource_ClientId { get; set; }
            public System.String IdentitySource_ExternalIdentitySource_IssuerUrl { get; set; }
            public System.String IdentitySource_ExternalIdentitySource_JitSubscriptionRoleArn { get; set; }
            public System.String IdentitySource_ExternalIdentitySource_OidcClaimKeys_AppClaimKey { get; set; }
            public System.String IdentitySource_ExternalIdentitySource_OidcClaimKeys_TokenIdClaimKey { get; set; }
            public System.String IdentitySource_ExternalIdentitySource_OidcClaimKeys_UserIdClaimKey { get; set; }
            public Amazon.KiroAdmin.SubscriptionStartType IdentitySource_ExternalIdentitySource_SubscriptionStartType { get; set; }
            public System.String IdentitySource_SsoIdentitySource_InstanceArn { get; set; }
            public System.String IdentitySource_SsoIdentitySource_SsoRegion { get; set; }
            public System.String KmsKeyArn { get; set; }
            public System.String Profile { get; set; }
            public Amazon.KiroAdmin.RecommendationsWithReferencesPreference ReferenceTrackerConfiguration_RecommendationsWithReference { get; set; }
            public List<Amazon.KiroAdmin.Model.Tag> Tag { get; set; }
            public System.Func<Amazon.KiroAdmin.Model.CreateProfileResponse, NewKIROAProfileCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.ProfileArn;
        }
        
    }
}
