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
    /// Submits an agent's execution traces so that AWS Context can extract reusable knowledge
    /// and skills from them. Call it when an agent finishes a task or session that is worth
    /// learning from. In <c>agentContextArns</c>, name the agent contexts that the traces
    /// are about. AWS Context analyzes the traces for each of them.
    /// 
    ///  
    /// <para>
    /// Each <c>traceDocuments</c> entry is one raw trace document in the trace schema that
    /// <c>format</c> selects. You can send 1–100 documents per call. Each document can be
    /// up to 5 MiB before encoding. If you use an AWS SDK, pass each document's raw bytes.
    /// If you call PutTrace through the agent context's MCP server or another JSON client,
    /// send each document as a base64-encoded string. To send a larger trace, split it across
    /// calls that share a <c>sessionId</c>.
    /// </para><para><c>sessionId</c> groups related calls into one session. If you omit it, AWS Context
    /// generates one and returns it in the response so that you can reuse it.
    /// </para><para>
    /// Each agent context can hold up to 100,000 trace documents. If a request would exceed
    /// this quota, it fails with <c>ServiceQuotaExceededException</c>, and AWS Context stores
    /// no documents. If a request fails for any other reason, AWS Context might have stored
    /// some of its documents. To store the rest without duplicates, retry with the same <c>clientToken</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Write", "CTXTrace", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Context PutTrace API operation.", Operation = new[] {"PutTrace"}, SelectReturnType = typeof(Amazon.Context.Model.PutTraceResponse))]
    [AWSCmdletOutput("System.String or Amazon.Context.Model.PutTraceResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.Context.Model.PutTraceResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteCTXTraceCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessControlConfig_AccessControlList
        /// <summary>
        /// <para>
        /// <para>Entries, each allowing or denying one principal.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Context.Model.AccessControlEntry[] AccessControlConfig_AccessControlList { get; set; }
        #endregion
        
        #region Parameter AgentContextArn
        /// <summary>
        /// <para>
        /// <para>The ARNs of the agent contexts that the traces are about: 1–10 <c>agent-context/</c>
        /// ARNs that name at most 5 distinct agent contexts, in this Region and partition, all
        /// in your account. If you name more, the request fails with <c>ValidationException</c>.
        /// AWS Context authorizes <c>context:PutTrace</c> once for each agent context. If any
        /// authorization is denied, the whole call fails with <c>AccessDeniedException</c>, and
        /// nothing is stored. After authorization, if trace analysis is disabled for an agent
        /// context, the call fails with <c>ValidationException</c>, and nothing is stored.</para><para />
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
        [Alias("AgentContextArns")]
        public System.String[] AgentContextArn { get; set; }
        #endregion
        
        #region Parameter Format
        /// <summary>
        /// <para>
        /// <para>The format of the documents in <c>traceDocuments</c>. Valid values:</para><ul><li><para><c>OTEL</c> - OpenTelemetry traces in OTLP/JSON.</para></li><li><para><c>ANTHROPIC</c> - Claude Code session logs, one log line per document.</para></li><li><para><c>BEDROCK_CONVERSE</c> - Amazon Bedrock Converse messages, one message (<c>role</c>
        /// and <c>content</c>) per document, in conversation order.</para></li><li><para><c>KIRO</c> - Kiro IDE or Kiro CLI session logs.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Context.TraceFormat")]
        public Amazon.Context.TraceFormat Format { get; set; }
        #endregion
        
        #region Parameter SessionId
        /// <summary>
        /// <para>
        /// <para>The agent session this trace belongs to and the grouping key: multiple PutTrace calls
        /// with the same <c>sessionId</c> are one session. Optional. If you omit it, the service
        /// generates one and returns it in the response. It is not the <c>traceId</c>: an OTLP
        /// batch carries many trace_ids under one session.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SessionId { get; set; }
        #endregion
        
        #region Parameter TraceDocument
        /// <summary>
        /// <para>
        /// <para>The raw trace documents, in the trace schema that <c>format</c> selects. You can send
        /// 1–100 documents per call, and each document can be up to 5 MiB (5,242,880 bytes) before
        /// encoding. If you use an AWS SDK, pass each document's raw bytes. If you call PutTrace
        /// through the agent context's MCP server or another JSON client, send each document
        /// as a base64-encoded string.</para><para />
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
        [Alias("TraceDocuments")]
        public System.IO.MemoryStream[] TraceDocument { get; set; }
        #endregion
        
        #region Parameter TraceMetadata
        /// <summary>
        /// <para>
        /// <para>Client-supplied key-value pairs, stored with the traces as-is. The key <c>analysisMode</c>
        /// is reserved. A request that sets it fails with <c>AccessDeniedException</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable TraceMetadata { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>Makes the call idempotent. A retry with the same token and the same request returns
        /// the same <c>sessionId</c> and does not write the traces again. Reusing the token fails
        /// with <c>ValidationException</c> if the request is different, or if another caller
        /// reuses it when <c>accessControlConfig</c> names no entries. A token is honored for
        /// 8 hours after its first use. When <c>accessControlConfig</c> names no entries and
        /// the caller's end user cannot be resolved at the time of the retry, the retry fails
        /// with <c>ValidationException</c> even if the first attempt stored traces. To complete
        /// them, resend with explicit entries under a new token.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'SessionId'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.PutTraceResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.PutTraceResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "SessionId";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentContextArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-CTXTrace (PutTrace)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.PutTraceResponse, WriteCTXTraceCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AccessControlConfig_AccessControlList != null)
            {
                context.AccessControlConfig_AccessControlList = new List<Amazon.Context.Model.AccessControlEntry>(this.AccessControlConfig_AccessControlList);
            }
            if (this.AgentContextArn != null)
            {
                context.AgentContextArn = new List<System.String>(this.AgentContextArn);
            }
            #if MODULAR
            if (this.AgentContextArn == null && ParameterWasBound(nameof(this.AgentContextArn)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.Format = this.Format;
            #if MODULAR
            if (this.Format == null && ParameterWasBound(nameof(this.Format)))
            {
                WriteWarning("You are passing $null as a value for parameter Format which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SessionId = this.SessionId;
            if (this.TraceDocument != null)
            {
                context.TraceDocument = new List<System.IO.MemoryStream>(this.TraceDocument);
            }
            #if MODULAR
            if (this.TraceDocument == null && ParameterWasBound(nameof(this.TraceDocument)))
            {
                WriteWarning("You are passing $null as a value for parameter TraceDocument which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.TraceMetadata != null)
            {
                context.TraceMetadata = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.TraceMetadata.Keys)
                {
                    context.TraceMetadata.Add((String)hashKey, (System.String)(this.TraceMetadata[hashKey]));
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
            var request = new Amazon.Context.Model.PutTraceRequest();
            
            
             // populate AccessControlConfig
            var requestAccessControlConfigIsNull = true;
            request.AccessControlConfig = new Amazon.Context.Model.AccessControlConfig();
            List<Amazon.Context.Model.AccessControlEntry> requestAccessControlConfig_accessControlConfig_AccessControlList = null;
            if (cmdletContext.AccessControlConfig_AccessControlList != null)
            {
                requestAccessControlConfig_accessControlConfig_AccessControlList = cmdletContext.AccessControlConfig_AccessControlList;
            }
            if (requestAccessControlConfig_accessControlConfig_AccessControlList != null)
            {
                request.AccessControlConfig.AccessControlList = requestAccessControlConfig_accessControlConfig_AccessControlList;
                requestAccessControlConfigIsNull = false;
            }
             // determine if request.AccessControlConfig should be set to null
            if (requestAccessControlConfigIsNull)
            {
                request.AccessControlConfig = null;
            }
            if (cmdletContext.AgentContextArn != null)
            {
                request.AgentContextArns = cmdletContext.AgentContextArn;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Format != null)
            {
                request.Format = cmdletContext.Format;
            }
            if (cmdletContext.SessionId != null)
            {
                request.SessionId = cmdletContext.SessionId;
            }
            if (cmdletContext.TraceDocument != null)
            {
                request.TraceDocuments = cmdletContext.TraceDocument;
            }
            if (cmdletContext.TraceMetadata != null)
            {
                request.TraceMetadata = cmdletContext.TraceMetadata;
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
        
        private Amazon.Context.Model.PutTraceResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.PutTraceRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "PutTrace");
            try
            {
                return client.PutTraceAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.Context.Model.AccessControlEntry> AccessControlConfig_AccessControlList { get; set; }
            public List<System.String> AgentContextArn { get; set; }
            public System.String ClientToken { get; set; }
            public Amazon.Context.TraceFormat Format { get; set; }
            public System.String SessionId { get; set; }
            public List<System.IO.MemoryStream> TraceDocument { get; set; }
            public Dictionary<System.String, System.String> TraceMetadata { get; set; }
            public System.Func<Amazon.Context.Model.PutTraceResponse, WriteCTXTraceCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.SessionId;
        }
        
    }
}
