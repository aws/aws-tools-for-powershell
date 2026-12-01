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
    /// Attaches an Amazon Web Services Private CA certificate authority to a workload identity
    /// provider as an X.509 outbound signer, in a slot that is empty. An outbound signer
    /// is the signing authority a provider uses to issue credentials of one format. It belongs
    /// to its provider and has no ARN of its own. IAM groups X.509 signers into slots by
    /// key algorithm.
    /// 
    ///  
    /// <para>
    /// For an organization-scoped provider, only the organization's management account or
    /// a delegated administrator can call this operation.
    /// </para><para>
    /// The new signer starts in <c>IN_TRANSITION</c> and begins signing after <c>SigningDelayInHours</c>.
    /// Until then, the provider issues no X.509 credentials from it. To see the new signer
    /// and its <c>StartSigningTime</c>, call <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_GetWorkloadIdentityProvider.html">GetWorkloadIdentityProvider</a>
    /// or <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_ListWorkloadIdentityProviderOutboundSigners.html">ListWorkloadIdentityProviderOutboundSigners</a>.
    /// </para><para>
    /// If the slot for the certificate authority's key algorithm already holds any signer,
    /// the request fails with <c>EntityAlreadyExistsException</c>. That includes a signer
    /// that is disabled, <c>VALIDATING</c> or <c>INACTIVE</c>. To replace the authority in
    /// a slot, use <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_UpdateWorkloadIdentityProviderOutboundSigner.html">UpdateWorkloadIdentityProviderOutboundSigner</a>.
    /// To free the slot, use <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DeleteWorkloadIdentityProviderOutboundSigner.html">DeleteWorkloadIdentityProviderOutboundSigner</a>.
    /// </para><para>
    /// The certificate authority must meet all of the following requirements, and a certificate
    /// authority that fails any of them returns <c>InvalidInputException</c>:
    /// </para><ul><li><para>
    /// It is in the US East (N. Virginia) Amazon Web Services Region, <c>us-east-1</c>.
    /// </para></li><li><para>
    /// Its status is <c>ACTIVE</c>.
    /// </para></li><li><para>
    /// Its type is <c>ROOT</c> or <c>SUBORDINATE</c>. A subordinate certificate authority
    /// must chain up to a root certificate authority, which is the certificate IAM publishes
    /// as the trust anchor.
    /// </para></li><li><para>
    /// Its key algorithm is one of <c>EC_prime256v1</c>, <c>EC_secp384r1</c>, <c>EC_secp521r1</c>,
    /// <c>RSA_2048</c>, <c>RSA_3072</c> or <c>RSA_4096</c>. ML-DSA and SM2 keys are not supported.
    /// </para></li><li><para>
    /// It is a service-affiliated certificate authority created for use with IAM Workload
    /// Identity, with a <c>UsageMode</c> of <c>SERVICE_AFFILIATED</c> and a service affiliation
    /// code of <c>IAM_WORKLOAD_IDENTITY</c>.
    /// </para></li></ul><para>
    /// IAM chooses the signature algorithm from the certificate authority's key algorithm
    /// rather than from the certificate authority's configured signing algorithm:
    /// </para><ul><li><para><c>EC_prime256v1</c> signs with <c>ECDSA_SHA_256</c>.
    /// </para></li><li><para><c>EC_secp384r1</c> signs with <c>ECDSA_SHA_384</c>.
    /// </para></li><li><para><c>EC_secp521r1</c> signs with <c>ECDSA_SHA_512</c>.
    /// </para></li><li><para><c>RSA_2048</c> signs with <c>RSASSA_PKCS1_V1_5_SHA_256</c>.
    /// </para></li><li><para><c>RSA_3072</c> and <c>RSA_4096</c> sign with <c>RSASSA_PKCS1_V1_5_SHA_384</c>.
    /// </para></li></ul><note><para>
    /// IAM calls Amazon Web Services Private CA with your credentials, so you need the <c>acm-pca</c>
    /// permissions on the certificate authority. If the certificate authority is in another
    /// account, that certificate authority's resource policy must grant them too.
    /// </para></note>
    /// </summary>
    [Cmdlet("New", "IAMWorkloadIdentityProviderOutboundSigner", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Identity and Access Management CreateWorkloadIdentityProviderOutboundSigner API operation.", Operation = new[] {"CreateWorkloadIdentityProviderOutboundSigner"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse))]
    [AWSCmdletOutput("None or Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse) be returned by specifying '-Select *'."
    )]
    public partial class NewIAMWorkloadIdentityProviderOutboundSignerCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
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
        /// <para>The number of hours before the new signer starts signing. During that time IAM publishes
        /// the signer's trust material, so verifiers can obtain it before the signer starts signing.</para><para>Default: 1.</para>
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse).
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-IAMWorkloadIdentityProviderOutboundSigner (CreateWorkloadIdentityProviderOutboundSigner)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse, NewIAMWorkloadIdentityProviderOutboundSignerCmdlet>(Select) ??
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
            var request = new Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerRequest();
            
            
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
        
        private Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "CreateWorkloadIdentityProviderOutboundSigner");
            try
            {
                return client.CreateWorkloadIdentityProviderOutboundSignerAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Func<Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderOutboundSignerResponse, NewIAMWorkloadIdentityProviderOutboundSignerCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
