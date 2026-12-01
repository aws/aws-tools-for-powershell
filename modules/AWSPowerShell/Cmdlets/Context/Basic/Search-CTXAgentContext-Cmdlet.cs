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
    /// Searches an agent context for entities matching a query. Returns ranked entities with
    /// relevance scores and metadata. To see the edges around a result node, pass its node
    /// ID to TraverseAgentContext.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Search", "CTXAgentContext", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.SearchAgentContextResponse")]
    [AWSCmdlet("Calls the AWS Context SearchAgentContext API operation.", Operation = new[] {"SearchAgentContext"}, SelectReturnType = typeof(Amazon.Context.Model.SearchAgentContextResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.SearchAgentContextResponse",
        "This cmdlet returns an Amazon.Context.Model.SearchAgentContextResponse object containing multiple properties."
    )]
    public partial class SearchCTXAgentContextCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context to search, by ID or full Amazon Resource Name (ARN).</para>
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
        
        #region Parameter Filter_AndAll
        /// <summary>
        /// <para>
        /// <para>Matches entities that match every condition in the list. Specify 2 to 5 conditions.
        /// A condition in the list can't itself be an <c>andAll</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Context.Model.SearchFilter[] Filter_AndAll { get; set; }
        #endregion
        
        #region Parameter Filter_EqualTo_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_EqualTo_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThan_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_GreaterThan_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThanOrEqualTo_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_GreaterThanOrEqualTo_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_In_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_In_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThan_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_LessThan_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThanOrEqualTo_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_LessThanOrEqualTo_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_NotEqualTo_Value_BooleanValue
        /// <summary>
        /// <para>
        /// <para>A Boolean value.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? Filter_NotEqualTo_Value_BooleanValue { get; set; }
        #endregion
        
        #region Parameter Filter_EqualTo_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_EqualTo_Key { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThan_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_GreaterThan_Key { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThanOrEqualTo_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_GreaterThanOrEqualTo_Key { get; set; }
        #endregion
        
        #region Parameter Filter_In_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_In_Key { get; set; }
        #endregion
        
        #region Parameter Filter_LessThan_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_LessThan_Key { get; set; }
        #endregion
        
        #region Parameter Filter_LessThanOrEqualTo_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_LessThanOrEqualTo_Key { get; set; }
        #endregion
        
        #region Parameter Filter_NotEqualTo_Key
        /// <summary>
        /// <para>
        /// <para>The name of the attribute to compare. 1 to 128 characters, with no whitespace or backtick
        /// characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_NotEqualTo_Key { get; set; }
        #endregion
        
        #region Parameter Filter_EqualTo_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_EqualTo_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThan_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_GreaterThan_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThanOrEqualTo_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_GreaterThanOrEqualTo_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Filter_In_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_In_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThan_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_LessThan_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThanOrEqualTo_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_LessThanOrEqualTo_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Filter_NotEqualTo_Value_NumberValue
        /// <summary>
        /// <para>
        /// <para>A number. It must be finite.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Filter_NotEqualTo_Value_NumberValue { get; set; }
        #endregion
        
        #region Parameter Query
        /// <summary>
        /// <para>
        /// <para>The natural-language query or keywords to search for in the agent context. AWS Context
        /// interprets it based on <c>searchType</c>: as literal text for <c>KEYWORD</c>, as a
        /// semantic concept for <c>SEMANTIC</c>, or as both for <c>AUTO</c>.</para>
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
        public System.String Query { get; set; }
        #endregion
        
        #region Parameter SearchType
        /// <summary>
        /// <para>
        /// <para>The search strategy to use. Valid values:</para><ul><li><para><c>KEYWORD</c> - Full-text keyword matching (BM25).</para></li><li><para><c>SEMANTIC</c> - Vector similarity of embeddings.</para></li><li><para><c>AUTO</c> - Keyword matches first, then semantic matches for the remaining results.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Context.SearchAgentContextType")]
        public Amazon.Context.SearchAgentContextType SearchType { get; set; }
        #endregion
        
        #region Parameter Filter_EqualTo_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_EqualTo_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThan_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_GreaterThan_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThanOrEqualTo_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_GreaterThanOrEqualTo_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_In_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_In_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThan_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_LessThan_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThanOrEqualTo_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_LessThanOrEqualTo_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_NotEqualTo_Value_StringListValue
        /// <summary>
        /// <para>
        /// <para>A list of 1 to 50 strings, each 1 to 2,048 characters. Valid only for an <c>in</c>
        /// condition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Filter_NotEqualTo_Value_StringListValue { get; set; }
        #endregion
        
        #region Parameter Filter_EqualTo_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_EqualTo_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThan_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_GreaterThan_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter Filter_GreaterThanOrEqualTo_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_GreaterThanOrEqualTo_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter Filter_In_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_In_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThan_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_LessThan_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter Filter_LessThanOrEqualTo_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_LessThanOrEqualTo_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter Filter_NotEqualTo_Value_StringValue
        /// <summary>
        /// <para>
        /// <para>A string, 1 to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Filter_NotEqualTo_Value_StringValue { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>Maximum number of results to return per page.</para>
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.SearchAgentContextResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.SearchAgentContextResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentContextId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Search-CTXAgentContext (SearchAgentContext)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.SearchAgentContextResponse, SearchCTXAgentContextCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Filter_AndAll != null)
            {
                context.Filter_AndAll = new List<Amazon.Context.Model.SearchFilter>(this.Filter_AndAll);
            }
            context.Filter_EqualTo_Key = this.Filter_EqualTo_Key;
            context.Filter_EqualTo_Value_BooleanValue = this.Filter_EqualTo_Value_BooleanValue;
            context.Filter_EqualTo_Value_NumberValue = this.Filter_EqualTo_Value_NumberValue;
            if (this.Filter_EqualTo_Value_StringListValue != null)
            {
                context.Filter_EqualTo_Value_StringListValue = new List<System.String>(this.Filter_EqualTo_Value_StringListValue);
            }
            context.Filter_EqualTo_Value_StringValue = this.Filter_EqualTo_Value_StringValue;
            context.Filter_GreaterThan_Key = this.Filter_GreaterThan_Key;
            context.Filter_GreaterThan_Value_BooleanValue = this.Filter_GreaterThan_Value_BooleanValue;
            context.Filter_GreaterThan_Value_NumberValue = this.Filter_GreaterThan_Value_NumberValue;
            if (this.Filter_GreaterThan_Value_StringListValue != null)
            {
                context.Filter_GreaterThan_Value_StringListValue = new List<System.String>(this.Filter_GreaterThan_Value_StringListValue);
            }
            context.Filter_GreaterThan_Value_StringValue = this.Filter_GreaterThan_Value_StringValue;
            context.Filter_GreaterThanOrEqualTo_Key = this.Filter_GreaterThanOrEqualTo_Key;
            context.Filter_GreaterThanOrEqualTo_Value_BooleanValue = this.Filter_GreaterThanOrEqualTo_Value_BooleanValue;
            context.Filter_GreaterThanOrEqualTo_Value_NumberValue = this.Filter_GreaterThanOrEqualTo_Value_NumberValue;
            if (this.Filter_GreaterThanOrEqualTo_Value_StringListValue != null)
            {
                context.Filter_GreaterThanOrEqualTo_Value_StringListValue = new List<System.String>(this.Filter_GreaterThanOrEqualTo_Value_StringListValue);
            }
            context.Filter_GreaterThanOrEqualTo_Value_StringValue = this.Filter_GreaterThanOrEqualTo_Value_StringValue;
            context.Filter_In_Key = this.Filter_In_Key;
            context.Filter_In_Value_BooleanValue = this.Filter_In_Value_BooleanValue;
            context.Filter_In_Value_NumberValue = this.Filter_In_Value_NumberValue;
            if (this.Filter_In_Value_StringListValue != null)
            {
                context.Filter_In_Value_StringListValue = new List<System.String>(this.Filter_In_Value_StringListValue);
            }
            context.Filter_In_Value_StringValue = this.Filter_In_Value_StringValue;
            context.Filter_LessThan_Key = this.Filter_LessThan_Key;
            context.Filter_LessThan_Value_BooleanValue = this.Filter_LessThan_Value_BooleanValue;
            context.Filter_LessThan_Value_NumberValue = this.Filter_LessThan_Value_NumberValue;
            if (this.Filter_LessThan_Value_StringListValue != null)
            {
                context.Filter_LessThan_Value_StringListValue = new List<System.String>(this.Filter_LessThan_Value_StringListValue);
            }
            context.Filter_LessThan_Value_StringValue = this.Filter_LessThan_Value_StringValue;
            context.Filter_LessThanOrEqualTo_Key = this.Filter_LessThanOrEqualTo_Key;
            context.Filter_LessThanOrEqualTo_Value_BooleanValue = this.Filter_LessThanOrEqualTo_Value_BooleanValue;
            context.Filter_LessThanOrEqualTo_Value_NumberValue = this.Filter_LessThanOrEqualTo_Value_NumberValue;
            if (this.Filter_LessThanOrEqualTo_Value_StringListValue != null)
            {
                context.Filter_LessThanOrEqualTo_Value_StringListValue = new List<System.String>(this.Filter_LessThanOrEqualTo_Value_StringListValue);
            }
            context.Filter_LessThanOrEqualTo_Value_StringValue = this.Filter_LessThanOrEqualTo_Value_StringValue;
            context.Filter_NotEqualTo_Key = this.Filter_NotEqualTo_Key;
            context.Filter_NotEqualTo_Value_BooleanValue = this.Filter_NotEqualTo_Value_BooleanValue;
            context.Filter_NotEqualTo_Value_NumberValue = this.Filter_NotEqualTo_Value_NumberValue;
            if (this.Filter_NotEqualTo_Value_StringListValue != null)
            {
                context.Filter_NotEqualTo_Value_StringListValue = new List<System.String>(this.Filter_NotEqualTo_Value_StringListValue);
            }
            context.Filter_NotEqualTo_Value_StringValue = this.Filter_NotEqualTo_Value_StringValue;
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
            context.Query = this.Query;
            #if MODULAR
            if (this.Query == null && ParameterWasBound(nameof(this.Query)))
            {
                WriteWarning("You are passing $null as a value for parameter Query which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SearchType = this.SearchType;
            #if MODULAR
            if (this.SearchType == null && ParameterWasBound(nameof(this.SearchType)))
            {
                WriteWarning("You are passing $null as a value for parameter SearchType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.Context.Model.SearchAgentContextRequest();
            
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            
             // populate Filter
            var requestFilterIsNull = true;
            request.Filter = new Amazon.Context.Model.SearchFilter();
            List<Amazon.Context.Model.SearchFilter> requestFilter_filter_AndAll = null;
            if (cmdletContext.Filter_AndAll != null)
            {
                requestFilter_filter_AndAll = cmdletContext.Filter_AndAll;
            }
            if (requestFilter_filter_AndAll != null)
            {
                request.Filter.AndAll = requestFilter_filter_AndAll;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_EqualTo = null;
            
             // populate EqualTo
            var requestFilter_filter_EqualToIsNull = true;
            requestFilter_filter_EqualTo = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_EqualTo_filter_EqualTo_Key = null;
            if (cmdletContext.Filter_EqualTo_Key != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Key = cmdletContext.Filter_EqualTo_Key;
            }
            if (requestFilter_filter_EqualTo_filter_EqualTo_Key != null)
            {
                requestFilter_filter_EqualTo.Key = requestFilter_filter_EqualTo_filter_EqualTo_Key;
                requestFilter_filter_EqualToIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_EqualTo_filter_EqualTo_Value = null;
            
             // populate Value
            var requestFilter_filter_EqualTo_filter_EqualTo_ValueIsNull = true;
            requestFilter_filter_EqualTo_filter_EqualTo_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_BooleanValue = null;
            if (cmdletContext.Filter_EqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_BooleanValue = cmdletContext.Filter_EqualTo_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value.BooleanValue = requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_BooleanValue.Value;
                requestFilter_filter_EqualTo_filter_EqualTo_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_NumberValue = null;
            if (cmdletContext.Filter_EqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_NumberValue = cmdletContext.Filter_EqualTo_Value_NumberValue.Value;
            }
            if (requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value.NumberValue = requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_NumberValue.Value;
                requestFilter_filter_EqualTo_filter_EqualTo_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringListValue = null;
            if (cmdletContext.Filter_EqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringListValue = cmdletContext.Filter_EqualTo_Value_StringListValue;
            }
            if (requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value.StringListValue = requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringListValue;
                requestFilter_filter_EqualTo_filter_EqualTo_ValueIsNull = false;
            }
            System.String requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringValue = null;
            if (cmdletContext.Filter_EqualTo_Value_StringValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringValue = cmdletContext.Filter_EqualTo_Value_StringValue;
            }
            if (requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringValue != null)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value.StringValue = requestFilter_filter_EqualTo_filter_EqualTo_Value_filter_EqualTo_Value_StringValue;
                requestFilter_filter_EqualTo_filter_EqualTo_ValueIsNull = false;
            }
             // determine if requestFilter_filter_EqualTo_filter_EqualTo_Value should be set to null
            if (requestFilter_filter_EqualTo_filter_EqualTo_ValueIsNull)
            {
                requestFilter_filter_EqualTo_filter_EqualTo_Value = null;
            }
            if (requestFilter_filter_EqualTo_filter_EqualTo_Value != null)
            {
                requestFilter_filter_EqualTo.Value = requestFilter_filter_EqualTo_filter_EqualTo_Value;
                requestFilter_filter_EqualToIsNull = false;
            }
             // determine if requestFilter_filter_EqualTo should be set to null
            if (requestFilter_filter_EqualToIsNull)
            {
                requestFilter_filter_EqualTo = null;
            }
            if (requestFilter_filter_EqualTo != null)
            {
                request.Filter.EqualTo = requestFilter_filter_EqualTo;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_GreaterThan = null;
            
             // populate GreaterThan
            var requestFilter_filter_GreaterThanIsNull = true;
            requestFilter_filter_GreaterThan = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_GreaterThan_filter_GreaterThan_Key = null;
            if (cmdletContext.Filter_GreaterThan_Key != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Key = cmdletContext.Filter_GreaterThan_Key;
            }
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_Key != null)
            {
                requestFilter_filter_GreaterThan.Key = requestFilter_filter_GreaterThan_filter_GreaterThan_Key;
                requestFilter_filter_GreaterThanIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_GreaterThan_filter_GreaterThan_Value = null;
            
             // populate Value
            var requestFilter_filter_GreaterThan_filter_GreaterThan_ValueIsNull = true;
            requestFilter_filter_GreaterThan_filter_GreaterThan_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_BooleanValue = null;
            if (cmdletContext.Filter_GreaterThan_Value_BooleanValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_BooleanValue = cmdletContext.Filter_GreaterThan_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_BooleanValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value.BooleanValue = requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_BooleanValue.Value;
                requestFilter_filter_GreaterThan_filter_GreaterThan_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_NumberValue = null;
            if (cmdletContext.Filter_GreaterThan_Value_NumberValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_NumberValue = cmdletContext.Filter_GreaterThan_Value_NumberValue.Value;
            }
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_NumberValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value.NumberValue = requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_NumberValue.Value;
                requestFilter_filter_GreaterThan_filter_GreaterThan_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringListValue = null;
            if (cmdletContext.Filter_GreaterThan_Value_StringListValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringListValue = cmdletContext.Filter_GreaterThan_Value_StringListValue;
            }
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringListValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value.StringListValue = requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringListValue;
                requestFilter_filter_GreaterThan_filter_GreaterThan_ValueIsNull = false;
            }
            System.String requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringValue = null;
            if (cmdletContext.Filter_GreaterThan_Value_StringValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringValue = cmdletContext.Filter_GreaterThan_Value_StringValue;
            }
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringValue != null)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value.StringValue = requestFilter_filter_GreaterThan_filter_GreaterThan_Value_filter_GreaterThan_Value_StringValue;
                requestFilter_filter_GreaterThan_filter_GreaterThan_ValueIsNull = false;
            }
             // determine if requestFilter_filter_GreaterThan_filter_GreaterThan_Value should be set to null
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_ValueIsNull)
            {
                requestFilter_filter_GreaterThan_filter_GreaterThan_Value = null;
            }
            if (requestFilter_filter_GreaterThan_filter_GreaterThan_Value != null)
            {
                requestFilter_filter_GreaterThan.Value = requestFilter_filter_GreaterThan_filter_GreaterThan_Value;
                requestFilter_filter_GreaterThanIsNull = false;
            }
             // determine if requestFilter_filter_GreaterThan should be set to null
            if (requestFilter_filter_GreaterThanIsNull)
            {
                requestFilter_filter_GreaterThan = null;
            }
            if (requestFilter_filter_GreaterThan != null)
            {
                request.Filter.GreaterThan = requestFilter_filter_GreaterThan;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_GreaterThanOrEqualTo = null;
            
             // populate GreaterThanOrEqualTo
            var requestFilter_filter_GreaterThanOrEqualToIsNull = true;
            requestFilter_filter_GreaterThanOrEqualTo = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Key = null;
            if (cmdletContext.Filter_GreaterThanOrEqualTo_Key != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Key = cmdletContext.Filter_GreaterThanOrEqualTo_Key;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Key != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo.Key = requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Key;
                requestFilter_filter_GreaterThanOrEqualToIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value = null;
            
             // populate Value
            var requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_ValueIsNull = true;
            requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_BooleanValue = null;
            if (cmdletContext.Filter_GreaterThanOrEqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_BooleanValue = cmdletContext.Filter_GreaterThanOrEqualTo_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value.BooleanValue = requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_BooleanValue.Value;
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_NumberValue = null;
            if (cmdletContext.Filter_GreaterThanOrEqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_NumberValue = cmdletContext.Filter_GreaterThanOrEqualTo_Value_NumberValue.Value;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value.NumberValue = requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_NumberValue.Value;
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringListValue = null;
            if (cmdletContext.Filter_GreaterThanOrEqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringListValue = cmdletContext.Filter_GreaterThanOrEqualTo_Value_StringListValue;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value.StringListValue = requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringListValue;
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_ValueIsNull = false;
            }
            System.String requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringValue = null;
            if (cmdletContext.Filter_GreaterThanOrEqualTo_Value_StringValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringValue = cmdletContext.Filter_GreaterThanOrEqualTo_Value_StringValue;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringValue != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value.StringValue = requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value_filter_GreaterThanOrEqualTo_Value_StringValue;
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_ValueIsNull = false;
            }
             // determine if requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value should be set to null
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_ValueIsNull)
            {
                requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value = null;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value != null)
            {
                requestFilter_filter_GreaterThanOrEqualTo.Value = requestFilter_filter_GreaterThanOrEqualTo_filter_GreaterThanOrEqualTo_Value;
                requestFilter_filter_GreaterThanOrEqualToIsNull = false;
            }
             // determine if requestFilter_filter_GreaterThanOrEqualTo should be set to null
            if (requestFilter_filter_GreaterThanOrEqualToIsNull)
            {
                requestFilter_filter_GreaterThanOrEqualTo = null;
            }
            if (requestFilter_filter_GreaterThanOrEqualTo != null)
            {
                request.Filter.GreaterThanOrEqualTo = requestFilter_filter_GreaterThanOrEqualTo;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_In = null;
            
             // populate In
            var requestFilter_filter_InIsNull = true;
            requestFilter_filter_In = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_In_filter_In_Key = null;
            if (cmdletContext.Filter_In_Key != null)
            {
                requestFilter_filter_In_filter_In_Key = cmdletContext.Filter_In_Key;
            }
            if (requestFilter_filter_In_filter_In_Key != null)
            {
                requestFilter_filter_In.Key = requestFilter_filter_In_filter_In_Key;
                requestFilter_filter_InIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_In_filter_In_Value = null;
            
             // populate Value
            var requestFilter_filter_In_filter_In_ValueIsNull = true;
            requestFilter_filter_In_filter_In_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_In_filter_In_Value_filter_In_Value_BooleanValue = null;
            if (cmdletContext.Filter_In_Value_BooleanValue != null)
            {
                requestFilter_filter_In_filter_In_Value_filter_In_Value_BooleanValue = cmdletContext.Filter_In_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_In_filter_In_Value_filter_In_Value_BooleanValue != null)
            {
                requestFilter_filter_In_filter_In_Value.BooleanValue = requestFilter_filter_In_filter_In_Value_filter_In_Value_BooleanValue.Value;
                requestFilter_filter_In_filter_In_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_In_filter_In_Value_filter_In_Value_NumberValue = null;
            if (cmdletContext.Filter_In_Value_NumberValue != null)
            {
                requestFilter_filter_In_filter_In_Value_filter_In_Value_NumberValue = cmdletContext.Filter_In_Value_NumberValue.Value;
            }
            if (requestFilter_filter_In_filter_In_Value_filter_In_Value_NumberValue != null)
            {
                requestFilter_filter_In_filter_In_Value.NumberValue = requestFilter_filter_In_filter_In_Value_filter_In_Value_NumberValue.Value;
                requestFilter_filter_In_filter_In_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_In_filter_In_Value_filter_In_Value_StringListValue = null;
            if (cmdletContext.Filter_In_Value_StringListValue != null)
            {
                requestFilter_filter_In_filter_In_Value_filter_In_Value_StringListValue = cmdletContext.Filter_In_Value_StringListValue;
            }
            if (requestFilter_filter_In_filter_In_Value_filter_In_Value_StringListValue != null)
            {
                requestFilter_filter_In_filter_In_Value.StringListValue = requestFilter_filter_In_filter_In_Value_filter_In_Value_StringListValue;
                requestFilter_filter_In_filter_In_ValueIsNull = false;
            }
            System.String requestFilter_filter_In_filter_In_Value_filter_In_Value_StringValue = null;
            if (cmdletContext.Filter_In_Value_StringValue != null)
            {
                requestFilter_filter_In_filter_In_Value_filter_In_Value_StringValue = cmdletContext.Filter_In_Value_StringValue;
            }
            if (requestFilter_filter_In_filter_In_Value_filter_In_Value_StringValue != null)
            {
                requestFilter_filter_In_filter_In_Value.StringValue = requestFilter_filter_In_filter_In_Value_filter_In_Value_StringValue;
                requestFilter_filter_In_filter_In_ValueIsNull = false;
            }
             // determine if requestFilter_filter_In_filter_In_Value should be set to null
            if (requestFilter_filter_In_filter_In_ValueIsNull)
            {
                requestFilter_filter_In_filter_In_Value = null;
            }
            if (requestFilter_filter_In_filter_In_Value != null)
            {
                requestFilter_filter_In.Value = requestFilter_filter_In_filter_In_Value;
                requestFilter_filter_InIsNull = false;
            }
             // determine if requestFilter_filter_In should be set to null
            if (requestFilter_filter_InIsNull)
            {
                requestFilter_filter_In = null;
            }
            if (requestFilter_filter_In != null)
            {
                request.Filter.In = requestFilter_filter_In;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_LessThan = null;
            
             // populate LessThan
            var requestFilter_filter_LessThanIsNull = true;
            requestFilter_filter_LessThan = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_LessThan_filter_LessThan_Key = null;
            if (cmdletContext.Filter_LessThan_Key != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Key = cmdletContext.Filter_LessThan_Key;
            }
            if (requestFilter_filter_LessThan_filter_LessThan_Key != null)
            {
                requestFilter_filter_LessThan.Key = requestFilter_filter_LessThan_filter_LessThan_Key;
                requestFilter_filter_LessThanIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_LessThan_filter_LessThan_Value = null;
            
             // populate Value
            var requestFilter_filter_LessThan_filter_LessThan_ValueIsNull = true;
            requestFilter_filter_LessThan_filter_LessThan_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_BooleanValue = null;
            if (cmdletContext.Filter_LessThan_Value_BooleanValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_BooleanValue = cmdletContext.Filter_LessThan_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_BooleanValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value.BooleanValue = requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_BooleanValue.Value;
                requestFilter_filter_LessThan_filter_LessThan_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_NumberValue = null;
            if (cmdletContext.Filter_LessThan_Value_NumberValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_NumberValue = cmdletContext.Filter_LessThan_Value_NumberValue.Value;
            }
            if (requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_NumberValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value.NumberValue = requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_NumberValue.Value;
                requestFilter_filter_LessThan_filter_LessThan_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringListValue = null;
            if (cmdletContext.Filter_LessThan_Value_StringListValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringListValue = cmdletContext.Filter_LessThan_Value_StringListValue;
            }
            if (requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringListValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value.StringListValue = requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringListValue;
                requestFilter_filter_LessThan_filter_LessThan_ValueIsNull = false;
            }
            System.String requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringValue = null;
            if (cmdletContext.Filter_LessThan_Value_StringValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringValue = cmdletContext.Filter_LessThan_Value_StringValue;
            }
            if (requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringValue != null)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value.StringValue = requestFilter_filter_LessThan_filter_LessThan_Value_filter_LessThan_Value_StringValue;
                requestFilter_filter_LessThan_filter_LessThan_ValueIsNull = false;
            }
             // determine if requestFilter_filter_LessThan_filter_LessThan_Value should be set to null
            if (requestFilter_filter_LessThan_filter_LessThan_ValueIsNull)
            {
                requestFilter_filter_LessThan_filter_LessThan_Value = null;
            }
            if (requestFilter_filter_LessThan_filter_LessThan_Value != null)
            {
                requestFilter_filter_LessThan.Value = requestFilter_filter_LessThan_filter_LessThan_Value;
                requestFilter_filter_LessThanIsNull = false;
            }
             // determine if requestFilter_filter_LessThan should be set to null
            if (requestFilter_filter_LessThanIsNull)
            {
                requestFilter_filter_LessThan = null;
            }
            if (requestFilter_filter_LessThan != null)
            {
                request.Filter.LessThan = requestFilter_filter_LessThan;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_LessThanOrEqualTo = null;
            
             // populate LessThanOrEqualTo
            var requestFilter_filter_LessThanOrEqualToIsNull = true;
            requestFilter_filter_LessThanOrEqualTo = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Key = null;
            if (cmdletContext.Filter_LessThanOrEqualTo_Key != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Key = cmdletContext.Filter_LessThanOrEqualTo_Key;
            }
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Key != null)
            {
                requestFilter_filter_LessThanOrEqualTo.Key = requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Key;
                requestFilter_filter_LessThanOrEqualToIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value = null;
            
             // populate Value
            var requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_ValueIsNull = true;
            requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_BooleanValue = null;
            if (cmdletContext.Filter_LessThanOrEqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_BooleanValue = cmdletContext.Filter_LessThanOrEqualTo_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value.BooleanValue = requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_BooleanValue.Value;
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_NumberValue = null;
            if (cmdletContext.Filter_LessThanOrEqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_NumberValue = cmdletContext.Filter_LessThanOrEqualTo_Value_NumberValue.Value;
            }
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value.NumberValue = requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_NumberValue.Value;
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringListValue = null;
            if (cmdletContext.Filter_LessThanOrEqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringListValue = cmdletContext.Filter_LessThanOrEqualTo_Value_StringListValue;
            }
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value.StringListValue = requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringListValue;
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_ValueIsNull = false;
            }
            System.String requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringValue = null;
            if (cmdletContext.Filter_LessThanOrEqualTo_Value_StringValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringValue = cmdletContext.Filter_LessThanOrEqualTo_Value_StringValue;
            }
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringValue != null)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value.StringValue = requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value_filter_LessThanOrEqualTo_Value_StringValue;
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_ValueIsNull = false;
            }
             // determine if requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value should be set to null
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_ValueIsNull)
            {
                requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value = null;
            }
            if (requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value != null)
            {
                requestFilter_filter_LessThanOrEqualTo.Value = requestFilter_filter_LessThanOrEqualTo_filter_LessThanOrEqualTo_Value;
                requestFilter_filter_LessThanOrEqualToIsNull = false;
            }
             // determine if requestFilter_filter_LessThanOrEqualTo should be set to null
            if (requestFilter_filter_LessThanOrEqualToIsNull)
            {
                requestFilter_filter_LessThanOrEqualTo = null;
            }
            if (requestFilter_filter_LessThanOrEqualTo != null)
            {
                request.Filter.LessThanOrEqualTo = requestFilter_filter_LessThanOrEqualTo;
                requestFilterIsNull = false;
            }
            Amazon.Context.Model.FilterAttribute requestFilter_filter_NotEqualTo = null;
            
             // populate NotEqualTo
            var requestFilter_filter_NotEqualToIsNull = true;
            requestFilter_filter_NotEqualTo = new Amazon.Context.Model.FilterAttribute();
            System.String requestFilter_filter_NotEqualTo_filter_NotEqualTo_Key = null;
            if (cmdletContext.Filter_NotEqualTo_Key != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Key = cmdletContext.Filter_NotEqualTo_Key;
            }
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_Key != null)
            {
                requestFilter_filter_NotEqualTo.Key = requestFilter_filter_NotEqualTo_filter_NotEqualTo_Key;
                requestFilter_filter_NotEqualToIsNull = false;
            }
            Amazon.Context.Model.FilterValue requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value = null;
            
             // populate Value
            var requestFilter_filter_NotEqualTo_filter_NotEqualTo_ValueIsNull = true;
            requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value = new Amazon.Context.Model.FilterValue();
            System.Boolean? requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_BooleanValue = null;
            if (cmdletContext.Filter_NotEqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_BooleanValue = cmdletContext.Filter_NotEqualTo_Value_BooleanValue.Value;
            }
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_BooleanValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value.BooleanValue = requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_BooleanValue.Value;
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_ValueIsNull = false;
            }
            System.Double? requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_NumberValue = null;
            if (cmdletContext.Filter_NotEqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_NumberValue = cmdletContext.Filter_NotEqualTo_Value_NumberValue.Value;
            }
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_NumberValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value.NumberValue = requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_NumberValue.Value;
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_ValueIsNull = false;
            }
            List<System.String> requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringListValue = null;
            if (cmdletContext.Filter_NotEqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringListValue = cmdletContext.Filter_NotEqualTo_Value_StringListValue;
            }
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringListValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value.StringListValue = requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringListValue;
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_ValueIsNull = false;
            }
            System.String requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringValue = null;
            if (cmdletContext.Filter_NotEqualTo_Value_StringValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringValue = cmdletContext.Filter_NotEqualTo_Value_StringValue;
            }
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringValue != null)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value.StringValue = requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value_filter_NotEqualTo_Value_StringValue;
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_ValueIsNull = false;
            }
             // determine if requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value should be set to null
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_ValueIsNull)
            {
                requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value = null;
            }
            if (requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value != null)
            {
                requestFilter_filter_NotEqualTo.Value = requestFilter_filter_NotEqualTo_filter_NotEqualTo_Value;
                requestFilter_filter_NotEqualToIsNull = false;
            }
             // determine if requestFilter_filter_NotEqualTo should be set to null
            if (requestFilter_filter_NotEqualToIsNull)
            {
                requestFilter_filter_NotEqualTo = null;
            }
            if (requestFilter_filter_NotEqualTo != null)
            {
                request.Filter.NotEqualTo = requestFilter_filter_NotEqualTo;
                requestFilterIsNull = false;
            }
             // determine if request.Filter should be set to null
            if (requestFilterIsNull)
            {
                request.Filter = null;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.Query != null)
            {
                request.Query = cmdletContext.Query;
            }
            if (cmdletContext.SearchType != null)
            {
                request.SearchType = cmdletContext.SearchType;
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
        
        private Amazon.Context.Model.SearchAgentContextResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.SearchAgentContextRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "SearchAgentContext");
            try
            {
                return client.SearchAgentContextAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.Context.Model.SearchFilter> Filter_AndAll { get; set; }
            public System.String Filter_EqualTo_Key { get; set; }
            public System.Boolean? Filter_EqualTo_Value_BooleanValue { get; set; }
            public System.Double? Filter_EqualTo_Value_NumberValue { get; set; }
            public List<System.String> Filter_EqualTo_Value_StringListValue { get; set; }
            public System.String Filter_EqualTo_Value_StringValue { get; set; }
            public System.String Filter_GreaterThan_Key { get; set; }
            public System.Boolean? Filter_GreaterThan_Value_BooleanValue { get; set; }
            public System.Double? Filter_GreaterThan_Value_NumberValue { get; set; }
            public List<System.String> Filter_GreaterThan_Value_StringListValue { get; set; }
            public System.String Filter_GreaterThan_Value_StringValue { get; set; }
            public System.String Filter_GreaterThanOrEqualTo_Key { get; set; }
            public System.Boolean? Filter_GreaterThanOrEqualTo_Value_BooleanValue { get; set; }
            public System.Double? Filter_GreaterThanOrEqualTo_Value_NumberValue { get; set; }
            public List<System.String> Filter_GreaterThanOrEqualTo_Value_StringListValue { get; set; }
            public System.String Filter_GreaterThanOrEqualTo_Value_StringValue { get; set; }
            public System.String Filter_In_Key { get; set; }
            public System.Boolean? Filter_In_Value_BooleanValue { get; set; }
            public System.Double? Filter_In_Value_NumberValue { get; set; }
            public List<System.String> Filter_In_Value_StringListValue { get; set; }
            public System.String Filter_In_Value_StringValue { get; set; }
            public System.String Filter_LessThan_Key { get; set; }
            public System.Boolean? Filter_LessThan_Value_BooleanValue { get; set; }
            public System.Double? Filter_LessThan_Value_NumberValue { get; set; }
            public List<System.String> Filter_LessThan_Value_StringListValue { get; set; }
            public System.String Filter_LessThan_Value_StringValue { get; set; }
            public System.String Filter_LessThanOrEqualTo_Key { get; set; }
            public System.Boolean? Filter_LessThanOrEqualTo_Value_BooleanValue { get; set; }
            public System.Double? Filter_LessThanOrEqualTo_Value_NumberValue { get; set; }
            public List<System.String> Filter_LessThanOrEqualTo_Value_StringListValue { get; set; }
            public System.String Filter_LessThanOrEqualTo_Value_StringValue { get; set; }
            public System.String Filter_NotEqualTo_Key { get; set; }
            public System.Boolean? Filter_NotEqualTo_Value_BooleanValue { get; set; }
            public System.Double? Filter_NotEqualTo_Value_NumberValue { get; set; }
            public List<System.String> Filter_NotEqualTo_Value_StringListValue { get; set; }
            public System.String Filter_NotEqualTo_Value_StringValue { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public System.String Query { get; set; }
            public Amazon.Context.SearchAgentContextType SearchType { get; set; }
            public System.Func<Amazon.Context.Model.SearchAgentContextResponse, SearchCTXAgentContextCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
