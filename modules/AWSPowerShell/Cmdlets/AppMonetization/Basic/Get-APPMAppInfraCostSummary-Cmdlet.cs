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
using Amazon.AppMonetization;
using Amazon.AppMonetization.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.APPM
{
    /// <summary>
    /// Returns infrastructure cost for an app, grouped by service (the default), user, or
    /// time. To use this operation, you must also have permission for ce:GetCostAndUsage
    /// on your primary billing view.
    /// </summary>
    [Cmdlet("Get", "APPMAppInfraCostSummary")]
    [OutputType("Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse")]
    [AWSCmdlet("Calls the AWS App Monetization GetAppInfraCostSummary API operation.", Operation = new[] {"GetAppInfraCostSummary"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse object containing multiple properties."
    )]
    public partial class GetAPPMAppInfraCostSummaryCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app.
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
        public System.String AppId { get; set; }
        #endregion
        
        #region Parameter CostType
        /// <summary>
        /// <para>
        /// Specifies which cost data to return.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.CostType")]
        public Amazon.AppMonetization.CostType CostType { get; set; }
        #endregion
        
        #region Parameter EndedAt
        /// <summary>
        /// <para>
        /// End of the reporting window. Must be after startedAt,
        /// at most 720 hours after it, and not in the future.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.DateTime? EndedAt { get; set; }
        #endregion
        
        #region Parameter FilterBy
        /// <summary>
        /// <para>
        /// Filter constraints keyed by dimension. A filter
        /// dimension may differ from groupBy.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable FilterBy { get; set; }
        #endregion
        
        #region Parameter GroupBy
        /// <summary>
        /// <para>
        /// The breakdown dimension. Defaults to SERVICE when
        /// omitted.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.InfraCostSummaryDimension")]
        public Amazon.AppMonetization.InfraCostSummaryDimension GroupBy { get; set; }
        #endregion
        
        #region Parameter Scope
        /// <summary>
        /// <para>
        /// Required. The environment: live or sandbox.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.RequestScope")]
        public Amazon.AppMonetization.RequestScope Scope { get; set; }
        #endregion
        
        #region Parameter StartedAt
        /// <summary>
        /// <para>
        /// Start of the reporting window.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.DateTime? StartedAt { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse, GetAPPMAppInfraCostSummaryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppId = this.AppId;
            #if MODULAR
            if (this.AppId == null && ParameterWasBound(nameof(this.AppId)))
            {
                WriteWarning("You are passing $null as a value for parameter AppId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CostType = this.CostType;
            #if MODULAR
            if (this.CostType == null && ParameterWasBound(nameof(this.CostType)))
            {
                WriteWarning("You are passing $null as a value for parameter CostType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EndedAt = this.EndedAt;
            #if MODULAR
            if (this.EndedAt == null && ParameterWasBound(nameof(this.EndedAt)))
            {
                WriteWarning("You are passing $null as a value for parameter EndedAt which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.FilterBy != null)
            {
                context.FilterBy = new Dictionary<System.String, List<System.String>>(StringComparer.Ordinal);
                foreach (var hashKey in this.FilterBy.Keys)
                {
                    object hashValue = this.FilterBy[hashKey];
                    if (hashValue == null)
                    {
                        context.FilterBy.Add((String)hashKey, null);
                        continue;
                    }
                    var enumerable = SafeEnumerable(hashValue);
                    var valueSet = new List<System.String>();
                    foreach (var s in enumerable)
                    {
                        valueSet.Add((System.String)s);
                    }
                    context.FilterBy.Add((String)hashKey, valueSet);
                }
            }
            context.GroupBy = this.GroupBy;
            context.Scope = this.Scope;
            #if MODULAR
            if (this.Scope == null && ParameterWasBound(nameof(this.Scope)))
            {
                WriteWarning("You are passing $null as a value for parameter Scope which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.StartedAt = this.StartedAt;
            #if MODULAR
            if (this.StartedAt == null && ParameterWasBound(nameof(this.StartedAt)))
            {
                WriteWarning("You are passing $null as a value for parameter StartedAt which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            // create request
            var request = new Amazon.AppMonetization.Model.GetAppInfraCostSummaryRequest();
            
            if (cmdletContext.AppId != null)
            {
                request.AppId = cmdletContext.AppId;
            }
            if (cmdletContext.CostType != null)
            {
                request.CostType = cmdletContext.CostType;
            }
            if (cmdletContext.EndedAt != null)
            {
                request.EndedAt = cmdletContext.EndedAt.Value;
            }
            if (cmdletContext.FilterBy != null)
            {
                request.FilterBy = cmdletContext.FilterBy;
            }
            if (cmdletContext.GroupBy != null)
            {
                request.GroupBy = cmdletContext.GroupBy;
            }
            if (cmdletContext.Scope != null)
            {
                request.Scope = cmdletContext.Scope;
            }
            if (cmdletContext.StartedAt != null)
            {
                request.StartedAt = cmdletContext.StartedAt.Value;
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
        
        private Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.GetAppInfraCostSummaryRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "GetAppInfraCostSummary");
            try
            {
                return client.GetAppInfraCostSummaryAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AppId { get; set; }
            public Amazon.AppMonetization.CostType CostType { get; set; }
            public System.DateTime? EndedAt { get; set; }
            public Dictionary<System.String, List<System.String>> FilterBy { get; set; }
            public Amazon.AppMonetization.InfraCostSummaryDimension GroupBy { get; set; }
            public Amazon.AppMonetization.RequestScope Scope { get; set; }
            public System.DateTime? StartedAt { get; set; }
            public System.Func<Amazon.AppMonetization.Model.GetAppInfraCostSummaryResponse, GetAPPMAppInfraCostSummaryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
