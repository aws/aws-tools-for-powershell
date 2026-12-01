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
    /// Initiates a failover for a single Multi-Availability Zone (Multi-AZ) EBS volume, or
    /// fails over all Multi-AZ volumes that are attached to an instance and have their active
    /// replica in the instance's Availability Zone. During a failover, EBS promotes the standby
    /// replica to the active replica. After the failover, the volume's active and standby
    /// Availability Zones are swapped.
    /// 
    ///  
    /// <para>
    /// Specify either a <c>VolumeId</c> or an <c>InstanceId</c>:
    /// </para><ul><li><para><c>VolumeId</c>: Fails over the specified volume.
    /// </para></li><li><para><c>InstanceId</c>: Fails over all Multi-AZ volumes that are attached to the instance
    /// and have their active replica in the instance's Availability Zone. The following attached
    /// volumes are not failed over:
    /// </para><ul><li><para>
    /// Volumes that are not Multi-AZ volumes.
    /// </para></li><li><para>
    /// Multi-AZ volumes whose standby replica is in the instance's Availability Zone.
    /// </para></li></ul><para>
    /// When you specify <c>InstanceId</c>, all of the volumes fail over together, and the
    /// failover is crash-consistent across all of the volumes. The failover is atomic: either
    /// all of the volumes fail over, or none of them do.
    /// </para></li></ul>
    /// </summary>
    [Cmdlet("Switch", "EC2Volume", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.EC2.Model.VolumeFailoverInfo")]
    [AWSCmdlet("Calls the Amazon Elastic Compute Cloud FailoverVolumes API operation.", Operation = new[] {"FailoverVolumes"}, SelectReturnType = typeof(Amazon.EC2.Model.FailoverVolumesResponse))]
    [AWSCmdletOutput("Amazon.EC2.Model.VolumeFailoverInfo or Amazon.EC2.Model.FailoverVolumesResponse",
        "This cmdlet returns a collection of Amazon.EC2.Model.VolumeFailoverInfo objects.",
        "The service call response (type Amazon.EC2.Model.FailoverVolumesResponse) can be returned by specifying '-Select *'."
    )]
    public partial class SwitchEC2VolumeCmdlet : AmazonEC2ClientCmdlet, IExecutor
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
        
        #region Parameter InstanceId
        /// <summary>
        /// <para>
        /// <para>The ID of the instance. The instance must be in the Availability Zone specified by
        /// <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>. EBS
        /// fails over all Multi-AZ volumes that are attached to the instance and have their active
        /// replica in the specified Availability Zone.</para><para>Either <c>VolumeId</c> or <c>InstanceId</c> must be specified, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        public System.String InstanceId { get; set; }
        #endregion
        
        #region Parameter SourceActiveAvailabilityZone
        /// <summary>
        /// <para>
        /// <para>The name of the Availability Zone that the volume's active replica is in, or that
        /// the instance is in. For example, <c>us-east-1a</c>.</para><para>Either <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>
        /// must be specified, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceActiveAvailabilityZone { get; set; }
        #endregion
        
        #region Parameter SourceActiveAvailabilityZoneId
        /// <summary>
        /// <para>
        /// <para>The ID of the Availability Zone that the volume's active replica is in, or that the
        /// instance is in. For example, <c>use1-az1</c>.</para><para>Either <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>
        /// must be specified, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceActiveAvailabilityZoneId { get; set; }
        #endregion
        
        #region Parameter VolumeId
        /// <summary>
        /// <para>
        /// <para>The ID of the Multi-AZ volume to fail over. The Multi-AZ volume's active replica must
        /// be in the Availability Zone specified by <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>.</para><para>Either <c>VolumeId</c> or <c>InstanceId</c> must be specified, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VolumeId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'VolumeFailovers'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.EC2.Model.FailoverVolumesResponse).
        /// Specifying the name of a property of type Amazon.EC2.Model.FailoverVolumesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "VolumeFailovers";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Switch-EC2Volume (FailoverVolumes)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.EC2.Model.FailoverVolumesResponse, SwitchEC2VolumeCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DryRun = this.DryRun;
            context.InstanceId = this.InstanceId;
            context.SourceActiveAvailabilityZone = this.SourceActiveAvailabilityZone;
            context.SourceActiveAvailabilityZoneId = this.SourceActiveAvailabilityZoneId;
            context.VolumeId = this.VolumeId;
            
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
            var request = new Amazon.EC2.Model.FailoverVolumesRequest();
            
            if (cmdletContext.DryRun != null)
            {
                request.DryRun = cmdletContext.DryRun.Value;
            }
            if (cmdletContext.InstanceId != null)
            {
                request.InstanceId = cmdletContext.InstanceId;
            }
            if (cmdletContext.SourceActiveAvailabilityZone != null)
            {
                request.SourceActiveAvailabilityZone = cmdletContext.SourceActiveAvailabilityZone;
            }
            if (cmdletContext.SourceActiveAvailabilityZoneId != null)
            {
                request.SourceActiveAvailabilityZoneId = cmdletContext.SourceActiveAvailabilityZoneId;
            }
            if (cmdletContext.VolumeId != null)
            {
                request.VolumeId = cmdletContext.VolumeId;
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
        
        private Amazon.EC2.Model.FailoverVolumesResponse CallAWSServiceOperation(IAmazonEC2 client, Amazon.EC2.Model.FailoverVolumesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Compute Cloud", "FailoverVolumes");
            try
            {
                return client.FailoverVolumesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String InstanceId { get; set; }
            public System.String SourceActiveAvailabilityZone { get; set; }
            public System.String SourceActiveAvailabilityZoneId { get; set; }
            public System.String VolumeId { get; set; }
            public System.Func<Amazon.EC2.Model.FailoverVolumesResponse, SwitchEC2VolumeCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.VolumeFailovers;
        }
        
    }
}
