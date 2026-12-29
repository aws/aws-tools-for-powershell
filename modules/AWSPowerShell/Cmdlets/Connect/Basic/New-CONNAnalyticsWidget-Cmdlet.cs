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
    /// Creates an analytics widget for the specified Connect Customer instance. A widget
    /// defines the metrics, groupings, data segments, filters, and presentation of a visualization.
    /// You can link a saved widget from one or more dashboards.
    /// </summary>
    [Cmdlet("New", "CONNAnalyticsWidget", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Connect.Model.CreateAnalyticsWidgetResponse")]
    [AWSCmdlet("Calls the Amazon Connect Service CreateAnalyticsWidget API operation.", Operation = new[] {"CreateAnalyticsWidget"}, SelectReturnType = typeof(Amazon.Connect.Model.CreateAnalyticsWidgetResponse))]
    [AWSCmdletOutput("Amazon.Connect.Model.CreateAnalyticsWidgetResponse",
        "This cmdlet returns an Amazon.Connect.Model.CreateAnalyticsWidgetResponse object containing multiple properties."
    )]
    public partial class NewCONNAnalyticsWidgetCmdlet : AmazonConnectClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter MetricConfiguration_Filters_AndCondition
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
        [Alias("MetricConfiguration_Filters_AndConditions")]
        public Amazon.Connect.Model.AnalyticsFilterSearchCriteria[] MetricConfiguration_Filters_AndCondition { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_BooleanCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>IS_TRUE</c> | <c>IS_FALSE</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsBooleanConditionComparison")]
        public Amazon.Connect.AnalyticsBooleanConditionComparison MetricConfiguration_Filters_BooleanCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_MetricCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c>
        /// | <c>GREATER_OR_EQUAL</c> | <c>EQUAL</c> | <c>NOT_APPLICABLE</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsMetricConditionComparison")]
        public Amazon.Connect.AnalyticsMetricConditionComparison MetricConfiguration_Filters_MetricCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_NumberCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>LESSER</c> | <c>LESSER_OR_EQUAL</c> | <c>GREATER</c>
        /// | <c>GREATER_OR_EQUAL</c> | <c>BETWEEN</c> | <c>EQUAL</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsNumberConditionComparison")]
        public Amazon.Connect.AnalyticsNumberConditionComparison MetricConfiguration_Filters_NumberCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_StringCondition_Comparison
        /// <summary>
        /// <para>
        /// <para>The comparison operator. Valid values: <c>MATCHES_ANY</c> | <c>NOT_EXISTS</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsStringConditionComparison")]
        public Amazon.Connect.AnalyticsStringConditionComparison MetricConfiguration_Filters_StringCondition_Comparison { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_DataSegment
        /// <summary>
        /// <para>
        /// <para>The data segments of the widget.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MetricConfiguration_DataSegments")]
        public Amazon.Connect.Model.AnalyticsDataSegment[] MetricConfiguration_DataSegment { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_DefaultResourceType
        /// <summary>
        /// <para>
        /// <para>The default resource type of the widget.</para><para>Valid resource types: <c>AGENT</c> | <c>CONTACT_CATEGORY</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOWS_RESOURCE_ID</c> | <c>FLOWS_MODULE_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>QUEUE</c> | <c>ROUTING_PROFILE</c> | <c>TEST_CASE</c>
        /// | </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_DefaultResourceType { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the widget.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_SortOrder_Direction
        /// <summary>
        /// <para>
        /// <para>The sort direction. Valid values: <c>ASC</c> | <c>DESC</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsWidgetSortDirection")]
        public Amazon.Connect.AnalyticsWidgetSortDirection MetricConfiguration_SortOrder_Direction { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_NumberCondition_FilterKeyType
        /// <summary>
        /// <para>
        /// <para>The type of the filter key. Valid values: <c>PROFICIENCY</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_Filters_NumberCondition_FilterKeyType { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_StringCondition_FilterKeyType
        /// <summary>
        /// <para>
        /// <para>The type of the filter key. Valid values: <c>PROFICIENCY</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_Filters_StringCondition_FilterKeyType { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Grouping
        /// <summary>
        /// <para>
        /// <para>The groupings of the widget data.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MetricConfiguration_Groupings")]
        public Amazon.Connect.Model.AnalyticsWidgetGrouping[] MetricConfiguration_Grouping { get; set; }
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
        
        #region Parameter MetricConfiguration_Filters_BooleanCondition_Key
        /// <summary>
        /// <para>
        /// <para>The filter key. Valid values: <c>Q_CONNECT_ENABLED</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_Filters_BooleanCondition_Key { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_NumberCondition_Key
        /// <summary>
        /// <para>
        /// <para>The filter key. Valid values are a predefined attribute key, followed by a double
        /// colon and a value. An example is <c>Language::English</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_Filters_NumberCondition_Key { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_StringCondition_Key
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
        public System.String MetricConfiguration_Filters_StringCondition_Key { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_MetricCondition_MetricAlias
        /// <summary>
        /// <para>
        /// <para>The alias of the metric.</para><para> Valid metrics for filtering include: <c>CURRENT_ACTIVE_SLOTS</c> | <c>CURRENT_AGENT_ADHERENCE_STATUS_DURATION</c>
        /// | <c>CURRENT_AGENT_SCHEDULE_ADHERENCE</c> | <c>CURRENT_SLOTS_ACTIVE</c>. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_Filters_MetricCondition_MetricAlias { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_SortOrder_MetricAlias
        /// <summary>
        /// <para>
        /// <para>The alias of the metric to sort by.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_SortOrder_MetricAlias { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Metric
        /// <summary>
        /// <para>
        /// <para>The metrics shown in the widget.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("MetricConfiguration_Metrics")]
        public Amazon.Connect.Model.AnalyticsWidgetMetric[] MetricConfiguration_Metric { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the widget.</para>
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
        
        #region Parameter MetricConfiguration_Filters_OrCondition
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
        [Alias("MetricConfiguration_Filters_OrConditions")]
        public Amazon.Connect.Model.AnalyticsFilterSearchCriteria[] MetricConfiguration_Filters_OrCondition { get; set; }
        #endregion
        
        #region Parameter Presentation
        /// <summary>
        /// <para>
        /// <para>The presentation of the widget, as a JSON string.</para>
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
        public System.String Presentation { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_TagCondition_ResourceType
        /// <summary>
        /// <para>
        /// <para>The resource type that the tags belong to.</para><para>Valid resource types: <c>AGENT</c> | <c>CONTACT_CATEGORY</c> | <c>EVALUATION_FORM</c>
        /// | <c>EVALUATOR_ID</c> | <c>FLOWS_RESOURCE_ID</c> | <c>FLOWS_MODULE_RESOURCE_ID</c>
        /// | <c>INITIATING_FLOW</c> | <c>QUEUE</c> | <c>ROUTING_PROFILE</c> | <c>TEST_CASE</c>
        /// | </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MetricConfiguration_Filters_TagCondition_ResourceType { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>The status of the widget. Valid values: <c>PUBLISHED</c> | <c>SAVED</c>. Set to <c>PUBLISHED</c>
        /// to make the widget available for use in dashboards, or <c>SAVED</c> to keep it in
        /// draft state.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsWidgetStatus")]
        public Amazon.Connect.AnalyticsWidgetStatus Status { get; set; }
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
        /// <para>The template type that the widget is created from. This is mostly relevant for Amazon
        /// Web Services managed widget templates.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TemplateType { get; set; }
        #endregion
        
        #region Parameter TemplateVersion
        /// <summary>
        /// <para>
        /// <para>The template version that the widget is created from. This is mostly relevant for
        /// Amazon Web Services managed widget templates.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? TemplateVersion { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_NumberCondition_Unit
        /// <summary>
        /// <para>
        /// <para>The unit of the values. Valid values: <c>SECONDS</c> | <c>MINUTES</c> | <c>HOURS</c>
        /// | <c>DAYS</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.AnalyticsWidgetUnit")]
        public Amazon.Connect.AnalyticsWidgetUnit MetricConfiguration_Filters_NumberCondition_Unit { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_MetricCondition_Value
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
        [Alias("MetricConfiguration_Filters_MetricCondition_Values")]
        public System.Double[] MetricConfiguration_Filters_MetricCondition_Value { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_NumberCondition_Value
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
        [Alias("MetricConfiguration_Filters_NumberCondition_Values")]
        public System.Double[] MetricConfiguration_Filters_NumberCondition_Value { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_StringCondition_Value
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
        [Alias("MetricConfiguration_Filters_StringCondition_Values")]
        public System.String[] MetricConfiguration_Filters_StringCondition_Value { get; set; }
        #endregion
        
        #region Parameter MetricConfiguration_Filters_TagCondition_Value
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
        [Alias("MetricConfiguration_Filters_TagCondition_Values")]
        public Amazon.Connect.Model.AnalyticsTagFilterValue[] MetricConfiguration_Filters_TagCondition_Value { get; set; }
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Connect.Model.CreateAnalyticsWidgetResponse).
        /// Specifying the name of a property of type Amazon.Connect.Model.CreateAnalyticsWidgetResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CONNAnalyticsWidget (CreateAnalyticsWidget)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Connect.Model.CreateAnalyticsWidgetResponse, NewCONNAnalyticsWidgetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.InstanceId = this.InstanceId;
            #if MODULAR
            if (this.InstanceId == null && ParameterWasBound(nameof(this.InstanceId)))
            {
                WriteWarning("You are passing $null as a value for parameter InstanceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.MetricConfiguration_DataSegment != null)
            {
                context.MetricConfiguration_DataSegment = new List<Amazon.Connect.Model.AnalyticsDataSegment>(this.MetricConfiguration_DataSegment);
            }
            context.MetricConfiguration_DefaultResourceType = this.MetricConfiguration_DefaultResourceType;
            if (this.MetricConfiguration_Filters_AndCondition != null)
            {
                context.MetricConfiguration_Filters_AndCondition = new List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria>(this.MetricConfiguration_Filters_AndCondition);
            }
            context.MetricConfiguration_Filters_BooleanCondition_Comparison = this.MetricConfiguration_Filters_BooleanCondition_Comparison;
            context.MetricConfiguration_Filters_BooleanCondition_Key = this.MetricConfiguration_Filters_BooleanCondition_Key;
            context.MetricConfiguration_Filters_MetricCondition_Comparison = this.MetricConfiguration_Filters_MetricCondition_Comparison;
            context.MetricConfiguration_Filters_MetricCondition_MetricAlias = this.MetricConfiguration_Filters_MetricCondition_MetricAlias;
            if (this.MetricConfiguration_Filters_MetricCondition_Value != null)
            {
                context.MetricConfiguration_Filters_MetricCondition_Value = new List<System.Double>(this.MetricConfiguration_Filters_MetricCondition_Value);
            }
            context.MetricConfiguration_Filters_NumberCondition_Comparison = this.MetricConfiguration_Filters_NumberCondition_Comparison;
            context.MetricConfiguration_Filters_NumberCondition_FilterKeyType = this.MetricConfiguration_Filters_NumberCondition_FilterKeyType;
            context.MetricConfiguration_Filters_NumberCondition_Key = this.MetricConfiguration_Filters_NumberCondition_Key;
            context.MetricConfiguration_Filters_NumberCondition_Unit = this.MetricConfiguration_Filters_NumberCondition_Unit;
            if (this.MetricConfiguration_Filters_NumberCondition_Value != null)
            {
                context.MetricConfiguration_Filters_NumberCondition_Value = new List<System.Double>(this.MetricConfiguration_Filters_NumberCondition_Value);
            }
            if (this.MetricConfiguration_Filters_OrCondition != null)
            {
                context.MetricConfiguration_Filters_OrCondition = new List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria>(this.MetricConfiguration_Filters_OrCondition);
            }
            context.MetricConfiguration_Filters_StringCondition_Comparison = this.MetricConfiguration_Filters_StringCondition_Comparison;
            context.MetricConfiguration_Filters_StringCondition_FilterKeyType = this.MetricConfiguration_Filters_StringCondition_FilterKeyType;
            context.MetricConfiguration_Filters_StringCondition_Key = this.MetricConfiguration_Filters_StringCondition_Key;
            if (this.MetricConfiguration_Filters_StringCondition_Value != null)
            {
                context.MetricConfiguration_Filters_StringCondition_Value = new List<System.String>(this.MetricConfiguration_Filters_StringCondition_Value);
            }
            context.MetricConfiguration_Filters_TagCondition_ResourceType = this.MetricConfiguration_Filters_TagCondition_ResourceType;
            if (this.MetricConfiguration_Filters_TagCondition_Value != null)
            {
                context.MetricConfiguration_Filters_TagCondition_Value = new List<Amazon.Connect.Model.AnalyticsTagFilterValue>(this.MetricConfiguration_Filters_TagCondition_Value);
            }
            if (this.MetricConfiguration_Grouping != null)
            {
                context.MetricConfiguration_Grouping = new List<Amazon.Connect.Model.AnalyticsWidgetGrouping>(this.MetricConfiguration_Grouping);
            }
            if (this.MetricConfiguration_Metric != null)
            {
                context.MetricConfiguration_Metric = new List<Amazon.Connect.Model.AnalyticsWidgetMetric>(this.MetricConfiguration_Metric);
            }
            #if MODULAR
            if (this.MetricConfiguration_Metric == null && ParameterWasBound(nameof(this.MetricConfiguration_Metric)))
            {
                WriteWarning("You are passing $null as a value for parameter MetricConfiguration_Metric which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MetricConfiguration_SortOrder_Direction = this.MetricConfiguration_SortOrder_Direction;
            context.MetricConfiguration_SortOrder_MetricAlias = this.MetricConfiguration_SortOrder_MetricAlias;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Presentation = this.Presentation;
            #if MODULAR
            if (this.Presentation == null && ParameterWasBound(nameof(this.Presentation)))
            {
                WriteWarning("You are passing $null as a value for parameter Presentation which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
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
            var request = new Amazon.Connect.Model.CreateAnalyticsWidgetRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.InstanceId != null)
            {
                request.InstanceId = cmdletContext.InstanceId;
            }
            
             // populate MetricConfiguration
            var requestMetricConfigurationIsNull = true;
            request.MetricConfiguration = new Amazon.Connect.Model.AnalyticsWidgetMetricConfiguration();
            List<Amazon.Connect.Model.AnalyticsDataSegment> requestMetricConfiguration_metricConfiguration_DataSegment = null;
            if (cmdletContext.MetricConfiguration_DataSegment != null)
            {
                requestMetricConfiguration_metricConfiguration_DataSegment = cmdletContext.MetricConfiguration_DataSegment;
            }
            if (requestMetricConfiguration_metricConfiguration_DataSegment != null)
            {
                request.MetricConfiguration.DataSegments = requestMetricConfiguration_metricConfiguration_DataSegment;
                requestMetricConfigurationIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_DefaultResourceType = null;
            if (cmdletContext.MetricConfiguration_DefaultResourceType != null)
            {
                requestMetricConfiguration_metricConfiguration_DefaultResourceType = cmdletContext.MetricConfiguration_DefaultResourceType;
            }
            if (requestMetricConfiguration_metricConfiguration_DefaultResourceType != null)
            {
                request.MetricConfiguration.DefaultResourceType = requestMetricConfiguration_metricConfiguration_DefaultResourceType;
                requestMetricConfigurationIsNull = false;
            }
            List<Amazon.Connect.Model.AnalyticsWidgetGrouping> requestMetricConfiguration_metricConfiguration_Grouping = null;
            if (cmdletContext.MetricConfiguration_Grouping != null)
            {
                requestMetricConfiguration_metricConfiguration_Grouping = cmdletContext.MetricConfiguration_Grouping;
            }
            if (requestMetricConfiguration_metricConfiguration_Grouping != null)
            {
                request.MetricConfiguration.Groupings = requestMetricConfiguration_metricConfiguration_Grouping;
                requestMetricConfigurationIsNull = false;
            }
            List<Amazon.Connect.Model.AnalyticsWidgetMetric> requestMetricConfiguration_metricConfiguration_Metric = null;
            if (cmdletContext.MetricConfiguration_Metric != null)
            {
                requestMetricConfiguration_metricConfiguration_Metric = cmdletContext.MetricConfiguration_Metric;
            }
            if (requestMetricConfiguration_metricConfiguration_Metric != null)
            {
                request.MetricConfiguration.Metrics = requestMetricConfiguration_metricConfiguration_Metric;
                requestMetricConfigurationIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsWidgetSortOrder requestMetricConfiguration_metricConfiguration_SortOrder = null;
            
             // populate SortOrder
            var requestMetricConfiguration_metricConfiguration_SortOrderIsNull = true;
            requestMetricConfiguration_metricConfiguration_SortOrder = new Amazon.Connect.Model.AnalyticsWidgetSortOrder();
            Amazon.Connect.AnalyticsWidgetSortDirection requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_Direction = null;
            if (cmdletContext.MetricConfiguration_SortOrder_Direction != null)
            {
                requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_Direction = cmdletContext.MetricConfiguration_SortOrder_Direction;
            }
            if (requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_Direction != null)
            {
                requestMetricConfiguration_metricConfiguration_SortOrder.Direction = requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_Direction;
                requestMetricConfiguration_metricConfiguration_SortOrderIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_MetricAlias = null;
            if (cmdletContext.MetricConfiguration_SortOrder_MetricAlias != null)
            {
                requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_MetricAlias = cmdletContext.MetricConfiguration_SortOrder_MetricAlias;
            }
            if (requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_MetricAlias != null)
            {
                requestMetricConfiguration_metricConfiguration_SortOrder.MetricAlias = requestMetricConfiguration_metricConfiguration_SortOrder_metricConfiguration_SortOrder_MetricAlias;
                requestMetricConfiguration_metricConfiguration_SortOrderIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_SortOrder should be set to null
            if (requestMetricConfiguration_metricConfiguration_SortOrderIsNull)
            {
                requestMetricConfiguration_metricConfiguration_SortOrder = null;
            }
            if (requestMetricConfiguration_metricConfiguration_SortOrder != null)
            {
                request.MetricConfiguration.SortOrder = requestMetricConfiguration_metricConfiguration_SortOrder;
                requestMetricConfigurationIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsFilterSearchCriteria requestMetricConfiguration_metricConfiguration_Filters = null;
            
             // populate Filters
            var requestMetricConfiguration_metricConfiguration_FiltersIsNull = true;
            requestMetricConfiguration_metricConfiguration_Filters = new Amazon.Connect.Model.AnalyticsFilterSearchCriteria();
            List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_AndCondition = null;
            if (cmdletContext.MetricConfiguration_Filters_AndCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_AndCondition = cmdletContext.MetricConfiguration_Filters_AndCondition;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_AndCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.AndConditions = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_AndCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
            List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_OrCondition = null;
            if (cmdletContext.MetricConfiguration_Filters_OrCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_OrCondition = cmdletContext.MetricConfiguration_Filters_OrCondition;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_OrCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.OrConditions = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_OrCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsBooleanFilterCondition requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition = null;
            
             // populate BooleanCondition
            var requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanConditionIsNull = true;
            requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition = new Amazon.Connect.Model.AnalyticsBooleanFilterCondition();
            Amazon.Connect.AnalyticsBooleanConditionComparison requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Comparison = null;
            if (cmdletContext.MetricConfiguration_Filters_BooleanCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Comparison = cmdletContext.MetricConfiguration_Filters_BooleanCondition_Comparison;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition.Comparison = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Comparison;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanConditionIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Key = null;
            if (cmdletContext.MetricConfiguration_Filters_BooleanCondition_Key != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Key = cmdletContext.MetricConfiguration_Filters_BooleanCondition_Key;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Key != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition.Key = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition_metricConfiguration_Filters_BooleanCondition_Key;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanConditionIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition should be set to null
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanConditionIsNull)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition = null;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.BooleanCondition = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_BooleanCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsTagFilterCondition requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition = null;
            
             // populate TagCondition
            var requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagConditionIsNull = true;
            requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition = new Amazon.Connect.Model.AnalyticsTagFilterCondition();
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_ResourceType = null;
            if (cmdletContext.MetricConfiguration_Filters_TagCondition_ResourceType != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_ResourceType = cmdletContext.MetricConfiguration_Filters_TagCondition_ResourceType;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_ResourceType != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition.ResourceType = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_ResourceType;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagConditionIsNull = false;
            }
            List<Amazon.Connect.Model.AnalyticsTagFilterValue> requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_Value = null;
            if (cmdletContext.MetricConfiguration_Filters_TagCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_Value = cmdletContext.MetricConfiguration_Filters_TagCondition_Value;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition.Values = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition_metricConfiguration_Filters_TagCondition_Value;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagConditionIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition should be set to null
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagConditionIsNull)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition = null;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.TagCondition = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_TagCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsMetricFilterCondition requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition = null;
            
             // populate MetricCondition
            var requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricConditionIsNull = true;
            requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition = new Amazon.Connect.Model.AnalyticsMetricFilterCondition();
            Amazon.Connect.AnalyticsMetricConditionComparison requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Comparison = null;
            if (cmdletContext.MetricConfiguration_Filters_MetricCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Comparison = cmdletContext.MetricConfiguration_Filters_MetricCondition_Comparison;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition.Comparison = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Comparison;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricConditionIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_MetricAlias = null;
            if (cmdletContext.MetricConfiguration_Filters_MetricCondition_MetricAlias != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_MetricAlias = cmdletContext.MetricConfiguration_Filters_MetricCondition_MetricAlias;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_MetricAlias != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition.MetricAlias = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_MetricAlias;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricConditionIsNull = false;
            }
            List<System.Double> requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Value = null;
            if (cmdletContext.MetricConfiguration_Filters_MetricCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Value = cmdletContext.MetricConfiguration_Filters_MetricCondition_Value;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition.Values = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition_metricConfiguration_Filters_MetricCondition_Value;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricConditionIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition should be set to null
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricConditionIsNull)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition = null;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.MetricCondition = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_MetricCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsStringFilterCondition requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition = null;
            
             // populate StringCondition
            var requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringConditionIsNull = true;
            requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition = new Amazon.Connect.Model.AnalyticsStringFilterCondition();
            Amazon.Connect.AnalyticsStringConditionComparison requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Comparison = null;
            if (cmdletContext.MetricConfiguration_Filters_StringCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Comparison = cmdletContext.MetricConfiguration_Filters_StringCondition_Comparison;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition.Comparison = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Comparison;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringConditionIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_FilterKeyType = null;
            if (cmdletContext.MetricConfiguration_Filters_StringCondition_FilterKeyType != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_FilterKeyType = cmdletContext.MetricConfiguration_Filters_StringCondition_FilterKeyType;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_FilterKeyType != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition.FilterKeyType = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_FilterKeyType;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringConditionIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Key = null;
            if (cmdletContext.MetricConfiguration_Filters_StringCondition_Key != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Key = cmdletContext.MetricConfiguration_Filters_StringCondition_Key;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Key != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition.Key = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Key;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringConditionIsNull = false;
            }
            List<System.String> requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Value = null;
            if (cmdletContext.MetricConfiguration_Filters_StringCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Value = cmdletContext.MetricConfiguration_Filters_StringCondition_Value;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition.Values = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition_metricConfiguration_Filters_StringCondition_Value;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringConditionIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition should be set to null
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringConditionIsNull)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition = null;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.StringCondition = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_StringCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
            Amazon.Connect.Model.AnalyticsNumberFilterCondition requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition = null;
            
             // populate NumberCondition
            var requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull = true;
            requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition = new Amazon.Connect.Model.AnalyticsNumberFilterCondition();
            Amazon.Connect.AnalyticsNumberConditionComparison requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Comparison = null;
            if (cmdletContext.MetricConfiguration_Filters_NumberCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Comparison = cmdletContext.MetricConfiguration_Filters_NumberCondition_Comparison;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Comparison != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition.Comparison = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Comparison;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_FilterKeyType = null;
            if (cmdletContext.MetricConfiguration_Filters_NumberCondition_FilterKeyType != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_FilterKeyType = cmdletContext.MetricConfiguration_Filters_NumberCondition_FilterKeyType;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_FilterKeyType != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition.FilterKeyType = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_FilterKeyType;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull = false;
            }
            System.String requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Key = null;
            if (cmdletContext.MetricConfiguration_Filters_NumberCondition_Key != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Key = cmdletContext.MetricConfiguration_Filters_NumberCondition_Key;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Key != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition.Key = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Key;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull = false;
            }
            Amazon.Connect.AnalyticsWidgetUnit requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Unit = null;
            if (cmdletContext.MetricConfiguration_Filters_NumberCondition_Unit != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Unit = cmdletContext.MetricConfiguration_Filters_NumberCondition_Unit;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Unit != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition.Unit = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Unit;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull = false;
            }
            List<System.Double> requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Value = null;
            if (cmdletContext.MetricConfiguration_Filters_NumberCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Value = cmdletContext.MetricConfiguration_Filters_NumberCondition_Value;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Value != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition.Values = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition_metricConfiguration_Filters_NumberCondition_Value;
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition should be set to null
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberConditionIsNull)
            {
                requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition = null;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition != null)
            {
                requestMetricConfiguration_metricConfiguration_Filters.NumberCondition = requestMetricConfiguration_metricConfiguration_Filters_metricConfiguration_Filters_NumberCondition;
                requestMetricConfiguration_metricConfiguration_FiltersIsNull = false;
            }
             // determine if requestMetricConfiguration_metricConfiguration_Filters should be set to null
            if (requestMetricConfiguration_metricConfiguration_FiltersIsNull)
            {
                requestMetricConfiguration_metricConfiguration_Filters = null;
            }
            if (requestMetricConfiguration_metricConfiguration_Filters != null)
            {
                request.MetricConfiguration.Filters = requestMetricConfiguration_metricConfiguration_Filters;
                requestMetricConfigurationIsNull = false;
            }
             // determine if request.MetricConfiguration should be set to null
            if (requestMetricConfigurationIsNull)
            {
                request.MetricConfiguration = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Presentation != null)
            {
                request.Presentation = cmdletContext.Presentation;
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
        
        private Amazon.Connect.Model.CreateAnalyticsWidgetResponse CallAWSServiceOperation(IAmazonConnect client, Amazon.Connect.Model.CreateAnalyticsWidgetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Connect Service", "CreateAnalyticsWidget");
            try
            {
                return client.CreateAnalyticsWidgetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String InstanceId { get; set; }
            public List<Amazon.Connect.Model.AnalyticsDataSegment> MetricConfiguration_DataSegment { get; set; }
            public System.String MetricConfiguration_DefaultResourceType { get; set; }
            public List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> MetricConfiguration_Filters_AndCondition { get; set; }
            public Amazon.Connect.AnalyticsBooleanConditionComparison MetricConfiguration_Filters_BooleanCondition_Comparison { get; set; }
            public System.String MetricConfiguration_Filters_BooleanCondition_Key { get; set; }
            public Amazon.Connect.AnalyticsMetricConditionComparison MetricConfiguration_Filters_MetricCondition_Comparison { get; set; }
            public System.String MetricConfiguration_Filters_MetricCondition_MetricAlias { get; set; }
            public List<System.Double> MetricConfiguration_Filters_MetricCondition_Value { get; set; }
            public Amazon.Connect.AnalyticsNumberConditionComparison MetricConfiguration_Filters_NumberCondition_Comparison { get; set; }
            public System.String MetricConfiguration_Filters_NumberCondition_FilterKeyType { get; set; }
            public System.String MetricConfiguration_Filters_NumberCondition_Key { get; set; }
            public Amazon.Connect.AnalyticsWidgetUnit MetricConfiguration_Filters_NumberCondition_Unit { get; set; }
            public List<System.Double> MetricConfiguration_Filters_NumberCondition_Value { get; set; }
            public List<Amazon.Connect.Model.AnalyticsFilterSearchCriteria> MetricConfiguration_Filters_OrCondition { get; set; }
            public Amazon.Connect.AnalyticsStringConditionComparison MetricConfiguration_Filters_StringCondition_Comparison { get; set; }
            public System.String MetricConfiguration_Filters_StringCondition_FilterKeyType { get; set; }
            public System.String MetricConfiguration_Filters_StringCondition_Key { get; set; }
            public List<System.String> MetricConfiguration_Filters_StringCondition_Value { get; set; }
            public System.String MetricConfiguration_Filters_TagCondition_ResourceType { get; set; }
            public List<Amazon.Connect.Model.AnalyticsTagFilterValue> MetricConfiguration_Filters_TagCondition_Value { get; set; }
            public List<Amazon.Connect.Model.AnalyticsWidgetGrouping> MetricConfiguration_Grouping { get; set; }
            public List<Amazon.Connect.Model.AnalyticsWidgetMetric> MetricConfiguration_Metric { get; set; }
            public Amazon.Connect.AnalyticsWidgetSortDirection MetricConfiguration_SortOrder_Direction { get; set; }
            public System.String MetricConfiguration_SortOrder_MetricAlias { get; set; }
            public System.String Name { get; set; }
            public System.String Presentation { get; set; }
            public Amazon.Connect.AnalyticsWidgetStatus Status { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String TemplateType { get; set; }
            public System.Int32? TemplateVersion { get; set; }
            public System.Func<Amazon.Connect.Model.CreateAnalyticsWidgetResponse, NewCONNAnalyticsWidgetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
