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
    /// Accepts an asynchronous request to delete a CredentialProvider of any provider type.
    /// 
    ///  
    /// <para>
    /// The operation is idempotent. Poll <c>GetCredentialProvider</c> until it returns a
    /// resource-not-found error to observe that deletion has finished.
    /// </para><para><b>Required permissions:</b> in addition to permission for this operation, the service
    /// performs <c>secretsmanager:DeleteSecret</c> on your behalf, but only when the provider's
    /// credential is held in a secret the service created. A provider that references a secret
    /// you own leaves that secret untouched.
    /// </para>
    /// </summary>
    [Cmdlet("Remove", "IAMCBCredentialProvider", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker Control DeleteCredentialProvider API operation.", Operation = new[] {"DeleteCredentialProvider"}, SelectReturnType = typeof(Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse))]
    [AWSCmdletOutput("Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse",
        "This cmdlet returns an Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse object containing multiple properties."
    )]
    public partial class RemoveIAMCBCredentialProviderCmdlet : AmazonCredentialBrokerControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CredentialProviderIdentifier
        /// <summary>
        /// <para>
        /// <para>Identifies a credential provider. Accepts either the provider's ARN or its service-generated
        /// ID; both refer to the same provider.</para>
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
        public System.String CredentialProviderIdentifier { get; set; }
        #endregion
        
        #region Parameter CredentialProviderPoolIdentifier
        /// <summary>
        /// <para>
        /// <para>Identifies a credential provider pool. Accepts either the pool's ARN or its service-generated
        /// ID; both refer to the same pool.</para>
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
        public System.String CredentialProviderPoolIdentifier { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse).
        /// Specifying the name of a property of type Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.CredentialProviderIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-IAMCBCredentialProvider (DeleteCredentialProvider)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse, RemoveIAMCBCredentialProviderCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CredentialProviderIdentifier = this.CredentialProviderIdentifier;
            #if MODULAR
            if (this.CredentialProviderIdentifier == null && ParameterWasBound(nameof(this.CredentialProviderIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter CredentialProviderIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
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
            var request = new Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderRequest();
            
            if (cmdletContext.CredentialProviderIdentifier != null)
            {
                request.CredentialProviderIdentifier = cmdletContext.CredentialProviderIdentifier;
            }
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
        
        private Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse CallAWSServiceOperation(IAmazonCredentialBrokerControl client, Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker Control", "DeleteCredentialProvider");
            try
            {
                return client.DeleteCredentialProviderAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CredentialProviderIdentifier { get; set; }
            public System.String CredentialProviderPoolIdentifier { get; set; }
            public System.Func<Amazon.CredentialBrokerControl.Model.DeleteCredentialProviderResponse, RemoveIAMCBCredentialProviderCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
