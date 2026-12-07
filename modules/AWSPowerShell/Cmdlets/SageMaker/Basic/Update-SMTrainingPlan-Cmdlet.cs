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
using Amazon.SageMaker;
using Amazon.SageMaker.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SM
{
    /// <summary>
    /// Use this operation to update a training plan. You can update the target resources
    /// that the plan is associated with: add a target resource so that more than one type
    /// of workload can use the plan's capacity, or remove one. Specify the complete list
    /// of target resources that you want the plan to have. Your list must differ from the
    /// plan's current list by exactly one target resource.
    /// 
    ///  
    /// <para>
    /// When you add a target resource, the status of its association is <c>Pending</c> until
    /// the target resource can use the plan's capacity, and then <c>Active</c>. If the association
    /// fails, its status is <c>Failed</c>. To try again, call UpdateTrainingPlan with the
    /// same list. To check the status, call <a href="https://docs.aws.amazon.com/sagemaker/latest/APIReference/API_DescribeTrainingPlan.html">DescribeTrainingPlan</a>
    /// and look at <c>ResourceAssociations</c>. To find which target resources a training
    /// plan offering supports, see <c>EligibleResources</c> in the response of <a href="https://docs.aws.amazon.com/sagemaker/latest/APIReference/API_SearchTrainingPlanOfferings.html">SearchTrainingPlanOfferings</a>.
    /// </para><para>
    /// The following rules apply:
    /// </para><ul><li><para>
    /// Only the account that owns the training plan can update it.
    /// </para></li><li><para>
    /// The plan's status must be <c>Scheduled</c> (bought, and waiting for its start time)
    /// or <c>Active</c> (its capacity is available now).
    /// </para></li><li><para>
    /// You can't remove the target resource that the plan was bought for.
    /// </para></li><li><para>
    /// You can't change the target resources of an UltraServer plan.
    /// </para></li></ul>
    /// </summary>
    [Cmdlet("Update", "SMTrainingPlan", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SageMaker.Model.UpdateTrainingPlanResponse")]
    [AWSCmdlet("Calls the Amazon SageMaker Service UpdateTrainingPlan API operation.", Operation = new[] {"UpdateTrainingPlan"}, SelectReturnType = typeof(Amazon.SageMaker.Model.UpdateTrainingPlanResponse))]
    [AWSCmdletOutput("Amazon.SageMaker.Model.UpdateTrainingPlanResponse",
        "This cmdlet returns an Amazon.SageMaker.Model.UpdateTrainingPlanResponse object containing multiple properties."
    )]
    public partial class UpdateSMTrainingPlanCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter TargetResource
        /// <summary>
        /// <para>
        /// <para>The complete list of target resources that you want the training plan to have. Include
        /// the plan's current target resources and add or remove exactly one target resource.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("TargetResources")]
        public System.String[] TargetResource { get; set; }
        #endregion
        
        #region Parameter TrainingPlanArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN); of the training plan to update.</para>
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
        public System.String TrainingPlanArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.UpdateTrainingPlanResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.UpdateTrainingPlanResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TrainingPlanArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SMTrainingPlan (UpdateTrainingPlan)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.UpdateTrainingPlanResponse, UpdateSMTrainingPlanCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.TargetResource != null)
            {
                context.TargetResource = new List<System.String>(this.TargetResource);
            }
            #if MODULAR
            if (this.TargetResource == null && ParameterWasBound(nameof(this.TargetResource)))
            {
                WriteWarning("You are passing $null as a value for parameter TargetResource which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.TrainingPlanArn = this.TrainingPlanArn;
            #if MODULAR
            if (this.TrainingPlanArn == null && ParameterWasBound(nameof(this.TrainingPlanArn)))
            {
                WriteWarning("You are passing $null as a value for parameter TrainingPlanArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SageMaker.Model.UpdateTrainingPlanRequest();
            
            if (cmdletContext.TargetResource != null)
            {
                request.TargetResources = cmdletContext.TargetResource;
            }
            if (cmdletContext.TrainingPlanArn != null)
            {
                request.TrainingPlanArn = cmdletContext.TrainingPlanArn;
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
        
        private Amazon.SageMaker.Model.UpdateTrainingPlanResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.UpdateTrainingPlanRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "UpdateTrainingPlan");
            try
            {
                return client.UpdateTrainingPlanAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> TargetResource { get; set; }
            public System.String TrainingPlanArn { get; set; }
            public System.Func<Amazon.SageMaker.Model.UpdateTrainingPlanResponse, UpdateSMTrainingPlanCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
