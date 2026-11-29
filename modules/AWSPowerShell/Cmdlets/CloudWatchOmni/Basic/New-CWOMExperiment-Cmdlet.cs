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
    /// Creates an experiment. An experiment defines the target its runs are tested against
    /// and the configuration for its type; each run specifies the dataset it tests and the
    /// evaluators it is scored with. The name, description, and configuration can be changed
    /// later, but the target and type cannot. Use GetExperiment to retrieve the experiment,
    /// ListExperiments to enumerate experiments, UpdateExperiment to modify it, and DeleteExperiment
    /// to remove it.
    /// </summary>
    [Cmdlet("New", "CWOMExperiment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.ExperimentDetails")]
    [AWSCmdlet("Calls the CloudWatch Omni CreateExperiment API operation.", Operation = new[] {"CreateExperiment"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.CreateExperimentResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.ExperimentDetails or Amazon.CloudWatchOmni.Model.CreateExperimentResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.ExperimentDetails object.",
        "The service call response (type Amazon.CloudWatchOmni.Model.CreateExperimentResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCWOMExperimentCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Target_Definition_HttpsEndpoint_BaseUrl
        /// <summary>
        /// <para>
        /// The base URL of the service. Must use https://
        /// and cannot include userinfo, a query, or a fragment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Definition_HttpsEndpoint_BaseUrl { get; set; }
        #endregion
        
        #region Parameter ExperimentConfig_Dataset_CollectTraceStat
        /// <summary>
        /// <para>
        /// Whether to collect statistics from the
        /// agent's spans after each run ends. When true, the service collects them for the run's
        /// cases (models, tools, calls, tokens, latency, and failures) and includes them on the
        /// run as traceStats. When absent or false, runs have no trace stats. When true, the
        /// execution role needs telemetry query permissions, and the queries are billed to the
        /// caller's account. The service verifies the role's access when this is set: the call
        /// fails with TRACE_STATS_ACCESS_DENIED if access is denied, with TRACE_STATS_CHECK_FAILED
        /// if the check fails for another reason, and with TRACE_STATS_UNAVAILABLE where trace
        /// stats are not yet available.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ExperimentConfig_Dataset_CollectTraceStats")]
        public System.Boolean? ExperimentConfig_Dataset_CollectTraceStat { get; set; }
        #endregion
        
        #region Parameter Target_Definition_Custom
        /// <summary>
        /// <para>
        /// Any other target, such as a prompt, a model, or
        /// a script. Reported runs only.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CloudWatchOmni.Model.Unit Target_Definition_Custom { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// An optional description of the experiment.
        /// Up to 1,024 characters, with no control characters.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Target_Environment
        /// <summary>
        /// <para>
        /// The environment the target runs in, for example
        /// beta or prod. Copied, with serviceName, into every case and run record.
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
        public System.String Target_Environment { get; set; }
        #endregion
        
        #region Parameter ExperimentConfig_Dataset_ExecutionRoleArn
        /// <summary>
        /// <para>
        /// The ARN of the IAM role that the service
        /// assumes to perform hosted runs and write run records.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExperimentConfig_Dataset_ExecutionRoleArn { get; set; }
        #endregion
        
        #region Parameter ExperimentType
        /// <summary>
        /// <para>
        /// The type of the experiment. Cannot be changed
        /// after the experiment is created.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CloudWatchOmni.ExperimentType")]
        public Amazon.CloudWatchOmni.ExperimentType ExperimentType { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// The name of the experiment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Target_Name
        /// <summary>
        /// <para>
        /// A display name for the target.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Name { get; set; }
        #endregion
        
        #region Parameter ExperimentConfig_Dataset_ResultsLogGroup
        /// <summary>
        /// <para>
        /// The name of a Standard-class log group
        /// in the caller's account for run results. Each run writes to its own log stream in
        /// it.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExperimentConfig_Dataset_ResultsLogGroup { get; set; }
        #endregion
        
        #region Parameter Target_Definition_AgentCoreRuntime_RuntimeArn
        /// <summary>
        /// <para>
        /// The ARN of the AgentCore Runtime. Each run
        /// specifies one of its endpoints.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Definition_AgentCoreRuntime_RuntimeArn { get; set; }
        #endregion
        
        #region Parameter Target_ServiceName
        /// <summary>
        /// <para>
        /// The service.name of the target's spans. Copied,
        /// with environment, into every case and run record. Control characters, apostrophes
        /// and backslashes are not allowed, because this value and environment are matched against
        /// span attributes and interpolated into telemetry query filters.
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
        public System.String Target_ServiceName { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// The tags to associate with the experiment. Tag keys
        /// that begin with the reserved `aws:` prefix are rejected with a ValidationException.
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
        
        #region Parameter ExperimentConfig_Dataset_TraceLogGroup
        /// <summary>
        /// <para>
        /// The log groups that contain the target's
        /// spans, if they are not in aws/spans. 1 to 10 log groups.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ExperimentConfig_Dataset_TraceLogGroups")]
        public System.String[] ExperimentConfig_Dataset_TraceLogGroup { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// Idempotency token for safe retries. Repeated
        /// requests with the same token return the original result instead of creating a second
        /// experiment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Experiment'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.CreateExperimentResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.CreateExperimentResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Experiment";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ExperimentType), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CWOMExperiment (CreateExperiment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.CreateExperimentResponse, NewCWOMExperimentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.ExperimentConfig_Dataset_CollectTraceStat = this.ExperimentConfig_Dataset_CollectTraceStat;
            context.ExperimentConfig_Dataset_ExecutionRoleArn = this.ExperimentConfig_Dataset_ExecutionRoleArn;
            context.ExperimentConfig_Dataset_ResultsLogGroup = this.ExperimentConfig_Dataset_ResultsLogGroup;
            if (this.ExperimentConfig_Dataset_TraceLogGroup != null)
            {
                context.ExperimentConfig_Dataset_TraceLogGroup = new List<System.String>(this.ExperimentConfig_Dataset_TraceLogGroup);
            }
            context.ExperimentType = this.ExperimentType;
            #if MODULAR
            if (this.ExperimentType == null && ParameterWasBound(nameof(this.ExperimentType)))
            {
                WriteWarning("You are passing $null as a value for parameter ExperimentType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.Target_Definition_AgentCoreRuntime_RuntimeArn = this.Target_Definition_AgentCoreRuntime_RuntimeArn;
            context.Target_Definition_Custom = this.Target_Definition_Custom;
            context.Target_Definition_HttpsEndpoint_BaseUrl = this.Target_Definition_HttpsEndpoint_BaseUrl;
            context.Target_Environment = this.Target_Environment;
            #if MODULAR
            if (this.Target_Environment == null && ParameterWasBound(nameof(this.Target_Environment)))
            {
                WriteWarning("You are passing $null as a value for parameter Target_Environment which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Target_Name = this.Target_Name;
            context.Target_ServiceName = this.Target_ServiceName;
            #if MODULAR
            if (this.Target_ServiceName == null && ParameterWasBound(nameof(this.Target_ServiceName)))
            {
                WriteWarning("You are passing $null as a value for parameter Target_ServiceName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudWatchOmni.Model.CreateExperimentRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate ExperimentConfig
            var requestExperimentConfigIsNull = true;
            request.ExperimentConfig = new Amazon.CloudWatchOmni.Model.ExperimentConfig();
            Amazon.CloudWatchOmni.Model.DatasetExperimentConfig requestExperimentConfig_experimentConfig_Dataset = null;
            
             // populate Dataset
            var requestExperimentConfig_experimentConfig_DatasetIsNull = true;
            requestExperimentConfig_experimentConfig_Dataset = new Amazon.CloudWatchOmni.Model.DatasetExperimentConfig();
            System.Boolean? requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_CollectTraceStat = null;
            if (cmdletContext.ExperimentConfig_Dataset_CollectTraceStat != null)
            {
                requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_CollectTraceStat = cmdletContext.ExperimentConfig_Dataset_CollectTraceStat.Value;
            }
            if (requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_CollectTraceStat != null)
            {
                requestExperimentConfig_experimentConfig_Dataset.CollectTraceStats = requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_CollectTraceStat.Value;
                requestExperimentConfig_experimentConfig_DatasetIsNull = false;
            }
            System.String requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ExecutionRoleArn = null;
            if (cmdletContext.ExperimentConfig_Dataset_ExecutionRoleArn != null)
            {
                requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ExecutionRoleArn = cmdletContext.ExperimentConfig_Dataset_ExecutionRoleArn;
            }
            if (requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ExecutionRoleArn != null)
            {
                requestExperimentConfig_experimentConfig_Dataset.ExecutionRoleArn = requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ExecutionRoleArn;
                requestExperimentConfig_experimentConfig_DatasetIsNull = false;
            }
            System.String requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ResultsLogGroup = null;
            if (cmdletContext.ExperimentConfig_Dataset_ResultsLogGroup != null)
            {
                requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ResultsLogGroup = cmdletContext.ExperimentConfig_Dataset_ResultsLogGroup;
            }
            if (requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ResultsLogGroup != null)
            {
                requestExperimentConfig_experimentConfig_Dataset.ResultsLogGroup = requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_ResultsLogGroup;
                requestExperimentConfig_experimentConfig_DatasetIsNull = false;
            }
            List<System.String> requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_TraceLogGroup = null;
            if (cmdletContext.ExperimentConfig_Dataset_TraceLogGroup != null)
            {
                requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_TraceLogGroup = cmdletContext.ExperimentConfig_Dataset_TraceLogGroup;
            }
            if (requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_TraceLogGroup != null)
            {
                requestExperimentConfig_experimentConfig_Dataset.TraceLogGroups = requestExperimentConfig_experimentConfig_Dataset_experimentConfig_Dataset_TraceLogGroup;
                requestExperimentConfig_experimentConfig_DatasetIsNull = false;
            }
             // determine if requestExperimentConfig_experimentConfig_Dataset should be set to null
            if (requestExperimentConfig_experimentConfig_DatasetIsNull)
            {
                requestExperimentConfig_experimentConfig_Dataset = null;
            }
            if (requestExperimentConfig_experimentConfig_Dataset != null)
            {
                request.ExperimentConfig.Dataset = requestExperimentConfig_experimentConfig_Dataset;
                requestExperimentConfigIsNull = false;
            }
             // determine if request.ExperimentConfig should be set to null
            if (requestExperimentConfigIsNull)
            {
                request.ExperimentConfig = null;
            }
            if (cmdletContext.ExperimentType != null)
            {
                request.ExperimentType = cmdletContext.ExperimentType;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate Target
            var requestTargetIsNull = true;
            request.Target = new Amazon.CloudWatchOmni.Model.ExperimentTarget();
            System.String requestTarget_target_Environment = null;
            if (cmdletContext.Target_Environment != null)
            {
                requestTarget_target_Environment = cmdletContext.Target_Environment;
            }
            if (requestTarget_target_Environment != null)
            {
                request.Target.Environment = requestTarget_target_Environment;
                requestTargetIsNull = false;
            }
            System.String requestTarget_target_Name = null;
            if (cmdletContext.Target_Name != null)
            {
                requestTarget_target_Name = cmdletContext.Target_Name;
            }
            if (requestTarget_target_Name != null)
            {
                request.Target.Name = requestTarget_target_Name;
                requestTargetIsNull = false;
            }
            System.String requestTarget_target_ServiceName = null;
            if (cmdletContext.Target_ServiceName != null)
            {
                requestTarget_target_ServiceName = cmdletContext.Target_ServiceName;
            }
            if (requestTarget_target_ServiceName != null)
            {
                request.Target.ServiceName = requestTarget_target_ServiceName;
                requestTargetIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.TargetDefinition requestTarget_target_Definition = null;
            
             // populate Definition
            var requestTarget_target_DefinitionIsNull = true;
            requestTarget_target_Definition = new Amazon.CloudWatchOmni.Model.TargetDefinition();
            Amazon.CloudWatchOmni.Model.Unit requestTarget_target_Definition_target_Definition_Custom = null;
            if (cmdletContext.Target_Definition_Custom != null)
            {
                requestTarget_target_Definition_target_Definition_Custom = cmdletContext.Target_Definition_Custom;
            }
            if (requestTarget_target_Definition_target_Definition_Custom != null)
            {
                requestTarget_target_Definition.Custom = requestTarget_target_Definition_target_Definition_Custom;
                requestTarget_target_DefinitionIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.AgentCoreRuntimeDefinition requestTarget_target_Definition_target_Definition_AgentCoreRuntime = null;
            
             // populate AgentCoreRuntime
            var requestTarget_target_Definition_target_Definition_AgentCoreRuntimeIsNull = true;
            requestTarget_target_Definition_target_Definition_AgentCoreRuntime = new Amazon.CloudWatchOmni.Model.AgentCoreRuntimeDefinition();
            System.String requestTarget_target_Definition_target_Definition_AgentCoreRuntime_target_Definition_AgentCoreRuntime_RuntimeArn = null;
            if (cmdletContext.Target_Definition_AgentCoreRuntime_RuntimeArn != null)
            {
                requestTarget_target_Definition_target_Definition_AgentCoreRuntime_target_Definition_AgentCoreRuntime_RuntimeArn = cmdletContext.Target_Definition_AgentCoreRuntime_RuntimeArn;
            }
            if (requestTarget_target_Definition_target_Definition_AgentCoreRuntime_target_Definition_AgentCoreRuntime_RuntimeArn != null)
            {
                requestTarget_target_Definition_target_Definition_AgentCoreRuntime.RuntimeArn = requestTarget_target_Definition_target_Definition_AgentCoreRuntime_target_Definition_AgentCoreRuntime_RuntimeArn;
                requestTarget_target_Definition_target_Definition_AgentCoreRuntimeIsNull = false;
            }
             // determine if requestTarget_target_Definition_target_Definition_AgentCoreRuntime should be set to null
            if (requestTarget_target_Definition_target_Definition_AgentCoreRuntimeIsNull)
            {
                requestTarget_target_Definition_target_Definition_AgentCoreRuntime = null;
            }
            if (requestTarget_target_Definition_target_Definition_AgentCoreRuntime != null)
            {
                requestTarget_target_Definition.AgentCoreRuntime = requestTarget_target_Definition_target_Definition_AgentCoreRuntime;
                requestTarget_target_DefinitionIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.HttpsEndpointDefinition requestTarget_target_Definition_target_Definition_HttpsEndpoint = null;
            
             // populate HttpsEndpoint
            var requestTarget_target_Definition_target_Definition_HttpsEndpointIsNull = true;
            requestTarget_target_Definition_target_Definition_HttpsEndpoint = new Amazon.CloudWatchOmni.Model.HttpsEndpointDefinition();
            System.String requestTarget_target_Definition_target_Definition_HttpsEndpoint_target_Definition_HttpsEndpoint_BaseUrl = null;
            if (cmdletContext.Target_Definition_HttpsEndpoint_BaseUrl != null)
            {
                requestTarget_target_Definition_target_Definition_HttpsEndpoint_target_Definition_HttpsEndpoint_BaseUrl = cmdletContext.Target_Definition_HttpsEndpoint_BaseUrl;
            }
            if (requestTarget_target_Definition_target_Definition_HttpsEndpoint_target_Definition_HttpsEndpoint_BaseUrl != null)
            {
                requestTarget_target_Definition_target_Definition_HttpsEndpoint.BaseUrl = requestTarget_target_Definition_target_Definition_HttpsEndpoint_target_Definition_HttpsEndpoint_BaseUrl;
                requestTarget_target_Definition_target_Definition_HttpsEndpointIsNull = false;
            }
             // determine if requestTarget_target_Definition_target_Definition_HttpsEndpoint should be set to null
            if (requestTarget_target_Definition_target_Definition_HttpsEndpointIsNull)
            {
                requestTarget_target_Definition_target_Definition_HttpsEndpoint = null;
            }
            if (requestTarget_target_Definition_target_Definition_HttpsEndpoint != null)
            {
                requestTarget_target_Definition.HttpsEndpoint = requestTarget_target_Definition_target_Definition_HttpsEndpoint;
                requestTarget_target_DefinitionIsNull = false;
            }
             // determine if requestTarget_target_Definition should be set to null
            if (requestTarget_target_DefinitionIsNull)
            {
                requestTarget_target_Definition = null;
            }
            if (requestTarget_target_Definition != null)
            {
                request.Target.Definition = requestTarget_target_Definition;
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
        
        private Amazon.CloudWatchOmni.Model.CreateExperimentResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.CreateExperimentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "CreateExperiment");
            try
            {
                return client.CreateExperimentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Boolean? ExperimentConfig_Dataset_CollectTraceStat { get; set; }
            public System.String ExperimentConfig_Dataset_ExecutionRoleArn { get; set; }
            public System.String ExperimentConfig_Dataset_ResultsLogGroup { get; set; }
            public List<System.String> ExperimentConfig_Dataset_TraceLogGroup { get; set; }
            public Amazon.CloudWatchOmni.ExperimentType ExperimentType { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String Target_Definition_AgentCoreRuntime_RuntimeArn { get; set; }
            public Amazon.CloudWatchOmni.Model.Unit Target_Definition_Custom { get; set; }
            public System.String Target_Definition_HttpsEndpoint_BaseUrl { get; set; }
            public System.String Target_Environment { get; set; }
            public System.String Target_Name { get; set; }
            public System.String Target_ServiceName { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.CreateExperimentResponse, NewCWOMExperimentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Experiment;
        }
        
    }
}
