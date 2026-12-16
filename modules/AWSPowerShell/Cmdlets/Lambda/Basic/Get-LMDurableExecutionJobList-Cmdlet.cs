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
    /// Returns the jobs for a Lambda durable function, newest first. You can filter the results
    /// by job status, job type, and whether the job is a dry run.
    /// 
    ///  
    /// <para>
    /// If you specify a version in <c>FunctionName</c> or <c>Qualifier</c>, this operation
    /// returns only the jobs that you started for that version, not jobs that cover all versions.
    /// If you don't specify a version, this operation returns every job for the function.
    /// A job that you just started might not appear right away. To get a job by ID, call
    /// <c>GetDurableExecutionJob</c>.
    /// </para><para>
    /// For more information, see <a href="https://docs.aws.amazon.com/lambda/latest/dg/durable-execution-jobs.html#durable-execution-jobs-track">Tracking
    /// jobs</a>.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "LMDurableExecutionJobList")]
    [OutputType("Amazon.Lambda.Model.DurableExecutionJob")]
    [AWSCmdlet("Calls the AWS Lambda ListDurableExecutionJobs API operation.", Operation = new[] {"ListDurableExecutionJobs"}, SelectReturnType = typeof(Amazon.Lambda.Model.ListDurableExecutionJobsResponse))]
    [AWSCmdletOutput("Amazon.Lambda.Model.DurableExecutionJob or Amazon.Lambda.Model.ListDurableExecutionJobsResponse",
        "This cmdlet returns a collection of Amazon.Lambda.Model.DurableExecutionJob objects.",
        "The service call response (type Amazon.Lambda.Model.ListDurableExecutionJobsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetLMDurableExecutionJobListCmdlet : AmazonLambdaClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DryRun
        /// <summary>
        /// <para>
        /// <para>Specifies whether to return only dry-run jobs (<c>true</c>) or only jobs that stop
        /// executions (<c>false</c>). If you don't specify this parameter, the response includes
        /// both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? DryRun { get; set; }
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
        
        #region Parameter JobStatus
        /// <summary>
        /// <para>
        /// <para>Return only the jobs that have one of these statuses. Each status can appear only
        /// once. Specify any of the following values:</para><ul><li><para><c>IN_PROGRESS</c> – The job is running. A job is active while its status is <c>IN_PROGRESS</c>
        /// or <c>CANCELLING</c>.</para></li><li><para><c>CANCELLING</c> – A <c>CancelDurableExecutionJob</c> request is cancelling the
        /// job. The job then changes to <c>CANCELLED</c>, or to <c>COMPLETED</c>, <c>FAILED</c>,
        /// or <c>TIMED_OUT</c> if it finishes before Lambda processes the cancellation.</para></li><li><para><c>CANCELLED</c> – A <c>CancelDurableExecutionJob</c> request cancelled the job.</para></li><li><para><c>COMPLETED</c> – The job processed every matching execution that it found.</para></li><li><para><c>FAILED</c> – The job failed. For details, see <c>FailureReason</c> in the <c>GetDurableExecutionJob</c>
        /// response.</para></li><li><para><c>TIMED_OUT</c> – The job didn't finish within 12 hours.</para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("JobStatuses")]
        public System.String[] JobStatus { get; set; }
        #endregion
        
        #region Parameter JobType
        /// <summary>
        /// <para>
        /// <para>Return only the jobs of this type.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Lambda.DurableExecutionJobType")]
        public Amazon.Lambda.DurableExecutionJobType JobType { get; set; }
        #endregion
        
        #region Parameter Qualifier
        /// <summary>
        /// <para>
        /// <para>Return only the jobs that you started for this function version. Specify a version
        /// number or <c>$LATEST</c>. For a function that uses Lambda Managed Instances, you can
        /// also specify <c>$LATEST.PUBLISHED</c>. You can't specify an alias. If you also specify
        /// a version in <c>FunctionName</c>, the two values must match.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Qualifier { get; set; }
        #endregion
        
        #region Parameter Marker
        /// <summary>
        /// <para>
        /// <para>Specify the pagination token that's returned by a previous request to retrieve the
        /// next page of results. Use the same <c>FunctionName</c>, <c>Qualifier</c>, and filters
        /// as the previous request. A pagination token expires after 24 hours.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> This parameter is only used if you are manually controlling output pagination of the service API call.
        /// <br/>'Marker' is only returned by the cmdlet when '-Select *' is specified. In order to manually control output pagination, set '-Marker' to null for the first call then set the 'Marker' using the same property output from the previous call for subsequent calls.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NextToken")]
        public System.String Marker { get; set; }
        #endregion
        
        #region Parameter MaxItem
        /// <summary>
        /// <para>
        /// <para>The maximum number of jobs to return (1-1000). The default is 100.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> In AWSPowerShell and AWSPowerShell.NetCore this parameter is used to limit the total number of items returned by the cmdlet.
        /// <br/>In AWS.Tools this parameter is simply passed to the service to specify how many items should be returned by each service call.
        /// <br/>Pipe the output of this cmdlet into Select-Object -First to terminate retrieving data pages early and control the number of items returned.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxItems")]
        public int? MaxItem { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Jobs'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Lambda.Model.ListDurableExecutionJobsResponse).
        /// Specifying the name of a property of type Amazon.Lambda.Model.ListDurableExecutionJobsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Jobs";
        #endregion
        
        #region Parameter NoAutoIteration
        /// <summary>
        /// By default the cmdlet will auto-iterate and retrieve all results to the pipeline by performing multiple
        /// service calls. If set, the cmdlet will retrieve only the next 'page' of results using the value of Marker
        /// as the start point.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter NoAutoIteration { get; set; }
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
                context.Select = CreateSelectDelegate<Amazon.Lambda.Model.ListDurableExecutionJobsResponse, GetLMDurableExecutionJobListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DryRun = this.DryRun;
            context.FunctionName = this.FunctionName;
            #if MODULAR
            if (this.FunctionName == null && ParameterWasBound(nameof(this.FunctionName)))
            {
                WriteWarning("You are passing $null as a value for parameter FunctionName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.JobStatus != null)
            {
                context.JobStatus = new List<System.String>(this.JobStatus);
            }
            context.JobType = this.JobType;
            context.Marker = this.Marker;
            context.MaxItem = this.MaxItem;
            #if !MODULAR
            if (ParameterWasBound(nameof(this.MaxItem)) && this.MaxItem.HasValue)
            {
                WriteWarning("AWSPowerShell and AWSPowerShell.NetCore use the MaxItem parameter to limit the total number of items returned by the cmdlet." +
                    " This behavior is obsolete and will be removed in a future version of these modules. Pipe the output of this cmdlet into Select-Object -First to terminate" +
                    " retrieving data pages early and control the number of items returned. AWS.Tools already implements the new behavior of simply passing MaxItem" +
                    " to the service to specify how many items should be returned by each service call.");
            }
            #endif
            context.Qualifier = this.Qualifier;
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            var useParameterSelect = this.Select.StartsWith("^");
            
            // create request and set iteration invariants
            var request = new Amazon.Lambda.Model.ListDurableExecutionJobsRequest();
            
            if (cmdletContext.DryRun != null)
            {
                request.DryRun = cmdletContext.DryRun.Value;
            }
            if (cmdletContext.FunctionName != null)
            {
                request.FunctionName = cmdletContext.FunctionName;
            }
            if (cmdletContext.JobStatus != null)
            {
                request.JobStatuses = cmdletContext.JobStatus;
            }
            if (cmdletContext.JobType != null)
            {
                request.JobType = cmdletContext.JobType;
            }
            if (cmdletContext.MaxItem != null)
            {
                request.MaxItems = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxItem.Value);
            }
            if (cmdletContext.Qualifier != null)
            {
                request.Qualifier = cmdletContext.Qualifier;
            }
            
            // Initialize loop variant and commence piping
            var _nextToken = cmdletContext.Marker;
            var _userControllingPaging = this.NoAutoIteration.IsPresent || ParameterWasBound(nameof(this.Marker));
            
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            do
            {
                request.Marker = _nextToken;
                
                CmdletOutput output;
                
                try
                {
                    
                    var response = CallAWSServiceOperation(client, request);
                    
                    object pipelineOutput = null;
                    if (!useParameterSelect)
                    {
                        pipelineOutput = cmdletContext.Select(response, this);
                    }
                    output = new CmdletOutput
                    {
                        PipelineOutput = pipelineOutput,
                        ServiceResponse = response
                    };
                    
                    _nextToken = response.NextMarker;
                }
                catch (Exception e)
                {
                    output = new CmdletOutput { ErrorResponse = e };
                }
                
                ProcessOutput(output);
                
            } while (!_userControllingPaging && AutoIterationHelpers.HasValue(_nextToken));
            
            if (useParameterSelect)
            {
                WriteObject(cmdletContext.Select(null, this));
            }
            
            
            return null;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.Lambda.Model.ListDurableExecutionJobsResponse CallAWSServiceOperation(IAmazonLambda client, Amazon.Lambda.Model.ListDurableExecutionJobsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Lambda", "ListDurableExecutionJobs");
            try
            {
                return client.ListDurableExecutionJobsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String FunctionName { get; set; }
            public List<System.String> JobStatus { get; set; }
            public Amazon.Lambda.DurableExecutionJobType JobType { get; set; }
            public System.String Marker { get; set; }
            public int? MaxItem { get; set; }
            public System.String Qualifier { get; set; }
            public System.Func<Amazon.Lambda.Model.ListDurableExecutionJobsResponse, GetLMDurableExecutionJobListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Jobs;
        }
        
    }
}
