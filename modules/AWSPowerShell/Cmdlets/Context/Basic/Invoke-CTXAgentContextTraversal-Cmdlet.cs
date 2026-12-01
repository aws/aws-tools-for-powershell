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
    /// Returns the neighbors of a seed node in an agent context, each with its properties,
    /// hop distance, and the edges that connect it to the seed. To get the seed node ID,
    /// call SearchAgentContext.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Invoke", "CTXAgentContextTraversal", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.TraverseAgentContextResponse")]
    [AWSCmdlet("Calls the AWS Context TraverseAgentContext API operation.", Operation = new[] {"TraverseAgentContext"}, SelectReturnType = typeof(Amazon.Context.Model.TraverseAgentContextResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.TraverseAgentContextResponse",
        "This cmdlet returns an Amazon.Context.Model.TraverseAgentContextResponse object containing multiple properties."
    )]
    public partial class InvokeCTXAgentContextTraversalCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context to traverse, by ID or full Amazon Resource Name (ARN).</para>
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
        public System.String AgentContextId { get; set; }
        #endregion
        
        #region Parameter TraversalStrategy_Direction
        /// <summary>
        /// <para>
        /// <para>Direction of edge traversal.</para><para>Valid values:</para><ul><li><para><c>OUTGOING</c> - Follow edges pointing away from the current node (source -&gt;
        /// target).</para></li><li><para><c>INCOMING</c> - Follow edges pointing toward the current node (target -&gt; source).</para></li><li><para><c>BOTH</c> - Follow edges in both directions.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Context.TraversalDirection")]
        public Amazon.Context.TraversalDirection TraversalStrategy_Direction { get; set; }
        #endregion
        
        #region Parameter TraversalStrategy_EdgeType
        /// <summary>
        /// <para>
        /// <para>Edge types to follow. When omitted, all edge types are traversed.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TraversalStrategy_EdgeTypes")]
        public System.String[] TraversalStrategy_EdgeType { get; set; }
        #endregion
        
        #region Parameter TraversalStrategy_MaxDepth
        /// <summary>
        /// <para>
        /// <para>The maximum traversal depth from the seed node, from 1 to 3.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Int32? TraversalStrategy_MaxDepth { get; set; }
        #endregion
        
        #region Parameter NodeId
        /// <summary>
        /// <para>
        /// <para>The ID of the seed node to start traversal from.</para>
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
        public System.String NodeId { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>Maximum total neighbors to return per page.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> In AWSPowerShell and AWSPowerShell.NetCore this parameter is used to limit the total number of items returned by the cmdlet.
        /// <br/>In AWS.Tools this parameter is simply passed to the service to specify how many items should be returned by each service call.
        /// <br/>Pipe the output of this cmdlet into Select-Object -First to terminate retrieving data pages early and control the number of items returned.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxItems","MaxResults")]
        public int? MaxResult { get; set; }
        #endregion
        
        #region Parameter NextToken
        /// <summary>
        /// <para>
        /// <para>Opaque continuation token from a prior response. Omit on the first page.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> This parameter is only used if you are manually controlling output pagination of the service API call.
        /// <br/>'NextToken' is only returned by the cmdlet when '-Select *' is specified. In order to manually control output pagination, set '-NextToken' to null for the first call then set the 'NextToken' using the same property output from the previous call for subsequent calls.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NextToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.TraverseAgentContextResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.TraverseAgentContextResponse will result in that property being returned.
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
        
        #region Parameter NoAutoIteration
        /// <summary>
        /// By default the cmdlet will auto-iterate and retrieve all results to the pipeline by performing multiple
        /// service calls. If set, the cmdlet will retrieve only the next 'page' of results using the value of NextToken
        /// as the start point.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter NoAutoIteration { get; set; }
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Invoke-CTXAgentContextTraversal (TraverseAgentContext)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.TraverseAgentContextResponse, InvokeCTXAgentContextTraversalCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MaxResult = this.MaxResult;
            #if !MODULAR
            if (ParameterWasBound(nameof(this.MaxResult)) && this.MaxResult.HasValue)
            {
                WriteWarning("AWSPowerShell and AWSPowerShell.NetCore use the MaxResult parameter to limit the total number of items returned by the cmdlet." +
                    " This behavior is obsolete and will be removed in a future version of these modules. Pipe the output of this cmdlet into Select-Object -First to terminate" +
                    " retrieving data pages early and control the number of items returned. AWS.Tools already implements the new behavior of simply passing MaxResult" +
                    " to the service to specify how many items should be returned by each service call.");
            }
            #endif
            context.NextToken = this.NextToken;
            context.NodeId = this.NodeId;
            #if MODULAR
            if (this.NodeId == null && ParameterWasBound(nameof(this.NodeId)))
            {
                WriteWarning("You are passing $null as a value for parameter NodeId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.TraversalStrategy_Direction = this.TraversalStrategy_Direction;
            #if MODULAR
            if (this.TraversalStrategy_Direction == null && ParameterWasBound(nameof(this.TraversalStrategy_Direction)))
            {
                WriteWarning("You are passing $null as a value for parameter TraversalStrategy_Direction which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.TraversalStrategy_EdgeType != null)
            {
                context.TraversalStrategy_EdgeType = new List<System.String>(this.TraversalStrategy_EdgeType);
            }
            context.TraversalStrategy_MaxDepth = this.TraversalStrategy_MaxDepth;
            #if MODULAR
            if (this.TraversalStrategy_MaxDepth == null && ParameterWasBound(nameof(this.TraversalStrategy_MaxDepth)))
            {
                WriteWarning("You are passing $null as a value for parameter TraversalStrategy_MaxDepth which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var useParameterSelect = this.Select.StartsWith("^");
            
            // create request and set iteration invariants
            var request = new Amazon.Context.Model.TraverseAgentContextRequest();
            
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.NodeId != null)
            {
                request.NodeId = cmdletContext.NodeId;
            }
            
             // populate TraversalStrategy
            var requestTraversalStrategyIsNull = true;
            request.TraversalStrategy = new Amazon.Context.Model.TraversalStrategy();
            Amazon.Context.TraversalDirection requestTraversalStrategy_traversalStrategy_Direction = null;
            if (cmdletContext.TraversalStrategy_Direction != null)
            {
                requestTraversalStrategy_traversalStrategy_Direction = cmdletContext.TraversalStrategy_Direction;
            }
            if (requestTraversalStrategy_traversalStrategy_Direction != null)
            {
                request.TraversalStrategy.Direction = requestTraversalStrategy_traversalStrategy_Direction;
                requestTraversalStrategyIsNull = false;
            }
            List<System.String> requestTraversalStrategy_traversalStrategy_EdgeType = null;
            if (cmdletContext.TraversalStrategy_EdgeType != null)
            {
                requestTraversalStrategy_traversalStrategy_EdgeType = cmdletContext.TraversalStrategy_EdgeType;
            }
            if (requestTraversalStrategy_traversalStrategy_EdgeType != null)
            {
                request.TraversalStrategy.EdgeTypes = requestTraversalStrategy_traversalStrategy_EdgeType;
                requestTraversalStrategyIsNull = false;
            }
            System.Int32? requestTraversalStrategy_traversalStrategy_MaxDepth = null;
            if (cmdletContext.TraversalStrategy_MaxDepth != null)
            {
                requestTraversalStrategy_traversalStrategy_MaxDepth = cmdletContext.TraversalStrategy_MaxDepth.Value;
            }
            if (requestTraversalStrategy_traversalStrategy_MaxDepth != null)
            {
                request.TraversalStrategy.MaxDepth = requestTraversalStrategy_traversalStrategy_MaxDepth.Value;
                requestTraversalStrategyIsNull = false;
            }
             // determine if request.TraversalStrategy should be set to null
            if (requestTraversalStrategyIsNull)
            {
                request.TraversalStrategy = null;
            }
            
            // Initialize loop variant and commence piping
            var _nextToken = cmdletContext.NextToken;
            var _userControllingPaging = this.NoAutoIteration.IsPresent || ParameterWasBound(nameof(this.NextToken));
            
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            do
            {
                request.NextToken = _nextToken;
                
                CmdletOutput output;
                
                try
                {
                    
                    var response = CallAWSServiceOperation(client, request);
                    
                    object pipelineOutput = null;
                    if (!useParameterSelect)
                    {
                        pipelineOutput = cmdletContext.Select(response, this);
                    }
                    output = new CmdletOutput
                    {
                        PipelineOutput = pipelineOutput,
                        ServiceResponse = response
                    };
                    
                    _nextToken = response.NextToken;
                }
                catch (Exception e)
                {
                    output = new CmdletOutput { ErrorResponse = e };
                }
                
                ProcessOutput(output);
                
            } while (!_userControllingPaging && AutoIterationHelpers.HasValue(_nextToken));
            
            if (useParameterSelect)
            {
                WriteObject(cmdletContext.Select(null, this));
            }
            
            
            return null;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.Context.Model.TraverseAgentContextResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.TraverseAgentContextRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "TraverseAgentContext");
            try
            {
                return client.TraverseAgentContextAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public System.String NodeId { get; set; }
            public Amazon.Context.TraversalDirection TraversalStrategy_Direction { get; set; }
            public List<System.String> TraversalStrategy_EdgeType { get; set; }
            public System.Int32? TraversalStrategy_MaxDepth { get; set; }
            public System.Func<Amazon.Context.Model.TraverseAgentContextResponse, InvokeCTXAgentContextTraversalCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
