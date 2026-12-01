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
using Amazon.IdentityManagement;
using Amazon.IdentityManagement.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAM
{
    /// <summary>
    /// Deletes a workload identity provider.
    /// 
    ///  
    /// <para>
    /// The provider must be empty first. A workload identity template that still references
    /// it causes <c>DeleteConflictException</c>. Delete every X.509 outbound signer on the
    /// provider before you delete the provider itself. A provider that does not exist returns
    /// <c>NoSuchEntityException</c> rather than success, so a mis-addressed ARN cannot read
    /// as a completed delete.
    /// </para><para>
    /// The response carries a <c>DeletionTaskId</c>, a unique token that expires 24 hours
    /// after the call. Pass it to <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProviderDeletionStatus.html">GetWorkloadIdentityProviderDeletionStatus</a>
    /// to read the status of the deletion.
    /// </para>
    /// </summary>
    [Cmdlet("Remove", "IAMWorkloadIdentityProvider", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Identity and Access Management DeleteWorkloadIdentityProvider API operation.", Operation = new[] {"DeleteWorkloadIdentityProvider"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse))]
    [AWSCmdletOutput("System.String or Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse) can be returned by specifying '-Select *'."
    )]
    public partial class RemoveIAMWorkloadIdentityProviderCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter WorkloadIdentityProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the provider to delete.</para>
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
        public System.String WorkloadIdentityProviderArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DeletionTaskId'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse).
        /// Specifying the name of a property of type Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "DeletionTaskId";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.WorkloadIdentityProviderArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-IAMWorkloadIdentityProvider (DeleteWorkloadIdentityProvider)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse, RemoveIAMWorkloadIdentityProviderCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.WorkloadIdentityProviderArn = this.WorkloadIdentityProviderArn;
            #if MODULAR
            if (this.WorkloadIdentityProviderArn == null && ParameterWasBound(nameof(this.WorkloadIdentityProviderArn)))
            {
                WriteWarning("You are passing $null as a value for parameter WorkloadIdentityProviderArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderRequest();
            
            if (cmdletContext.WorkloadIdentityProviderArn != null)
            {
                request.WorkloadIdentityProviderArn = cmdletContext.WorkloadIdentityProviderArn;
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
        
        private Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "DeleteWorkloadIdentityProvider");
            try
            {
                return client.DeleteWorkloadIdentityProviderAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String WorkloadIdentityProviderArn { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderResponse, RemoveIAMWorkloadIdentityProviderCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DeletionTaskId;
        }
        
    }
}
