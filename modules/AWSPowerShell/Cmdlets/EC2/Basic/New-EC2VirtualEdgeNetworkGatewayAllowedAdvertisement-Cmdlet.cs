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
    /// Creates an allowed advertisement for a virtual edge network gateway.
    /// 
    ///  
    /// <para>
    /// An allowed advertisement specifies a CIDR block that the virtual edge network gateway
    /// is allowed to advertise, and where the CIDR block can be advertised.
    /// </para><para>
    /// Specify one of the following combinations:
    /// </para><ul><li><para><c>IpamPoolId</c> and exactly one of <c>Ipv4CidrBlock</c> or <c>Ipv6CidrBlock</c>,
    /// to allow a CIDR block from an IPAM pool.
    /// </para></li><li><para>
    /// Exactly one of <c>Ipv4NetmaskLength</c> or <c>Ipv6NetmaskLength</c>, without <c>IpamPoolId</c>
    /// or a CIDR block, to have Amazon allocate a CIDR block of that size for you.
    /// </para></li></ul>
    /// </summary>
    [Cmdlet("New", "EC2VirtualEdgeNetworkGatewayAllowedAdvertisement", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.EC2.Model.VirtualEdgeNetworkGatewayAllowedAdvertisement")]
    [AWSCmdlet("Calls the Amazon Elastic Compute Cloud CreateVirtualEdgeNetworkGatewayAllowedAdvertisement API operation.", Operation = new[] {"CreateVirtualEdgeNetworkGatewayAllowedAdvertisement"}, SelectReturnType = typeof(Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse))]
    [AWSCmdletOutput("Amazon.EC2.Model.VirtualEdgeNetworkGatewayAllowedAdvertisement or Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse",
        "This cmdlet returns an Amazon.EC2.Model.VirtualEdgeNetworkGatewayAllowedAdvertisement object.",
        "The service call response (type Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewEC2VirtualEdgeNetworkGatewayAllowedAdvertisementCmdlet : AmazonEC2ClientCmdlet, IExecutor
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
        
        #region Parameter IpamPoolId
        /// <summary>
        /// <para>
        /// <para>The ID of the IPAM pool that manages the CIDR block to advertise. If you specify <c>IpamPoolId</c>,
        /// you must also specify <c>Ipv4CidrBlock</c> or <c>Ipv6CidrBlock</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IpamPoolId { get; set; }
        #endregion
        
        #region Parameter Ipv4CidrBlock
        /// <summary>
        /// <para>
        /// <para>The IPv4 CIDR block that the virtual edge network gateway is allowed to advertise.
        /// The CIDR block must be within a CIDR provisioned to the IPAM pool that you specify
        /// in <c>IpamPoolId</c>, and its prefix length must be /24 or shorter. The CIDR block
        /// must not overlap with an existing allowed advertisement from the same IPAM pool in
        /// the same Availability Zone.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv4CidrBlock { get; set; }
        #endregion
        
        #region Parameter Ipv4NetmaskLength
        /// <summary>
        /// <para>
        /// <para>The netmask length of the IPv4 CIDR block for Amazon to allocate. Valid values are
        /// from 28 to 30. You can't specify <c>Ipv4NetmaskLength</c> with <c>IpamPoolId</c> or
        /// a CIDR block. When you specify a netmask length, the only supported type is <c>internet</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Ipv4NetmaskLength { get; set; }
        #endregion
        
        #region Parameter Ipv6CidrBlock
        /// <summary>
        /// <para>
        /// <para>The IPv6 CIDR block that the virtual edge network gateway is allowed to advertise.
        /// The CIDR block must be within a CIDR provisioned to the IPAM pool that you specify
        /// in <c>IpamPoolId</c>, and its prefix length must be /48 or shorter. The CIDR block
        /// must not overlap with an existing allowed advertisement from the same IPAM pool in
        /// the same Availability Zone.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv6CidrBlock { get; set; }
        #endregion
        
        #region Parameter Ipv6NetmaskLength
        /// <summary>
        /// <para>
        /// <para>The netmask length of the IPv6 CIDR block for Amazon to allocate. Valid values are
        /// from 52 to 64. You can't specify <c>Ipv6NetmaskLength</c> with <c>IpamPoolId</c> or
        /// a CIDR block. When you specify a netmask length, the only supported type is <c>internet</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Ipv6NetmaskLength { get; set; }
        #endregion
        
        #region Parameter Type
        /// <summary>
        /// <para>
        /// <para>The locations where the CIDR block can be advertised. <c>internet</c> also includes
        /// <c>aws-global-network</c>, so you can't specify both.</para><para>If you specify a netmask length instead of an IPAM pool and CIDR block, the only supported
        /// type is <c>internet</c>. The type defaults to <c>internet</c> if you omit this parameter.
        /// Otherwise, you must specify at least one type.</para><para />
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse).
        /// Specifying the name of a property of type Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-EC2VirtualEdgeNetworkGatewayAllowedAdvertisement (CreateVirtualEdgeNetworkGatewayAllowedAdvertisement)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse, NewEC2VirtualEdgeNetworkGatewayAllowedAdvertisementCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DryRun = this.DryRun;
            context.IpamPoolId = this.IpamPoolId;
            context.Ipv4CidrBlock = this.Ipv4CidrBlock;
            context.Ipv4NetmaskLength = this.Ipv4NetmaskLength;
            context.Ipv6CidrBlock = this.Ipv6CidrBlock;
            context.Ipv6NetmaskLength = this.Ipv6NetmaskLength;
            if (this.Type != null)
            {
                context.Type = new List<System.String>(this.Type);
            }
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
            var request = new Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequest();
            
            if (cmdletContext.DryRun != null)
            {
                request.DryRun = cmdletContext.DryRun.Value;
            }
            if (cmdletContext.IpamPoolId != null)
            {
                request.IpamPoolId = cmdletContext.IpamPoolId;
            }
            if (cmdletContext.Ipv4CidrBlock != null)
            {
                request.Ipv4CidrBlock = cmdletContext.Ipv4CidrBlock;
            }
            if (cmdletContext.Ipv4NetmaskLength != null)
            {
                request.Ipv4NetmaskLength = cmdletContext.Ipv4NetmaskLength.Value;
            }
            if (cmdletContext.Ipv6CidrBlock != null)
            {
                request.Ipv6CidrBlock = cmdletContext.Ipv6CidrBlock;
            }
            if (cmdletContext.Ipv6NetmaskLength != null)
            {
                request.Ipv6NetmaskLength = cmdletContext.Ipv6NetmaskLength.Value;
            }
            if (cmdletContext.Type != null)
            {
                request.Types = cmdletContext.Type;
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
        
        private Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse CallAWSServiceOperation(IAmazonEC2 client, Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Compute Cloud", "CreateVirtualEdgeNetworkGatewayAllowedAdvertisement");
            try
            {
                return client.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String IpamPoolId { get; set; }
            public System.String Ipv4CidrBlock { get; set; }
            public System.Int32? Ipv4NetmaskLength { get; set; }
            public System.String Ipv6CidrBlock { get; set; }
            public System.Int32? Ipv6NetmaskLength { get; set; }
            public List<System.String> Type { get; set; }
            public System.String VirtualEdgeNetworkGatewayId { get; set; }
            public System.Func<Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayAllowedAdvertisementResponse, NewEC2VirtualEdgeNetworkGatewayAllowedAdvertisementCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.VirtualEdgeNetworkGatewayAllowedAdvertisement;
        }
        
    }
}
