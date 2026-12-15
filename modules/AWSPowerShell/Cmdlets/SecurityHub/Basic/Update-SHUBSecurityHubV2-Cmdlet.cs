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
using Amazon.SecurityHub;
using Amazon.SecurityHub.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SHUB
{
    /// <summary>
    /// Changes the Security Hub plan for your account in the current Amazon Web Services
    /// Region. To change the plan, you must first enable Security Hub by calling <c>EnableSecurityHubV2</c>.
    /// 
    ///  
    /// <para>
    /// The operation is idempotent: if the account already uses the plan that you specify,
    /// no change is made. If another request changes the plan at the same time, the request
    /// fails with a <c>ConflictException</c>, and you can retry it. After a successful request,
    /// <c>DescribeSecurityHubV2</c> can take a short time to return the new plan.
    /// </para><para>
    /// If an organization policy sets a plan for your account in the current Amazon Web Services
    /// Region, you must specify that same plan. To use a different plan, update the organization
    /// policy.
    /// </para><para>
    /// Some opt-in features, such as <c>NETWORK_SCANNING</c>, are available only with the
    /// <c>SECURITYHUB_ESSENTIALS</c> plan. When you change the plan to <c>SECURITYHUB</c>,
    /// Security Hub disables these features first, which requires permission to call the
    /// <c>DisableSecurityHubFeatureV2</c> operation; if a feature can't be disabled, for
    /// example because an organization policy manages it, the request fails with a <c>ConflictException</c>
    /// and the plan doesn't change.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "SHUBSecurityHubV2", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS SecurityHub UpdateSecurityHubV2 API operation.", Operation = new[] {"UpdateSecurityHubV2"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.UpdateSecurityHubV2Response))]
    [AWSCmdletOutput("System.String or Amazon.SecurityHub.Model.UpdateSecurityHubV2Response",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.SecurityHub.Model.UpdateSecurityHubV2Response) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateSHUBSecurityHubV2Cmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SecurityHubPlan
        /// <summary>
        /// <para>
        /// <para>The Security Hub plan to use for the account in the current Amazon Web Services Region.
        /// Valid values are the following:</para><ul><li><para><c>SECURITYHUB</c> - The standard Security Hub plan.</para></li><li><para><c>SECURITYHUB_ESSENTIALS</c> - The Security Hub Essentials plan, which includes
        /// opt-in capabilities you can use, such as network scanning (<c>NETWORK_SCANNING</c>),
        /// that aren't available with the <c>SECURITYHUB</c> plan.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.SecurityHub.SecurityHubPlan")]
        public Amazon.SecurityHub.SecurityHubPlan SecurityHubPlan { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'HubV2Arn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.UpdateSecurityHubV2Response).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.UpdateSecurityHubV2Response will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "HubV2Arn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.SecurityHubPlan), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SHUBSecurityHubV2 (UpdateSecurityHubV2)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.UpdateSecurityHubV2Response, UpdateSHUBSecurityHubV2Cmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.SecurityHubPlan = this.SecurityHubPlan;
            #if MODULAR
            if (this.SecurityHubPlan == null && ParameterWasBound(nameof(this.SecurityHubPlan)))
            {
                WriteWarning("You are passing $null as a value for parameter SecurityHubPlan which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SecurityHub.Model.UpdateSecurityHubV2Request();
            
            if (cmdletContext.SecurityHubPlan != null)
            {
                request.SecurityHubPlan = cmdletContext.SecurityHubPlan;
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
        
        private Amazon.SecurityHub.Model.UpdateSecurityHubV2Response CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.UpdateSecurityHubV2Request request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "UpdateSecurityHubV2");
            try
            {
                return client.UpdateSecurityHubV2Async(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.SecurityHub.SecurityHubPlan SecurityHubPlan { get; set; }
            public System.Func<Amazon.SecurityHub.Model.UpdateSecurityHubV2Response, UpdateSHUBSecurityHubV2Cmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.HubV2Arn;
        }
        
    }
}
