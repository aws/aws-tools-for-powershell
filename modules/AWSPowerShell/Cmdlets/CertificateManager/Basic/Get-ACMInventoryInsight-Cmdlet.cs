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
using Amazon.CertificateManager;
using Amazon.CertificateManager.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ACM
{
    /// <summary>
    /// Returns certificate counts from Certificate inventory for organizations, broken down
    /// by the requested aggregates. The certificate inventory is the set of certificates
    /// observed in the organization's accounts. An aggregate groups the count by one property,
    /// such as Region or key algorithm. Every aggregate except EXPIRY_WINDOW is ranked: it
    /// lists groups largest first and omits empty groups. The counts are precomputed, so
    /// the response and each aggregate result carry their own UpdatedAt, which can be earlier
    /// than the request. For a count under any other filter, use SearchInventory, whose TotalCount
    /// is computed at query time. Each aggregate is computed on its own, so one aggregate
    /// can be FAILED while the others are COMPLETE. Before the first PutInventoryConfiguration
    /// call, and while ProvisioningStatus is ENABLING, the counts might not be computed yet.
    /// Until they are, CertificateCount is 0 and UpdatedAt is absent. Ranked aggregates are
    /// COMPLETE with an empty Groups list. EXPIRY_WINDOW is FAILED until the first daily
    /// EXPIRY_WINDOW computation has run. While Status is DISABLED, retained data is served
    /// until retention removes it. The caller must be the organization's management account
    /// or its delegated administrator. If the caller's account is not in an organization,
    /// or the caller is neither of these accounts, the operation returns AccessDeniedException.
    /// The message names the unmet condition. GetInventoryInsights does not return ResourceNotFoundException.
    /// Before the first PutInventoryConfiguration call, only the management account can call
    /// it; a delegated administrator receives AccessDeniedException. A repeated aggregate
    /// returns ValidationException. An entry that selects no aggregate, or more than one,
    /// also returns ValidationException.
    /// </summary>
    [Cmdlet("Get", "ACMInventoryInsight")]
    [OutputType("Amazon.CertificateManager.Model.GetInventoryInsightsResponse")]
    [AWSCmdlet("Calls the AWS Certificate Manager GetInventoryInsights API operation.", Operation = new[] {"GetInventoryInsights"}, SelectReturnType = typeof(Amazon.CertificateManager.Model.GetInventoryInsightsResponse))]
    [AWSCmdletOutput("Amazon.CertificateManager.Model.GetInventoryInsightsResponse",
        "This cmdlet returns an Amazon.CertificateManager.Model.GetInventoryInsightsResponse object containing multiple properties."
    )]
    public partial class GetACMInventoryInsightCmdlet : AmazonCertificateManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter RequestedAggregate
        /// <summary>
        /// <para>
        /// The aggregates to return, 0 to 25
        /// entries. CertificateCount is always returned and needs no entry, so an empty list
        /// returns CertificateCount with an empty Aggregates list. Each aggregate can appear
        /// at most once. A repeated aggregate, or an aggregate the service does not support,
        /// returns ValidationException.
        /// <para />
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
        [Alias("RequestedAggregates")]
        public Amazon.CertificateManager.Model.InventoryAggregateRequest[] RequestedAggregate { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CertificateManager.Model.GetInventoryInsightsResponse).
        /// Specifying the name of a property of type Amazon.CertificateManager.Model.GetInventoryInsightsResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.CertificateManager.Model.GetInventoryInsightsResponse, GetACMInventoryInsightCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.RequestedAggregate != null)
            {
                context.RequestedAggregate = new List<Amazon.CertificateManager.Model.InventoryAggregateRequest>(this.RequestedAggregate);
            }
            #if MODULAR
            if (this.RequestedAggregate == null && ParameterWasBound(nameof(this.RequestedAggregate)))
            {
                WriteWarning("You are passing $null as a value for parameter RequestedAggregate which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CertificateManager.Model.GetInventoryInsightsRequest();
            
            if (cmdletContext.RequestedAggregate != null)
            {
                request.RequestedAggregates = cmdletContext.RequestedAggregate;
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
        
        private Amazon.CertificateManager.Model.GetInventoryInsightsResponse CallAWSServiceOperation(IAmazonCertificateManager client, Amazon.CertificateManager.Model.GetInventoryInsightsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Certificate Manager", "GetInventoryInsights");
            try
            {
                return client.GetInventoryInsightsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.CertificateManager.Model.InventoryAggregateRequest> RequestedAggregate { get; set; }
            public System.Func<Amazon.CertificateManager.Model.GetInventoryInsightsResponse, GetACMInventoryInsightCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
