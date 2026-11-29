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
    /// Creates a usage metric definition for an app. A metric beyond the Metrics per app
    /// quota is refused with ServiceQuotaExceededException.
    /// </summary>
    [Cmdlet("New", "APPMMetric", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.Metric")]
    [AWSCmdlet("Calls the AWS App Monetization CreateMetric API operation.", Operation = new[] {"CreateMetric"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.CreateMetricResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.Metric or Amazon.AppMonetization.Model.CreateMetricResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.Metric object.",
        "The service call response (type Amazon.AppMonetization.Model.CreateMetricResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAPPMMetricCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app the metric belongs to.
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
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A description of what the metric measures.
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
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter EventType
        /// <summary>
        /// <para>
        /// The event type this metric aggregates. Must
        /// match the eventType sent on PutEvent.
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
        public System.String EventType { get; set; }
        #endregion
        
        #region Parameter Definition_Filter
        /// <summary>
        /// <para>
        /// The predicates selecting which events contribute
        /// to the metric. Combined with logical AND.
        /// <para />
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
        [Alias("Definition_Filters")]
        public Amazon.AppMonetization.Model.MetricFilter[] Definition_Filter { get; set; }
        #endregion
        
        #region Parameter Definition_Function
        /// <summary>
        /// <para>
        /// The aggregation function applied to matching
        /// events (SUM, COUNT, or MAX).
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.AggregationFunction")]
        public Amazon.AppMonetization.AggregationFunction Definition_Function { get; set; }
        #endregion
        
        #region Parameter Definition_FunctionField
        /// <summary>
        /// <para>
        /// The event property key the aggregation function
        /// operates on. Required for SUM and MAX; ignored for COUNT.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Definition_FunctionField { get; set; }
        #endregion
        
        #region Parameter Definition_GroupBy
        /// <summary>
        /// <para>
        /// The event fields to group aggregated results by.
        /// <para />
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
        public System.String[] Definition_GroupBy { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// A human-readable display name for the metric (for
        /// example, `Riddles Solved`).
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
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Definition_Period
        /// <summary>
        /// <para>
        /// The reset or rollup period for the aggregation.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.PeriodType")]
        public Amazon.AppMonetization.PeriodType Definition_Period { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// Optional tags to add to the metric when it is created.
        /// Tagging on create also requires permission for appmonetization:TagResource.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter UnitName
        /// <summary>
        /// <para>
        /// The unit of measure for the metric (for example,
        /// "requests" or "tokens").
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
        public System.String UnitName { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// A unique, case-sensitive identifier to ensure
        /// that the operation completes no more than one time. If this token matches a previous
        /// request, the service ignores the request but does not return an error.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Metric'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.CreateMetricResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.CreateMetricResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Metric";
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
                nameof(this.AppId),
                nameof(this.Name),
                nameof(this.UnitName)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-APPMMetric (CreateMetric)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.CreateMetricResponse, NewAPPMMetricCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppId = this.AppId;
            #if MODULAR
            if (this.AppId == null && ParameterWasBound(nameof(this.AppId)))
            {
                WriteWarning("You are passing $null as a value for parameter AppId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            if (this.Definition_Filter != null)
            {
                context.Definition_Filter = new List<Amazon.AppMonetization.Model.MetricFilter>(this.Definition_Filter);
            }
            #if MODULAR
            if (this.Definition_Filter == null && ParameterWasBound(nameof(this.Definition_Filter)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Filter which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_Function = this.Definition_Function;
            #if MODULAR
            if (this.Definition_Function == null && ParameterWasBound(nameof(this.Definition_Function)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Function which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_FunctionField = this.Definition_FunctionField;
            if (this.Definition_GroupBy != null)
            {
                context.Definition_GroupBy = new List<System.String>(this.Definition_GroupBy);
            }
            #if MODULAR
            if (this.Definition_GroupBy == null && ParameterWasBound(nameof(this.Definition_GroupBy)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_GroupBy which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_Period = this.Definition_Period;
            #if MODULAR
            if (this.Definition_Period == null && ParameterWasBound(nameof(this.Definition_Period)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Period which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Description = this.Description;
            #if MODULAR
            if (this.Description == null && ParameterWasBound(nameof(this.Description)))
            {
                WriteWarning("You are passing $null as a value for parameter Description which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EventType = this.EventType;
            #if MODULAR
            if (this.EventType == null && ParameterWasBound(nameof(this.EventType)))
            {
                WriteWarning("You are passing $null as a value for parameter EventType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.UnitName = this.UnitName;
            #if MODULAR
            if (this.UnitName == null && ParameterWasBound(nameof(this.UnitName)))
            {
                WriteWarning("You are passing $null as a value for parameter UnitName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AppMonetization.Model.CreateMetricRequest();
            
            if (cmdletContext.AppId != null)
            {
                request.AppId = cmdletContext.AppId;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate Definition
            var requestDefinitionIsNull = true;
            request.Definition = new Amazon.AppMonetization.Model.MetricDefinition();
            List<Amazon.AppMonetization.Model.MetricFilter> requestDefinition_definition_Filter = null;
            if (cmdletContext.Definition_Filter != null)
            {
                requestDefinition_definition_Filter = cmdletContext.Definition_Filter;
            }
            if (requestDefinition_definition_Filter != null)
            {
                request.Definition.Filters = requestDefinition_definition_Filter;
                requestDefinitionIsNull = false;
            }
            Amazon.AppMonetization.AggregationFunction requestDefinition_definition_Function = null;
            if (cmdletContext.Definition_Function != null)
            {
                requestDefinition_definition_Function = cmdletContext.Definition_Function;
            }
            if (requestDefinition_definition_Function != null)
            {
                request.Definition.Function = requestDefinition_definition_Function;
                requestDefinitionIsNull = false;
            }
            System.String requestDefinition_definition_FunctionField = null;
            if (cmdletContext.Definition_FunctionField != null)
            {
                requestDefinition_definition_FunctionField = cmdletContext.Definition_FunctionField;
            }
            if (requestDefinition_definition_FunctionField != null)
            {
                request.Definition.FunctionField = requestDefinition_definition_FunctionField;
                requestDefinitionIsNull = false;
            }
            List<System.String> requestDefinition_definition_GroupBy = null;
            if (cmdletContext.Definition_GroupBy != null)
            {
                requestDefinition_definition_GroupBy = cmdletContext.Definition_GroupBy;
            }
            if (requestDefinition_definition_GroupBy != null)
            {
                request.Definition.GroupBy = requestDefinition_definition_GroupBy;
                requestDefinitionIsNull = false;
            }
            Amazon.AppMonetization.PeriodType requestDefinition_definition_Period = null;
            if (cmdletContext.Definition_Period != null)
            {
                requestDefinition_definition_Period = cmdletContext.Definition_Period;
            }
            if (requestDefinition_definition_Period != null)
            {
                request.Definition.Period = requestDefinition_definition_Period;
                requestDefinitionIsNull = false;
            }
             // determine if request.Definition should be set to null
            if (requestDefinitionIsNull)
            {
                request.Definition = null;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.EventType != null)
            {
                request.EventType = cmdletContext.EventType;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.UnitName != null)
            {
                request.UnitName = cmdletContext.UnitName;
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
        
        private Amazon.AppMonetization.Model.CreateMetricResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.CreateMetricRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "CreateMetric");
            try
            {
                return client.CreateMetricAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public List<Amazon.AppMonetization.Model.MetricFilter> Definition_Filter { get; set; }
            public Amazon.AppMonetization.AggregationFunction Definition_Function { get; set; }
            public System.String Definition_FunctionField { get; set; }
            public List<System.String> Definition_GroupBy { get; set; }
            public Amazon.AppMonetization.PeriodType Definition_Period { get; set; }
            public System.String Description { get; set; }
            public System.String EventType { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String UnitName { get; set; }
            public System.Func<Amazon.AppMonetization.Model.CreateMetricResponse, NewAPPMMetricCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Metric;
        }
        
    }
}
