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
    /// Runs one read-only SQL query over the tables of a connection in an agent context,
    /// and returns the result as typed columns and rows. Use this to read structured data
    /// directly when you can write the query yourself. If the result's rows are larger than
    /// 5 MiB, the call fails with <c>ValidationException</c>. Add a <c>LIMIT</c> clause or
    /// select fewer columns.
    /// </summary>
    [Cmdlet("Invoke", "CTXSql", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.ExecuteSqlResponse")]
    [AWSCmdlet("Calls the AWS Context ExecuteSql API operation.", Operation = new[] {"ExecuteSql"}, SelectReturnType = typeof(Amazon.Context.Model.ExecuteSqlResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.ExecuteSqlResponse",
        "This cmdlet returns an Amazon.Context.Model.ExecuteSqlResponse object containing multiple properties."
    )]
    public partial class InvokeCTXSqlCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context that owns the connection, by ID or full ARN.</para>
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
        
        #region Parameter ConnectionId
        /// <summary>
        /// <para>
        /// <para>The connection to run against. Must be a GLUE_DATA_CATALOG connection linked to the
        /// agent context. Its access configuration (<c>accessConfig</c>) determines how AWS Context
        /// reads the tables.</para>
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
        public System.String ConnectionId { get; set; }
        #endregion
        
        #region Parameter Query_Sql_Statement
        /// <summary>
        /// <para>
        /// <para>One read-only SELECT or WITH statement, without a trailing <c>;</c>, in PostgreSQL-compatible
        /// SQL as the query engine parses it. Double-quote every identifier: unquoted identifiers
        /// are upper-cased and matching is case-sensitive. Reference each table by its quoted,
        /// fully qualified AWS Glue table ARN, for example <c>SELECT "order_id" FROM "arn:aws:glue:us-east-1:111122223333:table/db/orders"
        /// LIMIT 10</c>. At most 50,000 rows are returned whatever the statement's own LIMIT.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Query_Sql_Statement { get; set; }
        #endregion
        
        #region Parameter Query_Sql_Table
        /// <summary>
        /// <para>
        /// <para>Every table the statement reads. The service does not parse the SQL to find tables,
        /// and the engine resolves only the tables listed here.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Query_Sql_Tables")]
        public Amazon.Context.Model.SqlTableReference[] Query_Sql_Table { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.ExecuteSqlResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.ExecuteSqlResponse will result in that property being returned.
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.AgentContextId),
                nameof(this.ConnectionId)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Invoke-CTXSql (ExecuteSql)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.ExecuteSqlResponse, InvokeCTXSqlCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ConnectionId = this.ConnectionId;
            #if MODULAR
            if (this.ConnectionId == null && ParameterWasBound(nameof(this.ConnectionId)))
            {
                WriteWarning("You are passing $null as a value for parameter ConnectionId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Query_Sql_Statement = this.Query_Sql_Statement;
            if (this.Query_Sql_Table != null)
            {
                context.Query_Sql_Table = new List<Amazon.Context.Model.SqlTableReference>(this.Query_Sql_Table);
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
            var request = new Amazon.Context.Model.ExecuteSqlRequest();
            
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            if (cmdletContext.ConnectionId != null)
            {
                request.ConnectionId = cmdletContext.ConnectionId;
            }
            
             // populate Query
            var requestQueryIsNull = true;
            request.Query = new Amazon.Context.Model.SqlDataQuery();
            Amazon.Context.Model.SqlQuery requestQuery_query_Sql = null;
            
             // populate Sql
            var requestQuery_query_SqlIsNull = true;
            requestQuery_query_Sql = new Amazon.Context.Model.SqlQuery();
            System.String requestQuery_query_Sql_query_Sql_Statement = null;
            if (cmdletContext.Query_Sql_Statement != null)
            {
                requestQuery_query_Sql_query_Sql_Statement = cmdletContext.Query_Sql_Statement;
            }
            if (requestQuery_query_Sql_query_Sql_Statement != null)
            {
                requestQuery_query_Sql.Statement = requestQuery_query_Sql_query_Sql_Statement;
                requestQuery_query_SqlIsNull = false;
            }
            List<Amazon.Context.Model.SqlTableReference> requestQuery_query_Sql_query_Sql_Table = null;
            if (cmdletContext.Query_Sql_Table != null)
            {
                requestQuery_query_Sql_query_Sql_Table = cmdletContext.Query_Sql_Table;
            }
            if (requestQuery_query_Sql_query_Sql_Table != null)
            {
                requestQuery_query_Sql.Tables = requestQuery_query_Sql_query_Sql_Table;
                requestQuery_query_SqlIsNull = false;
            }
             // determine if requestQuery_query_Sql should be set to null
            if (requestQuery_query_SqlIsNull)
            {
                requestQuery_query_Sql = null;
            }
            if (requestQuery_query_Sql != null)
            {
                request.Query.Sql = requestQuery_query_Sql;
                requestQueryIsNull = false;
            }
             // determine if request.Query should be set to null
            if (requestQueryIsNull)
            {
                request.Query = null;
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
        
        private Amazon.Context.Model.ExecuteSqlResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.ExecuteSqlRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "ExecuteSql");
            try
            {
                return client.ExecuteSqlAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ConnectionId { get; set; }
            public System.String Query_Sql_Statement { get; set; }
            public List<Amazon.Context.Model.SqlTableReference> Query_Sql_Table { get; set; }
            public System.Func<Amazon.Context.Model.ExecuteSqlResponse, InvokeCTXSqlCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
