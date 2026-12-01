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
using Amazon.Context;
using Amazon.Context.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CTX
{
    /// <summary>
    /// Retrieves ranked context from an agent context for a natural-language question, in
    /// a single response. Send the question as a user message in `messages` and read the
    /// ranked `retrievedContext`. AWS Context searches and traverses the agent context for
    /// you until it has gathered enough context or reaches `maxIterations`. Prefer this over
    /// SearchAgentContext when finding the context needs more than one search or hop. To
    /// stream progress and receive a generated answer, use AgenticRetrieveStream.
    /// </summary>
    [Cmdlet("Invoke", "CTXAgenticRetrieve", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.AgenticRetrieveResponse")]
    [AWSCmdlet("Calls the AWS Context AgenticRetrieve API operation.", Operation = new[] {"AgenticRetrieve"}, SelectReturnType = typeof(Amazon.Context.Model.AgenticRetrieveResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.AgenticRetrieveResponse",
        "This cmdlet returns an Amazon.Context.Model.AgenticRetrieveResponse object containing multiple properties."
    )]
    public partial class InvokeCTXAgenticRetrieveCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// The agent context to retrieve from, by
        /// its ID or ARN.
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
        public System.String AgentContextId { get; set; }
        #endregion
        
        #region Parameter AnalysisConfiguration_EmitTrace
        /// <summary>
        /// <para>
        /// <para>Specifies whether AWS Context stores this call's agent trace for asynchronous analysis.
        /// Absent means ENABLED. A trace is stored only when the agent context's traceAnalysisConfig
        /// also has status and includeContextAgentTraces ENABLED.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.EmitTrace")]
        public Amazon.Context.EmitTrace AnalysisConfiguration_EmitTrace { get; set; }
        #endregion
        
        #region Parameter RetrievalConfiguration_MaxIteration
        /// <summary>
        /// <para>
        /// The maximum number of agent turns, from
        /// 2 to 50. One turn is roughly one round of tool calls and their results. If you omit
        /// it, AWS Context uses 30. The minimum is 2, because the agent needs at least one planning
        /// turn and one acting turn.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RetrievalConfiguration_MaxIterations")]
        public System.Int32? RetrievalConfiguration_MaxIteration { get; set; }
        #endregion
        
        #region Parameter Message
        /// <summary>
        /// <para>
        /// The conversation, as an ordered list of turns.
        /// A single-question caller sends one user message. The list carries multi-turn history
        /// so a follow-up resolves against earlier turns.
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
        [Alias("Messages")]
        public Amazon.Context.Model.Message[] Message { get; set; }
        #endregion
        
        #region Parameter SessionId
        /// <summary>
        /// <para>
        /// Optional. A key that you supply to group related
        /// calls, for example the turns of one conversation, for trace storage and analysis.
        /// Grouping is per account, across agent contexts, so use a value that is unique to each
        /// conversation.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SessionId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.AgenticRetrieveResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.AgenticRetrieveResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentContextId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Invoke-CTXAgenticRetrieve (AgenticRetrieve)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.AgenticRetrieveResponse, InvokeCTXAgenticRetrieveCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AnalysisConfiguration_EmitTrace = this.AnalysisConfiguration_EmitTrace;
            if (this.Message != null)
            {
                context.Message = new List<Amazon.Context.Model.Message>(this.Message);
            }
            #if MODULAR
            if (this.Message == null && ParameterWasBound(nameof(this.Message)))
            {
                WriteWarning("You are passing $null as a value for parameter Message which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RetrievalConfiguration_MaxIteration = this.RetrievalConfiguration_MaxIteration;
            context.SessionId = this.SessionId;
            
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
            var request = new Amazon.Context.Model.AgenticRetrieveRequest();
            
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            
             // populate AnalysisConfiguration
            var requestAnalysisConfigurationIsNull = true;
            request.AnalysisConfiguration = new Amazon.Context.Model.AnalysisConfiguration();
            Amazon.Context.EmitTrace requestAnalysisConfiguration_analysisConfiguration_EmitTrace = null;
            if (cmdletContext.AnalysisConfiguration_EmitTrace != null)
            {
                requestAnalysisConfiguration_analysisConfiguration_EmitTrace = cmdletContext.AnalysisConfiguration_EmitTrace;
            }
            if (requestAnalysisConfiguration_analysisConfiguration_EmitTrace != null)
            {
                request.AnalysisConfiguration.EmitTrace = requestAnalysisConfiguration_analysisConfiguration_EmitTrace;
                requestAnalysisConfigurationIsNull = false;
            }
             // determine if request.AnalysisConfiguration should be set to null
            if (requestAnalysisConfigurationIsNull)
            {
                request.AnalysisConfiguration = null;
            }
            if (cmdletContext.Message != null)
            {
                request.Messages = cmdletContext.Message;
            }
            
             // populate RetrievalConfiguration
            var requestRetrievalConfigurationIsNull = true;
            request.RetrievalConfiguration = new Amazon.Context.Model.RetrievalConfiguration();
            System.Int32? requestRetrievalConfiguration_retrievalConfiguration_MaxIteration = null;
            if (cmdletContext.RetrievalConfiguration_MaxIteration != null)
            {
                requestRetrievalConfiguration_retrievalConfiguration_MaxIteration = cmdletContext.RetrievalConfiguration_MaxIteration.Value;
            }
            if (requestRetrievalConfiguration_retrievalConfiguration_MaxIteration != null)
            {
                request.RetrievalConfiguration.MaxIterations = requestRetrievalConfiguration_retrievalConfiguration_MaxIteration.Value;
                requestRetrievalConfigurationIsNull = false;
            }
             // determine if request.RetrievalConfiguration should be set to null
            if (requestRetrievalConfigurationIsNull)
            {
                request.RetrievalConfiguration = null;
            }
            if (cmdletContext.SessionId != null)
            {
                request.SessionId = cmdletContext.SessionId;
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
        
        private Amazon.Context.Model.AgenticRetrieveResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.AgenticRetrieveRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "AgenticRetrieve");
            try
            {
                return client.AgenticRetrieveAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AgentContextId { get; set; }
            public Amazon.Context.EmitTrace AnalysisConfiguration_EmitTrace { get; set; }
            public List<Amazon.Context.Model.Message> Message { get; set; }
            public System.Int32? RetrievalConfiguration_MaxIteration { get; set; }
            public System.String SessionId { get; set; }
            public System.Func<Amazon.Context.Model.AgenticRetrieveResponse, InvokeCTXAgenticRetrieveCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
