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
using Amazon.CloudExtensions;
using Amazon.CloudExtensions.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CEXT
{
    /// <summary>
    /// Creates a new profile. The profile name must be unique within the account.
    /// </summary>
    [Cmdlet("New", "CEXTProfile", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudExtensions.Model.CreateProfileResponse")]
    [AWSCmdlet("Calls the AWS Cloud Extensions CreateProfile API operation.", Operation = new[] {"CreateProfile"}, SelectReturnType = typeof(Amazon.CloudExtensions.Model.CreateProfileResponse))]
    [AWSCmdletOutput("Amazon.CloudExtensions.Model.CreateProfileResponse",
        "This cmdlet returns an Amazon.CloudExtensions.Model.CreateProfileResponse object containing multiple properties."
    )]
    public partial class NewCEXTProfileCmdlet : AmazonCloudExtensionsClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId
        /// <summary>
        /// <para>
        /// The service-generated SigV4 access key id.
        /// Set by the service; a value supplied in a request is ignored.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A human-readable description of the profile's
        /// purpose or target environment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter ExtensionDefaults_ExecutionRole
        /// <summary>
        /// <para>
        /// The IAM role an extension should assume
        /// when calling AWS services. This role must be assumable by the Cloud Extensions Runtime's
        /// principal. On update, an empty string removes the default role.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExtensionDefaults_ExecutionRole { get; set; }
        #endregion
        
        #region Parameter ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal
        /// <summary>
        /// <para>
        /// The secret key value supplied inline. Returned
        /// unmasked only in the create or update response that sets or rotates it; masked everywhere
        /// else.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// The name of the profile. Must be unique within the
        /// account.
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
        
        #region Parameter ExtensionDefaults_InterfaceDefaults_Http_Authentication_None
        /// <summary>
        /// <para>
        /// Whether clients may interact with the extension interface
        /// without authenticating.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ExtensionDefaults_InterfaceDefaults_Http_Authentication_None { get; set; }
        #endregion
        
        #region Parameter ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference
        /// <summary>
        /// <para>
        /// The ARN of a Secrets Manager secret holding
        /// the secret key.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference { get; set; }
        #endregion
        
        #region Parameter ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential
        /// <summary>
        /// <para>
        /// Clients sign requests with SigV4 using
        /// the AWS credentials the Cloud Extensions Runtime gets from its environment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredentials")]
        public Amazon.CloudExtensions.Model.RuntimeCredentials ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// Tags to assign to the profile.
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
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudExtensions.Model.CreateProfileResponse).
        /// Specifying the name of a property of type Amazon.CloudExtensions.Model.CreateProfileResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CEXTProfile (CreateProfile)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudExtensions.Model.CreateProfileResponse, NewCEXTProfileCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.ExtensionDefaults_ExecutionRole = this.ExtensionDefaults_ExecutionRole;
            context.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId = this.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId;
            context.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal = this.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal;
            context.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference = this.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference;
            context.ExtensionDefaults_InterfaceDefaults_Http_Authentication_None = this.ExtensionDefaults_InterfaceDefaults_Http_Authentication_None;
            context.ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential = this.ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudExtensions.Model.CreateProfileRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate ExtensionDefaults
            var requestExtensionDefaultsIsNull = true;
            request.ExtensionDefaults = new Amazon.CloudExtensions.Model.ExtensionDefaults();
            System.String requestExtensionDefaults_extensionDefaults_ExecutionRole = null;
            if (cmdletContext.ExtensionDefaults_ExecutionRole != null)
            {
                requestExtensionDefaults_extensionDefaults_ExecutionRole = cmdletContext.ExtensionDefaults_ExecutionRole;
            }
            if (requestExtensionDefaults_extensionDefaults_ExecutionRole != null)
            {
                request.ExtensionDefaults.ExecutionRole = requestExtensionDefaults_extensionDefaults_ExecutionRole;
                requestExtensionDefaultsIsNull = false;
            }
            Amazon.CloudExtensions.Model.InterfaceDefaults requestExtensionDefaults_extensionDefaults_InterfaceDefaults = null;
            
             // populate InterfaceDefaults
            var requestExtensionDefaults_extensionDefaults_InterfaceDefaultsIsNull = true;
            requestExtensionDefaults_extensionDefaults_InterfaceDefaults = new Amazon.CloudExtensions.Model.InterfaceDefaults();
            Amazon.CloudExtensions.Model.HttpInterfaceDefaults requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http = null;
            
             // populate Http
            var requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_HttpIsNull = true;
            requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http = new Amazon.CloudExtensions.Model.HttpInterfaceDefaults();
            Amazon.CloudExtensions.Model.Authentication requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication = null;
            
             // populate Authentication
            var requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_AuthenticationIsNull = true;
            requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication = new Amazon.CloudExtensions.Model.Authentication();
            System.Boolean? requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_None = null;
            if (cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_None != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_None = cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_None.Value;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_None != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication.None = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_None.Value;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_AuthenticationIsNull = false;
            }
            Amazon.CloudExtensions.Model.RuntimeCredentials requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential = null;
            if (cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential = cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication.RuntimeCredentials = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_AuthenticationIsNull = false;
            }
            Amazon.CloudExtensions.Model.ExtensionKey requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey = null;
            
             // populate ExtensionKey
            var requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKeyIsNull = true;
            requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey = new Amazon.CloudExtensions.Model.ExtensionKey();
            System.String requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId = null;
            if (cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId = cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey.AccessKeyId = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKeyIsNull = false;
            }
            Amazon.CloudExtensions.Model.SecretKey requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey = null;
            
             // populate SecretKey
            var requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKeyIsNull = true;
            requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey = new Amazon.CloudExtensions.Model.SecretKey();
            System.String requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal = null;
            if (cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal = cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey.Literal = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKeyIsNull = false;
            }
            System.String requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference = null;
            if (cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference = cmdletContext.ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey.Reference = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKeyIsNull = false;
            }
             // determine if requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey should be set to null
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKeyIsNull)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey = null;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey.SecretKey = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKeyIsNull = false;
            }
             // determine if requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey should be set to null
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKeyIsNull)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey = null;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication.ExtensionKey = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication_extensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_AuthenticationIsNull = false;
            }
             // determine if requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication should be set to null
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_AuthenticationIsNull)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication = null;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http.Authentication = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http_extensionDefaults_InterfaceDefaults_Http_Authentication;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_HttpIsNull = false;
            }
             // determine if requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http should be set to null
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_HttpIsNull)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http = null;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http != null)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults.Http = requestExtensionDefaults_extensionDefaults_InterfaceDefaults_extensionDefaults_InterfaceDefaults_Http;
                requestExtensionDefaults_extensionDefaults_InterfaceDefaultsIsNull = false;
            }
             // determine if requestExtensionDefaults_extensionDefaults_InterfaceDefaults should be set to null
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaultsIsNull)
            {
                requestExtensionDefaults_extensionDefaults_InterfaceDefaults = null;
            }
            if (requestExtensionDefaults_extensionDefaults_InterfaceDefaults != null)
            {
                request.ExtensionDefaults.InterfaceDefaults = requestExtensionDefaults_extensionDefaults_InterfaceDefaults;
                requestExtensionDefaultsIsNull = false;
            }
             // determine if request.ExtensionDefaults should be set to null
            if (requestExtensionDefaultsIsNull)
            {
                request.ExtensionDefaults = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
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
        
        private Amazon.CloudExtensions.Model.CreateProfileResponse CallAWSServiceOperation(IAmazonCloudExtensions client, Amazon.CloudExtensions.Model.CreateProfileRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Cloud Extensions", "CreateProfile");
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
            public System.String ExtensionDefaults_ExecutionRole { get; set; }
            public System.String ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_AccessKeyId { get; set; }
            public System.String ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Literal { get; set; }
            public System.String ExtensionDefaults_InterfaceDefaults_Http_Authentication_ExtensionKey_SecretKey_Reference { get; set; }
            public System.Boolean? ExtensionDefaults_InterfaceDefaults_Http_Authentication_None { get; set; }
            public Amazon.CloudExtensions.Model.RuntimeCredentials ExtensionDefaults_InterfaceDefaults_Http_Authentication_RuntimeCredential { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.CloudExtensions.Model.CreateProfileResponse, NewCEXTProfileCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
