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
    /// Amazon Bedrock AgentCore Payments (AgentCore Payments) lets you create and manage
    /// payment intents, which represent a buyer's intention to pay a merchant. <c>CreatePaymentIntent</c>
    /// creates a payment intent that records the checkout details, such as the line items,
    /// the total amount, and the return URL, and the payment connector that processes the
    /// payment.
    /// 
    ///  
    /// <para>
    /// Before the payment can proceed, the buyer approves the payment intent through the
    /// URL that <c>CreateBuyerApprovalUrl</c> returns.
    /// </para>
    /// </summary>
    [Cmdlet("New", "BACPaymentIntent", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCore.Model.PaymentIntent")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore CreatePaymentIntent API operation.", Operation = new[] {"CreatePaymentIntent"}, SelectReturnType = typeof(Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCore.Model.PaymentIntent or Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse",
        "This cmdlet returns an Amazon.BedrockAgentCore.Model.PaymentIntent object.",
        "The service call response (type Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewBACPaymentIntentCmdlet : AmazonBedrockAgentCoreClientCmdlet, IExecutor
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
        
        #region Parameter CheckoutDetails_AmountMode
        /// <summary>
        /// <para>
        /// <para>How the service interprets <c>totalAmount</c>. If you omit it, the default is <c>EXACT</c>.
        /// Valid values:</para><ul><li><para><c>EXACT</c> - Charges exactly the total amount. This is the default, for a purchase
        /// that the buyer completes now.</para></li><li><para><c>UPTO</c> - Treats the total amount as a maximum. Off-session charges can add up
        /// to this amount, and the service rejects any charge that would take the total above
        /// it. Use it with the <c>SETUP</c> capture strategy.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.AmountMode")]
        public Amazon.BedrockAgentCore.AmountMode CheckoutDetails_AmountMode { get; set; }
        #endregion
        
        #region Parameter CaptureStrategy
        /// <summary>
        /// <para>
        /// <para>When the funds are captured. Valid values:</para><ul><li><para><c>INSTANT</c> - Captures the funds when the payment intent is authorized.</para></li><li><para><c>FUTURE</c> - Holds the funds when the payment intent is authorized, so that you
        /// can capture them later with <c>CapturePaymentIntent</c>.</para></li><li><para><c>SETUP</c> - Saves a payment method without charging it. The service starts a Stripe-hosted
        /// Checkout Session in setup mode. Later <c>CapturePaymentIntent</c> calls charge the
        /// saved payment method off-session, one or more times, until the charges reach the total
        /// amount. Use it with the <c>UPTO</c> amount mode. Supported for Stripe payment connectors
        /// only.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.CaptureStrategy")]
        public Amazon.BedrockAgentCore.CaptureStrategy CaptureStrategy { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_AmountBreakdown_Discount_Currency
        /// <summary>
        /// <para>
        /// <para>The currency of the amount. Valid values:</para><ul><li><para><c>USD</c> - US dollar.</para></li><li><para><c>EUR</c> - Euro.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.PaymentIntentCurrency")]
        public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_AmountBreakdown_Discount_Currency { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_AmountBreakdown_Shipping_Currency
        /// <summary>
        /// <para>
        /// <para>The currency of the amount. Valid values:</para><ul><li><para><c>USD</c> - US dollar.</para></li><li><para><c>EUR</c> - Euro.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.PaymentIntentCurrency")]
        public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_AmountBreakdown_Shipping_Currency { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_AmountBreakdown_Tax_Currency
        /// <summary>
        /// <para>
        /// <para>The currency of the amount. Valid values:</para><ul><li><para><c>USD</c> - US dollar.</para></li><li><para><c>EUR</c> - Euro.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.PaymentIntentCurrency")]
        public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_AmountBreakdown_Tax_Currency { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_TotalAmount_Currency
        /// <summary>
        /// <para>
        /// <para>The currency of the amount. Valid values:</para><ul><li><para><c>USD</c> - US dollar.</para></li><li><para><c>EUR</c> - Euro.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.PaymentIntentCurrency")]
        public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_TotalAmount_Currency { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_LineItem
        /// <summary>
        /// <para>
        /// <para>The line items in this payment intent. When you provide line items, the sum of <c>amount</c>
        /// × <c>quantity</c> across them, plus <c>amountBreakdown.shipping</c> and <c>amountBreakdown.tax</c>,
        /// minus <c>amountBreakdown.discount</c>, must equal <c>totalAmount</c>. For a payment
        /// intent that uses the <c>UPTO</c> amount mode, where <c>totalAmount</c> is a maximum,
        /// the sum must not exceed it.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CheckoutDetails_LineItems")]
        public Amazon.BedrockAgentCore.Model.PaymentLineItem[] CheckoutDetails_LineItem { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_Merchant_Name
        /// <summary>
        /// <para>
        /// <para>The name of the merchant. The buyer approval widget shows it to the buyer.</para>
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
        public System.String CheckoutDetails_Merchant_Name { get; set; }
        #endregion
        
        #region Parameter PaymentConnectorId
        /// <summary>
        /// <para>
        /// <para>The ID of the payment connector that processes this payment intent.</para>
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
        public System.String PaymentConnectorId { get; set; }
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
        
        #region Parameter CheckoutDetails_ReferenceId
        /// <summary>
        /// <para>
        /// <para>Your reference for this payment intent, such as an order number. The service sends
        /// it to the payment provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CheckoutDetails_ReferenceId { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_ReturnUrl
        /// <summary>
        /// <para>
        /// <para>The URL to redirect the buyer to after they select a payment method.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CheckoutDetails_ReturnUrl { get; set; }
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
        
        #region Parameter CheckoutDetails_AmountBreakdown_Discount_Value
        /// <summary>
        /// <para>
        /// <para>The numeric value of the amount.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CheckoutDetails_AmountBreakdown_Discount_Value { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_AmountBreakdown_Shipping_Value
        /// <summary>
        /// <para>
        /// <para>The numeric value of the amount.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CheckoutDetails_AmountBreakdown_Shipping_Value { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_AmountBreakdown_Tax_Value
        /// <summary>
        /// <para>
        /// <para>The numeric value of the amount.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CheckoutDetails_AmountBreakdown_Tax_Value { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_TotalAmount_Value
        /// <summary>
        /// <para>
        /// <para>The numeric value of the amount.</para>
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
        public System.String CheckoutDetails_TotalAmount_Value { get; set; }
        #endregion
        
        #region Parameter CheckoutDetails_Merchant_Website
        /// <summary>
        /// <para>
        /// <para>The website URL of the merchant. The buyer approval widget shows it so that the buyer
        /// can confirm who they are paying.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CheckoutDetails_Merchant_Website { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'PaymentIntent'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "PaymentIntent";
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
                nameof(this.PaymentConnectorId),
                nameof(this.PaymentManagerArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-BACPaymentIntent (CreatePaymentIntent)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse, NewBACPaymentIntentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentName = this.AgentName;
            context.CaptureStrategy = this.CaptureStrategy;
            #if MODULAR
            if (this.CaptureStrategy == null && ParameterWasBound(nameof(this.CaptureStrategy)))
            {
                WriteWarning("You are passing $null as a value for parameter CaptureStrategy which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CheckoutDetails_AmountBreakdown_Discount_Currency = this.CheckoutDetails_AmountBreakdown_Discount_Currency;
            context.CheckoutDetails_AmountBreakdown_Discount_Value = this.CheckoutDetails_AmountBreakdown_Discount_Value;
            context.CheckoutDetails_AmountBreakdown_Shipping_Currency = this.CheckoutDetails_AmountBreakdown_Shipping_Currency;
            context.CheckoutDetails_AmountBreakdown_Shipping_Value = this.CheckoutDetails_AmountBreakdown_Shipping_Value;
            context.CheckoutDetails_AmountBreakdown_Tax_Currency = this.CheckoutDetails_AmountBreakdown_Tax_Currency;
            context.CheckoutDetails_AmountBreakdown_Tax_Value = this.CheckoutDetails_AmountBreakdown_Tax_Value;
            context.CheckoutDetails_AmountMode = this.CheckoutDetails_AmountMode;
            if (this.CheckoutDetails_LineItem != null)
            {
                context.CheckoutDetails_LineItem = new List<Amazon.BedrockAgentCore.Model.PaymentLineItem>(this.CheckoutDetails_LineItem);
            }
            context.CheckoutDetails_Merchant_Name = this.CheckoutDetails_Merchant_Name;
            #if MODULAR
            if (this.CheckoutDetails_Merchant_Name == null && ParameterWasBound(nameof(this.CheckoutDetails_Merchant_Name)))
            {
                WriteWarning("You are passing $null as a value for parameter CheckoutDetails_Merchant_Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CheckoutDetails_Merchant_Website = this.CheckoutDetails_Merchant_Website;
            context.CheckoutDetails_ReferenceId = this.CheckoutDetails_ReferenceId;
            context.CheckoutDetails_ReturnUrl = this.CheckoutDetails_ReturnUrl;
            context.CheckoutDetails_TotalAmount_Currency = this.CheckoutDetails_TotalAmount_Currency;
            #if MODULAR
            if (this.CheckoutDetails_TotalAmount_Currency == null && ParameterWasBound(nameof(this.CheckoutDetails_TotalAmount_Currency)))
            {
                WriteWarning("You are passing $null as a value for parameter CheckoutDetails_TotalAmount_Currency which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CheckoutDetails_TotalAmount_Value = this.CheckoutDetails_TotalAmount_Value;
            #if MODULAR
            if (this.CheckoutDetails_TotalAmount_Value == null && ParameterWasBound(nameof(this.CheckoutDetails_TotalAmount_Value)))
            {
                WriteWarning("You are passing $null as a value for parameter CheckoutDetails_TotalAmount_Value which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.PaymentConnectorId = this.PaymentConnectorId;
            #if MODULAR
            if (this.PaymentConnectorId == null && ParameterWasBound(nameof(this.PaymentConnectorId)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentConnectorId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.BedrockAgentCore.Model.CreatePaymentIntentRequest();
            
            if (cmdletContext.AgentName != null)
            {
                request.AgentName = cmdletContext.AgentName;
            }
            if (cmdletContext.CaptureStrategy != null)
            {
                request.CaptureStrategy = cmdletContext.CaptureStrategy;
            }
            
             // populate CheckoutDetails
            var requestCheckoutDetailsIsNull = true;
            request.CheckoutDetails = new Amazon.BedrockAgentCore.Model.PaymentIntentCheckoutDetails();
            Amazon.BedrockAgentCore.AmountMode requestCheckoutDetails_checkoutDetails_AmountMode = null;
            if (cmdletContext.CheckoutDetails_AmountMode != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountMode = cmdletContext.CheckoutDetails_AmountMode;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountMode != null)
            {
                request.CheckoutDetails.AmountMode = requestCheckoutDetails_checkoutDetails_AmountMode;
                requestCheckoutDetailsIsNull = false;
            }
            List<Amazon.BedrockAgentCore.Model.PaymentLineItem> requestCheckoutDetails_checkoutDetails_LineItem = null;
            if (cmdletContext.CheckoutDetails_LineItem != null)
            {
                requestCheckoutDetails_checkoutDetails_LineItem = cmdletContext.CheckoutDetails_LineItem;
            }
            if (requestCheckoutDetails_checkoutDetails_LineItem != null)
            {
                request.CheckoutDetails.LineItems = requestCheckoutDetails_checkoutDetails_LineItem;
                requestCheckoutDetailsIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_ReferenceId = null;
            if (cmdletContext.CheckoutDetails_ReferenceId != null)
            {
                requestCheckoutDetails_checkoutDetails_ReferenceId = cmdletContext.CheckoutDetails_ReferenceId;
            }
            if (requestCheckoutDetails_checkoutDetails_ReferenceId != null)
            {
                request.CheckoutDetails.ReferenceId = requestCheckoutDetails_checkoutDetails_ReferenceId;
                requestCheckoutDetailsIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_ReturnUrl = null;
            if (cmdletContext.CheckoutDetails_ReturnUrl != null)
            {
                requestCheckoutDetails_checkoutDetails_ReturnUrl = cmdletContext.CheckoutDetails_ReturnUrl;
            }
            if (requestCheckoutDetails_checkoutDetails_ReturnUrl != null)
            {
                request.CheckoutDetails.ReturnUrl = requestCheckoutDetails_checkoutDetails_ReturnUrl;
                requestCheckoutDetailsIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.Merchant requestCheckoutDetails_checkoutDetails_Merchant = null;
            
             // populate Merchant
            var requestCheckoutDetails_checkoutDetails_MerchantIsNull = true;
            requestCheckoutDetails_checkoutDetails_Merchant = new Amazon.BedrockAgentCore.Model.Merchant();
            System.String requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Name = null;
            if (cmdletContext.CheckoutDetails_Merchant_Name != null)
            {
                requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Name = cmdletContext.CheckoutDetails_Merchant_Name;
            }
            if (requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Name != null)
            {
                requestCheckoutDetails_checkoutDetails_Merchant.Name = requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Name;
                requestCheckoutDetails_checkoutDetails_MerchantIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Website = null;
            if (cmdletContext.CheckoutDetails_Merchant_Website != null)
            {
                requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Website = cmdletContext.CheckoutDetails_Merchant_Website;
            }
            if (requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Website != null)
            {
                requestCheckoutDetails_checkoutDetails_Merchant.Website = requestCheckoutDetails_checkoutDetails_Merchant_checkoutDetails_Merchant_Website;
                requestCheckoutDetails_checkoutDetails_MerchantIsNull = false;
            }
             // determine if requestCheckoutDetails_checkoutDetails_Merchant should be set to null
            if (requestCheckoutDetails_checkoutDetails_MerchantIsNull)
            {
                requestCheckoutDetails_checkoutDetails_Merchant = null;
            }
            if (requestCheckoutDetails_checkoutDetails_Merchant != null)
            {
                request.CheckoutDetails.Merchant = requestCheckoutDetails_checkoutDetails_Merchant;
                requestCheckoutDetailsIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.PaymentIntentAmount requestCheckoutDetails_checkoutDetails_TotalAmount = null;
            
             // populate TotalAmount
            var requestCheckoutDetails_checkoutDetails_TotalAmountIsNull = true;
            requestCheckoutDetails_checkoutDetails_TotalAmount = new Amazon.BedrockAgentCore.Model.PaymentIntentAmount();
            Amazon.BedrockAgentCore.PaymentIntentCurrency requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Currency = null;
            if (cmdletContext.CheckoutDetails_TotalAmount_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Currency = cmdletContext.CheckoutDetails_TotalAmount_Currency;
            }
            if (requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_TotalAmount.Currency = requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Currency;
                requestCheckoutDetails_checkoutDetails_TotalAmountIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Value = null;
            if (cmdletContext.CheckoutDetails_TotalAmount_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Value = cmdletContext.CheckoutDetails_TotalAmount_Value;
            }
            if (requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_TotalAmount.Value = requestCheckoutDetails_checkoutDetails_TotalAmount_checkoutDetails_TotalAmount_Value;
                requestCheckoutDetails_checkoutDetails_TotalAmountIsNull = false;
            }
             // determine if requestCheckoutDetails_checkoutDetails_TotalAmount should be set to null
            if (requestCheckoutDetails_checkoutDetails_TotalAmountIsNull)
            {
                requestCheckoutDetails_checkoutDetails_TotalAmount = null;
            }
            if (requestCheckoutDetails_checkoutDetails_TotalAmount != null)
            {
                request.CheckoutDetails.TotalAmount = requestCheckoutDetails_checkoutDetails_TotalAmount;
                requestCheckoutDetailsIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.PaymentIntentAmountBreakdown requestCheckoutDetails_checkoutDetails_AmountBreakdown = null;
            
             // populate AmountBreakdown
            var requestCheckoutDetails_checkoutDetails_AmountBreakdownIsNull = true;
            requestCheckoutDetails_checkoutDetails_AmountBreakdown = new Amazon.BedrockAgentCore.Model.PaymentIntentAmountBreakdown();
            Amazon.BedrockAgentCore.Model.PaymentIntentAmount requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount = null;
            
             // populate Discount
            var requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_DiscountIsNull = true;
            requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount = new Amazon.BedrockAgentCore.Model.PaymentIntentAmount();
            Amazon.BedrockAgentCore.PaymentIntentCurrency requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Currency = null;
            if (cmdletContext.CheckoutDetails_AmountBreakdown_Discount_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Currency = cmdletContext.CheckoutDetails_AmountBreakdown_Discount_Currency;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount.Currency = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Currency;
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_DiscountIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Value = null;
            if (cmdletContext.CheckoutDetails_AmountBreakdown_Discount_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Value = cmdletContext.CheckoutDetails_AmountBreakdown_Discount_Value;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount.Value = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount_checkoutDetails_AmountBreakdown_Discount_Value;
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_DiscountIsNull = false;
            }
             // determine if requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount should be set to null
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_DiscountIsNull)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount = null;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown.Discount = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Discount;
                requestCheckoutDetails_checkoutDetails_AmountBreakdownIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.PaymentIntentAmount requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping = null;
            
             // populate Shipping
            var requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_ShippingIsNull = true;
            requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping = new Amazon.BedrockAgentCore.Model.PaymentIntentAmount();
            Amazon.BedrockAgentCore.PaymentIntentCurrency requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Currency = null;
            if (cmdletContext.CheckoutDetails_AmountBreakdown_Shipping_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Currency = cmdletContext.CheckoutDetails_AmountBreakdown_Shipping_Currency;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping.Currency = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Currency;
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_ShippingIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Value = null;
            if (cmdletContext.CheckoutDetails_AmountBreakdown_Shipping_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Value = cmdletContext.CheckoutDetails_AmountBreakdown_Shipping_Value;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping.Value = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping_checkoutDetails_AmountBreakdown_Shipping_Value;
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_ShippingIsNull = false;
            }
             // determine if requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping should be set to null
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_ShippingIsNull)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping = null;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown.Shipping = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Shipping;
                requestCheckoutDetails_checkoutDetails_AmountBreakdownIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.PaymentIntentAmount requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax = null;
            
             // populate Tax
            var requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_TaxIsNull = true;
            requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax = new Amazon.BedrockAgentCore.Model.PaymentIntentAmount();
            Amazon.BedrockAgentCore.PaymentIntentCurrency requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Currency = null;
            if (cmdletContext.CheckoutDetails_AmountBreakdown_Tax_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Currency = cmdletContext.CheckoutDetails_AmountBreakdown_Tax_Currency;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Currency != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax.Currency = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Currency;
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_TaxIsNull = false;
            }
            System.String requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Value = null;
            if (cmdletContext.CheckoutDetails_AmountBreakdown_Tax_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Value = cmdletContext.CheckoutDetails_AmountBreakdown_Tax_Value;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Value != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax.Value = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax_checkoutDetails_AmountBreakdown_Tax_Value;
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_TaxIsNull = false;
            }
             // determine if requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax should be set to null
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_TaxIsNull)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax = null;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax != null)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown.Tax = requestCheckoutDetails_checkoutDetails_AmountBreakdown_checkoutDetails_AmountBreakdown_Tax;
                requestCheckoutDetails_checkoutDetails_AmountBreakdownIsNull = false;
            }
             // determine if requestCheckoutDetails_checkoutDetails_AmountBreakdown should be set to null
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdownIsNull)
            {
                requestCheckoutDetails_checkoutDetails_AmountBreakdown = null;
            }
            if (requestCheckoutDetails_checkoutDetails_AmountBreakdown != null)
            {
                request.CheckoutDetails.AmountBreakdown = requestCheckoutDetails_checkoutDetails_AmountBreakdown;
                requestCheckoutDetailsIsNull = false;
            }
             // determine if request.CheckoutDetails should be set to null
            if (requestCheckoutDetailsIsNull)
            {
                request.CheckoutDetails = null;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.PaymentConnectorId != null)
            {
                request.PaymentConnectorId = cmdletContext.PaymentConnectorId;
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
        
        private Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse CallAWSServiceOperation(IAmazonBedrockAgentCore client, Amazon.BedrockAgentCore.Model.CreatePaymentIntentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore", "CreatePaymentIntent");
            try
            {
                return client.CreatePaymentIntentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.BedrockAgentCore.CaptureStrategy CaptureStrategy { get; set; }
            public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_AmountBreakdown_Discount_Currency { get; set; }
            public System.String CheckoutDetails_AmountBreakdown_Discount_Value { get; set; }
            public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_AmountBreakdown_Shipping_Currency { get; set; }
            public System.String CheckoutDetails_AmountBreakdown_Shipping_Value { get; set; }
            public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_AmountBreakdown_Tax_Currency { get; set; }
            public System.String CheckoutDetails_AmountBreakdown_Tax_Value { get; set; }
            public Amazon.BedrockAgentCore.AmountMode CheckoutDetails_AmountMode { get; set; }
            public List<Amazon.BedrockAgentCore.Model.PaymentLineItem> CheckoutDetails_LineItem { get; set; }
            public System.String CheckoutDetails_Merchant_Name { get; set; }
            public System.String CheckoutDetails_Merchant_Website { get; set; }
            public System.String CheckoutDetails_ReferenceId { get; set; }
            public System.String CheckoutDetails_ReturnUrl { get; set; }
            public Amazon.BedrockAgentCore.PaymentIntentCurrency CheckoutDetails_TotalAmount_Currency { get; set; }
            public System.String CheckoutDetails_TotalAmount_Value { get; set; }
            public System.String ClientToken { get; set; }
            public System.String PaymentConnectorId { get; set; }
            public System.String PaymentManagerArn { get; set; }
            public System.String UserId { get; set; }
            public System.Func<Amazon.BedrockAgentCore.Model.CreatePaymentIntentResponse, NewBACPaymentIntentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.PaymentIntent;
        }
        
    }
}
