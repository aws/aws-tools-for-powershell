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
    /// Permanently removes one X.509 outbound signer entry from a workload identity provider.
    /// The provider stops signing with that entry's certificate authority, and IAM stops
    /// publishing the entry's trust material. The certificate authority itself is not deleted.
    /// 
    ///  
    /// <para>
    /// For an organization-scoped provider, only the organization's management account or
    /// a delegated administrator can call this operation.
    /// </para><important><para>
    /// Credentials issued by a deleted signer can no longer be verified. To stop signing
    /// while keeping existing credentials verifiable, use <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DisableWorkloadIdentityProviderOutboundSigner.html">DisableWorkloadIdentityProviderOutboundSigner</a>
    /// and wait until the signer is <c>INACTIVE</c> before you delete it.
    /// </para></important><para>
    /// You can delete a <c>VALIDATING</c> or an <c>INACTIVE</c> entry. IAM rejects an <c>ACTIVE</c>
    /// or an <c>IN_TRANSITION</c> entry with <c>InvalidInputException</c>, so disable the
    /// signer first.
    /// </para><para>
    /// You identify the entry by its certificate authority, through the identifier and the
    /// account. IAM removes only that entry, even if the slot holds others. After you delete
    /// the last entry in a slot, <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProviderOutboundSigner.html">CreateWorkloadIdentityProviderOutboundSigner</a>
    /// can fill the slot again.
    /// </para><para>
    /// IAM releases the association in Amazon Web Services Private CA using your credentials.
    /// If Amazon Web Services Private CA refuses to release the association, IAM removes
    /// nothing. If Amazon Web Services Private CA reports that the association is already
    /// gone, the deletion goes ahead. In neither case is the certificate authority or its
    /// certificate deleted. The certificate authority remains in Amazon Web Services Private
    /// CA in your account, and deleting it there is a separate action that you take yourself.
    /// </para><para>
    /// Delete every X.509 outbound signer on a provider before you delete the provider itself.
    /// </para>
    /// </summary>
    [Cmdlet("Remove", "IAMWorkloadIdentityProviderOutboundSigner", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse")]
    [AWSCmdlet("Calls the AWS Identity and Access Management DeleteWorkloadIdentityProviderOutboundSigner API operation.", Operation = new[] {"DeleteWorkloadIdentityProviderOutboundSigner"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse))]
    [AWSCmdletOutput("Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse",
        "This cmdlet returns an Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse object containing multiple properties."
    )]
    public partial class RemoveIAMWorkloadIdentityProviderOutboundSignerCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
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
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse).
        /// Specifying the name of a property of type Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-IAMWorkloadIdentityProviderOutboundSigner (DeleteWorkloadIdentityProviderOutboundSigner)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse, RemoveIAMWorkloadIdentityProviderOutboundSignerCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.OutboundSigner_X509_AccountId = this.OutboundSigner_X509_AccountId;
            context.OutboundSigner_X509_CertificateAuthorityId = this.OutboundSigner_X509_CertificateAuthorityId;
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
            var request = new Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerRequest();
            
            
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
        
        private Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "DeleteWorkloadIdentityProviderOutboundSigner");
            try
            {
                return client.DeleteWorkloadIdentityProviderOutboundSignerAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String WorkloadIdentityProviderArn { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.DeleteWorkloadIdentityProviderOutboundSignerResponse, RemoveIAMWorkloadIdentityProviderOutboundSignerCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
