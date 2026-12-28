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
using Amazon.KiroAdmin;
using Amazon.KiroAdmin.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.KIROA
{
    /// <summary>
    /// Unsubscribes a user or group from Kiro, or removes them from the credit pool when
    /// `subscriptionType` is `CREDIT_POOL`. Use `deletionMode` to choose whether access ends
    /// now or at the end of the billing period.
    /// </summary>
    [Cmdlet("Remove", "KIROAAssignment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Kiro Admin DeleteAssignment API operation.", Operation = new[] {"DeleteAssignment"}, SelectReturnType = typeof(Amazon.KiroAdmin.Model.DeleteAssignmentResponse))]
    [AWSCmdletOutput("None or Amazon.KiroAdmin.Model.DeleteAssignmentResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.KiroAdmin.Model.DeleteAssignmentResponse) be returned by specifying '-Select *'."
    )]
    public partial class RemoveKIROAAssignmentCmdlet : AmazonKiroAdminClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DeletionMode
        /// <summary>
        /// <para>
        /// When access ends. - `IMMEDIATE` - Access
        /// ends now. Billing continues to the end of the billing period. - `END_OF_PERIOD` -
        /// Access and billing both end at the end of the billing period.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.DeletionMode")]
        public Amazon.KiroAdmin.DeletionMode DeletionMode { get; set; }
        #endregion
        
        #region Parameter DeletionScope
        /// <summary>
        /// <para>
        /// The scope of the request. The default is
        /// `PRINCIPAL`. - `PRINCIPAL` - Deletes the assignment for `principalId`. - `RECONCILE_STALE`
        /// - Removes the IAM Identity Center application assignments of users and groups in the
        /// profile that no longer have a Kiro subscription. Don't specify `principalId` or `principalType`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.DeletionScope")]
        public Amazon.KiroAdmin.DeletionScope DeletionScope { get; set; }
        #endregion
        
        #region Parameter PrincipalId
        /// <summary>
        /// <para>
        /// The ID of the user or group. Required unless
        /// `deletionScope` is `RECONCILE_STALE`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PrincipalId { get; set; }
        #endregion
        
        #region Parameter PrincipalType
        /// <summary>
        /// <para>
        /// Whether `principalId` is a user or a group.
        /// Required unless `deletionScope` is `RECONCILE_STALE`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.PrincipalType")]
        public Amazon.KiroAdmin.PrincipalType PrincipalType { get; set; }
        #endregion
        
        #region Parameter SubscriptionType
        /// <summary>
        /// <para>
        /// The subscription type of the assignment
        /// to delete. Use `CREDIT_POOL` to remove the user or group from the credit pool.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.SubscriptionType")]
        public Amazon.KiroAdmin.SubscriptionType SubscriptionType { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.KiroAdmin.Model.DeleteAssignmentResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.PrincipalId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-KIROAAssignment (DeleteAssignment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.KiroAdmin.Model.DeleteAssignmentResponse, RemoveKIROAAssignmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DeletionMode = this.DeletionMode;
            context.DeletionScope = this.DeletionScope;
            context.PrincipalId = this.PrincipalId;
            context.PrincipalType = this.PrincipalType;
            context.SubscriptionType = this.SubscriptionType;
            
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
            var request = new Amazon.KiroAdmin.Model.DeleteAssignmentRequest();
            
            if (cmdletContext.DeletionMode != null)
            {
                request.DeletionMode = cmdletContext.DeletionMode;
            }
            if (cmdletContext.DeletionScope != null)
            {
                request.DeletionScope = cmdletContext.DeletionScope;
            }
            if (cmdletContext.PrincipalId != null)
            {
                request.PrincipalId = cmdletContext.PrincipalId;
            }
            if (cmdletContext.PrincipalType != null)
            {
                request.PrincipalType = cmdletContext.PrincipalType;
            }
            if (cmdletContext.SubscriptionType != null)
            {
                request.SubscriptionType = cmdletContext.SubscriptionType;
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
        
        private Amazon.KiroAdmin.Model.DeleteAssignmentResponse CallAWSServiceOperation(IAmazonKiroAdmin client, Amazon.KiroAdmin.Model.DeleteAssignmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Kiro Admin", "DeleteAssignment");
            try
            {
                return client.DeleteAssignmentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.KiroAdmin.DeletionMode DeletionMode { get; set; }
            public Amazon.KiroAdmin.DeletionScope DeletionScope { get; set; }
            public System.String PrincipalId { get; set; }
            public Amazon.KiroAdmin.PrincipalType PrincipalType { get; set; }
            public Amazon.KiroAdmin.SubscriptionType SubscriptionType { get; set; }
            public System.Func<Amazon.KiroAdmin.Model.DeleteAssignmentResponse, RemoveKIROAAssignmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
