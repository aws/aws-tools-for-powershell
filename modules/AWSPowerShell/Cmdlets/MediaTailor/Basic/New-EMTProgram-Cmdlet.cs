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
using Amazon.MediaTailor;
using Amazon.MediaTailor.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.EMT
{
    /// <summary>
    /// Creates a program within a channel. For information about programs, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/channel-assembly-programs.html">Working
    /// with programs</a> in the <i>MediaTailor User Guide</i>.
    /// </summary>
    [Cmdlet("New", "EMTProgram", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.MediaTailor.Model.CreateProgramResponse")]
    [AWSCmdlet("Calls the AWS MediaTailor CreateProgram API operation.", Operation = new[] {"CreateProgram"}, SelectReturnType = typeof(Amazon.MediaTailor.Model.CreateProgramResponse))]
    [AWSCmdletOutput("Amazon.MediaTailor.Model.CreateProgramResponse",
        "This cmdlet returns an Amazon.MediaTailor.Model.CreateProgramResponse object containing multiple properties."
    )]
    public partial class NewEMTProgramCmdlet : AmazonMediaTailorClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AdBreak
        /// <summary>
        /// <para>
        /// <para>The ad break configuration settings.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AdBreaks")]
        public Amazon.MediaTailor.Model.AdBreak[] AdBreak { get; set; }
        #endregion
        
        #region Parameter AudienceMedia
        /// <summary>
        /// <para>
        /// <para>The list of AudienceMedia defined in program.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.MediaTailor.Model.AudienceMedia[] AudienceMedia { get; set; }
        #endregion
        
        #region Parameter ChannelName
        /// <summary>
        /// <para>
        /// <para>The name of the channel for this Program.</para>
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
        public System.String ChannelName { get; set; }
        #endregion
        
        #region Parameter Transition_DurationMilli
        /// <summary>
        /// <para>
        /// <para>The duration of the live program in seconds.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ScheduleConfiguration_Transition_DurationMillis")]
        public System.Int64? Transition_DurationMilli { get; set; }
        #endregion
        
        #region Parameter ClipRange_EndOffsetMilli
        /// <summary>
        /// <para>
        /// <para>The end offset of the clip range, in milliseconds, starting from the beginning of
        /// the VOD source associated with the program.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ScheduleConfiguration_ClipRange_EndOffsetMillis")]
        public System.Int64? ClipRange_EndOffsetMilli { get; set; }
        #endregion
        
        #region Parameter LiveSourceName
        /// <summary>
        /// <para>
        /// <para>The name of the LiveSource for this Program.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String LiveSourceName { get; set; }
        #endregion
        
        #region Parameter ProgramName
        /// <summary>
        /// <para>
        /// <para>The name of the Program.</para>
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
        public System.String ProgramName { get; set; }
        #endregion
        
        #region Parameter Transition_RelativePosition
        /// <summary>
        /// <para>
        /// <para>The position where this program will be inserted relative to the <c>RelativePosition</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("ScheduleConfiguration_Transition_RelativePosition")]
        [AWSConstantClassSource("Amazon.MediaTailor.RelativePosition")]
        public Amazon.MediaTailor.RelativePosition Transition_RelativePosition { get; set; }
        #endregion
        
        #region Parameter Transition_RelativeProgram
        /// <summary>
        /// <para>
        /// <para>The name of the program that this program will be inserted next to, as defined by
        /// <c>RelativePosition</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ScheduleConfiguration_Transition_RelativeProgram")]
        public System.String Transition_RelativeProgram { get; set; }
        #endregion
        
        #region Parameter Transition_ScheduledStartTimeMilli
        /// <summary>
        /// <para>
        /// <para>The date and time that the program is scheduled to start, in epoch milliseconds.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ScheduleConfiguration_Transition_ScheduledStartTimeMillis")]
        public System.Int64? Transition_ScheduledStartTimeMilli { get; set; }
        #endregion
        
        #region Parameter Scte35Markers_ProgramStartEndMarkers_SegmentationUpid
        /// <summary>
        /// <para>
        /// <para>The Unique Program Identifier (UPID) value in the SCTE-35 segmentation descriptor.
        /// The format depends on <c>SegmentationUpidType</c>. The value can be up to 255 bytes
        /// and can contain only printable ASCII characters. If <c>SegmentationUpidType</c> is
        /// 0, specify an empty string.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Scte35Markers_ProgramStartEndMarkers_SegmentationUpid { get; set; }
        #endregion
        
        #region Parameter Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType
        /// <summary>
        /// <para>
        /// <para>An integer from 0 to 17 that identifies the format of the Unique Program Identifier
        /// (UPID), as defined in Table 20 of the SCTE-35 specification. If you specify 0 (not
        /// used), <c>SegmentationUpid</c> must be an empty string.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType { get; set; }
        #endregion
        
        #region Parameter SourceLocationName
        /// <summary>
        /// <para>
        /// <para>The name of the source location.</para>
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
        public System.String SourceLocationName { get; set; }
        #endregion
        
        #region Parameter ClipRange_StartOffsetMilli
        /// <summary>
        /// <para>
        /// <para>The start offset of the clip range, in milliseconds. This offset truncates the start
        /// at the number of milliseconds into the duration of the VOD source.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ScheduleConfiguration_ClipRange_StartOffsetMillis")]
        public System.Int64? ClipRange_StartOffsetMilli { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to assign to the program. Tags are key-value pairs that you can associate
        /// with Amazon resources to help with organization, access control, and cost tracking.
        /// For more information, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/tagging.html">Tagging
        /// AWS Elemental MediaTailor Resources</a>.</para><para />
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
        
        #region Parameter Transition_Type
        /// <summary>
        /// <para>
        /// <para>Defines when the program plays in the schedule. You can set the value to <c>ABSOLUTE</c>
        /// or <c>RELATIVE</c>.</para><para><c>ABSOLUTE</c> - The program plays at a specific wall clock time. This setting can
        /// only be used for channels using the <c>LINEAR</c><c>PlaybackMode</c>.</para><para>Note the following considerations when using <c>ABSOLUTE</c> transitions:</para><para>If the preceding program in the schedule has a duration that extends past the wall
        /// clock time, MediaTailor truncates the preceding program on a common segment boundary.</para><para>If there are gaps in playback, MediaTailor plays the <c>FillerSlate</c> you configured
        /// for your linear channel.</para><para><c>RELATIVE</c> - The program is inserted into the schedule either before or after
        /// a program that you specify via <c>RelativePosition</c>.</para>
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
        [Alias("ScheduleConfiguration_Transition_Type")]
        public System.String Transition_Type { get; set; }
        #endregion
        
        #region Parameter VodSourceName
        /// <summary>
        /// <para>
        /// <para>The name that's used to refer to a VOD source.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VodSourceName { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.MediaTailor.Model.CreateProgramResponse).
        /// Specifying the name of a property of type Amazon.MediaTailor.Model.CreateProgramResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-EMTProgram (CreateProgram)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.MediaTailor.Model.CreateProgramResponse, NewEMTProgramCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AdBreak != null)
            {
                context.AdBreak = new List<Amazon.MediaTailor.Model.AdBreak>(this.AdBreak);
            }
            if (this.AudienceMedia != null)
            {
                context.AudienceMedia = new List<Amazon.MediaTailor.Model.AudienceMedia>(this.AudienceMedia);
            }
            context.ChannelName = this.ChannelName;
            #if MODULAR
            if (this.ChannelName == null && ParameterWasBound(nameof(this.ChannelName)))
            {
                WriteWarning("You are passing $null as a value for parameter ChannelName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.LiveSourceName = this.LiveSourceName;
            context.ProgramName = this.ProgramName;
            #if MODULAR
            if (this.ProgramName == null && ParameterWasBound(nameof(this.ProgramName)))
            {
                WriteWarning("You are passing $null as a value for parameter ProgramName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClipRange_EndOffsetMilli = this.ClipRange_EndOffsetMilli;
            context.ClipRange_StartOffsetMilli = this.ClipRange_StartOffsetMilli;
            context.Transition_DurationMilli = this.Transition_DurationMilli;
            context.Transition_RelativePosition = this.Transition_RelativePosition;
            #if MODULAR
            if (this.Transition_RelativePosition == null && ParameterWasBound(nameof(this.Transition_RelativePosition)))
            {
                WriteWarning("You are passing $null as a value for parameter Transition_RelativePosition which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Transition_RelativeProgram = this.Transition_RelativeProgram;
            context.Transition_ScheduledStartTimeMilli = this.Transition_ScheduledStartTimeMilli;
            context.Transition_Type = this.Transition_Type;
            #if MODULAR
            if (this.Transition_Type == null && ParameterWasBound(nameof(this.Transition_Type)))
            {
                WriteWarning("You are passing $null as a value for parameter Transition_Type which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Scte35Markers_ProgramStartEndMarkers_SegmentationUpid = this.Scte35Markers_ProgramStartEndMarkers_SegmentationUpid;
            context.Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType = this.Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType;
            context.SourceLocationName = this.SourceLocationName;
            #if MODULAR
            if (this.SourceLocationName == null && ParameterWasBound(nameof(this.SourceLocationName)))
            {
                WriteWarning("You are passing $null as a value for parameter SourceLocationName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.VodSourceName = this.VodSourceName;
            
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
            var request = new Amazon.MediaTailor.Model.CreateProgramRequest();
            
            if (cmdletContext.AdBreak != null)
            {
                request.AdBreaks = cmdletContext.AdBreak;
            }
            if (cmdletContext.AudienceMedia != null)
            {
                request.AudienceMedia = cmdletContext.AudienceMedia;
            }
            if (cmdletContext.ChannelName != null)
            {
                request.ChannelName = cmdletContext.ChannelName;
            }
            if (cmdletContext.LiveSourceName != null)
            {
                request.LiveSourceName = cmdletContext.LiveSourceName;
            }
            if (cmdletContext.ProgramName != null)
            {
                request.ProgramName = cmdletContext.ProgramName;
            }
            
             // populate ScheduleConfiguration
            var requestScheduleConfigurationIsNull = true;
            request.ScheduleConfiguration = new Amazon.MediaTailor.Model.ScheduleConfiguration();
            Amazon.MediaTailor.Model.ClipRange requestScheduleConfiguration_scheduleConfiguration_ClipRange = null;
            
             // populate ClipRange
            var requestScheduleConfiguration_scheduleConfiguration_ClipRangeIsNull = true;
            requestScheduleConfiguration_scheduleConfiguration_ClipRange = new Amazon.MediaTailor.Model.ClipRange();
            System.Int64? requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_EndOffsetMilli = null;
            if (cmdletContext.ClipRange_EndOffsetMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_EndOffsetMilli = cmdletContext.ClipRange_EndOffsetMilli.Value;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_EndOffsetMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_ClipRange.EndOffsetMillis = requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_EndOffsetMilli.Value;
                requestScheduleConfiguration_scheduleConfiguration_ClipRangeIsNull = false;
            }
            System.Int64? requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_StartOffsetMilli = null;
            if (cmdletContext.ClipRange_StartOffsetMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_StartOffsetMilli = cmdletContext.ClipRange_StartOffsetMilli.Value;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_StartOffsetMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_ClipRange.StartOffsetMillis = requestScheduleConfiguration_scheduleConfiguration_ClipRange_clipRange_StartOffsetMilli.Value;
                requestScheduleConfiguration_scheduleConfiguration_ClipRangeIsNull = false;
            }
             // determine if requestScheduleConfiguration_scheduleConfiguration_ClipRange should be set to null
            if (requestScheduleConfiguration_scheduleConfiguration_ClipRangeIsNull)
            {
                requestScheduleConfiguration_scheduleConfiguration_ClipRange = null;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_ClipRange != null)
            {
                request.ScheduleConfiguration.ClipRange = requestScheduleConfiguration_scheduleConfiguration_ClipRange;
                requestScheduleConfigurationIsNull = false;
            }
            Amazon.MediaTailor.Model.Transition requestScheduleConfiguration_scheduleConfiguration_Transition = null;
            
             // populate Transition
            var requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull = true;
            requestScheduleConfiguration_scheduleConfiguration_Transition = new Amazon.MediaTailor.Model.Transition();
            System.Int64? requestScheduleConfiguration_scheduleConfiguration_Transition_transition_DurationMilli = null;
            if (cmdletContext.Transition_DurationMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition_transition_DurationMilli = cmdletContext.Transition_DurationMilli.Value;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_Transition_transition_DurationMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition.DurationMillis = requestScheduleConfiguration_scheduleConfiguration_Transition_transition_DurationMilli.Value;
                requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull = false;
            }
            Amazon.MediaTailor.RelativePosition requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativePosition = null;
            if (cmdletContext.Transition_RelativePosition != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativePosition = cmdletContext.Transition_RelativePosition;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativePosition != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition.RelativePosition = requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativePosition;
                requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull = false;
            }
            System.String requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativeProgram = null;
            if (cmdletContext.Transition_RelativeProgram != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativeProgram = cmdletContext.Transition_RelativeProgram;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativeProgram != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition.RelativeProgram = requestScheduleConfiguration_scheduleConfiguration_Transition_transition_RelativeProgram;
                requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull = false;
            }
            System.Int64? requestScheduleConfiguration_scheduleConfiguration_Transition_transition_ScheduledStartTimeMilli = null;
            if (cmdletContext.Transition_ScheduledStartTimeMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition_transition_ScheduledStartTimeMilli = cmdletContext.Transition_ScheduledStartTimeMilli.Value;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_Transition_transition_ScheduledStartTimeMilli != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition.ScheduledStartTimeMillis = requestScheduleConfiguration_scheduleConfiguration_Transition_transition_ScheduledStartTimeMilli.Value;
                requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull = false;
            }
            System.String requestScheduleConfiguration_scheduleConfiguration_Transition_transition_Type = null;
            if (cmdletContext.Transition_Type != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition_transition_Type = cmdletContext.Transition_Type;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_Transition_transition_Type != null)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition.Type = requestScheduleConfiguration_scheduleConfiguration_Transition_transition_Type;
                requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull = false;
            }
             // determine if requestScheduleConfiguration_scheduleConfiguration_Transition should be set to null
            if (requestScheduleConfiguration_scheduleConfiguration_TransitionIsNull)
            {
                requestScheduleConfiguration_scheduleConfiguration_Transition = null;
            }
            if (requestScheduleConfiguration_scheduleConfiguration_Transition != null)
            {
                request.ScheduleConfiguration.Transition = requestScheduleConfiguration_scheduleConfiguration_Transition;
                requestScheduleConfigurationIsNull = false;
            }
             // determine if request.ScheduleConfiguration should be set to null
            if (requestScheduleConfigurationIsNull)
            {
                request.ScheduleConfiguration = null;
            }
            
             // populate Scte35Markers
            var requestScte35MarkersIsNull = true;
            request.Scte35Markers = new Amazon.MediaTailor.Model.Scte35Markers();
            Amazon.MediaTailor.Model.ProgramStartEndMarkers requestScte35Markers_scte35Markers_ProgramStartEndMarkers = null;
            
             // populate ProgramStartEndMarkers
            var requestScte35Markers_scte35Markers_ProgramStartEndMarkersIsNull = true;
            requestScte35Markers_scte35Markers_ProgramStartEndMarkers = new Amazon.MediaTailor.Model.ProgramStartEndMarkers();
            System.String requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpid = null;
            if (cmdletContext.Scte35Markers_ProgramStartEndMarkers_SegmentationUpid != null)
            {
                requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpid = cmdletContext.Scte35Markers_ProgramStartEndMarkers_SegmentationUpid;
            }
            if (requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpid != null)
            {
                requestScte35Markers_scte35Markers_ProgramStartEndMarkers.SegmentationUpid = requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpid;
                requestScte35Markers_scte35Markers_ProgramStartEndMarkersIsNull = false;
            }
            System.Int32? requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpidType = null;
            if (cmdletContext.Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType != null)
            {
                requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpidType = cmdletContext.Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType.Value;
            }
            if (requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpidType != null)
            {
                requestScte35Markers_scte35Markers_ProgramStartEndMarkers.SegmentationUpidType = requestScte35Markers_scte35Markers_ProgramStartEndMarkers_scte35Markers_ProgramStartEndMarkers_SegmentationUpidType.Value;
                requestScte35Markers_scte35Markers_ProgramStartEndMarkersIsNull = false;
            }
             // determine if requestScte35Markers_scte35Markers_ProgramStartEndMarkers should be set to null
            if (requestScte35Markers_scte35Markers_ProgramStartEndMarkersIsNull)
            {
                requestScte35Markers_scte35Markers_ProgramStartEndMarkers = null;
            }
            if (requestScte35Markers_scte35Markers_ProgramStartEndMarkers != null)
            {
                request.Scte35Markers.ProgramStartEndMarkers = requestScte35Markers_scte35Markers_ProgramStartEndMarkers;
                requestScte35MarkersIsNull = false;
            }
             // determine if request.Scte35Markers should be set to null
            if (requestScte35MarkersIsNull)
            {
                request.Scte35Markers = null;
            }
            if (cmdletContext.SourceLocationName != null)
            {
                request.SourceLocationName = cmdletContext.SourceLocationName;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.VodSourceName != null)
            {
                request.VodSourceName = cmdletContext.VodSourceName;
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
        
        private Amazon.MediaTailor.Model.CreateProgramResponse CallAWSServiceOperation(IAmazonMediaTailor client, Amazon.MediaTailor.Model.CreateProgramRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS MediaTailor", "CreateProgram");
            try
            {
                return client.CreateProgramAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.MediaTailor.Model.AdBreak> AdBreak { get; set; }
            public List<Amazon.MediaTailor.Model.AudienceMedia> AudienceMedia { get; set; }
            public System.String ChannelName { get; set; }
            public System.String LiveSourceName { get; set; }
            public System.String ProgramName { get; set; }
            public System.Int64? ClipRange_EndOffsetMilli { get; set; }
            public System.Int64? ClipRange_StartOffsetMilli { get; set; }
            public System.Int64? Transition_DurationMilli { get; set; }
            public Amazon.MediaTailor.RelativePosition Transition_RelativePosition { get; set; }
            public System.String Transition_RelativeProgram { get; set; }
            public System.Int64? Transition_ScheduledStartTimeMilli { get; set; }
            public System.String Transition_Type { get; set; }
            public System.String Scte35Markers_ProgramStartEndMarkers_SegmentationUpid { get; set; }
            public System.Int32? Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType { get; set; }
            public System.String SourceLocationName { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String VodSourceName { get; set; }
            public System.Func<Amazon.MediaTailor.Model.CreateProgramResponse, NewEMTProgramCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
