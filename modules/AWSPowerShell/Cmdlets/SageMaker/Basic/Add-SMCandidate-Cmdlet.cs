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
    /// Adds a candidate and its evaluation metrics to a leaderboard, or adds evaluation metrics
    /// to an existing candidate.
    /// 
    ///  
    /// <para>
    /// The candidate configuration (<c>CandidateConfig</c>) identifies the candidate. SageMaker
    /// derives the <c>CandidateId</c> from the configuration, so the same configuration always
    /// produces the same <c>CandidateId</c> on a leaderboard. The display name and labels
    /// aren't part of the identity.
    /// </para><para>
    /// If a candidate with the same configuration already exists on the leaderboard, <c>AddCandidate</c>
    /// updates it as follows:
    /// </para><ul><li><para>
    /// Adds the evaluation metrics in the request to the candidate's existing metrics.
    /// </para></li><li><para>
    /// Replaces the candidate's labels if you specify <c>Labels</c>. If you don't specify
    /// <c>Labels</c>, the existing labels are kept.
    /// </para></li><li><para>
    /// Keeps the existing display name. <c>DisplayName</c> takes effect only when the candidate
    /// is created.
    /// </para></li></ul>
    /// </summary>
    [Cmdlet("Add", "SMCandidate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Amazon SageMaker Service AddCandidate API operation.", Operation = new[] {"AddCandidate"}, SelectReturnType = typeof(Amazon.SageMaker.Model.AddCandidateResponse))]
    [AWSCmdletOutput("System.String or Amazon.SageMaker.Model.AddCandidateResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.SageMaker.Model.AddCandidateResponse) can be returned by specifying '-Select *'."
    )]
    public partial class AddSMCandidateCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CandidateConfig_CustomerModelConfig_DatasetArn
        /// <summary>
        /// <para>
        /// <para>The dataset that the candidate was evaluated on. Optional. Specify the ARN of a SageMaker
        /// hub content <c>DataSet</c>, or the Amazon S3 URI of the dataset.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CandidateConfig_CustomerModelConfig_DatasetArn { get; set; }
        #endregion
        
        #region Parameter CandidateConfig_CustomerModelConfig_Dimension
        /// <summary>
        /// <para>
        /// <para>Additional key-value pairs that define the candidate, such as the retrieval-augmented
        /// generation (RAG) knowledge base, RAG prompt template, and RAG number of results. Dimensions
        /// are part of the candidate's identity: two candidates that differ only in their dimensions
        /// are distinct candidates. Each key can appear at most once.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CandidateConfig_CustomerModelConfig_Dimensions")]
        public Amazon.SageMaker.Model.LeaderboardCandidateDimension[] CandidateConfig_CustomerModelConfig_Dimension { get; set; }
        #endregion
        
        #region Parameter DisplayName
        /// <summary>
        /// <para>
        /// <para>A display name for the candidate. SageMaker uses this value only when it creates the
        /// candidate. If the candidate already exists, SageMaker keeps its existing display name.
        /// The display name can't contain control characters or format characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DisplayName { get; set; }
        #endregion
        
        #region Parameter CandidateConfig_CustomerModelConfig_EvalCriteriaArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the evaluation criteria that the candidate was evaluated with. Specify
        /// the ARN of a SageMaker hub content document of type <c>JsonDoc</c>, optionally with
        /// its version, for example <c>arn:aws:sagemaker:aa-example-3:111122223333:hub-content/my-hub/JsonDoc/my-criteria/1.0.0</c>.
        /// For content in a public hub, the account is <c>aws</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CandidateConfig_CustomerModelConfig_EvalCriteriaArn { get; set; }
        #endregion
        
        #region Parameter EvaluationResult
        /// <summary>
        /// <para>
        /// <para>The evaluation metrics to add to the candidate, grouped by evaluation criterion.</para><para />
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
        [Alias("EvaluationResults")]
        public Amazon.SageMaker.Model.LeaderboardEvaluationResult[] EvaluationResult { get; set; }
        #endregion
        
        #region Parameter Label
        /// <summary>
        /// <para>
        /// <para>Key-value pairs that describe the candidate. Labels aren't part of the candidate's
        /// identity. If the candidate already exists, these labels replace its existing labels.
        /// To remove all labels, specify an empty map. If you don't specify labels, the existing
        /// labels are kept. Label keys and values can contain only Unicode letters, numbers,
        /// spaces, and the following characters: <c>_ . : / = + - @</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Labels")]
        public System.Collections.Hashtable Label { get; set; }
        #endregion
        
        #region Parameter LeaderboardArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the leaderboard to add the candidate to.</para>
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
        public System.String LeaderboardArn { get; set; }
        #endregion
        
        #region Parameter CandidateConfig_CustomerModelConfig_ModelRef
        /// <summary>
        /// <para>
        /// <para>A reference to the model that was evaluated, such as the ARN of a SageMaker model
        /// package or a model identifier.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CandidateConfig_CustomerModelConfig_ModelRef { get; set; }
        #endregion
        
        #region Parameter CandidateConfig_CustomerModelConfig_PromptTemplateArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the prompt template that you use with the model.
        /// Optional. Specify the ARN of a SageMaker hub content document or of an Amazon Bedrock
        /// prompt, such as a prompt version ARN.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CandidateConfig_CustomerModelConfig_PromptTemplateArn { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier for the request. If you don't specify a client
        /// token, the Amazon Web Services SDKs and the Amazon Web Services CLI generate one for
        /// you.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'CandidateId'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.AddCandidateResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.AddCandidateResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "CandidateId";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.LeaderboardArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Add-SMCandidate (AddCandidate)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.AddCandidateResponse, AddSMCandidateCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CandidateConfig_CustomerModelConfig_DatasetArn = this.CandidateConfig_CustomerModelConfig_DatasetArn;
            if (this.CandidateConfig_CustomerModelConfig_Dimension != null)
            {
                context.CandidateConfig_CustomerModelConfig_Dimension = new List<Amazon.SageMaker.Model.LeaderboardCandidateDimension>(this.CandidateConfig_CustomerModelConfig_Dimension);
            }
            context.CandidateConfig_CustomerModelConfig_EvalCriteriaArn = this.CandidateConfig_CustomerModelConfig_EvalCriteriaArn;
            context.CandidateConfig_CustomerModelConfig_ModelRef = this.CandidateConfig_CustomerModelConfig_ModelRef;
            context.CandidateConfig_CustomerModelConfig_PromptTemplateArn = this.CandidateConfig_CustomerModelConfig_PromptTemplateArn;
            context.ClientToken = this.ClientToken;
            context.DisplayName = this.DisplayName;
            if (this.EvaluationResult != null)
            {
                context.EvaluationResult = new List<Amazon.SageMaker.Model.LeaderboardEvaluationResult>(this.EvaluationResult);
            }
            #if MODULAR
            if (this.EvaluationResult == null && ParameterWasBound(nameof(this.EvaluationResult)))
            {
                WriteWarning("You are passing $null as a value for parameter EvaluationResult which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Label != null)
            {
                context.Label = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Label.Keys)
                {
                    context.Label.Add((String)hashKey, (System.String)(this.Label[hashKey]));
                }
            }
            context.LeaderboardArn = this.LeaderboardArn;
            #if MODULAR
            if (this.LeaderboardArn == null && ParameterWasBound(nameof(this.LeaderboardArn)))
            {
                WriteWarning("You are passing $null as a value for parameter LeaderboardArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SageMaker.Model.AddCandidateRequest();
            
            
             // populate CandidateConfig
            var requestCandidateConfigIsNull = true;
            request.CandidateConfig = new Amazon.SageMaker.Model.LeaderboardCandidateConfig();
            Amazon.SageMaker.Model.LeaderboardCustomerModelConfig requestCandidateConfig_candidateConfig_CustomerModelConfig = null;
            
             // populate CustomerModelConfig
            var requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull = true;
            requestCandidateConfig_candidateConfig_CustomerModelConfig = new Amazon.SageMaker.Model.LeaderboardCustomerModelConfig();
            System.String requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_DatasetArn = null;
            if (cmdletContext.CandidateConfig_CustomerModelConfig_DatasetArn != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_DatasetArn = cmdletContext.CandidateConfig_CustomerModelConfig_DatasetArn;
            }
            if (requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_DatasetArn != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig.DatasetArn = requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_DatasetArn;
                requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull = false;
            }
            List<Amazon.SageMaker.Model.LeaderboardCandidateDimension> requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_Dimension = null;
            if (cmdletContext.CandidateConfig_CustomerModelConfig_Dimension != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_Dimension = cmdletContext.CandidateConfig_CustomerModelConfig_Dimension;
            }
            if (requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_Dimension != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig.Dimensions = requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_Dimension;
                requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull = false;
            }
            System.String requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_EvalCriteriaArn = null;
            if (cmdletContext.CandidateConfig_CustomerModelConfig_EvalCriteriaArn != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_EvalCriteriaArn = cmdletContext.CandidateConfig_CustomerModelConfig_EvalCriteriaArn;
            }
            if (requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_EvalCriteriaArn != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig.EvalCriteriaArn = requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_EvalCriteriaArn;
                requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull = false;
            }
            System.String requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_ModelRef = null;
            if (cmdletContext.CandidateConfig_CustomerModelConfig_ModelRef != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_ModelRef = cmdletContext.CandidateConfig_CustomerModelConfig_ModelRef;
            }
            if (requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_ModelRef != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig.ModelRef = requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_ModelRef;
                requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull = false;
            }
            System.String requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_PromptTemplateArn = null;
            if (cmdletContext.CandidateConfig_CustomerModelConfig_PromptTemplateArn != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_PromptTemplateArn = cmdletContext.CandidateConfig_CustomerModelConfig_PromptTemplateArn;
            }
            if (requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_PromptTemplateArn != null)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig.PromptTemplateArn = requestCandidateConfig_candidateConfig_CustomerModelConfig_candidateConfig_CustomerModelConfig_PromptTemplateArn;
                requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull = false;
            }
             // determine if requestCandidateConfig_candidateConfig_CustomerModelConfig should be set to null
            if (requestCandidateConfig_candidateConfig_CustomerModelConfigIsNull)
            {
                requestCandidateConfig_candidateConfig_CustomerModelConfig = null;
            }
            if (requestCandidateConfig_candidateConfig_CustomerModelConfig != null)
            {
                request.CandidateConfig.CustomerModelConfig = requestCandidateConfig_candidateConfig_CustomerModelConfig;
                requestCandidateConfigIsNull = false;
            }
             // determine if request.CandidateConfig should be set to null
            if (requestCandidateConfigIsNull)
            {
                request.CandidateConfig = null;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DisplayName != null)
            {
                request.DisplayName = cmdletContext.DisplayName;
            }
            if (cmdletContext.EvaluationResult != null)
            {
                request.EvaluationResults = cmdletContext.EvaluationResult;
            }
            if (cmdletContext.Label != null)
            {
                request.Labels = cmdletContext.Label;
            }
            if (cmdletContext.LeaderboardArn != null)
            {
                request.LeaderboardArn = cmdletContext.LeaderboardArn;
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
        
        private Amazon.SageMaker.Model.AddCandidateResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.AddCandidateRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "AddCandidate");
            try
            {
                return client.AddCandidateAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CandidateConfig_CustomerModelConfig_DatasetArn { get; set; }
            public List<Amazon.SageMaker.Model.LeaderboardCandidateDimension> CandidateConfig_CustomerModelConfig_Dimension { get; set; }
            public System.String CandidateConfig_CustomerModelConfig_EvalCriteriaArn { get; set; }
            public System.String CandidateConfig_CustomerModelConfig_ModelRef { get; set; }
            public System.String CandidateConfig_CustomerModelConfig_PromptTemplateArn { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DisplayName { get; set; }
            public List<Amazon.SageMaker.Model.LeaderboardEvaluationResult> EvaluationResult { get; set; }
            public Dictionary<System.String, System.String> Label { get; set; }
            public System.String LeaderboardArn { get; set; }
            public System.Func<Amazon.SageMaker.Model.AddCandidateResponse, AddSMCandidateCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.CandidateId;
        }
        
    }
}
