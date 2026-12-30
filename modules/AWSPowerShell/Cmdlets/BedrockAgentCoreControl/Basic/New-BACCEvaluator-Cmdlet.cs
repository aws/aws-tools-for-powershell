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
using Amazon.BedrockAgentCoreControl;
using Amazon.BedrockAgentCoreControl.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.BACC
{
    /// <summary>
    /// Creates a custom evaluator for agent quality assessment. Custom evaluators can use
    /// either LLM-as-a-Judge configurations with user-defined prompts, rating scales, and
    /// model settings, or code-based configurations with customer-managed Lambda functions
    /// to evaluate agent performance at tool call, trace, or session levels.
    /// </summary>
    [Cmdlet("New", "BACCEvaluator", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore Control CreateEvaluator API operation.", Operation = new[] {"CreateEvaluator"}, SelectReturnType = typeof(Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse",
        "This cmdlet returns an Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse object containing multiple properties."
    )]
    public partial class NewBACCEvaluatorCmdlet : AmazonBedrockAgentCoreControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField
        /// <summary>
        /// <para>
        /// <para> Additional model-specific request fields to customize model behavior beyond the standard
        /// inference configuration. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestFields")]
        public System.Management.Automation.PSObject EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField { get; set; }
        #endregion
        
        #region Parameter BedrockEvaluatorModelConfig_AdditionalModelRequestField
        /// <summary>
        /// <para>
        /// <para> Additional model-specific request fields to customize model behavior beyond the standard
        /// inference configuration. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestFields")]
        public System.Management.Automation.PSObject BedrockEvaluatorModelConfig_AdditionalModelRequestField { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_BaseEvaluatorId
        /// <summary>
        /// <para>
        /// <para> The identifier of the base evaluator whose logic to run (a <c>Builtin.*</c> or <c>ThirdParty.*</c>
        /// evaluator). </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_Derived_BaseEvaluatorId { get; set; }
        #endregion
        
        #region Parameter RatingScale_Categorical
        /// <summary>
        /// <para>
        /// <para> The categorical rating scale with named categories and definitions for qualitative
        /// evaluation. </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_RatingScale_Categorical")]
        public Amazon.BedrockAgentCoreControl.Model.CategoricalScaleDefinition[] RatingScale_Categorical { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para> The description of the evaluator that explains its purpose and evaluation criteria.
        /// </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort
        /// <summary>
        /// <para>
        /// <para> The level of reasoning effort the model applies when generating a response. For supported
        /// values, see the model provider's documentation. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort
        /// <summary>
        /// <para>
        /// <para> The level of reasoning effort the model applies when generating a response. For supported
        /// values, see the model provider's documentation. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort { get; set; }
        #endregion
        
        #region Parameter EvaluatorName
        /// <summary>
        /// <para>
        /// <para> The name of the evaluator. Must be unique within your account. </para>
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
        public System.String EvaluatorName { get; set; }
        #endregion
        
        #region Parameter LlmAsAJudge_Instruction
        /// <summary>
        /// <para>
        /// <para> The evaluation instructions that guide the language model in assessing agent performance,
        /// including criteria and evaluation guidelines. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_Instructions")]
        public System.String LlmAsAJudge_Instruction { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// <para> The Amazon Resource Name (ARN) of a customer managed KMS key to use for encrypting
        /// sensitive evaluator data, including instructions and rating scale. If you don't specify
        /// a KMS key, the evaluator data is encrypted with an Amazon Web Services owned key.
        /// Only symmetric encryption KMS keys are supported. For more information, see <a href="https://docs.aws.amazon.com/bedrock-agentcore/latest/devguide/evaluations-encryption.html">Encryption
        /// at rest for AgentCore Evaluations</a>. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn
        /// <summary>
        /// <para>
        /// <para> The Amazon Resource Name (ARN) of the Lambda function that implements the evaluation
        /// logic. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond
        /// <summary>
        /// <para>
        /// <para> The timeout in seconds for the Lambda function invocation. Defaults to 60. Must be
        /// between 1 and 300. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSeconds")]
        public System.Int32? EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond { get; set; }
        #endregion
        
        #region Parameter Level
        /// <summary>
        /// <para>
        /// <para> The evaluation level that determines the scope of evaluation. Valid values are <c>TOOL_CALL</c>
        /// for individual tool invocations, <c>TRACE</c> for single request-response interactions,
        /// or <c>SESSION</c> for entire conversation sessions. </para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.EvaluatorLevel")]
        public Amazon.BedrockAgentCoreControl.EvaluatorLevel Level { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken
        /// <summary>
        /// <para>
        /// <para> The maximum number of tokens to generate in the model response, including visible
        /// output and reasoning tokens. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputTokens")]
        public System.Int32? EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken
        /// <summary>
        /// <para>
        /// <para> The maximum number of tokens to generate in the model response, including visible
        /// output and reasoning tokens. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputTokens")]
        public System.Int32? EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken
        /// <summary>
        /// <para>
        /// <para> The maximum number of tokens to generate in the model response during evaluation.
        /// </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxTokens")]
        public System.Int32? EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken { get; set; }
        #endregion
        
        #region Parameter InferenceConfig_MaxToken
        /// <summary>
        /// <para>
        /// <para> The maximum number of tokens to generate in the model response during evaluation.
        /// </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxTokens")]
        public System.Int32? InferenceConfig_MaxToken { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode
        /// <summary>
        /// <para>
        /// <para> The prompt caching mode for the evaluator's model calls. Valid values are:</para><ul><li><para><c>MODEL_DEFAULT</c> – The service doesn't add cache points, and the model's own
        /// caching behavior applies.</para></li><li><para><c>SERVICE_MANAGED</c> – The service manages prompt caching for the evaluator's model
        /// calls.</para></li><li><para><c>DISABLED</c> – The service turns off prompt caching for models that support it.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PromptCachingMode")]
        public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode
        /// <summary>
        /// <para>
        /// <para> The prompt caching mode for the evaluator's model calls. Valid values are:</para><ul><li><para><c>MODEL_DEFAULT</c> – The service doesn't add cache points, and the model's own
        /// caching behavior applies.</para></li><li><para><c>SERVICE_MANAGED</c> – The service manages prompt caching for the evaluator's model
        /// calls.</para></li><li><para><c>DISABLED</c> – The service turns off prompt caching for models that support it.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PromptCachingMode")]
        public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode
        /// <summary>
        /// <para>
        /// <para> The prompt caching mode for the evaluator's model calls. Valid values are:</para><ul><li><para><c>MODEL_DEFAULT</c> – The service doesn't add cache points, and the model's own
        /// caching behavior applies.</para></li><li><para><c>SERVICE_MANAGED</c> – The service manages prompt caching for the evaluator's model
        /// calls.</para></li><li><para><c>DISABLED</c> – The service turns off prompt caching for models that support it.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PromptCachingMode")]
        public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode
        /// <summary>
        /// <para>
        /// <para> The prompt caching mode for the evaluator's model calls. Valid values are:</para><ul><li><para><c>MODEL_DEFAULT</c> – The service doesn't add cache points, and the model's own
        /// caching behavior applies.</para></li><li><para><c>SERVICE_MANAGED</c> – The service manages prompt caching for the evaluator's model
        /// calls.</para></li><li><para><c>DISABLED</c> – The service turns off prompt caching for models that support it.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PromptCachingMode")]
        public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId
        /// <summary>
        /// <para>
        /// <para> The identifier of the Amazon Bedrock model to use for evaluation. Must be a supported
        /// foundation model available in your region. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId
        /// <summary>
        /// <para>
        /// <para> The identifier of the model to use for evaluation. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId { get; set; }
        #endregion
        
        #region Parameter BedrockEvaluatorModelConfig_ModelId
        /// <summary>
        /// <para>
        /// <para> The identifier of the Amazon Bedrock model to use for evaluation. Must be a supported
        /// foundation model available in your region. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_ModelId")]
        public System.String BedrockEvaluatorModelConfig_ModelId { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId
        /// <summary>
        /// <para>
        /// <para> The identifier of the model to use for evaluation. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional
        /// <summary>
        /// <para>
        /// <para> A list of dimensions that lets an LLM-as-a-judge evaluator score several dimensions
        /// of the same target in a single evaluation. Each dimension has its own instruction
        /// and rating scale, and produces its own result. </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.BedrockAgentCoreControl.Model.EvaluationDimension[] EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional { get; set; }
        #endregion
        
        #region Parameter RatingScale_Numerical
        /// <summary>
        /// <para>
        /// <para> The numerical rating scale with defined score values and descriptions for quantitative
        /// evaluation. </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_RatingScale_Numerical")]
        public Amazon.BedrockAgentCoreControl.Model.NumericalScaleDefinition[] RatingScale_Numerical { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence
        /// <summary>
        /// <para>
        /// <para> The list of sequences that will cause the model to stop generating tokens when encountered.
        /// </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequences")]
        public System.String[] EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence { get; set; }
        #endregion
        
        #region Parameter InferenceConfig_StopSequence
        /// <summary>
        /// <para>
        /// <para> The list of sequences that will cause the model to stop generating tokens when encountered.
        /// </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequences")]
        public System.String[] InferenceConfig_StopSequence { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>A map of tag keys and values to assign to an AgentCore Evaluator. Tags enable you
        /// to categorize your resources in different ways, for example, by purpose, owner, or
        /// environment.</para><para />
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
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature
        /// <summary>
        /// <para>
        /// <para> The temperature value that controls randomness in the model's responses. Lower values
        /// produce more deterministic outputs. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Single? EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature
        /// <summary>
        /// <para>
        /// <para> The temperature value that controls randomness in the model's responses. Lower values
        /// produce more deterministic outputs. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Single? EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature { get; set; }
        #endregion
        
        #region Parameter InferenceConfig_Temperature
        /// <summary>
        /// <para>
        /// <para> The temperature value that controls randomness in the model's responses. Lower values
        /// produce more deterministic outputs. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature")]
        public System.Single? InferenceConfig_Temperature { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature
        /// <summary>
        /// <para>
        /// <para> The temperature value that controls randomness in the model's responses. Lower values
        /// produce more deterministic outputs. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Single? EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP
        /// <summary>
        /// <para>
        /// <para> The top-p sampling parameter that controls the diversity of the model's responses
        /// by limiting the cumulative probability of token choices. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Single? EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP
        /// <summary>
        /// <para>
        /// <para> The top-p sampling parameter that controls the diversity of the model's responses
        /// by limiting the cumulative probability of token choices. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Single? EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP { get; set; }
        #endregion
        
        #region Parameter InferenceConfig_TopP
        /// <summary>
        /// <para>
        /// <para> The top-p sampling parameter that controls the diversity of the model's responses
        /// by limiting the cumulative probability of token choices. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP")]
        public System.Single? InferenceConfig_TopP { get; set; }
        #endregion
        
        #region Parameter EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP
        /// <summary>
        /// <para>
        /// <para> The top-p sampling parameter that controls the diversity of the model's responses
        /// by limiting the cumulative probability of token choices. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Single? EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier to ensure that the API request completes no more
        /// than one time. If you don't specify this field, a value is randomly generated for
        /// you. If this token matches a previous request, the service ignores the request, but
        /// doesn't return an error. For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/Run_Instance_Idempotency.html">Ensuring
        /// idempotency</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EvaluatorName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-BACCEvaluator (CreateEvaluator)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse, NewBACCEvaluatorCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn = this.EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn;
            context.EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond = this.EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond;
            context.EvaluatorConfig_Derived_BaseEvaluatorId = this.EvaluatorConfig_Derived_BaseEvaluatorId;
            context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField = this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField;
            context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken = this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken;
            if (this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence != null)
            {
                context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence = new List<System.String>(this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence);
            }
            context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature = this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature;
            context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP = this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP;
            context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId = this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId;
            context.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode = this.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode;
            context.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken = this.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken;
            context.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId = this.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId;
            context.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode = this.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode;
            context.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort = this.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort;
            context.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature = this.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature;
            context.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP = this.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP;
            context.LlmAsAJudge_Instruction = this.LlmAsAJudge_Instruction;
            context.BedrockEvaluatorModelConfig_AdditionalModelRequestField = this.BedrockEvaluatorModelConfig_AdditionalModelRequestField;
            context.InferenceConfig_MaxToken = this.InferenceConfig_MaxToken;
            if (this.InferenceConfig_StopSequence != null)
            {
                context.InferenceConfig_StopSequence = new List<System.String>(this.InferenceConfig_StopSequence);
            }
            context.InferenceConfig_Temperature = this.InferenceConfig_Temperature;
            context.InferenceConfig_TopP = this.InferenceConfig_TopP;
            context.BedrockEvaluatorModelConfig_ModelId = this.BedrockEvaluatorModelConfig_ModelId;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature;
            context.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP = this.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP;
            if (this.RatingScale_Categorical != null)
            {
                context.RatingScale_Categorical = new List<Amazon.BedrockAgentCoreControl.Model.CategoricalScaleDefinition>(this.RatingScale_Categorical);
            }
            if (this.EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional != null)
            {
                context.EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional = new List<Amazon.BedrockAgentCoreControl.Model.EvaluationDimension>(this.EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional);
            }
            if (this.RatingScale_Numerical != null)
            {
                context.RatingScale_Numerical = new List<Amazon.BedrockAgentCoreControl.Model.NumericalScaleDefinition>(this.RatingScale_Numerical);
            }
            context.EvaluatorName = this.EvaluatorName;
            #if MODULAR
            if (this.EvaluatorName == null && ParameterWasBound(nameof(this.EvaluatorName)))
            {
                WriteWarning("You are passing $null as a value for parameter EvaluatorName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.KmsKeyArn = this.KmsKeyArn;
            context.Level = this.Level;
            #if MODULAR
            if (this.Level == null && ParameterWasBound(nameof(this.Level)))
            {
                WriteWarning("You are passing $null as a value for parameter Level which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate EvaluatorConfig
            var requestEvaluatorConfigIsNull = true;
            request.EvaluatorConfig = new Amazon.BedrockAgentCoreControl.Model.EvaluatorConfig();
            Amazon.BedrockAgentCoreControl.Model.CodeBasedEvaluatorConfig requestEvaluatorConfig_evaluatorConfig_CodeBased = null;
            
             // populate CodeBased
            var requestEvaluatorConfig_evaluatorConfig_CodeBasedIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_CodeBased = new Amazon.BedrockAgentCoreControl.Model.CodeBasedEvaluatorConfig();
            Amazon.BedrockAgentCoreControl.Model.LambdaEvaluatorConfig requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig = null;
            
             // populate LambdaConfig
            var requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig = new Amazon.BedrockAgentCoreControl.Model.LambdaEvaluatorConfig();
            System.String requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaArn = null;
            if (cmdletContext.EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn != null)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaArn = cmdletContext.EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn;
            }
            if (requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaArn != null)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig.LambdaArn = requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaArn;
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfigIsNull = false;
            }
            System.Int32? requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond = null;
            if (cmdletContext.EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond != null)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond = cmdletContext.EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond != null)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig.LambdaTimeoutInSeconds = requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig_evaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond.Value;
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased.LambdaConfig = requestEvaluatorConfig_evaluatorConfig_CodeBased_evaluatorConfig_CodeBased_LambdaConfig;
                requestEvaluatorConfig_evaluatorConfig_CodeBasedIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_CodeBased should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_CodeBasedIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_CodeBased = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_CodeBased != null)
            {
                request.EvaluatorConfig.CodeBased = requestEvaluatorConfig_evaluatorConfig_CodeBased;
                requestEvaluatorConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.DerivedEvaluatorConfig requestEvaluatorConfig_evaluatorConfig_Derived = null;
            
             // populate Derived
            var requestEvaluatorConfig_evaluatorConfig_DerivedIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived = new Amazon.BedrockAgentCoreControl.Model.DerivedEvaluatorConfig();
            System.String requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_BaseEvaluatorId = null;
            if (cmdletContext.EvaluatorConfig_Derived_BaseEvaluatorId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_BaseEvaluatorId = cmdletContext.EvaluatorConfig_Derived_BaseEvaluatorId;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_BaseEvaluatorId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived.BaseEvaluatorId = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_BaseEvaluatorId;
                requestEvaluatorConfig_evaluatorConfig_DerivedIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.EvaluatorModelConfig requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig = null;
            
             // populate ModelConfig
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig = new Amazon.BedrockAgentCoreControl.Model.EvaluatorModelConfig();
            Amazon.BedrockAgentCoreControl.Model.BedrockEvaluatorModelConfig requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig = null;
            
             // populate BedrockEvaluatorModelConfig
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig = new Amazon.BedrockAgentCoreControl.Model.BedrockEvaluatorModelConfig();
            Amazon.Runtime.Documents.Document? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField = Amazon.PowerShell.Common.DocumentHelper.ToDocument(cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField);
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig.AdditionalModelRequestFields = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
            System.String requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId = cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig.ModelId = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig = null;
            
             // populate PromptCachingConfig
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig = new Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration();
            Amazon.BedrockAgentCoreControl.PromptCachingMode requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode = cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig.Mode = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig.PromptCachingConfig = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.InferenceConfiguration requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig = null;
            
             // populate InferenceConfig
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig = new Amazon.BedrockAgentCoreControl.Model.InferenceConfiguration();
            System.Int32? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken = cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.MaxTokens = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
            List<System.String> requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence = cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.StopSequences = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature = cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.Temperature = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP = cmdletContext.EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.TopP = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig.InferenceConfig = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig.BedrockEvaluatorModelConfig = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.OpenResponsesEvaluatorModelConfig requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig = null;
            
             // populate ResponsesEvaluatorModelConfig
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig = new Amazon.BedrockAgentCoreControl.Model.OpenResponsesEvaluatorModelConfig();
            System.Int32? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken = cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig.MaxOutputTokens = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            System.String requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId = cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig.ModelId = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature = cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig.Temperature = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP = cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig.TopP = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP.Value;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig = null;
            
             // populate PromptCachingConfig
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig = new Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration();
            Amazon.BedrockAgentCoreControl.PromptCachingMode requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode = cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig.Mode = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig.PromptCachingConfig = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ReasoningConfiguration requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning = null;
            
             // populate Reasoning
            var requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ReasoningIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning = new Amazon.BedrockAgentCoreControl.Model.ReasoningConfiguration();
            System.String requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort = null;
            if (cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort = cmdletContext.EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning.Effort = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ReasoningIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ReasoningIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig.Reasoning = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig.ResponsesEvaluatorModelConfig = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig_evaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig;
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived.ModelConfig = requestEvaluatorConfig_evaluatorConfig_Derived_evaluatorConfig_Derived_ModelConfig;
                requestEvaluatorConfig_evaluatorConfig_DerivedIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_Derived should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_DerivedIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_Derived = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_Derived != null)
            {
                request.EvaluatorConfig.Derived = requestEvaluatorConfig_evaluatorConfig_Derived;
                requestEvaluatorConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.LlmAsAJudgeEvaluatorConfig requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge = null;
            
             // populate LlmAsAJudge
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudgeIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge = new Amazon.BedrockAgentCoreControl.Model.LlmAsAJudgeEvaluatorConfig();
            System.String requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_llmAsAJudge_Instruction = null;
            if (cmdletContext.LlmAsAJudge_Instruction != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_llmAsAJudge_Instruction = cmdletContext.LlmAsAJudge_Instruction;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_llmAsAJudge_Instruction != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge.Instructions = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_llmAsAJudge_Instruction;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudgeIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.EvaluatorModelConfig requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig = null;
            
             // populate ModelConfig
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig = new Amazon.BedrockAgentCoreControl.Model.EvaluatorModelConfig();
            Amazon.BedrockAgentCoreControl.Model.BedrockEvaluatorModelConfig requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig = null;
            
             // populate BedrockEvaluatorModelConfig
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig = new Amazon.BedrockAgentCoreControl.Model.BedrockEvaluatorModelConfig();
            Amazon.Runtime.Documents.Document? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_AdditionalModelRequestField = null;
            if (cmdletContext.BedrockEvaluatorModelConfig_AdditionalModelRequestField != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_AdditionalModelRequestField = Amazon.PowerShell.Common.DocumentHelper.ToDocument(cmdletContext.BedrockEvaluatorModelConfig_AdditionalModelRequestField);
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_AdditionalModelRequestField != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig.AdditionalModelRequestFields = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_AdditionalModelRequestField.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
            System.String requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_ModelId = null;
            if (cmdletContext.BedrockEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_ModelId = cmdletContext.BedrockEvaluatorModelConfig_ModelId;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig.ModelId = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_bedrockEvaluatorModelConfig_ModelId;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig = null;
            
             // populate PromptCachingConfig
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig = new Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration();
            Amazon.BedrockAgentCoreControl.PromptCachingMode requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig.Mode = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig.PromptCachingConfig = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.InferenceConfiguration requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig = null;
            
             // populate InferenceConfig
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig = new Amazon.BedrockAgentCoreControl.Model.InferenceConfiguration();
            System.Int32? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_MaxToken = null;
            if (cmdletContext.InferenceConfig_MaxToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_MaxToken = cmdletContext.InferenceConfig_MaxToken.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_MaxToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.MaxTokens = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_MaxToken.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
            List<System.String> requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_StopSequence = null;
            if (cmdletContext.InferenceConfig_StopSequence != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_StopSequence = cmdletContext.InferenceConfig_StopSequence;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_StopSequence != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.StopSequences = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_StopSequence;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_Temperature = null;
            if (cmdletContext.InferenceConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_Temperature = cmdletContext.InferenceConfig_Temperature.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.Temperature = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_Temperature.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_TopP = null;
            if (cmdletContext.InferenceConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_TopP = cmdletContext.InferenceConfig_TopP.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig.TopP = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_inferenceConfig_TopP.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig.InferenceConfig = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig.BedrockEvaluatorModelConfig = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.OpenResponsesEvaluatorModelConfig requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig = null;
            
             // populate ResponsesEvaluatorModelConfig
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig = new Amazon.BedrockAgentCoreControl.Model.OpenResponsesEvaluatorModelConfig();
            System.Int32? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig.MaxOutputTokens = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            System.String requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig.ModelId = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig.Temperature = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            System.Single? requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP.Value;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig.TopP = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP.Value;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig = null;
            
             // populate PromptCachingConfig
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfigIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig = new Amazon.BedrockAgentCoreControl.Model.PromptCachingConfiguration();
            Amazon.BedrockAgentCoreControl.PromptCachingMode requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig.Mode = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig.PromptCachingConfig = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ReasoningConfiguration requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning = null;
            
             // populate Reasoning
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ReasoningIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning = new Amazon.BedrockAgentCoreControl.Model.ReasoningConfiguration();
            System.String requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort = cmdletContext.EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning.Effort = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ReasoningIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ReasoningIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig.Reasoning = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig.ResponsesEvaluatorModelConfig = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig_evaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfigIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfigIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge.ModelConfig = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_ModelConfig;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudgeIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.RatingScale requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale = null;
            
             // populate RatingScale
            var requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScaleIsNull = true;
            requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale = new Amazon.BedrockAgentCoreControl.Model.RatingScale();
            List<Amazon.BedrockAgentCoreControl.Model.CategoricalScaleDefinition> requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Categorical = null;
            if (cmdletContext.RatingScale_Categorical != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Categorical = cmdletContext.RatingScale_Categorical;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Categorical != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale.Categorical = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Categorical;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScaleIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.EvaluationDimension> requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_evaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional = null;
            if (cmdletContext.EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_evaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional = cmdletContext.EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_evaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale.MultiDimensional = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_evaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScaleIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.NumericalScaleDefinition> requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Numerical = null;
            if (cmdletContext.RatingScale_Numerical != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Numerical = cmdletContext.RatingScale_Numerical;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Numerical != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale.Numerical = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale_ratingScale_Numerical;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScaleIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScaleIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale != null)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge.RatingScale = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge_evaluatorConfig_LlmAsAJudge_RatingScale;
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudgeIsNull = false;
            }
             // determine if requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge should be set to null
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudgeIsNull)
            {
                requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge = null;
            }
            if (requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge != null)
            {
                request.EvaluatorConfig.LlmAsAJudge = requestEvaluatorConfig_evaluatorConfig_LlmAsAJudge;
                requestEvaluatorConfigIsNull = false;
            }
             // determine if request.EvaluatorConfig should be set to null
            if (requestEvaluatorConfigIsNull)
            {
                request.EvaluatorConfig = null;
            }
            if (cmdletContext.EvaluatorName != null)
            {
                request.EvaluatorName = cmdletContext.EvaluatorName;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.Level != null)
            {
                request.Level = cmdletContext.Level;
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
        
        private Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse CallAWSServiceOperation(IAmazonBedrockAgentCoreControl client, Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore Control", "CreateEvaluator");
            try
            {
                return client.CreateEvaluatorAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn { get; set; }
            public System.Int32? EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond { get; set; }
            public System.String EvaluatorConfig_Derived_BaseEvaluatorId { get; set; }
            public System.Management.Automation.PSObject EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField { get; set; }
            public System.Int32? EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken { get; set; }
            public List<System.String> EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence { get; set; }
            public System.Single? EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature { get; set; }
            public System.Single? EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP { get; set; }
            public System.String EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId { get; set; }
            public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
            public System.Int32? EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken { get; set; }
            public System.String EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId { get; set; }
            public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
            public System.String EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort { get; set; }
            public System.Single? EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature { get; set; }
            public System.Single? EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP { get; set; }
            public System.String LlmAsAJudge_Instruction { get; set; }
            public System.Management.Automation.PSObject BedrockEvaluatorModelConfig_AdditionalModelRequestField { get; set; }
            public System.Int32? InferenceConfig_MaxToken { get; set; }
            public List<System.String> InferenceConfig_StopSequence { get; set; }
            public System.Single? InferenceConfig_Temperature { get; set; }
            public System.Single? InferenceConfig_TopP { get; set; }
            public System.String BedrockEvaluatorModelConfig_ModelId { get; set; }
            public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
            public System.Int32? EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken { get; set; }
            public System.String EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId { get; set; }
            public Amazon.BedrockAgentCoreControl.PromptCachingMode EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode { get; set; }
            public System.String EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort { get; set; }
            public System.Single? EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature { get; set; }
            public System.Single? EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.CategoricalScaleDefinition> RatingScale_Categorical { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.EvaluationDimension> EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.NumericalScaleDefinition> RatingScale_Numerical { get; set; }
            public System.String EvaluatorName { get; set; }
            public System.String KmsKeyArn { get; set; }
            public Amazon.BedrockAgentCoreControl.EvaluatorLevel Level { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.BedrockAgentCoreControl.Model.CreateEvaluatorResponse, NewBACCEvaluatorCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
