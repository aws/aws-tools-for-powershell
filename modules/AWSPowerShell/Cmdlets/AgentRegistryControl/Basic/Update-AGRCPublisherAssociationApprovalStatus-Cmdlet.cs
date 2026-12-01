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
    /// Records a curator's decision, <c>APPROVED</c> or <c>REJECTED</c>, on the publisher
    /// association of a registry record. Repeating the decision that the association already
    /// has changes nothing. The same <c>approvalStatus</c> with a different <c>approvalStatusReason</c>
    /// updates the reason. If you have no access to a publisher association for the registry
    /// record, the request fails with <c>AccessDeniedException</c>. The request fails with
    /// <c>ConflictException</c> if the association isn't in a status that accepts the decision,
    /// such as <c>SUSPENDED</c>, or if it changed while the request was being applied. Get
    /// the association again before you decide whether to resubmit.
    /// </summary>
    [Cmdlet("Update", "AGRCPublisherAssociationApprovalStatus", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Agent Registry Control UpdatePublisherAssociationApprovalStatus API operation.", Operation = new[] {"UpdatePublisherAssociationApprovalStatus"}, SelectReturnType = typeof(Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse))]
    [AWSCmdletOutput("None or Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateAGRCPublisherAssociationApprovalStatusCmdlet : AmazonAgentRegistryControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ApprovalStatus
        /// <summary>
        /// <para>
        /// <para>The decision on the association: <c>APPROVED</c> or <c>REJECTED</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AgentRegistryControl.AssociationApprovalStatus")]
        public Amazon.AgentRegistryControl.AssociationApprovalStatus ApprovalStatus { get; set; }
        #endregion
        
        #region Parameter ApprovalStatusReason
        /// <summary>
        /// <para>
        /// <para>The reason for the decision. Can be an empty string, and can be up to 255 characters
        /// long.</para>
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
        public System.String ApprovalStatusReason { get; set; }
        #endregion
        
        #region Parameter RecordArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the registry record whose publisher association
        /// you're deciding on.</para>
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
        public System.String RecordArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.RecordArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-AGRCPublisherAssociationApprovalStatus (UpdatePublisherAssociationApprovalStatus)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse, UpdateAGRCPublisherAssociationApprovalStatusCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ApprovalStatus = this.ApprovalStatus;
            #if MODULAR
            if (this.ApprovalStatus == null && ParameterWasBound(nameof(this.ApprovalStatus)))
            {
                WriteWarning("You are passing $null as a value for parameter ApprovalStatus which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ApprovalStatusReason = this.ApprovalStatusReason;
            #if MODULAR
            if (this.ApprovalStatusReason == null && ParameterWasBound(nameof(this.ApprovalStatusReason)))
            {
                WriteWarning("You are passing $null as a value for parameter ApprovalStatusReason which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RecordArn = this.RecordArn;
            #if MODULAR
            if (this.RecordArn == null && ParameterWasBound(nameof(this.RecordArn)))
            {
                WriteWarning("You are passing $null as a value for parameter RecordArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusRequest();
            
            if (cmdletContext.ApprovalStatus != null)
            {
                request.ApprovalStatus = cmdletContext.ApprovalStatus;
            }
            if (cmdletContext.ApprovalStatusReason != null)
            {
                request.ApprovalStatusReason = cmdletContext.ApprovalStatusReason;
            }
            if (cmdletContext.RecordArn != null)
            {
                request.RecordArn = cmdletContext.RecordArn;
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
        
        private Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse CallAWSServiceOperation(IAmazonAgentRegistryControl client, Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Agent Registry Control", "UpdatePublisherAssociationApprovalStatus");
            try
            {
                return client.UpdatePublisherAssociationApprovalStatusAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.AgentRegistryControl.AssociationApprovalStatus ApprovalStatus { get; set; }
            public System.String ApprovalStatusReason { get; set; }
            public System.String RecordArn { get; set; }
            public System.Func<Amazon.AgentRegistryControl.Model.UpdatePublisherAssociationApprovalStatusResponse, UpdateAGRCPublisherAssociationApprovalStatusCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
