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
    /// Creates a test case with its content and metadata for the specified Amazon Connect
    /// instance.
    /// </summary>
    [Cmdlet("New", "CONNTestCase", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Connect.Model.CreateTestCaseResponse")]
    [AWSCmdlet("Calls the Amazon Connect Service CreateTestCase API operation.", Operation = new[] {"CreateTestCase"}, SelectReturnType = typeof(Amazon.Connect.Model.CreateTestCaseResponse))]
    [AWSCmdletOutput("Amazon.Connect.Model.CreateTestCaseResponse",
        "This cmdlet returns an Amazon.Connect.Model.CreateTestCaseResponse object containing multiple properties."
    )]
    public partial class NewCONNTestCaseCmdlet : AmazonConnectClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SyntheticCustomerConfiguration_Persona_CommunicationStyle
        /// <summary>
        /// <para>
        /// <para>How the synthetic customer communicates.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.PersonaCommunicationStyle")]
        public Amazon.Connect.PersonaCommunicationStyle SyntheticCustomerConfiguration_Persona_CommunicationStyle { get; set; }
        #endregion
        
        #region Parameter Content
        /// <summary>
        /// <para>
        /// <para>The JSON string that represents the content of the test.</para>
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
        public System.String Content { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Persona_Cooperativeness
        /// <summary>
        /// <para>
        /// <para>How cooperative the synthetic customer is.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.PersonaCooperativeness")]
        public Amazon.Connect.PersonaCooperativeness SyntheticCustomerConfiguration_Persona_Cooperativeness { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber
        /// <summary>
        /// <para>
        /// <para>The destination phone number for the test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Persona_DomainKnowledge
        /// <summary>
        /// <para>
        /// <para>The background knowledge that the synthetic customer brings to the conversation.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Persona_DomainKnowledge { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Persona_EmotionalState
        /// <summary>
        /// <para>
        /// <para>How the synthetic customer feels during the conversation.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.PersonaEmotionalState")]
        public Amazon.Connect.PersonaEmotionalState SyntheticCustomerConfiguration_Persona_EmotionalState { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Enabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether the test case runs with the AI-driven synthetic customer. If you
        /// set this to <c>true</c>, the synthetic customer interacts with your flow, and you
        /// must include a <c>Persona</c> with a <c>Name</c>, and a <c>Scenario</c> with a <c>Name</c>,
        /// <c>Goal</c>, and <c>ExpectedOutcome</c>, before you publish the test case. If you
        /// set this to <c>false</c>, the test case runs from its observations. Your <c>Persona</c>
        /// and <c>Scenario</c> remain part of the test case, so you can turn the synthetic customer
        /// back on later, but they aren't used in the test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? SyntheticCustomerConfiguration_Enabled { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Scenario_ExpectedOutcome
        /// <summary>
        /// <para>
        /// <para>The result that counts as a successful test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Scenario_ExpectedOutcome { get; set; }
        #endregion
        
        #region Parameter EntryPoint_ChatEntryPointParameters_FlowId
        /// <summary>
        /// <para>
        /// <para>The flow identifier for the test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EntryPoint_ChatEntryPointParameters_FlowId { get; set; }
        #endregion
        
        #region Parameter EntryPoint_VoiceCallEntryPointParameters_FlowId
        /// <summary>
        /// <para>
        /// <para>The flow identifier for the test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EntryPoint_VoiceCallEntryPointParameters_FlowId { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Scenario_Goal
        /// <summary>
        /// <para>
        /// <para>What the synthetic customer is trying to accomplish.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Scenario_Goal { get; set; }
        #endregion
        
        #region Parameter InitializationData
        /// <summary>
        /// <para>
        /// <para>Defines the initial custom attributes for your test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String InitializationData { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Scenario_InitialQuery
        /// <summary>
        /// <para>
        /// <para>The opening message of the synthetic customer.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Scenario_InitialQuery { get; set; }
        #endregion
        
        #region Parameter InstanceId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Amazon Connect instance.</para>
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
        
        #region Parameter SyntheticCustomerConfiguration_Scenario_KnownInput
        /// <summary>
        /// <para>
        /// <para>The information that the synthetic customer knows and provides when asked, such as
        /// a reservation number. You can specify up to 20 inputs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SyntheticCustomerConfiguration_Scenario_KnownInputs")]
        public Amazon.Connect.Model.ScenarioKnownInput[] SyntheticCustomerConfiguration_Scenario_KnownInput { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Persona_Language
        /// <summary>
        /// <para>
        /// <para>The language that the synthetic customer uses, for example <c>en-US</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Persona_Language { get; set; }
        #endregion
        
        #region Parameter LastModifiedRegion
        /// <summary>
        /// <para>
        /// <para>The region in which the resource was last modified</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String LastModifiedRegion { get; set; }
        #endregion
        
        #region Parameter LastModifiedTime
        /// <summary>
        /// <para>
        /// <para>The time at which the resource was last modified.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? LastModifiedTime { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn
        /// <summary>
        /// <para>
        /// <para>The maximum number of exchanges between the synthetic customer and your flow. If you
        /// don't specify a value, the default is 50.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurns")]
        public System.Int32? SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the test.</para>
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
        
        #region Parameter SyntheticCustomerConfiguration_Persona_Name
        /// <summary>
        /// <para>
        /// <para>The name of the persona.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Persona_Name { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Scenario_Name
        /// <summary>
        /// <para>
        /// <para>The name of the scenario.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Scenario_Name { get; set; }
        #endregion
        
        #region Parameter EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber
        /// <summary>
        /// <para>
        /// <para>The source phone number for the test.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>Indicates the test status as either SAVED or PUBLISHED. The PUBLISHED status will
        /// initiate validation on the content. The SAVED status does not initiate validation
        /// of the content.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.TestCaseStatus")]
        public Amazon.Connect.TestCaseStatus Status { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags used to organize, track, or control access for this resource.</para><para />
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
        
        #region Parameter TestCaseId
        /// <summary>
        /// <para>
        /// <para>Id of the test case if you want to create it in a replica region using Amazon Connect
        /// Global Resiliency</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TestCaseId { get; set; }
        #endregion
        
        #region Parameter EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode
        /// <summary>
        /// <para>
        /// <para>The language codes that Amazon Connect uses to transcribe the voice call during the
        /// test, for example <c>en-US</c>. You can specify up to 5 unique codes. If you specify
        /// more than one code, Amazon Connect identifies the language automatically from those
        /// codes.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCodes")]
        public System.String[] EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode { get; set; }
        #endregion
        
        #region Parameter EntryPoint_Type
        /// <summary>
        /// <para>
        /// <para>The type of entry point.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.TestCaseEntryPointType")]
        public Amazon.Connect.TestCaseEntryPointType EntryPoint_Type { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Persona_Voice
        /// <summary>
        /// <para>
        /// <para>The Amazon Polly voice for the synthetic customer, for example <c>Joanna</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SyntheticCustomerConfiguration_Persona_Voice { get; set; }
        #endregion
        
        #region Parameter SyntheticCustomerConfiguration_Persona_VoiceEngine
        /// <summary>
        /// <para>
        /// <para>The Amazon Polly engine that synthesizes the speech of the synthetic customer. Choose
        /// an engine that the selected <c>Voice</c> supports. If you don't specify an engine,
        /// Amazon Polly uses the standard engine.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Connect.PersonaVoiceEngine")]
        public Amazon.Connect.PersonaVoiceEngine SyntheticCustomerConfiguration_Persona_VoiceEngine { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Connect.Model.CreateTestCaseResponse).
        /// Specifying the name of a property of type Amazon.Connect.Model.CreateTestCaseResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TestCaseId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CONNTestCase (CreateTestCase)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Connect.Model.CreateTestCaseResponse, NewCONNTestCaseCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Content = this.Content;
            #if MODULAR
            if (this.Content == null && ParameterWasBound(nameof(this.Content)))
            {
                WriteWarning("You are passing $null as a value for parameter Content which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Description = this.Description;
            context.EntryPoint_ChatEntryPointParameters_FlowId = this.EntryPoint_ChatEntryPointParameters_FlowId;
            context.EntryPoint_Type = this.EntryPoint_Type;
            context.EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber = this.EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber;
            context.EntryPoint_VoiceCallEntryPointParameters_FlowId = this.EntryPoint_VoiceCallEntryPointParameters_FlowId;
            context.EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber = this.EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber;
            if (this.EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode != null)
            {
                context.EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode = new List<System.String>(this.EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode);
            }
            context.InitializationData = this.InitializationData;
            context.InstanceId = this.InstanceId;
            #if MODULAR
            if (this.InstanceId == null && ParameterWasBound(nameof(this.InstanceId)))
            {
                WriteWarning("You are passing $null as a value for parameter InstanceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.LastModifiedRegion = this.LastModifiedRegion;
            context.LastModifiedTime = this.LastModifiedTime;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Status = this.Status;
            context.SyntheticCustomerConfiguration_Enabled = this.SyntheticCustomerConfiguration_Enabled;
            context.SyntheticCustomerConfiguration_Persona_CommunicationStyle = this.SyntheticCustomerConfiguration_Persona_CommunicationStyle;
            context.SyntheticCustomerConfiguration_Persona_Cooperativeness = this.SyntheticCustomerConfiguration_Persona_Cooperativeness;
            context.SyntheticCustomerConfiguration_Persona_DomainKnowledge = this.SyntheticCustomerConfiguration_Persona_DomainKnowledge;
            context.SyntheticCustomerConfiguration_Persona_EmotionalState = this.SyntheticCustomerConfiguration_Persona_EmotionalState;
            context.SyntheticCustomerConfiguration_Persona_Language = this.SyntheticCustomerConfiguration_Persona_Language;
            context.SyntheticCustomerConfiguration_Persona_Name = this.SyntheticCustomerConfiguration_Persona_Name;
            context.SyntheticCustomerConfiguration_Persona_Voice = this.SyntheticCustomerConfiguration_Persona_Voice;
            context.SyntheticCustomerConfiguration_Persona_VoiceEngine = this.SyntheticCustomerConfiguration_Persona_VoiceEngine;
            context.SyntheticCustomerConfiguration_Scenario_ExpectedOutcome = this.SyntheticCustomerConfiguration_Scenario_ExpectedOutcome;
            context.SyntheticCustomerConfiguration_Scenario_Goal = this.SyntheticCustomerConfiguration_Scenario_Goal;
            context.SyntheticCustomerConfiguration_Scenario_InitialQuery = this.SyntheticCustomerConfiguration_Scenario_InitialQuery;
            if (this.SyntheticCustomerConfiguration_Scenario_KnownInput != null)
            {
                context.SyntheticCustomerConfiguration_Scenario_KnownInput = new List<Amazon.Connect.Model.ScenarioKnownInput>(this.SyntheticCustomerConfiguration_Scenario_KnownInput);
            }
            context.SyntheticCustomerConfiguration_Scenario_Name = this.SyntheticCustomerConfiguration_Scenario_Name;
            context.SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn = this.SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.TestCaseId = this.TestCaseId;
            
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
            var request = new Amazon.Connect.Model.CreateTestCaseRequest();
            
            if (cmdletContext.Content != null)
            {
                request.Content = cmdletContext.Content;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate EntryPoint
            var requestEntryPointIsNull = true;
            request.EntryPoint = new Amazon.Connect.Model.TestCaseEntryPoint();
            Amazon.Connect.TestCaseEntryPointType requestEntryPoint_entryPoint_Type = null;
            if (cmdletContext.EntryPoint_Type != null)
            {
                requestEntryPoint_entryPoint_Type = cmdletContext.EntryPoint_Type;
            }
            if (requestEntryPoint_entryPoint_Type != null)
            {
                request.EntryPoint.Type = requestEntryPoint_entryPoint_Type;
                requestEntryPointIsNull = false;
            }
            Amazon.Connect.Model.ChatEntryPointParameters requestEntryPoint_entryPoint_ChatEntryPointParameters = null;
            
             // populate ChatEntryPointParameters
            var requestEntryPoint_entryPoint_ChatEntryPointParametersIsNull = true;
            requestEntryPoint_entryPoint_ChatEntryPointParameters = new Amazon.Connect.Model.ChatEntryPointParameters();
            System.String requestEntryPoint_entryPoint_ChatEntryPointParameters_entryPoint_ChatEntryPointParameters_FlowId = null;
            if (cmdletContext.EntryPoint_ChatEntryPointParameters_FlowId != null)
            {
                requestEntryPoint_entryPoint_ChatEntryPointParameters_entryPoint_ChatEntryPointParameters_FlowId = cmdletContext.EntryPoint_ChatEntryPointParameters_FlowId;
            }
            if (requestEntryPoint_entryPoint_ChatEntryPointParameters_entryPoint_ChatEntryPointParameters_FlowId != null)
            {
                requestEntryPoint_entryPoint_ChatEntryPointParameters.FlowId = requestEntryPoint_entryPoint_ChatEntryPointParameters_entryPoint_ChatEntryPointParameters_FlowId;
                requestEntryPoint_entryPoint_ChatEntryPointParametersIsNull = false;
            }
             // determine if requestEntryPoint_entryPoint_ChatEntryPointParameters should be set to null
            if (requestEntryPoint_entryPoint_ChatEntryPointParametersIsNull)
            {
                requestEntryPoint_entryPoint_ChatEntryPointParameters = null;
            }
            if (requestEntryPoint_entryPoint_ChatEntryPointParameters != null)
            {
                request.EntryPoint.ChatEntryPointParameters = requestEntryPoint_entryPoint_ChatEntryPointParameters;
                requestEntryPointIsNull = false;
            }
            Amazon.Connect.Model.VoiceCallEntryPointParameters requestEntryPoint_entryPoint_VoiceCallEntryPointParameters = null;
            
             // populate VoiceCallEntryPointParameters
            var requestEntryPoint_entryPoint_VoiceCallEntryPointParametersIsNull = true;
            requestEntryPoint_entryPoint_VoiceCallEntryPointParameters = new Amazon.Connect.Model.VoiceCallEntryPointParameters();
            System.String requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber = null;
            if (cmdletContext.EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber = cmdletContext.EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber;
            }
            if (requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters.DestinationPhoneNumber = requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber;
                requestEntryPoint_entryPoint_VoiceCallEntryPointParametersIsNull = false;
            }
            System.String requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_FlowId = null;
            if (cmdletContext.EntryPoint_VoiceCallEntryPointParameters_FlowId != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_FlowId = cmdletContext.EntryPoint_VoiceCallEntryPointParameters_FlowId;
            }
            if (requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_FlowId != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters.FlowId = requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_FlowId;
                requestEntryPoint_entryPoint_VoiceCallEntryPointParametersIsNull = false;
            }
            System.String requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber = null;
            if (cmdletContext.EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber = cmdletContext.EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber;
            }
            if (requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters.SourcePhoneNumber = requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber;
                requestEntryPoint_entryPoint_VoiceCallEntryPointParametersIsNull = false;
            }
            List<System.String> requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode = null;
            if (cmdletContext.EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode = cmdletContext.EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode;
            }
            if (requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode != null)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters.TranscriptionLanguageCodes = requestEntryPoint_entryPoint_VoiceCallEntryPointParameters_entryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode;
                requestEntryPoint_entryPoint_VoiceCallEntryPointParametersIsNull = false;
            }
             // determine if requestEntryPoint_entryPoint_VoiceCallEntryPointParameters should be set to null
            if (requestEntryPoint_entryPoint_VoiceCallEntryPointParametersIsNull)
            {
                requestEntryPoint_entryPoint_VoiceCallEntryPointParameters = null;
            }
            if (requestEntryPoint_entryPoint_VoiceCallEntryPointParameters != null)
            {
                request.EntryPoint.VoiceCallEntryPointParameters = requestEntryPoint_entryPoint_VoiceCallEntryPointParameters;
                requestEntryPointIsNull = false;
            }
             // determine if request.EntryPoint should be set to null
            if (requestEntryPointIsNull)
            {
                request.EntryPoint = null;
            }
            if (cmdletContext.InitializationData != null)
            {
                request.InitializationData = cmdletContext.InitializationData;
            }
            if (cmdletContext.InstanceId != null)
            {
                request.InstanceId = cmdletContext.InstanceId;
            }
            if (cmdletContext.LastModifiedRegion != null)
            {
                request.LastModifiedRegion = cmdletContext.LastModifiedRegion;
            }
            if (cmdletContext.LastModifiedTime != null)
            {
                request.LastModifiedTime = cmdletContext.LastModifiedTime.Value;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
            }
            
             // populate SyntheticCustomerConfiguration
            var requestSyntheticCustomerConfigurationIsNull = true;
            request.SyntheticCustomerConfiguration = new Amazon.Connect.Model.SyntheticCustomerConfiguration();
            System.Boolean? requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Enabled = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Enabled != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Enabled = cmdletContext.SyntheticCustomerConfiguration_Enabled.Value;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Enabled != null)
            {
                request.SyntheticCustomerConfiguration.Enabled = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Enabled.Value;
                requestSyntheticCustomerConfigurationIsNull = false;
            }
            Amazon.Connect.Model.SyntheticCustomerScenario requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario = null;
            
             // populate Scenario
            var requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = true;
            requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario = new Amazon.Connect.Model.SyntheticCustomerScenario();
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_ExpectedOutcome = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Scenario_ExpectedOutcome != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_ExpectedOutcome = cmdletContext.SyntheticCustomerConfiguration_Scenario_ExpectedOutcome;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_ExpectedOutcome != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario.ExpectedOutcome = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_ExpectedOutcome;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Goal = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Scenario_Goal != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Goal = cmdletContext.SyntheticCustomerConfiguration_Scenario_Goal;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Goal != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario.Goal = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Goal;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_InitialQuery = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Scenario_InitialQuery != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_InitialQuery = cmdletContext.SyntheticCustomerConfiguration_Scenario_InitialQuery;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_InitialQuery != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario.InitialQuery = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_InitialQuery;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = false;
            }
            List<Amazon.Connect.Model.ScenarioKnownInput> requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_KnownInput = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Scenario_KnownInput != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_KnownInput = cmdletContext.SyntheticCustomerConfiguration_Scenario_KnownInput;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_KnownInput != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario.KnownInputs = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_KnownInput;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Name = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Scenario_Name != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Name = cmdletContext.SyntheticCustomerConfiguration_Scenario_Name;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Name != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario.Name = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_Name;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = false;
            }
            Amazon.Connect.Model.ScenarioStopConditions requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions = null;
            
             // populate StopConditions
            var requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditionsIsNull = true;
            requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions = new Amazon.Connect.Model.ScenarioStopConditions();
            System.Int32? requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions_syntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions_syntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn = cmdletContext.SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn.Value;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions_syntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions.MaxTurns = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions_syntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn.Value;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditionsIsNull = false;
            }
             // determine if requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions should be set to null
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditionsIsNull)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions = null;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario.StopConditions = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario_syntheticCustomerConfiguration_Scenario_StopConditions;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull = false;
            }
             // determine if requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario should be set to null
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_ScenarioIsNull)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario = null;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario != null)
            {
                request.SyntheticCustomerConfiguration.Scenario = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Scenario;
                requestSyntheticCustomerConfigurationIsNull = false;
            }
            Amazon.Connect.Model.SyntheticCustomerPersona requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona = null;
            
             // populate Persona
            var requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = true;
            requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona = new Amazon.Connect.Model.SyntheticCustomerPersona();
            Amazon.Connect.PersonaCommunicationStyle requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_CommunicationStyle = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_CommunicationStyle != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_CommunicationStyle = cmdletContext.SyntheticCustomerConfiguration_Persona_CommunicationStyle;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_CommunicationStyle != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.CommunicationStyle = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_CommunicationStyle;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            Amazon.Connect.PersonaCooperativeness requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Cooperativeness = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_Cooperativeness != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Cooperativeness = cmdletContext.SyntheticCustomerConfiguration_Persona_Cooperativeness;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Cooperativeness != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.Cooperativeness = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Cooperativeness;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_DomainKnowledge = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_DomainKnowledge != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_DomainKnowledge = cmdletContext.SyntheticCustomerConfiguration_Persona_DomainKnowledge;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_DomainKnowledge != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.DomainKnowledge = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_DomainKnowledge;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            Amazon.Connect.PersonaEmotionalState requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_EmotionalState = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_EmotionalState != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_EmotionalState = cmdletContext.SyntheticCustomerConfiguration_Persona_EmotionalState;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_EmotionalState != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.EmotionalState = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_EmotionalState;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Language = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_Language != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Language = cmdletContext.SyntheticCustomerConfiguration_Persona_Language;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Language != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.Language = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Language;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Name = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_Name != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Name = cmdletContext.SyntheticCustomerConfiguration_Persona_Name;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Name != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.Name = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Name;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            System.String requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Voice = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_Voice != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Voice = cmdletContext.SyntheticCustomerConfiguration_Persona_Voice;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Voice != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.Voice = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_Voice;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
            Amazon.Connect.PersonaVoiceEngine requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_VoiceEngine = null;
            if (cmdletContext.SyntheticCustomerConfiguration_Persona_VoiceEngine != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_VoiceEngine = cmdletContext.SyntheticCustomerConfiguration_Persona_VoiceEngine;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_VoiceEngine != null)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona.VoiceEngine = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona_syntheticCustomerConfiguration_Persona_VoiceEngine;
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull = false;
            }
             // determine if requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona should be set to null
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_PersonaIsNull)
            {
                requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona = null;
            }
            if (requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona != null)
            {
                request.SyntheticCustomerConfiguration.Persona = requestSyntheticCustomerConfiguration_syntheticCustomerConfiguration_Persona;
                requestSyntheticCustomerConfigurationIsNull = false;
            }
             // determine if request.SyntheticCustomerConfiguration should be set to null
            if (requestSyntheticCustomerConfigurationIsNull)
            {
                request.SyntheticCustomerConfiguration = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.TestCaseId != null)
            {
                request.TestCaseId = cmdletContext.TestCaseId;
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
        
        private Amazon.Connect.Model.CreateTestCaseResponse CallAWSServiceOperation(IAmazonConnect client, Amazon.Connect.Model.CreateTestCaseRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Connect Service", "CreateTestCase");
            try
            {
                return client.CreateTestCaseAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Content { get; set; }
            public System.String Description { get; set; }
            public System.String EntryPoint_ChatEntryPointParameters_FlowId { get; set; }
            public Amazon.Connect.TestCaseEntryPointType EntryPoint_Type { get; set; }
            public System.String EntryPoint_VoiceCallEntryPointParameters_DestinationPhoneNumber { get; set; }
            public System.String EntryPoint_VoiceCallEntryPointParameters_FlowId { get; set; }
            public System.String EntryPoint_VoiceCallEntryPointParameters_SourcePhoneNumber { get; set; }
            public List<System.String> EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode { get; set; }
            public System.String InitializationData { get; set; }
            public System.String InstanceId { get; set; }
            public System.String LastModifiedRegion { get; set; }
            public System.DateTime? LastModifiedTime { get; set; }
            public System.String Name { get; set; }
            public Amazon.Connect.TestCaseStatus Status { get; set; }
            public System.Boolean? SyntheticCustomerConfiguration_Enabled { get; set; }
            public Amazon.Connect.PersonaCommunicationStyle SyntheticCustomerConfiguration_Persona_CommunicationStyle { get; set; }
            public Amazon.Connect.PersonaCooperativeness SyntheticCustomerConfiguration_Persona_Cooperativeness { get; set; }
            public System.String SyntheticCustomerConfiguration_Persona_DomainKnowledge { get; set; }
            public Amazon.Connect.PersonaEmotionalState SyntheticCustomerConfiguration_Persona_EmotionalState { get; set; }
            public System.String SyntheticCustomerConfiguration_Persona_Language { get; set; }
            public System.String SyntheticCustomerConfiguration_Persona_Name { get; set; }
            public System.String SyntheticCustomerConfiguration_Persona_Voice { get; set; }
            public Amazon.Connect.PersonaVoiceEngine SyntheticCustomerConfiguration_Persona_VoiceEngine { get; set; }
            public System.String SyntheticCustomerConfiguration_Scenario_ExpectedOutcome { get; set; }
            public System.String SyntheticCustomerConfiguration_Scenario_Goal { get; set; }
            public System.String SyntheticCustomerConfiguration_Scenario_InitialQuery { get; set; }
            public List<Amazon.Connect.Model.ScenarioKnownInput> SyntheticCustomerConfiguration_Scenario_KnownInput { get; set; }
            public System.String SyntheticCustomerConfiguration_Scenario_Name { get; set; }
            public System.Int32? SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String TestCaseId { get; set; }
            public System.Func<Amazon.Connect.Model.CreateTestCaseResponse, NewCONNTestCaseCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
