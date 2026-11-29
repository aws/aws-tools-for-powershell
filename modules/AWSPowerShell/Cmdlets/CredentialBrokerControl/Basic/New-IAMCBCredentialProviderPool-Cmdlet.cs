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
using Amazon.CredentialBrokerControl;
using Amazon.CredentialBrokerControl.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAMCB
{
    /// <summary>
    /// Creates a CredentialProviderPool. The customer provides the pool name; the service
    /// generates the pool id and ARN.
    /// 
    ///  
    /// <para>
    /// Creation is asynchronous. The operation returns the pool with a transitional <c>status</c>,
    /// and the pool reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProviderPool</c>
    /// to observe the transition.
    /// </para><para>
    /// The encryption configuration you set here governs every credential provider in the
    /// pool: a provider encrypts the credentials it caches under the pool's configuration
    /// unless it overrides that with a customer managed key of its own. A provider that inherits
    /// follows the pool, so setting or changing the pool's key later moves those providers
    /// onto the new key, while a provider that set its own key is unaffected.
    /// </para><para><b>Required permissions:</b> this operation needs additional permissions depending
    /// on how you configure the pool. If you associate an IAM Identity Center instance, you
    /// also need <c>sso:CreateApplication</c>, <c>sso:PutApplicationAuthenticationMethod</c>,
    /// <c>sso:PutApplicationGrant</c>, and <c>sso:PutApplicationAssignmentConfiguration</c>.
    /// If you encrypt with a customer managed KMS key, you also need <c>kms:CreateGrant</c>
    /// and <c>kms:DescribeKey</c> on that key.
    /// </para>
    /// </summary>
    [Cmdlet("New", "IAMCBCredentialProviderPool", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker Control CreateCredentialProviderPool API operation.", Operation = new[] {"CreateCredentialProviderPool"}, SelectReturnType = typeof(Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse))]
    [AWSCmdletOutput("Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse",
        "This cmdlet returns an Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse object containing multiple properties."
    )]
    public partial class NewIAMCBCredentialProviderPoolCmdlet : AmazonCredentialBrokerControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter IdentityCenterConfiguration_IdcInstanceArn
        /// <summary>
        /// <para>
        /// <para>Amazon Resource Name of the IAM Identity Center instance to associate with a pool.
        /// The instance must already exist and be in the same Region as the pool.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityCenterConfiguration_IdcInstanceArn { get; set; }
        #endregion
        
        #region Parameter EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier
        /// <summary>
        /// <para>
        /// <para>Identifier of the customer-managed KMS key used to encrypt cached tokens. Accepts
        /// a key ARN (<c>...:key/&lt;id&gt;</c>), an alias ARN (<c>...:alias/&lt;name&gt;</c>),
        /// or a bare alias name (<c>alias/&lt;name&gt;</c>). Any alias is dereferenced to its
        /// underlying key ARN via <c>kms:DescribeKey</c> at create/update time, and only the
        /// resolved key ARN is persisted and returned, a KMS alias is a mutable pointer, so pinning
        /// the key ARN keeps the configuration stable. A bare alias name resolves in the caller's
        /// own account and Region; to reference a key in a different account (cross-account),
        /// supply a full key ARN or alias ARN so the account is explicit.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name for the credential provider pool. Must be unique among the pools that currently
        /// exist in your account. You can change it later with UpdateCredentialProviderPool.</para>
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
        
        #region Parameter EncryptionConfiguration_ServiceManaged
        /// <summary>
        /// <para>
        /// <para>Encrypt with a service-owned, AWS-managed key. Carries no parameters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CredentialBrokerControl.Model.Unit EncryptionConfiguration_ServiceManaged { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags attached to a resource, as key-value pairs. Keys are unique within a resource
        /// and are case-sensitive. Use tags to categorize resources and to control access with
        /// tag-based IAM policies.</para><para />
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
        /// <para>SDK auto-populates; enables safe retries.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse).
        /// Specifying the name of a property of type Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-IAMCBCredentialProviderPool (CreateCredentialProviderPool)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse, NewIAMCBCredentialProviderPoolCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier = this.EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier;
            context.EncryptionConfiguration_ServiceManaged = this.EncryptionConfiguration_ServiceManaged;
            context.IdentityCenterConfiguration_IdcInstanceArn = this.IdentityCenterConfiguration_IdcInstanceArn;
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
            var request = new Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate EncryptionConfiguration
            var requestEncryptionConfigurationIsNull = true;
            request.EncryptionConfiguration = new Amazon.CredentialBrokerControl.Model.EncryptionConfiguration();
            Amazon.CredentialBrokerControl.Model.Unit requestEncryptionConfiguration_encryptionConfiguration_ServiceManaged = null;
            if (cmdletContext.EncryptionConfiguration_ServiceManaged != null)
            {
                requestEncryptionConfiguration_encryptionConfiguration_ServiceManaged = cmdletContext.EncryptionConfiguration_ServiceManaged;
            }
            if (requestEncryptionConfiguration_encryptionConfiguration_ServiceManaged != null)
            {
                request.EncryptionConfiguration.ServiceManaged = requestEncryptionConfiguration_encryptionConfiguration_ServiceManaged;
                requestEncryptionConfigurationIsNull = false;
            }
            Amazon.CredentialBrokerControl.Model.CustomerManagedEncryption requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged = null;
            
             // populate CustomerManaged
            var requestEncryptionConfiguration_encryptionConfiguration_CustomerManagedIsNull = true;
            requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged = new Amazon.CredentialBrokerControl.Model.CustomerManagedEncryption();
            System.String requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged_encryptionConfiguration_CustomerManaged_KmsKeyIdentifier = null;
            if (cmdletContext.EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier != null)
            {
                requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged_encryptionConfiguration_CustomerManaged_KmsKeyIdentifier = cmdletContext.EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier;
            }
            if (requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged_encryptionConfiguration_CustomerManaged_KmsKeyIdentifier != null)
            {
                requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged.KmsKeyIdentifier = requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged_encryptionConfiguration_CustomerManaged_KmsKeyIdentifier;
                requestEncryptionConfiguration_encryptionConfiguration_CustomerManagedIsNull = false;
            }
             // determine if requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged should be set to null
            if (requestEncryptionConfiguration_encryptionConfiguration_CustomerManagedIsNull)
            {
                requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged = null;
            }
            if (requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged != null)
            {
                request.EncryptionConfiguration.CustomerManaged = requestEncryptionConfiguration_encryptionConfiguration_CustomerManaged;
                requestEncryptionConfigurationIsNull = false;
            }
             // determine if request.EncryptionConfiguration should be set to null
            if (requestEncryptionConfigurationIsNull)
            {
                request.EncryptionConfiguration = null;
            }
            
             // populate IdentityCenterConfiguration
            var requestIdentityCenterConfigurationIsNull = true;
            request.IdentityCenterConfiguration = new Amazon.CredentialBrokerControl.Model.IdentityCenterConfiguration();
            System.String requestIdentityCenterConfiguration_identityCenterConfiguration_IdcInstanceArn = null;
            if (cmdletContext.IdentityCenterConfiguration_IdcInstanceArn != null)
            {
                requestIdentityCenterConfiguration_identityCenterConfiguration_IdcInstanceArn = cmdletContext.IdentityCenterConfiguration_IdcInstanceArn;
            }
            if (requestIdentityCenterConfiguration_identityCenterConfiguration_IdcInstanceArn != null)
            {
                request.IdentityCenterConfiguration.IdcInstanceArn = requestIdentityCenterConfiguration_identityCenterConfiguration_IdcInstanceArn;
                requestIdentityCenterConfigurationIsNull = false;
            }
             // determine if request.IdentityCenterConfiguration should be set to null
            if (requestIdentityCenterConfigurationIsNull)
            {
                request.IdentityCenterConfiguration = null;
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
        
        private Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse CallAWSServiceOperation(IAmazonCredentialBrokerControl client, Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker Control", "CreateCredentialProviderPool");
            try
            {
                return client.CreateCredentialProviderPoolAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier { get; set; }
            public Amazon.CredentialBrokerControl.Model.Unit EncryptionConfiguration_ServiceManaged { get; set; }
            public System.String IdentityCenterConfiguration_IdcInstanceArn { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.CredentialBrokerControl.Model.CreateCredentialProviderPoolResponse, NewIAMCBCredentialProviderPoolCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
