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
using Amazon.SageMaker;
using Amazon.SageMaker.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SM
{
    /// <summary>
    /// Updates a model monitor configuration. Parameters that you don't specify keep their
    /// current values. If another request modifies the configuration at the same time, you
    /// get a <c>ConflictException</c>.
    /// 
    ///  
    /// <para>
    /// The operation runs synchronously and is idempotent. If you retry the request with
    /// the same <c>ClientToken</c>, you get the result of the original request.
    /// </para><note><para>
    /// This operation is in public preview release for Amazon SageMaker AI and is subject
    /// to change. This feature is not recommended for production environments.
    /// </para></note>
    /// </summary>
    [Cmdlet("Update", "SMModelMonitorConfig", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse")]
    [AWSCmdlet("Calls the Amazon SageMaker Service UpdateModelMonitorConfig API operation.", Operation = new[] {"UpdateModelMonitorConfig"}, SelectReturnType = typeof(Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse))]
    [AWSCmdletOutput("Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse",
        "This cmdlet returns an Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse object containing multiple properties."
    )]
    public partial class UpdateSMModelMonitorConfigCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Enabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether the model monitor configuration is enabled. Use this parameter to
        /// pause or resume the configuration.</para><ul><li><para><c>true</c> - Resume the configuration. The status becomes <c>Active</c>, and the
        /// configuration runs on its schedule.</para></li><li><para><c>false</c> - Pause the configuration. The status becomes <c>Inactive</c>. The configuration
        /// keeps its schedule but doesn't run.</para></li></ul><para>If you omit this parameter, the configuration stays enabled or disabled as it is.
        /// You can enable or disable a configuration only when its status is <c>Active</c> or
        /// <c>Inactive</c>. Otherwise, you get a <c>ConflictException</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Enabled { get; set; }
        #endregion
        
        #region Parameter EvaluationConfig_EvalCriteria_EvalCriteriaArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Eval Criteria, a SageMaker AI hub content resource.
        /// The ARN can end with a version in the form <c>major.minor.patch</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluationConfig_EvalCriteria_EvalCriteriaArn { get; set; }
        #endregion
        
        #region Parameter EvaluationConfig_EvalCriteriaList
        /// <summary>
        /// <para>
        /// <para>A list of Eval Criteria, each with its own sampling settings.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.SageMaker.Model.EvalCriteriaConfig[] EvaluationConfig_EvalCriteriaList { get; set; }
        #endregion
        
        #region Parameter EvaluationConfig_EvalCriteria_EvalCriteriaVersion
        /// <summary>
        /// <para>
        /// <para>The version of the Eval Criteria, in the form <c>major.minor.patch</c>. Each part
        /// is 1 to 4 digits.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluationConfig_EvalCriteria_EvalCriteriaVersion { get; set; }
        #endregion
        
        #region Parameter EvaluationConfig_EvalCriteria_Sampling_MaxRecord
        /// <summary>
        /// <para>
        /// <para>The maximum number of records to sample. Valid values are from 1 to 5000.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluationConfig_EvalCriteria_Sampling_MaxRecords")]
        public System.Int32? EvaluationConfig_EvalCriteria_Sampling_MaxRecord { get; set; }
        #endregion
        
        #region Parameter ModelMonitorConfigNameOrArn
        /// <summary>
        /// <para>
        /// <para>The name or Amazon Resource Name (ARN) of the model monitor configuration. Specify
        /// one of the following:</para><ul><li><para>The name of the model monitor configuration.</para></li><li><para>The Amazon Resource Name (ARN) of the model monitor configuration.</para></li></ul>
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
        public System.String ModelMonitorConfigNameOrArn { get; set; }
        #endregion
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the IAM role that the model monitor configuration
        /// uses. If you omit this parameter, the current value doesn't change.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RoleArn { get; set; }
        #endregion
        
        #region Parameter EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage
        /// <summary>
        /// <para>
        /// <para>The percentage of traces to sample. Valid values are from 0.01 to 100.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage { get; set; }
        #endregion
        
        #region Parameter ScheduleConfig_ScheduleExpression
        /// <summary>
        /// <para>
        /// <para>The schedule expression for the model monitor configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ScheduleConfig_ScheduleExpression { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same client token,
        /// you get the result of the original request and no error.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ModelMonitorConfigNameOrArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SMModelMonitorConfig (UpdateModelMonitorConfig)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse, UpdateSMModelMonitorConfigCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Enabled = this.Enabled;
            context.EvaluationConfig_EvalCriteria_EvalCriteriaArn = this.EvaluationConfig_EvalCriteria_EvalCriteriaArn;
            context.EvaluationConfig_EvalCriteria_EvalCriteriaVersion = this.EvaluationConfig_EvalCriteria_EvalCriteriaVersion;
            context.EvaluationConfig_EvalCriteria_Sampling_MaxRecord = this.EvaluationConfig_EvalCriteria_Sampling_MaxRecord;
            context.EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage = this.EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage;
            if (this.EvaluationConfig_EvalCriteriaList != null)
            {
                context.EvaluationConfig_EvalCriteriaList = new List<Amazon.SageMaker.Model.EvalCriteriaConfig>(this.EvaluationConfig_EvalCriteriaList);
            }
            context.ModelMonitorConfigNameOrArn = this.ModelMonitorConfigNameOrArn;
            #if MODULAR
            if (this.ModelMonitorConfigNameOrArn == null && ParameterWasBound(nameof(this.ModelMonitorConfigNameOrArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ModelMonitorConfigNameOrArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RoleArn = this.RoleArn;
            context.ScheduleConfig_ScheduleExpression = this.ScheduleConfig_ScheduleExpression;
            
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
            var request = new Amazon.SageMaker.Model.UpdateModelMonitorConfigRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Enabled != null)
            {
                request.Enabled = cmdletContext.Enabled.Value;
            }
            
             // populate EvaluationConfig
            var requestEvaluationConfigIsNull = true;
            request.EvaluationConfig = new Amazon.SageMaker.Model.EvaluationConfig();
            List<Amazon.SageMaker.Model.EvalCriteriaConfig> requestEvaluationConfig_evaluationConfig_EvalCriteriaList = null;
            if (cmdletContext.EvaluationConfig_EvalCriteriaList != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteriaList = cmdletContext.EvaluationConfig_EvalCriteriaList;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteriaList != null)
            {
                request.EvaluationConfig.EvalCriteriaList = requestEvaluationConfig_evaluationConfig_EvalCriteriaList;
                requestEvaluationConfigIsNull = false;
            }
            Amazon.SageMaker.Model.EvalCriteriaConfig requestEvaluationConfig_evaluationConfig_EvalCriteria = null;
            
             // populate EvalCriteria
            var requestEvaluationConfig_evaluationConfig_EvalCriteriaIsNull = true;
            requestEvaluationConfig_evaluationConfig_EvalCriteria = new Amazon.SageMaker.Model.EvalCriteriaConfig();
            System.String requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaArn = null;
            if (cmdletContext.EvaluationConfig_EvalCriteria_EvalCriteriaArn != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaArn = cmdletContext.EvaluationConfig_EvalCriteria_EvalCriteriaArn;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaArn != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria.EvalCriteriaArn = requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaArn;
                requestEvaluationConfig_evaluationConfig_EvalCriteriaIsNull = false;
            }
            System.String requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaVersion = null;
            if (cmdletContext.EvaluationConfig_EvalCriteria_EvalCriteriaVersion != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaVersion = cmdletContext.EvaluationConfig_EvalCriteria_EvalCriteriaVersion;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaVersion != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria.EvalCriteriaVersion = requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_EvalCriteriaVersion;
                requestEvaluationConfig_evaluationConfig_EvalCriteriaIsNull = false;
            }
            Amazon.SageMaker.Model.ModelMonitorSampling requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling = null;
            
             // populate Sampling
            var requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_SamplingIsNull = true;
            requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling = new Amazon.SageMaker.Model.ModelMonitorSampling();
            System.Int32? requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_MaxRecord = null;
            if (cmdletContext.EvaluationConfig_EvalCriteria_Sampling_MaxRecord != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_MaxRecord = cmdletContext.EvaluationConfig_EvalCriteria_Sampling_MaxRecord.Value;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_MaxRecord != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling.MaxRecords = requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_MaxRecord.Value;
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_SamplingIsNull = false;
            }
            System.Double? requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_SamplingPercentage = null;
            if (cmdletContext.EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_SamplingPercentage = cmdletContext.EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage.Value;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_SamplingPercentage != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling.SamplingPercentage = requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling_evaluationConfig_EvalCriteria_Sampling_SamplingPercentage.Value;
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_SamplingIsNull = false;
            }
             // determine if requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling should be set to null
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_SamplingIsNull)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling = null;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling != null)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria.Sampling = requestEvaluationConfig_evaluationConfig_EvalCriteria_evaluationConfig_EvalCriteria_Sampling;
                requestEvaluationConfig_evaluationConfig_EvalCriteriaIsNull = false;
            }
             // determine if requestEvaluationConfig_evaluationConfig_EvalCriteria should be set to null
            if (requestEvaluationConfig_evaluationConfig_EvalCriteriaIsNull)
            {
                requestEvaluationConfig_evaluationConfig_EvalCriteria = null;
            }
            if (requestEvaluationConfig_evaluationConfig_EvalCriteria != null)
            {
                request.EvaluationConfig.EvalCriteria = requestEvaluationConfig_evaluationConfig_EvalCriteria;
                requestEvaluationConfigIsNull = false;
            }
             // determine if request.EvaluationConfig should be set to null
            if (requestEvaluationConfigIsNull)
            {
                request.EvaluationConfig = null;
            }
            if (cmdletContext.ModelMonitorConfigNameOrArn != null)
            {
                request.ModelMonitorConfigNameOrArn = cmdletContext.ModelMonitorConfigNameOrArn;
            }
            if (cmdletContext.RoleArn != null)
            {
                request.RoleArn = cmdletContext.RoleArn;
            }
            
             // populate ScheduleConfig
            var requestScheduleConfigIsNull = true;
            request.ScheduleConfig = new Amazon.SageMaker.Model.ModelMonitorScheduleConfig();
            System.String requestScheduleConfig_scheduleConfig_ScheduleExpression = null;
            if (cmdletContext.ScheduleConfig_ScheduleExpression != null)
            {
                requestScheduleConfig_scheduleConfig_ScheduleExpression = cmdletContext.ScheduleConfig_ScheduleExpression;
            }
            if (requestScheduleConfig_scheduleConfig_ScheduleExpression != null)
            {
                request.ScheduleConfig.ScheduleExpression = requestScheduleConfig_scheduleConfig_ScheduleExpression;
                requestScheduleConfigIsNull = false;
            }
             // determine if request.ScheduleConfig should be set to null
            if (requestScheduleConfigIsNull)
            {
                request.ScheduleConfig = null;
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
        
        private Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.UpdateModelMonitorConfigRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "UpdateModelMonitorConfig");
            try
            {
                return client.UpdateModelMonitorConfigAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Boolean? Enabled { get; set; }
            public System.String EvaluationConfig_EvalCriteria_EvalCriteriaArn { get; set; }
            public System.String EvaluationConfig_EvalCriteria_EvalCriteriaVersion { get; set; }
            public System.Int32? EvaluationConfig_EvalCriteria_Sampling_MaxRecord { get; set; }
            public System.Double? EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage { get; set; }
            public List<Amazon.SageMaker.Model.EvalCriteriaConfig> EvaluationConfig_EvalCriteriaList { get; set; }
            public System.String ModelMonitorConfigNameOrArn { get; set; }
            public System.String RoleArn { get; set; }
            public System.String ScheduleConfig_ScheduleExpression { get; set; }
            public System.Func<Amazon.SageMaker.Model.UpdateModelMonitorConfigResponse, UpdateSMModelMonitorConfigCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
