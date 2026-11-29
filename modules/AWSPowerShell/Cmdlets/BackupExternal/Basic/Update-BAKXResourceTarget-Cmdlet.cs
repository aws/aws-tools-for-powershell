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
    /// Updates the name or backup configuration of the specified resource target.
    /// </summary>
    [Cmdlet("Update", "BAKXResourceTarget", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Backup External UpdateResourceTarget API operation.", Operation = new[] {"UpdateResourceTarget"}, SelectReturnType = typeof(Amazon.BackupExternal.Model.UpdateResourceTargetResponse))]
    [AWSCmdletOutput("None or Amazon.BackupExternal.Model.UpdateResourceTargetResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.BackupExternal.Model.UpdateResourceTargetResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateBAKXResourceTargetCmdlet : AmazonBackupExternalClientCmdlet, IExecutor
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
        
        #region Parameter Arn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the resource target.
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
        public System.String Arn { get; set; }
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
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// The name of the resource target.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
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
        
        #region Parameter TargetConfigurationSource
        /// <summary>
        /// <para>
        /// The source of the resource target's
        /// backup configuration.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BackupExternal.ResourceTargetConfigurationSource")]
        public Amazon.BackupExternal.ResourceTargetConfigurationSource TargetConfigurationSource { get; set; }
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BackupExternal.Model.UpdateResourceTargetResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Arn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-BAKXResourceTarget (UpdateResourceTarget)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BackupExternal.Model.UpdateResourceTargetResponse, UpdateBAKXResourceTargetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Arn = this.Arn;
            #if MODULAR
            if (this.Arn == null && ParameterWasBound(nameof(this.Arn)))
            {
                WriteWarning("You are passing $null as a value for parameter Arn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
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
            context.TargetConfigurationSource = this.TargetConfigurationSource;
            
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
            var request = new Amazon.BackupExternal.Model.UpdateResourceTargetRequest();
            
            if (cmdletContext.Arn != null)
            {
                request.Arn = cmdletContext.Arn;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate TargetConfiguration
            var requestTargetConfigurationIsNull = true;
            request.TargetConfiguration = new Amazon.BackupExternal.Model.ResourceTargetConfiguration();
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
            if (cmdletContext.TargetConfigurationSource != null)
            {
                request.TargetConfigurationSource = cmdletContext.TargetConfigurationSource;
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
        
        private Amazon.BackupExternal.Model.UpdateResourceTargetResponse CallAWSServiceOperation(IAmazonBackupExternal client, Amazon.BackupExternal.Model.UpdateResourceTargetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Backup External", "UpdateResourceTarget");
            try
            {
                return client.UpdateResourceTargetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Arn { get; set; }
            public System.String Name { get; set; }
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
            public Amazon.BackupExternal.ResourceTargetConfigurationSource TargetConfigurationSource { get; set; }
            public System.Func<Amazon.BackupExternal.Model.UpdateResourceTargetResponse, UpdateBAKXResourceTargetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
