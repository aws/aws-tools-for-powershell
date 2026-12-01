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
using Amazon.IdentityManagement;
using Amazon.IdentityManagement.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAM
{
    /// <summary>
    /// Rotates the X.509 outbound signer in a slot to a different Amazon Web Services Private
    /// CA certificate authority with the same key algorithm. You can also use it to cancel
    /// or re-time a rotation that is already in progress.
    /// 
    ///  
    /// <para>
    /// For an organization-scoped provider, only the organization's management account or
    /// a delegated administrator can call this operation.
    /// </para><para>
    /// The certificate authority you specify determines what happens:
    /// </para><ul><li><para><b>A new authority</b> – IAM adds a new entry that starts signing after <c>SigningDelayInHours</c>.
    /// The current signer keeps signing until that moment and then stops, so there is no
    /// gap and no overlap in signing. The current signer stays <c>VALIDATING</c> for 12 hours
    /// after it stops, then becomes <c>INACTIVE</c>.
    /// </para></li><li><para><b>The authority that is currently signing</b> – If a rotation is pending, IAM cancels
    /// it and signing continues without interruption. If no rotation is pending, the request
    /// makes no change.
    /// </para></li><li><para><b>The authority that is being rotated in</b> – This changes the rotation's timing.
    /// Its start time moves to now plus <c>SigningDelayInHours</c>, and the current signer
    /// stops at that same moment. IAM adds no entry. You can shorten the delay, and IAM does
    /// not check that the delay leaves verifiers enough time to obtain the new trust material.
    /// </para></li><li><para><b>An authority whose entry in the slot has stopped signing</b> – An entry that is
    /// disabled, <c>VALIDATING</c> or <c>INACTIVE</c> attaches again as the incoming signer,
    /// following the rotation process above.
    /// </para></li></ul><para>
    /// A slot holds at most five entries. When a rotation would exceed that, IAM first deletes
    /// the oldest <c>INACTIVE</c> entries in the slot, calling <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DeleteWorkloadIdentityProviderOutboundSigner.html">DeleteWorkloadIdentityProviderOutboundSigner</a>
    /// on your behalf. Those deletions are permanent even if the rotation then fails. If
    /// there are not enough <c>INACTIVE</c> entries, the request fails with <c>LimitExceededException</c>.
    /// </para><para>
    /// This operation only rotates within a slot. The certificate authority must therefore
    /// use the same key algorithm as the slot's signer, and it must meet the certificate
    /// authority requirements listed under <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProviderOutboundSigner.html">CreateWorkloadIdentityProviderOutboundSigner</a>.
    /// To start using a different key algorithm, use <c>CreateWorkloadIdentityProviderOutboundSigner</c>
    /// to fill that slot.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "IAMWorkloadIdentityProviderOutboundSigner", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Identity and Access Management UpdateWorkloadIdentityProviderOutboundSigner API operation.", Operation = new[] {"UpdateWorkloadIdentityProviderOutboundSigner"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse))]
    [AWSCmdletOutput("None or Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateIAMWorkloadIdentityProviderOutboundSignerCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter OutboundSigner_X509_AccountId
        /// <summary>
        /// <para>
        /// <para>The account that owns the certificate authority. You must specify it even when the
        /// certificate authority is in your own account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OutboundSigner_X509_AccountId { get; set; }
        #endregion
        
        #region Parameter OutboundSigner_X509_CertificateAuthorityId
        /// <summary>
        /// <para>
        /// <para>The certificate authority's ID, which is the last segment of its Amazon Resource Name
        /// (ARN), for example <c>a1b2c3d4-5678-90ab-cdef-EXAMPLE11111</c>. IAM looks the certificate
        /// authority up in the Amazon Web Services Region of the IAM endpoint you call.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OutboundSigner_X509_CertificateAuthorityId { get; set; }
        #endregion
        
        #region Parameter SigningDelayInHour
        /// <summary>
        /// <para>
        /// <para>The number of hours before the incoming authority starts signing.</para><para>Default: 24.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SigningDelayInHours")]
        public System.Int32? SigningDelayInHour { get; set; }
        #endregion
        
        #region Parameter WorkloadIdentityProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the workload identity provider.</para>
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
        public System.String WorkloadIdentityProviderArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.WorkloadIdentityProviderArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-IAMWorkloadIdentityProviderOutboundSigner (UpdateWorkloadIdentityProviderOutboundSigner)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse, UpdateIAMWorkloadIdentityProviderOutboundSignerCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.OutboundSigner_X509_AccountId = this.OutboundSigner_X509_AccountId;
            context.OutboundSigner_X509_CertificateAuthorityId = this.OutboundSigner_X509_CertificateAuthorityId;
            context.SigningDelayInHour = this.SigningDelayInHour;
            context.WorkloadIdentityProviderArn = this.WorkloadIdentityProviderArn;
            #if MODULAR
            if (this.WorkloadIdentityProviderArn == null && ParameterWasBound(nameof(this.WorkloadIdentityProviderArn)))
            {
                WriteWarning("You are passing $null as a value for parameter WorkloadIdentityProviderArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerRequest();
            
            
             // populate OutboundSigner
            var requestOutboundSignerIsNull = true;
            request.OutboundSigner = new Amazon.IdentityManagement.Model.WorkloadIdentityOutboundSignerConfiguration();
            Amazon.IdentityManagement.Model.WorkloadIdentityPrivateCa requestOutboundSigner_outboundSigner_X509 = null;
            
             // populate X509
            var requestOutboundSigner_outboundSigner_X509IsNull = true;
            requestOutboundSigner_outboundSigner_X509 = new Amazon.IdentityManagement.Model.WorkloadIdentityPrivateCa();
            System.String requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_AccountId = null;
            if (cmdletContext.OutboundSigner_X509_AccountId != null)
            {
                requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_AccountId = cmdletContext.OutboundSigner_X509_AccountId;
            }
            if (requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_AccountId != null)
            {
                requestOutboundSigner_outboundSigner_X509.AccountId = requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_AccountId;
                requestOutboundSigner_outboundSigner_X509IsNull = false;
            }
            System.String requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_CertificateAuthorityId = null;
            if (cmdletContext.OutboundSigner_X509_CertificateAuthorityId != null)
            {
                requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_CertificateAuthorityId = cmdletContext.OutboundSigner_X509_CertificateAuthorityId;
            }
            if (requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_CertificateAuthorityId != null)
            {
                requestOutboundSigner_outboundSigner_X509.CertificateAuthorityId = requestOutboundSigner_outboundSigner_X509_outboundSigner_X509_CertificateAuthorityId;
                requestOutboundSigner_outboundSigner_X509IsNull = false;
            }
             // determine if requestOutboundSigner_outboundSigner_X509 should be set to null
            if (requestOutboundSigner_outboundSigner_X509IsNull)
            {
                requestOutboundSigner_outboundSigner_X509 = null;
            }
            if (requestOutboundSigner_outboundSigner_X509 != null)
            {
                request.OutboundSigner.X509 = requestOutboundSigner_outboundSigner_X509;
                requestOutboundSignerIsNull = false;
            }
             // determine if request.OutboundSigner should be set to null
            if (requestOutboundSignerIsNull)
            {
                request.OutboundSigner = null;
            }
            if (cmdletContext.SigningDelayInHour != null)
            {
                request.SigningDelayInHours = cmdletContext.SigningDelayInHour.Value;
            }
            if (cmdletContext.WorkloadIdentityProviderArn != null)
            {
                request.WorkloadIdentityProviderArn = cmdletContext.WorkloadIdentityProviderArn;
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
        
        private Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "UpdateWorkloadIdentityProviderOutboundSigner");
            try
            {
                return client.UpdateWorkloadIdentityProviderOutboundSignerAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String OutboundSigner_X509_AccountId { get; set; }
            public System.String OutboundSigner_X509_CertificateAuthorityId { get; set; }
            public System.Int32? SigningDelayInHour { get; set; }
            public System.String WorkloadIdentityProviderArn { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.UpdateWorkloadIdentityProviderOutboundSignerResponse, UpdateIAMWorkloadIdentityProviderOutboundSignerCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
