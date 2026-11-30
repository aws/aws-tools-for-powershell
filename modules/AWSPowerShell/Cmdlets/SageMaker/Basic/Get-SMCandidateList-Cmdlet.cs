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
    /// Lists the candidates on a leaderboard. You can filter the candidates by dataset or
    /// by evaluation criteria, and sort them by creation time or by a metric.
    /// 
    ///  
    /// <para>
    /// For each evaluation criterion, <c>ListCandidates</c> returns the metrics from the
    /// candidate's most recent evaluation run. To get all of a candidate's evaluation metrics,
    /// use <c>GetCandidate</c>.
    /// </para><para>
    /// Changes that you make with <c>AddCandidate</c> or <c>DeleteCandidate</c> can take
    /// a short time to appear in <c>ListCandidates</c> results.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "SMCandidateList")]
    [OutputType("Amazon.SageMaker.Model.LeaderboardCandidateSummary")]
    [AWSCmdlet("Calls the Amazon SageMaker Service ListCandidates API operation.", Operation = new[] {"ListCandidates"}, SelectReturnType = typeof(Amazon.SageMaker.Model.ListCandidatesResponse))]
    [AWSCmdletOutput("Amazon.SageMaker.Model.LeaderboardCandidateSummary or Amazon.SageMaker.Model.ListCandidatesResponse",
        "This cmdlet returns a collection of Amazon.SageMaker.Model.LeaderboardCandidateSummary objects.",
        "The service call response (type Amazon.SageMaker.Model.ListCandidatesResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetSMCandidateListCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SortMetric_CriterionName
        /// <summary>
        /// <para>
        /// <para>The name of the evaluation criterion that reports the metric.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SortMetric_CriterionName { get; set; }
        #endregion
        
        #region Parameter Filters_DatasetArn
        /// <summary>
        /// <para>
        /// <para>Returns only the candidates with this dataset. You can specify:</para><ul><li><para>The ARN of a SageMaker hub content document of type <c>DataSet</c>.</para></li><li><para>The S3 URI of the dataset.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_DatasetArn { get; set; }
        #endregion
        
        #region Parameter Filters_EvalCriteriaArn
        /// <summary>
        /// <para>
        /// <para>Returns only the candidates with this evaluation criteria ARN, the ARN of a SageMaker
        /// hub content document of type <c>JsonDoc</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_EvalCriteriaArn { get; set; }
        #endregion
        
        #region Parameter LeaderboardArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the leaderboard.</para>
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
        public System.String LeaderboardArn { get; set; }
        #endregion
        
        #region Parameter SortMetric_MetricName
        /// <summary>
        /// <para>
        /// <para>The name of the metric.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SortMetric_MetricName { get; set; }
        #endregion
        
        #region Parameter SortBy
        /// <summary>
        /// <para>
        /// <para>The field to sort the candidates by. If you specify <c>METRIC</c>, you must also specify
        /// <c>SortMetric</c>. If you don't specify <c>SortBy</c>, the candidates are sorted by
        /// <c>CandidateId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SageMaker.LeaderboardSortBy")]
        public Amazon.SageMaker.LeaderboardSortBy SortBy { get; set; }
        #endregion
        
        #region Parameter SortOrder
        /// <summary>
        /// <para>
        /// <para>The sort order. The default is <c>DESCENDING</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SageMaker.LeaderboardSortOrder")]
        public Amazon.SageMaker.LeaderboardSortOrder SortOrder { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of candidates to return in the response. The default is 20.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> In AWSPowerShell and AWSPowerShell.NetCore this parameter is used to limit the total number of items returned by the cmdlet.
        /// <br/>In AWS.Tools this parameter is simply passed to the service to specify how many items should be returned by each service call.
        /// <br/>Pipe the output of this cmdlet into Select-Object -First to terminate retrieving data pages early and control the number of items returned.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxItems","MaxResults")]
        public int? MaxResult { get; set; }
        #endregion
        
        #region Parameter NextToken
        /// <summary>
        /// <para>
        /// <para>If the result of the previous <c>ListCandidates</c> request was truncated, the response
        /// includes a <c>NextToken</c>. To retrieve the next set of candidates, use the token
        /// in the next request. Use the same <c>Filters</c>, <c>SortBy</c>, <c>SortMetric</c>,
        /// and <c>SortOrder</c> as in the previous request. Otherwise, <c>ListCandidates</c>
        /// returns a <c>ValidationException</c> error.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> This parameter is only used if you are manually controlling output pagination of the service API call.
        /// <br/>'NextToken' is only returned by the cmdlet when '-Select *' is specified. In order to manually control output pagination, set '-NextToken' to null for the first call then set the 'NextToken' using the same property output from the previous call for subsequent calls.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NextToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Items'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.ListCandidatesResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.ListCandidatesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Items";
        #endregion
        
        #region Parameter NoAutoIteration
        /// <summary>
        /// By default the cmdlet will auto-iterate and retrieve all results to the pipeline by performing multiple
        /// service calls. If set, the cmdlet will retrieve only the next 'page' of results using the value of NextToken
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
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.ListCandidatesResponse, GetSMCandidateListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Filters_DatasetArn = this.Filters_DatasetArn;
            context.Filters_EvalCriteriaArn = this.Filters_EvalCriteriaArn;
            context.LeaderboardArn = this.LeaderboardArn;
            #if MODULAR
            if (this.LeaderboardArn == null && ParameterWasBound(nameof(this.LeaderboardArn)))
            {
                WriteWarning("You are passing $null as a value for parameter LeaderboardArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MaxResult = this.MaxResult;
            #if !MODULAR
            if (ParameterWasBound(nameof(this.MaxResult)) && this.MaxResult.HasValue)
            {
                WriteWarning("AWSPowerShell and AWSPowerShell.NetCore use the MaxResult parameter to limit the total number of items returned by the cmdlet." +
                    " This behavior is obsolete and will be removed in a future version of these modules. Pipe the output of this cmdlet into Select-Object -First to terminate" +
                    " retrieving data pages early and control the number of items returned. AWS.Tools already implements the new behavior of simply passing MaxResult" +
                    " to the service to specify how many items should be returned by each service call.");
            }
            #endif
            context.NextToken = this.NextToken;
            context.SortBy = this.SortBy;
            context.SortMetric_CriterionName = this.SortMetric_CriterionName;
            context.SortMetric_MetricName = this.SortMetric_MetricName;
            context.SortOrder = this.SortOrder;
            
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
            var request = new Amazon.SageMaker.Model.ListCandidatesRequest();
            
            
             // populate Filters
            var requestFiltersIsNull = true;
            request.Filters = new Amazon.SageMaker.Model.LeaderboardCandidateFilters();
            System.String requestFilters_filters_DatasetArn = null;
            if (cmdletContext.Filters_DatasetArn != null)
            {
                requestFilters_filters_DatasetArn = cmdletContext.Filters_DatasetArn;
            }
            if (requestFilters_filters_DatasetArn != null)
            {
                request.Filters.DatasetArn = requestFilters_filters_DatasetArn;
                requestFiltersIsNull = false;
            }
            System.String requestFilters_filters_EvalCriteriaArn = null;
            if (cmdletContext.Filters_EvalCriteriaArn != null)
            {
                requestFilters_filters_EvalCriteriaArn = cmdletContext.Filters_EvalCriteriaArn;
            }
            if (requestFilters_filters_EvalCriteriaArn != null)
            {
                request.Filters.EvalCriteriaArn = requestFilters_filters_EvalCriteriaArn;
                requestFiltersIsNull = false;
            }
             // determine if request.Filters should be set to null
            if (requestFiltersIsNull)
            {
                request.Filters = null;
            }
            if (cmdletContext.LeaderboardArn != null)
            {
                request.LeaderboardArn = cmdletContext.LeaderboardArn;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.SortBy != null)
            {
                request.SortBy = cmdletContext.SortBy;
            }
            
             // populate SortMetric
            var requestSortMetricIsNull = true;
            request.SortMetric = new Amazon.SageMaker.Model.LeaderboardSortMetric();
            System.String requestSortMetric_sortMetric_CriterionName = null;
            if (cmdletContext.SortMetric_CriterionName != null)
            {
                requestSortMetric_sortMetric_CriterionName = cmdletContext.SortMetric_CriterionName;
            }
            if (requestSortMetric_sortMetric_CriterionName != null)
            {
                request.SortMetric.CriterionName = requestSortMetric_sortMetric_CriterionName;
                requestSortMetricIsNull = false;
            }
            System.String requestSortMetric_sortMetric_MetricName = null;
            if (cmdletContext.SortMetric_MetricName != null)
            {
                requestSortMetric_sortMetric_MetricName = cmdletContext.SortMetric_MetricName;
            }
            if (requestSortMetric_sortMetric_MetricName != null)
            {
                request.SortMetric.MetricName = requestSortMetric_sortMetric_MetricName;
                requestSortMetricIsNull = false;
            }
             // determine if request.SortMetric should be set to null
            if (requestSortMetricIsNull)
            {
                request.SortMetric = null;
            }
            if (cmdletContext.SortOrder != null)
            {
                request.SortOrder = cmdletContext.SortOrder;
            }
            
            // Initialize loop variant and commence piping
            var _nextToken = cmdletContext.NextToken;
            var _userControllingPaging = this.NoAutoIteration.IsPresent || ParameterWasBound(nameof(this.NextToken));
            
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            do
            {
                request.NextToken = _nextToken;
                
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
                    
                    _nextToken = response.NextToken;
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
        
        private Amazon.SageMaker.Model.ListCandidatesResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.ListCandidatesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "ListCandidates");
            try
            {
                return client.ListCandidatesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Filters_DatasetArn { get; set; }
            public System.String Filters_EvalCriteriaArn { get; set; }
            public System.String LeaderboardArn { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public Amazon.SageMaker.LeaderboardSortBy SortBy { get; set; }
            public System.String SortMetric_CriterionName { get; set; }
            public System.String SortMetric_MetricName { get; set; }
            public Amazon.SageMaker.LeaderboardSortOrder SortOrder { get; set; }
            public System.Func<Amazon.SageMaker.Model.ListCandidatesResponse, GetSMCandidateListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Items;
        }
        
    }
}
