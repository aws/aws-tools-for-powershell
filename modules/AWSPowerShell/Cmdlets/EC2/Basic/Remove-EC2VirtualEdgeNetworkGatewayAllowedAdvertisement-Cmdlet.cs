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
using Amazon.EC2;
using Amazon.EC2.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.EC2
{
    /// <summary>
    /// Deletes an allowed advertisement from a virtual edge network gateway.
    /// 
    ///  
    /// <para>
    /// An allowed advertisement is identified by the ID of the virtual edge network gateway
    /// and its CIDR block.
    /// </para><para>
    /// An allowed advertisement must not be used by a secondary subnet, and must not cover
    /// an advertised route, prior to deletion.
    /// </para>
    /// </summary>
    [Cmdlet("Remove", "EC2VirtualEdgeNetworkGatewayAllowedAdvertisement", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("Amazon.EC2.Model.VirtualEdgeNetworkGatewayAllowedAdvertisement")]
    [AWSCmdlet("Calls the Amazon Elastic Compute Cloud DeleteVirtualEdgeNetworkGatewayAllowedAdvertisement API operation.", Operation = new[] {"DeleteVirtualEdgeNetworkGatewayAllowedAdvertisement"}, SelectReturnType = typeof(Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse))]
    [AWSCmdletOutput("Amazon.EC2.Model.VirtualEdgeNetworkGatewayAllowedAdvertisement or Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse",
        "This cmdlet returns an Amazon.EC2.Model.VirtualEdgeNetworkGatewayAllowedAdvertisement object.",
        "The service call response (type Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse) can be returned by specifying '-Select *'."
    )]
    public partial class RemoveEC2VirtualEdgeNetworkGatewayAllowedAdvertisementCmdlet : AmazonEC2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DryRun
        /// <summary>
        /// <para>
        /// <para>Checks whether you have the required permissions for the action, without actually
        /// making the request, and provides an error response. If you have the required permissions,
        /// the error response is <c>DryRunOperation</c>. Otherwise, it is <c>UnauthorizedOperation</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? DryRun { get; set; }
        #endregion
        
        #region Parameter Ipv4CidrBlock
        /// <summary>
        /// <para>
        /// <para>The IPv4 CIDR block of the allowed advertisement. You must specify either <c>Ipv4CidrBlock</c>
        /// or <c>Ipv6CidrBlock</c>, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv4CidrBlock { get; set; }
        #endregion
        
        #region Parameter Ipv6CidrBlock
        /// <summary>
        /// <para>
        /// <para>The IPv6 CIDR block of the allowed advertisement. You must specify either <c>Ipv4CidrBlock</c>
        /// or <c>Ipv6CidrBlock</c>, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv6CidrBlock { get; set; }
        #endregion
        
        #region Parameter VirtualEdgeNetworkGatewayId
        /// <summary>
        /// <para>
        /// <para>The ID of the virtual edge network gateway.</para>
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
        public System.String VirtualEdgeNetworkGatewayId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'VirtualEdgeNetworkGatewayAllowedAdvertisement'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse).
        /// Specifying the name of a property of type Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "VirtualEdgeNetworkGatewayAllowedAdvertisement";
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
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-EC2VirtualEdgeNetworkGatewayAllowedAdvertisement (DeleteVirtualEdgeNetworkGatewayAllowedAdvertisement)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse, RemoveEC2VirtualEdgeNetworkGatewayAllowedAdvertisementCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DryRun = this.DryRun;
            context.Ipv4CidrBlock = this.Ipv4CidrBlock;
            context.Ipv6CidrBlock = this.Ipv6CidrBlock;
            context.VirtualEdgeNetworkGatewayId = this.VirtualEdgeNetworkGatewayId;
            #if MODULAR
            if (this.VirtualEdgeNetworkGatewayId == null && ParameterWasBound(nameof(this.VirtualEdgeNetworkGatewayId)))
            {
                WriteWarning("You are passing $null as a value for parameter VirtualEdgeNetworkGatewayId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementRequest();
            
            if (cmdletContext.DryRun != null)
            {
                request.DryRun = cmdletContext.DryRun.Value;
            }
            if (cmdletContext.Ipv4CidrBlock != null)
            {
                request.Ipv4CidrBlock = cmdletContext.Ipv4CidrBlock;
            }
            if (cmdletContext.Ipv6CidrBlock != null)
            {
                request.Ipv6CidrBlock = cmdletContext.Ipv6CidrBlock;
            }
            if (cmdletContext.VirtualEdgeNetworkGatewayId != null)
            {
                request.VirtualEdgeNetworkGatewayId = cmdletContext.VirtualEdgeNetworkGatewayId;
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
        
        private Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse CallAWSServiceOperation(IAmazonEC2 client, Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Compute Cloud", "DeleteVirtualEdgeNetworkGatewayAllowedAdvertisement");
            try
            {
                return client.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Ipv4CidrBlock { get; set; }
            public System.String Ipv6CidrBlock { get; set; }
            public System.String VirtualEdgeNetworkGatewayId { get; set; }
            public System.Func<Amazon.EC2.Model.DeleteVirtualEdgeNetworkGatewayAllowedAdvertisementResponse, RemoveEC2VirtualEdgeNetworkGatewayAllowedAdvertisementCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.VirtualEdgeNetworkGatewayAllowedAdvertisement;
        }
        
    }
}
