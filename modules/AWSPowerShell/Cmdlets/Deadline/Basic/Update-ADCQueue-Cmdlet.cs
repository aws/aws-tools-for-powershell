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
using Amazon.Deadline;
using Amazon.Deadline.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ADC
{
    /// <summary>
    /// Updates a queue.
    /// </summary>
    [Cmdlet("Update", "ADCQueue", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWSDeadlineCloud UpdateQueue API operation.", Operation = new[] {"UpdateQueue"}, SelectReturnType = typeof(Amazon.Deadline.Model.UpdateQueueResponse))]
    [AWSCmdletOutput("None or Amazon.Deadline.Model.UpdateQueueResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.Deadline.Model.UpdateQueueResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateADCQueueCmdlet : AmazonDeadlineClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AllowedStorageProfileIdsToAdd
        /// <summary>
        /// <para>
        /// The storage profile IDs
        /// to add.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] AllowedStorageProfileIdsToAdd { get; set; }
        #endregion
        
        #region Parameter AllowedStorageProfileIdsToRemove
        /// <summary>
        /// <para>
        /// The storage profile ID
        /// to remove.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] AllowedStorageProfileIdsToRemove { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst
        /// <summary>
        /// <para>
        /// Jobs at the maximum priority (100)
        /// are always scheduled before other jobs, regardless of the weighted scheduling formula.
        /// If multiple jobs have priority 100, ties are broken using the standard weighted formula.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Deadline.Model.SchedulingMaxPriorityOverrideAlwaysScheduleFirst SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast
        /// <summary>
        /// <para>
        /// Jobs at the minimum priority (0) are
        /// always scheduled after all other jobs, regardless of the weighted scheduling formula.
        /// If multiple jobs have priority 0, ties are broken using the standard weighted formula.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Deadline.Model.SchedulingMinPriorityOverrideAlwaysScheduleLast SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast { get; set; }
        #endregion
        
        #region Parameter DefaultBudgetAction
        /// <summary>
        /// <para>
        /// The default action to take for a queue
        /// update if a budget isn't configured.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Deadline.DefaultQueueBudgetAction")]
        public Amazon.Deadline.DefaultQueueBudgetAction DefaultBudgetAction { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the queue to update.</para><important><para>This field can store any content. Escape or encode this content before displaying
        /// it on a webpage or any other system that might interpret the content of this field.</para></important>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter DisplayName
        /// <summary>
        /// <para>
        /// <para>The display name of the queue to update.</para><important><para>This field can store any content. Escape or encode this content before displaying
        /// it on a webpage or any other system that might interpret the content of this field.</para></important>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DisplayName { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_ErrorWeight
        /// <summary>
        /// <para>
        /// The weight applied to the number of errors
        /// on a job. A negative value means jobs without errors are scheduled first. A value
        /// of <c>0</c> means errors are ignored. The default value is <c>-10.0</c>.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? SchedulingConfiguration_WeightedBalanced_ErrorWeight { get; set; }
        #endregion
        
        #region Parameter FarmId
        /// <summary>
        /// <para>
        /// The farm ID to update in the queue.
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
        public System.String FarmId { get; set; }
        #endregion
        
        #region Parameter Posix_Group
        /// <summary>
        /// <para>
        /// The name of the POSIX user's group.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("JobRunAsUser_Posix_Group")]
        public System.String Posix_Group { get; set; }
        #endregion
        
        #region Parameter Windows_PasswordArn
        /// <summary>
        /// <para>
        /// The password ARN for the Windows user.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("JobRunAsUser_Windows_PasswordArn")]
        public System.String Windows_PasswordArn { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_PriorityFifo
        /// <summary>
        /// <para>
        /// Workers are assigned to the highest-priority
        /// job first. When multiple jobs share the same priority, the job submitted earliest
        /// receives workers first. This is the default scheduling configuration for new queues.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Deadline.Model.PriorityFifoSchedulingConfiguration SchedulingConfiguration_PriorityFifo { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_PriorityWeight
        /// <summary>
        /// <para>
        /// The weight applied to job priority in the
        /// scheduling formula. Higher values give more influence to job priority. A value of
        /// <c>0</c> means priority is ignored. The default value is <c>100.0</c>.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? SchedulingConfiguration_WeightedBalanced_PriorityWeight { get; set; }
        #endregion
        
        #region Parameter QueueId
        /// <summary>
        /// <para>
        /// The queue ID to update.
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
        public System.String QueueId { get; set; }
        #endregion
        
        #region Parameter JobAttachmentSettings_MultiRegionSettings_Region
        /// <summary>
        /// <para>
        /// The per-Region job attachment storage settings.
        /// When the queue is associated with a multi-Region fleet, every additional Region of
        /// the fleet must have an entry.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("JobAttachmentSettings_MultiRegionSettings_Regions")]
        public Amazon.Deadline.Model.RegionalJobAttachmentSetting[] JobAttachmentSettings_MultiRegionSettings_Region { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer
        /// <summary>
        /// <para>
        /// The rendering task buffer controls
        /// worker stickiness. A worker only switches from its current job to another job at the
        /// same priority if the other job has fewer rendering tasks by more than this buffer
        /// value. Higher values make workers stickier to their current jobs. The default value
        /// is <c>1</c>.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer
        /// <summary>
        /// <para>
        /// The rendering task buffer is subtracted
        /// from the number of rendering tasks before applying the rendering task weight. This
        /// creates a stickiness effect where workers prefer to stay with their current job. Higher
        /// values make workers stickier. The default value is <c>1</c>. The buffer is only applied
        /// in the weight calculation for a job if the worker is currently assigned to that job.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight
        /// <summary>
        /// <para>
        /// The weight applied to the number of
        /// tasks currently rendering on a job. A negative value means jobs that are not already
        /// rendering are scheduled next. A value of <c>0</c> means the rendering state is ignored.
        /// The default value is <c>-100.0</c>.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight { get; set; }
        #endregion
        
        #region Parameter RequiredFileSystemLocationNamesToAdd
        /// <summary>
        /// <para>
        /// The required file
        /// system location names to add to the queue.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] RequiredFileSystemLocationNamesToAdd { get; set; }
        #endregion
        
        #region Parameter RequiredFileSystemLocationNamesToRemove
        /// <summary>
        /// <para>
        /// The required file
        /// system location names to remove from the queue.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] RequiredFileSystemLocationNamesToRemove { get; set; }
        #endregion
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// The IAM role ARN that's used to run jobs from
        /// this queue.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RoleArn { get; set; }
        #endregion
        
        #region Parameter JobAttachmentSettings_RootPrefix
        /// <summary>
        /// <para>
        /// The root prefix.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String JobAttachmentSettings_RootPrefix { get; set; }
        #endregion
        
        #region Parameter JobRunAsUser_RunAs
        /// <summary>
        /// <para>
        /// Specifies whether the job should run using the queue's
        /// system user or if the job should run using the worker agent system user.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Deadline.RunAs")]
        public Amazon.Deadline.RunAs JobRunAsUser_RunAs { get; set; }
        #endregion
        
        #region Parameter JobAttachmentSettings_S3BucketName
        /// <summary>
        /// <para>
        /// The Amazon S3 bucket name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String JobAttachmentSettings_S3BucketName { get; set; }
        #endregion
        
        #region Parameter SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight
        /// <summary>
        /// <para>
        /// The weight applied to job submission
        /// time. A positive value means earlier jobs are scheduled first. A value of <c>0</c>
        /// means submission time is ignored. The default value is <c>3.0</c>.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight { get; set; }
        #endregion
        
        #region Parameter Posix_User
        /// <summary>
        /// <para>
        /// The name of the POSIX user.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("JobRunAsUser_Posix_User")]
        public System.String Posix_User { get; set; }
        #endregion
        
        #region Parameter Windows_User
        /// <summary>
        /// <para>
        /// The user.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("JobRunAsUser_Windows_User")]
        public System.String Windows_User { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// The idempotency token to update in the queue.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Deadline.Model.UpdateQueueResponse).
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-ADCQueue (UpdateQueue)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Deadline.Model.UpdateQueueResponse, UpdateADCQueueCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AllowedStorageProfileIdsToAdd != null)
            {
                context.AllowedStorageProfileIdsToAdd = new List<System.String>(this.AllowedStorageProfileIdsToAdd);
            }
            if (this.AllowedStorageProfileIdsToRemove != null)
            {
                context.AllowedStorageProfileIdsToRemove = new List<System.String>(this.AllowedStorageProfileIdsToRemove);
            }
            context.ClientToken = this.ClientToken;
            context.DefaultBudgetAction = this.DefaultBudgetAction;
            context.Description = this.Description;
            context.DisplayName = this.DisplayName;
            context.FarmId = this.FarmId;
            #if MODULAR
            if (this.FarmId == null && ParameterWasBound(nameof(this.FarmId)))
            {
                WriteWarning("You are passing $null as a value for parameter FarmId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.JobAttachmentSettings_MultiRegionSettings_Region != null)
            {
                context.JobAttachmentSettings_MultiRegionSettings_Region = new List<Amazon.Deadline.Model.RegionalJobAttachmentSetting>(this.JobAttachmentSettings_MultiRegionSettings_Region);
            }
            context.JobAttachmentSettings_RootPrefix = this.JobAttachmentSettings_RootPrefix;
            context.JobAttachmentSettings_S3BucketName = this.JobAttachmentSettings_S3BucketName;
            context.Posix_Group = this.Posix_Group;
            context.Posix_User = this.Posix_User;
            context.JobRunAsUser_RunAs = this.JobRunAsUser_RunAs;
            context.Windows_PasswordArn = this.Windows_PasswordArn;
            context.Windows_User = this.Windows_User;
            context.QueueId = this.QueueId;
            #if MODULAR
            if (this.QueueId == null && ParameterWasBound(nameof(this.QueueId)))
            {
                WriteWarning("You are passing $null as a value for parameter QueueId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.RequiredFileSystemLocationNamesToAdd != null)
            {
                context.RequiredFileSystemLocationNamesToAdd = new List<System.String>(this.RequiredFileSystemLocationNamesToAdd);
            }
            if (this.RequiredFileSystemLocationNamesToRemove != null)
            {
                context.RequiredFileSystemLocationNamesToRemove = new List<System.String>(this.RequiredFileSystemLocationNamesToRemove);
            }
            context.RoleArn = this.RoleArn;
            context.SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer = this.SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer;
            context.SchedulingConfiguration_PriorityFifo = this.SchedulingConfiguration_PriorityFifo;
            context.SchedulingConfiguration_WeightedBalanced_ErrorWeight = this.SchedulingConfiguration_WeightedBalanced_ErrorWeight;
            context.SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst = this.SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst;
            context.SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast = this.SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast;
            context.SchedulingConfiguration_WeightedBalanced_PriorityWeight = this.SchedulingConfiguration_WeightedBalanced_PriorityWeight;
            context.SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer = this.SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer;
            context.SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight = this.SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight;
            context.SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight = this.SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight;
            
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
            var request = new Amazon.Deadline.Model.UpdateQueueRequest();
            
            if (cmdletContext.AllowedStorageProfileIdsToAdd != null)
            {
                request.AllowedStorageProfileIdsToAdd = cmdletContext.AllowedStorageProfileIdsToAdd;
            }
            if (cmdletContext.AllowedStorageProfileIdsToRemove != null)
            {
                request.AllowedStorageProfileIdsToRemove = cmdletContext.AllowedStorageProfileIdsToRemove;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DefaultBudgetAction != null)
            {
                request.DefaultBudgetAction = cmdletContext.DefaultBudgetAction;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.DisplayName != null)
            {
                request.DisplayName = cmdletContext.DisplayName;
            }
            if (cmdletContext.FarmId != null)
            {
                request.FarmId = cmdletContext.FarmId;
            }
            
             // populate JobAttachmentSettings
            var requestJobAttachmentSettingsIsNull = true;
            request.JobAttachmentSettings = new Amazon.Deadline.Model.JobAttachmentSettings();
            System.String requestJobAttachmentSettings_jobAttachmentSettings_RootPrefix = null;
            if (cmdletContext.JobAttachmentSettings_RootPrefix != null)
            {
                requestJobAttachmentSettings_jobAttachmentSettings_RootPrefix = cmdletContext.JobAttachmentSettings_RootPrefix;
            }
            if (requestJobAttachmentSettings_jobAttachmentSettings_RootPrefix != null)
            {
                request.JobAttachmentSettings.RootPrefix = requestJobAttachmentSettings_jobAttachmentSettings_RootPrefix;
                requestJobAttachmentSettingsIsNull = false;
            }
            System.String requestJobAttachmentSettings_jobAttachmentSettings_S3BucketName = null;
            if (cmdletContext.JobAttachmentSettings_S3BucketName != null)
            {
                requestJobAttachmentSettings_jobAttachmentSettings_S3BucketName = cmdletContext.JobAttachmentSettings_S3BucketName;
            }
            if (requestJobAttachmentSettings_jobAttachmentSettings_S3BucketName != null)
            {
                request.JobAttachmentSettings.S3BucketName = requestJobAttachmentSettings_jobAttachmentSettings_S3BucketName;
                requestJobAttachmentSettingsIsNull = false;
            }
            Amazon.Deadline.Model.MultiRegionJobAttachmentSettings requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings = null;
            
             // populate MultiRegionSettings
            var requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettingsIsNull = true;
            requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings = new Amazon.Deadline.Model.MultiRegionJobAttachmentSettings();
            List<Amazon.Deadline.Model.RegionalJobAttachmentSetting> requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings_jobAttachmentSettings_MultiRegionSettings_Region = null;
            if (cmdletContext.JobAttachmentSettings_MultiRegionSettings_Region != null)
            {
                requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings_jobAttachmentSettings_MultiRegionSettings_Region = cmdletContext.JobAttachmentSettings_MultiRegionSettings_Region;
            }
            if (requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings_jobAttachmentSettings_MultiRegionSettings_Region != null)
            {
                requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings.Regions = requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings_jobAttachmentSettings_MultiRegionSettings_Region;
                requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettingsIsNull = false;
            }
             // determine if requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings should be set to null
            if (requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettingsIsNull)
            {
                requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings = null;
            }
            if (requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings != null)
            {
                request.JobAttachmentSettings.MultiRegionSettings = requestJobAttachmentSettings_jobAttachmentSettings_MultiRegionSettings;
                requestJobAttachmentSettingsIsNull = false;
            }
             // determine if request.JobAttachmentSettings should be set to null
            if (requestJobAttachmentSettingsIsNull)
            {
                request.JobAttachmentSettings = null;
            }
            
             // populate JobRunAsUser
            var requestJobRunAsUserIsNull = true;
            request.JobRunAsUser = new Amazon.Deadline.Model.JobRunAsUser();
            Amazon.Deadline.RunAs requestJobRunAsUser_jobRunAsUser_RunAs = null;
            if (cmdletContext.JobRunAsUser_RunAs != null)
            {
                requestJobRunAsUser_jobRunAsUser_RunAs = cmdletContext.JobRunAsUser_RunAs;
            }
            if (requestJobRunAsUser_jobRunAsUser_RunAs != null)
            {
                request.JobRunAsUser.RunAs = requestJobRunAsUser_jobRunAsUser_RunAs;
                requestJobRunAsUserIsNull = false;
            }
            Amazon.Deadline.Model.PosixUser requestJobRunAsUser_jobRunAsUser_Posix = null;
            
             // populate Posix
            var requestJobRunAsUser_jobRunAsUser_PosixIsNull = true;
            requestJobRunAsUser_jobRunAsUser_Posix = new Amazon.Deadline.Model.PosixUser();
            System.String requestJobRunAsUser_jobRunAsUser_Posix_posix_Group = null;
            if (cmdletContext.Posix_Group != null)
            {
                requestJobRunAsUser_jobRunAsUser_Posix_posix_Group = cmdletContext.Posix_Group;
            }
            if (requestJobRunAsUser_jobRunAsUser_Posix_posix_Group != null)
            {
                requestJobRunAsUser_jobRunAsUser_Posix.Group = requestJobRunAsUser_jobRunAsUser_Posix_posix_Group;
                requestJobRunAsUser_jobRunAsUser_PosixIsNull = false;
            }
            System.String requestJobRunAsUser_jobRunAsUser_Posix_posix_User = null;
            if (cmdletContext.Posix_User != null)
            {
                requestJobRunAsUser_jobRunAsUser_Posix_posix_User = cmdletContext.Posix_User;
            }
            if (requestJobRunAsUser_jobRunAsUser_Posix_posix_User != null)
            {
                requestJobRunAsUser_jobRunAsUser_Posix.User = requestJobRunAsUser_jobRunAsUser_Posix_posix_User;
                requestJobRunAsUser_jobRunAsUser_PosixIsNull = false;
            }
             // determine if requestJobRunAsUser_jobRunAsUser_Posix should be set to null
            if (requestJobRunAsUser_jobRunAsUser_PosixIsNull)
            {
                requestJobRunAsUser_jobRunAsUser_Posix = null;
            }
            if (requestJobRunAsUser_jobRunAsUser_Posix != null)
            {
                request.JobRunAsUser.Posix = requestJobRunAsUser_jobRunAsUser_Posix;
                requestJobRunAsUserIsNull = false;
            }
            Amazon.Deadline.Model.WindowsUser requestJobRunAsUser_jobRunAsUser_Windows = null;
            
             // populate Windows
            var requestJobRunAsUser_jobRunAsUser_WindowsIsNull = true;
            requestJobRunAsUser_jobRunAsUser_Windows = new Amazon.Deadline.Model.WindowsUser();
            System.String requestJobRunAsUser_jobRunAsUser_Windows_windows_PasswordArn = null;
            if (cmdletContext.Windows_PasswordArn != null)
            {
                requestJobRunAsUser_jobRunAsUser_Windows_windows_PasswordArn = cmdletContext.Windows_PasswordArn;
            }
            if (requestJobRunAsUser_jobRunAsUser_Windows_windows_PasswordArn != null)
            {
                requestJobRunAsUser_jobRunAsUser_Windows.PasswordArn = requestJobRunAsUser_jobRunAsUser_Windows_windows_PasswordArn;
                requestJobRunAsUser_jobRunAsUser_WindowsIsNull = false;
            }
            System.String requestJobRunAsUser_jobRunAsUser_Windows_windows_User = null;
            if (cmdletContext.Windows_User != null)
            {
                requestJobRunAsUser_jobRunAsUser_Windows_windows_User = cmdletContext.Windows_User;
            }
            if (requestJobRunAsUser_jobRunAsUser_Windows_windows_User != null)
            {
                requestJobRunAsUser_jobRunAsUser_Windows.User = requestJobRunAsUser_jobRunAsUser_Windows_windows_User;
                requestJobRunAsUser_jobRunAsUser_WindowsIsNull = false;
            }
             // determine if requestJobRunAsUser_jobRunAsUser_Windows should be set to null
            if (requestJobRunAsUser_jobRunAsUser_WindowsIsNull)
            {
                requestJobRunAsUser_jobRunAsUser_Windows = null;
            }
            if (requestJobRunAsUser_jobRunAsUser_Windows != null)
            {
                request.JobRunAsUser.Windows = requestJobRunAsUser_jobRunAsUser_Windows;
                requestJobRunAsUserIsNull = false;
            }
             // determine if request.JobRunAsUser should be set to null
            if (requestJobRunAsUserIsNull)
            {
                request.JobRunAsUser = null;
            }
            if (cmdletContext.QueueId != null)
            {
                request.QueueId = cmdletContext.QueueId;
            }
            if (cmdletContext.RequiredFileSystemLocationNamesToAdd != null)
            {
                request.RequiredFileSystemLocationNamesToAdd = cmdletContext.RequiredFileSystemLocationNamesToAdd;
            }
            if (cmdletContext.RequiredFileSystemLocationNamesToRemove != null)
            {
                request.RequiredFileSystemLocationNamesToRemove = cmdletContext.RequiredFileSystemLocationNamesToRemove;
            }
            if (cmdletContext.RoleArn != null)
            {
                request.RoleArn = cmdletContext.RoleArn;
            }
            
             // populate SchedulingConfiguration
            var requestSchedulingConfigurationIsNull = true;
            request.SchedulingConfiguration = new Amazon.Deadline.Model.SchedulingConfiguration();
            Amazon.Deadline.Model.PriorityFifoSchedulingConfiguration requestSchedulingConfiguration_schedulingConfiguration_PriorityFifo = null;
            if (cmdletContext.SchedulingConfiguration_PriorityFifo != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_PriorityFifo = cmdletContext.SchedulingConfiguration_PriorityFifo;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_PriorityFifo != null)
            {
                request.SchedulingConfiguration.PriorityFifo = requestSchedulingConfiguration_schedulingConfiguration_PriorityFifo;
                requestSchedulingConfigurationIsNull = false;
            }
            Amazon.Deadline.Model.PriorityBalancedSchedulingConfiguration requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced = null;
            
             // populate PriorityBalanced
            var requestSchedulingConfiguration_schedulingConfiguration_PriorityBalancedIsNull = true;
            requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced = new Amazon.Deadline.Model.PriorityBalancedSchedulingConfiguration();
            System.Int32? requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced_schedulingConfiguration_PriorityBalanced_RenderingTaskBuffer = null;
            if (cmdletContext.SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced_schedulingConfiguration_PriorityBalanced_RenderingTaskBuffer = cmdletContext.SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer.Value;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced_schedulingConfiguration_PriorityBalanced_RenderingTaskBuffer != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced.RenderingTaskBuffer = requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced_schedulingConfiguration_PriorityBalanced_RenderingTaskBuffer.Value;
                requestSchedulingConfiguration_schedulingConfiguration_PriorityBalancedIsNull = false;
            }
             // determine if requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced should be set to null
            if (requestSchedulingConfiguration_schedulingConfiguration_PriorityBalancedIsNull)
            {
                requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced = null;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced != null)
            {
                request.SchedulingConfiguration.PriorityBalanced = requestSchedulingConfiguration_schedulingConfiguration_PriorityBalanced;
                requestSchedulingConfigurationIsNull = false;
            }
            Amazon.Deadline.Model.WeightedBalancedSchedulingConfiguration requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced = null;
            
             // populate WeightedBalanced
            var requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = true;
            requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced = new Amazon.Deadline.Model.WeightedBalancedSchedulingConfiguration();
            System.Double? requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_ErrorWeight = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_ErrorWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_ErrorWeight = cmdletContext.SchedulingConfiguration_WeightedBalanced_ErrorWeight.Value;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_ErrorWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.ErrorWeight = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_ErrorWeight.Value;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
            System.Double? requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_PriorityWeight = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_PriorityWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_PriorityWeight = cmdletContext.SchedulingConfiguration_WeightedBalanced_PriorityWeight.Value;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_PriorityWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.PriorityWeight = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_PriorityWeight.Value;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
            System.Int32? requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskBuffer = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskBuffer = cmdletContext.SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer.Value;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskBuffer != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.RenderingTaskBuffer = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskBuffer.Value;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
            System.Double? requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskWeight = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskWeight = cmdletContext.SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight.Value;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.RenderingTaskWeight = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_RenderingTaskWeight.Value;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
            System.Double? requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_SubmissionTimeWeight = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_SubmissionTimeWeight = cmdletContext.SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight.Value;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_SubmissionTimeWeight != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.SubmissionTimeWeight = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_SubmissionTimeWeight.Value;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
            Amazon.Deadline.Model.SchedulingMaxPriorityOverride requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride = null;
            
             // populate MaxPriorityOverride
            var requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverrideIsNull = true;
            requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride = new Amazon.Deadline.Model.SchedulingMaxPriorityOverride();
            Amazon.Deadline.Model.SchedulingMaxPriorityOverrideAlwaysScheduleFirst requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst = cmdletContext.SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride.AlwaysScheduleFirst = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverrideIsNull = false;
            }
             // determine if requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride should be set to null
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverrideIsNull)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride = null;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.MaxPriorityOverride = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MaxPriorityOverride;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
            Amazon.Deadline.Model.SchedulingMinPriorityOverride requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride = null;
            
             // populate MinPriorityOverride
            var requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverrideIsNull = true;
            requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride = new Amazon.Deadline.Model.SchedulingMinPriorityOverride();
            Amazon.Deadline.Model.SchedulingMinPriorityOverrideAlwaysScheduleLast requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast = null;
            if (cmdletContext.SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast = cmdletContext.SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride.AlwaysScheduleLast = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_schedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverrideIsNull = false;
            }
             // determine if requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride should be set to null
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverrideIsNull)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride = null;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride != null)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced.MinPriorityOverride = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced_schedulingConfiguration_WeightedBalanced_MinPriorityOverride;
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull = false;
            }
             // determine if requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced should be set to null
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalancedIsNull)
            {
                requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced = null;
            }
            if (requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced != null)
            {
                request.SchedulingConfiguration.WeightedBalanced = requestSchedulingConfiguration_schedulingConfiguration_WeightedBalanced;
                requestSchedulingConfigurationIsNull = false;
            }
             // determine if request.SchedulingConfiguration should be set to null
            if (requestSchedulingConfigurationIsNull)
            {
                request.SchedulingConfiguration = null;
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
        
        private Amazon.Deadline.Model.UpdateQueueResponse CallAWSServiceOperation(IAmazonDeadline client, Amazon.Deadline.Model.UpdateQueueRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWSDeadlineCloud", "UpdateQueue");
            try
            {
                return client.UpdateQueueAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> AllowedStorageProfileIdsToAdd { get; set; }
            public List<System.String> AllowedStorageProfileIdsToRemove { get; set; }
            public System.String ClientToken { get; set; }
            public Amazon.Deadline.DefaultQueueBudgetAction DefaultBudgetAction { get; set; }
            public System.String Description { get; set; }
            public System.String DisplayName { get; set; }
            public System.String FarmId { get; set; }
            public List<Amazon.Deadline.Model.RegionalJobAttachmentSetting> JobAttachmentSettings_MultiRegionSettings_Region { get; set; }
            public System.String JobAttachmentSettings_RootPrefix { get; set; }
            public System.String JobAttachmentSettings_S3BucketName { get; set; }
            public System.String Posix_Group { get; set; }
            public System.String Posix_User { get; set; }
            public Amazon.Deadline.RunAs JobRunAsUser_RunAs { get; set; }
            public System.String Windows_PasswordArn { get; set; }
            public System.String Windows_User { get; set; }
            public System.String QueueId { get; set; }
            public List<System.String> RequiredFileSystemLocationNamesToAdd { get; set; }
            public List<System.String> RequiredFileSystemLocationNamesToRemove { get; set; }
            public System.String RoleArn { get; set; }
            public System.Int32? SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer { get; set; }
            public Amazon.Deadline.Model.PriorityFifoSchedulingConfiguration SchedulingConfiguration_PriorityFifo { get; set; }
            public System.Double? SchedulingConfiguration_WeightedBalanced_ErrorWeight { get; set; }
            public Amazon.Deadline.Model.SchedulingMaxPriorityOverrideAlwaysScheduleFirst SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst { get; set; }
            public Amazon.Deadline.Model.SchedulingMinPriorityOverrideAlwaysScheduleLast SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast { get; set; }
            public System.Double? SchedulingConfiguration_WeightedBalanced_PriorityWeight { get; set; }
            public System.Int32? SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer { get; set; }
            public System.Double? SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight { get; set; }
            public System.Double? SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight { get; set; }
            public System.Func<Amazon.Deadline.Model.UpdateQueueResponse, UpdateADCQueueCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
