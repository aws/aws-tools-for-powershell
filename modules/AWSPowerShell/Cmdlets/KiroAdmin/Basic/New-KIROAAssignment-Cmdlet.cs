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
    /// Subscribes a user or group to a Kiro subscription tier, or adds a user or group to
    /// your account's credit pool. To subscribe a user or group, set `subscriptionType` to
    /// a Kiro tier. To add a user or group to the credit pool, set `subscriptionType` to
    /// `CREDIT_POOL`. To create the credit pool, set `assignmentType` to `CREATE_POOL` and
    /// `subscriptionType` to `CREDIT_POOL`, and omit `principalId` and `principalType`.
    /// </summary>
    [Cmdlet("New", "KIROAAssignment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Kiro Admin CreateAssignment API operation.", Operation = new[] {"CreateAssignment"}, SelectReturnType = typeof(Amazon.KiroAdmin.Model.CreateAssignmentResponse))]
    [AWSCmdletOutput("None or Amazon.KiroAdmin.Model.CreateAssignmentResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.KiroAdmin.Model.CreateAssignmentResponse) be returned by specifying '-Select *'."
    )]
    public partial class NewKIROAAssignmentCmdlet : AmazonKiroAdminClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AssignmentType
        /// <summary>
        /// <para>
        /// The type of request. The default is `ASSIGN_PRINCIPAL`.
        /// - `ASSIGN_PRINCIPAL` - Subscribes a user or group, or adds them to the credit pool.
        /// - `CREATE_POOL` - Creates the credit pool. Use with `subscriptionType` set to `CREDIT_POOL`,
        /// and don't specify a user or group.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.AssignmentType")]
        public Amazon.KiroAdmin.AssignmentType AssignmentType { get; set; }
        #endregion
        
        #region Parameter PrincipalId
        /// <summary>
        /// <para>
        /// The ID of the user or group. Required unless
        /// `assignmentType` is `CREATE_POOL`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PrincipalId { get; set; }
        #endregion
        
        #region Parameter PrincipalType
        /// <summary>
        /// <para>
        /// Whether `principalId` is a user or a group.
        /// Required unless `assignmentType` is `CREATE_POOL`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.PrincipalType")]
        public Amazon.KiroAdmin.PrincipalType PrincipalType { get; set; }
        #endregion
        
        #region Parameter SubscriptionType
        /// <summary>
        /// <para>
        /// The Kiro subscription tier to assign,
        /// or `CREDIT_POOL` to add the user or group to the credit pool.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.KiroAdmin.SubscriptionType")]
        public Amazon.KiroAdmin.SubscriptionType SubscriptionType { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.KiroAdmin.Model.CreateAssignmentResponse).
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-KIROAAssignment (CreateAssignment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.KiroAdmin.Model.CreateAssignmentResponse, NewKIROAAssignmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AssignmentType = this.AssignmentType;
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
            var request = new Amazon.KiroAdmin.Model.CreateAssignmentRequest();
            
            if (cmdletContext.AssignmentType != null)
            {
                request.AssignmentType = cmdletContext.AssignmentType;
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
        
        private Amazon.KiroAdmin.Model.CreateAssignmentResponse CallAWSServiceOperation(IAmazonKiroAdmin client, Amazon.KiroAdmin.Model.CreateAssignmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Kiro Admin", "CreateAssignment");
            try
            {
                return client.CreateAssignmentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.KiroAdmin.AssignmentType AssignmentType { get; set; }
            public System.String PrincipalId { get; set; }
            public Amazon.KiroAdmin.PrincipalType PrincipalType { get; set; }
            public Amazon.KiroAdmin.SubscriptionType SubscriptionType { get; set; }
            public System.Func<Amazon.KiroAdmin.Model.CreateAssignmentResponse, NewKIROAAssignmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
