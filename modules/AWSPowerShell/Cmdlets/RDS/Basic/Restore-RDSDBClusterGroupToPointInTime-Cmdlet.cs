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
using Amazon.RDS;
using Amazon.RDS.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RDS
{
    /// <summary>
    /// Restores a DB cluster group to a specified point in time. Amazon RDS creates a new
    /// DB cluster group and a new DB cluster for each DB cluster that was a member of the
    /// source DB cluster group at that time. The source DB cluster group is not affected.
    /// The restored DB clusters have no DB instances. Add DB instances to them with <c>CreateDBInstance</c>.
    /// </summary>
    [Cmdlet("Restore", "RDSDBClusterGroupToPointInTime", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RDS.Model.DBClusterGroup")]
    [AWSCmdlet("Calls the Amazon Relational Database Service RestoreDBClusterGroupToPointInTime API operation.", Operation = new[] {"RestoreDBClusterGroupToPointInTime"}, SelectReturnType = typeof(Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse))]
    [AWSCmdletOutput("Amazon.RDS.Model.DBClusterGroup or Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse",
        "This cmdlet returns an Amazon.RDS.Model.DBClusterGroup object.",
        "The service call response (type Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse) can be returned by specifying '-Select *'."
    )]
    public partial class RestoreRDSDBClusterGroupToPointInTimeCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AdminUsername
        /// <summary>
        /// <para>
        /// <para>The name of the admin user that the routing endpoint uses to connect to the member
        /// DB clusters.</para><para>You can specify this parameter only when the source has no admin user. Otherwise,
        /// the restored DB cluster group uses the admin user of the source.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AdminUsername { get; set; }
        #endregion
        
        #region Parameter AdminUserPassword
        /// <summary>
        /// <para>
        /// <para>The password for the admin user. If you specify this parameter without <c>AdminUsername</c>,
        /// it changes the password of the admin user that the restored DB cluster group inherits
        /// from the source.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AdminUserPassword { get; set; }
        #endregion
        
        #region Parameter BackupRetentionPeriod
        /// <summary>
        /// <para>
        /// <para>The number of days for which automated backups of the restored DB cluster group are
        /// retained.</para><para>Default: The backup retention period of the source DB cluster group.</para><para>Constraints: Must be a value from 1 to 35. Can't be greater than the backup retention
        /// period of any member DB cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? BackupRetentionPeriod { get; set; }
        #endregion
        
        #region Parameter CopyTagsToSnapshot
        /// <summary>
        /// <para>
        /// <para>Specifies whether to copy all tags from the DB cluster group to snapshots of the DB
        /// cluster group. The default is not to copy them.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? CopyTagsToSnapshot { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_CopyTagsToSnapshot
        /// <summary>
        /// <para>
        /// <para>Specifies whether to copy all tags from the DB cluster to snapshots of the DB cluster.</para><para>Default: <c>false</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? MemberClusterProvisioningConfiguration_CopyTagsToSnapshot { get; set; }
        #endregion
        
        #region Parameter DBClusterGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier for the new DB cluster group. This parameter is stored as a lowercase
        /// string.</para><para>Constraints:</para><ul><li><para>Must contain from 1 to 63 letters, numbers, or hyphens.</para></li><li><para>First character must be a letter.</para></li><li><para>Can't end with a hyphen or contain two consecutive hyphens.</para></li><li><para>Must be unique for all DB cluster groups owned by your Amazon Web Services account
        /// in the current Amazon Web Services Region.</para></li></ul>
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
        public System.String DBClusterGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_DBSubnetGroupName
        /// <summary>
        /// <para>
        /// <para>The name of the DB subnet group to use for the DB cluster.</para><para>Constraints: If supplied, must match the name of an existing DB subnet group.</para><para>Example: <c>mydbsubnetgroup</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MemberClusterProvisioningConfiguration_DBSubnetGroupName { get; set; }
        #endregion
        
        #region Parameter DeletionProtection
        /// <summary>
        /// <para>
        /// <para>Specifies whether the DB cluster group has deletion protection enabled. You can't
        /// delete the DB cluster group when deletion protection is enabled. By default, deletion
        /// protection isn't enabled.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? DeletionProtection { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_DeletionProtection
        /// <summary>
        /// <para>
        /// <para>Specifies whether the DB cluster has deletion protection enabled. The DB cluster can't
        /// be deleted when deletion protection is enabled.</para><para>Default: <c>false</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? MemberClusterProvisioningConfiguration_DeletionProtection { get; set; }
        #endregion
        
        #region Parameter EnableRouting
        /// <summary>
        /// <para>
        /// <para>Specifies whether to enable routing for the DB cluster group. When routing is enabled,
        /// Amazon RDS creates a routing endpoint that applications connect to instead of connecting
        /// to each member DB cluster.</para><para>When you enable routing, you must specify <c>VpcSubnetIds</c> in <c>RoutingEndpointConfiguration</c>,
        /// and you must specify <c>AdminUsername</c> and <c>AdminUserPassword</c>.</para><para>Default: <c>false</c>, even when routing is enabled on the source DB cluster group.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? EnableRouting { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_EngineLifecycleSupport
        /// <summary>
        /// <para>
        /// <para>The life cycle type for the DB cluster.</para><para>Valid Values:</para><ul><li><para><c>open-source-rds-extended-support</c> - The DB cluster is enrolled in Amazon RDS
        /// Extended Support.</para></li><li><para><c>open-source-rds-extended-support-disabled</c> - The DB cluster isn't enrolled
        /// in Amazon RDS Extended Support.</para></li></ul><para>Default: <c>open-source-rds-extended-support</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MemberClusterProvisioningConfiguration_EngineLifecycleSupport { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_KmsKeyId
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services KMS key identifier to use to encrypt the DB cluster.</para><para>Default: The KMS key that encrypts the source. For <c>RestoreDBClusterGroupFromSnapshot</c>,
        /// that's the key of the member DB cluster snapshot. For <c>RestoreDBClusterGroupToPointInTime</c>,
        /// it's the key of the source DB cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MemberClusterProvisioningConfiguration_KmsKeyId { get; set; }
        #endregion
        
        #region Parameter MemberClusterOverride
        /// <summary>
        /// <para>
        /// <para>A list of per-DB cluster settings that override <c>MemberClusterProvisioningConfiguration</c>
        /// for specific source DB clusters.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MemberClusterOverrides")]
        public Amazon.RDS.Model.MemberClusterOverride[] MemberClusterOverride { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_NetworkType
        /// <summary>
        /// <para>
        /// <para>The network type of the routing endpoint.</para><para>Default: <c>IPV4</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.RDS.EndpointNetworkType")]
        public Amazon.RDS.EndpointNetworkType RoutingEndpointConfiguration_NetworkType { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_Parameter
        /// <summary>
        /// <para>
        /// <para>The routing parameters to set, as name-value pairs. The valid names depend on the
        /// database engine of the DB cluster group. For any parameter that you don't specify,
        /// Amazon RDS uses the default value for the engine.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoutingEndpointConfiguration_Parameters")]
        public System.Collections.Hashtable RoutingEndpointConfiguration_Parameter { get; set; }
        #endregion
        
        #region Parameter PreferredBackupWindow
        /// <summary>
        /// <para>
        /// <para>The daily time range during which automated backups are created for the DB cluster
        /// group, in Universal Coordinated Time (UTC).</para><para>Format: <c>hh24:mi-hh24:mi</c></para><para>Default: The preferred backup window of the source DB cluster group.</para><para>Constraints: Must be at least 30 minutes. Must not overlap the preferred maintenance
        /// window of the DB cluster group.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PreferredBackupWindow { get; set; }
        #endregion
        
        #region Parameter PreferredMaintenanceWindow
        /// <summary>
        /// <para>
        /// <para>The weekly time range during which system maintenance can occur for the DB cluster
        /// group, in Universal Coordinated Time (UTC).</para><para>Format: <c>ddd:hh24:mi-ddd:hh24:mi</c></para><para>Valid Days: Mon, Tue, Wed, Thu, Fri, Sat, Sun.</para><para>Default: The preferred maintenance window of the source DB cluster group.</para><para>Constraints: Must be at least 30 minutes. Must not overlap the preferred backup window.</para><para>The maintenance window of the DB cluster group can overlap the maintenance windows
        /// of its member DB clusters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PreferredMaintenanceWindow { get; set; }
        #endregion
        
        #region Parameter RestoreToTime
        /// <summary>
        /// <para>
        /// <para>The date and time to restore the DB cluster group to, in Universal Coordinated Time
        /// (UTC).</para><para>Constraints: Must be within the restore window of the source DB cluster group. Can't
        /// be specified if <c>UseLatestRestorableTime</c> is enabled.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? RestoreToTime { get; set; }
        #endregion
        
        #region Parameter SourceDBClusterGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the source DB cluster group. Specify either <c>SourceDBClusterGroupIdentifier</c>
        /// or <c>SourceDBClusterGroupResourceId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceDBClusterGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter SourceDBClusterGroupResourceId
        /// <summary>
        /// <para>
        /// <para>The resource ID of the source DB cluster group. Use the resource ID to restore from
        /// the retained automated backups of a deleted DB cluster group. Specify either <c>SourceDBClusterGroupIdentifier</c>
        /// or <c>SourceDBClusterGroupResourceId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceDBClusterGroupResourceId { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_Tag
        /// <summary>
        /// <para>
        /// <para>Tags to assign to the DB cluster.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MemberClusterProvisioningConfiguration_Tags")]
        public Amazon.RDS.Model.Tag[] MemberClusterProvisioningConfiguration_Tag { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to assign to the restored DB cluster group.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.RDS.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter MemberClusterProvisioningConfiguration_TagSpecification
        /// <summary>
        /// <para>
        /// <para>Tags to assign to resources associated with the DB cluster.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MemberClusterProvisioningConfiguration_TagSpecifications")]
        public Amazon.RDS.Model.TagSpecification[] MemberClusterProvisioningConfiguration_TagSpecification { get; set; }
        #endregion
        
        #region Parameter TagSpecification
        /// <summary>
        /// <para>
        /// <para>Tags to assign to resources associated with the DB cluster group.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TagSpecifications")]
        public Amazon.RDS.Model.TagSpecification[] TagSpecification { get; set; }
        #endregion
        
        #region Parameter UseLatestRestorableTime
        /// <summary>
        /// <para>
        /// <para>Specifies whether to restore the DB cluster group to the latest restorable backup
        /// time. Can't be specified if <c>RestoreToTime</c> is specified.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? UseLatestRestorableTime { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_VpcSecurityGroupId
        /// <summary>
        /// <para>
        /// <para>The IDs of the VPC security groups to associate with the routing endpoint. The default
        /// is the default security group for the VPC.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoutingEndpointConfiguration_VpcSecurityGroupIds")]
        public System.String[] RoutingEndpointConfiguration_VpcSecurityGroupId { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_VpcSubnetId
        /// <summary>
        /// <para>
        /// <para>The IDs of the subnets in which to create the routing endpoint. Specify subnets in
        /// at least two Availability Zones of the same VPC.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoutingEndpointConfiguration_VpcSubnetIds")]
        public System.String[] RoutingEndpointConfiguration_VpcSubnetId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DBClusterGroup'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse).
        /// Specifying the name of a property of type Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "DBClusterGroup";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DBClusterGroupIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Restore-RDSDBClusterGroupToPointInTime (RestoreDBClusterGroupToPointInTime)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse, RestoreRDSDBClusterGroupToPointInTimeCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AdminUserPassword = this.AdminUserPassword;
            context.AdminUsername = this.AdminUsername;
            context.BackupRetentionPeriod = this.BackupRetentionPeriod;
            context.CopyTagsToSnapshot = this.CopyTagsToSnapshot;
            context.DBClusterGroupIdentifier = this.DBClusterGroupIdentifier;
            #if MODULAR
            if (this.DBClusterGroupIdentifier == null && ParameterWasBound(nameof(this.DBClusterGroupIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DBClusterGroupIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DeletionProtection = this.DeletionProtection;
            context.EnableRouting = this.EnableRouting;
            if (this.MemberClusterOverride != null)
            {
                context.MemberClusterOverride = new List<Amazon.RDS.Model.MemberClusterOverride>(this.MemberClusterOverride);
            }
            context.MemberClusterProvisioningConfiguration_CopyTagsToSnapshot = this.MemberClusterProvisioningConfiguration_CopyTagsToSnapshot;
            context.MemberClusterProvisioningConfiguration_DBSubnetGroupName = this.MemberClusterProvisioningConfiguration_DBSubnetGroupName;
            context.MemberClusterProvisioningConfiguration_DeletionProtection = this.MemberClusterProvisioningConfiguration_DeletionProtection;
            context.MemberClusterProvisioningConfiguration_EngineLifecycleSupport = this.MemberClusterProvisioningConfiguration_EngineLifecycleSupport;
            context.MemberClusterProvisioningConfiguration_KmsKeyId = this.MemberClusterProvisioningConfiguration_KmsKeyId;
            if (this.MemberClusterProvisioningConfiguration_TagSpecification != null)
            {
                context.MemberClusterProvisioningConfiguration_TagSpecification = new List<Amazon.RDS.Model.TagSpecification>(this.MemberClusterProvisioningConfiguration_TagSpecification);
            }
            if (this.MemberClusterProvisioningConfiguration_Tag != null)
            {
                context.MemberClusterProvisioningConfiguration_Tag = new List<Amazon.RDS.Model.Tag>(this.MemberClusterProvisioningConfiguration_Tag);
            }
            context.PreferredBackupWindow = this.PreferredBackupWindow;
            context.PreferredMaintenanceWindow = this.PreferredMaintenanceWindow;
            context.RestoreToTime = this.RestoreToTime;
            context.RoutingEndpointConfiguration_NetworkType = this.RoutingEndpointConfiguration_NetworkType;
            if (this.RoutingEndpointConfiguration_Parameter != null)
            {
                context.RoutingEndpointConfiguration_Parameter = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.RoutingEndpointConfiguration_Parameter.Keys)
                {
                    context.RoutingEndpointConfiguration_Parameter.Add((String)hashKey, (System.String)(this.RoutingEndpointConfiguration_Parameter[hashKey]));
                }
            }
            if (this.RoutingEndpointConfiguration_VpcSecurityGroupId != null)
            {
                context.RoutingEndpointConfiguration_VpcSecurityGroupId = new List<System.String>(this.RoutingEndpointConfiguration_VpcSecurityGroupId);
            }
            if (this.RoutingEndpointConfiguration_VpcSubnetId != null)
            {
                context.RoutingEndpointConfiguration_VpcSubnetId = new List<System.String>(this.RoutingEndpointConfiguration_VpcSubnetId);
            }
            context.SourceDBClusterGroupIdentifier = this.SourceDBClusterGroupIdentifier;
            context.SourceDBClusterGroupResourceId = this.SourceDBClusterGroupResourceId;
            if (this.TagSpecification != null)
            {
                context.TagSpecification = new List<Amazon.RDS.Model.TagSpecification>(this.TagSpecification);
            }
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.RDS.Model.Tag>(this.Tag);
            }
            context.UseLatestRestorableTime = this.UseLatestRestorableTime;
            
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
            var request = new Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeRequest();
            
            if (cmdletContext.AdminUserPassword != null)
            {
                request.AdminUserPassword = cmdletContext.AdminUserPassword;
            }
            if (cmdletContext.AdminUsername != null)
            {
                request.AdminUsername = cmdletContext.AdminUsername;
            }
            if (cmdletContext.BackupRetentionPeriod != null)
            {
                request.BackupRetentionPeriod = cmdletContext.BackupRetentionPeriod.Value;
            }
            if (cmdletContext.CopyTagsToSnapshot != null)
            {
                request.CopyTagsToSnapshot = cmdletContext.CopyTagsToSnapshot.Value;
            }
            if (cmdletContext.DBClusterGroupIdentifier != null)
            {
                request.DBClusterGroupIdentifier = cmdletContext.DBClusterGroupIdentifier;
            }
            if (cmdletContext.DeletionProtection != null)
            {
                request.DeletionProtection = cmdletContext.DeletionProtection.Value;
            }
            if (cmdletContext.EnableRouting != null)
            {
                request.EnableRouting = cmdletContext.EnableRouting.Value;
            }
            if (cmdletContext.MemberClusterOverride != null)
            {
                request.MemberClusterOverrides = cmdletContext.MemberClusterOverride;
            }
            
             // populate MemberClusterProvisioningConfiguration
            var requestMemberClusterProvisioningConfigurationIsNull = true;
            request.MemberClusterProvisioningConfiguration = new Amazon.RDS.Model.MemberClusterProvisioningConfiguration();
            System.Boolean? requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_CopyTagsToSnapshot = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_CopyTagsToSnapshot != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_CopyTagsToSnapshot = cmdletContext.MemberClusterProvisioningConfiguration_CopyTagsToSnapshot.Value;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_CopyTagsToSnapshot != null)
            {
                request.MemberClusterProvisioningConfiguration.CopyTagsToSnapshot = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_CopyTagsToSnapshot.Value;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
            System.String requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DBSubnetGroupName = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_DBSubnetGroupName != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DBSubnetGroupName = cmdletContext.MemberClusterProvisioningConfiguration_DBSubnetGroupName;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DBSubnetGroupName != null)
            {
                request.MemberClusterProvisioningConfiguration.DBSubnetGroupName = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DBSubnetGroupName;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
            System.Boolean? requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DeletionProtection = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_DeletionProtection != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DeletionProtection = cmdletContext.MemberClusterProvisioningConfiguration_DeletionProtection.Value;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DeletionProtection != null)
            {
                request.MemberClusterProvisioningConfiguration.DeletionProtection = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_DeletionProtection.Value;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
            System.String requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_EngineLifecycleSupport = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_EngineLifecycleSupport != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_EngineLifecycleSupport = cmdletContext.MemberClusterProvisioningConfiguration_EngineLifecycleSupport;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_EngineLifecycleSupport != null)
            {
                request.MemberClusterProvisioningConfiguration.EngineLifecycleSupport = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_EngineLifecycleSupport;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
            System.String requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_KmsKeyId = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_KmsKeyId != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_KmsKeyId = cmdletContext.MemberClusterProvisioningConfiguration_KmsKeyId;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_KmsKeyId != null)
            {
                request.MemberClusterProvisioningConfiguration.KmsKeyId = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_KmsKeyId;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
            List<Amazon.RDS.Model.TagSpecification> requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_TagSpecification = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_TagSpecification != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_TagSpecification = cmdletContext.MemberClusterProvisioningConfiguration_TagSpecification;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_TagSpecification != null)
            {
                request.MemberClusterProvisioningConfiguration.TagSpecifications = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_TagSpecification;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
            List<Amazon.RDS.Model.Tag> requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_Tag = null;
            if (cmdletContext.MemberClusterProvisioningConfiguration_Tag != null)
            {
                requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_Tag = cmdletContext.MemberClusterProvisioningConfiguration_Tag;
            }
            if (requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_Tag != null)
            {
                request.MemberClusterProvisioningConfiguration.Tags = requestMemberClusterProvisioningConfiguration_memberClusterProvisioningConfiguration_Tag;
                requestMemberClusterProvisioningConfigurationIsNull = false;
            }
             // determine if request.MemberClusterProvisioningConfiguration should be set to null
            if (requestMemberClusterProvisioningConfigurationIsNull)
            {
                request.MemberClusterProvisioningConfiguration = null;
            }
            if (cmdletContext.PreferredBackupWindow != null)
            {
                request.PreferredBackupWindow = cmdletContext.PreferredBackupWindow;
            }
            if (cmdletContext.PreferredMaintenanceWindow != null)
            {
                request.PreferredMaintenanceWindow = cmdletContext.PreferredMaintenanceWindow;
            }
            if (cmdletContext.RestoreToTime != null)
            {
                request.RestoreToTime = cmdletContext.RestoreToTime.Value;
            }
            
             // populate RoutingEndpointConfiguration
            var requestRoutingEndpointConfigurationIsNull = true;
            request.RoutingEndpointConfiguration = new Amazon.RDS.Model.RoutingEndpointConfiguration();
            Amazon.RDS.EndpointNetworkType requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType = null;
            if (cmdletContext.RoutingEndpointConfiguration_NetworkType != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType = cmdletContext.RoutingEndpointConfiguration_NetworkType;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType != null)
            {
                request.RoutingEndpointConfiguration.NetworkType = requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType;
                requestRoutingEndpointConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter = null;
            if (cmdletContext.RoutingEndpointConfiguration_Parameter != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter = cmdletContext.RoutingEndpointConfiguration_Parameter;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter != null)
            {
                request.RoutingEndpointConfiguration.Parameters = requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter;
                requestRoutingEndpointConfigurationIsNull = false;
            }
            List<System.String> requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId = null;
            if (cmdletContext.RoutingEndpointConfiguration_VpcSecurityGroupId != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId = cmdletContext.RoutingEndpointConfiguration_VpcSecurityGroupId;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId != null)
            {
                request.RoutingEndpointConfiguration.VpcSecurityGroupIds = requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId;
                requestRoutingEndpointConfigurationIsNull = false;
            }
            List<System.String> requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId = null;
            if (cmdletContext.RoutingEndpointConfiguration_VpcSubnetId != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId = cmdletContext.RoutingEndpointConfiguration_VpcSubnetId;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId != null)
            {
                request.RoutingEndpointConfiguration.VpcSubnetIds = requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId;
                requestRoutingEndpointConfigurationIsNull = false;
            }
             // determine if request.RoutingEndpointConfiguration should be set to null
            if (requestRoutingEndpointConfigurationIsNull)
            {
                request.RoutingEndpointConfiguration = null;
            }
            if (cmdletContext.SourceDBClusterGroupIdentifier != null)
            {
                request.SourceDBClusterGroupIdentifier = cmdletContext.SourceDBClusterGroupIdentifier;
            }
            if (cmdletContext.SourceDBClusterGroupResourceId != null)
            {
                request.SourceDBClusterGroupResourceId = cmdletContext.SourceDBClusterGroupResourceId;
            }
            if (cmdletContext.TagSpecification != null)
            {
                request.TagSpecifications = cmdletContext.TagSpecification;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.UseLatestRestorableTime != null)
            {
                request.UseLatestRestorableTime = cmdletContext.UseLatestRestorableTime.Value;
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
        
        private Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "RestoreDBClusterGroupToPointInTime");
            try
            {
                return client.RestoreDBClusterGroupToPointInTimeAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AdminUserPassword { get; set; }
            public System.String AdminUsername { get; set; }
            public System.Int32? BackupRetentionPeriod { get; set; }
            public System.Boolean? CopyTagsToSnapshot { get; set; }
            public System.String DBClusterGroupIdentifier { get; set; }
            public System.Boolean? DeletionProtection { get; set; }
            public System.Boolean? EnableRouting { get; set; }
            public List<Amazon.RDS.Model.MemberClusterOverride> MemberClusterOverride { get; set; }
            public System.Boolean? MemberClusterProvisioningConfiguration_CopyTagsToSnapshot { get; set; }
            public System.String MemberClusterProvisioningConfiguration_DBSubnetGroupName { get; set; }
            public System.Boolean? MemberClusterProvisioningConfiguration_DeletionProtection { get; set; }
            public System.String MemberClusterProvisioningConfiguration_EngineLifecycleSupport { get; set; }
            public System.String MemberClusterProvisioningConfiguration_KmsKeyId { get; set; }
            public List<Amazon.RDS.Model.TagSpecification> MemberClusterProvisioningConfiguration_TagSpecification { get; set; }
            public List<Amazon.RDS.Model.Tag> MemberClusterProvisioningConfiguration_Tag { get; set; }
            public System.String PreferredBackupWindow { get; set; }
            public System.String PreferredMaintenanceWindow { get; set; }
            public System.DateTime? RestoreToTime { get; set; }
            public Amazon.RDS.EndpointNetworkType RoutingEndpointConfiguration_NetworkType { get; set; }
            public Dictionary<System.String, System.String> RoutingEndpointConfiguration_Parameter { get; set; }
            public List<System.String> RoutingEndpointConfiguration_VpcSecurityGroupId { get; set; }
            public List<System.String> RoutingEndpointConfiguration_VpcSubnetId { get; set; }
            public System.String SourceDBClusterGroupIdentifier { get; set; }
            public System.String SourceDBClusterGroupResourceId { get; set; }
            public List<Amazon.RDS.Model.TagSpecification> TagSpecification { get; set; }
            public List<Amazon.RDS.Model.Tag> Tag { get; set; }
            public System.Boolean? UseLatestRestorableTime { get; set; }
            public System.Func<Amazon.RDS.Model.RestoreDBClusterGroupToPointInTimeResponse, RestoreRDSDBClusterGroupToPointInTimeCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DBClusterGroup;
        }
        
    }
}
