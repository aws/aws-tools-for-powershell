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
    /// Deletes a CredentialProviderPool. Deletion is asynchronous; the pool transitions to
    /// DELETING.
    /// 
    ///  
    /// <para>
    /// The operation is idempotent. Poll <c>GetCredentialProviderPool</c> until it returns
    /// a resource-not-found error to observe that deletion has finished.
    /// </para><para><b>Required permissions:</b> in addition to permission for this operation, the service
    /// performs <c>sso:DeleteApplication</c> on your behalf, but only when the pool is associated
    /// with an IAM Identity Center instance.
    /// </para>
    /// </summary>
    [Cmdlet("Remove", "IAMCBCredentialProviderPool", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker Control DeleteCredentialProviderPool API operation.", Operation = new[] {"DeleteCredentialProviderPool"}, SelectReturnType = typeof(Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse))]
    [AWSCmdletOutput("Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse",
        "This cmdlet returns an Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse object containing multiple properties."
    )]
    public partial class RemoveIAMCBCredentialProviderPoolCmdlet : AmazonCredentialBrokerControlClientCmdlet, IExecutor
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse).
        /// Specifying the name of a property of type Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-IAMCBCredentialProviderPool (DeleteCredentialProviderPool)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse, RemoveIAMCBCredentialProviderPoolCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CredentialProviderPoolIdentifier = this.CredentialProviderPoolIdentifier;
            #if MODULAR
            if (this.CredentialProviderPoolIdentifier == null && ParameterWasBound(nameof(this.CredentialProviderPoolIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter CredentialProviderPoolIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolRequest();
            
            if (cmdletContext.CredentialProviderPoolIdentifier != null)
            {
                request.CredentialProviderPoolIdentifier = cmdletContext.CredentialProviderPoolIdentifier;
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
        
        private Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse CallAWSServiceOperation(IAmazonCredentialBrokerControl client, Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker Control", "DeleteCredentialProviderPool");
            try
            {
                return client.DeleteCredentialProviderPoolAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Func<Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderPoolResponse, RemoveIAMCBCredentialProviderPoolCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
