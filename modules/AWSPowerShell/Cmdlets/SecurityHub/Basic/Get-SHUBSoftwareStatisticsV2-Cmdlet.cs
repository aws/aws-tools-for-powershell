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
using Amazon.SecurityHub;
using Amazon.SecurityHub.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SHUB
{
    /// <summary>
    /// Retrieves aggregated counts of software packages installed on your resources, grouped
    /// by a field that you specify. For example, you can return the most common package types
    /// or the accounts with the most installed packages.
    /// 
    ///  
    /// <para>
    /// Each count is the number of package-to-resource pairs that match the grouping value.
    /// A package installed on three resources contributes three to the count.
    /// </para><para>
    /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
    /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
    /// you can aggregate software from your entire organization or from specific organizational
    /// units. Only the delegated administrator account can use <c>Scopes</c>.
    /// </para><para>
    /// This operation doesn't paginate. Use <c>MaxStatisticResults</c> to control how many
    /// grouping values are returned.
    /// </para><para>
    /// If the Security Hub Essentials plan isn't enabled for your account, this operation
    /// returns an <c>AccessDeniedException</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Get", "SHUBSoftwareStatisticsV2")]
    [OutputType("Amazon.SecurityHub.Model.GroupByResult")]
    [AWSCmdlet("Calls the AWS SecurityHub GetSoftwareStatisticsV2 API operation.", Operation = new[] {"GetSoftwareStatisticsV2"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.GroupByResult or Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response",
        "This cmdlet returns a collection of Amazon.SecurityHub.Model.GroupByResult objects.",
        "The service call response (type Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response) can be returned by specifying '-Select *'."
    )]
    public partial class GetSHUBSoftwareStatisticsV2Cmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Scopes_AwsOrganization
        /// <summary>
        /// <para>
        /// <para>A list of Organizations scopes to include in the query results. Each entry in the
        /// list specifies an organization or organizational unit to include for the delegated
        /// administrator's account. If the list specifies multiple entries, the entries are combined
        /// using OR logic.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Scopes_AwsOrganizations")]
        public Amazon.SecurityHub.Model.AwsOrganizationScope[] Scopes_AwsOrganization { get; set; }
        #endregion
        
        #region Parameter GroupByRule
        /// <summary>
        /// <para>
        /// <para>How software statistics should be aggregated and organized in the response.</para><para />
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
        [Alias("GroupByRules")]
        public Amazon.SecurityHub.Model.SoftwareGroupByRule[] GroupByRule { get; set; }
        #endregion
        
        #region Parameter MaxStatisticResult
        /// <summary>
        /// <para>
        /// <para>The maximum number of grouping values to return. Valid values are 1–400. The default
        /// is 400.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxStatisticResults")]
        public System.Int32? MaxStatisticResult { get; set; }
        #endregion
        
        #region Parameter SortOrder
        /// <summary>
        /// <para>
        /// <para>Sorts aggregated statistics by count. The default is descending, which returns the
        /// values with the highest counts first.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.SortOrder")]
        public Amazon.SecurityHub.SortOrder SortOrder { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'GroupByResults'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "GroupByResults";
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
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response, GetSHUBSoftwareStatisticsV2Cmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.GroupByRule != null)
            {
                context.GroupByRule = new List<Amazon.SecurityHub.Model.SoftwareGroupByRule>(this.GroupByRule);
            }
            #if MODULAR
            if (this.GroupByRule == null && ParameterWasBound(nameof(this.GroupByRule)))
            {
                WriteWarning("You are passing $null as a value for parameter GroupByRule which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MaxStatisticResult = this.MaxStatisticResult;
            if (this.Scopes_AwsOrganization != null)
            {
                context.Scopes_AwsOrganization = new List<Amazon.SecurityHub.Model.AwsOrganizationScope>(this.Scopes_AwsOrganization);
            }
            context.SortOrder = this.SortOrder;
            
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
            var request = new Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Request();
            
            if (cmdletContext.GroupByRule != null)
            {
                request.GroupByRules = cmdletContext.GroupByRule;
            }
            if (cmdletContext.MaxStatisticResult != null)
            {
                request.MaxStatisticResults = cmdletContext.MaxStatisticResult.Value;
            }
            
             // populate Scopes
            var requestScopesIsNull = true;
            request.Scopes = new Amazon.SecurityHub.Model.SoftwareScopes();
            List<Amazon.SecurityHub.Model.AwsOrganizationScope> requestScopes_scopes_AwsOrganization = null;
            if (cmdletContext.Scopes_AwsOrganization != null)
            {
                requestScopes_scopes_AwsOrganization = cmdletContext.Scopes_AwsOrganization;
            }
            if (requestScopes_scopes_AwsOrganization != null)
            {
                request.Scopes.AwsOrganizations = requestScopes_scopes_AwsOrganization;
                requestScopesIsNull = false;
            }
             // determine if request.Scopes should be set to null
            if (requestScopesIsNull)
            {
                request.Scopes = null;
            }
            if (cmdletContext.SortOrder != null)
            {
                request.SortOrder = cmdletContext.SortOrder;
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
        
        private Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Request request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "GetSoftwareStatisticsV2");
            try
            {
                return client.GetSoftwareStatisticsV2Async(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.SecurityHub.Model.SoftwareGroupByRule> GroupByRule { get; set; }
            public System.Int32? MaxStatisticResult { get; set; }
            public List<Amazon.SecurityHub.Model.AwsOrganizationScope> Scopes_AwsOrganization { get; set; }
            public Amazon.SecurityHub.SortOrder SortOrder { get; set; }
            public System.Func<Amazon.SecurityHub.Model.GetSoftwareStatisticsV2Response, GetSHUBSoftwareStatisticsV2Cmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.GroupByResults;
        }
        
    }
}
