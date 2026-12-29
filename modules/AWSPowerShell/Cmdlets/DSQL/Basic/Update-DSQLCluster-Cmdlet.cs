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
using Amazon.DSQL;
using Amazon.DSQL.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.DSQL
{
    /// <summary>
    /// With the <i>UpdateCluster</i> API, you can modify both single-Region and multi-Region
    /// cluster configurations. Use the <i>multiRegionProperties</i> parameter to set the
    /// peer clusters of a multi-Region cluster. For a cluster that has a witness Region,
    /// you can also set the witness Region. Use the <i>versions</i> parameter to start and
    /// manage a major version upgrade.
    /// 
    ///  <note><para><i>UpdateCluster</i> accepts <i>multiRegionProperties</i> when a multi-Region cluster
    /// is in the <c>PENDING_SETUP</c> state. After peering completes, <i>UpdateCluster</i>
    /// rejects any request that includes <i>multiRegionProperties</i>. To use a different
    /// witness Region or peer clusters, create a new multi-Region cluster.
    /// </para><para>
    /// Note that updating multi-Region clusters requires additional IAM permissions beyond
    /// those needed for standard cluster updates, as detailed in the Permissions section.
    /// </para></note><para><b>Required permissions</b></para><dl><dt>dsql:UpdateCluster</dt><dd><para>
    /// Permission to update a DSQL cluster.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para></dd></dl><dl><dt>dsql:UpdateClusterRecoveryConfiguration</dt><dd><para>
    /// With this permission, you can set the cluster's recovery period. You need this permission
    /// when you specify <c>recoveryPeriodInDays</c>.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para></dd></dl><dl><dt>dsql:UpdateClusterVersions</dt><dd><para>
    /// To specify <c>versions</c> in <i>UpdateCluster</i>, you must have the <c>dsql:UpdateClusterVersions</c>
    /// permission. You specify <c>versions</c> to start and manage a major version upgrade
    /// of the cluster.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para></dd></dl><dl><dt>dsql:PutMultiRegionProperties</dt><dd><para>
    /// Permission to configure multi-Region properties for a cluster.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para></dd></dl><dl><dt>dsql:GetCluster</dt><dd><para>
    /// Permission to retrieve cluster information.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para></dd><dt>dsql:AddPeerCluster</dt><dd><para>
    /// Permission to add peer clusters.
    /// </para><para>
    /// Resources:
    /// </para><ul><li><para>
    /// Local cluster: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para></li><li><para>
    /// Each peer cluster: exact ARN of each specified peer cluster
    /// </para></li></ul></dd><dt>dsql:RemovePeerCluster</dt><dd><para>
    /// Permission to remove peer clusters. When you list peer clusters in <c>multiRegionProperties.clusters</c>,
    /// you need this permission for each current peer cluster that your list omits.
    /// </para><para>
    /// Resources:
    /// </para><ul><li><para>
    /// Each removed peer cluster: exact ARN of each removed peer cluster, in its own Region
    /// </para></li></ul></dd></dl><dl><dt>dsql:PutWitnessRegion</dt><dd><para>
    /// Permission to set a witness Region.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:<i>region</i>:<i>account-id</i>:cluster/<i>cluster-id</i></c></para><para>
    /// Condition Keys: dsql:WitnessRegion (matching the specified witness Region)
    /// </para><para><b>This permission is checked both in the cluster Region and in the witness Region.</b></para></dd></dl><important><ul><li><para>
    /// The witness Region specified in <c>multiRegionProperties.witnessRegion</c> cannot
    /// be the same as the cluster's Region.
    /// </para></li><li><para>
    /// When you list peer clusters in <c>multiRegionProperties.clusters</c>, you need <c>dsql:AddPeerCluster</c>
    /// for every peer cluster in your request. You need <c>dsql:RemovePeerCluster</c> only
    /// for the peer clusters that the update removes.
    /// </para></li></ul></important>
    /// </summary>
    [Cmdlet("Update", "DSQLCluster", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.DSQL.Model.UpdateClusterResponse")]
    [AWSCmdlet("Calls the Amazon Aurora DSQL UpdateCluster API operation.", Operation = new[] {"UpdateCluster"}, SelectReturnType = typeof(Amazon.DSQL.Model.UpdateClusterResponse))]
    [AWSCmdletOutput("Amazon.DSQL.Model.UpdateClusterResponse",
        "This cmdlet returns an Amazon.DSQL.Model.UpdateClusterResponse object containing multiple properties."
    )]
    public partial class UpdateDSQLClusterCmdlet : AmazonDSQLClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter MultiRegionProperties_Cluster
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Names (ARNs) of the clusters in the multi-Region cluster, one
        /// cluster per Amazon Web Services Region. In a request, specify the ARNs of the peer
        /// clusters. <i>GetCluster</i> returns the ARNs of all the clusters in the multi-Region
        /// cluster, including the cluster that you requested.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MultiRegionProperties_Clusters")]
        public System.String[] MultiRegionProperties_Cluster { get; set; }
        #endregion
        
        #region Parameter DeletionProtectionEnabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether to enable deletion protection in your cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? DeletionProtectionEnabled { get; set; }
        #endregion
        
        #region Parameter Identifier
        /// <summary>
        /// <para>
        /// <para>The ID of the cluster you want to update.</para>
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
        public System.String Identifier { get; set; }
        #endregion
        
        #region Parameter KmsEncryptionKey
        /// <summary>
        /// <para>
        /// <para>The KMS key that encrypts and protects the data on your cluster. You can specify the
        /// ARN, ID, or alias of an existing key or have Amazon Web Services create a default
        /// key for you.</para><para>To switch to the key owned by Amazon Web Services, specify the reserved value <c>AWS_OWNED_KMS_KEY</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsEncryptionKey { get; set; }
        #endregion
        
        #region Parameter MetricGroup
        /// <summary>
        /// <para>
        /// <para>The complete set of metric groups to enable for advanced monitoring on the cluster.
        /// This list replaces the current set, so any metric group that you don't include is
        /// disabled. To disable all metric groups, specify an empty list (<c>[]</c>). If you
        /// omit this parameter, the current setting doesn't change.</para><para>To view the metric groups enabled on a cluster, use <i>GetCluster</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MetricGroups")]
        public Amazon.DSQL.Model.MetricGroupRequest[] MetricGroup { get; set; }
        #endregion
        
        #region Parameter MultiRegionProperties_MultiRegionEnabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether to create the cluster as part of a multi-Region cluster. To create
        /// a multi-Region cluster that has three peer Regions and no witness Region, set this
        /// property to <c>true</c> and omit <c>witnessRegion</c>. The cluster stays in the <c>PENDING_SETUP</c>
        /// state until you peer it with the other clusters by using <i>UpdateCluster</i>. For
        /// the steps, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/multi-region-aws-cli.html#creating-three-region-clusters">Create
        /// a three-Region cluster</a> in the <i>Aurora DSQL User Guide</i>.</para><para>Specify this property only in requests. <i>GetCluster</i> doesn't return <c>multiRegionEnabled</c>.</para><para>Aurora DSQL rejects the request in the following cases:</para><ul><li><para>You provide <c>multiRegionProperties</c> without <c>multiRegionEnabled</c>, a <c>witnessRegion</c>,
        /// or <c>clusters</c>. To create a single-Region cluster, omit <c>multiRegionProperties</c>.</para></li><li><para>In <i>CreateCluster</i>, you set <c>multiRegionEnabled</c> to <c>false</c> and also
        /// provide a <c>witnessRegion</c> or a non-empty <c>clusters</c> list.</para></li><li><para>In <i>UpdateCluster</i>, you set <c>multiRegionEnabled</c> to <c>false</c>.</para></li></ul><para>Removing <c>multiRegionProperties</c> doesn't change a multi-Region cluster into a
        /// single-Region cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? MultiRegionProperties_MultiRegionEnabled { get; set; }
        #endregion
        
        #region Parameter RecoveryPeriodInDay
        /// <summary>
        /// <para>
        /// <para>The number of days that you can recover the cluster to an earlier point in time. To
        /// opt the cluster out of point-in-time recovery, specify 0. If you omit this parameter,
        /// the recovery period doesn't change.</para><para>You can't specify a value greater than 0 for an ephemeral cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RecoveryPeriodInDays")]
        public System.Int32? RecoveryPeriodInDay { get; set; }
        #endregion
        
        #region Parameter Version
        /// <summary>
        /// <para>
        /// <para>The complete list of major versions for the cluster, with the action for each version.
        /// This list replaces the current list. If you omit this parameter, the versions don't
        /// change.</para><para>You can specify <c>versions</c> only for a cluster that has the <c>version-upgrades</c>
        /// early-access feature. To enable this feature, specify it in <c>earlyAccess</c> when
        /// you create the cluster with <i>CreateCluster</i>. You can't add it later. For more
        /// information, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/ephemeral-clusters.html">Early-access
        /// features and ephemeral clusters in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.</para><para>The list can contain at most two versions. Each version can appear only once, and
        /// exactly one version must have the <c>DEFAULT</c> action. Use this parameter to do
        /// the following:</para><ul><li><para>To start an upgrade, keep the current version as <c>DEFAULT</c> and add the new version
        /// with the <c>ALLOW</c> action. You can't add a new version as <c>DEFAULT</c>.</para></li><li><para>To make the new version the default for new connections, specify <c>DEFAULT</c> for
        /// the new version and <c>ALLOW</c> for the previous version.</para></li><li><para>To retire the previous version, specify <c>DRAIN</c> for it. After the drain is complete,
        /// specify <c>DECOMMISSION</c>. You can't undo <c>DECOMMISSION</c>. After the decommission
        /// is complete, <i>GetCluster</i> continues to return the most recently decommissioned
        /// version, with the <c>DECOMMISSION</c> action and the <c>COMPLETE</c> status.</para></li><li><para>To cancel an upgrade, omit the new version from the list. You can't specify <c>CANCEL</c>.</para></li></ul><para><i>UpdateCluster</i> returns before the change is complete. To view the action and
        /// status of each version, use <i>GetCluster</i>.</para><para>For more information, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/version-upgrade.html">Upgrading
        /// cluster versions in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Versions")]
        public Amazon.DSQL.Model.VersionEntryRequest[] Version { get; set; }
        #endregion
        
        #region Parameter MultiRegionProperties_WitnessRegion
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services Region that serves as the witness region for a multi-Region
        /// cluster. The witness Region helps maintain cluster consistency and quorum.</para><para>This property applies only to a multi-Region cluster that has two peer Regions and
        /// a witness Region. A multi-Region cluster that has three peer Regions has no witness
        /// Region and doesn't include this property.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MultiRegionProperties_WitnessRegion { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. Idempotency ensures that an API request completes only once. With an
        /// idempotent request, if the original request completes successfully. The subsequent
        /// retries with the same client token return the result from the original successful
        /// request and they have no additional effect.</para><para>If you don't specify a client token, the Amazon Web Services SDK automatically generates
        /// one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.DSQL.Model.UpdateClusterResponse).
        /// Specifying the name of a property of type Amazon.DSQL.Model.UpdateClusterResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Identifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-DSQLCluster (UpdateCluster)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.DSQL.Model.UpdateClusterResponse, UpdateDSQLClusterCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.DeletionProtectionEnabled = this.DeletionProtectionEnabled;
            context.Identifier = this.Identifier;
            #if MODULAR
            if (this.Identifier == null && ParameterWasBound(nameof(this.Identifier)))
            {
                WriteWarning("You are passing $null as a value for parameter Identifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.KmsEncryptionKey = this.KmsEncryptionKey;
            if (this.MetricGroup != null)
            {
                context.MetricGroup = new List<Amazon.DSQL.Model.MetricGroupRequest>(this.MetricGroup);
            }
            if (this.MultiRegionProperties_Cluster != null)
            {
                context.MultiRegionProperties_Cluster = new List<System.String>(this.MultiRegionProperties_Cluster);
            }
            context.MultiRegionProperties_MultiRegionEnabled = this.MultiRegionProperties_MultiRegionEnabled;
            context.MultiRegionProperties_WitnessRegion = this.MultiRegionProperties_WitnessRegion;
            context.RecoveryPeriodInDay = this.RecoveryPeriodInDay;
            if (this.Version != null)
            {
                context.Version = new List<Amazon.DSQL.Model.VersionEntryRequest>(this.Version);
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
            var request = new Amazon.DSQL.Model.UpdateClusterRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DeletionProtectionEnabled != null)
            {
                request.DeletionProtectionEnabled = cmdletContext.DeletionProtectionEnabled.Value;
            }
            if (cmdletContext.Identifier != null)
            {
                request.Identifier = cmdletContext.Identifier;
            }
            if (cmdletContext.KmsEncryptionKey != null)
            {
                request.KmsEncryptionKey = cmdletContext.KmsEncryptionKey;
            }
            if (cmdletContext.MetricGroup != null)
            {
                request.MetricGroups = cmdletContext.MetricGroup;
            }
            
             // populate MultiRegionProperties
            var requestMultiRegionPropertiesIsNull = true;
            request.MultiRegionProperties = new Amazon.DSQL.Model.MultiRegionProperties();
            List<System.String> requestMultiRegionProperties_multiRegionProperties_Cluster = null;
            if (cmdletContext.MultiRegionProperties_Cluster != null)
            {
                requestMultiRegionProperties_multiRegionProperties_Cluster = cmdletContext.MultiRegionProperties_Cluster;
            }
            if (requestMultiRegionProperties_multiRegionProperties_Cluster != null)
            {
                request.MultiRegionProperties.Clusters = requestMultiRegionProperties_multiRegionProperties_Cluster;
                requestMultiRegionPropertiesIsNull = false;
            }
            System.Boolean? requestMultiRegionProperties_multiRegionProperties_MultiRegionEnabled = null;
            if (cmdletContext.MultiRegionProperties_MultiRegionEnabled != null)
            {
                requestMultiRegionProperties_multiRegionProperties_MultiRegionEnabled = cmdletContext.MultiRegionProperties_MultiRegionEnabled.Value;
            }
            if (requestMultiRegionProperties_multiRegionProperties_MultiRegionEnabled != null)
            {
                request.MultiRegionProperties.MultiRegionEnabled = requestMultiRegionProperties_multiRegionProperties_MultiRegionEnabled.Value;
                requestMultiRegionPropertiesIsNull = false;
            }
            System.String requestMultiRegionProperties_multiRegionProperties_WitnessRegion = null;
            if (cmdletContext.MultiRegionProperties_WitnessRegion != null)
            {
                requestMultiRegionProperties_multiRegionProperties_WitnessRegion = cmdletContext.MultiRegionProperties_WitnessRegion;
            }
            if (requestMultiRegionProperties_multiRegionProperties_WitnessRegion != null)
            {
                request.MultiRegionProperties.WitnessRegion = requestMultiRegionProperties_multiRegionProperties_WitnessRegion;
                requestMultiRegionPropertiesIsNull = false;
            }
             // determine if request.MultiRegionProperties should be set to null
            if (requestMultiRegionPropertiesIsNull)
            {
                request.MultiRegionProperties = null;
            }
            if (cmdletContext.RecoveryPeriodInDay != null)
            {
                request.RecoveryPeriodInDays = cmdletContext.RecoveryPeriodInDay.Value;
            }
            if (cmdletContext.Version != null)
            {
                request.Versions = cmdletContext.Version;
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
        
        private Amazon.DSQL.Model.UpdateClusterResponse CallAWSServiceOperation(IAmazonDSQL client, Amazon.DSQL.Model.UpdateClusterRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Aurora DSQL", "UpdateCluster");
            try
            {
                return client.UpdateClusterAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public System.Boolean? DeletionProtectionEnabled { get; set; }
            public System.String Identifier { get; set; }
            public System.String KmsEncryptionKey { get; set; }
            public List<Amazon.DSQL.Model.MetricGroupRequest> MetricGroup { get; set; }
            public List<System.String> MultiRegionProperties_Cluster { get; set; }
            public System.Boolean? MultiRegionProperties_MultiRegionEnabled { get; set; }
            public System.String MultiRegionProperties_WitnessRegion { get; set; }
            public System.Int32? RecoveryPeriodInDay { get; set; }
            public List<Amazon.DSQL.Model.VersionEntryRequest> Version { get; set; }
            public System.Func<Amazon.DSQL.Model.UpdateClusterResponse, UpdateDSQLClusterCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
