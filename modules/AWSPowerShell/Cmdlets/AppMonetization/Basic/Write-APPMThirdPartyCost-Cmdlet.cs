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
    /// Adds or updates a seller-declared third-party (non-AWS) monthly cost for an app. Omit
    /// the cost identifier to create a new cost, or supply an existing cost identifier to
    /// update it in place. The amount is a flat monthly value, and currency defaults to USD
    /// when omitted.
    /// </summary>
    [Cmdlet("Write", "APPMThirdPartyCost", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.ThirdPartyCostItem")]
    [AWSCmdlet("Calls the AWS App Monetization PutThirdPartyCost API operation.", Operation = new[] {"PutThirdPartyCost"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.PutThirdPartyCostResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.ThirdPartyCostItem or Amazon.AppMonetization.Model.PutThirdPartyCostResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.ThirdPartyCostItem object.",
        "The service call response (type Amazon.AppMonetization.Model.PutThirdPartyCostResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteAPPMThirdPartyCostCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Amount
        /// <summary>
        /// <para>
        /// A flat monthly amount as a decimal string (for
        /// example, "12.50").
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
        public System.String Amount { get; set; }
        #endregion
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app the cost belongs to.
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
        
        #region Parameter CostId
        /// <summary>
        /// <para>
        /// The ID of the cost. Omit it to create a new cost,
        /// or supply an existing cost ID to update that cost in place.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CostId { get; set; }
        #endregion
        
        #region Parameter Currency
        /// <summary>
        /// <para>
        /// The currency of the amount. Defaults to USD when
        /// omitted (USD is the only supported currency).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.Currency")]
        public Amazon.AppMonetization.Currency Currency { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A free-form description of the cost.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter EffectiveFrom
        /// <summary>
        /// <para>
        /// First month (YYYY-MM) the cost applies in.
        /// Absent means the cost has no start month.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EffectiveFrom { get; set; }
        #endregion
        
        #region Parameter EffectiveTo
        /// <summary>
        /// <para>
        /// Last month (YYYY-MM) the cost applies in.
        /// Absent means the cost has no end month. When both are present, effectiveFrom must
        /// not be after effectiveTo.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EffectiveTo { get; set; }
        #endregion
        
        #region Parameter Frequency
        /// <summary>
        /// <para>
        /// How often the cost recurs. MONTHLY is the only
        /// value today.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.ThirdPartyCostFrequency")]
        public Amazon.AppMonetization.ThirdPartyCostFrequency Frequency { get; set; }
        #endregion
        
        #region Parameter Label
        /// <summary>
        /// <para>
        /// A human-readable label for the cost (for example,
        /// "Anthropic API").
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
        public System.String Label { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// AWS App Monetization does not use this value
        /// for this operation. To retry without creating a duplicate cost, pass the `costId`
        /// returned by the first call.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Item'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.PutThirdPartyCostResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.PutThirdPartyCostResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Item";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-APPMThirdPartyCost (PutThirdPartyCost)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.PutThirdPartyCostResponse, WriteAPPMThirdPartyCostCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Amount = this.Amount;
            #if MODULAR
            if (this.Amount == null && ParameterWasBound(nameof(this.Amount)))
            {
                WriteWarning("You are passing $null as a value for parameter Amount which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AppId = this.AppId;
            #if MODULAR
            if (this.AppId == null && ParameterWasBound(nameof(this.AppId)))
            {
                WriteWarning("You are passing $null as a value for parameter AppId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.CostId = this.CostId;
            context.Currency = this.Currency;
            context.Description = this.Description;
            context.EffectiveFrom = this.EffectiveFrom;
            context.EffectiveTo = this.EffectiveTo;
            context.Frequency = this.Frequency;
            context.Label = this.Label;
            #if MODULAR
            if (this.Label == null && ParameterWasBound(nameof(this.Label)))
            {
                WriteWarning("You are passing $null as a value for parameter Label which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AppMonetization.Model.PutThirdPartyCostRequest();
            
            if (cmdletContext.Amount != null)
            {
                request.Amount = cmdletContext.Amount;
            }
            if (cmdletContext.AppId != null)
            {
                request.AppId = cmdletContext.AppId;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.CostId != null)
            {
                request.CostId = cmdletContext.CostId;
            }
            if (cmdletContext.Currency != null)
            {
                request.Currency = cmdletContext.Currency;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.EffectiveFrom != null)
            {
                request.EffectiveFrom = cmdletContext.EffectiveFrom;
            }
            if (cmdletContext.EffectiveTo != null)
            {
                request.EffectiveTo = cmdletContext.EffectiveTo;
            }
            if (cmdletContext.Frequency != null)
            {
                request.Frequency = cmdletContext.Frequency;
            }
            if (cmdletContext.Label != null)
            {
                request.Label = cmdletContext.Label;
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
        
        private Amazon.AppMonetization.Model.PutThirdPartyCostResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.PutThirdPartyCostRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "PutThirdPartyCost");
            try
            {
                return client.PutThirdPartyCostAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Amount { get; set; }
            public System.String AppId { get; set; }
            public System.String ClientToken { get; set; }
            public System.String CostId { get; set; }
            public Amazon.AppMonetization.Currency Currency { get; set; }
            public System.String Description { get; set; }
            public System.String EffectiveFrom { get; set; }
            public System.String EffectiveTo { get; set; }
            public Amazon.AppMonetization.ThirdPartyCostFrequency Frequency { get; set; }
            public System.String Label { get; set; }
            public System.Func<Amazon.AppMonetization.Model.PutThirdPartyCostResponse, WriteAPPMThirdPartyCostCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Item;
        }
        
    }
}
