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
    /// Processes a payment using a payment instrument within a payment session.
    /// </summary>
    [Cmdlet("Invoke", "BACPayment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCore.Model.ProcessPaymentResponse")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore ProcessPayment API operation.", Operation = new[] {"ProcessPayment"}, SelectReturnType = typeof(Amazon.BedrockAgentCore.Model.ProcessPaymentResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCore.Model.ProcessPaymentResponse",
        "This cmdlet returns an Amazon.BedrockAgentCore.Model.ProcessPaymentResponse object containing multiple properties."
    )]
    public partial class InvokeBACPaymentCmdlet : AmazonBedrockAgentCoreClientCmdlet, IExecutor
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
        
        #region Parameter PaymentInput_Mpp_BuyerPaysGasFee
        /// <summary>
        /// <para>
        /// <para>Authorizes the service to sign a payment whose blockchain network (gas) fees are charged
        /// to your wallet, on top of the payment amount.</para><para>The challenge indicates who sponsors the network fees. When the challenge does not
        /// sponsor them, the service signs the payment only if this field is <c>true</c>. Otherwise
        /// it returns a validation error, so you can decide whether to pay the fees or obtain
        /// a challenge that sponsors them.</para><para>Optional. When omitted or <c>false</c>, you decline to pay network fees. This field
        /// has no effect on challenges that already sponsor the fees.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("PaymentInput_Mpp_BuyerPaysGasFees")]
        public System.Boolean? PaymentInput_Mpp_BuyerPaysGasFee { get; set; }
        #endregion
        
        #region Parameter PaymentInput_AwsBillingX402_Options_DpopJwk_Crv
        /// <summary>
        /// <para>
        /// <para>The elliptic curve of the key.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.JwkEllipticCurve")]
        public Amazon.BedrockAgentCore.JwkEllipticCurve PaymentInput_AwsBillingX402_Options_DpopJwk_Crv { get; set; }
        #endregion
        
        #region Parameter PaymentInput_AwsBillingX402_Options_DpopJwk_Kty
        /// <summary>
        /// <para>
        /// <para>The key type. The only valid value is <c>EC</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.JwkKeyType")]
        public Amazon.BedrockAgentCore.JwkKeyType PaymentInput_AwsBillingX402_Options_DpopJwk_Kty { get; set; }
        #endregion
        
        #region Parameter PaymentInput_AwsBillingX402_Payload
        /// <summary>
        /// <para>
        /// <para>The seller's x402 payment requirement for Amazon Web Services Billing, passed unchanged
        /// as a JSON object. The service reads the seller-signed quote token from <c>extra.quoteToken</c>
        /// and returns a <c>ValidationException</c> if it is missing or invalid. Any change to
        /// the quote token invalidates its signature.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Management.Automation.PSObject PaymentInput_AwsBillingX402_Payload { get; set; }
        #endregion
        
        #region Parameter PaymentInput_CryptoX402_Payload
        /// <summary>
        /// <para>
        /// <para>The X402 payment payload.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Management.Automation.PSObject PaymentInput_CryptoX402_Payload { get; set; }
        #endregion
        
        #region Parameter PaymentInstrumentId
        /// <summary>
        /// <para>
        /// <para>The ID of the payment instrument to use. For the <c>CRYPTO_X402</c> and <c>MPP</c>
        /// payment types, specify the ID of a payment instrument that you created. For the <c>AWS_BILLING_X402</c>
        /// payment type, specify the service-managed instrument ID <c>aws.agentcorepayments.awsbilling.v1</c>.
        /// You don't create this instrument; it's available for any payment manager that has
        /// an Amazon Web Services Billing payment connector.</para>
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
        public System.String PaymentInstrumentId { get; set; }
        #endregion
        
        #region Parameter PaymentManagerArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the payment manager.</para>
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
        
        #region Parameter PaymentSessionId
        /// <summary>
        /// <para>
        /// <para>The ID of the payment session.</para>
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
        public System.String PaymentSessionId { get; set; }
        #endregion
        
        #region Parameter PaymentType
        /// <summary>
        /// <para>
        /// <para>The type of payment to process.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BedrockAgentCore.PaymentType")]
        public Amazon.BedrockAgentCore.PaymentType PaymentType { get; set; }
        #endregion
        
        #region Parameter PaymentInput_CryptoX402_Permit2AllowanceLimit
        /// <summary>
        /// <para>
        /// <para>The maximum on-chain Permit2 allowance to grant before signing the payment authorization,
        /// in the asset's smallest denomination. This field is valid only for the <c>upto</c>
        /// (metered) scheme; supplying it for the <c>exact</c> scheme returns a validation error.</para><para>When set, the service approves an ERC-20 allowance for this amount before processing
        /// the payment. The approval sets, rather than adds to, the wallet's allowance. Set this
        /// field only when the wallet needs approving, for example on its first <c>upto</c> payment,
        /// to avoid a redundant on-chain transaction. Omit the field to skip allowance handling.
        /// This is the default, and the only behavior for the <c>exact</c> scheme.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PaymentInput_CryptoX402_Permit2AllowanceLimit { get; set; }
        #endregion
        
        #region Parameter UserId
        /// <summary>
        /// <para>
        /// <para>The user ID associated with this payment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String UserId { get; set; }
        #endregion
        
        #region Parameter PaymentInput_AwsBillingX402_Version
        /// <summary>
        /// <para>
        /// <para>The x402 protocol version of the seller's HTTP 402 response, from its <c>x402Version</c>
        /// field. For example, <c>2</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PaymentInput_AwsBillingX402_Version { get; set; }
        #endregion
        
        #region Parameter PaymentInput_CryptoX402_Version
        /// <summary>
        /// <para>
        /// <para>The version of the X402 protocol.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PaymentInput_CryptoX402_Version { get; set; }
        #endregion
        
        #region Parameter PaymentInput_Mpp_Version
        /// <summary>
        /// <para>
        /// <para>The MPP protocol version, for example "1" or "2".</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PaymentInput_Mpp_Version { get; set; }
        #endregion
        
        #region Parameter PaymentInput_Mpp_WwwAuthenticateHeader
        /// <summary>
        /// <para>
        /// <para>The raw <c>WWW-Authenticate: Payment</c> header value from the 402 response, passed
        /// verbatim. Provide exactly one entry. The service uses this value to generate the payment
        /// credential.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("PaymentInput_Mpp_WwwAuthenticateHeaders")]
        public System.String[] PaymentInput_Mpp_WwwAuthenticateHeader { get; set; }
        #endregion
        
        #region Parameter PaymentInput_AwsBillingX402_Options_DpopJwk_X
        /// <summary>
        /// <para>
        /// <para>The x-coordinate of the elliptic curve point, base64url-encoded.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PaymentInput_AwsBillingX402_Options_DpopJwk_X { get; set; }
        #endregion
        
        #region Parameter PaymentInput_AwsBillingX402_Options_DpopJwk_Y
        /// <summary>
        /// <para>
        /// <para>The y-coordinate of the elliptic curve point, base64url-encoded.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PaymentInput_AwsBillingX402_Options_DpopJwk_Y { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCore.Model.ProcessPaymentResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCore.Model.ProcessPaymentResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.PaymentInstrumentId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Invoke-BACPayment (ProcessPayment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCore.Model.ProcessPaymentResponse, InvokeBACPaymentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentName = this.AgentName;
            context.ClientToken = this.ClientToken;
            context.PaymentInput_AwsBillingX402_Options_DpopJwk_Crv = this.PaymentInput_AwsBillingX402_Options_DpopJwk_Crv;
            context.PaymentInput_AwsBillingX402_Options_DpopJwk_Kty = this.PaymentInput_AwsBillingX402_Options_DpopJwk_Kty;
            context.PaymentInput_AwsBillingX402_Options_DpopJwk_X = this.PaymentInput_AwsBillingX402_Options_DpopJwk_X;
            context.PaymentInput_AwsBillingX402_Options_DpopJwk_Y = this.PaymentInput_AwsBillingX402_Options_DpopJwk_Y;
            context.PaymentInput_AwsBillingX402_Payload = this.PaymentInput_AwsBillingX402_Payload;
            context.PaymentInput_AwsBillingX402_Version = this.PaymentInput_AwsBillingX402_Version;
            context.PaymentInput_CryptoX402_Payload = this.PaymentInput_CryptoX402_Payload;
            context.PaymentInput_CryptoX402_Permit2AllowanceLimit = this.PaymentInput_CryptoX402_Permit2AllowanceLimit;
            context.PaymentInput_CryptoX402_Version = this.PaymentInput_CryptoX402_Version;
            context.PaymentInput_Mpp_BuyerPaysGasFee = this.PaymentInput_Mpp_BuyerPaysGasFee;
            context.PaymentInput_Mpp_Version = this.PaymentInput_Mpp_Version;
            if (this.PaymentInput_Mpp_WwwAuthenticateHeader != null)
            {
                context.PaymentInput_Mpp_WwwAuthenticateHeader = new List<System.String>(this.PaymentInput_Mpp_WwwAuthenticateHeader);
            }
            context.PaymentInstrumentId = this.PaymentInstrumentId;
            #if MODULAR
            if (this.PaymentInstrumentId == null && ParameterWasBound(nameof(this.PaymentInstrumentId)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentInstrumentId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PaymentManagerArn = this.PaymentManagerArn;
            #if MODULAR
            if (this.PaymentManagerArn == null && ParameterWasBound(nameof(this.PaymentManagerArn)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentManagerArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PaymentSessionId = this.PaymentSessionId;
            #if MODULAR
            if (this.PaymentSessionId == null && ParameterWasBound(nameof(this.PaymentSessionId)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentSessionId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PaymentType = this.PaymentType;
            #if MODULAR
            if (this.PaymentType == null && ParameterWasBound(nameof(this.PaymentType)))
            {
                WriteWarning("You are passing $null as a value for parameter PaymentType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.BedrockAgentCore.Model.ProcessPaymentRequest();
            
            if (cmdletContext.AgentName != null)
            {
                request.AgentName = cmdletContext.AgentName;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate PaymentInput
            var requestPaymentInputIsNull = true;
            request.PaymentInput = new Amazon.BedrockAgentCore.Model.PaymentInput();
            Amazon.BedrockAgentCore.Model.AwsBillingX402PaymentInput requestPaymentInput_paymentInput_AwsBillingX402 = null;
            
             // populate AwsBillingX402
            var requestPaymentInput_paymentInput_AwsBillingX402IsNull = true;
            requestPaymentInput_paymentInput_AwsBillingX402 = new Amazon.BedrockAgentCore.Model.AwsBillingX402PaymentInput();
            Amazon.Runtime.Documents.Document? requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Payload = null;
            if (cmdletContext.PaymentInput_AwsBillingX402_Payload != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Payload = Amazon.PowerShell.Common.DocumentHelper.ToDocument(cmdletContext.PaymentInput_AwsBillingX402_Payload);
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Payload != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402.Payload = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Payload.Value;
                requestPaymentInput_paymentInput_AwsBillingX402IsNull = false;
            }
            System.String requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Version = null;
            if (cmdletContext.PaymentInput_AwsBillingX402_Version != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Version = cmdletContext.PaymentInput_AwsBillingX402_Version;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Version != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402.Version = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Version;
                requestPaymentInput_paymentInput_AwsBillingX402IsNull = false;
            }
            Amazon.BedrockAgentCore.Model.AwsBillingPaymentOptions requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options = null;
            
             // populate Options
            var requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_OptionsIsNull = true;
            requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options = new Amazon.BedrockAgentCore.Model.AwsBillingPaymentOptions();
            Amazon.BedrockAgentCore.Model.DpopJwk requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk = null;
            
             // populate DpopJwk
            var requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwkIsNull = true;
            requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk = new Amazon.BedrockAgentCore.Model.DpopJwk();
            Amazon.BedrockAgentCore.JwkEllipticCurve requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Crv = null;
            if (cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_Crv != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Crv = cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_Crv;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Crv != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk.Crv = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Crv;
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwkIsNull = false;
            }
            Amazon.BedrockAgentCore.JwkKeyType requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Kty = null;
            if (cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_Kty != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Kty = cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_Kty;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Kty != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk.Kty = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Kty;
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwkIsNull = false;
            }
            System.String requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_X = null;
            if (cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_X != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_X = cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_X;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_X != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk.X = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_X;
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwkIsNull = false;
            }
            System.String requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Y = null;
            if (cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_Y != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Y = cmdletContext.PaymentInput_AwsBillingX402_Options_DpopJwk_Y;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Y != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk.Y = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk_paymentInput_AwsBillingX402_Options_DpopJwk_Y;
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwkIsNull = false;
            }
             // determine if requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk should be set to null
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwkIsNull)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk = null;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options.DpopJwk = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options_paymentInput_AwsBillingX402_Options_DpopJwk;
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_OptionsIsNull = false;
            }
             // determine if requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options should be set to null
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_OptionsIsNull)
            {
                requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options = null;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options != null)
            {
                requestPaymentInput_paymentInput_AwsBillingX402.Options = requestPaymentInput_paymentInput_AwsBillingX402_paymentInput_AwsBillingX402_Options;
                requestPaymentInput_paymentInput_AwsBillingX402IsNull = false;
            }
             // determine if requestPaymentInput_paymentInput_AwsBillingX402 should be set to null
            if (requestPaymentInput_paymentInput_AwsBillingX402IsNull)
            {
                requestPaymentInput_paymentInput_AwsBillingX402 = null;
            }
            if (requestPaymentInput_paymentInput_AwsBillingX402 != null)
            {
                request.PaymentInput.AwsBillingX402 = requestPaymentInput_paymentInput_AwsBillingX402;
                requestPaymentInputIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.CryptoX402PaymentInput requestPaymentInput_paymentInput_CryptoX402 = null;
            
             // populate CryptoX402
            var requestPaymentInput_paymentInput_CryptoX402IsNull = true;
            requestPaymentInput_paymentInput_CryptoX402 = new Amazon.BedrockAgentCore.Model.CryptoX402PaymentInput();
            Amazon.Runtime.Documents.Document? requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Payload = null;
            if (cmdletContext.PaymentInput_CryptoX402_Payload != null)
            {
                requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Payload = Amazon.PowerShell.Common.DocumentHelper.ToDocument(cmdletContext.PaymentInput_CryptoX402_Payload);
            }
            if (requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Payload != null)
            {
                requestPaymentInput_paymentInput_CryptoX402.Payload = requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Payload.Value;
                requestPaymentInput_paymentInput_CryptoX402IsNull = false;
            }
            System.String requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Permit2AllowanceLimit = null;
            if (cmdletContext.PaymentInput_CryptoX402_Permit2AllowanceLimit != null)
            {
                requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Permit2AllowanceLimit = cmdletContext.PaymentInput_CryptoX402_Permit2AllowanceLimit;
            }
            if (requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Permit2AllowanceLimit != null)
            {
                requestPaymentInput_paymentInput_CryptoX402.Permit2AllowanceLimit = requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Permit2AllowanceLimit;
                requestPaymentInput_paymentInput_CryptoX402IsNull = false;
            }
            System.String requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Version = null;
            if (cmdletContext.PaymentInput_CryptoX402_Version != null)
            {
                requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Version = cmdletContext.PaymentInput_CryptoX402_Version;
            }
            if (requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Version != null)
            {
                requestPaymentInput_paymentInput_CryptoX402.Version = requestPaymentInput_paymentInput_CryptoX402_paymentInput_CryptoX402_Version;
                requestPaymentInput_paymentInput_CryptoX402IsNull = false;
            }
             // determine if requestPaymentInput_paymentInput_CryptoX402 should be set to null
            if (requestPaymentInput_paymentInput_CryptoX402IsNull)
            {
                requestPaymentInput_paymentInput_CryptoX402 = null;
            }
            if (requestPaymentInput_paymentInput_CryptoX402 != null)
            {
                request.PaymentInput.CryptoX402 = requestPaymentInput_paymentInput_CryptoX402;
                requestPaymentInputIsNull = false;
            }
            Amazon.BedrockAgentCore.Model.MppPaymentInput requestPaymentInput_paymentInput_Mpp = null;
            
             // populate Mpp
            var requestPaymentInput_paymentInput_MppIsNull = true;
            requestPaymentInput_paymentInput_Mpp = new Amazon.BedrockAgentCore.Model.MppPaymentInput();
            System.Boolean? requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_BuyerPaysGasFee = null;
            if (cmdletContext.PaymentInput_Mpp_BuyerPaysGasFee != null)
            {
                requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_BuyerPaysGasFee = cmdletContext.PaymentInput_Mpp_BuyerPaysGasFee.Value;
            }
            if (requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_BuyerPaysGasFee != null)
            {
                requestPaymentInput_paymentInput_Mpp.BuyerPaysGasFees = requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_BuyerPaysGasFee.Value;
                requestPaymentInput_paymentInput_MppIsNull = false;
            }
            System.String requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_Version = null;
            if (cmdletContext.PaymentInput_Mpp_Version != null)
            {
                requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_Version = cmdletContext.PaymentInput_Mpp_Version;
            }
            if (requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_Version != null)
            {
                requestPaymentInput_paymentInput_Mpp.Version = requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_Version;
                requestPaymentInput_paymentInput_MppIsNull = false;
            }
            List<System.String> requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_WwwAuthenticateHeader = null;
            if (cmdletContext.PaymentInput_Mpp_WwwAuthenticateHeader != null)
            {
                requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_WwwAuthenticateHeader = cmdletContext.PaymentInput_Mpp_WwwAuthenticateHeader;
            }
            if (requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_WwwAuthenticateHeader != null)
            {
                requestPaymentInput_paymentInput_Mpp.WwwAuthenticateHeaders = requestPaymentInput_paymentInput_Mpp_paymentInput_Mpp_WwwAuthenticateHeader;
                requestPaymentInput_paymentInput_MppIsNull = false;
            }
             // determine if requestPaymentInput_paymentInput_Mpp should be set to null
            if (requestPaymentInput_paymentInput_MppIsNull)
            {
                requestPaymentInput_paymentInput_Mpp = null;
            }
            if (requestPaymentInput_paymentInput_Mpp != null)
            {
                request.PaymentInput.Mpp = requestPaymentInput_paymentInput_Mpp;
                requestPaymentInputIsNull = false;
            }
             // determine if request.PaymentInput should be set to null
            if (requestPaymentInputIsNull)
            {
                request.PaymentInput = null;
            }
            if (cmdletContext.PaymentInstrumentId != null)
            {
                request.PaymentInstrumentId = cmdletContext.PaymentInstrumentId;
            }
            if (cmdletContext.PaymentManagerArn != null)
            {
                request.PaymentManagerArn = cmdletContext.PaymentManagerArn;
            }
            if (cmdletContext.PaymentSessionId != null)
            {
                request.PaymentSessionId = cmdletContext.PaymentSessionId;
            }
            if (cmdletContext.PaymentType != null)
            {
                request.PaymentType = cmdletContext.PaymentType;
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
        
        private Amazon.BedrockAgentCore.Model.ProcessPaymentResponse CallAWSServiceOperation(IAmazonBedrockAgentCore client, Amazon.BedrockAgentCore.Model.ProcessPaymentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore", "ProcessPayment");
            try
            {
                return client.ProcessPaymentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public Amazon.BedrockAgentCore.JwkEllipticCurve PaymentInput_AwsBillingX402_Options_DpopJwk_Crv { get; set; }
            public Amazon.BedrockAgentCore.JwkKeyType PaymentInput_AwsBillingX402_Options_DpopJwk_Kty { get; set; }
            public System.String PaymentInput_AwsBillingX402_Options_DpopJwk_X { get; set; }
            public System.String PaymentInput_AwsBillingX402_Options_DpopJwk_Y { get; set; }
            public System.Management.Automation.PSObject PaymentInput_AwsBillingX402_Payload { get; set; }
            public System.String PaymentInput_AwsBillingX402_Version { get; set; }
            public System.Management.Automation.PSObject PaymentInput_CryptoX402_Payload { get; set; }
            public System.String PaymentInput_CryptoX402_Permit2AllowanceLimit { get; set; }
            public System.String PaymentInput_CryptoX402_Version { get; set; }
            public System.Boolean? PaymentInput_Mpp_BuyerPaysGasFee { get; set; }
            public System.String PaymentInput_Mpp_Version { get; set; }
            public List<System.String> PaymentInput_Mpp_WwwAuthenticateHeader { get; set; }
            public System.String PaymentInstrumentId { get; set; }
            public System.String PaymentManagerArn { get; set; }
            public System.String PaymentSessionId { get; set; }
            public Amazon.BedrockAgentCore.PaymentType PaymentType { get; set; }
            public System.String UserId { get; set; }
            public System.Func<Amazon.BedrockAgentCore.Model.ProcessPaymentResponse, InvokeBACPaymentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
