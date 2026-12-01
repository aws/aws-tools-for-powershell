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
    /// Lists an agent context's change sets that have the specified <c>status</c>, newest
    /// first. Each item is a summary of the change set, without its operations. To see what
    /// a change set wrote, call ListChangeSetOperations with its <c>id</c> as <c>changeSetId</c>.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "CTXChangeSetList")]
    [OutputType("Amazon.Context.Model.ChangeSetSummary")]
    [AWSCmdlet("Calls the AWS Context ListChangeSets API operation.", Operation = new[] {"ListChangeSets"}, SelectReturnType = typeof(Amazon.Context.Model.ListChangeSetsResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.ChangeSetSummary or Amazon.Context.Model.ListChangeSetsResponse",
        "This cmdlet returns a collection of Amazon.Context.Model.ChangeSetSummary objects.",
        "The service call response (type Amazon.Context.Model.ListChangeSetsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetCTXChangeSetListCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessControl
        /// <summary>
        /// <para>
        /// <para>The <c>accessControl</c> value to list change sets for. If you omit it, every change
        /// set in the status is listed, each with its <c>accessControl</c>. If you specify a
        /// value that isn't listed, the request fails with <c>ValidationException</c>.</para><para>Valid values:</para><ul><li><para><c>ACL_RESTRICTED</c> - Only an allowed end user can read the content (its operations),
        /// and the change set can't be edited. Every caller can read its metadata, and its proposal's
        /// <c>title</c> names no nodes or edges.</para></li><li><para><c>NO_ACL</c> - Every caller can read the content.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.AccessControl")]
        public Amazon.Context.AccessControl AccessControl { get; set; }
        #endregion
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context whose change sets you want to list, by its ID or ARN.</para>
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
        
        #region Parameter GeneratedBy
        /// <summary>
        /// <para>
        /// <para>The activity that generated the change sets to list, for example <c>ENTITY_RESOLUTION</c>.
        /// If you omit it, change sets from every activity are listed. If you specify a value
        /// that isn't listed, the request fails with <c>ValidationException</c>. A change set
        /// without a <c>generatedBy</c>, for example one that AWS Context wrote when it loaded
        /// an ontology's schema, matches no value.</para><para>Valid values:</para><ul><li><para><c>DATA_SOURCE_EXTRACTION</c> - AWS Context extracted the content from a connected
        /// data source with a model, for example from the documents of an Amazon Bedrock knowledge
        /// base.</para></li><li><para><c>DATA_SOURCE_INGESTION</c> - AWS Context ingested content from a connected data
        /// source as a repeatable projection of the source, such as an AWS Glue Data Catalog
        /// sync.</para></li><li><para><c>ENTITY_RESOLUTION</c> - AWS Context merged duplicate entities into one canonical
        /// entity.</para></li><li><para><c>ONTOLOGY_GROUNDING</c> - AWS Context linked an ontology class to the data entities
        /// that instantiate it.</para></li><li><para><c>TRACE_ANALYSIS</c> - AWS Context derived skills and instructions from recorded
        /// agent sessions.</para></li><li><para><c>IMPORT_DATA_DICTIONARY_TASK</c> - An <c>IMPORT_DATA_DICTIONARY</c> task wrote
        /// the content. Change sets from earlier <c>IMPORT_VERIFIED_QUERIES</c> tasks can also
        /// carry this value.</para></li><li><para><c>IMPORT_VERIFIED_QUERIES_TASK</c> - An <c>IMPORT_VERIFIED_QUERIES</c> task wrote
        /// the content.</para></li><li><para><c>IMPORT_ONTOLOGY_TASK</c> - An <c>IMPORT_ONTOLOGY</c> task imported an ontology.</para></li><li><para><c>DIRECT_MODIFICATION</c> - A person, an agent, or an application called <c>CreateChangeSet</c>
        /// directly.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.Activity")]
        public Amazon.Context.Activity GeneratedBy { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>The status of the change sets to list, for example <c>PUBLISHED</c>. Required. A request
        /// lists one status, so to list several statuses, make one request for each. If you specify
        /// a value that isn't listed, the request fails with <c>ValidationException</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Context.ChangeSetStatus")]
        public Amazon.Context.ChangeSetStatus Status { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>Maximum number of results per page (upper bound, not a target). The service might
        /// return fewer.</para>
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
        /// <para>Opaque pagination cursor from a prior response. Omit for the first page.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Items'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.ListChangeSetsResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.ListChangeSetsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Items";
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
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.ListChangeSetsResponse, GetCTXChangeSetListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AccessControl = this.AccessControl;
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.GeneratedBy = this.GeneratedBy;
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
            context.Status = this.Status;
            #if MODULAR
            if (this.Status == null && ParameterWasBound(nameof(this.Status)))
            {
                WriteWarning("You are passing $null as a value for parameter Status which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.Context.Model.ListChangeSetsRequest();
            
            if (cmdletContext.AccessControl != null)
            {
                request.AccessControl = cmdletContext.AccessControl;
            }
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            if (cmdletContext.GeneratedBy != null)
            {
                request.GeneratedBy = cmdletContext.GeneratedBy;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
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
        
        private Amazon.Context.Model.ListChangeSetsResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.ListChangeSetsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "ListChangeSets");
            try
            {
                return client.ListChangeSetsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.Context.AccessControl AccessControl { get; set; }
            public System.String AgentContextId { get; set; }
            public Amazon.Context.Activity GeneratedBy { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public Amazon.Context.ChangeSetStatus Status { get; set; }
            public System.Func<Amazon.Context.Model.ListChangeSetsResponse, GetCTXChangeSetListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Items;
        }
        
    }
}
