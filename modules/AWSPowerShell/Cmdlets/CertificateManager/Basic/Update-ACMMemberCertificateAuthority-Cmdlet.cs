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
using Amazon.CertificateManager;
using Amazon.CertificateManager.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ACM
{
    /// <summary>
    /// Updates the status or the revocation configuration of a private certificate authority
    /// (CA) in a member account of the caller's organization. AWS Private Certificate Authority
    /// (AWS Private CA) applies the rules of its UpdateCertificateAuthority operation, including
    /// which status changes and revocation settings it accepts. For details, see UpdateCertificateAuthority
    /// in the AWS Private CA API Reference. A parameter you omit is not sent to AWS Private
    /// CA, so that setting is unchanged. AWS Private CA writes CRLs to the Amazon S3 bucket
    /// named by S3BucketName in its own CrlConfiguration, which you set with AWS Private
    /// CA in the member account. The caller must be the organization's management account
    /// or its delegated administrator. The operation acts in the member account and Region
    /// that the certificate authority ARN names. It returns AccessDeniedException in these
    /// cases, and, except where noted, the message names the unmet condition: - The caller's
    /// account is not in an organization, or the organization is not active in AWS Certificate
    /// Manager. - The caller is neither the management account nor the delegated administrator.
    /// - The certificate authority is in the caller's own account. Call the AWS Private CA
    /// operation in that account instead. - The organization has no certificate inventory
    /// configuration. - Certificate actions for organizations are turned off. Certificate
    /// actions are the operations that act on certificates and certificate authorities in
    /// member accounts. Turn them on with LifecycleManagement in PutInventoryConfiguration.
    /// - The certificate authority's Region is outside the RegionalScope of the configuration.
    /// - The certificate authority's account is not an active member of the organization,
    /// or is outside the AccountScope of the configuration. - The Regions enabled for the
    /// certificate authority's account are not recorded yet. - AWS Certificate Manager is
    /// not authorized to act in the certificate authority's account, because the account
    /// is not in the organization or access setup there has not finished. If member operations
    /// are not available in the Region you call, the operation returns AccessDeniedException
    /// with the message Unauthorized, before any of the checks above. An ARN that is malformed,
    /// does not name an AWS Private CA certificate authority, is in another partition, or
    /// names an unknown Region also returns AccessDeniedException with the message Unauthorized.
    /// A call outside the organization's home Region returns ResourceNotFoundException, and
    /// the message names the home Region. A certificate authority ARN whose Region is not
    /// enabled for its account, or where AWS Private CA is not available, returns ValidationException.
    /// A certificate authority ARN that is too long for the operation to act on, even within
    /// the length limit of CertificateAuthorityArn, also returns ValidationException. Errors
    /// that AWS Private CA returns in the member account are returned as these errors: -
    /// ResourceNotFoundException: AWS Private CA did not find the certificate authority.
    /// - ConflictException: AWS Private CA reports a conflict, such as a certificate authority
    /// state that does not allow the change. - ValidationException: AWS Private CA rejects
    /// the request, or reports that a quota is reached. - ThrottlingException: AWS Private
    /// CA throttles the call. Any other error returns InternalServerException.
    /// </summary>
    [Cmdlet("Update", "ACMMemberCertificateAuthority", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Certificate Manager UpdateMemberCertificateAuthority API operation.", Operation = new[] {"UpdateMemberCertificateAuthority"}, SelectReturnType = typeof(Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse))]
    [AWSCmdletOutput("None or Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateACMMemberCertificateAuthorityCmdlet : AmazonCertificateManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CertificateAuthorityArn
        /// <summary>
        /// <para>
        /// The ARN of the certificate authority
        /// to update.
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
        public System.String CertificateAuthorityArn { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_CrlType
        /// <summary>
        /// <para>
        /// Whether the certificate authority publishes one
        /// complete CRL or partitioned CRLs.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.PrivateCaCrlType")]
        public Amazon.CertificateManager.PrivateCaCrlType RevocationConfiguration_CrlConfiguration_CrlType { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_CustomCname
        /// <summary>
        /// <para>
        /// A DNS name that certificates name as the CRL
        /// distribution point in place of the Amazon S3 bucket's name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RevocationConfiguration_CrlConfiguration_CustomCname { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_CustomPath
        /// <summary>
        /// <para>
        /// The path of the CRL in the Amazon S3 bucket.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RevocationConfiguration_CrlConfiguration_CustomPath { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_Enabled
        /// <summary>
        /// <para>
        /// Whether the certificate authority publishes a
        /// CRL.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? RevocationConfiguration_CrlConfiguration_Enabled { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_OcspConfiguration_Enabled
        /// <summary>
        /// <para>
        /// Whether the certificate authority answers OCSP
        /// requests.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? RevocationConfiguration_OcspConfiguration_Enabled { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_ExpirationInDay
        /// <summary>
        /// <para>
        /// How many days a published CRL is valid,
        /// 1 to 5,000.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RevocationConfiguration_CrlConfiguration_ExpirationInDays")]
        public System.Int32? RevocationConfiguration_CrlConfiguration_ExpirationInDay { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_OcspConfiguration_OcspCustomCname
        /// <summary>
        /// <para>
        /// A DNS name that certificates name as the
        /// OCSP responder in place of the AWS Private CA endpoint.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RevocationConfiguration_OcspConfiguration_OcspCustomCname { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension
        /// <summary>
        /// <para>
        /// When true, certificates the certificate
        /// authority issues leave out the CRL distribution point extension.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension { get; set; }
        #endregion
        
        #region Parameter RevocationConfiguration_CrlConfiguration_S3ObjectAcl
        /// <summary>
        /// <para>
        /// Who can read the CRL object in the Amazon
        /// S3 bucket.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.PrivateCaS3ObjectAcl")]
        public Amazon.CertificateManager.PrivateCaS3ObjectAcl RevocationConfiguration_CrlConfiguration_S3ObjectAcl { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// The status to set. If you omit it, the status is
        /// unchanged. AWS Private Certificate Authority (AWS Private CA) decides which values
        /// it accepts; see UpdateCertificateAuthority in the AWS Private CA API Reference.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.PrivateCaCertificateAuthorityStatus")]
        public Amazon.CertificateManager.PrivateCaCertificateAuthorityStatus Status { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.CertificateAuthorityArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-ACMMemberCertificateAuthority (UpdateMemberCertificateAuthority)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse, UpdateACMMemberCertificateAuthorityCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CertificateAuthorityArn = this.CertificateAuthorityArn;
            #if MODULAR
            if (this.CertificateAuthorityArn == null && ParameterWasBound(nameof(this.CertificateAuthorityArn)))
            {
                WriteWarning("You are passing $null as a value for parameter CertificateAuthorityArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension = this.RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension;
            context.RevocationConfiguration_CrlConfiguration_CrlType = this.RevocationConfiguration_CrlConfiguration_CrlType;
            context.RevocationConfiguration_CrlConfiguration_CustomCname = this.RevocationConfiguration_CrlConfiguration_CustomCname;
            context.RevocationConfiguration_CrlConfiguration_CustomPath = this.RevocationConfiguration_CrlConfiguration_CustomPath;
            context.RevocationConfiguration_CrlConfiguration_Enabled = this.RevocationConfiguration_CrlConfiguration_Enabled;
            context.RevocationConfiguration_CrlConfiguration_ExpirationInDay = this.RevocationConfiguration_CrlConfiguration_ExpirationInDay;
            context.RevocationConfiguration_CrlConfiguration_S3ObjectAcl = this.RevocationConfiguration_CrlConfiguration_S3ObjectAcl;
            context.RevocationConfiguration_OcspConfiguration_Enabled = this.RevocationConfiguration_OcspConfiguration_Enabled;
            context.RevocationConfiguration_OcspConfiguration_OcspCustomCname = this.RevocationConfiguration_OcspConfiguration_OcspCustomCname;
            context.Status = this.Status;
            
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
            var request = new Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityRequest();
            
            if (cmdletContext.CertificateAuthorityArn != null)
            {
                request.CertificateAuthorityArn = cmdletContext.CertificateAuthorityArn;
            }
            
             // populate RevocationConfiguration
            var requestRevocationConfigurationIsNull = true;
            request.RevocationConfiguration = new Amazon.CertificateManager.Model.PrivateCaRevocationConfiguration();
            Amazon.CertificateManager.Model.PrivateCaOcspConfiguration requestRevocationConfiguration_revocationConfiguration_OcspConfiguration = null;
            
             // populate OcspConfiguration
            var requestRevocationConfiguration_revocationConfiguration_OcspConfigurationIsNull = true;
            requestRevocationConfiguration_revocationConfiguration_OcspConfiguration = new Amazon.CertificateManager.Model.PrivateCaOcspConfiguration();
            System.Boolean? requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_Enabled = null;
            if (cmdletContext.RevocationConfiguration_OcspConfiguration_Enabled != null)
            {
                requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_Enabled = cmdletContext.RevocationConfiguration_OcspConfiguration_Enabled.Value;
            }
            if (requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_Enabled != null)
            {
                requestRevocationConfiguration_revocationConfiguration_OcspConfiguration.Enabled = requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_Enabled.Value;
                requestRevocationConfiguration_revocationConfiguration_OcspConfigurationIsNull = false;
            }
            System.String requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_OcspCustomCname = null;
            if (cmdletContext.RevocationConfiguration_OcspConfiguration_OcspCustomCname != null)
            {
                requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_OcspCustomCname = cmdletContext.RevocationConfiguration_OcspConfiguration_OcspCustomCname;
            }
            if (requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_OcspCustomCname != null)
            {
                requestRevocationConfiguration_revocationConfiguration_OcspConfiguration.OcspCustomCname = requestRevocationConfiguration_revocationConfiguration_OcspConfiguration_revocationConfiguration_OcspConfiguration_OcspCustomCname;
                requestRevocationConfiguration_revocationConfiguration_OcspConfigurationIsNull = false;
            }
             // determine if requestRevocationConfiguration_revocationConfiguration_OcspConfiguration should be set to null
            if (requestRevocationConfiguration_revocationConfiguration_OcspConfigurationIsNull)
            {
                requestRevocationConfiguration_revocationConfiguration_OcspConfiguration = null;
            }
            if (requestRevocationConfiguration_revocationConfiguration_OcspConfiguration != null)
            {
                request.RevocationConfiguration.OcspConfiguration = requestRevocationConfiguration_revocationConfiguration_OcspConfiguration;
                requestRevocationConfigurationIsNull = false;
            }
            Amazon.CertificateManager.Model.PrivateCaCrlConfiguration requestRevocationConfiguration_revocationConfiguration_CrlConfiguration = null;
            
             // populate CrlConfiguration
            var requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = true;
            requestRevocationConfiguration_revocationConfiguration_CrlConfiguration = new Amazon.CertificateManager.Model.PrivateCaCrlConfiguration();
            Amazon.CertificateManager.PrivateCaCrlType requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlType = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_CrlType != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlType = cmdletContext.RevocationConfiguration_CrlConfiguration_CrlType;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlType != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.CrlType = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlType;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
            System.String requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomCname = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_CustomCname != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomCname = cmdletContext.RevocationConfiguration_CrlConfiguration_CustomCname;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomCname != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.CustomCname = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomCname;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
            System.String requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomPath = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_CustomPath != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomPath = cmdletContext.RevocationConfiguration_CrlConfiguration_CustomPath;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomPath != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.CustomPath = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CustomPath;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
            System.Boolean? requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_Enabled = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_Enabled != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_Enabled = cmdletContext.RevocationConfiguration_CrlConfiguration_Enabled.Value;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_Enabled != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.Enabled = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_Enabled.Value;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
            System.Int32? requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_ExpirationInDay = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_ExpirationInDay != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_ExpirationInDay = cmdletContext.RevocationConfiguration_CrlConfiguration_ExpirationInDay.Value;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_ExpirationInDay != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.ExpirationInDays = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_ExpirationInDay.Value;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
            Amazon.CertificateManager.PrivateCaS3ObjectAcl requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_S3ObjectAcl = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_S3ObjectAcl != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_S3ObjectAcl = cmdletContext.RevocationConfiguration_CrlConfiguration_S3ObjectAcl;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_S3ObjectAcl != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.S3ObjectAcl = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_S3ObjectAcl;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
            Amazon.CertificateManager.Model.PrivateCaCrlDistributionPointExtensionConfiguration requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration = null;
            
             // populate CrlDistributionPointExtensionConfiguration
            var requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfigurationIsNull = true;
            requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration = new Amazon.CertificateManager.Model.PrivateCaCrlDistributionPointExtensionConfiguration();
            System.Boolean? requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension = null;
            if (cmdletContext.RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension = cmdletContext.RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension.Value;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration.OmitExtension = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension.Value;
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfigurationIsNull = false;
            }
             // determine if requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration should be set to null
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfigurationIsNull)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration = null;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration != null)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration.CrlDistributionPointExtensionConfiguration = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration_revocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration;
                requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull = false;
            }
             // determine if requestRevocationConfiguration_revocationConfiguration_CrlConfiguration should be set to null
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfigurationIsNull)
            {
                requestRevocationConfiguration_revocationConfiguration_CrlConfiguration = null;
            }
            if (requestRevocationConfiguration_revocationConfiguration_CrlConfiguration != null)
            {
                request.RevocationConfiguration.CrlConfiguration = requestRevocationConfiguration_revocationConfiguration_CrlConfiguration;
                requestRevocationConfigurationIsNull = false;
            }
             // determine if request.RevocationConfiguration should be set to null
            if (requestRevocationConfigurationIsNull)
            {
                request.RevocationConfiguration = null;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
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
        
        private Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse CallAWSServiceOperation(IAmazonCertificateManager client, Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Certificate Manager", "UpdateMemberCertificateAuthority");
            try
            {
                return client.UpdateMemberCertificateAuthorityAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CertificateAuthorityArn { get; set; }
            public System.Boolean? RevocationConfiguration_CrlConfiguration_CrlDistributionPointExtensionConfiguration_OmitExtension { get; set; }
            public Amazon.CertificateManager.PrivateCaCrlType RevocationConfiguration_CrlConfiguration_CrlType { get; set; }
            public System.String RevocationConfiguration_CrlConfiguration_CustomCname { get; set; }
            public System.String RevocationConfiguration_CrlConfiguration_CustomPath { get; set; }
            public System.Boolean? RevocationConfiguration_CrlConfiguration_Enabled { get; set; }
            public System.Int32? RevocationConfiguration_CrlConfiguration_ExpirationInDay { get; set; }
            public Amazon.CertificateManager.PrivateCaS3ObjectAcl RevocationConfiguration_CrlConfiguration_S3ObjectAcl { get; set; }
            public System.Boolean? RevocationConfiguration_OcspConfiguration_Enabled { get; set; }
            public System.String RevocationConfiguration_OcspConfiguration_OcspCustomCname { get; set; }
            public Amazon.CertificateManager.PrivateCaCertificateAuthorityStatus Status { get; set; }
            public System.Func<Amazon.CertificateManager.Model.UpdateMemberCertificateAuthorityResponse, UpdateACMMemberCertificateAuthorityCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
