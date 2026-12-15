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
using Amazon.MarketplaceDiscovery;
using Amazon.MarketplaceDiscovery.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.MKTD
{
    /// <summary>
    /// Retrieves the available facet values for filtering listings, such as categories, pricing
    /// models, fulfillment option types, publishers, and customer ratings. Each facet value
    /// includes a count of matching listings.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Search", "MKTDFacet", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse")]
    [AWSCmdlet("Calls the AWS Marketplace Discovery SearchFacets API operation.", Operation = new[] {"SearchFacets"}, SelectReturnType = typeof(Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse))]
    [AWSCmdletOutput("Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse",
        "This cmdlet returns an Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse object containing multiple properties."
    )]
    public partial class SearchMKTDFacetCmdlet : AmazonMarketplaceDiscoveryClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter FacetType
        /// <summary>
        /// <para>
        /// <para>The facet types to retrieve. If you omit this field or leave it empty, the service
        /// returns all available facets. The values for each facet type are as follows:</para><dl><dt>AVERAGE_CUSTOMER_RATING</dt><dd><para>Average customer ratings. To filter by rating, use <c>MIN_AVERAGE_CUSTOMER_RATING</c>
        /// and <c>MAX_AVERAGE_CUSTOMER_RATING</c>.</para></dd><dt>CATEGORY</dt><dd><para>Category identifiers.</para></dd><dt>CERTIFICATES</dt><dd><para>Certification identifiers, such as <c>ISO_27001</c> or <c>SOC2_TYPE_2</c>.</para></dd><dt>DEPLOYED_ON_AWS</dt><dd><para>The single value <c>DEPLOYED_ON_AWS</c>, for listings whose products are deployed
        /// on AWS infrastructure.</para></dd><dt>FULFILLMENT_OPTION_TYPE</dt><dd><para>Fulfillment option types, such as <c>SAAS</c>, <c>AMAZON_MACHINE_IMAGE</c>, or <c>CONTAINER</c>.</para></dd><dt>NUMBER_OF_PRODUCTS</dt><dd><para><c>SINGLE_PRODUCT</c> for single-product listings and <c>MULTI_PRODUCT</c> for multi-product
        /// solutions.</para></dd><dt>PAYMENT_PROTOCOL</dt><dd><para><c>PaymentProtocolType</c> values, such as <c>X402</c>.</para></dd><dt>PRICING_MODEL</dt><dd><para>Pricing models, such as <c>BYOL</c> or <c>USAGE</c>.</para></dd><dt>PRICING_UNIT</dt><dd><para>Pricing units, such as <c>USERS</c>, <c>HOSTS</c>, or <c>REQUESTS</c>.</para></dd><dt>PUBLISHER</dt><dd><para>Publisher identifiers.</para></dd><dt>SELLER_ENGAGEMENT</dt><dd><para><c>SellerEngagementType</c> values, such as <c>BUY_NOW</c> or <c>REQUEST_FOR_DEMO</c>.</para></dd><dt>SPECIALIZATION</dt><dd><para>Specialization identifiers.</para></dd><dt>SPECIALIZATION_CATEGORY</dt><dd><para>Specialization category identifiers.</para></dd><dt>TRUST_CENTER</dt><dd><para>The single value <c>HAS_TRUST_CENTER</c>, for listings that have a trust center.</para></dd></dl><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("FacetTypes")]
        public System.String[] FacetType { get; set; }
        #endregion
        
        #region Parameter Filter
        /// <summary>
        /// <para>
        /// <para>Filters to apply before retrieving facets. A result must match every filter. Within
        /// one filter, a result matches if it has any of the values.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filters")]
        public Amazon.MarketplaceDiscovery.Model.SearchFilter[] Filter { get; set; }
        #endregion
        
        #region Parameter Locale
        /// <summary>
        /// <para>
        /// <para>The preferred locale for response content, as a Best Current Practice 47 (BCP 47)
        /// language tag or a comma-separated priority list of language tags. See <c>Locale</c>
        /// for supported values, constraints, fallback behavior, and the default locale. If you
        /// omit this field, the service returns content in the default locale.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Locale { get; set; }
        #endregion
        
        #region Parameter SearchText
        /// <summary>
        /// <para>
        /// <para>The search query text to filter listings before retrieving facets.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        public System.String SearchText { get; set; }
        #endregion
        
        #region Parameter NextToken
        /// <summary>
        /// <para>
        /// <para>If the service returns <c>nextToken</c>, more results are available. The value of
        /// <c>nextToken</c> is a unique pagination token for each page. Make the call again with
        /// the returned token to retrieve the next page. Keep all other arguments unchanged.
        /// Each pagination token expires after 24 hours. An expired pagination token returns
        /// a <c>ValidationException</c>.</para>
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse).
        /// Specifying the name of a property of type Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Search-MKTDFacet (SearchFacets)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse, SearchMKTDFacetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.FacetType != null)
            {
                context.FacetType = new List<System.String>(this.FacetType);
            }
            if (this.Filter != null)
            {
                context.Filter = new List<Amazon.MarketplaceDiscovery.Model.SearchFilter>(this.Filter);
            }
            context.Locale = this.Locale;
            context.NextToken = this.NextToken;
            context.SearchText = this.SearchText;
            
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
            var request = new Amazon.MarketplaceDiscovery.Model.SearchFacetsRequest();
            
            if (cmdletContext.FacetType != null)
            {
                request.FacetTypes = cmdletContext.FacetType;
            }
            if (cmdletContext.Filter != null)
            {
                request.Filters = cmdletContext.Filter;
            }
            if (cmdletContext.Locale != null)
            {
                request.Locale = cmdletContext.Locale;
            }
            if (cmdletContext.SearchText != null)
            {
                request.SearchText = cmdletContext.SearchText;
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
        
        private Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse CallAWSServiceOperation(IAmazonMarketplaceDiscovery client, Amazon.MarketplaceDiscovery.Model.SearchFacetsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Marketplace Discovery", "SearchFacets");
            try
            {
                return client.SearchFacetsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> FacetType { get; set; }
            public List<Amazon.MarketplaceDiscovery.Model.SearchFilter> Filter { get; set; }
            public System.String Locale { get; set; }
            public System.String NextToken { get; set; }
            public System.String SearchText { get; set; }
            public System.Func<Amazon.MarketplaceDiscovery.Model.SearchFacetsResponse, SearchMKTDFacetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
