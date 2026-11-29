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
using Amazon.ElasticFileSystem;
using Amazon.ElasticFileSystem.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.EFS
{
    /// <summary>
    /// Creates a mount target for a file system. You can then mount the file system on EC2
    /// instances by using the mount target. For more information about mount targets, see
    /// <a href="https://docs.aws.amazon.com/efs/latest/ug/accessing-fs.html">Managing mount
    /// targets</a>. 
    /// 
    ///  
    /// <para>
    /// To create a mount target for an EFS file system, the file system's lifecycle state
    /// must be <c>available</c>. For more information, see <a>DescribeFileSystems</a>.
    /// </para><para>
    /// After creating the mount target, Amazon EFS returns a response that includes a <c>MountTargetId</c>
    /// and an IP address (<c>IpAddress</c> or <c>Ipv6Address</c>). You use this IP address
    /// when mounting the file system in an EC2 instance. You can also use the mount target's
    /// DNS name when mounting the file system. The EC2 instance on which you mount the file
    /// system by using the mount target can resolve the mount target's DNS name to its IP
    /// address. For more information, see <a href="https://docs.aws.amazon.com/efs/latest/ug/how-it-works.html">How
    /// Amazon EFS works</a>. 
    /// </para><para>
    /// Note that you can create mount targets for a file system in only one VPC, and there
    /// can be only one mount target per Availability Zone. For more information, see <a href="https://docs.aws.amazon.com/efs/latest/ug/manage-fs-access-create-delete-mount-targets.html">Creating
    /// mount targets</a>.
    /// </para><para>
    /// If the request satisfies the requirements, Amazon EFS does the following:
    /// </para><ul><li><para>
    /// Creates a new mount target in the specified subnet.
    /// </para></li><li><para>
    /// Creates a new network interface in the subnet with the folowing:
    /// </para><ul><li><para>
    /// The description <c>Mount target <i>fsmt-id</i> for file system <i>fs-id</i></c> where
    /// <c><i>fsmt-id</i></c> is the mount target ID, and <c><i>fs-id</i></c> is the <c>FileSystemId</c>.
    /// </para></li><li><para>
    /// The <c>requesterManaged</c> property of the network interface set to <c>true</c>,
    /// and the <c>requesterId</c> value set to <c>EFS</c>.
    /// </para></li></ul><para>
    /// Each mount target has one corresponding requester-managed EC2 network interface. After
    /// the network interface is created, Amazon EFS sets the <c>NetworkInterfaceId</c> field
    /// in the mount target's description to the network interface ID, and the IP address
    /// to its address. If network interface creation fails, the entire <c>CreateMountTarget</c>
    /// operation fails.
    /// </para></li></ul><note><para>
    /// The <c>CreateMountTarget</c> call returns only after creating the network interface,
    /// but while the mount target state is still <c>creating</c>, you can check the mount
    /// target creation status by calling the <a>DescribeMountTargets</a> operation, which
    /// among other things returns the mount target state.
    /// </para></note><para>
    /// This operation requires permissions for the following action on the file system:
    /// </para><ul><li><para><c>elasticfilesystem:CreateMountTarget</c></para></li></ul><para>
    /// Unless you use the <a href="https://docs.aws.amazon.com/efs/latest/ug/using-service-linked-roles.html">Amazon
    /// EFS service-linked role</a>, which performs these actions on your behalf by default,
    /// this operation also requires permissions for the following Amazon EC2 actions:
    /// </para><ul><li><para><c>ec2:DescribeSubnets</c></para></li><li><para><c>ec2:DescribeNetworkInterfaces</c></para></li><li><para><c>ec2:CreateNetworkInterface</c></para></li></ul>
    /// </summary>
    [Cmdlet("New", "EFSMountTarget", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.ElasticFileSystem.Model.CreateMountTargetResponse")]
    [AWSCmdlet("Calls the Amazon Elastic File System CreateMountTarget API operation.", Operation = new[] {"CreateMountTarget"}, SelectReturnType = typeof(Amazon.ElasticFileSystem.Model.CreateMountTargetResponse))]
    [AWSCmdletOutput("Amazon.ElasticFileSystem.Model.CreateMountTargetResponse",
        "This cmdlet returns an Amazon.ElasticFileSystem.Model.CreateMountTargetResponse object containing multiple properties."
    )]
    public partial class NewEFSMountTargetCmdlet : AmazonElasticFileSystemClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter FileSystemId
        /// <summary>
        /// <para>
        /// <para>The ID of the file system for which to create the mount target.</para>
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
        public System.String FileSystemId { get; set; }
        #endregion
        
        #region Parameter IpAddress
        /// <summary>
        /// <para>
        /// <para>If the <c>IpAddressType</c> for the mount target is IPv4 ( <c>IPV4_ONLY</c> or <c>DUAL_STACK</c>),
        /// then specify the IPv4 address to use. If you do not specify an <c>IpAddress</c>, then
        /// Amazon EFS selects an unused IP address from the subnet specified for <c>SubnetId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IpAddress { get; set; }
        #endregion
        
        #region Parameter IpAddressType
        /// <summary>
        /// <para>
        /// <para>The IP address type for the mount target. The possible values are <c>IPV4_ONLY</c>
        /// (only IPv4 addresses), <c>IPV6_ONLY</c> (only IPv6 addresses), and <c>DUAL_STACK</c>
        /// (dual-stack, both IPv4 and IPv6 addresses). If you don’t specify an <c>IpAddressType</c>,
        /// then <c>IPV4_ONLY</c> is used.</para><note><para>The <c>IPAddressType</c> must match the IP type of the subnet. Additionally, the <c>IPAddressType</c>
        /// parameter overrides the value set as the default IP address for the subnet in the
        /// VPC. For example, if the <c>IPAddressType</c> is <c>IPV4_ONLY</c> and <c>AssignIpv6AddressOnCreation</c>
        /// is <c>true</c>, then IPv4 is used for the mount target. For more information, see
        /// <a href="https://docs.aws.amazon.com/vpc/latest/userguide/subnet-public-ip.html">Modify
        /// the IP addressing attributes of your subnet</a>.</para></note>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.ElasticFileSystem.IpAddressType")]
        public Amazon.ElasticFileSystem.IpAddressType IpAddressType { get; set; }
        #endregion
        
        #region Parameter Ipv6Address
        /// <summary>
        /// <para>
        /// <para>If the <c>IPAddressType</c> for the mount target is IPv6 (<c>IPV6_ONLY</c> or <c>DUAL_STACK</c>),
        /// then specify the IPv6 address to use. If you do not specify an <c>Ipv6Address</c>,
        /// then Amazon EFS selects an unused IP address from the subnet specified for <c>SubnetId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ipv6Address { get; set; }
        #endregion
        
        #region Parameter SecurityGroup
        /// <summary>
        /// <para>
        /// <para>VPC security group IDs, of the form <c>sg-xxxxxxxx</c>. These must be for the same
        /// VPC as the subnet specified. The maximum number of security groups depends on account
        /// quota. For more information, see <a href="https://docs.aws.amazon.com/vpc/latest/userguide/amazon-vpc-limits.html">Amazon
        /// VPC Quotas</a> in the <i>Amazon VPC User Guide</i> (see the <b>Security Groups</b>
        /// table). If you don't specify a security group, then Amazon EFS uses the default security
        /// group for the subnet's VPC.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SecurityGroups")]
        public System.String[] SecurityGroup { get; set; }
        #endregion
        
        #region Parameter SubnetId
        /// <summary>
        /// <para>
        /// <para>The ID of the subnet to add the mount target in. For One Zone file systems, use the
        /// subnet that is associated with the file system's Availability Zone. The subnet type
        /// must be the same type as the <c>IpAddressType</c>.</para>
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
        public System.String SubnetId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.ElasticFileSystem.Model.CreateMountTargetResponse).
        /// Specifying the name of a property of type Amazon.ElasticFileSystem.Model.CreateMountTargetResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.FileSystemId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-EFSMountTarget (CreateMountTarget)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.ElasticFileSystem.Model.CreateMountTargetResponse, NewEFSMountTargetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.FileSystemId = this.FileSystemId;
            #if MODULAR
            if (this.FileSystemId == null && ParameterWasBound(nameof(this.FileSystemId)))
            {
                WriteWarning("You are passing $null as a value for parameter FileSystemId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.IpAddress = this.IpAddress;
            context.IpAddressType = this.IpAddressType;
            context.Ipv6Address = this.Ipv6Address;
            if (this.SecurityGroup != null)
            {
                context.SecurityGroup = new List<System.String>(this.SecurityGroup);
            }
            context.SubnetId = this.SubnetId;
            #if MODULAR
            if (this.SubnetId == null && ParameterWasBound(nameof(this.SubnetId)))
            {
                WriteWarning("You are passing $null as a value for parameter SubnetId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.ElasticFileSystem.Model.CreateMountTargetRequest();
            
            if (cmdletContext.FileSystemId != null)
            {
                request.FileSystemId = cmdletContext.FileSystemId;
            }
            if (cmdletContext.IpAddress != null)
            {
                request.IpAddress = cmdletContext.IpAddress;
            }
            if (cmdletContext.IpAddressType != null)
            {
                request.IpAddressType = cmdletContext.IpAddressType;
            }
            if (cmdletContext.Ipv6Address != null)
            {
                request.Ipv6Address = cmdletContext.Ipv6Address;
            }
            if (cmdletContext.SecurityGroup != null)
            {
                request.SecurityGroups = cmdletContext.SecurityGroup;
            }
            if (cmdletContext.SubnetId != null)
            {
                request.SubnetId = cmdletContext.SubnetId;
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
        
        private Amazon.ElasticFileSystem.Model.CreateMountTargetResponse CallAWSServiceOperation(IAmazonElasticFileSystem client, Amazon.ElasticFileSystem.Model.CreateMountTargetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic File System", "CreateMountTarget");
            try
            {
                return client.CreateMountTargetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String FileSystemId { get; set; }
            public System.String IpAddress { get; set; }
            public Amazon.ElasticFileSystem.IpAddressType IpAddressType { get; set; }
            public System.String Ipv6Address { get; set; }
            public List<System.String> SecurityGroup { get; set; }
            public System.String SubnetId { get; set; }
            public System.Func<Amazon.ElasticFileSystem.Model.CreateMountTargetResponse, NewEFSMountTargetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
