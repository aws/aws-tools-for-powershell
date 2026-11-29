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
    /// Updates a CredentialProviderPool. Partial update, only provided fields are modified;
    /// omitted fields are left unchanged.
    /// 
    ///  
    /// <para>
    /// The update is applied asynchronously and the operation is idempotent. The operation
    /// returns the pool with a transitional <c>status</c>; poll <c>GetCredentialProviderPool</c>
    /// to observe the transition.
    /// </para><para><b>Required permissions:</b> in addition to permission for this operation, the service
    /// performs these actions on your behalf, each only when the request calls for it: <c>sso:CreateApplication</c>,
    /// <c>sso:PutApplicationAuthenticationMethod</c>, <c>sso:PutApplicationGrant</c>, and
    /// <c>sso:PutApplicationAssignmentConfiguration</c> when the request associates an IAM
    /// Identity Center instance; <c>sso:DeleteApplication</c> when it disassociates one;
    /// and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
    /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
    /// when it sets or changes a customer managed KMS key, which re-encrypts the pool's stored
    /// credentials under that key.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "IAMCBCredentialProviderPool", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker Control UpdateCredentialProviderPool API operation.", Operation = new[] {"UpdateCredentialProviderPool"}, SelectReturnType = typeof(Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse))]
    [AWSCmdletOutput("Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse",
        "This cmdlet returns an Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse object containing multiple properties."
    )]
    public partial class UpdateIAMCBCredentialProviderPoolCmdlet : AmazonCredentialBrokerControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CredentialProviderPoolIdentifier
        /// <summary>
        /// <para>
        /// <para>Identifies a credential provider pool. Accepts either the pool's ARN or its service-generated
        /// ID; both refer to the same pool.</para>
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
        public System.String CredentialProviderPoolIdentifier { get; set; }
        #endregion
        
        #region Parameter IdentityCenterUpdate_Disassociate
        /// <summary>
        /// <para>
        /// <para>Disassociate Identity Center from the pool. The existing application is deleted.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CredentialBrokerControl.Model.Unit IdentityCenterUpdate_Disassociate { get; set; }
        #endregion
        
        #region Parameter IdentityCenterUpdate_Associate_IdcInstanceArn
        /// <summary>
        /// <para>
        /// <para>Amazon Resource Name of the IAM Identity Center instance to associate with a pool.
        /// The instance must already exist and be in the same Region as the pool.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityCenterUpdate_Associate_IdcInstanceArn { get; set; }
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
        /// <para>Rename the pool. If provided, MUST be unique within the account; omitting leaves the
        /// name unchanged.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse).
        /// Specifying the name of a property of type Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.CredentialProviderPoolIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-IAMCBCredentialProviderPool (UpdateCredentialProviderPool)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse, UpdateIAMCBCredentialProviderPoolCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CredentialProviderPoolIdentifier = this.CredentialProviderPoolIdentifier;
            #if MODULAR
            if (this.CredentialProviderPoolIdentifier == null && ParameterWasBound(nameof(this.CredentialProviderPoolIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter CredentialProviderPoolIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier = this.EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier;
            context.EncryptionConfiguration_ServiceManaged = this.EncryptionConfiguration_ServiceManaged;
            context.IdentityCenterUpdate_Associate_IdcInstanceArn = this.IdentityCenterUpdate_Associate_IdcInstanceArn;
            context.IdentityCenterUpdate_Disassociate = this.IdentityCenterUpdate_Disassociate;
            context.Name = this.Name;
            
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
            var request = new Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolRequest();
            
            if (cmdletContext.CredentialProviderPoolIdentifier != null)
            {
                request.CredentialProviderPoolIdentifier = cmdletContext.CredentialProviderPoolIdentifier;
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
            
             // populate IdentityCenterUpdate
            var requestIdentityCenterUpdateIsNull = true;
            request.IdentityCenterUpdate = new Amazon.CredentialBrokerControl.Model.IdentityCenterUpdate();
            Amazon.CredentialBrokerControl.Model.Unit requestIdentityCenterUpdate_identityCenterUpdate_Disassociate = null;
            if (cmdletContext.IdentityCenterUpdate_Disassociate != null)
            {
                requestIdentityCenterUpdate_identityCenterUpdate_Disassociate = cmdletContext.IdentityCenterUpdate_Disassociate;
            }
            if (requestIdentityCenterUpdate_identityCenterUpdate_Disassociate != null)
            {
                request.IdentityCenterUpdate.Disassociate = requestIdentityCenterUpdate_identityCenterUpdate_Disassociate;
                requestIdentityCenterUpdateIsNull = false;
            }
            Amazon.CredentialBrokerControl.Model.IdentityCenterConfiguration requestIdentityCenterUpdate_identityCenterUpdate_Associate = null;
            
             // populate Associate
            var requestIdentityCenterUpdate_identityCenterUpdate_AssociateIsNull = true;
            requestIdentityCenterUpdate_identityCenterUpdate_Associate = new Amazon.CredentialBrokerControl.Model.IdentityCenterConfiguration();
            System.String requestIdentityCenterUpdate_identityCenterUpdate_Associate_identityCenterUpdate_Associate_IdcInstanceArn = null;
            if (cmdletContext.IdentityCenterUpdate_Associate_IdcInstanceArn != null)
            {
                requestIdentityCenterUpdate_identityCenterUpdate_Associate_identityCenterUpdate_Associate_IdcInstanceArn = cmdletContext.IdentityCenterUpdate_Associate_IdcInstanceArn;
            }
            if (requestIdentityCenterUpdate_identityCenterUpdate_Associate_identityCenterUpdate_Associate_IdcInstanceArn != null)
            {
                requestIdentityCenterUpdate_identityCenterUpdate_Associate.IdcInstanceArn = requestIdentityCenterUpdate_identityCenterUpdate_Associate_identityCenterUpdate_Associate_IdcInstanceArn;
                requestIdentityCenterUpdate_identityCenterUpdate_AssociateIsNull = false;
            }
             // determine if requestIdentityCenterUpdate_identityCenterUpdate_Associate should be set to null
            if (requestIdentityCenterUpdate_identityCenterUpdate_AssociateIsNull)
            {
                requestIdentityCenterUpdate_identityCenterUpdate_Associate = null;
            }
            if (requestIdentityCenterUpdate_identityCenterUpdate_Associate != null)
            {
                request.IdentityCenterUpdate.Associate = requestIdentityCenterUpdate_identityCenterUpdate_Associate;
                requestIdentityCenterUpdateIsNull = false;
            }
             // determine if request.IdentityCenterUpdate should be set to null
            if (requestIdentityCenterUpdateIsNull)
            {
                request.IdentityCenterUpdate = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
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
        
        private Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse CallAWSServiceOperation(IAmazonCredentialBrokerControl client, Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker Control", "UpdateCredentialProviderPool");
            try
            {
                return client.UpdateCredentialProviderPoolAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CredentialProviderPoolIdentifier { get; set; }
            public System.String EncryptionConfiguration_CustomerManaged_KmsKeyIdentifier { get; set; }
            public Amazon.CredentialBrokerControl.Model.Unit EncryptionConfiguration_ServiceManaged { get; set; }
            public System.String IdentityCenterUpdate_Associate_IdcInstanceArn { get; set; }
            public Amazon.CredentialBrokerControl.Model.Unit IdentityCenterUpdate_Disassociate { get; set; }
            public System.String Name { get; set; }
            public System.Func<Amazon.CredentialBrokerControl.Model.UpdateCredentialProviderPoolResponse, UpdateIAMCBCredentialProviderPoolCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
