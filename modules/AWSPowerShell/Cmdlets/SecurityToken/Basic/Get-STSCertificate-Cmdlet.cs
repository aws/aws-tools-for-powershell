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
using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.STS
{
    /// <summary>
    /// Returns an X.509 SPIFFE Verifiable Identity Document (X509-SVID) for the workload
    /// identity of the calling session. Your workload can use the certificate to prove its
    /// identity to peers, for example in mutual TLS (mTLS). The X.509 signer of the workload
    /// identity provider that issued the workload identity of the session signs the certificate
    /// in the Amazon Web Services Region that you send the request to.
    /// 
    ///  
    /// <para>
    /// You can call <c>GetCertificate</c> only with temporary credentials for a role session
    /// that has a workload identity, and the workload identity provider must use the SPIFFE
    /// naming scheme. You can't call it with long-term IAM user credentials or with federated
    /// user credentials from <a>GetFederationToken</a>. Amazon Web Services STS denies the
    /// request if the calling session doesn't have a workload identity. Amazon Web Services
    /// STS also denies the request if the workload identity template or provider of the session
    /// no longer exists.
    /// </para><para>
    /// Amazon Web Services STS takes the identity in the certificate from the calling session,
    /// not from the request. Amazon Web Services STS uses only the public key from the certificate
    /// signing request (CSR) that you provide. The certificate chain in the response can
    /// include the root certificate authority (CA) certificate, so don't use it as a source
    /// of trust anchors. To verify certificates that Amazon Web Services STS issues, get
    /// trust anchors only from <a>GetTrustBundles</a>.
    /// </para><para>
    /// To call <c>GetCertificate</c>, you must have permission for the <c>sts:GetCertificate</c>
    /// action. Because Amazon Web Services STS issues the certificate on your behalf, you
    /// must also have permission for the <c>acm-pca:IssueCertificate</c> and <c>acm-pca:GetCertificate</c>
    /// actions on the certificate authority (CA) that the signer of the workload identity
    /// provider uses.
    /// </para><para>
    /// Amazon Web Services STS returns some errors from Amazon Web Services Private CA to
    /// you. If Amazon Web Services Private CA denies the request, the request fails with
    /// an access denied error. Check your permissions on the CA. If the account that owns
    /// the CA has exceeded its Amazon Web Services Private CA quota for issuing certificates,
    /// the request fails with a throttling error. Check the quotas for Amazon Web Services
    /// Private CA in that account.
    /// </para><note><para>
    /// The <c>GetCertificate</c> API is not available on the STS global endpoint. Send requests
    /// to an STS endpoint in an Amazon Web Services Region.
    /// </para></note>
    /// </summary>
    [Cmdlet("Get", "STSCertificate")]
    [OutputType("Amazon.SecurityToken.Model.GetCertificateResponse")]
    [AWSCmdlet("Calls the AWS Security Token Service GetCertificate API operation.", Operation = new[] {"GetCertificate"}, SelectReturnType = typeof(Amazon.SecurityToken.Model.GetCertificateResponse))]
    [AWSCmdletOutput("Amazon.SecurityToken.Model.GetCertificateResponse",
        "This cmdlet returns an Amazon.SecurityToken.Model.GetCertificateResponse object containing multiple properties."
    )]
    public partial class GetSTSCertificateCmdlet : AmazonSecurityTokenServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CertificateSigningRequest
        /// <summary>
        /// <para>
        /// <para>A PEM-encoded PKCS #10 certificate signing request (CSR) that contains the public
        /// key for the certificate. The CSR must be signed with the matching private key.</para><para>Amazon Web Services STS uses only the public key from the CSR. Amazon Web Services
        /// STS ignores the subject, subject alternative names (SANs), and requested extensions
        /// in the CSR. The signing algorithm of the certificate is set by the signer of the workload
        /// identity provider, not by the CSR.</para><para>The CSR can be up to 32,768 characters long. If the CSR is blank, can't be parsed,
        /// has a signature that doesn't verify, or uses a key type or key size that the signer
        /// doesn't support, the request fails with <c>MalformedCertificateSigningRequestException</c>.</para>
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
        public System.String CertificateSigningRequest { get; set; }
        #endregion
        
        #region Parameter MaxDurationSecond
        /// <summary>
        /// <para>
        /// <para>The time, in seconds, that the certificate is valid. The value can range from 3,600
        /// seconds (1 hour) to 43,200 seconds (12 hours). If you don't specify a value, the certificate
        /// is valid for 43,200 seconds (12 hours).</para><para>The expiration of the calling session doesn't limit this value. The certificate can
        /// remain valid after the session that requested it expires. This differs from <c>GetWebIdentityToken</c>,
        /// which rejects a token duration that ends after the calling session expires.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxDurationSeconds")]
        public System.Int32? MaxDurationSecond { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityToken.Model.GetCertificateResponse).
        /// Specifying the name of a property of type Amazon.SecurityToken.Model.GetCertificateResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityToken.Model.GetCertificateResponse, GetSTSCertificateCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CertificateSigningRequest = this.CertificateSigningRequest;
            #if MODULAR
            if (this.CertificateSigningRequest == null && ParameterWasBound(nameof(this.CertificateSigningRequest)))
            {
                WriteWarning("You are passing $null as a value for parameter CertificateSigningRequest which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MaxDurationSecond = this.MaxDurationSecond;
            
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
            var request = new Amazon.SecurityToken.Model.GetCertificateRequest();
            
            if (cmdletContext.CertificateSigningRequest != null)
            {
                request.CertificateSigningRequest = cmdletContext.CertificateSigningRequest;
            }
            if (cmdletContext.MaxDurationSecond != null)
            {
                request.MaxDurationSeconds = cmdletContext.MaxDurationSecond.Value;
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
        
        private Amazon.SecurityToken.Model.GetCertificateResponse CallAWSServiceOperation(IAmazonSecurityTokenService client, Amazon.SecurityToken.Model.GetCertificateRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Security Token Service", "GetCertificate");
            try
            {
                return client.GetCertificateAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CertificateSigningRequest { get; set; }
            public System.Int32? MaxDurationSecond { get; set; }
            public System.Func<Amazon.SecurityToken.Model.GetCertificateResponse, GetSTSCertificateCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
