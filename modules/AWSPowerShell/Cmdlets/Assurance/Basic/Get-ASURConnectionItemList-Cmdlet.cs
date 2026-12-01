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
using Amazon.Assurance;
using Amazon.Assurance.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ASUR
{
    /// <summary>
    /// Lists the items that a connection can access, one level at a time, to help you find
    /// a document without knowing its URL. The list contains only items that the connection
    /// is authorized to access. If more results are available, the response includes <c>nextToken</c>.
    /// To get the next page, call this operation again with that token.
    /// 
    ///  
    /// <para>
    /// To list the top level, omit <c>parentId</c>. To list the contents of an item, such
    /// as a repository, site, library, or folder, specify its <c>id</c>. You can't list the
    /// contents of a <c>FILE</c>.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "ASURConnectionItemList")]
    [OutputType("Amazon.Assurance.Model.ConnectionItem")]
    [AWSCmdlet("Calls the AWS Assurance ListConnectionItems API operation.", Operation = new[] {"ListConnectionItems"}, SelectReturnType = typeof(Amazon.Assurance.Model.ListConnectionItemsResponse))]
    [AWSCmdletOutput("Amazon.Assurance.Model.ConnectionItem or Amazon.Assurance.Model.ListConnectionItemsResponse",
        "This cmdlet returns a collection of Amazon.Assurance.Model.ConnectionItem objects.",
        "The service call response (type Amazon.Assurance.Model.ListConnectionItemsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetASURConnectionItemListCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ProviderConfig_Github_Account
        /// <summary>
        /// <para>
        /// <para>The name of the GitHub organization or user account. This is the <c>github.account</c>
        /// value in <c>ListEnvironmentConnections</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_Github_Account { get; set; }
        #endregion
        
        #region Parameter ConnectionId
        /// <summary>
        /// <para>
        /// <para>The ID of the GitHub or SharePoint connection to browse, as returned by <c>ListEnvironmentConnections</c>.
        /// An Amazon S3 connection has no ID. To browse one, use <c>providerConfig</c>.</para><para>Specify either <c>connectionId</c> or <c>providerConfig</c>, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ConnectionId { get; set; }
        #endregion
        
        #region Parameter EnvironmentArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of this governance environment.</para>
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
        public System.String EnvironmentArn { get; set; }
        #endregion
        
        #region Parameter ParentId
        /// <summary>
        /// <para>
        /// <para>The ID of the item whose contents you want to list. To list the top level, omit this
        /// parameter.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ParentId { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_S3_SourceUri
        /// <summary>
        /// <para>
        /// <para>The Amazon S3 URI of the connection. To find it, call <c>ListEnvironmentConnections</c>
        /// and read <c>s3.sourceUri</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_S3_SourceUri { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_Sharepoint_TenantId
        /// <summary>
        /// <para>
        /// <para>The ID of the Microsoft Entra tenant. This is the <c>sharepoint.tenantId</c> value
        /// in <c>ListEnvironmentConnections</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_Sharepoint_TenantId { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of items to return on one page. If you omit it, the operation uses
        /// its default page size.</para>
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
        /// <para>The token for the next page of results, from a previous response.</para>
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.ListConnectionItemsResponse).
        /// Specifying the name of a property of type Amazon.Assurance.Model.ListConnectionItemsResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.ListConnectionItemsResponse, GetASURConnectionItemListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ConnectionId = this.ConnectionId;
            context.EnvironmentArn = this.EnvironmentArn;
            #if MODULAR
            if (this.EnvironmentArn == null && ParameterWasBound(nameof(this.EnvironmentArn)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            context.ParentId = this.ParentId;
            context.ProviderConfig_Github_Account = this.ProviderConfig_Github_Account;
            context.ProviderConfig_S3_SourceUri = this.ProviderConfig_S3_SourceUri;
            context.ProviderConfig_Sharepoint_TenantId = this.ProviderConfig_Sharepoint_TenantId;
            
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
            var request = new Amazon.Assurance.Model.ListConnectionItemsRequest();
            
            if (cmdletContext.ConnectionId != null)
            {
                request.ConnectionId = cmdletContext.ConnectionId;
            }
            if (cmdletContext.EnvironmentArn != null)
            {
                request.EnvironmentArn = cmdletContext.EnvironmentArn;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.ParentId != null)
            {
                request.ParentId = cmdletContext.ParentId;
            }
            
             // populate ProviderConfig
            var requestProviderConfigIsNull = true;
            request.ProviderConfig = new Amazon.Assurance.Model.ConnectionProviderKey();
            Amazon.Assurance.Model.GitHubConnectionKey requestProviderConfig_providerConfig_Github = null;
            
             // populate Github
            var requestProviderConfig_providerConfig_GithubIsNull = true;
            requestProviderConfig_providerConfig_Github = new Amazon.Assurance.Model.GitHubConnectionKey();
            System.String requestProviderConfig_providerConfig_Github_providerConfig_Github_Account = null;
            if (cmdletContext.ProviderConfig_Github_Account != null)
            {
                requestProviderConfig_providerConfig_Github_providerConfig_Github_Account = cmdletContext.ProviderConfig_Github_Account;
            }
            if (requestProviderConfig_providerConfig_Github_providerConfig_Github_Account != null)
            {
                requestProviderConfig_providerConfig_Github.Account = requestProviderConfig_providerConfig_Github_providerConfig_Github_Account;
                requestProviderConfig_providerConfig_GithubIsNull = false;
            }
             // determine if requestProviderConfig_providerConfig_Github should be set to null
            if (requestProviderConfig_providerConfig_GithubIsNull)
            {
                requestProviderConfig_providerConfig_Github = null;
            }
            if (requestProviderConfig_providerConfig_Github != null)
            {
                request.ProviderConfig.Github = requestProviderConfig_providerConfig_Github;
                requestProviderConfigIsNull = false;
            }
            Amazon.Assurance.Model.S3ConnectionKey requestProviderConfig_providerConfig_S3 = null;
            
             // populate S3
            var requestProviderConfig_providerConfig_S3IsNull = true;
            requestProviderConfig_providerConfig_S3 = new Amazon.Assurance.Model.S3ConnectionKey();
            System.String requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri = null;
            if (cmdletContext.ProviderConfig_S3_SourceUri != null)
            {
                requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri = cmdletContext.ProviderConfig_S3_SourceUri;
            }
            if (requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri != null)
            {
                requestProviderConfig_providerConfig_S3.SourceUri = requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri;
                requestProviderConfig_providerConfig_S3IsNull = false;
            }
             // determine if requestProviderConfig_providerConfig_S3 should be set to null
            if (requestProviderConfig_providerConfig_S3IsNull)
            {
                requestProviderConfig_providerConfig_S3 = null;
            }
            if (requestProviderConfig_providerConfig_S3 != null)
            {
                request.ProviderConfig.S3 = requestProviderConfig_providerConfig_S3;
                requestProviderConfigIsNull = false;
            }
            Amazon.Assurance.Model.SharePointConnectionKey requestProviderConfig_providerConfig_Sharepoint = null;
            
             // populate Sharepoint
            var requestProviderConfig_providerConfig_SharepointIsNull = true;
            requestProviderConfig_providerConfig_Sharepoint = new Amazon.Assurance.Model.SharePointConnectionKey();
            System.String requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId = null;
            if (cmdletContext.ProviderConfig_Sharepoint_TenantId != null)
            {
                requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId = cmdletContext.ProviderConfig_Sharepoint_TenantId;
            }
            if (requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId != null)
            {
                requestProviderConfig_providerConfig_Sharepoint.TenantId = requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId;
                requestProviderConfig_providerConfig_SharepointIsNull = false;
            }
             // determine if requestProviderConfig_providerConfig_Sharepoint should be set to null
            if (requestProviderConfig_providerConfig_SharepointIsNull)
            {
                requestProviderConfig_providerConfig_Sharepoint = null;
            }
            if (requestProviderConfig_providerConfig_Sharepoint != null)
            {
                request.ProviderConfig.Sharepoint = requestProviderConfig_providerConfig_Sharepoint;
                requestProviderConfigIsNull = false;
            }
             // determine if request.ProviderConfig should be set to null
            if (requestProviderConfigIsNull)
            {
                request.ProviderConfig = null;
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
        
        private Amazon.Assurance.Model.ListConnectionItemsResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.ListConnectionItemsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "ListConnectionItems");
            try
            {
                return client.ListConnectionItemsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ConnectionId { get; set; }
            public System.String EnvironmentArn { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public System.String ParentId { get; set; }
            public System.String ProviderConfig_Github_Account { get; set; }
            public System.String ProviderConfig_S3_SourceUri { get; set; }
            public System.String ProviderConfig_Sharepoint_TenantId { get; set; }
            public System.Func<Amazon.Assurance.Model.ListConnectionItemsResponse, GetASURConnectionItemListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Items;
        }
        
    }
}
