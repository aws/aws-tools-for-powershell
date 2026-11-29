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
    /// Starts a hosted run of an experiment. The service runs the dataset's cases against
    /// the given version of the experiment's target with an Amazon Bedrock AgentCore batch
    /// evaluation and scores them with the given evaluators. The run starts as RUNNING and
    /// ends as COMPLETED, or as DID_NOT_FINISH when it is stopped or fails. Use GetExperimentRun
    /// to check the run's progress. When the run has a rule, it gets a verdict when it ends.
    /// A target control starts a second, live control run alongside this one.
    /// </summary>
    [Cmdlet("Start", "CWOMExperimentRun", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.ExperimentRunDetails")]
    [AWSCmdlet("Calls the CloudWatch Omni StartExperimentRun API operation.", Operation = new[] {"StartExperimentRun"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.StartExperimentRunResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.ExperimentRunDetails or Amazon.CloudWatchOmni.Model.StartExperimentRunResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.ExperimentRunDetails object.",
        "The service call response (type Amazon.CloudWatchOmni.Model.StartExperimentRunResponse) can be returned by specifying '-Select *'."
    )]
    public partial class StartCWOMExperimentRunCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Dataset_CaseCount
        /// <summary>
        /// <para>
        /// The number of cases the run will report. Cases
        /// that are never reported count as not run. Output only for hosted runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Dataset_CaseCount { get; set; }
        #endregion
        
        #region Parameter Rule_CaseCriterion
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
        [Alias("Rule_CaseCriteria")]
        public Amazon.CloudWatchOmni.Model.CaseCriterion[] Rule_CaseCriterion { get; set; }
        #endregion
        
        #region Parameter Dataset_ContentHash
        /// <summary>
        /// <para>
        /// A SHA-256 hash of the dataset's content, in
        /// the form sha256:&lt;64 hex digits&gt;. Output only for hosted runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Dataset_ContentHash { get; set; }
        #endregion
        
        #region Parameter Rule_ContentHash
        /// <summary>
        /// <para>
        /// A SHA-256 hash of the rule's caseCriteria
        /// and gates, in the form sha256:&lt;64 hex digits&gt;. Output only; ignored on input. Member
        /// order and explicit default values do not affect the hash; list order does.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Rule_ContentHash { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// An optional description of the run, up to
        /// 1024 characters with no control characters. Cannot be changed after the run starts.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Control_Target_Custom_Endpoint
        /// <summary>
        /// <para>
        /// A free-form description of where or how the custom
        /// target was invoked, for example a URL or a prompt name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_Custom_Endpoint { get; set; }
        #endregion
        
        #region Parameter Target_Custom_Endpoint
        /// <summary>
        /// <para>
        /// A free-form description of where or how the custom
        /// target was invoked, for example a URL or a prompt name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Custom_Endpoint { get; set; }
        #endregion
        
        #region Parameter Control_LatestPassed_EndpointArn
        /// <summary>
        /// <para>
        /// The ARN of an endpoint of the experiment's
        /// AgentCore runtime. Selects only runs whose target is this endpoint (TARGET_MISMATCH
        /// otherwise).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_LatestPassed_EndpointArn { get; set; }
        #endregion
        
        #region Parameter Control_Target_AgentCoreRuntime_EndpointArn
        /// <summary>
        /// <para>
        /// The ARN of the runtime endpoint. Must belong
        /// to the experiment's runtimeArn.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_AgentCoreRuntime_EndpointArn { get; set; }
        #endregion
        
        #region Parameter Target_AgentCoreRuntime_EndpointArn
        /// <summary>
        /// <para>
        /// The ARN of the runtime endpoint. Must belong
        /// to the experiment's runtimeArn.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_AgentCoreRuntime_EndpointArn { get; set; }
        #endregion
        
        #region Parameter Evaluator
        /// <summary>
        /// <para>
        /// The evaluators to score the run with, from
        /// 1 to 10 for a hosted run. The run's rule can reference only these evaluators.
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
        [Alias("Evaluators")]
        public Amazon.CloudWatchOmni.Model.ExperimentEvaluator[] Evaluator { get; set; }
        #endregion
        
        #region Parameter ExperimentId
        /// <summary>
        /// <para>
        /// The ID of the experiment to start the run
        /// in.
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
        public System.String ExperimentId { get; set; }
        #endregion
        
        #region Parameter Rule_Gate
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
        [Alias("Rule_Gates")]
        public Amazon.CloudWatchOmni.Model.RunGate[] Rule_Gate { get; set; }
        #endregion
        
        #region Parameter Dataset_Id
        /// <summary>
        /// <para>
        /// The ID of the dataset, from 1 to 256 characters. Required
        /// for AGENTCORE datasets. FILE and OTHER datasets require an id or a name (DATASET_ID_REQUIRED).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Dataset_Id { get; set; }
        #endregion
        
        #region Parameter Metadata
        /// <summary>
        /// <para>
        /// Additional details about what the run tested,
        /// beyond the target and dataset versions.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable Metadata { get; set; }
        #endregion
        
        #region Parameter Dataset_Name
        /// <summary>
        /// <para>
        /// The name of the dataset, from 1 to 256 characters.
        /// FILE and OTHER datasets require an id or a name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Dataset_Name { get; set; }
        #endregion
        
        #region Parameter Rule_Name
        /// <summary>
        /// <para>
        /// The name of the rule, from 1 to 256 characters.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Rule_Name { get; set; }
        #endregion
        
        #region Parameter Control_Target_AgentCoreRuntime_RequestTemplate
        /// <summary>
        /// <para>
        /// The request sent to the agent for each
        /// turn, in the AgentCore datasetExecutionConfig format: a JSON object containing exactly
        /// one {{turn.input}} as a complete string value. The AgentCore default is {"prompt":"{{turn.input}}"}.
        /// An invalid template fails with a ValidationException.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_AgentCoreRuntime_RequestTemplate { get; set; }
        #endregion
        
        #region Parameter Target_AgentCoreRuntime_RequestTemplate
        /// <summary>
        /// <para>
        /// The request sent to the agent for each
        /// turn, in the AgentCore datasetExecutionConfig format: a JSON object containing exactly
        /// one {{turn.input}} as a complete string value. The AgentCore default is {"prompt":"{{turn.input}}"}.
        /// An invalid template fails with a ValidationException.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_AgentCoreRuntime_RequestTemplate { get; set; }
        #endregion
        
        #region Parameter Control_RunId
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
        public System.String Control_RunId { get; set; }
        #endregion
        
        #region Parameter Dataset_Source
        /// <summary>
        /// <para>
        /// Where the dataset comes from.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.DatasetSourceType")]
        public Amazon.CloudWatchOmni.DatasetSourceType Dataset_Source { get; set; }
        #endregion
        
        #region Parameter Rule_Source
        /// <summary>
        /// <para>
        /// The origin of the rule. Informational only; it
        /// does not change how the rule is applied.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.RuleSource")]
        public Amazon.CloudWatchOmni.RuleSource Rule_Source { get; set; }
        #endregion
        
        #region Parameter Control_Target_HttpsEndpoint_Url
        /// <summary>
        /// <para>
        /// The URL of the service that the run tests. Userinfo
        /// and the query string are removed when it is stored.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_HttpsEndpoint_Url { get; set; }
        #endregion
        
        #region Parameter Target_HttpsEndpoint_Url
        /// <summary>
        /// <para>
        /// The URL of the service that the run tests. Userinfo
        /// and the query string are removed when it is stored.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_HttpsEndpoint_Url { get; set; }
        #endregion
        
        #region Parameter Control_Target_AgentCoreRuntime_Version
        /// <summary>
        /// <para>
        /// The runtime version the endpoint pointed to. For
        /// hosted runs, output only and resolved when the run starts. Optional for reported runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_AgentCoreRuntime_Version { get; set; }
        #endregion
        
        #region Parameter Control_Target_Custom_Version
        /// <summary>
        /// <para>
        /// A label for the version that was tried, for example
        /// "sonnet-5.5 + prompt-v3".
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_Custom_Version { get; set; }
        #endregion
        
        #region Parameter Control_Target_HttpsEndpoint_Version
        /// <summary>
        /// <para>
        /// The build or release deployed at url.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Control_Target_HttpsEndpoint_Version { get; set; }
        #endregion
        
        #region Parameter Dataset_Version
        /// <summary>
        /// <para>
        /// The version of the dataset. For AGENTCORE datasets,
        /// a published version number. Required for hosted runs (FIELD_REQUIRED without it),
        /// and DRAFT is rejected. Optional and informational for reported runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Dataset_Version { get; set; }
        #endregion
        
        #region Parameter Target_AgentCoreRuntime_Version
        /// <summary>
        /// <para>
        /// The runtime version the endpoint pointed to. For
        /// hosted runs, output only and resolved when the run starts. Optional for reported runs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_AgentCoreRuntime_Version { get; set; }
        #endregion
        
        #region Parameter Target_Custom_Version
        /// <summary>
        /// <para>
        /// A label for the version that was tried, for example
        /// "sonnet-5.5 + prompt-v3".
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Custom_Version { get; set; }
        #endregion
        
        #region Parameter Target_HttpsEndpoint_Version
        /// <summary>
        /// <para>
        /// The build or release deployed at url.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_HttpsEndpoint_Version { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// Idempotency token for safe retries. Repeated
        /// requests with the same token return the original run instead of starting another.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Run'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.StartExperimentRunResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.StartExperimentRunResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Run";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ExperimentId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Start-CWOMExperimentRun (StartExperimentRun)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.StartExperimentRunResponse, StartCWOMExperimentRunCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Control_LatestPassed_EndpointArn = this.Control_LatestPassed_EndpointArn;
            context.Control_RunId = this.Control_RunId;
            context.Control_Target_AgentCoreRuntime_EndpointArn = this.Control_Target_AgentCoreRuntime_EndpointArn;
            context.Control_Target_AgentCoreRuntime_RequestTemplate = this.Control_Target_AgentCoreRuntime_RequestTemplate;
            context.Control_Target_AgentCoreRuntime_Version = this.Control_Target_AgentCoreRuntime_Version;
            context.Control_Target_Custom_Endpoint = this.Control_Target_Custom_Endpoint;
            context.Control_Target_Custom_Version = this.Control_Target_Custom_Version;
            context.Control_Target_HttpsEndpoint_Url = this.Control_Target_HttpsEndpoint_Url;
            context.Control_Target_HttpsEndpoint_Version = this.Control_Target_HttpsEndpoint_Version;
            context.Dataset_CaseCount = this.Dataset_CaseCount;
            context.Dataset_ContentHash = this.Dataset_ContentHash;
            context.Dataset_Id = this.Dataset_Id;
            context.Dataset_Name = this.Dataset_Name;
            context.Dataset_Source = this.Dataset_Source;
            #if MODULAR
            if (this.Dataset_Source == null && ParameterWasBound(nameof(this.Dataset_Source)))
            {
                WriteWarning("You are passing $null as a value for parameter Dataset_Source which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Dataset_Version = this.Dataset_Version;
            context.Description = this.Description;
            if (this.Evaluator != null)
            {
                context.Evaluator = new List<Amazon.CloudWatchOmni.Model.ExperimentEvaluator>(this.Evaluator);
            }
            #if MODULAR
            if (this.Evaluator == null && ParameterWasBound(nameof(this.Evaluator)))
            {
                WriteWarning("You are passing $null as a value for parameter Evaluator which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ExperimentId = this.ExperimentId;
            #if MODULAR
            if (this.ExperimentId == null && ParameterWasBound(nameof(this.ExperimentId)))
            {
                WriteWarning("You are passing $null as a value for parameter ExperimentId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Metadata != null)
            {
                context.Metadata = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Metadata.Keys)
                {
                    context.Metadata.Add((String)hashKey, (System.String)(this.Metadata[hashKey]));
                }
            }
            if (this.Rule_CaseCriterion != null)
            {
                context.Rule_CaseCriterion = new List<Amazon.CloudWatchOmni.Model.CaseCriterion>(this.Rule_CaseCriterion);
            }
            context.Rule_ContentHash = this.Rule_ContentHash;
            if (this.Rule_Gate != null)
            {
                context.Rule_Gate = new List<Amazon.CloudWatchOmni.Model.RunGate>(this.Rule_Gate);
            }
            context.Rule_Name = this.Rule_Name;
            context.Rule_Source = this.Rule_Source;
            context.Target_AgentCoreRuntime_EndpointArn = this.Target_AgentCoreRuntime_EndpointArn;
            context.Target_AgentCoreRuntime_RequestTemplate = this.Target_AgentCoreRuntime_RequestTemplate;
            context.Target_AgentCoreRuntime_Version = this.Target_AgentCoreRuntime_Version;
            context.Target_Custom_Endpoint = this.Target_Custom_Endpoint;
            context.Target_Custom_Version = this.Target_Custom_Version;
            context.Target_HttpsEndpoint_Url = this.Target_HttpsEndpoint_Url;
            context.Target_HttpsEndpoint_Version = this.Target_HttpsEndpoint_Version;
            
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
            var request = new Amazon.CloudWatchOmni.Model.StartExperimentRunRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate Control
            var requestControlIsNull = true;
            request.Control = new Amazon.CloudWatchOmni.Model.ControlSource();
            System.String requestControl_control_RunId = null;
            if (cmdletContext.Control_RunId != null)
            {
                requestControl_control_RunId = cmdletContext.Control_RunId;
            }
            if (requestControl_control_RunId != null)
            {
                request.Control.RunId = requestControl_control_RunId;
                requestControlIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.LatestPassedFilter requestControl_control_LatestPassed = null;
            
             // populate LatestPassed
            var requestControl_control_LatestPassedIsNull = true;
            requestControl_control_LatestPassed = new Amazon.CloudWatchOmni.Model.LatestPassedFilter();
            System.String requestControl_control_LatestPassed_control_LatestPassed_EndpointArn = null;
            if (cmdletContext.Control_LatestPassed_EndpointArn != null)
            {
                requestControl_control_LatestPassed_control_LatestPassed_EndpointArn = cmdletContext.Control_LatestPassed_EndpointArn;
            }
            if (requestControl_control_LatestPassed_control_LatestPassed_EndpointArn != null)
            {
                requestControl_control_LatestPassed.EndpointArn = requestControl_control_LatestPassed_control_LatestPassed_EndpointArn;
                requestControl_control_LatestPassedIsNull = false;
            }
             // determine if requestControl_control_LatestPassed should be set to null
            if (requestControl_control_LatestPassedIsNull)
            {
                requestControl_control_LatestPassed = null;
            }
            if (requestControl_control_LatestPassed != null)
            {
                request.Control.LatestPassed = requestControl_control_LatestPassed;
                requestControlIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.TargetConfig requestControl_control_Target = null;
            
             // populate Target
            var requestControl_control_TargetIsNull = true;
            requestControl_control_Target = new Amazon.CloudWatchOmni.Model.TargetConfig();
            Amazon.CloudWatchOmni.Model.CustomTarget requestControl_control_Target_control_Target_Custom = null;
            
             // populate Custom
            var requestControl_control_Target_control_Target_CustomIsNull = true;
            requestControl_control_Target_control_Target_Custom = new Amazon.CloudWatchOmni.Model.CustomTarget();
            System.String requestControl_control_Target_control_Target_Custom_control_Target_Custom_Endpoint = null;
            if (cmdletContext.Control_Target_Custom_Endpoint != null)
            {
                requestControl_control_Target_control_Target_Custom_control_Target_Custom_Endpoint = cmdletContext.Control_Target_Custom_Endpoint;
            }
            if (requestControl_control_Target_control_Target_Custom_control_Target_Custom_Endpoint != null)
            {
                requestControl_control_Target_control_Target_Custom.Endpoint = requestControl_control_Target_control_Target_Custom_control_Target_Custom_Endpoint;
                requestControl_control_Target_control_Target_CustomIsNull = false;
            }
            System.String requestControl_control_Target_control_Target_Custom_control_Target_Custom_Version = null;
            if (cmdletContext.Control_Target_Custom_Version != null)
            {
                requestControl_control_Target_control_Target_Custom_control_Target_Custom_Version = cmdletContext.Control_Target_Custom_Version;
            }
            if (requestControl_control_Target_control_Target_Custom_control_Target_Custom_Version != null)
            {
                requestControl_control_Target_control_Target_Custom.Version = requestControl_control_Target_control_Target_Custom_control_Target_Custom_Version;
                requestControl_control_Target_control_Target_CustomIsNull = false;
            }
             // determine if requestControl_control_Target_control_Target_Custom should be set to null
            if (requestControl_control_Target_control_Target_CustomIsNull)
            {
                requestControl_control_Target_control_Target_Custom = null;
            }
            if (requestControl_control_Target_control_Target_Custom != null)
            {
                requestControl_control_Target.Custom = requestControl_control_Target_control_Target_Custom;
                requestControl_control_TargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.HttpsEndpointTarget requestControl_control_Target_control_Target_HttpsEndpoint = null;
            
             // populate HttpsEndpoint
            var requestControl_control_Target_control_Target_HttpsEndpointIsNull = true;
            requestControl_control_Target_control_Target_HttpsEndpoint = new Amazon.CloudWatchOmni.Model.HttpsEndpointTarget();
            System.String requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Url = null;
            if (cmdletContext.Control_Target_HttpsEndpoint_Url != null)
            {
                requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Url = cmdletContext.Control_Target_HttpsEndpoint_Url;
            }
            if (requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Url != null)
            {
                requestControl_control_Target_control_Target_HttpsEndpoint.Url = requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Url;
                requestControl_control_Target_control_Target_HttpsEndpointIsNull = false;
            }
            System.String requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Version = null;
            if (cmdletContext.Control_Target_HttpsEndpoint_Version != null)
            {
                requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Version = cmdletContext.Control_Target_HttpsEndpoint_Version;
            }
            if (requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Version != null)
            {
                requestControl_control_Target_control_Target_HttpsEndpoint.Version = requestControl_control_Target_control_Target_HttpsEndpoint_control_Target_HttpsEndpoint_Version;
                requestControl_control_Target_control_Target_HttpsEndpointIsNull = false;
            }
             // determine if requestControl_control_Target_control_Target_HttpsEndpoint should be set to null
            if (requestControl_control_Target_control_Target_HttpsEndpointIsNull)
            {
                requestControl_control_Target_control_Target_HttpsEndpoint = null;
            }
            if (requestControl_control_Target_control_Target_HttpsEndpoint != null)
            {
                requestControl_control_Target.HttpsEndpoint = requestControl_control_Target_control_Target_HttpsEndpoint;
                requestControl_control_TargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget requestControl_control_Target_control_Target_AgentCoreRuntime = null;
            
             // populate AgentCoreRuntime
            var requestControl_control_Target_control_Target_AgentCoreRuntimeIsNull = true;
            requestControl_control_Target_control_Target_AgentCoreRuntime = new Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget();
            System.String requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_EndpointArn = null;
            if (cmdletContext.Control_Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_EndpointArn = cmdletContext.Control_Target_AgentCoreRuntime_EndpointArn;
            }
            if (requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime.EndpointArn = requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_EndpointArn;
                requestControl_control_Target_control_Target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_RequestTemplate = null;
            if (cmdletContext.Control_Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_RequestTemplate = cmdletContext.Control_Target_AgentCoreRuntime_RequestTemplate;
            }
            if (requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime.RequestTemplate = requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_RequestTemplate;
                requestControl_control_Target_control_Target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_Version = null;
            if (cmdletContext.Control_Target_AgentCoreRuntime_Version != null)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_Version = cmdletContext.Control_Target_AgentCoreRuntime_Version;
            }
            if (requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_Version != null)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime.Version = requestControl_control_Target_control_Target_AgentCoreRuntime_control_Target_AgentCoreRuntime_Version;
                requestControl_control_Target_control_Target_AgentCoreRuntimeIsNull = false;
            }
             // determine if requestControl_control_Target_control_Target_AgentCoreRuntime should be set to null
            if (requestControl_control_Target_control_Target_AgentCoreRuntimeIsNull)
            {
                requestControl_control_Target_control_Target_AgentCoreRuntime = null;
            }
            if (requestControl_control_Target_control_Target_AgentCoreRuntime != null)
            {
                requestControl_control_Target.AgentCoreRuntime = requestControl_control_Target_control_Target_AgentCoreRuntime;
                requestControl_control_TargetIsNull = false;
            }
             // determine if requestControl_control_Target should be set to null
            if (requestControl_control_TargetIsNull)
            {
                requestControl_control_Target = null;
            }
            if (requestControl_control_Target != null)
            {
                request.Control.Target = requestControl_control_Target;
                requestControlIsNull = false;
            }
             // determine if request.Control should be set to null
            if (requestControlIsNull)
            {
                request.Control = null;
            }
            
             // populate Dataset
            var requestDatasetIsNull = true;
            request.Dataset = new Amazon.CloudWatchOmni.Model.ExperimentRunDataset();
            System.Int32? requestDataset_dataset_CaseCount = null;
            if (cmdletContext.Dataset_CaseCount != null)
            {
                requestDataset_dataset_CaseCount = cmdletContext.Dataset_CaseCount.Value;
            }
            if (requestDataset_dataset_CaseCount != null)
            {
                request.Dataset.CaseCount = requestDataset_dataset_CaseCount.Value;
                requestDatasetIsNull = false;
            }
            System.String requestDataset_dataset_ContentHash = null;
            if (cmdletContext.Dataset_ContentHash != null)
            {
                requestDataset_dataset_ContentHash = cmdletContext.Dataset_ContentHash;
            }
            if (requestDataset_dataset_ContentHash != null)
            {
                request.Dataset.ContentHash = requestDataset_dataset_ContentHash;
                requestDatasetIsNull = false;
            }
            System.String requestDataset_dataset_Id = null;
            if (cmdletContext.Dataset_Id != null)
            {
                requestDataset_dataset_Id = cmdletContext.Dataset_Id;
            }
            if (requestDataset_dataset_Id != null)
            {
                request.Dataset.Id = requestDataset_dataset_Id;
                requestDatasetIsNull = false;
            }
            System.String requestDataset_dataset_Name = null;
            if (cmdletContext.Dataset_Name != null)
            {
                requestDataset_dataset_Name = cmdletContext.Dataset_Name;
            }
            if (requestDataset_dataset_Name != null)
            {
                request.Dataset.Name = requestDataset_dataset_Name;
                requestDatasetIsNull = false;
            }
            Amazon.CloudWatchOmni.DatasetSourceType requestDataset_dataset_Source = null;
            if (cmdletContext.Dataset_Source != null)
            {
                requestDataset_dataset_Source = cmdletContext.Dataset_Source;
            }
            if (requestDataset_dataset_Source != null)
            {
                request.Dataset.Source = requestDataset_dataset_Source;
                requestDatasetIsNull = false;
            }
            System.String requestDataset_dataset_Version = null;
            if (cmdletContext.Dataset_Version != null)
            {
                requestDataset_dataset_Version = cmdletContext.Dataset_Version;
            }
            if (requestDataset_dataset_Version != null)
            {
                request.Dataset.Version = requestDataset_dataset_Version;
                requestDatasetIsNull = false;
            }
             // determine if request.Dataset should be set to null
            if (requestDatasetIsNull)
            {
                request.Dataset = null;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.Evaluator != null)
            {
                request.Evaluators = cmdletContext.Evaluator;
            }
            if (cmdletContext.ExperimentId != null)
            {
                request.ExperimentId = cmdletContext.ExperimentId;
            }
            if (cmdletContext.Metadata != null)
            {
                request.Metadata = cmdletContext.Metadata;
            }
            
             // populate Rule
            var requestRuleIsNull = true;
            request.Rule = new Amazon.CloudWatchOmni.Model.ExperimentRule();
            List<Amazon.CloudWatchOmni.Model.CaseCriterion> requestRule_rule_CaseCriterion = null;
            if (cmdletContext.Rule_CaseCriterion != null)
            {
                requestRule_rule_CaseCriterion = cmdletContext.Rule_CaseCriterion;
            }
            if (requestRule_rule_CaseCriterion != null)
            {
                request.Rule.CaseCriteria = requestRule_rule_CaseCriterion;
                requestRuleIsNull = false;
            }
            System.String requestRule_rule_ContentHash = null;
            if (cmdletContext.Rule_ContentHash != null)
            {
                requestRule_rule_ContentHash = cmdletContext.Rule_ContentHash;
            }
            if (requestRule_rule_ContentHash != null)
            {
                request.Rule.ContentHash = requestRule_rule_ContentHash;
                requestRuleIsNull = false;
            }
            List<Amazon.CloudWatchOmni.Model.RunGate> requestRule_rule_Gate = null;
            if (cmdletContext.Rule_Gate != null)
            {
                requestRule_rule_Gate = cmdletContext.Rule_Gate;
            }
            if (requestRule_rule_Gate != null)
            {
                request.Rule.Gates = requestRule_rule_Gate;
                requestRuleIsNull = false;
            }
            System.String requestRule_rule_Name = null;
            if (cmdletContext.Rule_Name != null)
            {
                requestRule_rule_Name = cmdletContext.Rule_Name;
            }
            if (requestRule_rule_Name != null)
            {
                request.Rule.Name = requestRule_rule_Name;
                requestRuleIsNull = false;
            }
            Amazon.CloudWatchOmni.RuleSource requestRule_rule_Source = null;
            if (cmdletContext.Rule_Source != null)
            {
                requestRule_rule_Source = cmdletContext.Rule_Source;
            }
            if (requestRule_rule_Source != null)
            {
                request.Rule.Source = requestRule_rule_Source;
                requestRuleIsNull = false;
            }
             // determine if request.Rule should be set to null
            if (requestRuleIsNull)
            {
                request.Rule = null;
            }
            
             // populate Target
            var requestTargetIsNull = true;
            request.Target = new Amazon.CloudWatchOmni.Model.TargetConfig();
            Amazon.CloudWatchOmni.Model.CustomTarget requestTarget_target_Custom = null;
            
             // populate Custom
            var requestTarget_target_CustomIsNull = true;
            requestTarget_target_Custom = new Amazon.CloudWatchOmni.Model.CustomTarget();
            System.String requestTarget_target_Custom_target_Custom_Endpoint = null;
            if (cmdletContext.Target_Custom_Endpoint != null)
            {
                requestTarget_target_Custom_target_Custom_Endpoint = cmdletContext.Target_Custom_Endpoint;
            }
            if (requestTarget_target_Custom_target_Custom_Endpoint != null)
            {
                requestTarget_target_Custom.Endpoint = requestTarget_target_Custom_target_Custom_Endpoint;
                requestTarget_target_CustomIsNull = false;
            }
            System.String requestTarget_target_Custom_target_Custom_Version = null;
            if (cmdletContext.Target_Custom_Version != null)
            {
                requestTarget_target_Custom_target_Custom_Version = cmdletContext.Target_Custom_Version;
            }
            if (requestTarget_target_Custom_target_Custom_Version != null)
            {
                requestTarget_target_Custom.Version = requestTarget_target_Custom_target_Custom_Version;
                requestTarget_target_CustomIsNull = false;
            }
             // determine if requestTarget_target_Custom should be set to null
            if (requestTarget_target_CustomIsNull)
            {
                requestTarget_target_Custom = null;
            }
            if (requestTarget_target_Custom != null)
            {
                request.Target.Custom = requestTarget_target_Custom;
                requestTargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.HttpsEndpointTarget requestTarget_target_HttpsEndpoint = null;
            
             // populate HttpsEndpoint
            var requestTarget_target_HttpsEndpointIsNull = true;
            requestTarget_target_HttpsEndpoint = new Amazon.CloudWatchOmni.Model.HttpsEndpointTarget();
            System.String requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Url = null;
            if (cmdletContext.Target_HttpsEndpoint_Url != null)
            {
                requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Url = cmdletContext.Target_HttpsEndpoint_Url;
            }
            if (requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Url != null)
            {
                requestTarget_target_HttpsEndpoint.Url = requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Url;
                requestTarget_target_HttpsEndpointIsNull = false;
            }
            System.String requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Version = null;
            if (cmdletContext.Target_HttpsEndpoint_Version != null)
            {
                requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Version = cmdletContext.Target_HttpsEndpoint_Version;
            }
            if (requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Version != null)
            {
                requestTarget_target_HttpsEndpoint.Version = requestTarget_target_HttpsEndpoint_target_HttpsEndpoint_Version;
                requestTarget_target_HttpsEndpointIsNull = false;
            }
             // determine if requestTarget_target_HttpsEndpoint should be set to null
            if (requestTarget_target_HttpsEndpointIsNull)
            {
                requestTarget_target_HttpsEndpoint = null;
            }
            if (requestTarget_target_HttpsEndpoint != null)
            {
                request.Target.HttpsEndpoint = requestTarget_target_HttpsEndpoint;
                requestTargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget requestTarget_target_AgentCoreRuntime = null;
            
             // populate AgentCoreRuntime
            var requestTarget_target_AgentCoreRuntimeIsNull = true;
            requestTarget_target_AgentCoreRuntime = new Amazon.CloudWatchOmni.Model.AgentCoreRuntimeTarget();
            System.String requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_EndpointArn = null;
            if (cmdletContext.Target_AgentCoreRuntime_EndpointArn != null)
            {
                requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_EndpointArn = cmdletContext.Target_AgentCoreRuntime_EndpointArn;
            }
            if (requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_EndpointArn != null)
            {
                requestTarget_target_AgentCoreRuntime.EndpointArn = requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_EndpointArn;
                requestTarget_target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_RequestTemplate = null;
            if (cmdletContext.Target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_RequestTemplate = cmdletContext.Target_AgentCoreRuntime_RequestTemplate;
            }
            if (requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_RequestTemplate != null)
            {
                requestTarget_target_AgentCoreRuntime.RequestTemplate = requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_RequestTemplate;
                requestTarget_target_AgentCoreRuntimeIsNull = false;
            }
            System.String requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_Version = null;
            if (cmdletContext.Target_AgentCoreRuntime_Version != null)
            {
                requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_Version = cmdletContext.Target_AgentCoreRuntime_Version;
            }
            if (requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_Version != null)
            {
                requestTarget_target_AgentCoreRuntime.Version = requestTarget_target_AgentCoreRuntime_target_AgentCoreRuntime_Version;
                requestTarget_target_AgentCoreRuntimeIsNull = false;
            }
             // determine if requestTarget_target_AgentCoreRuntime should be set to null
            if (requestTarget_target_AgentCoreRuntimeIsNull)
            {
                requestTarget_target_AgentCoreRuntime = null;
            }
            if (requestTarget_target_AgentCoreRuntime != null)
            {
                request.Target.AgentCoreRuntime = requestTarget_target_AgentCoreRuntime;
                requestTargetIsNull = false;
            }
             // determine if request.Target should be set to null
            if (requestTargetIsNull)
            {
                request.Target = null;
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
        
        private Amazon.CloudWatchOmni.Model.StartExperimentRunResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.StartExperimentRunRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "StartExperimentRun");
            try
            {
                return client.StartExperimentRunAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Control_LatestPassed_EndpointArn { get; set; }
            public System.String Control_RunId { get; set; }
            public System.String Control_Target_AgentCoreRuntime_EndpointArn { get; set; }
            public System.String Control_Target_AgentCoreRuntime_RequestTemplate { get; set; }
            public System.String Control_Target_AgentCoreRuntime_Version { get; set; }
            public System.String Control_Target_Custom_Endpoint { get; set; }
            public System.String Control_Target_Custom_Version { get; set; }
            public System.String Control_Target_HttpsEndpoint_Url { get; set; }
            public System.String Control_Target_HttpsEndpoint_Version { get; set; }
            public System.Int32? Dataset_CaseCount { get; set; }
            public System.String Dataset_ContentHash { get; set; }
            public System.String Dataset_Id { get; set; }
            public System.String Dataset_Name { get; set; }
            public Amazon.CloudWatchOmni.DatasetSourceType Dataset_Source { get; set; }
            public System.String Dataset_Version { get; set; }
            public System.String Description { get; set; }
            public List<Amazon.CloudWatchOmni.Model.ExperimentEvaluator> Evaluator { get; set; }
            public System.String ExperimentId { get; set; }
            public Dictionary<System.String, System.String> Metadata { get; set; }
            public List<Amazon.CloudWatchOmni.Model.CaseCriterion> Rule_CaseCriterion { get; set; }
            public System.String Rule_ContentHash { get; set; }
            public List<Amazon.CloudWatchOmni.Model.RunGate> Rule_Gate { get; set; }
            public System.String Rule_Name { get; set; }
            public Amazon.CloudWatchOmni.RuleSource Rule_Source { get; set; }
            public System.String Target_AgentCoreRuntime_EndpointArn { get; set; }
            public System.String Target_AgentCoreRuntime_RequestTemplate { get; set; }
            public System.String Target_AgentCoreRuntime_Version { get; set; }
            public System.String Target_Custom_Endpoint { get; set; }
            public System.String Target_Custom_Version { get; set; }
            public System.String Target_HttpsEndpoint_Url { get; set; }
            public System.String Target_HttpsEndpoint_Version { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.StartExperimentRunResponse, StartCWOMExperimentRunCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Run;
        }
        
    }
}
