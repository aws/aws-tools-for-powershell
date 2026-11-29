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
using Amazon.CloudWatchOmni;
using Amazon.CloudWatchOmni.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CWOM
{
    /// <summary>
    /// Creates a service level objective (SLO) within a space. The SLO measures a service
    /// against a reliability target over a time window.
    /// </summary>
    [Cmdlet("New", "CWOMOmniSlo", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.OmniSlo")]
    [AWSCmdlet("Calls the CloudWatch Omni CreateOmniSlo API operation.", Operation = new[] {"CreateOmniSlo"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.CreateOmniSloResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.OmniSlo or Amazon.CloudWatchOmni.Model.CreateOmniSloResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.OmniSlo object.",
        "The service call response (type Amazon.CloudWatchOmni.Model.CreateOmniSloResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCWOMOmniSloCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ServiceAttributes_CloudAccountId
        /// <summary>
        /// <para>
        /// The cloud account the service runs in,
        /// the OpenTelemetry cloud.account.id attribute.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ServiceAttributes_CloudAccountId { get; set; }
        #endregion
        
        #region Parameter ServiceAttributes_CloudProvider
        /// <summary>
        /// <para>
        /// The cloud provider the service runs on,
        /// the OpenTelemetry cloud.provider attribute, such as aws.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ServiceAttributes_CloudProvider { get; set; }
        #endregion
        
        #region Parameter ServiceAttributes_CloudRegion
        /// <summary>
        /// <para>
        /// The cloud region the service runs in, the
        /// OpenTelemetry cloud.region attribute, such as us-east-1.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ServiceAttributes_CloudRegion { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_Bad_Comparator
        /// <summary>
        /// <para>
        /// The comparison applied to the period's value.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.Comparator")]
        public Amazon.CloudWatchOmni.Comparator Sli_Periods_Bad_Comparator { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_Good_Comparator
        /// <summary>
        /// <para>
        /// The comparison applied to the period's value.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.Comparator")]
        public Amazon.CloudWatchOmni.Comparator Sli_Periods_Good_Comparator { get; set; }
        #endregion
        
        #region Parameter Objective_TimeWindow_Rolling_Day
        /// <summary>
        /// <para>
        /// The length of the window in days: 1, 7, 28 or 30.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Objective_TimeWindow_Rolling_Days")]
        public System.Int32? Objective_TimeWindow_Rolling_Day { get; set; }
        #endregion
        
        #region Parameter ServiceAttributes_DeploymentEnvironmentName
        /// <summary>
        /// <para>
        /// The deployment environment of
        /// the service, the OpenTelemetry deployment.environment.name attribute, such as prod.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ServiceAttributes_DeploymentEnvironmentName { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// An optional description of the SLO.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Sli_Events_Bad_Expression
        /// <summary>
        /// <para>
        /// The query expression to evaluate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Sli_Events_Bad_Expression { get; set; }
        #endregion
        
        #region Parameter Sli_Events_Good_Expression
        /// <summary>
        /// <para>
        /// The query expression to evaluate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Sli_Events_Good_Expression { get; set; }
        #endregion
        
        #region Parameter Sli_Events_Total_Expression
        /// <summary>
        /// <para>
        /// The query expression to evaluate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Sli_Events_Total_Expression { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_Query_Expression
        /// <summary>
        /// <para>
        /// The query expression to evaluate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Sli_Periods_Query_Expression { get; set; }
        #endregion
        
        #region Parameter Sli_Events_Bad_Language
        /// <summary>
        /// <para>
        /// The query language of the expression.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.QueryLanguage")]
        public Amazon.CloudWatchOmni.QueryLanguage Sli_Events_Bad_Language { get; set; }
        #endregion
        
        #region Parameter Sli_Events_Good_Language
        /// <summary>
        /// <para>
        /// The query language of the expression.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.QueryLanguage")]
        public Amazon.CloudWatchOmni.QueryLanguage Sli_Events_Good_Language { get; set; }
        #endregion
        
        #region Parameter Sli_Events_Total_Language
        /// <summary>
        /// <para>
        /// The query language of the expression.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.QueryLanguage")]
        public Amazon.CloudWatchOmni.QueryLanguage Sli_Events_Total_Language { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_Query_Language
        /// <summary>
        /// <para>
        /// The query language of the expression.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.QueryLanguage")]
        public Amazon.CloudWatchOmni.QueryLanguage Sli_Periods_Query_Language { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// The display name of the SLO. Not unique within a
        /// space; the sloId returned in the response identifies the SLO.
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
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_PeriodMinute
        /// <summary>
        /// <para>
        /// The length of each period in minutes, aligned
        /// to the clock: 1 or 5. Defaults to 1. The error budget is counted in periods.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Sli_Periods_PeriodMinutes")]
        public System.Int32? Sli_Periods_PeriodMinute { get; set; }
        #endregion
        
        #region Parameter ServiceAttributes_ServiceName
        /// <summary>
        /// <para>
        /// The name of the service, the OpenTelemetry
        /// service.name attribute.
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
        public System.String ServiceAttributes_ServiceName { get; set; }
        #endregion
        
        #region Parameter ServiceAttributes_ServiceNamespace
        /// <summary>
        /// <para>
        /// The namespace of the service, the OpenTelemetry
        /// service.namespace attribute.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ServiceAttributes_ServiceNamespace { get; set; }
        #endregion
        
        #region Parameter SpaceId
        /// <summary>
        /// <para>
        /// The unique ID of the space to create the SLO in.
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
        public System.String SpaceId { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// The tags to associate with the SLO.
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
        
        #region Parameter Objective_Target
        /// <summary>
        /// <para>
        /// The target attainment as a percentage, greater
        /// than 0 and less than 100, with at most three decimal places. For example, 99.9.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Double? Objective_Target { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_Bad_Threshold
        /// <summary>
        /// <para>
        /// The value the period's result is compared against.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Sli_Periods_Bad_Threshold { get; set; }
        #endregion
        
        #region Parameter Sli_Periods_Good_Threshold
        /// <summary>
        /// <para>
        /// The value the period's result is compared against.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Sli_Periods_Good_Threshold { get; set; }
        #endregion
        
        #region Parameter Objective_TimeWindow_Calendar_TimeZone
        /// <summary>
        /// <para>
        /// The IANA time zone that defines the period boundaries,
        /// such as Europe/London. Defaults to UTC.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Objective_TimeWindow_Calendar_TimeZone { get; set; }
        #endregion
        
        #region Parameter Objective_TimeWindow_Calendar_Unit
        /// <summary>
        /// <para>
        /// The calendar unit of the window.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.SloCalendarUnit")]
        public Amazon.CloudWatchOmni.SloCalendarUnit Objective_TimeWindow_Calendar_Unit { get; set; }
        #endregion
        
        #region Parameter Objective_WarningBudgetConsumedRatio
        /// <summary>
        /// <para>
        /// The share of the error budget
        /// consumed at which the SLO enters the WARNING state, greater than 0 and less than 1.
        /// There is no default: when absent, the SLO is never WARNING.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Objective_WarningBudgetConsumedRatio { get; set; }
        #endregion
        
        #region Parameter Objective_TimeWindow_Calendar_WeekStartDay
        /// <summary>
        /// <para>
        /// The day a week starts on. Allowed only when
        /// the unit is WEEK. Defaults to MONDAY.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.SloWeekDay")]
        public Amazon.CloudWatchOmni.SloWeekDay Objective_TimeWindow_Calendar_WeekStartDay { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// Idempotency token for safe retries. Retrying
        /// with the same token returns the original SLO instead of creating a duplicate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Slo'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.CreateOmniSloResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.CreateOmniSloResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Slo";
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.SpaceId),
                nameof(this.Name)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CWOMOmniSlo (CreateOmniSlo)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.CreateOmniSloResponse, NewCWOMOmniSloCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Objective_Target = this.Objective_Target;
            #if MODULAR
            if (this.Objective_Target == null && ParameterWasBound(nameof(this.Objective_Target)))
            {
                WriteWarning("You are passing $null as a value for parameter Objective_Target which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Objective_TimeWindow_Calendar_TimeZone = this.Objective_TimeWindow_Calendar_TimeZone;
            context.Objective_TimeWindow_Calendar_Unit = this.Objective_TimeWindow_Calendar_Unit;
            context.Objective_TimeWindow_Calendar_WeekStartDay = this.Objective_TimeWindow_Calendar_WeekStartDay;
            context.Objective_TimeWindow_Rolling_Day = this.Objective_TimeWindow_Rolling_Day;
            context.Objective_WarningBudgetConsumedRatio = this.Objective_WarningBudgetConsumedRatio;
            context.ServiceAttributes_CloudAccountId = this.ServiceAttributes_CloudAccountId;
            context.ServiceAttributes_CloudProvider = this.ServiceAttributes_CloudProvider;
            context.ServiceAttributes_CloudRegion = this.ServiceAttributes_CloudRegion;
            context.ServiceAttributes_DeploymentEnvironmentName = this.ServiceAttributes_DeploymentEnvironmentName;
            context.ServiceAttributes_ServiceName = this.ServiceAttributes_ServiceName;
            #if MODULAR
            if (this.ServiceAttributes_ServiceName == null && ParameterWasBound(nameof(this.ServiceAttributes_ServiceName)))
            {
                WriteWarning("You are passing $null as a value for parameter ServiceAttributes_ServiceName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ServiceAttributes_ServiceNamespace = this.ServiceAttributes_ServiceNamespace;
            context.Sli_Events_Bad_Expression = this.Sli_Events_Bad_Expression;
            context.Sli_Events_Bad_Language = this.Sli_Events_Bad_Language;
            context.Sli_Events_Good_Expression = this.Sli_Events_Good_Expression;
            context.Sli_Events_Good_Language = this.Sli_Events_Good_Language;
            context.Sli_Events_Total_Expression = this.Sli_Events_Total_Expression;
            context.Sli_Events_Total_Language = this.Sli_Events_Total_Language;
            context.Sli_Periods_Bad_Comparator = this.Sli_Periods_Bad_Comparator;
            context.Sli_Periods_Bad_Threshold = this.Sli_Periods_Bad_Threshold;
            context.Sli_Periods_Good_Comparator = this.Sli_Periods_Good_Comparator;
            context.Sli_Periods_Good_Threshold = this.Sli_Periods_Good_Threshold;
            context.Sli_Periods_PeriodMinute = this.Sli_Periods_PeriodMinute;
            context.Sli_Periods_Query_Expression = this.Sli_Periods_Query_Expression;
            context.Sli_Periods_Query_Language = this.Sli_Periods_Query_Language;
            context.SpaceId = this.SpaceId;
            #if MODULAR
            if (this.SpaceId == null && ParameterWasBound(nameof(this.SpaceId)))
            {
                WriteWarning("You are passing $null as a value for parameter SpaceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudWatchOmni.Model.CreateOmniSloRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate Objective
            var requestObjectiveIsNull = true;
            request.Objective = new Amazon.CloudWatchOmni.Model.SloObjective();
            System.Double? requestObjective_objective_Target = null;
            if (cmdletContext.Objective_Target != null)
            {
                requestObjective_objective_Target = cmdletContext.Objective_Target.Value;
            }
            if (requestObjective_objective_Target != null)
            {
                request.Objective.Target = requestObjective_objective_Target.Value;
                requestObjectiveIsNull = false;
            }
            System.Double? requestObjective_objective_WarningBudgetConsumedRatio = null;
            if (cmdletContext.Objective_WarningBudgetConsumedRatio != null)
            {
                requestObjective_objective_WarningBudgetConsumedRatio = cmdletContext.Objective_WarningBudgetConsumedRatio.Value;
            }
            if (requestObjective_objective_WarningBudgetConsumedRatio != null)
            {
                request.Objective.WarningBudgetConsumedRatio = requestObjective_objective_WarningBudgetConsumedRatio.Value;
                requestObjectiveIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.SloTimeWindow requestObjective_objective_TimeWindow = null;
            
             // populate TimeWindow
            var requestObjective_objective_TimeWindowIsNull = true;
            requestObjective_objective_TimeWindow = new Amazon.CloudWatchOmni.Model.SloTimeWindow();
            Amazon.CloudWatchOmni.Model.SloRollingWindow requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling = null;
            
             // populate Rolling
            var requestObjective_objective_TimeWindow_objective_TimeWindow_RollingIsNull = true;
            requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling = new Amazon.CloudWatchOmni.Model.SloRollingWindow();
            System.Int32? requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling_objective_TimeWindow_Rolling_Day = null;
            if (cmdletContext.Objective_TimeWindow_Rolling_Day != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling_objective_TimeWindow_Rolling_Day = cmdletContext.Objective_TimeWindow_Rolling_Day.Value;
            }
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling_objective_TimeWindow_Rolling_Day != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling.Days = requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling_objective_TimeWindow_Rolling_Day.Value;
                requestObjective_objective_TimeWindow_objective_TimeWindow_RollingIsNull = false;
            }
             // determine if requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling should be set to null
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_RollingIsNull)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling = null;
            }
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling != null)
            {
                requestObjective_objective_TimeWindow.Rolling = requestObjective_objective_TimeWindow_objective_TimeWindow_Rolling;
                requestObjective_objective_TimeWindowIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.SloCalendarWindow requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar = null;
            
             // populate Calendar
            var requestObjective_objective_TimeWindow_objective_TimeWindow_CalendarIsNull = true;
            requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar = new Amazon.CloudWatchOmni.Model.SloCalendarWindow();
            System.String requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_TimeZone = null;
            if (cmdletContext.Objective_TimeWindow_Calendar_TimeZone != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_TimeZone = cmdletContext.Objective_TimeWindow_Calendar_TimeZone;
            }
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_TimeZone != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar.TimeZone = requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_TimeZone;
                requestObjective_objective_TimeWindow_objective_TimeWindow_CalendarIsNull = false;
            }
            Amazon.CloudWatchOmni.SloCalendarUnit requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_Unit = null;
            if (cmdletContext.Objective_TimeWindow_Calendar_Unit != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_Unit = cmdletContext.Objective_TimeWindow_Calendar_Unit;
            }
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_Unit != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar.Unit = requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_Unit;
                requestObjective_objective_TimeWindow_objective_TimeWindow_CalendarIsNull = false;
            }
            Amazon.CloudWatchOmni.SloWeekDay requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_WeekStartDay = null;
            if (cmdletContext.Objective_TimeWindow_Calendar_WeekStartDay != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_WeekStartDay = cmdletContext.Objective_TimeWindow_Calendar_WeekStartDay;
            }
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_WeekStartDay != null)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar.WeekStartDay = requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar_objective_TimeWindow_Calendar_WeekStartDay;
                requestObjective_objective_TimeWindow_objective_TimeWindow_CalendarIsNull = false;
            }
             // determine if requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar should be set to null
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_CalendarIsNull)
            {
                requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar = null;
            }
            if (requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar != null)
            {
                requestObjective_objective_TimeWindow.Calendar = requestObjective_objective_TimeWindow_objective_TimeWindow_Calendar;
                requestObjective_objective_TimeWindowIsNull = false;
            }
             // determine if requestObjective_objective_TimeWindow should be set to null
            if (requestObjective_objective_TimeWindowIsNull)
            {
                requestObjective_objective_TimeWindow = null;
            }
            if (requestObjective_objective_TimeWindow != null)
            {
                request.Objective.TimeWindow = requestObjective_objective_TimeWindow;
                requestObjectiveIsNull = false;
            }
             // determine if request.Objective should be set to null
            if (requestObjectiveIsNull)
            {
                request.Objective = null;
            }
            
             // populate ServiceAttributes
            var requestServiceAttributesIsNull = true;
            request.ServiceAttributes = new Amazon.CloudWatchOmni.Model.SloServiceAttributes();
            System.String requestServiceAttributes_serviceAttributes_CloudAccountId = null;
            if (cmdletContext.ServiceAttributes_CloudAccountId != null)
            {
                requestServiceAttributes_serviceAttributes_CloudAccountId = cmdletContext.ServiceAttributes_CloudAccountId;
            }
            if (requestServiceAttributes_serviceAttributes_CloudAccountId != null)
            {
                request.ServiceAttributes.CloudAccountId = requestServiceAttributes_serviceAttributes_CloudAccountId;
                requestServiceAttributesIsNull = false;
            }
            System.String requestServiceAttributes_serviceAttributes_CloudProvider = null;
            if (cmdletContext.ServiceAttributes_CloudProvider != null)
            {
                requestServiceAttributes_serviceAttributes_CloudProvider = cmdletContext.ServiceAttributes_CloudProvider;
            }
            if (requestServiceAttributes_serviceAttributes_CloudProvider != null)
            {
                request.ServiceAttributes.CloudProvider = requestServiceAttributes_serviceAttributes_CloudProvider;
                requestServiceAttributesIsNull = false;
            }
            System.String requestServiceAttributes_serviceAttributes_CloudRegion = null;
            if (cmdletContext.ServiceAttributes_CloudRegion != null)
            {
                requestServiceAttributes_serviceAttributes_CloudRegion = cmdletContext.ServiceAttributes_CloudRegion;
            }
            if (requestServiceAttributes_serviceAttributes_CloudRegion != null)
            {
                request.ServiceAttributes.CloudRegion = requestServiceAttributes_serviceAttributes_CloudRegion;
                requestServiceAttributesIsNull = false;
            }
            System.String requestServiceAttributes_serviceAttributes_DeploymentEnvironmentName = null;
            if (cmdletContext.ServiceAttributes_DeploymentEnvironmentName != null)
            {
                requestServiceAttributes_serviceAttributes_DeploymentEnvironmentName = cmdletContext.ServiceAttributes_DeploymentEnvironmentName;
            }
            if (requestServiceAttributes_serviceAttributes_DeploymentEnvironmentName != null)
            {
                request.ServiceAttributes.DeploymentEnvironmentName = requestServiceAttributes_serviceAttributes_DeploymentEnvironmentName;
                requestServiceAttributesIsNull = false;
            }
            System.String requestServiceAttributes_serviceAttributes_ServiceName = null;
            if (cmdletContext.ServiceAttributes_ServiceName != null)
            {
                requestServiceAttributes_serviceAttributes_ServiceName = cmdletContext.ServiceAttributes_ServiceName;
            }
            if (requestServiceAttributes_serviceAttributes_ServiceName != null)
            {
                request.ServiceAttributes.ServiceName = requestServiceAttributes_serviceAttributes_ServiceName;
                requestServiceAttributesIsNull = false;
            }
            System.String requestServiceAttributes_serviceAttributes_ServiceNamespace = null;
            if (cmdletContext.ServiceAttributes_ServiceNamespace != null)
            {
                requestServiceAttributes_serviceAttributes_ServiceNamespace = cmdletContext.ServiceAttributes_ServiceNamespace;
            }
            if (requestServiceAttributes_serviceAttributes_ServiceNamespace != null)
            {
                request.ServiceAttributes.ServiceNamespace = requestServiceAttributes_serviceAttributes_ServiceNamespace;
                requestServiceAttributesIsNull = false;
            }
             // determine if request.ServiceAttributes should be set to null
            if (requestServiceAttributesIsNull)
            {
                request.ServiceAttributes = null;
            }
            
             // populate Sli
            var requestSliIsNull = true;
            request.Sli = new Amazon.CloudWatchOmni.Model.Sli();
            Amazon.CloudWatchOmni.Model.SliEvents requestSli_sli_Events = null;
            
             // populate Events
            var requestSli_sli_EventsIsNull = true;
            requestSli_sli_Events = new Amazon.CloudWatchOmni.Model.SliEvents();
            Amazon.CloudWatchOmni.Model.AlertRuleQuery requestSli_sli_Events_sli_Events_Bad = null;
            
             // populate Bad
            var requestSli_sli_Events_sli_Events_BadIsNull = true;
            requestSli_sli_Events_sli_Events_Bad = new Amazon.CloudWatchOmni.Model.AlertRuleQuery();
            System.String requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Expression = null;
            if (cmdletContext.Sli_Events_Bad_Expression != null)
            {
                requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Expression = cmdletContext.Sli_Events_Bad_Expression;
            }
            if (requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Expression != null)
            {
                requestSli_sli_Events_sli_Events_Bad.Expression = requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Expression;
                requestSli_sli_Events_sli_Events_BadIsNull = false;
            }
            Amazon.CloudWatchOmni.QueryLanguage requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Language = null;
            if (cmdletContext.Sli_Events_Bad_Language != null)
            {
                requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Language = cmdletContext.Sli_Events_Bad_Language;
            }
            if (requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Language != null)
            {
                requestSli_sli_Events_sli_Events_Bad.Language = requestSli_sli_Events_sli_Events_Bad_sli_Events_Bad_Language;
                requestSli_sli_Events_sli_Events_BadIsNull = false;
            }
             // determine if requestSli_sli_Events_sli_Events_Bad should be set to null
            if (requestSli_sli_Events_sli_Events_BadIsNull)
            {
                requestSli_sli_Events_sli_Events_Bad = null;
            }
            if (requestSli_sli_Events_sli_Events_Bad != null)
            {
                requestSli_sli_Events.Bad = requestSli_sli_Events_sli_Events_Bad;
                requestSli_sli_EventsIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AlertRuleQuery requestSli_sli_Events_sli_Events_Good = null;
            
             // populate Good
            var requestSli_sli_Events_sli_Events_GoodIsNull = true;
            requestSli_sli_Events_sli_Events_Good = new Amazon.CloudWatchOmni.Model.AlertRuleQuery();
            System.String requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Expression = null;
            if (cmdletContext.Sli_Events_Good_Expression != null)
            {
                requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Expression = cmdletContext.Sli_Events_Good_Expression;
            }
            if (requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Expression != null)
            {
                requestSli_sli_Events_sli_Events_Good.Expression = requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Expression;
                requestSli_sli_Events_sli_Events_GoodIsNull = false;
            }
            Amazon.CloudWatchOmni.QueryLanguage requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Language = null;
            if (cmdletContext.Sli_Events_Good_Language != null)
            {
                requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Language = cmdletContext.Sli_Events_Good_Language;
            }
            if (requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Language != null)
            {
                requestSli_sli_Events_sli_Events_Good.Language = requestSli_sli_Events_sli_Events_Good_sli_Events_Good_Language;
                requestSli_sli_Events_sli_Events_GoodIsNull = false;
            }
             // determine if requestSli_sli_Events_sli_Events_Good should be set to null
            if (requestSli_sli_Events_sli_Events_GoodIsNull)
            {
                requestSli_sli_Events_sli_Events_Good = null;
            }
            if (requestSli_sli_Events_sli_Events_Good != null)
            {
                requestSli_sli_Events.Good = requestSli_sli_Events_sli_Events_Good;
                requestSli_sli_EventsIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AlertRuleQuery requestSli_sli_Events_sli_Events_Total = null;
            
             // populate Total
            var requestSli_sli_Events_sli_Events_TotalIsNull = true;
            requestSli_sli_Events_sli_Events_Total = new Amazon.CloudWatchOmni.Model.AlertRuleQuery();
            System.String requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Expression = null;
            if (cmdletContext.Sli_Events_Total_Expression != null)
            {
                requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Expression = cmdletContext.Sli_Events_Total_Expression;
            }
            if (requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Expression != null)
            {
                requestSli_sli_Events_sli_Events_Total.Expression = requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Expression;
                requestSli_sli_Events_sli_Events_TotalIsNull = false;
            }
            Amazon.CloudWatchOmni.QueryLanguage requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Language = null;
            if (cmdletContext.Sli_Events_Total_Language != null)
            {
                requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Language = cmdletContext.Sli_Events_Total_Language;
            }
            if (requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Language != null)
            {
                requestSli_sli_Events_sli_Events_Total.Language = requestSli_sli_Events_sli_Events_Total_sli_Events_Total_Language;
                requestSli_sli_Events_sli_Events_TotalIsNull = false;
            }
             // determine if requestSli_sli_Events_sli_Events_Total should be set to null
            if (requestSli_sli_Events_sli_Events_TotalIsNull)
            {
                requestSli_sli_Events_sli_Events_Total = null;
            }
            if (requestSli_sli_Events_sli_Events_Total != null)
            {
                requestSli_sli_Events.Total = requestSli_sli_Events_sli_Events_Total;
                requestSli_sli_EventsIsNull = false;
            }
             // determine if requestSli_sli_Events should be set to null
            if (requestSli_sli_EventsIsNull)
            {
                requestSli_sli_Events = null;
            }
            if (requestSli_sli_Events != null)
            {
                request.Sli.Events = requestSli_sli_Events;
                requestSliIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.SliPeriods requestSli_sli_Periods = null;
            
             // populate Periods
            var requestSli_sli_PeriodsIsNull = true;
            requestSli_sli_Periods = new Amazon.CloudWatchOmni.Model.SliPeriods();
            System.Int32? requestSli_sli_Periods_sli_Periods_PeriodMinute = null;
            if (cmdletContext.Sli_Periods_PeriodMinute != null)
            {
                requestSli_sli_Periods_sli_Periods_PeriodMinute = cmdletContext.Sli_Periods_PeriodMinute.Value;
            }
            if (requestSli_sli_Periods_sli_Periods_PeriodMinute != null)
            {
                requestSli_sli_Periods.PeriodMinutes = requestSli_sli_Periods_sli_Periods_PeriodMinute.Value;
                requestSli_sli_PeriodsIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.SliPeriodCondition requestSli_sli_Periods_sli_Periods_Bad = null;
            
             // populate Bad
            var requestSli_sli_Periods_sli_Periods_BadIsNull = true;
            requestSli_sli_Periods_sli_Periods_Bad = new Amazon.CloudWatchOmni.Model.SliPeriodCondition();
            Amazon.CloudWatchOmni.Comparator requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Comparator = null;
            if (cmdletContext.Sli_Periods_Bad_Comparator != null)
            {
                requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Comparator = cmdletContext.Sli_Periods_Bad_Comparator;
            }
            if (requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Comparator != null)
            {
                requestSli_sli_Periods_sli_Periods_Bad.Comparator = requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Comparator;
                requestSli_sli_Periods_sli_Periods_BadIsNull = false;
            }
            System.Double? requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Threshold = null;
            if (cmdletContext.Sli_Periods_Bad_Threshold != null)
            {
                requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Threshold = cmdletContext.Sli_Periods_Bad_Threshold.Value;
            }
            if (requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Threshold != null)
            {
                requestSli_sli_Periods_sli_Periods_Bad.Threshold = requestSli_sli_Periods_sli_Periods_Bad_sli_Periods_Bad_Threshold.Value;
                requestSli_sli_Periods_sli_Periods_BadIsNull = false;
            }
             // determine if requestSli_sli_Periods_sli_Periods_Bad should be set to null
            if (requestSli_sli_Periods_sli_Periods_BadIsNull)
            {
                requestSli_sli_Periods_sli_Periods_Bad = null;
            }
            if (requestSli_sli_Periods_sli_Periods_Bad != null)
            {
                requestSli_sli_Periods.Bad = requestSli_sli_Periods_sli_Periods_Bad;
                requestSli_sli_PeriodsIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.SliPeriodCondition requestSli_sli_Periods_sli_Periods_Good = null;
            
             // populate Good
            var requestSli_sli_Periods_sli_Periods_GoodIsNull = true;
            requestSli_sli_Periods_sli_Periods_Good = new Amazon.CloudWatchOmni.Model.SliPeriodCondition();
            Amazon.CloudWatchOmni.Comparator requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Comparator = null;
            if (cmdletContext.Sli_Periods_Good_Comparator != null)
            {
                requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Comparator = cmdletContext.Sli_Periods_Good_Comparator;
            }
            if (requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Comparator != null)
            {
                requestSli_sli_Periods_sli_Periods_Good.Comparator = requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Comparator;
                requestSli_sli_Periods_sli_Periods_GoodIsNull = false;
            }
            System.Double? requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Threshold = null;
            if (cmdletContext.Sli_Periods_Good_Threshold != null)
            {
                requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Threshold = cmdletContext.Sli_Periods_Good_Threshold.Value;
            }
            if (requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Threshold != null)
            {
                requestSli_sli_Periods_sli_Periods_Good.Threshold = requestSli_sli_Periods_sli_Periods_Good_sli_Periods_Good_Threshold.Value;
                requestSli_sli_Periods_sli_Periods_GoodIsNull = false;
            }
             // determine if requestSli_sli_Periods_sli_Periods_Good should be set to null
            if (requestSli_sli_Periods_sli_Periods_GoodIsNull)
            {
                requestSli_sli_Periods_sli_Periods_Good = null;
            }
            if (requestSli_sli_Periods_sli_Periods_Good != null)
            {
                requestSli_sli_Periods.Good = requestSli_sli_Periods_sli_Periods_Good;
                requestSli_sli_PeriodsIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AlertRuleQuery requestSli_sli_Periods_sli_Periods_Query = null;
            
             // populate Query
            var requestSli_sli_Periods_sli_Periods_QueryIsNull = true;
            requestSli_sli_Periods_sli_Periods_Query = new Amazon.CloudWatchOmni.Model.AlertRuleQuery();
            System.String requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Expression = null;
            if (cmdletContext.Sli_Periods_Query_Expression != null)
            {
                requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Expression = cmdletContext.Sli_Periods_Query_Expression;
            }
            if (requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Expression != null)
            {
                requestSli_sli_Periods_sli_Periods_Query.Expression = requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Expression;
                requestSli_sli_Periods_sli_Periods_QueryIsNull = false;
            }
            Amazon.CloudWatchOmni.QueryLanguage requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Language = null;
            if (cmdletContext.Sli_Periods_Query_Language != null)
            {
                requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Language = cmdletContext.Sli_Periods_Query_Language;
            }
            if (requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Language != null)
            {
                requestSli_sli_Periods_sli_Periods_Query.Language = requestSli_sli_Periods_sli_Periods_Query_sli_Periods_Query_Language;
                requestSli_sli_Periods_sli_Periods_QueryIsNull = false;
            }
             // determine if requestSli_sli_Periods_sli_Periods_Query should be set to null
            if (requestSli_sli_Periods_sli_Periods_QueryIsNull)
            {
                requestSli_sli_Periods_sli_Periods_Query = null;
            }
            if (requestSli_sli_Periods_sli_Periods_Query != null)
            {
                requestSli_sli_Periods.Query = requestSli_sli_Periods_sli_Periods_Query;
                requestSli_sli_PeriodsIsNull = false;
            }
             // determine if requestSli_sli_Periods should be set to null
            if (requestSli_sli_PeriodsIsNull)
            {
                requestSli_sli_Periods = null;
            }
            if (requestSli_sli_Periods != null)
            {
                request.Sli.Periods = requestSli_sli_Periods;
                requestSliIsNull = false;
            }
             // determine if request.Sli should be set to null
            if (requestSliIsNull)
            {
                request.Sli = null;
            }
            if (cmdletContext.SpaceId != null)
            {
                request.SpaceId = cmdletContext.SpaceId;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.CloudWatchOmni.Model.CreateOmniSloResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.CreateOmniSloRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "CreateOmniSlo");
            try
            {
                return client.CreateOmniSloAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.String Name { get; set; }
            public System.Double? Objective_Target { get; set; }
            public System.String Objective_TimeWindow_Calendar_TimeZone { get; set; }
            public Amazon.CloudWatchOmni.SloCalendarUnit Objective_TimeWindow_Calendar_Unit { get; set; }
            public Amazon.CloudWatchOmni.SloWeekDay Objective_TimeWindow_Calendar_WeekStartDay { get; set; }
            public System.Int32? Objective_TimeWindow_Rolling_Day { get; set; }
            public System.Double? Objective_WarningBudgetConsumedRatio { get; set; }
            public System.String ServiceAttributes_CloudAccountId { get; set; }
            public System.String ServiceAttributes_CloudProvider { get; set; }
            public System.String ServiceAttributes_CloudRegion { get; set; }
            public System.String ServiceAttributes_DeploymentEnvironmentName { get; set; }
            public System.String ServiceAttributes_ServiceName { get; set; }
            public System.String ServiceAttributes_ServiceNamespace { get; set; }
            public System.String Sli_Events_Bad_Expression { get; set; }
            public Amazon.CloudWatchOmni.QueryLanguage Sli_Events_Bad_Language { get; set; }
            public System.String Sli_Events_Good_Expression { get; set; }
            public Amazon.CloudWatchOmni.QueryLanguage Sli_Events_Good_Language { get; set; }
            public System.String Sli_Events_Total_Expression { get; set; }
            public Amazon.CloudWatchOmni.QueryLanguage Sli_Events_Total_Language { get; set; }
            public Amazon.CloudWatchOmni.Comparator Sli_Periods_Bad_Comparator { get; set; }
            public System.Double? Sli_Periods_Bad_Threshold { get; set; }
            public Amazon.CloudWatchOmni.Comparator Sli_Periods_Good_Comparator { get; set; }
            public System.Double? Sli_Periods_Good_Threshold { get; set; }
            public System.Int32? Sli_Periods_PeriodMinute { get; set; }
            public System.String Sli_Periods_Query_Expression { get; set; }
            public Amazon.CloudWatchOmni.QueryLanguage Sli_Periods_Query_Language { get; set; }
            public System.String SpaceId { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.CreateOmniSloResponse, NewCWOMOmniSloCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Slo;
        }
        
    }
}
