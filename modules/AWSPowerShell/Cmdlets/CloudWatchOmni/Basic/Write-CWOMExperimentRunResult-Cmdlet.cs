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
    /// Reports a batch of scored cases for a run. Applies to runs reported from the caller's
    /// code (REPORTED runs). Each call reports up to 25 cases. The first call with a new
    /// runId creates the run and must include the run block. Repeat the call to report more
    /// cases, then call CompleteExperimentRun to end the run. Fails with a ConflictException
    /// (RUN_TERMINAL) for a run that has ended, and (RUN_ID_DELETED) for the runId of a deleted
    /// run. The batch is atomic: an invalid item fails the whole request with a ValidationException
    /// that names the item and field (for example, results[3].caseId), and nothing is written.
    /// A request is at most 1 MB, and each results item at most 256 KB as canonical JSON.
    /// A larger item fails with a ValidationException, and a larger request is rejected before
    /// it reaches the API.
    /// </summary>
    [Cmdlet("Write", "CWOMExperimentRunResult", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse")]
    [AWSCmdlet("Calls the CloudWatch Omni PutExperimentRunResults API operation.", Operation = new[] {"PutExperimentRunResults"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse object containing multiple properties."
    )]
    public partial class WriteCWOMExperimentRunResultCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Run_Dataset_CaseCount
        /// <summary>
        /// <para>
        /// The number of cases the run will report. Cases
        /// that are never reported count as not run. Output only for hosted runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Run_Dataset_CaseCount { get; set; }
        #endregion
        
        #region Parameter Run_Rule_CaseCriterion
        /// <summary>
        /// <para>
        /// The conditions each case must meet to pass,
        /// up to 20. May be empty when the rule gates only on run-level metrics.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Run_Rule_CaseCriteria")]
        public Amazon.CloudWatchOmni.Model.CaseCriterion[] Run_Rule_CaseCriterion { get; set; }
        #endregion
        
        #region Parameter Run_Dataset_ContentHash
        /// <summary>
        /// <para>
        /// A SHA-256 hash of the dataset's content, in
        /// the form sha256:&lt;64 hex digits&gt;. Output only for hosted runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Dataset_ContentHash { get; set; }
        #endregion
        
        #region Parameter Run_Rule_ContentHash
        /// <summary>
        /// <para>
        /// A SHA-256 hash of the rule's caseCriteria
        /// and gates, in the form sha256:&lt;64 hex digits&gt;. Output only; ignored on input. Member
        /// order and explicit default values do not affect the hash; list order does.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Rule_ContentHash { get; set; }
        #endregion
        
        #region Parameter Run_Description
        /// <summary>
        /// <para>
        /// A description of what the run is for, up to
        /// 1024 characters with no control characters. Later calls must repeat it exactly or
        /// omit the run block (RUN_DEFINITION_MISMATCH).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Description { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_Custom_Endpoint
        /// <summary>
        /// <para>
        /// A free-form description of where or how the custom
        /// target was invoked, for example a URL or a prompt name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_Custom_Endpoint { get; set; }
        #endregion
        
        #region Parameter Run_Target_Custom_Endpoint
        /// <summary>
        /// <para>
        /// A free-form description of where or how the custom
        /// target was invoked, for example a URL or a prompt name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_Custom_Endpoint { get; set; }
        #endregion
        
        #region Parameter Run_Control_LatestPassed_EndpointArn
        /// <summary>
        /// <para>
        /// The ARN of an endpoint of the experiment's
        /// AgentCore runtime. Selects only runs whose target is this endpoint (TARGET_MISMATCH
        /// otherwise).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_LatestPassed_EndpointArn { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_AgentCoreRuntime_EndpointArn
        /// <summary>
        /// <para>
        /// The ARN of the runtime endpoint. Must belong
        /// to the experiment's runtimeArn.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_AgentCoreRuntime_EndpointArn { get; set; }
        #endregion
        
        #region Parameter Run_Target_AgentCoreRuntime_EndpointArn
        /// <summary>
        /// <para>
        /// The ARN of the runtime endpoint. Must belong
        /// to the experiment's runtimeArn.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_AgentCoreRuntime_EndpointArn { get; set; }
        #endregion
        
        #region Parameter Run_Evaluator
        /// <summary>
        /// <para>
        /// The evaluators the run is scored with, from
        /// 1 to 20. Required on the creating call. The rule and every reported case can name
        /// only these evaluators. Later calls must repeat it exactly or omit the run block (RUN_DEFINITION_MISMATCH).
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Run_Evaluators")]
        public Amazon.CloudWatchOmni.Model.ExperimentEvaluator[] Run_Evaluator { get; set; }
        #endregion
        
        #region Parameter ExperimentId
        /// <summary>
        /// <para>
        /// The ID of the experiment the run belongs
        /// to.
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
        public System.String ExperimentId { get; set; }
        #endregion
        
        #region Parameter Run_Producer_ExternalId
        /// <summary>
        /// <para>
        /// The ID of the job in the producing system,
        /// such as a CI run ID.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Producer_ExternalId { get; set; }
        #endregion
        
        #region Parameter Run_Rule_Gate
        /// <summary>
        /// <para>
        /// The run-level checks the run must meet to pass,
        /// from 1 to 20.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Run_Rule_Gates")]
        public Amazon.CloudWatchOmni.Model.RunGate[] Run_Rule_Gate { get; set; }
        #endregion
        
        #region Parameter Run_Dataset_Id
        /// <summary>
        /// <para>
        /// The ID of the dataset, from 1 to 256 characters. Required
        /// for AGENTCORE datasets. FILE and OTHER datasets require an id or a name (DATASET_ID_REQUIRED).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Dataset_Id { get; set; }
        #endregion
        
        #region Parameter Run_Producer_Kind
        /// <summary>
        /// <para>
        /// The kind of producer.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.ProducerKind")]
        public Amazon.CloudWatchOmni.ProducerKind Run_Producer_Kind { get; set; }
        #endregion
        
        #region Parameter Run_Metadata
        /// <summary>
        /// <para>
        /// Key-value facts about what the run tested, beyond
        /// the target and dataset versions.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable Run_Metadata { get; set; }
        #endregion
        
        #region Parameter Run_Dataset_Name
        /// <summary>
        /// <para>
        /// The name of the dataset, from 1 to 256 characters.
        /// FILE and OTHER datasets require an id or a name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Dataset_Name { get; set; }
        #endregion
        
        #region Parameter Run_Producer_Name
        /// <summary>
        /// <para>
        /// The name of the producer, from 1 to 128 characters.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Producer_Name { get; set; }
        #endregion
        
        #region Parameter Run_Rule_Name
        /// <summary>
        /// <para>
        /// The name of the rule, from 1 to 256 characters.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Rule_Name { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_AgentCoreRuntime_RequestTemplate
        /// <summary>
        /// <para>
        /// The request sent to the agent for each
        /// turn, in the AgentCore datasetExecutionConfig format: a JSON object containing exactly
        /// one {{turn.input}} as a complete string value. The AgentCore default is {"prompt":"{{turn.input}}"}.
        /// An invalid template fails with a ValidationException.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_AgentCoreRuntime_RequestTemplate { get; set; }
        #endregion
        
        #region Parameter Run_Target_AgentCoreRuntime_RequestTemplate
        /// <summary>
        /// <para>
        /// The request sent to the agent for each
        /// turn, in the AgentCore datasetExecutionConfig format: a JSON object containing exactly
        /// one {{turn.input}} as a complete string value. The AgentCore default is {"prompt":"{{turn.input}}"}.
        /// An invalid template fails with a ValidationException.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_AgentCoreRuntime_RequestTemplate { get; set; }
        #endregion
        
        #region Parameter Result
        /// <summary>
        /// <para>
        /// The cases to report: up to 25 distinct cases,
        /// written atomically so that all are accepted or none are. Each item is at most 256
        /// KB as canonical JSON.
        /// <para />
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
        [Alias("Results")]
        public Amazon.CloudWatchOmni.Model.ExperimentCaseResult[] Result { get; set; }
        #endregion
        
        #region Parameter Run_Control_RunId
        /// <summary>
        /// <para>
        /// The ID of an earlier run of this experiment. The
        /// run must be COMPLETED, must not be a CONTROL run, and must match this run: the same
        /// dataset at the same dataset version (a run with no version matches only a run with
        /// no version), and the same set of evaluator IDs, in any order. Fails with CONTROL_RUN_INVALID
        /// otherwise, naming what differs: the dataset version expected and found, or the evaluators
        /// the control is missing or has in extra.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_RunId { get; set; }
        #endregion
        
        #region Parameter RunId
        /// <summary>
        /// <para>
        /// The ID of the run, chosen by the caller. A runId
        /// that is new to the experiment creates a run. A call that fails validation does not
        /// create the run.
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
        public System.String RunId { get; set; }
        #endregion
        
        #region Parameter Run_Dataset_Source
        /// <summary>
        /// <para>
        /// Where the dataset comes from.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.DatasetSourceType")]
        public Amazon.CloudWatchOmni.DatasetSourceType Run_Dataset_Source { get; set; }
        #endregion
        
        #region Parameter Run_Rule_Source
        /// <summary>
        /// <para>
        /// The origin of the rule. Informational only; it
        /// does not change how the rule is applied.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.RuleSource")]
        public Amazon.CloudWatchOmni.RuleSource Run_Rule_Source { get; set; }
        #endregion
        
        #region Parameter Run_StartedAt
        /// <summary>
        /// <para>
        /// The time when the producer started the run,
        /// if it began before the first PutExperimentRunResults call.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? Run_StartedAt { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_HttpsEndpoint_Url
        /// <summary>
        /// <para>
        /// The URL of the service that the run tests. Userinfo
        /// and the query string are removed when it is stored.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_HttpsEndpoint_Url { get; set; }
        #endregion
        
        #region Parameter Run_Target_HttpsEndpoint_Url
        /// <summary>
        /// <para>
        /// The URL of the service that the run tests. Userinfo
        /// and the query string are removed when it is stored.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_HttpsEndpoint_Url { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_AgentCoreRuntime_Version
        /// <summary>
        /// <para>
        /// The runtime version the endpoint pointed to. For
        /// hosted runs, output only and resolved when the run starts. Optional for reported runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_AgentCoreRuntime_Version { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_Custom_Version
        /// <summary>
        /// <para>
        /// A label for the version that was tried, for example
        /// "sonnet-5.5 + prompt-v3".
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_Custom_Version { get; set; }
        #endregion
        
        #region Parameter Run_Control_Target_HttpsEndpoint_Version
        /// <summary>
        /// <para>
        /// The build or release deployed at url.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Control_Target_HttpsEndpoint_Version { get; set; }
        #endregion
        
        #region Parameter Run_Dataset_Version
        /// <summary>
        /// <para>
        /// The version of the dataset. For AGENTCORE datasets,
        /// a published version number. Required for hosted runs (FIELD_REQUIRED without it),
        /// and DRAFT is rejected. Optional and informational for reported runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Dataset_Version { get; set; }
        #endregion
        
        #region Parameter Run_Producer_Version
        /// <summary>
        /// <para>
        /// The version of the producer, from 1 to 64 characters.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Producer_Version { get; set; }
        #endregion
        
        #region Parameter Run_Target_AgentCoreRuntime_Version
        /// <summary>
        /// <para>
        /// The runtime version the endpoint pointed to. For
        /// hosted runs, output only and resolved when the run starts. Optional for reported runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_AgentCoreRuntime_Version { get; set; }
        #endregion
        
        #region Parameter Run_Target_Custom_Version
        /// <summary>
        /// <para>
        /// A label for the version that was tried, for example
        /// "sonnet-5.5 + prompt-v3".
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_Custom_Version { get; set; }
        #endregion
        
        #region Parameter Run_Target_HttpsEndpoint_Version
        /// <summary>
        /// <para>
        /// The build or release deployed at url.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Run_Target_HttpsEndpoint_Version { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// Idempotency token for safe retries. Repeated
        /// requests with the same token and identical input return the recorded response. A call
        /// that fails validation frees the token, so the corrected batch can be resent with the
        /// same token.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse will result in that property being returned.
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
                nameof(this.ExperimentId),
                nameof(this.RunId)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-CWOMExperimentRunResult (PutExperimentRunResults)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse, WriteCWOMExperimentRunResultCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.ExperimentId = this.ExperimentId;
            #if MODULAR
            if (this.ExperimentId == null && ParameterWasBound(nameof(this.ExperimentId)))
            {
                WriteWarning("You are passing $null as a value for parameter ExperimentId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Result != null)
            {
                context.Result = new List<Amazon.CloudWatchOmni.Model.ExperimentCaseResult>(this.Result);
            }
            #if MODULAR
            if (this.Result == null && ParameterWasBound(nameof(this.Result)))
            {
                WriteWarning("You are passing $null as a value for parameter Result which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Run_Control_LatestPassed_EndpointArn = this.Run_Control_LatestPassed_EndpointArn;
            context.Run_Control_RunId = this.Run_Control_RunId;
            context.Run_Control_Target_AgentCoreRuntime_EndpointArn = this.Run_Control_Target_AgentCoreRuntime_EndpointArn;
            context.Run_Control_Target_AgentCoreRuntime_RequestTemplate = this.Run_Control_Target_AgentCoreRuntime_RequestTemplate;
            context.Run_Control_Target_AgentCoreRuntime_Version = this.Run_Control_Target_AgentCoreRuntime_Version;
            context.Run_Control_Target_Custom_Endpoint = this.Run_Control_Target_Custom_Endpoint;
            context.Run_Control_Target_Custom_Version = this.Run_Control_Target_Custom_Version;
            context.Run_Control_Target_HttpsEndpoint_Url = this.Run_Control_Target_HttpsEndpoint_Url;
            context.Run_Control_Target_HttpsEndpoint_Version = this.Run_Control_Target_HttpsEndpoint_Version;
            context.Run_Dataset_CaseCount = this.Run_Dataset_CaseCount;
            context.Run_Dataset_ContentHash = this.Run_Dataset_ContentHash;
            context.Run_Dataset_Id = this.Run_Dataset_Id;
            context.Run_Dataset_Name = this.Run_Dataset_Name;
            context.Run_Dataset_Source = this.Run_Dataset_Source;
            context.Run_Dataset_Version = this.Run_Dataset_Version;
            context.Run_Description = this.Run_Description;
            if (this.Run_Evaluator != null)
            {
                context.Run_Evaluator = new List<Amazon.CloudWatchOmni.Model.ExperimentEvaluator>(this.Run_Evaluator);
            }
            if (this.Run_Metadata != null)
            {
                context.Run_Metadata = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Run_Metadata.Keys)
                {
                    context.Run_Metadata.Add((String)hashKey, (System.String)(this.Run_Metadata[hashKey]));
                }
            }
            context.Run_Producer_ExternalId = this.Run_Producer_ExternalId;
            context.Run_Producer_Kind = this.Run_Producer_Kind;
            context.Run_Producer_Name = this.Run_Producer_Name;
            context.Run_Producer_Version = this.Run_Producer_Version;
            if (this.Run_Rule_CaseCriterion != null)
            {
                context.Run_Rule_CaseCriterion = new List<Amazon.CloudWatchOmni.Model.CaseCriterion>(this.Run_Rule_CaseCriterion);
            }
            context.Run_Rule_ContentHash = this.Run_Rule_ContentHash;
            if (this.Run_Rule_Gate != null)
            {
                context.Run_Rule_Gate = new List<Amazon.CloudWatchOmni.Model.RunGate>(this.Run_Rule_Gate);
            }
            context.Run_Rule_Name = this.Run_Rule_Name;
            context.Run_Rule_Source = this.Run_Rule_Source;
            context.Run_StartedAt = this.Run_StartedAt;
            context.Run_Target_AgentCoreRuntime_EndpointArn = this.Run_Target_AgentCoreRuntime_EndpointArn;
            context.Run_Target_AgentCoreRuntime_RequestTemplate = this.Run_Target_AgentCoreRuntime_RequestTemplate;
            context.Run_Target_AgentCoreRuntime_Version = this.Run_Target_AgentCoreRuntime_Version;
            context.Run_Target_Custom_Endpoint = this.Run_Target_Custom_Endpoint;
            context.Run_Target_Custom_Version = this.Run_Target_Custom_Version;
            context.Run_Target_HttpsEndpoint_Url = this.Run_Target_HttpsEndpoint_Url;
            context.Run_Target_HttpsEndpoint_Version = this.Run_Target_HttpsEndpoint_Version;
            context.RunId = this.RunId;
            #if MODULAR
            if (this.RunId == null && ParameterWasBound(nameof(this.RunId)))
            {
                WriteWarning("You are passing $null as a value for parameter RunId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            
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
            var request = new Amazon.CloudWatchOmni.Model.PutExperimentRunResultsRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.ExperimentId != null)
            {
                request.ExperimentId = cmdletContext.ExperimentId;
            }
            if (cmdletContext.Result != null)
            {
                request.Results = cmdletContext.Result;
            }
            
             // populate Run
            var requestRunIsNull = true;
            request.Run = new Amazon.CloudWatchOmni.Model.ReportedRunInfo();
            System.String requestRun_run_Description = null;
            if (cmdletContext.Run_Description != null)
            {
                requestRun_run_Description = cmdletContext.Run_Description;
            }
            if (requestRun_run_Description != null)
            {
                request.Run.Description = requestRun_run_Description;
                requestRunIsNull = false;
            }
            List<Amazon.CloudWatchOmni.Model.ExperimentEvaluator> requestRun_run_Evaluator = null;
            if (cmdletContext.Run_Evaluator != null)
            {
                requestRun_run_Evaluator = cmdletContext.Run_Evaluator;
            }
            if (requestRun_run_Evaluator != null)
            {
                request.Run.Evaluators = requestRun_run_Evaluator;
                requestRunIsNull = false;
            }
            Dictionary<System.String, System.String> requestRun_run_Metadata = null;
            if (cmdletContext.Run_Metadata != null)
            {
                requestRun_run_Metadata = cmdletContext.Run_Metadata;
            }
            if (requestRun_run_Metadata != null)
            {
                request.Run.Metadata = requestRun_run_Metadata;
                requestRunIsNull = false;
            }
            System.DateTime? requestRun_run_StartedAt = null;
            if (cmdletContext.Run_StartedAt != null)
            {
                requestRun_run_StartedAt = cmdletContext.Run_StartedAt.Value;
            }
            if (requestRun_run_StartedAt != null)
            {
                request.Run.StartedAt = requestRun_run_StartedAt.Value;
                requestRunIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.ControlSource requestRun_run_Control = null;
            
             // populate Control
            var requestRun_run_ControlIsNull = true;
            requestRun_run_Control = new Amazon.CloudWatchOmni.Model.ControlSource();
            System.String requestRun_run_Control_run_Control_RunId = null;
            if (cmdletContext.Run_Control_RunId != null)
            {
                requestRun_run_Control_run_Control_RunId = cmdletContext.Run_Control_RunId;
            }
            if (requestRun_run_Control_run_Control_RunId != null)
            {
                requestRun_run_Control.RunId = requestRun_run_Control_run_Control_RunId;
                requestRun_run_ControlIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.LatestPassedFilter requestRun_run_Control_run_Control_LatestPassed = null;
            
             // populate LatestPassed
            var requestRun_run_Control_run_Control_LatestPassedIsNull = true;
            requestRun_run_Control_run_Control_LatestPassed = new Amazon.CloudWatchOmni.Model.LatestPassedFilter();
            System.String requestRun_run_Control_run_Control_LatestPassed_run_Control_LatestPassed_EndpointArn = null;
            if (cmdletContext.Run_Control_LatestPassed_EndpointArn != null)
            {
                requestRun_run_Control_run_Control_LatestPassed_run_Control_LatestPassed_EndpointArn = cmdletContext.Run_Control_LatestPassed_EndpointArn;
            }
            if (requestRun_run_Control_run_Control_LatestPassed_run_Control_LatestPassed_EndpointArn != null)
            {
                requestRun_run_Control_run_Control_LatestPassed.EndpointArn = requestRun_run_Control_run_Control_LatestPassed_run_Control_LatestPassed_EndpointArn;
                requestRun_run_Control_run_Control_LatestPassedIsNull = false;
            }
             // determine if requestRun_run_Control_run_Control_LatestPassed should be set to null
            if (requestRun_run_Control_run_Control_LatestPassedIsNull)
            {
                requestRun_run_Control_run_Control_LatestPassed = null;
            }
            if (requestRun_run_Control_run_Control_LatestPassed != null)
            {
                requestRun_run_Control.LatestPassed = requestRun_run_Control_run_Control_LatestPassed;
                requestRun_run_ControlIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.TargetConfig requestRun_run_Control_run_Control_Target = null;
            
             // populate Target
            var requestRun_run_Control_run_Control_TargetIsNull = true;
            requestRun_run_Control_run_Control_Target = new Amazon.CloudWatchOmni.Model.TargetConfig();
            Amazon.CloudWatchOmni.Model.CustomTarget requestRun_run_Control_run_Control_Target_run_Control_Target_Custom = null;
            
             // populate Custom
            var requestRun_run_Control_run_Control_Target_run_Control_Target_CustomIsNull = true;
            requestRun_run_Control_run_Control_Target_run_Control_Target_Custom = new Amazon.CloudWatchOmni.Model.CustomTarget();
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Endpoint = null;
            if (cmdletContext.Run_Control_Target_Custom_Endpoint != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Endpoint = cmdletContext.Run_Control_Target_Custom_Endpoint;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Endpoint != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_Custom.Endpoint = requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Endpoint;
                requestRun_run_Control_run_Control_Target_run_Control_Target_CustomIsNull = false;
            }
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Version = null;
            if (cmdletContext.Run_Control_Target_Custom_Version != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Version = cmdletContext.Run_Control_Target_Custom_Version;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Version != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_Custom.Version = requestRun_run_Control_run_Control_Target_run_Control_Target_Custom_run_Control_Target_Custom_Version;
                requestRun_run_Control_run_Control_Target_run_Control_Target_CustomIsNull = false;
            }
             // determine if requestRun_run_Control_run_Control_Target_run_Control_Target_Custom should be set to null
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_CustomIsNull)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_Custom = null;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_Custom != null)
            {
                requestRun_run_Control_run_Control_Target.Custom = requestRun_run_Control_run_Control_Target_run_Control_Target_Custom;
                requestRun_run_Control_run_Control_TargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.HttpsEndpointTarget requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint = null;
            
             // populate HttpsEndpoint
            var requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpointIsNull = true;
            requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint = new Amazon.CloudWatchOmni.Model.HttpsEndpointTarget();
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Url = null;
            if (cmdletContext.Run_Control_Target_HttpsEndpoint_Url != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Url = cmdletContext.Run_Control_Target_HttpsEndpoint_Url;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Url != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint.Url = requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Url;
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpointIsNull = false;
            }
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Version = null;
            if (cmdletContext.Run_Control_Target_HttpsEndpoint_Version != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Version = cmdletContext.Run_Control_Target_HttpsEndpoint_Version;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Version != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint.Version = requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint_run_Control_Target_HttpsEndpoint_Version;
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpointIsNull = false;
            }
             // determine if requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint should be set to null
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpointIsNull)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint = null;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint != null)
            {
                requestRun_run_Control_run_Control_Target.HttpsEndpoint = requestRun_run_Control_run_Control_Target_run_Control_Target_HttpsEndpoint;
                requestRun_run_Control_run_Control_TargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime = null;
            
             // populate AgentCoreRuntime
            var requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntimeIsNull = true;
            requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime = new Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget();
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_EndpointArn = null;
            if (cmdletContext.Run_Control_Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_EndpointArn = cmdletContext.Run_Control_Target_AgentCoreRuntime_EndpointArn;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime.EndpointArn = requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_EndpointArn;
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_RequestTemplate = null;
            if (cmdletContext.Run_Control_Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_RequestTemplate = cmdletContext.Run_Control_Target_AgentCoreRuntime_RequestTemplate;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime.RequestTemplate = requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_RequestTemplate;
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_Version = null;
            if (cmdletContext.Run_Control_Target_AgentCoreRuntime_Version != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_Version = cmdletContext.Run_Control_Target_AgentCoreRuntime_Version;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_Version != null)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime.Version = requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime_run_Control_Target_AgentCoreRuntime_Version;
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntimeIsNull = false;
            }
             // determine if requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime should be set to null
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntimeIsNull)
            {
                requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime = null;
            }
            if (requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime != null)
            {
                requestRun_run_Control_run_Control_Target.AgentCoreRuntime = requestRun_run_Control_run_Control_Target_run_Control_Target_AgentCoreRuntime;
                requestRun_run_Control_run_Control_TargetIsNull = false;
            }
             // determine if requestRun_run_Control_run_Control_Target should be set to null
            if (requestRun_run_Control_run_Control_TargetIsNull)
            {
                requestRun_run_Control_run_Control_Target = null;
            }
            if (requestRun_run_Control_run_Control_Target != null)
            {
                requestRun_run_Control.Target = requestRun_run_Control_run_Control_Target;
                requestRun_run_ControlIsNull = false;
            }
             // determine if requestRun_run_Control should be set to null
            if (requestRun_run_ControlIsNull)
            {
                requestRun_run_Control = null;
            }
            if (requestRun_run_Control != null)
            {
                request.Run.Control = requestRun_run_Control;
                requestRunIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.TargetConfig requestRun_run_Target = null;
            
             // populate Target
            var requestRun_run_TargetIsNull = true;
            requestRun_run_Target = new Amazon.CloudWatchOmni.Model.TargetConfig();
            Amazon.CloudWatchOmni.Model.CustomTarget requestRun_run_Target_run_Target_Custom = null;
            
             // populate Custom
            var requestRun_run_Target_run_Target_CustomIsNull = true;
            requestRun_run_Target_run_Target_Custom = new Amazon.CloudWatchOmni.Model.CustomTarget();
            System.String requestRun_run_Target_run_Target_Custom_run_Target_Custom_Endpoint = null;
            if (cmdletContext.Run_Target_Custom_Endpoint != null)
            {
                requestRun_run_Target_run_Target_Custom_run_Target_Custom_Endpoint = cmdletContext.Run_Target_Custom_Endpoint;
            }
            if (requestRun_run_Target_run_Target_Custom_run_Target_Custom_Endpoint != null)
            {
                requestRun_run_Target_run_Target_Custom.Endpoint = requestRun_run_Target_run_Target_Custom_run_Target_Custom_Endpoint;
                requestRun_run_Target_run_Target_CustomIsNull = false;
            }
            System.String requestRun_run_Target_run_Target_Custom_run_Target_Custom_Version = null;
            if (cmdletContext.Run_Target_Custom_Version != null)
            {
                requestRun_run_Target_run_Target_Custom_run_Target_Custom_Version = cmdletContext.Run_Target_Custom_Version;
            }
            if (requestRun_run_Target_run_Target_Custom_run_Target_Custom_Version != null)
            {
                requestRun_run_Target_run_Target_Custom.Version = requestRun_run_Target_run_Target_Custom_run_Target_Custom_Version;
                requestRun_run_Target_run_Target_CustomIsNull = false;
            }
             // determine if requestRun_run_Target_run_Target_Custom should be set to null
            if (requestRun_run_Target_run_Target_CustomIsNull)
            {
                requestRun_run_Target_run_Target_Custom = null;
            }
            if (requestRun_run_Target_run_Target_Custom != null)
            {
                requestRun_run_Target.Custom = requestRun_run_Target_run_Target_Custom;
                requestRun_run_TargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.HttpsEndpointTarget requestRun_run_Target_run_Target_HttpsEndpoint = null;
            
             // populate HttpsEndpoint
            var requestRun_run_Target_run_Target_HttpsEndpointIsNull = true;
            requestRun_run_Target_run_Target_HttpsEndpoint = new Amazon.CloudWatchOmni.Model.HttpsEndpointTarget();
            System.String requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Url = null;
            if (cmdletContext.Run_Target_HttpsEndpoint_Url != null)
            {
                requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Url = cmdletContext.Run_Target_HttpsEndpoint_Url;
            }
            if (requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Url != null)
            {
                requestRun_run_Target_run_Target_HttpsEndpoint.Url = requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Url;
                requestRun_run_Target_run_Target_HttpsEndpointIsNull = false;
            }
            System.String requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Version = null;
            if (cmdletContext.Run_Target_HttpsEndpoint_Version != null)
            {
                requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Version = cmdletContext.Run_Target_HttpsEndpoint_Version;
            }
            if (requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Version != null)
            {
                requestRun_run_Target_run_Target_HttpsEndpoint.Version = requestRun_run_Target_run_Target_HttpsEndpoint_run_Target_HttpsEndpoint_Version;
                requestRun_run_Target_run_Target_HttpsEndpointIsNull = false;
            }
             // determine if requestRun_run_Target_run_Target_HttpsEndpoint should be set to null
            if (requestRun_run_Target_run_Target_HttpsEndpointIsNull)
            {
                requestRun_run_Target_run_Target_HttpsEndpoint = null;
            }
            if (requestRun_run_Target_run_Target_HttpsEndpoint != null)
            {
                requestRun_run_Target.HttpsEndpoint = requestRun_run_Target_run_Target_HttpsEndpoint;
                requestRun_run_TargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget requestRun_run_Target_run_Target_AgentCoreRuntime = null;
            
             // populate AgentCoreRuntime
            var requestRun_run_Target_run_Target_AgentCoreRuntimeIsNull = true;
            requestRun_run_Target_run_Target_AgentCoreRuntime = new Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget();
            System.String requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_EndpointArn = null;
            if (cmdletContext.Run_Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_EndpointArn = cmdletContext.Run_Target_AgentCoreRuntime_EndpointArn;
            }
            if (requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime.EndpointArn = requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_EndpointArn;
                requestRun_run_Target_run_Target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_RequestTemplate = null;
            if (cmdletContext.Run_Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_RequestTemplate = cmdletContext.Run_Target_AgentCoreRuntime_RequestTemplate;
            }
            if (requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime.RequestTemplate = requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_RequestTemplate;
                requestRun_run_Target_run_Target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_Version = null;
            if (cmdletContext.Run_Target_AgentCoreRuntime_Version != null)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_Version = cmdletContext.Run_Target_AgentCoreRuntime_Version;
            }
            if (requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_Version != null)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime.Version = requestRun_run_Target_run_Target_AgentCoreRuntime_run_Target_AgentCoreRuntime_Version;
                requestRun_run_Target_run_Target_AgentCoreRuntimeIsNull = false;
            }
             // determine if requestRun_run_Target_run_Target_AgentCoreRuntime should be set to null
            if (requestRun_run_Target_run_Target_AgentCoreRuntimeIsNull)
            {
                requestRun_run_Target_run_Target_AgentCoreRuntime = null;
            }
            if (requestRun_run_Target_run_Target_AgentCoreRuntime != null)
            {
                requestRun_run_Target.AgentCoreRuntime = requestRun_run_Target_run_Target_AgentCoreRuntime;
                requestRun_run_TargetIsNull = false;
            }
             // determine if requestRun_run_Target should be set to null
            if (requestRun_run_TargetIsNull)
            {
                requestRun_run_Target = null;
            }
            if (requestRun_run_Target != null)
            {
                request.Run.Target = requestRun_run_Target;
                requestRunIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.ExperimentProducer requestRun_run_Producer = null;
            
             // populate Producer
            var requestRun_run_ProducerIsNull = true;
            requestRun_run_Producer = new Amazon.CloudWatchOmni.Model.ExperimentProducer();
            System.String requestRun_run_Producer_run_Producer_ExternalId = null;
            if (cmdletContext.Run_Producer_ExternalId != null)
            {
                requestRun_run_Producer_run_Producer_ExternalId = cmdletContext.Run_Producer_ExternalId;
            }
            if (requestRun_run_Producer_run_Producer_ExternalId != null)
            {
                requestRun_run_Producer.ExternalId = requestRun_run_Producer_run_Producer_ExternalId;
                requestRun_run_ProducerIsNull = false;
            }
            Amazon.CloudWatchOmni.ProducerKind requestRun_run_Producer_run_Producer_Kind = null;
            if (cmdletContext.Run_Producer_Kind != null)
            {
                requestRun_run_Producer_run_Producer_Kind = cmdletContext.Run_Producer_Kind;
            }
            if (requestRun_run_Producer_run_Producer_Kind != null)
            {
                requestRun_run_Producer.Kind = requestRun_run_Producer_run_Producer_Kind;
                requestRun_run_ProducerIsNull = false;
            }
            System.String requestRun_run_Producer_run_Producer_Name = null;
            if (cmdletContext.Run_Producer_Name != null)
            {
                requestRun_run_Producer_run_Producer_Name = cmdletContext.Run_Producer_Name;
            }
            if (requestRun_run_Producer_run_Producer_Name != null)
            {
                requestRun_run_Producer.Name = requestRun_run_Producer_run_Producer_Name;
                requestRun_run_ProducerIsNull = false;
            }
            System.String requestRun_run_Producer_run_Producer_Version = null;
            if (cmdletContext.Run_Producer_Version != null)
            {
                requestRun_run_Producer_run_Producer_Version = cmdletContext.Run_Producer_Version;
            }
            if (requestRun_run_Producer_run_Producer_Version != null)
            {
                requestRun_run_Producer.Version = requestRun_run_Producer_run_Producer_Version;
                requestRun_run_ProducerIsNull = false;
            }
             // determine if requestRun_run_Producer should be set to null
            if (requestRun_run_ProducerIsNull)
            {
                requestRun_run_Producer = null;
            }
            if (requestRun_run_Producer != null)
            {
                request.Run.Producer = requestRun_run_Producer;
                requestRunIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.ExperimentRule requestRun_run_Rule = null;
            
             // populate Rule
            var requestRun_run_RuleIsNull = true;
            requestRun_run_Rule = new Amazon.CloudWatchOmni.Model.ExperimentRule();
            List<Amazon.CloudWatchOmni.Model.CaseCriterion> requestRun_run_Rule_run_Rule_CaseCriterion = null;
            if (cmdletContext.Run_Rule_CaseCriterion != null)
            {
                requestRun_run_Rule_run_Rule_CaseCriterion = cmdletContext.Run_Rule_CaseCriterion;
            }
            if (requestRun_run_Rule_run_Rule_CaseCriterion != null)
            {
                requestRun_run_Rule.CaseCriteria = requestRun_run_Rule_run_Rule_CaseCriterion;
                requestRun_run_RuleIsNull = false;
            }
            System.String requestRun_run_Rule_run_Rule_ContentHash = null;
            if (cmdletContext.Run_Rule_ContentHash != null)
            {
                requestRun_run_Rule_run_Rule_ContentHash = cmdletContext.Run_Rule_ContentHash;
            }
            if (requestRun_run_Rule_run_Rule_ContentHash != null)
            {
                requestRun_run_Rule.ContentHash = requestRun_run_Rule_run_Rule_ContentHash;
                requestRun_run_RuleIsNull = false;
            }
            List<Amazon.CloudWatchOmni.Model.RunGate> requestRun_run_Rule_run_Rule_Gate = null;
            if (cmdletContext.Run_Rule_Gate != null)
            {
                requestRun_run_Rule_run_Rule_Gate = cmdletContext.Run_Rule_Gate;
            }
            if (requestRun_run_Rule_run_Rule_Gate != null)
            {
                requestRun_run_Rule.Gates = requestRun_run_Rule_run_Rule_Gate;
                requestRun_run_RuleIsNull = false;
            }
            System.String requestRun_run_Rule_run_Rule_Name = null;
            if (cmdletContext.Run_Rule_Name != null)
            {
                requestRun_run_Rule_run_Rule_Name = cmdletContext.Run_Rule_Name;
            }
            if (requestRun_run_Rule_run_Rule_Name != null)
            {
                requestRun_run_Rule.Name = requestRun_run_Rule_run_Rule_Name;
                requestRun_run_RuleIsNull = false;
            }
            Amazon.CloudWatchOmni.RuleSource requestRun_run_Rule_run_Rule_Source = null;
            if (cmdletContext.Run_Rule_Source != null)
            {
                requestRun_run_Rule_run_Rule_Source = cmdletContext.Run_Rule_Source;
            }
            if (requestRun_run_Rule_run_Rule_Source != null)
            {
                requestRun_run_Rule.Source = requestRun_run_Rule_run_Rule_Source;
                requestRun_run_RuleIsNull = false;
            }
             // determine if requestRun_run_Rule should be set to null
            if (requestRun_run_RuleIsNull)
            {
                requestRun_run_Rule = null;
            }
            if (requestRun_run_Rule != null)
            {
                request.Run.Rule = requestRun_run_Rule;
                requestRunIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.ExperimentRunDataset requestRun_run_Dataset = null;
            
             // populate Dataset
            var requestRun_run_DatasetIsNull = true;
            requestRun_run_Dataset = new Amazon.CloudWatchOmni.Model.ExperimentRunDataset();
            System.Int32? requestRun_run_Dataset_run_Dataset_CaseCount = null;
            if (cmdletContext.Run_Dataset_CaseCount != null)
            {
                requestRun_run_Dataset_run_Dataset_CaseCount = cmdletContext.Run_Dataset_CaseCount.Value;
            }
            if (requestRun_run_Dataset_run_Dataset_CaseCount != null)
            {
                requestRun_run_Dataset.CaseCount = requestRun_run_Dataset_run_Dataset_CaseCount.Value;
                requestRun_run_DatasetIsNull = false;
            }
            System.String requestRun_run_Dataset_run_Dataset_ContentHash = null;
            if (cmdletContext.Run_Dataset_ContentHash != null)
            {
                requestRun_run_Dataset_run_Dataset_ContentHash = cmdletContext.Run_Dataset_ContentHash;
            }
            if (requestRun_run_Dataset_run_Dataset_ContentHash != null)
            {
                requestRun_run_Dataset.ContentHash = requestRun_run_Dataset_run_Dataset_ContentHash;
                requestRun_run_DatasetIsNull = false;
            }
            System.String requestRun_run_Dataset_run_Dataset_Id = null;
            if (cmdletContext.Run_Dataset_Id != null)
            {
                requestRun_run_Dataset_run_Dataset_Id = cmdletContext.Run_Dataset_Id;
            }
            if (requestRun_run_Dataset_run_Dataset_Id != null)
            {
                requestRun_run_Dataset.Id = requestRun_run_Dataset_run_Dataset_Id;
                requestRun_run_DatasetIsNull = false;
            }
            System.String requestRun_run_Dataset_run_Dataset_Name = null;
            if (cmdletContext.Run_Dataset_Name != null)
            {
                requestRun_run_Dataset_run_Dataset_Name = cmdletContext.Run_Dataset_Name;
            }
            if (requestRun_run_Dataset_run_Dataset_Name != null)
            {
                requestRun_run_Dataset.Name = requestRun_run_Dataset_run_Dataset_Name;
                requestRun_run_DatasetIsNull = false;
            }
            Amazon.CloudWatchOmni.DatasetSourceType requestRun_run_Dataset_run_Dataset_Source = null;
            if (cmdletContext.Run_Dataset_Source != null)
            {
                requestRun_run_Dataset_run_Dataset_Source = cmdletContext.Run_Dataset_Source;
            }
            if (requestRun_run_Dataset_run_Dataset_Source != null)
            {
                requestRun_run_Dataset.Source = requestRun_run_Dataset_run_Dataset_Source;
                requestRun_run_DatasetIsNull = false;
            }
            System.String requestRun_run_Dataset_run_Dataset_Version = null;
            if (cmdletContext.Run_Dataset_Version != null)
            {
                requestRun_run_Dataset_run_Dataset_Version = cmdletContext.Run_Dataset_Version;
            }
            if (requestRun_run_Dataset_run_Dataset_Version != null)
            {
                requestRun_run_Dataset.Version = requestRun_run_Dataset_run_Dataset_Version;
                requestRun_run_DatasetIsNull = false;
            }
             // determine if requestRun_run_Dataset should be set to null
            if (requestRun_run_DatasetIsNull)
            {
                requestRun_run_Dataset = null;
            }
            if (requestRun_run_Dataset != null)
            {
                request.Run.Dataset = requestRun_run_Dataset;
                requestRunIsNull = false;
            }
             // determine if request.Run should be set to null
            if (requestRunIsNull)
            {
                request.Run = null;
            }
            if (cmdletContext.RunId != null)
            {
                request.RunId = cmdletContext.RunId;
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
        
        private Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.PutExperimentRunResultsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "PutExperimentRunResults");
            try
            {
                return client.PutExperimentRunResultsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ExperimentId { get; set; }
            public List<Amazon.CloudWatchOmni.Model.ExperimentCaseResult> Result { get; set; }
            public System.String Run_Control_LatestPassed_EndpointArn { get; set; }
            public System.String Run_Control_RunId { get; set; }
            public System.String Run_Control_Target_AgentCoreRuntime_EndpointArn { get; set; }
            public System.String Run_Control_Target_AgentCoreRuntime_RequestTemplate { get; set; }
            public System.String Run_Control_Target_AgentCoreRuntime_Version { get; set; }
            public System.String Run_Control_Target_Custom_Endpoint { get; set; }
            public System.String Run_Control_Target_Custom_Version { get; set; }
            public System.String Run_Control_Target_HttpsEndpoint_Url { get; set; }
            public System.String Run_Control_Target_HttpsEndpoint_Version { get; set; }
            public System.Int32? Run_Dataset_CaseCount { get; set; }
            public System.String Run_Dataset_ContentHash { get; set; }
            public System.String Run_Dataset_Id { get; set; }
            public System.String Run_Dataset_Name { get; set; }
            public Amazon.CloudWatchOmni.DatasetSourceType Run_Dataset_Source { get; set; }
            public System.String Run_Dataset_Version { get; set; }
            public System.String Run_Description { get; set; }
            public List<Amazon.CloudWatchOmni.Model.ExperimentEvaluator> Run_Evaluator { get; set; }
            public Dictionary<System.String, System.String> Run_Metadata { get; set; }
            public System.String Run_Producer_ExternalId { get; set; }
            public Amazon.CloudWatchOmni.ProducerKind Run_Producer_Kind { get; set; }
            public System.String Run_Producer_Name { get; set; }
            public System.String Run_Producer_Version { get; set; }
            public List<Amazon.CloudWatchOmni.Model.CaseCriterion> Run_Rule_CaseCriterion { get; set; }
            public System.String Run_Rule_ContentHash { get; set; }
            public List<Amazon.CloudWatchOmni.Model.RunGate> Run_Rule_Gate { get; set; }
            public System.String Run_Rule_Name { get; set; }
            public Amazon.CloudWatchOmni.RuleSource Run_Rule_Source { get; set; }
            public System.DateTime? Run_StartedAt { get; set; }
            public System.String Run_Target_AgentCoreRuntime_EndpointArn { get; set; }
            public System.String Run_Target_AgentCoreRuntime_RequestTemplate { get; set; }
            public System.String Run_Target_AgentCoreRuntime_Version { get; set; }
            public System.String Run_Target_Custom_Endpoint { get; set; }
            public System.String Run_Target_Custom_Version { get; set; }
            public System.String Run_Target_HttpsEndpoint_Url { get; set; }
            public System.String Run_Target_HttpsEndpoint_Version { get; set; }
            public System.String RunId { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.PutExperimentRunResultsResponse, WriteCWOMExperimentRunResultCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
