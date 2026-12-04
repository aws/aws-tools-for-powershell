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
using Amazon.QuickSight;
using Amazon.QuickSight.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.QS
{
    /// <summary>
    /// Creates a custom permissions profile.
    /// </summary>
    [Cmdlet("New", "QSCustomPermission", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Amazon QuickSight CreateCustomPermissions API operation.", Operation = new[] {"CreateCustomPermissions"}, SelectReturnType = typeof(Amazon.QuickSight.Model.CreateCustomPermissionsResponse))]
    [AWSCmdletOutput("System.String or Amazon.QuickSight.Model.CreateCustomPermissionsResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.QuickSight.Model.CreateCustomPermissionsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewQSCustomPermissionCmdlet : AmazonQuickSightClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Capabilities_AccessAppsNativeDataStore
        /// <summary>
        /// <para>
        /// <para>The ability to access the native data store for new and existing apps.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AccessAppsNativeDataStore { get; set; }
        #endregion
        
        #region Parameter Capabilities_ACPAgent
        /// <summary>
        /// <para>
        /// <para>The ability to use coding agents.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ACPAgents")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ACPAgent { get; set; }
        #endregion
        
        #region Parameter Capabilities_Action
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions in external services through Action connectors. Actions
        /// allow users to interact with third-party systems.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Action { get; set; }
        #endregion
        
        #region Parameter Capabilities_AddOrRunAnomalyDetectionForAnalyses
        /// <summary>
        /// <para>
        /// <para>The ability to add or run anomaly detection.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AddOrRunAnomalyDetectionForAnalyses { get; set; }
        #endregion
        
        #region Parameter Capabilities_AdobeAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Adobe Marketing Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AdobeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AdobeAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Adobe Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AdobeAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_AirtableAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Airtable connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AirtableAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AmazonBedrockARSAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Bedrock Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AmazonBedrockARSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AmazonBedrockFSAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Bedrock Runtime connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AmazonBedrockFSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AmazonBedrockKRSAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Bedrock Data Automation Runtime connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AmazonBedrockKRSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AmazonSellingPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Amazon Selling Partner connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AmazonSellingPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AmazonSThreeAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Amazon S3 connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AmazonSThreeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AmplitudeAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Amplitude connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AmplitudeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_Analysis
        /// <summary>
        /// <para>
        /// <para>The ability to perform analysis-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Analysis { get; set; }
        #endregion
        
        #region Parameter Capabilities_ApproveFlowShareRequest
        /// <summary>
        /// <para>
        /// <para>The ability to review and approve sharing requests of Flows.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ApproveFlowShareRequests")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ApproveFlowShareRequest { get; set; }
        #endregion
        
        #region Parameter Capabilities_App
        /// <summary>
        /// <para>
        /// <para>The ability to perform apps-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_Apps")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_App { get; set; }
        #endregion
        
        #region Parameter Capabilities_AsanaAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Asana connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AsanaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_AthenaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon Athena data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AthenaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_AuroraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon Aurora data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AuroraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_Automate
        /// <summary>
        /// <para>
        /// <para>The ability to perform automate-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Automate { get; set; }
        #endregion
        
        #region Parameter AwsAccountId
        /// <summary>
        /// <para>
        /// <para>The ID of the Amazon Web Services account that you want to create the custom permissions
        /// profile in.</para>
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
        public System.String AwsAccountId { get; set; }
        #endregion
        
        #region Parameter Capabilities_AWSEventsCentralAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using AWS Events Central connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_AWSEventsCentralAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_BambooHRAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using BambooHR connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BambooHRAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_BedrockManagedKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BedrockManagedKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_BeeAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Bee connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BeeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_BoxAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Box Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BoxAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_BoxKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BoxKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_Briefing
        /// <summary>
        /// <para>
        /// <para>The ability to use briefings.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Briefing { get; set; }
        #endregion
        
        #region Parameter Capabilities_BrowserAutomation
        /// <summary>
        /// <para>
        /// <para>The ability to automate browser actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BrowserAutomation { get; set; }
        #endregion
        
        #region Parameter Capabilities_BuildCalculatedFieldWithQ
        /// <summary>
        /// <para>
        /// <para>The ability to Build Calculation with AI</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_BuildCalculatedFieldWithQ { get; set; }
        #endregion
        
        #region Parameter Capabilities_CanvaAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Canva Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CanvaAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ChatAgent
        /// <summary>
        /// <para>
        /// <para>The ability to perform chat-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ChatAgent { get; set; }
        #endregion
        
        #region Parameter Capabilities_ChatNotification
        /// <summary>
        /// <para>
        /// <para>The ability to receive chat notifications.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ChatNotifications")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ChatNotification { get; set; }
        #endregion
        
        #region Parameter Capabilities_CiscoWebexMeetingsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Cisco Webex Meetings connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CiscoWebexMeetingsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CiscoWebexVidcastAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Cisco Webex Video Messaging Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CiscoWebexVidcastAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ClioAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Clio connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ClioAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CodeExecution
        /// <summary>
        /// <para>
        /// <para>The ability to execute code locally.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CodeExecution { get; set; }
        #endregion
        
        #region Parameter Capabilities_ComprehendAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Comprehend connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ComprehendAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ComprehendMedicalAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Comprehend Medical connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ComprehendMedicalAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ConfluenceAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Atlassian Confluence Cloud connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ConfluenceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ConfluenceKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ConfluenceKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAdobeAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Adobe Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAdobeAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAdobeAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Adobe Marketing Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAdobeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAirtableAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Airtable actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAirtableAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAmazonBedrockARSAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Bedrock Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonBedrockARSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAmazonBedrockFSAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Bedrock Runtime actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonBedrockFSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAmazonBedrockKRSAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Bedrock Data Automation Runtime actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonBedrockKRSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAmazonSellingPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Amazon Selling Partner actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonSellingPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAmazonSThreeAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Amazon S3 actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonSThreeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAmplitudeAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Amplitude actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmplitudeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateApp
        /// <summary>
        /// <para>
        /// <para>The ability to create or update apps.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateAndUpdateApps")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateApp { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAsanaAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Asana actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAsanaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateAWSEventsCentralAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update AWS Events Central actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAWSEventsCentralAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateBambooHRAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update BambooHR actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBambooHRAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateBeeAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Bee actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBeeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateBoxAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Box Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBoxAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateBoxKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBoxKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateBrandKit
        /// <summary>
        /// <para>
        /// <para>The ability to create and update brand kits.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBrandKit { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateCanvaAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Canva Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateCanvaAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateCiscoWebexMeetingsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Cisco Webex Meetings actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateCiscoWebexMeetingsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateCiscoWebexVidcastAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Cisco Webex Video Messaging Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateCiscoWebexVidcastAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateClioAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Clio actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateClioAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateComprehendAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Comprehend actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateComprehendAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateComprehendMedicalAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Comprehend Medical actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateComprehendMedicalAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateConfluenceAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Atlassian Confluence Cloud actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateConfluenceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateConfluenceKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateConfluenceKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateDashboardEmailReport
        /// <summary>
        /// <para>
        /// <para>The ability to create and update email reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateAndUpdateDashboardEmailReports")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDashboardEmailReport { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateDataset
        /// <summary>
        /// <para>
        /// <para>The ability to create and update datasets.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateAndUpdateDatasets")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDataset { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create and update data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateAndUpdateDataSources")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateDocusignAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Docusign actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDocusignAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateDropboxAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Dropbox actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDropboxAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateDunAndBradstreetAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Dun and Bradstreet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDunAndBradstreetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateEpiqAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Epiq AI actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateEpiqAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateFactSetAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update FactSet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateFactSetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateFigmaAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Figma actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateFigmaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGenericHTTPAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update REST API connection actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGenericHTTPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGithubAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update GitHub actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGithubAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGmailAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Gmail actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGmailAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGongAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Gong actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGongAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleAnalyticsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Analytics actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleAnalyticsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleCalendarAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Calendar actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleCalendarAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleChatAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Chat actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleChatAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleDocsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Docs actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleDocsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Drive actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleMeetAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Meet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleMeetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleSheetsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Sheets actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleSheetsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateGoogleSlidesAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Google Slides actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleSlidesAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateHarveyLegalAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Harvey Legal AI actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHarveyLegalAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateHGInsightsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update HG Insights Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHGInsightsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateHubspotAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Hubspot actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHubspotAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateHuggingFaceAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update HuggingFace actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHuggingFaceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateIDCKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateIDCKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Informatica Catalog Discovery actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateInformaticaDataExplorerAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Informatica Data Exploration Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateInformaticaDataExplorerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateIntercomAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Intercom actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateIntercomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateJiraAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Jira actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateJiraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateKnowledgeBases
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateKnowledgeBases { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateLegoraAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Legora actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateLegoraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateLinearAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Linear actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateLinearAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateLocalMCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update local Model Context Protocol (MCP) server configurations.
        /// Denying this capability does not by itself deny use of previously configured local
        /// MCP servers.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateLocalMCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateMCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Model Context Protocol actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateMetaAdsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Meta Ads actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMetaAdsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateMondayAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Monday actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMondayAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateMoodysAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Moody's GenAI Ready Data actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMoodysAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateMSExchangeAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Microsoft Outlook actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMSExchangeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateMSTeamsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Microsoft Teams actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMSTeamsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateNetDocumentsAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update NetDocuments actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateNetDocumentsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateNewRelicAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update New Relic actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateNewRelicAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateNotionAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Notion actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateNotionAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateOneDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Microsoft OneDrive actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOneDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateOneDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOneDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateOneNoteAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Microsoft OneNote actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOneNoteAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateOpenAPIAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update OpenAPI Specification actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOpenAPIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdatePagerDutyAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update PagerDuty Advance actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdatePagerDutyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdatePagerDutyAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update PagerDuty Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdatePagerDutyAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateQBusinessKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateQBusinessKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateQuickBooksAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update QuickBooks actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateQuickBooksAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateS3KnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateS3KnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSalesforceAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Salesforce actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSalesforceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSandPGlobalEnergyAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update S&amp;P Global Energy actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSandPGlobalEnergyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSandPGMIAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update S&amp;P Global Market Intelligence actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSandPGMIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSAPBillOfMaterialAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update SAP Bill of Materials actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPBillOfMaterialAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSAPBusinessPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update SAP Business Partner actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPBusinessPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSAPMaterialStockAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update SAP Material Stock actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPMaterialStockAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSAPPhysicalInventoryAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update SAP Physical Inventory actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPPhysicalInventoryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSAPProductMasterDataAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update SAP Product Master actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPProductMasterDataAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateServiceNowAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update ServiceNow actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateServiceNowAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSharePointAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Microsoft SharePoint Online actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSharePointAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSharePointKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSharePointKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateShopifyAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Shopify actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateShopifyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSlackAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Slack actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSlackAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSmartsheetAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Smartsheet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSmartsheetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateSnowFlakeAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Snowflake Cortex Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSnowFlakeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateTableauAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Tableau actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateTableauAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateTextractAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Textract actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateTextractAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateTheme
        /// <summary>
        /// <para>
        /// <para>The ability to export to Create and Update themes.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateAndUpdateThemes")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateTheme { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateThresholdAlert
        /// <summary>
        /// <para>
        /// <para>The ability to create and update threshold alerts.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateAndUpdateThresholdAlerts")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateThresholdAlert { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateVeriskAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Verisk Underwriting Intelligence actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateVeriskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateVisierAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Visier Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateVisierAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateWhatsAppAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update WhatsApp actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateWhatsAppAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateZapierAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Zapier Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZapierAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateZendeskAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Zendesk actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZendeskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateZoomAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update Zoom actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZoomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAndUpdateZoomInfoAction
        /// <summary>
        /// <para>
        /// <para>The ability to create and update ZoomInfo Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZoomInfoAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAthenaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon Athena data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAthenaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateAuroraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon Aurora data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateAuroraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateChatAgent
        /// <summary>
        /// <para>
        /// <para>The ability to create chat agents.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateChatAgents")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateChatAgent { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDashboardExecutiveSummaryWithQ
        /// <summary>
        /// <para>
        /// <para>The ability to Create Executive Summary</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDashboardExecutiveSummaryWithQ { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDatabricksDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Databricks data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDatabricksDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDb2DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Db2 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDb2DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDenodoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Denodo data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDenodoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDocumentDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon DocumentDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDocumentDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDremioDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Dremio data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDremioDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateDynamoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon DynamoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateDynamoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateExasolDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Exasol data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateExasolDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateFileDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create file data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateFileDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateGitHubDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create GitHub data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateGitHubDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateGoogleAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Google Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateGoogleAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateGoogleBigQueryDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Google BigQuery data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateGoogleBigQueryDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateGoogleSheetsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Google Sheets data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateGoogleSheetsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateImpalaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Impala data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateImpalaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateJiraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Jira data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateJiraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateMariaDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create MariaDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateMariaDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateMongoAtlasDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create MongoDB Atlas data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateMongoAtlasDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateMongoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create MongoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateMongoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateMySqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create MySQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateMySqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateOpenSearchDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon OpenSearch Service data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateOpenSearchDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateOracleDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Oracle data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateOracleDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreatePayPalDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create PayPal data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreatePayPalDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreatePostgreSqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create PostgreSQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreatePostgreSqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreatePrestoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Presto data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreatePrestoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateRadiantDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon QuickSight data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateRadiantDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateRdsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create auto-discovered Amazon RDS data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateRdsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateRedshiftAutoDiscoveredDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create auto-discovered Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateRedshiftAutoDiscoveredDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateRedshiftManualDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create manually configured Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateRedshiftManualDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateS3AnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon S3 Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateS3AnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateS3DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon S3 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateS3DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateS3TablesDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon S3 Tables data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateS3TablesDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSalesforceDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Salesforce data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSalesforceDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSapHanaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create SAP HANA data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSapHanaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateServiceNowDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create ServiceNow data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateServiceNowDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSharedFolder
        /// <summary>
        /// <para>
        /// <para>The ability to create shared folders.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateSharedFolders")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSharedFolder { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSnowflakeDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Snowflake data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSnowflakeDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSpace
        /// <summary>
        /// <para>
        /// <para>The ability to create spaces.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_CreateSpaces")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSpace { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSparkDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Spark data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSparkDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSPICEDataset
        /// <summary>
        /// <para>
        /// <para>The ability to create a SPICE dataset.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSPICEDataset { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSqlServerDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create SQL Server data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSqlServerDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateSquareDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Square data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateSquareDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateStarburstDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Starburst data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateStarburstDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateTeradataDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Teradata data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateTeradataDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateTimestreamDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Amazon Timestream data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateTimestreamDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateTrinoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Trino data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateTrinoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_CreateTwitterDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create Twitter data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_CreateTwitterDataSource { get; set; }
        #endregion
        
        #region Parameter CustomPermissionsName
        /// <summary>
        /// <para>
        /// <para>The name of the custom permissions profile that you want to create.</para>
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
        public System.String CustomPermissionsName { get; set; }
        #endregion
        
        #region Parameter Capabilities_Dashboard
        /// <summary>
        /// <para>
        /// <para>The ability to perform dashboard-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Dashboard { get; set; }
        #endregion
        
        #region Parameter Capabilities_DatabricksDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Databricks data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DatabricksDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_Db2DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Db2 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Db2DataSource { get; set; }
        #endregion
        
        #region Parameter Governance_DefaultCategoryEffect
        /// <summary>
        /// <para>
        /// <para>A map of <c>DefaultCategoryEffects</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Governance_DefaultCategoryEffects")]
        public System.Collections.Hashtable Governance_DefaultCategoryEffect { get; set; }
        #endregion
        
        #region Parameter Capabilities_DenodoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Denodo data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DenodoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_DocumentDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon DocumentDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DocumentDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_DocusignAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Docusign connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DocusignAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_DremioDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Dremio data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DremioDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_DropboxAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Dropbox connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DropboxAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_DunAndBradstreetAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Dun and Bradstreet connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DunAndBradstreetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_DynamoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon DynamoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_DynamoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_EditVisualWithQ
        /// <summary>
        /// <para>
        /// <para>The ability to Edit Visual with AI</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_EditVisualWithQ { get; set; }
        #endregion
        
        #region Parameter Capabilities_EngramBuilder
        /// <summary>
        /// <para>
        /// <para>The ability to build and manage engrams.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_EngramBuilder { get; set; }
        #endregion
        
        #region Parameter Capabilities_EpiqAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Epiq AI connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_EpiqAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExasolDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Exasol data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExasolDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExportToCsv
        /// <summary>
        /// <para>
        /// <para>The ability to export to CSV files from the UI.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExportToCsv { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExportToCsvInScheduledReport
        /// <summary>
        /// <para>
        /// <para>The ability to export to CSV files in scheduled email reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ExportToCsvInScheduledReports")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExportToCsvInScheduledReport { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExportToExcel
        /// <summary>
        /// <para>
        /// <para>The ability to export to Excel files from the UI.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExportToExcel { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExportToExcelInScheduledReport
        /// <summary>
        /// <para>
        /// <para>The ability to export to Excel files in scheduled email reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ExportToExcelInScheduledReports")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExportToExcelInScheduledReport { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExportToPdf
        /// <summary>
        /// <para>
        /// <para>The ability to export to PDF files from the UI.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExportToPdf { get; set; }
        #endregion
        
        #region Parameter Capabilities_ExportToPdfInScheduledReport
        /// <summary>
        /// <para>
        /// <para>The ability to export to PDF files in scheduled email reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ExportToPdfInScheduledReports")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ExportToPdfInScheduledReport { get; set; }
        #endregion
        
        #region Parameter Capabilities_Extension
        /// <summary>
        /// <para>
        /// <para>The ability to perform Extension-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Extension { get; set; }
        #endregion
        
        #region Parameter Capabilities_FactSetAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using FactSet connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_FactSetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_FigmaAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Figma connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_FigmaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_FileDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share file data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_FileDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_Flow
        /// <summary>
        /// <para>
        /// <para>The ability to perform flow-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Flow { get; set; }
        #endregion
        
        #region Parameter Capabilities_GenerateAnalyses
        /// <summary>
        /// <para>
        /// <para>The ability to generate analysis using AI</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GenerateAnalyses { get; set; }
        #endregion
        
        #region Parameter Capabilities_GenericHTTPAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using REST API connection connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GenericHTTPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GithubAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using GitHub connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GithubAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GitHubDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share GitHub data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GitHubDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_GmailAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Gmail connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GmailAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GongAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Gong connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GongAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleAnalyticsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Analytics connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleAnalyticsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Google Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleBigQueryDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Google BigQuery data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleBigQueryDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleCalendarAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Calendar connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleCalendarAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleChatAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Chat connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleChatAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleDocsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Docs connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleDocsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Drive connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleMeetAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Meet connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleMeetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleSheetsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Sheets connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleSheetsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleSheetsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Google Sheets data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleSheetsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_GoogleSlidesAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Google Slides connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_GoogleSlidesAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_HarveyLegalAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Harvey Legal AI connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_HarveyLegalAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_HGInsightsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using HG Insights Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_HGInsightsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_HubspotAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Hubspot connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_HubspotAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_HuggingFaceAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using HuggingFace connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_HuggingFaceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_IDCKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_IDCKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ImageGeneration
        /// <summary>
        /// <para>
        /// <para>The ability to generate images.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ImageGeneration { get; set; }
        #endregion
        
        #region Parameter Capabilities_ImpalaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Impala data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ImpalaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_InboundEmailTrigger
        /// <summary>
        /// <para>
        /// <para>The ability to create, view, edit, delete, and run inbound email triggers for flows
        /// and automations.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_InboundEmailTrigger { get; set; }
        #endregion
        
        #region Parameter Capabilities_IncludeContentInScheduledReportsEmail
        /// <summary>
        /// <para>
        /// <para>The ability to include content in scheduled email reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_IncludeContentInScheduledReportsEmail { get; set; }
        #endregion
        
        #region Parameter Capabilities_InformaticaCatalogDiscoveryAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Informatica Catalog Discovery connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_InformaticaCatalogDiscoveryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_InformaticaDataExplorerAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Informatica Data Exploration Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_InformaticaDataExplorerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_IntercomAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Intercom connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_IntercomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_InvokeAppsAIInference
        /// <summary>
        /// <para>
        /// <para>The ability to add and invoke AI inference in new and existing apps.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_InvokeAppsAIInference { get; set; }
        #endregion
        
        #region Parameter Capabilities_JiraAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Jira connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_JiraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_JiraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Jira data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_JiraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_KnowledgeBase
        /// <summary>
        /// <para>
        /// <para>The ability to use knowledge bases to specify content from external applications.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_KnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_KnowledgeMemory
        /// <summary>
        /// <para>
        /// <para>The ability to create and access knowledge memory.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_KnowledgeMemory { get; set; }
        #endregion
        
        #region Parameter Capabilities_LegoraAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Legora connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_LegoraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_LinearAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Linear connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_LinearAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_LocalMCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and use local Model Context Protocol (MCP) actions.
        /// This capability includes <c>CreateAndUpdateLocalMCPAction</c> and <c>UseLocalMCPAction</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_LocalMCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ManageSharedFolder
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, delete and view shared folders (both restricted and
        /// unrestricted), ability to add any asset to shared folders, and ability to share the
        /// folders.</para><para><b>Note:</b> This does <i>not</i> prevent inheriting access to assets that others
        /// share with them through folder membership.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ManageSharedFolders")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ManageSharedFolder { get; set; }
        #endregion
        
        #region Parameter Capabilities_ManageTrigger
        /// <summary>
        /// <para>
        /// <para>The ability to manage triggers.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ManageTriggers")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ManageTrigger { get; set; }
        #endregion
        
        #region Parameter Capabilities_MariaDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share MariaDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MariaDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_MCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Model Context Protocol connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_MetaAdsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Meta Ads connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MetaAdsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_MondayAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Monday connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MondayAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_MongoAtlasDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share MongoDB Atlas data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MongoAtlasDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_MongoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share MongoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MongoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_MoodysAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Moody's GenAI Ready Data connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MoodysAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_MSExchangeAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Microsoft Outlook connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MSExchangeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_MSTeamsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Microsoft Teams connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MSTeamsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_MySqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share MySQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_MySqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_NetDocumentsAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using NetDocuments connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_NetDocumentsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_NewRelicAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using New Relic connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_NewRelicAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_NotionAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Notion connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_NotionAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_OneDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Microsoft OneDrive connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_OneDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_OneDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_OneDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_OneNoteAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Microsoft OneNote connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_OneNoteAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_OpenAPIAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using OpenAPI Specification connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_OpenAPIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_OpenSearchDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon OpenSearch Service data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_OpenSearchDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_OracleDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Oracle data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_OracleDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_PagerDutyAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using PagerDuty Advance connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PagerDutyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_PagerDutyAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using PagerDuty Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PagerDutyAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_PayPalDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share PayPal data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PayPalDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_PerformFlowUiTask
        /// <summary>
        /// <para>
        /// <para>The ability to use UI Agent step to perform tasks on public websites.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PerformFlowUiTask { get; set; }
        #endregion
        
        #region Parameter Capabilities_Plugin
        /// <summary>
        /// <para>
        /// <para>The ability to use plugins.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Plugin { get; set; }
        #endregion
        
        #region Parameter Capabilities_PostgreSqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share PostgreSQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PostgreSqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_PrestoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Presto data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PrestoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_PrintReport
        /// <summary>
        /// <para>
        /// <para>The ability to print reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_PrintReports")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PrintReport { get; set; }
        #endregion
        
        #region Parameter Capabilities_PublishWithoutApproval
        /// <summary>
        /// <para>
        /// <para>The ability to enable approvals for flow share.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_PublishWithoutApproval { get; set; }
        #endregion
        
        #region Parameter Capabilities_QBusinessKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_QBusinessKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_QuickBooksAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using QuickBooks connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_QuickBooksAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_QuickDesktop
        /// <summary>
        /// <para>
        /// <para>The ability to use desktop features.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_QuickDesktop { get; set; }
        #endregion
        
        #region Parameter Capabilities_QuickEventTrigger
        /// <summary>
        /// <para>
        /// <para>The ability to create, view, edit, delete, and run Quick event triggers for flows
        /// and automations.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_QuickEventTrigger { get; set; }
        #endregion
        
        #region Parameter Capabilities_RadiantDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon QuickSight data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_RadiantDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_RdsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share auto-discovered Amazon RDS data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_RdsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_RedshiftAutoDiscoveredDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share auto-discovered Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_RedshiftAutoDiscoveredDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_RedshiftManualDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share manually configured Amazon Redshift data
        /// sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_RedshiftManualDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_RemoteManagedBrowserAutomation
        /// <summary>
        /// <para>
        /// <para>The ability to automate remote managed browser actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_RemoteManagedBrowserAutomation { get; set; }
        #endregion
        
        #region Parameter Capabilities_RenameSharedFolder
        /// <summary>
        /// <para>
        /// <para>The ability to rename shared folders.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_RenameSharedFolders")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_RenameSharedFolder { get; set; }
        #endregion
        
        #region Parameter Capabilities_Research
        /// <summary>
        /// <para>
        /// <para>The ability to perform research-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Research { get; set; }
        #endregion
        
        #region Parameter Capabilities_S3AnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon S3 Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_S3AnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_S3DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon S3 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_S3DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_S3KnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_S3KnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_S3TablesDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon S3 Tables data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_S3TablesDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SalesforceAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Salesforce connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SalesforceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SalesforceDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Salesforce data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SalesforceDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SandPGlobalEnergyAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using S&amp;P Global Energy connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SandPGlobalEnergyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SandPGMIAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using S&amp;P Global Market Intelligence connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SandPGMIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SAPBillOfMaterialAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using SAP Bill of Materials connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SAPBillOfMaterialAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SAPBusinessPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using SAP Business Partner connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SAPBusinessPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SapHanaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share SAP HANA data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SapHanaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SAPMaterialStockAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using SAP Material Stock connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SAPMaterialStockAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SAPPhysicalInventoryAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using SAP Physical Inventory connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SAPPhysicalInventoryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SAPProductMasterDataAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using SAP Product Master connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SAPProductMasterDataAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_Scenario
        /// <summary>
        /// <para>
        /// <para>The ability to perform Scenario-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Scenario { get; set; }
        #endregion
        
        #region Parameter Capabilities_ScheduleTrigger
        /// <summary>
        /// <para>
        /// <para>The ability to create, view, edit, delete, and run schedule triggers for flows and
        /// automations.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ScheduleTrigger { get; set; }
        #endregion
        
        #region Parameter Capabilities_SelfUpgradeUserRole
        /// <summary>
        /// <para>
        /// <para>The ability to enable users to upgrade their user role.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SelfUpgradeUserRole { get; set; }
        #endregion
        
        #region Parameter Capabilities_ServiceNowAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using ServiceNow connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ServiceNowAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ServiceNowDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share ServiceNow data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ServiceNowDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SetChatAgentDefaultInstall
        /// <summary>
        /// <para>
        /// <para>The ability to publish chat agents that are installed by default for other users.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SetChatAgentDefaultInstall { get; set; }
        #endregion
        
        #region Parameter Capabilities_SetSkillDefaultInstall
        /// <summary>
        /// <para>
        /// <para>The ability to publish skills that are installed by default for other users.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SetSkillDefaultInstall { get; set; }
        #endregion
        
        #region Parameter Capabilities_SetSkillDefaultInstallForNamespace
        /// <summary>
        /// <para>
        /// <para>The ability to publish skills that are installed by default for all users in the namespace.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SetSkillDefaultInstallForNamespace { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAdobeAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Adobe Marketing Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAdobeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAdobeAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Adobe Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAdobeAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAirtableAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Airtable actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAirtableAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAmazonBedrockARSAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Bedrock Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonBedrockARSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAmazonBedrockFSAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Bedrock Runtime actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonBedrockFSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAmazonBedrockKRSAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Bedrock Data Automation Runtime actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonBedrockKRSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAmazonSellingPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon Selling Partner actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonSellingPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAmazonSThreeAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon S3 actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonSThreeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAmplitudeAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Amplitude actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAmplitudeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAnalyses
        /// <summary>
        /// <para>
        /// <para>The ability to share analyses.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAnalyses { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareApp
        /// <summary>
        /// <para>
        /// <para>The ability to share apps with other users.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareApps")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareApp { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAsanaAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Asana actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAsanaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAthenaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon Athena data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAthenaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAuroraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon Aurora data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAuroraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareAWSEventsCentralAction
        /// <summary>
        /// <para>
        /// <para>The ability to share AWS Events Central actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareAWSEventsCentralAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareBambooHRAction
        /// <summary>
        /// <para>
        /// <para>The ability to share BambooHR actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareBambooHRAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareBedrockManagedKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareBedrockManagedKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareBeeAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Bee actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareBeeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareBoxAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Box Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareBoxAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareBoxKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareBoxKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareCanvaAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Canva Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareCanvaAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareChatAgent
        /// <summary>
        /// <para>
        /// <para>The ability to share chat agents with other users and groups.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareChatAgents")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareChatAgent { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareCiscoWebexMeetingsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Cisco Webex Meetings actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareCiscoWebexMeetingsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareCiscoWebexVidcastAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Cisco Webex Video Messaging Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareCiscoWebexVidcastAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareClioAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Clio actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareClioAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareComprehendAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Comprehend actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareComprehendAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareComprehendMedicalAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Comprehend Medical actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareComprehendMedicalAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareConfluenceAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Atlassian Confluence Cloud actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareConfluenceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareConfluenceKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareConfluenceKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDashboard
        /// <summary>
        /// <para>
        /// <para>The ability to share dashboards.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareDashboards")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDashboard { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDatabricksDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Databricks data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDatabricksDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDataset
        /// <summary>
        /// <para>
        /// <para>The ability to share datasets.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareDatasets")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDataset { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareDataSources")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDb2DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Db2 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDb2DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDenodoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Denodo data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDenodoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDocumentDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon DocumentDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDocumentDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDocusignAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Docusign actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDocusignAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDremioDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Dremio data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDremioDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDropboxAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Dropbox actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDropboxAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDunAndBradstreetAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Dun and Bradstreet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDunAndBradstreetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareDynamoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon DynamoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareDynamoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareEpiqAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Epiq AI actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareEpiqAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareExasolDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Exasol data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareExasolDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareFactSetAction
        /// <summary>
        /// <para>
        /// <para>The ability to share FactSet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareFactSetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareFigmaAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Figma actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareFigmaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareFileDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share file data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareFileDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareFlow
        /// <summary>
        /// <para>
        /// <para>The ability to share flows.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareFlows")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareFlow { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareFlowsWithNamespace
        /// <summary>
        /// <para>
        /// <para>The ability to share flows with all users in the namespace.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareFlowsWithNamespace { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGenericHTTPAction
        /// <summary>
        /// <para>
        /// <para>The ability to share REST API connection actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGenericHTTPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGithubAction
        /// <summary>
        /// <para>
        /// <para>The ability to share GitHub actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGithubAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGitHubDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share GitHub data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGitHubDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGmailAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Gmail actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGmailAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGongAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Gong actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGongAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleAnalyticsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Analytics actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleAnalyticsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleBigQueryDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Google BigQuery data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleBigQueryDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleCalendarAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Calendar actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleCalendarAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleChatAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Chat actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleChatAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleDocsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Docs actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleDocsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Drive actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleMeetAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Meet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleMeetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleSheetsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Sheets actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleSheetsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleSheetsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Sheets data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleSheetsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareGoogleSlidesAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Google Slides actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleSlidesAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareHarveyLegalAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Harvey Legal AI actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareHarveyLegalAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareHGInsightsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share HG Insights Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareHGInsightsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareHubspotAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Hubspot actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareHubspotAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareHuggingFaceAction
        /// <summary>
        /// <para>
        /// <para>The ability to share HuggingFace actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareHuggingFaceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareIDCKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareIDCKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareImpalaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Impala data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareImpalaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareInformaticaCatalogDiscoveryAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Informatica Catalog Discovery actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareInformaticaCatalogDiscoveryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareInformaticaDataExplorerAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Informatica Data Exploration Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareInformaticaDataExplorerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareIntercomAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Intercom actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareIntercomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareJiraAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Jira actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareJiraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareJiraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Jira data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareJiraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareKnowledgeBases
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareKnowledgeBases { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareLegoraAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Legora actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareLegoraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareLinearAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Linear actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareLinearAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMariaDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share MariaDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMariaDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Model Context Protocol actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMetaAdsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Meta Ads actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMetaAdsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMondayAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Monday actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMondayAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMongoAtlasDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share MongoDB Atlas data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMongoAtlasDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMongoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share MongoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMongoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMoodysAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Moody's GenAI Ready Data actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMoodysAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMSExchangeAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Microsoft Outlook actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMSExchangeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMSTeamsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Microsoft Teams actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMSTeamsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareMySqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share MySQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareMySqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareNetDocumentsAction
        /// <summary>
        /// <para>
        /// <para>The ability to share NetDocuments actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareNetDocumentsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareNewRelicAction
        /// <summary>
        /// <para>
        /// <para>The ability to share New Relic actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareNewRelicAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareNotionAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Notion actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareNotionAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareOneDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Microsoft OneDrive actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareOneDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareOneDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareOneDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareOneNoteAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Microsoft OneNote actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareOneNoteAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareOpenAPIAction
        /// <summary>
        /// <para>
        /// <para>The ability to share OpenAPI Specification actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareOpenAPIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareOpenSearchDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon OpenSearch Service data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareOpenSearchDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareOracleDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Oracle data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareOracleDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePagerDutyAction
        /// <summary>
        /// <para>
        /// <para>The ability to share PagerDuty Advance actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePagerDutyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePagerDutyAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to share PagerDuty Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePagerDutyAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePayPalDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share PayPal data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePayPalDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePlugin
        /// <summary>
        /// <para>
        /// <para>The ability to share plugins.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePlugin { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePointAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Microsoft SharePoint Online connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePointAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePointKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePointKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePostgreSqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share PostgreSQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePostgreSqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SharePrestoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Presto data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SharePrestoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareQBusinessKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareQBusinessKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareQuickBooksAction
        /// <summary>
        /// <para>
        /// <para>The ability to share QuickBooks actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareQuickBooksAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareRadiantDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon QuickSight data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareRadiantDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareRdsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share auto-discovered Amazon RDS data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareRdsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareRedshiftAutoDiscoveredDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share auto-discovered Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareRedshiftAutoDiscoveredDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareRedshiftManualDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share manually configured Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareRedshiftManualDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareS3AnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon S3 Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareS3AnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareS3DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon S3 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareS3DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareS3KnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareS3KnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareS3TablesDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon S3 Tables data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareS3TablesDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSalesforceAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Salesforce actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSalesforceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSalesforceDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Salesforce data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSalesforceDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSandPGlobalEnergyAction
        /// <summary>
        /// <para>
        /// <para>The ability to share S&amp;P Global Energy actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSandPGlobalEnergyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSandPGMIAction
        /// <summary>
        /// <para>
        /// <para>The ability to share S&amp;P Global Market Intelligence actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSandPGMIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSAPBillOfMaterialAction
        /// <summary>
        /// <para>
        /// <para>The ability to share SAP Bill of Materials actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPBillOfMaterialAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSAPBusinessPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to share SAP Business Partner actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPBusinessPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSapHanaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share SAP HANA data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSapHanaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSAPMaterialStockAction
        /// <summary>
        /// <para>
        /// <para>The ability to share SAP Material Stock actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPMaterialStockAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSAPPhysicalInventoryAction
        /// <summary>
        /// <para>
        /// <para>The ability to share SAP Physical Inventory actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPPhysicalInventoryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSAPProductMasterDataAction
        /// <summary>
        /// <para>
        /// <para>The ability to share SAP Product Master actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPProductMasterDataAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareServiceNowAction
        /// <summary>
        /// <para>
        /// <para>The ability to share ServiceNow actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareServiceNowAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareServiceNowDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share ServiceNow data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareServiceNowDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSharePointAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Microsoft SharePoint Online actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSharePointAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSharePointKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSharePointKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareShopifyAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Shopify actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareShopifyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSkill
        /// <summary>
        /// <para>
        /// <para>The ability to share skills.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSkill { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSkillWithNamespace
        /// <summary>
        /// <para>
        /// <para>The ability to share skills with all users in the namespace.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSkillWithNamespace { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSlackAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Slack actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSlackAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSmartsheetAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Smartsheet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSmartsheetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSnowFlakeAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Snowflake Cortex Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSnowFlakeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSnowflakeDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Snowflake data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSnowflakeDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSpace
        /// <summary>
        /// <para>
        /// <para>The ability to share spaces with other users and groups.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_ShareSpaces")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSpace { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSparkDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Spark data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSparkDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSqlServerDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share SQL Server data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSqlServerDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareSquareDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Square data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareSquareDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareStarburstDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Starburst data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareStarburstDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareTableauAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Tableau actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareTableauAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareTeradataDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Teradata data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareTeradataDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareTextractAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Textract actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareTextractAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareTimestreamDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Amazon Timestream data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareTimestreamDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareTrinoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Trino data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareTrinoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareTwitterDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to share Twitter data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareTwitterDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareVeriskAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Verisk Underwriting Intelligence actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareVeriskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareVisierAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Visier Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareVisierAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareWebCrawlerKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareWebCrawlerKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareWhatsAppAction
        /// <summary>
        /// <para>
        /// <para>The ability to share WhatsApp actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareWhatsAppAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareZapierAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Zapier Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareZapierAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareZendeskAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Zendesk actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareZendeskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareZoomAction
        /// <summary>
        /// <para>
        /// <para>The ability to share Zoom actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareZoomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShareZoomInfoAction
        /// <summary>
        /// <para>
        /// <para>The ability to share ZoomInfo Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShareZoomInfoAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ShopifyAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Shopify connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ShopifyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_Skill
        /// <summary>
        /// <para>
        /// <para>The ability to use skills.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Skill { get; set; }
        #endregion
        
        #region Parameter Capabilities_SlackAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Slack connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SlackAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SmartsheetAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Smartsheet connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SmartsheetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SnowFlakeAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Snowflake Cortex Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SnowFlakeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_SnowflakeDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Snowflake data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SnowflakeDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_Space
        /// <summary>
        /// <para>
        /// <para>The ability to perform space-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Space { get; set; }
        #endregion
        
        #region Parameter Capabilities_SparkDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Spark data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SparkDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SqlServerDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share SQL Server data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SqlServerDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_SquareDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Square data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SquareDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_StarburstDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Starburst data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_StarburstDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_Story
        /// <summary>
        /// <para>
        /// <para>The ability to perform Story-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Story { get; set; }
        #endregion
        
        #region Parameter Capabilities_SubscribeDashboardEmailReport
        /// <summary>
        /// <para>
        /// <para>The ability to subscribe to email reports.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_SubscribeDashboardEmailReports")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_SubscribeDashboardEmailReport { get; set; }
        #endregion
        
        #region Parameter Capabilities_TableauAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Tableau connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TableauAction { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to associate with the custom permissions profile.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.QuickSight.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter Capabilities_TaskManagement
        /// <summary>
        /// <para>
        /// <para>The ability to manage tasks.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TaskManagement { get; set; }
        #endregion
        
        #region Parameter Capabilities_TeradataDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Teradata data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TeradataDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_TextractAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Textract connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TextractAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_TimestreamDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Amazon Timestream data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TimestreamDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_Topic
        /// <summary>
        /// <para>
        /// <para>The ability to perform Topic-related actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Topic { get; set; }
        #endregion
        
        #region Parameter Capabilities_Trigger
        /// <summary>
        /// <para>
        /// <para>The ability to manage trigger-related settings for flows and automations.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_Trigger { get; set; }
        #endregion
        
        #region Parameter Capabilities_TrinoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Trino data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TrinoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_TwitterDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to create, update, and share Twitter data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_TwitterDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateAdobeAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Adobe Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateAdobeAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateAthenaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon Athena data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateAthenaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateAuroraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon Aurora data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateAuroraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateDatabricksDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Databricks data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateDatabricksDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateDb2DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Db2 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateDb2DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateDenodoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Denodo data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateDenodoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateDocumentDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon DocumentDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateDocumentDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateDremioDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Dremio data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateDremioDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateDynamoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon DynamoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateDynamoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateExasolDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Exasol data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateExasolDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateFileDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update file data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateFileDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateGitHubDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update GitHub data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateGitHubDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateGoogleAnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Google Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateGoogleAnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateGoogleBigQueryDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Google BigQuery data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateGoogleBigQueryDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateGoogleSheetsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Google Sheets data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateGoogleSheetsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateImpalaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Impala data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateImpalaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateJiraDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Jira data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateJiraDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateMariaDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update MariaDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateMariaDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateMongoAtlasDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update MongoDB Atlas data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateMongoAtlasDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateMongoDbDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update MongoDB data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateMongoDbDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateMySqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update MySQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateMySqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateOpenSearchDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon OpenSearch Service data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateOpenSearchDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateOracleDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Oracle data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateOracleDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdatePayPalDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update PayPal data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdatePayPalDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdatePostgreSqlDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update PostgreSQL data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdatePostgreSqlDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdatePrestoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Presto data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdatePrestoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateRadiantDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon QuickSight data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateRadiantDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateRdsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update auto-discovered Amazon RDS data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateRdsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateRedshiftAutoDiscoveredDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update auto-discovered Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateRedshiftAutoDiscoveredDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateRedshiftManualDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update manually configured Amazon Redshift data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateRedshiftManualDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateS3AnalyticsDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon S3 Analytics data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateS3AnalyticsDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateS3DataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon S3 data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateS3DataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateS3TablesDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon S3 Tables data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateS3TablesDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateSalesforceDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Salesforce data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateSalesforceDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateSapHanaDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update SAP HANA data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateSapHanaDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateServiceNowDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update ServiceNow data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateServiceNowDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateSnowflakeDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Snowflake data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateSnowflakeDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateSparkDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Spark data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateSparkDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateSqlServerDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update SQL Server data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateSqlServerDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateSquareDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Square data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateSquareDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateStarburstDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Starburst data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateStarburstDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateTeradataDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Teradata data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateTeradataDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateTimestreamDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Amazon Timestream data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateTimestreamDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateTrinoDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Trino data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateTrinoDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UpdateTwitterDataSource
        /// <summary>
        /// <para>
        /// <para>The ability to update Twitter data sources.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UpdateTwitterDataSource { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAdobeAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Adobe Marketing Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAdobeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAgentWebSearch
        /// <summary>
        /// <para>
        /// <para>The ability to use internet to enhance results in Chat Agents, Flows, and Quick Research.
        /// Web search queries will be processed securely in an Amazon Web Services region <c>us-east-1</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAgentWebSearch { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAirtableAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Airtable actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAirtableAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAmazonBedrockARSAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Bedrock Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonBedrockARSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAmazonBedrockFSAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Bedrock Runtime actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonBedrockFSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAmazonBedrockKRSAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Bedrock Data Automation Runtime actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonBedrockKRSAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAmazonSellingPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon Selling Partner actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonSellingPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAmazonSThreeAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon S3 actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonSThreeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAmplitudeAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Amplitude actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAmplitudeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAsanaAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Asana actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAsanaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseAWSEventsCentralAction
        /// <summary>
        /// <para>
        /// <para>The ability to use AWS Events Central actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseAWSEventsCentralAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBambooHRAction
        /// <summary>
        /// <para>
        /// <para>The ability to use BambooHR actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBambooHRAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBedrockManagedKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBedrockManagedKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBedrockModel
        /// <summary>
        /// <para>
        /// <para>The ability to use Bedrock models for general knowledge step in flows.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_UseBedrockModels")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBedrockModel { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBeeAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Bee actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBeeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBoxAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Box Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBoxAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBoxKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBoxKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseBrowserExtension
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon Quick through the browser extension for Chrome, Firefox,
        /// and Edge.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseBrowserExtension { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseCanvaAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Canva Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseCanvaAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseCiscoWebexMeetingsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Cisco Webex Meetings actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseCiscoWebexMeetingsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseCiscoWebexVidcastAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Cisco Webex Video Messaging Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseCiscoWebexVidcastAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseClioAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Clio actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseClioAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseComprehendAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Comprehend actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseComprehendAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseComprehendMedicalAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Comprehend Medical actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseComprehendMedicalAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseConfluenceAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Atlassian Confluence Cloud actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseConfluenceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseConfluenceKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseConfluenceKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseDocusignAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Docusign actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseDocusignAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseDropboxAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Dropbox actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseDropboxAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseDunAndBradstreetAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Dun and Bradstreet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseDunAndBradstreetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseEpiqAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Epiq AI actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseEpiqAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseExcelAddInExtension
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon Quick through the Microsoft Excel add-in.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseExcelAddInExtension { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseFactSetAction
        /// <summary>
        /// <para>
        /// <para>The ability to use FactSet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseFactSetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseFigmaAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Figma actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseFigmaAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGenericHTTPAction
        /// <summary>
        /// <para>
        /// <para>The ability to use REST API connection actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGenericHTTPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGithubAction
        /// <summary>
        /// <para>
        /// <para>The ability to use GitHub actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGithubAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGmailAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Gmail actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGmailAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGongAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Gong actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGongAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleAnalyticsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Analytics actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleAnalyticsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleCalendarAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Calendar actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleCalendarAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleChatAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Chat actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleChatAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleDocsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Docs actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleDocsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Drive actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleMeetAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Meet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleMeetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleSheetsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Sheets actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleSheetsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseGoogleSlidesAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Google Slides actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleSlidesAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseHarveyLegalAIAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Harvey Legal AI actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseHarveyLegalAIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseHGInsightsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use HG Insights Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseHGInsightsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseHubspotAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Hubspot actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseHubspotAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseHuggingFaceAction
        /// <summary>
        /// <para>
        /// <para>The ability to use HuggingFace actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseHuggingFaceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseIDCKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseIDCKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseInformaticaCatalogDiscoveryAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Informatica Catalog Discovery actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseInformaticaCatalogDiscoveryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseInformaticaDataExplorerAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Informatica Data Exploration Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseInformaticaDataExplorerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseIntercomAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Intercom actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseIntercomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseJiraAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Jira actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseJiraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseLegoraAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Legora actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseLegoraAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseLinearAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Linear actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseLinearAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseLocalMCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to start local Model Context Protocol (MCP) servers and use their actions,
        /// including actions from previously configured local MCP servers.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseLocalMCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseMCPAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Model Context Protocol actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseMCPAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseMetaAdsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Meta Ads actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseMetaAdsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseMondayAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Monday actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseMondayAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseMoodysAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Moody's GenAI Ready Data actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseMoodysAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseMSExchangeAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Microsoft Outlook actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseMSExchangeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseMSTeamsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Microsoft Teams actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseMSTeamsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseNetDocumentsAction
        /// <summary>
        /// <para>
        /// <para>The ability to use NetDocuments actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseNetDocumentsAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseNewRelicAction
        /// <summary>
        /// <para>
        /// <para>The ability to use New Relic actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseNewRelicAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseNotionAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Notion actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseNotionAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseOneDriveAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Microsoft OneDrive actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseOneDriveAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseOneDriveKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseOneDriveKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseOneNoteAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Microsoft OneNote actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseOneNoteAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseOpenAPIAction
        /// <summary>
        /// <para>
        /// <para>The ability to use OpenAPI Specification actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseOpenAPIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseOutlookAddInExtension
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon Quick through the Microsoft Outlook add-in.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseOutlookAddInExtension { get; set; }
        #endregion
        
        #region Parameter Capabilities_UsePagerDutyAction
        /// <summary>
        /// <para>
        /// <para>The ability to use PagerDuty Advance actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UsePagerDutyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UsePagerDutyAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to use PagerDuty Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UsePagerDutyAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UsePowerpointAddInExtension
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon Quick through the Microsoft PowerPoint add-in.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UsePowerpointAddInExtension { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseQBusinessKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseQBusinessKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseQuickBooksAction
        /// <summary>
        /// <para>
        /// <para>The ability to use QuickBooks actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseQuickBooksAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseS3KnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseS3KnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSalesforceAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Salesforce actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSalesforceAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSandPGlobalEnergyAction
        /// <summary>
        /// <para>
        /// <para>The ability to use S&amp;P Global Energy actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSandPGlobalEnergyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSandPGMIAction
        /// <summary>
        /// <para>
        /// <para>The ability to use S&amp;P Global Market Intelligence actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSandPGMIAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSAPBillOfMaterialAction
        /// <summary>
        /// <para>
        /// <para>The ability to use SAP Bill of Materials actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSAPBillOfMaterialAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSAPBusinessPartnerAction
        /// <summary>
        /// <para>
        /// <para>The ability to use SAP Business Partner actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSAPBusinessPartnerAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSAPMaterialStockAction
        /// <summary>
        /// <para>
        /// <para>The ability to use SAP Material Stock actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSAPMaterialStockAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSAPPhysicalInventoryAction
        /// <summary>
        /// <para>
        /// <para>The ability to use SAP Physical Inventory actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSAPPhysicalInventoryAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSAPProductMasterDataAction
        /// <summary>
        /// <para>
        /// <para>The ability to use SAP Product Master actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSAPProductMasterDataAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseServiceNowAction
        /// <summary>
        /// <para>
        /// <para>The ability to use ServiceNow actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseServiceNowAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSharePointAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Microsoft SharePoint Online actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSharePointAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSharePointKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSharePointKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseShopifyAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Shopify actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseShopifyAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSlackAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Slack actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSlackAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSmartApproval
        /// <summary>
        /// <para>
        /// <para>The ability to use smart approvals.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Capabilities_UseSmartApprovals")]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSmartApproval { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSmartsheetAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Smartsheet actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSmartsheetAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseSnowFlakeAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Snowflake Cortex Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseSnowFlakeAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseTableauAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Tableau actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseTableauAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseTextractAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Textract actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseTextractAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseVeriskAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Verisk Underwriting Intelligence actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseVeriskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseVisierAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Visier Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseVisierAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseVoiceMode
        /// <summary>
        /// <para>
        /// <para>The ability to use voice mode.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseVoiceMode { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseWebCrawlerKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseWebCrawlerKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseWhatsAppAction
        /// <summary>
        /// <para>
        /// <para>The ability to use WhatsApp actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseWhatsAppAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseWordAddInExtension
        /// <summary>
        /// <para>
        /// <para>The ability to use Amazon Quick through the Microsoft Word add-in.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseWordAddInExtension { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseZapierAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Zapier Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseZapierAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseZendeskAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Zendesk actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseZendeskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseZoomAction
        /// <summary>
        /// <para>
        /// <para>The ability to use Zoom actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseZoomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_UseZoomInfoAction
        /// <summary>
        /// <para>
        /// <para>The ability to use ZoomInfo Agent actions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_UseZoomInfoAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_VeriskAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Verisk Underwriting Intelligence connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_VeriskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ViewAccountSPICECapacity
        /// <summary>
        /// <para>
        /// <para>The ability to view account SPICE capacity.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ViewAccountSPICECapacity { get; set; }
        #endregion
        
        #region Parameter Capabilities_VisierAgentAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Visier Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_VisierAgentAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_WebCrawlerKnowledgeBase
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_WebCrawlerKnowledgeBase { get; set; }
        #endregion
        
        #region Parameter Capabilities_WhatsAppAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using WhatsApp connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_WhatsAppAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ZapierAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Zapier Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ZapierAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ZendeskAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Zendesk connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ZendeskAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ZoomAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using Zoom connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ZoomAction { get; set; }
        #endregion
        
        #region Parameter Capabilities_ZoomInfoAction
        /// <summary>
        /// <para>
        /// <para>The ability to perform actions using ZoomInfo Agent connectors.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.QuickSight.CapabilityState")]
        public Amazon.QuickSight.CapabilityState Capabilities_ZoomInfoAction { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Arn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.QuickSight.Model.CreateCustomPermissionsResponse).
        /// Specifying the name of a property of type Amazon.QuickSight.Model.CreateCustomPermissionsResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.CustomPermissionsName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-QSCustomPermission (CreateCustomPermissions)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.QuickSight.Model.CreateCustomPermissionsResponse, NewQSCustomPermissionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AwsAccountId = this.AwsAccountId;
            #if MODULAR
            if (this.AwsAccountId == null && ParameterWasBound(nameof(this.AwsAccountId)))
            {
                WriteWarning("You are passing $null as a value for parameter AwsAccountId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Capabilities_ACPAgent = this.Capabilities_ACPAgent;
            context.Capabilities_AWSEventsCentralAction = this.Capabilities_AWSEventsCentralAction;
            context.Capabilities_AccessAppsNativeDataStore = this.Capabilities_AccessAppsNativeDataStore;
            context.Capabilities_Action = this.Capabilities_Action;
            context.Capabilities_AddOrRunAnomalyDetectionForAnalyses = this.Capabilities_AddOrRunAnomalyDetectionForAnalyses;
            context.Capabilities_AdobeAction = this.Capabilities_AdobeAction;
            context.Capabilities_AdobeAnalyticsDataSource = this.Capabilities_AdobeAnalyticsDataSource;
            context.Capabilities_AirtableAction = this.Capabilities_AirtableAction;
            context.Capabilities_AmazonBedrockARSAction = this.Capabilities_AmazonBedrockARSAction;
            context.Capabilities_AmazonBedrockFSAction = this.Capabilities_AmazonBedrockFSAction;
            context.Capabilities_AmazonBedrockKRSAction = this.Capabilities_AmazonBedrockKRSAction;
            context.Capabilities_AmazonSThreeAction = this.Capabilities_AmazonSThreeAction;
            context.Capabilities_AmazonSellingPartnerAction = this.Capabilities_AmazonSellingPartnerAction;
            context.Capabilities_AmplitudeAction = this.Capabilities_AmplitudeAction;
            context.Capabilities_Analysis = this.Capabilities_Analysis;
            context.Capabilities_ApproveFlowShareRequest = this.Capabilities_ApproveFlowShareRequest;
            context.Capabilities_App = this.Capabilities_App;
            context.Capabilities_AsanaAction = this.Capabilities_AsanaAction;
            context.Capabilities_AthenaDataSource = this.Capabilities_AthenaDataSource;
            context.Capabilities_AuroraDataSource = this.Capabilities_AuroraDataSource;
            context.Capabilities_Automate = this.Capabilities_Automate;
            context.Capabilities_BambooHRAction = this.Capabilities_BambooHRAction;
            context.Capabilities_BedrockManagedKnowledgeBase = this.Capabilities_BedrockManagedKnowledgeBase;
            context.Capabilities_BeeAction = this.Capabilities_BeeAction;
            context.Capabilities_BoxAgentAction = this.Capabilities_BoxAgentAction;
            context.Capabilities_BoxKnowledgeBase = this.Capabilities_BoxKnowledgeBase;
            context.Capabilities_Briefing = this.Capabilities_Briefing;
            context.Capabilities_BrowserAutomation = this.Capabilities_BrowserAutomation;
            context.Capabilities_BuildCalculatedFieldWithQ = this.Capabilities_BuildCalculatedFieldWithQ;
            context.Capabilities_CanvaAgentAction = this.Capabilities_CanvaAgentAction;
            context.Capabilities_ChatAgent = this.Capabilities_ChatAgent;
            context.Capabilities_ChatNotification = this.Capabilities_ChatNotification;
            context.Capabilities_CiscoWebexMeetingsAction = this.Capabilities_CiscoWebexMeetingsAction;
            context.Capabilities_CiscoWebexVidcastAction = this.Capabilities_CiscoWebexVidcastAction;
            context.Capabilities_ClioAction = this.Capabilities_ClioAction;
            context.Capabilities_CodeExecution = this.Capabilities_CodeExecution;
            context.Capabilities_ComprehendAction = this.Capabilities_ComprehendAction;
            context.Capabilities_ComprehendMedicalAction = this.Capabilities_ComprehendMedicalAction;
            context.Capabilities_ConfluenceAction = this.Capabilities_ConfluenceAction;
            context.Capabilities_ConfluenceKnowledgeBase = this.Capabilities_ConfluenceKnowledgeBase;
            context.Capabilities_CreateAdobeAnalyticsDataSource = this.Capabilities_CreateAdobeAnalyticsDataSource;
            context.Capabilities_CreateAndUpdateAWSEventsCentralAction = this.Capabilities_CreateAndUpdateAWSEventsCentralAction;
            context.Capabilities_CreateAndUpdateAdobeAction = this.Capabilities_CreateAndUpdateAdobeAction;
            context.Capabilities_CreateAndUpdateAirtableAction = this.Capabilities_CreateAndUpdateAirtableAction;
            context.Capabilities_CreateAndUpdateAmazonBedrockARSAction = this.Capabilities_CreateAndUpdateAmazonBedrockARSAction;
            context.Capabilities_CreateAndUpdateAmazonBedrockFSAction = this.Capabilities_CreateAndUpdateAmazonBedrockFSAction;
            context.Capabilities_CreateAndUpdateAmazonBedrockKRSAction = this.Capabilities_CreateAndUpdateAmazonBedrockKRSAction;
            context.Capabilities_CreateAndUpdateAmazonSThreeAction = this.Capabilities_CreateAndUpdateAmazonSThreeAction;
            context.Capabilities_CreateAndUpdateAmazonSellingPartnerAction = this.Capabilities_CreateAndUpdateAmazonSellingPartnerAction;
            context.Capabilities_CreateAndUpdateAmplitudeAction = this.Capabilities_CreateAndUpdateAmplitudeAction;
            context.Capabilities_CreateAndUpdateApp = this.Capabilities_CreateAndUpdateApp;
            context.Capabilities_CreateAndUpdateAsanaAction = this.Capabilities_CreateAndUpdateAsanaAction;
            context.Capabilities_CreateAndUpdateBambooHRAction = this.Capabilities_CreateAndUpdateBambooHRAction;
            context.Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase = this.Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase;
            context.Capabilities_CreateAndUpdateBeeAction = this.Capabilities_CreateAndUpdateBeeAction;
            context.Capabilities_CreateAndUpdateBoxAgentAction = this.Capabilities_CreateAndUpdateBoxAgentAction;
            context.Capabilities_CreateAndUpdateBoxKnowledgeBase = this.Capabilities_CreateAndUpdateBoxKnowledgeBase;
            context.Capabilities_CreateAndUpdateBrandKit = this.Capabilities_CreateAndUpdateBrandKit;
            context.Capabilities_CreateAndUpdateCanvaAgentAction = this.Capabilities_CreateAndUpdateCanvaAgentAction;
            context.Capabilities_CreateAndUpdateCiscoWebexMeetingsAction = this.Capabilities_CreateAndUpdateCiscoWebexMeetingsAction;
            context.Capabilities_CreateAndUpdateCiscoWebexVidcastAction = this.Capabilities_CreateAndUpdateCiscoWebexVidcastAction;
            context.Capabilities_CreateAndUpdateClioAction = this.Capabilities_CreateAndUpdateClioAction;
            context.Capabilities_CreateAndUpdateComprehendAction = this.Capabilities_CreateAndUpdateComprehendAction;
            context.Capabilities_CreateAndUpdateComprehendMedicalAction = this.Capabilities_CreateAndUpdateComprehendMedicalAction;
            context.Capabilities_CreateAndUpdateConfluenceAction = this.Capabilities_CreateAndUpdateConfluenceAction;
            context.Capabilities_CreateAndUpdateConfluenceKnowledgeBase = this.Capabilities_CreateAndUpdateConfluenceKnowledgeBase;
            context.Capabilities_CreateAndUpdateDashboardEmailReport = this.Capabilities_CreateAndUpdateDashboardEmailReport;
            context.Capabilities_CreateAndUpdateDataSource = this.Capabilities_CreateAndUpdateDataSource;
            context.Capabilities_CreateAndUpdateDataset = this.Capabilities_CreateAndUpdateDataset;
            context.Capabilities_CreateAndUpdateDocusignAction = this.Capabilities_CreateAndUpdateDocusignAction;
            context.Capabilities_CreateAndUpdateDropboxAction = this.Capabilities_CreateAndUpdateDropboxAction;
            context.Capabilities_CreateAndUpdateDunAndBradstreetAction = this.Capabilities_CreateAndUpdateDunAndBradstreetAction;
            context.Capabilities_CreateAndUpdateEpiqAIAction = this.Capabilities_CreateAndUpdateEpiqAIAction;
            context.Capabilities_CreateAndUpdateFactSetAction = this.Capabilities_CreateAndUpdateFactSetAction;
            context.Capabilities_CreateAndUpdateFigmaAction = this.Capabilities_CreateAndUpdateFigmaAction;
            context.Capabilities_CreateAndUpdateGenericHTTPAction = this.Capabilities_CreateAndUpdateGenericHTTPAction;
            context.Capabilities_CreateAndUpdateGithubAction = this.Capabilities_CreateAndUpdateGithubAction;
            context.Capabilities_CreateAndUpdateGmailAction = this.Capabilities_CreateAndUpdateGmailAction;
            context.Capabilities_CreateAndUpdateGongAction = this.Capabilities_CreateAndUpdateGongAction;
            context.Capabilities_CreateAndUpdateGoogleAnalyticsAction = this.Capabilities_CreateAndUpdateGoogleAnalyticsAction;
            context.Capabilities_CreateAndUpdateGoogleCalendarAction = this.Capabilities_CreateAndUpdateGoogleCalendarAction;
            context.Capabilities_CreateAndUpdateGoogleChatAction = this.Capabilities_CreateAndUpdateGoogleChatAction;
            context.Capabilities_CreateAndUpdateGoogleDocsAction = this.Capabilities_CreateAndUpdateGoogleDocsAction;
            context.Capabilities_CreateAndUpdateGoogleDriveAction = this.Capabilities_CreateAndUpdateGoogleDriveAction;
            context.Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase = this.Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase;
            context.Capabilities_CreateAndUpdateGoogleMeetAction = this.Capabilities_CreateAndUpdateGoogleMeetAction;
            context.Capabilities_CreateAndUpdateGoogleSheetsAction = this.Capabilities_CreateAndUpdateGoogleSheetsAction;
            context.Capabilities_CreateAndUpdateGoogleSlidesAction = this.Capabilities_CreateAndUpdateGoogleSlidesAction;
            context.Capabilities_CreateAndUpdateHGInsightsAction = this.Capabilities_CreateAndUpdateHGInsightsAction;
            context.Capabilities_CreateAndUpdateHarveyLegalAIAction = this.Capabilities_CreateAndUpdateHarveyLegalAIAction;
            context.Capabilities_CreateAndUpdateHubspotAction = this.Capabilities_CreateAndUpdateHubspotAction;
            context.Capabilities_CreateAndUpdateHuggingFaceAction = this.Capabilities_CreateAndUpdateHuggingFaceAction;
            context.Capabilities_CreateAndUpdateIDCKnowledgeBase = this.Capabilities_CreateAndUpdateIDCKnowledgeBase;
            context.Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction = this.Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction;
            context.Capabilities_CreateAndUpdateInformaticaDataExplorerAction = this.Capabilities_CreateAndUpdateInformaticaDataExplorerAction;
            context.Capabilities_CreateAndUpdateIntercomAction = this.Capabilities_CreateAndUpdateIntercomAction;
            context.Capabilities_CreateAndUpdateJiraAction = this.Capabilities_CreateAndUpdateJiraAction;
            context.Capabilities_CreateAndUpdateKnowledgeBases = this.Capabilities_CreateAndUpdateKnowledgeBases;
            context.Capabilities_CreateAndUpdateLegoraAction = this.Capabilities_CreateAndUpdateLegoraAction;
            context.Capabilities_CreateAndUpdateLinearAction = this.Capabilities_CreateAndUpdateLinearAction;
            context.Capabilities_CreateAndUpdateLocalMCPAction = this.Capabilities_CreateAndUpdateLocalMCPAction;
            context.Capabilities_CreateAndUpdateMCPAction = this.Capabilities_CreateAndUpdateMCPAction;
            context.Capabilities_CreateAndUpdateMSExchangeAction = this.Capabilities_CreateAndUpdateMSExchangeAction;
            context.Capabilities_CreateAndUpdateMSTeamsAction = this.Capabilities_CreateAndUpdateMSTeamsAction;
            context.Capabilities_CreateAndUpdateMetaAdsAction = this.Capabilities_CreateAndUpdateMetaAdsAction;
            context.Capabilities_CreateAndUpdateMondayAction = this.Capabilities_CreateAndUpdateMondayAction;
            context.Capabilities_CreateAndUpdateMoodysAction = this.Capabilities_CreateAndUpdateMoodysAction;
            context.Capabilities_CreateAndUpdateNetDocumentsAction = this.Capabilities_CreateAndUpdateNetDocumentsAction;
            context.Capabilities_CreateAndUpdateNewRelicAction = this.Capabilities_CreateAndUpdateNewRelicAction;
            context.Capabilities_CreateAndUpdateNotionAction = this.Capabilities_CreateAndUpdateNotionAction;
            context.Capabilities_CreateAndUpdateOneDriveAction = this.Capabilities_CreateAndUpdateOneDriveAction;
            context.Capabilities_CreateAndUpdateOneDriveKnowledgeBase = this.Capabilities_CreateAndUpdateOneDriveKnowledgeBase;
            context.Capabilities_CreateAndUpdateOneNoteAction = this.Capabilities_CreateAndUpdateOneNoteAction;
            context.Capabilities_CreateAndUpdateOpenAPIAction = this.Capabilities_CreateAndUpdateOpenAPIAction;
            context.Capabilities_CreateAndUpdatePagerDutyAction = this.Capabilities_CreateAndUpdatePagerDutyAction;
            context.Capabilities_CreateAndUpdatePagerDutyAgentAction = this.Capabilities_CreateAndUpdatePagerDutyAgentAction;
            context.Capabilities_CreateAndUpdateQBusinessKnowledgeBase = this.Capabilities_CreateAndUpdateQBusinessKnowledgeBase;
            context.Capabilities_CreateAndUpdateQuickBooksAction = this.Capabilities_CreateAndUpdateQuickBooksAction;
            context.Capabilities_CreateAndUpdateS3KnowledgeBase = this.Capabilities_CreateAndUpdateS3KnowledgeBase;
            context.Capabilities_CreateAndUpdateSAPBillOfMaterialAction = this.Capabilities_CreateAndUpdateSAPBillOfMaterialAction;
            context.Capabilities_CreateAndUpdateSAPBusinessPartnerAction = this.Capabilities_CreateAndUpdateSAPBusinessPartnerAction;
            context.Capabilities_CreateAndUpdateSAPMaterialStockAction = this.Capabilities_CreateAndUpdateSAPMaterialStockAction;
            context.Capabilities_CreateAndUpdateSAPPhysicalInventoryAction = this.Capabilities_CreateAndUpdateSAPPhysicalInventoryAction;
            context.Capabilities_CreateAndUpdateSAPProductMasterDataAction = this.Capabilities_CreateAndUpdateSAPProductMasterDataAction;
            context.Capabilities_CreateAndUpdateSalesforceAction = this.Capabilities_CreateAndUpdateSalesforceAction;
            context.Capabilities_CreateAndUpdateSandPGMIAction = this.Capabilities_CreateAndUpdateSandPGMIAction;
            context.Capabilities_CreateAndUpdateSandPGlobalEnergyAction = this.Capabilities_CreateAndUpdateSandPGlobalEnergyAction;
            context.Capabilities_CreateAndUpdateServiceNowAction = this.Capabilities_CreateAndUpdateServiceNowAction;
            context.Capabilities_CreateAndUpdateSharePointAction = this.Capabilities_CreateAndUpdateSharePointAction;
            context.Capabilities_CreateAndUpdateSharePointKnowledgeBase = this.Capabilities_CreateAndUpdateSharePointKnowledgeBase;
            context.Capabilities_CreateAndUpdateShopifyAction = this.Capabilities_CreateAndUpdateShopifyAction;
            context.Capabilities_CreateAndUpdateSlackAction = this.Capabilities_CreateAndUpdateSlackAction;
            context.Capabilities_CreateAndUpdateSmartsheetAction = this.Capabilities_CreateAndUpdateSmartsheetAction;
            context.Capabilities_CreateAndUpdateSnowFlakeAction = this.Capabilities_CreateAndUpdateSnowFlakeAction;
            context.Capabilities_CreateAndUpdateTableauAction = this.Capabilities_CreateAndUpdateTableauAction;
            context.Capabilities_CreateAndUpdateTextractAction = this.Capabilities_CreateAndUpdateTextractAction;
            context.Capabilities_CreateAndUpdateTheme = this.Capabilities_CreateAndUpdateTheme;
            context.Capabilities_CreateAndUpdateThresholdAlert = this.Capabilities_CreateAndUpdateThresholdAlert;
            context.Capabilities_CreateAndUpdateVeriskAction = this.Capabilities_CreateAndUpdateVeriskAction;
            context.Capabilities_CreateAndUpdateVisierAgentAction = this.Capabilities_CreateAndUpdateVisierAgentAction;
            context.Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase = this.Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase;
            context.Capabilities_CreateAndUpdateWhatsAppAction = this.Capabilities_CreateAndUpdateWhatsAppAction;
            context.Capabilities_CreateAndUpdateZapierAction = this.Capabilities_CreateAndUpdateZapierAction;
            context.Capabilities_CreateAndUpdateZendeskAction = this.Capabilities_CreateAndUpdateZendeskAction;
            context.Capabilities_CreateAndUpdateZoomAction = this.Capabilities_CreateAndUpdateZoomAction;
            context.Capabilities_CreateAndUpdateZoomInfoAction = this.Capabilities_CreateAndUpdateZoomInfoAction;
            context.Capabilities_CreateAthenaDataSource = this.Capabilities_CreateAthenaDataSource;
            context.Capabilities_CreateAuroraDataSource = this.Capabilities_CreateAuroraDataSource;
            context.Capabilities_CreateChatAgent = this.Capabilities_CreateChatAgent;
            context.Capabilities_CreateDashboardExecutiveSummaryWithQ = this.Capabilities_CreateDashboardExecutiveSummaryWithQ;
            context.Capabilities_CreateDatabricksDataSource = this.Capabilities_CreateDatabricksDataSource;
            context.Capabilities_CreateDb2DataSource = this.Capabilities_CreateDb2DataSource;
            context.Capabilities_CreateDenodoDataSource = this.Capabilities_CreateDenodoDataSource;
            context.Capabilities_CreateDocumentDbDataSource = this.Capabilities_CreateDocumentDbDataSource;
            context.Capabilities_CreateDremioDataSource = this.Capabilities_CreateDremioDataSource;
            context.Capabilities_CreateDynamoDbDataSource = this.Capabilities_CreateDynamoDbDataSource;
            context.Capabilities_CreateExasolDataSource = this.Capabilities_CreateExasolDataSource;
            context.Capabilities_CreateFileDataSource = this.Capabilities_CreateFileDataSource;
            context.Capabilities_CreateGitHubDataSource = this.Capabilities_CreateGitHubDataSource;
            context.Capabilities_CreateGoogleAnalyticsDataSource = this.Capabilities_CreateGoogleAnalyticsDataSource;
            context.Capabilities_CreateGoogleBigQueryDataSource = this.Capabilities_CreateGoogleBigQueryDataSource;
            context.Capabilities_CreateGoogleSheetsDataSource = this.Capabilities_CreateGoogleSheetsDataSource;
            context.Capabilities_CreateImpalaDataSource = this.Capabilities_CreateImpalaDataSource;
            context.Capabilities_CreateJiraDataSource = this.Capabilities_CreateJiraDataSource;
            context.Capabilities_CreateMariaDbDataSource = this.Capabilities_CreateMariaDbDataSource;
            context.Capabilities_CreateMongoAtlasDataSource = this.Capabilities_CreateMongoAtlasDataSource;
            context.Capabilities_CreateMongoDbDataSource = this.Capabilities_CreateMongoDbDataSource;
            context.Capabilities_CreateMySqlDataSource = this.Capabilities_CreateMySqlDataSource;
            context.Capabilities_CreateOpenSearchDataSource = this.Capabilities_CreateOpenSearchDataSource;
            context.Capabilities_CreateOracleDataSource = this.Capabilities_CreateOracleDataSource;
            context.Capabilities_CreatePayPalDataSource = this.Capabilities_CreatePayPalDataSource;
            context.Capabilities_CreatePostgreSqlDataSource = this.Capabilities_CreatePostgreSqlDataSource;
            context.Capabilities_CreatePrestoDataSource = this.Capabilities_CreatePrestoDataSource;
            context.Capabilities_CreateRadiantDataSource = this.Capabilities_CreateRadiantDataSource;
            context.Capabilities_CreateRdsDataSource = this.Capabilities_CreateRdsDataSource;
            context.Capabilities_CreateRedshiftAutoDiscoveredDataSource = this.Capabilities_CreateRedshiftAutoDiscoveredDataSource;
            context.Capabilities_CreateRedshiftManualDataSource = this.Capabilities_CreateRedshiftManualDataSource;
            context.Capabilities_CreateS3AnalyticsDataSource = this.Capabilities_CreateS3AnalyticsDataSource;
            context.Capabilities_CreateS3DataSource = this.Capabilities_CreateS3DataSource;
            context.Capabilities_CreateS3TablesDataSource = this.Capabilities_CreateS3TablesDataSource;
            context.Capabilities_CreateSPICEDataset = this.Capabilities_CreateSPICEDataset;
            context.Capabilities_CreateSalesforceDataSource = this.Capabilities_CreateSalesforceDataSource;
            context.Capabilities_CreateSapHanaDataSource = this.Capabilities_CreateSapHanaDataSource;
            context.Capabilities_CreateServiceNowDataSource = this.Capabilities_CreateServiceNowDataSource;
            context.Capabilities_CreateSharedFolder = this.Capabilities_CreateSharedFolder;
            context.Capabilities_CreateSnowflakeDataSource = this.Capabilities_CreateSnowflakeDataSource;
            context.Capabilities_CreateSpace = this.Capabilities_CreateSpace;
            context.Capabilities_CreateSparkDataSource = this.Capabilities_CreateSparkDataSource;
            context.Capabilities_CreateSqlServerDataSource = this.Capabilities_CreateSqlServerDataSource;
            context.Capabilities_CreateSquareDataSource = this.Capabilities_CreateSquareDataSource;
            context.Capabilities_CreateStarburstDataSource = this.Capabilities_CreateStarburstDataSource;
            context.Capabilities_CreateTeradataDataSource = this.Capabilities_CreateTeradataDataSource;
            context.Capabilities_CreateTimestreamDataSource = this.Capabilities_CreateTimestreamDataSource;
            context.Capabilities_CreateTrinoDataSource = this.Capabilities_CreateTrinoDataSource;
            context.Capabilities_CreateTwitterDataSource = this.Capabilities_CreateTwitterDataSource;
            context.Capabilities_Dashboard = this.Capabilities_Dashboard;
            context.Capabilities_DatabricksDataSource = this.Capabilities_DatabricksDataSource;
            context.Capabilities_Db2DataSource = this.Capabilities_Db2DataSource;
            context.Capabilities_DenodoDataSource = this.Capabilities_DenodoDataSource;
            context.Capabilities_DocumentDbDataSource = this.Capabilities_DocumentDbDataSource;
            context.Capabilities_DocusignAction = this.Capabilities_DocusignAction;
            context.Capabilities_DremioDataSource = this.Capabilities_DremioDataSource;
            context.Capabilities_DropboxAction = this.Capabilities_DropboxAction;
            context.Capabilities_DunAndBradstreetAction = this.Capabilities_DunAndBradstreetAction;
            context.Capabilities_DynamoDbDataSource = this.Capabilities_DynamoDbDataSource;
            context.Capabilities_EditVisualWithQ = this.Capabilities_EditVisualWithQ;
            context.Capabilities_EngramBuilder = this.Capabilities_EngramBuilder;
            context.Capabilities_EpiqAIAction = this.Capabilities_EpiqAIAction;
            context.Capabilities_ExasolDataSource = this.Capabilities_ExasolDataSource;
            context.Capabilities_ExportToCsv = this.Capabilities_ExportToCsv;
            context.Capabilities_ExportToCsvInScheduledReport = this.Capabilities_ExportToCsvInScheduledReport;
            context.Capabilities_ExportToExcel = this.Capabilities_ExportToExcel;
            context.Capabilities_ExportToExcelInScheduledReport = this.Capabilities_ExportToExcelInScheduledReport;
            context.Capabilities_ExportToPdf = this.Capabilities_ExportToPdf;
            context.Capabilities_ExportToPdfInScheduledReport = this.Capabilities_ExportToPdfInScheduledReport;
            context.Capabilities_Extension = this.Capabilities_Extension;
            context.Capabilities_FactSetAction = this.Capabilities_FactSetAction;
            context.Capabilities_FigmaAction = this.Capabilities_FigmaAction;
            context.Capabilities_FileDataSource = this.Capabilities_FileDataSource;
            context.Capabilities_Flow = this.Capabilities_Flow;
            context.Capabilities_GenerateAnalyses = this.Capabilities_GenerateAnalyses;
            context.Capabilities_GenericHTTPAction = this.Capabilities_GenericHTTPAction;
            context.Capabilities_GitHubDataSource = this.Capabilities_GitHubDataSource;
            context.Capabilities_GithubAction = this.Capabilities_GithubAction;
            context.Capabilities_GmailAction = this.Capabilities_GmailAction;
            context.Capabilities_GongAction = this.Capabilities_GongAction;
            context.Capabilities_GoogleAnalyticsAction = this.Capabilities_GoogleAnalyticsAction;
            context.Capabilities_GoogleAnalyticsDataSource = this.Capabilities_GoogleAnalyticsDataSource;
            context.Capabilities_GoogleBigQueryDataSource = this.Capabilities_GoogleBigQueryDataSource;
            context.Capabilities_GoogleCalendarAction = this.Capabilities_GoogleCalendarAction;
            context.Capabilities_GoogleChatAction = this.Capabilities_GoogleChatAction;
            context.Capabilities_GoogleDocsAction = this.Capabilities_GoogleDocsAction;
            context.Capabilities_GoogleDriveAction = this.Capabilities_GoogleDriveAction;
            context.Capabilities_GoogleDriveKnowledgeBase = this.Capabilities_GoogleDriveKnowledgeBase;
            context.Capabilities_GoogleMeetAction = this.Capabilities_GoogleMeetAction;
            context.Capabilities_GoogleSheetsAction = this.Capabilities_GoogleSheetsAction;
            context.Capabilities_GoogleSheetsDataSource = this.Capabilities_GoogleSheetsDataSource;
            context.Capabilities_GoogleSlidesAction = this.Capabilities_GoogleSlidesAction;
            context.Capabilities_HGInsightsAction = this.Capabilities_HGInsightsAction;
            context.Capabilities_HarveyLegalAIAction = this.Capabilities_HarveyLegalAIAction;
            context.Capabilities_HubspotAction = this.Capabilities_HubspotAction;
            context.Capabilities_HuggingFaceAction = this.Capabilities_HuggingFaceAction;
            context.Capabilities_IDCKnowledgeBase = this.Capabilities_IDCKnowledgeBase;
            context.Capabilities_ImageGeneration = this.Capabilities_ImageGeneration;
            context.Capabilities_ImpalaDataSource = this.Capabilities_ImpalaDataSource;
            context.Capabilities_InboundEmailTrigger = this.Capabilities_InboundEmailTrigger;
            context.Capabilities_IncludeContentInScheduledReportsEmail = this.Capabilities_IncludeContentInScheduledReportsEmail;
            context.Capabilities_InformaticaCatalogDiscoveryAction = this.Capabilities_InformaticaCatalogDiscoveryAction;
            context.Capabilities_InformaticaDataExplorerAction = this.Capabilities_InformaticaDataExplorerAction;
            context.Capabilities_IntercomAction = this.Capabilities_IntercomAction;
            context.Capabilities_InvokeAppsAIInference = this.Capabilities_InvokeAppsAIInference;
            context.Capabilities_JiraAction = this.Capabilities_JiraAction;
            context.Capabilities_JiraDataSource = this.Capabilities_JiraDataSource;
            context.Capabilities_KnowledgeBase = this.Capabilities_KnowledgeBase;
            context.Capabilities_KnowledgeMemory = this.Capabilities_KnowledgeMemory;
            context.Capabilities_LegoraAction = this.Capabilities_LegoraAction;
            context.Capabilities_LinearAction = this.Capabilities_LinearAction;
            context.Capabilities_LocalMCPAction = this.Capabilities_LocalMCPAction;
            context.Capabilities_MCPAction = this.Capabilities_MCPAction;
            context.Capabilities_MSExchangeAction = this.Capabilities_MSExchangeAction;
            context.Capabilities_MSTeamsAction = this.Capabilities_MSTeamsAction;
            context.Capabilities_ManageSharedFolder = this.Capabilities_ManageSharedFolder;
            context.Capabilities_ManageTrigger = this.Capabilities_ManageTrigger;
            context.Capabilities_MariaDbDataSource = this.Capabilities_MariaDbDataSource;
            context.Capabilities_MetaAdsAction = this.Capabilities_MetaAdsAction;
            context.Capabilities_MondayAction = this.Capabilities_MondayAction;
            context.Capabilities_MongoAtlasDataSource = this.Capabilities_MongoAtlasDataSource;
            context.Capabilities_MongoDbDataSource = this.Capabilities_MongoDbDataSource;
            context.Capabilities_MoodysAction = this.Capabilities_MoodysAction;
            context.Capabilities_MySqlDataSource = this.Capabilities_MySqlDataSource;
            context.Capabilities_NetDocumentsAction = this.Capabilities_NetDocumentsAction;
            context.Capabilities_NewRelicAction = this.Capabilities_NewRelicAction;
            context.Capabilities_NotionAction = this.Capabilities_NotionAction;
            context.Capabilities_OneDriveAction = this.Capabilities_OneDriveAction;
            context.Capabilities_OneDriveKnowledgeBase = this.Capabilities_OneDriveKnowledgeBase;
            context.Capabilities_OneNoteAction = this.Capabilities_OneNoteAction;
            context.Capabilities_OpenAPIAction = this.Capabilities_OpenAPIAction;
            context.Capabilities_OpenSearchDataSource = this.Capabilities_OpenSearchDataSource;
            context.Capabilities_OracleDataSource = this.Capabilities_OracleDataSource;
            context.Capabilities_PagerDutyAction = this.Capabilities_PagerDutyAction;
            context.Capabilities_PagerDutyAgentAction = this.Capabilities_PagerDutyAgentAction;
            context.Capabilities_PayPalDataSource = this.Capabilities_PayPalDataSource;
            context.Capabilities_PerformFlowUiTask = this.Capabilities_PerformFlowUiTask;
            context.Capabilities_Plugin = this.Capabilities_Plugin;
            context.Capabilities_PostgreSqlDataSource = this.Capabilities_PostgreSqlDataSource;
            context.Capabilities_PrestoDataSource = this.Capabilities_PrestoDataSource;
            context.Capabilities_PrintReport = this.Capabilities_PrintReport;
            context.Capabilities_PublishWithoutApproval = this.Capabilities_PublishWithoutApproval;
            context.Capabilities_QBusinessKnowledgeBase = this.Capabilities_QBusinessKnowledgeBase;
            context.Capabilities_QuickBooksAction = this.Capabilities_QuickBooksAction;
            context.Capabilities_QuickDesktop = this.Capabilities_QuickDesktop;
            context.Capabilities_QuickEventTrigger = this.Capabilities_QuickEventTrigger;
            context.Capabilities_RadiantDataSource = this.Capabilities_RadiantDataSource;
            context.Capabilities_RdsDataSource = this.Capabilities_RdsDataSource;
            context.Capabilities_RedshiftAutoDiscoveredDataSource = this.Capabilities_RedshiftAutoDiscoveredDataSource;
            context.Capabilities_RedshiftManualDataSource = this.Capabilities_RedshiftManualDataSource;
            context.Capabilities_RemoteManagedBrowserAutomation = this.Capabilities_RemoteManagedBrowserAutomation;
            context.Capabilities_RenameSharedFolder = this.Capabilities_RenameSharedFolder;
            context.Capabilities_Research = this.Capabilities_Research;
            context.Capabilities_S3AnalyticsDataSource = this.Capabilities_S3AnalyticsDataSource;
            context.Capabilities_S3DataSource = this.Capabilities_S3DataSource;
            context.Capabilities_S3KnowledgeBase = this.Capabilities_S3KnowledgeBase;
            context.Capabilities_S3TablesDataSource = this.Capabilities_S3TablesDataSource;
            context.Capabilities_SAPBillOfMaterialAction = this.Capabilities_SAPBillOfMaterialAction;
            context.Capabilities_SAPBusinessPartnerAction = this.Capabilities_SAPBusinessPartnerAction;
            context.Capabilities_SAPMaterialStockAction = this.Capabilities_SAPMaterialStockAction;
            context.Capabilities_SAPPhysicalInventoryAction = this.Capabilities_SAPPhysicalInventoryAction;
            context.Capabilities_SAPProductMasterDataAction = this.Capabilities_SAPProductMasterDataAction;
            context.Capabilities_SalesforceAction = this.Capabilities_SalesforceAction;
            context.Capabilities_SalesforceDataSource = this.Capabilities_SalesforceDataSource;
            context.Capabilities_SandPGMIAction = this.Capabilities_SandPGMIAction;
            context.Capabilities_SandPGlobalEnergyAction = this.Capabilities_SandPGlobalEnergyAction;
            context.Capabilities_SapHanaDataSource = this.Capabilities_SapHanaDataSource;
            context.Capabilities_Scenario = this.Capabilities_Scenario;
            context.Capabilities_ScheduleTrigger = this.Capabilities_ScheduleTrigger;
            context.Capabilities_SelfUpgradeUserRole = this.Capabilities_SelfUpgradeUserRole;
            context.Capabilities_ServiceNowAction = this.Capabilities_ServiceNowAction;
            context.Capabilities_ServiceNowDataSource = this.Capabilities_ServiceNowDataSource;
            context.Capabilities_SetChatAgentDefaultInstall = this.Capabilities_SetChatAgentDefaultInstall;
            context.Capabilities_SetSkillDefaultInstall = this.Capabilities_SetSkillDefaultInstall;
            context.Capabilities_SetSkillDefaultInstallForNamespace = this.Capabilities_SetSkillDefaultInstallForNamespace;
            context.Capabilities_ShareAWSEventsCentralAction = this.Capabilities_ShareAWSEventsCentralAction;
            context.Capabilities_ShareAdobeAction = this.Capabilities_ShareAdobeAction;
            context.Capabilities_ShareAdobeAnalyticsDataSource = this.Capabilities_ShareAdobeAnalyticsDataSource;
            context.Capabilities_ShareAirtableAction = this.Capabilities_ShareAirtableAction;
            context.Capabilities_ShareAmazonBedrockARSAction = this.Capabilities_ShareAmazonBedrockARSAction;
            context.Capabilities_ShareAmazonBedrockFSAction = this.Capabilities_ShareAmazonBedrockFSAction;
            context.Capabilities_ShareAmazonBedrockKRSAction = this.Capabilities_ShareAmazonBedrockKRSAction;
            context.Capabilities_ShareAmazonSThreeAction = this.Capabilities_ShareAmazonSThreeAction;
            context.Capabilities_ShareAmazonSellingPartnerAction = this.Capabilities_ShareAmazonSellingPartnerAction;
            context.Capabilities_ShareAmplitudeAction = this.Capabilities_ShareAmplitudeAction;
            context.Capabilities_ShareAnalyses = this.Capabilities_ShareAnalyses;
            context.Capabilities_ShareApp = this.Capabilities_ShareApp;
            context.Capabilities_ShareAsanaAction = this.Capabilities_ShareAsanaAction;
            context.Capabilities_ShareAthenaDataSource = this.Capabilities_ShareAthenaDataSource;
            context.Capabilities_ShareAuroraDataSource = this.Capabilities_ShareAuroraDataSource;
            context.Capabilities_ShareBambooHRAction = this.Capabilities_ShareBambooHRAction;
            context.Capabilities_ShareBedrockManagedKnowledgeBase = this.Capabilities_ShareBedrockManagedKnowledgeBase;
            context.Capabilities_ShareBeeAction = this.Capabilities_ShareBeeAction;
            context.Capabilities_ShareBoxAgentAction = this.Capabilities_ShareBoxAgentAction;
            context.Capabilities_ShareBoxKnowledgeBase = this.Capabilities_ShareBoxKnowledgeBase;
            context.Capabilities_ShareCanvaAgentAction = this.Capabilities_ShareCanvaAgentAction;
            context.Capabilities_ShareChatAgent = this.Capabilities_ShareChatAgent;
            context.Capabilities_ShareCiscoWebexMeetingsAction = this.Capabilities_ShareCiscoWebexMeetingsAction;
            context.Capabilities_ShareCiscoWebexVidcastAction = this.Capabilities_ShareCiscoWebexVidcastAction;
            context.Capabilities_ShareClioAction = this.Capabilities_ShareClioAction;
            context.Capabilities_ShareComprehendAction = this.Capabilities_ShareComprehendAction;
            context.Capabilities_ShareComprehendMedicalAction = this.Capabilities_ShareComprehendMedicalAction;
            context.Capabilities_ShareConfluenceAction = this.Capabilities_ShareConfluenceAction;
            context.Capabilities_ShareConfluenceKnowledgeBase = this.Capabilities_ShareConfluenceKnowledgeBase;
            context.Capabilities_ShareDashboard = this.Capabilities_ShareDashboard;
            context.Capabilities_ShareDataSource = this.Capabilities_ShareDataSource;
            context.Capabilities_ShareDatabricksDataSource = this.Capabilities_ShareDatabricksDataSource;
            context.Capabilities_ShareDataset = this.Capabilities_ShareDataset;
            context.Capabilities_ShareDb2DataSource = this.Capabilities_ShareDb2DataSource;
            context.Capabilities_ShareDenodoDataSource = this.Capabilities_ShareDenodoDataSource;
            context.Capabilities_ShareDocumentDbDataSource = this.Capabilities_ShareDocumentDbDataSource;
            context.Capabilities_ShareDocusignAction = this.Capabilities_ShareDocusignAction;
            context.Capabilities_ShareDremioDataSource = this.Capabilities_ShareDremioDataSource;
            context.Capabilities_ShareDropboxAction = this.Capabilities_ShareDropboxAction;
            context.Capabilities_ShareDunAndBradstreetAction = this.Capabilities_ShareDunAndBradstreetAction;
            context.Capabilities_ShareDynamoDbDataSource = this.Capabilities_ShareDynamoDbDataSource;
            context.Capabilities_ShareEpiqAIAction = this.Capabilities_ShareEpiqAIAction;
            context.Capabilities_ShareExasolDataSource = this.Capabilities_ShareExasolDataSource;
            context.Capabilities_ShareFactSetAction = this.Capabilities_ShareFactSetAction;
            context.Capabilities_ShareFigmaAction = this.Capabilities_ShareFigmaAction;
            context.Capabilities_ShareFileDataSource = this.Capabilities_ShareFileDataSource;
            context.Capabilities_ShareFlow = this.Capabilities_ShareFlow;
            context.Capabilities_ShareFlowsWithNamespace = this.Capabilities_ShareFlowsWithNamespace;
            context.Capabilities_ShareGenericHTTPAction = this.Capabilities_ShareGenericHTTPAction;
            context.Capabilities_ShareGitHubDataSource = this.Capabilities_ShareGitHubDataSource;
            context.Capabilities_ShareGithubAction = this.Capabilities_ShareGithubAction;
            context.Capabilities_ShareGmailAction = this.Capabilities_ShareGmailAction;
            context.Capabilities_ShareGongAction = this.Capabilities_ShareGongAction;
            context.Capabilities_ShareGoogleAnalyticsAction = this.Capabilities_ShareGoogleAnalyticsAction;
            context.Capabilities_ShareGoogleAnalyticsDataSource = this.Capabilities_ShareGoogleAnalyticsDataSource;
            context.Capabilities_ShareGoogleBigQueryDataSource = this.Capabilities_ShareGoogleBigQueryDataSource;
            context.Capabilities_ShareGoogleCalendarAction = this.Capabilities_ShareGoogleCalendarAction;
            context.Capabilities_ShareGoogleChatAction = this.Capabilities_ShareGoogleChatAction;
            context.Capabilities_ShareGoogleDocsAction = this.Capabilities_ShareGoogleDocsAction;
            context.Capabilities_ShareGoogleDriveAction = this.Capabilities_ShareGoogleDriveAction;
            context.Capabilities_ShareGoogleDriveKnowledgeBase = this.Capabilities_ShareGoogleDriveKnowledgeBase;
            context.Capabilities_ShareGoogleMeetAction = this.Capabilities_ShareGoogleMeetAction;
            context.Capabilities_ShareGoogleSheetsAction = this.Capabilities_ShareGoogleSheetsAction;
            context.Capabilities_ShareGoogleSheetsDataSource = this.Capabilities_ShareGoogleSheetsDataSource;
            context.Capabilities_ShareGoogleSlidesAction = this.Capabilities_ShareGoogleSlidesAction;
            context.Capabilities_ShareHGInsightsAction = this.Capabilities_ShareHGInsightsAction;
            context.Capabilities_ShareHarveyLegalAIAction = this.Capabilities_ShareHarveyLegalAIAction;
            context.Capabilities_ShareHubspotAction = this.Capabilities_ShareHubspotAction;
            context.Capabilities_ShareHuggingFaceAction = this.Capabilities_ShareHuggingFaceAction;
            context.Capabilities_ShareIDCKnowledgeBase = this.Capabilities_ShareIDCKnowledgeBase;
            context.Capabilities_ShareImpalaDataSource = this.Capabilities_ShareImpalaDataSource;
            context.Capabilities_ShareInformaticaCatalogDiscoveryAction = this.Capabilities_ShareInformaticaCatalogDiscoveryAction;
            context.Capabilities_ShareInformaticaDataExplorerAction = this.Capabilities_ShareInformaticaDataExplorerAction;
            context.Capabilities_ShareIntercomAction = this.Capabilities_ShareIntercomAction;
            context.Capabilities_ShareJiraAction = this.Capabilities_ShareJiraAction;
            context.Capabilities_ShareJiraDataSource = this.Capabilities_ShareJiraDataSource;
            context.Capabilities_ShareKnowledgeBases = this.Capabilities_ShareKnowledgeBases;
            context.Capabilities_ShareLegoraAction = this.Capabilities_ShareLegoraAction;
            context.Capabilities_ShareLinearAction = this.Capabilities_ShareLinearAction;
            context.Capabilities_ShareMCPAction = this.Capabilities_ShareMCPAction;
            context.Capabilities_ShareMSExchangeAction = this.Capabilities_ShareMSExchangeAction;
            context.Capabilities_ShareMSTeamsAction = this.Capabilities_ShareMSTeamsAction;
            context.Capabilities_ShareMariaDbDataSource = this.Capabilities_ShareMariaDbDataSource;
            context.Capabilities_ShareMetaAdsAction = this.Capabilities_ShareMetaAdsAction;
            context.Capabilities_ShareMondayAction = this.Capabilities_ShareMondayAction;
            context.Capabilities_ShareMongoAtlasDataSource = this.Capabilities_ShareMongoAtlasDataSource;
            context.Capabilities_ShareMongoDbDataSource = this.Capabilities_ShareMongoDbDataSource;
            context.Capabilities_ShareMoodysAction = this.Capabilities_ShareMoodysAction;
            context.Capabilities_ShareMySqlDataSource = this.Capabilities_ShareMySqlDataSource;
            context.Capabilities_ShareNetDocumentsAction = this.Capabilities_ShareNetDocumentsAction;
            context.Capabilities_ShareNewRelicAction = this.Capabilities_ShareNewRelicAction;
            context.Capabilities_ShareNotionAction = this.Capabilities_ShareNotionAction;
            context.Capabilities_ShareOneDriveAction = this.Capabilities_ShareOneDriveAction;
            context.Capabilities_ShareOneDriveKnowledgeBase = this.Capabilities_ShareOneDriveKnowledgeBase;
            context.Capabilities_ShareOneNoteAction = this.Capabilities_ShareOneNoteAction;
            context.Capabilities_ShareOpenAPIAction = this.Capabilities_ShareOpenAPIAction;
            context.Capabilities_ShareOpenSearchDataSource = this.Capabilities_ShareOpenSearchDataSource;
            context.Capabilities_ShareOracleDataSource = this.Capabilities_ShareOracleDataSource;
            context.Capabilities_SharePagerDutyAction = this.Capabilities_SharePagerDutyAction;
            context.Capabilities_SharePagerDutyAgentAction = this.Capabilities_SharePagerDutyAgentAction;
            context.Capabilities_SharePayPalDataSource = this.Capabilities_SharePayPalDataSource;
            context.Capabilities_SharePlugin = this.Capabilities_SharePlugin;
            context.Capabilities_SharePointAction = this.Capabilities_SharePointAction;
            context.Capabilities_SharePointKnowledgeBase = this.Capabilities_SharePointKnowledgeBase;
            context.Capabilities_SharePostgreSqlDataSource = this.Capabilities_SharePostgreSqlDataSource;
            context.Capabilities_SharePrestoDataSource = this.Capabilities_SharePrestoDataSource;
            context.Capabilities_ShareQBusinessKnowledgeBase = this.Capabilities_ShareQBusinessKnowledgeBase;
            context.Capabilities_ShareQuickBooksAction = this.Capabilities_ShareQuickBooksAction;
            context.Capabilities_ShareRadiantDataSource = this.Capabilities_ShareRadiantDataSource;
            context.Capabilities_ShareRdsDataSource = this.Capabilities_ShareRdsDataSource;
            context.Capabilities_ShareRedshiftAutoDiscoveredDataSource = this.Capabilities_ShareRedshiftAutoDiscoveredDataSource;
            context.Capabilities_ShareRedshiftManualDataSource = this.Capabilities_ShareRedshiftManualDataSource;
            context.Capabilities_ShareS3AnalyticsDataSource = this.Capabilities_ShareS3AnalyticsDataSource;
            context.Capabilities_ShareS3DataSource = this.Capabilities_ShareS3DataSource;
            context.Capabilities_ShareS3KnowledgeBase = this.Capabilities_ShareS3KnowledgeBase;
            context.Capabilities_ShareS3TablesDataSource = this.Capabilities_ShareS3TablesDataSource;
            context.Capabilities_ShareSAPBillOfMaterialAction = this.Capabilities_ShareSAPBillOfMaterialAction;
            context.Capabilities_ShareSAPBusinessPartnerAction = this.Capabilities_ShareSAPBusinessPartnerAction;
            context.Capabilities_ShareSAPMaterialStockAction = this.Capabilities_ShareSAPMaterialStockAction;
            context.Capabilities_ShareSAPPhysicalInventoryAction = this.Capabilities_ShareSAPPhysicalInventoryAction;
            context.Capabilities_ShareSAPProductMasterDataAction = this.Capabilities_ShareSAPProductMasterDataAction;
            context.Capabilities_ShareSalesforceAction = this.Capabilities_ShareSalesforceAction;
            context.Capabilities_ShareSalesforceDataSource = this.Capabilities_ShareSalesforceDataSource;
            context.Capabilities_ShareSandPGMIAction = this.Capabilities_ShareSandPGMIAction;
            context.Capabilities_ShareSandPGlobalEnergyAction = this.Capabilities_ShareSandPGlobalEnergyAction;
            context.Capabilities_ShareSapHanaDataSource = this.Capabilities_ShareSapHanaDataSource;
            context.Capabilities_ShareServiceNowAction = this.Capabilities_ShareServiceNowAction;
            context.Capabilities_ShareServiceNowDataSource = this.Capabilities_ShareServiceNowDataSource;
            context.Capabilities_ShareSharePointAction = this.Capabilities_ShareSharePointAction;
            context.Capabilities_ShareSharePointKnowledgeBase = this.Capabilities_ShareSharePointKnowledgeBase;
            context.Capabilities_ShareShopifyAction = this.Capabilities_ShareShopifyAction;
            context.Capabilities_ShareSkill = this.Capabilities_ShareSkill;
            context.Capabilities_ShareSkillWithNamespace = this.Capabilities_ShareSkillWithNamespace;
            context.Capabilities_ShareSlackAction = this.Capabilities_ShareSlackAction;
            context.Capabilities_ShareSmartsheetAction = this.Capabilities_ShareSmartsheetAction;
            context.Capabilities_ShareSnowFlakeAction = this.Capabilities_ShareSnowFlakeAction;
            context.Capabilities_ShareSnowflakeDataSource = this.Capabilities_ShareSnowflakeDataSource;
            context.Capabilities_ShareSpace = this.Capabilities_ShareSpace;
            context.Capabilities_ShareSparkDataSource = this.Capabilities_ShareSparkDataSource;
            context.Capabilities_ShareSqlServerDataSource = this.Capabilities_ShareSqlServerDataSource;
            context.Capabilities_ShareSquareDataSource = this.Capabilities_ShareSquareDataSource;
            context.Capabilities_ShareStarburstDataSource = this.Capabilities_ShareStarburstDataSource;
            context.Capabilities_ShareTableauAction = this.Capabilities_ShareTableauAction;
            context.Capabilities_ShareTeradataDataSource = this.Capabilities_ShareTeradataDataSource;
            context.Capabilities_ShareTextractAction = this.Capabilities_ShareTextractAction;
            context.Capabilities_ShareTimestreamDataSource = this.Capabilities_ShareTimestreamDataSource;
            context.Capabilities_ShareTrinoDataSource = this.Capabilities_ShareTrinoDataSource;
            context.Capabilities_ShareTwitterDataSource = this.Capabilities_ShareTwitterDataSource;
            context.Capabilities_ShareVeriskAction = this.Capabilities_ShareVeriskAction;
            context.Capabilities_ShareVisierAgentAction = this.Capabilities_ShareVisierAgentAction;
            context.Capabilities_ShareWebCrawlerKnowledgeBase = this.Capabilities_ShareWebCrawlerKnowledgeBase;
            context.Capabilities_ShareWhatsAppAction = this.Capabilities_ShareWhatsAppAction;
            context.Capabilities_ShareZapierAction = this.Capabilities_ShareZapierAction;
            context.Capabilities_ShareZendeskAction = this.Capabilities_ShareZendeskAction;
            context.Capabilities_ShareZoomAction = this.Capabilities_ShareZoomAction;
            context.Capabilities_ShareZoomInfoAction = this.Capabilities_ShareZoomInfoAction;
            context.Capabilities_ShopifyAction = this.Capabilities_ShopifyAction;
            context.Capabilities_Skill = this.Capabilities_Skill;
            context.Capabilities_SlackAction = this.Capabilities_SlackAction;
            context.Capabilities_SmartsheetAction = this.Capabilities_SmartsheetAction;
            context.Capabilities_SnowFlakeAction = this.Capabilities_SnowFlakeAction;
            context.Capabilities_SnowflakeDataSource = this.Capabilities_SnowflakeDataSource;
            context.Capabilities_Space = this.Capabilities_Space;
            context.Capabilities_SparkDataSource = this.Capabilities_SparkDataSource;
            context.Capabilities_SqlServerDataSource = this.Capabilities_SqlServerDataSource;
            context.Capabilities_SquareDataSource = this.Capabilities_SquareDataSource;
            context.Capabilities_StarburstDataSource = this.Capabilities_StarburstDataSource;
            context.Capabilities_Story = this.Capabilities_Story;
            context.Capabilities_SubscribeDashboardEmailReport = this.Capabilities_SubscribeDashboardEmailReport;
            context.Capabilities_TableauAction = this.Capabilities_TableauAction;
            context.Capabilities_TaskManagement = this.Capabilities_TaskManagement;
            context.Capabilities_TeradataDataSource = this.Capabilities_TeradataDataSource;
            context.Capabilities_TextractAction = this.Capabilities_TextractAction;
            context.Capabilities_TimestreamDataSource = this.Capabilities_TimestreamDataSource;
            context.Capabilities_Topic = this.Capabilities_Topic;
            context.Capabilities_Trigger = this.Capabilities_Trigger;
            context.Capabilities_TrinoDataSource = this.Capabilities_TrinoDataSource;
            context.Capabilities_TwitterDataSource = this.Capabilities_TwitterDataSource;
            context.Capabilities_UpdateAdobeAnalyticsDataSource = this.Capabilities_UpdateAdobeAnalyticsDataSource;
            context.Capabilities_UpdateAthenaDataSource = this.Capabilities_UpdateAthenaDataSource;
            context.Capabilities_UpdateAuroraDataSource = this.Capabilities_UpdateAuroraDataSource;
            context.Capabilities_UpdateDatabricksDataSource = this.Capabilities_UpdateDatabricksDataSource;
            context.Capabilities_UpdateDb2DataSource = this.Capabilities_UpdateDb2DataSource;
            context.Capabilities_UpdateDenodoDataSource = this.Capabilities_UpdateDenodoDataSource;
            context.Capabilities_UpdateDocumentDbDataSource = this.Capabilities_UpdateDocumentDbDataSource;
            context.Capabilities_UpdateDremioDataSource = this.Capabilities_UpdateDremioDataSource;
            context.Capabilities_UpdateDynamoDbDataSource = this.Capabilities_UpdateDynamoDbDataSource;
            context.Capabilities_UpdateExasolDataSource = this.Capabilities_UpdateExasolDataSource;
            context.Capabilities_UpdateFileDataSource = this.Capabilities_UpdateFileDataSource;
            context.Capabilities_UpdateGitHubDataSource = this.Capabilities_UpdateGitHubDataSource;
            context.Capabilities_UpdateGoogleAnalyticsDataSource = this.Capabilities_UpdateGoogleAnalyticsDataSource;
            context.Capabilities_UpdateGoogleBigQueryDataSource = this.Capabilities_UpdateGoogleBigQueryDataSource;
            context.Capabilities_UpdateGoogleSheetsDataSource = this.Capabilities_UpdateGoogleSheetsDataSource;
            context.Capabilities_UpdateImpalaDataSource = this.Capabilities_UpdateImpalaDataSource;
            context.Capabilities_UpdateJiraDataSource = this.Capabilities_UpdateJiraDataSource;
            context.Capabilities_UpdateMariaDbDataSource = this.Capabilities_UpdateMariaDbDataSource;
            context.Capabilities_UpdateMongoAtlasDataSource = this.Capabilities_UpdateMongoAtlasDataSource;
            context.Capabilities_UpdateMongoDbDataSource = this.Capabilities_UpdateMongoDbDataSource;
            context.Capabilities_UpdateMySqlDataSource = this.Capabilities_UpdateMySqlDataSource;
            context.Capabilities_UpdateOpenSearchDataSource = this.Capabilities_UpdateOpenSearchDataSource;
            context.Capabilities_UpdateOracleDataSource = this.Capabilities_UpdateOracleDataSource;
            context.Capabilities_UpdatePayPalDataSource = this.Capabilities_UpdatePayPalDataSource;
            context.Capabilities_UpdatePostgreSqlDataSource = this.Capabilities_UpdatePostgreSqlDataSource;
            context.Capabilities_UpdatePrestoDataSource = this.Capabilities_UpdatePrestoDataSource;
            context.Capabilities_UpdateRadiantDataSource = this.Capabilities_UpdateRadiantDataSource;
            context.Capabilities_UpdateRdsDataSource = this.Capabilities_UpdateRdsDataSource;
            context.Capabilities_UpdateRedshiftAutoDiscoveredDataSource = this.Capabilities_UpdateRedshiftAutoDiscoveredDataSource;
            context.Capabilities_UpdateRedshiftManualDataSource = this.Capabilities_UpdateRedshiftManualDataSource;
            context.Capabilities_UpdateS3AnalyticsDataSource = this.Capabilities_UpdateS3AnalyticsDataSource;
            context.Capabilities_UpdateS3DataSource = this.Capabilities_UpdateS3DataSource;
            context.Capabilities_UpdateS3TablesDataSource = this.Capabilities_UpdateS3TablesDataSource;
            context.Capabilities_UpdateSalesforceDataSource = this.Capabilities_UpdateSalesforceDataSource;
            context.Capabilities_UpdateSapHanaDataSource = this.Capabilities_UpdateSapHanaDataSource;
            context.Capabilities_UpdateServiceNowDataSource = this.Capabilities_UpdateServiceNowDataSource;
            context.Capabilities_UpdateSnowflakeDataSource = this.Capabilities_UpdateSnowflakeDataSource;
            context.Capabilities_UpdateSparkDataSource = this.Capabilities_UpdateSparkDataSource;
            context.Capabilities_UpdateSqlServerDataSource = this.Capabilities_UpdateSqlServerDataSource;
            context.Capabilities_UpdateSquareDataSource = this.Capabilities_UpdateSquareDataSource;
            context.Capabilities_UpdateStarburstDataSource = this.Capabilities_UpdateStarburstDataSource;
            context.Capabilities_UpdateTeradataDataSource = this.Capabilities_UpdateTeradataDataSource;
            context.Capabilities_UpdateTimestreamDataSource = this.Capabilities_UpdateTimestreamDataSource;
            context.Capabilities_UpdateTrinoDataSource = this.Capabilities_UpdateTrinoDataSource;
            context.Capabilities_UpdateTwitterDataSource = this.Capabilities_UpdateTwitterDataSource;
            context.Capabilities_UseAWSEventsCentralAction = this.Capabilities_UseAWSEventsCentralAction;
            context.Capabilities_UseAdobeAction = this.Capabilities_UseAdobeAction;
            context.Capabilities_UseAgentWebSearch = this.Capabilities_UseAgentWebSearch;
            context.Capabilities_UseAirtableAction = this.Capabilities_UseAirtableAction;
            context.Capabilities_UseAmazonBedrockARSAction = this.Capabilities_UseAmazonBedrockARSAction;
            context.Capabilities_UseAmazonBedrockFSAction = this.Capabilities_UseAmazonBedrockFSAction;
            context.Capabilities_UseAmazonBedrockKRSAction = this.Capabilities_UseAmazonBedrockKRSAction;
            context.Capabilities_UseAmazonSThreeAction = this.Capabilities_UseAmazonSThreeAction;
            context.Capabilities_UseAmazonSellingPartnerAction = this.Capabilities_UseAmazonSellingPartnerAction;
            context.Capabilities_UseAmplitudeAction = this.Capabilities_UseAmplitudeAction;
            context.Capabilities_UseAsanaAction = this.Capabilities_UseAsanaAction;
            context.Capabilities_UseBambooHRAction = this.Capabilities_UseBambooHRAction;
            context.Capabilities_UseBedrockManagedKnowledgeBase = this.Capabilities_UseBedrockManagedKnowledgeBase;
            context.Capabilities_UseBedrockModel = this.Capabilities_UseBedrockModel;
            context.Capabilities_UseBeeAction = this.Capabilities_UseBeeAction;
            context.Capabilities_UseBoxAgentAction = this.Capabilities_UseBoxAgentAction;
            context.Capabilities_UseBoxKnowledgeBase = this.Capabilities_UseBoxKnowledgeBase;
            context.Capabilities_UseBrowserExtension = this.Capabilities_UseBrowserExtension;
            context.Capabilities_UseCanvaAgentAction = this.Capabilities_UseCanvaAgentAction;
            context.Capabilities_UseCiscoWebexMeetingsAction = this.Capabilities_UseCiscoWebexMeetingsAction;
            context.Capabilities_UseCiscoWebexVidcastAction = this.Capabilities_UseCiscoWebexVidcastAction;
            context.Capabilities_UseClioAction = this.Capabilities_UseClioAction;
            context.Capabilities_UseComprehendAction = this.Capabilities_UseComprehendAction;
            context.Capabilities_UseComprehendMedicalAction = this.Capabilities_UseComprehendMedicalAction;
            context.Capabilities_UseConfluenceAction = this.Capabilities_UseConfluenceAction;
            context.Capabilities_UseConfluenceKnowledgeBase = this.Capabilities_UseConfluenceKnowledgeBase;
            context.Capabilities_UseDocusignAction = this.Capabilities_UseDocusignAction;
            context.Capabilities_UseDropboxAction = this.Capabilities_UseDropboxAction;
            context.Capabilities_UseDunAndBradstreetAction = this.Capabilities_UseDunAndBradstreetAction;
            context.Capabilities_UseEpiqAIAction = this.Capabilities_UseEpiqAIAction;
            context.Capabilities_UseExcelAddInExtension = this.Capabilities_UseExcelAddInExtension;
            context.Capabilities_UseFactSetAction = this.Capabilities_UseFactSetAction;
            context.Capabilities_UseFigmaAction = this.Capabilities_UseFigmaAction;
            context.Capabilities_UseGenericHTTPAction = this.Capabilities_UseGenericHTTPAction;
            context.Capabilities_UseGithubAction = this.Capabilities_UseGithubAction;
            context.Capabilities_UseGmailAction = this.Capabilities_UseGmailAction;
            context.Capabilities_UseGongAction = this.Capabilities_UseGongAction;
            context.Capabilities_UseGoogleAnalyticsAction = this.Capabilities_UseGoogleAnalyticsAction;
            context.Capabilities_UseGoogleCalendarAction = this.Capabilities_UseGoogleCalendarAction;
            context.Capabilities_UseGoogleChatAction = this.Capabilities_UseGoogleChatAction;
            context.Capabilities_UseGoogleDocsAction = this.Capabilities_UseGoogleDocsAction;
            context.Capabilities_UseGoogleDriveAction = this.Capabilities_UseGoogleDriveAction;
            context.Capabilities_UseGoogleDriveKnowledgeBase = this.Capabilities_UseGoogleDriveKnowledgeBase;
            context.Capabilities_UseGoogleMeetAction = this.Capabilities_UseGoogleMeetAction;
            context.Capabilities_UseGoogleSheetsAction = this.Capabilities_UseGoogleSheetsAction;
            context.Capabilities_UseGoogleSlidesAction = this.Capabilities_UseGoogleSlidesAction;
            context.Capabilities_UseHGInsightsAction = this.Capabilities_UseHGInsightsAction;
            context.Capabilities_UseHarveyLegalAIAction = this.Capabilities_UseHarveyLegalAIAction;
            context.Capabilities_UseHubspotAction = this.Capabilities_UseHubspotAction;
            context.Capabilities_UseHuggingFaceAction = this.Capabilities_UseHuggingFaceAction;
            context.Capabilities_UseIDCKnowledgeBase = this.Capabilities_UseIDCKnowledgeBase;
            context.Capabilities_UseInformaticaCatalogDiscoveryAction = this.Capabilities_UseInformaticaCatalogDiscoveryAction;
            context.Capabilities_UseInformaticaDataExplorerAction = this.Capabilities_UseInformaticaDataExplorerAction;
            context.Capabilities_UseIntercomAction = this.Capabilities_UseIntercomAction;
            context.Capabilities_UseJiraAction = this.Capabilities_UseJiraAction;
            context.Capabilities_UseLegoraAction = this.Capabilities_UseLegoraAction;
            context.Capabilities_UseLinearAction = this.Capabilities_UseLinearAction;
            context.Capabilities_UseLocalMCPAction = this.Capabilities_UseLocalMCPAction;
            context.Capabilities_UseMCPAction = this.Capabilities_UseMCPAction;
            context.Capabilities_UseMSExchangeAction = this.Capabilities_UseMSExchangeAction;
            context.Capabilities_UseMSTeamsAction = this.Capabilities_UseMSTeamsAction;
            context.Capabilities_UseMetaAdsAction = this.Capabilities_UseMetaAdsAction;
            context.Capabilities_UseMondayAction = this.Capabilities_UseMondayAction;
            context.Capabilities_UseMoodysAction = this.Capabilities_UseMoodysAction;
            context.Capabilities_UseNetDocumentsAction = this.Capabilities_UseNetDocumentsAction;
            context.Capabilities_UseNewRelicAction = this.Capabilities_UseNewRelicAction;
            context.Capabilities_UseNotionAction = this.Capabilities_UseNotionAction;
            context.Capabilities_UseOneDriveAction = this.Capabilities_UseOneDriveAction;
            context.Capabilities_UseOneDriveKnowledgeBase = this.Capabilities_UseOneDriveKnowledgeBase;
            context.Capabilities_UseOneNoteAction = this.Capabilities_UseOneNoteAction;
            context.Capabilities_UseOpenAPIAction = this.Capabilities_UseOpenAPIAction;
            context.Capabilities_UseOutlookAddInExtension = this.Capabilities_UseOutlookAddInExtension;
            context.Capabilities_UsePagerDutyAction = this.Capabilities_UsePagerDutyAction;
            context.Capabilities_UsePagerDutyAgentAction = this.Capabilities_UsePagerDutyAgentAction;
            context.Capabilities_UsePowerpointAddInExtension = this.Capabilities_UsePowerpointAddInExtension;
            context.Capabilities_UseQBusinessKnowledgeBase = this.Capabilities_UseQBusinessKnowledgeBase;
            context.Capabilities_UseQuickBooksAction = this.Capabilities_UseQuickBooksAction;
            context.Capabilities_UseS3KnowledgeBase = this.Capabilities_UseS3KnowledgeBase;
            context.Capabilities_UseSAPBillOfMaterialAction = this.Capabilities_UseSAPBillOfMaterialAction;
            context.Capabilities_UseSAPBusinessPartnerAction = this.Capabilities_UseSAPBusinessPartnerAction;
            context.Capabilities_UseSAPMaterialStockAction = this.Capabilities_UseSAPMaterialStockAction;
            context.Capabilities_UseSAPPhysicalInventoryAction = this.Capabilities_UseSAPPhysicalInventoryAction;
            context.Capabilities_UseSAPProductMasterDataAction = this.Capabilities_UseSAPProductMasterDataAction;
            context.Capabilities_UseSalesforceAction = this.Capabilities_UseSalesforceAction;
            context.Capabilities_UseSandPGMIAction = this.Capabilities_UseSandPGMIAction;
            context.Capabilities_UseSandPGlobalEnergyAction = this.Capabilities_UseSandPGlobalEnergyAction;
            context.Capabilities_UseServiceNowAction = this.Capabilities_UseServiceNowAction;
            context.Capabilities_UseSharePointAction = this.Capabilities_UseSharePointAction;
            context.Capabilities_UseSharePointKnowledgeBase = this.Capabilities_UseSharePointKnowledgeBase;
            context.Capabilities_UseShopifyAction = this.Capabilities_UseShopifyAction;
            context.Capabilities_UseSlackAction = this.Capabilities_UseSlackAction;
            context.Capabilities_UseSmartApproval = this.Capabilities_UseSmartApproval;
            context.Capabilities_UseSmartsheetAction = this.Capabilities_UseSmartsheetAction;
            context.Capabilities_UseSnowFlakeAction = this.Capabilities_UseSnowFlakeAction;
            context.Capabilities_UseTableauAction = this.Capabilities_UseTableauAction;
            context.Capabilities_UseTextractAction = this.Capabilities_UseTextractAction;
            context.Capabilities_UseVeriskAction = this.Capabilities_UseVeriskAction;
            context.Capabilities_UseVisierAgentAction = this.Capabilities_UseVisierAgentAction;
            context.Capabilities_UseVoiceMode = this.Capabilities_UseVoiceMode;
            context.Capabilities_UseWebCrawlerKnowledgeBase = this.Capabilities_UseWebCrawlerKnowledgeBase;
            context.Capabilities_UseWhatsAppAction = this.Capabilities_UseWhatsAppAction;
            context.Capabilities_UseWordAddInExtension = this.Capabilities_UseWordAddInExtension;
            context.Capabilities_UseZapierAction = this.Capabilities_UseZapierAction;
            context.Capabilities_UseZendeskAction = this.Capabilities_UseZendeskAction;
            context.Capabilities_UseZoomAction = this.Capabilities_UseZoomAction;
            context.Capabilities_UseZoomInfoAction = this.Capabilities_UseZoomInfoAction;
            context.Capabilities_VeriskAction = this.Capabilities_VeriskAction;
            context.Capabilities_ViewAccountSPICECapacity = this.Capabilities_ViewAccountSPICECapacity;
            context.Capabilities_VisierAgentAction = this.Capabilities_VisierAgentAction;
            context.Capabilities_WebCrawlerKnowledgeBase = this.Capabilities_WebCrawlerKnowledgeBase;
            context.Capabilities_WhatsAppAction = this.Capabilities_WhatsAppAction;
            context.Capabilities_ZapierAction = this.Capabilities_ZapierAction;
            context.Capabilities_ZendeskAction = this.Capabilities_ZendeskAction;
            context.Capabilities_ZoomAction = this.Capabilities_ZoomAction;
            context.Capabilities_ZoomInfoAction = this.Capabilities_ZoomInfoAction;
            context.CustomPermissionsName = this.CustomPermissionsName;
            #if MODULAR
            if (this.CustomPermissionsName == null && ParameterWasBound(nameof(this.CustomPermissionsName)))
            {
                WriteWarning("You are passing $null as a value for parameter CustomPermissionsName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Governance_DefaultCategoryEffect != null)
            {
                context.Governance_DefaultCategoryEffect = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Governance_DefaultCategoryEffect.Keys)
                {
                    context.Governance_DefaultCategoryEffect.Add((String)hashKey, (System.String)(this.Governance_DefaultCategoryEffect[hashKey]));
                }
            }
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.QuickSight.Model.Tag>(this.Tag);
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
            var request = new Amazon.QuickSight.Model.CreateCustomPermissionsRequest();
            
            if (cmdletContext.AwsAccountId != null)
            {
                request.AwsAccountId = cmdletContext.AwsAccountId;
            }
            
             // populate Capabilities
            var requestCapabilitiesIsNull = true;
            request.Capabilities = new Amazon.QuickSight.Model.Capabilities();
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ACPAgent = null;
            if (cmdletContext.Capabilities_ACPAgent != null)
            {
                requestCapabilities_capabilities_ACPAgent = cmdletContext.Capabilities_ACPAgent;
            }
            if (requestCapabilities_capabilities_ACPAgent != null)
            {
                request.Capabilities.ACPAgents = requestCapabilities_capabilities_ACPAgent;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AWSEventsCentralAction = null;
            if (cmdletContext.Capabilities_AWSEventsCentralAction != null)
            {
                requestCapabilities_capabilities_AWSEventsCentralAction = cmdletContext.Capabilities_AWSEventsCentralAction;
            }
            if (requestCapabilities_capabilities_AWSEventsCentralAction != null)
            {
                request.Capabilities.AWSEventsCentralAction = requestCapabilities_capabilities_AWSEventsCentralAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AccessAppsNativeDataStore = null;
            if (cmdletContext.Capabilities_AccessAppsNativeDataStore != null)
            {
                requestCapabilities_capabilities_AccessAppsNativeDataStore = cmdletContext.Capabilities_AccessAppsNativeDataStore;
            }
            if (requestCapabilities_capabilities_AccessAppsNativeDataStore != null)
            {
                request.Capabilities.AccessAppsNativeDataStore = requestCapabilities_capabilities_AccessAppsNativeDataStore;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Action = null;
            if (cmdletContext.Capabilities_Action != null)
            {
                requestCapabilities_capabilities_Action = cmdletContext.Capabilities_Action;
            }
            if (requestCapabilities_capabilities_Action != null)
            {
                request.Capabilities.Action = requestCapabilities_capabilities_Action;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AddOrRunAnomalyDetectionForAnalyses = null;
            if (cmdletContext.Capabilities_AddOrRunAnomalyDetectionForAnalyses != null)
            {
                requestCapabilities_capabilities_AddOrRunAnomalyDetectionForAnalyses = cmdletContext.Capabilities_AddOrRunAnomalyDetectionForAnalyses;
            }
            if (requestCapabilities_capabilities_AddOrRunAnomalyDetectionForAnalyses != null)
            {
                request.Capabilities.AddOrRunAnomalyDetectionForAnalyses = requestCapabilities_capabilities_AddOrRunAnomalyDetectionForAnalyses;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AdobeAction = null;
            if (cmdletContext.Capabilities_AdobeAction != null)
            {
                requestCapabilities_capabilities_AdobeAction = cmdletContext.Capabilities_AdobeAction;
            }
            if (requestCapabilities_capabilities_AdobeAction != null)
            {
                request.Capabilities.AdobeAction = requestCapabilities_capabilities_AdobeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AdobeAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_AdobeAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_AdobeAnalyticsDataSource = cmdletContext.Capabilities_AdobeAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_AdobeAnalyticsDataSource != null)
            {
                request.Capabilities.AdobeAnalyticsDataSource = requestCapabilities_capabilities_AdobeAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AirtableAction = null;
            if (cmdletContext.Capabilities_AirtableAction != null)
            {
                requestCapabilities_capabilities_AirtableAction = cmdletContext.Capabilities_AirtableAction;
            }
            if (requestCapabilities_capabilities_AirtableAction != null)
            {
                request.Capabilities.AirtableAction = requestCapabilities_capabilities_AirtableAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AmazonBedrockARSAction = null;
            if (cmdletContext.Capabilities_AmazonBedrockARSAction != null)
            {
                requestCapabilities_capabilities_AmazonBedrockARSAction = cmdletContext.Capabilities_AmazonBedrockARSAction;
            }
            if (requestCapabilities_capabilities_AmazonBedrockARSAction != null)
            {
                request.Capabilities.AmazonBedrockARSAction = requestCapabilities_capabilities_AmazonBedrockARSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AmazonBedrockFSAction = null;
            if (cmdletContext.Capabilities_AmazonBedrockFSAction != null)
            {
                requestCapabilities_capabilities_AmazonBedrockFSAction = cmdletContext.Capabilities_AmazonBedrockFSAction;
            }
            if (requestCapabilities_capabilities_AmazonBedrockFSAction != null)
            {
                request.Capabilities.AmazonBedrockFSAction = requestCapabilities_capabilities_AmazonBedrockFSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AmazonBedrockKRSAction = null;
            if (cmdletContext.Capabilities_AmazonBedrockKRSAction != null)
            {
                requestCapabilities_capabilities_AmazonBedrockKRSAction = cmdletContext.Capabilities_AmazonBedrockKRSAction;
            }
            if (requestCapabilities_capabilities_AmazonBedrockKRSAction != null)
            {
                request.Capabilities.AmazonBedrockKRSAction = requestCapabilities_capabilities_AmazonBedrockKRSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AmazonSThreeAction = null;
            if (cmdletContext.Capabilities_AmazonSThreeAction != null)
            {
                requestCapabilities_capabilities_AmazonSThreeAction = cmdletContext.Capabilities_AmazonSThreeAction;
            }
            if (requestCapabilities_capabilities_AmazonSThreeAction != null)
            {
                request.Capabilities.AmazonSThreeAction = requestCapabilities_capabilities_AmazonSThreeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AmazonSellingPartnerAction = null;
            if (cmdletContext.Capabilities_AmazonSellingPartnerAction != null)
            {
                requestCapabilities_capabilities_AmazonSellingPartnerAction = cmdletContext.Capabilities_AmazonSellingPartnerAction;
            }
            if (requestCapabilities_capabilities_AmazonSellingPartnerAction != null)
            {
                request.Capabilities.AmazonSellingPartnerAction = requestCapabilities_capabilities_AmazonSellingPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AmplitudeAction = null;
            if (cmdletContext.Capabilities_AmplitudeAction != null)
            {
                requestCapabilities_capabilities_AmplitudeAction = cmdletContext.Capabilities_AmplitudeAction;
            }
            if (requestCapabilities_capabilities_AmplitudeAction != null)
            {
                request.Capabilities.AmplitudeAction = requestCapabilities_capabilities_AmplitudeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Analysis = null;
            if (cmdletContext.Capabilities_Analysis != null)
            {
                requestCapabilities_capabilities_Analysis = cmdletContext.Capabilities_Analysis;
            }
            if (requestCapabilities_capabilities_Analysis != null)
            {
                request.Capabilities.Analysis = requestCapabilities_capabilities_Analysis;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ApproveFlowShareRequest = null;
            if (cmdletContext.Capabilities_ApproveFlowShareRequest != null)
            {
                requestCapabilities_capabilities_ApproveFlowShareRequest = cmdletContext.Capabilities_ApproveFlowShareRequest;
            }
            if (requestCapabilities_capabilities_ApproveFlowShareRequest != null)
            {
                request.Capabilities.ApproveFlowShareRequests = requestCapabilities_capabilities_ApproveFlowShareRequest;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_App = null;
            if (cmdletContext.Capabilities_App != null)
            {
                requestCapabilities_capabilities_App = cmdletContext.Capabilities_App;
            }
            if (requestCapabilities_capabilities_App != null)
            {
                request.Capabilities.Apps = requestCapabilities_capabilities_App;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AsanaAction = null;
            if (cmdletContext.Capabilities_AsanaAction != null)
            {
                requestCapabilities_capabilities_AsanaAction = cmdletContext.Capabilities_AsanaAction;
            }
            if (requestCapabilities_capabilities_AsanaAction != null)
            {
                request.Capabilities.AsanaAction = requestCapabilities_capabilities_AsanaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AthenaDataSource = null;
            if (cmdletContext.Capabilities_AthenaDataSource != null)
            {
                requestCapabilities_capabilities_AthenaDataSource = cmdletContext.Capabilities_AthenaDataSource;
            }
            if (requestCapabilities_capabilities_AthenaDataSource != null)
            {
                request.Capabilities.AthenaDataSource = requestCapabilities_capabilities_AthenaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_AuroraDataSource = null;
            if (cmdletContext.Capabilities_AuroraDataSource != null)
            {
                requestCapabilities_capabilities_AuroraDataSource = cmdletContext.Capabilities_AuroraDataSource;
            }
            if (requestCapabilities_capabilities_AuroraDataSource != null)
            {
                request.Capabilities.AuroraDataSource = requestCapabilities_capabilities_AuroraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Automate = null;
            if (cmdletContext.Capabilities_Automate != null)
            {
                requestCapabilities_capabilities_Automate = cmdletContext.Capabilities_Automate;
            }
            if (requestCapabilities_capabilities_Automate != null)
            {
                request.Capabilities.Automate = requestCapabilities_capabilities_Automate;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BambooHRAction = null;
            if (cmdletContext.Capabilities_BambooHRAction != null)
            {
                requestCapabilities_capabilities_BambooHRAction = cmdletContext.Capabilities_BambooHRAction;
            }
            if (requestCapabilities_capabilities_BambooHRAction != null)
            {
                request.Capabilities.BambooHRAction = requestCapabilities_capabilities_BambooHRAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BedrockManagedKnowledgeBase = null;
            if (cmdletContext.Capabilities_BedrockManagedKnowledgeBase != null)
            {
                requestCapabilities_capabilities_BedrockManagedKnowledgeBase = cmdletContext.Capabilities_BedrockManagedKnowledgeBase;
            }
            if (requestCapabilities_capabilities_BedrockManagedKnowledgeBase != null)
            {
                request.Capabilities.BedrockManagedKnowledgeBase = requestCapabilities_capabilities_BedrockManagedKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BeeAction = null;
            if (cmdletContext.Capabilities_BeeAction != null)
            {
                requestCapabilities_capabilities_BeeAction = cmdletContext.Capabilities_BeeAction;
            }
            if (requestCapabilities_capabilities_BeeAction != null)
            {
                request.Capabilities.BeeAction = requestCapabilities_capabilities_BeeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BoxAgentAction = null;
            if (cmdletContext.Capabilities_BoxAgentAction != null)
            {
                requestCapabilities_capabilities_BoxAgentAction = cmdletContext.Capabilities_BoxAgentAction;
            }
            if (requestCapabilities_capabilities_BoxAgentAction != null)
            {
                request.Capabilities.BoxAgentAction = requestCapabilities_capabilities_BoxAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BoxKnowledgeBase = null;
            if (cmdletContext.Capabilities_BoxKnowledgeBase != null)
            {
                requestCapabilities_capabilities_BoxKnowledgeBase = cmdletContext.Capabilities_BoxKnowledgeBase;
            }
            if (requestCapabilities_capabilities_BoxKnowledgeBase != null)
            {
                request.Capabilities.BoxKnowledgeBase = requestCapabilities_capabilities_BoxKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Briefing = null;
            if (cmdletContext.Capabilities_Briefing != null)
            {
                requestCapabilities_capabilities_Briefing = cmdletContext.Capabilities_Briefing;
            }
            if (requestCapabilities_capabilities_Briefing != null)
            {
                request.Capabilities.Briefing = requestCapabilities_capabilities_Briefing;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BrowserAutomation = null;
            if (cmdletContext.Capabilities_BrowserAutomation != null)
            {
                requestCapabilities_capabilities_BrowserAutomation = cmdletContext.Capabilities_BrowserAutomation;
            }
            if (requestCapabilities_capabilities_BrowserAutomation != null)
            {
                request.Capabilities.BrowserAutomation = requestCapabilities_capabilities_BrowserAutomation;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_BuildCalculatedFieldWithQ = null;
            if (cmdletContext.Capabilities_BuildCalculatedFieldWithQ != null)
            {
                requestCapabilities_capabilities_BuildCalculatedFieldWithQ = cmdletContext.Capabilities_BuildCalculatedFieldWithQ;
            }
            if (requestCapabilities_capabilities_BuildCalculatedFieldWithQ != null)
            {
                request.Capabilities.BuildCalculatedFieldWithQ = requestCapabilities_capabilities_BuildCalculatedFieldWithQ;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CanvaAgentAction = null;
            if (cmdletContext.Capabilities_CanvaAgentAction != null)
            {
                requestCapabilities_capabilities_CanvaAgentAction = cmdletContext.Capabilities_CanvaAgentAction;
            }
            if (requestCapabilities_capabilities_CanvaAgentAction != null)
            {
                request.Capabilities.CanvaAgentAction = requestCapabilities_capabilities_CanvaAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ChatAgent = null;
            if (cmdletContext.Capabilities_ChatAgent != null)
            {
                requestCapabilities_capabilities_ChatAgent = cmdletContext.Capabilities_ChatAgent;
            }
            if (requestCapabilities_capabilities_ChatAgent != null)
            {
                request.Capabilities.ChatAgent = requestCapabilities_capabilities_ChatAgent;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ChatNotification = null;
            if (cmdletContext.Capabilities_ChatNotification != null)
            {
                requestCapabilities_capabilities_ChatNotification = cmdletContext.Capabilities_ChatNotification;
            }
            if (requestCapabilities_capabilities_ChatNotification != null)
            {
                request.Capabilities.ChatNotifications = requestCapabilities_capabilities_ChatNotification;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CiscoWebexMeetingsAction = null;
            if (cmdletContext.Capabilities_CiscoWebexMeetingsAction != null)
            {
                requestCapabilities_capabilities_CiscoWebexMeetingsAction = cmdletContext.Capabilities_CiscoWebexMeetingsAction;
            }
            if (requestCapabilities_capabilities_CiscoWebexMeetingsAction != null)
            {
                request.Capabilities.CiscoWebexMeetingsAction = requestCapabilities_capabilities_CiscoWebexMeetingsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CiscoWebexVidcastAction = null;
            if (cmdletContext.Capabilities_CiscoWebexVidcastAction != null)
            {
                requestCapabilities_capabilities_CiscoWebexVidcastAction = cmdletContext.Capabilities_CiscoWebexVidcastAction;
            }
            if (requestCapabilities_capabilities_CiscoWebexVidcastAction != null)
            {
                request.Capabilities.CiscoWebexVidcastAction = requestCapabilities_capabilities_CiscoWebexVidcastAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ClioAction = null;
            if (cmdletContext.Capabilities_ClioAction != null)
            {
                requestCapabilities_capabilities_ClioAction = cmdletContext.Capabilities_ClioAction;
            }
            if (requestCapabilities_capabilities_ClioAction != null)
            {
                request.Capabilities.ClioAction = requestCapabilities_capabilities_ClioAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CodeExecution = null;
            if (cmdletContext.Capabilities_CodeExecution != null)
            {
                requestCapabilities_capabilities_CodeExecution = cmdletContext.Capabilities_CodeExecution;
            }
            if (requestCapabilities_capabilities_CodeExecution != null)
            {
                request.Capabilities.CodeExecution = requestCapabilities_capabilities_CodeExecution;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ComprehendAction = null;
            if (cmdletContext.Capabilities_ComprehendAction != null)
            {
                requestCapabilities_capabilities_ComprehendAction = cmdletContext.Capabilities_ComprehendAction;
            }
            if (requestCapabilities_capabilities_ComprehendAction != null)
            {
                request.Capabilities.ComprehendAction = requestCapabilities_capabilities_ComprehendAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ComprehendMedicalAction = null;
            if (cmdletContext.Capabilities_ComprehendMedicalAction != null)
            {
                requestCapabilities_capabilities_ComprehendMedicalAction = cmdletContext.Capabilities_ComprehendMedicalAction;
            }
            if (requestCapabilities_capabilities_ComprehendMedicalAction != null)
            {
                request.Capabilities.ComprehendMedicalAction = requestCapabilities_capabilities_ComprehendMedicalAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ConfluenceAction = null;
            if (cmdletContext.Capabilities_ConfluenceAction != null)
            {
                requestCapabilities_capabilities_ConfluenceAction = cmdletContext.Capabilities_ConfluenceAction;
            }
            if (requestCapabilities_capabilities_ConfluenceAction != null)
            {
                request.Capabilities.ConfluenceAction = requestCapabilities_capabilities_ConfluenceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ConfluenceKnowledgeBase = null;
            if (cmdletContext.Capabilities_ConfluenceKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ConfluenceKnowledgeBase = cmdletContext.Capabilities_ConfluenceKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ConfluenceKnowledgeBase != null)
            {
                request.Capabilities.ConfluenceKnowledgeBase = requestCapabilities_capabilities_ConfluenceKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAdobeAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_CreateAdobeAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_CreateAdobeAnalyticsDataSource = cmdletContext.Capabilities_CreateAdobeAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_CreateAdobeAnalyticsDataSource != null)
            {
                request.Capabilities.CreateAdobeAnalyticsDataSource = requestCapabilities_capabilities_CreateAdobeAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAWSEventsCentralAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAWSEventsCentralAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAWSEventsCentralAction = cmdletContext.Capabilities_CreateAndUpdateAWSEventsCentralAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAWSEventsCentralAction != null)
            {
                request.Capabilities.CreateAndUpdateAWSEventsCentralAction = requestCapabilities_capabilities_CreateAndUpdateAWSEventsCentralAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAdobeAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAdobeAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAdobeAction = cmdletContext.Capabilities_CreateAndUpdateAdobeAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAdobeAction != null)
            {
                request.Capabilities.CreateAndUpdateAdobeAction = requestCapabilities_capabilities_CreateAndUpdateAdobeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAirtableAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAirtableAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAirtableAction = cmdletContext.Capabilities_CreateAndUpdateAirtableAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAirtableAction != null)
            {
                request.Capabilities.CreateAndUpdateAirtableAction = requestCapabilities_capabilities_CreateAndUpdateAirtableAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockARSAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAmazonBedrockARSAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockARSAction = cmdletContext.Capabilities_CreateAndUpdateAmazonBedrockARSAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockARSAction != null)
            {
                request.Capabilities.CreateAndUpdateAmazonBedrockARSAction = requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockARSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockFSAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAmazonBedrockFSAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockFSAction = cmdletContext.Capabilities_CreateAndUpdateAmazonBedrockFSAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockFSAction != null)
            {
                request.Capabilities.CreateAndUpdateAmazonBedrockFSAction = requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockFSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockKRSAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAmazonBedrockKRSAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockKRSAction = cmdletContext.Capabilities_CreateAndUpdateAmazonBedrockKRSAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockKRSAction != null)
            {
                request.Capabilities.CreateAndUpdateAmazonBedrockKRSAction = requestCapabilities_capabilities_CreateAndUpdateAmazonBedrockKRSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAmazonSThreeAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAmazonSThreeAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAmazonSThreeAction = cmdletContext.Capabilities_CreateAndUpdateAmazonSThreeAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAmazonSThreeAction != null)
            {
                request.Capabilities.CreateAndUpdateAmazonSThreeAction = requestCapabilities_capabilities_CreateAndUpdateAmazonSThreeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAmazonSellingPartnerAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAmazonSellingPartnerAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAmazonSellingPartnerAction = cmdletContext.Capabilities_CreateAndUpdateAmazonSellingPartnerAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAmazonSellingPartnerAction != null)
            {
                request.Capabilities.CreateAndUpdateAmazonSellingPartnerAction = requestCapabilities_capabilities_CreateAndUpdateAmazonSellingPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAmplitudeAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAmplitudeAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAmplitudeAction = cmdletContext.Capabilities_CreateAndUpdateAmplitudeAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAmplitudeAction != null)
            {
                request.Capabilities.CreateAndUpdateAmplitudeAction = requestCapabilities_capabilities_CreateAndUpdateAmplitudeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateApp = null;
            if (cmdletContext.Capabilities_CreateAndUpdateApp != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateApp = cmdletContext.Capabilities_CreateAndUpdateApp;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateApp != null)
            {
                request.Capabilities.CreateAndUpdateApps = requestCapabilities_capabilities_CreateAndUpdateApp;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateAsanaAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateAsanaAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateAsanaAction = cmdletContext.Capabilities_CreateAndUpdateAsanaAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateAsanaAction != null)
            {
                request.Capabilities.CreateAndUpdateAsanaAction = requestCapabilities_capabilities_CreateAndUpdateAsanaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateBambooHRAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateBambooHRAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateBambooHRAction = cmdletContext.Capabilities_CreateAndUpdateBambooHRAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateBambooHRAction != null)
            {
                request.Capabilities.CreateAndUpdateBambooHRAction = requestCapabilities_capabilities_CreateAndUpdateBambooHRAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateBedrockManagedKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateBedrockManagedKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateBedrockManagedKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateBedrockManagedKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateBedrockManagedKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateBeeAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateBeeAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateBeeAction = cmdletContext.Capabilities_CreateAndUpdateBeeAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateBeeAction != null)
            {
                request.Capabilities.CreateAndUpdateBeeAction = requestCapabilities_capabilities_CreateAndUpdateBeeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateBoxAgentAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateBoxAgentAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateBoxAgentAction = cmdletContext.Capabilities_CreateAndUpdateBoxAgentAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateBoxAgentAction != null)
            {
                request.Capabilities.CreateAndUpdateBoxAgentAction = requestCapabilities_capabilities_CreateAndUpdateBoxAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateBoxKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateBoxKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateBoxKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateBoxKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateBoxKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateBoxKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateBoxKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateBrandKit = null;
            if (cmdletContext.Capabilities_CreateAndUpdateBrandKit != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateBrandKit = cmdletContext.Capabilities_CreateAndUpdateBrandKit;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateBrandKit != null)
            {
                request.Capabilities.CreateAndUpdateBrandKit = requestCapabilities_capabilities_CreateAndUpdateBrandKit;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateCanvaAgentAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateCanvaAgentAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateCanvaAgentAction = cmdletContext.Capabilities_CreateAndUpdateCanvaAgentAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateCanvaAgentAction != null)
            {
                request.Capabilities.CreateAndUpdateCanvaAgentAction = requestCapabilities_capabilities_CreateAndUpdateCanvaAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateCiscoWebexMeetingsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateCiscoWebexMeetingsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateCiscoWebexMeetingsAction = cmdletContext.Capabilities_CreateAndUpdateCiscoWebexMeetingsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateCiscoWebexMeetingsAction != null)
            {
                request.Capabilities.CreateAndUpdateCiscoWebexMeetingsAction = requestCapabilities_capabilities_CreateAndUpdateCiscoWebexMeetingsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateCiscoWebexVidcastAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateCiscoWebexVidcastAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateCiscoWebexVidcastAction = cmdletContext.Capabilities_CreateAndUpdateCiscoWebexVidcastAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateCiscoWebexVidcastAction != null)
            {
                request.Capabilities.CreateAndUpdateCiscoWebexVidcastAction = requestCapabilities_capabilities_CreateAndUpdateCiscoWebexVidcastAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateClioAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateClioAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateClioAction = cmdletContext.Capabilities_CreateAndUpdateClioAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateClioAction != null)
            {
                request.Capabilities.CreateAndUpdateClioAction = requestCapabilities_capabilities_CreateAndUpdateClioAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateComprehendAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateComprehendAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateComprehendAction = cmdletContext.Capabilities_CreateAndUpdateComprehendAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateComprehendAction != null)
            {
                request.Capabilities.CreateAndUpdateComprehendAction = requestCapabilities_capabilities_CreateAndUpdateComprehendAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateComprehendMedicalAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateComprehendMedicalAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateComprehendMedicalAction = cmdletContext.Capabilities_CreateAndUpdateComprehendMedicalAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateComprehendMedicalAction != null)
            {
                request.Capabilities.CreateAndUpdateComprehendMedicalAction = requestCapabilities_capabilities_CreateAndUpdateComprehendMedicalAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateConfluenceAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateConfluenceAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateConfluenceAction = cmdletContext.Capabilities_CreateAndUpdateConfluenceAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateConfluenceAction != null)
            {
                request.Capabilities.CreateAndUpdateConfluenceAction = requestCapabilities_capabilities_CreateAndUpdateConfluenceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateConfluenceKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateConfluenceKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateConfluenceKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateConfluenceKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateConfluenceKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateConfluenceKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateConfluenceKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateDashboardEmailReport = null;
            if (cmdletContext.Capabilities_CreateAndUpdateDashboardEmailReport != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateDashboardEmailReport = cmdletContext.Capabilities_CreateAndUpdateDashboardEmailReport;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateDashboardEmailReport != null)
            {
                request.Capabilities.CreateAndUpdateDashboardEmailReports = requestCapabilities_capabilities_CreateAndUpdateDashboardEmailReport;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateDataSource = null;
            if (cmdletContext.Capabilities_CreateAndUpdateDataSource != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateDataSource = cmdletContext.Capabilities_CreateAndUpdateDataSource;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateDataSource != null)
            {
                request.Capabilities.CreateAndUpdateDataSources = requestCapabilities_capabilities_CreateAndUpdateDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateDataset = null;
            if (cmdletContext.Capabilities_CreateAndUpdateDataset != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateDataset = cmdletContext.Capabilities_CreateAndUpdateDataset;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateDataset != null)
            {
                request.Capabilities.CreateAndUpdateDatasets = requestCapabilities_capabilities_CreateAndUpdateDataset;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateDocusignAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateDocusignAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateDocusignAction = cmdletContext.Capabilities_CreateAndUpdateDocusignAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateDocusignAction != null)
            {
                request.Capabilities.CreateAndUpdateDocusignAction = requestCapabilities_capabilities_CreateAndUpdateDocusignAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateDropboxAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateDropboxAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateDropboxAction = cmdletContext.Capabilities_CreateAndUpdateDropboxAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateDropboxAction != null)
            {
                request.Capabilities.CreateAndUpdateDropboxAction = requestCapabilities_capabilities_CreateAndUpdateDropboxAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateDunAndBradstreetAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateDunAndBradstreetAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateDunAndBradstreetAction = cmdletContext.Capabilities_CreateAndUpdateDunAndBradstreetAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateDunAndBradstreetAction != null)
            {
                request.Capabilities.CreateAndUpdateDunAndBradstreetAction = requestCapabilities_capabilities_CreateAndUpdateDunAndBradstreetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateEpiqAIAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateEpiqAIAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateEpiqAIAction = cmdletContext.Capabilities_CreateAndUpdateEpiqAIAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateEpiqAIAction != null)
            {
                request.Capabilities.CreateAndUpdateEpiqAIAction = requestCapabilities_capabilities_CreateAndUpdateEpiqAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateFactSetAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateFactSetAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateFactSetAction = cmdletContext.Capabilities_CreateAndUpdateFactSetAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateFactSetAction != null)
            {
                request.Capabilities.CreateAndUpdateFactSetAction = requestCapabilities_capabilities_CreateAndUpdateFactSetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateFigmaAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateFigmaAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateFigmaAction = cmdletContext.Capabilities_CreateAndUpdateFigmaAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateFigmaAction != null)
            {
                request.Capabilities.CreateAndUpdateFigmaAction = requestCapabilities_capabilities_CreateAndUpdateFigmaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGenericHTTPAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGenericHTTPAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGenericHTTPAction = cmdletContext.Capabilities_CreateAndUpdateGenericHTTPAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGenericHTTPAction != null)
            {
                request.Capabilities.CreateAndUpdateGenericHTTPAction = requestCapabilities_capabilities_CreateAndUpdateGenericHTTPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGithubAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGithubAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGithubAction = cmdletContext.Capabilities_CreateAndUpdateGithubAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGithubAction != null)
            {
                request.Capabilities.CreateAndUpdateGithubAction = requestCapabilities_capabilities_CreateAndUpdateGithubAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGmailAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGmailAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGmailAction = cmdletContext.Capabilities_CreateAndUpdateGmailAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGmailAction != null)
            {
                request.Capabilities.CreateAndUpdateGmailAction = requestCapabilities_capabilities_CreateAndUpdateGmailAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGongAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGongAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGongAction = cmdletContext.Capabilities_CreateAndUpdateGongAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGongAction != null)
            {
                request.Capabilities.CreateAndUpdateGongAction = requestCapabilities_capabilities_CreateAndUpdateGongAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleAnalyticsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleAnalyticsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleAnalyticsAction = cmdletContext.Capabilities_CreateAndUpdateGoogleAnalyticsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleAnalyticsAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleAnalyticsAction = requestCapabilities_capabilities_CreateAndUpdateGoogleAnalyticsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleCalendarAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleCalendarAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleCalendarAction = cmdletContext.Capabilities_CreateAndUpdateGoogleCalendarAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleCalendarAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleCalendarAction = requestCapabilities_capabilities_CreateAndUpdateGoogleCalendarAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleChatAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleChatAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleChatAction = cmdletContext.Capabilities_CreateAndUpdateGoogleChatAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleChatAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleChatAction = requestCapabilities_capabilities_CreateAndUpdateGoogleChatAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleDocsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleDocsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleDocsAction = cmdletContext.Capabilities_CreateAndUpdateGoogleDocsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleDocsAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleDocsAction = requestCapabilities_capabilities_CreateAndUpdateGoogleDocsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleDriveAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleDriveAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleDriveAction = cmdletContext.Capabilities_CreateAndUpdateGoogleDriveAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleDriveAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleDriveAction = requestCapabilities_capabilities_CreateAndUpdateGoogleDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleDriveKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleDriveKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateGoogleDriveKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateGoogleDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleMeetAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleMeetAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleMeetAction = cmdletContext.Capabilities_CreateAndUpdateGoogleMeetAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleMeetAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleMeetAction = requestCapabilities_capabilities_CreateAndUpdateGoogleMeetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleSheetsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleSheetsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleSheetsAction = cmdletContext.Capabilities_CreateAndUpdateGoogleSheetsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleSheetsAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleSheetsAction = requestCapabilities_capabilities_CreateAndUpdateGoogleSheetsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateGoogleSlidesAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateGoogleSlidesAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateGoogleSlidesAction = cmdletContext.Capabilities_CreateAndUpdateGoogleSlidesAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateGoogleSlidesAction != null)
            {
                request.Capabilities.CreateAndUpdateGoogleSlidesAction = requestCapabilities_capabilities_CreateAndUpdateGoogleSlidesAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateHGInsightsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateHGInsightsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateHGInsightsAction = cmdletContext.Capabilities_CreateAndUpdateHGInsightsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateHGInsightsAction != null)
            {
                request.Capabilities.CreateAndUpdateHGInsightsAction = requestCapabilities_capabilities_CreateAndUpdateHGInsightsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateHarveyLegalAIAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateHarveyLegalAIAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateHarveyLegalAIAction = cmdletContext.Capabilities_CreateAndUpdateHarveyLegalAIAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateHarveyLegalAIAction != null)
            {
                request.Capabilities.CreateAndUpdateHarveyLegalAIAction = requestCapabilities_capabilities_CreateAndUpdateHarveyLegalAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateHubspotAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateHubspotAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateHubspotAction = cmdletContext.Capabilities_CreateAndUpdateHubspotAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateHubspotAction != null)
            {
                request.Capabilities.CreateAndUpdateHubspotAction = requestCapabilities_capabilities_CreateAndUpdateHubspotAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateHuggingFaceAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateHuggingFaceAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateHuggingFaceAction = cmdletContext.Capabilities_CreateAndUpdateHuggingFaceAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateHuggingFaceAction != null)
            {
                request.Capabilities.CreateAndUpdateHuggingFaceAction = requestCapabilities_capabilities_CreateAndUpdateHuggingFaceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateIDCKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateIDCKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateIDCKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateIDCKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateIDCKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateIDCKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateIDCKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction = cmdletContext.Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction != null)
            {
                request.Capabilities.CreateAndUpdateInformaticaCatalogDiscoveryAction = requestCapabilities_capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateInformaticaDataExplorerAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateInformaticaDataExplorerAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateInformaticaDataExplorerAction = cmdletContext.Capabilities_CreateAndUpdateInformaticaDataExplorerAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateInformaticaDataExplorerAction != null)
            {
                request.Capabilities.CreateAndUpdateInformaticaDataExplorerAction = requestCapabilities_capabilities_CreateAndUpdateInformaticaDataExplorerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateIntercomAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateIntercomAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateIntercomAction = cmdletContext.Capabilities_CreateAndUpdateIntercomAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateIntercomAction != null)
            {
                request.Capabilities.CreateAndUpdateIntercomAction = requestCapabilities_capabilities_CreateAndUpdateIntercomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateJiraAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateJiraAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateJiraAction = cmdletContext.Capabilities_CreateAndUpdateJiraAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateJiraAction != null)
            {
                request.Capabilities.CreateAndUpdateJiraAction = requestCapabilities_capabilities_CreateAndUpdateJiraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateKnowledgeBases = null;
            if (cmdletContext.Capabilities_CreateAndUpdateKnowledgeBases != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateKnowledgeBases = cmdletContext.Capabilities_CreateAndUpdateKnowledgeBases;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateKnowledgeBases != null)
            {
                request.Capabilities.CreateAndUpdateKnowledgeBases = requestCapabilities_capabilities_CreateAndUpdateKnowledgeBases;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateLegoraAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateLegoraAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateLegoraAction = cmdletContext.Capabilities_CreateAndUpdateLegoraAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateLegoraAction != null)
            {
                request.Capabilities.CreateAndUpdateLegoraAction = requestCapabilities_capabilities_CreateAndUpdateLegoraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateLinearAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateLinearAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateLinearAction = cmdletContext.Capabilities_CreateAndUpdateLinearAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateLinearAction != null)
            {
                request.Capabilities.CreateAndUpdateLinearAction = requestCapabilities_capabilities_CreateAndUpdateLinearAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateLocalMCPAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateLocalMCPAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateLocalMCPAction = cmdletContext.Capabilities_CreateAndUpdateLocalMCPAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateLocalMCPAction != null)
            {
                request.Capabilities.CreateAndUpdateLocalMCPAction = requestCapabilities_capabilities_CreateAndUpdateLocalMCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateMCPAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateMCPAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateMCPAction = cmdletContext.Capabilities_CreateAndUpdateMCPAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateMCPAction != null)
            {
                request.Capabilities.CreateAndUpdateMCPAction = requestCapabilities_capabilities_CreateAndUpdateMCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateMSExchangeAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateMSExchangeAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateMSExchangeAction = cmdletContext.Capabilities_CreateAndUpdateMSExchangeAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateMSExchangeAction != null)
            {
                request.Capabilities.CreateAndUpdateMSExchangeAction = requestCapabilities_capabilities_CreateAndUpdateMSExchangeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateMSTeamsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateMSTeamsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateMSTeamsAction = cmdletContext.Capabilities_CreateAndUpdateMSTeamsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateMSTeamsAction != null)
            {
                request.Capabilities.CreateAndUpdateMSTeamsAction = requestCapabilities_capabilities_CreateAndUpdateMSTeamsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateMetaAdsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateMetaAdsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateMetaAdsAction = cmdletContext.Capabilities_CreateAndUpdateMetaAdsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateMetaAdsAction != null)
            {
                request.Capabilities.CreateAndUpdateMetaAdsAction = requestCapabilities_capabilities_CreateAndUpdateMetaAdsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateMondayAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateMondayAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateMondayAction = cmdletContext.Capabilities_CreateAndUpdateMondayAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateMondayAction != null)
            {
                request.Capabilities.CreateAndUpdateMondayAction = requestCapabilities_capabilities_CreateAndUpdateMondayAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateMoodysAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateMoodysAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateMoodysAction = cmdletContext.Capabilities_CreateAndUpdateMoodysAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateMoodysAction != null)
            {
                request.Capabilities.CreateAndUpdateMoodysAction = requestCapabilities_capabilities_CreateAndUpdateMoodysAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateNetDocumentsAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateNetDocumentsAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateNetDocumentsAction = cmdletContext.Capabilities_CreateAndUpdateNetDocumentsAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateNetDocumentsAction != null)
            {
                request.Capabilities.CreateAndUpdateNetDocumentsAction = requestCapabilities_capabilities_CreateAndUpdateNetDocumentsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateNewRelicAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateNewRelicAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateNewRelicAction = cmdletContext.Capabilities_CreateAndUpdateNewRelicAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateNewRelicAction != null)
            {
                request.Capabilities.CreateAndUpdateNewRelicAction = requestCapabilities_capabilities_CreateAndUpdateNewRelicAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateNotionAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateNotionAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateNotionAction = cmdletContext.Capabilities_CreateAndUpdateNotionAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateNotionAction != null)
            {
                request.Capabilities.CreateAndUpdateNotionAction = requestCapabilities_capabilities_CreateAndUpdateNotionAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateOneDriveAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateOneDriveAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateOneDriveAction = cmdletContext.Capabilities_CreateAndUpdateOneDriveAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateOneDriveAction != null)
            {
                request.Capabilities.CreateAndUpdateOneDriveAction = requestCapabilities_capabilities_CreateAndUpdateOneDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateOneDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateOneDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateOneDriveKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateOneDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateOneDriveKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateOneDriveKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateOneDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateOneNoteAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateOneNoteAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateOneNoteAction = cmdletContext.Capabilities_CreateAndUpdateOneNoteAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateOneNoteAction != null)
            {
                request.Capabilities.CreateAndUpdateOneNoteAction = requestCapabilities_capabilities_CreateAndUpdateOneNoteAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateOpenAPIAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateOpenAPIAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateOpenAPIAction = cmdletContext.Capabilities_CreateAndUpdateOpenAPIAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateOpenAPIAction != null)
            {
                request.Capabilities.CreateAndUpdateOpenAPIAction = requestCapabilities_capabilities_CreateAndUpdateOpenAPIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdatePagerDutyAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdatePagerDutyAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdatePagerDutyAction = cmdletContext.Capabilities_CreateAndUpdatePagerDutyAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdatePagerDutyAction != null)
            {
                request.Capabilities.CreateAndUpdatePagerDutyAction = requestCapabilities_capabilities_CreateAndUpdatePagerDutyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdatePagerDutyAgentAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdatePagerDutyAgentAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdatePagerDutyAgentAction = cmdletContext.Capabilities_CreateAndUpdatePagerDutyAgentAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdatePagerDutyAgentAction != null)
            {
                request.Capabilities.CreateAndUpdatePagerDutyAgentAction = requestCapabilities_capabilities_CreateAndUpdatePagerDutyAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateQBusinessKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateQBusinessKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateQBusinessKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateQBusinessKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateQBusinessKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateQBusinessKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateQBusinessKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateQuickBooksAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateQuickBooksAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateQuickBooksAction = cmdletContext.Capabilities_CreateAndUpdateQuickBooksAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateQuickBooksAction != null)
            {
                request.Capabilities.CreateAndUpdateQuickBooksAction = requestCapabilities_capabilities_CreateAndUpdateQuickBooksAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateS3KnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateS3KnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateS3KnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateS3KnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateS3KnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateS3KnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateS3KnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSAPBillOfMaterialAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSAPBillOfMaterialAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSAPBillOfMaterialAction = cmdletContext.Capabilities_CreateAndUpdateSAPBillOfMaterialAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSAPBillOfMaterialAction != null)
            {
                request.Capabilities.CreateAndUpdateSAPBillOfMaterialAction = requestCapabilities_capabilities_CreateAndUpdateSAPBillOfMaterialAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSAPBusinessPartnerAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSAPBusinessPartnerAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSAPBusinessPartnerAction = cmdletContext.Capabilities_CreateAndUpdateSAPBusinessPartnerAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSAPBusinessPartnerAction != null)
            {
                request.Capabilities.CreateAndUpdateSAPBusinessPartnerAction = requestCapabilities_capabilities_CreateAndUpdateSAPBusinessPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSAPMaterialStockAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSAPMaterialStockAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSAPMaterialStockAction = cmdletContext.Capabilities_CreateAndUpdateSAPMaterialStockAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSAPMaterialStockAction != null)
            {
                request.Capabilities.CreateAndUpdateSAPMaterialStockAction = requestCapabilities_capabilities_CreateAndUpdateSAPMaterialStockAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSAPPhysicalInventoryAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSAPPhysicalInventoryAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSAPPhysicalInventoryAction = cmdletContext.Capabilities_CreateAndUpdateSAPPhysicalInventoryAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSAPPhysicalInventoryAction != null)
            {
                request.Capabilities.CreateAndUpdateSAPPhysicalInventoryAction = requestCapabilities_capabilities_CreateAndUpdateSAPPhysicalInventoryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSAPProductMasterDataAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSAPProductMasterDataAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSAPProductMasterDataAction = cmdletContext.Capabilities_CreateAndUpdateSAPProductMasterDataAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSAPProductMasterDataAction != null)
            {
                request.Capabilities.CreateAndUpdateSAPProductMasterDataAction = requestCapabilities_capabilities_CreateAndUpdateSAPProductMasterDataAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSalesforceAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSalesforceAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSalesforceAction = cmdletContext.Capabilities_CreateAndUpdateSalesforceAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSalesforceAction != null)
            {
                request.Capabilities.CreateAndUpdateSalesforceAction = requestCapabilities_capabilities_CreateAndUpdateSalesforceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSandPGMIAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSandPGMIAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSandPGMIAction = cmdletContext.Capabilities_CreateAndUpdateSandPGMIAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSandPGMIAction != null)
            {
                request.Capabilities.CreateAndUpdateSandPGMIAction = requestCapabilities_capabilities_CreateAndUpdateSandPGMIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSandPGlobalEnergyAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSandPGlobalEnergyAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSandPGlobalEnergyAction = cmdletContext.Capabilities_CreateAndUpdateSandPGlobalEnergyAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSandPGlobalEnergyAction != null)
            {
                request.Capabilities.CreateAndUpdateSandPGlobalEnergyAction = requestCapabilities_capabilities_CreateAndUpdateSandPGlobalEnergyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateServiceNowAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateServiceNowAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateServiceNowAction = cmdletContext.Capabilities_CreateAndUpdateServiceNowAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateServiceNowAction != null)
            {
                request.Capabilities.CreateAndUpdateServiceNowAction = requestCapabilities_capabilities_CreateAndUpdateServiceNowAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSharePointAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSharePointAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSharePointAction = cmdletContext.Capabilities_CreateAndUpdateSharePointAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSharePointAction != null)
            {
                request.Capabilities.CreateAndUpdateSharePointAction = requestCapabilities_capabilities_CreateAndUpdateSharePointAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSharePointKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSharePointKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSharePointKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateSharePointKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSharePointKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateSharePointKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateSharePointKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateShopifyAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateShopifyAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateShopifyAction = cmdletContext.Capabilities_CreateAndUpdateShopifyAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateShopifyAction != null)
            {
                request.Capabilities.CreateAndUpdateShopifyAction = requestCapabilities_capabilities_CreateAndUpdateShopifyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSlackAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSlackAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSlackAction = cmdletContext.Capabilities_CreateAndUpdateSlackAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSlackAction != null)
            {
                request.Capabilities.CreateAndUpdateSlackAction = requestCapabilities_capabilities_CreateAndUpdateSlackAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSmartsheetAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSmartsheetAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSmartsheetAction = cmdletContext.Capabilities_CreateAndUpdateSmartsheetAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSmartsheetAction != null)
            {
                request.Capabilities.CreateAndUpdateSmartsheetAction = requestCapabilities_capabilities_CreateAndUpdateSmartsheetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateSnowFlakeAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateSnowFlakeAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateSnowFlakeAction = cmdletContext.Capabilities_CreateAndUpdateSnowFlakeAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateSnowFlakeAction != null)
            {
                request.Capabilities.CreateAndUpdateSnowFlakeAction = requestCapabilities_capabilities_CreateAndUpdateSnowFlakeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateTableauAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateTableauAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateTableauAction = cmdletContext.Capabilities_CreateAndUpdateTableauAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateTableauAction != null)
            {
                request.Capabilities.CreateAndUpdateTableauAction = requestCapabilities_capabilities_CreateAndUpdateTableauAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateTextractAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateTextractAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateTextractAction = cmdletContext.Capabilities_CreateAndUpdateTextractAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateTextractAction != null)
            {
                request.Capabilities.CreateAndUpdateTextractAction = requestCapabilities_capabilities_CreateAndUpdateTextractAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateTheme = null;
            if (cmdletContext.Capabilities_CreateAndUpdateTheme != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateTheme = cmdletContext.Capabilities_CreateAndUpdateTheme;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateTheme != null)
            {
                request.Capabilities.CreateAndUpdateThemes = requestCapabilities_capabilities_CreateAndUpdateTheme;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateThresholdAlert = null;
            if (cmdletContext.Capabilities_CreateAndUpdateThresholdAlert != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateThresholdAlert = cmdletContext.Capabilities_CreateAndUpdateThresholdAlert;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateThresholdAlert != null)
            {
                request.Capabilities.CreateAndUpdateThresholdAlerts = requestCapabilities_capabilities_CreateAndUpdateThresholdAlert;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateVeriskAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateVeriskAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateVeriskAction = cmdletContext.Capabilities_CreateAndUpdateVeriskAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateVeriskAction != null)
            {
                request.Capabilities.CreateAndUpdateVeriskAction = requestCapabilities_capabilities_CreateAndUpdateVeriskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateVisierAgentAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateVisierAgentAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateVisierAgentAction = cmdletContext.Capabilities_CreateAndUpdateVisierAgentAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateVisierAgentAction != null)
            {
                request.Capabilities.CreateAndUpdateVisierAgentAction = requestCapabilities_capabilities_CreateAndUpdateVisierAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateWebCrawlerKnowledgeBase = null;
            if (cmdletContext.Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateWebCrawlerKnowledgeBase = cmdletContext.Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateWebCrawlerKnowledgeBase != null)
            {
                request.Capabilities.CreateAndUpdateWebCrawlerKnowledgeBase = requestCapabilities_capabilities_CreateAndUpdateWebCrawlerKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateWhatsAppAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateWhatsAppAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateWhatsAppAction = cmdletContext.Capabilities_CreateAndUpdateWhatsAppAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateWhatsAppAction != null)
            {
                request.Capabilities.CreateAndUpdateWhatsAppAction = requestCapabilities_capabilities_CreateAndUpdateWhatsAppAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateZapierAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateZapierAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateZapierAction = cmdletContext.Capabilities_CreateAndUpdateZapierAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateZapierAction != null)
            {
                request.Capabilities.CreateAndUpdateZapierAction = requestCapabilities_capabilities_CreateAndUpdateZapierAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateZendeskAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateZendeskAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateZendeskAction = cmdletContext.Capabilities_CreateAndUpdateZendeskAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateZendeskAction != null)
            {
                request.Capabilities.CreateAndUpdateZendeskAction = requestCapabilities_capabilities_CreateAndUpdateZendeskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateZoomAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateZoomAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateZoomAction = cmdletContext.Capabilities_CreateAndUpdateZoomAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateZoomAction != null)
            {
                request.Capabilities.CreateAndUpdateZoomAction = requestCapabilities_capabilities_CreateAndUpdateZoomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAndUpdateZoomInfoAction = null;
            if (cmdletContext.Capabilities_CreateAndUpdateZoomInfoAction != null)
            {
                requestCapabilities_capabilities_CreateAndUpdateZoomInfoAction = cmdletContext.Capabilities_CreateAndUpdateZoomInfoAction;
            }
            if (requestCapabilities_capabilities_CreateAndUpdateZoomInfoAction != null)
            {
                request.Capabilities.CreateAndUpdateZoomInfoAction = requestCapabilities_capabilities_CreateAndUpdateZoomInfoAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAthenaDataSource = null;
            if (cmdletContext.Capabilities_CreateAthenaDataSource != null)
            {
                requestCapabilities_capabilities_CreateAthenaDataSource = cmdletContext.Capabilities_CreateAthenaDataSource;
            }
            if (requestCapabilities_capabilities_CreateAthenaDataSource != null)
            {
                request.Capabilities.CreateAthenaDataSource = requestCapabilities_capabilities_CreateAthenaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateAuroraDataSource = null;
            if (cmdletContext.Capabilities_CreateAuroraDataSource != null)
            {
                requestCapabilities_capabilities_CreateAuroraDataSource = cmdletContext.Capabilities_CreateAuroraDataSource;
            }
            if (requestCapabilities_capabilities_CreateAuroraDataSource != null)
            {
                request.Capabilities.CreateAuroraDataSource = requestCapabilities_capabilities_CreateAuroraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateChatAgent = null;
            if (cmdletContext.Capabilities_CreateChatAgent != null)
            {
                requestCapabilities_capabilities_CreateChatAgent = cmdletContext.Capabilities_CreateChatAgent;
            }
            if (requestCapabilities_capabilities_CreateChatAgent != null)
            {
                request.Capabilities.CreateChatAgents = requestCapabilities_capabilities_CreateChatAgent;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDashboardExecutiveSummaryWithQ = null;
            if (cmdletContext.Capabilities_CreateDashboardExecutiveSummaryWithQ != null)
            {
                requestCapabilities_capabilities_CreateDashboardExecutiveSummaryWithQ = cmdletContext.Capabilities_CreateDashboardExecutiveSummaryWithQ;
            }
            if (requestCapabilities_capabilities_CreateDashboardExecutiveSummaryWithQ != null)
            {
                request.Capabilities.CreateDashboardExecutiveSummaryWithQ = requestCapabilities_capabilities_CreateDashboardExecutiveSummaryWithQ;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDatabricksDataSource = null;
            if (cmdletContext.Capabilities_CreateDatabricksDataSource != null)
            {
                requestCapabilities_capabilities_CreateDatabricksDataSource = cmdletContext.Capabilities_CreateDatabricksDataSource;
            }
            if (requestCapabilities_capabilities_CreateDatabricksDataSource != null)
            {
                request.Capabilities.CreateDatabricksDataSource = requestCapabilities_capabilities_CreateDatabricksDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDb2DataSource = null;
            if (cmdletContext.Capabilities_CreateDb2DataSource != null)
            {
                requestCapabilities_capabilities_CreateDb2DataSource = cmdletContext.Capabilities_CreateDb2DataSource;
            }
            if (requestCapabilities_capabilities_CreateDb2DataSource != null)
            {
                request.Capabilities.CreateDb2DataSource = requestCapabilities_capabilities_CreateDb2DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDenodoDataSource = null;
            if (cmdletContext.Capabilities_CreateDenodoDataSource != null)
            {
                requestCapabilities_capabilities_CreateDenodoDataSource = cmdletContext.Capabilities_CreateDenodoDataSource;
            }
            if (requestCapabilities_capabilities_CreateDenodoDataSource != null)
            {
                request.Capabilities.CreateDenodoDataSource = requestCapabilities_capabilities_CreateDenodoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDocumentDbDataSource = null;
            if (cmdletContext.Capabilities_CreateDocumentDbDataSource != null)
            {
                requestCapabilities_capabilities_CreateDocumentDbDataSource = cmdletContext.Capabilities_CreateDocumentDbDataSource;
            }
            if (requestCapabilities_capabilities_CreateDocumentDbDataSource != null)
            {
                request.Capabilities.CreateDocumentDbDataSource = requestCapabilities_capabilities_CreateDocumentDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDremioDataSource = null;
            if (cmdletContext.Capabilities_CreateDremioDataSource != null)
            {
                requestCapabilities_capabilities_CreateDremioDataSource = cmdletContext.Capabilities_CreateDremioDataSource;
            }
            if (requestCapabilities_capabilities_CreateDremioDataSource != null)
            {
                request.Capabilities.CreateDremioDataSource = requestCapabilities_capabilities_CreateDremioDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateDynamoDbDataSource = null;
            if (cmdletContext.Capabilities_CreateDynamoDbDataSource != null)
            {
                requestCapabilities_capabilities_CreateDynamoDbDataSource = cmdletContext.Capabilities_CreateDynamoDbDataSource;
            }
            if (requestCapabilities_capabilities_CreateDynamoDbDataSource != null)
            {
                request.Capabilities.CreateDynamoDbDataSource = requestCapabilities_capabilities_CreateDynamoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateExasolDataSource = null;
            if (cmdletContext.Capabilities_CreateExasolDataSource != null)
            {
                requestCapabilities_capabilities_CreateExasolDataSource = cmdletContext.Capabilities_CreateExasolDataSource;
            }
            if (requestCapabilities_capabilities_CreateExasolDataSource != null)
            {
                request.Capabilities.CreateExasolDataSource = requestCapabilities_capabilities_CreateExasolDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateFileDataSource = null;
            if (cmdletContext.Capabilities_CreateFileDataSource != null)
            {
                requestCapabilities_capabilities_CreateFileDataSource = cmdletContext.Capabilities_CreateFileDataSource;
            }
            if (requestCapabilities_capabilities_CreateFileDataSource != null)
            {
                request.Capabilities.CreateFileDataSource = requestCapabilities_capabilities_CreateFileDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateGitHubDataSource = null;
            if (cmdletContext.Capabilities_CreateGitHubDataSource != null)
            {
                requestCapabilities_capabilities_CreateGitHubDataSource = cmdletContext.Capabilities_CreateGitHubDataSource;
            }
            if (requestCapabilities_capabilities_CreateGitHubDataSource != null)
            {
                request.Capabilities.CreateGitHubDataSource = requestCapabilities_capabilities_CreateGitHubDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateGoogleAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_CreateGoogleAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_CreateGoogleAnalyticsDataSource = cmdletContext.Capabilities_CreateGoogleAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_CreateGoogleAnalyticsDataSource != null)
            {
                request.Capabilities.CreateGoogleAnalyticsDataSource = requestCapabilities_capabilities_CreateGoogleAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateGoogleBigQueryDataSource = null;
            if (cmdletContext.Capabilities_CreateGoogleBigQueryDataSource != null)
            {
                requestCapabilities_capabilities_CreateGoogleBigQueryDataSource = cmdletContext.Capabilities_CreateGoogleBigQueryDataSource;
            }
            if (requestCapabilities_capabilities_CreateGoogleBigQueryDataSource != null)
            {
                request.Capabilities.CreateGoogleBigQueryDataSource = requestCapabilities_capabilities_CreateGoogleBigQueryDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateGoogleSheetsDataSource = null;
            if (cmdletContext.Capabilities_CreateGoogleSheetsDataSource != null)
            {
                requestCapabilities_capabilities_CreateGoogleSheetsDataSource = cmdletContext.Capabilities_CreateGoogleSheetsDataSource;
            }
            if (requestCapabilities_capabilities_CreateGoogleSheetsDataSource != null)
            {
                request.Capabilities.CreateGoogleSheetsDataSource = requestCapabilities_capabilities_CreateGoogleSheetsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateImpalaDataSource = null;
            if (cmdletContext.Capabilities_CreateImpalaDataSource != null)
            {
                requestCapabilities_capabilities_CreateImpalaDataSource = cmdletContext.Capabilities_CreateImpalaDataSource;
            }
            if (requestCapabilities_capabilities_CreateImpalaDataSource != null)
            {
                request.Capabilities.CreateImpalaDataSource = requestCapabilities_capabilities_CreateImpalaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateJiraDataSource = null;
            if (cmdletContext.Capabilities_CreateJiraDataSource != null)
            {
                requestCapabilities_capabilities_CreateJiraDataSource = cmdletContext.Capabilities_CreateJiraDataSource;
            }
            if (requestCapabilities_capabilities_CreateJiraDataSource != null)
            {
                request.Capabilities.CreateJiraDataSource = requestCapabilities_capabilities_CreateJiraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateMariaDbDataSource = null;
            if (cmdletContext.Capabilities_CreateMariaDbDataSource != null)
            {
                requestCapabilities_capabilities_CreateMariaDbDataSource = cmdletContext.Capabilities_CreateMariaDbDataSource;
            }
            if (requestCapabilities_capabilities_CreateMariaDbDataSource != null)
            {
                request.Capabilities.CreateMariaDbDataSource = requestCapabilities_capabilities_CreateMariaDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateMongoAtlasDataSource = null;
            if (cmdletContext.Capabilities_CreateMongoAtlasDataSource != null)
            {
                requestCapabilities_capabilities_CreateMongoAtlasDataSource = cmdletContext.Capabilities_CreateMongoAtlasDataSource;
            }
            if (requestCapabilities_capabilities_CreateMongoAtlasDataSource != null)
            {
                request.Capabilities.CreateMongoAtlasDataSource = requestCapabilities_capabilities_CreateMongoAtlasDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateMongoDbDataSource = null;
            if (cmdletContext.Capabilities_CreateMongoDbDataSource != null)
            {
                requestCapabilities_capabilities_CreateMongoDbDataSource = cmdletContext.Capabilities_CreateMongoDbDataSource;
            }
            if (requestCapabilities_capabilities_CreateMongoDbDataSource != null)
            {
                request.Capabilities.CreateMongoDbDataSource = requestCapabilities_capabilities_CreateMongoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateMySqlDataSource = null;
            if (cmdletContext.Capabilities_CreateMySqlDataSource != null)
            {
                requestCapabilities_capabilities_CreateMySqlDataSource = cmdletContext.Capabilities_CreateMySqlDataSource;
            }
            if (requestCapabilities_capabilities_CreateMySqlDataSource != null)
            {
                request.Capabilities.CreateMySqlDataSource = requestCapabilities_capabilities_CreateMySqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateOpenSearchDataSource = null;
            if (cmdletContext.Capabilities_CreateOpenSearchDataSource != null)
            {
                requestCapabilities_capabilities_CreateOpenSearchDataSource = cmdletContext.Capabilities_CreateOpenSearchDataSource;
            }
            if (requestCapabilities_capabilities_CreateOpenSearchDataSource != null)
            {
                request.Capabilities.CreateOpenSearchDataSource = requestCapabilities_capabilities_CreateOpenSearchDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateOracleDataSource = null;
            if (cmdletContext.Capabilities_CreateOracleDataSource != null)
            {
                requestCapabilities_capabilities_CreateOracleDataSource = cmdletContext.Capabilities_CreateOracleDataSource;
            }
            if (requestCapabilities_capabilities_CreateOracleDataSource != null)
            {
                request.Capabilities.CreateOracleDataSource = requestCapabilities_capabilities_CreateOracleDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreatePayPalDataSource = null;
            if (cmdletContext.Capabilities_CreatePayPalDataSource != null)
            {
                requestCapabilities_capabilities_CreatePayPalDataSource = cmdletContext.Capabilities_CreatePayPalDataSource;
            }
            if (requestCapabilities_capabilities_CreatePayPalDataSource != null)
            {
                request.Capabilities.CreatePayPalDataSource = requestCapabilities_capabilities_CreatePayPalDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreatePostgreSqlDataSource = null;
            if (cmdletContext.Capabilities_CreatePostgreSqlDataSource != null)
            {
                requestCapabilities_capabilities_CreatePostgreSqlDataSource = cmdletContext.Capabilities_CreatePostgreSqlDataSource;
            }
            if (requestCapabilities_capabilities_CreatePostgreSqlDataSource != null)
            {
                request.Capabilities.CreatePostgreSqlDataSource = requestCapabilities_capabilities_CreatePostgreSqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreatePrestoDataSource = null;
            if (cmdletContext.Capabilities_CreatePrestoDataSource != null)
            {
                requestCapabilities_capabilities_CreatePrestoDataSource = cmdletContext.Capabilities_CreatePrestoDataSource;
            }
            if (requestCapabilities_capabilities_CreatePrestoDataSource != null)
            {
                request.Capabilities.CreatePrestoDataSource = requestCapabilities_capabilities_CreatePrestoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateRadiantDataSource = null;
            if (cmdletContext.Capabilities_CreateRadiantDataSource != null)
            {
                requestCapabilities_capabilities_CreateRadiantDataSource = cmdletContext.Capabilities_CreateRadiantDataSource;
            }
            if (requestCapabilities_capabilities_CreateRadiantDataSource != null)
            {
                request.Capabilities.CreateRadiantDataSource = requestCapabilities_capabilities_CreateRadiantDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateRdsDataSource = null;
            if (cmdletContext.Capabilities_CreateRdsDataSource != null)
            {
                requestCapabilities_capabilities_CreateRdsDataSource = cmdletContext.Capabilities_CreateRdsDataSource;
            }
            if (requestCapabilities_capabilities_CreateRdsDataSource != null)
            {
                request.Capabilities.CreateRdsDataSource = requestCapabilities_capabilities_CreateRdsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateRedshiftAutoDiscoveredDataSource = null;
            if (cmdletContext.Capabilities_CreateRedshiftAutoDiscoveredDataSource != null)
            {
                requestCapabilities_capabilities_CreateRedshiftAutoDiscoveredDataSource = cmdletContext.Capabilities_CreateRedshiftAutoDiscoveredDataSource;
            }
            if (requestCapabilities_capabilities_CreateRedshiftAutoDiscoveredDataSource != null)
            {
                request.Capabilities.CreateRedshiftAutoDiscoveredDataSource = requestCapabilities_capabilities_CreateRedshiftAutoDiscoveredDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateRedshiftManualDataSource = null;
            if (cmdletContext.Capabilities_CreateRedshiftManualDataSource != null)
            {
                requestCapabilities_capabilities_CreateRedshiftManualDataSource = cmdletContext.Capabilities_CreateRedshiftManualDataSource;
            }
            if (requestCapabilities_capabilities_CreateRedshiftManualDataSource != null)
            {
                request.Capabilities.CreateRedshiftManualDataSource = requestCapabilities_capabilities_CreateRedshiftManualDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateS3AnalyticsDataSource = null;
            if (cmdletContext.Capabilities_CreateS3AnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_CreateS3AnalyticsDataSource = cmdletContext.Capabilities_CreateS3AnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_CreateS3AnalyticsDataSource != null)
            {
                request.Capabilities.CreateS3AnalyticsDataSource = requestCapabilities_capabilities_CreateS3AnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateS3DataSource = null;
            if (cmdletContext.Capabilities_CreateS3DataSource != null)
            {
                requestCapabilities_capabilities_CreateS3DataSource = cmdletContext.Capabilities_CreateS3DataSource;
            }
            if (requestCapabilities_capabilities_CreateS3DataSource != null)
            {
                request.Capabilities.CreateS3DataSource = requestCapabilities_capabilities_CreateS3DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateS3TablesDataSource = null;
            if (cmdletContext.Capabilities_CreateS3TablesDataSource != null)
            {
                requestCapabilities_capabilities_CreateS3TablesDataSource = cmdletContext.Capabilities_CreateS3TablesDataSource;
            }
            if (requestCapabilities_capabilities_CreateS3TablesDataSource != null)
            {
                request.Capabilities.CreateS3TablesDataSource = requestCapabilities_capabilities_CreateS3TablesDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSPICEDataset = null;
            if (cmdletContext.Capabilities_CreateSPICEDataset != null)
            {
                requestCapabilities_capabilities_CreateSPICEDataset = cmdletContext.Capabilities_CreateSPICEDataset;
            }
            if (requestCapabilities_capabilities_CreateSPICEDataset != null)
            {
                request.Capabilities.CreateSPICEDataset = requestCapabilities_capabilities_CreateSPICEDataset;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSalesforceDataSource = null;
            if (cmdletContext.Capabilities_CreateSalesforceDataSource != null)
            {
                requestCapabilities_capabilities_CreateSalesforceDataSource = cmdletContext.Capabilities_CreateSalesforceDataSource;
            }
            if (requestCapabilities_capabilities_CreateSalesforceDataSource != null)
            {
                request.Capabilities.CreateSalesforceDataSource = requestCapabilities_capabilities_CreateSalesforceDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSapHanaDataSource = null;
            if (cmdletContext.Capabilities_CreateSapHanaDataSource != null)
            {
                requestCapabilities_capabilities_CreateSapHanaDataSource = cmdletContext.Capabilities_CreateSapHanaDataSource;
            }
            if (requestCapabilities_capabilities_CreateSapHanaDataSource != null)
            {
                request.Capabilities.CreateSapHanaDataSource = requestCapabilities_capabilities_CreateSapHanaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateServiceNowDataSource = null;
            if (cmdletContext.Capabilities_CreateServiceNowDataSource != null)
            {
                requestCapabilities_capabilities_CreateServiceNowDataSource = cmdletContext.Capabilities_CreateServiceNowDataSource;
            }
            if (requestCapabilities_capabilities_CreateServiceNowDataSource != null)
            {
                request.Capabilities.CreateServiceNowDataSource = requestCapabilities_capabilities_CreateServiceNowDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSharedFolder = null;
            if (cmdletContext.Capabilities_CreateSharedFolder != null)
            {
                requestCapabilities_capabilities_CreateSharedFolder = cmdletContext.Capabilities_CreateSharedFolder;
            }
            if (requestCapabilities_capabilities_CreateSharedFolder != null)
            {
                request.Capabilities.CreateSharedFolders = requestCapabilities_capabilities_CreateSharedFolder;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSnowflakeDataSource = null;
            if (cmdletContext.Capabilities_CreateSnowflakeDataSource != null)
            {
                requestCapabilities_capabilities_CreateSnowflakeDataSource = cmdletContext.Capabilities_CreateSnowflakeDataSource;
            }
            if (requestCapabilities_capabilities_CreateSnowflakeDataSource != null)
            {
                request.Capabilities.CreateSnowflakeDataSource = requestCapabilities_capabilities_CreateSnowflakeDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSpace = null;
            if (cmdletContext.Capabilities_CreateSpace != null)
            {
                requestCapabilities_capabilities_CreateSpace = cmdletContext.Capabilities_CreateSpace;
            }
            if (requestCapabilities_capabilities_CreateSpace != null)
            {
                request.Capabilities.CreateSpaces = requestCapabilities_capabilities_CreateSpace;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSparkDataSource = null;
            if (cmdletContext.Capabilities_CreateSparkDataSource != null)
            {
                requestCapabilities_capabilities_CreateSparkDataSource = cmdletContext.Capabilities_CreateSparkDataSource;
            }
            if (requestCapabilities_capabilities_CreateSparkDataSource != null)
            {
                request.Capabilities.CreateSparkDataSource = requestCapabilities_capabilities_CreateSparkDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSqlServerDataSource = null;
            if (cmdletContext.Capabilities_CreateSqlServerDataSource != null)
            {
                requestCapabilities_capabilities_CreateSqlServerDataSource = cmdletContext.Capabilities_CreateSqlServerDataSource;
            }
            if (requestCapabilities_capabilities_CreateSqlServerDataSource != null)
            {
                request.Capabilities.CreateSqlServerDataSource = requestCapabilities_capabilities_CreateSqlServerDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateSquareDataSource = null;
            if (cmdletContext.Capabilities_CreateSquareDataSource != null)
            {
                requestCapabilities_capabilities_CreateSquareDataSource = cmdletContext.Capabilities_CreateSquareDataSource;
            }
            if (requestCapabilities_capabilities_CreateSquareDataSource != null)
            {
                request.Capabilities.CreateSquareDataSource = requestCapabilities_capabilities_CreateSquareDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateStarburstDataSource = null;
            if (cmdletContext.Capabilities_CreateStarburstDataSource != null)
            {
                requestCapabilities_capabilities_CreateStarburstDataSource = cmdletContext.Capabilities_CreateStarburstDataSource;
            }
            if (requestCapabilities_capabilities_CreateStarburstDataSource != null)
            {
                request.Capabilities.CreateStarburstDataSource = requestCapabilities_capabilities_CreateStarburstDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateTeradataDataSource = null;
            if (cmdletContext.Capabilities_CreateTeradataDataSource != null)
            {
                requestCapabilities_capabilities_CreateTeradataDataSource = cmdletContext.Capabilities_CreateTeradataDataSource;
            }
            if (requestCapabilities_capabilities_CreateTeradataDataSource != null)
            {
                request.Capabilities.CreateTeradataDataSource = requestCapabilities_capabilities_CreateTeradataDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateTimestreamDataSource = null;
            if (cmdletContext.Capabilities_CreateTimestreamDataSource != null)
            {
                requestCapabilities_capabilities_CreateTimestreamDataSource = cmdletContext.Capabilities_CreateTimestreamDataSource;
            }
            if (requestCapabilities_capabilities_CreateTimestreamDataSource != null)
            {
                request.Capabilities.CreateTimestreamDataSource = requestCapabilities_capabilities_CreateTimestreamDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateTrinoDataSource = null;
            if (cmdletContext.Capabilities_CreateTrinoDataSource != null)
            {
                requestCapabilities_capabilities_CreateTrinoDataSource = cmdletContext.Capabilities_CreateTrinoDataSource;
            }
            if (requestCapabilities_capabilities_CreateTrinoDataSource != null)
            {
                request.Capabilities.CreateTrinoDataSource = requestCapabilities_capabilities_CreateTrinoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_CreateTwitterDataSource = null;
            if (cmdletContext.Capabilities_CreateTwitterDataSource != null)
            {
                requestCapabilities_capabilities_CreateTwitterDataSource = cmdletContext.Capabilities_CreateTwitterDataSource;
            }
            if (requestCapabilities_capabilities_CreateTwitterDataSource != null)
            {
                request.Capabilities.CreateTwitterDataSource = requestCapabilities_capabilities_CreateTwitterDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Dashboard = null;
            if (cmdletContext.Capabilities_Dashboard != null)
            {
                requestCapabilities_capabilities_Dashboard = cmdletContext.Capabilities_Dashboard;
            }
            if (requestCapabilities_capabilities_Dashboard != null)
            {
                request.Capabilities.Dashboard = requestCapabilities_capabilities_Dashboard;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DatabricksDataSource = null;
            if (cmdletContext.Capabilities_DatabricksDataSource != null)
            {
                requestCapabilities_capabilities_DatabricksDataSource = cmdletContext.Capabilities_DatabricksDataSource;
            }
            if (requestCapabilities_capabilities_DatabricksDataSource != null)
            {
                request.Capabilities.DatabricksDataSource = requestCapabilities_capabilities_DatabricksDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Db2DataSource = null;
            if (cmdletContext.Capabilities_Db2DataSource != null)
            {
                requestCapabilities_capabilities_Db2DataSource = cmdletContext.Capabilities_Db2DataSource;
            }
            if (requestCapabilities_capabilities_Db2DataSource != null)
            {
                request.Capabilities.Db2DataSource = requestCapabilities_capabilities_Db2DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DenodoDataSource = null;
            if (cmdletContext.Capabilities_DenodoDataSource != null)
            {
                requestCapabilities_capabilities_DenodoDataSource = cmdletContext.Capabilities_DenodoDataSource;
            }
            if (requestCapabilities_capabilities_DenodoDataSource != null)
            {
                request.Capabilities.DenodoDataSource = requestCapabilities_capabilities_DenodoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DocumentDbDataSource = null;
            if (cmdletContext.Capabilities_DocumentDbDataSource != null)
            {
                requestCapabilities_capabilities_DocumentDbDataSource = cmdletContext.Capabilities_DocumentDbDataSource;
            }
            if (requestCapabilities_capabilities_DocumentDbDataSource != null)
            {
                request.Capabilities.DocumentDbDataSource = requestCapabilities_capabilities_DocumentDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DocusignAction = null;
            if (cmdletContext.Capabilities_DocusignAction != null)
            {
                requestCapabilities_capabilities_DocusignAction = cmdletContext.Capabilities_DocusignAction;
            }
            if (requestCapabilities_capabilities_DocusignAction != null)
            {
                request.Capabilities.DocusignAction = requestCapabilities_capabilities_DocusignAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DremioDataSource = null;
            if (cmdletContext.Capabilities_DremioDataSource != null)
            {
                requestCapabilities_capabilities_DremioDataSource = cmdletContext.Capabilities_DremioDataSource;
            }
            if (requestCapabilities_capabilities_DremioDataSource != null)
            {
                request.Capabilities.DremioDataSource = requestCapabilities_capabilities_DremioDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DropboxAction = null;
            if (cmdletContext.Capabilities_DropboxAction != null)
            {
                requestCapabilities_capabilities_DropboxAction = cmdletContext.Capabilities_DropboxAction;
            }
            if (requestCapabilities_capabilities_DropboxAction != null)
            {
                request.Capabilities.DropboxAction = requestCapabilities_capabilities_DropboxAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DunAndBradstreetAction = null;
            if (cmdletContext.Capabilities_DunAndBradstreetAction != null)
            {
                requestCapabilities_capabilities_DunAndBradstreetAction = cmdletContext.Capabilities_DunAndBradstreetAction;
            }
            if (requestCapabilities_capabilities_DunAndBradstreetAction != null)
            {
                request.Capabilities.DunAndBradstreetAction = requestCapabilities_capabilities_DunAndBradstreetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_DynamoDbDataSource = null;
            if (cmdletContext.Capabilities_DynamoDbDataSource != null)
            {
                requestCapabilities_capabilities_DynamoDbDataSource = cmdletContext.Capabilities_DynamoDbDataSource;
            }
            if (requestCapabilities_capabilities_DynamoDbDataSource != null)
            {
                request.Capabilities.DynamoDbDataSource = requestCapabilities_capabilities_DynamoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_EditVisualWithQ = null;
            if (cmdletContext.Capabilities_EditVisualWithQ != null)
            {
                requestCapabilities_capabilities_EditVisualWithQ = cmdletContext.Capabilities_EditVisualWithQ;
            }
            if (requestCapabilities_capabilities_EditVisualWithQ != null)
            {
                request.Capabilities.EditVisualWithQ = requestCapabilities_capabilities_EditVisualWithQ;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_EngramBuilder = null;
            if (cmdletContext.Capabilities_EngramBuilder != null)
            {
                requestCapabilities_capabilities_EngramBuilder = cmdletContext.Capabilities_EngramBuilder;
            }
            if (requestCapabilities_capabilities_EngramBuilder != null)
            {
                request.Capabilities.EngramBuilder = requestCapabilities_capabilities_EngramBuilder;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_EpiqAIAction = null;
            if (cmdletContext.Capabilities_EpiqAIAction != null)
            {
                requestCapabilities_capabilities_EpiqAIAction = cmdletContext.Capabilities_EpiqAIAction;
            }
            if (requestCapabilities_capabilities_EpiqAIAction != null)
            {
                request.Capabilities.EpiqAIAction = requestCapabilities_capabilities_EpiqAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExasolDataSource = null;
            if (cmdletContext.Capabilities_ExasolDataSource != null)
            {
                requestCapabilities_capabilities_ExasolDataSource = cmdletContext.Capabilities_ExasolDataSource;
            }
            if (requestCapabilities_capabilities_ExasolDataSource != null)
            {
                request.Capabilities.ExasolDataSource = requestCapabilities_capabilities_ExasolDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExportToCsv = null;
            if (cmdletContext.Capabilities_ExportToCsv != null)
            {
                requestCapabilities_capabilities_ExportToCsv = cmdletContext.Capabilities_ExportToCsv;
            }
            if (requestCapabilities_capabilities_ExportToCsv != null)
            {
                request.Capabilities.ExportToCsv = requestCapabilities_capabilities_ExportToCsv;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExportToCsvInScheduledReport = null;
            if (cmdletContext.Capabilities_ExportToCsvInScheduledReport != null)
            {
                requestCapabilities_capabilities_ExportToCsvInScheduledReport = cmdletContext.Capabilities_ExportToCsvInScheduledReport;
            }
            if (requestCapabilities_capabilities_ExportToCsvInScheduledReport != null)
            {
                request.Capabilities.ExportToCsvInScheduledReports = requestCapabilities_capabilities_ExportToCsvInScheduledReport;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExportToExcel = null;
            if (cmdletContext.Capabilities_ExportToExcel != null)
            {
                requestCapabilities_capabilities_ExportToExcel = cmdletContext.Capabilities_ExportToExcel;
            }
            if (requestCapabilities_capabilities_ExportToExcel != null)
            {
                request.Capabilities.ExportToExcel = requestCapabilities_capabilities_ExportToExcel;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExportToExcelInScheduledReport = null;
            if (cmdletContext.Capabilities_ExportToExcelInScheduledReport != null)
            {
                requestCapabilities_capabilities_ExportToExcelInScheduledReport = cmdletContext.Capabilities_ExportToExcelInScheduledReport;
            }
            if (requestCapabilities_capabilities_ExportToExcelInScheduledReport != null)
            {
                request.Capabilities.ExportToExcelInScheduledReports = requestCapabilities_capabilities_ExportToExcelInScheduledReport;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExportToPdf = null;
            if (cmdletContext.Capabilities_ExportToPdf != null)
            {
                requestCapabilities_capabilities_ExportToPdf = cmdletContext.Capabilities_ExportToPdf;
            }
            if (requestCapabilities_capabilities_ExportToPdf != null)
            {
                request.Capabilities.ExportToPdf = requestCapabilities_capabilities_ExportToPdf;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ExportToPdfInScheduledReport = null;
            if (cmdletContext.Capabilities_ExportToPdfInScheduledReport != null)
            {
                requestCapabilities_capabilities_ExportToPdfInScheduledReport = cmdletContext.Capabilities_ExportToPdfInScheduledReport;
            }
            if (requestCapabilities_capabilities_ExportToPdfInScheduledReport != null)
            {
                request.Capabilities.ExportToPdfInScheduledReports = requestCapabilities_capabilities_ExportToPdfInScheduledReport;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Extension = null;
            if (cmdletContext.Capabilities_Extension != null)
            {
                requestCapabilities_capabilities_Extension = cmdletContext.Capabilities_Extension;
            }
            if (requestCapabilities_capabilities_Extension != null)
            {
                request.Capabilities.Extension = requestCapabilities_capabilities_Extension;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_FactSetAction = null;
            if (cmdletContext.Capabilities_FactSetAction != null)
            {
                requestCapabilities_capabilities_FactSetAction = cmdletContext.Capabilities_FactSetAction;
            }
            if (requestCapabilities_capabilities_FactSetAction != null)
            {
                request.Capabilities.FactSetAction = requestCapabilities_capabilities_FactSetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_FigmaAction = null;
            if (cmdletContext.Capabilities_FigmaAction != null)
            {
                requestCapabilities_capabilities_FigmaAction = cmdletContext.Capabilities_FigmaAction;
            }
            if (requestCapabilities_capabilities_FigmaAction != null)
            {
                request.Capabilities.FigmaAction = requestCapabilities_capabilities_FigmaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_FileDataSource = null;
            if (cmdletContext.Capabilities_FileDataSource != null)
            {
                requestCapabilities_capabilities_FileDataSource = cmdletContext.Capabilities_FileDataSource;
            }
            if (requestCapabilities_capabilities_FileDataSource != null)
            {
                request.Capabilities.FileDataSource = requestCapabilities_capabilities_FileDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Flow = null;
            if (cmdletContext.Capabilities_Flow != null)
            {
                requestCapabilities_capabilities_Flow = cmdletContext.Capabilities_Flow;
            }
            if (requestCapabilities_capabilities_Flow != null)
            {
                request.Capabilities.Flow = requestCapabilities_capabilities_Flow;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GenerateAnalyses = null;
            if (cmdletContext.Capabilities_GenerateAnalyses != null)
            {
                requestCapabilities_capabilities_GenerateAnalyses = cmdletContext.Capabilities_GenerateAnalyses;
            }
            if (requestCapabilities_capabilities_GenerateAnalyses != null)
            {
                request.Capabilities.GenerateAnalyses = requestCapabilities_capabilities_GenerateAnalyses;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GenericHTTPAction = null;
            if (cmdletContext.Capabilities_GenericHTTPAction != null)
            {
                requestCapabilities_capabilities_GenericHTTPAction = cmdletContext.Capabilities_GenericHTTPAction;
            }
            if (requestCapabilities_capabilities_GenericHTTPAction != null)
            {
                request.Capabilities.GenericHTTPAction = requestCapabilities_capabilities_GenericHTTPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GitHubDataSource = null;
            if (cmdletContext.Capabilities_GitHubDataSource != null)
            {
                requestCapabilities_capabilities_GitHubDataSource = cmdletContext.Capabilities_GitHubDataSource;
            }
            if (requestCapabilities_capabilities_GitHubDataSource != null)
            {
                request.Capabilities.GitHubDataSource = requestCapabilities_capabilities_GitHubDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GithubAction = null;
            if (cmdletContext.Capabilities_GithubAction != null)
            {
                requestCapabilities_capabilities_GithubAction = cmdletContext.Capabilities_GithubAction;
            }
            if (requestCapabilities_capabilities_GithubAction != null)
            {
                request.Capabilities.GithubAction = requestCapabilities_capabilities_GithubAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GmailAction = null;
            if (cmdletContext.Capabilities_GmailAction != null)
            {
                requestCapabilities_capabilities_GmailAction = cmdletContext.Capabilities_GmailAction;
            }
            if (requestCapabilities_capabilities_GmailAction != null)
            {
                request.Capabilities.GmailAction = requestCapabilities_capabilities_GmailAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GongAction = null;
            if (cmdletContext.Capabilities_GongAction != null)
            {
                requestCapabilities_capabilities_GongAction = cmdletContext.Capabilities_GongAction;
            }
            if (requestCapabilities_capabilities_GongAction != null)
            {
                request.Capabilities.GongAction = requestCapabilities_capabilities_GongAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleAnalyticsAction = null;
            if (cmdletContext.Capabilities_GoogleAnalyticsAction != null)
            {
                requestCapabilities_capabilities_GoogleAnalyticsAction = cmdletContext.Capabilities_GoogleAnalyticsAction;
            }
            if (requestCapabilities_capabilities_GoogleAnalyticsAction != null)
            {
                request.Capabilities.GoogleAnalyticsAction = requestCapabilities_capabilities_GoogleAnalyticsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_GoogleAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_GoogleAnalyticsDataSource = cmdletContext.Capabilities_GoogleAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_GoogleAnalyticsDataSource != null)
            {
                request.Capabilities.GoogleAnalyticsDataSource = requestCapabilities_capabilities_GoogleAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleBigQueryDataSource = null;
            if (cmdletContext.Capabilities_GoogleBigQueryDataSource != null)
            {
                requestCapabilities_capabilities_GoogleBigQueryDataSource = cmdletContext.Capabilities_GoogleBigQueryDataSource;
            }
            if (requestCapabilities_capabilities_GoogleBigQueryDataSource != null)
            {
                request.Capabilities.GoogleBigQueryDataSource = requestCapabilities_capabilities_GoogleBigQueryDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleCalendarAction = null;
            if (cmdletContext.Capabilities_GoogleCalendarAction != null)
            {
                requestCapabilities_capabilities_GoogleCalendarAction = cmdletContext.Capabilities_GoogleCalendarAction;
            }
            if (requestCapabilities_capabilities_GoogleCalendarAction != null)
            {
                request.Capabilities.GoogleCalendarAction = requestCapabilities_capabilities_GoogleCalendarAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleChatAction = null;
            if (cmdletContext.Capabilities_GoogleChatAction != null)
            {
                requestCapabilities_capabilities_GoogleChatAction = cmdletContext.Capabilities_GoogleChatAction;
            }
            if (requestCapabilities_capabilities_GoogleChatAction != null)
            {
                request.Capabilities.GoogleChatAction = requestCapabilities_capabilities_GoogleChatAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleDocsAction = null;
            if (cmdletContext.Capabilities_GoogleDocsAction != null)
            {
                requestCapabilities_capabilities_GoogleDocsAction = cmdletContext.Capabilities_GoogleDocsAction;
            }
            if (requestCapabilities_capabilities_GoogleDocsAction != null)
            {
                request.Capabilities.GoogleDocsAction = requestCapabilities_capabilities_GoogleDocsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleDriveAction = null;
            if (cmdletContext.Capabilities_GoogleDriveAction != null)
            {
                requestCapabilities_capabilities_GoogleDriveAction = cmdletContext.Capabilities_GoogleDriveAction;
            }
            if (requestCapabilities_capabilities_GoogleDriveAction != null)
            {
                request.Capabilities.GoogleDriveAction = requestCapabilities_capabilities_GoogleDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_GoogleDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_GoogleDriveKnowledgeBase = cmdletContext.Capabilities_GoogleDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_GoogleDriveKnowledgeBase != null)
            {
                request.Capabilities.GoogleDriveKnowledgeBase = requestCapabilities_capabilities_GoogleDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleMeetAction = null;
            if (cmdletContext.Capabilities_GoogleMeetAction != null)
            {
                requestCapabilities_capabilities_GoogleMeetAction = cmdletContext.Capabilities_GoogleMeetAction;
            }
            if (requestCapabilities_capabilities_GoogleMeetAction != null)
            {
                request.Capabilities.GoogleMeetAction = requestCapabilities_capabilities_GoogleMeetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleSheetsAction = null;
            if (cmdletContext.Capabilities_GoogleSheetsAction != null)
            {
                requestCapabilities_capabilities_GoogleSheetsAction = cmdletContext.Capabilities_GoogleSheetsAction;
            }
            if (requestCapabilities_capabilities_GoogleSheetsAction != null)
            {
                request.Capabilities.GoogleSheetsAction = requestCapabilities_capabilities_GoogleSheetsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleSheetsDataSource = null;
            if (cmdletContext.Capabilities_GoogleSheetsDataSource != null)
            {
                requestCapabilities_capabilities_GoogleSheetsDataSource = cmdletContext.Capabilities_GoogleSheetsDataSource;
            }
            if (requestCapabilities_capabilities_GoogleSheetsDataSource != null)
            {
                request.Capabilities.GoogleSheetsDataSource = requestCapabilities_capabilities_GoogleSheetsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_GoogleSlidesAction = null;
            if (cmdletContext.Capabilities_GoogleSlidesAction != null)
            {
                requestCapabilities_capabilities_GoogleSlidesAction = cmdletContext.Capabilities_GoogleSlidesAction;
            }
            if (requestCapabilities_capabilities_GoogleSlidesAction != null)
            {
                request.Capabilities.GoogleSlidesAction = requestCapabilities_capabilities_GoogleSlidesAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_HGInsightsAction = null;
            if (cmdletContext.Capabilities_HGInsightsAction != null)
            {
                requestCapabilities_capabilities_HGInsightsAction = cmdletContext.Capabilities_HGInsightsAction;
            }
            if (requestCapabilities_capabilities_HGInsightsAction != null)
            {
                request.Capabilities.HGInsightsAction = requestCapabilities_capabilities_HGInsightsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_HarveyLegalAIAction = null;
            if (cmdletContext.Capabilities_HarveyLegalAIAction != null)
            {
                requestCapabilities_capabilities_HarveyLegalAIAction = cmdletContext.Capabilities_HarveyLegalAIAction;
            }
            if (requestCapabilities_capabilities_HarveyLegalAIAction != null)
            {
                request.Capabilities.HarveyLegalAIAction = requestCapabilities_capabilities_HarveyLegalAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_HubspotAction = null;
            if (cmdletContext.Capabilities_HubspotAction != null)
            {
                requestCapabilities_capabilities_HubspotAction = cmdletContext.Capabilities_HubspotAction;
            }
            if (requestCapabilities_capabilities_HubspotAction != null)
            {
                request.Capabilities.HubspotAction = requestCapabilities_capabilities_HubspotAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_HuggingFaceAction = null;
            if (cmdletContext.Capabilities_HuggingFaceAction != null)
            {
                requestCapabilities_capabilities_HuggingFaceAction = cmdletContext.Capabilities_HuggingFaceAction;
            }
            if (requestCapabilities_capabilities_HuggingFaceAction != null)
            {
                request.Capabilities.HuggingFaceAction = requestCapabilities_capabilities_HuggingFaceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_IDCKnowledgeBase = null;
            if (cmdletContext.Capabilities_IDCKnowledgeBase != null)
            {
                requestCapabilities_capabilities_IDCKnowledgeBase = cmdletContext.Capabilities_IDCKnowledgeBase;
            }
            if (requestCapabilities_capabilities_IDCKnowledgeBase != null)
            {
                request.Capabilities.IDCKnowledgeBase = requestCapabilities_capabilities_IDCKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ImageGeneration = null;
            if (cmdletContext.Capabilities_ImageGeneration != null)
            {
                requestCapabilities_capabilities_ImageGeneration = cmdletContext.Capabilities_ImageGeneration;
            }
            if (requestCapabilities_capabilities_ImageGeneration != null)
            {
                request.Capabilities.ImageGeneration = requestCapabilities_capabilities_ImageGeneration;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ImpalaDataSource = null;
            if (cmdletContext.Capabilities_ImpalaDataSource != null)
            {
                requestCapabilities_capabilities_ImpalaDataSource = cmdletContext.Capabilities_ImpalaDataSource;
            }
            if (requestCapabilities_capabilities_ImpalaDataSource != null)
            {
                request.Capabilities.ImpalaDataSource = requestCapabilities_capabilities_ImpalaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_InboundEmailTrigger = null;
            if (cmdletContext.Capabilities_InboundEmailTrigger != null)
            {
                requestCapabilities_capabilities_InboundEmailTrigger = cmdletContext.Capabilities_InboundEmailTrigger;
            }
            if (requestCapabilities_capabilities_InboundEmailTrigger != null)
            {
                request.Capabilities.InboundEmailTrigger = requestCapabilities_capabilities_InboundEmailTrigger;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_IncludeContentInScheduledReportsEmail = null;
            if (cmdletContext.Capabilities_IncludeContentInScheduledReportsEmail != null)
            {
                requestCapabilities_capabilities_IncludeContentInScheduledReportsEmail = cmdletContext.Capabilities_IncludeContentInScheduledReportsEmail;
            }
            if (requestCapabilities_capabilities_IncludeContentInScheduledReportsEmail != null)
            {
                request.Capabilities.IncludeContentInScheduledReportsEmail = requestCapabilities_capabilities_IncludeContentInScheduledReportsEmail;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_InformaticaCatalogDiscoveryAction = null;
            if (cmdletContext.Capabilities_InformaticaCatalogDiscoveryAction != null)
            {
                requestCapabilities_capabilities_InformaticaCatalogDiscoveryAction = cmdletContext.Capabilities_InformaticaCatalogDiscoveryAction;
            }
            if (requestCapabilities_capabilities_InformaticaCatalogDiscoveryAction != null)
            {
                request.Capabilities.InformaticaCatalogDiscoveryAction = requestCapabilities_capabilities_InformaticaCatalogDiscoveryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_InformaticaDataExplorerAction = null;
            if (cmdletContext.Capabilities_InformaticaDataExplorerAction != null)
            {
                requestCapabilities_capabilities_InformaticaDataExplorerAction = cmdletContext.Capabilities_InformaticaDataExplorerAction;
            }
            if (requestCapabilities_capabilities_InformaticaDataExplorerAction != null)
            {
                request.Capabilities.InformaticaDataExplorerAction = requestCapabilities_capabilities_InformaticaDataExplorerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_IntercomAction = null;
            if (cmdletContext.Capabilities_IntercomAction != null)
            {
                requestCapabilities_capabilities_IntercomAction = cmdletContext.Capabilities_IntercomAction;
            }
            if (requestCapabilities_capabilities_IntercomAction != null)
            {
                request.Capabilities.IntercomAction = requestCapabilities_capabilities_IntercomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_InvokeAppsAIInference = null;
            if (cmdletContext.Capabilities_InvokeAppsAIInference != null)
            {
                requestCapabilities_capabilities_InvokeAppsAIInference = cmdletContext.Capabilities_InvokeAppsAIInference;
            }
            if (requestCapabilities_capabilities_InvokeAppsAIInference != null)
            {
                request.Capabilities.InvokeAppsAIInference = requestCapabilities_capabilities_InvokeAppsAIInference;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_JiraAction = null;
            if (cmdletContext.Capabilities_JiraAction != null)
            {
                requestCapabilities_capabilities_JiraAction = cmdletContext.Capabilities_JiraAction;
            }
            if (requestCapabilities_capabilities_JiraAction != null)
            {
                request.Capabilities.JiraAction = requestCapabilities_capabilities_JiraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_JiraDataSource = null;
            if (cmdletContext.Capabilities_JiraDataSource != null)
            {
                requestCapabilities_capabilities_JiraDataSource = cmdletContext.Capabilities_JiraDataSource;
            }
            if (requestCapabilities_capabilities_JiraDataSource != null)
            {
                request.Capabilities.JiraDataSource = requestCapabilities_capabilities_JiraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_KnowledgeBase = null;
            if (cmdletContext.Capabilities_KnowledgeBase != null)
            {
                requestCapabilities_capabilities_KnowledgeBase = cmdletContext.Capabilities_KnowledgeBase;
            }
            if (requestCapabilities_capabilities_KnowledgeBase != null)
            {
                request.Capabilities.KnowledgeBase = requestCapabilities_capabilities_KnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_KnowledgeMemory = null;
            if (cmdletContext.Capabilities_KnowledgeMemory != null)
            {
                requestCapabilities_capabilities_KnowledgeMemory = cmdletContext.Capabilities_KnowledgeMemory;
            }
            if (requestCapabilities_capabilities_KnowledgeMemory != null)
            {
                request.Capabilities.KnowledgeMemory = requestCapabilities_capabilities_KnowledgeMemory;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_LegoraAction = null;
            if (cmdletContext.Capabilities_LegoraAction != null)
            {
                requestCapabilities_capabilities_LegoraAction = cmdletContext.Capabilities_LegoraAction;
            }
            if (requestCapabilities_capabilities_LegoraAction != null)
            {
                request.Capabilities.LegoraAction = requestCapabilities_capabilities_LegoraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_LinearAction = null;
            if (cmdletContext.Capabilities_LinearAction != null)
            {
                requestCapabilities_capabilities_LinearAction = cmdletContext.Capabilities_LinearAction;
            }
            if (requestCapabilities_capabilities_LinearAction != null)
            {
                request.Capabilities.LinearAction = requestCapabilities_capabilities_LinearAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_LocalMCPAction = null;
            if (cmdletContext.Capabilities_LocalMCPAction != null)
            {
                requestCapabilities_capabilities_LocalMCPAction = cmdletContext.Capabilities_LocalMCPAction;
            }
            if (requestCapabilities_capabilities_LocalMCPAction != null)
            {
                request.Capabilities.LocalMCPAction = requestCapabilities_capabilities_LocalMCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MCPAction = null;
            if (cmdletContext.Capabilities_MCPAction != null)
            {
                requestCapabilities_capabilities_MCPAction = cmdletContext.Capabilities_MCPAction;
            }
            if (requestCapabilities_capabilities_MCPAction != null)
            {
                request.Capabilities.MCPAction = requestCapabilities_capabilities_MCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MSExchangeAction = null;
            if (cmdletContext.Capabilities_MSExchangeAction != null)
            {
                requestCapabilities_capabilities_MSExchangeAction = cmdletContext.Capabilities_MSExchangeAction;
            }
            if (requestCapabilities_capabilities_MSExchangeAction != null)
            {
                request.Capabilities.MSExchangeAction = requestCapabilities_capabilities_MSExchangeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MSTeamsAction = null;
            if (cmdletContext.Capabilities_MSTeamsAction != null)
            {
                requestCapabilities_capabilities_MSTeamsAction = cmdletContext.Capabilities_MSTeamsAction;
            }
            if (requestCapabilities_capabilities_MSTeamsAction != null)
            {
                request.Capabilities.MSTeamsAction = requestCapabilities_capabilities_MSTeamsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ManageSharedFolder = null;
            if (cmdletContext.Capabilities_ManageSharedFolder != null)
            {
                requestCapabilities_capabilities_ManageSharedFolder = cmdletContext.Capabilities_ManageSharedFolder;
            }
            if (requestCapabilities_capabilities_ManageSharedFolder != null)
            {
                request.Capabilities.ManageSharedFolders = requestCapabilities_capabilities_ManageSharedFolder;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ManageTrigger = null;
            if (cmdletContext.Capabilities_ManageTrigger != null)
            {
                requestCapabilities_capabilities_ManageTrigger = cmdletContext.Capabilities_ManageTrigger;
            }
            if (requestCapabilities_capabilities_ManageTrigger != null)
            {
                request.Capabilities.ManageTriggers = requestCapabilities_capabilities_ManageTrigger;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MariaDbDataSource = null;
            if (cmdletContext.Capabilities_MariaDbDataSource != null)
            {
                requestCapabilities_capabilities_MariaDbDataSource = cmdletContext.Capabilities_MariaDbDataSource;
            }
            if (requestCapabilities_capabilities_MariaDbDataSource != null)
            {
                request.Capabilities.MariaDbDataSource = requestCapabilities_capabilities_MariaDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MetaAdsAction = null;
            if (cmdletContext.Capabilities_MetaAdsAction != null)
            {
                requestCapabilities_capabilities_MetaAdsAction = cmdletContext.Capabilities_MetaAdsAction;
            }
            if (requestCapabilities_capabilities_MetaAdsAction != null)
            {
                request.Capabilities.MetaAdsAction = requestCapabilities_capabilities_MetaAdsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MondayAction = null;
            if (cmdletContext.Capabilities_MondayAction != null)
            {
                requestCapabilities_capabilities_MondayAction = cmdletContext.Capabilities_MondayAction;
            }
            if (requestCapabilities_capabilities_MondayAction != null)
            {
                request.Capabilities.MondayAction = requestCapabilities_capabilities_MondayAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MongoAtlasDataSource = null;
            if (cmdletContext.Capabilities_MongoAtlasDataSource != null)
            {
                requestCapabilities_capabilities_MongoAtlasDataSource = cmdletContext.Capabilities_MongoAtlasDataSource;
            }
            if (requestCapabilities_capabilities_MongoAtlasDataSource != null)
            {
                request.Capabilities.MongoAtlasDataSource = requestCapabilities_capabilities_MongoAtlasDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MongoDbDataSource = null;
            if (cmdletContext.Capabilities_MongoDbDataSource != null)
            {
                requestCapabilities_capabilities_MongoDbDataSource = cmdletContext.Capabilities_MongoDbDataSource;
            }
            if (requestCapabilities_capabilities_MongoDbDataSource != null)
            {
                request.Capabilities.MongoDbDataSource = requestCapabilities_capabilities_MongoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MoodysAction = null;
            if (cmdletContext.Capabilities_MoodysAction != null)
            {
                requestCapabilities_capabilities_MoodysAction = cmdletContext.Capabilities_MoodysAction;
            }
            if (requestCapabilities_capabilities_MoodysAction != null)
            {
                request.Capabilities.MoodysAction = requestCapabilities_capabilities_MoodysAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_MySqlDataSource = null;
            if (cmdletContext.Capabilities_MySqlDataSource != null)
            {
                requestCapabilities_capabilities_MySqlDataSource = cmdletContext.Capabilities_MySqlDataSource;
            }
            if (requestCapabilities_capabilities_MySqlDataSource != null)
            {
                request.Capabilities.MySqlDataSource = requestCapabilities_capabilities_MySqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_NetDocumentsAction = null;
            if (cmdletContext.Capabilities_NetDocumentsAction != null)
            {
                requestCapabilities_capabilities_NetDocumentsAction = cmdletContext.Capabilities_NetDocumentsAction;
            }
            if (requestCapabilities_capabilities_NetDocumentsAction != null)
            {
                request.Capabilities.NetDocumentsAction = requestCapabilities_capabilities_NetDocumentsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_NewRelicAction = null;
            if (cmdletContext.Capabilities_NewRelicAction != null)
            {
                requestCapabilities_capabilities_NewRelicAction = cmdletContext.Capabilities_NewRelicAction;
            }
            if (requestCapabilities_capabilities_NewRelicAction != null)
            {
                request.Capabilities.NewRelicAction = requestCapabilities_capabilities_NewRelicAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_NotionAction = null;
            if (cmdletContext.Capabilities_NotionAction != null)
            {
                requestCapabilities_capabilities_NotionAction = cmdletContext.Capabilities_NotionAction;
            }
            if (requestCapabilities_capabilities_NotionAction != null)
            {
                request.Capabilities.NotionAction = requestCapabilities_capabilities_NotionAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_OneDriveAction = null;
            if (cmdletContext.Capabilities_OneDriveAction != null)
            {
                requestCapabilities_capabilities_OneDriveAction = cmdletContext.Capabilities_OneDriveAction;
            }
            if (requestCapabilities_capabilities_OneDriveAction != null)
            {
                request.Capabilities.OneDriveAction = requestCapabilities_capabilities_OneDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_OneDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_OneDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_OneDriveKnowledgeBase = cmdletContext.Capabilities_OneDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_OneDriveKnowledgeBase != null)
            {
                request.Capabilities.OneDriveKnowledgeBase = requestCapabilities_capabilities_OneDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_OneNoteAction = null;
            if (cmdletContext.Capabilities_OneNoteAction != null)
            {
                requestCapabilities_capabilities_OneNoteAction = cmdletContext.Capabilities_OneNoteAction;
            }
            if (requestCapabilities_capabilities_OneNoteAction != null)
            {
                request.Capabilities.OneNoteAction = requestCapabilities_capabilities_OneNoteAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_OpenAPIAction = null;
            if (cmdletContext.Capabilities_OpenAPIAction != null)
            {
                requestCapabilities_capabilities_OpenAPIAction = cmdletContext.Capabilities_OpenAPIAction;
            }
            if (requestCapabilities_capabilities_OpenAPIAction != null)
            {
                request.Capabilities.OpenAPIAction = requestCapabilities_capabilities_OpenAPIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_OpenSearchDataSource = null;
            if (cmdletContext.Capabilities_OpenSearchDataSource != null)
            {
                requestCapabilities_capabilities_OpenSearchDataSource = cmdletContext.Capabilities_OpenSearchDataSource;
            }
            if (requestCapabilities_capabilities_OpenSearchDataSource != null)
            {
                request.Capabilities.OpenSearchDataSource = requestCapabilities_capabilities_OpenSearchDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_OracleDataSource = null;
            if (cmdletContext.Capabilities_OracleDataSource != null)
            {
                requestCapabilities_capabilities_OracleDataSource = cmdletContext.Capabilities_OracleDataSource;
            }
            if (requestCapabilities_capabilities_OracleDataSource != null)
            {
                request.Capabilities.OracleDataSource = requestCapabilities_capabilities_OracleDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PagerDutyAction = null;
            if (cmdletContext.Capabilities_PagerDutyAction != null)
            {
                requestCapabilities_capabilities_PagerDutyAction = cmdletContext.Capabilities_PagerDutyAction;
            }
            if (requestCapabilities_capabilities_PagerDutyAction != null)
            {
                request.Capabilities.PagerDutyAction = requestCapabilities_capabilities_PagerDutyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PagerDutyAgentAction = null;
            if (cmdletContext.Capabilities_PagerDutyAgentAction != null)
            {
                requestCapabilities_capabilities_PagerDutyAgentAction = cmdletContext.Capabilities_PagerDutyAgentAction;
            }
            if (requestCapabilities_capabilities_PagerDutyAgentAction != null)
            {
                request.Capabilities.PagerDutyAgentAction = requestCapabilities_capabilities_PagerDutyAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PayPalDataSource = null;
            if (cmdletContext.Capabilities_PayPalDataSource != null)
            {
                requestCapabilities_capabilities_PayPalDataSource = cmdletContext.Capabilities_PayPalDataSource;
            }
            if (requestCapabilities_capabilities_PayPalDataSource != null)
            {
                request.Capabilities.PayPalDataSource = requestCapabilities_capabilities_PayPalDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PerformFlowUiTask = null;
            if (cmdletContext.Capabilities_PerformFlowUiTask != null)
            {
                requestCapabilities_capabilities_PerformFlowUiTask = cmdletContext.Capabilities_PerformFlowUiTask;
            }
            if (requestCapabilities_capabilities_PerformFlowUiTask != null)
            {
                request.Capabilities.PerformFlowUiTask = requestCapabilities_capabilities_PerformFlowUiTask;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Plugin = null;
            if (cmdletContext.Capabilities_Plugin != null)
            {
                requestCapabilities_capabilities_Plugin = cmdletContext.Capabilities_Plugin;
            }
            if (requestCapabilities_capabilities_Plugin != null)
            {
                request.Capabilities.Plugin = requestCapabilities_capabilities_Plugin;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PostgreSqlDataSource = null;
            if (cmdletContext.Capabilities_PostgreSqlDataSource != null)
            {
                requestCapabilities_capabilities_PostgreSqlDataSource = cmdletContext.Capabilities_PostgreSqlDataSource;
            }
            if (requestCapabilities_capabilities_PostgreSqlDataSource != null)
            {
                request.Capabilities.PostgreSqlDataSource = requestCapabilities_capabilities_PostgreSqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PrestoDataSource = null;
            if (cmdletContext.Capabilities_PrestoDataSource != null)
            {
                requestCapabilities_capabilities_PrestoDataSource = cmdletContext.Capabilities_PrestoDataSource;
            }
            if (requestCapabilities_capabilities_PrestoDataSource != null)
            {
                request.Capabilities.PrestoDataSource = requestCapabilities_capabilities_PrestoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PrintReport = null;
            if (cmdletContext.Capabilities_PrintReport != null)
            {
                requestCapabilities_capabilities_PrintReport = cmdletContext.Capabilities_PrintReport;
            }
            if (requestCapabilities_capabilities_PrintReport != null)
            {
                request.Capabilities.PrintReports = requestCapabilities_capabilities_PrintReport;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_PublishWithoutApproval = null;
            if (cmdletContext.Capabilities_PublishWithoutApproval != null)
            {
                requestCapabilities_capabilities_PublishWithoutApproval = cmdletContext.Capabilities_PublishWithoutApproval;
            }
            if (requestCapabilities_capabilities_PublishWithoutApproval != null)
            {
                request.Capabilities.PublishWithoutApproval = requestCapabilities_capabilities_PublishWithoutApproval;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_QBusinessKnowledgeBase = null;
            if (cmdletContext.Capabilities_QBusinessKnowledgeBase != null)
            {
                requestCapabilities_capabilities_QBusinessKnowledgeBase = cmdletContext.Capabilities_QBusinessKnowledgeBase;
            }
            if (requestCapabilities_capabilities_QBusinessKnowledgeBase != null)
            {
                request.Capabilities.QBusinessKnowledgeBase = requestCapabilities_capabilities_QBusinessKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_QuickBooksAction = null;
            if (cmdletContext.Capabilities_QuickBooksAction != null)
            {
                requestCapabilities_capabilities_QuickBooksAction = cmdletContext.Capabilities_QuickBooksAction;
            }
            if (requestCapabilities_capabilities_QuickBooksAction != null)
            {
                request.Capabilities.QuickBooksAction = requestCapabilities_capabilities_QuickBooksAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_QuickDesktop = null;
            if (cmdletContext.Capabilities_QuickDesktop != null)
            {
                requestCapabilities_capabilities_QuickDesktop = cmdletContext.Capabilities_QuickDesktop;
            }
            if (requestCapabilities_capabilities_QuickDesktop != null)
            {
                request.Capabilities.QuickDesktop = requestCapabilities_capabilities_QuickDesktop;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_QuickEventTrigger = null;
            if (cmdletContext.Capabilities_QuickEventTrigger != null)
            {
                requestCapabilities_capabilities_QuickEventTrigger = cmdletContext.Capabilities_QuickEventTrigger;
            }
            if (requestCapabilities_capabilities_QuickEventTrigger != null)
            {
                request.Capabilities.QuickEventTrigger = requestCapabilities_capabilities_QuickEventTrigger;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_RadiantDataSource = null;
            if (cmdletContext.Capabilities_RadiantDataSource != null)
            {
                requestCapabilities_capabilities_RadiantDataSource = cmdletContext.Capabilities_RadiantDataSource;
            }
            if (requestCapabilities_capabilities_RadiantDataSource != null)
            {
                request.Capabilities.RadiantDataSource = requestCapabilities_capabilities_RadiantDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_RdsDataSource = null;
            if (cmdletContext.Capabilities_RdsDataSource != null)
            {
                requestCapabilities_capabilities_RdsDataSource = cmdletContext.Capabilities_RdsDataSource;
            }
            if (requestCapabilities_capabilities_RdsDataSource != null)
            {
                request.Capabilities.RdsDataSource = requestCapabilities_capabilities_RdsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_RedshiftAutoDiscoveredDataSource = null;
            if (cmdletContext.Capabilities_RedshiftAutoDiscoveredDataSource != null)
            {
                requestCapabilities_capabilities_RedshiftAutoDiscoveredDataSource = cmdletContext.Capabilities_RedshiftAutoDiscoveredDataSource;
            }
            if (requestCapabilities_capabilities_RedshiftAutoDiscoveredDataSource != null)
            {
                request.Capabilities.RedshiftAutoDiscoveredDataSource = requestCapabilities_capabilities_RedshiftAutoDiscoveredDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_RedshiftManualDataSource = null;
            if (cmdletContext.Capabilities_RedshiftManualDataSource != null)
            {
                requestCapabilities_capabilities_RedshiftManualDataSource = cmdletContext.Capabilities_RedshiftManualDataSource;
            }
            if (requestCapabilities_capabilities_RedshiftManualDataSource != null)
            {
                request.Capabilities.RedshiftManualDataSource = requestCapabilities_capabilities_RedshiftManualDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_RemoteManagedBrowserAutomation = null;
            if (cmdletContext.Capabilities_RemoteManagedBrowserAutomation != null)
            {
                requestCapabilities_capabilities_RemoteManagedBrowserAutomation = cmdletContext.Capabilities_RemoteManagedBrowserAutomation;
            }
            if (requestCapabilities_capabilities_RemoteManagedBrowserAutomation != null)
            {
                request.Capabilities.RemoteManagedBrowserAutomation = requestCapabilities_capabilities_RemoteManagedBrowserAutomation;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_RenameSharedFolder = null;
            if (cmdletContext.Capabilities_RenameSharedFolder != null)
            {
                requestCapabilities_capabilities_RenameSharedFolder = cmdletContext.Capabilities_RenameSharedFolder;
            }
            if (requestCapabilities_capabilities_RenameSharedFolder != null)
            {
                request.Capabilities.RenameSharedFolders = requestCapabilities_capabilities_RenameSharedFolder;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Research = null;
            if (cmdletContext.Capabilities_Research != null)
            {
                requestCapabilities_capabilities_Research = cmdletContext.Capabilities_Research;
            }
            if (requestCapabilities_capabilities_Research != null)
            {
                request.Capabilities.Research = requestCapabilities_capabilities_Research;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_S3AnalyticsDataSource = null;
            if (cmdletContext.Capabilities_S3AnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_S3AnalyticsDataSource = cmdletContext.Capabilities_S3AnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_S3AnalyticsDataSource != null)
            {
                request.Capabilities.S3AnalyticsDataSource = requestCapabilities_capabilities_S3AnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_S3DataSource = null;
            if (cmdletContext.Capabilities_S3DataSource != null)
            {
                requestCapabilities_capabilities_S3DataSource = cmdletContext.Capabilities_S3DataSource;
            }
            if (requestCapabilities_capabilities_S3DataSource != null)
            {
                request.Capabilities.S3DataSource = requestCapabilities_capabilities_S3DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_S3KnowledgeBase = null;
            if (cmdletContext.Capabilities_S3KnowledgeBase != null)
            {
                requestCapabilities_capabilities_S3KnowledgeBase = cmdletContext.Capabilities_S3KnowledgeBase;
            }
            if (requestCapabilities_capabilities_S3KnowledgeBase != null)
            {
                request.Capabilities.S3KnowledgeBase = requestCapabilities_capabilities_S3KnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_S3TablesDataSource = null;
            if (cmdletContext.Capabilities_S3TablesDataSource != null)
            {
                requestCapabilities_capabilities_S3TablesDataSource = cmdletContext.Capabilities_S3TablesDataSource;
            }
            if (requestCapabilities_capabilities_S3TablesDataSource != null)
            {
                request.Capabilities.S3TablesDataSource = requestCapabilities_capabilities_S3TablesDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SAPBillOfMaterialAction = null;
            if (cmdletContext.Capabilities_SAPBillOfMaterialAction != null)
            {
                requestCapabilities_capabilities_SAPBillOfMaterialAction = cmdletContext.Capabilities_SAPBillOfMaterialAction;
            }
            if (requestCapabilities_capabilities_SAPBillOfMaterialAction != null)
            {
                request.Capabilities.SAPBillOfMaterialAction = requestCapabilities_capabilities_SAPBillOfMaterialAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SAPBusinessPartnerAction = null;
            if (cmdletContext.Capabilities_SAPBusinessPartnerAction != null)
            {
                requestCapabilities_capabilities_SAPBusinessPartnerAction = cmdletContext.Capabilities_SAPBusinessPartnerAction;
            }
            if (requestCapabilities_capabilities_SAPBusinessPartnerAction != null)
            {
                request.Capabilities.SAPBusinessPartnerAction = requestCapabilities_capabilities_SAPBusinessPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SAPMaterialStockAction = null;
            if (cmdletContext.Capabilities_SAPMaterialStockAction != null)
            {
                requestCapabilities_capabilities_SAPMaterialStockAction = cmdletContext.Capabilities_SAPMaterialStockAction;
            }
            if (requestCapabilities_capabilities_SAPMaterialStockAction != null)
            {
                request.Capabilities.SAPMaterialStockAction = requestCapabilities_capabilities_SAPMaterialStockAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SAPPhysicalInventoryAction = null;
            if (cmdletContext.Capabilities_SAPPhysicalInventoryAction != null)
            {
                requestCapabilities_capabilities_SAPPhysicalInventoryAction = cmdletContext.Capabilities_SAPPhysicalInventoryAction;
            }
            if (requestCapabilities_capabilities_SAPPhysicalInventoryAction != null)
            {
                request.Capabilities.SAPPhysicalInventoryAction = requestCapabilities_capabilities_SAPPhysicalInventoryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SAPProductMasterDataAction = null;
            if (cmdletContext.Capabilities_SAPProductMasterDataAction != null)
            {
                requestCapabilities_capabilities_SAPProductMasterDataAction = cmdletContext.Capabilities_SAPProductMasterDataAction;
            }
            if (requestCapabilities_capabilities_SAPProductMasterDataAction != null)
            {
                request.Capabilities.SAPProductMasterDataAction = requestCapabilities_capabilities_SAPProductMasterDataAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SalesforceAction = null;
            if (cmdletContext.Capabilities_SalesforceAction != null)
            {
                requestCapabilities_capabilities_SalesforceAction = cmdletContext.Capabilities_SalesforceAction;
            }
            if (requestCapabilities_capabilities_SalesforceAction != null)
            {
                request.Capabilities.SalesforceAction = requestCapabilities_capabilities_SalesforceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SalesforceDataSource = null;
            if (cmdletContext.Capabilities_SalesforceDataSource != null)
            {
                requestCapabilities_capabilities_SalesforceDataSource = cmdletContext.Capabilities_SalesforceDataSource;
            }
            if (requestCapabilities_capabilities_SalesforceDataSource != null)
            {
                request.Capabilities.SalesforceDataSource = requestCapabilities_capabilities_SalesforceDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SandPGMIAction = null;
            if (cmdletContext.Capabilities_SandPGMIAction != null)
            {
                requestCapabilities_capabilities_SandPGMIAction = cmdletContext.Capabilities_SandPGMIAction;
            }
            if (requestCapabilities_capabilities_SandPGMIAction != null)
            {
                request.Capabilities.SandPGMIAction = requestCapabilities_capabilities_SandPGMIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SandPGlobalEnergyAction = null;
            if (cmdletContext.Capabilities_SandPGlobalEnergyAction != null)
            {
                requestCapabilities_capabilities_SandPGlobalEnergyAction = cmdletContext.Capabilities_SandPGlobalEnergyAction;
            }
            if (requestCapabilities_capabilities_SandPGlobalEnergyAction != null)
            {
                request.Capabilities.SandPGlobalEnergyAction = requestCapabilities_capabilities_SandPGlobalEnergyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SapHanaDataSource = null;
            if (cmdletContext.Capabilities_SapHanaDataSource != null)
            {
                requestCapabilities_capabilities_SapHanaDataSource = cmdletContext.Capabilities_SapHanaDataSource;
            }
            if (requestCapabilities_capabilities_SapHanaDataSource != null)
            {
                request.Capabilities.SapHanaDataSource = requestCapabilities_capabilities_SapHanaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Scenario = null;
            if (cmdletContext.Capabilities_Scenario != null)
            {
                requestCapabilities_capabilities_Scenario = cmdletContext.Capabilities_Scenario;
            }
            if (requestCapabilities_capabilities_Scenario != null)
            {
                request.Capabilities.Scenario = requestCapabilities_capabilities_Scenario;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ScheduleTrigger = null;
            if (cmdletContext.Capabilities_ScheduleTrigger != null)
            {
                requestCapabilities_capabilities_ScheduleTrigger = cmdletContext.Capabilities_ScheduleTrigger;
            }
            if (requestCapabilities_capabilities_ScheduleTrigger != null)
            {
                request.Capabilities.ScheduleTrigger = requestCapabilities_capabilities_ScheduleTrigger;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SelfUpgradeUserRole = null;
            if (cmdletContext.Capabilities_SelfUpgradeUserRole != null)
            {
                requestCapabilities_capabilities_SelfUpgradeUserRole = cmdletContext.Capabilities_SelfUpgradeUserRole;
            }
            if (requestCapabilities_capabilities_SelfUpgradeUserRole != null)
            {
                request.Capabilities.SelfUpgradeUserRole = requestCapabilities_capabilities_SelfUpgradeUserRole;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ServiceNowAction = null;
            if (cmdletContext.Capabilities_ServiceNowAction != null)
            {
                requestCapabilities_capabilities_ServiceNowAction = cmdletContext.Capabilities_ServiceNowAction;
            }
            if (requestCapabilities_capabilities_ServiceNowAction != null)
            {
                request.Capabilities.ServiceNowAction = requestCapabilities_capabilities_ServiceNowAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ServiceNowDataSource = null;
            if (cmdletContext.Capabilities_ServiceNowDataSource != null)
            {
                requestCapabilities_capabilities_ServiceNowDataSource = cmdletContext.Capabilities_ServiceNowDataSource;
            }
            if (requestCapabilities_capabilities_ServiceNowDataSource != null)
            {
                request.Capabilities.ServiceNowDataSource = requestCapabilities_capabilities_ServiceNowDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SetChatAgentDefaultInstall = null;
            if (cmdletContext.Capabilities_SetChatAgentDefaultInstall != null)
            {
                requestCapabilities_capabilities_SetChatAgentDefaultInstall = cmdletContext.Capabilities_SetChatAgentDefaultInstall;
            }
            if (requestCapabilities_capabilities_SetChatAgentDefaultInstall != null)
            {
                request.Capabilities.SetChatAgentDefaultInstall = requestCapabilities_capabilities_SetChatAgentDefaultInstall;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SetSkillDefaultInstall = null;
            if (cmdletContext.Capabilities_SetSkillDefaultInstall != null)
            {
                requestCapabilities_capabilities_SetSkillDefaultInstall = cmdletContext.Capabilities_SetSkillDefaultInstall;
            }
            if (requestCapabilities_capabilities_SetSkillDefaultInstall != null)
            {
                request.Capabilities.SetSkillDefaultInstall = requestCapabilities_capabilities_SetSkillDefaultInstall;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SetSkillDefaultInstallForNamespace = null;
            if (cmdletContext.Capabilities_SetSkillDefaultInstallForNamespace != null)
            {
                requestCapabilities_capabilities_SetSkillDefaultInstallForNamespace = cmdletContext.Capabilities_SetSkillDefaultInstallForNamespace;
            }
            if (requestCapabilities_capabilities_SetSkillDefaultInstallForNamespace != null)
            {
                request.Capabilities.SetSkillDefaultInstallForNamespace = requestCapabilities_capabilities_SetSkillDefaultInstallForNamespace;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAWSEventsCentralAction = null;
            if (cmdletContext.Capabilities_ShareAWSEventsCentralAction != null)
            {
                requestCapabilities_capabilities_ShareAWSEventsCentralAction = cmdletContext.Capabilities_ShareAWSEventsCentralAction;
            }
            if (requestCapabilities_capabilities_ShareAWSEventsCentralAction != null)
            {
                request.Capabilities.ShareAWSEventsCentralAction = requestCapabilities_capabilities_ShareAWSEventsCentralAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAdobeAction = null;
            if (cmdletContext.Capabilities_ShareAdobeAction != null)
            {
                requestCapabilities_capabilities_ShareAdobeAction = cmdletContext.Capabilities_ShareAdobeAction;
            }
            if (requestCapabilities_capabilities_ShareAdobeAction != null)
            {
                request.Capabilities.ShareAdobeAction = requestCapabilities_capabilities_ShareAdobeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAdobeAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_ShareAdobeAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_ShareAdobeAnalyticsDataSource = cmdletContext.Capabilities_ShareAdobeAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_ShareAdobeAnalyticsDataSource != null)
            {
                request.Capabilities.ShareAdobeAnalyticsDataSource = requestCapabilities_capabilities_ShareAdobeAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAirtableAction = null;
            if (cmdletContext.Capabilities_ShareAirtableAction != null)
            {
                requestCapabilities_capabilities_ShareAirtableAction = cmdletContext.Capabilities_ShareAirtableAction;
            }
            if (requestCapabilities_capabilities_ShareAirtableAction != null)
            {
                request.Capabilities.ShareAirtableAction = requestCapabilities_capabilities_ShareAirtableAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAmazonBedrockARSAction = null;
            if (cmdletContext.Capabilities_ShareAmazonBedrockARSAction != null)
            {
                requestCapabilities_capabilities_ShareAmazonBedrockARSAction = cmdletContext.Capabilities_ShareAmazonBedrockARSAction;
            }
            if (requestCapabilities_capabilities_ShareAmazonBedrockARSAction != null)
            {
                request.Capabilities.ShareAmazonBedrockARSAction = requestCapabilities_capabilities_ShareAmazonBedrockARSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAmazonBedrockFSAction = null;
            if (cmdletContext.Capabilities_ShareAmazonBedrockFSAction != null)
            {
                requestCapabilities_capabilities_ShareAmazonBedrockFSAction = cmdletContext.Capabilities_ShareAmazonBedrockFSAction;
            }
            if (requestCapabilities_capabilities_ShareAmazonBedrockFSAction != null)
            {
                request.Capabilities.ShareAmazonBedrockFSAction = requestCapabilities_capabilities_ShareAmazonBedrockFSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAmazonBedrockKRSAction = null;
            if (cmdletContext.Capabilities_ShareAmazonBedrockKRSAction != null)
            {
                requestCapabilities_capabilities_ShareAmazonBedrockKRSAction = cmdletContext.Capabilities_ShareAmazonBedrockKRSAction;
            }
            if (requestCapabilities_capabilities_ShareAmazonBedrockKRSAction != null)
            {
                request.Capabilities.ShareAmazonBedrockKRSAction = requestCapabilities_capabilities_ShareAmazonBedrockKRSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAmazonSThreeAction = null;
            if (cmdletContext.Capabilities_ShareAmazonSThreeAction != null)
            {
                requestCapabilities_capabilities_ShareAmazonSThreeAction = cmdletContext.Capabilities_ShareAmazonSThreeAction;
            }
            if (requestCapabilities_capabilities_ShareAmazonSThreeAction != null)
            {
                request.Capabilities.ShareAmazonSThreeAction = requestCapabilities_capabilities_ShareAmazonSThreeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAmazonSellingPartnerAction = null;
            if (cmdletContext.Capabilities_ShareAmazonSellingPartnerAction != null)
            {
                requestCapabilities_capabilities_ShareAmazonSellingPartnerAction = cmdletContext.Capabilities_ShareAmazonSellingPartnerAction;
            }
            if (requestCapabilities_capabilities_ShareAmazonSellingPartnerAction != null)
            {
                request.Capabilities.ShareAmazonSellingPartnerAction = requestCapabilities_capabilities_ShareAmazonSellingPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAmplitudeAction = null;
            if (cmdletContext.Capabilities_ShareAmplitudeAction != null)
            {
                requestCapabilities_capabilities_ShareAmplitudeAction = cmdletContext.Capabilities_ShareAmplitudeAction;
            }
            if (requestCapabilities_capabilities_ShareAmplitudeAction != null)
            {
                request.Capabilities.ShareAmplitudeAction = requestCapabilities_capabilities_ShareAmplitudeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAnalyses = null;
            if (cmdletContext.Capabilities_ShareAnalyses != null)
            {
                requestCapabilities_capabilities_ShareAnalyses = cmdletContext.Capabilities_ShareAnalyses;
            }
            if (requestCapabilities_capabilities_ShareAnalyses != null)
            {
                request.Capabilities.ShareAnalyses = requestCapabilities_capabilities_ShareAnalyses;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareApp = null;
            if (cmdletContext.Capabilities_ShareApp != null)
            {
                requestCapabilities_capabilities_ShareApp = cmdletContext.Capabilities_ShareApp;
            }
            if (requestCapabilities_capabilities_ShareApp != null)
            {
                request.Capabilities.ShareApps = requestCapabilities_capabilities_ShareApp;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAsanaAction = null;
            if (cmdletContext.Capabilities_ShareAsanaAction != null)
            {
                requestCapabilities_capabilities_ShareAsanaAction = cmdletContext.Capabilities_ShareAsanaAction;
            }
            if (requestCapabilities_capabilities_ShareAsanaAction != null)
            {
                request.Capabilities.ShareAsanaAction = requestCapabilities_capabilities_ShareAsanaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAthenaDataSource = null;
            if (cmdletContext.Capabilities_ShareAthenaDataSource != null)
            {
                requestCapabilities_capabilities_ShareAthenaDataSource = cmdletContext.Capabilities_ShareAthenaDataSource;
            }
            if (requestCapabilities_capabilities_ShareAthenaDataSource != null)
            {
                request.Capabilities.ShareAthenaDataSource = requestCapabilities_capabilities_ShareAthenaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareAuroraDataSource = null;
            if (cmdletContext.Capabilities_ShareAuroraDataSource != null)
            {
                requestCapabilities_capabilities_ShareAuroraDataSource = cmdletContext.Capabilities_ShareAuroraDataSource;
            }
            if (requestCapabilities_capabilities_ShareAuroraDataSource != null)
            {
                request.Capabilities.ShareAuroraDataSource = requestCapabilities_capabilities_ShareAuroraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareBambooHRAction = null;
            if (cmdletContext.Capabilities_ShareBambooHRAction != null)
            {
                requestCapabilities_capabilities_ShareBambooHRAction = cmdletContext.Capabilities_ShareBambooHRAction;
            }
            if (requestCapabilities_capabilities_ShareBambooHRAction != null)
            {
                request.Capabilities.ShareBambooHRAction = requestCapabilities_capabilities_ShareBambooHRAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareBedrockManagedKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareBedrockManagedKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareBedrockManagedKnowledgeBase = cmdletContext.Capabilities_ShareBedrockManagedKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareBedrockManagedKnowledgeBase != null)
            {
                request.Capabilities.ShareBedrockManagedKnowledgeBase = requestCapabilities_capabilities_ShareBedrockManagedKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareBeeAction = null;
            if (cmdletContext.Capabilities_ShareBeeAction != null)
            {
                requestCapabilities_capabilities_ShareBeeAction = cmdletContext.Capabilities_ShareBeeAction;
            }
            if (requestCapabilities_capabilities_ShareBeeAction != null)
            {
                request.Capabilities.ShareBeeAction = requestCapabilities_capabilities_ShareBeeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareBoxAgentAction = null;
            if (cmdletContext.Capabilities_ShareBoxAgentAction != null)
            {
                requestCapabilities_capabilities_ShareBoxAgentAction = cmdletContext.Capabilities_ShareBoxAgentAction;
            }
            if (requestCapabilities_capabilities_ShareBoxAgentAction != null)
            {
                request.Capabilities.ShareBoxAgentAction = requestCapabilities_capabilities_ShareBoxAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareBoxKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareBoxKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareBoxKnowledgeBase = cmdletContext.Capabilities_ShareBoxKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareBoxKnowledgeBase != null)
            {
                request.Capabilities.ShareBoxKnowledgeBase = requestCapabilities_capabilities_ShareBoxKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareCanvaAgentAction = null;
            if (cmdletContext.Capabilities_ShareCanvaAgentAction != null)
            {
                requestCapabilities_capabilities_ShareCanvaAgentAction = cmdletContext.Capabilities_ShareCanvaAgentAction;
            }
            if (requestCapabilities_capabilities_ShareCanvaAgentAction != null)
            {
                request.Capabilities.ShareCanvaAgentAction = requestCapabilities_capabilities_ShareCanvaAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareChatAgent = null;
            if (cmdletContext.Capabilities_ShareChatAgent != null)
            {
                requestCapabilities_capabilities_ShareChatAgent = cmdletContext.Capabilities_ShareChatAgent;
            }
            if (requestCapabilities_capabilities_ShareChatAgent != null)
            {
                request.Capabilities.ShareChatAgents = requestCapabilities_capabilities_ShareChatAgent;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareCiscoWebexMeetingsAction = null;
            if (cmdletContext.Capabilities_ShareCiscoWebexMeetingsAction != null)
            {
                requestCapabilities_capabilities_ShareCiscoWebexMeetingsAction = cmdletContext.Capabilities_ShareCiscoWebexMeetingsAction;
            }
            if (requestCapabilities_capabilities_ShareCiscoWebexMeetingsAction != null)
            {
                request.Capabilities.ShareCiscoWebexMeetingsAction = requestCapabilities_capabilities_ShareCiscoWebexMeetingsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareCiscoWebexVidcastAction = null;
            if (cmdletContext.Capabilities_ShareCiscoWebexVidcastAction != null)
            {
                requestCapabilities_capabilities_ShareCiscoWebexVidcastAction = cmdletContext.Capabilities_ShareCiscoWebexVidcastAction;
            }
            if (requestCapabilities_capabilities_ShareCiscoWebexVidcastAction != null)
            {
                request.Capabilities.ShareCiscoWebexVidcastAction = requestCapabilities_capabilities_ShareCiscoWebexVidcastAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareClioAction = null;
            if (cmdletContext.Capabilities_ShareClioAction != null)
            {
                requestCapabilities_capabilities_ShareClioAction = cmdletContext.Capabilities_ShareClioAction;
            }
            if (requestCapabilities_capabilities_ShareClioAction != null)
            {
                request.Capabilities.ShareClioAction = requestCapabilities_capabilities_ShareClioAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareComprehendAction = null;
            if (cmdletContext.Capabilities_ShareComprehendAction != null)
            {
                requestCapabilities_capabilities_ShareComprehendAction = cmdletContext.Capabilities_ShareComprehendAction;
            }
            if (requestCapabilities_capabilities_ShareComprehendAction != null)
            {
                request.Capabilities.ShareComprehendAction = requestCapabilities_capabilities_ShareComprehendAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareComprehendMedicalAction = null;
            if (cmdletContext.Capabilities_ShareComprehendMedicalAction != null)
            {
                requestCapabilities_capabilities_ShareComprehendMedicalAction = cmdletContext.Capabilities_ShareComprehendMedicalAction;
            }
            if (requestCapabilities_capabilities_ShareComprehendMedicalAction != null)
            {
                request.Capabilities.ShareComprehendMedicalAction = requestCapabilities_capabilities_ShareComprehendMedicalAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareConfluenceAction = null;
            if (cmdletContext.Capabilities_ShareConfluenceAction != null)
            {
                requestCapabilities_capabilities_ShareConfluenceAction = cmdletContext.Capabilities_ShareConfluenceAction;
            }
            if (requestCapabilities_capabilities_ShareConfluenceAction != null)
            {
                request.Capabilities.ShareConfluenceAction = requestCapabilities_capabilities_ShareConfluenceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareConfluenceKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareConfluenceKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareConfluenceKnowledgeBase = cmdletContext.Capabilities_ShareConfluenceKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareConfluenceKnowledgeBase != null)
            {
                request.Capabilities.ShareConfluenceKnowledgeBase = requestCapabilities_capabilities_ShareConfluenceKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDashboard = null;
            if (cmdletContext.Capabilities_ShareDashboard != null)
            {
                requestCapabilities_capabilities_ShareDashboard = cmdletContext.Capabilities_ShareDashboard;
            }
            if (requestCapabilities_capabilities_ShareDashboard != null)
            {
                request.Capabilities.ShareDashboards = requestCapabilities_capabilities_ShareDashboard;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDataSource = null;
            if (cmdletContext.Capabilities_ShareDataSource != null)
            {
                requestCapabilities_capabilities_ShareDataSource = cmdletContext.Capabilities_ShareDataSource;
            }
            if (requestCapabilities_capabilities_ShareDataSource != null)
            {
                request.Capabilities.ShareDataSources = requestCapabilities_capabilities_ShareDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDatabricksDataSource = null;
            if (cmdletContext.Capabilities_ShareDatabricksDataSource != null)
            {
                requestCapabilities_capabilities_ShareDatabricksDataSource = cmdletContext.Capabilities_ShareDatabricksDataSource;
            }
            if (requestCapabilities_capabilities_ShareDatabricksDataSource != null)
            {
                request.Capabilities.ShareDatabricksDataSource = requestCapabilities_capabilities_ShareDatabricksDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDataset = null;
            if (cmdletContext.Capabilities_ShareDataset != null)
            {
                requestCapabilities_capabilities_ShareDataset = cmdletContext.Capabilities_ShareDataset;
            }
            if (requestCapabilities_capabilities_ShareDataset != null)
            {
                request.Capabilities.ShareDatasets = requestCapabilities_capabilities_ShareDataset;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDb2DataSource = null;
            if (cmdletContext.Capabilities_ShareDb2DataSource != null)
            {
                requestCapabilities_capabilities_ShareDb2DataSource = cmdletContext.Capabilities_ShareDb2DataSource;
            }
            if (requestCapabilities_capabilities_ShareDb2DataSource != null)
            {
                request.Capabilities.ShareDb2DataSource = requestCapabilities_capabilities_ShareDb2DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDenodoDataSource = null;
            if (cmdletContext.Capabilities_ShareDenodoDataSource != null)
            {
                requestCapabilities_capabilities_ShareDenodoDataSource = cmdletContext.Capabilities_ShareDenodoDataSource;
            }
            if (requestCapabilities_capabilities_ShareDenodoDataSource != null)
            {
                request.Capabilities.ShareDenodoDataSource = requestCapabilities_capabilities_ShareDenodoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDocumentDbDataSource = null;
            if (cmdletContext.Capabilities_ShareDocumentDbDataSource != null)
            {
                requestCapabilities_capabilities_ShareDocumentDbDataSource = cmdletContext.Capabilities_ShareDocumentDbDataSource;
            }
            if (requestCapabilities_capabilities_ShareDocumentDbDataSource != null)
            {
                request.Capabilities.ShareDocumentDbDataSource = requestCapabilities_capabilities_ShareDocumentDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDocusignAction = null;
            if (cmdletContext.Capabilities_ShareDocusignAction != null)
            {
                requestCapabilities_capabilities_ShareDocusignAction = cmdletContext.Capabilities_ShareDocusignAction;
            }
            if (requestCapabilities_capabilities_ShareDocusignAction != null)
            {
                request.Capabilities.ShareDocusignAction = requestCapabilities_capabilities_ShareDocusignAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDremioDataSource = null;
            if (cmdletContext.Capabilities_ShareDremioDataSource != null)
            {
                requestCapabilities_capabilities_ShareDremioDataSource = cmdletContext.Capabilities_ShareDremioDataSource;
            }
            if (requestCapabilities_capabilities_ShareDremioDataSource != null)
            {
                request.Capabilities.ShareDremioDataSource = requestCapabilities_capabilities_ShareDremioDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDropboxAction = null;
            if (cmdletContext.Capabilities_ShareDropboxAction != null)
            {
                requestCapabilities_capabilities_ShareDropboxAction = cmdletContext.Capabilities_ShareDropboxAction;
            }
            if (requestCapabilities_capabilities_ShareDropboxAction != null)
            {
                request.Capabilities.ShareDropboxAction = requestCapabilities_capabilities_ShareDropboxAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDunAndBradstreetAction = null;
            if (cmdletContext.Capabilities_ShareDunAndBradstreetAction != null)
            {
                requestCapabilities_capabilities_ShareDunAndBradstreetAction = cmdletContext.Capabilities_ShareDunAndBradstreetAction;
            }
            if (requestCapabilities_capabilities_ShareDunAndBradstreetAction != null)
            {
                request.Capabilities.ShareDunAndBradstreetAction = requestCapabilities_capabilities_ShareDunAndBradstreetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareDynamoDbDataSource = null;
            if (cmdletContext.Capabilities_ShareDynamoDbDataSource != null)
            {
                requestCapabilities_capabilities_ShareDynamoDbDataSource = cmdletContext.Capabilities_ShareDynamoDbDataSource;
            }
            if (requestCapabilities_capabilities_ShareDynamoDbDataSource != null)
            {
                request.Capabilities.ShareDynamoDbDataSource = requestCapabilities_capabilities_ShareDynamoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareEpiqAIAction = null;
            if (cmdletContext.Capabilities_ShareEpiqAIAction != null)
            {
                requestCapabilities_capabilities_ShareEpiqAIAction = cmdletContext.Capabilities_ShareEpiqAIAction;
            }
            if (requestCapabilities_capabilities_ShareEpiqAIAction != null)
            {
                request.Capabilities.ShareEpiqAIAction = requestCapabilities_capabilities_ShareEpiqAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareExasolDataSource = null;
            if (cmdletContext.Capabilities_ShareExasolDataSource != null)
            {
                requestCapabilities_capabilities_ShareExasolDataSource = cmdletContext.Capabilities_ShareExasolDataSource;
            }
            if (requestCapabilities_capabilities_ShareExasolDataSource != null)
            {
                request.Capabilities.ShareExasolDataSource = requestCapabilities_capabilities_ShareExasolDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareFactSetAction = null;
            if (cmdletContext.Capabilities_ShareFactSetAction != null)
            {
                requestCapabilities_capabilities_ShareFactSetAction = cmdletContext.Capabilities_ShareFactSetAction;
            }
            if (requestCapabilities_capabilities_ShareFactSetAction != null)
            {
                request.Capabilities.ShareFactSetAction = requestCapabilities_capabilities_ShareFactSetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareFigmaAction = null;
            if (cmdletContext.Capabilities_ShareFigmaAction != null)
            {
                requestCapabilities_capabilities_ShareFigmaAction = cmdletContext.Capabilities_ShareFigmaAction;
            }
            if (requestCapabilities_capabilities_ShareFigmaAction != null)
            {
                request.Capabilities.ShareFigmaAction = requestCapabilities_capabilities_ShareFigmaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareFileDataSource = null;
            if (cmdletContext.Capabilities_ShareFileDataSource != null)
            {
                requestCapabilities_capabilities_ShareFileDataSource = cmdletContext.Capabilities_ShareFileDataSource;
            }
            if (requestCapabilities_capabilities_ShareFileDataSource != null)
            {
                request.Capabilities.ShareFileDataSource = requestCapabilities_capabilities_ShareFileDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareFlow = null;
            if (cmdletContext.Capabilities_ShareFlow != null)
            {
                requestCapabilities_capabilities_ShareFlow = cmdletContext.Capabilities_ShareFlow;
            }
            if (requestCapabilities_capabilities_ShareFlow != null)
            {
                request.Capabilities.ShareFlows = requestCapabilities_capabilities_ShareFlow;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareFlowsWithNamespace = null;
            if (cmdletContext.Capabilities_ShareFlowsWithNamespace != null)
            {
                requestCapabilities_capabilities_ShareFlowsWithNamespace = cmdletContext.Capabilities_ShareFlowsWithNamespace;
            }
            if (requestCapabilities_capabilities_ShareFlowsWithNamespace != null)
            {
                request.Capabilities.ShareFlowsWithNamespace = requestCapabilities_capabilities_ShareFlowsWithNamespace;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGenericHTTPAction = null;
            if (cmdletContext.Capabilities_ShareGenericHTTPAction != null)
            {
                requestCapabilities_capabilities_ShareGenericHTTPAction = cmdletContext.Capabilities_ShareGenericHTTPAction;
            }
            if (requestCapabilities_capabilities_ShareGenericHTTPAction != null)
            {
                request.Capabilities.ShareGenericHTTPAction = requestCapabilities_capabilities_ShareGenericHTTPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGitHubDataSource = null;
            if (cmdletContext.Capabilities_ShareGitHubDataSource != null)
            {
                requestCapabilities_capabilities_ShareGitHubDataSource = cmdletContext.Capabilities_ShareGitHubDataSource;
            }
            if (requestCapabilities_capabilities_ShareGitHubDataSource != null)
            {
                request.Capabilities.ShareGitHubDataSource = requestCapabilities_capabilities_ShareGitHubDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGithubAction = null;
            if (cmdletContext.Capabilities_ShareGithubAction != null)
            {
                requestCapabilities_capabilities_ShareGithubAction = cmdletContext.Capabilities_ShareGithubAction;
            }
            if (requestCapabilities_capabilities_ShareGithubAction != null)
            {
                request.Capabilities.ShareGithubAction = requestCapabilities_capabilities_ShareGithubAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGmailAction = null;
            if (cmdletContext.Capabilities_ShareGmailAction != null)
            {
                requestCapabilities_capabilities_ShareGmailAction = cmdletContext.Capabilities_ShareGmailAction;
            }
            if (requestCapabilities_capabilities_ShareGmailAction != null)
            {
                request.Capabilities.ShareGmailAction = requestCapabilities_capabilities_ShareGmailAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGongAction = null;
            if (cmdletContext.Capabilities_ShareGongAction != null)
            {
                requestCapabilities_capabilities_ShareGongAction = cmdletContext.Capabilities_ShareGongAction;
            }
            if (requestCapabilities_capabilities_ShareGongAction != null)
            {
                request.Capabilities.ShareGongAction = requestCapabilities_capabilities_ShareGongAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleAnalyticsAction = null;
            if (cmdletContext.Capabilities_ShareGoogleAnalyticsAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleAnalyticsAction = cmdletContext.Capabilities_ShareGoogleAnalyticsAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleAnalyticsAction != null)
            {
                request.Capabilities.ShareGoogleAnalyticsAction = requestCapabilities_capabilities_ShareGoogleAnalyticsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_ShareGoogleAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_ShareGoogleAnalyticsDataSource = cmdletContext.Capabilities_ShareGoogleAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_ShareGoogleAnalyticsDataSource != null)
            {
                request.Capabilities.ShareGoogleAnalyticsDataSource = requestCapabilities_capabilities_ShareGoogleAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleBigQueryDataSource = null;
            if (cmdletContext.Capabilities_ShareGoogleBigQueryDataSource != null)
            {
                requestCapabilities_capabilities_ShareGoogleBigQueryDataSource = cmdletContext.Capabilities_ShareGoogleBigQueryDataSource;
            }
            if (requestCapabilities_capabilities_ShareGoogleBigQueryDataSource != null)
            {
                request.Capabilities.ShareGoogleBigQueryDataSource = requestCapabilities_capabilities_ShareGoogleBigQueryDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleCalendarAction = null;
            if (cmdletContext.Capabilities_ShareGoogleCalendarAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleCalendarAction = cmdletContext.Capabilities_ShareGoogleCalendarAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleCalendarAction != null)
            {
                request.Capabilities.ShareGoogleCalendarAction = requestCapabilities_capabilities_ShareGoogleCalendarAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleChatAction = null;
            if (cmdletContext.Capabilities_ShareGoogleChatAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleChatAction = cmdletContext.Capabilities_ShareGoogleChatAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleChatAction != null)
            {
                request.Capabilities.ShareGoogleChatAction = requestCapabilities_capabilities_ShareGoogleChatAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleDocsAction = null;
            if (cmdletContext.Capabilities_ShareGoogleDocsAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleDocsAction = cmdletContext.Capabilities_ShareGoogleDocsAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleDocsAction != null)
            {
                request.Capabilities.ShareGoogleDocsAction = requestCapabilities_capabilities_ShareGoogleDocsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleDriveAction = null;
            if (cmdletContext.Capabilities_ShareGoogleDriveAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleDriveAction = cmdletContext.Capabilities_ShareGoogleDriveAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleDriveAction != null)
            {
                request.Capabilities.ShareGoogleDriveAction = requestCapabilities_capabilities_ShareGoogleDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareGoogleDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareGoogleDriveKnowledgeBase = cmdletContext.Capabilities_ShareGoogleDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareGoogleDriveKnowledgeBase != null)
            {
                request.Capabilities.ShareGoogleDriveKnowledgeBase = requestCapabilities_capabilities_ShareGoogleDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleMeetAction = null;
            if (cmdletContext.Capabilities_ShareGoogleMeetAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleMeetAction = cmdletContext.Capabilities_ShareGoogleMeetAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleMeetAction != null)
            {
                request.Capabilities.ShareGoogleMeetAction = requestCapabilities_capabilities_ShareGoogleMeetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleSheetsAction = null;
            if (cmdletContext.Capabilities_ShareGoogleSheetsAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleSheetsAction = cmdletContext.Capabilities_ShareGoogleSheetsAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleSheetsAction != null)
            {
                request.Capabilities.ShareGoogleSheetsAction = requestCapabilities_capabilities_ShareGoogleSheetsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleSheetsDataSource = null;
            if (cmdletContext.Capabilities_ShareGoogleSheetsDataSource != null)
            {
                requestCapabilities_capabilities_ShareGoogleSheetsDataSource = cmdletContext.Capabilities_ShareGoogleSheetsDataSource;
            }
            if (requestCapabilities_capabilities_ShareGoogleSheetsDataSource != null)
            {
                request.Capabilities.ShareGoogleSheetsDataSource = requestCapabilities_capabilities_ShareGoogleSheetsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareGoogleSlidesAction = null;
            if (cmdletContext.Capabilities_ShareGoogleSlidesAction != null)
            {
                requestCapabilities_capabilities_ShareGoogleSlidesAction = cmdletContext.Capabilities_ShareGoogleSlidesAction;
            }
            if (requestCapabilities_capabilities_ShareGoogleSlidesAction != null)
            {
                request.Capabilities.ShareGoogleSlidesAction = requestCapabilities_capabilities_ShareGoogleSlidesAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareHGInsightsAction = null;
            if (cmdletContext.Capabilities_ShareHGInsightsAction != null)
            {
                requestCapabilities_capabilities_ShareHGInsightsAction = cmdletContext.Capabilities_ShareHGInsightsAction;
            }
            if (requestCapabilities_capabilities_ShareHGInsightsAction != null)
            {
                request.Capabilities.ShareHGInsightsAction = requestCapabilities_capabilities_ShareHGInsightsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareHarveyLegalAIAction = null;
            if (cmdletContext.Capabilities_ShareHarveyLegalAIAction != null)
            {
                requestCapabilities_capabilities_ShareHarveyLegalAIAction = cmdletContext.Capabilities_ShareHarveyLegalAIAction;
            }
            if (requestCapabilities_capabilities_ShareHarveyLegalAIAction != null)
            {
                request.Capabilities.ShareHarveyLegalAIAction = requestCapabilities_capabilities_ShareHarveyLegalAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareHubspotAction = null;
            if (cmdletContext.Capabilities_ShareHubspotAction != null)
            {
                requestCapabilities_capabilities_ShareHubspotAction = cmdletContext.Capabilities_ShareHubspotAction;
            }
            if (requestCapabilities_capabilities_ShareHubspotAction != null)
            {
                request.Capabilities.ShareHubspotAction = requestCapabilities_capabilities_ShareHubspotAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareHuggingFaceAction = null;
            if (cmdletContext.Capabilities_ShareHuggingFaceAction != null)
            {
                requestCapabilities_capabilities_ShareHuggingFaceAction = cmdletContext.Capabilities_ShareHuggingFaceAction;
            }
            if (requestCapabilities_capabilities_ShareHuggingFaceAction != null)
            {
                request.Capabilities.ShareHuggingFaceAction = requestCapabilities_capabilities_ShareHuggingFaceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareIDCKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareIDCKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareIDCKnowledgeBase = cmdletContext.Capabilities_ShareIDCKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareIDCKnowledgeBase != null)
            {
                request.Capabilities.ShareIDCKnowledgeBase = requestCapabilities_capabilities_ShareIDCKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareImpalaDataSource = null;
            if (cmdletContext.Capabilities_ShareImpalaDataSource != null)
            {
                requestCapabilities_capabilities_ShareImpalaDataSource = cmdletContext.Capabilities_ShareImpalaDataSource;
            }
            if (requestCapabilities_capabilities_ShareImpalaDataSource != null)
            {
                request.Capabilities.ShareImpalaDataSource = requestCapabilities_capabilities_ShareImpalaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareInformaticaCatalogDiscoveryAction = null;
            if (cmdletContext.Capabilities_ShareInformaticaCatalogDiscoveryAction != null)
            {
                requestCapabilities_capabilities_ShareInformaticaCatalogDiscoveryAction = cmdletContext.Capabilities_ShareInformaticaCatalogDiscoveryAction;
            }
            if (requestCapabilities_capabilities_ShareInformaticaCatalogDiscoveryAction != null)
            {
                request.Capabilities.ShareInformaticaCatalogDiscoveryAction = requestCapabilities_capabilities_ShareInformaticaCatalogDiscoveryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareInformaticaDataExplorerAction = null;
            if (cmdletContext.Capabilities_ShareInformaticaDataExplorerAction != null)
            {
                requestCapabilities_capabilities_ShareInformaticaDataExplorerAction = cmdletContext.Capabilities_ShareInformaticaDataExplorerAction;
            }
            if (requestCapabilities_capabilities_ShareInformaticaDataExplorerAction != null)
            {
                request.Capabilities.ShareInformaticaDataExplorerAction = requestCapabilities_capabilities_ShareInformaticaDataExplorerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareIntercomAction = null;
            if (cmdletContext.Capabilities_ShareIntercomAction != null)
            {
                requestCapabilities_capabilities_ShareIntercomAction = cmdletContext.Capabilities_ShareIntercomAction;
            }
            if (requestCapabilities_capabilities_ShareIntercomAction != null)
            {
                request.Capabilities.ShareIntercomAction = requestCapabilities_capabilities_ShareIntercomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareJiraAction = null;
            if (cmdletContext.Capabilities_ShareJiraAction != null)
            {
                requestCapabilities_capabilities_ShareJiraAction = cmdletContext.Capabilities_ShareJiraAction;
            }
            if (requestCapabilities_capabilities_ShareJiraAction != null)
            {
                request.Capabilities.ShareJiraAction = requestCapabilities_capabilities_ShareJiraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareJiraDataSource = null;
            if (cmdletContext.Capabilities_ShareJiraDataSource != null)
            {
                requestCapabilities_capabilities_ShareJiraDataSource = cmdletContext.Capabilities_ShareJiraDataSource;
            }
            if (requestCapabilities_capabilities_ShareJiraDataSource != null)
            {
                request.Capabilities.ShareJiraDataSource = requestCapabilities_capabilities_ShareJiraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareKnowledgeBases = null;
            if (cmdletContext.Capabilities_ShareKnowledgeBases != null)
            {
                requestCapabilities_capabilities_ShareKnowledgeBases = cmdletContext.Capabilities_ShareKnowledgeBases;
            }
            if (requestCapabilities_capabilities_ShareKnowledgeBases != null)
            {
                request.Capabilities.ShareKnowledgeBases = requestCapabilities_capabilities_ShareKnowledgeBases;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareLegoraAction = null;
            if (cmdletContext.Capabilities_ShareLegoraAction != null)
            {
                requestCapabilities_capabilities_ShareLegoraAction = cmdletContext.Capabilities_ShareLegoraAction;
            }
            if (requestCapabilities_capabilities_ShareLegoraAction != null)
            {
                request.Capabilities.ShareLegoraAction = requestCapabilities_capabilities_ShareLegoraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareLinearAction = null;
            if (cmdletContext.Capabilities_ShareLinearAction != null)
            {
                requestCapabilities_capabilities_ShareLinearAction = cmdletContext.Capabilities_ShareLinearAction;
            }
            if (requestCapabilities_capabilities_ShareLinearAction != null)
            {
                request.Capabilities.ShareLinearAction = requestCapabilities_capabilities_ShareLinearAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMCPAction = null;
            if (cmdletContext.Capabilities_ShareMCPAction != null)
            {
                requestCapabilities_capabilities_ShareMCPAction = cmdletContext.Capabilities_ShareMCPAction;
            }
            if (requestCapabilities_capabilities_ShareMCPAction != null)
            {
                request.Capabilities.ShareMCPAction = requestCapabilities_capabilities_ShareMCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMSExchangeAction = null;
            if (cmdletContext.Capabilities_ShareMSExchangeAction != null)
            {
                requestCapabilities_capabilities_ShareMSExchangeAction = cmdletContext.Capabilities_ShareMSExchangeAction;
            }
            if (requestCapabilities_capabilities_ShareMSExchangeAction != null)
            {
                request.Capabilities.ShareMSExchangeAction = requestCapabilities_capabilities_ShareMSExchangeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMSTeamsAction = null;
            if (cmdletContext.Capabilities_ShareMSTeamsAction != null)
            {
                requestCapabilities_capabilities_ShareMSTeamsAction = cmdletContext.Capabilities_ShareMSTeamsAction;
            }
            if (requestCapabilities_capabilities_ShareMSTeamsAction != null)
            {
                request.Capabilities.ShareMSTeamsAction = requestCapabilities_capabilities_ShareMSTeamsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMariaDbDataSource = null;
            if (cmdletContext.Capabilities_ShareMariaDbDataSource != null)
            {
                requestCapabilities_capabilities_ShareMariaDbDataSource = cmdletContext.Capabilities_ShareMariaDbDataSource;
            }
            if (requestCapabilities_capabilities_ShareMariaDbDataSource != null)
            {
                request.Capabilities.ShareMariaDbDataSource = requestCapabilities_capabilities_ShareMariaDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMetaAdsAction = null;
            if (cmdletContext.Capabilities_ShareMetaAdsAction != null)
            {
                requestCapabilities_capabilities_ShareMetaAdsAction = cmdletContext.Capabilities_ShareMetaAdsAction;
            }
            if (requestCapabilities_capabilities_ShareMetaAdsAction != null)
            {
                request.Capabilities.ShareMetaAdsAction = requestCapabilities_capabilities_ShareMetaAdsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMondayAction = null;
            if (cmdletContext.Capabilities_ShareMondayAction != null)
            {
                requestCapabilities_capabilities_ShareMondayAction = cmdletContext.Capabilities_ShareMondayAction;
            }
            if (requestCapabilities_capabilities_ShareMondayAction != null)
            {
                request.Capabilities.ShareMondayAction = requestCapabilities_capabilities_ShareMondayAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMongoAtlasDataSource = null;
            if (cmdletContext.Capabilities_ShareMongoAtlasDataSource != null)
            {
                requestCapabilities_capabilities_ShareMongoAtlasDataSource = cmdletContext.Capabilities_ShareMongoAtlasDataSource;
            }
            if (requestCapabilities_capabilities_ShareMongoAtlasDataSource != null)
            {
                request.Capabilities.ShareMongoAtlasDataSource = requestCapabilities_capabilities_ShareMongoAtlasDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMongoDbDataSource = null;
            if (cmdletContext.Capabilities_ShareMongoDbDataSource != null)
            {
                requestCapabilities_capabilities_ShareMongoDbDataSource = cmdletContext.Capabilities_ShareMongoDbDataSource;
            }
            if (requestCapabilities_capabilities_ShareMongoDbDataSource != null)
            {
                request.Capabilities.ShareMongoDbDataSource = requestCapabilities_capabilities_ShareMongoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMoodysAction = null;
            if (cmdletContext.Capabilities_ShareMoodysAction != null)
            {
                requestCapabilities_capabilities_ShareMoodysAction = cmdletContext.Capabilities_ShareMoodysAction;
            }
            if (requestCapabilities_capabilities_ShareMoodysAction != null)
            {
                request.Capabilities.ShareMoodysAction = requestCapabilities_capabilities_ShareMoodysAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareMySqlDataSource = null;
            if (cmdletContext.Capabilities_ShareMySqlDataSource != null)
            {
                requestCapabilities_capabilities_ShareMySqlDataSource = cmdletContext.Capabilities_ShareMySqlDataSource;
            }
            if (requestCapabilities_capabilities_ShareMySqlDataSource != null)
            {
                request.Capabilities.ShareMySqlDataSource = requestCapabilities_capabilities_ShareMySqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareNetDocumentsAction = null;
            if (cmdletContext.Capabilities_ShareNetDocumentsAction != null)
            {
                requestCapabilities_capabilities_ShareNetDocumentsAction = cmdletContext.Capabilities_ShareNetDocumentsAction;
            }
            if (requestCapabilities_capabilities_ShareNetDocumentsAction != null)
            {
                request.Capabilities.ShareNetDocumentsAction = requestCapabilities_capabilities_ShareNetDocumentsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareNewRelicAction = null;
            if (cmdletContext.Capabilities_ShareNewRelicAction != null)
            {
                requestCapabilities_capabilities_ShareNewRelicAction = cmdletContext.Capabilities_ShareNewRelicAction;
            }
            if (requestCapabilities_capabilities_ShareNewRelicAction != null)
            {
                request.Capabilities.ShareNewRelicAction = requestCapabilities_capabilities_ShareNewRelicAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareNotionAction = null;
            if (cmdletContext.Capabilities_ShareNotionAction != null)
            {
                requestCapabilities_capabilities_ShareNotionAction = cmdletContext.Capabilities_ShareNotionAction;
            }
            if (requestCapabilities_capabilities_ShareNotionAction != null)
            {
                request.Capabilities.ShareNotionAction = requestCapabilities_capabilities_ShareNotionAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareOneDriveAction = null;
            if (cmdletContext.Capabilities_ShareOneDriveAction != null)
            {
                requestCapabilities_capabilities_ShareOneDriveAction = cmdletContext.Capabilities_ShareOneDriveAction;
            }
            if (requestCapabilities_capabilities_ShareOneDriveAction != null)
            {
                request.Capabilities.ShareOneDriveAction = requestCapabilities_capabilities_ShareOneDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareOneDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareOneDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareOneDriveKnowledgeBase = cmdletContext.Capabilities_ShareOneDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareOneDriveKnowledgeBase != null)
            {
                request.Capabilities.ShareOneDriveKnowledgeBase = requestCapabilities_capabilities_ShareOneDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareOneNoteAction = null;
            if (cmdletContext.Capabilities_ShareOneNoteAction != null)
            {
                requestCapabilities_capabilities_ShareOneNoteAction = cmdletContext.Capabilities_ShareOneNoteAction;
            }
            if (requestCapabilities_capabilities_ShareOneNoteAction != null)
            {
                request.Capabilities.ShareOneNoteAction = requestCapabilities_capabilities_ShareOneNoteAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareOpenAPIAction = null;
            if (cmdletContext.Capabilities_ShareOpenAPIAction != null)
            {
                requestCapabilities_capabilities_ShareOpenAPIAction = cmdletContext.Capabilities_ShareOpenAPIAction;
            }
            if (requestCapabilities_capabilities_ShareOpenAPIAction != null)
            {
                request.Capabilities.ShareOpenAPIAction = requestCapabilities_capabilities_ShareOpenAPIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareOpenSearchDataSource = null;
            if (cmdletContext.Capabilities_ShareOpenSearchDataSource != null)
            {
                requestCapabilities_capabilities_ShareOpenSearchDataSource = cmdletContext.Capabilities_ShareOpenSearchDataSource;
            }
            if (requestCapabilities_capabilities_ShareOpenSearchDataSource != null)
            {
                request.Capabilities.ShareOpenSearchDataSource = requestCapabilities_capabilities_ShareOpenSearchDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareOracleDataSource = null;
            if (cmdletContext.Capabilities_ShareOracleDataSource != null)
            {
                requestCapabilities_capabilities_ShareOracleDataSource = cmdletContext.Capabilities_ShareOracleDataSource;
            }
            if (requestCapabilities_capabilities_ShareOracleDataSource != null)
            {
                request.Capabilities.ShareOracleDataSource = requestCapabilities_capabilities_ShareOracleDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePagerDutyAction = null;
            if (cmdletContext.Capabilities_SharePagerDutyAction != null)
            {
                requestCapabilities_capabilities_SharePagerDutyAction = cmdletContext.Capabilities_SharePagerDutyAction;
            }
            if (requestCapabilities_capabilities_SharePagerDutyAction != null)
            {
                request.Capabilities.SharePagerDutyAction = requestCapabilities_capabilities_SharePagerDutyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePagerDutyAgentAction = null;
            if (cmdletContext.Capabilities_SharePagerDutyAgentAction != null)
            {
                requestCapabilities_capabilities_SharePagerDutyAgentAction = cmdletContext.Capabilities_SharePagerDutyAgentAction;
            }
            if (requestCapabilities_capabilities_SharePagerDutyAgentAction != null)
            {
                request.Capabilities.SharePagerDutyAgentAction = requestCapabilities_capabilities_SharePagerDutyAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePayPalDataSource = null;
            if (cmdletContext.Capabilities_SharePayPalDataSource != null)
            {
                requestCapabilities_capabilities_SharePayPalDataSource = cmdletContext.Capabilities_SharePayPalDataSource;
            }
            if (requestCapabilities_capabilities_SharePayPalDataSource != null)
            {
                request.Capabilities.SharePayPalDataSource = requestCapabilities_capabilities_SharePayPalDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePlugin = null;
            if (cmdletContext.Capabilities_SharePlugin != null)
            {
                requestCapabilities_capabilities_SharePlugin = cmdletContext.Capabilities_SharePlugin;
            }
            if (requestCapabilities_capabilities_SharePlugin != null)
            {
                request.Capabilities.SharePlugin = requestCapabilities_capabilities_SharePlugin;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePointAction = null;
            if (cmdletContext.Capabilities_SharePointAction != null)
            {
                requestCapabilities_capabilities_SharePointAction = cmdletContext.Capabilities_SharePointAction;
            }
            if (requestCapabilities_capabilities_SharePointAction != null)
            {
                request.Capabilities.SharePointAction = requestCapabilities_capabilities_SharePointAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePointKnowledgeBase = null;
            if (cmdletContext.Capabilities_SharePointKnowledgeBase != null)
            {
                requestCapabilities_capabilities_SharePointKnowledgeBase = cmdletContext.Capabilities_SharePointKnowledgeBase;
            }
            if (requestCapabilities_capabilities_SharePointKnowledgeBase != null)
            {
                request.Capabilities.SharePointKnowledgeBase = requestCapabilities_capabilities_SharePointKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePostgreSqlDataSource = null;
            if (cmdletContext.Capabilities_SharePostgreSqlDataSource != null)
            {
                requestCapabilities_capabilities_SharePostgreSqlDataSource = cmdletContext.Capabilities_SharePostgreSqlDataSource;
            }
            if (requestCapabilities_capabilities_SharePostgreSqlDataSource != null)
            {
                request.Capabilities.SharePostgreSqlDataSource = requestCapabilities_capabilities_SharePostgreSqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SharePrestoDataSource = null;
            if (cmdletContext.Capabilities_SharePrestoDataSource != null)
            {
                requestCapabilities_capabilities_SharePrestoDataSource = cmdletContext.Capabilities_SharePrestoDataSource;
            }
            if (requestCapabilities_capabilities_SharePrestoDataSource != null)
            {
                request.Capabilities.SharePrestoDataSource = requestCapabilities_capabilities_SharePrestoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareQBusinessKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareQBusinessKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareQBusinessKnowledgeBase = cmdletContext.Capabilities_ShareQBusinessKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareQBusinessKnowledgeBase != null)
            {
                request.Capabilities.ShareQBusinessKnowledgeBase = requestCapabilities_capabilities_ShareQBusinessKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareQuickBooksAction = null;
            if (cmdletContext.Capabilities_ShareQuickBooksAction != null)
            {
                requestCapabilities_capabilities_ShareQuickBooksAction = cmdletContext.Capabilities_ShareQuickBooksAction;
            }
            if (requestCapabilities_capabilities_ShareQuickBooksAction != null)
            {
                request.Capabilities.ShareQuickBooksAction = requestCapabilities_capabilities_ShareQuickBooksAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareRadiantDataSource = null;
            if (cmdletContext.Capabilities_ShareRadiantDataSource != null)
            {
                requestCapabilities_capabilities_ShareRadiantDataSource = cmdletContext.Capabilities_ShareRadiantDataSource;
            }
            if (requestCapabilities_capabilities_ShareRadiantDataSource != null)
            {
                request.Capabilities.ShareRadiantDataSource = requestCapabilities_capabilities_ShareRadiantDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareRdsDataSource = null;
            if (cmdletContext.Capabilities_ShareRdsDataSource != null)
            {
                requestCapabilities_capabilities_ShareRdsDataSource = cmdletContext.Capabilities_ShareRdsDataSource;
            }
            if (requestCapabilities_capabilities_ShareRdsDataSource != null)
            {
                request.Capabilities.ShareRdsDataSource = requestCapabilities_capabilities_ShareRdsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareRedshiftAutoDiscoveredDataSource = null;
            if (cmdletContext.Capabilities_ShareRedshiftAutoDiscoveredDataSource != null)
            {
                requestCapabilities_capabilities_ShareRedshiftAutoDiscoveredDataSource = cmdletContext.Capabilities_ShareRedshiftAutoDiscoveredDataSource;
            }
            if (requestCapabilities_capabilities_ShareRedshiftAutoDiscoveredDataSource != null)
            {
                request.Capabilities.ShareRedshiftAutoDiscoveredDataSource = requestCapabilities_capabilities_ShareRedshiftAutoDiscoveredDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareRedshiftManualDataSource = null;
            if (cmdletContext.Capabilities_ShareRedshiftManualDataSource != null)
            {
                requestCapabilities_capabilities_ShareRedshiftManualDataSource = cmdletContext.Capabilities_ShareRedshiftManualDataSource;
            }
            if (requestCapabilities_capabilities_ShareRedshiftManualDataSource != null)
            {
                request.Capabilities.ShareRedshiftManualDataSource = requestCapabilities_capabilities_ShareRedshiftManualDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareS3AnalyticsDataSource = null;
            if (cmdletContext.Capabilities_ShareS3AnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_ShareS3AnalyticsDataSource = cmdletContext.Capabilities_ShareS3AnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_ShareS3AnalyticsDataSource != null)
            {
                request.Capabilities.ShareS3AnalyticsDataSource = requestCapabilities_capabilities_ShareS3AnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareS3DataSource = null;
            if (cmdletContext.Capabilities_ShareS3DataSource != null)
            {
                requestCapabilities_capabilities_ShareS3DataSource = cmdletContext.Capabilities_ShareS3DataSource;
            }
            if (requestCapabilities_capabilities_ShareS3DataSource != null)
            {
                request.Capabilities.ShareS3DataSource = requestCapabilities_capabilities_ShareS3DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareS3KnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareS3KnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareS3KnowledgeBase = cmdletContext.Capabilities_ShareS3KnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareS3KnowledgeBase != null)
            {
                request.Capabilities.ShareS3KnowledgeBase = requestCapabilities_capabilities_ShareS3KnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareS3TablesDataSource = null;
            if (cmdletContext.Capabilities_ShareS3TablesDataSource != null)
            {
                requestCapabilities_capabilities_ShareS3TablesDataSource = cmdletContext.Capabilities_ShareS3TablesDataSource;
            }
            if (requestCapabilities_capabilities_ShareS3TablesDataSource != null)
            {
                request.Capabilities.ShareS3TablesDataSource = requestCapabilities_capabilities_ShareS3TablesDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSAPBillOfMaterialAction = null;
            if (cmdletContext.Capabilities_ShareSAPBillOfMaterialAction != null)
            {
                requestCapabilities_capabilities_ShareSAPBillOfMaterialAction = cmdletContext.Capabilities_ShareSAPBillOfMaterialAction;
            }
            if (requestCapabilities_capabilities_ShareSAPBillOfMaterialAction != null)
            {
                request.Capabilities.ShareSAPBillOfMaterialAction = requestCapabilities_capabilities_ShareSAPBillOfMaterialAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSAPBusinessPartnerAction = null;
            if (cmdletContext.Capabilities_ShareSAPBusinessPartnerAction != null)
            {
                requestCapabilities_capabilities_ShareSAPBusinessPartnerAction = cmdletContext.Capabilities_ShareSAPBusinessPartnerAction;
            }
            if (requestCapabilities_capabilities_ShareSAPBusinessPartnerAction != null)
            {
                request.Capabilities.ShareSAPBusinessPartnerAction = requestCapabilities_capabilities_ShareSAPBusinessPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSAPMaterialStockAction = null;
            if (cmdletContext.Capabilities_ShareSAPMaterialStockAction != null)
            {
                requestCapabilities_capabilities_ShareSAPMaterialStockAction = cmdletContext.Capabilities_ShareSAPMaterialStockAction;
            }
            if (requestCapabilities_capabilities_ShareSAPMaterialStockAction != null)
            {
                request.Capabilities.ShareSAPMaterialStockAction = requestCapabilities_capabilities_ShareSAPMaterialStockAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSAPPhysicalInventoryAction = null;
            if (cmdletContext.Capabilities_ShareSAPPhysicalInventoryAction != null)
            {
                requestCapabilities_capabilities_ShareSAPPhysicalInventoryAction = cmdletContext.Capabilities_ShareSAPPhysicalInventoryAction;
            }
            if (requestCapabilities_capabilities_ShareSAPPhysicalInventoryAction != null)
            {
                request.Capabilities.ShareSAPPhysicalInventoryAction = requestCapabilities_capabilities_ShareSAPPhysicalInventoryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSAPProductMasterDataAction = null;
            if (cmdletContext.Capabilities_ShareSAPProductMasterDataAction != null)
            {
                requestCapabilities_capabilities_ShareSAPProductMasterDataAction = cmdletContext.Capabilities_ShareSAPProductMasterDataAction;
            }
            if (requestCapabilities_capabilities_ShareSAPProductMasterDataAction != null)
            {
                request.Capabilities.ShareSAPProductMasterDataAction = requestCapabilities_capabilities_ShareSAPProductMasterDataAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSalesforceAction = null;
            if (cmdletContext.Capabilities_ShareSalesforceAction != null)
            {
                requestCapabilities_capabilities_ShareSalesforceAction = cmdletContext.Capabilities_ShareSalesforceAction;
            }
            if (requestCapabilities_capabilities_ShareSalesforceAction != null)
            {
                request.Capabilities.ShareSalesforceAction = requestCapabilities_capabilities_ShareSalesforceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSalesforceDataSource = null;
            if (cmdletContext.Capabilities_ShareSalesforceDataSource != null)
            {
                requestCapabilities_capabilities_ShareSalesforceDataSource = cmdletContext.Capabilities_ShareSalesforceDataSource;
            }
            if (requestCapabilities_capabilities_ShareSalesforceDataSource != null)
            {
                request.Capabilities.ShareSalesforceDataSource = requestCapabilities_capabilities_ShareSalesforceDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSandPGMIAction = null;
            if (cmdletContext.Capabilities_ShareSandPGMIAction != null)
            {
                requestCapabilities_capabilities_ShareSandPGMIAction = cmdletContext.Capabilities_ShareSandPGMIAction;
            }
            if (requestCapabilities_capabilities_ShareSandPGMIAction != null)
            {
                request.Capabilities.ShareSandPGMIAction = requestCapabilities_capabilities_ShareSandPGMIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSandPGlobalEnergyAction = null;
            if (cmdletContext.Capabilities_ShareSandPGlobalEnergyAction != null)
            {
                requestCapabilities_capabilities_ShareSandPGlobalEnergyAction = cmdletContext.Capabilities_ShareSandPGlobalEnergyAction;
            }
            if (requestCapabilities_capabilities_ShareSandPGlobalEnergyAction != null)
            {
                request.Capabilities.ShareSandPGlobalEnergyAction = requestCapabilities_capabilities_ShareSandPGlobalEnergyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSapHanaDataSource = null;
            if (cmdletContext.Capabilities_ShareSapHanaDataSource != null)
            {
                requestCapabilities_capabilities_ShareSapHanaDataSource = cmdletContext.Capabilities_ShareSapHanaDataSource;
            }
            if (requestCapabilities_capabilities_ShareSapHanaDataSource != null)
            {
                request.Capabilities.ShareSapHanaDataSource = requestCapabilities_capabilities_ShareSapHanaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareServiceNowAction = null;
            if (cmdletContext.Capabilities_ShareServiceNowAction != null)
            {
                requestCapabilities_capabilities_ShareServiceNowAction = cmdletContext.Capabilities_ShareServiceNowAction;
            }
            if (requestCapabilities_capabilities_ShareServiceNowAction != null)
            {
                request.Capabilities.ShareServiceNowAction = requestCapabilities_capabilities_ShareServiceNowAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareServiceNowDataSource = null;
            if (cmdletContext.Capabilities_ShareServiceNowDataSource != null)
            {
                requestCapabilities_capabilities_ShareServiceNowDataSource = cmdletContext.Capabilities_ShareServiceNowDataSource;
            }
            if (requestCapabilities_capabilities_ShareServiceNowDataSource != null)
            {
                request.Capabilities.ShareServiceNowDataSource = requestCapabilities_capabilities_ShareServiceNowDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSharePointAction = null;
            if (cmdletContext.Capabilities_ShareSharePointAction != null)
            {
                requestCapabilities_capabilities_ShareSharePointAction = cmdletContext.Capabilities_ShareSharePointAction;
            }
            if (requestCapabilities_capabilities_ShareSharePointAction != null)
            {
                request.Capabilities.ShareSharePointAction = requestCapabilities_capabilities_ShareSharePointAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSharePointKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareSharePointKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareSharePointKnowledgeBase = cmdletContext.Capabilities_ShareSharePointKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareSharePointKnowledgeBase != null)
            {
                request.Capabilities.ShareSharePointKnowledgeBase = requestCapabilities_capabilities_ShareSharePointKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareShopifyAction = null;
            if (cmdletContext.Capabilities_ShareShopifyAction != null)
            {
                requestCapabilities_capabilities_ShareShopifyAction = cmdletContext.Capabilities_ShareShopifyAction;
            }
            if (requestCapabilities_capabilities_ShareShopifyAction != null)
            {
                request.Capabilities.ShareShopifyAction = requestCapabilities_capabilities_ShareShopifyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSkill = null;
            if (cmdletContext.Capabilities_ShareSkill != null)
            {
                requestCapabilities_capabilities_ShareSkill = cmdletContext.Capabilities_ShareSkill;
            }
            if (requestCapabilities_capabilities_ShareSkill != null)
            {
                request.Capabilities.ShareSkill = requestCapabilities_capabilities_ShareSkill;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSkillWithNamespace = null;
            if (cmdletContext.Capabilities_ShareSkillWithNamespace != null)
            {
                requestCapabilities_capabilities_ShareSkillWithNamespace = cmdletContext.Capabilities_ShareSkillWithNamespace;
            }
            if (requestCapabilities_capabilities_ShareSkillWithNamespace != null)
            {
                request.Capabilities.ShareSkillWithNamespace = requestCapabilities_capabilities_ShareSkillWithNamespace;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSlackAction = null;
            if (cmdletContext.Capabilities_ShareSlackAction != null)
            {
                requestCapabilities_capabilities_ShareSlackAction = cmdletContext.Capabilities_ShareSlackAction;
            }
            if (requestCapabilities_capabilities_ShareSlackAction != null)
            {
                request.Capabilities.ShareSlackAction = requestCapabilities_capabilities_ShareSlackAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSmartsheetAction = null;
            if (cmdletContext.Capabilities_ShareSmartsheetAction != null)
            {
                requestCapabilities_capabilities_ShareSmartsheetAction = cmdletContext.Capabilities_ShareSmartsheetAction;
            }
            if (requestCapabilities_capabilities_ShareSmartsheetAction != null)
            {
                request.Capabilities.ShareSmartsheetAction = requestCapabilities_capabilities_ShareSmartsheetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSnowFlakeAction = null;
            if (cmdletContext.Capabilities_ShareSnowFlakeAction != null)
            {
                requestCapabilities_capabilities_ShareSnowFlakeAction = cmdletContext.Capabilities_ShareSnowFlakeAction;
            }
            if (requestCapabilities_capabilities_ShareSnowFlakeAction != null)
            {
                request.Capabilities.ShareSnowFlakeAction = requestCapabilities_capabilities_ShareSnowFlakeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSnowflakeDataSource = null;
            if (cmdletContext.Capabilities_ShareSnowflakeDataSource != null)
            {
                requestCapabilities_capabilities_ShareSnowflakeDataSource = cmdletContext.Capabilities_ShareSnowflakeDataSource;
            }
            if (requestCapabilities_capabilities_ShareSnowflakeDataSource != null)
            {
                request.Capabilities.ShareSnowflakeDataSource = requestCapabilities_capabilities_ShareSnowflakeDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSpace = null;
            if (cmdletContext.Capabilities_ShareSpace != null)
            {
                requestCapabilities_capabilities_ShareSpace = cmdletContext.Capabilities_ShareSpace;
            }
            if (requestCapabilities_capabilities_ShareSpace != null)
            {
                request.Capabilities.ShareSpaces = requestCapabilities_capabilities_ShareSpace;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSparkDataSource = null;
            if (cmdletContext.Capabilities_ShareSparkDataSource != null)
            {
                requestCapabilities_capabilities_ShareSparkDataSource = cmdletContext.Capabilities_ShareSparkDataSource;
            }
            if (requestCapabilities_capabilities_ShareSparkDataSource != null)
            {
                request.Capabilities.ShareSparkDataSource = requestCapabilities_capabilities_ShareSparkDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSqlServerDataSource = null;
            if (cmdletContext.Capabilities_ShareSqlServerDataSource != null)
            {
                requestCapabilities_capabilities_ShareSqlServerDataSource = cmdletContext.Capabilities_ShareSqlServerDataSource;
            }
            if (requestCapabilities_capabilities_ShareSqlServerDataSource != null)
            {
                request.Capabilities.ShareSqlServerDataSource = requestCapabilities_capabilities_ShareSqlServerDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareSquareDataSource = null;
            if (cmdletContext.Capabilities_ShareSquareDataSource != null)
            {
                requestCapabilities_capabilities_ShareSquareDataSource = cmdletContext.Capabilities_ShareSquareDataSource;
            }
            if (requestCapabilities_capabilities_ShareSquareDataSource != null)
            {
                request.Capabilities.ShareSquareDataSource = requestCapabilities_capabilities_ShareSquareDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareStarburstDataSource = null;
            if (cmdletContext.Capabilities_ShareStarburstDataSource != null)
            {
                requestCapabilities_capabilities_ShareStarburstDataSource = cmdletContext.Capabilities_ShareStarburstDataSource;
            }
            if (requestCapabilities_capabilities_ShareStarburstDataSource != null)
            {
                request.Capabilities.ShareStarburstDataSource = requestCapabilities_capabilities_ShareStarburstDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareTableauAction = null;
            if (cmdletContext.Capabilities_ShareTableauAction != null)
            {
                requestCapabilities_capabilities_ShareTableauAction = cmdletContext.Capabilities_ShareTableauAction;
            }
            if (requestCapabilities_capabilities_ShareTableauAction != null)
            {
                request.Capabilities.ShareTableauAction = requestCapabilities_capabilities_ShareTableauAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareTeradataDataSource = null;
            if (cmdletContext.Capabilities_ShareTeradataDataSource != null)
            {
                requestCapabilities_capabilities_ShareTeradataDataSource = cmdletContext.Capabilities_ShareTeradataDataSource;
            }
            if (requestCapabilities_capabilities_ShareTeradataDataSource != null)
            {
                request.Capabilities.ShareTeradataDataSource = requestCapabilities_capabilities_ShareTeradataDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareTextractAction = null;
            if (cmdletContext.Capabilities_ShareTextractAction != null)
            {
                requestCapabilities_capabilities_ShareTextractAction = cmdletContext.Capabilities_ShareTextractAction;
            }
            if (requestCapabilities_capabilities_ShareTextractAction != null)
            {
                request.Capabilities.ShareTextractAction = requestCapabilities_capabilities_ShareTextractAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareTimestreamDataSource = null;
            if (cmdletContext.Capabilities_ShareTimestreamDataSource != null)
            {
                requestCapabilities_capabilities_ShareTimestreamDataSource = cmdletContext.Capabilities_ShareTimestreamDataSource;
            }
            if (requestCapabilities_capabilities_ShareTimestreamDataSource != null)
            {
                request.Capabilities.ShareTimestreamDataSource = requestCapabilities_capabilities_ShareTimestreamDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareTrinoDataSource = null;
            if (cmdletContext.Capabilities_ShareTrinoDataSource != null)
            {
                requestCapabilities_capabilities_ShareTrinoDataSource = cmdletContext.Capabilities_ShareTrinoDataSource;
            }
            if (requestCapabilities_capabilities_ShareTrinoDataSource != null)
            {
                request.Capabilities.ShareTrinoDataSource = requestCapabilities_capabilities_ShareTrinoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareTwitterDataSource = null;
            if (cmdletContext.Capabilities_ShareTwitterDataSource != null)
            {
                requestCapabilities_capabilities_ShareTwitterDataSource = cmdletContext.Capabilities_ShareTwitterDataSource;
            }
            if (requestCapabilities_capabilities_ShareTwitterDataSource != null)
            {
                request.Capabilities.ShareTwitterDataSource = requestCapabilities_capabilities_ShareTwitterDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareVeriskAction = null;
            if (cmdletContext.Capabilities_ShareVeriskAction != null)
            {
                requestCapabilities_capabilities_ShareVeriskAction = cmdletContext.Capabilities_ShareVeriskAction;
            }
            if (requestCapabilities_capabilities_ShareVeriskAction != null)
            {
                request.Capabilities.ShareVeriskAction = requestCapabilities_capabilities_ShareVeriskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareVisierAgentAction = null;
            if (cmdletContext.Capabilities_ShareVisierAgentAction != null)
            {
                requestCapabilities_capabilities_ShareVisierAgentAction = cmdletContext.Capabilities_ShareVisierAgentAction;
            }
            if (requestCapabilities_capabilities_ShareVisierAgentAction != null)
            {
                request.Capabilities.ShareVisierAgentAction = requestCapabilities_capabilities_ShareVisierAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareWebCrawlerKnowledgeBase = null;
            if (cmdletContext.Capabilities_ShareWebCrawlerKnowledgeBase != null)
            {
                requestCapabilities_capabilities_ShareWebCrawlerKnowledgeBase = cmdletContext.Capabilities_ShareWebCrawlerKnowledgeBase;
            }
            if (requestCapabilities_capabilities_ShareWebCrawlerKnowledgeBase != null)
            {
                request.Capabilities.ShareWebCrawlerKnowledgeBase = requestCapabilities_capabilities_ShareWebCrawlerKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareWhatsAppAction = null;
            if (cmdletContext.Capabilities_ShareWhatsAppAction != null)
            {
                requestCapabilities_capabilities_ShareWhatsAppAction = cmdletContext.Capabilities_ShareWhatsAppAction;
            }
            if (requestCapabilities_capabilities_ShareWhatsAppAction != null)
            {
                request.Capabilities.ShareWhatsAppAction = requestCapabilities_capabilities_ShareWhatsAppAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareZapierAction = null;
            if (cmdletContext.Capabilities_ShareZapierAction != null)
            {
                requestCapabilities_capabilities_ShareZapierAction = cmdletContext.Capabilities_ShareZapierAction;
            }
            if (requestCapabilities_capabilities_ShareZapierAction != null)
            {
                request.Capabilities.ShareZapierAction = requestCapabilities_capabilities_ShareZapierAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareZendeskAction = null;
            if (cmdletContext.Capabilities_ShareZendeskAction != null)
            {
                requestCapabilities_capabilities_ShareZendeskAction = cmdletContext.Capabilities_ShareZendeskAction;
            }
            if (requestCapabilities_capabilities_ShareZendeskAction != null)
            {
                request.Capabilities.ShareZendeskAction = requestCapabilities_capabilities_ShareZendeskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareZoomAction = null;
            if (cmdletContext.Capabilities_ShareZoomAction != null)
            {
                requestCapabilities_capabilities_ShareZoomAction = cmdletContext.Capabilities_ShareZoomAction;
            }
            if (requestCapabilities_capabilities_ShareZoomAction != null)
            {
                request.Capabilities.ShareZoomAction = requestCapabilities_capabilities_ShareZoomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShareZoomInfoAction = null;
            if (cmdletContext.Capabilities_ShareZoomInfoAction != null)
            {
                requestCapabilities_capabilities_ShareZoomInfoAction = cmdletContext.Capabilities_ShareZoomInfoAction;
            }
            if (requestCapabilities_capabilities_ShareZoomInfoAction != null)
            {
                request.Capabilities.ShareZoomInfoAction = requestCapabilities_capabilities_ShareZoomInfoAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ShopifyAction = null;
            if (cmdletContext.Capabilities_ShopifyAction != null)
            {
                requestCapabilities_capabilities_ShopifyAction = cmdletContext.Capabilities_ShopifyAction;
            }
            if (requestCapabilities_capabilities_ShopifyAction != null)
            {
                request.Capabilities.ShopifyAction = requestCapabilities_capabilities_ShopifyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Skill = null;
            if (cmdletContext.Capabilities_Skill != null)
            {
                requestCapabilities_capabilities_Skill = cmdletContext.Capabilities_Skill;
            }
            if (requestCapabilities_capabilities_Skill != null)
            {
                request.Capabilities.Skill = requestCapabilities_capabilities_Skill;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SlackAction = null;
            if (cmdletContext.Capabilities_SlackAction != null)
            {
                requestCapabilities_capabilities_SlackAction = cmdletContext.Capabilities_SlackAction;
            }
            if (requestCapabilities_capabilities_SlackAction != null)
            {
                request.Capabilities.SlackAction = requestCapabilities_capabilities_SlackAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SmartsheetAction = null;
            if (cmdletContext.Capabilities_SmartsheetAction != null)
            {
                requestCapabilities_capabilities_SmartsheetAction = cmdletContext.Capabilities_SmartsheetAction;
            }
            if (requestCapabilities_capabilities_SmartsheetAction != null)
            {
                request.Capabilities.SmartsheetAction = requestCapabilities_capabilities_SmartsheetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SnowFlakeAction = null;
            if (cmdletContext.Capabilities_SnowFlakeAction != null)
            {
                requestCapabilities_capabilities_SnowFlakeAction = cmdletContext.Capabilities_SnowFlakeAction;
            }
            if (requestCapabilities_capabilities_SnowFlakeAction != null)
            {
                request.Capabilities.SnowFlakeAction = requestCapabilities_capabilities_SnowFlakeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SnowflakeDataSource = null;
            if (cmdletContext.Capabilities_SnowflakeDataSource != null)
            {
                requestCapabilities_capabilities_SnowflakeDataSource = cmdletContext.Capabilities_SnowflakeDataSource;
            }
            if (requestCapabilities_capabilities_SnowflakeDataSource != null)
            {
                request.Capabilities.SnowflakeDataSource = requestCapabilities_capabilities_SnowflakeDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Space = null;
            if (cmdletContext.Capabilities_Space != null)
            {
                requestCapabilities_capabilities_Space = cmdletContext.Capabilities_Space;
            }
            if (requestCapabilities_capabilities_Space != null)
            {
                request.Capabilities.Space = requestCapabilities_capabilities_Space;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SparkDataSource = null;
            if (cmdletContext.Capabilities_SparkDataSource != null)
            {
                requestCapabilities_capabilities_SparkDataSource = cmdletContext.Capabilities_SparkDataSource;
            }
            if (requestCapabilities_capabilities_SparkDataSource != null)
            {
                request.Capabilities.SparkDataSource = requestCapabilities_capabilities_SparkDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SqlServerDataSource = null;
            if (cmdletContext.Capabilities_SqlServerDataSource != null)
            {
                requestCapabilities_capabilities_SqlServerDataSource = cmdletContext.Capabilities_SqlServerDataSource;
            }
            if (requestCapabilities_capabilities_SqlServerDataSource != null)
            {
                request.Capabilities.SqlServerDataSource = requestCapabilities_capabilities_SqlServerDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SquareDataSource = null;
            if (cmdletContext.Capabilities_SquareDataSource != null)
            {
                requestCapabilities_capabilities_SquareDataSource = cmdletContext.Capabilities_SquareDataSource;
            }
            if (requestCapabilities_capabilities_SquareDataSource != null)
            {
                request.Capabilities.SquareDataSource = requestCapabilities_capabilities_SquareDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_StarburstDataSource = null;
            if (cmdletContext.Capabilities_StarburstDataSource != null)
            {
                requestCapabilities_capabilities_StarburstDataSource = cmdletContext.Capabilities_StarburstDataSource;
            }
            if (requestCapabilities_capabilities_StarburstDataSource != null)
            {
                request.Capabilities.StarburstDataSource = requestCapabilities_capabilities_StarburstDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Story = null;
            if (cmdletContext.Capabilities_Story != null)
            {
                requestCapabilities_capabilities_Story = cmdletContext.Capabilities_Story;
            }
            if (requestCapabilities_capabilities_Story != null)
            {
                request.Capabilities.Story = requestCapabilities_capabilities_Story;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_SubscribeDashboardEmailReport = null;
            if (cmdletContext.Capabilities_SubscribeDashboardEmailReport != null)
            {
                requestCapabilities_capabilities_SubscribeDashboardEmailReport = cmdletContext.Capabilities_SubscribeDashboardEmailReport;
            }
            if (requestCapabilities_capabilities_SubscribeDashboardEmailReport != null)
            {
                request.Capabilities.SubscribeDashboardEmailReports = requestCapabilities_capabilities_SubscribeDashboardEmailReport;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TableauAction = null;
            if (cmdletContext.Capabilities_TableauAction != null)
            {
                requestCapabilities_capabilities_TableauAction = cmdletContext.Capabilities_TableauAction;
            }
            if (requestCapabilities_capabilities_TableauAction != null)
            {
                request.Capabilities.TableauAction = requestCapabilities_capabilities_TableauAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TaskManagement = null;
            if (cmdletContext.Capabilities_TaskManagement != null)
            {
                requestCapabilities_capabilities_TaskManagement = cmdletContext.Capabilities_TaskManagement;
            }
            if (requestCapabilities_capabilities_TaskManagement != null)
            {
                request.Capabilities.TaskManagement = requestCapabilities_capabilities_TaskManagement;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TeradataDataSource = null;
            if (cmdletContext.Capabilities_TeradataDataSource != null)
            {
                requestCapabilities_capabilities_TeradataDataSource = cmdletContext.Capabilities_TeradataDataSource;
            }
            if (requestCapabilities_capabilities_TeradataDataSource != null)
            {
                request.Capabilities.TeradataDataSource = requestCapabilities_capabilities_TeradataDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TextractAction = null;
            if (cmdletContext.Capabilities_TextractAction != null)
            {
                requestCapabilities_capabilities_TextractAction = cmdletContext.Capabilities_TextractAction;
            }
            if (requestCapabilities_capabilities_TextractAction != null)
            {
                request.Capabilities.TextractAction = requestCapabilities_capabilities_TextractAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TimestreamDataSource = null;
            if (cmdletContext.Capabilities_TimestreamDataSource != null)
            {
                requestCapabilities_capabilities_TimestreamDataSource = cmdletContext.Capabilities_TimestreamDataSource;
            }
            if (requestCapabilities_capabilities_TimestreamDataSource != null)
            {
                request.Capabilities.TimestreamDataSource = requestCapabilities_capabilities_TimestreamDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Topic = null;
            if (cmdletContext.Capabilities_Topic != null)
            {
                requestCapabilities_capabilities_Topic = cmdletContext.Capabilities_Topic;
            }
            if (requestCapabilities_capabilities_Topic != null)
            {
                request.Capabilities.Topic = requestCapabilities_capabilities_Topic;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_Trigger = null;
            if (cmdletContext.Capabilities_Trigger != null)
            {
                requestCapabilities_capabilities_Trigger = cmdletContext.Capabilities_Trigger;
            }
            if (requestCapabilities_capabilities_Trigger != null)
            {
                request.Capabilities.Trigger = requestCapabilities_capabilities_Trigger;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TrinoDataSource = null;
            if (cmdletContext.Capabilities_TrinoDataSource != null)
            {
                requestCapabilities_capabilities_TrinoDataSource = cmdletContext.Capabilities_TrinoDataSource;
            }
            if (requestCapabilities_capabilities_TrinoDataSource != null)
            {
                request.Capabilities.TrinoDataSource = requestCapabilities_capabilities_TrinoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_TwitterDataSource = null;
            if (cmdletContext.Capabilities_TwitterDataSource != null)
            {
                requestCapabilities_capabilities_TwitterDataSource = cmdletContext.Capabilities_TwitterDataSource;
            }
            if (requestCapabilities_capabilities_TwitterDataSource != null)
            {
                request.Capabilities.TwitterDataSource = requestCapabilities_capabilities_TwitterDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateAdobeAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_UpdateAdobeAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_UpdateAdobeAnalyticsDataSource = cmdletContext.Capabilities_UpdateAdobeAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_UpdateAdobeAnalyticsDataSource != null)
            {
                request.Capabilities.UpdateAdobeAnalyticsDataSource = requestCapabilities_capabilities_UpdateAdobeAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateAthenaDataSource = null;
            if (cmdletContext.Capabilities_UpdateAthenaDataSource != null)
            {
                requestCapabilities_capabilities_UpdateAthenaDataSource = cmdletContext.Capabilities_UpdateAthenaDataSource;
            }
            if (requestCapabilities_capabilities_UpdateAthenaDataSource != null)
            {
                request.Capabilities.UpdateAthenaDataSource = requestCapabilities_capabilities_UpdateAthenaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateAuroraDataSource = null;
            if (cmdletContext.Capabilities_UpdateAuroraDataSource != null)
            {
                requestCapabilities_capabilities_UpdateAuroraDataSource = cmdletContext.Capabilities_UpdateAuroraDataSource;
            }
            if (requestCapabilities_capabilities_UpdateAuroraDataSource != null)
            {
                request.Capabilities.UpdateAuroraDataSource = requestCapabilities_capabilities_UpdateAuroraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateDatabricksDataSource = null;
            if (cmdletContext.Capabilities_UpdateDatabricksDataSource != null)
            {
                requestCapabilities_capabilities_UpdateDatabricksDataSource = cmdletContext.Capabilities_UpdateDatabricksDataSource;
            }
            if (requestCapabilities_capabilities_UpdateDatabricksDataSource != null)
            {
                request.Capabilities.UpdateDatabricksDataSource = requestCapabilities_capabilities_UpdateDatabricksDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateDb2DataSource = null;
            if (cmdletContext.Capabilities_UpdateDb2DataSource != null)
            {
                requestCapabilities_capabilities_UpdateDb2DataSource = cmdletContext.Capabilities_UpdateDb2DataSource;
            }
            if (requestCapabilities_capabilities_UpdateDb2DataSource != null)
            {
                request.Capabilities.UpdateDb2DataSource = requestCapabilities_capabilities_UpdateDb2DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateDenodoDataSource = null;
            if (cmdletContext.Capabilities_UpdateDenodoDataSource != null)
            {
                requestCapabilities_capabilities_UpdateDenodoDataSource = cmdletContext.Capabilities_UpdateDenodoDataSource;
            }
            if (requestCapabilities_capabilities_UpdateDenodoDataSource != null)
            {
                request.Capabilities.UpdateDenodoDataSource = requestCapabilities_capabilities_UpdateDenodoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateDocumentDbDataSource = null;
            if (cmdletContext.Capabilities_UpdateDocumentDbDataSource != null)
            {
                requestCapabilities_capabilities_UpdateDocumentDbDataSource = cmdletContext.Capabilities_UpdateDocumentDbDataSource;
            }
            if (requestCapabilities_capabilities_UpdateDocumentDbDataSource != null)
            {
                request.Capabilities.UpdateDocumentDbDataSource = requestCapabilities_capabilities_UpdateDocumentDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateDremioDataSource = null;
            if (cmdletContext.Capabilities_UpdateDremioDataSource != null)
            {
                requestCapabilities_capabilities_UpdateDremioDataSource = cmdletContext.Capabilities_UpdateDremioDataSource;
            }
            if (requestCapabilities_capabilities_UpdateDremioDataSource != null)
            {
                request.Capabilities.UpdateDremioDataSource = requestCapabilities_capabilities_UpdateDremioDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateDynamoDbDataSource = null;
            if (cmdletContext.Capabilities_UpdateDynamoDbDataSource != null)
            {
                requestCapabilities_capabilities_UpdateDynamoDbDataSource = cmdletContext.Capabilities_UpdateDynamoDbDataSource;
            }
            if (requestCapabilities_capabilities_UpdateDynamoDbDataSource != null)
            {
                request.Capabilities.UpdateDynamoDbDataSource = requestCapabilities_capabilities_UpdateDynamoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateExasolDataSource = null;
            if (cmdletContext.Capabilities_UpdateExasolDataSource != null)
            {
                requestCapabilities_capabilities_UpdateExasolDataSource = cmdletContext.Capabilities_UpdateExasolDataSource;
            }
            if (requestCapabilities_capabilities_UpdateExasolDataSource != null)
            {
                request.Capabilities.UpdateExasolDataSource = requestCapabilities_capabilities_UpdateExasolDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateFileDataSource = null;
            if (cmdletContext.Capabilities_UpdateFileDataSource != null)
            {
                requestCapabilities_capabilities_UpdateFileDataSource = cmdletContext.Capabilities_UpdateFileDataSource;
            }
            if (requestCapabilities_capabilities_UpdateFileDataSource != null)
            {
                request.Capabilities.UpdateFileDataSource = requestCapabilities_capabilities_UpdateFileDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateGitHubDataSource = null;
            if (cmdletContext.Capabilities_UpdateGitHubDataSource != null)
            {
                requestCapabilities_capabilities_UpdateGitHubDataSource = cmdletContext.Capabilities_UpdateGitHubDataSource;
            }
            if (requestCapabilities_capabilities_UpdateGitHubDataSource != null)
            {
                request.Capabilities.UpdateGitHubDataSource = requestCapabilities_capabilities_UpdateGitHubDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateGoogleAnalyticsDataSource = null;
            if (cmdletContext.Capabilities_UpdateGoogleAnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_UpdateGoogleAnalyticsDataSource = cmdletContext.Capabilities_UpdateGoogleAnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_UpdateGoogleAnalyticsDataSource != null)
            {
                request.Capabilities.UpdateGoogleAnalyticsDataSource = requestCapabilities_capabilities_UpdateGoogleAnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateGoogleBigQueryDataSource = null;
            if (cmdletContext.Capabilities_UpdateGoogleBigQueryDataSource != null)
            {
                requestCapabilities_capabilities_UpdateGoogleBigQueryDataSource = cmdletContext.Capabilities_UpdateGoogleBigQueryDataSource;
            }
            if (requestCapabilities_capabilities_UpdateGoogleBigQueryDataSource != null)
            {
                request.Capabilities.UpdateGoogleBigQueryDataSource = requestCapabilities_capabilities_UpdateGoogleBigQueryDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateGoogleSheetsDataSource = null;
            if (cmdletContext.Capabilities_UpdateGoogleSheetsDataSource != null)
            {
                requestCapabilities_capabilities_UpdateGoogleSheetsDataSource = cmdletContext.Capabilities_UpdateGoogleSheetsDataSource;
            }
            if (requestCapabilities_capabilities_UpdateGoogleSheetsDataSource != null)
            {
                request.Capabilities.UpdateGoogleSheetsDataSource = requestCapabilities_capabilities_UpdateGoogleSheetsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateImpalaDataSource = null;
            if (cmdletContext.Capabilities_UpdateImpalaDataSource != null)
            {
                requestCapabilities_capabilities_UpdateImpalaDataSource = cmdletContext.Capabilities_UpdateImpalaDataSource;
            }
            if (requestCapabilities_capabilities_UpdateImpalaDataSource != null)
            {
                request.Capabilities.UpdateImpalaDataSource = requestCapabilities_capabilities_UpdateImpalaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateJiraDataSource = null;
            if (cmdletContext.Capabilities_UpdateJiraDataSource != null)
            {
                requestCapabilities_capabilities_UpdateJiraDataSource = cmdletContext.Capabilities_UpdateJiraDataSource;
            }
            if (requestCapabilities_capabilities_UpdateJiraDataSource != null)
            {
                request.Capabilities.UpdateJiraDataSource = requestCapabilities_capabilities_UpdateJiraDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateMariaDbDataSource = null;
            if (cmdletContext.Capabilities_UpdateMariaDbDataSource != null)
            {
                requestCapabilities_capabilities_UpdateMariaDbDataSource = cmdletContext.Capabilities_UpdateMariaDbDataSource;
            }
            if (requestCapabilities_capabilities_UpdateMariaDbDataSource != null)
            {
                request.Capabilities.UpdateMariaDbDataSource = requestCapabilities_capabilities_UpdateMariaDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateMongoAtlasDataSource = null;
            if (cmdletContext.Capabilities_UpdateMongoAtlasDataSource != null)
            {
                requestCapabilities_capabilities_UpdateMongoAtlasDataSource = cmdletContext.Capabilities_UpdateMongoAtlasDataSource;
            }
            if (requestCapabilities_capabilities_UpdateMongoAtlasDataSource != null)
            {
                request.Capabilities.UpdateMongoAtlasDataSource = requestCapabilities_capabilities_UpdateMongoAtlasDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateMongoDbDataSource = null;
            if (cmdletContext.Capabilities_UpdateMongoDbDataSource != null)
            {
                requestCapabilities_capabilities_UpdateMongoDbDataSource = cmdletContext.Capabilities_UpdateMongoDbDataSource;
            }
            if (requestCapabilities_capabilities_UpdateMongoDbDataSource != null)
            {
                request.Capabilities.UpdateMongoDbDataSource = requestCapabilities_capabilities_UpdateMongoDbDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateMySqlDataSource = null;
            if (cmdletContext.Capabilities_UpdateMySqlDataSource != null)
            {
                requestCapabilities_capabilities_UpdateMySqlDataSource = cmdletContext.Capabilities_UpdateMySqlDataSource;
            }
            if (requestCapabilities_capabilities_UpdateMySqlDataSource != null)
            {
                request.Capabilities.UpdateMySqlDataSource = requestCapabilities_capabilities_UpdateMySqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateOpenSearchDataSource = null;
            if (cmdletContext.Capabilities_UpdateOpenSearchDataSource != null)
            {
                requestCapabilities_capabilities_UpdateOpenSearchDataSource = cmdletContext.Capabilities_UpdateOpenSearchDataSource;
            }
            if (requestCapabilities_capabilities_UpdateOpenSearchDataSource != null)
            {
                request.Capabilities.UpdateOpenSearchDataSource = requestCapabilities_capabilities_UpdateOpenSearchDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateOracleDataSource = null;
            if (cmdletContext.Capabilities_UpdateOracleDataSource != null)
            {
                requestCapabilities_capabilities_UpdateOracleDataSource = cmdletContext.Capabilities_UpdateOracleDataSource;
            }
            if (requestCapabilities_capabilities_UpdateOracleDataSource != null)
            {
                request.Capabilities.UpdateOracleDataSource = requestCapabilities_capabilities_UpdateOracleDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdatePayPalDataSource = null;
            if (cmdletContext.Capabilities_UpdatePayPalDataSource != null)
            {
                requestCapabilities_capabilities_UpdatePayPalDataSource = cmdletContext.Capabilities_UpdatePayPalDataSource;
            }
            if (requestCapabilities_capabilities_UpdatePayPalDataSource != null)
            {
                request.Capabilities.UpdatePayPalDataSource = requestCapabilities_capabilities_UpdatePayPalDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdatePostgreSqlDataSource = null;
            if (cmdletContext.Capabilities_UpdatePostgreSqlDataSource != null)
            {
                requestCapabilities_capabilities_UpdatePostgreSqlDataSource = cmdletContext.Capabilities_UpdatePostgreSqlDataSource;
            }
            if (requestCapabilities_capabilities_UpdatePostgreSqlDataSource != null)
            {
                request.Capabilities.UpdatePostgreSqlDataSource = requestCapabilities_capabilities_UpdatePostgreSqlDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdatePrestoDataSource = null;
            if (cmdletContext.Capabilities_UpdatePrestoDataSource != null)
            {
                requestCapabilities_capabilities_UpdatePrestoDataSource = cmdletContext.Capabilities_UpdatePrestoDataSource;
            }
            if (requestCapabilities_capabilities_UpdatePrestoDataSource != null)
            {
                request.Capabilities.UpdatePrestoDataSource = requestCapabilities_capabilities_UpdatePrestoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateRadiantDataSource = null;
            if (cmdletContext.Capabilities_UpdateRadiantDataSource != null)
            {
                requestCapabilities_capabilities_UpdateRadiantDataSource = cmdletContext.Capabilities_UpdateRadiantDataSource;
            }
            if (requestCapabilities_capabilities_UpdateRadiantDataSource != null)
            {
                request.Capabilities.UpdateRadiantDataSource = requestCapabilities_capabilities_UpdateRadiantDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateRdsDataSource = null;
            if (cmdletContext.Capabilities_UpdateRdsDataSource != null)
            {
                requestCapabilities_capabilities_UpdateRdsDataSource = cmdletContext.Capabilities_UpdateRdsDataSource;
            }
            if (requestCapabilities_capabilities_UpdateRdsDataSource != null)
            {
                request.Capabilities.UpdateRdsDataSource = requestCapabilities_capabilities_UpdateRdsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateRedshiftAutoDiscoveredDataSource = null;
            if (cmdletContext.Capabilities_UpdateRedshiftAutoDiscoveredDataSource != null)
            {
                requestCapabilities_capabilities_UpdateRedshiftAutoDiscoveredDataSource = cmdletContext.Capabilities_UpdateRedshiftAutoDiscoveredDataSource;
            }
            if (requestCapabilities_capabilities_UpdateRedshiftAutoDiscoveredDataSource != null)
            {
                request.Capabilities.UpdateRedshiftAutoDiscoveredDataSource = requestCapabilities_capabilities_UpdateRedshiftAutoDiscoveredDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateRedshiftManualDataSource = null;
            if (cmdletContext.Capabilities_UpdateRedshiftManualDataSource != null)
            {
                requestCapabilities_capabilities_UpdateRedshiftManualDataSource = cmdletContext.Capabilities_UpdateRedshiftManualDataSource;
            }
            if (requestCapabilities_capabilities_UpdateRedshiftManualDataSource != null)
            {
                request.Capabilities.UpdateRedshiftManualDataSource = requestCapabilities_capabilities_UpdateRedshiftManualDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateS3AnalyticsDataSource = null;
            if (cmdletContext.Capabilities_UpdateS3AnalyticsDataSource != null)
            {
                requestCapabilities_capabilities_UpdateS3AnalyticsDataSource = cmdletContext.Capabilities_UpdateS3AnalyticsDataSource;
            }
            if (requestCapabilities_capabilities_UpdateS3AnalyticsDataSource != null)
            {
                request.Capabilities.UpdateS3AnalyticsDataSource = requestCapabilities_capabilities_UpdateS3AnalyticsDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateS3DataSource = null;
            if (cmdletContext.Capabilities_UpdateS3DataSource != null)
            {
                requestCapabilities_capabilities_UpdateS3DataSource = cmdletContext.Capabilities_UpdateS3DataSource;
            }
            if (requestCapabilities_capabilities_UpdateS3DataSource != null)
            {
                request.Capabilities.UpdateS3DataSource = requestCapabilities_capabilities_UpdateS3DataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateS3TablesDataSource = null;
            if (cmdletContext.Capabilities_UpdateS3TablesDataSource != null)
            {
                requestCapabilities_capabilities_UpdateS3TablesDataSource = cmdletContext.Capabilities_UpdateS3TablesDataSource;
            }
            if (requestCapabilities_capabilities_UpdateS3TablesDataSource != null)
            {
                request.Capabilities.UpdateS3TablesDataSource = requestCapabilities_capabilities_UpdateS3TablesDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateSalesforceDataSource = null;
            if (cmdletContext.Capabilities_UpdateSalesforceDataSource != null)
            {
                requestCapabilities_capabilities_UpdateSalesforceDataSource = cmdletContext.Capabilities_UpdateSalesforceDataSource;
            }
            if (requestCapabilities_capabilities_UpdateSalesforceDataSource != null)
            {
                request.Capabilities.UpdateSalesforceDataSource = requestCapabilities_capabilities_UpdateSalesforceDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateSapHanaDataSource = null;
            if (cmdletContext.Capabilities_UpdateSapHanaDataSource != null)
            {
                requestCapabilities_capabilities_UpdateSapHanaDataSource = cmdletContext.Capabilities_UpdateSapHanaDataSource;
            }
            if (requestCapabilities_capabilities_UpdateSapHanaDataSource != null)
            {
                request.Capabilities.UpdateSapHanaDataSource = requestCapabilities_capabilities_UpdateSapHanaDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateServiceNowDataSource = null;
            if (cmdletContext.Capabilities_UpdateServiceNowDataSource != null)
            {
                requestCapabilities_capabilities_UpdateServiceNowDataSource = cmdletContext.Capabilities_UpdateServiceNowDataSource;
            }
            if (requestCapabilities_capabilities_UpdateServiceNowDataSource != null)
            {
                request.Capabilities.UpdateServiceNowDataSource = requestCapabilities_capabilities_UpdateServiceNowDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateSnowflakeDataSource = null;
            if (cmdletContext.Capabilities_UpdateSnowflakeDataSource != null)
            {
                requestCapabilities_capabilities_UpdateSnowflakeDataSource = cmdletContext.Capabilities_UpdateSnowflakeDataSource;
            }
            if (requestCapabilities_capabilities_UpdateSnowflakeDataSource != null)
            {
                request.Capabilities.UpdateSnowflakeDataSource = requestCapabilities_capabilities_UpdateSnowflakeDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateSparkDataSource = null;
            if (cmdletContext.Capabilities_UpdateSparkDataSource != null)
            {
                requestCapabilities_capabilities_UpdateSparkDataSource = cmdletContext.Capabilities_UpdateSparkDataSource;
            }
            if (requestCapabilities_capabilities_UpdateSparkDataSource != null)
            {
                request.Capabilities.UpdateSparkDataSource = requestCapabilities_capabilities_UpdateSparkDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateSqlServerDataSource = null;
            if (cmdletContext.Capabilities_UpdateSqlServerDataSource != null)
            {
                requestCapabilities_capabilities_UpdateSqlServerDataSource = cmdletContext.Capabilities_UpdateSqlServerDataSource;
            }
            if (requestCapabilities_capabilities_UpdateSqlServerDataSource != null)
            {
                request.Capabilities.UpdateSqlServerDataSource = requestCapabilities_capabilities_UpdateSqlServerDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateSquareDataSource = null;
            if (cmdletContext.Capabilities_UpdateSquareDataSource != null)
            {
                requestCapabilities_capabilities_UpdateSquareDataSource = cmdletContext.Capabilities_UpdateSquareDataSource;
            }
            if (requestCapabilities_capabilities_UpdateSquareDataSource != null)
            {
                request.Capabilities.UpdateSquareDataSource = requestCapabilities_capabilities_UpdateSquareDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateStarburstDataSource = null;
            if (cmdletContext.Capabilities_UpdateStarburstDataSource != null)
            {
                requestCapabilities_capabilities_UpdateStarburstDataSource = cmdletContext.Capabilities_UpdateStarburstDataSource;
            }
            if (requestCapabilities_capabilities_UpdateStarburstDataSource != null)
            {
                request.Capabilities.UpdateStarburstDataSource = requestCapabilities_capabilities_UpdateStarburstDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateTeradataDataSource = null;
            if (cmdletContext.Capabilities_UpdateTeradataDataSource != null)
            {
                requestCapabilities_capabilities_UpdateTeradataDataSource = cmdletContext.Capabilities_UpdateTeradataDataSource;
            }
            if (requestCapabilities_capabilities_UpdateTeradataDataSource != null)
            {
                request.Capabilities.UpdateTeradataDataSource = requestCapabilities_capabilities_UpdateTeradataDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateTimestreamDataSource = null;
            if (cmdletContext.Capabilities_UpdateTimestreamDataSource != null)
            {
                requestCapabilities_capabilities_UpdateTimestreamDataSource = cmdletContext.Capabilities_UpdateTimestreamDataSource;
            }
            if (requestCapabilities_capabilities_UpdateTimestreamDataSource != null)
            {
                request.Capabilities.UpdateTimestreamDataSource = requestCapabilities_capabilities_UpdateTimestreamDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateTrinoDataSource = null;
            if (cmdletContext.Capabilities_UpdateTrinoDataSource != null)
            {
                requestCapabilities_capabilities_UpdateTrinoDataSource = cmdletContext.Capabilities_UpdateTrinoDataSource;
            }
            if (requestCapabilities_capabilities_UpdateTrinoDataSource != null)
            {
                request.Capabilities.UpdateTrinoDataSource = requestCapabilities_capabilities_UpdateTrinoDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UpdateTwitterDataSource = null;
            if (cmdletContext.Capabilities_UpdateTwitterDataSource != null)
            {
                requestCapabilities_capabilities_UpdateTwitterDataSource = cmdletContext.Capabilities_UpdateTwitterDataSource;
            }
            if (requestCapabilities_capabilities_UpdateTwitterDataSource != null)
            {
                request.Capabilities.UpdateTwitterDataSource = requestCapabilities_capabilities_UpdateTwitterDataSource;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAWSEventsCentralAction = null;
            if (cmdletContext.Capabilities_UseAWSEventsCentralAction != null)
            {
                requestCapabilities_capabilities_UseAWSEventsCentralAction = cmdletContext.Capabilities_UseAWSEventsCentralAction;
            }
            if (requestCapabilities_capabilities_UseAWSEventsCentralAction != null)
            {
                request.Capabilities.UseAWSEventsCentralAction = requestCapabilities_capabilities_UseAWSEventsCentralAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAdobeAction = null;
            if (cmdletContext.Capabilities_UseAdobeAction != null)
            {
                requestCapabilities_capabilities_UseAdobeAction = cmdletContext.Capabilities_UseAdobeAction;
            }
            if (requestCapabilities_capabilities_UseAdobeAction != null)
            {
                request.Capabilities.UseAdobeAction = requestCapabilities_capabilities_UseAdobeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAgentWebSearch = null;
            if (cmdletContext.Capabilities_UseAgentWebSearch != null)
            {
                requestCapabilities_capabilities_UseAgentWebSearch = cmdletContext.Capabilities_UseAgentWebSearch;
            }
            if (requestCapabilities_capabilities_UseAgentWebSearch != null)
            {
                request.Capabilities.UseAgentWebSearch = requestCapabilities_capabilities_UseAgentWebSearch;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAirtableAction = null;
            if (cmdletContext.Capabilities_UseAirtableAction != null)
            {
                requestCapabilities_capabilities_UseAirtableAction = cmdletContext.Capabilities_UseAirtableAction;
            }
            if (requestCapabilities_capabilities_UseAirtableAction != null)
            {
                request.Capabilities.UseAirtableAction = requestCapabilities_capabilities_UseAirtableAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAmazonBedrockARSAction = null;
            if (cmdletContext.Capabilities_UseAmazonBedrockARSAction != null)
            {
                requestCapabilities_capabilities_UseAmazonBedrockARSAction = cmdletContext.Capabilities_UseAmazonBedrockARSAction;
            }
            if (requestCapabilities_capabilities_UseAmazonBedrockARSAction != null)
            {
                request.Capabilities.UseAmazonBedrockARSAction = requestCapabilities_capabilities_UseAmazonBedrockARSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAmazonBedrockFSAction = null;
            if (cmdletContext.Capabilities_UseAmazonBedrockFSAction != null)
            {
                requestCapabilities_capabilities_UseAmazonBedrockFSAction = cmdletContext.Capabilities_UseAmazonBedrockFSAction;
            }
            if (requestCapabilities_capabilities_UseAmazonBedrockFSAction != null)
            {
                request.Capabilities.UseAmazonBedrockFSAction = requestCapabilities_capabilities_UseAmazonBedrockFSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAmazonBedrockKRSAction = null;
            if (cmdletContext.Capabilities_UseAmazonBedrockKRSAction != null)
            {
                requestCapabilities_capabilities_UseAmazonBedrockKRSAction = cmdletContext.Capabilities_UseAmazonBedrockKRSAction;
            }
            if (requestCapabilities_capabilities_UseAmazonBedrockKRSAction != null)
            {
                request.Capabilities.UseAmazonBedrockKRSAction = requestCapabilities_capabilities_UseAmazonBedrockKRSAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAmazonSThreeAction = null;
            if (cmdletContext.Capabilities_UseAmazonSThreeAction != null)
            {
                requestCapabilities_capabilities_UseAmazonSThreeAction = cmdletContext.Capabilities_UseAmazonSThreeAction;
            }
            if (requestCapabilities_capabilities_UseAmazonSThreeAction != null)
            {
                request.Capabilities.UseAmazonSThreeAction = requestCapabilities_capabilities_UseAmazonSThreeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAmazonSellingPartnerAction = null;
            if (cmdletContext.Capabilities_UseAmazonSellingPartnerAction != null)
            {
                requestCapabilities_capabilities_UseAmazonSellingPartnerAction = cmdletContext.Capabilities_UseAmazonSellingPartnerAction;
            }
            if (requestCapabilities_capabilities_UseAmazonSellingPartnerAction != null)
            {
                request.Capabilities.UseAmazonSellingPartnerAction = requestCapabilities_capabilities_UseAmazonSellingPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAmplitudeAction = null;
            if (cmdletContext.Capabilities_UseAmplitudeAction != null)
            {
                requestCapabilities_capabilities_UseAmplitudeAction = cmdletContext.Capabilities_UseAmplitudeAction;
            }
            if (requestCapabilities_capabilities_UseAmplitudeAction != null)
            {
                request.Capabilities.UseAmplitudeAction = requestCapabilities_capabilities_UseAmplitudeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseAsanaAction = null;
            if (cmdletContext.Capabilities_UseAsanaAction != null)
            {
                requestCapabilities_capabilities_UseAsanaAction = cmdletContext.Capabilities_UseAsanaAction;
            }
            if (requestCapabilities_capabilities_UseAsanaAction != null)
            {
                request.Capabilities.UseAsanaAction = requestCapabilities_capabilities_UseAsanaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBambooHRAction = null;
            if (cmdletContext.Capabilities_UseBambooHRAction != null)
            {
                requestCapabilities_capabilities_UseBambooHRAction = cmdletContext.Capabilities_UseBambooHRAction;
            }
            if (requestCapabilities_capabilities_UseBambooHRAction != null)
            {
                request.Capabilities.UseBambooHRAction = requestCapabilities_capabilities_UseBambooHRAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBedrockManagedKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseBedrockManagedKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseBedrockManagedKnowledgeBase = cmdletContext.Capabilities_UseBedrockManagedKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseBedrockManagedKnowledgeBase != null)
            {
                request.Capabilities.UseBedrockManagedKnowledgeBase = requestCapabilities_capabilities_UseBedrockManagedKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBedrockModel = null;
            if (cmdletContext.Capabilities_UseBedrockModel != null)
            {
                requestCapabilities_capabilities_UseBedrockModel = cmdletContext.Capabilities_UseBedrockModel;
            }
            if (requestCapabilities_capabilities_UseBedrockModel != null)
            {
                request.Capabilities.UseBedrockModels = requestCapabilities_capabilities_UseBedrockModel;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBeeAction = null;
            if (cmdletContext.Capabilities_UseBeeAction != null)
            {
                requestCapabilities_capabilities_UseBeeAction = cmdletContext.Capabilities_UseBeeAction;
            }
            if (requestCapabilities_capabilities_UseBeeAction != null)
            {
                request.Capabilities.UseBeeAction = requestCapabilities_capabilities_UseBeeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBoxAgentAction = null;
            if (cmdletContext.Capabilities_UseBoxAgentAction != null)
            {
                requestCapabilities_capabilities_UseBoxAgentAction = cmdletContext.Capabilities_UseBoxAgentAction;
            }
            if (requestCapabilities_capabilities_UseBoxAgentAction != null)
            {
                request.Capabilities.UseBoxAgentAction = requestCapabilities_capabilities_UseBoxAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBoxKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseBoxKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseBoxKnowledgeBase = cmdletContext.Capabilities_UseBoxKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseBoxKnowledgeBase != null)
            {
                request.Capabilities.UseBoxKnowledgeBase = requestCapabilities_capabilities_UseBoxKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseBrowserExtension = null;
            if (cmdletContext.Capabilities_UseBrowserExtension != null)
            {
                requestCapabilities_capabilities_UseBrowserExtension = cmdletContext.Capabilities_UseBrowserExtension;
            }
            if (requestCapabilities_capabilities_UseBrowserExtension != null)
            {
                request.Capabilities.UseBrowserExtension = requestCapabilities_capabilities_UseBrowserExtension;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseCanvaAgentAction = null;
            if (cmdletContext.Capabilities_UseCanvaAgentAction != null)
            {
                requestCapabilities_capabilities_UseCanvaAgentAction = cmdletContext.Capabilities_UseCanvaAgentAction;
            }
            if (requestCapabilities_capabilities_UseCanvaAgentAction != null)
            {
                request.Capabilities.UseCanvaAgentAction = requestCapabilities_capabilities_UseCanvaAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseCiscoWebexMeetingsAction = null;
            if (cmdletContext.Capabilities_UseCiscoWebexMeetingsAction != null)
            {
                requestCapabilities_capabilities_UseCiscoWebexMeetingsAction = cmdletContext.Capabilities_UseCiscoWebexMeetingsAction;
            }
            if (requestCapabilities_capabilities_UseCiscoWebexMeetingsAction != null)
            {
                request.Capabilities.UseCiscoWebexMeetingsAction = requestCapabilities_capabilities_UseCiscoWebexMeetingsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseCiscoWebexVidcastAction = null;
            if (cmdletContext.Capabilities_UseCiscoWebexVidcastAction != null)
            {
                requestCapabilities_capabilities_UseCiscoWebexVidcastAction = cmdletContext.Capabilities_UseCiscoWebexVidcastAction;
            }
            if (requestCapabilities_capabilities_UseCiscoWebexVidcastAction != null)
            {
                request.Capabilities.UseCiscoWebexVidcastAction = requestCapabilities_capabilities_UseCiscoWebexVidcastAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseClioAction = null;
            if (cmdletContext.Capabilities_UseClioAction != null)
            {
                requestCapabilities_capabilities_UseClioAction = cmdletContext.Capabilities_UseClioAction;
            }
            if (requestCapabilities_capabilities_UseClioAction != null)
            {
                request.Capabilities.UseClioAction = requestCapabilities_capabilities_UseClioAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseComprehendAction = null;
            if (cmdletContext.Capabilities_UseComprehendAction != null)
            {
                requestCapabilities_capabilities_UseComprehendAction = cmdletContext.Capabilities_UseComprehendAction;
            }
            if (requestCapabilities_capabilities_UseComprehendAction != null)
            {
                request.Capabilities.UseComprehendAction = requestCapabilities_capabilities_UseComprehendAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseComprehendMedicalAction = null;
            if (cmdletContext.Capabilities_UseComprehendMedicalAction != null)
            {
                requestCapabilities_capabilities_UseComprehendMedicalAction = cmdletContext.Capabilities_UseComprehendMedicalAction;
            }
            if (requestCapabilities_capabilities_UseComprehendMedicalAction != null)
            {
                request.Capabilities.UseComprehendMedicalAction = requestCapabilities_capabilities_UseComprehendMedicalAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseConfluenceAction = null;
            if (cmdletContext.Capabilities_UseConfluenceAction != null)
            {
                requestCapabilities_capabilities_UseConfluenceAction = cmdletContext.Capabilities_UseConfluenceAction;
            }
            if (requestCapabilities_capabilities_UseConfluenceAction != null)
            {
                request.Capabilities.UseConfluenceAction = requestCapabilities_capabilities_UseConfluenceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseConfluenceKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseConfluenceKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseConfluenceKnowledgeBase = cmdletContext.Capabilities_UseConfluenceKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseConfluenceKnowledgeBase != null)
            {
                request.Capabilities.UseConfluenceKnowledgeBase = requestCapabilities_capabilities_UseConfluenceKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseDocusignAction = null;
            if (cmdletContext.Capabilities_UseDocusignAction != null)
            {
                requestCapabilities_capabilities_UseDocusignAction = cmdletContext.Capabilities_UseDocusignAction;
            }
            if (requestCapabilities_capabilities_UseDocusignAction != null)
            {
                request.Capabilities.UseDocusignAction = requestCapabilities_capabilities_UseDocusignAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseDropboxAction = null;
            if (cmdletContext.Capabilities_UseDropboxAction != null)
            {
                requestCapabilities_capabilities_UseDropboxAction = cmdletContext.Capabilities_UseDropboxAction;
            }
            if (requestCapabilities_capabilities_UseDropboxAction != null)
            {
                request.Capabilities.UseDropboxAction = requestCapabilities_capabilities_UseDropboxAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseDunAndBradstreetAction = null;
            if (cmdletContext.Capabilities_UseDunAndBradstreetAction != null)
            {
                requestCapabilities_capabilities_UseDunAndBradstreetAction = cmdletContext.Capabilities_UseDunAndBradstreetAction;
            }
            if (requestCapabilities_capabilities_UseDunAndBradstreetAction != null)
            {
                request.Capabilities.UseDunAndBradstreetAction = requestCapabilities_capabilities_UseDunAndBradstreetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseEpiqAIAction = null;
            if (cmdletContext.Capabilities_UseEpiqAIAction != null)
            {
                requestCapabilities_capabilities_UseEpiqAIAction = cmdletContext.Capabilities_UseEpiqAIAction;
            }
            if (requestCapabilities_capabilities_UseEpiqAIAction != null)
            {
                request.Capabilities.UseEpiqAIAction = requestCapabilities_capabilities_UseEpiqAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseExcelAddInExtension = null;
            if (cmdletContext.Capabilities_UseExcelAddInExtension != null)
            {
                requestCapabilities_capabilities_UseExcelAddInExtension = cmdletContext.Capabilities_UseExcelAddInExtension;
            }
            if (requestCapabilities_capabilities_UseExcelAddInExtension != null)
            {
                request.Capabilities.UseExcelAddInExtension = requestCapabilities_capabilities_UseExcelAddInExtension;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseFactSetAction = null;
            if (cmdletContext.Capabilities_UseFactSetAction != null)
            {
                requestCapabilities_capabilities_UseFactSetAction = cmdletContext.Capabilities_UseFactSetAction;
            }
            if (requestCapabilities_capabilities_UseFactSetAction != null)
            {
                request.Capabilities.UseFactSetAction = requestCapabilities_capabilities_UseFactSetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseFigmaAction = null;
            if (cmdletContext.Capabilities_UseFigmaAction != null)
            {
                requestCapabilities_capabilities_UseFigmaAction = cmdletContext.Capabilities_UseFigmaAction;
            }
            if (requestCapabilities_capabilities_UseFigmaAction != null)
            {
                request.Capabilities.UseFigmaAction = requestCapabilities_capabilities_UseFigmaAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGenericHTTPAction = null;
            if (cmdletContext.Capabilities_UseGenericHTTPAction != null)
            {
                requestCapabilities_capabilities_UseGenericHTTPAction = cmdletContext.Capabilities_UseGenericHTTPAction;
            }
            if (requestCapabilities_capabilities_UseGenericHTTPAction != null)
            {
                request.Capabilities.UseGenericHTTPAction = requestCapabilities_capabilities_UseGenericHTTPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGithubAction = null;
            if (cmdletContext.Capabilities_UseGithubAction != null)
            {
                requestCapabilities_capabilities_UseGithubAction = cmdletContext.Capabilities_UseGithubAction;
            }
            if (requestCapabilities_capabilities_UseGithubAction != null)
            {
                request.Capabilities.UseGithubAction = requestCapabilities_capabilities_UseGithubAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGmailAction = null;
            if (cmdletContext.Capabilities_UseGmailAction != null)
            {
                requestCapabilities_capabilities_UseGmailAction = cmdletContext.Capabilities_UseGmailAction;
            }
            if (requestCapabilities_capabilities_UseGmailAction != null)
            {
                request.Capabilities.UseGmailAction = requestCapabilities_capabilities_UseGmailAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGongAction = null;
            if (cmdletContext.Capabilities_UseGongAction != null)
            {
                requestCapabilities_capabilities_UseGongAction = cmdletContext.Capabilities_UseGongAction;
            }
            if (requestCapabilities_capabilities_UseGongAction != null)
            {
                request.Capabilities.UseGongAction = requestCapabilities_capabilities_UseGongAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleAnalyticsAction = null;
            if (cmdletContext.Capabilities_UseGoogleAnalyticsAction != null)
            {
                requestCapabilities_capabilities_UseGoogleAnalyticsAction = cmdletContext.Capabilities_UseGoogleAnalyticsAction;
            }
            if (requestCapabilities_capabilities_UseGoogleAnalyticsAction != null)
            {
                request.Capabilities.UseGoogleAnalyticsAction = requestCapabilities_capabilities_UseGoogleAnalyticsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleCalendarAction = null;
            if (cmdletContext.Capabilities_UseGoogleCalendarAction != null)
            {
                requestCapabilities_capabilities_UseGoogleCalendarAction = cmdletContext.Capabilities_UseGoogleCalendarAction;
            }
            if (requestCapabilities_capabilities_UseGoogleCalendarAction != null)
            {
                request.Capabilities.UseGoogleCalendarAction = requestCapabilities_capabilities_UseGoogleCalendarAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleChatAction = null;
            if (cmdletContext.Capabilities_UseGoogleChatAction != null)
            {
                requestCapabilities_capabilities_UseGoogleChatAction = cmdletContext.Capabilities_UseGoogleChatAction;
            }
            if (requestCapabilities_capabilities_UseGoogleChatAction != null)
            {
                request.Capabilities.UseGoogleChatAction = requestCapabilities_capabilities_UseGoogleChatAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleDocsAction = null;
            if (cmdletContext.Capabilities_UseGoogleDocsAction != null)
            {
                requestCapabilities_capabilities_UseGoogleDocsAction = cmdletContext.Capabilities_UseGoogleDocsAction;
            }
            if (requestCapabilities_capabilities_UseGoogleDocsAction != null)
            {
                request.Capabilities.UseGoogleDocsAction = requestCapabilities_capabilities_UseGoogleDocsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleDriveAction = null;
            if (cmdletContext.Capabilities_UseGoogleDriveAction != null)
            {
                requestCapabilities_capabilities_UseGoogleDriveAction = cmdletContext.Capabilities_UseGoogleDriveAction;
            }
            if (requestCapabilities_capabilities_UseGoogleDriveAction != null)
            {
                request.Capabilities.UseGoogleDriveAction = requestCapabilities_capabilities_UseGoogleDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseGoogleDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseGoogleDriveKnowledgeBase = cmdletContext.Capabilities_UseGoogleDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseGoogleDriveKnowledgeBase != null)
            {
                request.Capabilities.UseGoogleDriveKnowledgeBase = requestCapabilities_capabilities_UseGoogleDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleMeetAction = null;
            if (cmdletContext.Capabilities_UseGoogleMeetAction != null)
            {
                requestCapabilities_capabilities_UseGoogleMeetAction = cmdletContext.Capabilities_UseGoogleMeetAction;
            }
            if (requestCapabilities_capabilities_UseGoogleMeetAction != null)
            {
                request.Capabilities.UseGoogleMeetAction = requestCapabilities_capabilities_UseGoogleMeetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleSheetsAction = null;
            if (cmdletContext.Capabilities_UseGoogleSheetsAction != null)
            {
                requestCapabilities_capabilities_UseGoogleSheetsAction = cmdletContext.Capabilities_UseGoogleSheetsAction;
            }
            if (requestCapabilities_capabilities_UseGoogleSheetsAction != null)
            {
                request.Capabilities.UseGoogleSheetsAction = requestCapabilities_capabilities_UseGoogleSheetsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseGoogleSlidesAction = null;
            if (cmdletContext.Capabilities_UseGoogleSlidesAction != null)
            {
                requestCapabilities_capabilities_UseGoogleSlidesAction = cmdletContext.Capabilities_UseGoogleSlidesAction;
            }
            if (requestCapabilities_capabilities_UseGoogleSlidesAction != null)
            {
                request.Capabilities.UseGoogleSlidesAction = requestCapabilities_capabilities_UseGoogleSlidesAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseHGInsightsAction = null;
            if (cmdletContext.Capabilities_UseHGInsightsAction != null)
            {
                requestCapabilities_capabilities_UseHGInsightsAction = cmdletContext.Capabilities_UseHGInsightsAction;
            }
            if (requestCapabilities_capabilities_UseHGInsightsAction != null)
            {
                request.Capabilities.UseHGInsightsAction = requestCapabilities_capabilities_UseHGInsightsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseHarveyLegalAIAction = null;
            if (cmdletContext.Capabilities_UseHarveyLegalAIAction != null)
            {
                requestCapabilities_capabilities_UseHarveyLegalAIAction = cmdletContext.Capabilities_UseHarveyLegalAIAction;
            }
            if (requestCapabilities_capabilities_UseHarveyLegalAIAction != null)
            {
                request.Capabilities.UseHarveyLegalAIAction = requestCapabilities_capabilities_UseHarveyLegalAIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseHubspotAction = null;
            if (cmdletContext.Capabilities_UseHubspotAction != null)
            {
                requestCapabilities_capabilities_UseHubspotAction = cmdletContext.Capabilities_UseHubspotAction;
            }
            if (requestCapabilities_capabilities_UseHubspotAction != null)
            {
                request.Capabilities.UseHubspotAction = requestCapabilities_capabilities_UseHubspotAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseHuggingFaceAction = null;
            if (cmdletContext.Capabilities_UseHuggingFaceAction != null)
            {
                requestCapabilities_capabilities_UseHuggingFaceAction = cmdletContext.Capabilities_UseHuggingFaceAction;
            }
            if (requestCapabilities_capabilities_UseHuggingFaceAction != null)
            {
                request.Capabilities.UseHuggingFaceAction = requestCapabilities_capabilities_UseHuggingFaceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseIDCKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseIDCKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseIDCKnowledgeBase = cmdletContext.Capabilities_UseIDCKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseIDCKnowledgeBase != null)
            {
                request.Capabilities.UseIDCKnowledgeBase = requestCapabilities_capabilities_UseIDCKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseInformaticaCatalogDiscoveryAction = null;
            if (cmdletContext.Capabilities_UseInformaticaCatalogDiscoveryAction != null)
            {
                requestCapabilities_capabilities_UseInformaticaCatalogDiscoveryAction = cmdletContext.Capabilities_UseInformaticaCatalogDiscoveryAction;
            }
            if (requestCapabilities_capabilities_UseInformaticaCatalogDiscoveryAction != null)
            {
                request.Capabilities.UseInformaticaCatalogDiscoveryAction = requestCapabilities_capabilities_UseInformaticaCatalogDiscoveryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseInformaticaDataExplorerAction = null;
            if (cmdletContext.Capabilities_UseInformaticaDataExplorerAction != null)
            {
                requestCapabilities_capabilities_UseInformaticaDataExplorerAction = cmdletContext.Capabilities_UseInformaticaDataExplorerAction;
            }
            if (requestCapabilities_capabilities_UseInformaticaDataExplorerAction != null)
            {
                request.Capabilities.UseInformaticaDataExplorerAction = requestCapabilities_capabilities_UseInformaticaDataExplorerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseIntercomAction = null;
            if (cmdletContext.Capabilities_UseIntercomAction != null)
            {
                requestCapabilities_capabilities_UseIntercomAction = cmdletContext.Capabilities_UseIntercomAction;
            }
            if (requestCapabilities_capabilities_UseIntercomAction != null)
            {
                request.Capabilities.UseIntercomAction = requestCapabilities_capabilities_UseIntercomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseJiraAction = null;
            if (cmdletContext.Capabilities_UseJiraAction != null)
            {
                requestCapabilities_capabilities_UseJiraAction = cmdletContext.Capabilities_UseJiraAction;
            }
            if (requestCapabilities_capabilities_UseJiraAction != null)
            {
                request.Capabilities.UseJiraAction = requestCapabilities_capabilities_UseJiraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseLegoraAction = null;
            if (cmdletContext.Capabilities_UseLegoraAction != null)
            {
                requestCapabilities_capabilities_UseLegoraAction = cmdletContext.Capabilities_UseLegoraAction;
            }
            if (requestCapabilities_capabilities_UseLegoraAction != null)
            {
                request.Capabilities.UseLegoraAction = requestCapabilities_capabilities_UseLegoraAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseLinearAction = null;
            if (cmdletContext.Capabilities_UseLinearAction != null)
            {
                requestCapabilities_capabilities_UseLinearAction = cmdletContext.Capabilities_UseLinearAction;
            }
            if (requestCapabilities_capabilities_UseLinearAction != null)
            {
                request.Capabilities.UseLinearAction = requestCapabilities_capabilities_UseLinearAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseLocalMCPAction = null;
            if (cmdletContext.Capabilities_UseLocalMCPAction != null)
            {
                requestCapabilities_capabilities_UseLocalMCPAction = cmdletContext.Capabilities_UseLocalMCPAction;
            }
            if (requestCapabilities_capabilities_UseLocalMCPAction != null)
            {
                request.Capabilities.UseLocalMCPAction = requestCapabilities_capabilities_UseLocalMCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseMCPAction = null;
            if (cmdletContext.Capabilities_UseMCPAction != null)
            {
                requestCapabilities_capabilities_UseMCPAction = cmdletContext.Capabilities_UseMCPAction;
            }
            if (requestCapabilities_capabilities_UseMCPAction != null)
            {
                request.Capabilities.UseMCPAction = requestCapabilities_capabilities_UseMCPAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseMSExchangeAction = null;
            if (cmdletContext.Capabilities_UseMSExchangeAction != null)
            {
                requestCapabilities_capabilities_UseMSExchangeAction = cmdletContext.Capabilities_UseMSExchangeAction;
            }
            if (requestCapabilities_capabilities_UseMSExchangeAction != null)
            {
                request.Capabilities.UseMSExchangeAction = requestCapabilities_capabilities_UseMSExchangeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseMSTeamsAction = null;
            if (cmdletContext.Capabilities_UseMSTeamsAction != null)
            {
                requestCapabilities_capabilities_UseMSTeamsAction = cmdletContext.Capabilities_UseMSTeamsAction;
            }
            if (requestCapabilities_capabilities_UseMSTeamsAction != null)
            {
                request.Capabilities.UseMSTeamsAction = requestCapabilities_capabilities_UseMSTeamsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseMetaAdsAction = null;
            if (cmdletContext.Capabilities_UseMetaAdsAction != null)
            {
                requestCapabilities_capabilities_UseMetaAdsAction = cmdletContext.Capabilities_UseMetaAdsAction;
            }
            if (requestCapabilities_capabilities_UseMetaAdsAction != null)
            {
                request.Capabilities.UseMetaAdsAction = requestCapabilities_capabilities_UseMetaAdsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseMondayAction = null;
            if (cmdletContext.Capabilities_UseMondayAction != null)
            {
                requestCapabilities_capabilities_UseMondayAction = cmdletContext.Capabilities_UseMondayAction;
            }
            if (requestCapabilities_capabilities_UseMondayAction != null)
            {
                request.Capabilities.UseMondayAction = requestCapabilities_capabilities_UseMondayAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseMoodysAction = null;
            if (cmdletContext.Capabilities_UseMoodysAction != null)
            {
                requestCapabilities_capabilities_UseMoodysAction = cmdletContext.Capabilities_UseMoodysAction;
            }
            if (requestCapabilities_capabilities_UseMoodysAction != null)
            {
                request.Capabilities.UseMoodysAction = requestCapabilities_capabilities_UseMoodysAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseNetDocumentsAction = null;
            if (cmdletContext.Capabilities_UseNetDocumentsAction != null)
            {
                requestCapabilities_capabilities_UseNetDocumentsAction = cmdletContext.Capabilities_UseNetDocumentsAction;
            }
            if (requestCapabilities_capabilities_UseNetDocumentsAction != null)
            {
                request.Capabilities.UseNetDocumentsAction = requestCapabilities_capabilities_UseNetDocumentsAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseNewRelicAction = null;
            if (cmdletContext.Capabilities_UseNewRelicAction != null)
            {
                requestCapabilities_capabilities_UseNewRelicAction = cmdletContext.Capabilities_UseNewRelicAction;
            }
            if (requestCapabilities_capabilities_UseNewRelicAction != null)
            {
                request.Capabilities.UseNewRelicAction = requestCapabilities_capabilities_UseNewRelicAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseNotionAction = null;
            if (cmdletContext.Capabilities_UseNotionAction != null)
            {
                requestCapabilities_capabilities_UseNotionAction = cmdletContext.Capabilities_UseNotionAction;
            }
            if (requestCapabilities_capabilities_UseNotionAction != null)
            {
                request.Capabilities.UseNotionAction = requestCapabilities_capabilities_UseNotionAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseOneDriveAction = null;
            if (cmdletContext.Capabilities_UseOneDriveAction != null)
            {
                requestCapabilities_capabilities_UseOneDriveAction = cmdletContext.Capabilities_UseOneDriveAction;
            }
            if (requestCapabilities_capabilities_UseOneDriveAction != null)
            {
                request.Capabilities.UseOneDriveAction = requestCapabilities_capabilities_UseOneDriveAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseOneDriveKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseOneDriveKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseOneDriveKnowledgeBase = cmdletContext.Capabilities_UseOneDriveKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseOneDriveKnowledgeBase != null)
            {
                request.Capabilities.UseOneDriveKnowledgeBase = requestCapabilities_capabilities_UseOneDriveKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseOneNoteAction = null;
            if (cmdletContext.Capabilities_UseOneNoteAction != null)
            {
                requestCapabilities_capabilities_UseOneNoteAction = cmdletContext.Capabilities_UseOneNoteAction;
            }
            if (requestCapabilities_capabilities_UseOneNoteAction != null)
            {
                request.Capabilities.UseOneNoteAction = requestCapabilities_capabilities_UseOneNoteAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseOpenAPIAction = null;
            if (cmdletContext.Capabilities_UseOpenAPIAction != null)
            {
                requestCapabilities_capabilities_UseOpenAPIAction = cmdletContext.Capabilities_UseOpenAPIAction;
            }
            if (requestCapabilities_capabilities_UseOpenAPIAction != null)
            {
                request.Capabilities.UseOpenAPIAction = requestCapabilities_capabilities_UseOpenAPIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseOutlookAddInExtension = null;
            if (cmdletContext.Capabilities_UseOutlookAddInExtension != null)
            {
                requestCapabilities_capabilities_UseOutlookAddInExtension = cmdletContext.Capabilities_UseOutlookAddInExtension;
            }
            if (requestCapabilities_capabilities_UseOutlookAddInExtension != null)
            {
                request.Capabilities.UseOutlookAddInExtension = requestCapabilities_capabilities_UseOutlookAddInExtension;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UsePagerDutyAction = null;
            if (cmdletContext.Capabilities_UsePagerDutyAction != null)
            {
                requestCapabilities_capabilities_UsePagerDutyAction = cmdletContext.Capabilities_UsePagerDutyAction;
            }
            if (requestCapabilities_capabilities_UsePagerDutyAction != null)
            {
                request.Capabilities.UsePagerDutyAction = requestCapabilities_capabilities_UsePagerDutyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UsePagerDutyAgentAction = null;
            if (cmdletContext.Capabilities_UsePagerDutyAgentAction != null)
            {
                requestCapabilities_capabilities_UsePagerDutyAgentAction = cmdletContext.Capabilities_UsePagerDutyAgentAction;
            }
            if (requestCapabilities_capabilities_UsePagerDutyAgentAction != null)
            {
                request.Capabilities.UsePagerDutyAgentAction = requestCapabilities_capabilities_UsePagerDutyAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UsePowerpointAddInExtension = null;
            if (cmdletContext.Capabilities_UsePowerpointAddInExtension != null)
            {
                requestCapabilities_capabilities_UsePowerpointAddInExtension = cmdletContext.Capabilities_UsePowerpointAddInExtension;
            }
            if (requestCapabilities_capabilities_UsePowerpointAddInExtension != null)
            {
                request.Capabilities.UsePowerpointAddInExtension = requestCapabilities_capabilities_UsePowerpointAddInExtension;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseQBusinessKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseQBusinessKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseQBusinessKnowledgeBase = cmdletContext.Capabilities_UseQBusinessKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseQBusinessKnowledgeBase != null)
            {
                request.Capabilities.UseQBusinessKnowledgeBase = requestCapabilities_capabilities_UseQBusinessKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseQuickBooksAction = null;
            if (cmdletContext.Capabilities_UseQuickBooksAction != null)
            {
                requestCapabilities_capabilities_UseQuickBooksAction = cmdletContext.Capabilities_UseQuickBooksAction;
            }
            if (requestCapabilities_capabilities_UseQuickBooksAction != null)
            {
                request.Capabilities.UseQuickBooksAction = requestCapabilities_capabilities_UseQuickBooksAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseS3KnowledgeBase = null;
            if (cmdletContext.Capabilities_UseS3KnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseS3KnowledgeBase = cmdletContext.Capabilities_UseS3KnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseS3KnowledgeBase != null)
            {
                request.Capabilities.UseS3KnowledgeBase = requestCapabilities_capabilities_UseS3KnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSAPBillOfMaterialAction = null;
            if (cmdletContext.Capabilities_UseSAPBillOfMaterialAction != null)
            {
                requestCapabilities_capabilities_UseSAPBillOfMaterialAction = cmdletContext.Capabilities_UseSAPBillOfMaterialAction;
            }
            if (requestCapabilities_capabilities_UseSAPBillOfMaterialAction != null)
            {
                request.Capabilities.UseSAPBillOfMaterialAction = requestCapabilities_capabilities_UseSAPBillOfMaterialAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSAPBusinessPartnerAction = null;
            if (cmdletContext.Capabilities_UseSAPBusinessPartnerAction != null)
            {
                requestCapabilities_capabilities_UseSAPBusinessPartnerAction = cmdletContext.Capabilities_UseSAPBusinessPartnerAction;
            }
            if (requestCapabilities_capabilities_UseSAPBusinessPartnerAction != null)
            {
                request.Capabilities.UseSAPBusinessPartnerAction = requestCapabilities_capabilities_UseSAPBusinessPartnerAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSAPMaterialStockAction = null;
            if (cmdletContext.Capabilities_UseSAPMaterialStockAction != null)
            {
                requestCapabilities_capabilities_UseSAPMaterialStockAction = cmdletContext.Capabilities_UseSAPMaterialStockAction;
            }
            if (requestCapabilities_capabilities_UseSAPMaterialStockAction != null)
            {
                request.Capabilities.UseSAPMaterialStockAction = requestCapabilities_capabilities_UseSAPMaterialStockAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSAPPhysicalInventoryAction = null;
            if (cmdletContext.Capabilities_UseSAPPhysicalInventoryAction != null)
            {
                requestCapabilities_capabilities_UseSAPPhysicalInventoryAction = cmdletContext.Capabilities_UseSAPPhysicalInventoryAction;
            }
            if (requestCapabilities_capabilities_UseSAPPhysicalInventoryAction != null)
            {
                request.Capabilities.UseSAPPhysicalInventoryAction = requestCapabilities_capabilities_UseSAPPhysicalInventoryAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSAPProductMasterDataAction = null;
            if (cmdletContext.Capabilities_UseSAPProductMasterDataAction != null)
            {
                requestCapabilities_capabilities_UseSAPProductMasterDataAction = cmdletContext.Capabilities_UseSAPProductMasterDataAction;
            }
            if (requestCapabilities_capabilities_UseSAPProductMasterDataAction != null)
            {
                request.Capabilities.UseSAPProductMasterDataAction = requestCapabilities_capabilities_UseSAPProductMasterDataAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSalesforceAction = null;
            if (cmdletContext.Capabilities_UseSalesforceAction != null)
            {
                requestCapabilities_capabilities_UseSalesforceAction = cmdletContext.Capabilities_UseSalesforceAction;
            }
            if (requestCapabilities_capabilities_UseSalesforceAction != null)
            {
                request.Capabilities.UseSalesforceAction = requestCapabilities_capabilities_UseSalesforceAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSandPGMIAction = null;
            if (cmdletContext.Capabilities_UseSandPGMIAction != null)
            {
                requestCapabilities_capabilities_UseSandPGMIAction = cmdletContext.Capabilities_UseSandPGMIAction;
            }
            if (requestCapabilities_capabilities_UseSandPGMIAction != null)
            {
                request.Capabilities.UseSandPGMIAction = requestCapabilities_capabilities_UseSandPGMIAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSandPGlobalEnergyAction = null;
            if (cmdletContext.Capabilities_UseSandPGlobalEnergyAction != null)
            {
                requestCapabilities_capabilities_UseSandPGlobalEnergyAction = cmdletContext.Capabilities_UseSandPGlobalEnergyAction;
            }
            if (requestCapabilities_capabilities_UseSandPGlobalEnergyAction != null)
            {
                request.Capabilities.UseSandPGlobalEnergyAction = requestCapabilities_capabilities_UseSandPGlobalEnergyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseServiceNowAction = null;
            if (cmdletContext.Capabilities_UseServiceNowAction != null)
            {
                requestCapabilities_capabilities_UseServiceNowAction = cmdletContext.Capabilities_UseServiceNowAction;
            }
            if (requestCapabilities_capabilities_UseServiceNowAction != null)
            {
                request.Capabilities.UseServiceNowAction = requestCapabilities_capabilities_UseServiceNowAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSharePointAction = null;
            if (cmdletContext.Capabilities_UseSharePointAction != null)
            {
                requestCapabilities_capabilities_UseSharePointAction = cmdletContext.Capabilities_UseSharePointAction;
            }
            if (requestCapabilities_capabilities_UseSharePointAction != null)
            {
                request.Capabilities.UseSharePointAction = requestCapabilities_capabilities_UseSharePointAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSharePointKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseSharePointKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseSharePointKnowledgeBase = cmdletContext.Capabilities_UseSharePointKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseSharePointKnowledgeBase != null)
            {
                request.Capabilities.UseSharePointKnowledgeBase = requestCapabilities_capabilities_UseSharePointKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseShopifyAction = null;
            if (cmdletContext.Capabilities_UseShopifyAction != null)
            {
                requestCapabilities_capabilities_UseShopifyAction = cmdletContext.Capabilities_UseShopifyAction;
            }
            if (requestCapabilities_capabilities_UseShopifyAction != null)
            {
                request.Capabilities.UseShopifyAction = requestCapabilities_capabilities_UseShopifyAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSlackAction = null;
            if (cmdletContext.Capabilities_UseSlackAction != null)
            {
                requestCapabilities_capabilities_UseSlackAction = cmdletContext.Capabilities_UseSlackAction;
            }
            if (requestCapabilities_capabilities_UseSlackAction != null)
            {
                request.Capabilities.UseSlackAction = requestCapabilities_capabilities_UseSlackAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSmartApproval = null;
            if (cmdletContext.Capabilities_UseSmartApproval != null)
            {
                requestCapabilities_capabilities_UseSmartApproval = cmdletContext.Capabilities_UseSmartApproval;
            }
            if (requestCapabilities_capabilities_UseSmartApproval != null)
            {
                request.Capabilities.UseSmartApprovals = requestCapabilities_capabilities_UseSmartApproval;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSmartsheetAction = null;
            if (cmdletContext.Capabilities_UseSmartsheetAction != null)
            {
                requestCapabilities_capabilities_UseSmartsheetAction = cmdletContext.Capabilities_UseSmartsheetAction;
            }
            if (requestCapabilities_capabilities_UseSmartsheetAction != null)
            {
                request.Capabilities.UseSmartsheetAction = requestCapabilities_capabilities_UseSmartsheetAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseSnowFlakeAction = null;
            if (cmdletContext.Capabilities_UseSnowFlakeAction != null)
            {
                requestCapabilities_capabilities_UseSnowFlakeAction = cmdletContext.Capabilities_UseSnowFlakeAction;
            }
            if (requestCapabilities_capabilities_UseSnowFlakeAction != null)
            {
                request.Capabilities.UseSnowFlakeAction = requestCapabilities_capabilities_UseSnowFlakeAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseTableauAction = null;
            if (cmdletContext.Capabilities_UseTableauAction != null)
            {
                requestCapabilities_capabilities_UseTableauAction = cmdletContext.Capabilities_UseTableauAction;
            }
            if (requestCapabilities_capabilities_UseTableauAction != null)
            {
                request.Capabilities.UseTableauAction = requestCapabilities_capabilities_UseTableauAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseTextractAction = null;
            if (cmdletContext.Capabilities_UseTextractAction != null)
            {
                requestCapabilities_capabilities_UseTextractAction = cmdletContext.Capabilities_UseTextractAction;
            }
            if (requestCapabilities_capabilities_UseTextractAction != null)
            {
                request.Capabilities.UseTextractAction = requestCapabilities_capabilities_UseTextractAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseVeriskAction = null;
            if (cmdletContext.Capabilities_UseVeriskAction != null)
            {
                requestCapabilities_capabilities_UseVeriskAction = cmdletContext.Capabilities_UseVeriskAction;
            }
            if (requestCapabilities_capabilities_UseVeriskAction != null)
            {
                request.Capabilities.UseVeriskAction = requestCapabilities_capabilities_UseVeriskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseVisierAgentAction = null;
            if (cmdletContext.Capabilities_UseVisierAgentAction != null)
            {
                requestCapabilities_capabilities_UseVisierAgentAction = cmdletContext.Capabilities_UseVisierAgentAction;
            }
            if (requestCapabilities_capabilities_UseVisierAgentAction != null)
            {
                request.Capabilities.UseVisierAgentAction = requestCapabilities_capabilities_UseVisierAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseVoiceMode = null;
            if (cmdletContext.Capabilities_UseVoiceMode != null)
            {
                requestCapabilities_capabilities_UseVoiceMode = cmdletContext.Capabilities_UseVoiceMode;
            }
            if (requestCapabilities_capabilities_UseVoiceMode != null)
            {
                request.Capabilities.UseVoiceMode = requestCapabilities_capabilities_UseVoiceMode;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseWebCrawlerKnowledgeBase = null;
            if (cmdletContext.Capabilities_UseWebCrawlerKnowledgeBase != null)
            {
                requestCapabilities_capabilities_UseWebCrawlerKnowledgeBase = cmdletContext.Capabilities_UseWebCrawlerKnowledgeBase;
            }
            if (requestCapabilities_capabilities_UseWebCrawlerKnowledgeBase != null)
            {
                request.Capabilities.UseWebCrawlerKnowledgeBase = requestCapabilities_capabilities_UseWebCrawlerKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseWhatsAppAction = null;
            if (cmdletContext.Capabilities_UseWhatsAppAction != null)
            {
                requestCapabilities_capabilities_UseWhatsAppAction = cmdletContext.Capabilities_UseWhatsAppAction;
            }
            if (requestCapabilities_capabilities_UseWhatsAppAction != null)
            {
                request.Capabilities.UseWhatsAppAction = requestCapabilities_capabilities_UseWhatsAppAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseWordAddInExtension = null;
            if (cmdletContext.Capabilities_UseWordAddInExtension != null)
            {
                requestCapabilities_capabilities_UseWordAddInExtension = cmdletContext.Capabilities_UseWordAddInExtension;
            }
            if (requestCapabilities_capabilities_UseWordAddInExtension != null)
            {
                request.Capabilities.UseWordAddInExtension = requestCapabilities_capabilities_UseWordAddInExtension;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseZapierAction = null;
            if (cmdletContext.Capabilities_UseZapierAction != null)
            {
                requestCapabilities_capabilities_UseZapierAction = cmdletContext.Capabilities_UseZapierAction;
            }
            if (requestCapabilities_capabilities_UseZapierAction != null)
            {
                request.Capabilities.UseZapierAction = requestCapabilities_capabilities_UseZapierAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseZendeskAction = null;
            if (cmdletContext.Capabilities_UseZendeskAction != null)
            {
                requestCapabilities_capabilities_UseZendeskAction = cmdletContext.Capabilities_UseZendeskAction;
            }
            if (requestCapabilities_capabilities_UseZendeskAction != null)
            {
                request.Capabilities.UseZendeskAction = requestCapabilities_capabilities_UseZendeskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseZoomAction = null;
            if (cmdletContext.Capabilities_UseZoomAction != null)
            {
                requestCapabilities_capabilities_UseZoomAction = cmdletContext.Capabilities_UseZoomAction;
            }
            if (requestCapabilities_capabilities_UseZoomAction != null)
            {
                request.Capabilities.UseZoomAction = requestCapabilities_capabilities_UseZoomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_UseZoomInfoAction = null;
            if (cmdletContext.Capabilities_UseZoomInfoAction != null)
            {
                requestCapabilities_capabilities_UseZoomInfoAction = cmdletContext.Capabilities_UseZoomInfoAction;
            }
            if (requestCapabilities_capabilities_UseZoomInfoAction != null)
            {
                request.Capabilities.UseZoomInfoAction = requestCapabilities_capabilities_UseZoomInfoAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_VeriskAction = null;
            if (cmdletContext.Capabilities_VeriskAction != null)
            {
                requestCapabilities_capabilities_VeriskAction = cmdletContext.Capabilities_VeriskAction;
            }
            if (requestCapabilities_capabilities_VeriskAction != null)
            {
                request.Capabilities.VeriskAction = requestCapabilities_capabilities_VeriskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ViewAccountSPICECapacity = null;
            if (cmdletContext.Capabilities_ViewAccountSPICECapacity != null)
            {
                requestCapabilities_capabilities_ViewAccountSPICECapacity = cmdletContext.Capabilities_ViewAccountSPICECapacity;
            }
            if (requestCapabilities_capabilities_ViewAccountSPICECapacity != null)
            {
                request.Capabilities.ViewAccountSPICECapacity = requestCapabilities_capabilities_ViewAccountSPICECapacity;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_VisierAgentAction = null;
            if (cmdletContext.Capabilities_VisierAgentAction != null)
            {
                requestCapabilities_capabilities_VisierAgentAction = cmdletContext.Capabilities_VisierAgentAction;
            }
            if (requestCapabilities_capabilities_VisierAgentAction != null)
            {
                request.Capabilities.VisierAgentAction = requestCapabilities_capabilities_VisierAgentAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_WebCrawlerKnowledgeBase = null;
            if (cmdletContext.Capabilities_WebCrawlerKnowledgeBase != null)
            {
                requestCapabilities_capabilities_WebCrawlerKnowledgeBase = cmdletContext.Capabilities_WebCrawlerKnowledgeBase;
            }
            if (requestCapabilities_capabilities_WebCrawlerKnowledgeBase != null)
            {
                request.Capabilities.WebCrawlerKnowledgeBase = requestCapabilities_capabilities_WebCrawlerKnowledgeBase;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_WhatsAppAction = null;
            if (cmdletContext.Capabilities_WhatsAppAction != null)
            {
                requestCapabilities_capabilities_WhatsAppAction = cmdletContext.Capabilities_WhatsAppAction;
            }
            if (requestCapabilities_capabilities_WhatsAppAction != null)
            {
                request.Capabilities.WhatsAppAction = requestCapabilities_capabilities_WhatsAppAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ZapierAction = null;
            if (cmdletContext.Capabilities_ZapierAction != null)
            {
                requestCapabilities_capabilities_ZapierAction = cmdletContext.Capabilities_ZapierAction;
            }
            if (requestCapabilities_capabilities_ZapierAction != null)
            {
                request.Capabilities.ZapierAction = requestCapabilities_capabilities_ZapierAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ZendeskAction = null;
            if (cmdletContext.Capabilities_ZendeskAction != null)
            {
                requestCapabilities_capabilities_ZendeskAction = cmdletContext.Capabilities_ZendeskAction;
            }
            if (requestCapabilities_capabilities_ZendeskAction != null)
            {
                request.Capabilities.ZendeskAction = requestCapabilities_capabilities_ZendeskAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ZoomAction = null;
            if (cmdletContext.Capabilities_ZoomAction != null)
            {
                requestCapabilities_capabilities_ZoomAction = cmdletContext.Capabilities_ZoomAction;
            }
            if (requestCapabilities_capabilities_ZoomAction != null)
            {
                request.Capabilities.ZoomAction = requestCapabilities_capabilities_ZoomAction;
                requestCapabilitiesIsNull = false;
            }
            Amazon.QuickSight.CapabilityState requestCapabilities_capabilities_ZoomInfoAction = null;
            if (cmdletContext.Capabilities_ZoomInfoAction != null)
            {
                requestCapabilities_capabilities_ZoomInfoAction = cmdletContext.Capabilities_ZoomInfoAction;
            }
            if (requestCapabilities_capabilities_ZoomInfoAction != null)
            {
                request.Capabilities.ZoomInfoAction = requestCapabilities_capabilities_ZoomInfoAction;
                requestCapabilitiesIsNull = false;
            }
             // determine if request.Capabilities should be set to null
            if (requestCapabilitiesIsNull)
            {
                request.Capabilities = null;
            }
            if (cmdletContext.CustomPermissionsName != null)
            {
                request.CustomPermissionsName = cmdletContext.CustomPermissionsName;
            }
            
             // populate Governance
            var requestGovernanceIsNull = true;
            request.Governance = new Amazon.QuickSight.Model.Governance();
            Dictionary<System.String, System.String> requestGovernance_governance_DefaultCategoryEffect = null;
            if (cmdletContext.Governance_DefaultCategoryEffect != null)
            {
                requestGovernance_governance_DefaultCategoryEffect = cmdletContext.Governance_DefaultCategoryEffect;
            }
            if (requestGovernance_governance_DefaultCategoryEffect != null)
            {
                request.Governance.DefaultCategoryEffects = requestGovernance_governance_DefaultCategoryEffect;
                requestGovernanceIsNull = false;
            }
             // determine if request.Governance should be set to null
            if (requestGovernanceIsNull)
            {
                request.Governance = null;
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
        
        private Amazon.QuickSight.Model.CreateCustomPermissionsResponse CallAWSServiceOperation(IAmazonQuickSight client, Amazon.QuickSight.Model.CreateCustomPermissionsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon QuickSight", "CreateCustomPermissions");
            try
            {
                return client.CreateCustomPermissionsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AwsAccountId { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ACPAgent { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AWSEventsCentralAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AccessAppsNativeDataStore { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Action { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AddOrRunAnomalyDetectionForAnalyses { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AdobeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AdobeAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AirtableAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AmazonBedrockARSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AmazonBedrockFSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AmazonBedrockKRSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AmazonSThreeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AmazonSellingPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AmplitudeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Analysis { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ApproveFlowShareRequest { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_App { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AsanaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AthenaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_AuroraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Automate { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BambooHRAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BedrockManagedKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BeeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BoxAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BoxKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Briefing { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BrowserAutomation { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_BuildCalculatedFieldWithQ { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CanvaAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ChatAgent { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ChatNotification { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CiscoWebexMeetingsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CiscoWebexVidcastAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ClioAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CodeExecution { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ComprehendAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ComprehendMedicalAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ConfluenceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ConfluenceKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAdobeAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAWSEventsCentralAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAdobeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAirtableAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonBedrockARSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonBedrockFSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonBedrockKRSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonSThreeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmazonSellingPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAmplitudeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateApp { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateAsanaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBambooHRAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBeeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBoxAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBoxKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateBrandKit { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateCanvaAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateCiscoWebexMeetingsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateCiscoWebexVidcastAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateClioAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateComprehendAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateComprehendMedicalAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateConfluenceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateConfluenceKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDashboardEmailReport { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDataset { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDocusignAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDropboxAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateDunAndBradstreetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateEpiqAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateFactSetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateFigmaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGenericHTTPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGithubAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGmailAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGongAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleAnalyticsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleCalendarAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleChatAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleDocsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleMeetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleSheetsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateGoogleSlidesAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHGInsightsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHarveyLegalAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHubspotAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateHuggingFaceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateIDCKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateInformaticaDataExplorerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateIntercomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateJiraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateKnowledgeBases { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateLegoraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateLinearAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateLocalMCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMSExchangeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMSTeamsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMetaAdsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMondayAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateMoodysAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateNetDocumentsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateNewRelicAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateNotionAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOneDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOneDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOneNoteAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateOpenAPIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdatePagerDutyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdatePagerDutyAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateQBusinessKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateQuickBooksAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateS3KnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPBillOfMaterialAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPBusinessPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPMaterialStockAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPPhysicalInventoryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSAPProductMasterDataAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSalesforceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSandPGMIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSandPGlobalEnergyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateServiceNowAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSharePointAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSharePointKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateShopifyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSlackAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSmartsheetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateSnowFlakeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateTableauAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateTextractAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateTheme { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateThresholdAlert { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateVeriskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateVisierAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateWhatsAppAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZapierAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZendeskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZoomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAndUpdateZoomInfoAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAthenaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateAuroraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateChatAgent { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDashboardExecutiveSummaryWithQ { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDatabricksDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDb2DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDenodoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDocumentDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDremioDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateDynamoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateExasolDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateFileDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateGitHubDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateGoogleAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateGoogleBigQueryDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateGoogleSheetsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateImpalaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateJiraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateMariaDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateMongoAtlasDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateMongoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateMySqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateOpenSearchDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateOracleDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreatePayPalDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreatePostgreSqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreatePrestoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateRadiantDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateRdsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateRedshiftAutoDiscoveredDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateRedshiftManualDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateS3AnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateS3DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateS3TablesDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSPICEDataset { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSalesforceDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSapHanaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateServiceNowDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSharedFolder { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSnowflakeDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSpace { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSparkDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSqlServerDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateSquareDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateStarburstDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateTeradataDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateTimestreamDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateTrinoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_CreateTwitterDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Dashboard { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DatabricksDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Db2DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DenodoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DocumentDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DocusignAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DremioDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DropboxAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DunAndBradstreetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_DynamoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_EditVisualWithQ { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_EngramBuilder { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_EpiqAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExasolDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExportToCsv { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExportToCsvInScheduledReport { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExportToExcel { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExportToExcelInScheduledReport { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExportToPdf { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ExportToPdfInScheduledReport { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Extension { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_FactSetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_FigmaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_FileDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Flow { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GenerateAnalyses { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GenericHTTPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GitHubDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GithubAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GmailAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GongAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleAnalyticsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleBigQueryDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleCalendarAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleChatAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleDocsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleMeetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleSheetsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleSheetsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_GoogleSlidesAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_HGInsightsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_HarveyLegalAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_HubspotAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_HuggingFaceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_IDCKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ImageGeneration { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ImpalaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_InboundEmailTrigger { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_IncludeContentInScheduledReportsEmail { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_InformaticaCatalogDiscoveryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_InformaticaDataExplorerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_IntercomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_InvokeAppsAIInference { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_JiraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_JiraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_KnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_KnowledgeMemory { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_LegoraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_LinearAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_LocalMCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MSExchangeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MSTeamsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ManageSharedFolder { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ManageTrigger { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MariaDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MetaAdsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MondayAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MongoAtlasDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MongoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MoodysAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_MySqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_NetDocumentsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_NewRelicAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_NotionAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_OneDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_OneDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_OneNoteAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_OpenAPIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_OpenSearchDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_OracleDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PagerDutyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PagerDutyAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PayPalDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PerformFlowUiTask { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Plugin { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PostgreSqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PrestoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PrintReport { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_PublishWithoutApproval { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_QBusinessKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_QuickBooksAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_QuickDesktop { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_QuickEventTrigger { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_RadiantDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_RdsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_RedshiftAutoDiscoveredDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_RedshiftManualDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_RemoteManagedBrowserAutomation { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_RenameSharedFolder { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Research { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_S3AnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_S3DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_S3KnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_S3TablesDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SAPBillOfMaterialAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SAPBusinessPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SAPMaterialStockAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SAPPhysicalInventoryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SAPProductMasterDataAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SalesforceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SalesforceDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SandPGMIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SandPGlobalEnergyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SapHanaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Scenario { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ScheduleTrigger { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SelfUpgradeUserRole { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ServiceNowAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ServiceNowDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SetChatAgentDefaultInstall { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SetSkillDefaultInstall { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SetSkillDefaultInstallForNamespace { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAWSEventsCentralAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAdobeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAdobeAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAirtableAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonBedrockARSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonBedrockFSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonBedrockKRSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonSThreeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAmazonSellingPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAmplitudeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAnalyses { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareApp { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAsanaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAthenaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareAuroraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareBambooHRAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareBedrockManagedKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareBeeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareBoxAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareBoxKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareCanvaAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareChatAgent { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareCiscoWebexMeetingsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareCiscoWebexVidcastAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareClioAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareComprehendAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareComprehendMedicalAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareConfluenceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareConfluenceKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDashboard { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDatabricksDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDataset { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDb2DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDenodoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDocumentDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDocusignAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDremioDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDropboxAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDunAndBradstreetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareDynamoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareEpiqAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareExasolDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareFactSetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareFigmaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareFileDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareFlow { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareFlowsWithNamespace { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGenericHTTPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGitHubDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGithubAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGmailAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGongAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleAnalyticsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleBigQueryDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleCalendarAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleChatAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleDocsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleMeetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleSheetsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleSheetsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareGoogleSlidesAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareHGInsightsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareHarveyLegalAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareHubspotAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareHuggingFaceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareIDCKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareImpalaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareInformaticaCatalogDiscoveryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareInformaticaDataExplorerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareIntercomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareJiraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareJiraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareKnowledgeBases { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareLegoraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareLinearAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMSExchangeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMSTeamsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMariaDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMetaAdsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMondayAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMongoAtlasDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMongoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMoodysAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareMySqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareNetDocumentsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareNewRelicAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareNotionAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareOneDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareOneDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareOneNoteAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareOpenAPIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareOpenSearchDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareOracleDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePagerDutyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePagerDutyAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePayPalDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePlugin { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePointAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePointKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePostgreSqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SharePrestoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareQBusinessKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareQuickBooksAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareRadiantDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareRdsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareRedshiftAutoDiscoveredDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareRedshiftManualDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareS3AnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareS3DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareS3KnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareS3TablesDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPBillOfMaterialAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPBusinessPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPMaterialStockAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPPhysicalInventoryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSAPProductMasterDataAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSalesforceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSalesforceDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSandPGMIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSandPGlobalEnergyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSapHanaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareServiceNowAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareServiceNowDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSharePointAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSharePointKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareShopifyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSkill { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSkillWithNamespace { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSlackAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSmartsheetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSnowFlakeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSnowflakeDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSpace { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSparkDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSqlServerDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareSquareDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareStarburstDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareTableauAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareTeradataDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareTextractAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareTimestreamDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareTrinoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareTwitterDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareVeriskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareVisierAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareWebCrawlerKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareWhatsAppAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareZapierAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareZendeskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareZoomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShareZoomInfoAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ShopifyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Skill { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SlackAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SmartsheetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SnowFlakeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SnowflakeDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Space { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SparkDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SqlServerDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SquareDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_StarburstDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Story { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_SubscribeDashboardEmailReport { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TableauAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TaskManagement { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TeradataDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TextractAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TimestreamDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Topic { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_Trigger { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TrinoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_TwitterDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateAdobeAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateAthenaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateAuroraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateDatabricksDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateDb2DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateDenodoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateDocumentDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateDremioDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateDynamoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateExasolDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateFileDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateGitHubDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateGoogleAnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateGoogleBigQueryDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateGoogleSheetsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateImpalaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateJiraDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateMariaDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateMongoAtlasDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateMongoDbDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateMySqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateOpenSearchDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateOracleDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdatePayPalDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdatePostgreSqlDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdatePrestoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateRadiantDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateRdsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateRedshiftAutoDiscoveredDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateRedshiftManualDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateS3AnalyticsDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateS3DataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateS3TablesDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateSalesforceDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateSapHanaDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateServiceNowDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateSnowflakeDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateSparkDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateSqlServerDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateSquareDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateStarburstDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateTeradataDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateTimestreamDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateTrinoDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UpdateTwitterDataSource { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAWSEventsCentralAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAdobeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAgentWebSearch { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAirtableAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonBedrockARSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonBedrockFSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonBedrockKRSAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonSThreeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAmazonSellingPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAmplitudeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseAsanaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBambooHRAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBedrockManagedKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBedrockModel { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBeeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBoxAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBoxKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseBrowserExtension { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseCanvaAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseCiscoWebexMeetingsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseCiscoWebexVidcastAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseClioAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseComprehendAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseComprehendMedicalAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseConfluenceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseConfluenceKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseDocusignAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseDropboxAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseDunAndBradstreetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseEpiqAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseExcelAddInExtension { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseFactSetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseFigmaAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGenericHTTPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGithubAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGmailAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGongAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleAnalyticsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleCalendarAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleChatAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleDocsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleMeetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleSheetsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseGoogleSlidesAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseHGInsightsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseHarveyLegalAIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseHubspotAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseHuggingFaceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseIDCKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseInformaticaCatalogDiscoveryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseInformaticaDataExplorerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseIntercomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseJiraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseLegoraAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseLinearAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseLocalMCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseMCPAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseMSExchangeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseMSTeamsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseMetaAdsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseMondayAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseMoodysAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseNetDocumentsAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseNewRelicAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseNotionAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseOneDriveAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseOneDriveKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseOneNoteAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseOpenAPIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseOutlookAddInExtension { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UsePagerDutyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UsePagerDutyAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UsePowerpointAddInExtension { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseQBusinessKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseQuickBooksAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseS3KnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSAPBillOfMaterialAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSAPBusinessPartnerAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSAPMaterialStockAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSAPPhysicalInventoryAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSAPProductMasterDataAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSalesforceAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSandPGMIAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSandPGlobalEnergyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseServiceNowAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSharePointAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSharePointKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseShopifyAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSlackAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSmartApproval { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSmartsheetAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseSnowFlakeAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseTableauAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseTextractAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseVeriskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseVisierAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseVoiceMode { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseWebCrawlerKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseWhatsAppAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseWordAddInExtension { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseZapierAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseZendeskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseZoomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_UseZoomInfoAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_VeriskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ViewAccountSPICECapacity { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_VisierAgentAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_WebCrawlerKnowledgeBase { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_WhatsAppAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ZapierAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ZendeskAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ZoomAction { get; set; }
            public Amazon.QuickSight.CapabilityState Capabilities_ZoomInfoAction { get; set; }
            public System.String CustomPermissionsName { get; set; }
            public Dictionary<System.String, System.String> Governance_DefaultCategoryEffect { get; set; }
            public List<Amazon.QuickSight.Model.Tag> Tag { get; set; }
            public System.Func<Amazon.QuickSight.Model.CreateCustomPermissionsResponse, NewQSCustomPermissionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Arn;
        }
        
    }
}
