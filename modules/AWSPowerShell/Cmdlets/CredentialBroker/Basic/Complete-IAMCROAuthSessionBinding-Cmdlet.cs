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
using Amazon.CredentialBroker;
using Amazon.CredentialBroker.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAMCR
{
    /// <summary>
    /// Completes a consent session. Call this from the handler at your session-binding URL,
    /// over a session carrying the same end-user identity that started the flow. On a match
    /// the broker obtains the token and holds it for later retrieval. On a mismatch it fails
    /// with AccessDeniedException and reason SESSION_BINDING_IDENTITY_MISMATCH, and no token
    /// is kept.
    /// </summary>
    [Cmdlet("Complete", "IAMCROAuthSessionBinding", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS IAM CredentialBroker CompleteOAuthSessionBinding API operation.", Operation = new[] {"CompleteOAuthSessionBinding"}, SelectReturnType = typeof(Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse))]
    [AWSCmdletOutput("System.String or Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse) can be returned by specifying '-Select *'."
    )]
    public partial class CompleteIAMCROAuthSessionBindingCmdlet : AmazonCredentialBrokerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SessionUri
        /// <summary>
        /// <para>
        /// <para>The session handle from StartOAuthSession.</para>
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
        public System.String SessionUri { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'SessionUri'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse).
        /// Specifying the name of a property of type Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "SessionUri";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.SessionUri), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Complete-IAMCROAuthSessionBinding (CompleteOAuthSessionBinding)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse, CompleteIAMCROAuthSessionBindingCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.SessionUri = this.SessionUri;
            #if MODULAR
            if (this.SessionUri == null && ParameterWasBound(nameof(this.SessionUri)))
            {
                WriteWarning("You are passing $null as a value for parameter SessionUri which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingRequest();
            
            if (cmdletContext.SessionUri != null)
            {
                request.SessionUri = cmdletContext.SessionUri;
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
        
        private Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse CallAWSServiceOperation(IAmazonCredentialBroker client, Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CredentialBroker", "CompleteOAuthSessionBinding");
            try
            {
                return client.CompleteOAuthSessionBindingAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String SessionUri { get; set; }
            public System.Func<Amazon.CredentialBroker.Model.CompleteOAuthSessionBindingResponse, CompleteIAMCROAuthSessionBindingCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.SessionUri;
        }
        
    }
}
