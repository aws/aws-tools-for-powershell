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
using Amazon.BackupExternal;
using Amazon.BackupExternal.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.BAKX
{
    /// <summary>
    /// Creates a resource provider on the specified appliance with configuration for the
    /// provider and its resource targets.
    /// </summary>
    [Cmdlet("New", "BAKXResourceProvider", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Backup External CreateResourceProvider API operation.", Operation = new[] {"CreateResourceProvider"}, SelectReturnType = typeof(Amazon.BackupExternal.Model.CreateResourceProviderResponse))]
    [AWSCmdletOutput("System.String or Amazon.BackupExternal.Model.CreateResourceProviderResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.BackupExternal.Model.CreateResourceProviderResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewBAKXResourceProviderCmdlet : AmazonBackupExternalClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer
        /// <summary>
        /// <para>
        /// Specifies whether unencrypted
        /// data transfer is allowed for the network-attached storage (NAS) filesystem.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_OracledbCluster_AlternativeEndpoint
        /// <summary>
        /// <para>
        /// Alternative endpoint used if the SCAN
        /// endpoint is not directly reachable.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_OracledbCluster_AlternativeEndpoint { get; set; }
        #endregion
        
        #region Parameter ApplianceArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the appliance.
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
        public System.String ApplianceArn { get; set; }
        #endregion
        
        #region Parameter AutoDeleteNotFoundTargetsAfterDay
        /// <summary>
        /// <para>
        /// The number of days
        /// after which resource targets with a status of `NOT_FOUND` are automatically deleted.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AutoDeleteNotFoundTargetsAfterDays")]
        public System.Int32? AutoDeleteNotFoundTargetsAfterDay { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_OracledbDatabase_BackupChannelCount
        /// <summary>
        /// <para>
        /// The number of backup channels to use
        /// for the Oracle database.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? TargetConfiguration_OracledbDatabase_BackupChannelCount { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_BackupConsistency
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BackupExternal.ServerFilesystemBackupConsistency")]
        public Amazon.BackupExternal.ServerFilesystemBackupConsistency TargetConfiguration_ServerFilesystem_BackupConsistency { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_VmwareVm_BackupConsistency
        /// <summary>
        /// <para>
        /// The consistency behavior for the VMware
        /// virtual machine backup.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BackupExternal.VmwareVmBackupConsistency")]
        public Amazon.BackupExternal.VmwareVmBackupConsistency TargetConfiguration_VmwareVm_BackupConsistency { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_OracledbDatabase_BackupNodeHostName
        /// <summary>
        /// <para>
        /// Hostname of the node to use as the
        /// backup leader.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_OracledbDatabase_BackupNodeHostName { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_MssqlDatabase_BackupStreamCount
        /// <summary>
        /// <para>
        /// Number of parallel streams to use for
        /// the backup.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? TargetConfiguration_MssqlDatabase_BackupStreamCount { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure
        /// <summary>
        /// <para>
        /// Specifies whether to continue
        /// the backup if the pre-backup script fails.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_MssqlServer_Endpoint
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_MssqlServer_Endpoint { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_OracledbCluster_Endpoint
        /// <summary>
        /// <para>
        /// SCAN endpoint used to connect to the cluster.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_OracledbCluster_Endpoint { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_OracledbServer_Endpoint
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_OracledbServer_Endpoint { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_ServerHost_Endpoint
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_ServerHost_Endpoint { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareEsxi_Endpoint
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_VmwareEsxi_Endpoint { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareVcenter_Endpoint
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_VmwareVcenter_Endpoint { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_MssqlDatabase_FullBackupAfterDay
        /// <summary>
        /// <para>
        /// A required threshold, in days, that
        /// decides whether a backup job takes a full or an incremental backup. When an on-demand
        /// or scheduled backup job runs, the job takes a full backup if the target's most recent
        /// full backup is older than this many days; otherwise it takes an incremental backup,
        /// falling back to a full backup if an incremental is not possible.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_MssqlDatabase_FullBackupAfterDays")]
        public System.Int32? TargetConfiguration_MssqlDatabase_FullBackupAfterDay { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_OracledbDatabase_FullBackupAfterDay
        /// <summary>
        /// <para>
        /// A required threshold, in days, that
        /// decides whether a backup job takes a full or an incremental backup. When an on-demand
        /// or scheduled backup job runs, the job takes a full backup if the target's most recent
        /// full backup is older than this many days; otherwise it takes an incremental backup,
        /// falling back to a full backup if an incremental is not possible.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_OracledbDatabase_FullBackupAfterDays")]
        public System.Int32? TargetConfiguration_OracledbDatabase_FullBackupAfterDay { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression
        /// <summary>
        /// <para>
        /// An optional schedule
        /// expression that decides whether a backup job takes a full or an incremental backup.
        /// When a backup job runs, the job takes a full backup if none has been taken since the
        /// most recent point this expression matched. It is evaluated alongside `FullBackupAfterDays`;
        /// if either matches, a full backup is taken. This is not a backup schedule and does
        /// not start backup jobs. Only cron expressions are supported. Example: `cron(0 3 ? *
        /// SUN *)` for every Sunday at 03:00 UTC.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression
        /// <summary>
        /// <para>
        /// An optional schedule
        /// expression that decides whether a backup job takes a full or an incremental backup.
        /// When a backup job runs, the job takes a full backup if none has been taken since the
        /// most recent point this expression matched. It is evaluated alongside `FullBackupAfterDays`;
        /// if either matches, a full backup is taken. This is not a backup schedule and does
        /// not start backup jobs. Only cron expressions are supported. Example: `cron(0 3 ? *
        /// SUN *)` for every Sunday at 03:00 UTC.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_MssqlDatabase_IsCopyOnlyFull
        /// <summary>
        /// <para>
        /// Whether to take a copy-only backup, which
        /// does not disturb the normal backup sequence (it does not reset the differential base
        /// or truncate the transaction log). Used during migration from another backup solution.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? TargetConfiguration_MssqlDatabase_IsCopyOnlyFull { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute
        /// <summary>
        /// <para>
        /// If log backup is enabled,
        /// the frequency for log backup in minutes
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinutes")]
        public System.Int32? TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute
        /// <summary>
        /// <para>
        /// If log backup is enabled,
        /// the frequency for log backup in minutes
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinutes")]
        public System.Int32? TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour
        /// <summary>
        /// <para>
        /// The log retention period for
        /// the host in hours.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHours")]
        public System.Int32? TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore
        /// <summary>
        /// <para>
        /// Maximum number of concurrent
        /// backup streams per datastore.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore
        /// <summary>
        /// <para>
        /// Maximum number of concurrent
        /// backup streams per datastore.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup
        /// <summary>
        /// <para>
        /// Maximum number of VMs that can
        /// be backed up concurrently from a vCenter.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackups")]
        public System.Int32? ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB
        /// <summary>
        /// <para>
        /// Minimum GB of free datastore
        /// space required for a backup to proceed. Only one of percentage or GB may be passed.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB
        /// <summary>
        /// <para>
        /// Minimum GB of free datastore
        /// space required for a backup to proceed. Only one of percentage or GB may be passed.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage
        /// <summary>
        /// <para>
        /// Minimum percentage
        /// of free datastore space required for a backup to proceed. Only one of percentage or
        /// GB may be passed.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage
        /// <summary>
        /// <para>
        /// Minimum percentage
        /// of free datastore space required for a backup to proceed. Only one of percentage or
        /// GB may be passed.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// The name of the resource provider.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_NasShare_Protocol
        /// <summary>
        /// <para>
        /// The network protocol used to access the network-attached
        /// storage (NAS) share.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BackupExternal.NasProtocol")]
        public Amazon.BackupExternal.NasProtocol ProviderConfiguration_NasShare_Protocol { get; set; }
        #endregion
        
        #region Parameter ProviderType
        /// <summary>
        /// <para>
        /// The type of resource provider.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BackupExternal.ResourceProviderType")]
        public Amazon.BackupExternal.ResourceProviderType ProviderType { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam
        /// <summary>
        /// <para>
        /// The parameters to pass to the backup script.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParams")]
        public System.String TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam
        /// <summary>
        /// <para>
        /// The parameters to pass to the backup script.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParams")]
        public System.String TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath { get; set; }
        #endregion
        
        #region Parameter SecretConfigurationArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN)
        /// of the AWS Secrets Manager secret used to access the resource provider.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SecretConfigurationArn { get; set; }
        #endregion
        
        #region Parameter ProviderConfiguration_NasShare_SharePath
        /// <summary>
        /// <para>
        /// NAS share path (e.g., "10.0.0.1:/nfs_share"
        /// or "//10.0.0.1/smb_share").
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfiguration_NasShare_SharePath { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// The tags to associate with the resource provider.
        /// <para />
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
        
        #region Parameter TargetTagKeysToSync
        /// <summary>
        /// <para>
        /// The tag keys whose values are synchronized
        /// from external resources to their resource targets.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] TargetTagKeysToSync { get; set; }
        #endregion
        
        #region Parameter TargetTagsOnCreate
        /// <summary>
        /// <para>
        /// The tags to apply when the resource
        /// provider's resource targets are created.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable TargetTagsOnCreate { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute
        /// <summary>
        /// <para>
        /// The timeout for the backup script, in
        /// minutes.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinutes")]
        public System.Int32? TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute
        /// <summary>
        /// <para>
        /// The timeout for the backup script, in
        /// minutes.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinutes")]
        public System.Int32? TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// A unique, case-sensitive identifier that you
        /// provide to ensure that the request is idempotent.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Arn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BackupExternal.Model.CreateResourceProviderResponse).
        /// Specifying the name of a property of type Amazon.BackupExternal.Model.CreateResourceProviderResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Arn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ApplianceArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-BAKXResourceProvider (CreateResourceProvider)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BackupExternal.Model.CreateResourceProviderResponse, NewBAKXResourceProviderCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ApplianceArn = this.ApplianceArn;
            #if MODULAR
            if (this.ApplianceArn == null && ParameterWasBound(nameof(this.ApplianceArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ApplianceArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AutoDeleteNotFoundTargetsAfterDay = this.AutoDeleteNotFoundTargetsAfterDay;
            context.ClientToken = this.ClientToken;
            context.Name = this.Name;
            context.ProviderConfiguration_MssqlServer_Endpoint = this.ProviderConfiguration_MssqlServer_Endpoint;
            context.ProviderConfiguration_NasShare_Protocol = this.ProviderConfiguration_NasShare_Protocol;
            context.ProviderConfiguration_NasShare_SharePath = this.ProviderConfiguration_NasShare_SharePath;
            context.ProviderConfiguration_OracledbCluster_AlternativeEndpoint = this.ProviderConfiguration_OracledbCluster_AlternativeEndpoint;
            context.ProviderConfiguration_OracledbCluster_Endpoint = this.ProviderConfiguration_OracledbCluster_Endpoint;
            context.ProviderConfiguration_OracledbServer_Endpoint = this.ProviderConfiguration_OracledbServer_Endpoint;
            context.ProviderConfiguration_ServerHost_Endpoint = this.ProviderConfiguration_ServerHost_Endpoint;
            context.ProviderConfiguration_VmwareEsxi_Endpoint = this.ProviderConfiguration_VmwareEsxi_Endpoint;
            context.ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore = this.ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore;
            context.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB = this.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB;
            context.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage = this.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage;
            context.ProviderConfiguration_VmwareVcenter_Endpoint = this.ProviderConfiguration_VmwareVcenter_Endpoint;
            context.ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore = this.ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore;
            context.ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup = this.ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup;
            context.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB = this.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB;
            context.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage = this.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage;
            context.ProviderType = this.ProviderType;
            #if MODULAR
            if (this.ProviderType == null && ParameterWasBound(nameof(this.ProviderType)))
            {
                WriteWarning("You are passing $null as a value for parameter ProviderType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SecretConfigurationArn = this.SecretConfigurationArn;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.TargetConfiguration_MssqlDatabase_BackupStreamCount = this.TargetConfiguration_MssqlDatabase_BackupStreamCount;
            context.TargetConfiguration_MssqlDatabase_FullBackupAfterDay = this.TargetConfiguration_MssqlDatabase_FullBackupAfterDay;
            context.TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression = this.TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression;
            context.TargetConfiguration_MssqlDatabase_IsCopyOnlyFull = this.TargetConfiguration_MssqlDatabase_IsCopyOnlyFull;
            context.TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute = this.TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute;
            context.TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer = this.TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer;
            context.TargetConfiguration_OracledbDatabase_BackupChannelCount = this.TargetConfiguration_OracledbDatabase_BackupChannelCount;
            context.TargetConfiguration_OracledbDatabase_BackupNodeHostName = this.TargetConfiguration_OracledbDatabase_BackupNodeHostName;
            context.TargetConfiguration_OracledbDatabase_FullBackupAfterDay = this.TargetConfiguration_OracledbDatabase_FullBackupAfterDay;
            context.TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression = this.TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression;
            context.TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute = this.TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute;
            context.TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour = this.TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour;
            context.TargetConfiguration_ServerFilesystem_BackupConsistency = this.TargetConfiguration_ServerFilesystem_BackupConsistency;
            context.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam = this.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam;
            context.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath = this.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath;
            context.TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute = this.TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute;
            context.TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure = this.TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure;
            context.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam = this.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam;
            context.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath = this.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath;
            context.TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute = this.TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute;
            context.TargetConfiguration_VmwareVm_BackupConsistency = this.TargetConfiguration_VmwareVm_BackupConsistency;
            if (this.TargetTagKeysToSync != null)
            {
                context.TargetTagKeysToSync = new List<System.String>(this.TargetTagKeysToSync);
            }
            if (this.TargetTagsOnCreate != null)
            {
                context.TargetTagsOnCreate = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.TargetTagsOnCreate.Keys)
                {
                    context.TargetTagsOnCreate.Add((String)hashKey, (System.String)(this.TargetTagsOnCreate[hashKey]));
                }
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
            var request = new Amazon.BackupExternal.Model.CreateResourceProviderRequest();
            
            if (cmdletContext.ApplianceArn != null)
            {
                request.ApplianceArn = cmdletContext.ApplianceArn;
            }
            if (cmdletContext.AutoDeleteNotFoundTargetsAfterDay != null)
            {
                request.AutoDeleteNotFoundTargetsAfterDays = cmdletContext.AutoDeleteNotFoundTargetsAfterDay.Value;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate ProviderConfiguration
            var requestProviderConfigurationIsNull = true;
            request.ProviderConfiguration = new Amazon.BackupExternal.Model.ResourceProviderConfiguration();
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForMssqlServer requestProviderConfiguration_providerConfiguration_MssqlServer = null;
            
             // populate MssqlServer
            var requestProviderConfiguration_providerConfiguration_MssqlServerIsNull = true;
            requestProviderConfiguration_providerConfiguration_MssqlServer = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForMssqlServer();
            System.String requestProviderConfiguration_providerConfiguration_MssqlServer_providerConfiguration_MssqlServer_Endpoint = null;
            if (cmdletContext.ProviderConfiguration_MssqlServer_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_MssqlServer_providerConfiguration_MssqlServer_Endpoint = cmdletContext.ProviderConfiguration_MssqlServer_Endpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_MssqlServer_providerConfiguration_MssqlServer_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_MssqlServer.Endpoint = requestProviderConfiguration_providerConfiguration_MssqlServer_providerConfiguration_MssqlServer_Endpoint;
                requestProviderConfiguration_providerConfiguration_MssqlServerIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_MssqlServer should be set to null
            if (requestProviderConfiguration_providerConfiguration_MssqlServerIsNull)
            {
                requestProviderConfiguration_providerConfiguration_MssqlServer = null;
            }
            if (requestProviderConfiguration_providerConfiguration_MssqlServer != null)
            {
                request.ProviderConfiguration.MssqlServer = requestProviderConfiguration_providerConfiguration_MssqlServer;
                requestProviderConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForOracledbServer requestProviderConfiguration_providerConfiguration_OracledbServer = null;
            
             // populate OracledbServer
            var requestProviderConfiguration_providerConfiguration_OracledbServerIsNull = true;
            requestProviderConfiguration_providerConfiguration_OracledbServer = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForOracledbServer();
            System.String requestProviderConfiguration_providerConfiguration_OracledbServer_providerConfiguration_OracledbServer_Endpoint = null;
            if (cmdletContext.ProviderConfiguration_OracledbServer_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_OracledbServer_providerConfiguration_OracledbServer_Endpoint = cmdletContext.ProviderConfiguration_OracledbServer_Endpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_OracledbServer_providerConfiguration_OracledbServer_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_OracledbServer.Endpoint = requestProviderConfiguration_providerConfiguration_OracledbServer_providerConfiguration_OracledbServer_Endpoint;
                requestProviderConfiguration_providerConfiguration_OracledbServerIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_OracledbServer should be set to null
            if (requestProviderConfiguration_providerConfiguration_OracledbServerIsNull)
            {
                requestProviderConfiguration_providerConfiguration_OracledbServer = null;
            }
            if (requestProviderConfiguration_providerConfiguration_OracledbServer != null)
            {
                request.ProviderConfiguration.OracledbServer = requestProviderConfiguration_providerConfiguration_OracledbServer;
                requestProviderConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForServerHost requestProviderConfiguration_providerConfiguration_ServerHost = null;
            
             // populate ServerHost
            var requestProviderConfiguration_providerConfiguration_ServerHostIsNull = true;
            requestProviderConfiguration_providerConfiguration_ServerHost = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForServerHost();
            System.String requestProviderConfiguration_providerConfiguration_ServerHost_providerConfiguration_ServerHost_Endpoint = null;
            if (cmdletContext.ProviderConfiguration_ServerHost_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_ServerHost_providerConfiguration_ServerHost_Endpoint = cmdletContext.ProviderConfiguration_ServerHost_Endpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_ServerHost_providerConfiguration_ServerHost_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_ServerHost.Endpoint = requestProviderConfiguration_providerConfiguration_ServerHost_providerConfiguration_ServerHost_Endpoint;
                requestProviderConfiguration_providerConfiguration_ServerHostIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_ServerHost should be set to null
            if (requestProviderConfiguration_providerConfiguration_ServerHostIsNull)
            {
                requestProviderConfiguration_providerConfiguration_ServerHost = null;
            }
            if (requestProviderConfiguration_providerConfiguration_ServerHost != null)
            {
                request.ProviderConfiguration.ServerHost = requestProviderConfiguration_providerConfiguration_ServerHost;
                requestProviderConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForNasShare requestProviderConfiguration_providerConfiguration_NasShare = null;
            
             // populate NasShare
            var requestProviderConfiguration_providerConfiguration_NasShareIsNull = true;
            requestProviderConfiguration_providerConfiguration_NasShare = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForNasShare();
            Amazon.BackupExternal.NasProtocol requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_Protocol = null;
            if (cmdletContext.ProviderConfiguration_NasShare_Protocol != null)
            {
                requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_Protocol = cmdletContext.ProviderConfiguration_NasShare_Protocol;
            }
            if (requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_Protocol != null)
            {
                requestProviderConfiguration_providerConfiguration_NasShare.Protocol = requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_Protocol;
                requestProviderConfiguration_providerConfiguration_NasShareIsNull = false;
            }
            System.String requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_SharePath = null;
            if (cmdletContext.ProviderConfiguration_NasShare_SharePath != null)
            {
                requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_SharePath = cmdletContext.ProviderConfiguration_NasShare_SharePath;
            }
            if (requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_SharePath != null)
            {
                requestProviderConfiguration_providerConfiguration_NasShare.SharePath = requestProviderConfiguration_providerConfiguration_NasShare_providerConfiguration_NasShare_SharePath;
                requestProviderConfiguration_providerConfiguration_NasShareIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_NasShare should be set to null
            if (requestProviderConfiguration_providerConfiguration_NasShareIsNull)
            {
                requestProviderConfiguration_providerConfiguration_NasShare = null;
            }
            if (requestProviderConfiguration_providerConfiguration_NasShare != null)
            {
                request.ProviderConfiguration.NasShare = requestProviderConfiguration_providerConfiguration_NasShare;
                requestProviderConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForOracledbCluster requestProviderConfiguration_providerConfiguration_OracledbCluster = null;
            
             // populate OracledbCluster
            var requestProviderConfiguration_providerConfiguration_OracledbClusterIsNull = true;
            requestProviderConfiguration_providerConfiguration_OracledbCluster = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForOracledbCluster();
            System.String requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_AlternativeEndpoint = null;
            if (cmdletContext.ProviderConfiguration_OracledbCluster_AlternativeEndpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_AlternativeEndpoint = cmdletContext.ProviderConfiguration_OracledbCluster_AlternativeEndpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_AlternativeEndpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_OracledbCluster.AlternativeEndpoint = requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_AlternativeEndpoint;
                requestProviderConfiguration_providerConfiguration_OracledbClusterIsNull = false;
            }
            System.String requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_Endpoint = null;
            if (cmdletContext.ProviderConfiguration_OracledbCluster_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_Endpoint = cmdletContext.ProviderConfiguration_OracledbCluster_Endpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_OracledbCluster.Endpoint = requestProviderConfiguration_providerConfiguration_OracledbCluster_providerConfiguration_OracledbCluster_Endpoint;
                requestProviderConfiguration_providerConfiguration_OracledbClusterIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_OracledbCluster should be set to null
            if (requestProviderConfiguration_providerConfiguration_OracledbClusterIsNull)
            {
                requestProviderConfiguration_providerConfiguration_OracledbCluster = null;
            }
            if (requestProviderConfiguration_providerConfiguration_OracledbCluster != null)
            {
                request.ProviderConfiguration.OracledbCluster = requestProviderConfiguration_providerConfiguration_OracledbCluster;
                requestProviderConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForVmwareEsxi requestProviderConfiguration_providerConfiguration_VmwareEsxi = null;
            
             // populate VmwareEsxi
            var requestProviderConfiguration_providerConfiguration_VmwareEsxiIsNull = true;
            requestProviderConfiguration_providerConfiguration_VmwareEsxi = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForVmwareEsxi();
            System.String requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_Endpoint = null;
            if (cmdletContext.ProviderConfiguration_VmwareEsxi_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_Endpoint = cmdletContext.ProviderConfiguration_VmwareEsxi_Endpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi.Endpoint = requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_Endpoint;
                requestProviderConfiguration_providerConfiguration_VmwareEsxiIsNull = false;
            }
            System.Int32? requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore = null;
            if (cmdletContext.ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore = cmdletContext.ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi.MaxConcurrentStreamsPerDatastore = requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore.Value;
                requestProviderConfiguration_providerConfiguration_VmwareEsxiIsNull = false;
            }
            System.Double? requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB = null;
            if (cmdletContext.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB = cmdletContext.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi.MinFreeDatastoreSpaceForBackupGB = requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB.Value;
                requestProviderConfiguration_providerConfiguration_VmwareEsxiIsNull = false;
            }
            System.Double? requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage = null;
            if (cmdletContext.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage = cmdletContext.ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi.MinFreeDatastoreSpaceForBackupPercentage = requestProviderConfiguration_providerConfiguration_VmwareEsxi_providerConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage.Value;
                requestProviderConfiguration_providerConfiguration_VmwareEsxiIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_VmwareEsxi should be set to null
            if (requestProviderConfiguration_providerConfiguration_VmwareEsxiIsNull)
            {
                requestProviderConfiguration_providerConfiguration_VmwareEsxi = null;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareEsxi != null)
            {
                request.ProviderConfiguration.VmwareEsxi = requestProviderConfiguration_providerConfiguration_VmwareEsxi;
                requestProviderConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceProviderConfigurationForVmwareVcenter requestProviderConfiguration_providerConfiguration_VmwareVcenter = null;
            
             // populate VmwareVcenter
            var requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull = true;
            requestProviderConfiguration_providerConfiguration_VmwareVcenter = new Amazon.BackupExternal.Model.ResourceProviderConfigurationForVmwareVcenter();
            System.String requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_Endpoint = null;
            if (cmdletContext.ProviderConfiguration_VmwareVcenter_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_Endpoint = cmdletContext.ProviderConfiguration_VmwareVcenter_Endpoint;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_Endpoint != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter.Endpoint = requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_Endpoint;
                requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull = false;
            }
            System.Int32? requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore = null;
            if (cmdletContext.ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore = cmdletContext.ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter.MaxConcurrentStreamsPerDatastore = requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore.Value;
                requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull = false;
            }
            System.Int32? requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentVmBackup = null;
            if (cmdletContext.ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentVmBackup = cmdletContext.ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentVmBackup != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter.MaxConcurrentVmBackups = requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MaxConcurrentVmBackup.Value;
                requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull = false;
            }
            System.Double? requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB = null;
            if (cmdletContext.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB = cmdletContext.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter.MinFreeDatastoreSpaceForBackupGB = requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB.Value;
                requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull = false;
            }
            System.Double? requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage = null;
            if (cmdletContext.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage = cmdletContext.ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage.Value;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage != null)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter.MinFreeDatastoreSpaceForBackupPercentage = requestProviderConfiguration_providerConfiguration_VmwareVcenter_providerConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage.Value;
                requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull = false;
            }
             // determine if requestProviderConfiguration_providerConfiguration_VmwareVcenter should be set to null
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenterIsNull)
            {
                requestProviderConfiguration_providerConfiguration_VmwareVcenter = null;
            }
            if (requestProviderConfiguration_providerConfiguration_VmwareVcenter != null)
            {
                request.ProviderConfiguration.VmwareVcenter = requestProviderConfiguration_providerConfiguration_VmwareVcenter;
                requestProviderConfigurationIsNull = false;
            }
             // determine if request.ProviderConfiguration should be set to null
            if (requestProviderConfigurationIsNull)
            {
                request.ProviderConfiguration = null;
            }
            if (cmdletContext.ProviderType != null)
            {
                request.ProviderType = cmdletContext.ProviderType;
            }
            if (cmdletContext.SecretConfigurationArn != null)
            {
                request.SecretConfigurationArn = cmdletContext.SecretConfigurationArn;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate TargetConfiguration
            var requestTargetConfigurationIsNull = true;
            request.TargetConfiguration = new Amazon.BackupExternal.Model.ResourceTargetConfigurations();
            Amazon.BackupExternal.Model.ResourceTargetConfigurationForNasFilesystem requestTargetConfiguration_targetConfiguration_NasFilesystem = null;
            
             // populate NasFilesystem
            var requestTargetConfiguration_targetConfiguration_NasFilesystemIsNull = true;
            requestTargetConfiguration_targetConfiguration_NasFilesystem = new Amazon.BackupExternal.Model.ResourceTargetConfigurationForNasFilesystem();
            System.Boolean? requestTargetConfiguration_targetConfiguration_NasFilesystem_targetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer = null;
            if (cmdletContext.TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer != null)
            {
                requestTargetConfiguration_targetConfiguration_NasFilesystem_targetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer = cmdletContext.TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_NasFilesystem_targetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer != null)
            {
                requestTargetConfiguration_targetConfiguration_NasFilesystem.AllowUnencryptedDataTransfer = requestTargetConfiguration_targetConfiguration_NasFilesystem_targetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer.Value;
                requestTargetConfiguration_targetConfiguration_NasFilesystemIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_NasFilesystem should be set to null
            if (requestTargetConfiguration_targetConfiguration_NasFilesystemIsNull)
            {
                requestTargetConfiguration_targetConfiguration_NasFilesystem = null;
            }
            if (requestTargetConfiguration_targetConfiguration_NasFilesystem != null)
            {
                request.TargetConfiguration.NasFilesystem = requestTargetConfiguration_targetConfiguration_NasFilesystem;
                requestTargetConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceTargetConfigurationForVmwareVm requestTargetConfiguration_targetConfiguration_VmwareVm = null;
            
             // populate VmwareVm
            var requestTargetConfiguration_targetConfiguration_VmwareVmIsNull = true;
            requestTargetConfiguration_targetConfiguration_VmwareVm = new Amazon.BackupExternal.Model.ResourceTargetConfigurationForVmwareVm();
            Amazon.BackupExternal.VmwareVmBackupConsistency requestTargetConfiguration_targetConfiguration_VmwareVm_targetConfiguration_VmwareVm_BackupConsistency = null;
            if (cmdletContext.TargetConfiguration_VmwareVm_BackupConsistency != null)
            {
                requestTargetConfiguration_targetConfiguration_VmwareVm_targetConfiguration_VmwareVm_BackupConsistency = cmdletContext.TargetConfiguration_VmwareVm_BackupConsistency;
            }
            if (requestTargetConfiguration_targetConfiguration_VmwareVm_targetConfiguration_VmwareVm_BackupConsistency != null)
            {
                requestTargetConfiguration_targetConfiguration_VmwareVm.BackupConsistency = requestTargetConfiguration_targetConfiguration_VmwareVm_targetConfiguration_VmwareVm_BackupConsistency;
                requestTargetConfiguration_targetConfiguration_VmwareVmIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_VmwareVm should be set to null
            if (requestTargetConfiguration_targetConfiguration_VmwareVmIsNull)
            {
                requestTargetConfiguration_targetConfiguration_VmwareVm = null;
            }
            if (requestTargetConfiguration_targetConfiguration_VmwareVm != null)
            {
                request.TargetConfiguration.VmwareVm = requestTargetConfiguration_targetConfiguration_VmwareVm;
                requestTargetConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceTargetConfigurationForServerFilesystem requestTargetConfiguration_targetConfiguration_ServerFilesystem = null;
            
             // populate ServerFilesystem
            var requestTargetConfiguration_targetConfiguration_ServerFilesystemIsNull = true;
            requestTargetConfiguration_targetConfiguration_ServerFilesystem = new Amazon.BackupExternal.Model.ResourceTargetConfigurationForServerFilesystem();
            Amazon.BackupExternal.ServerFilesystemBackupConsistency requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_BackupConsistency = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_BackupConsistency != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_BackupConsistency = cmdletContext.TargetConfiguration_ServerFilesystem_BackupConsistency;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_BackupConsistency != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem.BackupConsistency = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_BackupConsistency;
                requestTargetConfiguration_targetConfiguration_ServerFilesystemIsNull = false;
            }
            Amazon.BackupExternal.Model.ServerFilesystemPostBackupScript requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript = null;
            
             // populate PostBackupScript
            var requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScriptIsNull = true;
            requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript = new Amazon.BackupExternal.Model.ServerFilesystemPostBackupScript();
            System.String requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam = cmdletContext.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript.ScriptParams = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScriptIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath = cmdletContext.TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript.ScriptPath = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScriptIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute = cmdletContext.TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript.TimeoutInMinutes = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript_targetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute.Value;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScriptIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript should be set to null
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScriptIsNull)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript = null;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem.PostBackupScript = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PostBackupScript;
                requestTargetConfiguration_targetConfiguration_ServerFilesystemIsNull = false;
            }
            Amazon.BackupExternal.Model.ServerFilesystemPreBackupScript requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript = null;
            
             // populate PreBackupScript
            var requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScriptIsNull = true;
            requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript = new Amazon.BackupExternal.Model.ServerFilesystemPreBackupScript();
            System.Boolean? requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure = cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript.ContinueBackupOnScriptFailure = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure.Value;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScriptIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam = cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript.ScriptParams = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScriptIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath = cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript.ScriptPath = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScriptIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute = null;
            if (cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute = cmdletContext.TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript.TimeoutInMinutes = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript_targetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute.Value;
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScriptIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript should be set to null
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScriptIsNull)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript = null;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript != null)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem.PreBackupScript = requestTargetConfiguration_targetConfiguration_ServerFilesystem_targetConfiguration_ServerFilesystem_PreBackupScript;
                requestTargetConfiguration_targetConfiguration_ServerFilesystemIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_ServerFilesystem should be set to null
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystemIsNull)
            {
                requestTargetConfiguration_targetConfiguration_ServerFilesystem = null;
            }
            if (requestTargetConfiguration_targetConfiguration_ServerFilesystem != null)
            {
                request.TargetConfiguration.ServerFilesystem = requestTargetConfiguration_targetConfiguration_ServerFilesystem;
                requestTargetConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceTargetConfigurationForMssqlDatabase requestTargetConfiguration_targetConfiguration_MssqlDatabase = null;
            
             // populate MssqlDatabase
            var requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull = true;
            requestTargetConfiguration_targetConfiguration_MssqlDatabase = new Amazon.BackupExternal.Model.ResourceTargetConfigurationForMssqlDatabase();
            System.Int32? requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_BackupStreamCount = null;
            if (cmdletContext.TargetConfiguration_MssqlDatabase_BackupStreamCount != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_BackupStreamCount = cmdletContext.TargetConfiguration_MssqlDatabase_BackupStreamCount.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_BackupStreamCount != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase.BackupStreamCount = requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_BackupStreamCount.Value;
                requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterDay = null;
            if (cmdletContext.TargetConfiguration_MssqlDatabase_FullBackupAfterDay != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterDay = cmdletContext.TargetConfiguration_MssqlDatabase_FullBackupAfterDay.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterDay != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase.FullBackupAfterDays = requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterDay.Value;
                requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression = null;
            if (cmdletContext.TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression = cmdletContext.TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression;
            }
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase.FullBackupAfterScheduleExpression = requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression;
                requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull = false;
            }
            System.Boolean? requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_IsCopyOnlyFull = null;
            if (cmdletContext.TargetConfiguration_MssqlDatabase_IsCopyOnlyFull != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_IsCopyOnlyFull = cmdletContext.TargetConfiguration_MssqlDatabase_IsCopyOnlyFull.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_IsCopyOnlyFull != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase.IsCopyOnlyFull = requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_IsCopyOnlyFull.Value;
                requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute = null;
            if (cmdletContext.TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute = cmdletContext.TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase.LogBackupFrequencyInMinutes = requestTargetConfiguration_targetConfiguration_MssqlDatabase_targetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute.Value;
                requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_MssqlDatabase should be set to null
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabaseIsNull)
            {
                requestTargetConfiguration_targetConfiguration_MssqlDatabase = null;
            }
            if (requestTargetConfiguration_targetConfiguration_MssqlDatabase != null)
            {
                request.TargetConfiguration.MssqlDatabase = requestTargetConfiguration_targetConfiguration_MssqlDatabase;
                requestTargetConfigurationIsNull = false;
            }
            Amazon.BackupExternal.Model.ResourceTargetConfigurationForOracledbDatabase requestTargetConfiguration_targetConfiguration_OracledbDatabase = null;
            
             // populate OracledbDatabase
            var requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = true;
            requestTargetConfiguration_targetConfiguration_OracledbDatabase = new Amazon.BackupExternal.Model.ResourceTargetConfigurationForOracledbDatabase();
            System.Int32? requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupChannelCount = null;
            if (cmdletContext.TargetConfiguration_OracledbDatabase_BackupChannelCount != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupChannelCount = cmdletContext.TargetConfiguration_OracledbDatabase_BackupChannelCount.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupChannelCount != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase.BackupChannelCount = requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupChannelCount.Value;
                requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupNodeHostName = null;
            if (cmdletContext.TargetConfiguration_OracledbDatabase_BackupNodeHostName != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupNodeHostName = cmdletContext.TargetConfiguration_OracledbDatabase_BackupNodeHostName;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupNodeHostName != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase.BackupNodeHostName = requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_BackupNodeHostName;
                requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterDay = null;
            if (cmdletContext.TargetConfiguration_OracledbDatabase_FullBackupAfterDay != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterDay = cmdletContext.TargetConfiguration_OracledbDatabase_FullBackupAfterDay.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterDay != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase.FullBackupAfterDays = requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterDay.Value;
                requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression = null;
            if (cmdletContext.TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression = cmdletContext.TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase.FullBackupAfterScheduleExpression = requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression;
                requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute = null;
            if (cmdletContext.TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute = cmdletContext.TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase.LogBackupFrequencyInMinutes = requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute.Value;
                requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogRetentionOnHostInHour = null;
            if (cmdletContext.TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogRetentionOnHostInHour = cmdletContext.TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogRetentionOnHostInHour != null)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase.LogRetentionOnHostInHours = requestTargetConfiguration_targetConfiguration_OracledbDatabase_targetConfiguration_OracledbDatabase_LogRetentionOnHostInHour.Value;
                requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_OracledbDatabase should be set to null
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabaseIsNull)
            {
                requestTargetConfiguration_targetConfiguration_OracledbDatabase = null;
            }
            if (requestTargetConfiguration_targetConfiguration_OracledbDatabase != null)
            {
                request.TargetConfiguration.OracledbDatabase = requestTargetConfiguration_targetConfiguration_OracledbDatabase;
                requestTargetConfigurationIsNull = false;
            }
             // determine if request.TargetConfiguration should be set to null
            if (requestTargetConfigurationIsNull)
            {
                request.TargetConfiguration = null;
            }
            if (cmdletContext.TargetTagKeysToSync != null)
            {
                request.TargetTagKeysToSync = cmdletContext.TargetTagKeysToSync;
            }
            if (cmdletContext.TargetTagsOnCreate != null)
            {
                request.TargetTagsOnCreate = cmdletContext.TargetTagsOnCreate;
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
        
        private Amazon.BackupExternal.Model.CreateResourceProviderResponse CallAWSServiceOperation(IAmazonBackupExternal client, Amazon.BackupExternal.Model.CreateResourceProviderRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Backup External", "CreateResourceProvider");
            try
            {
                return client.CreateResourceProviderAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ApplianceArn { get; set; }
            public System.Int32? AutoDeleteNotFoundTargetsAfterDay { get; set; }
            public System.String ClientToken { get; set; }
            public System.String Name { get; set; }
            public System.String ProviderConfiguration_MssqlServer_Endpoint { get; set; }
            public Amazon.BackupExternal.NasProtocol ProviderConfiguration_NasShare_Protocol { get; set; }
            public System.String ProviderConfiguration_NasShare_SharePath { get; set; }
            public System.String ProviderConfiguration_OracledbCluster_AlternativeEndpoint { get; set; }
            public System.String ProviderConfiguration_OracledbCluster_Endpoint { get; set; }
            public System.String ProviderConfiguration_OracledbServer_Endpoint { get; set; }
            public System.String ProviderConfiguration_ServerHost_Endpoint { get; set; }
            public System.String ProviderConfiguration_VmwareEsxi_Endpoint { get; set; }
            public System.Int32? ProviderConfiguration_VmwareEsxi_MaxConcurrentStreamsPerDatastore { get; set; }
            public System.Double? ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupGB { get; set; }
            public System.Double? ProviderConfiguration_VmwareEsxi_MinFreeDatastoreSpaceForBackupPercentage { get; set; }
            public System.String ProviderConfiguration_VmwareVcenter_Endpoint { get; set; }
            public System.Int32? ProviderConfiguration_VmwareVcenter_MaxConcurrentStreamsPerDatastore { get; set; }
            public System.Int32? ProviderConfiguration_VmwareVcenter_MaxConcurrentVmBackup { get; set; }
            public System.Double? ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupGB { get; set; }
            public System.Double? ProviderConfiguration_VmwareVcenter_MinFreeDatastoreSpaceForBackupPercentage { get; set; }
            public Amazon.BackupExternal.ResourceProviderType ProviderType { get; set; }
            public System.String SecretConfigurationArn { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Int32? TargetConfiguration_MssqlDatabase_BackupStreamCount { get; set; }
            public System.Int32? TargetConfiguration_MssqlDatabase_FullBackupAfterDay { get; set; }
            public System.String TargetConfiguration_MssqlDatabase_FullBackupAfterScheduleExpression { get; set; }
            public System.Boolean? TargetConfiguration_MssqlDatabase_IsCopyOnlyFull { get; set; }
            public System.Int32? TargetConfiguration_MssqlDatabase_LogBackupFrequencyInMinute { get; set; }
            public System.Boolean? TargetConfiguration_NasFilesystem_AllowUnencryptedDataTransfer { get; set; }
            public System.Int32? TargetConfiguration_OracledbDatabase_BackupChannelCount { get; set; }
            public System.String TargetConfiguration_OracledbDatabase_BackupNodeHostName { get; set; }
            public System.Int32? TargetConfiguration_OracledbDatabase_FullBackupAfterDay { get; set; }
            public System.String TargetConfiguration_OracledbDatabase_FullBackupAfterScheduleExpression { get; set; }
            public System.Int32? TargetConfiguration_OracledbDatabase_LogBackupFrequencyInMinute { get; set; }
            public System.Int32? TargetConfiguration_OracledbDatabase_LogRetentionOnHostInHour { get; set; }
            public Amazon.BackupExternal.ServerFilesystemBackupConsistency TargetConfiguration_ServerFilesystem_BackupConsistency { get; set; }
            public System.String TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptParam { get; set; }
            public System.String TargetConfiguration_ServerFilesystem_PostBackupScript_ScriptPath { get; set; }
            public System.Int32? TargetConfiguration_ServerFilesystem_PostBackupScript_TimeoutInMinute { get; set; }
            public System.Boolean? TargetConfiguration_ServerFilesystem_PreBackupScript_ContinueBackupOnScriptFailure { get; set; }
            public System.String TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptParam { get; set; }
            public System.String TargetConfiguration_ServerFilesystem_PreBackupScript_ScriptPath { get; set; }
            public System.Int32? TargetConfiguration_ServerFilesystem_PreBackupScript_TimeoutInMinute { get; set; }
            public Amazon.BackupExternal.VmwareVmBackupConsistency TargetConfiguration_VmwareVm_BackupConsistency { get; set; }
            public List<System.String> TargetTagKeysToSync { get; set; }
            public Dictionary<System.String, System.String> TargetTagsOnCreate { get; set; }
            public System.Func<Amazon.BackupExternal.Model.CreateResourceProviderResponse, NewBAKXResourceProviderCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Arn;
        }
        
    }
}
