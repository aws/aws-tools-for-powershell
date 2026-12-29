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
using Amazon.Connect;
using Amazon.Connect.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CONN
{
    /// <summary>
    /// Creates an analytics dashboard for the specified Connect Customer instance. A dashboard
    /// contains data segments, optional filters and filter options, and a list of widgets.
    /// Each widget is either a link to a saved analytics widget or an inline widget that
    /// is defined in the dashboard itself.
    /// </summary>
    [Cmdlet("New", "CONNAnalyticsDashboard", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Connect.Model.CreateAnalyticsDashboardResponse")]
    [AWSCmdlet("Calls the Amazon Connect Service CreateAnalyticsDashboard API operation.", Operation = new[] {"CreateAnalyticsDashboard"}, SelectReturnType = typeof(Amazon.Connect.Model.CreateAnalyticsDashboardResponse))]
    [AWSCmdletOutput("Amazon.Connect.Model.CreateAnalyticsDashboardResponse",
        "This cmdlet returns an Amazon.Connect.Model.CreateAnalyticsDashboardResponse object containing multiple properties."
    )]
    public partial class NewCONNAnalyticsDashboardCmdlet : AmazonConnectClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Filters_AndCondition
        /// <summary>
        /// <para>
        /// <para>Criteria that must all match.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_AndConditions")]
        public Amazon.Connect.Model.AnalyticsFilterSearchCriteria[] Filters_AndCondition { get; set; }
        #endregion
        
        #region Parameter Filters_BooleanCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>IS_TRUE</c> | <c>IS_FALSE</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsBooleanConditionComparison")]
        public Amazon.Connect.AnalyticsBooleanConditionComparison Filters_BooleanCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter Filters_MetricCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c>
        /// | <c>GREATER_OR_EQUAL</c> | <c>EQUAL</c> | <c>NOT_APPLICABLE</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsMetricConditionComparison")]
        public Amazon.Connect.AnalyticsMetricConditionComparison Filters_MetricCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter Filters_NumberCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c>
        /// | <c>GREATER_OR_EQUAL</c> | <c>BETWEEN</c> | <c>EQUAL</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsNumberConditionComparison")]
        public Amazon.Connect.AnalyticsNumberConditionComparison Filters_NumberCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter Filters_StringCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>MATCHES_ANY</c> | <c>NOT_EXISTS</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsStringConditionComparison")]
        public Amazon.Connect.AnalyticsStringConditionComparison Filters_StringCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter DataSegment
        /// <summary>
        /// <para>
        /// <para>The data segments of the dashboard, which narrows the set of data to retrieve to a
        /// specified time range or filters. A dashboard has one or two data segments, and one
        /// of them must have the <c>Id</c><c>Initial</c> with a time range set.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DataSegments")]
        public Amazon.Connect.Model.AnalyticsDataSegment[] DataSegment { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the dashboard.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Filters_NumberCondition_FilterKeyType
        /// <summary>
        /// <para>
        /// <para>The type of the filter key. Valid values: <c>PROFICIENCY</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_NumberCondition_FilterKeyType { get; set; }
        #endregion
        
        #region Parameter Filters_StringCondition_FilterKeyType
        /// <summary>
        /// <para>
        /// <para>The type of the filter key. Valid values: <c>PROFICIENCY</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_StringCondition_FilterKeyType { get; set; }
        #endregion
        
        #region Parameter FilterOption
        /// <summary>
        /// <para>
        /// <para>The filters that users viewing the dashboard can change.</para><para>Valid filter options: <c>AGENT</c> | <c>AGENT_STATUS</c> | <c>AI_AGENT_NAME</c> |
        /// <c>AI_AGENT_TYPE</c> | <c>AI_PROMPT_TYPE</c> | <c>AI_TOOL_NAME</c> | <c>AI_USE_CASE</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_ONE</c> | <c>AGENT_HIERARCHY_LEVEL_TWO</c> | <c>AGENT_HIERARCHY_LEVEL_THREE</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_FOUR</c> | <c>AGENT_HIERARCHY_LEVEL_FIVE</c> | <c>ASSIGNED_USER</c>
        /// | <c>BOT_ID</c> | <c>BOT_LOCALE</c> | <c>BOT_VERSION</c> | <c>CAMPAIGN</c> | <c>CAMPAIGN_DELIVERY_EVENT_TYPE</c>
        /// | <c>CASE_STATUS</c> | <c>CASE_TEMPLATE_ARN</c> | <c>CHANNEL</c> | <c>CONTACT_CATEGORY</c>
        /// | <c>CONTACT_STATE</c> | <c>contact/segmentAttributes/connect:Subtype</c> | <c>contact/segmentAttributes/connect:ValidationTestType</c>
        /// | <c>contact/segmentAttributes/connect:WorkloadType</c> | <c>CURRENT_ACTIVE_SLOTS</c>
        /// | <c>CURRENT_AGENT_ADHERENCE_STATUS</c> | <c>CURRENT_AGENT_SCHEDULED_ACTIVITY</c>
        /// | <c>CURRENT_AGENT_ADHERENCE_STATUS_DURATION</c> | <c>CURRENT_AGENT_SCHEDULE_ADHERENCE</c>
        /// | <c>CURRENT_SLOTS_ACTIVE</c> | <c>DELIVERY_DISPOSITION</c> | <c>EMAIL_ADDRESS</c>
        /// | <c>EVALUATED_PARTICIPANT_ID</c> | <c>EVALUATED_PARTICIPANT_TYPE</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATION_QUESTION</c> | <c>EVALUATION_SECTION</c> | <c>EVALUATION_SOURCE</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOW_TYPE</c> | <c>FLOWS_MODULE_RESOURCE_ID</c> | <c>FLOWS_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>LAST_UPDATED_USER</c> | <c>LIFETIME_VALUE</c> | <c>PERFORMED_BY_USER_ARN</c>
        /// | <c>PROFICIENCY</c> | <c>Q_CONNECT_ENABLED</c> | <c>QUEUE</c> | <c>REPEAT_CALLER</c>
        /// | <c>ROUTING_PROFILE</c> | <c>ROUTING_STEP_EXPRESSION</c> | <c>SLA_NAME</c> | <c>SLA_STATUS</c>
        /// | <c>TELEPHONE_NUMBER</c> | <c>TEST_CASE</c> | <c>TEST_CASE_EXECUTION_RESULT</c> |
        /// </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("FilterOptions")]
        public Amazon.Connect.Model.AnalyticsFilterOption[] FilterOption { get; set; }
        #endregion
        
        #region Parameter InstanceId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Connect Customer instance. You can <a href="https://docs.aws.amazon.com/connect/latest/adminguide/find-instance-arn.html">find
        /// the instance ID</a> in the Amazon Resource Name (ARN) of the instance.</para>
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
        public System.String InstanceId { get; set; }
        #endregion
        
        #region Parameter Filters_BooleanCondition_Key
        /// <summary>
        /// <para>
        /// <para>The filter key. Valid values: <c>Q_CONNECT_ENABLED</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_BooleanCondition_Key { get; set; }
        #endregion
        
        #region Parameter Filters_NumberCondition_Key
        /// <summary>
        /// <para>
        /// <para>The filter key. Valid values are a predefined attribute key, followed by a double
        /// colon and a value. An example is <c>Language::English</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_NumberCondition_Key { get; set; }
        #endregion
        
        #region Parameter Filters_StringCondition_Key
        /// <summary>
        /// <para>
        /// <para>The filter key.</para><para>Valid filter keys: <c>AGENT</c> | <c>AGENT_STATUS</c> | <c>AI_AGENT_NAME</c> | <c>AI_AGENT_TYPE</c>
        /// | <c>AI_PROMPT_TYPE</c> | <c>AI_TOOL_NAME</c> | <c>AI_USE_CASE</c> | <c>AGENT_HIERARCHY_LEVEL_ONE</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_TWO</c> | <c>AGENT_HIERARCHY_LEVEL_THREE</c> | <c>AGENT_HIERARCHY_LEVEL_FOUR</c>
        /// | <c>AGENT_HIERARCHY_LEVEL_FIVE</c> | <c>ASSIGNED_USER</c> | <c>BOT_ID</c> | <c>BOT_LOCALE</c>
        /// | <c>BOT_VERSION</c> | <c>CAMPAIGN</c> | <c>CAMPAIGN_DELIVERY_EVENT_TYPE</c> | <c>CASE_STATUS</c>
        /// | <c>CASE_TEMPLATE_ARN</c> | <c>CHANNEL</c> | <c>CONTACT_CATEGORY</c> | <c>CONTACT_STATE</c>
        /// | <c>contact/segmentAttributes/connect:Subtype</c> | <c>contact/segmentAttributes/connect:ValidationTestType</c>
        /// | <c>contact/segmentAttributes/connect:WorkloadType</c> | <c>CURRENT_AGENT_ADHERENCE_STATUS</c>
        /// | <c>CURRENT_AGENT_SCHEDULED_ACTIVITY</c> | <c>DELIVERY_DISPOSITION</c> | <c>EMAIL_ADDRESS</c>
        /// | <c>EVALUATED_PARTICIPANT_ID</c> | <c>EVALUATED_PARTICIPANT_TYPE</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATION_QUESTION</c> | <c>EVALUATION_SECTION</c> | <c>EVALUATION_SOURCE</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOW_TYPE</c> | <c>FLOWS_MODULE_RESOURCE_ID</c> | <c>FLOWS_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>LAST_UPDATED_USER</c> | <c>LIFETIME_VALUE</c> | <c>PERFORMED_BY_USER_ARN</c>
        /// | <c>QUEUE</c> | <c>REPEAT_CALLER</c> | <c>ROUTING_PROFILE</c> | <c>ROUTING_STEP_EXPRESSION</c>
        /// | <c>SLA_NAME</c> | <c>SLA_STATUS</c> | <c>TELEPHONE_NUMBER</c> | <c>TEST_CASE</c>
        /// | <c>TEST_CASE_EXECUTION_RESULT</c> | </para><para> Other valid values include user defined predefined attribute keys that have been
        /// enabled to be used for analytics.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_StringCondition_Key { get; set; }
        #endregion
        
        #region Parameter Filters_MetricCondition_MetricAlias
        /// <summary>
        /// <para>
        /// <para>The alias of the metric.</para><para> Valid metrics for filtering include: <c>CURRENT_ACTIVE_SLOTS</c> | <c>CURRENT_AGENT_ADHERENCE_STATUS_DURATION</c>
        /// | <c>CURRENT_AGENT_SCHEDULE_ADHERENCE</c> | <c>CURRENT_SLOTS_ACTIVE</c>. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_MetricCondition_MetricAlias { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the dashboard.</para>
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
        
        #region Parameter Filters_OrCondition
        /// <summary>
        /// <para>
        /// <para>Criteria of which at least one must match.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_OrConditions")]
        public Amazon.Connect.Model.AnalyticsFilterSearchCriteria[] Filters_OrCondition { get; set; }
        #endregion
        
        #region Parameter OwnerId
        /// <summary>
        /// <para>
        /// <para>The identifier of the owner of the dashboard. This would correspond to a Connect Customer
        /// user id.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OwnerId { get; set; }
        #endregion
        
        #region Parameter Filters_TagCondition_ResourceType
        /// <summary>
        /// <para>
        /// <para>The resource type that the tags belong to.</para><para>Valid resource types: <c>AGENT</c> | <c>CONTACT_CATEGORY</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOWS_RESOURCE_ID</c> | <c>FLOWS_MODULE_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>QUEUE</c> | <c>ROUTING_PROFILE</c> | <c>TEST_CASE</c>
        /// | </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filters_TagCondition_ResourceType { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>The status of the dashboard. Valid values: <c>PUBLISHED</c> | <c>SAVED</c>. Set to
        /// <c>PUBLISHED</c> to make the dashboard available to users, or <c>SAVED</c> to keep
        /// it in draft state.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsDashboardStatus")]
        public Amazon.Connect.AnalyticsDashboardStatus Status { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags used to organize, track, or control access for this resource. For example,
        /// { "Tags": {"key1":"value1", "key2":"value2"} }.</para><para />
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
        
        #region Parameter TemplateType
        /// <summary>
        /// <para>
        /// <para>The template type that the dashboard is created from.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TemplateType { get; set; }
        #endregion
        
        #region Parameter TemplateVersion
        /// <summary>
        /// <para>
        /// <para>The template version that the dashboard is created from.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? TemplateVersion { get; set; }
        #endregion
        
        #region Parameter Filters_NumberCondition_Unit
        /// <summary>
        /// <para>
        /// <para>The unit of the values. Valid values: <c>SECONDS</c> | <c>MINUTES</c> | <c>HOURS</c>
        /// | <c>DAYS</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsWidgetUnit")]
        public Amazon.Connect.AnalyticsWidgetUnit Filters_NumberCondition_Unit { get; set; }
        #endregion
        
        #region Parameter Filters_MetricCondition_Value
        /// <summary>
        /// <para>
        /// <para>The values to compare against.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_MetricCondition_Values")]
        public System.Double[] Filters_MetricCondition_Value { get; set; }
        #endregion
        
        #region Parameter Filters_NumberCondition_Value
        /// <summary>
        /// <para>
        /// <para>The values to compare against.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_NumberCondition_Values")]
        public System.Double[] Filters_NumberCondition_Value { get; set; }
        #endregion
        
        #region Parameter Filters_StringCondition_Value
        /// <summary>
        /// <para>
        /// <para>The values to compare against.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_StringCondition_Values")]
        public System.String[] Filters_StringCondition_Value { get; set; }
        #endregion
        
        #region Parameter Filters_TagCondition_Value
        /// <summary>
        /// <para>
        /// <para>The tags to match.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters_TagCondition_Values")]
        public Amazon.Connect.Model.AnalyticsTagFilterValue[] Filters_TagCondition_Value { get; set; }
        #endregion
        
        #region Parameter Widget
        /// <summary>
        /// <para>
        /// <para>The widgets on the dashboard. A dashboard can have 1 to 11 widgets.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Widgets")]
        public Amazon.Connect.Model.AnalyticsDashboardWidget[] Widget { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If not provided, the Amazon Web Services SDK populates this field. For
        /// more information about idempotency, see <a href="https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/">Making
        /// retries safe with idempotent APIs</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Connect.Model.CreateAnalyticsDashboardResponse).
        /// Specifying the name of a property of type Amazon.Connect.Model.CreateAnalyticsDashboardResponse will result in that property being returned.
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.InstanceId),
                nameof(this.Name)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CONNAnalyticsDashboard (CreateAnalyticsDashboard)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Connect.Model.CreateAnalyticsDashboardResponse, NewCONNAnalyticsDashboardCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            if (this.DataSegment != null)
            {
                context.DataSegment = new List<Amazon.Connect.Model.AnalyticsDataSegment>(this.DataSegment);
            }
            context.Description = this.Description;
            if (this.FilterOption != null)
            {
                context.FilterOption = new List<Amazon.Connect.Model.AnalyticsFilterOption>(this.FilterOption);
            }
            if (this.Filters_AndCondition != null)
            {
                context.Filters_AndCondition = new List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria>(this.Filters_AndCondition);
            }
            context.Filters_BooleanCondition_Comparison = this.Filters_BooleanCondition_Comparison;
            context.Filters_BooleanCondition_Key = this.Filters_BooleanCondition_Key;
            context.Filters_MetricCondition_Comparison = this.Filters_MetricCondition_Comparison;
            context.Filters_MetricCondition_MetricAlias = this.Filters_MetricCondition_MetricAlias;
            if (this.Filters_MetricCondition_Value != null)
            {
                context.Filters_MetricCondition_Value = new List<System.Double>(this.Filters_MetricCondition_Value);
            }
            context.Filters_NumberCondition_Comparison = this.Filters_NumberCondition_Comparison;
            context.Filters_NumberCondition_FilterKeyType = this.Filters_NumberCondition_FilterKeyType;
            context.Filters_NumberCondition_Key = this.Filters_NumberCondition_Key;
            context.Filters_NumberCondition_Unit = this.Filters_NumberCondition_Unit;
            if (this.Filters_NumberCondition_Value != null)
            {
                context.Filters_NumberCondition_Value = new List<System.Double>(this.Filters_NumberCondition_Value);
            }
            if (this.Filters_OrCondition != null)
            {
                context.Filters_OrCondition = new List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria>(this.Filters_OrCondition);
            }
            context.Filters_StringCondition_Comparison = this.Filters_StringCondition_Comparison;
            context.Filters_StringCondition_FilterKeyType = this.Filters_StringCondition_FilterKeyType;
            context.Filters_StringCondition_Key = this.Filters_StringCondition_Key;
            if (this.Filters_StringCondition_Value != null)
            {
                context.Filters_StringCondition_Value = new List<System.String>(this.Filters_StringCondition_Value);
            }
            context.Filters_TagCondition_ResourceType = this.Filters_TagCondition_ResourceType;
            if (this.Filters_TagCondition_Value != null)
            {
                context.Filters_TagCondition_Value = new List<Amazon.Connect.Model.AnalyticsTagFilterValue>(this.Filters_TagCondition_Value);
            }
            context.InstanceId = this.InstanceId;
            #if MODULAR
            if (this.InstanceId == null && ParameterWasBound(nameof(this.InstanceId)))
            {
                WriteWarning("You are passing $null as a value for parameter InstanceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.OwnerId = this.OwnerId;
            context.Status = this.Status;
            #if MODULAR
            if (this.Status == null && ParameterWasBound(nameof(this.Status)))
            {
                WriteWarning("You are passing $null as a value for parameter Status which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            context.TemplateType = this.TemplateType;
            context.TemplateVersion = this.TemplateVersion;
            if (this.Widget != null)
            {
                context.Widget = new List<Amazon.Connect.Model.AnalyticsDashboardWidget>(this.Widget);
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
            var request = new Amazon.Connect.Model.CreateAnalyticsDashboardRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DataSegment != null)
            {
                request.DataSegments = cmdletContext.DataSegment;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.FilterOption != null)
            {
                request.FilterOptions = cmdletContext.FilterOption;
            }
            
             // populate Filters
            var requestFiltersIsNull = true;
            request.Filters = new Amazon.Connect.Model.AnalyticsFilterSearchCriteria();
            List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> requestFilters_filters_AndCondition = null;
            if (cmdletContext.Filters_AndCondition != null)
            {
                requestFilters_filters_AndCondition = cmdletContext.Filters_AndCondition;
            }
            if (requestFilters_filters_AndCondition != null)
            {
                request.Filters.AndConditions = requestFilters_filters_AndCondition;
                requestFiltersIsNull = false;
            }
            List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> requestFilters_filters_OrCondition = null;
            if (cmdletContext.Filters_OrCondition != null)
            {
                requestFilters_filters_OrCondition = cmdletContext.Filters_OrCondition;
            }
            if (requestFilters_filters_OrCondition != null)
            {
                request.Filters.OrConditions = requestFilters_filters_OrCondition;
                requestFiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsBooleanFilterCondition requestFilters_filters_BooleanCondition = null;
            
             // populate BooleanCondition
            var requestFilters_filters_BooleanConditionIsNull = true;
            requestFilters_filters_BooleanCondition = new Amazon.Connect.Model.AnalyticsBooleanFilterCondition();
            Amazon.Connect.AnalyticsBooleanConditionComparison requestFilters_filters_BooleanCondition_filters_BooleanCondition_Comparison = null;
            if (cmdletContext.Filters_BooleanCondition_Comparison != null)
            {
                requestFilters_filters_BooleanCondition_filters_BooleanCondition_Comparison = cmdletContext.Filters_BooleanCondition_Comparison;
            }
            if (requestFilters_filters_BooleanCondition_filters_BooleanCondition_Comparison != null)
            {
                requestFilters_filters_BooleanCondition.Comparison = requestFilters_filters_BooleanCondition_filters_BooleanCondition_Comparison;
                requestFilters_filters_BooleanConditionIsNull = false;
            }
            System.String requestFilters_filters_BooleanCondition_filters_BooleanCondition_Key = null;
            if (cmdletContext.Filters_BooleanCondition_Key != null)
            {
                requestFilters_filters_BooleanCondition_filters_BooleanCondition_Key = cmdletContext.Filters_BooleanCondition_Key;
            }
            if (requestFilters_filters_BooleanCondition_filters_BooleanCondition_Key != null)
            {
                requestFilters_filters_BooleanCondition.Key = requestFilters_filters_BooleanCondition_filters_BooleanCondition_Key;
                requestFilters_filters_BooleanConditionIsNull = false;
            }
             // determine if requestFilters_filters_BooleanCondition should be set to null
            if (requestFilters_filters_BooleanConditionIsNull)
            {
                requestFilters_filters_BooleanCondition = null;
            }
            if (requestFilters_filters_BooleanCondition != null)
            {
                request.Filters.BooleanCondition = requestFilters_filters_BooleanCondition;
                requestFiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsTagFilterCondition requestFilters_filters_TagCondition = null;
            
             // populate TagCondition
            var requestFilters_filters_TagConditionIsNull = true;
            requestFilters_filters_TagCondition = new Amazon.Connect.Model.AnalyticsTagFilterCondition();
            System.String requestFilters_filters_TagCondition_filters_TagCondition_ResourceType = null;
            if (cmdletContext.Filters_TagCondition_ResourceType != null)
            {
                requestFilters_filters_TagCondition_filters_TagCondition_ResourceType = cmdletContext.Filters_TagCondition_ResourceType;
            }
            if (requestFilters_filters_TagCondition_filters_TagCondition_ResourceType != null)
            {
                requestFilters_filters_TagCondition.ResourceType = requestFilters_filters_TagCondition_filters_TagCondition_ResourceType;
                requestFilters_filters_TagConditionIsNull = false;
            }
            List<Amazon.Connect.Model.AnalyticsTagFilterValue> requestFilters_filters_TagCondition_filters_TagCondition_Value = null;
            if (cmdletContext.Filters_TagCondition_Value != null)
            {
                requestFilters_filters_TagCondition_filters_TagCondition_Value = cmdletContext.Filters_TagCondition_Value;
            }
            if (requestFilters_filters_TagCondition_filters_TagCondition_Value != null)
            {
                requestFilters_filters_TagCondition.Values = requestFilters_filters_TagCondition_filters_TagCondition_Value;
                requestFilters_filters_TagConditionIsNull = false;
            }
             // determine if requestFilters_filters_TagCondition should be set to null
            if (requestFilters_filters_TagConditionIsNull)
            {
                requestFilters_filters_TagCondition = null;
            }
            if (requestFilters_filters_TagCondition != null)
            {
                request.Filters.TagCondition = requestFilters_filters_TagCondition;
                requestFiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsMetricFilterCondition requestFilters_filters_MetricCondition = null;
            
             // populate MetricCondition
            var requestFilters_filters_MetricConditionIsNull = true;
            requestFilters_filters_MetricCondition = new Amazon.Connect.Model.AnalyticsMetricFilterCondition();
            Amazon.Connect.AnalyticsMetricConditionComparison requestFilters_filters_MetricCondition_filters_MetricCondition_Comparison = null;
            if (cmdletContext.Filters_MetricCondition_Comparison != null)
            {
                requestFilters_filters_MetricCondition_filters_MetricCondition_Comparison = cmdletContext.Filters_MetricCondition_Comparison;
            }
            if (requestFilters_filters_MetricCondition_filters_MetricCondition_Comparison != null)
            {
                requestFilters_filters_MetricCondition.Comparison = requestFilters_filters_MetricCondition_filters_MetricCondition_Comparison;
                requestFilters_filters_MetricConditionIsNull = false;
            }
            System.String requestFilters_filters_MetricCondition_filters_MetricCondition_MetricAlias = null;
            if (cmdletContext.Filters_MetricCondition_MetricAlias != null)
            {
                requestFilters_filters_MetricCondition_filters_MetricCondition_MetricAlias = cmdletContext.Filters_MetricCondition_MetricAlias;
            }
            if (requestFilters_filters_MetricCondition_filters_MetricCondition_MetricAlias != null)
            {
                requestFilters_filters_MetricCondition.MetricAlias = requestFilters_filters_MetricCondition_filters_MetricCondition_MetricAlias;
                requestFilters_filters_MetricConditionIsNull = false;
            }
            List<System.Double> requestFilters_filters_MetricCondition_filters_MetricCondition_Value = null;
            if (cmdletContext.Filters_MetricCondition_Value != null)
            {
                requestFilters_filters_MetricCondition_filters_MetricCondition_Value = cmdletContext.Filters_MetricCondition_Value;
            }
            if (requestFilters_filters_MetricCondition_filters_MetricCondition_Value != null)
            {
                requestFilters_filters_MetricCondition.Values = requestFilters_filters_MetricCondition_filters_MetricCondition_Value;
                requestFilters_filters_MetricConditionIsNull = false;
            }
             // determine if requestFilters_filters_MetricCondition should be set to null
            if (requestFilters_filters_MetricConditionIsNull)
            {
                requestFilters_filters_MetricCondition = null;
            }
            if (requestFilters_filters_MetricCondition != null)
            {
                request.Filters.MetricCondition = requestFilters_filters_MetricCondition;
                requestFiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsStringFilterCondition requestFilters_filters_StringCondition = null;
            
             // populate StringCondition
            var requestFilters_filters_StringConditionIsNull = true;
            requestFilters_filters_StringCondition = new Amazon.Connect.Model.AnalyticsStringFilterCondition();
            Amazon.Connect.AnalyticsStringConditionComparison requestFilters_filters_StringCondition_filters_StringCondition_Comparison = null;
            if (cmdletContext.Filters_StringCondition_Comparison != null)
            {
                requestFilters_filters_StringCondition_filters_StringCondition_Comparison = cmdletContext.Filters_StringCondition_Comparison;
            }
            if (requestFilters_filters_StringCondition_filters_StringCondition_Comparison != null)
            {
                requestFilters_filters_StringCondition.Comparison = requestFilters_filters_StringCondition_filters_StringCondition_Comparison;
                requestFilters_filters_StringConditionIsNull = false;
            }
            System.String requestFilters_filters_StringCondition_filters_StringCondition_FilterKeyType = null;
            if (cmdletContext.Filters_StringCondition_FilterKeyType != null)
            {
                requestFilters_filters_StringCondition_filters_StringCondition_FilterKeyType = cmdletContext.Filters_StringCondition_FilterKeyType;
            }
            if (requestFilters_filters_StringCondition_filters_StringCondition_FilterKeyType != null)
            {
                requestFilters_filters_StringCondition.FilterKeyType = requestFilters_filters_StringCondition_filters_StringCondition_FilterKeyType;
                requestFilters_filters_StringConditionIsNull = false;
            }
            System.String requestFilters_filters_StringCondition_filters_StringCondition_Key = null;
            if (cmdletContext.Filters_StringCondition_Key != null)
            {
                requestFilters_filters_StringCondition_filters_StringCondition_Key = cmdletContext.Filters_StringCondition_Key;
            }
            if (requestFilters_filters_StringCondition_filters_StringCondition_Key != null)
            {
                requestFilters_filters_StringCondition.Key = requestFilters_filters_StringCondition_filters_StringCondition_Key;
                requestFilters_filters_StringConditionIsNull = false;
            }
            List<System.String> requestFilters_filters_StringCondition_filters_StringCondition_Value = null;
            if (cmdletContext.Filters_StringCondition_Value != null)
            {
                requestFilters_filters_StringCondition_filters_StringCondition_Value = cmdletContext.Filters_StringCondition_Value;
            }
            if (requestFilters_filters_StringCondition_filters_StringCondition_Value != null)
            {
                requestFilters_filters_StringCondition.Values = requestFilters_filters_StringCondition_filters_StringCondition_Value;
                requestFilters_filters_StringConditionIsNull = false;
            }
             // determine if requestFilters_filters_StringCondition should be set to null
            if (requestFilters_filters_StringConditionIsNull)
            {
                requestFilters_filters_StringCondition = null;
            }
            if (requestFilters_filters_StringCondition != null)
            {
                request.Filters.StringCondition = requestFilters_filters_StringCondition;
                requestFiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsNumberFilterCondition requestFilters_filters_NumberCondition = null;
            
             // populate NumberCondition
            var requestFilters_filters_NumberConditionIsNull = true;
            requestFilters_filters_NumberCondition = new Amazon.Connect.Model.AnalyticsNumberFilterCondition();
            Amazon.Connect.AnalyticsNumberConditionComparison requestFilters_filters_NumberCondition_filters_NumberCondition_Comparison = null;
            if (cmdletContext.Filters_NumberCondition_Comparison != null)
            {
                requestFilters_filters_NumberCondition_filters_NumberCondition_Comparison = cmdletContext.Filters_NumberCondition_Comparison;
            }
            if (requestFilters_filters_NumberCondition_filters_NumberCondition_Comparison != null)
            {
                requestFilters_filters_NumberCondition.Comparison = requestFilters_filters_NumberCondition_filters_NumberCondition_Comparison;
                requestFilters_filters_NumberConditionIsNull = false;
            }
            System.String requestFilters_filters_NumberCondition_filters_NumberCondition_FilterKeyType = null;
            if (cmdletContext.Filters_NumberCondition_FilterKeyType != null)
            {
                requestFilters_filters_NumberCondition_filters_NumberCondition_FilterKeyType = cmdletContext.Filters_NumberCondition_FilterKeyType;
            }
            if (requestFilters_filters_NumberCondition_filters_NumberCondition_FilterKeyType != null)
            {
                requestFilters_filters_NumberCondition.FilterKeyType = requestFilters_filters_NumberCondition_filters_NumberCondition_FilterKeyType;
                requestFilters_filters_NumberConditionIsNull = false;
            }
            System.String requestFilters_filters_NumberCondition_filters_NumberCondition_Key = null;
            if (cmdletContext.Filters_NumberCondition_Key != null)
            {
                requestFilters_filters_NumberCondition_filters_NumberCondition_Key = cmdletContext.Filters_NumberCondition_Key;
            }
            if (requestFilters_filters_NumberCondition_filters_NumberCondition_Key != null)
            {
                requestFilters_filters_NumberCondition.Key = requestFilters_filters_NumberCondition_filters_NumberCondition_Key;
                requestFilters_filters_NumberConditionIsNull = false;
            }
            Amazon.Connect.AnalyticsWidgetUnit requestFilters_filters_NumberCondition_filters_NumberCondition_Unit = null;
            if (cmdletContext.Filters_NumberCondition_Unit != null)
            {
                requestFilters_filters_NumberCondition_filters_NumberCondition_Unit = cmdletContext.Filters_NumberCondition_Unit;
            }
            if (requestFilters_filters_NumberCondition_filters_NumberCondition_Unit != null)
            {
                requestFilters_filters_NumberCondition.Unit = requestFilters_filters_NumberCondition_filters_NumberCondition_Unit;
                requestFilters_filters_NumberConditionIsNull = false;
            }
            List<System.Double> requestFilters_filters_NumberCondition_filters_NumberCondition_Value = null;
            if (cmdletContext.Filters_NumberCondition_Value != null)
            {
                requestFilters_filters_NumberCondition_filters_NumberCondition_Value = cmdletContext.Filters_NumberCondition_Value;
            }
            if (requestFilters_filters_NumberCondition_filters_NumberCondition_Value != null)
            {
                requestFilters_filters_NumberCondition.Values = requestFilters_filters_NumberCondition_filters_NumberCondition_Value;
                requestFilters_filters_NumberConditionIsNull = false;
            }
             // determine if requestFilters_filters_NumberCondition should be set to null
            if (requestFilters_filters_NumberConditionIsNull)
            {
                requestFilters_filters_NumberCondition = null;
            }
            if (requestFilters_filters_NumberCondition != null)
            {
                request.Filters.NumberCondition = requestFilters_filters_NumberCondition;
                requestFiltersIsNull = false;
            }
             // determine if request.Filters should be set to null
            if (requestFiltersIsNull)
            {
                request.Filters = null;
            }
            if (cmdletContext.InstanceId != null)
            {
                request.InstanceId = cmdletContext.InstanceId;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.OwnerId != null)
            {
                request.OwnerId = cmdletContext.OwnerId;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.TemplateType != null)
            {
                request.TemplateType = cmdletContext.TemplateType;
            }
            if (cmdletContext.TemplateVersion != null)
            {
                request.TemplateVersion = cmdletContext.TemplateVersion.Value;
            }
            if (cmdletContext.Widget != null)
            {
                request.Widgets = cmdletContext.Widget;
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
        
        private Amazon.Connect.Model.CreateAnalyticsDashboardResponse CallAWSServiceOperation(IAmazonConnect client, Amazon.Connect.Model.CreateAnalyticsDashboardRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Connect Service", "CreateAnalyticsDashboard");
            try
            {
                return client.CreateAnalyticsDashboardAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.Connect.Model.AnalyticsDataSegment> DataSegment { get; set; }
            public System.String Description { get; set; }
            public List<Amazon.Connect.Model.AnalyticsFilterOption> FilterOption { get; set; }
            public List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> Filters_AndCondition { get; set; }
            public Amazon.Connect.AnalyticsBooleanConditionComparison Filters_BooleanCondition_Comparison { get; set; }
            public System.String Filters_BooleanCondition_Key { get; set; }
            public Amazon.Connect.AnalyticsMetricConditionComparison Filters_MetricCondition_Comparison { get; set; }
            public System.String Filters_MetricCondition_MetricAlias { get; set; }
            public List<System.Double> Filters_MetricCondition_Value { get; set; }
            public Amazon.Connect.AnalyticsNumberConditionComparison Filters_NumberCondition_Comparison { get; set; }
            public System.String Filters_NumberCondition_FilterKeyType { get; set; }
            public System.String Filters_NumberCondition_Key { get; set; }
            public Amazon.Connect.AnalyticsWidgetUnit Filters_NumberCondition_Unit { get; set; }
            public List<System.Double> Filters_NumberCondition_Value { get; set; }
            public List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> Filters_OrCondition { get; set; }
            public Amazon.Connect.AnalyticsStringConditionComparison Filters_StringCondition_Comparison { get; set; }
            public System.String Filters_StringCondition_FilterKeyType { get; set; }
            public System.String Filters_StringCondition_Key { get; set; }
            public List<System.String> Filters_StringCondition_Value { get; set; }
            public System.String Filters_TagCondition_ResourceType { get; set; }
            public List<Amazon.Connect.Model.AnalyticsTagFilterValue> Filters_TagCondition_Value { get; set; }
            public System.String InstanceId { get; set; }
            public System.String Name { get; set; }
            public System.String OwnerId { get; set; }
            public Amazon.Connect.AnalyticsDashboardStatus Status { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String TemplateType { get; set; }
            public System.Int32? TemplateVersion { get; set; }
            public List<Amazon.Connect.Model.AnalyticsDashboardWidget> Widget { get; set; }
            public System.Func<Amazon.Connect.Model.CreateAnalyticsDashboardResponse, NewCONNAnalyticsDashboardCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
