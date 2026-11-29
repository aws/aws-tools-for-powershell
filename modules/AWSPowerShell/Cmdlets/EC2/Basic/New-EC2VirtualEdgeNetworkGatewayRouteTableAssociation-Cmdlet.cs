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
    /// Associates a virtual edge network gateway route table with a secondary subnet.
    /// 
    ///  
    /// <para>
    /// The secondary subnet must be in the same secondary network as the route table. The
    /// address family of the route table must match the address family of the secondary subnet
    /// CIDR block.
    /// </para>
    /// </summary>
    [Cmdlet("New", "EC2VirtualEdgeNetworkGatewayRouteTableAssociation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.EC2.Model.VirtualEdgeNetworkGatewayRouteTableAssociation")]
    [AWSCmdlet("Calls the Amazon Elastic Compute Cloud CreateVirtualEdgeNetworkGatewayRouteTableAssociation API operation.", Operation = new[] {"CreateVirtualEdgeNetworkGatewayRouteTableAssociation"}, SelectReturnType = typeof(Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse))]
    [AWSCmdletOutput("Amazon.EC2.Model.VirtualEdgeNetworkGatewayRouteTableAssociation or Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse",
        "This cmdlet returns an Amazon.EC2.Model.VirtualEdgeNetworkGatewayRouteTableAssociation object.",
        "The service call response (type Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewEC2VirtualEdgeNetworkGatewayRouteTableAssociationCmdlet : AmazonEC2ClientCmdlet, IExecutor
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
        
        #region Parameter BgpOptions_RouteFilter_MaxPrefixLength
        /// <summary>
        /// <para>
        /// <para>The maximum prefix length of routes that route server peers can advertise. Routes
        /// that are more specific are filtered out of the forwarding information base (FIB).
        /// For IPv4 route tables, the value must be between 12 and 28. For IPv6 route tables,
        /// the value must be between 44 and 64. If you don't specify a value, no maximum prefix
        /// length applies.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? BgpOptions_RouteFilter_MaxPrefixLength { get; set; }
        #endregion
        
        #region Parameter BgpOptions_RoutePropagationEnabled
        /// <summary>
        /// <para>
        /// <para>Indicates whether to propagate routes that route server peers advertise to the forwarding
        /// information base (FIB). If <c>false</c>, route server peers can establish BGP sessions
        /// and their routes are added to the routing information base (RIB), but the routes are
        /// filtered out of the FIB. The default is <c>true</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? BgpOptions_RoutePropagationEnabled { get; set; }
        #endregion
        
        #region Parameter SecondarySubnetId
        /// <summary>
        /// <para>
        /// <para>The ID of the secondary subnet.</para>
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
        /// <para>The tags to assign to the virtual edge network gateway route table association.</para><para />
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
        
        #region Parameter VirtualEdgeNetworkGatewayRouteTableId
        /// <summary>
        /// <para>
        /// <para>The ID of the virtual edge network gateway route table.</para>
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
        public System.String VirtualEdgeNetworkGatewayRouteTableId { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'VirtualEdgeNetworkGatewayRouteTableAssociation'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse).
        /// Specifying the name of a property of type Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "VirtualEdgeNetworkGatewayRouteTableAssociation";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-EC2VirtualEdgeNetworkGatewayRouteTableAssociation (CreateVirtualEdgeNetworkGatewayRouteTableAssociation)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse, NewEC2VirtualEdgeNetworkGatewayRouteTableAssociationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BgpOptions_RouteFilter_MaxPrefixLength = this.BgpOptions_RouteFilter_MaxPrefixLength;
            context.BgpOptions_RoutePropagationEnabled = this.BgpOptions_RoutePropagationEnabled;
            context.ClientToken = this.ClientToken;
            context.DryRun = this.DryRun;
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
            context.VirtualEdgeNetworkGatewayRouteTableId = this.VirtualEdgeNetworkGatewayRouteTableId;
            #if MODULAR
            if (this.VirtualEdgeNetworkGatewayRouteTableId == null && ParameterWasBound(nameof(this.VirtualEdgeNetworkGatewayRouteTableId)))
            {
                WriteWarning("You are passing $null as a value for parameter VirtualEdgeNetworkGatewayRouteTableId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationRequest();
            
            
             // populate BgpOptions
            var requestBgpOptionsIsNull = true;
            request.BgpOptions = new Amazon.EC2.Model.VirtualEdgeNetworkGatewayRouteTableAssociationBgpOptionsRequest();
            System.Boolean? requestBgpOptions_bgpOptions_RoutePropagationEnabled = null;
            if (cmdletContext.BgpOptions_RoutePropagationEnabled != null)
            {
                requestBgpOptions_bgpOptions_RoutePropagationEnabled = cmdletContext.BgpOptions_RoutePropagationEnabled.Value;
            }
            if (requestBgpOptions_bgpOptions_RoutePropagationEnabled != null)
            {
                request.BgpOptions.RoutePropagationEnabled = requestBgpOptions_bgpOptions_RoutePropagationEnabled.Value;
                requestBgpOptionsIsNull = false;
            }
            Amazon.EC2.Model.VirtualEdgeNetworkGatewayRouteTableAssociationRouteFilterRequest requestBgpOptions_bgpOptions_RouteFilter = null;
            
             // populate RouteFilter
            var requestBgpOptions_bgpOptions_RouteFilterIsNull = true;
            requestBgpOptions_bgpOptions_RouteFilter = new Amazon.EC2.Model.VirtualEdgeNetworkGatewayRouteTableAssociationRouteFilterRequest();
            System.Int32? requestBgpOptions_bgpOptions_RouteFilter_bgpOptions_RouteFilter_MaxPrefixLength = null;
            if (cmdletContext.BgpOptions_RouteFilter_MaxPrefixLength != null)
            {
                requestBgpOptions_bgpOptions_RouteFilter_bgpOptions_RouteFilter_MaxPrefixLength = cmdletContext.BgpOptions_RouteFilter_MaxPrefixLength.Value;
            }
            if (requestBgpOptions_bgpOptions_RouteFilter_bgpOptions_RouteFilter_MaxPrefixLength != null)
            {
                requestBgpOptions_bgpOptions_RouteFilter.MaxPrefixLength = requestBgpOptions_bgpOptions_RouteFilter_bgpOptions_RouteFilter_MaxPrefixLength.Value;
                requestBgpOptions_bgpOptions_RouteFilterIsNull = false;
            }
             // determine if requestBgpOptions_bgpOptions_RouteFilter should be set to null
            if (requestBgpOptions_bgpOptions_RouteFilterIsNull)
            {
                requestBgpOptions_bgpOptions_RouteFilter = null;
            }
            if (requestBgpOptions_bgpOptions_RouteFilter != null)
            {
                request.BgpOptions.RouteFilter = requestBgpOptions_bgpOptions_RouteFilter;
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
            if (cmdletContext.SecondarySubnetId != null)
            {
                request.SecondarySubnetId = cmdletContext.SecondarySubnetId;
            }
            if (cmdletContext.TagSpecification != null)
            {
                request.TagSpecifications = cmdletContext.TagSpecification;
            }
            if (cmdletContext.VirtualEdgeNetworkGatewayRouteTableId != null)
            {
                request.VirtualEdgeNetworkGatewayRouteTableId = cmdletContext.VirtualEdgeNetworkGatewayRouteTableId;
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
        
        private Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse CallAWSServiceOperation(IAmazonEC2 client, Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Compute Cloud", "CreateVirtualEdgeNetworkGatewayRouteTableAssociation");
            try
            {
                return client.CreateVirtualEdgeNetworkGatewayRouteTableAssociationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Int32? BgpOptions_RouteFilter_MaxPrefixLength { get; set; }
            public System.Boolean? BgpOptions_RoutePropagationEnabled { get; set; }
            public System.String ClientToken { get; set; }
            public System.Boolean? DryRun { get; set; }
            public System.String SecondarySubnetId { get; set; }
            public List<Amazon.EC2.Model.TagSpecification> TagSpecification { get; set; }
            public System.String VirtualEdgeNetworkGatewayRouteTableId { get; set; }
            public System.Func<Amazon.EC2.Model.CreateVirtualEdgeNetworkGatewayRouteTableAssociationResponse, NewEC2VirtualEdgeNetworkGatewayRouteTableAssociationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.VirtualEdgeNetworkGatewayRouteTableAssociation;
        }
        
    }
}
