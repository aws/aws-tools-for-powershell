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
using Amazon.DevOpsAgent;
using Amazon.DevOpsAgent.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.DOPS
{
    /// <summary>
    /// Partially updates the configuration of an existing service association for an AgentSpace.
    /// Present fields are fully replaced; absent fields are left unchanged. Returns 200 OK
    /// on success.
    /// </summary>
    [Cmdlet("Update", "DOPSAssociation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.DevOpsAgent.Model.UpdateAssociationResponse")]
    [AWSCmdlet("Calls the AWS DevOps Agent Service UpdateAssociation API operation.", Operation = new[] {"UpdateAssociation"}, SelectReturnType = typeof(Amazon.DevOpsAgent.Model.UpdateAssociationResponse))]
    [AWSCmdletOutput("Amazon.DevOpsAgent.Model.UpdateAssociationResponse",
        "This cmdlet returns an Amazon.DevOpsAgent.Model.UpdateAssociationResponse object containing multiple properties."
    )]
    public partial class UpdateDOPSAssociationCmdlet : AmazonDevOpsAgentClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Configuration_Aws_AccountId
        /// <summary>
        /// <para>
        /// <para>AWS Account Id corresponding to provided resources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Aws_AccountId { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpservernewrelic_AccountId
        /// <summary>
        /// <para>
        /// <para>New Relic Account ID</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Mcpservernewrelic_AccountId { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAws_AccountId
        /// <summary>
        /// <para>
        /// <para>AWS Account Id corresponding to provided resources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_SourceAws_AccountId { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAwsOrg_OrganizationalUnit_AccountId
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services account IDs that belong to this organizational unit and are
        /// targeted for source monitoring.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_SourceAwsOrg_OrganizationalUnit_AccountIds")]
        public System.String[] Configuration_SourceAwsOrg_OrganizationalUnit_AccountId { get; set; }
        #endregion
        
        #region Parameter Configuration_Aws_AccountType
        /// <summary>
        /// <para>
        /// <para>Account Type 'monitor' for AIDevOps monitoring.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.MonitorAccountType")]
        public Amazon.DevOpsAgent.MonitorAccountType Configuration_Aws_AccountType { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAws_AccountType
        /// <summary>
        /// <para>
        /// <para>Account Type 'source' for AIDevOps monitoring.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.SourceAccountType")]
        public Amazon.DevOpsAgent.SourceAccountType Configuration_SourceAws_AccountType { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAwsOrg_AccountType
        /// <summary>
        /// <para>
        /// <para>The account type for this configuration. For Amazon Web Services Organization-level
        /// configurations, this value is <c>source</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.SourceAccountType")]
        public Amazon.DevOpsAgent.SourceAccountType Configuration_SourceAwsOrg_AccountType { get; set; }
        #endregion
        
        #region Parameter Configuration_Aws_AgentElevatedRoleArn
        /// <summary>
        /// <para>
        /// <para>Optional IAM role ARN to be assumed by AIDevOps for elevated directed actions on behalf
        /// of the customer. Used for mutating operations gated by elevatedActionsEnabled on the
        /// AgentSpace. When not provided, only non-elevated directed actions are available for
        /// this AWS account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Aws_AgentElevatedRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAws_AgentElevatedRoleArn
        /// <summary>
        /// <para>
        /// <para>Optional IAM role ARN to be assumed by AIDevOps for elevated directed actions on behalf
        /// of the customer. Used for mutating operations gated by elevatedActionsEnabled on the
        /// AgentSpace. When not provided, only non-elevated directed actions are available for
        /// this AWS account. Setting this role is subject to the same minimum iam:PassRole requirement
        /// described on assumableRoleArn.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_SourceAws_AgentElevatedRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Aws_AgentElevatedRoleArnStatus
        /// <summary>
        /// <para>
        /// <para>Validation status of the agentElevatedRoleArn. Updated asynchronously after the customer
        /// registers an elevated role. Possible values: PENDING_CONFIRMATION (validation in progress),
        /// VALID (role validated), INVALID (validation failed).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.ValidationStatus")]
        public Amazon.DevOpsAgent.ValidationStatus Configuration_Aws_AgentElevatedRoleArnStatus { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAws_AgentElevatedRoleArnStatus
        /// <summary>
        /// <para>
        /// <para>Validation status of the agentElevatedRoleArn. Updated asynchronously after the customer
        /// registers an elevated role. Possible values: PENDING_CONFIRMATION (validation in progress),
        /// VALID (role validated), INVALID (validation failed).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.ValidationStatus")]
        public Amazon.DevOpsAgent.ValidationStatus Configuration_SourceAws_AgentElevatedRoleArnStatus { get; set; }
        #endregion
        
        #region Parameter AgentSpaceId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the AgentSpace</para>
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
        public System.String AgentSpaceId { get; set; }
        #endregion
        
        #region Parameter AssociationId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the given association.</para>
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
        public System.String AssociationId { get; set; }
        #endregion
        
        #region Parameter Configuration_Aws_AssumableRoleArn
        /// <summary>
        /// <para>
        /// <para>Role ARN to be assumed by AIDevOps to operate on behalf of customer.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Aws_AssumableRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAws_AssumableRoleArn
        /// <summary>
        /// <para>
        /// <para>Role ARN to be assumed by AIDevOps to operate on behalf of customer. To set this role
        /// ARN on AssociateService or UpdateAssociation, the caller must have at least the iam:PassRole
        /// permission on arn:aws:iam::&lt;account-id&gt;:role/* in the caller's own account,
        /// with the condition iam:PassedToService set to aidevops.amazonaws.com. A broader iam:PassRole
        /// grant also satisfies this requirement.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_SourceAws_AssumableRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Servicenow_AuthScope
        /// <summary>
        /// <para>
        /// <para>Scoped down authentication scopes for fine grained control</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Servicenow_AuthScopes")]
        public System.String[] Configuration_Servicenow_AuthScope { get; set; }
        #endregion
        
        #region Parameter Capability
        /// <summary>
        /// <para>
        /// <para>Enabled capabilities for this association.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities")]
        public System.Collections.Hashtable Capability { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the Microsoft Teams channel, for example 19:abc123def456@thread.tacv2.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the Microsoft Teams channel, for example 19:abc123def456@thread.tacv2.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId
        /// <summary>
        /// <para>
        /// <para>Slack channel ID</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId
        /// <summary>
        /// <para>
        /// <para>Slack channel ID</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName
        /// <summary>
        /// <para>
        /// <para>The name of the Microsoft Teams channel.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName
        /// <summary>
        /// <para>
        /// <para>The name of the Microsoft Teams channel.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName
        /// <summary>
        /// <para>
        /// <para>Slack channel name</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName
        /// <summary>
        /// <para>
        /// <para>Slack channel name</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName { get; set; }
        #endregion
        
        #region Parameter Configuration_Pagerduty_CustomerEmail
        /// <summary>
        /// <para>
        /// <para>Email to be used in Pagerduty API header</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Pagerduty_CustomerEmail { get; set; }
        #endregion
        
        #region Parameter NotificationPolicy_Delivery
        /// <summary>
        /// <para>
        /// <para>Whether AWS DevOps Agent posts notifications to the integration. <c>DISABLED</c> stops
        /// investigation updates, mitigation updates, custom agent notifications and triage notices.
        /// If you omit this field, notifications are on.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.NotificationDeliveryStatus")]
        public Amazon.DevOpsAgent.NotificationDeliveryStatus NotificationPolicy_Delivery { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount
        /// <summary>
        /// <para>
        /// <para>The number of accounts in the targeted Amazon Web Services Organization or organizational
        /// unit that have successfully been deployed to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_Bidirectional_Enabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether bidirectional communication is enabled for this association. If
        /// you set this value to <c>true</c>, you can mention the agent in the configured Microsoft
        /// Teams channel and it responds in that channel. If you omit this parameter or set it
        /// to <c>false</c>, the agent only sends one-way notifications.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Configuration_Msteams_Bidirectional_Enabled { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_Bidirectional_Enabled
        /// <summary>
        /// <para>
        /// <para>Whether bidirectional communication is enabled for this association. When you set
        /// this value to true, you can mention the agent in a configured Slack channel and it
        /// responds in that channel. When you omit this value or set it to false, the agent ignores
        /// mentions and only sends notifications.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Configuration_Slack_Bidirectional_Enabled { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpserverdatadog_EnabledElevatedTool
        /// <summary>
        /// <para>
        /// <para>The subset of elevated-access tools enabled for this integration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpserverdatadog_EnabledElevatedTools")]
        public Amazon.DevOpsAgent.Model.MCPToolDetail[] Configuration_Mcpserverdatadog_EnabledElevatedTool { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpservergrafana_EnabledElevatedTool
        /// <summary>
        /// <para>
        /// <para>The subset of elevated-access tools enabled for this integration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpservergrafana_EnabledElevatedTools")]
        public Amazon.DevOpsAgent.Model.MCPToolDetail[] Configuration_Mcpservergrafana_EnabledElevatedTool { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpservergrafana_Endpoint
        /// <summary>
        /// <para>
        /// <para>Grafana instance URL (e.g., https://your-instance.grafana.net)</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Mcpservergrafana_Endpoint { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpservernewrelic_Endpoint
        /// <summary>
        /// <para>
        /// <para>MCP server endpoint URL (e.g., https://mcp.newrelic.com/mcp/)</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Mcpservernewrelic_Endpoint { get; set; }
        #endregion
        
        #region Parameter Configuration_Dynatrace_EnvId
        /// <summary>
        /// <para>
        /// <para>Dynatrace environment id</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Dynatrace_EnvId { get; set; }
        #endregion
        
        #region Parameter Configuration_EventChannel
        /// <summary>
        /// <para>
        /// <para>Event Channel instance integration configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.DevOpsAgent.Model.EventChannelConfiguration Configuration_EventChannel { get; set; }
        #endregion
        
        #region Parameter NotificationPolicy_Filter_ExcludedTriageOutcome
        /// <summary>
        /// <para>
        /// <para>The triage outcomes whose notices AWS DevOps Agent leaves out. <c>LINKED</c> leaves
        /// out notices that triage linked an incident to another investigation, and <c>SKIPPED</c>
        /// leaves out notices that triage skipped one. A left-out outcome also leaves out the
        /// later notice when the incident is unlinked, unskipped or canceled.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NotificationPolicy_Filter_ExcludedTriageOutcomes")]
        public System.String[] NotificationPolicy_Filter_ExcludedTriageOutcome { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAws_ExternalId
        /// <summary>
        /// <para>
        /// <para>External ID for additional security when assuming the role. Used to prevent the confused
        /// deputy problem.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_SourceAws_ExternalId { get; set; }
        #endregion
        
        #region Parameter Configuration_Servicenow_InstanceId
        /// <summary>
        /// <para>
        /// <para>ServiceNow instance ID</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Servicenow_InstanceId { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_InstanceIdentifier
        /// <summary>
        /// <para>
        /// <para>GitHub instance identifier (e.g., github.com or github.enterprise.com)</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Github_InstanceIdentifier { get; set; }
        #endregion
        
        #region Parameter Configuration_Gitlab_InstanceIdentifier
        /// <summary>
        /// <para>
        /// <para>GitLab instance identifier (e.g., gitlab.com or e2e.gamma.dev.us-east-1.gitlab.falco.ai.aws.dev)</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Gitlab_InstanceIdentifier { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAwsOrg_DeploymentState_Issue
        /// <summary>
        /// <para>
        /// <para>The issues encountered while deploying the source configuration across the accounts
        /// in the Amazon Web Services Organization.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_SourceAwsOrg_DeploymentState_Issues")]
        public Amazon.DevOpsAgent.Model.OrgSourceIssue[] Configuration_SourceAwsOrg_DeploymentState_Issue { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt
        /// <summary>
        /// <para>
        /// <para>The timestamp of the most recent evaluation of the organization-wide deployment state.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpserversplunk
        /// <summary>
        /// <para>
        /// <para>Splunk MCP server integration configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.DevOpsAgent.Model.MCPServerSplunkConfiguration Configuration_Mcpserversplunk { get; set; }
        #endregion
        
        #region Parameter Configuration_ReleaseManagement_Name
        /// <summary>
        /// <para>
        /// <para>The name for this release management environment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_ReleaseManagement_Name { get; set; }
        #endregion
        
        #region Parameter Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Organizations organizational unit.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpservergrafana_OrganizationId
        /// <summary>
        /// <para>
        /// <para>The Grafana organization ID that can be used.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Mcpservergrafana_OrganizationId { get; set; }
        #endregion
        
        #region Parameter Configuration_Azuredevops_OrganizationName
        /// <summary>
        /// <para>
        /// <para>Azure DevOps organization name.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Azuredevops_OrganizationName { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_Owner
        /// <summary>
        /// <para>
        /// <para>The GitHub repository owner name.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Github_Owner { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_OwnerType
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.GithubRepoOwnerType")]
        public Amazon.DevOpsAgent.GithubRepoOwnerType Configuration_Github_OwnerType { get; set; }
        #endregion
        
        #region Parameter NotificationPolicy_Filter_Priority
        /// <summary>
        /// <para>
        /// <para>The investigation priorities that post to the integration. AWS DevOps Agent doesn't
        /// post updates about an investigation whose priority isn't in this list.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NotificationPolicy_Filter_Priorities")]
        public System.String[] NotificationPolicy_Filter_Priority { get; set; }
        #endregion
        
        #region Parameter Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName
        /// <summary>
        /// <para>
        /// <para>Name of the private connection that supplies the VPC configuration for this release
        /// management environment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName { get; set; }
        #endregion
        
        #region Parameter Configuration_Azuredevops_ProjectId
        /// <summary>
        /// <para>
        /// <para>Azure DevOps project ID.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Azuredevops_ProjectId { get; set; }
        #endregion
        
        #region Parameter Configuration_Gitlab_ProjectId
        /// <summary>
        /// <para>
        /// <para>GitLab numeric project ID.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Gitlab_ProjectId { get; set; }
        #endregion
        
        #region Parameter Configuration_Azuredevops_ProjectName
        /// <summary>
        /// <para>
        /// <para>Azure DevOps project name.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Azuredevops_ProjectName { get; set; }
        #endregion
        
        #region Parameter Configuration_Gitlab_ProjectPath
        /// <summary>
        /// <para>
        /// <para>Full GitLab project path (e.g., namespace/project-name).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Gitlab_ProjectPath { get; set; }
        #endregion
        
        #region Parameter Configuration_Agentspace_RelationshipType
        /// <summary>
        /// <para>
        /// The type of relationship to establish
        /// with the target AgentSpace.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DevOpsAgent.AgentSpaceRelationshipType")]
        public Amazon.DevOpsAgent.AgentSpaceRelationshipType Configuration_Agentspace_RelationshipType { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_ReleaseManagementAssociationId
        /// <summary>
        /// <para>
        /// <para>The identifier of the release management association that this repository maps to
        /// for automatic verification testing.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Github_ReleaseManagementAssociationId { get; set; }
        #endregion
        
        #region Parameter Configuration_Gitlab_ReleaseManagementAssociationId
        /// <summary>
        /// <para>
        /// <para>The identifier of the release management association that this project maps to for
        /// automatic verification testing.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Gitlab_ReleaseManagementAssociationId { get; set; }
        #endregion
        
        #region Parameter Configuration_Remoteagent
        /// <summary>
        /// <para>
        /// <para>Remote A2A agent integration configuration (token-based auth).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.DevOpsAgent.Model.RemoteAgentConfiguration Configuration_Remoteagent { get; set; }
        #endregion
        
        #region Parameter Configuration_Remoteagentsigv4
        /// <summary>
        /// <para>
        /// <para>Remote A2A agent integration configuration (SigV4 auth).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.DevOpsAgent.Model.RemoteAgentSigV4Configuration Configuration_Remoteagentsigv4 { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_RepoId
        /// <summary>
        /// <para>
        /// <para>Associated Github repo ID</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Github_RepoId { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_RepoName
        /// <summary>
        /// <para>
        /// <para>Associated Github repo name</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Github_RepoName { get; set; }
        #endregion
        
        #region Parameter Configuration_Dynatrace_Resource
        /// <summary>
        /// <para>
        /// <para>List of Dynatrace resources to monitor</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Dynatrace_Resources")]
        public System.String[] Configuration_Dynatrace_Resource { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_Bidirectional_RoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the IAM role that the agent assumes to exchange
        /// messages with the Microsoft Teams team for this association.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_Bidirectional_RoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_Bidirectional_RoleArn
        /// <summary>
        /// <para>
        /// <para>IAM role ARN that AWS DevOps Agent assumes to exchange messages with your Slack workspace
        /// on behalf of this association.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_Bidirectional_RoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn
        /// <summary>
        /// <para>
        /// <para>Role ARN that AWS DevOps Agent assumes at runtime to connect to your VPC.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Aws_ServiceManagementRoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Organizations service-managed role that AIDevOps
        /// uses to deploy and manage resources across the accounts in your Amazon Web Services
        /// Organization.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Aws_ServiceManagementRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Pagerduty_Service
        /// <summary>
        /// <para>
        /// <para>List of Pagerduty service available for the association.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Pagerduty_Services")]
        public System.String[] Configuration_Pagerduty_Service { get; set; }
        #endregion
        
        #region Parameter NotificationPolicy_Filter_SourceAssociationId
        /// <summary>
        /// <para>
        /// <para>The IDs of the associations, in the same agent space, whose investigations post to
        /// the integration. An investigation's source is the integration that started it. An
        /// investigation without a source always matches. Valid only on Slack and Microsoft Teams
        /// associations.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NotificationPolicy_Filter_SourceAssociationIds")]
        public System.String[] NotificationPolicy_Filter_SourceAssociationId { get; set; }
        #endregion
        
        #region Parameter Configuration_Azure_SubscriptionId
        /// <summary>
        /// <para>
        /// <para>Azure subscription ID corresponding to provided resources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Azure_SubscriptionId { get; set; }
        #endregion
        
        #region Parameter Configuration_Agentspace_TargetAgentSpaceArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of
        /// the target AgentSpace resource to associate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Agentspace_TargetAgentSpaceArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Agentspace_TargetAgentSpaceDescription
        /// <summary>
        /// <para>
        /// The description of the target
        /// AgentSpace resource.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Agentspace_TargetAgentSpaceDescription { get; set; }
        #endregion
        
        #region Parameter Configuration_Agentspace_TargetAgentSpaceName
        /// <summary>
        /// <para>
        /// The name of the target AgentSpace
        /// resource.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Agentspace_TargetAgentSpaceName { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_TeamId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Microsoft Teams team to connect to the DevOps Agent service.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_TeamId { get; set; }
        #endregion
        
        #region Parameter Configuration_Msteams_TeamName
        /// <summary>
        /// <para>
        /// <para>The name of the Microsoft Teams team to connect to the DevOps Agent service.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Msteams_TeamName { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpserver_ToolDetail
        /// <summary>
        /// <para>
        /// <para>List of MCP tools with their access categorization. When provided, the tool names
        /// must match those in the tools member.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpserver_ToolDetails")]
        public Amazon.DevOpsAgent.Model.MCPToolDetail[] Configuration_Mcpserver_ToolDetail { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpserversigv4_ToolDetail
        /// <summary>
        /// <para>
        /// <para>List of MCP tools with their access categorization. When provided, the tool names
        /// must match those in the tools member.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpserversigv4_ToolDetails")]
        public Amazon.DevOpsAgent.Model.MCPToolDetail[] Configuration_Mcpserversigv4_ToolDetail { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpserver_Tool
        /// <summary>
        /// <para>
        /// <para>List of MCP tools can be used with the association.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpserver_Tools")]
        public System.String[] Configuration_Mcpserver_Tool { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpservergrafana_Tool
        /// <summary>
        /// <para>
        /// <para>List of MCP tools that can be used.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpservergrafana_Tools")]
        public System.String[] Configuration_Mcpservergrafana_Tool { get; set; }
        #endregion
        
        #region Parameter Configuration_Mcpserversigv4_Tool
        /// <summary>
        /// <para>
        /// <para>List of MCP tools available for the association.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_Mcpserversigv4_Tools")]
        public System.String[] Configuration_Mcpserversigv4_Tool { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_WorkspaceId
        /// <summary>
        /// <para>
        /// <para>Associated Slack workspace ID</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_WorkspaceId { get; set; }
        #endregion
        
        #region Parameter Configuration_Slack_WorkspaceName
        /// <summary>
        /// <para>
        /// <para>Associated Slack workspace name</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_Slack_WorkspaceName { get; set; }
        #endregion
        
        #region Parameter Configuration_Github_RuntimeRoleArn
        /// <summary>
        /// <para>
        /// <para>Optional role ARN that AIDevOps assumes at runtime for automatic verification testing
        /// and VPC connectivity on this association.</para>
        /// </para>
        /// <para>This parameter is deprecated.</para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [System.ObsoleteAttribute("Superseded by the ReleaseManagement association. Configure the runtime role on the ReleaseManagement association and reference it via releaseManagementAssociationId.")]
        public System.String Configuration_Github_RuntimeRoleArn { get; set; }
        #endregion
        
        #region Parameter Configuration_Gitlab_RuntimeRoleArn
        /// <summary>
        /// <para>
        /// <para>Optional role ARN that AIDevOps assumes at runtime for automatic verification testing
        /// and VPC connectivity on this association.</para>
        /// </para>
        /// <para>This parameter is deprecated.</para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [System.ObsoleteAttribute("Superseded by the ReleaseManagement association. Configure the runtime role on the ReleaseManagement association and reference it via releaseManagementAssociationId.")]
        public System.String Configuration_Gitlab_RuntimeRoleArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.DevOpsAgent.Model.UpdateAssociationResponse).
        /// Specifying the name of a property of type Amazon.DevOpsAgent.Model.UpdateAssociationResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AssociationId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-DOPSAssociation (UpdateAssociation)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.DevOpsAgent.Model.UpdateAssociationResponse, UpdateDOPSAssociationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentSpaceId = this.AgentSpaceId;
            #if MODULAR
            if (this.AgentSpaceId == null && ParameterWasBound(nameof(this.AgentSpaceId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentSpaceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AssociationId = this.AssociationId;
            #if MODULAR
            if (this.AssociationId == null && ParameterWasBound(nameof(this.AssociationId)))
            {
                WriteWarning("You are passing $null as a value for parameter AssociationId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Capability != null)
            {
                context.Capability = new Dictionary<System.String, Amazon.DevOpsAgent.Model.CapabilityConfiguration>(StringComparer.Ordinal);
                foreach (var hashKey in this.Capability.Keys)
                {
                    context.Capability.Add((String)hashKey, (Amazon.DevOpsAgent.Model.CapabilityConfiguration)(this.Capability[hashKey]));
                }
            }
            context.Configuration_Agentspace_RelationshipType = this.Configuration_Agentspace_RelationshipType;
            context.Configuration_Agentspace_TargetAgentSpaceArn = this.Configuration_Agentspace_TargetAgentSpaceArn;
            context.Configuration_Agentspace_TargetAgentSpaceDescription = this.Configuration_Agentspace_TargetAgentSpaceDescription;
            context.Configuration_Agentspace_TargetAgentSpaceName = this.Configuration_Agentspace_TargetAgentSpaceName;
            context.Configuration_Aws_AccountId = this.Configuration_Aws_AccountId;
            context.Configuration_Aws_AccountType = this.Configuration_Aws_AccountType;
            context.Configuration_Aws_AgentElevatedRoleArn = this.Configuration_Aws_AgentElevatedRoleArn;
            context.Configuration_Aws_AgentElevatedRoleArnStatus = this.Configuration_Aws_AgentElevatedRoleArnStatus;
            context.Configuration_Aws_AssumableRoleArn = this.Configuration_Aws_AssumableRoleArn;
            context.Configuration_Aws_ServiceManagementRoleArn = this.Configuration_Aws_ServiceManagementRoleArn;
            context.Configuration_Azure_SubscriptionId = this.Configuration_Azure_SubscriptionId;
            context.Configuration_Azuredevops_OrganizationName = this.Configuration_Azuredevops_OrganizationName;
            context.Configuration_Azuredevops_ProjectId = this.Configuration_Azuredevops_ProjectId;
            context.Configuration_Azuredevops_ProjectName = this.Configuration_Azuredevops_ProjectName;
            context.Configuration_Dynatrace_EnvId = this.Configuration_Dynatrace_EnvId;
            if (this.Configuration_Dynatrace_Resource != null)
            {
                context.Configuration_Dynatrace_Resource = new List<System.String>(this.Configuration_Dynatrace_Resource);
            }
            context.Configuration_EventChannel = this.Configuration_EventChannel;
            context.Configuration_Github_InstanceIdentifier = this.Configuration_Github_InstanceIdentifier;
            context.Configuration_Github_Owner = this.Configuration_Github_Owner;
            context.Configuration_Github_OwnerType = this.Configuration_Github_OwnerType;
            context.Configuration_Github_ReleaseManagementAssociationId = this.Configuration_Github_ReleaseManagementAssociationId;
            context.Configuration_Github_RepoId = this.Configuration_Github_RepoId;
            context.Configuration_Github_RepoName = this.Configuration_Github_RepoName;
            context.Configuration_Github_RuntimeRoleArn = this.Configuration_Github_RuntimeRoleArn;
            context.Configuration_Gitlab_InstanceIdentifier = this.Configuration_Gitlab_InstanceIdentifier;
            context.Configuration_Gitlab_ProjectId = this.Configuration_Gitlab_ProjectId;
            context.Configuration_Gitlab_ProjectPath = this.Configuration_Gitlab_ProjectPath;
            context.Configuration_Gitlab_ReleaseManagementAssociationId = this.Configuration_Gitlab_ReleaseManagementAssociationId;
            context.Configuration_Gitlab_RuntimeRoleArn = this.Configuration_Gitlab_RuntimeRoleArn;
            if (this.Configuration_Mcpserver_ToolDetail != null)
            {
                context.Configuration_Mcpserver_ToolDetail = new List<Amazon.DevOpsAgent.Model.MCPToolDetail>(this.Configuration_Mcpserver_ToolDetail);
            }
            if (this.Configuration_Mcpserver_Tool != null)
            {
                context.Configuration_Mcpserver_Tool = new List<System.String>(this.Configuration_Mcpserver_Tool);
            }
            if (this.Configuration_Mcpserverdatadog_EnabledElevatedTool != null)
            {
                context.Configuration_Mcpserverdatadog_EnabledElevatedTool = new List<Amazon.DevOpsAgent.Model.MCPToolDetail>(this.Configuration_Mcpserverdatadog_EnabledElevatedTool);
            }
            if (this.Configuration_Mcpservergrafana_EnabledElevatedTool != null)
            {
                context.Configuration_Mcpservergrafana_EnabledElevatedTool = new List<Amazon.DevOpsAgent.Model.MCPToolDetail>(this.Configuration_Mcpservergrafana_EnabledElevatedTool);
            }
            context.Configuration_Mcpservergrafana_Endpoint = this.Configuration_Mcpservergrafana_Endpoint;
            context.Configuration_Mcpservergrafana_OrganizationId = this.Configuration_Mcpservergrafana_OrganizationId;
            if (this.Configuration_Mcpservergrafana_Tool != null)
            {
                context.Configuration_Mcpservergrafana_Tool = new List<System.String>(this.Configuration_Mcpservergrafana_Tool);
            }
            context.Configuration_Mcpservernewrelic_AccountId = this.Configuration_Mcpservernewrelic_AccountId;
            context.Configuration_Mcpservernewrelic_Endpoint = this.Configuration_Mcpservernewrelic_Endpoint;
            if (this.Configuration_Mcpserversigv4_ToolDetail != null)
            {
                context.Configuration_Mcpserversigv4_ToolDetail = new List<Amazon.DevOpsAgent.Model.MCPToolDetail>(this.Configuration_Mcpserversigv4_ToolDetail);
            }
            if (this.Configuration_Mcpserversigv4_Tool != null)
            {
                context.Configuration_Mcpserversigv4_Tool = new List<System.String>(this.Configuration_Mcpserversigv4_Tool);
            }
            context.Configuration_Mcpserversplunk = this.Configuration_Mcpserversplunk;
            context.Configuration_Msteams_Bidirectional_Enabled = this.Configuration_Msteams_Bidirectional_Enabled;
            context.Configuration_Msteams_Bidirectional_RoleArn = this.Configuration_Msteams_Bidirectional_RoleArn;
            context.Configuration_Msteams_TeamId = this.Configuration_Msteams_TeamId;
            context.Configuration_Msteams_TeamName = this.Configuration_Msteams_TeamName;
            context.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId = this.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId;
            context.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName = this.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName;
            context.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId = this.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId;
            context.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName = this.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName;
            context.Configuration_Pagerduty_CustomerEmail = this.Configuration_Pagerduty_CustomerEmail;
            if (this.Configuration_Pagerduty_Service != null)
            {
                context.Configuration_Pagerduty_Service = new List<System.String>(this.Configuration_Pagerduty_Service);
            }
            context.Configuration_ReleaseManagement_Name = this.Configuration_ReleaseManagement_Name;
            context.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName = this.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName;
            context.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn = this.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn;
            context.Configuration_Remoteagent = this.Configuration_Remoteagent;
            context.Configuration_Remoteagentsigv4 = this.Configuration_Remoteagentsigv4;
            if (this.Configuration_Servicenow_AuthScope != null)
            {
                context.Configuration_Servicenow_AuthScope = new List<System.String>(this.Configuration_Servicenow_AuthScope);
            }
            context.Configuration_Servicenow_InstanceId = this.Configuration_Servicenow_InstanceId;
            context.Configuration_Slack_Bidirectional_Enabled = this.Configuration_Slack_Bidirectional_Enabled;
            context.Configuration_Slack_Bidirectional_RoleArn = this.Configuration_Slack_Bidirectional_RoleArn;
            context.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId = this.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId;
            context.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName = this.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName;
            context.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId = this.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId;
            context.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName = this.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName;
            context.Configuration_Slack_WorkspaceId = this.Configuration_Slack_WorkspaceId;
            context.Configuration_Slack_WorkspaceName = this.Configuration_Slack_WorkspaceName;
            context.Configuration_SourceAws_AccountId = this.Configuration_SourceAws_AccountId;
            context.Configuration_SourceAws_AccountType = this.Configuration_SourceAws_AccountType;
            context.Configuration_SourceAws_AgentElevatedRoleArn = this.Configuration_SourceAws_AgentElevatedRoleArn;
            context.Configuration_SourceAws_AgentElevatedRoleArnStatus = this.Configuration_SourceAws_AgentElevatedRoleArnStatus;
            context.Configuration_SourceAws_AssumableRoleArn = this.Configuration_SourceAws_AssumableRoleArn;
            context.Configuration_SourceAws_ExternalId = this.Configuration_SourceAws_ExternalId;
            context.Configuration_SourceAwsOrg_AccountType = this.Configuration_SourceAwsOrg_AccountType;
            context.Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount = this.Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount;
            if (this.Configuration_SourceAwsOrg_DeploymentState_Issue != null)
            {
                context.Configuration_SourceAwsOrg_DeploymentState_Issue = new List<Amazon.DevOpsAgent.Model.OrgSourceIssue>(this.Configuration_SourceAwsOrg_DeploymentState_Issue);
            }
            context.Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt = this.Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt;
            if (this.Configuration_SourceAwsOrg_OrganizationalUnit_AccountId != null)
            {
                context.Configuration_SourceAwsOrg_OrganizationalUnit_AccountId = new List<System.String>(this.Configuration_SourceAwsOrg_OrganizationalUnit_AccountId);
            }
            context.Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId = this.Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId;
            context.NotificationPolicy_Delivery = this.NotificationPolicy_Delivery;
            if (this.NotificationPolicy_Filter_ExcludedTriageOutcome != null)
            {
                context.NotificationPolicy_Filter_ExcludedTriageOutcome = new List<System.String>(this.NotificationPolicy_Filter_ExcludedTriageOutcome);
            }
            if (this.NotificationPolicy_Filter_Priority != null)
            {
                context.NotificationPolicy_Filter_Priority = new List<System.String>(this.NotificationPolicy_Filter_Priority);
            }
            if (this.NotificationPolicy_Filter_SourceAssociationId != null)
            {
                context.NotificationPolicy_Filter_SourceAssociationId = new List<System.String>(this.NotificationPolicy_Filter_SourceAssociationId);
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
            var request = new Amazon.DevOpsAgent.Model.UpdateAssociationRequest();
            
            if (cmdletContext.AgentSpaceId != null)
            {
                request.AgentSpaceId = cmdletContext.AgentSpaceId;
            }
            if (cmdletContext.AssociationId != null)
            {
                request.AssociationId = cmdletContext.AssociationId;
            }
            if (cmdletContext.Capability != null)
            {
                request.Capabilities = cmdletContext.Capability;
            }
            
             // populate Configuration
            var requestConfigurationIsNull = true;
            request.Configuration = new Amazon.DevOpsAgent.Model.ServiceConfiguration();
            Amazon.DevOpsAgent.Model.EventChannelConfiguration requestConfiguration_configuration_EventChannel = null;
            if (cmdletContext.Configuration_EventChannel != null)
            {
                requestConfiguration_configuration_EventChannel = cmdletContext.Configuration_EventChannel;
            }
            if (requestConfiguration_configuration_EventChannel != null)
            {
                request.Configuration.EventChannel = requestConfiguration_configuration_EventChannel;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MCPServerSplunkConfiguration requestConfiguration_configuration_Mcpserversplunk = null;
            if (cmdletContext.Configuration_Mcpserversplunk != null)
            {
                requestConfiguration_configuration_Mcpserversplunk = cmdletContext.Configuration_Mcpserversplunk;
            }
            if (requestConfiguration_configuration_Mcpserversplunk != null)
            {
                request.Configuration.Mcpserversplunk = requestConfiguration_configuration_Mcpserversplunk;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.RemoteAgentConfiguration requestConfiguration_configuration_Remoteagent = null;
            if (cmdletContext.Configuration_Remoteagent != null)
            {
                requestConfiguration_configuration_Remoteagent = cmdletContext.Configuration_Remoteagent;
            }
            if (requestConfiguration_configuration_Remoteagent != null)
            {
                request.Configuration.Remoteagent = requestConfiguration_configuration_Remoteagent;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.RemoteAgentSigV4Configuration requestConfiguration_configuration_Remoteagentsigv4 = null;
            if (cmdletContext.Configuration_Remoteagentsigv4 != null)
            {
                requestConfiguration_configuration_Remoteagentsigv4 = cmdletContext.Configuration_Remoteagentsigv4;
            }
            if (requestConfiguration_configuration_Remoteagentsigv4 != null)
            {
                request.Configuration.Remoteagentsigv4 = requestConfiguration_configuration_Remoteagentsigv4;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.AzureConfiguration requestConfiguration_configuration_Azure = null;
            
             // populate Azure
            var requestConfiguration_configuration_AzureIsNull = true;
            requestConfiguration_configuration_Azure = new Amazon.DevOpsAgent.Model.AzureConfiguration();
            System.String requestConfiguration_configuration_Azure_configuration_Azure_SubscriptionId = null;
            if (cmdletContext.Configuration_Azure_SubscriptionId != null)
            {
                requestConfiguration_configuration_Azure_configuration_Azure_SubscriptionId = cmdletContext.Configuration_Azure_SubscriptionId;
            }
            if (requestConfiguration_configuration_Azure_configuration_Azure_SubscriptionId != null)
            {
                requestConfiguration_configuration_Azure.SubscriptionId = requestConfiguration_configuration_Azure_configuration_Azure_SubscriptionId;
                requestConfiguration_configuration_AzureIsNull = false;
            }
             // determine if requestConfiguration_configuration_Azure should be set to null
            if (requestConfiguration_configuration_AzureIsNull)
            {
                requestConfiguration_configuration_Azure = null;
            }
            if (requestConfiguration_configuration_Azure != null)
            {
                request.Configuration.Azure = requestConfiguration_configuration_Azure;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MCPServerDatadogConfiguration requestConfiguration_configuration_Mcpserverdatadog = null;
            
             // populate Mcpserverdatadog
            var requestConfiguration_configuration_McpserverdatadogIsNull = true;
            requestConfiguration_configuration_Mcpserverdatadog = new Amazon.DevOpsAgent.Model.MCPServerDatadogConfiguration();
            List<Amazon.DevOpsAgent.Model.MCPToolDetail> requestConfiguration_configuration_Mcpserverdatadog_configuration_Mcpserverdatadog_EnabledElevatedTool = null;
            if (cmdletContext.Configuration_Mcpserverdatadog_EnabledElevatedTool != null)
            {
                requestConfiguration_configuration_Mcpserverdatadog_configuration_Mcpserverdatadog_EnabledElevatedTool = cmdletContext.Configuration_Mcpserverdatadog_EnabledElevatedTool;
            }
            if (requestConfiguration_configuration_Mcpserverdatadog_configuration_Mcpserverdatadog_EnabledElevatedTool != null)
            {
                requestConfiguration_configuration_Mcpserverdatadog.EnabledElevatedTools = requestConfiguration_configuration_Mcpserverdatadog_configuration_Mcpserverdatadog_EnabledElevatedTool;
                requestConfiguration_configuration_McpserverdatadogIsNull = false;
            }
             // determine if requestConfiguration_configuration_Mcpserverdatadog should be set to null
            if (requestConfiguration_configuration_McpserverdatadogIsNull)
            {
                requestConfiguration_configuration_Mcpserverdatadog = null;
            }
            if (requestConfiguration_configuration_Mcpserverdatadog != null)
            {
                request.Configuration.Mcpserverdatadog = requestConfiguration_configuration_Mcpserverdatadog;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.DynatraceConfiguration requestConfiguration_configuration_Dynatrace = null;
            
             // populate Dynatrace
            var requestConfiguration_configuration_DynatraceIsNull = true;
            requestConfiguration_configuration_Dynatrace = new Amazon.DevOpsAgent.Model.DynatraceConfiguration();
            System.String requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_EnvId = null;
            if (cmdletContext.Configuration_Dynatrace_EnvId != null)
            {
                requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_EnvId = cmdletContext.Configuration_Dynatrace_EnvId;
            }
            if (requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_EnvId != null)
            {
                requestConfiguration_configuration_Dynatrace.EnvId = requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_EnvId;
                requestConfiguration_configuration_DynatraceIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_Resource = null;
            if (cmdletContext.Configuration_Dynatrace_Resource != null)
            {
                requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_Resource = cmdletContext.Configuration_Dynatrace_Resource;
            }
            if (requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_Resource != null)
            {
                requestConfiguration_configuration_Dynatrace.Resources = requestConfiguration_configuration_Dynatrace_configuration_Dynatrace_Resource;
                requestConfiguration_configuration_DynatraceIsNull = false;
            }
             // determine if requestConfiguration_configuration_Dynatrace should be set to null
            if (requestConfiguration_configuration_DynatraceIsNull)
            {
                requestConfiguration_configuration_Dynatrace = null;
            }
            if (requestConfiguration_configuration_Dynatrace != null)
            {
                request.Configuration.Dynatrace = requestConfiguration_configuration_Dynatrace;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MCPServerConfiguration requestConfiguration_configuration_Mcpserver = null;
            
             // populate Mcpserver
            var requestConfiguration_configuration_McpserverIsNull = true;
            requestConfiguration_configuration_Mcpserver = new Amazon.DevOpsAgent.Model.MCPServerConfiguration();
            List<Amazon.DevOpsAgent.Model.MCPToolDetail> requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_ToolDetail = null;
            if (cmdletContext.Configuration_Mcpserver_ToolDetail != null)
            {
                requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_ToolDetail = cmdletContext.Configuration_Mcpserver_ToolDetail;
            }
            if (requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_ToolDetail != null)
            {
                requestConfiguration_configuration_Mcpserver.ToolDetails = requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_ToolDetail;
                requestConfiguration_configuration_McpserverIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_Tool = null;
            if (cmdletContext.Configuration_Mcpserver_Tool != null)
            {
                requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_Tool = cmdletContext.Configuration_Mcpserver_Tool;
            }
            if (requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_Tool != null)
            {
                requestConfiguration_configuration_Mcpserver.Tools = requestConfiguration_configuration_Mcpserver_configuration_Mcpserver_Tool;
                requestConfiguration_configuration_McpserverIsNull = false;
            }
             // determine if requestConfiguration_configuration_Mcpserver should be set to null
            if (requestConfiguration_configuration_McpserverIsNull)
            {
                requestConfiguration_configuration_Mcpserver = null;
            }
            if (requestConfiguration_configuration_Mcpserver != null)
            {
                request.Configuration.Mcpserver = requestConfiguration_configuration_Mcpserver;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MCPServerNewRelicConfiguration requestConfiguration_configuration_Mcpservernewrelic = null;
            
             // populate Mcpservernewrelic
            var requestConfiguration_configuration_McpservernewrelicIsNull = true;
            requestConfiguration_configuration_Mcpservernewrelic = new Amazon.DevOpsAgent.Model.MCPServerNewRelicConfiguration();
            System.String requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_AccountId = null;
            if (cmdletContext.Configuration_Mcpservernewrelic_AccountId != null)
            {
                requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_AccountId = cmdletContext.Configuration_Mcpservernewrelic_AccountId;
            }
            if (requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_AccountId != null)
            {
                requestConfiguration_configuration_Mcpservernewrelic.AccountId = requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_AccountId;
                requestConfiguration_configuration_McpservernewrelicIsNull = false;
            }
            System.String requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_Endpoint = null;
            if (cmdletContext.Configuration_Mcpservernewrelic_Endpoint != null)
            {
                requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_Endpoint = cmdletContext.Configuration_Mcpservernewrelic_Endpoint;
            }
            if (requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_Endpoint != null)
            {
                requestConfiguration_configuration_Mcpservernewrelic.Endpoint = requestConfiguration_configuration_Mcpservernewrelic_configuration_Mcpservernewrelic_Endpoint;
                requestConfiguration_configuration_McpservernewrelicIsNull = false;
            }
             // determine if requestConfiguration_configuration_Mcpservernewrelic should be set to null
            if (requestConfiguration_configuration_McpservernewrelicIsNull)
            {
                requestConfiguration_configuration_Mcpservernewrelic = null;
            }
            if (requestConfiguration_configuration_Mcpservernewrelic != null)
            {
                request.Configuration.Mcpservernewrelic = requestConfiguration_configuration_Mcpservernewrelic;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MCPServerSigV4Configuration requestConfiguration_configuration_Mcpserversigv4 = null;
            
             // populate Mcpserversigv4
            var requestConfiguration_configuration_Mcpserversigv4IsNull = true;
            requestConfiguration_configuration_Mcpserversigv4 = new Amazon.DevOpsAgent.Model.MCPServerSigV4Configuration();
            List<Amazon.DevOpsAgent.Model.MCPToolDetail> requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_ToolDetail = null;
            if (cmdletContext.Configuration_Mcpserversigv4_ToolDetail != null)
            {
                requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_ToolDetail = cmdletContext.Configuration_Mcpserversigv4_ToolDetail;
            }
            if (requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_ToolDetail != null)
            {
                requestConfiguration_configuration_Mcpserversigv4.ToolDetails = requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_ToolDetail;
                requestConfiguration_configuration_Mcpserversigv4IsNull = false;
            }
            List<System.String> requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_Tool = null;
            if (cmdletContext.Configuration_Mcpserversigv4_Tool != null)
            {
                requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_Tool = cmdletContext.Configuration_Mcpserversigv4_Tool;
            }
            if (requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_Tool != null)
            {
                requestConfiguration_configuration_Mcpserversigv4.Tools = requestConfiguration_configuration_Mcpserversigv4_configuration_Mcpserversigv4_Tool;
                requestConfiguration_configuration_Mcpserversigv4IsNull = false;
            }
             // determine if requestConfiguration_configuration_Mcpserversigv4 should be set to null
            if (requestConfiguration_configuration_Mcpserversigv4IsNull)
            {
                requestConfiguration_configuration_Mcpserversigv4 = null;
            }
            if (requestConfiguration_configuration_Mcpserversigv4 != null)
            {
                request.Configuration.Mcpserversigv4 = requestConfiguration_configuration_Mcpserversigv4;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.PagerDutyConfiguration requestConfiguration_configuration_Pagerduty = null;
            
             // populate Pagerduty
            var requestConfiguration_configuration_PagerdutyIsNull = true;
            requestConfiguration_configuration_Pagerduty = new Amazon.DevOpsAgent.Model.PagerDutyConfiguration();
            System.String requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_CustomerEmail = null;
            if (cmdletContext.Configuration_Pagerduty_CustomerEmail != null)
            {
                requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_CustomerEmail = cmdletContext.Configuration_Pagerduty_CustomerEmail;
            }
            if (requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_CustomerEmail != null)
            {
                requestConfiguration_configuration_Pagerduty.CustomerEmail = requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_CustomerEmail;
                requestConfiguration_configuration_PagerdutyIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_Service = null;
            if (cmdletContext.Configuration_Pagerduty_Service != null)
            {
                requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_Service = cmdletContext.Configuration_Pagerduty_Service;
            }
            if (requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_Service != null)
            {
                requestConfiguration_configuration_Pagerduty.Services = requestConfiguration_configuration_Pagerduty_configuration_Pagerduty_Service;
                requestConfiguration_configuration_PagerdutyIsNull = false;
            }
             // determine if requestConfiguration_configuration_Pagerduty should be set to null
            if (requestConfiguration_configuration_PagerdutyIsNull)
            {
                requestConfiguration_configuration_Pagerduty = null;
            }
            if (requestConfiguration_configuration_Pagerduty != null)
            {
                request.Configuration.Pagerduty = requestConfiguration_configuration_Pagerduty;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.ReleaseManagementConfiguration requestConfiguration_configuration_ReleaseManagement = null;
            
             // populate ReleaseManagement
            var requestConfiguration_configuration_ReleaseManagementIsNull = true;
            requestConfiguration_configuration_ReleaseManagement = new Amazon.DevOpsAgent.Model.ReleaseManagementConfiguration();
            System.String requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_Name = null;
            if (cmdletContext.Configuration_ReleaseManagement_Name != null)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_Name = cmdletContext.Configuration_ReleaseManagement_Name;
            }
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_Name != null)
            {
                requestConfiguration_configuration_ReleaseManagement.Name = requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_Name;
                requestConfiguration_configuration_ReleaseManagementIsNull = false;
            }
            Amazon.DevOpsAgent.Model.NetworkAccessConfiguration requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess = null;
            
             // populate NetworkAccess
            var requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccessIsNull = true;
            requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess = new Amazon.DevOpsAgent.Model.NetworkAccessConfiguration();
            Amazon.DevOpsAgent.Model.PrivateNetworkAccess requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess = null;
            
             // populate PrivateAccess
            var requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccessIsNull = true;
            requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess = new Amazon.DevOpsAgent.Model.PrivateNetworkAccess();
            System.String requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName = null;
            if (cmdletContext.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName != null)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName = cmdletContext.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName;
            }
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName != null)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess.PrivateConnectionName = requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName;
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccessIsNull = false;
            }
            System.String requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn = null;
            if (cmdletContext.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn != null)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn = cmdletContext.Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn;
            }
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn != null)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess.RuntimeRoleArn = requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn;
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccessIsNull = false;
            }
             // determine if requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess should be set to null
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccessIsNull)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess = null;
            }
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess != null)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess.PrivateAccess = requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess_configuration_ReleaseManagement_NetworkAccess_PrivateAccess;
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccessIsNull = false;
            }
             // determine if requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess should be set to null
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccessIsNull)
            {
                requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess = null;
            }
            if (requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess != null)
            {
                requestConfiguration_configuration_ReleaseManagement.NetworkAccess = requestConfiguration_configuration_ReleaseManagement_configuration_ReleaseManagement_NetworkAccess;
                requestConfiguration_configuration_ReleaseManagementIsNull = false;
            }
             // determine if requestConfiguration_configuration_ReleaseManagement should be set to null
            if (requestConfiguration_configuration_ReleaseManagementIsNull)
            {
                requestConfiguration_configuration_ReleaseManagement = null;
            }
            if (requestConfiguration_configuration_ReleaseManagement != null)
            {
                request.Configuration.ReleaseManagement = requestConfiguration_configuration_ReleaseManagement;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.ServiceNowConfiguration requestConfiguration_configuration_Servicenow = null;
            
             // populate Servicenow
            var requestConfiguration_configuration_ServicenowIsNull = true;
            requestConfiguration_configuration_Servicenow = new Amazon.DevOpsAgent.Model.ServiceNowConfiguration();
            List<System.String> requestConfiguration_configuration_Servicenow_configuration_Servicenow_AuthScope = null;
            if (cmdletContext.Configuration_Servicenow_AuthScope != null)
            {
                requestConfiguration_configuration_Servicenow_configuration_Servicenow_AuthScope = cmdletContext.Configuration_Servicenow_AuthScope;
            }
            if (requestConfiguration_configuration_Servicenow_configuration_Servicenow_AuthScope != null)
            {
                requestConfiguration_configuration_Servicenow.AuthScopes = requestConfiguration_configuration_Servicenow_configuration_Servicenow_AuthScope;
                requestConfiguration_configuration_ServicenowIsNull = false;
            }
            System.String requestConfiguration_configuration_Servicenow_configuration_Servicenow_InstanceId = null;
            if (cmdletContext.Configuration_Servicenow_InstanceId != null)
            {
                requestConfiguration_configuration_Servicenow_configuration_Servicenow_InstanceId = cmdletContext.Configuration_Servicenow_InstanceId;
            }
            if (requestConfiguration_configuration_Servicenow_configuration_Servicenow_InstanceId != null)
            {
                requestConfiguration_configuration_Servicenow.InstanceId = requestConfiguration_configuration_Servicenow_configuration_Servicenow_InstanceId;
                requestConfiguration_configuration_ServicenowIsNull = false;
            }
             // determine if requestConfiguration_configuration_Servicenow should be set to null
            if (requestConfiguration_configuration_ServicenowIsNull)
            {
                requestConfiguration_configuration_Servicenow = null;
            }
            if (requestConfiguration_configuration_Servicenow != null)
            {
                request.Configuration.Servicenow = requestConfiguration_configuration_Servicenow;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.AzureDevOpsConfiguration requestConfiguration_configuration_Azuredevops = null;
            
             // populate Azuredevops
            var requestConfiguration_configuration_AzuredevopsIsNull = true;
            requestConfiguration_configuration_Azuredevops = new Amazon.DevOpsAgent.Model.AzureDevOpsConfiguration();
            System.String requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_OrganizationName = null;
            if (cmdletContext.Configuration_Azuredevops_OrganizationName != null)
            {
                requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_OrganizationName = cmdletContext.Configuration_Azuredevops_OrganizationName;
            }
            if (requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_OrganizationName != null)
            {
                requestConfiguration_configuration_Azuredevops.OrganizationName = requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_OrganizationName;
                requestConfiguration_configuration_AzuredevopsIsNull = false;
            }
            System.String requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectId = null;
            if (cmdletContext.Configuration_Azuredevops_ProjectId != null)
            {
                requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectId = cmdletContext.Configuration_Azuredevops_ProjectId;
            }
            if (requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectId != null)
            {
                requestConfiguration_configuration_Azuredevops.ProjectId = requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectId;
                requestConfiguration_configuration_AzuredevopsIsNull = false;
            }
            System.String requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectName = null;
            if (cmdletContext.Configuration_Azuredevops_ProjectName != null)
            {
                requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectName = cmdletContext.Configuration_Azuredevops_ProjectName;
            }
            if (requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectName != null)
            {
                requestConfiguration_configuration_Azuredevops.ProjectName = requestConfiguration_configuration_Azuredevops_configuration_Azuredevops_ProjectName;
                requestConfiguration_configuration_AzuredevopsIsNull = false;
            }
             // determine if requestConfiguration_configuration_Azuredevops should be set to null
            if (requestConfiguration_configuration_AzuredevopsIsNull)
            {
                requestConfiguration_configuration_Azuredevops = null;
            }
            if (requestConfiguration_configuration_Azuredevops != null)
            {
                request.Configuration.Azuredevops = requestConfiguration_configuration_Azuredevops;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SourceAwsOrgConfiguration requestConfiguration_configuration_SourceAwsOrg = null;
            
             // populate SourceAwsOrg
            var requestConfiguration_configuration_SourceAwsOrgIsNull = true;
            requestConfiguration_configuration_SourceAwsOrg = new Amazon.DevOpsAgent.Model.SourceAwsOrgConfiguration();
            Amazon.DevOpsAgent.SourceAccountType requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_AccountType = null;
            if (cmdletContext.Configuration_SourceAwsOrg_AccountType != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_AccountType = cmdletContext.Configuration_SourceAwsOrg_AccountType;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_AccountType != null)
            {
                requestConfiguration_configuration_SourceAwsOrg.AccountType = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_AccountType;
                requestConfiguration_configuration_SourceAwsOrgIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SourceAwsOrgUnit requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit = null;
            
             // populate OrganizationalUnit
            var requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnitIsNull = true;
            requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit = new Amazon.DevOpsAgent.Model.SourceAwsOrgUnit();
            List<System.String> requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_AccountId = null;
            if (cmdletContext.Configuration_SourceAwsOrg_OrganizationalUnit_AccountId != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_AccountId = cmdletContext.Configuration_SourceAwsOrg_OrganizationalUnit_AccountId;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_AccountId != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit.AccountIds = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_AccountId;
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnitIsNull = false;
            }
            System.String requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId = null;
            if (cmdletContext.Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId = cmdletContext.Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit.OrganizationalUnitId = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit_configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId;
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnitIsNull = false;
            }
             // determine if requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit should be set to null
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnitIsNull)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit = null;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit != null)
            {
                requestConfiguration_configuration_SourceAwsOrg.OrganizationalUnit = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_OrganizationalUnit;
                requestConfiguration_configuration_SourceAwsOrgIsNull = false;
            }
            Amazon.DevOpsAgent.Model.OrgSourceDeploymentState requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState = null;
            
             // populate DeploymentState
            var requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentStateIsNull = true;
            requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState = new Amazon.DevOpsAgent.Model.OrgSourceDeploymentState();
            System.Int32? requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount = null;
            if (cmdletContext.Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount = cmdletContext.Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount.Value;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState.DeployedAccountCount = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount.Value;
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentStateIsNull = false;
            }
            List<Amazon.DevOpsAgent.Model.OrgSourceIssue> requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_Issue = null;
            if (cmdletContext.Configuration_SourceAwsOrg_DeploymentState_Issue != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_Issue = cmdletContext.Configuration_SourceAwsOrg_DeploymentState_Issue;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_Issue != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState.Issues = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_Issue;
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentStateIsNull = false;
            }
            System.DateTime? requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt = null;
            if (cmdletContext.Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt = cmdletContext.Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt.Value;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt != null)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState.LastEvaluatedAt = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState_configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt.Value;
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentStateIsNull = false;
            }
             // determine if requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState should be set to null
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentStateIsNull)
            {
                requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState = null;
            }
            if (requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState != null)
            {
                requestConfiguration_configuration_SourceAwsOrg.DeploymentState = requestConfiguration_configuration_SourceAwsOrg_configuration_SourceAwsOrg_DeploymentState;
                requestConfiguration_configuration_SourceAwsOrgIsNull = false;
            }
             // determine if requestConfiguration_configuration_SourceAwsOrg should be set to null
            if (requestConfiguration_configuration_SourceAwsOrgIsNull)
            {
                requestConfiguration_configuration_SourceAwsOrg = null;
            }
            if (requestConfiguration_configuration_SourceAwsOrg != null)
            {
                request.Configuration.SourceAwsOrg = requestConfiguration_configuration_SourceAwsOrg;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.AgentSpaceConfiguration requestConfiguration_configuration_Agentspace = null;
            
             // populate Agentspace
            var requestConfiguration_configuration_AgentspaceIsNull = true;
            requestConfiguration_configuration_Agentspace = new Amazon.DevOpsAgent.Model.AgentSpaceConfiguration();
            Amazon.DevOpsAgent.AgentSpaceRelationshipType requestConfiguration_configuration_Agentspace_configuration_Agentspace_RelationshipType = null;
            if (cmdletContext.Configuration_Agentspace_RelationshipType != null)
            {
                requestConfiguration_configuration_Agentspace_configuration_Agentspace_RelationshipType = cmdletContext.Configuration_Agentspace_RelationshipType;
            }
            if (requestConfiguration_configuration_Agentspace_configuration_Agentspace_RelationshipType != null)
            {
                requestConfiguration_configuration_Agentspace.RelationshipType = requestConfiguration_configuration_Agentspace_configuration_Agentspace_RelationshipType;
                requestConfiguration_configuration_AgentspaceIsNull = false;
            }
            System.String requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceArn = null;
            if (cmdletContext.Configuration_Agentspace_TargetAgentSpaceArn != null)
            {
                requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceArn = cmdletContext.Configuration_Agentspace_TargetAgentSpaceArn;
            }
            if (requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceArn != null)
            {
                requestConfiguration_configuration_Agentspace.TargetAgentSpaceArn = requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceArn;
                requestConfiguration_configuration_AgentspaceIsNull = false;
            }
            System.String requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceDescription = null;
            if (cmdletContext.Configuration_Agentspace_TargetAgentSpaceDescription != null)
            {
                requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceDescription = cmdletContext.Configuration_Agentspace_TargetAgentSpaceDescription;
            }
            if (requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceDescription != null)
            {
                requestConfiguration_configuration_Agentspace.TargetAgentSpaceDescription = requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceDescription;
                requestConfiguration_configuration_AgentspaceIsNull = false;
            }
            System.String requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceName = null;
            if (cmdletContext.Configuration_Agentspace_TargetAgentSpaceName != null)
            {
                requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceName = cmdletContext.Configuration_Agentspace_TargetAgentSpaceName;
            }
            if (requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceName != null)
            {
                requestConfiguration_configuration_Agentspace.TargetAgentSpaceName = requestConfiguration_configuration_Agentspace_configuration_Agentspace_TargetAgentSpaceName;
                requestConfiguration_configuration_AgentspaceIsNull = false;
            }
             // determine if requestConfiguration_configuration_Agentspace should be set to null
            if (requestConfiguration_configuration_AgentspaceIsNull)
            {
                requestConfiguration_configuration_Agentspace = null;
            }
            if (requestConfiguration_configuration_Agentspace != null)
            {
                request.Configuration.Agentspace = requestConfiguration_configuration_Agentspace;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MCPServerGrafanaConfiguration requestConfiguration_configuration_Mcpservergrafana = null;
            
             // populate Mcpservergrafana
            var requestConfiguration_configuration_McpservergrafanaIsNull = true;
            requestConfiguration_configuration_Mcpservergrafana = new Amazon.DevOpsAgent.Model.MCPServerGrafanaConfiguration();
            List<Amazon.DevOpsAgent.Model.MCPToolDetail> requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_EnabledElevatedTool = null;
            if (cmdletContext.Configuration_Mcpservergrafana_EnabledElevatedTool != null)
            {
                requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_EnabledElevatedTool = cmdletContext.Configuration_Mcpservergrafana_EnabledElevatedTool;
            }
            if (requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_EnabledElevatedTool != null)
            {
                requestConfiguration_configuration_Mcpservergrafana.EnabledElevatedTools = requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_EnabledElevatedTool;
                requestConfiguration_configuration_McpservergrafanaIsNull = false;
            }
            System.String requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Endpoint = null;
            if (cmdletContext.Configuration_Mcpservergrafana_Endpoint != null)
            {
                requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Endpoint = cmdletContext.Configuration_Mcpservergrafana_Endpoint;
            }
            if (requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Endpoint != null)
            {
                requestConfiguration_configuration_Mcpservergrafana.Endpoint = requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Endpoint;
                requestConfiguration_configuration_McpservergrafanaIsNull = false;
            }
            System.String requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_OrganizationId = null;
            if (cmdletContext.Configuration_Mcpservergrafana_OrganizationId != null)
            {
                requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_OrganizationId = cmdletContext.Configuration_Mcpservergrafana_OrganizationId;
            }
            if (requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_OrganizationId != null)
            {
                requestConfiguration_configuration_Mcpservergrafana.OrganizationId = requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_OrganizationId;
                requestConfiguration_configuration_McpservergrafanaIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Tool = null;
            if (cmdletContext.Configuration_Mcpservergrafana_Tool != null)
            {
                requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Tool = cmdletContext.Configuration_Mcpservergrafana_Tool;
            }
            if (requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Tool != null)
            {
                requestConfiguration_configuration_Mcpservergrafana.Tools = requestConfiguration_configuration_Mcpservergrafana_configuration_Mcpservergrafana_Tool;
                requestConfiguration_configuration_McpservergrafanaIsNull = false;
            }
             // determine if requestConfiguration_configuration_Mcpservergrafana should be set to null
            if (requestConfiguration_configuration_McpservergrafanaIsNull)
            {
                requestConfiguration_configuration_Mcpservergrafana = null;
            }
            if (requestConfiguration_configuration_Mcpservergrafana != null)
            {
                request.Configuration.Mcpservergrafana = requestConfiguration_configuration_Mcpservergrafana;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MSTeamsConfiguration requestConfiguration_configuration_Msteams = null;
            
             // populate Msteams
            var requestConfiguration_configuration_MsteamsIsNull = true;
            requestConfiguration_configuration_Msteams = new Amazon.DevOpsAgent.Model.MSTeamsConfiguration();
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_TeamId = null;
            if (cmdletContext.Configuration_Msteams_TeamId != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TeamId = cmdletContext.Configuration_Msteams_TeamId;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TeamId != null)
            {
                requestConfiguration_configuration_Msteams.TeamId = requestConfiguration_configuration_Msteams_configuration_Msteams_TeamId;
                requestConfiguration_configuration_MsteamsIsNull = false;
            }
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_TeamName = null;
            if (cmdletContext.Configuration_Msteams_TeamName != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TeamName = cmdletContext.Configuration_Msteams_TeamName;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TeamName != null)
            {
                requestConfiguration_configuration_Msteams.TeamName = requestConfiguration_configuration_Msteams_configuration_Msteams_TeamName;
                requestConfiguration_configuration_MsteamsIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MSTeamsBidirectionalConfiguration requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional = null;
            
             // populate Bidirectional
            var requestConfiguration_configuration_Msteams_configuration_Msteams_BidirectionalIsNull = true;
            requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional = new Amazon.DevOpsAgent.Model.MSTeamsBidirectionalConfiguration();
            System.Boolean? requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_Enabled = null;
            if (cmdletContext.Configuration_Msteams_Bidirectional_Enabled != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_Enabled = cmdletContext.Configuration_Msteams_Bidirectional_Enabled.Value;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_Enabled != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional.Enabled = requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_Enabled.Value;
                requestConfiguration_configuration_Msteams_configuration_Msteams_BidirectionalIsNull = false;
            }
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_RoleArn = null;
            if (cmdletContext.Configuration_Msteams_Bidirectional_RoleArn != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_RoleArn = cmdletContext.Configuration_Msteams_Bidirectional_RoleArn;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_RoleArn != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional.RoleArn = requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional_configuration_Msteams_Bidirectional_RoleArn;
                requestConfiguration_configuration_Msteams_configuration_Msteams_BidirectionalIsNull = false;
            }
             // determine if requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional should be set to null
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_BidirectionalIsNull)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional = null;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional != null)
            {
                requestConfiguration_configuration_Msteams.Bidirectional = requestConfiguration_configuration_Msteams_configuration_Msteams_Bidirectional;
                requestConfiguration_configuration_MsteamsIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MSTeamsTransmissionTarget requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget = null;
            
             // populate TransmissionTarget
            var requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTargetIsNull = true;
            requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget = new Amazon.DevOpsAgent.Model.MSTeamsTransmissionTarget();
            Amazon.DevOpsAgent.Model.MSTeamsChannel requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget = null;
            
             // populate OpsOncallTarget
            var requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTargetIsNull = true;
            requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget = new Amazon.DevOpsAgent.Model.MSTeamsChannel();
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId = null;
            if (cmdletContext.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId = cmdletContext.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget.ChannelId = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId;
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTargetIsNull = false;
            }
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName = null;
            if (cmdletContext.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName = cmdletContext.Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget.ChannelName = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName;
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTargetIsNull = false;
            }
             // determine if requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget should be set to null
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTargetIsNull)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget = null;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget.OpsOncallTarget = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsOncallTarget;
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTargetIsNull = false;
            }
            Amazon.DevOpsAgent.Model.MSTeamsChannel requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget = null;
            
             // populate OpsSRETarget
            var requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETargetIsNull = true;
            requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget = new Amazon.DevOpsAgent.Model.MSTeamsChannel();
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId = null;
            if (cmdletContext.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId = cmdletContext.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget.ChannelId = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId;
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETargetIsNull = false;
            }
            System.String requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName = null;
            if (cmdletContext.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName = cmdletContext.Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget.ChannelName = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName;
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETargetIsNull = false;
            }
             // determine if requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget should be set to null
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETargetIsNull)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget = null;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget != null)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget.OpsSRETarget = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget_configuration_Msteams_TransmissionTarget_OpsSRETarget;
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTargetIsNull = false;
            }
             // determine if requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget should be set to null
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTargetIsNull)
            {
                requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget = null;
            }
            if (requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget != null)
            {
                requestConfiguration_configuration_Msteams.TransmissionTarget = requestConfiguration_configuration_Msteams_configuration_Msteams_TransmissionTarget;
                requestConfiguration_configuration_MsteamsIsNull = false;
            }
             // determine if requestConfiguration_configuration_Msteams should be set to null
            if (requestConfiguration_configuration_MsteamsIsNull)
            {
                requestConfiguration_configuration_Msteams = null;
            }
            if (requestConfiguration_configuration_Msteams != null)
            {
                request.Configuration.Msteams = requestConfiguration_configuration_Msteams;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SlackConfiguration requestConfiguration_configuration_Slack = null;
            
             // populate Slack
            var requestConfiguration_configuration_SlackIsNull = true;
            requestConfiguration_configuration_Slack = new Amazon.DevOpsAgent.Model.SlackConfiguration();
            System.String requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceId = null;
            if (cmdletContext.Configuration_Slack_WorkspaceId != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceId = cmdletContext.Configuration_Slack_WorkspaceId;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceId != null)
            {
                requestConfiguration_configuration_Slack.WorkspaceId = requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceId;
                requestConfiguration_configuration_SlackIsNull = false;
            }
            System.String requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceName = null;
            if (cmdletContext.Configuration_Slack_WorkspaceName != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceName = cmdletContext.Configuration_Slack_WorkspaceName;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceName != null)
            {
                requestConfiguration_configuration_Slack.WorkspaceName = requestConfiguration_configuration_Slack_configuration_Slack_WorkspaceName;
                requestConfiguration_configuration_SlackIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SlackBidirectionalConfiguration requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional = null;
            
             // populate Bidirectional
            var requestConfiguration_configuration_Slack_configuration_Slack_BidirectionalIsNull = true;
            requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional = new Amazon.DevOpsAgent.Model.SlackBidirectionalConfiguration();
            System.Boolean? requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_Enabled = null;
            if (cmdletContext.Configuration_Slack_Bidirectional_Enabled != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_Enabled = cmdletContext.Configuration_Slack_Bidirectional_Enabled.Value;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_Enabled != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional.Enabled = requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_Enabled.Value;
                requestConfiguration_configuration_Slack_configuration_Slack_BidirectionalIsNull = false;
            }
            System.String requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_RoleArn = null;
            if (cmdletContext.Configuration_Slack_Bidirectional_RoleArn != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_RoleArn = cmdletContext.Configuration_Slack_Bidirectional_RoleArn;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_RoleArn != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional.RoleArn = requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional_configuration_Slack_Bidirectional_RoleArn;
                requestConfiguration_configuration_Slack_configuration_Slack_BidirectionalIsNull = false;
            }
             // determine if requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional should be set to null
            if (requestConfiguration_configuration_Slack_configuration_Slack_BidirectionalIsNull)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional = null;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional != null)
            {
                requestConfiguration_configuration_Slack.Bidirectional = requestConfiguration_configuration_Slack_configuration_Slack_Bidirectional;
                requestConfiguration_configuration_SlackIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SlackTransmissionTarget requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget = null;
            
             // populate TransmissionTarget
            var requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTargetIsNull = true;
            requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget = new Amazon.DevOpsAgent.Model.SlackTransmissionTarget();
            Amazon.DevOpsAgent.Model.SlackChannel requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget = null;
            
             // populate OpsOncallTarget
            var requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTargetIsNull = true;
            requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget = new Amazon.DevOpsAgent.Model.SlackChannel();
            System.String requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId = null;
            if (cmdletContext.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId = cmdletContext.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget.ChannelId = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId;
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTargetIsNull = false;
            }
            System.String requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName = null;
            if (cmdletContext.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName = cmdletContext.Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget.ChannelName = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName;
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTargetIsNull = false;
            }
             // determine if requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget should be set to null
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTargetIsNull)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget = null;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget.OpsOncallTarget = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsOncallTarget;
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTargetIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SlackChannel requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget = null;
            
             // populate OpsSRETarget
            var requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETargetIsNull = true;
            requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget = new Amazon.DevOpsAgent.Model.SlackChannel();
            System.String requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId = null;
            if (cmdletContext.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId = cmdletContext.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget.ChannelId = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId;
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETargetIsNull = false;
            }
            System.String requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName = null;
            if (cmdletContext.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName = cmdletContext.Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget.ChannelName = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget_configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName;
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETargetIsNull = false;
            }
             // determine if requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget should be set to null
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETargetIsNull)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget = null;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget != null)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget.OpsSRETarget = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget_configuration_Slack_TransmissionTarget_OpsSRETarget;
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTargetIsNull = false;
            }
             // determine if requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget should be set to null
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTargetIsNull)
            {
                requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget = null;
            }
            if (requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget != null)
            {
                requestConfiguration_configuration_Slack.TransmissionTarget = requestConfiguration_configuration_Slack_configuration_Slack_TransmissionTarget;
                requestConfiguration_configuration_SlackIsNull = false;
            }
             // determine if requestConfiguration_configuration_Slack should be set to null
            if (requestConfiguration_configuration_SlackIsNull)
            {
                requestConfiguration_configuration_Slack = null;
            }
            if (requestConfiguration_configuration_Slack != null)
            {
                request.Configuration.Slack = requestConfiguration_configuration_Slack;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.GitLabConfiguration requestConfiguration_configuration_Gitlab = null;
            
             // populate Gitlab
            var requestConfiguration_configuration_GitlabIsNull = true;
            requestConfiguration_configuration_Gitlab = new Amazon.DevOpsAgent.Model.GitLabConfiguration();
            System.String requestConfiguration_configuration_Gitlab_configuration_Gitlab_InstanceIdentifier = null;
            if (cmdletContext.Configuration_Gitlab_InstanceIdentifier != null)
            {
                requestConfiguration_configuration_Gitlab_configuration_Gitlab_InstanceIdentifier = cmdletContext.Configuration_Gitlab_InstanceIdentifier;
            }
            if (requestConfiguration_configuration_Gitlab_configuration_Gitlab_InstanceIdentifier != null)
            {
                requestConfiguration_configuration_Gitlab.InstanceIdentifier = requestConfiguration_configuration_Gitlab_configuration_Gitlab_InstanceIdentifier;
                requestConfiguration_configuration_GitlabIsNull = false;
            }
            System.String requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectId = null;
            if (cmdletContext.Configuration_Gitlab_ProjectId != null)
            {
                requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectId = cmdletContext.Configuration_Gitlab_ProjectId;
            }
            if (requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectId != null)
            {
                requestConfiguration_configuration_Gitlab.ProjectId = requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectId;
                requestConfiguration_configuration_GitlabIsNull = false;
            }
            System.String requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectPath = null;
            if (cmdletContext.Configuration_Gitlab_ProjectPath != null)
            {
                requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectPath = cmdletContext.Configuration_Gitlab_ProjectPath;
            }
            if (requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectPath != null)
            {
                requestConfiguration_configuration_Gitlab.ProjectPath = requestConfiguration_configuration_Gitlab_configuration_Gitlab_ProjectPath;
                requestConfiguration_configuration_GitlabIsNull = false;
            }
            System.String requestConfiguration_configuration_Gitlab_configuration_Gitlab_ReleaseManagementAssociationId = null;
            if (cmdletContext.Configuration_Gitlab_ReleaseManagementAssociationId != null)
            {
                requestConfiguration_configuration_Gitlab_configuration_Gitlab_ReleaseManagementAssociationId = cmdletContext.Configuration_Gitlab_ReleaseManagementAssociationId;
            }
            if (requestConfiguration_configuration_Gitlab_configuration_Gitlab_ReleaseManagementAssociationId != null)
            {
                requestConfiguration_configuration_Gitlab.ReleaseManagementAssociationId = requestConfiguration_configuration_Gitlab_configuration_Gitlab_ReleaseManagementAssociationId;
                requestConfiguration_configuration_GitlabIsNull = false;
            }
            System.String requestConfiguration_configuration_Gitlab_configuration_Gitlab_RuntimeRoleArn = null;
            if (cmdletContext.Configuration_Gitlab_RuntimeRoleArn != null)
            {
                requestConfiguration_configuration_Gitlab_configuration_Gitlab_RuntimeRoleArn = cmdletContext.Configuration_Gitlab_RuntimeRoleArn;
            }
            if (requestConfiguration_configuration_Gitlab_configuration_Gitlab_RuntimeRoleArn != null)
            {
                requestConfiguration_configuration_Gitlab.RuntimeRoleArn = requestConfiguration_configuration_Gitlab_configuration_Gitlab_RuntimeRoleArn;
                requestConfiguration_configuration_GitlabIsNull = false;
            }
             // determine if requestConfiguration_configuration_Gitlab should be set to null
            if (requestConfiguration_configuration_GitlabIsNull)
            {
                requestConfiguration_configuration_Gitlab = null;
            }
            if (requestConfiguration_configuration_Gitlab != null)
            {
                request.Configuration.Gitlab = requestConfiguration_configuration_Gitlab;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.AWSConfiguration requestConfiguration_configuration_Aws = null;
            
             // populate Aws
            var requestConfiguration_configuration_AwsIsNull = true;
            requestConfiguration_configuration_Aws = new Amazon.DevOpsAgent.Model.AWSConfiguration();
            System.String requestConfiguration_configuration_Aws_configuration_Aws_AccountId = null;
            if (cmdletContext.Configuration_Aws_AccountId != null)
            {
                requestConfiguration_configuration_Aws_configuration_Aws_AccountId = cmdletContext.Configuration_Aws_AccountId;
            }
            if (requestConfiguration_configuration_Aws_configuration_Aws_AccountId != null)
            {
                requestConfiguration_configuration_Aws.AccountId = requestConfiguration_configuration_Aws_configuration_Aws_AccountId;
                requestConfiguration_configuration_AwsIsNull = false;
            }
            Amazon.DevOpsAgent.MonitorAccountType requestConfiguration_configuration_Aws_configuration_Aws_AccountType = null;
            if (cmdletContext.Configuration_Aws_AccountType != null)
            {
                requestConfiguration_configuration_Aws_configuration_Aws_AccountType = cmdletContext.Configuration_Aws_AccountType;
            }
            if (requestConfiguration_configuration_Aws_configuration_Aws_AccountType != null)
            {
                requestConfiguration_configuration_Aws.AccountType = requestConfiguration_configuration_Aws_configuration_Aws_AccountType;
                requestConfiguration_configuration_AwsIsNull = false;
            }
            System.String requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArn = null;
            if (cmdletContext.Configuration_Aws_AgentElevatedRoleArn != null)
            {
                requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArn = cmdletContext.Configuration_Aws_AgentElevatedRoleArn;
            }
            if (requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArn != null)
            {
                requestConfiguration_configuration_Aws.AgentElevatedRoleArn = requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArn;
                requestConfiguration_configuration_AwsIsNull = false;
            }
            Amazon.DevOpsAgent.ValidationStatus requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArnStatus = null;
            if (cmdletContext.Configuration_Aws_AgentElevatedRoleArnStatus != null)
            {
                requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArnStatus = cmdletContext.Configuration_Aws_AgentElevatedRoleArnStatus;
            }
            if (requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArnStatus != null)
            {
                requestConfiguration_configuration_Aws.AgentElevatedRoleArnStatus = requestConfiguration_configuration_Aws_configuration_Aws_AgentElevatedRoleArnStatus;
                requestConfiguration_configuration_AwsIsNull = false;
            }
            System.String requestConfiguration_configuration_Aws_configuration_Aws_AssumableRoleArn = null;
            if (cmdletContext.Configuration_Aws_AssumableRoleArn != null)
            {
                requestConfiguration_configuration_Aws_configuration_Aws_AssumableRoleArn = cmdletContext.Configuration_Aws_AssumableRoleArn;
            }
            if (requestConfiguration_configuration_Aws_configuration_Aws_AssumableRoleArn != null)
            {
                requestConfiguration_configuration_Aws.AssumableRoleArn = requestConfiguration_configuration_Aws_configuration_Aws_AssumableRoleArn;
                requestConfiguration_configuration_AwsIsNull = false;
            }
            System.String requestConfiguration_configuration_Aws_configuration_Aws_ServiceManagementRoleArn = null;
            if (cmdletContext.Configuration_Aws_ServiceManagementRoleArn != null)
            {
                requestConfiguration_configuration_Aws_configuration_Aws_ServiceManagementRoleArn = cmdletContext.Configuration_Aws_ServiceManagementRoleArn;
            }
            if (requestConfiguration_configuration_Aws_configuration_Aws_ServiceManagementRoleArn != null)
            {
                requestConfiguration_configuration_Aws.ServiceManagementRoleArn = requestConfiguration_configuration_Aws_configuration_Aws_ServiceManagementRoleArn;
                requestConfiguration_configuration_AwsIsNull = false;
            }
             // determine if requestConfiguration_configuration_Aws should be set to null
            if (requestConfiguration_configuration_AwsIsNull)
            {
                requestConfiguration_configuration_Aws = null;
            }
            if (requestConfiguration_configuration_Aws != null)
            {
                request.Configuration.Aws = requestConfiguration_configuration_Aws;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.SourceAwsConfiguration requestConfiguration_configuration_SourceAws = null;
            
             // populate SourceAws
            var requestConfiguration_configuration_SourceAwsIsNull = true;
            requestConfiguration_configuration_SourceAws = new Amazon.DevOpsAgent.Model.SourceAwsConfiguration();
            System.String requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountId = null;
            if (cmdletContext.Configuration_SourceAws_AccountId != null)
            {
                requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountId = cmdletContext.Configuration_SourceAws_AccountId;
            }
            if (requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountId != null)
            {
                requestConfiguration_configuration_SourceAws.AccountId = requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountId;
                requestConfiguration_configuration_SourceAwsIsNull = false;
            }
            Amazon.DevOpsAgent.SourceAccountType requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountType = null;
            if (cmdletContext.Configuration_SourceAws_AccountType != null)
            {
                requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountType = cmdletContext.Configuration_SourceAws_AccountType;
            }
            if (requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountType != null)
            {
                requestConfiguration_configuration_SourceAws.AccountType = requestConfiguration_configuration_SourceAws_configuration_SourceAws_AccountType;
                requestConfiguration_configuration_SourceAwsIsNull = false;
            }
            System.String requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArn = null;
            if (cmdletContext.Configuration_SourceAws_AgentElevatedRoleArn != null)
            {
                requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArn = cmdletContext.Configuration_SourceAws_AgentElevatedRoleArn;
            }
            if (requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArn != null)
            {
                requestConfiguration_configuration_SourceAws.AgentElevatedRoleArn = requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArn;
                requestConfiguration_configuration_SourceAwsIsNull = false;
            }
            Amazon.DevOpsAgent.ValidationStatus requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArnStatus = null;
            if (cmdletContext.Configuration_SourceAws_AgentElevatedRoleArnStatus != null)
            {
                requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArnStatus = cmdletContext.Configuration_SourceAws_AgentElevatedRoleArnStatus;
            }
            if (requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArnStatus != null)
            {
                requestConfiguration_configuration_SourceAws.AgentElevatedRoleArnStatus = requestConfiguration_configuration_SourceAws_configuration_SourceAws_AgentElevatedRoleArnStatus;
                requestConfiguration_configuration_SourceAwsIsNull = false;
            }
            System.String requestConfiguration_configuration_SourceAws_configuration_SourceAws_AssumableRoleArn = null;
            if (cmdletContext.Configuration_SourceAws_AssumableRoleArn != null)
            {
                requestConfiguration_configuration_SourceAws_configuration_SourceAws_AssumableRoleArn = cmdletContext.Configuration_SourceAws_AssumableRoleArn;
            }
            if (requestConfiguration_configuration_SourceAws_configuration_SourceAws_AssumableRoleArn != null)
            {
                requestConfiguration_configuration_SourceAws.AssumableRoleArn = requestConfiguration_configuration_SourceAws_configuration_SourceAws_AssumableRoleArn;
                requestConfiguration_configuration_SourceAwsIsNull = false;
            }
            System.String requestConfiguration_configuration_SourceAws_configuration_SourceAws_ExternalId = null;
            if (cmdletContext.Configuration_SourceAws_ExternalId != null)
            {
                requestConfiguration_configuration_SourceAws_configuration_SourceAws_ExternalId = cmdletContext.Configuration_SourceAws_ExternalId;
            }
            if (requestConfiguration_configuration_SourceAws_configuration_SourceAws_ExternalId != null)
            {
                requestConfiguration_configuration_SourceAws.ExternalId = requestConfiguration_configuration_SourceAws_configuration_SourceAws_ExternalId;
                requestConfiguration_configuration_SourceAwsIsNull = false;
            }
             // determine if requestConfiguration_configuration_SourceAws should be set to null
            if (requestConfiguration_configuration_SourceAwsIsNull)
            {
                requestConfiguration_configuration_SourceAws = null;
            }
            if (requestConfiguration_configuration_SourceAws != null)
            {
                request.Configuration.SourceAws = requestConfiguration_configuration_SourceAws;
                requestConfigurationIsNull = false;
            }
            Amazon.DevOpsAgent.Model.GitHubConfiguration requestConfiguration_configuration_Github = null;
            
             // populate Github
            var requestConfiguration_configuration_GithubIsNull = true;
            requestConfiguration_configuration_Github = new Amazon.DevOpsAgent.Model.GitHubConfiguration();
            System.String requestConfiguration_configuration_Github_configuration_Github_InstanceIdentifier = null;
            if (cmdletContext.Configuration_Github_InstanceIdentifier != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_InstanceIdentifier = cmdletContext.Configuration_Github_InstanceIdentifier;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_InstanceIdentifier != null)
            {
                requestConfiguration_configuration_Github.InstanceIdentifier = requestConfiguration_configuration_Github_configuration_Github_InstanceIdentifier;
                requestConfiguration_configuration_GithubIsNull = false;
            }
            System.String requestConfiguration_configuration_Github_configuration_Github_Owner = null;
            if (cmdletContext.Configuration_Github_Owner != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_Owner = cmdletContext.Configuration_Github_Owner;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_Owner != null)
            {
                requestConfiguration_configuration_Github.Owner = requestConfiguration_configuration_Github_configuration_Github_Owner;
                requestConfiguration_configuration_GithubIsNull = false;
            }
            Amazon.DevOpsAgent.GithubRepoOwnerType requestConfiguration_configuration_Github_configuration_Github_OwnerType = null;
            if (cmdletContext.Configuration_Github_OwnerType != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_OwnerType = cmdletContext.Configuration_Github_OwnerType;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_OwnerType != null)
            {
                requestConfiguration_configuration_Github.OwnerType = requestConfiguration_configuration_Github_configuration_Github_OwnerType;
                requestConfiguration_configuration_GithubIsNull = false;
            }
            System.String requestConfiguration_configuration_Github_configuration_Github_ReleaseManagementAssociationId = null;
            if (cmdletContext.Configuration_Github_ReleaseManagementAssociationId != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_ReleaseManagementAssociationId = cmdletContext.Configuration_Github_ReleaseManagementAssociationId;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_ReleaseManagementAssociationId != null)
            {
                requestConfiguration_configuration_Github.ReleaseManagementAssociationId = requestConfiguration_configuration_Github_configuration_Github_ReleaseManagementAssociationId;
                requestConfiguration_configuration_GithubIsNull = false;
            }
            System.String requestConfiguration_configuration_Github_configuration_Github_RepoId = null;
            if (cmdletContext.Configuration_Github_RepoId != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_RepoId = cmdletContext.Configuration_Github_RepoId;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_RepoId != null)
            {
                requestConfiguration_configuration_Github.RepoId = requestConfiguration_configuration_Github_configuration_Github_RepoId;
                requestConfiguration_configuration_GithubIsNull = false;
            }
            System.String requestConfiguration_configuration_Github_configuration_Github_RepoName = null;
            if (cmdletContext.Configuration_Github_RepoName != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_RepoName = cmdletContext.Configuration_Github_RepoName;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_RepoName != null)
            {
                requestConfiguration_configuration_Github.RepoName = requestConfiguration_configuration_Github_configuration_Github_RepoName;
                requestConfiguration_configuration_GithubIsNull = false;
            }
            System.String requestConfiguration_configuration_Github_configuration_Github_RuntimeRoleArn = null;
            if (cmdletContext.Configuration_Github_RuntimeRoleArn != null)
            {
                requestConfiguration_configuration_Github_configuration_Github_RuntimeRoleArn = cmdletContext.Configuration_Github_RuntimeRoleArn;
            }
            if (requestConfiguration_configuration_Github_configuration_Github_RuntimeRoleArn != null)
            {
                requestConfiguration_configuration_Github.RuntimeRoleArn = requestConfiguration_configuration_Github_configuration_Github_RuntimeRoleArn;
                requestConfiguration_configuration_GithubIsNull = false;
            }
             // determine if requestConfiguration_configuration_Github should be set to null
            if (requestConfiguration_configuration_GithubIsNull)
            {
                requestConfiguration_configuration_Github = null;
            }
            if (requestConfiguration_configuration_Github != null)
            {
                request.Configuration.Github = requestConfiguration_configuration_Github;
                requestConfigurationIsNull = false;
            }
             // determine if request.Configuration should be set to null
            if (requestConfigurationIsNull)
            {
                request.Configuration = null;
            }
            
             // populate NotificationPolicy
            var requestNotificationPolicyIsNull = true;
            request.NotificationPolicy = new Amazon.DevOpsAgent.Model.NotificationPolicy();
            Amazon.DevOpsAgent.NotificationDeliveryStatus requestNotificationPolicy_notificationPolicy_Delivery = null;
            if (cmdletContext.NotificationPolicy_Delivery != null)
            {
                requestNotificationPolicy_notificationPolicy_Delivery = cmdletContext.NotificationPolicy_Delivery;
            }
            if (requestNotificationPolicy_notificationPolicy_Delivery != null)
            {
                request.NotificationPolicy.Delivery = requestNotificationPolicy_notificationPolicy_Delivery;
                requestNotificationPolicyIsNull = false;
            }
            Amazon.DevOpsAgent.Model.NotificationFilter requestNotificationPolicy_notificationPolicy_Filter = null;
            
             // populate Filter
            var requestNotificationPolicy_notificationPolicy_FilterIsNull = true;
            requestNotificationPolicy_notificationPolicy_Filter = new Amazon.DevOpsAgent.Model.NotificationFilter();
            List<System.String> requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_ExcludedTriageOutcome = null;
            if (cmdletContext.NotificationPolicy_Filter_ExcludedTriageOutcome != null)
            {
                requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_ExcludedTriageOutcome = cmdletContext.NotificationPolicy_Filter_ExcludedTriageOutcome;
            }
            if (requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_ExcludedTriageOutcome != null)
            {
                requestNotificationPolicy_notificationPolicy_Filter.ExcludedTriageOutcomes = requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_ExcludedTriageOutcome;
                requestNotificationPolicy_notificationPolicy_FilterIsNull = false;
            }
            List<System.String> requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_Priority = null;
            if (cmdletContext.NotificationPolicy_Filter_Priority != null)
            {
                requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_Priority = cmdletContext.NotificationPolicy_Filter_Priority;
            }
            if (requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_Priority != null)
            {
                requestNotificationPolicy_notificationPolicy_Filter.Priorities = requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_Priority;
                requestNotificationPolicy_notificationPolicy_FilterIsNull = false;
            }
            List<System.String> requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_SourceAssociationId = null;
            if (cmdletContext.NotificationPolicy_Filter_SourceAssociationId != null)
            {
                requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_SourceAssociationId = cmdletContext.NotificationPolicy_Filter_SourceAssociationId;
            }
            if (requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_SourceAssociationId != null)
            {
                requestNotificationPolicy_notificationPolicy_Filter.SourceAssociationIds = requestNotificationPolicy_notificationPolicy_Filter_notificationPolicy_Filter_SourceAssociationId;
                requestNotificationPolicy_notificationPolicy_FilterIsNull = false;
            }
             // determine if requestNotificationPolicy_notificationPolicy_Filter should be set to null
            if (requestNotificationPolicy_notificationPolicy_FilterIsNull)
            {
                requestNotificationPolicy_notificationPolicy_Filter = null;
            }
            if (requestNotificationPolicy_notificationPolicy_Filter != null)
            {
                request.NotificationPolicy.Filter = requestNotificationPolicy_notificationPolicy_Filter;
                requestNotificationPolicyIsNull = false;
            }
             // determine if request.NotificationPolicy should be set to null
            if (requestNotificationPolicyIsNull)
            {
                request.NotificationPolicy = null;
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
        
        private Amazon.DevOpsAgent.Model.UpdateAssociationResponse CallAWSServiceOperation(IAmazonDevOpsAgent client, Amazon.DevOpsAgent.Model.UpdateAssociationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS DevOps Agent Service", "UpdateAssociation");
            try
            {
                return client.UpdateAssociationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AgentSpaceId { get; set; }
            public System.String AssociationId { get; set; }
            public Dictionary<System.String, Amazon.DevOpsAgent.Model.CapabilityConfiguration> Capability { get; set; }
            public Amazon.DevOpsAgent.AgentSpaceRelationshipType Configuration_Agentspace_RelationshipType { get; set; }
            public System.String Configuration_Agentspace_TargetAgentSpaceArn { get; set; }
            public System.String Configuration_Agentspace_TargetAgentSpaceDescription { get; set; }
            public System.String Configuration_Agentspace_TargetAgentSpaceName { get; set; }
            public System.String Configuration_Aws_AccountId { get; set; }
            public Amazon.DevOpsAgent.MonitorAccountType Configuration_Aws_AccountType { get; set; }
            public System.String Configuration_Aws_AgentElevatedRoleArn { get; set; }
            public Amazon.DevOpsAgent.ValidationStatus Configuration_Aws_AgentElevatedRoleArnStatus { get; set; }
            public System.String Configuration_Aws_AssumableRoleArn { get; set; }
            public System.String Configuration_Aws_ServiceManagementRoleArn { get; set; }
            public System.String Configuration_Azure_SubscriptionId { get; set; }
            public System.String Configuration_Azuredevops_OrganizationName { get; set; }
            public System.String Configuration_Azuredevops_ProjectId { get; set; }
            public System.String Configuration_Azuredevops_ProjectName { get; set; }
            public System.String Configuration_Dynatrace_EnvId { get; set; }
            public List<System.String> Configuration_Dynatrace_Resource { get; set; }
            public Amazon.DevOpsAgent.Model.EventChannelConfiguration Configuration_EventChannel { get; set; }
            public System.String Configuration_Github_InstanceIdentifier { get; set; }
            public System.String Configuration_Github_Owner { get; set; }
            public Amazon.DevOpsAgent.GithubRepoOwnerType Configuration_Github_OwnerType { get; set; }
            public System.String Configuration_Github_ReleaseManagementAssociationId { get; set; }
            public System.String Configuration_Github_RepoId { get; set; }
            public System.String Configuration_Github_RepoName { get; set; }
            [System.ObsoleteAttribute]
            public System.String Configuration_Github_RuntimeRoleArn { get; set; }
            public System.String Configuration_Gitlab_InstanceIdentifier { get; set; }
            public System.String Configuration_Gitlab_ProjectId { get; set; }
            public System.String Configuration_Gitlab_ProjectPath { get; set; }
            public System.String Configuration_Gitlab_ReleaseManagementAssociationId { get; set; }
            [System.ObsoleteAttribute]
            public System.String Configuration_Gitlab_RuntimeRoleArn { get; set; }
            public List<Amazon.DevOpsAgent.Model.MCPToolDetail> Configuration_Mcpserver_ToolDetail { get; set; }
            public List<System.String> Configuration_Mcpserver_Tool { get; set; }
            public List<Amazon.DevOpsAgent.Model.MCPToolDetail> Configuration_Mcpserverdatadog_EnabledElevatedTool { get; set; }
            public List<Amazon.DevOpsAgent.Model.MCPToolDetail> Configuration_Mcpservergrafana_EnabledElevatedTool { get; set; }
            public System.String Configuration_Mcpservergrafana_Endpoint { get; set; }
            public System.String Configuration_Mcpservergrafana_OrganizationId { get; set; }
            public List<System.String> Configuration_Mcpservergrafana_Tool { get; set; }
            public System.String Configuration_Mcpservernewrelic_AccountId { get; set; }
            public System.String Configuration_Mcpservernewrelic_Endpoint { get; set; }
            public List<Amazon.DevOpsAgent.Model.MCPToolDetail> Configuration_Mcpserversigv4_ToolDetail { get; set; }
            public List<System.String> Configuration_Mcpserversigv4_Tool { get; set; }
            public Amazon.DevOpsAgent.Model.MCPServerSplunkConfiguration Configuration_Mcpserversplunk { get; set; }
            public System.Boolean? Configuration_Msteams_Bidirectional_Enabled { get; set; }
            public System.String Configuration_Msteams_Bidirectional_RoleArn { get; set; }
            public System.String Configuration_Msteams_TeamId { get; set; }
            public System.String Configuration_Msteams_TeamName { get; set; }
            public System.String Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId { get; set; }
            public System.String Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName { get; set; }
            public System.String Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId { get; set; }
            public System.String Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName { get; set; }
            public System.String Configuration_Pagerduty_CustomerEmail { get; set; }
            public List<System.String> Configuration_Pagerduty_Service { get; set; }
            public System.String Configuration_ReleaseManagement_Name { get; set; }
            public System.String Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName { get; set; }
            public System.String Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn { get; set; }
            public Amazon.DevOpsAgent.Model.RemoteAgentConfiguration Configuration_Remoteagent { get; set; }
            public Amazon.DevOpsAgent.Model.RemoteAgentSigV4Configuration Configuration_Remoteagentsigv4 { get; set; }
            public List<System.String> Configuration_Servicenow_AuthScope { get; set; }
            public System.String Configuration_Servicenow_InstanceId { get; set; }
            public System.Boolean? Configuration_Slack_Bidirectional_Enabled { get; set; }
            public System.String Configuration_Slack_Bidirectional_RoleArn { get; set; }
            public System.String Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelId { get; set; }
            public System.String Configuration_Slack_TransmissionTarget_OpsOncallTarget_ChannelName { get; set; }
            public System.String Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelId { get; set; }
            public System.String Configuration_Slack_TransmissionTarget_OpsSRETarget_ChannelName { get; set; }
            public System.String Configuration_Slack_WorkspaceId { get; set; }
            public System.String Configuration_Slack_WorkspaceName { get; set; }
            public System.String Configuration_SourceAws_AccountId { get; set; }
            public Amazon.DevOpsAgent.SourceAccountType Configuration_SourceAws_AccountType { get; set; }
            public System.String Configuration_SourceAws_AgentElevatedRoleArn { get; set; }
            public Amazon.DevOpsAgent.ValidationStatus Configuration_SourceAws_AgentElevatedRoleArnStatus { get; set; }
            public System.String Configuration_SourceAws_AssumableRoleArn { get; set; }
            public System.String Configuration_SourceAws_ExternalId { get; set; }
            public Amazon.DevOpsAgent.SourceAccountType Configuration_SourceAwsOrg_AccountType { get; set; }
            public System.Int32? Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount { get; set; }
            public List<Amazon.DevOpsAgent.Model.OrgSourceIssue> Configuration_SourceAwsOrg_DeploymentState_Issue { get; set; }
            public System.DateTime? Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt { get; set; }
            public List<System.String> Configuration_SourceAwsOrg_OrganizationalUnit_AccountId { get; set; }
            public System.String Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId { get; set; }
            public Amazon.DevOpsAgent.NotificationDeliveryStatus NotificationPolicy_Delivery { get; set; }
            public List<System.String> NotificationPolicy_Filter_ExcludedTriageOutcome { get; set; }
            public List<System.String> NotificationPolicy_Filter_Priority { get; set; }
            public List<System.String> NotificationPolicy_Filter_SourceAssociationId { get; set; }
            public System.Func<Amazon.DevOpsAgent.Model.UpdateAssociationResponse, UpdateDOPSAssociationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
