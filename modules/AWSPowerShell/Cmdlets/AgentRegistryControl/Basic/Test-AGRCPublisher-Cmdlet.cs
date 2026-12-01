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
using Amazon.AgentRegistryControl;
using Amazon.AgentRegistryControl.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AGRC
{
    /// <summary>
    /// Restarts domain verification for a publisher that is <c>FAILED</c> or <c>SUSPENDED</c>.
    /// The publisher returns to <c>ACTION_REQUIRED</c> with a new <c>domainChallenge</c>,
    /// which the response includes. Update the Domain Name System (DNS) TXT record with the
    /// new <c>recordValue</c>. The previous value no longer verifies the domain. The request
    /// fails with <c>ConflictException</c> if the publisher is <c>ACTIVE</c>, verification
    /// is already in progress (<c>ACTION_REQUIRED</c>), or the publisher is being deleted.
    /// </summary>
    [Cmdlet("Test", "AGRCPublisher")]
    [OutputType("Amazon.AgentRegistryControl.Model.ValidatePublisherResponse")]
    [AWSCmdlet("Calls the Agent Registry Control ValidatePublisher API operation.", Operation = new[] {"ValidatePublisher"}, SelectReturnType = typeof(Amazon.AgentRegistryControl.Model.ValidatePublisherResponse))]
    [AWSCmdletOutput("Amazon.AgentRegistryControl.Model.ValidatePublisherResponse",
        "This cmdlet returns an Amazon.AgentRegistryControl.Model.ValidatePublisherResponse object containing multiple properties."
    )]
    public partial class TestAGRCPublisherCmdlet : AmazonAgentRegistryControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter PublisherArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the publisher to verify again.</para>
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
        public System.String PublisherArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AgentRegistryControl.Model.ValidatePublisherResponse).
        /// Specifying the name of a property of type Amazon.AgentRegistryControl.Model.ValidatePublisherResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AgentRegistryControl.Model.ValidatePublisherResponse, TestAGRCPublisherCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.PublisherArn = this.PublisherArn;
            #if MODULAR
            if (this.PublisherArn == null && ParameterWasBound(nameof(this.PublisherArn)))
            {
                WriteWarning("You are passing $null as a value for parameter PublisherArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AgentRegistryControl.Model.ValidatePublisherRequest();
            
            if (cmdletContext.PublisherArn != null)
            {
                request.PublisherArn = cmdletContext.PublisherArn;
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
        
        private Amazon.AgentRegistryControl.Model.ValidatePublisherResponse CallAWSServiceOperation(IAmazonAgentRegistryControl client, Amazon.AgentRegistryControl.Model.ValidatePublisherRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Agent Registry Control", "ValidatePublisher");
            try
            {
                return client.ValidatePublisherAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String PublisherArn { get; set; }
            public System.Func<Amazon.AgentRegistryControl.Model.ValidatePublisherResponse, TestAGRCPublisherCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
