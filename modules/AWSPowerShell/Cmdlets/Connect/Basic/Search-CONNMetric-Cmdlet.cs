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
using Amazon.Connect;
using Amazon.Connect.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CONN
{
    /// <summary>
    /// Searches for metrics in the specified Connect Customer instance using search criteria
    /// and optional tag-based filters. Use pagination to ensure that the operation returns
    /// quickly and successfully.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Search", "CONNMetric", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Connect.Model.SearchMetricsResponse")]
    [AWSCmdlet("Calls the Amazon Connect Service SearchMetrics API operation.", Operation = new[] {"SearchMetrics"}, SelectReturnType = typeof(Amazon.Connect.Model.SearchMetricsResponse))]
    [AWSCmdletOutput("Amazon.Connect.Model.SearchMetricsResponse",
        "This cmdlet returns an Amazon.Connect.Model.SearchMetricsResponse object containing multiple properties."
    )]
    public partial class SearchCONNMetricCmdlet : AmazonConnectClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SearchCriteria_AndCondition
        /// <summary>
        /// <para>
        /// <para>A list of conditions that must all be satisfied.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SearchCriteria_AndConditions")]
        public Amazon.Connect.Model.MetricSearchCriteria[] SearchCriteria_AndCondition { get; set; }
        #endregion
        
        #region Parameter SearchFilter_TagFilter_AndCondition
        /// <summary>
        /// <para>
        /// <para>A list of conditions which would be applied together with an <c>AND</c> condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SearchFilter_TagFilter_AndConditions")]
        public Amazon.Connect.Model.TagCondition[] SearchFilter_TagFilter_AndCondition { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_BooleanCondition_ComparisonType
        /// <summary>
        /// <para>
        /// <para>Boolean property comparison type.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.BooleanComparisonType")]
        public Amazon.Connect.BooleanComparisonType SearchCriteria_BooleanCondition_ComparisonType { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_DateTimeCondition_ComparisonType
        /// <summary>
        /// <para>
        /// <para>Datetime property comparison type.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.DateTimeComparisonType")]
        public Amazon.Connect.DateTimeComparisonType SearchCriteria_DateTimeCondition_ComparisonType { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_StringCondition_ComparisonType
        /// <summary>
        /// <para>
        /// <para>The type of comparison to be made when evaluating the string condition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.StringComparisonType")]
        public Amazon.Connect.StringComparisonType SearchCriteria_StringCondition_ComparisonType { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_BooleanCondition_FieldName
        /// <summary>
        /// <para>
        /// <para>A name of the property to be searched.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchCriteria_BooleanCondition_FieldName { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_DateTimeCondition_FieldName
        /// <summary>
        /// <para>
        /// <para>A name of the datetime property to be searched</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchCriteria_DateTimeCondition_FieldName { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_StringCondition_FieldName
        /// <summary>
        /// <para>
        /// <para>The name of the field in the string condition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchCriteria_StringCondition_FieldName { get; set; }
        #endregion
        
        #region Parameter InstanceId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Connect Customer instance. You can <a href="https://docs.aws.amazon.com/connect/latest/adminguide/find-instance-arn.html">find
        /// the instance ID</a> in the Amazon Resource Name (ARN) of the instance.</para>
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
        public System.String InstanceId { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_DateTimeCondition_MaxValue
        /// <summary>
        /// <para>
        /// <para>A maximum value of the property.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchCriteria_DateTimeCondition_MaxValue { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_DateTimeCondition_MinValue
        /// <summary>
        /// <para>
        /// <para>A minimum value of the property.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchCriteria_DateTimeCondition_MinValue { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_OrCondition
        /// <summary>
        /// <para>
        /// <para>A list of conditions to be met, where at least one condition must be satisfied.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SearchCriteria_OrConditions")]
        public Amazon.Connect.Model.MetricSearchCriteria[] SearchCriteria_OrCondition { get; set; }
        #endregion
        
        #region Parameter SearchFilter_TagFilter_OrCondition
        /// <summary>
        /// <para>
        /// <para>A list of conditions which would be applied together with an <c>OR</c> condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SearchFilter_TagFilter_OrConditions")]
        public Amazon.Connect.Model.TagCondition[][] SearchFilter_TagFilter_OrCondition { get; set; }
        #endregion
        
        #region Parameter SearchFilter_TagFilter_TagCondition_TagKey
        /// <summary>
        /// <para>
        /// <para>The tag key in the tag condition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchFilter_TagFilter_TagCondition_TagKey { get; set; }
        #endregion
        
        #region Parameter SearchFilter_TagFilter_TagCondition_TagValue
        /// <summary>
        /// <para>
        /// <para>The tag value in the tag condition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchFilter_TagFilter_TagCondition_TagValue { get; set; }
        #endregion
        
        #region Parameter SearchCriteria_StringCondition_Value
        /// <summary>
        /// <para>
        /// <para>The value of the string.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchCriteria_StringCondition_Value { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of results to return per page.</para>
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
        /// <para>The token for the next set of results. Use the value returned in the previous response
        /// in the next request to retrieve the next set of results.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Connect.Model.SearchMetricsResponse).
        /// Specifying the name of a property of type Amazon.Connect.Model.SearchMetricsResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.InstanceId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Search-CONNMetric (SearchMetrics)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Connect.Model.SearchMetricsResponse, SearchCONNMetricCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.InstanceId = this.InstanceId;
            #if MODULAR
            if (this.InstanceId == null && ParameterWasBound(nameof(this.InstanceId)))
            {
                WriteWarning("You are passing $null as a value for parameter InstanceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            if (this.SearchCriteria_AndCondition != null)
            {
                context.SearchCriteria_AndCondition = new List<Amazon.Connect.Model.MetricSearchCriteria>(this.SearchCriteria_AndCondition);
            }
            context.SearchCriteria_BooleanCondition_ComparisonType = this.SearchCriteria_BooleanCondition_ComparisonType;
            context.SearchCriteria_BooleanCondition_FieldName = this.SearchCriteria_BooleanCondition_FieldName;
            context.SearchCriteria_DateTimeCondition_ComparisonType = this.SearchCriteria_DateTimeCondition_ComparisonType;
            context.SearchCriteria_DateTimeCondition_FieldName = this.SearchCriteria_DateTimeCondition_FieldName;
            context.SearchCriteria_DateTimeCondition_MaxValue = this.SearchCriteria_DateTimeCondition_MaxValue;
            context.SearchCriteria_DateTimeCondition_MinValue = this.SearchCriteria_DateTimeCondition_MinValue;
            if (this.SearchCriteria_OrCondition != null)
            {
                context.SearchCriteria_OrCondition = new List<Amazon.Connect.Model.MetricSearchCriteria>(this.SearchCriteria_OrCondition);
            }
            context.SearchCriteria_StringCondition_ComparisonType = this.SearchCriteria_StringCondition_ComparisonType;
            context.SearchCriteria_StringCondition_FieldName = this.SearchCriteria_StringCondition_FieldName;
            context.SearchCriteria_StringCondition_Value = this.SearchCriteria_StringCondition_Value;
            if (this.SearchFilter_TagFilter_AndCondition != null)
            {
                context.SearchFilter_TagFilter_AndCondition = new List<Amazon.Connect.Model.TagCondition>(this.SearchFilter_TagFilter_AndCondition);
            }
            if (this.SearchFilter_TagFilter_OrCondition != null)
            {
                context.SearchFilter_TagFilter_OrCondition = new List<List<Amazon.Connect.Model.TagCondition>>();
                foreach (var innerList in this.SearchFilter_TagFilter_OrCondition)
                {
                    context.SearchFilter_TagFilter_OrCondition.Add(new List<Amazon.Connect.Model.TagCondition>(innerList));
                }
            }
            context.SearchFilter_TagFilter_TagCondition_TagKey = this.SearchFilter_TagFilter_TagCondition_TagKey;
            context.SearchFilter_TagFilter_TagCondition_TagValue = this.SearchFilter_TagFilter_TagCondition_TagValue;
            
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
            var request = new Amazon.Connect.Model.SearchMetricsRequest();
            
            if (cmdletContext.InstanceId != null)
            {
                request.InstanceId = cmdletContext.InstanceId;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            
             // populate SearchCriteria
            var requestSearchCriteriaIsNull = true;
            request.SearchCriteria = new Amazon.Connect.Model.MetricSearchCriteria();
            List<Amazon.Connect.Model.MetricSearchCriteria> requestSearchCriteria_searchCriteria_AndCondition = null;
            if (cmdletContext.SearchCriteria_AndCondition != null)
            {
                requestSearchCriteria_searchCriteria_AndCondition = cmdletContext.SearchCriteria_AndCondition;
            }
            if (requestSearchCriteria_searchCriteria_AndCondition != null)
            {
                request.SearchCriteria.AndConditions = requestSearchCriteria_searchCriteria_AndCondition;
                requestSearchCriteriaIsNull = false;
            }
            List<Amazon.Connect.Model.MetricSearchCriteria> requestSearchCriteria_searchCriteria_OrCondition = null;
            if (cmdletContext.SearchCriteria_OrCondition != null)
            {
                requestSearchCriteria_searchCriteria_OrCondition = cmdletContext.SearchCriteria_OrCondition;
            }
            if (requestSearchCriteria_searchCriteria_OrCondition != null)
            {
                request.SearchCriteria.OrConditions = requestSearchCriteria_searchCriteria_OrCondition;
                requestSearchCriteriaIsNull = false;
            }
            Amazon.Connect.Model.BooleanCondition requestSearchCriteria_searchCriteria_BooleanCondition = null;
            
             // populate BooleanCondition
            var requestSearchCriteria_searchCriteria_BooleanConditionIsNull = true;
            requestSearchCriteria_searchCriteria_BooleanCondition = new Amazon.Connect.Model.BooleanCondition();
            Amazon.Connect.BooleanComparisonType requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_ComparisonType = null;
            if (cmdletContext.SearchCriteria_BooleanCondition_ComparisonType != null)
            {
                requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_ComparisonType = cmdletContext.SearchCriteria_BooleanCondition_ComparisonType;
            }
            if (requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_ComparisonType != null)
            {
                requestSearchCriteria_searchCriteria_BooleanCondition.ComparisonType = requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_ComparisonType;
                requestSearchCriteria_searchCriteria_BooleanConditionIsNull = false;
            }
            System.String requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_FieldName = null;
            if (cmdletContext.SearchCriteria_BooleanCondition_FieldName != null)
            {
                requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_FieldName = cmdletContext.SearchCriteria_BooleanCondition_FieldName;
            }
            if (requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_FieldName != null)
            {
                requestSearchCriteria_searchCriteria_BooleanCondition.FieldName = requestSearchCriteria_searchCriteria_BooleanCondition_searchCriteria_BooleanCondition_FieldName;
                requestSearchCriteria_searchCriteria_BooleanConditionIsNull = false;
            }
             // determine if requestSearchCriteria_searchCriteria_BooleanCondition should be set to null
            if (requestSearchCriteria_searchCriteria_BooleanConditionIsNull)
            {
                requestSearchCriteria_searchCriteria_BooleanCondition = null;
            }
            if (requestSearchCriteria_searchCriteria_BooleanCondition != null)
            {
                request.SearchCriteria.BooleanCondition = requestSearchCriteria_searchCriteria_BooleanCondition;
                requestSearchCriteriaIsNull = false;
            }
            Amazon.Connect.Model.StringCondition requestSearchCriteria_searchCriteria_StringCondition = null;
            
             // populate StringCondition
            var requestSearchCriteria_searchCriteria_StringConditionIsNull = true;
            requestSearchCriteria_searchCriteria_StringCondition = new Amazon.Connect.Model.StringCondition();
            Amazon.Connect.StringComparisonType requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_ComparisonType = null;
            if (cmdletContext.SearchCriteria_StringCondition_ComparisonType != null)
            {
                requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_ComparisonType = cmdletContext.SearchCriteria_StringCondition_ComparisonType;
            }
            if (requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_ComparisonType != null)
            {
                requestSearchCriteria_searchCriteria_StringCondition.ComparisonType = requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_ComparisonType;
                requestSearchCriteria_searchCriteria_StringConditionIsNull = false;
            }
            System.String requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_FieldName = null;
            if (cmdletContext.SearchCriteria_StringCondition_FieldName != null)
            {
                requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_FieldName = cmdletContext.SearchCriteria_StringCondition_FieldName;
            }
            if (requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_FieldName != null)
            {
                requestSearchCriteria_searchCriteria_StringCondition.FieldName = requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_FieldName;
                requestSearchCriteria_searchCriteria_StringConditionIsNull = false;
            }
            System.String requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_Value = null;
            if (cmdletContext.SearchCriteria_StringCondition_Value != null)
            {
                requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_Value = cmdletContext.SearchCriteria_StringCondition_Value;
            }
            if (requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_Value != null)
            {
                requestSearchCriteria_searchCriteria_StringCondition.Value = requestSearchCriteria_searchCriteria_StringCondition_searchCriteria_StringCondition_Value;
                requestSearchCriteria_searchCriteria_StringConditionIsNull = false;
            }
             // determine if requestSearchCriteria_searchCriteria_StringCondition should be set to null
            if (requestSearchCriteria_searchCriteria_StringConditionIsNull)
            {
                requestSearchCriteria_searchCriteria_StringCondition = null;
            }
            if (requestSearchCriteria_searchCriteria_StringCondition != null)
            {
                request.SearchCriteria.StringCondition = requestSearchCriteria_searchCriteria_StringCondition;
                requestSearchCriteriaIsNull = false;
            }
            Amazon.Connect.Model.DateTimeCondition requestSearchCriteria_searchCriteria_DateTimeCondition = null;
            
             // populate DateTimeCondition
            var requestSearchCriteria_searchCriteria_DateTimeConditionIsNull = true;
            requestSearchCriteria_searchCriteria_DateTimeCondition = new Amazon.Connect.Model.DateTimeCondition();
            Amazon.Connect.DateTimeComparisonType requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_ComparisonType = null;
            if (cmdletContext.SearchCriteria_DateTimeCondition_ComparisonType != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_ComparisonType = cmdletContext.SearchCriteria_DateTimeCondition_ComparisonType;
            }
            if (requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_ComparisonType != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition.ComparisonType = requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_ComparisonType;
                requestSearchCriteria_searchCriteria_DateTimeConditionIsNull = false;
            }
            System.String requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_FieldName = null;
            if (cmdletContext.SearchCriteria_DateTimeCondition_FieldName != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_FieldName = cmdletContext.SearchCriteria_DateTimeCondition_FieldName;
            }
            if (requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_FieldName != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition.FieldName = requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_FieldName;
                requestSearchCriteria_searchCriteria_DateTimeConditionIsNull = false;
            }
            System.String requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MaxValue = null;
            if (cmdletContext.SearchCriteria_DateTimeCondition_MaxValue != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MaxValue = cmdletContext.SearchCriteria_DateTimeCondition_MaxValue;
            }
            if (requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MaxValue != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition.MaxValue = requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MaxValue;
                requestSearchCriteria_searchCriteria_DateTimeConditionIsNull = false;
            }
            System.String requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MinValue = null;
            if (cmdletContext.SearchCriteria_DateTimeCondition_MinValue != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MinValue = cmdletContext.SearchCriteria_DateTimeCondition_MinValue;
            }
            if (requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MinValue != null)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition.MinValue = requestSearchCriteria_searchCriteria_DateTimeCondition_searchCriteria_DateTimeCondition_MinValue;
                requestSearchCriteria_searchCriteria_DateTimeConditionIsNull = false;
            }
             // determine if requestSearchCriteria_searchCriteria_DateTimeCondition should be set to null
            if (requestSearchCriteria_searchCriteria_DateTimeConditionIsNull)
            {
                requestSearchCriteria_searchCriteria_DateTimeCondition = null;
            }
            if (requestSearchCriteria_searchCriteria_DateTimeCondition != null)
            {
                request.SearchCriteria.DateTimeCondition = requestSearchCriteria_searchCriteria_DateTimeCondition;
                requestSearchCriteriaIsNull = false;
            }
             // determine if request.SearchCriteria should be set to null
            if (requestSearchCriteriaIsNull)
            {
                request.SearchCriteria = null;
            }
            
             // populate SearchFilter
            var requestSearchFilterIsNull = true;
            request.SearchFilter = new Amazon.Connect.Model.MetricSearchFilter();
            Amazon.Connect.Model.ControlPlaneTagFilter requestSearchFilter_searchFilter_TagFilter = null;
            
             // populate TagFilter
            var requestSearchFilter_searchFilter_TagFilterIsNull = true;
            requestSearchFilter_searchFilter_TagFilter = new Amazon.Connect.Model.ControlPlaneTagFilter();
            List<Amazon.Connect.Model.TagCondition> requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_AndCondition = null;
            if (cmdletContext.SearchFilter_TagFilter_AndCondition != null)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_AndCondition = cmdletContext.SearchFilter_TagFilter_AndCondition;
            }
            if (requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_AndCondition != null)
            {
                requestSearchFilter_searchFilter_TagFilter.AndConditions = requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_AndCondition;
                requestSearchFilter_searchFilter_TagFilterIsNull = false;
            }
            List<List<Amazon.Connect.Model.TagCondition>> requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_OrCondition = null;
            if (cmdletContext.SearchFilter_TagFilter_OrCondition != null)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_OrCondition = cmdletContext.SearchFilter_TagFilter_OrCondition;
            }
            if (requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_OrCondition != null)
            {
                requestSearchFilter_searchFilter_TagFilter.OrConditions = requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_OrCondition;
                requestSearchFilter_searchFilter_TagFilterIsNull = false;
            }
            Amazon.Connect.Model.TagCondition requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition = null;
            
             // populate TagCondition
            var requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagConditionIsNull = true;
            requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition = new Amazon.Connect.Model.TagCondition();
            System.String requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagKey = null;
            if (cmdletContext.SearchFilter_TagFilter_TagCondition_TagKey != null)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagKey = cmdletContext.SearchFilter_TagFilter_TagCondition_TagKey;
            }
            if (requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagKey != null)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition.TagKey = requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagKey;
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagConditionIsNull = false;
            }
            System.String requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagValue = null;
            if (cmdletContext.SearchFilter_TagFilter_TagCondition_TagValue != null)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagValue = cmdletContext.SearchFilter_TagFilter_TagCondition_TagValue;
            }
            if (requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagValue != null)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition.TagValue = requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition_searchFilter_TagFilter_TagCondition_TagValue;
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagConditionIsNull = false;
            }
             // determine if requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition should be set to null
            if (requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagConditionIsNull)
            {
                requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition = null;
            }
            if (requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition != null)
            {
                requestSearchFilter_searchFilter_TagFilter.TagCondition = requestSearchFilter_searchFilter_TagFilter_searchFilter_TagFilter_TagCondition;
                requestSearchFilter_searchFilter_TagFilterIsNull = false;
            }
             // determine if requestSearchFilter_searchFilter_TagFilter should be set to null
            if (requestSearchFilter_searchFilter_TagFilterIsNull)
            {
                requestSearchFilter_searchFilter_TagFilter = null;
            }
            if (requestSearchFilter_searchFilter_TagFilter != null)
            {
                request.SearchFilter.TagFilter = requestSearchFilter_searchFilter_TagFilter;
                requestSearchFilterIsNull = false;
            }
             // determine if request.SearchFilter should be set to null
            if (requestSearchFilterIsNull)
            {
                request.SearchFilter = null;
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
        
        private Amazon.Connect.Model.SearchMetricsResponse CallAWSServiceOperation(IAmazonConnect client, Amazon.Connect.Model.SearchMetricsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Connect Service", "SearchMetrics");
            try
            {
                return client.SearchMetricsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String InstanceId { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public List<Amazon.Connect.Model.MetricSearchCriteria> SearchCriteria_AndCondition { get; set; }
            public Amazon.Connect.BooleanComparisonType SearchCriteria_BooleanCondition_ComparisonType { get; set; }
            public System.String SearchCriteria_BooleanCondition_FieldName { get; set; }
            public Amazon.Connect.DateTimeComparisonType SearchCriteria_DateTimeCondition_ComparisonType { get; set; }
            public System.String SearchCriteria_DateTimeCondition_FieldName { get; set; }
            public System.String SearchCriteria_DateTimeCondition_MaxValue { get; set; }
            public System.String SearchCriteria_DateTimeCondition_MinValue { get; set; }
            public List<Amazon.Connect.Model.MetricSearchCriteria> SearchCriteria_OrCondition { get; set; }
            public Amazon.Connect.StringComparisonType SearchCriteria_StringCondition_ComparisonType { get; set; }
            public System.String SearchCriteria_StringCondition_FieldName { get; set; }
            public System.String SearchCriteria_StringCondition_Value { get; set; }
            public List<Amazon.Connect.Model.TagCondition> SearchFilter_TagFilter_AndCondition { get; set; }
            public List<List<Amazon.Connect.Model.TagCondition>> SearchFilter_TagFilter_OrCondition { get; set; }
            public System.String SearchFilter_TagFilter_TagCondition_TagKey { get; set; }
            public System.String SearchFilter_TagFilter_TagCondition_TagValue { get; set; }
            public System.Func<Amazon.Connect.Model.SearchMetricsResponse, SearchCONNMetricCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
