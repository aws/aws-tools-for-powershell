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
using Amazon.CostExplorer;
using Amazon.CostExplorer.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CE
{
    /// <summary>
    /// Retrieves all available filter values for a specified filter over a period of time.
    /// You can search the dimension values for an arbitrary string.<br/><br/>In the AWS.Tools.CostExplorer module, this cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "CEDimensionValue")]
    [OutputType("Amazon.CostExplorer.Model.GetDimensionValuesResponse")]
    [AWSCmdlet("Calls the AWS Cost Explorer Service GetDimensionValues API operation.", Operation = new[] {"GetDimensionValues"}, SelectReturnType = typeof(Amazon.CostExplorer.Model.GetDimensionValuesResponse))]
    [AWSCmdletOutput("Amazon.CostExplorer.Model.GetDimensionValuesResponse",
        "This cmdlet returns an Amazon.CostExplorer.Model.GetDimensionValuesResponse object containing multiple properties."
    )]
    public partial class GetCEDimensionValueCmdlet : AmazonCostExplorerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter BillingViewArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) that uniquely identifies a specific billing view. The
        /// ARN is used to specify which particular billing view you want to interact with or
        /// retrieve information from when making API calls related to Amazon Web Services Billing
        /// and Cost Management features. The BillingViewArn can be retrieved by calling the ListBillingViews
        /// API.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String BillingViewArn { get; set; }
        #endregion
        
        #region Parameter Context
        /// <summary>
        /// <para>
        /// <para>The context for the call to <c>GetDimensionValues</c>. This can be <c>COST_AND_USAGE</c>,
        /// <c>RESERVATIONS</c>, or <c>SAVINGS_PLANS</c>. The default value is <c>COST_AND_USAGE</c>.
        /// If the context is set to <c>RESERVATIONS</c>, the resulting dimension values can be
        /// used in the <c>GetReservationUtilization</c> operation. <c>GetReservationCoverage</c>
        /// filters match cost and usage data, so use <c>COST_AND_USAGE</c> values for them. If
        /// the context is set to <c>SAVINGS_PLANS</c>, the resulting dimension values can be
        /// used in the <c>GetSavingsPlansUtilization</c> and <c>GetSavingsPlansUtilizationDetails</c>
        /// operations. If the context is set to <c>COST_AND_USAGE</c>, the resulting dimension
        /// values can be used in the <c>GetCostAndUsage</c> operation.</para><para>If you set the context to <c>COST_AND_USAGE</c>, you can use the following dimensions
        /// for searching:</para><ul><li><para>AZ - The Availability Zone. An example is <c>us-east-1a</c>.</para></li><li><para>BILLING_ENTITY - The Amazon Web Services seller that your account is with. Possible
        /// values are the following:</para><para>- Amazon Web Services(Amazon Web Services): The entity that sells Amazon Web Services
        /// services.</para><para>- AISPL (Amazon Internet Services Pvt. Ltd.): The local Indian entity that's an acting
        /// reseller for Amazon Web Services services in India.</para><para>- Amazon Web Services Marketplace: The entity that supports the sale of solutions
        /// that are built on Amazon Web Services by third-party software providers.</para></li><li><para>CACHE_ENGINE - The Amazon ElastiCache engine. Examples are <c>Redis</c>, <c>Valkey</c>,
        /// and <c>Memcached</c>.</para></li><li><para>DEPLOYMENT_OPTION - The scope of Amazon Relational Database Service deployments. Examples
        /// are <c>Single-AZ</c> and <c>Multi-AZ</c>.</para></li><li><para>DATABASE_ENGINE - The Amazon Relational Database Service database engine. Examples
        /// are <c>Aurora MySQL</c>, <c>Aurora PostgreSQL</c>, and <c>MySQL</c>.</para></li><li><para>INSTANCE_TYPE - The type of Amazon EC2 instance. An example is <c>m4.xlarge</c>.</para></li><li><para>INSTANCE_TYPE_FAMILY - A family of instance types optimized to fit different use cases.
        /// The value is the family code, such as <c>m5</c> or <c>c6g</c> for Amazon EC2. The
        /// casing of the code follows each service's product catalog, for example <c>R6G</c>
        /// for Amazon Relational Database Service.</para></li><li><para>INVOICING_ENTITY - The name of the entity that issues the Amazon Web Services invoice.</para></li><li><para>LEGAL_ENTITY_NAME - The name of the organization that sells you Amazon Web Services
        /// services, such as Amazon Web Services.</para></li><li><para>LINKED_ACCOUNT - The description in the attribute map that includes the full name
        /// of the member account. The value field contains the Amazon Web Services ID of the
        /// member account.</para></li><li><para>OPERATING_SYSTEM - The operating system. Examples are <c>Linux/UNIX</c>, <c>Windows
        /// (Amazon VPC)</c>, and <c>Red Hat Enterprise Linux</c>.</para></li><li><para>OPERATION - The action performed. Examples include <c>RunInstance</c> and <c>CreateBucket</c>.</para></li><li><para>PLATFORM - The operating system or platform of the usage. Examples are <c>Linux/UNIX</c>,
        /// <c>Windows (Amazon VPC)</c>, and <c>Red Hat Enterprise Linux</c>.</para></li><li><para>PRODUCT_ATTRIBUTE - The product attributes of supported services, such as the model
        /// provider or the model for Amazon Bedrock.</para></li><li><para>PURCHASE_TYPE - The reservation type of the purchase that this usage is related to.
        /// Examples include <c>On Demand Instances</c>, <c>Standard Reserved Instances</c>, <c>Spot
        /// Instances</c>, and <c>Savings Plans</c>.</para></li><li><para>RESERVATION_ID - The unique identifier for an Amazon Web Services Reservation Instance.</para></li><li><para>SAVINGS_PLAN_ARN - The unique identifier for your Savings Plans.</para></li><li><para>SAVINGS_PLANS_TYPE - Type of Savings Plans. Examples are <c>ComputeSavingsPlans</c>
        /// and <c>EC2InstanceSavingsPlans</c>.</para></li><li><para>SERVICE - The Amazon Web Services service such as Amazon DynamoDB.</para></li><li><para>TENANCY - The tenancy of a resource. Examples are <c>Shared</c>, <c>Dedicated</c>,
        /// and <c>Host</c>.</para></li><li><para>USAGE_TYPE - The type of usage. An example is DataTransfer-In-Bytes. The response
        /// for the <c>GetDimensionValues</c> operation includes a unit attribute. Examples include
        /// GB and Hrs.</para></li><li><para>USAGE_TYPE_GROUP - The grouping of common usage types. An example is Amazon EC2: CloudWatch
        /// – Alarms. The response for this operation includes a unit attribute.</para></li><li><para>REGION - The Amazon Web Services Region.</para></li><li><para>RECORD_TYPE - The different types of charges such as Reserved Instance (RI) fees,
        /// usage costs, tax refunds, and credits. Examples include <c>Usage</c>, <c>Credit</c>,
        /// <c>Tax</c>, <c>Recurring</c>, <c>Upfront</c>, and <c>Support</c>.</para></li><li><para>RESOURCE_ID - The unique identifier of the resource. ResourceId is an opt-in feature
        /// that is available for the last 14 days, for the services that you opt in to in Cost
        /// Management Console preferences.</para></li><li><para>IAM_PRINCIPAL – The IAM principal that made your AI requests. Cost Explorer removes
        /// the session name from an assumed role, and keeps it for an IAM Identity Center session.</para></li><li><para>IDENTITY_CENTER_GROUP – The IAM Identity Center group ID on your AI usage. Your usage
        /// counts under every group that its IAM Identity Center user belongs to.</para></li><li><para>IDENTITY_CENTER_USER – The IAM Identity Center user ID on your AI usage.</para></li></ul><para>Dimension values are case-sensitive and must match exactly when you use them in a
        /// filter. Use <c>GetDimensionValues</c> to list the values that are available for your
        /// account.</para><para>If you set the context to <c>RESERVATIONS</c>, you can use the following dimensions
        /// for searching:</para><ul><li><para>AZ - The Availability Zone. An example is <c>us-east-1a</c>.</para></li><li><para>INSTANCE_TYPE - The type of Amazon EC2 instance. An example is <c>m4.xlarge</c>.</para></li><li><para>INSTANCE_TYPE_FAMILY - The family of the instance type. An example is <c>m5</c>.</para></li><li><para>LINKED_ACCOUNT - The Amazon Web Services ID of the member account. The <c>name</c>
        /// attribute contains the full name of the member account.</para></li><li><para>PLATFORM - The platform of the reservation. For Amazon EC2, examples are <c>Linux/UNIX</c>,
        /// <c>Windows</c>, and <c>Red Hat Enterprise Linux</c>. For Amazon Relational Database
        /// Service and Amazon ElastiCache, the value is the engine, such as <c>MySQL</c> or <c>Redis</c>.
        /// These values can differ from the <c>COST_AND_USAGE</c> values, for example <c>Windows</c>
        /// instead of <c>Windows (Amazon VPC)</c>.</para></li><li><para>REGION - The Amazon Web Services Region.</para></li><li><para>SCOPE (Utilization only) - The scope of a Reserved Instance (RI). Values are <c>Region</c>
        /// and <c>Availability Zone</c>.</para></li><li><para>SERVICE - The Amazon Web Services service of the reservation, such as Amazon Relational
        /// Database Service.</para></li><li><para>TENANCY - The tenancy of the reservation. Values are <c>Shared</c> and <c>Dedicated</c>.</para></li></ul><para>If you set the context to <c>SAVINGS_PLANS</c>, you can use the following dimensions
        /// for searching:</para><ul><li><para>SAVINGS_PLANS_TYPE - Type of Savings Plans. Examples are <c>ComputeSavingsPlans</c>,
        /// <c>EC2InstanceSavingsPlans</c>, <c>SageMakerSavingsPlans</c>, and <c>DatabaseSavingsPlans</c>.</para></li><li><para>PAYMENT_OPTION - The payment option for the given Savings Plans (for example, All
        /// Upfront)</para></li><li><para>REGION - The Amazon Web Services Region.</para></li><li><para>INSTANCE_TYPE_FAMILY - The family of instances (For example, <c>m5</c>)</para></li><li><para>LINKED_ACCOUNT - The Amazon Web Services ID of the member account. The <c>name</c>
        /// attribute contains the full name of the member account.</para></li><li><para>SAVINGS_PLAN_ARN - The unique identifier for your Savings Plans.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CostExplorer.Context")]
        public Amazon.CostExplorer.Context Context { get; set; }
        #endregion
        
        #region Parameter Dimension
        /// <summary>
        /// <para>
        /// <para>The name of the dimension. Each <c>Dimension</c> is available for a different <c>Context</c>.
        /// For more information, see <c>Context</c>. <c>LINK_ACCOUNT_NAME</c> and <c>SERVICE_CODE</c>
        /// can only be used in <a href="https://docs.aws.amazon.com/aws-cost-management/latest/APIReference/AAPI_CostCategoryRule.html">CostCategoryRule</a>.
        /// </para><para><c>PRODUCT_ATTRIBUTE</c> returns the product attribute keys that are available for
        /// your costs of supported services, or the values of the key that you specify in <c>DimensionKey</c>.
        /// <c>PRODUCT_ATTRIBUTE</c> is supported only in the <c>COST_AND_USAGE</c> context.</para><para><c>IAM_PRINCIPAL</c>, <c>IDENTITY_CENTER_GROUP</c>, and <c>IDENTITY_CENTER_USER</c>
        /// return values from your artificial intelligence (AI) usage only.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CostExplorer.Dimension")]
        public Amazon.CostExplorer.Dimension Dimension { get; set; }
        #endregion
        
        #region Parameter DimensionKey
        /// <summary>
        /// <para>
        /// <para>The product attribute key to return values for, such as <c>model</c>. If you omit
        /// <c>DimensionKey</c> or set it to an empty string, the response lists the product attribute
        /// keys that are available for your costs of supported services instead. For the supported
        /// services, see <a href="https://docs.aws.amazon.com/aws-cost-management/latest/APIReference/API_ProductAttributeValues.html">ProductAttributeValues</a>.</para><para>If you specify a key, the response lists the values of that key. If some of your costs
        /// have no value for the key, the response includes an empty-string value. Keys are case-sensitive,
        /// and a key that doesn't exist returns no values other than an empty string.</para><para>You can specify <c>DimensionKey</c> only when <c>Dimension</c> is <c>PRODUCT_ATTRIBUTE</c>.
        /// If you also specify <c>SortBy</c>, <c>DimensionKey</c> is required. As a result, you
        /// can't list product attribute keys when you use <c>SortBy</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DimensionKey { get; set; }
        #endregion
        
        #region Parameter Filter
        /// <summary>
        /// <para>
        /// <para>To filter your results, use an <a href="https://docs.aws.amazon.com/aws-cost-management/latest/APIReference/API_Expression.html">Expression</a>
        /// object.</para><para>The supported filter shapes depend on <c>Context</c> and on whether you specify <c>SortBy</c>:</para><ul><li><para><c>COST_AND_USAGE</c> without <c>SortBy</c>: a single <c>Dimensions</c>, <c>Tags</c>,
        /// or <c>CostCategories</c> expression, or one <c>And</c> of such expressions. <c>Or</c>,
        /// <c>Not</c>, and an <c>And</c> inside another <c>And</c> aren't supported.</para></li><li><para><c>COST_AND_USAGE</c> with <c>SortBy</c>: <c>And</c>, <c>Or</c>, and <c>Not</c> are
        /// supported, nested up to four levels.</para></li><li><para><c>RESERVATIONS</c> and <c>SAVINGS_PLANS</c>: a single <c>Dimensions</c> expression,
        /// a <c>Not</c> expression that contains one <c>Dimensions</c> expression, or one <c>And</c>
        /// of such expressions. Each dimension can appear only once. <c>Or</c>, <c>Tags</c>,
        /// <c>CostCategories</c>, and an <c>And</c> inside another <c>And</c> aren't supported.
        /// For <c>RESERVATIONS</c>, don't specify <c>MatchOptions</c>. For <c>SAVINGS_PLANS</c>,
        /// <c>MatchOptions</c> can be only <c>EQUALS</c>, or <c>EQUALS</c> and <c>CASE_SENSITIVE</c>.
        /// <c>SortBy</c> isn't supported in these contexts.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CostExplorer.Model.Expression Filter { get; set; }
        #endregion
        
        #region Parameter SearchString
        /// <summary>
        /// <para>
        /// <para>The value that you want to search the filter values for.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SearchString { get; set; }
        #endregion
        
        #region Parameter SortBy
        /// <summary>
        /// <para>
        /// <para>The value that you want to sort the data by.</para><para>The key represents cost and usage metrics. The following values are supported:</para><ul><li><para><c>BlendedCost</c></para></li><li><para><c>UnblendedCost</c></para></li><li><para><c>AmortizedCost</c></para></li><li><para><c>NetAmortizedCost</c></para></li><li><para><c>NetUnblendedCost</c></para></li><li><para><c>UsageQuantity</c></para></li><li><para><c>NormalizedUsageAmount</c></para></li><li><para><c>BilledCost</c></para></li><li><para><c>ContractedCost</c></para></li><li><para><c>ListCost</c></para></li><li><para><c>PublicEquivalentBilledCost</c></para></li><li><para><c>PublicOnDemandCost</c></para></li></ul><para>The supported values for the <c>SortOrder</c> key are <c>ASCENDING</c> or <c>DESCENDING</c>.</para><para>When you specify a <c>SortBy</c> paramater, the context must be <c>COST_AND_USAGE</c>.
        /// Further, when using <c>SortBy</c>, <c>NextPageToken</c> and <c>SearchString</c> aren't
        /// supported.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CostExplorer.Model.SortDefinition[] SortBy { get; set; }
        #endregion
        
        #region Parameter TimePeriod
        /// <summary>
        /// <para>
        /// <para>The start date and end date for retrieving the dimension values. The start date is
        /// inclusive, but the end date is exclusive. For example, if <c>start</c> is <c>2017-01-01</c>
        /// and <c>end</c> is <c>2017-05-01</c>, then the cost and usage data is retrieved from
        /// <c>2017-01-01</c> up to and including <c>2017-04-30</c> but not including <c>2017-05-01</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public Amazon.CostExplorer.Model.DateInterval TimePeriod { get; set; }
        #endregion
        
        #region Parameter MaxResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of objects that are returned for this request. If MaxResults isn't
        /// specified with SortBy, the request returns 1000 results as the default value for this
        /// parameter. This field takes effect only when you specify SortBy in the request. If
        /// you don't specify SortBy, Cost Explorer ignores MaxResults.</para><para>For <c>GetDimensionValues</c>, MaxResults has an upper limit of 1000.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxResults")]
        public System.Int32? MaxResult { get; set; }
        #endregion
        
        #region Parameter NextPageToken
        /// <summary>
        /// <para>
        /// <para>The token to retrieve the next set of results. Amazon Web Services provides the token
        /// when the response from a previous call has more results than the maximum page size.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> In the AWS.Tools.CostExplorer module, this parameter is only used if you are manually controlling output pagination of the service API call.
        /// <br/>'NextPageToken' is only returned by the cmdlet when '-Select *' is specified. In order to manually control output pagination, set '-NextPageToken' to null for the first call then set the 'NextPageToken' using the same property output from the previous call for subsequent calls.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NextToken")]
        public System.String NextPageToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CostExplorer.Model.GetDimensionValuesResponse).
        /// Specifying the name of a property of type Amazon.CostExplorer.Model.GetDimensionValuesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
        #endregion
        
        #region Parameter NoAutoIteration
        #if MODULAR
        /// <summary>
        /// By default the cmdlet will auto-iterate and retrieve all results to the pipeline by performing multiple
        /// service calls. If set, the cmdlet will retrieve only the next 'page' of results using the value of NextPageToken
        /// as the start point.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter NoAutoIteration { get; set; }
        #endif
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
                context.Select = CreateSelectDelegate<Amazon.CostExplorer.Model.GetDimensionValuesResponse, GetCEDimensionValueCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BillingViewArn = this.BillingViewArn;
            context.Context = this.Context;
            context.Dimension = this.Dimension;
            #if MODULAR
            if (this.Dimension == null && ParameterWasBound(nameof(this.Dimension)))
            {
                WriteWarning("You are passing $null as a value for parameter Dimension which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DimensionKey = this.DimensionKey;
            context.Filter = this.Filter;
            context.MaxResult = this.MaxResult;
            context.NextPageToken = this.NextPageToken;
            context.SearchString = this.SearchString;
            if (this.SortBy != null)
            {
                context.SortBy = new List<Amazon.CostExplorer.Model.SortDefinition>(this.SortBy);
            }
            context.TimePeriod = this.TimePeriod;
            #if MODULAR
            if (this.TimePeriod == null && ParameterWasBound(nameof(this.TimePeriod)))
            {
                WriteWarning("You are passing $null as a value for parameter TimePeriod which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        #if MODULAR
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            var useParameterSelect = this.Select.StartsWith("^");
            
            // create request and set iteration invariants
            var request = new Amazon.CostExplorer.Model.GetDimensionValuesRequest();
            
            if (cmdletContext.BillingViewArn != null)
            {
                request.BillingViewArn = cmdletContext.BillingViewArn;
            }
            if (cmdletContext.Context != null)
            {
                request.Context = cmdletContext.Context;
            }
            if (cmdletContext.Dimension != null)
            {
                request.Dimension = cmdletContext.Dimension;
            }
            if (cmdletContext.DimensionKey != null)
            {
                request.DimensionKey = cmdletContext.DimensionKey;
            }
            if (cmdletContext.Filter != null)
            {
                request.Filter = cmdletContext.Filter;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = cmdletContext.MaxResult.Value;
            }
            if (cmdletContext.SearchString != null)
            {
                request.SearchString = cmdletContext.SearchString;
            }
            if (cmdletContext.SortBy != null)
            {
                request.SortBy = cmdletContext.SortBy;
            }
            if (cmdletContext.TimePeriod != null)
            {
                request.TimePeriod = cmdletContext.TimePeriod;
            }
            
            // Initialize loop variant and commence piping
            var _nextToken = cmdletContext.NextPageToken;
            var _userControllingPaging = this.NoAutoIteration.IsPresent || ParameterWasBound(nameof(this.NextPageToken));
            
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            do
            {
                request.NextPageToken = _nextToken;
                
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
                    
                    _nextToken = response.NextPageToken;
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
        #else
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            // create request
            var request = new Amazon.CostExplorer.Model.GetDimensionValuesRequest();
            
            if (cmdletContext.BillingViewArn != null)
            {
                request.BillingViewArn = cmdletContext.BillingViewArn;
            }
            if (cmdletContext.Context != null)
            {
                request.Context = cmdletContext.Context;
            }
            if (cmdletContext.Dimension != null)
            {
                request.Dimension = cmdletContext.Dimension;
            }
            if (cmdletContext.DimensionKey != null)
            {
                request.DimensionKey = cmdletContext.DimensionKey;
            }
            if (cmdletContext.Filter != null)
            {
                request.Filter = cmdletContext.Filter;
            }
            if (cmdletContext.MaxResult != null)
            {
                request.MaxResults = cmdletContext.MaxResult.Value;
            }
            if (cmdletContext.NextPageToken != null)
            {
                request.NextPageToken = cmdletContext.NextPageToken;
            }
            if (cmdletContext.SearchString != null)
            {
                request.SearchString = cmdletContext.SearchString;
            }
            if (cmdletContext.SortBy != null)
            {
                request.SortBy = cmdletContext.SortBy;
            }
            if (cmdletContext.TimePeriod != null)
            {
                request.TimePeriod = cmdletContext.TimePeriod;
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
        #endif
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.CostExplorer.Model.GetDimensionValuesResponse CallAWSServiceOperation(IAmazonCostExplorer client, Amazon.CostExplorer.Model.GetDimensionValuesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Cost Explorer Service", "GetDimensionValues");
            try
            {
                return client.GetDimensionValuesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String BillingViewArn { get; set; }
            public Amazon.CostExplorer.Context Context { get; set; }
            public Amazon.CostExplorer.Dimension Dimension { get; set; }
            public System.String DimensionKey { get; set; }
            public Amazon.CostExplorer.Model.Expression Filter { get; set; }
            public System.Int32? MaxResult { get; set; }
            public System.String NextPageToken { get; set; }
            public System.String SearchString { get; set; }
            public List<Amazon.CostExplorer.Model.SortDefinition> SortBy { get; set; }
            public Amazon.CostExplorer.Model.DateInterval TimePeriod { get; set; }
            public System.Func<Amazon.CostExplorer.Model.GetDimensionValuesResponse, GetCEDimensionValueCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
