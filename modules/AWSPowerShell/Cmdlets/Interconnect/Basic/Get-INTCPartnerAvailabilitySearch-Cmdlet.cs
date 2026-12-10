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
using Amazon.Interconnect;
using Amazon.Interconnect.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.INTC
{
    /// <summary>
    /// Retrieves the status and results of a partner availability search started with <a>StartPartnerAvailabilitySearch</a>.
    /// 
    ///  
    /// <para>
    /// Partners add results as they respond. While the search is still running, the response
    /// contains the results received so far.
    /// </para><para>
    /// The search and its results remain available for 24 hours after the search starts.
    /// </para>
    /// </summary>
    [Cmdlet("Get", "INTCPartnerAvailabilitySearch")]
    [OutputType("Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse")]
    [AWSCmdlet("Calls the Interconnect GetPartnerAvailabilitySearch API operation.", Operation = new[] {"GetPartnerAvailabilitySearch"}, SelectReturnType = typeof(Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse))]
    [AWSCmdletOutput("Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse",
        "This cmdlet returns an Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse object containing multiple properties."
    )]
    public partial class GetINTCPartnerAvailabilitySearchCmdlet : AmazonInterconnectClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SearchIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the search, as returned by <a>StartPartnerAvailabilitySearch</a>.</para>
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
        public System.String SearchIdentifier { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse).
        /// Specifying the name of a property of type Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
                context.Select = CreateSelectDelegate<Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse, GetINTCPartnerAvailabilitySearchCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.SearchIdentifier = this.SearchIdentifier;
            #if MODULAR
            if (this.SearchIdentifier == null && ParameterWasBound(nameof(this.SearchIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter SearchIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.Interconnect.Model.GetPartnerAvailabilitySearchRequest();
            
            if (cmdletContext.SearchIdentifier != null)
            {
                request.SearchIdentifier = cmdletContext.SearchIdentifier;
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
        
        private Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse CallAWSServiceOperation(IAmazonInterconnect client, Amazon.Interconnect.Model.GetPartnerAvailabilitySearchRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Interconnect", "GetPartnerAvailabilitySearch");
            try
            {
                return client.GetPartnerAvailabilitySearchAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String SearchIdentifier { get; set; }
            public System.Func<Amazon.Interconnect.Model.GetPartnerAvailabilitySearchResponse, GetINTCPartnerAvailabilitySearchCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
