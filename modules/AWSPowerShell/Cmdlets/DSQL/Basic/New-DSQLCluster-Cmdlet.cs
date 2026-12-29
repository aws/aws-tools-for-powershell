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
    /// The CreateCluster API allows you to create both single-Region clusters and multi-Region
    /// clusters. Use the <i>multiRegionProperties</i> parameter to create a multi-Region
    /// cluster. A multi-Region cluster has either two peer Regions and a witness Region,
    /// or three peer Regions and no witness Region.
    /// 
    ///  <note><para>
    /// Creating multi-Region clusters requires additional IAM permissions beyond those needed
    /// for single-Region clusters, as detailed in the <b>Required permissions</b> section
    /// below.
    /// </para></note><para><b>Required permissions</b></para><dl><dt>dsql:CreateCluster</dt><dd><para>
    /// Required to create a cluster.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c></para></dd><dt>dsql:TagResource</dt><dd><para>
    /// Permission to add tags to a resource.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c></para></dd><dt>dsql:PutMultiRegionProperties</dt><dd><para>
    /// Permission to configure multi-Region properties for a cluster.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c></para></dd><dt>dsql:AddPeerCluster</dt><dd><para>
    /// When specifying <c>multiRegionProperties.clusters</c>, permission to add peer clusters.
    /// </para><para>
    /// Resources:
    /// </para><ul><li><para>
    /// Local cluster: <c>arn:aws:dsql:region:account-id:cluster/*</c></para></li><li><para>
    /// Each peer cluster: exact ARN of each specified peer cluster
    /// </para></li></ul></dd><dt>dsql:UpdateClusterRecoveryConfiguration</dt><dd><para>
    /// With this permission, you can set the cluster's recovery period. You need this permission
    /// when you specify <c>recoveryPeriodInDays</c>.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c></para></dd><dt>dsql:CreateClusterFromSource</dt><dd><para>
    /// With this permission, you can create a cluster from a source cluster's data. You need
    /// this permission when you specify <c>source</c>.
    /// </para><para>
    /// Resources: exact ARN of the source cluster
    /// </para></dd><dt>dsql:PutWitnessRegion</dt><dd><para>
    /// When specifying <c>multiRegionProperties.witnessRegion</c>, permission to set a witness
    /// Region. This permission is checked both in the cluster Region and in the witness Region.
    /// </para><para>
    /// Resources: <c>arn:aws:dsql:region:account-id:cluster/*</c></para><para>
    /// Condition Keys: <c>dsql:WitnessRegion</c> (matching the specified witness region)
    /// </para></dd></dl><important><ul><li><para>
    /// The witness Region specified in <c>multiRegionProperties.witnessRegion</c> cannot
    /// be the same as the cluster's Region.
    /// </para></li></ul></important>
    /// </summary>
    [Cmdlet("New", "DSQLCluster", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.DSQL.Model.CreateClusterResponse")]
    [AWSCmdlet("Calls the Amazon Aurora DSQL CreateCluster API operation.", Operation = new[] {"CreateCluster"}, SelectReturnType = typeof(Amazon.DSQL.Model.CreateClusterResponse))]
    [AWSCmdletOutput("Amazon.DSQL.Model.CreateClusterResponse",
        "This cmdlet returns an Amazon.DSQL.Model.CreateClusterResponse object containing multiple properties."
    )]
    public partial class NewDSQLClusterCmdlet : AmazonDSQLClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter BypassPolicyLockoutSafetyCheck
        /// <summary>
        /// <para>
        /// <para>An optional field that controls whether to bypass the lockout prevention check. When
        /// set to true, this parameter allows you to apply a policy that might lock you out of
        /// the cluster. Use with caution.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? BypassPolicyLockoutSafetyCheck { get; set; }
        #endregion
        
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
        /// <para>If enabled, you can't delete your cluster. You must first disable this property before
        /// you can delete your cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        public System.Boolean? DeletionProtectionEnabled { get; set; }
        #endregion
        
        #region Parameter EarlyAccess
        /// <summary>
        /// <para>
        /// <para>The early-access features to enable for the cluster. Each feature can appear only
        /// once. For example:</para><dl><dt>version-upgrades</dt><dd><para>Makes the cluster eligible for a major version upgrade. To upgrade the cluster, specify
        /// <c>versions</c> in <i>UpdateCluster</i> or use the Aurora DSQL console. For more information,
        /// see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/version-upgrade.html">Upgrading
        /// cluster versions in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.</para></dd><dt>preview-versions</dt><dd><para>You can create the cluster on a preview major version. You must specify the preview
        /// version in <c>versions</c>.</para></dd></dl><para>Both <c>version-upgrades</c> and <c>preview-versions</c> require an ephemeral cluster,
        /// so you must also specify <c>ephemeral</c>:</para><ul><li><para>To create an ephemeral cluster on a preview version, specify <c>ephemeral</c>, <c>preview-versions</c>
        /// in <c>earlyAccess</c>, and one preview version in <c>versions</c>.</para></li><li><para>To create an ephemeral cluster from a source, specify <c>ephemeral</c> and <c>version-upgrades</c>
        /// in <c>earlyAccess</c>, and omit <c>versions</c>. You can't specify <c>preview-versions</c>
        /// together with <c>source</c>.</para></li></ul><para>You can't add or remove early-access features after you create the cluster.</para><para>For more information, see <a href="https://docs.aws.amazon.com/aurora-dsql/latest/userguide/ephemeral-clusters.html">Early-access
        /// features and ephemeral clusters in Aurora DSQL</a> in the <i>Aurora DSQL User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] EarlyAccess { get; set; }
        #endregion
        
        #region Parameter Ephemeral
        /// <summary>
        /// <para>
        /// <para>The amount of time that the cluster exists before Aurora DSQL deletes it automatically,
        /// as an ISO 8601 duration such as <c>PT12H</c> or <c>P3D</c>. The maximum is 7 days
        /// (<c>P7D</c>). If you omit this parameter, the cluster isn't ephemeral.</para><para>If you specify <c>ephemeral</c>, you must also specify at least one feature in <c>earlyAccess</c>.
        /// You can't create an ephemeral multi-Region cluster, and you can't change how long
        /// an ephemeral cluster exists after you create it.</para><para>You can't recover an ephemeral cluster to an earlier point in time. Its recovery period
        /// is 0, even if you create it from a source cluster that has a recovery period. If you
        /// specify <c>ephemeral</c> and a <c>recoveryPeriodInDays</c> greater than 0, the request
        /// fails.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Ephemeral { get; set; }
        #endregion
        
        #region Parameter KmsEncryptionKey
        /// <summary>
        /// <para>
        /// <para>The KMS key that encrypts and protects the data on your cluster. You can specify the
        /// ARN, ID, or alias of an existing key or have Amazon Web Services create a default
        /// key for you.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsEncryptionKey { get; set; }
        #endregion
        
        #region Parameter MetricGroup
        /// <summary>
        /// <para>
        /// <para>The metric groups to enable for advanced monitoring on the cluster. Advanced monitoring
        /// collects detailed database metrics and logs to help you analyze and resolve performance
        /// issues. If you omit this parameter, no metric groups are enabled.</para><para />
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
        
        #region Parameter Source_PointInTime_Target_Timespec_Nanosecond
        /// <summary>
        /// <para>
        /// <para>The number of nanoseconds after <c>seconds</c>. The default is 0.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Source_PointInTime_Target_Timespec_Nanoseconds")]
        public System.Int32? Source_PointInTime_Target_Timespec_Nanosecond { get; set; }
        #endregion
        
        #region Parameter Policy
        /// <summary>
        /// <para>
        /// <para>An optional resource-based policy document in JSON format that defines access permissions
        /// for the cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Policy { get; set; }
        #endregion
        
        #region Parameter RecoveryPeriodInDay
        /// <summary>
        /// <para>
        /// <para>The number of days that you can recover the cluster to an earlier point in time. To
        /// opt the cluster out of point-in-time recovery, specify 0.</para><para>If you don't specify <c>recoveryPeriodInDays</c> and you create a new cluster, it
        /// defaults to 0. If you create a cluster from a source and don't specify it, the new
        /// cluster copies the source cluster's recovery period, unless the new cluster is ephemeral.</para><para>You can't recover an ephemeral cluster to an earlier point in time. If you specify
        /// <c>ephemeral</c>, the recovery period is 0, even if you create the cluster from a
        /// source cluster that has a recovery period. If you specify <c>ephemeral</c> and a <c>recoveryPeriodInDays</c>
        /// greater than 0, the request fails.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RecoveryPeriodInDays")]
        public System.Int32? RecoveryPeriodInDay { get; set; }
        #endregion
        
        #region Parameter Source_PointInTime_Target_Timespec_Second
        /// <summary>
        /// <para>
        /// <para>The number of whole seconds since the Unix epoch (1970-01-01T00:00:00Z). The maximum
        /// value is 9999-12-31T23:59:59Z.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Source_PointInTime_Target_Timespec_Seconds")]
        public System.Int64? Source_PointInTime_Target_Timespec_Second { get; set; }
        #endregion
        
        #region Parameter Source_PointInTime_SourceClusterIdentifier
        /// <summary>
        /// <para>
        /// <para>The source cluster's ID or ARN. You can specify the source cluster as either of the
        /// following:</para><ul><li><para>The source cluster ID.</para></li><li><para>The source cluster ARN.</para></li></ul><para>The source cluster must be in the same partition, Amazon Web Services Region, and
        /// account as the new cluster. You can specify a deleted cluster until its <c>recoverableUntil</c>
        /// time.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Source_PointInTime_SourceClusterIdentifier { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>A map of key and value pairs to use to tag your cluster.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter Source_PointInTime_Target_Timestamp
        /// <summary>
        /// <para>
        /// <para>The point in time, to millisecond precision.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? Source_PointInTime_Target_Timestamp { get; set; }
        #endregion
        
        #region Parameter Version
        /// <summary>
        /// <para>
        /// <para>The major version to create the cluster on. Specify one version. If you omit this
        /// parameter, Aurora DSQL chooses the version.</para><para>To create a cluster on a preview version, such as <c>MVR.2026.1</c>, also specify
        /// <c>preview-versions</c> in <c>earlyAccess</c> and a duration in <c>ephemeral</c>.</para><para>You can't specify <c>versions</c> together with <c>source</c>. A cluster that you
        /// create from a source uses the source cluster's version.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Versions")]
        public Amazon.DSQL.Model.CreateClusterVersionEntry[] Version { get; set; }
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
        /// idempotent request, if the original request completes successfully, the subsequent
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.DSQL.Model.CreateClusterResponse).
        /// Specifying the name of a property of type Amazon.DSQL.Model.CreateClusterResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DeletionProtectionEnabled), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-DSQLCluster (CreateCluster)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.DSQL.Model.CreateClusterResponse, NewDSQLClusterCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BypassPolicyLockoutSafetyCheck = this.BypassPolicyLockoutSafetyCheck;
            context.ClientToken = this.ClientToken;
            context.DeletionProtectionEnabled = this.DeletionProtectionEnabled;
            if (this.EarlyAccess != null)
            {
                context.EarlyAccess = new List<System.String>(this.EarlyAccess);
            }
            context.Ephemeral = this.Ephemeral;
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
            context.Policy = this.Policy;
            context.RecoveryPeriodInDay = this.RecoveryPeriodInDay;
            context.Source_PointInTime_SourceClusterIdentifier = this.Source_PointInTime_SourceClusterIdentifier;
            context.Source_PointInTime_Target_Timespec_Nanosecond = this.Source_PointInTime_Target_Timespec_Nanosecond;
            context.Source_PointInTime_Target_Timespec_Second = this.Source_PointInTime_Target_Timespec_Second;
            context.Source_PointInTime_Target_Timestamp = this.Source_PointInTime_Target_Timestamp;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            if (this.Version != null)
            {
                context.Version = new List<Amazon.DSQL.Model.CreateClusterVersionEntry>(this.Version);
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
            var request = new Amazon.DSQL.Model.CreateClusterRequest();
            
            if (cmdletContext.BypassPolicyLockoutSafetyCheck != null)
            {
                request.BypassPolicyLockoutSafetyCheck = cmdletContext.BypassPolicyLockoutSafetyCheck.Value;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DeletionProtectionEnabled != null)
            {
                request.DeletionProtectionEnabled = cmdletContext.DeletionProtectionEnabled.Value;
            }
            if (cmdletContext.EarlyAccess != null)
            {
                request.EarlyAccess = cmdletContext.EarlyAccess;
            }
            if (cmdletContext.Ephemeral != null)
            {
                request.Ephemeral = cmdletContext.Ephemeral;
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
            if (cmdletContext.Policy != null)
            {
                request.Policy = cmdletContext.Policy;
            }
            if (cmdletContext.RecoveryPeriodInDay != null)
            {
                request.RecoveryPeriodInDays = cmdletContext.RecoveryPeriodInDay.Value;
            }
            
             // populate Source
            var requestSourceIsNull = true;
            request.Source = new Amazon.DSQL.Model.ClusterSource();
            Amazon.DSQL.Model.PointInTimeSource requestSource_source_PointInTime = null;
            
             // populate PointInTime
            var requestSource_source_PointInTimeIsNull = true;
            requestSource_source_PointInTime = new Amazon.DSQL.Model.PointInTimeSource();
            System.String requestSource_source_PointInTime_source_PointInTime_SourceClusterIdentifier = null;
            if (cmdletContext.Source_PointInTime_SourceClusterIdentifier != null)
            {
                requestSource_source_PointInTime_source_PointInTime_SourceClusterIdentifier = cmdletContext.Source_PointInTime_SourceClusterIdentifier;
            }
            if (requestSource_source_PointInTime_source_PointInTime_SourceClusterIdentifier != null)
            {
                requestSource_source_PointInTime.SourceClusterIdentifier = requestSource_source_PointInTime_source_PointInTime_SourceClusterIdentifier;
                requestSource_source_PointInTimeIsNull = false;
            }
            Amazon.DSQL.Model.PointInTimeTarget requestSource_source_PointInTime_source_PointInTime_Target = null;
            
             // populate Target
            var requestSource_source_PointInTime_source_PointInTime_TargetIsNull = true;
            requestSource_source_PointInTime_source_PointInTime_Target = new Amazon.DSQL.Model.PointInTimeTarget();
            System.DateTime? requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timestamp = null;
            if (cmdletContext.Source_PointInTime_Target_Timestamp != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timestamp = cmdletContext.Source_PointInTime_Target_Timestamp.Value;
            }
            if (requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timestamp != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target.Timestamp = requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timestamp.Value;
                requestSource_source_PointInTime_source_PointInTime_TargetIsNull = false;
            }
            Amazon.DSQL.Model.Timespec requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec = null;
            
             // populate Timespec
            var requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_TimespecIsNull = true;
            requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec = new Amazon.DSQL.Model.Timespec();
            System.Int32? requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Nanosecond = null;
            if (cmdletContext.Source_PointInTime_Target_Timespec_Nanosecond != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Nanosecond = cmdletContext.Source_PointInTime_Target_Timespec_Nanosecond.Value;
            }
            if (requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Nanosecond != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec.Nanoseconds = requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Nanosecond.Value;
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_TimespecIsNull = false;
            }
            System.Int64? requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Second = null;
            if (cmdletContext.Source_PointInTime_Target_Timespec_Second != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Second = cmdletContext.Source_PointInTime_Target_Timespec_Second.Value;
            }
            if (requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Second != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec.Seconds = requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec_source_PointInTime_Target_Timespec_Second.Value;
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_TimespecIsNull = false;
            }
             // determine if requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec should be set to null
            if (requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_TimespecIsNull)
            {
                requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec = null;
            }
            if (requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec != null)
            {
                requestSource_source_PointInTime_source_PointInTime_Target.Timespec = requestSource_source_PointInTime_source_PointInTime_Target_source_PointInTime_Target_Timespec;
                requestSource_source_PointInTime_source_PointInTime_TargetIsNull = false;
            }
             // determine if requestSource_source_PointInTime_source_PointInTime_Target should be set to null
            if (requestSource_source_PointInTime_source_PointInTime_TargetIsNull)
            {
                requestSource_source_PointInTime_source_PointInTime_Target = null;
            }
            if (requestSource_source_PointInTime_source_PointInTime_Target != null)
            {
                requestSource_source_PointInTime.Target = requestSource_source_PointInTime_source_PointInTime_Target;
                requestSource_source_PointInTimeIsNull = false;
            }
             // determine if requestSource_source_PointInTime should be set to null
            if (requestSource_source_PointInTimeIsNull)
            {
                requestSource_source_PointInTime = null;
            }
            if (requestSource_source_PointInTime != null)
            {
                request.Source.PointInTime = requestSource_source_PointInTime;
                requestSourceIsNull = false;
            }
             // determine if request.Source should be set to null
            if (requestSourceIsNull)
            {
                request.Source = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.DSQL.Model.CreateClusterResponse CallAWSServiceOperation(IAmazonDSQL client, Amazon.DSQL.Model.CreateClusterRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Aurora DSQL", "CreateCluster");
            try
            {
                return client.CreateClusterAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Boolean? BypassPolicyLockoutSafetyCheck { get; set; }
            public System.String ClientToken { get; set; }
            public System.Boolean? DeletionProtectionEnabled { get; set; }
            public List<System.String> EarlyAccess { get; set; }
            public System.String Ephemeral { get; set; }
            public System.String KmsEncryptionKey { get; set; }
            public List<Amazon.DSQL.Model.MetricGroupRequest> MetricGroup { get; set; }
            public List<System.String> MultiRegionProperties_Cluster { get; set; }
            public System.Boolean? MultiRegionProperties_MultiRegionEnabled { get; set; }
            public System.String MultiRegionProperties_WitnessRegion { get; set; }
            public System.String Policy { get; set; }
            public System.Int32? RecoveryPeriodInDay { get; set; }
            public System.String Source_PointInTime_SourceClusterIdentifier { get; set; }
            public System.Int32? Source_PointInTime_Target_Timespec_Nanosecond { get; set; }
            public System.Int64? Source_PointInTime_Target_Timespec_Second { get; set; }
            public System.DateTime? Source_PointInTime_Target_Timestamp { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public List<Amazon.DSQL.Model.CreateClusterVersionEntry> Version { get; set; }
            public System.Func<Amazon.DSQL.Model.CreateClusterResponse, NewDSQLClusterCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
