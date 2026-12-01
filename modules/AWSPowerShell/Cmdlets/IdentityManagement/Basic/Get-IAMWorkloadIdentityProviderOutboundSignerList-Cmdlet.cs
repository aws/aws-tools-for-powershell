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
using Amazon.IdentityManagement;
using Amazon.IdentityManagement.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAM
{
    /// <summary>
    /// Lists every outbound signer of a workload identity provider: X.509 and JWT, in every
    /// status, including retired (<c>INACTIVE</c>) entries.
    /// 
    ///  
    /// <para>
    /// For an organization-scoped provider, any account in the organization can call this
    /// operation.
    /// </para><para><a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProvider.html">GetWorkloadIdentityProvider</a>
    /// also returns the provider's signers, but at most ten per credential format and without
    /// retired entries. Use this operation to see every entry, for example to find retired
    /// entries to delete.
    /// </para><ul><li><para><b>One flat list</b> – <c>SignerType</c> on each entry tells you its format and which
    /// member of <c>Configuration</c> is set.
    /// </para></li><li><para><b>Consistent order, not chronological</b> – Signers are returned in the same order
    /// on every call, but that order is not by signing time, so a signer recorded later can
    /// appear before one recorded earlier. Sort on <c>StartSigningTime</c> if you need time
    /// order.
    /// </para></li><li><para><b>Consistent paging</b> – Signers created or deleted between calls do not shift
    /// the page boundary, so each entry appears at most once.
    /// </para></li><li><para><b>Markers are tied to the request</b> – A marker only works with the same provider
    /// ARN, spelled exactly as in the request that returned it.
    /// </para></li></ul><para>
    /// A provider with no signers returns an empty list with <c>IsTruncated</c> set to <c>false</c>.
    /// You can paginate the results using the <c>MaxItems</c> and <c>Marker</c> parameters.
    /// If <c>IsTruncated</c> is <c>true</c>, pass the returned <c>Marker</c> in the next
    /// request to retrieve the next page, and repeat until <c>IsTruncated</c> is <c>false</c>.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "IAMWorkloadIdentityProviderOutboundSignerList")]
    [OutputType("Amazon.IdentityManagement.Model.WorkloadIdentityOutboundSignerSummary")]
    [AWSCmdlet("Calls the AWS Identity and Access Management ListWorkloadIdentityProviderOutboundSigners API operation.", Operation = new[] {"ListWorkloadIdentityProviderOutboundSigners"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse))]
    [AWSCmdletOutput("Amazon.IdentityManagement.Model.WorkloadIdentityOutboundSignerSummary or Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse",
        "This cmdlet returns a collection of Amazon.IdentityManagement.Model.WorkloadIdentityOutboundSignerSummary objects.",
        "The service call response (type Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetIAMWorkloadIdentityProviderOutboundSignerListCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter WorkloadIdentityProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the workload identity provider.</para>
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
        public System.String WorkloadIdentityProviderArn { get; set; }
        #endregion
        
        #region Parameter Marker
        /// <summary>
        /// <para>
        /// <para>Use this parameter only when paginating results and only after you receive a response
        /// indicating that the results are truncated. Set it to the value of the <c>Marker</c>
        /// element in the response that you received to indicate where the next call should start.</para><para>Pass the value unmodified. A marker only works with the same provider ARN, spelled
        /// exactly as in the request that returned it.</para>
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
        /// <para>Use this only when paginating results to indicate the maximum number of items you
        /// want in the response. If additional items exist beyond the maximum you specify, the
        /// <c>IsTruncated</c> response element is <c>true</c>.</para><para>If you do not include this parameter, the number of items defaults to 100. Note that
        /// IAM might return fewer results, even when there are more results available. In that
        /// case, the <c>IsTruncated</c> response element returns <c>true</c>, and <c>Marker</c>
        /// contains a value to include in the subsequent call that tells the service where to
        /// continue from.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'OutboundSigners'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse).
        /// Specifying the name of a property of type Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "OutboundSigners";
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
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse, GetIAMWorkloadIdentityProviderOutboundSignerListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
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
            context.WorkloadIdentityProviderArn = this.WorkloadIdentityProviderArn;
            #if MODULAR
            if (this.WorkloadIdentityProviderArn == null && ParameterWasBound(nameof(this.WorkloadIdentityProviderArn)))
            {
                WriteWarning("You are passing $null as a value for parameter WorkloadIdentityProviderArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var useParameterSelect = this.Select.StartsWith("^");
            
            // create request and set iteration invariants
            var request = new Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersRequest();
            
            if (cmdletContext.MaxItem != null)
            {
                request.MaxItems = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxItem.Value);
            }
            if (cmdletContext.WorkloadIdentityProviderArn != null)
            {
                request.WorkloadIdentityProviderArn = cmdletContext.WorkloadIdentityProviderArn;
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
                    
                    _nextToken = response.Marker;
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
        
        private Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "ListWorkloadIdentityProviderOutboundSigners");
            try
            {
                return client.ListWorkloadIdentityProviderOutboundSignersAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Marker { get; set; }
            public int? MaxItem { get; set; }
            public System.String WorkloadIdentityProviderArn { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.ListWorkloadIdentityProviderOutboundSignersResponse, GetIAMWorkloadIdentityProviderOutboundSignerListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.OutboundSigners;
        }
        
    }
}
