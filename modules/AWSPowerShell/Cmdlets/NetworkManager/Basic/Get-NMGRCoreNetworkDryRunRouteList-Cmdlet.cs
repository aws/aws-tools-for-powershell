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
using Amazon.NetworkManager;
using Amazon.NetworkManager.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.NMGR
{
    /// <summary>
    /// Returns the routes that a core network policy version produces in a segment or network
    /// function group at an edge location. Each route shows how it changes compared to the
    /// current routes of the core network.
    /// 
    ///  
    /// <para>
    /// Before you call this operation, use <c>StartCoreNetworkPolicyDryRun</c> to start a
    /// dry run of the policy version, and wait for the dry run to reach the <c>AVAILABLE</c>
    /// state.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "NMGRCoreNetworkDryRunRouteList")]
    [OutputType("Amazon.NetworkManager.Model.NetworkRoute")]
    [AWSCmdlet("Calls the AWS Network Manager ListCoreNetworkDryRunRoutes API operation.", Operation = new[] {"ListCoreNetworkDryRunRoutes"}, SelectReturnType = typeof(Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse))]
    [AWSCmdletOutput("Amazon.NetworkManager.Model.NetworkRoute or Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse",
        "This cmdlet returns a collection of Amazon.NetworkManager.Model.NetworkRoute objects.",
        "The service call response (type Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetNMGRCoreNetworkDryRunRouteListCmdlet : AmazonNetworkManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CoreNetworkId
        /// <summary>
        /// <para>
        /// <para>The ID of the core network.</para>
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
        public System.String CoreNetworkId { get; set; }
        #endregion
        
        #region Parameter DestinationFilter
        /// <summary>
        /// <para>
        /// <para>Filters the routes by destination. Possible values: <c>TRANSIT_GATEWAY_ATTACHMENT_ID</c>,
        /// <c>RESOURCE_ID</c>, or <c>RESOURCE_TYPE</c>. You can specify up to 20 filters, with
        /// up to 20 values for each filter.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DestinationFilters")]
        public System.Collections.Hashtable DestinationFilter { get; set; }
        #endregion
        
        #region Parameter DryRunChangeState
        /// <summary>
        /// <para>
        /// <para>The change states that the routes must have. For a description of each change state,
        /// see <c>NetworkRoute$DryRunChangeState</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DryRunChangeStates")]
        public System.String[] DryRunChangeState { get; set; }
        #endregion
        
        #region Parameter EdgeLocation
        /// <summary>
        /// <para>
        /// <para>The edge location to return routes for.</para>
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
        public System.String EdgeLocation { get; set; }
        #endregion
        
        #region Parameter ExactCidrMatch
        /// <summary>
        /// <para>
        /// <para>The Classless Inter-Domain Routing (CIDR) blocks that the routes must exactly match.
        /// You can specify up to 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ExactCidrMatches")]
        public System.String[] ExactCidrMatch { get; set; }
        #endregion
        
        #region Parameter IsOverlappingRoute
        /// <summary>
        /// <para>
        /// <para>Specifies whether to return only overlapping routes.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? IsOverlappingRoute { get; set; }
        #endregion
        
        #region Parameter LongestPrefixMatch
        /// <summary>
        /// <para>
        /// <para>The CIDR blocks for which to return the most specific route (longest prefix match).
        /// You can specify up to 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("LongestPrefixMatches")]
        public System.String[] LongestPrefixMatch { get; set; }
        #endregion
        
        #region Parameter NetworkFunctionGroupName
        /// <summary>
        /// <para>
        /// <para>The name of the network function group to return routes for. You must specify either
        /// <c>SegmentName</c> or <c>NetworkFunctionGroupName</c>, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NetworkFunctionGroupName { get; set; }
        #endregion
        
        #region Parameter PolicyVersionId
        /// <summary>
        /// <para>
        /// <para>The ID of the policy version that the dry run was started for.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Int32? PolicyVersionId { get; set; }
        #endregion
        
        #region Parameter PrefixListId
        /// <summary>
        /// <para>
        /// <para>The IDs of the prefix lists that the routes must belong to. You can specify up to
        /// 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("PrefixListIds")]
        public System.String[] PrefixListId { get; set; }
        #endregion
        
        #region Parameter SegmentName
        /// <summary>
        /// <para>
        /// <para>The name of the segment to return routes for. You must specify either <c>SegmentName</c>
        /// or <c>NetworkFunctionGroupName</c>, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SegmentName { get; set; }
        #endregion
        
        #region Parameter State
        /// <summary>
        /// <para>
        /// <para>The states of the routes to return. You can specify up to 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("States")]
        public System.String[] State { get; set; }
        #endregion
        
        #region Parameter SubnetOfMatch
        /// <summary>
        /// <para>
        /// <para>The CIDR blocks that the CIDR blocks of the routes must be subnets of. You can specify
        /// up to 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SubnetOfMatches")]
        public System.String[] SubnetOfMatch { get; set; }
        #endregion
        
        #region Parameter SupernetOfMatch
        /// <summary>
        /// <para>
        /// <para>The CIDR blocks that the CIDR blocks of the routes must encompass. For example, if
        /// you specify 10.24.34.0/23, the results include 10.24.34.0/22. You can specify up to
        /// 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SupernetOfMatches")]
        public System.String[] SupernetOfMatch { get; set; }
        #endregion
        
        #region Parameter Type
        /// <summary>
        /// <para>
        /// <para>The types of the routes to return. You can specify up to 10 values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Types")]
        public System.String[] Type { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of results to return.</para>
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
        /// <para>The token for the next page of results.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'NetworkRoutes'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse).
        /// Specifying the name of a property of type Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "NetworkRoutes";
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
                context.Select = CreateSelectDelegate<Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse, GetNMGRCoreNetworkDryRunRouteListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CoreNetworkId = this.CoreNetworkId;
            #if MODULAR
            if (this.CoreNetworkId == null && ParameterWasBound(nameof(this.CoreNetworkId)))
            {
                WriteWarning("You are passing $null as a value for parameter CoreNetworkId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.DestinationFilter != null)
            {
                context.DestinationFilter = new Dictionary<System.String, List<System.String>>(StringComparer.Ordinal);
                foreach (var hashKey in this.DestinationFilter.Keys)
                {
                    object hashValue = this.DestinationFilter[hashKey];
                    if (hashValue == null)
                    {
                        context.DestinationFilter.Add((String)hashKey, null);
                        continue;
                    }
                    var enumerable = SafeEnumerable(hashValue);
                    var valueSet = new List<System.String>();
                    foreach (var s in enumerable)
                    {
                        valueSet.Add((System.String)s);
                    }
                    context.DestinationFilter.Add((String)hashKey, valueSet);
                }
            }
            if (this.DryRunChangeState != null)
            {
                context.DryRunChangeState = new List<System.String>(this.DryRunChangeState);
            }
            context.EdgeLocation = this.EdgeLocation;
            #if MODULAR
            if (this.EdgeLocation == null && ParameterWasBound(nameof(this.EdgeLocation)))
            {
                WriteWarning("You are passing $null as a value for parameter EdgeLocation which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.ExactCidrMatch != null)
            {
                context.ExactCidrMatch = new List<System.String>(this.ExactCidrMatch);
            }
            context.IsOverlappingRoute = this.IsOverlappingRoute;
            if (this.LongestPrefixMatch != null)
            {
                context.LongestPrefixMatch = new List<System.String>(this.LongestPrefixMatch);
            }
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
            context.NetworkFunctionGroupName = this.NetworkFunctionGroupName;
            context.NextToken = this.NextToken;
            context.PolicyVersionId = this.PolicyVersionId;
            #if MODULAR
            if (this.PolicyVersionId == null && ParameterWasBound(nameof(this.PolicyVersionId)))
            {
                WriteWarning("You are passing $null as a value for parameter PolicyVersionId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.PrefixListId != null)
            {
                context.PrefixListId = new List<System.String>(this.PrefixListId);
            }
            context.SegmentName = this.SegmentName;
            if (this.State != null)
            {
                context.State = new List<System.String>(this.State);
            }
            if (this.SubnetOfMatch != null)
            {
                context.SubnetOfMatch = new List<System.String>(this.SubnetOfMatch);
            }
            if (this.SupernetOfMatch != null)
            {
                context.SupernetOfMatch = new List<System.String>(this.SupernetOfMatch);
            }
            if (this.Type != null)
            {
                context.Type = new List<System.String>(this.Type);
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
            var request = new Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesRequest();
            
            if (cmdletContext.CoreNetworkId != null)
            {
                request.CoreNetworkId = cmdletContext.CoreNetworkId;
            }
            if (cmdletContext.DestinationFilter != null)
            {
                request.DestinationFilters = cmdletContext.DestinationFilter;
            }
            if (cmdletContext.DryRunChangeState != null)
            {
                request.DryRunChangeStates = cmdletContext.DryRunChangeState;
            }
            if (cmdletContext.EdgeLocation != null)
            {
                request.EdgeLocation = cmdletContext.EdgeLocation;
            }
            if (cmdletContext.ExactCidrMatch != null)
            {
                request.ExactCidrMatches = cmdletContext.ExactCidrMatch;
            }
            if (cmdletContext.IsOverlappingRoute != null)
            {
                request.IsOverlappingRoute = cmdletContext.IsOverlappingRoute.Value;
            }
            if (cmdletContext.LongestPrefixMatch != null)
            {
                request.LongestPrefixMatches = cmdletContext.LongestPrefixMatch;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.NetworkFunctionGroupName != null)
            {
                request.NetworkFunctionGroupName = cmdletContext.NetworkFunctionGroupName;
            }
            if (cmdletContext.PolicyVersionId != null)
            {
                request.PolicyVersionId = cmdletContext.PolicyVersionId.Value;
            }
            if (cmdletContext.PrefixListId != null)
            {
                request.PrefixListIds = cmdletContext.PrefixListId;
            }
            if (cmdletContext.SegmentName != null)
            {
                request.SegmentName = cmdletContext.SegmentName;
            }
            if (cmdletContext.State != null)
            {
                request.States = cmdletContext.State;
            }
            if (cmdletContext.SubnetOfMatch != null)
            {
                request.SubnetOfMatches = cmdletContext.SubnetOfMatch;
            }
            if (cmdletContext.SupernetOfMatch != null)
            {
                request.SupernetOfMatches = cmdletContext.SupernetOfMatch;
            }
            if (cmdletContext.Type != null)
            {
                request.Types = cmdletContext.Type;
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
        
        private Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse CallAWSServiceOperation(IAmazonNetworkManager client, Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Network Manager", "ListCoreNetworkDryRunRoutes");
            try
            {
                return client.ListCoreNetworkDryRunRoutesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CoreNetworkId { get; set; }
            public Dictionary<System.String, List<System.String>> DestinationFilter { get; set; }
            public List<System.String> DryRunChangeState { get; set; }
            public System.String EdgeLocation { get; set; }
            public List<System.String> ExactCidrMatch { get; set; }
            public System.Boolean? IsOverlappingRoute { get; set; }
            public List<System.String> LongestPrefixMatch { get; set; }
            public int? MaxResult { get; set; }
            public System.String NetworkFunctionGroupName { get; set; }
            public System.String NextToken { get; set; }
            public System.Int32? PolicyVersionId { get; set; }
            public List<System.String> PrefixListId { get; set; }
            public System.String SegmentName { get; set; }
            public List<System.String> State { get; set; }
            public List<System.String> SubnetOfMatch { get; set; }
            public List<System.String> SupernetOfMatch { get; set; }
            public List<System.String> Type { get; set; }
            public System.Func<Amazon.NetworkManager.Model.ListCoreNetworkDryRunRoutesResponse, GetNMGRCoreNetworkDryRunRouteListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.NetworkRoutes;
        }
        
    }
}
