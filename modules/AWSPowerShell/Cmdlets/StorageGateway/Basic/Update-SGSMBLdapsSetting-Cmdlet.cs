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
using Amazon.StorageGateway;
using Amazon.StorageGateway.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SG
{
    /// <summary>
    /// Sets the transport that an Amazon S3 file gateway uses to communicate with your Active
    /// Directory domain controllers, and optionally sets the certificate authority (CA) certificates
    /// that the gateway trusts for LDAPS. With <c>LDAPS</c>, the gateway sends LDAP traffic
    /// to the domain controller over TCP port 636 and no longer needs port 389. It checks
    /// that each domain controller's certificate chains to a CA certificate in the bundle
    /// and contains the domain controller's fully qualified domain name (FQDN). It doesn't
    /// check whether a certificate has been revoked. To stop trusting a CA, replace the bundle
    /// with one that doesn't contain it. This action is only supported for Amazon S3 file
    /// gateways.
    /// 
    ///  
    /// <para>
    /// You can call this operation before or after the gateway joins the domain. If your
    /// network blocks port 389, set <c>LDAPS</c> before you join the gateway to the domain.
    /// A join over LDAP needs port 389. Applying a change doesn't require you to join the
    /// gateway to the domain again.
    /// </para><para>
    /// On a joined gateway, setting <c>LDAPS</c> or switching from <c>LDAPS</c> to <c>LDAP</c>
    /// briefly restarts the gateway service that looks up Active Directory users and groups.
    /// Existing SMB connections stay open.
    /// </para><para><c>UpdateSMBLdapsSettings</c> doesn't test the connection to your domain controllers.
    /// If the bundle doesn't contain the CA that issued their certificates, the call succeeds,
    /// but the gateway can't look up Active Directory users and groups over LDAPS, and a
    /// later <c>JoinDomain</c> fails.
    /// </para><para>
    /// The CA certificate bundle is replace-only. If you specify <c>LdapsCaCertificateBundle</c>,
    /// it replaces the bundle that the gateway stores. If you omit it, the gateway keeps
    /// the stored bundle. Switching the transport to <c>LDAP</c> keeps the stored bundle,
    /// so you can switch back to <c>LDAPS</c> later without supplying it again. The gateway
    /// reuses the stored bundle as it is and doesn't check whether its certificates have
    /// expired. To rotate CA certificates, first specify a bundle that contains both the
    /// old and the new CA certificates. After all your domain controllers use certificates
    /// from the new CA, specify a bundle that contains only the new CA certificates.
    /// </para><note><para>
    /// Supply the certificates of the root CA and of every intermediate CA that issued your
    /// domain controllers' certificates, not a domain controller's own certificate. If a
    /// domain controller uses a self-signed certificate, supply that certificate. If your
    /// domain controller certificates were issued by AWS Private CA, use the <c>Certificate</c>
    /// value and, if it is present, the <c>CertificateChain</c> value that the <c>GetCertificateAuthorityCertificate</c>
    /// operation returns. Don't use a domain controller certificate that <c>GetCertificate</c>
    /// returns. LDAPS stops working when that certificate is renewed.
    /// </para></note><para>
    /// This operation can return the following <c>errorCode</c> values in a <a>StorageGatewayError</a>:
    /// </para><ul><li><para><c>LdapsCertificateInvalid</c>: The bundle isn't in PEM format, contains no certificate
    /// or more than 10 certificates, contains a certificate that can't be parsed, or contains
    /// a private key or another block that isn't a certificate. Nothing is changed.
    /// </para></li><li><para><c>LdapsCertificateExpired</c>: At least one certificate in the bundle has expired.
    /// Nothing is changed.
    /// </para></li><li><para><c>LdapsCertificateNotFound</c>: You specified <c>LDAPS</c>, but the request has
    /// no bundle and the gateway has none stored. Nothing is changed.
    /// </para></li><li><para><c>OutdatedGateway</c> or <c>NotSupported</c>: The gateway software version doesn't
    /// support LDAPS. Update the gateway software. Nothing is changed.
    /// </para></li></ul><para>
    /// If the call fails with an <c>InternalServerError</c>, the change might be partly applied.
    /// Call <c>UpdateSMBLdapsSettings</c> again with the same parameters.
    /// </para><note><para>
    /// For information about the network ports that LDAPS requires, see <a href="https://docs.aws.amazon.com/filegateway/latest/files3/smb-ldaps.html">Use
    /// LDAPS with Active Directory</a> in the <i>Amazon S3 File Gateway User Guide</i>.
    /// </para></note>
    /// </summary>
    [Cmdlet("Update", "SGSMBLdapsSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Storage Gateway UpdateSMBLdapsSettings API operation.", Operation = new[] {"UpdateSMBLdapsSettings"}, SelectReturnType = typeof(Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse))]
    [AWSCmdletOutput("System.String or Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateSGSMBLdapsSettingCmdlet : AmazonStorageGatewayClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter GatewayARN
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the gateway. Use the <a>ListGateways</a> operation
        /// to return a list of gateways for your account and Amazon Web Services Region.</para>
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
        public System.String GatewayARN { get; set; }
        #endregion
        
        #region Parameter LdapsCaCertificateBundle
        /// <summary>
        /// <para>
        /// <para>The CA certificates that the gateway trusts when it connects to your domain controllers
        /// over LDAPS. If you omit this parameter, the gateway keeps the bundle that it stores.
        /// Specify 1 to 10 X.509 certificates in one string of up to 32,768 characters, each
        /// as its own PEM certificate block starting on a new line. If the certificate bundle
        /// has more than 10 certificates, the request fails with <c>LdapsCertificateInvalid</c>.</para><para>If you specify this parameter, it replaces the stored bundle. If you specify it with
        /// <c>LDAP</c>, the gateway validates and stores it for a later switch to <c>LDAPS</c>.
        /// You can't delete a stored bundle. The gateway ignores it while the transport is <c>LDAP</c>.</para><para>Specify CA certificates, not a domain controller's own certificate, unless the domain
        /// controller uses a self-signed certificate. Don't include a private key.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String LdapsCaCertificateBundle { get; set; }
        #endregion
        
        #region Parameter Transport
        /// <summary>
        /// <para>
        /// <para>The transport that the gateway uses to communicate with your Active Directory domain
        /// controllers. This parameter has no default, so specify it in every call, including
        /// a call that only replaces the bundle.</para><para>Valid values:</para><ul><li><para><c>LDAP</c>: The gateway uses LDAP on TCP and UDP port 389.</para></li><li><para><c>LDAPS</c>: The gateway uses LDAP over TLS on TCP port 636 and validates the domain
        /// controller certificate against the CA certificates in the stored bundle and the domain
        /// controller's FQDN. A bundle must be included in the request or already stored on the
        /// gateway.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.StorageGateway.LdapTransport")]
        public Amazon.StorageGateway.LdapTransport Transport { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'GatewayARN'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse).
        /// Specifying the name of a property of type Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "GatewayARN";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.GatewayARN), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SGSMBLdapsSetting (UpdateSMBLdapsSettings)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse, UpdateSGSMBLdapsSettingCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.GatewayARN = this.GatewayARN;
            #if MODULAR
            if (this.GatewayARN == null && ParameterWasBound(nameof(this.GatewayARN)))
            {
                WriteWarning("You are passing $null as a value for parameter GatewayARN which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.LdapsCaCertificateBundle = this.LdapsCaCertificateBundle;
            context.Transport = this.Transport;
            #if MODULAR
            if (this.Transport == null && ParameterWasBound(nameof(this.Transport)))
            {
                WriteWarning("You are passing $null as a value for parameter Transport which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsRequest();
            
            if (cmdletContext.GatewayARN != null)
            {
                request.GatewayARN = cmdletContext.GatewayARN;
            }
            if (cmdletContext.LdapsCaCertificateBundle != null)
            {
                request.LdapsCaCertificateBundle = cmdletContext.LdapsCaCertificateBundle;
            }
            if (cmdletContext.Transport != null)
            {
                request.Transport = cmdletContext.Transport;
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
        
        private Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse CallAWSServiceOperation(IAmazonStorageGateway client, Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Storage Gateway", "UpdateSMBLdapsSettings");
            try
            {
                return client.UpdateSMBLdapsSettingsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String GatewayARN { get; set; }
            public System.String LdapsCaCertificateBundle { get; set; }
            public Amazon.StorageGateway.LdapTransport Transport { get; set; }
            public System.Func<Amazon.StorageGateway.Model.UpdateSMBLdapsSettingsResponse, UpdateSGSMBLdapsSettingCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.GatewayARN;
        }
        
    }
}
