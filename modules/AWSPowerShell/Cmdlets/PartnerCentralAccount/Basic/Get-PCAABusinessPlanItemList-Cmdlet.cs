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
using Amazon.PartnerCentralAccount;
using Amazon.PartnerCentralAccount.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.PCAA
{
    /// <summary>
    /// Lists business plan items, most recently updated first. To list the items of one plan,
    /// provide <c>PlanIdentifier</c>. If you don't, the operation lists the items of all
    /// your plans in the catalog. If the response includes <c>NextToken</c>, call the operation
    /// again with that token to get the next page.
    /// 
    ///  
    /// <para>
    /// The filters match item fields such as <c>Type</c> and <c>Status</c>, not the fields
    /// in an item's <c>Detail</c>. Use <c>ParentItemId</c> to list an initiative's activities,
    /// <c>ContributionByItemId</c> to list the goals and key performance indicators (KPIs)
    /// that an item contributes to, and <c>ContributionToItemId</c> to list the items that
    /// contribute to a goal or KPI.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "PCAABusinessPlanItemList")]
    [OutputType("Amazon.PartnerCentralAccount.Model.BusinessPlanItemSummary")]
    [AWSCmdlet("Calls the Partner Central Account API ListBusinessPlanItems API operation.", Operation = new[] {"ListBusinessPlanItems"}, SelectReturnType = typeof(Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse))]
    [AWSCmdletOutput("Amazon.PartnerCentralAccount.Model.BusinessPlanItemSummary or Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse",
        "This cmdlet returns a collection of Amazon.PartnerCentralAccount.Model.BusinessPlanItemSummary objects.",
        "The service call response (type Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetPCAABusinessPlanItemListCmdlet : AmazonPartnerCentralAccountClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Catalog
        /// <summary>
        /// <para>
        /// <para>The catalog to list items in. Use one of the following values:</para><ul><li><para><c>AWS</c> - For production.</para></li><li><para><c>Sandbox</c> - For testing.</para></li></ul>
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
        public System.String Catalog { get; set; }
        #endregion
        
        #region Parameter ContributionByItemId
        /// <summary>
        /// <para>
        /// <para>The ID of an initiative or activity, to list the goals and key performance indicators
        /// (KPIs) that it contributes to. The results list the most recent contribution link
        /// first. Requires <c>PlanIdentifier</c>. You can't use it with <c>ContributionToItemId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ContributionByItemId { get; set; }
        #endregion
        
        #region Parameter ContributionToItemId
        /// <summary>
        /// <para>
        /// <para>The ID of a goal or key performance indicator (KPI), to list the initiatives and activities
        /// that contribute to it. The results list the most recent contribution link first. Requires
        /// <c>PlanIdentifier</c>. You can't use it with <c>ContributionByItemId</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ContributionToItemId { get; set; }
        #endregion
        
        #region Parameter Location
        /// <summary>
        /// <para>
        /// <para>Lists only items with exactly this location. A geographic region such as <c>NORTH_AMERICA</c>
        /// doesn't match items whose location is a sub-region or country in that region.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanLocation")]
        public Amazon.PartnerCentralAccount.BusinessPlanLocation Location { get; set; }
        #endregion
        
        #region Parameter ParentItemId
        /// <summary>
        /// <para>
        /// <para>The ID of an initiative, to list its activities.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ParentItemId { get; set; }
        #endregion
        
        #region Parameter PlanIdentifier
        /// <summary>
        /// <para>
        /// <para>The business plan, to list only that plan's items. If you don't provide it, the operation
        /// lists the items of all your plans in the catalog. Required when you use <c>ContributionByItemId</c>
        /// or <c>ContributionToItemId</c>. Specify one of the following:</para><ul><li><para>The plan ID, for example <c>bp-a1b2c3d4e5f6g</c>.</para></li><li><para>The plan's Amazon Resource Name (ARN). Its catalog must match <c>Catalog</c>.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PlanIdentifier { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>Lists only items with this status.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanItemStatus")]
        public Amazon.PartnerCentralAccount.BusinessPlanItemStatus Status { get; set; }
        #endregion
        
        #region Parameter Type
        /// <summary>
        /// <para>
        /// <para>Lists only items of this type.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.PartnerCentralAccount.BusinessPlanItemType")]
        public Amazon.PartnerCentralAccount.BusinessPlanItemType Type { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of results to return in one page. The default is 25.</para>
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'BusinessPlanItemSummaryList'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse).
        /// Specifying the name of a property of type Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "BusinessPlanItemSummaryList";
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
                context.Select = CreateSelectDelegate<Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse, GetPCAABusinessPlanItemListCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Catalog = this.Catalog;
            #if MODULAR
            if (this.Catalog == null && ParameterWasBound(nameof(this.Catalog)))
            {
                WriteWarning("You are passing $null as a value for parameter Catalog which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ContributionByItemId = this.ContributionByItemId;
            context.ContributionToItemId = this.ContributionToItemId;
            context.Location = this.Location;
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
            context.ParentItemId = this.ParentItemId;
            context.PlanIdentifier = this.PlanIdentifier;
            context.Status = this.Status;
            context.Type = this.Type;
            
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
            var request = new Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsRequest();
            
            if (cmdletContext.Catalog != null)
            {
                request.Catalog = cmdletContext.Catalog;
            }
            if (cmdletContext.ContributionByItemId != null)
            {
                request.ContributionByItemId = cmdletContext.ContributionByItemId;
            }
            if (cmdletContext.ContributionToItemId != null)
            {
                request.ContributionToItemId = cmdletContext.ContributionToItemId;
            }
            if (cmdletContext.Location != null)
            {
                request.Location = cmdletContext.Location;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxResult.Value);
            }
            if (cmdletContext.ParentItemId != null)
            {
                request.ParentItemId = cmdletContext.ParentItemId;
            }
            if (cmdletContext.PlanIdentifier != null)
            {
                request.PlanIdentifier = cmdletContext.PlanIdentifier;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
            }
            if (cmdletContext.Type != null)
            {
                request.Type = cmdletContext.Type;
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
        
        private Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse CallAWSServiceOperation(IAmazonPartnerCentralAccount client, Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Partner Central Account API", "ListBusinessPlanItems");
            try
            {
                return client.ListBusinessPlanItemsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Catalog { get; set; }
            public System.String ContributionByItemId { get; set; }
            public System.String ContributionToItemId { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanLocation Location { get; set; }
            public int? MaxResult { get; set; }
            public System.String NextToken { get; set; }
            public System.String ParentItemId { get; set; }
            public System.String PlanIdentifier { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanItemStatus Status { get; set; }
            public Amazon.PartnerCentralAccount.BusinessPlanItemType Type { get; set; }
            public System.Func<Amazon.PartnerCentralAccount.Model.ListBusinessPlanItemsResponse, GetPCAABusinessPlanItemListCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.BusinessPlanItemSummaryList;
        }
        
    }
}
