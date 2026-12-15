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
using Amazon.CODA;
using Amazon.CODA.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CODA
{
    /// <summary>
    /// Proposes a new expiration date for a delegation. Only the service provider that created
    /// the delegation can call this operation, and only while the delegation is <c>ACCEPTED</c>,
    /// has not expired, and has no pending renewal. Otherwise, the operation fails with <c>ConflictException</c>.
    /// Your account must have an eligible Amazon Web Services Support plan; otherwise, the
    /// operation fails with <c>AccessDeniedException</c>.
    /// 
    ///  
    /// <para>
    /// The customer responds with AcceptDelegationRenewal or RejectDelegationRenewal. While
    /// the renewal is pending, the delegation's <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c>
    /// and its <c>Status</c> does not change. You cannot replace a pending renewal; propose
    /// a new one after the customer accepts or rejects it.
    /// </para>
    /// </summary>
    [Cmdlet("New", "CODADelegationRenewal", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CODA.Model.DelegationDetail")]
    [AWSCmdlet("Calls the AWS IAM CODA CreateDelegationRenewal API operation.", Operation = new[] {"CreateDelegationRenewal"}, SelectReturnType = typeof(Amazon.CODA.Model.CreateDelegationRenewalResponse))]
    [AWSCmdletOutput("Amazon.CODA.Model.DelegationDetail or Amazon.CODA.Model.CreateDelegationRenewalResponse",
        "This cmdlet returns an Amazon.CODA.Model.DelegationDetail object.",
        "The service call response (type Amazon.CODA.Model.CreateDelegationRenewalResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCODADelegationRenewalCmdlet : AmazonCODAClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DelegationArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the delegation to renew.</para>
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
        public System.String DelegationArn { get; set; }
        #endregion
        
        #region Parameter Message
        /// <summary>
        /// <para>
        /// <para>A message delivered to the customer with the renewal proposal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Message { get; set; }
        #endregion
        
        #region Parameter ProposedExpiresAt
        /// <summary>
        /// <para>
        /// <para>The proposed expiration date and time. The value must be in the future, after the
        /// delegation's current <c>ExpiresAt</c>, and no later than 23:59:59 UTC (inclusive)
        /// on the date 3 calendar years after the UTC date of the request (February 28 for a
        /// request on February 29).</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.DateTime? ProposedExpiresAt { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Delegation'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CODA.Model.CreateDelegationRenewalResponse).
        /// Specifying the name of a property of type Amazon.CODA.Model.CreateDelegationRenewalResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Delegation";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DelegationArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CODADelegationRenewal (CreateDelegationRenewal)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CODA.Model.CreateDelegationRenewalResponse, NewCODADelegationRenewalCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.DelegationArn = this.DelegationArn;
            #if MODULAR
            if (this.DelegationArn == null && ParameterWasBound(nameof(this.DelegationArn)))
            {
                WriteWarning("You are passing $null as a value for parameter DelegationArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Message = this.Message;
            context.ProposedExpiresAt = this.ProposedExpiresAt;
            #if MODULAR
            if (this.ProposedExpiresAt == null && ParameterWasBound(nameof(this.ProposedExpiresAt)))
            {
                WriteWarning("You are passing $null as a value for parameter ProposedExpiresAt which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CODA.Model.CreateDelegationRenewalRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DelegationArn != null)
            {
                request.DelegationArn = cmdletContext.DelegationArn;
            }
            if (cmdletContext.Message != null)
            {
                request.Message = cmdletContext.Message;
            }
            if (cmdletContext.ProposedExpiresAt != null)
            {
                request.ProposedExpiresAt = cmdletContext.ProposedExpiresAt.Value;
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
        
        private Amazon.CODA.Model.CreateDelegationRenewalResponse CallAWSServiceOperation(IAmazonCODA client, Amazon.CODA.Model.CreateDelegationRenewalRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CODA", "CreateDelegationRenewal");
            try
            {
                return client.CreateDelegationRenewalAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public System.String DelegationArn { get; set; }
            public System.String Message { get; set; }
            public System.DateTime? ProposedExpiresAt { get; set; }
            public System.Func<Amazon.CODA.Model.CreateDelegationRenewalResponse, NewCODADelegationRenewalCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Delegation;
        }
        
    }
}
