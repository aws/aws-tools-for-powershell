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
    /// Creates a provider tenant for an Extended plan product. A provider tenant registers
    /// your organization with the provider of the product. Security Hub sends the tenant
    /// data to the provider, and the provider provisions your tenant.
    /// 
    ///  
    /// <para>
    /// Only the Security Hub delegated administrator account can call this operation. Your
    /// organization can have only one tenant for each product. For more information, see
    /// <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
    /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
    /// </para>
    /// </summary>
    [Cmdlet("New", "SHUBProviderTenant", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityHub.Model.CreateProviderTenantResponse")]
    [AWSCmdlet("Calls the AWS SecurityHub CreateProviderTenant API operation.", Operation = new[] {"CreateProviderTenant"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.CreateProviderTenantResponse))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.CreateProviderTenantResponse",
        "This cmdlet returns an Amazon.SecurityHub.Model.CreateProviderTenantResponse object containing multiple properties."
    )]
    public partial class NewSHUBProviderTenantCmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter EncryptionKeyType
        /// <summary>
        /// <para>
        /// <para>The type of key that Security Hub uses to encrypt the tenant data. If you specify
        /// <c>CUSTOMER_MANAGED_KEY</c>, you must also specify <c>KmsEncryptionKeyId</c>. If you
        /// specify <c>AWS_OWNED_KEY</c>, don't specify <c>KmsEncryptionKeyId</c>.</para><para>If you don't specify this parameter and you specify <c>KmsEncryptionKeyId</c>, Security
        /// Hub uses <c>CUSTOMER_MANAGED_KEY</c>. If you specify neither parameter, Security Hub
        /// uses <c>AWS_OWNED_KEY</c>.</para>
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
        /// key usage <c>ENCRYPT_DECRYPT</c>. If you specify this parameter, you must also specify
        /// <c>TenantData</c>. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-requirements">Key
        /// requirements</a> in the <i>Security Hub User Guide</i>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsEncryptionKeyId { get; set; }
        #endregion
        
        #region Parameter ProductId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Extended plan product. Your account must be subscribed to the
        /// product.</para>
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
        public System.String ProductId { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to add to the provider tenant.</para><para />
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
        
        #region Parameter TenantData
        /// <summary>
        /// <para>
        /// <para>The provider sign-up information, as a list of key-value pairs. The product sets the
        /// keys that it requires and the format of each value. You can specify up to 20 items.
        /// You can't change the tenant data after you create the tenant. For the keys that each
        /// product requires, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-setup.html#securityhub-v2-extended-plan-deployment-prereqs-provider-keys">Tenant
        /// data and deployment parameters</a> in the <i>Security Hub User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.SecurityHub.Model.TenantDataItem[] TenantData { get; set; }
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.CreateProviderTenantResponse).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.CreateProviderTenantResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ProductId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SHUBProviderTenant (CreateProviderTenant)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.CreateProviderTenantResponse, NewSHUBProviderTenantCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.EncryptionKeyType = this.EncryptionKeyType;
            context.KmsEncryptionKeyId = this.KmsEncryptionKeyId;
            context.ProductId = this.ProductId;
            #if MODULAR
            if (this.ProductId == null && ParameterWasBound(nameof(this.ProductId)))
            {
                WriteWarning("You are passing $null as a value for parameter ProductId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            if (this.TenantData != null)
            {
                context.TenantData = new List<Amazon.SecurityHub.Model.TenantDataItem>(this.TenantData);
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
            var request = new Amazon.SecurityHub.Model.CreateProviderTenantRequest();
            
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
            if (cmdletContext.ProductId != null)
            {
                request.ProductId = cmdletContext.ProductId;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.TenantData != null)
            {
                request.TenantData = cmdletContext.TenantData;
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
        
        private Amazon.SecurityHub.Model.CreateProviderTenantResponse CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.CreateProviderTenantRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "CreateProviderTenant");
            try
            {
                return client.CreateProviderTenantAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ProductId { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public List<Amazon.SecurityHub.Model.TenantDataItem> TenantData { get; set; }
            public System.Func<Amazon.SecurityHub.Model.CreateProviderTenantResponse, NewSHUBProviderTenantCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
