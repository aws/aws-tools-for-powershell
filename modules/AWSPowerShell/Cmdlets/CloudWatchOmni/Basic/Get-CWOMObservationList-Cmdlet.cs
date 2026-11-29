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
using Amazon.CloudWatchOmni;
using Amazon.CloudWatchOmni.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CWOM
{
    /// <summary>
    /// This operation is part of Observations, which is in preview release for Amazon CloudWatch
    /// Omni and is subject to change. Lists observations matching the given filters.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "CWOMObservationList")]
    [OutputType("Amazon.CloudWatchOmni.Model.Observation")]
    [AWSCmdlet("Calls the CloudWatch Omni ListObservations API operation.", Operation = new[] {"ListObservations"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.ListObservationsResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.Observation or Amazon.CloudWatchOmni.Model.ListObservationsResponse",
        "This cmdlet returns a collection of Amazon.CloudWatchOmni.Model.Observation objects.",
        "The service call response (type Amazon.CloudWatchOmni.Model.ListObservationsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetCWOMObservationListCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Filters_TimeRange_End
        /// <summary>
        /// <para>
        /// The inclusive end of the range.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? Filters_TimeRange_End { get; set; }
        #endregion
        
        #region Parameter ObservationId
        /// <summary>
        /// <para>
        /// Optional batch-get filter. When set, observations
        /// are fetched by ID under the caller's account. Pagination still applies: maxResults
        /// bounds the returned observations per page; nextToken cursors through the input ID
        /// list. An ID that does not exist, or that the caller is not permitted to read, is omitted
        /// from items; compare the IDs you requested against the IDs returned across all pages
        /// to find them. observationIds is mutually exclusive with filters: passing filters alongside
        /// observationIds returns a ValidationException. Use a follow-up ListObservations call
        /// without observationIds for filtered queries.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ObservationIds")]
        public System.String[] ObservationId { get; set; }
        #endregion
        
        #region Parameter Filters_Service
        /// <summary>
        /// <para>
        /// Match observations affecting any of these services.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_Services")]
        public System.String[] Filters_Service { get; set; }
        #endregion
        
        #region Parameter Filters_Severity
        /// <summary>
        /// <para>
        /// Match observations at any of these severities.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filters_Severity { get; set; }
        #endregion
        
        #region Parameter Filters_TimeRange_Start
        /// <summary>
        /// <para>
        /// The inclusive start of the range.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? Filters_TimeRange_Start { get; set; }
        #endregion
        
        #region Parameter Filters_Status
        /// <summary>
        /// <para>
        /// Match observations in any of these statuses.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filters_Status { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// The maximum number of observations to return
        /// in a single page. Valid range is 1 to 100. When omitted, the service defaults to 50.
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
        /// Pagination token from a previous response, to
        /// retrieve the next page.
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.ListObservationsResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.ListObservationsResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.ListObservationsResponse, GetCWOMObservationListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Filters_Service != null)
            {
                context.Filters_Service = new List<System.String>(this.Filters_Service);
            }
            if (this.Filters_Severity != null)
            {
                context.Filters_Severity = new List<System.String>(this.Filters_Severity);
            }
            if (this.Filters_Status != null)
            {
                context.Filters_Status = new List<System.String>(this.Filters_Status);
            }
            context.Filters_TimeRange_End = this.Filters_TimeRange_End;
            context.Filters_TimeRange_Start = this.Filters_TimeRange_Start;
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
            if (this.ObservationId != null)
            {
                context.ObservationId = new List<System.String>(this.ObservationId);
            }
            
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
            var request = new Amazon.CloudWatchOmni.Model.ListObservationsRequest();
            
            
             // populate Filters
            var requestFiltersIsNull = true;
            request.Filters = new Amazon.CloudWatchOmni.Model.ObservationFilters();
            List<System.String> requestFilters_filters_Service = null;
            if (cmdletContext.Filters_Service != null)
            {
                requestFilters_filters_Service = cmdletContext.Filters_Service;
            }
            if (requestFilters_filters_Service != null)
            {
                request.Filters.Services = requestFilters_filters_Service;
                requestFiltersIsNull = false;
            }
            List<System.String> requestFilters_filters_Severity = null;
            if (cmdletContext.Filters_Severity != null)
            {
                requestFilters_filters_Severity = cmdletContext.Filters_Severity;
            }
            if (requestFilters_filters_Severity != null)
            {
                request.Filters.Severity = requestFilters_filters_Severity;
                requestFiltersIsNull = false;
            }
            List<System.String> requestFilters_filters_Status = null;
            if (cmdletContext.Filters_Status != null)
            {
                requestFilters_filters_Status = cmdletContext.Filters_Status;
            }
            if (requestFilters_filters_Status != null)
            {
                request.Filters.Status = requestFilters_filters_Status;
                requestFiltersIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.IntelligenceTimeRange requestFilters_filters_TimeRange = null;
            
             // populate TimeRange
            var requestFilters_filters_TimeRangeIsNull = true;
            requestFilters_filters_TimeRange = new Amazon.CloudWatchOmni.Model.IntelligenceTimeRange();
            System.DateTime? requestFilters_filters_TimeRange_filters_TimeRange_End = null;
            if (cmdletContext.Filters_TimeRange_End != null)
            {
                requestFilters_filters_TimeRange_filters_TimeRange_End = cmdletContext.Filters_TimeRange_End.Value;
            }
            if (requestFilters_filters_TimeRange_filters_TimeRange_End != null)
            {
                requestFilters_filters_TimeRange.End = requestFilters_filters_TimeRange_filters_TimeRange_End.Value;
                requestFilters_filters_TimeRangeIsNull = false;
            }
            System.DateTime? requestFilters_filters_TimeRange_filters_TimeRange_Start = null;
            if (cmdletContext.Filters_TimeRange_Start != null)
            {
                requestFilters_filters_TimeRange_filters_TimeRange_Start = cmdletContext.Filters_TimeRange_Start.Value;
            }
            if (requestFilters_filters_TimeRange_filters_TimeRange_Start != null)
            {
                requestFilters_filters_TimeRange.Start = requestFilters_filters_TimeRange_filters_TimeRange_Start.Value;
                requestFilters_filters_TimeRangeIsNull = false;
            }
             // determine if requestFilters_filters_TimeRange should be set to null
            if (requestFilters_filters_TimeRangeIsNull)
            {
                requestFilters_filters_TimeRange = null;
            }
            if (requestFilters_filters_TimeRange != null)
            {
                request.Filters.TimeRange = requestFilters_filters_TimeRange;
                requestFiltersIsNull = false;
            }
             // determine if request.Filters should be set to null
            if (requestFiltersIsNull)
            {
                request.Filters = null;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.ObservationId != null)
            {
                request.ObservationIds = cmdletContext.ObservationId;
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
        
        private Amazon.CloudWatchOmni.Model.ListObservationsResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.ListObservationsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "ListObservations");
            try
            {
                return client.ListObservationsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> Filters_Service { get; set; }
            public List<System.String> Filters_Severity { get; set; }
            public List<System.String> Filters_Status { get; set; }
            public System.DateTime? Filters_TimeRange_End { get; set; }
            public System.DateTime? Filters_TimeRange_Start { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public List<System.String> ObservationId { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.ListObservationsResponse, GetCWOMObservationListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Items;
        }
        
    }
}
