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
    /// Updates an existing metric. Only a draft metric, one that has never been published,
    /// can be modified. After a metric is published, every field is frozen and any update
    /// is rejected with a ConflictException. To change a published metric, archive it and
    /// create a new metric.
    /// </summary>
    [Cmdlet("Update", "APPMMetric", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.Metric")]
    [AWSCmdlet("Calls the AWS App Monetization UpdateMetric API operation.", Operation = new[] {"UpdateMetric"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.UpdateMetricResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.Metric or Amazon.AppMonetization.Model.UpdateMetricResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.Metric object.",
        "The service call response (type Amazon.AppMonetization.Model.UpdateMetricResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateAPPMMetricCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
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
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A description of what the metric measures.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter EventType
        /// <summary>
        /// <para>
        /// The event type this metric aggregates.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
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
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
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
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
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
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Definition_GroupBy { get; set; }
        #endregion
        
        #region Parameter MetricId
        /// <summary>
        /// <para>
        /// The ID of the metric to update.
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
        public System.String MetricId { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// A human-readable display name for the metric.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Definition_Period
        /// <summary>
        /// <para>
        /// The reset or rollup period for the aggregation.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.PeriodType")]
        public Amazon.AppMonetization.PeriodType Definition_Period { get; set; }
        #endregion
        
        #region Parameter UnitName
        /// <summary>
        /// <para>
        /// The unit of measure for the metric (for example,
        /// "requests"), in lowercase snake_case.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String UnitName { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Metric'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.UpdateMetricResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.UpdateMetricResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.MetricId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-APPMMetric (UpdateMetric)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.UpdateMetricResponse, UpdateAPPMMetricCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppId = this.AppId;
            #if MODULAR
            if (this.AppId == null && ParameterWasBound(nameof(this.AppId)))
            {
                WriteWarning("You are passing $null as a value for parameter AppId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Definition_Filter != null)
            {
                context.Definition_Filter = new List<Amazon.AppMonetization.Model.MetricFilter>(this.Definition_Filter);
            }
            context.Definition_Function = this.Definition_Function;
            context.Definition_FunctionField = this.Definition_FunctionField;
            if (this.Definition_GroupBy != null)
            {
                context.Definition_GroupBy = new List<System.String>(this.Definition_GroupBy);
            }
            context.Definition_Period = this.Definition_Period;
            context.Description = this.Description;
            context.EventType = this.EventType;
            context.MetricId = this.MetricId;
            #if MODULAR
            if (this.MetricId == null && ParameterWasBound(nameof(this.MetricId)))
            {
                WriteWarning("You are passing $null as a value for parameter MetricId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            context.UnitName = this.UnitName;
            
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
            var request = new Amazon.AppMonetization.Model.UpdateMetricRequest();
            
            if (cmdletContext.AppId != null)
            {
                request.AppId = cmdletContext.AppId;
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
            if (cmdletContext.MetricId != null)
            {
                request.MetricId = cmdletContext.MetricId;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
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
        
        private Amazon.AppMonetization.Model.UpdateMetricResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.UpdateMetricRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "UpdateMetric");
            try
            {
                return client.UpdateMetricAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.AppMonetization.Model.MetricFilter> Definition_Filter { get; set; }
            public Amazon.AppMonetization.AggregationFunction Definition_Function { get; set; }
            public System.String Definition_FunctionField { get; set; }
            public List<System.String> Definition_GroupBy { get; set; }
            public Amazon.AppMonetization.PeriodType Definition_Period { get; set; }
            public System.String Description { get; set; }
            public System.String EventType { get; set; }
            public System.String MetricId { get; set; }
            public System.String Name { get; set; }
            public System.String UnitName { get; set; }
            public System.Func<Amazon.AppMonetization.Model.UpdateMetricResponse, UpdateAPPMMetricCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Metric;
        }
        
    }
}
