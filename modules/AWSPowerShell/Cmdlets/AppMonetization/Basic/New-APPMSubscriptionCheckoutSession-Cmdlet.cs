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
    /// Subscribes a user to a plan or changes the user's current plan. The response returns
    /// exactly one outcome: payment is required (a checkout URL is returned), payment is
    /// not required (an effective date is returned), or, when no plan identifier is provided,
    /// plan selection is required (the hosted pricing page URL is returned). To make a one-time
    /// purchase of usage packs or add-ons, use CreateOneTimeCheckoutSession.
    /// </summary>
    [Cmdlet("New", "APPMSubscriptionCheckoutSession", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.CheckoutOutcome")]
    [AWSCmdlet("Calls the AWS App Monetization CreateSubscriptionCheckoutSession API operation.", Operation = new[] {"CreateSubscriptionCheckoutSession"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.CheckoutOutcome or Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.CheckoutOutcome object.",
        "The service call response (type Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAPPMSubscriptionCheckoutSessionCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app the subscription is for.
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
        
        #region Parameter PlanId
        /// <summary>
        /// <para>
        /// The plan to subscribe to or change to. Absent to
        /// open the hosted pricing page for the buyer to choose; the response then carries planSelectionRequired.pricingUrl.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PlanId { get; set; }
        #endregion
        
        #region Parameter RefreshUrl
        /// <summary>
        /// <para>
        /// The URL the buyer's browser is sent to if they
        /// cancel or abandon the hosted checkout page without completing payment (the checkout
        /// page's cancel-redirect target). Point it at a page where the buyer can retry. If you
        /// omit `planId`, the buyer chooses a plan on a hosted pricing page. After that checkout,
        /// the buyer returns to the hosted pages, not to this URL.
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
        public System.String RefreshUrl { get; set; }
        #endregion
        
        #region Parameter ReturnUrl
        /// <summary>
        /// <para>
        /// The URL the buyer's browser is sent to after
        /// they complete payment at checkout. If the buyer is sent to a hosted checkout page,
        /// this is that page's success-redirect target. If you omit `planId`, the buyer chooses
        /// a plan on a hosted pricing page. After that checkout, the buyer returns to the hosted
        /// pages, not to this URL.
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
        public System.String ReturnUrl { get; set; }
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
        
        #region Parameter SessionDurationSecond
        /// <summary>
        /// <para>
        /// The lifetime of the hosted session,
        /// in seconds, counted from this call. Omit to use the service default. It does not set
        /// how long pricingUrl works; see expiresAt.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SessionDurationSeconds")]
        public System.Int32? SessionDurationSecond { get; set; }
        #endregion
        
        #region Parameter UserId
        /// <summary>
        /// <para>
        /// The ID of the end user being subscribed. Do not
        /// include personally identifiable or otherwise sensitive data in this value.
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
        public System.String UserId { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Outcome'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Outcome";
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
                nameof(this.UserId)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-APPMSubscriptionCheckoutSession (CreateSubscriptionCheckoutSession)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse, NewAPPMSubscriptionCheckoutSessionCmdlet>(Select) ??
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
            context.PlanId = this.PlanId;
            context.RefreshUrl = this.RefreshUrl;
            #if MODULAR
            if (this.RefreshUrl == null && ParameterWasBound(nameof(this.RefreshUrl)))
            {
                WriteWarning("You are passing $null as a value for parameter RefreshUrl which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ReturnUrl = this.ReturnUrl;
            #if MODULAR
            if (this.ReturnUrl == null && ParameterWasBound(nameof(this.ReturnUrl)))
            {
                WriteWarning("You are passing $null as a value for parameter ReturnUrl which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Scope = this.Scope;
            #if MODULAR
            if (this.Scope == null && ParameterWasBound(nameof(this.Scope)))
            {
                WriteWarning("You are passing $null as a value for parameter Scope which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SessionDurationSecond = this.SessionDurationSecond;
            context.UserId = this.UserId;
            #if MODULAR
            if (this.UserId == null && ParameterWasBound(nameof(this.UserId)))
            {
                WriteWarning("You are passing $null as a value for parameter UserId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionRequest();
            
            if (cmdletContext.AppId != null)
            {
                request.AppId = cmdletContext.AppId;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.PlanId != null)
            {
                request.PlanId = cmdletContext.PlanId;
            }
            if (cmdletContext.RefreshUrl != null)
            {
                request.RefreshUrl = cmdletContext.RefreshUrl;
            }
            if (cmdletContext.ReturnUrl != null)
            {
                request.ReturnUrl = cmdletContext.ReturnUrl;
            }
            if (cmdletContext.Scope != null)
            {
                request.Scope = cmdletContext.Scope;
            }
            if (cmdletContext.SessionDurationSecond != null)
            {
                request.SessionDurationSeconds = cmdletContext.SessionDurationSecond.Value;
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
        
        private Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "CreateSubscriptionCheckoutSession");
            try
            {
                return client.CreateSubscriptionCheckoutSessionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String PlanId { get; set; }
            public System.String RefreshUrl { get; set; }
            public System.String ReturnUrl { get; set; }
            public Amazon.AppMonetization.RequestScope Scope { get; set; }
            public System.Int32? SessionDurationSecond { get; set; }
            public System.String UserId { get; set; }
            public System.Func<Amazon.AppMonetization.Model.CreateSubscriptionCheckoutSessionResponse, NewAPPMSubscriptionCheckoutSessionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Outcome;
        }
        
    }
}
