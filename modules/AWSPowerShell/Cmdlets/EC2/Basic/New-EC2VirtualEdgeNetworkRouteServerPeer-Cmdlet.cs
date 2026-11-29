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
    /// Creates a virtual edge network route server peer in a secondary subnet.
    /// 
    ///  
    /// <para>
    /// A route server peer authorizes Border Gateway Protocol (BGP) sessions between a route
    /// server endpoint and your instances that run a BGP daemon in the secondary subnet.
    /// </para><para>
    /// Each secondary subnet has two route server endpoints, <c>endpoint-1</c> and <c>endpoint-2</c>.
    /// Each route server peer connects to one endpoint, so for redundancy, create a route
    /// server peer for each endpoint with the same settings.
    /// </para>
    /// </summary>
    [Cmdlet("New", "EC2VirtualEdgeNetworkRouteServerPeer", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.EC2.Model.VirtualEdgeNetworkRouteServerPeer")]
    [AWSCmdlet("Calls the Amazon Elastic Compute Cloud CreateVirtualEdgeNetworkRouteServerPeer API operation.", Operation = new[] {"CreateVirtualEdgeNetworkRouteServerPeer"}, SelectReturnType = typeof(Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse))]
    [AWSCmdletOutput("Amazon.EC2.Model.VirtualEdgeNetworkRouteServerPeer or Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse",
        "This cmdlet returns an Amazon.EC2.Model.VirtualEdgeNetworkRouteServerPeer object.",
        "The service call response (type Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewEC2VirtualEdgeNetworkRouteServerPeerCmdlet : AmazonEC2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AmazonSideAsn
        /// <summary>
        /// <para>
        /// <para>The autonomous system number (ASN) for the Amazon side of the BGP session. The ASN
        /// must be a private ASN in the range 64512-65534 or 4200000000-4294967294.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Int64? AmazonSideAsn { get; set; }
        #endregion
        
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
        
        #region Parameter BgpOptions_BfdConfiguration_Duration
        /// <summary>
        /// <para>
        /// <para>The minimum interval, in milliseconds, between BFD control packets. Valid values are
        /// from 100 to 30000. The default is 100.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? BgpOptions_BfdConfiguration_Duration { get; set; }
        #endregion
        
        #region Parameter Ipv4PeerAddressRange
        /// <summary>
        /// <para>
        /// <para>The IPv4 CIDR block of the instance IP addresses that are authorized to establish
        /// BGP sessions with the route server endpoint. Specify <c>Ipv4PeerAddressRange</c> for
        /// an IPv4 secondary subnet or <c>Ipv6PeerAddressRange</c> for an IPv6 secondary subnet,
        /// but not both. The range must be within the CIDR block of the secondary subnet and
        /// must not include the subnet's reserved IP addresses. It must not overlap the peer
        /// address range of another route server peer on the same route server endpoint. Route
        /// server peers on different endpoints can use the same range, which is the expected
        /// configuration for a redundant pair.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv4PeerAddressRange { get; set; }
        #endregion
        
        #region Parameter Ipv6PeerAddressRange
        /// <summary>
        /// <para>
        /// <para>The IPv6 CIDR block of the instance IP addresses that are authorized to establish
        /// BGP sessions with the route server endpoint. Specify <c>Ipv4PeerAddressRange</c> for
        /// an IPv4 secondary subnet or <c>Ipv6PeerAddressRange</c> for an IPv6 secondary subnet,
        /// but not both. The range must be within the CIDR block of the secondary subnet and
        /// must not include the subnet's reserved IP addresses. It must not overlap the peer
        /// address range of another route server peer on the same route server endpoint. Route
        /// server peers on different endpoints can use the same range, which is the expected
        /// configuration for a redundant pair.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv6PeerAddressRange { get; set; }
        #endregion
        
        #region Parameter BgpOptions_BfdConfiguration_Multiplier
        /// <summary>
        /// <para>
        /// <para>The number of consecutive BFD control packets that can be missed before the peer is
        /// considered unavailable. Valid values are from 3 to 10. The default is 3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? BgpOptions_BfdConfiguration_Multiplier { get; set; }
        #endregion
        
        #region Parameter BgpOptions_PeerAsn
        /// <summary>
        /// <para>
        /// <para>The autonomous system number (ASN) of the peer. The ASN must be a private ASN in the
        /// range 64512-65534 or 4200000000-4294967294.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Int64? BgpOptions_PeerAsn { get; set; }
        #endregion
        
        #region Parameter BgpOptions_PeerLivenessDetection
        /// <summary>
        /// <para>
        /// <para>The method used to detect whether the peer is available. The default is <c>bgp-keepalive</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.EC2.VirtualEdgeNetworkRouteServerPeerLivenessDetection")]
        public Amazon.EC2.VirtualEdgeNetworkRouteServerPeerLivenessDetection BgpOptions_PeerLivenessDetection { get; set; }
        #endregion
        
        #region Parameter RouteServerEndpoint
        /// <summary>
        /// <para>
        /// <para>The route server endpoint in the secondary subnet to peer with. Each route server
        /// peer connects to one endpoint, and each endpoint is an independent BGP speaker.</para><para>For redundancy, create a route server peer for each endpoint, with the same peer address
        /// range, ASNs, and BGP options. If you create a peer for only one endpoint, BGP sessions
        /// to the other endpoint don't come up and you have no route server redundancy.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.EC2.VirtualEdgeNetworkRouteServerPeerEndpoint")]
        public Amazon.EC2.VirtualEdgeNetworkRouteServerPeerEndpoint RouteServerEndpoint { get; set; }
        #endregion
        
        #region Parameter SecondarySubnetId
        /// <summary>
        /// <para>
        /// <para>The ID of the secondary subnet in which to create the route server peer.</para>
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
        public System.String SecondarySubnetId { get; set; }
        #endregion
        
        #region Parameter TagSpecification
        /// <summary>
        /// <para>
        /// <para>The tags to assign to the route server peer.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TagSpecifications")]
        public Amazon.EC2.Model.TagSpecification[] TagSpecification { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>Unique, case-sensitive identifier that you provide to ensure the idempotency of the
        /// request. For more information, see <a href="https://docs.aws.amazon.com/ec2/latest/devguide/ec2-api-idempotency.html">Ensure
        /// Idempotency</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'VirtualEdgeNetworkRouteServerPeer'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse).
        /// Specifying the name of a property of type Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "VirtualEdgeNetworkRouteServerPeer";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-EC2VirtualEdgeNetworkRouteServerPeer (CreateVirtualEdgeNetworkRouteServerPeer)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse, NewEC2VirtualEdgeNetworkRouteServerPeerCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AmazonSideAsn = this.AmazonSideAsn;
            #if MODULAR
            if (this.AmazonSideAsn == null && ParameterWasBound(nameof(this.AmazonSideAsn)))
            {
                WriteWarning("You are passing $null as a value for parameter AmazonSideAsn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.BgpOptions_BfdConfiguration_Duration = this.BgpOptions_BfdConfiguration_Duration;
            context.BgpOptions_BfdConfiguration_Multiplier = this.BgpOptions_BfdConfiguration_Multiplier;
            context.BgpOptions_PeerAsn = this.BgpOptions_PeerAsn;
            #if MODULAR
            if (this.BgpOptions_PeerAsn == null && ParameterWasBound(nameof(this.BgpOptions_PeerAsn)))
            {
                WriteWarning("You are passing $null as a value for parameter BgpOptions_PeerAsn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.BgpOptions_PeerLivenessDetection = this.BgpOptions_PeerLivenessDetection;
            context.ClientToken = this.ClientToken;
            context.DryRun = this.DryRun;
            context.Ipv4PeerAddressRange = this.Ipv4PeerAddressRange;
            context.Ipv6PeerAddressRange = this.Ipv6PeerAddressRange;
            context.RouteServerEndpoint = this.RouteServerEndpoint;
            context.SecondarySubnetId = this.SecondarySubnetId;
            #if MODULAR
            if (this.SecondarySubnetId == null && ParameterWasBound(nameof(this.SecondarySubnetId)))
            {
                WriteWarning("You are passing $null as a value for parameter SecondarySubnetId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.TagSpecification != null)
            {
                context.TagSpecification = new List<Amazon.EC2.Model.TagSpecification>(this.TagSpecification);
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
            // create request
            var request = new Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerRequest();
            
            if (cmdletContext.AmazonSideAsn != null)
            {
                request.AmazonSideAsn = cmdletContext.AmazonSideAsn.Value;
            }
            
             // populate BgpOptions
            var requestBgpOptionsIsNull = true;
            request.BgpOptions = new Amazon.EC2.Model.VirtualEdgeNetworkRouteServerPeerBgpOptionsRequest();
            System.Int64? requestBgpOptions_bgpOptions_PeerAsn = null;
            if (cmdletContext.BgpOptions_PeerAsn != null)
            {
                requestBgpOptions_bgpOptions_PeerAsn = cmdletContext.BgpOptions_PeerAsn.Value;
            }
            if (requestBgpOptions_bgpOptions_PeerAsn != null)
            {
                request.BgpOptions.PeerAsn = requestBgpOptions_bgpOptions_PeerAsn.Value;
                requestBgpOptionsIsNull = false;
            }
            Amazon.EC2.VirtualEdgeNetworkRouteServerPeerLivenessDetection requestBgpOptions_bgpOptions_PeerLivenessDetection = null;
            if (cmdletContext.BgpOptions_PeerLivenessDetection != null)
            {
                requestBgpOptions_bgpOptions_PeerLivenessDetection = cmdletContext.BgpOptions_PeerLivenessDetection;
            }
            if (requestBgpOptions_bgpOptions_PeerLivenessDetection != null)
            {
                request.BgpOptions.PeerLivenessDetection = requestBgpOptions_bgpOptions_PeerLivenessDetection;
                requestBgpOptionsIsNull = false;
            }
            Amazon.EC2.Model.VirtualEdgeNetworkRouteServerPeerBfdConfigurationRequest requestBgpOptions_bgpOptions_BfdConfiguration = null;
            
             // populate BfdConfiguration
            var requestBgpOptions_bgpOptions_BfdConfigurationIsNull = true;
            requestBgpOptions_bgpOptions_BfdConfiguration = new Amazon.EC2.Model.VirtualEdgeNetworkRouteServerPeerBfdConfigurationRequest();
            System.Int32? requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Duration = null;
            if (cmdletContext.BgpOptions_BfdConfiguration_Duration != null)
            {
                requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Duration = cmdletContext.BgpOptions_BfdConfiguration_Duration.Value;
            }
            if (requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Duration != null)
            {
                requestBgpOptions_bgpOptions_BfdConfiguration.Duration = requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Duration.Value;
                requestBgpOptions_bgpOptions_BfdConfigurationIsNull = false;
            }
            System.Int32? requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Multiplier = null;
            if (cmdletContext.BgpOptions_BfdConfiguration_Multiplier != null)
            {
                requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Multiplier = cmdletContext.BgpOptions_BfdConfiguration_Multiplier.Value;
            }
            if (requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Multiplier != null)
            {
                requestBgpOptions_bgpOptions_BfdConfiguration.Multiplier = requestBgpOptions_bgpOptions_BfdConfiguration_bgpOptions_BfdConfiguration_Multiplier.Value;
                requestBgpOptions_bgpOptions_BfdConfigurationIsNull = false;
            }
             // determine if requestBgpOptions_bgpOptions_BfdConfiguration should be set to null
            if (requestBgpOptions_bgpOptions_BfdConfigurationIsNull)
            {
                requestBgpOptions_bgpOptions_BfdConfiguration = null;
            }
            if (requestBgpOptions_bgpOptions_BfdConfiguration != null)
            {
                request.BgpOptions.BfdConfiguration = requestBgpOptions_bgpOptions_BfdConfiguration;
                requestBgpOptionsIsNull = false;
            }
             // determine if request.BgpOptions should be set to null
            if (requestBgpOptionsIsNull)
            {
                request.BgpOptions = null;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DryRun != null)
            {
                request.DryRun = cmdletContext.DryRun.Value;
            }
            if (cmdletContext.Ipv4PeerAddressRange != null)
            {
                request.Ipv4PeerAddressRange = cmdletContext.Ipv4PeerAddressRange;
            }
            if (cmdletContext.Ipv6PeerAddressRange != null)
            {
                request.Ipv6PeerAddressRange = cmdletContext.Ipv6PeerAddressRange;
            }
            if (cmdletContext.RouteServerEndpoint != null)
            {
                request.RouteServerEndpoint = cmdletContext.RouteServerEndpoint;
            }
            if (cmdletContext.SecondarySubnetId != null)
            {
                request.SecondarySubnetId = cmdletContext.SecondarySubnetId;
            }
            if (cmdletContext.TagSpecification != null)
            {
                request.TagSpecifications = cmdletContext.TagSpecification;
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
        
        private Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse CallAWSServiceOperation(IAmazonEC2 client, Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Compute Cloud", "CreateVirtualEdgeNetworkRouteServerPeer");
            try
            {
                return client.CreateVirtualEdgeNetworkRouteServerPeerAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Int64? AmazonSideAsn { get; set; }
            public System.Int32? BgpOptions_BfdConfiguration_Duration { get; set; }
            public System.Int32? BgpOptions_BfdConfiguration_Multiplier { get; set; }
            public System.Int64? BgpOptions_PeerAsn { get; set; }
            public Amazon.EC2.VirtualEdgeNetworkRouteServerPeerLivenessDetection BgpOptions_PeerLivenessDetection { get; set; }
            public System.String ClientToken { get; set; }
            public System.Boolean? DryRun { get; set; }
            public System.String Ipv4PeerAddressRange { get; set; }
            public System.String Ipv6PeerAddressRange { get; set; }
            public Amazon.EC2.VirtualEdgeNetworkRouteServerPeerEndpoint RouteServerEndpoint { get; set; }
            public System.String SecondarySubnetId { get; set; }
            public List<Amazon.EC2.Model.TagSpecification> TagSpecification { get; set; }
            public System.Func<Amazon.EC2.Model.CreateVirtualEdgeNetworkRouteServerPeerResponse, NewEC2VirtualEdgeNetworkRouteServerPeerCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.VirtualEdgeNetworkRouteServerPeer;
        }
        
    }
}
