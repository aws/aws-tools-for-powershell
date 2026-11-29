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
    /// Creates a pricing plan for an app. The plan's identifier is not supplied in the request;
    /// AWS App Monetization mints a server-generated planId and returns it on the created
    /// plan. The new plan exists on the draft (DRAFT) offering until it is published with
    /// PublishDraft.
    /// </summary>
    [Cmdlet("New", "APPMPlan", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.Plan")]
    [AWSCmdlet("Calls the AWS App Monetization CreatePlan API operation.", Operation = new[] {"CreatePlan"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.CreatePlanResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.Plan or Amazon.AppMonetization.Model.CreatePlanResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.Plan object.",
        "The service call response (type Amazon.AppMonetization.Model.CreatePlanResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAPPMPlanCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Definition_SubscriptionPrice_Amount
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
        public System.String Definition_SubscriptionPrice_Amount { get; set; }
        #endregion
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app the plan belongs to.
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
        
        #region Parameter Definition_BillingCycle
        /// <summary>
        /// <para>
        /// How often the plan bills.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.BillingCycle")]
        public Amazon.AppMonetization.BillingCycle Definition_BillingCycle { get; set; }
        #endregion
        
        #region Parameter Definition_SubscriptionPrice_CurrencyCode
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
        public System.String Definition_SubscriptionPrice_CurrencyCode { get; set; }
        #endregion
        
        #region Parameter Definition_Description
        /// <summary>
        /// <para>
        /// A human-readable description of the plan.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Definition_Description { get; set; }
        #endregion
        
        #region Parameter Definition_PaymentFailurePolicy_DowngradeToPlanId
        /// <summary>
        /// <para>
        /// Plan to move the subscriber to once
        /// the attempts are exhausted.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Definition_PaymentFailurePolicy_DowngradeToPlanId { get; set; }
        #endregion
        
        #region Parameter Definition_IncludedQuota
        /// <summary>
        /// <para>
        /// The usage quotas included with the plan,
        /// keyed by metric ID. Each entry prices one metric with either a flat grant or a tiered-priced
        /// grant.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Definition_IncludedQuotas")]
        public System.Collections.Hashtable Definition_IncludedQuota { get; set; }
        #endregion
        
        #region Parameter Definition_Name
        /// <summary>
        /// <para>
        /// A human-readable display name for the plan.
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
        
        #region Parameter Definition_PaymentFailurePolicy_RetryAttempt
        /// <summary>
        /// <para>
        /// The total number of payment attempts for
        /// a failed recurring payment, including the first attempt, before the failure is final.
        /// For example, 3 means the first attempt and up to 2 retries.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Definition_PaymentFailurePolicy_RetryAttempts")]
        public System.Int32? Definition_PaymentFailurePolicy_RetryAttempt { get; set; }
        #endregion
        
        #region Parameter Definition_PaymentFailurePolicy_RetryWindowDay
        /// <summary>
        /// <para>
        /// The number of days over which to retry
        /// a failed recurring payment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Definition_PaymentFailurePolicy_RetryWindowDays")]
        public System.Int32? Definition_PaymentFailurePolicy_RetryWindowDay { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// Optional tags to add to the plan when it is created.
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
        
        #region Parameter Definition_TaxCode
        /// <summary>
        /// <para>
        /// The product tax code for the plan's price. See
        /// ProductTaxCode.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Definition_TaxCode { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Plan'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.CreatePlanResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.CreatePlanResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Plan";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-APPMPlan (CreatePlan)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.CreatePlanResponse, NewAPPMPlanCmdlet>(Select) ??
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
            context.Definition_BillingCycle = this.Definition_BillingCycle;
            #if MODULAR
            if (this.Definition_BillingCycle == null && ParameterWasBound(nameof(this.Definition_BillingCycle)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_BillingCycle which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_Description = this.Definition_Description;
            if (this.Definition_IncludedQuota != null)
            {
                context.Definition_IncludedQuota = new Dictionary<System.String, Amazon.AppMonetization.Model.AppQuotaConfig>(StringComparer.Ordinal);
                foreach (var hashKey in this.Definition_IncludedQuota.Keys)
                {
                    context.Definition_IncludedQuota.Add((String)hashKey, (Amazon.AppMonetization.Model.AppQuotaConfig)(this.Definition_IncludedQuota[hashKey]));
                }
            }
            context.Definition_Name = this.Definition_Name;
            #if MODULAR
            if (this.Definition_Name == null && ParameterWasBound(nameof(this.Definition_Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_PaymentFailurePolicy_DowngradeToPlanId = this.Definition_PaymentFailurePolicy_DowngradeToPlanId;
            context.Definition_PaymentFailurePolicy_RetryAttempt = this.Definition_PaymentFailurePolicy_RetryAttempt;
            context.Definition_PaymentFailurePolicy_RetryWindowDay = this.Definition_PaymentFailurePolicy_RetryWindowDay;
            context.Definition_SubscriptionPrice_Amount = this.Definition_SubscriptionPrice_Amount;
            #if MODULAR
            if (this.Definition_SubscriptionPrice_Amount == null && ParameterWasBound(nameof(this.Definition_SubscriptionPrice_Amount)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_SubscriptionPrice_Amount which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_SubscriptionPrice_CurrencyCode = this.Definition_SubscriptionPrice_CurrencyCode;
            #if MODULAR
            if (this.Definition_SubscriptionPrice_CurrencyCode == null && ParameterWasBound(nameof(this.Definition_SubscriptionPrice_CurrencyCode)))
            {
                WriteWarning("You are passing $null as a value for parameter Definition_SubscriptionPrice_CurrencyCode which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Definition_TaxCode = this.Definition_TaxCode;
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
            var request = new Amazon.AppMonetization.Model.CreatePlanRequest();
            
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
            request.Definition = new Amazon.AppMonetization.Model.PlanDefinition();
            Amazon.AppMonetization.BillingCycle requestDefinition_definition_BillingCycle = null;
            if (cmdletContext.Definition_BillingCycle != null)
            {
                requestDefinition_definition_BillingCycle = cmdletContext.Definition_BillingCycle;
            }
            if (requestDefinition_definition_BillingCycle != null)
            {
                request.Definition.BillingCycle = requestDefinition_definition_BillingCycle;
                requestDefinitionIsNull = false;
            }
            System.String requestDefinition_definition_Description = null;
            if (cmdletContext.Definition_Description != null)
            {
                requestDefinition_definition_Description = cmdletContext.Definition_Description;
            }
            if (requestDefinition_definition_Description != null)
            {
                request.Definition.Description = requestDefinition_definition_Description;
                requestDefinitionIsNull = false;
            }
            Dictionary<System.String, Amazon.AppMonetization.Model.AppQuotaConfig> requestDefinition_definition_IncludedQuota = null;
            if (cmdletContext.Definition_IncludedQuota != null)
            {
                requestDefinition_definition_IncludedQuota = cmdletContext.Definition_IncludedQuota;
            }
            if (requestDefinition_definition_IncludedQuota != null)
            {
                request.Definition.IncludedQuotas = requestDefinition_definition_IncludedQuota;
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
            System.String requestDefinition_definition_TaxCode = null;
            if (cmdletContext.Definition_TaxCode != null)
            {
                requestDefinition_definition_TaxCode = cmdletContext.Definition_TaxCode;
            }
            if (requestDefinition_definition_TaxCode != null)
            {
                request.Definition.TaxCode = requestDefinition_definition_TaxCode;
                requestDefinitionIsNull = false;
            }
            Amazon.AppMonetization.Model.Price requestDefinition_definition_SubscriptionPrice = null;
            
             // populate SubscriptionPrice
            var requestDefinition_definition_SubscriptionPriceIsNull = true;
            requestDefinition_definition_SubscriptionPrice = new Amazon.AppMonetization.Model.Price();
            System.String requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_Amount = null;
            if (cmdletContext.Definition_SubscriptionPrice_Amount != null)
            {
                requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_Amount = cmdletContext.Definition_SubscriptionPrice_Amount;
            }
            if (requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_Amount != null)
            {
                requestDefinition_definition_SubscriptionPrice.Amount = requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_Amount;
                requestDefinition_definition_SubscriptionPriceIsNull = false;
            }
            System.String requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_CurrencyCode = null;
            if (cmdletContext.Definition_SubscriptionPrice_CurrencyCode != null)
            {
                requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_CurrencyCode = cmdletContext.Definition_SubscriptionPrice_CurrencyCode;
            }
            if (requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_CurrencyCode != null)
            {
                requestDefinition_definition_SubscriptionPrice.CurrencyCode = requestDefinition_definition_SubscriptionPrice_definition_SubscriptionPrice_CurrencyCode;
                requestDefinition_definition_SubscriptionPriceIsNull = false;
            }
             // determine if requestDefinition_definition_SubscriptionPrice should be set to null
            if (requestDefinition_definition_SubscriptionPriceIsNull)
            {
                requestDefinition_definition_SubscriptionPrice = null;
            }
            if (requestDefinition_definition_SubscriptionPrice != null)
            {
                request.Definition.SubscriptionPrice = requestDefinition_definition_SubscriptionPrice;
                requestDefinitionIsNull = false;
            }
            Amazon.AppMonetization.Model.PaymentFailurePolicy requestDefinition_definition_PaymentFailurePolicy = null;
            
             // populate PaymentFailurePolicy
            var requestDefinition_definition_PaymentFailurePolicyIsNull = true;
            requestDefinition_definition_PaymentFailurePolicy = new Amazon.AppMonetization.Model.PaymentFailurePolicy();
            System.String requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_DowngradeToPlanId = null;
            if (cmdletContext.Definition_PaymentFailurePolicy_DowngradeToPlanId != null)
            {
                requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_DowngradeToPlanId = cmdletContext.Definition_PaymentFailurePolicy_DowngradeToPlanId;
            }
            if (requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_DowngradeToPlanId != null)
            {
                requestDefinition_definition_PaymentFailurePolicy.DowngradeToPlanId = requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_DowngradeToPlanId;
                requestDefinition_definition_PaymentFailurePolicyIsNull = false;
            }
            System.Int32? requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryAttempt = null;
            if (cmdletContext.Definition_PaymentFailurePolicy_RetryAttempt != null)
            {
                requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryAttempt = cmdletContext.Definition_PaymentFailurePolicy_RetryAttempt.Value;
            }
            if (requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryAttempt != null)
            {
                requestDefinition_definition_PaymentFailurePolicy.RetryAttempts = requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryAttempt.Value;
                requestDefinition_definition_PaymentFailurePolicyIsNull = false;
            }
            System.Int32? requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryWindowDay = null;
            if (cmdletContext.Definition_PaymentFailurePolicy_RetryWindowDay != null)
            {
                requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryWindowDay = cmdletContext.Definition_PaymentFailurePolicy_RetryWindowDay.Value;
            }
            if (requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryWindowDay != null)
            {
                requestDefinition_definition_PaymentFailurePolicy.RetryWindowDays = requestDefinition_definition_PaymentFailurePolicy_definition_PaymentFailurePolicy_RetryWindowDay.Value;
                requestDefinition_definition_PaymentFailurePolicyIsNull = false;
            }
             // determine if requestDefinition_definition_PaymentFailurePolicy should be set to null
            if (requestDefinition_definition_PaymentFailurePolicyIsNull)
            {
                requestDefinition_definition_PaymentFailurePolicy = null;
            }
            if (requestDefinition_definition_PaymentFailurePolicy != null)
            {
                request.Definition.PaymentFailurePolicy = requestDefinition_definition_PaymentFailurePolicy;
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
        
        private Amazon.AppMonetization.Model.CreatePlanResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.CreatePlanRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "CreatePlan");
            try
            {
                return client.CreatePlanAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.AppMonetization.BillingCycle Definition_BillingCycle { get; set; }
            public System.String Definition_Description { get; set; }
            public Dictionary<System.String, Amazon.AppMonetization.Model.AppQuotaConfig> Definition_IncludedQuota { get; set; }
            public System.String Definition_Name { get; set; }
            public System.String Definition_PaymentFailurePolicy_DowngradeToPlanId { get; set; }
            public System.Int32? Definition_PaymentFailurePolicy_RetryAttempt { get; set; }
            public System.Int32? Definition_PaymentFailurePolicy_RetryWindowDay { get; set; }
            public System.String Definition_SubscriptionPrice_Amount { get; set; }
            public System.String Definition_SubscriptionPrice_CurrencyCode { get; set; }
            public System.String Definition_TaxCode { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.AppMonetization.Model.CreatePlanResponse, NewAPPMPlanCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Plan;
        }
        
    }
}
