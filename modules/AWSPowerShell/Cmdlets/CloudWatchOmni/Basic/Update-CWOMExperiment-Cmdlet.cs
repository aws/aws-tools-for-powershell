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
    /// Updates an experiment. Only the provided fields are changed; omitted fields are left
    /// unchanged. A request must set at least one of name, description, experimentConfig,
    /// or baselineRunId, and the target and type cannot be changed. Fails with a ConflictException
    /// if experimentConfig is changed while a run is RUNNING or STOPPING. Changes to the
    /// name, description, or baseline run are always allowed.
    /// </summary>
    [Cmdlet("Update", "CWOMExperiment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.ExperimentDetails")]
    [AWSCmdlet("Calls the CloudWatch Omni UpdateExperiment API operation.", Operation = new[] {"UpdateExperiment"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.UpdateExperimentResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.ExperimentDetails or Amazon.CloudWatchOmni.Model.UpdateExperimentResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.ExperimentDetails object.",
        "The service call response (type Amazon.CloudWatchOmni.Model.UpdateExperimentResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateCWOMExperimentCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter BaselineRunId
        /// <summary>
        /// <para>
        /// The ID of the run to make the experiment's
        /// baseline. Omit to leave unchanged; an empty string clears it. The run must be a COMPLETED
        /// target run of this experiment. A live control's run is rejected whether or not it
        /// has ended, but a run used as another run's historical control is a target run and
        /// is accepted. Otherwise fails with a ValidationException. Deleting the baseline run
        /// clears the baseline.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String BaselineRunId { get; set; }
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
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A new description of the experiment. Omit
        /// to leave unchanged; an empty string clears it.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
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
        
        #region Parameter ExperimentId
        /// <summary>
        /// <para>
        /// The ID of the experiment to update.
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
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// A new name for the experiment. Omit to leave unchanged.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Experiment'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.UpdateExperimentResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.UpdateExperimentResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ExperimentId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-CWOMExperiment (UpdateExperiment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.UpdateExperimentResponse, UpdateCWOMExperimentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BaselineRunId = this.BaselineRunId;
            context.Description = this.Description;
            context.ExperimentConfig_Dataset_CollectTraceStat = this.ExperimentConfig_Dataset_CollectTraceStat;
            context.ExperimentConfig_Dataset_ExecutionRoleArn = this.ExperimentConfig_Dataset_ExecutionRoleArn;
            context.ExperimentConfig_Dataset_ResultsLogGroup = this.ExperimentConfig_Dataset_ResultsLogGroup;
            if (this.ExperimentConfig_Dataset_TraceLogGroup != null)
            {
                context.ExperimentConfig_Dataset_TraceLogGroup = new List<System.String>(this.ExperimentConfig_Dataset_TraceLogGroup);
            }
            context.ExperimentId = this.ExperimentId;
            #if MODULAR
            if (this.ExperimentId == null && ParameterWasBound(nameof(this.ExperimentId)))
            {
                WriteWarning("You are passing $null as a value for parameter ExperimentId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            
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
            var request = new Amazon.CloudWatchOmni.Model.UpdateExperimentRequest();
            
            if (cmdletContext.BaselineRunId != null)
            {
                request.BaselineRunId = cmdletContext.BaselineRunId;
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
            if (cmdletContext.ExperimentId != null)
            {
                request.ExperimentId = cmdletContext.ExperimentId;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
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
        
        private Amazon.CloudWatchOmni.Model.UpdateExperimentResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.UpdateExperimentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "UpdateExperiment");
            try
            {
                return client.UpdateExperimentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String BaselineRunId { get; set; }
            public System.String Description { get; set; }
            public System.Boolean? ExperimentConfig_Dataset_CollectTraceStat { get; set; }
            public System.String ExperimentConfig_Dataset_ExecutionRoleArn { get; set; }
            public System.String ExperimentConfig_Dataset_ResultsLogGroup { get; set; }
            public List<System.String> ExperimentConfig_Dataset_TraceLogGroup { get; set; }
            public System.String ExperimentId { get; set; }
            public System.String Name { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.UpdateExperimentResponse, UpdateCWOMExperimentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Experiment;
        }
        
    }
}
