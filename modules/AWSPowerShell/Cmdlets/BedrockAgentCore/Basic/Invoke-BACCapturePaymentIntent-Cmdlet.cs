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
using Amazon.BedrockAgentCore;
using Amazon.BedrockAgentCore.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.BAC
{
    /// <summary>
    /// Captures funds for a payment intent. For the <c>FUTURE</c> capture strategy, this
    /// operation captures funds that were held at authorization. For the <c>SETUP</c> capture
    /// strategy, it charges the saved payment method off-session. You don't call this operation
    /// for the <c>INSTANT</c> capture strategy, which captures the funds at authorization.
    /// 
    ///  
    /// <para>
    /// The payment intent moves to <c>CAPTURED</c> when the full amount is captured, or to
    /// <c>PARTIALLY_CAPTURED</c> when part of it is. Supported for Stripe, PayPal, and Amazon
    /// Pay payment connectors. Amazon Pay supports one capture per authorization.
    /// </para><para>
    /// If the payment provider accepts the capture but hasn't settled it yet, for example
    /// a PayPal capture with the status <c>PENDING</c>, the capture is returned with the
    /// status <c>CAPTURE_PENDING</c>. A pending capture isn't counted in the payment intent's
    /// <c>capturedAmount</c>, and the payment intent status doesn't change. Don't retry with
    /// a new <c>clientToken</c>, because the capture already exists with the payment provider.
    /// Later <c>CapturePaymentIntent</c> calls refresh pending captures, and <c>GetPaymentIntent</c>
    /// lists them.
    /// </para>
    /// </summary>
    [Cmdlet("Invoke", "BACCapturePaymentIntent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore CapturePaymentIntent API operation.", Operation = new[] {"CapturePaymentIntent"}, SelectReturnType = typeof(Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse",
        "This cmdlet returns an Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse object containing multiple properties."
    )]
    public partial class InvokeBACCapturePaymentIntentCmdlet : AmazonBedrockAgentCoreClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentName
        /// <summary>
        /// <para>
        /// <para>The agent name associated with this request, used for observability.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AgentName { get; set; }
        #endregion
        
        #region Parameter CaptureAmount_Currency
        /// <summary>
        /// <para>
        /// <para>The currency of the amount. Valid values:</para><ul><li><para><c>USD</c> - US dollar.</para></li><li><para><c>EUR</c> - Euro.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.PaymentIntentCurrency")]
        public Amazon.BedrockAgentCore.PaymentIntentCurrency CaptureAmount_Currency { get; set; }
        #endregion
        
        #region Parameter PaymentIntentId
        /// <summary>
        /// <para>
        /// <para>The ID of the payment intent to capture. The payment intent must be in the <c>AUTHORIZED</c>
        /// or <c>PARTIALLY_CAPTURED</c> status, or, for the <c>SETUP</c> capture strategy, in
        /// the <c>SAVED</c> status.</para>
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
        public System.String PaymentIntentId { get; set; }
        #endregion
        
        #region Parameter PaymentManagerArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the payment manager that owns this payment intent.</para>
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
        public System.String PaymentManagerArn { get; set; }
        #endregion
        
        #region Parameter UserId
        /// <summary>
        /// <para>
        /// <para>The user ID associated with this payment intent.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String UserId { get; set; }
        #endregion
        
        #region Parameter CaptureAmount_Value
        /// <summary>
        /// <para>
        /// <para>The numeric value of the amount.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CaptureAmount_Value { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier for this capture. The Amazon Web Services SDKs
        /// and the Amazon Web Services CLI generate one automatically.</para><para>Because you can capture a payment intent more than once, the token is what distinguishes
        /// a retry from a new capture. To retry a capture, use the same <c>clientToken</c>: the
        /// original result is returned, and the payment provider doesn't charge the buyer again.
        /// A new <c>clientToken</c> always requests a new capture.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse will result in that property being returned.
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
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.PaymentIntentId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Invoke-BACCapturePaymentIntent (CapturePaymentIntent)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse, InvokeBACCapturePaymentIntentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentName = this.AgentName;
            context.CaptureAmount_Currency = this.CaptureAmount_Currency;
            context.CaptureAmount_Value = this.CaptureAmount_Value;
            context.ClientToken = this.ClientToken;
            context.PaymentIntentId = this.PaymentIntentId;
            #if MODULAR
            if (this.PaymentIntentId == null && ParameterWasBound(nameof(this.PaymentIntentId)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentIntentId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PaymentManagerArn = this.PaymentManagerArn;
            #if MODULAR
            if (this.PaymentManagerArn == null && ParameterWasBound(nameof(this.PaymentManagerArn)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentManagerArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.UserId = this.UserId;
            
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
            var request = new Amazon.BedrockAgentCore.Model.CapturePaymentIntentRequest();
            
            if (cmdletContext.AgentName != null)
            {
                request.AgentName = cmdletContext.AgentName;
            }
            
             // populate CaptureAmount
            var requestCaptureAmountIsNull = true;
            request.CaptureAmount = new Amazon.BedrockAgentCore.Model.PaymentIntentAmount();
            Amazon.BedrockAgentCore.PaymentIntentCurrency requestCaptureAmount_captureAmount_Currency = null;
            if (cmdletContext.CaptureAmount_Currency != null)
            {
                requestCaptureAmount_captureAmount_Currency = cmdletContext.CaptureAmount_Currency;
            }
            if (requestCaptureAmount_captureAmount_Currency != null)
            {
                request.CaptureAmount.Currency = requestCaptureAmount_captureAmount_Currency;
                requestCaptureAmountIsNull = false;
            }
            System.String requestCaptureAmount_captureAmount_Value = null;
            if (cmdletContext.CaptureAmount_Value != null)
            {
                requestCaptureAmount_captureAmount_Value = cmdletContext.CaptureAmount_Value;
            }
            if (requestCaptureAmount_captureAmount_Value != null)
            {
                request.CaptureAmount.Value = requestCaptureAmount_captureAmount_Value;
                requestCaptureAmountIsNull = false;
            }
             // determine if request.CaptureAmount should be set to null
            if (requestCaptureAmountIsNull)
            {
                request.CaptureAmount = null;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.PaymentIntentId != null)
            {
                request.PaymentIntentId = cmdletContext.PaymentIntentId;
            }
            if (cmdletContext.PaymentManagerArn != null)
            {
                request.PaymentManagerArn = cmdletContext.PaymentManagerArn;
            }
            if (cmdletContext.UserId != null)
            {
                request.UserId = cmdletContext.UserId;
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
        
        private Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse CallAWSServiceOperation(IAmazonBedrockAgentCore client, Amazon.BedrockAgentCore.Model.CapturePaymentIntentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore", "CapturePaymentIntent");
            try
            {
                return client.CapturePaymentIntentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AgentName { get; set; }
            public Amazon.BedrockAgentCore.PaymentIntentCurrency CaptureAmount_Currency { get; set; }
            public System.String CaptureAmount_Value { get; set; }
            public System.String ClientToken { get; set; }
            public System.String PaymentIntentId { get; set; }
            public System.String PaymentManagerArn { get; set; }
            public System.String UserId { get; set; }
            public System.Func<Amazon.BedrockAgentCore.Model.CapturePaymentIntentResponse, InvokeBACCapturePaymentIntentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
