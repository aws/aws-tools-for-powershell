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
using Amazon.SecurityHub;
using Amazon.SecurityHub.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SHUB
{
    /// <summary>
    /// Returns a list of software packages installed on your resources. Each result identifies
    /// a package by name, version, and type, and includes the number of resources that contain
    /// that package.
    /// 
    ///  
    /// <para>
    /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
    /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
    /// you can retrieve software from your entire organization or from specific organizational
    /// units. Only the delegated administrator account can use <c>Scopes</c>.
    /// </para><para>
    /// You can use the <c>Filters</c> parameter to refine results based on package and resource
    /// attributes. You can use <c>Scopes</c> and <c>Filters</c> independently or together.
    /// When both are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c>
    /// refines results within that scoped data set.
    /// </para><para>
    /// To list the resources that contain a specific package, use <c>GetSoftwareResourcesV2</c>.
    /// To get counts of software grouped by a field, use <c>GetSoftwareStatisticsV2</c>.
    /// </para><para>
    /// This operation returns paginated results. To retrieve additional results, use the
    /// <c>NextToken</c> value from the previous response.
    /// </para><para>
    /// If the Security Hub Essentials plan isn't enabled for your account, this operation
    /// returns an <c>AccessDeniedException</c>.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "SHUBSoftwareV2")]
    [OutputType("Amazon.SecurityHub.Model.SoftwareResult")]
    [AWSCmdlet("Calls the AWS SecurityHub GetSoftwareV2 API operation.", Operation = new[] {"GetSoftwareV2"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.GetSoftwareV2Response))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.SoftwareResult or Amazon.SecurityHub.Model.GetSoftwareV2Response",
        "This cmdlet returns a collection of Amazon.SecurityHub.Model.SoftwareResult objects.",
        "The service call response (type Amazon.SecurityHub.Model.GetSoftwareV2Response) can be returned by specifying '-Select *'."
    )]
    public partial class GetSHUBSoftwareV2Cmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Scopes_AwsOrganization
        /// <summary>
        /// <para>
        /// <para>A list of Organizations scopes to include in the query results. Each entry in the
        /// list specifies an organization or organizational unit to include for the delegated
        /// administrator's account. If the list specifies multiple entries, the entries are combined
        /// using OR logic.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Scopes_AwsOrganizations")]
        public Amazon.SecurityHub.Model.AwsOrganizationScope[] Scopes_AwsOrganization { get; set; }
        #endregion
        
        #region Parameter Filters_CompositeFilter
        /// <summary>
        /// <para>
        /// <para>A collection of complex filtering conditions that can be applied to software packages.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_CompositeFilters")]
        public Amazon.SecurityHub.Model.SoftwareCompositeFilter[] Filters_CompositeFilter { get; set; }
        #endregion
        
        #region Parameter Filters_CompositeOperator
        /// <summary>
        /// <para>
        /// <para>The logical operator used to combine multiple filter conditions in the structure.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.AllowedOperators")]
        public Amazon.SecurityHub.AllowedOperators Filters_CompositeOperator { get; set; }
        #endregion
        
        #region Parameter SortCriterion
        /// <summary>
        /// <para>
        /// <para>The software attributes used to sort the list of returned software packages. You can't
        /// sort by <c>ResourceCount</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SortCriteria")]
        public Amazon.SecurityHub.Model.SortCriterion[] SortCriterion { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of results to return. Valid values are 1–100. The default is 100.</para>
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
        /// <para>The token required for pagination. On your first call, set the value of this parameter
        /// to <c>NULL</c>. For subsequent calls, to continue listing data, set the value of this
        /// parameter to the value returned in the previous response.</para><para>A token expires one hour after it's issued. If you change <c>Filters</c> or <c>SortCriteria</c>
        /// between calls, the token is no longer valid and the request fails with a <c>ValidationException</c>.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Software'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.GetSoftwareV2Response).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.GetSoftwareV2Response will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Software";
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
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.GetSoftwareV2Response, GetSHUBSoftwareV2Cmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Filters_CompositeFilter != null)
            {
                context.Filters_CompositeFilter = new List<Amazon.SecurityHub.Model.SoftwareCompositeFilter>(this.Filters_CompositeFilter);
            }
            context.Filters_CompositeOperator = this.Filters_CompositeOperator;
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
            if (this.Scopes_AwsOrganization != null)
            {
                context.Scopes_AwsOrganization = new List<Amazon.SecurityHub.Model.AwsOrganizationScope>(this.Scopes_AwsOrganization);
            }
            if (this.SortCriterion != null)
            {
                context.SortCriterion = new List<Amazon.SecurityHub.Model.SortCriterion>(this.SortCriterion);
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
            var request = new Amazon.SecurityHub.Model.GetSoftwareV2Request();
            
            
             // populate Filters
            var requestFiltersIsNull = true;
            request.Filters = new Amazon.SecurityHub.Model.SoftwareFilters();
            List<Amazon.SecurityHub.Model.SoftwareCompositeFilter> requestFilters_filters_CompositeFilter = null;
            if (cmdletContext.Filters_CompositeFilter != null)
            {
                requestFilters_filters_CompositeFilter = cmdletContext.Filters_CompositeFilter;
            }
            if (requestFilters_filters_CompositeFilter != null)
            {
                request.Filters.CompositeFilters = requestFilters_filters_CompositeFilter;
                requestFiltersIsNull = false;
            }
            Amazon.SecurityHub.AllowedOperators requestFilters_filters_CompositeOperator = null;
            if (cmdletContext.Filters_CompositeOperator != null)
            {
                requestFilters_filters_CompositeOperator = cmdletContext.Filters_CompositeOperator;
            }
            if (requestFilters_filters_CompositeOperator != null)
            {
                request.Filters.CompositeOperator = requestFilters_filters_CompositeOperator;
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
            
             // populate Scopes
            var requestScopesIsNull = true;
            request.Scopes = new Amazon.SecurityHub.Model.SoftwareScopes();
            List<Amazon.SecurityHub.Model.AwsOrganizationScope> requestScopes_scopes_AwsOrganization = null;
            if (cmdletContext.Scopes_AwsOrganization != null)
            {
                requestScopes_scopes_AwsOrganization = cmdletContext.Scopes_AwsOrganization;
            }
            if (requestScopes_scopes_AwsOrganization != null)
            {
                request.Scopes.AwsOrganizations = requestScopes_scopes_AwsOrganization;
                requestScopesIsNull = false;
            }
             // determine if request.Scopes should be set to null
            if (requestScopesIsNull)
            {
                request.Scopes = null;
            }
            if (cmdletContext.SortCriterion != null)
            {
                request.SortCriteria = cmdletContext.SortCriterion;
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
        
        private Amazon.SecurityHub.Model.GetSoftwareV2Response CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.GetSoftwareV2Request request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "GetSoftwareV2");
            try
            {
                return client.GetSoftwareV2Async(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.SecurityHub.Model.SoftwareCompositeFilter> Filters_CompositeFilter { get; set; }
            public Amazon.SecurityHub.AllowedOperators Filters_CompositeOperator { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public List<Amazon.SecurityHub.Model.AwsOrganizationScope> Scopes_AwsOrganization { get; set; }
            public List<Amazon.SecurityHub.Model.SortCriterion> SortCriterion { get; set; }
            public System.Func<Amazon.SecurityHub.Model.GetSoftwareV2Response, GetSHUBSoftwareV2Cmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Software;
        }
        
    }
}
