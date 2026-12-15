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
using Amazon.CODA;
using Amazon.CODA.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CODA
{
    /// <summary>
    /// Lists your capability grants. The target account of a delegation can list that delegation's
    /// grants; see <c>CapabilityArn</c>.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "CODACapabilityGrantList")]
    [OutputType("Amazon.CODA.Model.CapabilityGrantSummary")]
    [AWSCmdlet("Calls the AWS IAM CODA ListCapabilityGrants API operation.", Operation = new[] {"ListCapabilityGrants"}, SelectReturnType = typeof(Amazon.CODA.Model.ListCapabilityGrantsResponse))]
    [AWSCmdletOutput("Amazon.CODA.Model.CapabilityGrantSummary or Amazon.CODA.Model.ListCapabilityGrantsResponse",
        "This cmdlet returns a collection of Amazon.CODA.Model.CapabilityGrantSummary objects.",
        "The service call response (type Amazon.CODA.Model.ListCapabilityGrantsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetCODACapabilityGrantListCmdlet : AmazonCODAClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessGroupArn
        /// <summary>
        /// <para>
        /// <para>A filter that returns only grants associated with the specified access group. This
        /// filter accepts the <c>EQUALS</c> comparison.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CODA.Model.StringFilter[] AccessGroupArn { get; set; }
        #endregion
        
        #region Parameter CapabilityArn
        /// <summary>
        /// <para>
        /// <para>A filter on the capability of the grants. If you own the grants, only grants for the
        /// specified capability are returned. If you are the delegation's target account, you
        /// must specify this filter with <c>DelegationArn</c>, the capability must be in the
        /// delegation, and the grants of all of the delegation's capabilities are returned. This
        /// filter accepts the <c>EQUALS</c> comparison.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CODA.Model.StringFilter[] CapabilityArn { get; set; }
        #endregion
        
        #region Parameter DelegationArn
        /// <summary>
        /// <para>
        /// <para>A filter that returns only grants produced by the specified delegation. This filter
        /// accepts the <c>EQUALS</c> comparison.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CODA.Model.StringFilter[] DelegationArn { get; set; }
        #endregion
        
        #region Parameter LinkedAccountArn
        /// <summary>
        /// <para>
        /// <para>A filter that returns only grants for the specified linked account. This filter accepts
        /// the <c>EQUALS</c> comparison.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CODA.Model.StringFilter[] LinkedAccountArn { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>A filter that returns only grants with the specified status. This filter accepts the
        /// <c>EQUALS</c> comparison.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CODA.Model.GrantStatusFilter[] Status { get; set; }
        #endregion
        
        #region Parameter Type
        /// <summary>
        /// <para>
        /// <para>A filter that returns only grants of the specified type. This filter accepts the <c>EQUALS</c>
        /// comparison.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CODA.Model.GrantTypeFilter[] Type { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of results to return per page. If you do not specify this parameter,
        /// the default is 50. A page can contain fewer results, or none, when more are available.</para>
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
        /// <para>The pagination token returned by a previous request. Use it with the same request
        /// parameters. If the token is expired or not valid, the request fails.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'CapabilityGrants'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CODA.Model.ListCapabilityGrantsResponse).
        /// Specifying the name of a property of type Amazon.CODA.Model.ListCapabilityGrantsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "CapabilityGrants";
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
                context.Select = CreateSelectDelegate<Amazon.CODA.Model.ListCapabilityGrantsResponse, GetCODACapabilityGrantListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AccessGroupArn != null)
            {
                context.AccessGroupArn = new List<Amazon.CODA.Model.StringFilter>(this.AccessGroupArn);
            }
            if (this.CapabilityArn != null)
            {
                context.CapabilityArn = new List<Amazon.CODA.Model.StringFilter>(this.CapabilityArn);
            }
            if (this.DelegationArn != null)
            {
                context.DelegationArn = new List<Amazon.CODA.Model.StringFilter>(this.DelegationArn);
            }
            if (this.LinkedAccountArn != null)
            {
                context.LinkedAccountArn = new List<Amazon.CODA.Model.StringFilter>(this.LinkedAccountArn);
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
            context.NextToken = this.NextToken;
            if (this.Status != null)
            {
                context.Status = new List<Amazon.CODA.Model.GrantStatusFilter>(this.Status);
            }
            if (this.Type != null)
            {
                context.Type = new List<Amazon.CODA.Model.GrantTypeFilter>(this.Type);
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
            var request = new Amazon.CODA.Model.ListCapabilityGrantsRequest();
            
            if (cmdletContext.AccessGroupArn != null)
            {
                request.AccessGroupArn = cmdletContext.AccessGroupArn;
            }
            if (cmdletContext.CapabilityArn != null)
            {
                request.CapabilityArn = cmdletContext.CapabilityArn;
            }
            if (cmdletContext.DelegationArn != null)
            {
                request.DelegationArn = cmdletContext.DelegationArn;
            }
            if (cmdletContext.LinkedAccountArn != null)
            {
                request.LinkedAccountArn = cmdletContext.LinkedAccountArn;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
            }
            if (cmdletContext.Type != null)
            {
                request.Type = cmdletContext.Type;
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
        
        private Amazon.CODA.Model.ListCapabilityGrantsResponse CallAWSServiceOperation(IAmazonCODA client, Amazon.CODA.Model.ListCapabilityGrantsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CODA", "ListCapabilityGrants");
            try
            {
                return client.ListCapabilityGrantsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.CODA.Model.StringFilter> AccessGroupArn { get; set; }
            public List<Amazon.CODA.Model.StringFilter> CapabilityArn { get; set; }
            public List<Amazon.CODA.Model.StringFilter> DelegationArn { get; set; }
            public List<Amazon.CODA.Model.StringFilter> LinkedAccountArn { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public List<Amazon.CODA.Model.GrantStatusFilter> Status { get; set; }
            public List<Amazon.CODA.Model.GrantTypeFilter> Type { get; set; }
            public System.Func<Amazon.CODA.Model.ListCapabilityGrantsResponse, GetCODACapabilityGrantListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.CapabilityGrants;
        }
        
    }
}
