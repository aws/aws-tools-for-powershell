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
    /// Creates a one-time price for an app. The one-time price exists on the draft (DRAFT)
    /// offering until published.
    /// </summary>
    [Cmdlet("New", "APPMOneTimePrice", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.OneTimePrice")]
    [AWSCmdlet("Calls the AWS App Monetization CreateOneTimePrice API operation.", Operation = new[] {"CreateOneTimePrice"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.CreateOneTimePriceResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.OneTimePrice or Amazon.AppMonetization.Model.CreateOneTimePriceResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.OneTimePrice object.",
        "The service call response (type Amazon.AppMonetization.Model.CreateOneTimePriceResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAPPMOneTimePriceCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Definition_Price_Amount
        /// <summary>
        /// <para>
        /// An arbitrary-precision decimal represented as a
        /// string (for example, "9.99").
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
        public System.String Definition_Price_Amount { get; set; }
        #endregion
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app the one-time price belongs to.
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
        public System.String AppId { get; set; }
        #endregion
        
        #region Parameter Definition_Capacity
        /// <summary>
        /// <para>
        /// The units of metricId one purchase credits.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Int64? Definition_Capacity { get; set; }
        #endregion
        
        #region Parameter Definition_Price_CurrencyCode
        /// <summary>
        /// <para>
        /// The ISO 4217 currency code (three uppercase
        /// letters, for example, "USD").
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
        public System.String Definition_Price_CurrencyCode { get; set; }
        #endregion
        
        #region Parameter Definition_MetricId
        /// <summary>
        /// <para>
        /// The metric one purchase credits.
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
        public System.String Definition_MetricId { get; set; }
        #endregion
        
        #region Parameter Definition_Name
        /// <summary>
        /// <para>
        /// A human-readable display name for the one-time price.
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
        public System.String Definition_Name { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// Optional tags to add to the one-time price when it
        /// is created. Tagging on create also requires permission for appmonetization:TagResource.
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'OneTimePrice'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.CreateOneTimePriceResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.CreateOneTimePriceResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "OneTimePrice";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AppId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-APPMOneTimePrice (CreateOneTimePrice)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.CreateOneTimePriceResponse, NewAPPMOneTimePriceCmdlet>(Select) ??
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
            context.Definition_Capacity = this.Definition_Capacity;
            #if MODULAR
            if (this.Definition_Capacity == null && ParameterWasBound(nameof(this.Definition_Capacity)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Capacity which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_MetricId = this.Definition_MetricId;
            #if MODULAR
            if (this.Definition_MetricId == null && ParameterWasBound(nameof(this.Definition_MetricId)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_MetricId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_Name = this.Definition_Name;
            #if MODULAR
            if (this.Definition_Name == null && ParameterWasBound(nameof(this.Definition_Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_Price_Amount = this.Definition_Price_Amount;
            #if MODULAR
            if (this.Definition_Price_Amount == null && ParameterWasBound(nameof(this.Definition_Price_Amount)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Price_Amount which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_Price_CurrencyCode = this.Definition_Price_CurrencyCode;
            #if MODULAR
            if (this.Definition_Price_CurrencyCode == null && ParameterWasBound(nameof(this.Definition_Price_CurrencyCode)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Price_CurrencyCode which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AppMonetization.Model.CreateOneTimePriceRequest();
            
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
            request.Definition = new Amazon.AppMonetization.Model.OneTimePriceDefinition();
            System.Int64? requestDefinition_definition_Capacity = null;
            if (cmdletContext.Definition_Capacity != null)
            {
                requestDefinition_definition_Capacity = cmdletContext.Definition_Capacity.Value;
            }
            if (requestDefinition_definition_Capacity != null)
            {
                request.Definition.Capacity = requestDefinition_definition_Capacity.Value;
                requestDefinitionIsNull = false;
            }
            System.String requestDefinition_definition_MetricId = null;
            if (cmdletContext.Definition_MetricId != null)
            {
                requestDefinition_definition_MetricId = cmdletContext.Definition_MetricId;
            }
            if (requestDefinition_definition_MetricId != null)
            {
                request.Definition.MetricId = requestDefinition_definition_MetricId;
                requestDefinitionIsNull = false;
            }
            System.String requestDefinition_definition_Name = null;
            if (cmdletContext.Definition_Name != null)
            {
                requestDefinition_definition_Name = cmdletContext.Definition_Name;
            }
            if (requestDefinition_definition_Name != null)
            {
                request.Definition.Name = requestDefinition_definition_Name;
                requestDefinitionIsNull = false;
            }
            Amazon.AppMonetization.Model.Price requestDefinition_definition_Price = null;
            
             // populate Price
            var requestDefinition_definition_PriceIsNull = true;
            requestDefinition_definition_Price = new Amazon.AppMonetization.Model.Price();
            System.String requestDefinition_definition_Price_definition_Price_Amount = null;
            if (cmdletContext.Definition_Price_Amount != null)
            {
                requestDefinition_definition_Price_definition_Price_Amount = cmdletContext.Definition_Price_Amount;
            }
            if (requestDefinition_definition_Price_definition_Price_Amount != null)
            {
                requestDefinition_definition_Price.Amount = requestDefinition_definition_Price_definition_Price_Amount;
                requestDefinition_definition_PriceIsNull = false;
            }
            System.String requestDefinition_definition_Price_definition_Price_CurrencyCode = null;
            if (cmdletContext.Definition_Price_CurrencyCode != null)
            {
                requestDefinition_definition_Price_definition_Price_CurrencyCode = cmdletContext.Definition_Price_CurrencyCode;
            }
            if (requestDefinition_definition_Price_definition_Price_CurrencyCode != null)
            {
                requestDefinition_definition_Price.CurrencyCode = requestDefinition_definition_Price_definition_Price_CurrencyCode;
                requestDefinition_definition_PriceIsNull = false;
            }
             // determine if requestDefinition_definition_Price should be set to null
            if (requestDefinition_definition_PriceIsNull)
            {
                requestDefinition_definition_Price = null;
            }
            if (requestDefinition_definition_Price != null)
            {
                request.Definition.Price = requestDefinition_definition_Price;
                requestDefinitionIsNull = false;
            }
             // determine if request.Definition should be set to null
            if (requestDefinitionIsNull)
            {
                request.Definition = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.AppMonetization.Model.CreateOneTimePriceResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.CreateOneTimePriceRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "CreateOneTimePrice");
            try
            {
                return client.CreateOneTimePriceAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Int64? Definition_Capacity { get; set; }
            public System.String Definition_MetricId { get; set; }
            public System.String Definition_Name { get; set; }
            public System.String Definition_Price_Amount { get; set; }
            public System.String Definition_Price_CurrencyCode { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.AppMonetization.Model.CreateOneTimePriceResponse, NewAPPMOneTimePriceCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.OneTimePrice;
        }
        
    }
}
