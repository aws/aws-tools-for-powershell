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
using Amazon.SecurityHub;
using Amazon.SecurityHub.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SHUB
{
    /// <summary>
    /// Updates a provider tenant. Use this operation to change the key that Security Hub
    /// uses to encrypt your tenant data, or to try again after the tenant status is <c>PROVIDER_PROVISIONING_FAILED</c>.
    /// You can't change the tenant data.
    /// 
    ///  
    /// <para>
    /// Only the Security Hub delegated administrator account can call this operation. You
    /// can update a tenant only if its status is <c>PROVIDER_PROVISIONING_COMPLETED</c> or
    /// <c>PROVIDER_PROVISIONING_FAILED</c>. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html">Encryption
    /// at rest for Extended plan tenant data</a> in the <i>Security Hub User Guide</i>.
    /// </para><para>
    /// If the customer managed key that currently encrypts the tenant data is disabled, scheduled
    /// for deletion, or deleted, this operation returns a <c>ConflictException</c>. For how
    /// to restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
    /// availability</a> in the <i>Security Hub User Guide</i>.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "SHUBProviderTenant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityHub.Model.UpdateProviderTenantResponse")]
    [AWSCmdlet("Calls the AWS SecurityHub UpdateProviderTenant API operation.", Operation = new[] {"UpdateProviderTenant"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.UpdateProviderTenantResponse))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.UpdateProviderTenantResponse",
        "This cmdlet returns an Amazon.SecurityHub.Model.UpdateProviderTenantResponse object containing multiple properties."
    )]
    public partial class UpdateSHUBProviderTenantCmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter EncryptionKeyType
        /// <summary>
        /// <para>
        /// <para>The type of key that Security Hub uses to encrypt the tenant data. To change to an
        /// Amazon Web Services owned key, specify <c>AWS_OWNED_KEY</c> and don't specify <c>KmsEncryptionKeyId</c>.
        /// To change to a customer managed key, specify <c>CUSTOMER_MANAGED_KEY</c> and <c>KmsEncryptionKeyId</c>.
        /// If you specify neither this parameter nor <c>KmsEncryptionKeyId</c>, the encryption
        /// settings don't change.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.EncryptionKeyType")]
        public Amazon.SecurityHub.EncryptionKeyType EncryptionKeyType { get; set; }
        #endregion
        
        #region Parameter KmsEncryptionKeyId
        /// <summary>
        /// <para>
        /// <para>The customer managed key in Key Management Service (KMS) that Security Hub uses to
        /// encrypt the tenant data. Specify one of the following:</para><ul><li><para>The key ID, for example <c>1234abcd-12ab-34cd-56ef-1234567890ab</c></para></li><li><para>The key ARN, for example <c>arn:aws:kms:aa-example-1:111122223333:key/1234abcd-12ab-34cd-56ef-1234567890ab</c></para></li><li><para>The alias name, for example <c>alias/ExampleAlias</c></para></li><li><para>The alias ARN, for example <c>arn:aws:kms:aa-example-1:111122223333:alias/ExampleAlias</c></para></li></ul><para>The key must be in the same Amazon Web Services Region where you call the operation.
        /// It must be an enabled symmetric encryption key (<c>SYMMETRIC_DEFAULT</c>) with the
        /// key usage <c>ENCRYPT_DECRYPT</c>. To change from an Amazon Web Services owned key
        /// to a customer managed key, you must also set <c>EncryptionKeyType</c> to <c>CUSTOMER_MANAGED_KEY</c>.
        /// If you specify neither this parameter nor <c>EncryptionKeyType</c>, the encryption
        /// settings don't change.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsEncryptionKeyId { get; set; }
        #endregion
        
        #region Parameter TenantId
        /// <summary>
        /// <para>
        /// <para>The identifier of the provider tenant to update.</para>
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
        public System.String TenantId { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to make sure that the operation
        /// completes no more than one time. If this token matches a previous request, Security
        /// Hub returns the result of the first request and doesn't perform the operation again.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.UpdateProviderTenantResponse).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.UpdateProviderTenantResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TenantId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SHUBProviderTenant (UpdateProviderTenant)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.UpdateProviderTenantResponse, UpdateSHUBProviderTenantCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.EncryptionKeyType = this.EncryptionKeyType;
            context.KmsEncryptionKeyId = this.KmsEncryptionKeyId;
            context.TenantId = this.TenantId;
            #if MODULAR
            if (this.TenantId == null && ParameterWasBound(nameof(this.TenantId)))
            {
                WriteWarning("You are passing $null as a value for parameter TenantId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SecurityHub.Model.UpdateProviderTenantRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.EncryptionKeyType != null)
            {
                request.EncryptionKeyType = cmdletContext.EncryptionKeyType;
            }
            if (cmdletContext.KmsEncryptionKeyId != null)
            {
                request.KmsEncryptionKeyId = cmdletContext.KmsEncryptionKeyId;
            }
            if (cmdletContext.TenantId != null)
            {
                request.TenantId = cmdletContext.TenantId;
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
        
        private Amazon.SecurityHub.Model.UpdateProviderTenantResponse CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.UpdateProviderTenantRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "UpdateProviderTenant");
            try
            {
                return client.UpdateProviderTenantAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.SecurityHub.EncryptionKeyType EncryptionKeyType { get; set; }
            public System.String KmsEncryptionKeyId { get; set; }
            public System.String TenantId { get; set; }
            public System.Func<Amazon.SecurityHub.Model.UpdateProviderTenantResponse, UpdateSHUBProviderTenantCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
