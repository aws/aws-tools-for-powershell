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
using Amazon.Lambda;
using Amazon.Lambda.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.LM
{
    /// <summary>
    /// Starts a <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs.html">durable
    /// execution job</a> that stops the durable executions of a Lambda durable function that
    /// match the filters. Stopped executions change to <c>STOPPED</c> and can't be resumed.
    /// You get a job ID back right away. To track the job, call <c>GetDurableExecutionJob</c>,
    /// and to stop it, call <c>CancelDurableExecutionJob</c>.
    /// 
    ///  
    /// <para>
    /// To use this operation, you must also have permission for <c>lambda:StopDurableExecution</c>
    /// on the function's durable executions, because the job stops each execution by calling
    /// <c>StopDurableExecution</c> as you. If a stop request is denied or fails with an error
    /// that can't be retried, the job fails, and <c>FailureReason</c> says why. Executions
    /// that the job already stopped stay stopped. For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-security.html#durable-bulk-job-permissions">Permissions
    /// for durable execution jobs</a>.
    /// </para><para>
    /// The job can miss an execution that changes status while the job runs, or one that
    /// started shortly before the job and isn't listed yet. If matching executions remain
    /// after the job finishes, start another job.
    /// </para><para>
    /// A function version can have one active job (status <c>IN_PROGRESS</c> or <c>CANCELLING</c>),
    /// and a job that covers all versions blocks every other job for the function. A conflicting
    /// request returns a <c>ResourceConflictException</c>. An account can have up to 5 active
    /// jobs in each Amazon Web Services Region. Beyond that, this operation returns a <c>TooManyRequestsException</c>
    /// with the reason <c>ConcurrentJobLimitExceeded</c>. Wait for a job to finish, or cancel
    /// one, before you start another. For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html#durable-execution-jobs-stop-limits">Stop
    /// job limits</a>.
    /// </para><para>
    /// For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html">Stopping
    /// executions in bulk</a>.
    /// </para>
    /// </summary>
    [Cmdlet("Stop", "LMDurableExecutionsByFunction", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse")]
    [AWSCmdlet("Calls the AWS Lambda StopDurableExecutionsByFunction API operation.", Operation = new[] {"StopDurableExecutionsByFunction"}, SelectReturnType = typeof(Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse))]
    [AWSCmdletOutput("Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse",
        "This cmdlet returns an Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse object containing multiple properties."
    )]
    public partial class StopLMDurableExecutionsByFunctionCmdlet : AmazonLambdaClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DryRun
        /// <summary>
        /// <para>
        /// <para>Specifies whether to count the executions that match the filters without stopping
        /// them. <c>GetDurableExecutionJob</c> returns the count in <c>ApproximateExecutionsToStopCount</c>.
        /// A dry-run job counts toward the same job limits as a job that stops executions. The
        /// default value is <c>false</c>. For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs-stop.html#durable-execution-jobs-stop-dry-run">Preview
        /// a stop job with a dry run</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? DryRun { get; set; }
        #endregion
        
        #region Parameter ExecutionStatus
        /// <summary>
        /// <para>
        /// <para>The statuses of the executions to stop. Specify <c>RUNNING</c>, <c>PAUSED</c>, or
        /// both. Each status can appear only once. The job doesn't stop executions in other statuses,
        /// including <c>PAUSING</c>.</para><para />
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
        [Alias("ExecutionStatuses")]
        public System.String[] ExecutionStatus { get; set; }
        #endregion
        
        #region Parameter FunctionName
        /// <summary>
        /// <para>
        /// <para>The name or ARN of the Lambda durable function. You can specify the function in one
        /// of the following formats:</para><ul><li><para>Function name, such as <c>my-function</c> or <c>my-function:1</c> with a version.</para></li><li><para>Function ARN, such as <c>arn:aws:lambda:us-west-2:123456789012:function:my-function</c>.</para></li><li><para>Partial ARN, such as <c>123456789012:function:my-function</c>.</para></li></ul><para>You can append a version number or <c>$LATEST</c> to any of the formats. For a function
        /// that uses Lambda Managed Instances, you can also append <c>$LATEST.PUBLISHED</c>.
        /// You can't specify an alias. The length constraint applies only to the full ARN. If
        /// you specify only the function name, it is limited to 64 characters in length.</para>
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
        public System.String FunctionName { get; set; }
        #endregion
        
        #region Parameter Qualifier
        /// <summary>
        /// <para>
        /// <para>The function version whose executions to stop. Specify a version number or <c>$LATEST</c>.
        /// For a function that uses Lambda Managed Instances, you can also specify <c>$LATEST.PUBLISHED</c>.
        /// You can't specify an alias. If you also specify a version in <c>FunctionName</c>,
        /// the two values must match. If you don't specify a version, the job stops the executions
        /// of all versions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Qualifier { get; set; }
        #endregion
        
        #region Parameter StartedBefore
        /// <summary>
        /// <para>
        /// <para>Stop only executions that started before this time. The default is the time when Lambda
        /// receives the request, so the job doesn't stop executions that start after you call
        /// this operation. Specify the time in Unix timestamp format. To allow for clock differences,
        /// the value can be up to 15 minutes later than the current time.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? StartedBefore { get; set; }
        #endregion
        
        #region Parameter StopReason
        /// <summary>
        /// <para>
        /// <para>A description of why you're stopping the executions. <c>GetDurableExecutionJob</c>
        /// returns this value. Lambda doesn't add it to the stopped executions. Don't include
        /// sensitive information.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String StopReason { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse).
        /// Specifying the name of a property of type Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.FunctionName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Stop-LMDurableExecutionsByFunction (StopDurableExecutionsByFunction)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse, StopLMDurableExecutionsByFunctionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DryRun = this.DryRun;
            if (this.ExecutionStatus != null)
            {
                context.ExecutionStatus = new List<System.String>(this.ExecutionStatus);
            }
            #if MODULAR
            if (this.ExecutionStatus == null && ParameterWasBound(nameof(this.ExecutionStatus)))
            {
                WriteWarning("You are passing $null as a value for parameter ExecutionStatus which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.FunctionName = this.FunctionName;
            #if MODULAR
            if (this.FunctionName == null && ParameterWasBound(nameof(this.FunctionName)))
            {
                WriteWarning("You are passing $null as a value for parameter FunctionName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Qualifier = this.Qualifier;
            context.StartedBefore = this.StartedBefore;
            context.StopReason = this.StopReason;
            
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
            var request = new Amazon.Lambda.Model.StopDurableExecutionsByFunctionRequest();
            
            if (cmdletContext.DryRun != null)
            {
                request.DryRun = cmdletContext.DryRun.Value;
            }
            if (cmdletContext.ExecutionStatus != null)
            {
                request.ExecutionStatuses = cmdletContext.ExecutionStatus;
            }
            if (cmdletContext.FunctionName != null)
            {
                request.FunctionName = cmdletContext.FunctionName;
            }
            if (cmdletContext.Qualifier != null)
            {
                request.Qualifier = cmdletContext.Qualifier;
            }
            if (cmdletContext.StartedBefore != null)
            {
                request.StartedBefore = cmdletContext.StartedBefore.Value;
            }
            if (cmdletContext.StopReason != null)
            {
                request.StopReason = cmdletContext.StopReason;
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
        
        private Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse CallAWSServiceOperation(IAmazonLambda client, Amazon.Lambda.Model.StopDurableExecutionsByFunctionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Lambda", "StopDurableExecutionsByFunction");
            try
            {
                return client.StopDurableExecutionsByFunctionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Boolean? DryRun { get; set; }
            public List<System.String> ExecutionStatus { get; set; }
            public System.String FunctionName { get; set; }
            public System.String Qualifier { get; set; }
            public System.DateTime? StartedBefore { get; set; }
            public System.String StopReason { get; set; }
            public System.Func<Amazon.Lambda.Model.StopDurableExecutionsByFunctionResponse, StopLMDurableExecutionsByFunctionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
