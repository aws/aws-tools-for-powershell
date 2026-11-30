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
    /// Creates a model monitor configuration.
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
    [Cmdlet("New", "SMModelMonitorConfig", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Amazon SageMaker Service CreateModelMonitorConfig API operation.", Operation = new[] {"CreateModelMonitorConfig"}, SelectReturnType = typeof(Amazon.SageMaker.Model.CreateModelMonitorConfigResponse))]
    [AWSCmdletOutput("System.String or Amazon.SageMaker.Model.CreateModelMonitorConfigResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.SageMaker.Model.CreateModelMonitorConfigResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewSMModelMonitorConfigCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter MonitoringSource_SageMakerEndpoint_EndpointName
        /// <summary>
        /// <para>
        /// <para>The name of the endpoint.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MonitoringSource_SageMakerEndpoint_EndpointName { get; set; }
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
        
        #region Parameter MonitoringSource_BedrockModel_ModelId
        /// <summary>
        /// <para>
        /// <para>The ID of the Amazon Bedrock model.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MonitoringSource_BedrockModel_ModelId { get; set; }
        #endregion
        
        #region Parameter ModelMonitorConfigName
        /// <summary>
        /// <para>
        /// <para>The name of the model monitor configuration.</para>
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
        public System.String ModelMonitorConfigName { get; set; }
        #endregion
        
        #region Parameter MonitoringSource_BedrockModel_RequestMetadata
        /// <summary>
        /// <para>
        /// <para>Limits monitoring to the model invocations that carry these Amazon Bedrock request
        /// metadata entries. For more information, see <a href="https://docs.aws.amazon.com/bedrock/latest/userguide/cost-mgmt-request-metadata.html">request
        /// metadata</a> in the <i>Amazon Bedrock User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable MonitoringSource_BedrockModel_RequestMetadata { get; set; }
        #endregion
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the IAM role that the model monitor configuration
        /// uses.</para>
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
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String ScheduleConfig_ScheduleExpression { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>A list of key-value pairs to apply to the model monitor configuration. For information
        /// about tagging, see <a href="https://docs.aws.amazon.com/general/latest/gr/aws_tagging.html">Tagging
        /// Amazon Web Services resources</a> in the <i>Amazon Web Services General Reference</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.SageMaker.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter MonitoringSource_SageMakerEndpoint_VariantName
        /// <summary>
        /// <para>
        /// <para>The name of the production variant on the endpoint.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String MonitoringSource_SageMakerEndpoint_VariantName { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'ModelMonitorConfigArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.CreateModelMonitorConfigResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.CreateModelMonitorConfigResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "ModelMonitorConfigArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ModelMonitorConfigName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SMModelMonitorConfig (CreateModelMonitorConfig)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.CreateModelMonitorConfigResponse, NewSMModelMonitorConfigCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.EvaluationConfig_EvalCriteria_EvalCriteriaArn = this.EvaluationConfig_EvalCriteria_EvalCriteriaArn;
            context.EvaluationConfig_EvalCriteria_EvalCriteriaVersion = this.EvaluationConfig_EvalCriteria_EvalCriteriaVersion;
            context.EvaluationConfig_EvalCriteria_Sampling_MaxRecord = this.EvaluationConfig_EvalCriteria_Sampling_MaxRecord;
            context.EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage = this.EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage;
            if (this.EvaluationConfig_EvalCriteriaList != null)
            {
                context.EvaluationConfig_EvalCriteriaList = new List<Amazon.SageMaker.Model.EvalCriteriaConfig>(this.EvaluationConfig_EvalCriteriaList);
            }
            context.ModelMonitorConfigName = this.ModelMonitorConfigName;
            #if MODULAR
            if (this.ModelMonitorConfigName == null && ParameterWasBound(nameof(this.ModelMonitorConfigName)))
            {
                WriteWarning("You are passing $null as a value for parameter ModelMonitorConfigName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MonitoringSource_BedrockModel_ModelId = this.MonitoringSource_BedrockModel_ModelId;
            if (this.MonitoringSource_BedrockModel_RequestMetadata != null)
            {
                context.MonitoringSource_BedrockModel_RequestMetadata = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.MonitoringSource_BedrockModel_RequestMetadata.Keys)
                {
                    context.MonitoringSource_BedrockModel_RequestMetadata.Add((String)hashKey, (System.String)(this.MonitoringSource_BedrockModel_RequestMetadata[hashKey]));
                }
            }
            context.MonitoringSource_SageMakerEndpoint_EndpointName = this.MonitoringSource_SageMakerEndpoint_EndpointName;
            context.MonitoringSource_SageMakerEndpoint_VariantName = this.MonitoringSource_SageMakerEndpoint_VariantName;
            context.RoleArn = this.RoleArn;
            #if MODULAR
            if (this.RoleArn == null && ParameterWasBound(nameof(this.RoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter RoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ScheduleConfig_ScheduleExpression = this.ScheduleConfig_ScheduleExpression;
            #if MODULAR
            if (this.ScheduleConfig_ScheduleExpression == null && ParameterWasBound(nameof(this.ScheduleConfig_ScheduleExpression)))
            {
                WriteWarning("You are passing $null as a value for parameter ScheduleConfig_ScheduleExpression which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.SageMaker.Model.Tag>(this.Tag);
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
            var request = new Amazon.SageMaker.Model.CreateModelMonitorConfigRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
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
            if (cmdletContext.ModelMonitorConfigName != null)
            {
                request.ModelMonitorConfigName = cmdletContext.ModelMonitorConfigName;
            }
            
             // populate MonitoringSource
            var requestMonitoringSourceIsNull = true;
            request.MonitoringSource = new Amazon.SageMaker.Model.MonitoringSource();
            Amazon.SageMaker.Model.BedrockModelSource requestMonitoringSource_monitoringSource_BedrockModel = null;
            
             // populate BedrockModel
            var requestMonitoringSource_monitoringSource_BedrockModelIsNull = true;
            requestMonitoringSource_monitoringSource_BedrockModel = new Amazon.SageMaker.Model.BedrockModelSource();
            System.String requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_ModelId = null;
            if (cmdletContext.MonitoringSource_BedrockModel_ModelId != null)
            {
                requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_ModelId = cmdletContext.MonitoringSource_BedrockModel_ModelId;
            }
            if (requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_ModelId != null)
            {
                requestMonitoringSource_monitoringSource_BedrockModel.ModelId = requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_ModelId;
                requestMonitoringSource_monitoringSource_BedrockModelIsNull = false;
            }
            Dictionary<System.String, System.String> requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_RequestMetadata = null;
            if (cmdletContext.MonitoringSource_BedrockModel_RequestMetadata != null)
            {
                requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_RequestMetadata = cmdletContext.MonitoringSource_BedrockModel_RequestMetadata;
            }
            if (requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_RequestMetadata != null)
            {
                requestMonitoringSource_monitoringSource_BedrockModel.RequestMetadata = requestMonitoringSource_monitoringSource_BedrockModel_monitoringSource_BedrockModel_RequestMetadata;
                requestMonitoringSource_monitoringSource_BedrockModelIsNull = false;
            }
             // determine if requestMonitoringSource_monitoringSource_BedrockModel should be set to null
            if (requestMonitoringSource_monitoringSource_BedrockModelIsNull)
            {
                requestMonitoringSource_monitoringSource_BedrockModel = null;
            }
            if (requestMonitoringSource_monitoringSource_BedrockModel != null)
            {
                request.MonitoringSource.BedrockModel = requestMonitoringSource_monitoringSource_BedrockModel;
                requestMonitoringSourceIsNull = false;
            }
            Amazon.SageMaker.Model.SageMakerEndpointSource requestMonitoringSource_monitoringSource_SageMakerEndpoint = null;
            
             // populate SageMakerEndpoint
            var requestMonitoringSource_monitoringSource_SageMakerEndpointIsNull = true;
            requestMonitoringSource_monitoringSource_SageMakerEndpoint = new Amazon.SageMaker.Model.SageMakerEndpointSource();
            System.String requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_EndpointName = null;
            if (cmdletContext.MonitoringSource_SageMakerEndpoint_EndpointName != null)
            {
                requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_EndpointName = cmdletContext.MonitoringSource_SageMakerEndpoint_EndpointName;
            }
            if (requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_EndpointName != null)
            {
                requestMonitoringSource_monitoringSource_SageMakerEndpoint.EndpointName = requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_EndpointName;
                requestMonitoringSource_monitoringSource_SageMakerEndpointIsNull = false;
            }
            System.String requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_VariantName = null;
            if (cmdletContext.MonitoringSource_SageMakerEndpoint_VariantName != null)
            {
                requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_VariantName = cmdletContext.MonitoringSource_SageMakerEndpoint_VariantName;
            }
            if (requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_VariantName != null)
            {
                requestMonitoringSource_monitoringSource_SageMakerEndpoint.VariantName = requestMonitoringSource_monitoringSource_SageMakerEndpoint_monitoringSource_SageMakerEndpoint_VariantName;
                requestMonitoringSource_monitoringSource_SageMakerEndpointIsNull = false;
            }
             // determine if requestMonitoringSource_monitoringSource_SageMakerEndpoint should be set to null
            if (requestMonitoringSource_monitoringSource_SageMakerEndpointIsNull)
            {
                requestMonitoringSource_monitoringSource_SageMakerEndpoint = null;
            }
            if (requestMonitoringSource_monitoringSource_SageMakerEndpoint != null)
            {
                request.MonitoringSource.SageMakerEndpoint = requestMonitoringSource_monitoringSource_SageMakerEndpoint;
                requestMonitoringSourceIsNull = false;
            }
             // determine if request.MonitoringSource should be set to null
            if (requestMonitoringSourceIsNull)
            {
                request.MonitoringSource = null;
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
        
        private Amazon.SageMaker.Model.CreateModelMonitorConfigResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.CreateModelMonitorConfigRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "CreateModelMonitorConfig");
            try
            {
                return client.CreateModelMonitorConfigAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String EvaluationConfig_EvalCriteria_EvalCriteriaArn { get; set; }
            public System.String EvaluationConfig_EvalCriteria_EvalCriteriaVersion { get; set; }
            public System.Int32? EvaluationConfig_EvalCriteria_Sampling_MaxRecord { get; set; }
            public System.Double? EvaluationConfig_EvalCriteria_Sampling_SamplingPercentage { get; set; }
            public List<Amazon.SageMaker.Model.EvalCriteriaConfig> EvaluationConfig_EvalCriteriaList { get; set; }
            public System.String ModelMonitorConfigName { get; set; }
            public System.String MonitoringSource_BedrockModel_ModelId { get; set; }
            public Dictionary<System.String, System.String> MonitoringSource_BedrockModel_RequestMetadata { get; set; }
            public System.String MonitoringSource_SageMakerEndpoint_EndpointName { get; set; }
            public System.String MonitoringSource_SageMakerEndpoint_VariantName { get; set; }
            public System.String RoleArn { get; set; }
            public System.String ScheduleConfig_ScheduleExpression { get; set; }
            public List<Amazon.SageMaker.Model.Tag> Tag { get; set; }
            public System.Func<Amazon.SageMaker.Model.CreateModelMonitorConfigResponse, NewSMModelMonitorConfigCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.ModelMonitorConfigArn;
        }
        
    }
}
