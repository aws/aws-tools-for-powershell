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
    /// Reports the status of a provisioning request to Security Hub, and sends the provider
    /// parameters. Security Hub sends a provisioning request to the provider for a provider
    /// tenant or a provider deployment. Call this operation to respond to it.
    /// 
    ///  
    /// <para>
    /// Only the provider of an Extended plan product can call this operation, from its registered
    /// Amazon Web Services account.
    /// </para>
    /// </summary>
    [Cmdlet("Write", "SHUBProviderParameter", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityHub.Model.PutProviderParametersResponse")]
    [AWSCmdlet("Calls the AWS SecurityHub PutProviderParameters API operation.", Operation = new[] {"PutProviderParameters"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.PutProviderParametersResponse))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.PutProviderParametersResponse",
        "This cmdlet returns an Amazon.SecurityHub.Model.PutProviderParametersResponse object containing multiple properties."
    )]
    public partial class WriteSHUBProviderParameterCmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CustomerAccountId
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services account ID of the customer that the provisioning request is
        /// for. The value must match the account in the provisioning request.</para>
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
        public System.String CustomerAccountId { get; set; }
        #endregion
        
        #region Parameter FailedReason
        /// <summary>
        /// <para>
        /// <para>The reason that the provisioning failed. Specify this parameter only if <c>ProvisioningStatus</c>
        /// is <c>FAILED</c>. Your customer can see this value. The value can be up to 1,024 characters.
        /// It can't contain control characters, for example, tabs or line breaks.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String FailedReason { get; set; }
        #endregion
        
        #region Parameter MessageId
        /// <summary>
        /// <para>
        /// <para>The identifier of the provisioning request that Security Hub sent to the provider.
        /// Use the value from the provisioning request.</para>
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
        public System.String MessageId { get; set; }
        #endregion
        
        #region Parameter ProviderParameter
        /// <summary>
        /// <para>
        /// <para>The values of the provider parameters that the capability template declares, as key-value
        /// pairs. You can specify up to 100 parameters. Security Hub doesn't store a key that
        /// the template doesn't declare. If you specify such a key, the response includes <c>Error</c>,
        /// which names the key.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProviderParameters")]
        public Amazon.SecurityHub.Model.ProviderParameter[] ProviderParameter { get; set; }
        #endregion
        
        #region Parameter ProvisioningStatus
        /// <summary>
        /// <para>
        /// <para>The status of the provisioning.</para><para>Send <c>ACKNOWLEDGED</c> first, then <c>IN_PROGRESS</c> zero or more times, and then
        /// <c>COMPLETED</c> or <c>FAILED</c>. <c>COMPLETED</c> and <c>FAILED</c> are final, and
        /// you can't change one to the other. If you send any other status that doesn't follow
        /// the current status, Security Hub ignores the request and returns a successful response.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.SecurityHub.ProvisioningStatus")]
        public Amazon.SecurityHub.ProvisioningStatus ProvisioningStatus { get; set; }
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.PutProviderParametersResponse).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.PutProviderParametersResponse will result in that property being returned.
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.CustomerAccountId),
                nameof(this.MessageId)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-SHUBProviderParameter (PutProviderParameters)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.PutProviderParametersResponse, WriteSHUBProviderParameterCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.CustomerAccountId = this.CustomerAccountId;
            #if MODULAR
            if (this.CustomerAccountId == null && ParameterWasBound(nameof(this.CustomerAccountId)))
            {
                WriteWarning("You are passing $null as a value for parameter CustomerAccountId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.FailedReason = this.FailedReason;
            context.MessageId = this.MessageId;
            #if MODULAR
            if (this.MessageId == null && ParameterWasBound(nameof(this.MessageId)))
            {
                WriteWarning("You are passing $null as a value for parameter MessageId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.ProviderParameter != null)
            {
                context.ProviderParameter = new List<Amazon.SecurityHub.Model.ProviderParameter>(this.ProviderParameter);
            }
            context.ProvisioningStatus = this.ProvisioningStatus;
            #if MODULAR
            if (this.ProvisioningStatus == null && ParameterWasBound(nameof(this.ProvisioningStatus)))
            {
                WriteWarning("You are passing $null as a value for parameter ProvisioningStatus which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SecurityHub.Model.PutProviderParametersRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.CustomerAccountId != null)
            {
                request.CustomerAccountId = cmdletContext.CustomerAccountId;
            }
            if (cmdletContext.FailedReason != null)
            {
                request.FailedReason = cmdletContext.FailedReason;
            }
            if (cmdletContext.MessageId != null)
            {
                request.MessageId = cmdletContext.MessageId;
            }
            if (cmdletContext.ProviderParameter != null)
            {
                request.ProviderParameters = cmdletContext.ProviderParameter;
            }
            if (cmdletContext.ProvisioningStatus != null)
            {
                request.ProvisioningStatus = cmdletContext.ProvisioningStatus;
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
        
        private Amazon.SecurityHub.Model.PutProviderParametersResponse CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.PutProviderParametersRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "PutProviderParameters");
            try
            {
                return client.PutProviderParametersAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CustomerAccountId { get; set; }
            public System.String FailedReason { get; set; }
            public System.String MessageId { get; set; }
            public List<Amazon.SecurityHub.Model.ProviderParameter> ProviderParameter { get; set; }
            public Amazon.SecurityHub.ProvisioningStatus ProvisioningStatus { get; set; }
            public System.Func<Amazon.SecurityHub.Model.PutProviderParametersResponse, WriteSHUBProviderParameterCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
