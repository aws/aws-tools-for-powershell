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
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SES2
{
    /// <summary>
    /// Returns a DNS setup URL that you open at the DNS provider of a domain identity to
    /// review and approve the DNS records that Amazon SES recommends. Amazon SES doesn't
    /// write any DNS records itself. Your DNS provider publishes them only after you approve
    /// them there.
    /// 
    ///  
    /// <para>
    /// To choose which record sets to request, supply the matching block in the request.
    /// You can request the following record sets:
    /// </para><ul><li><para><c>Dkim</c> – Easy DKIM.
    /// </para></li><li><para><c>MailFrom</c> – A custom MAIL FROM domain.
    /// </para></li><li><para><c>Dmarc</c> – Domain-based Message Authentication, Reporting, and Conformance (DMARC).
    /// </para></li><li><para><c>Tracking</c> – Open and click tracking.
    /// </para></li><li><para><c>Bimi</c> – Brand Indicators for Message Identification (BIMI).
    /// </para></li></ul><para>
    /// You must supply at least one of these blocks. If you don't, the request returns a
    /// <c>BadRequestException</c>.
    /// </para><para>
    /// For each record set that you request, the <c>SetupRecords</c> field in the response
    /// reports whether that set was <c>INCLUDED</c> in the URL or <c>SKIPPED</c>. When a
    /// set is skipped, the field also reports the reason.
    /// </para><para>
    /// Amazon SES skips a record set for one of the following reasons:
    /// </para><ul><li><para>
    /// The records already exist, and Amazon SES keeps them.
    /// </para></li><li><para>
    /// The records would conflict with records that Amazon SES manages, or Amazon SES can't
    /// resolve the DNS name.
    /// </para></li><li><para>
    /// The identity has nothing to publish for the set.
    /// </para></li><li><para>
    /// The identity doesn't use Easy DKIM for signing.
    /// </para></li></ul><para>
    /// The response includes <c>SetupUrl</c> only when at least one requested record set
    /// is <c>INCLUDED</c>. When no record set is included, the response omits <c>SetupUrl</c>
    /// and reports the outcome for each requested set. For manual setup, get the DKIM tokens
    /// and MAIL FROM domain from <c>GetEmailIdentity</c>.
    /// </para><para>
    /// The <c>EmailIdentity</c> that you specify must be a domain identity in your account.
    /// If you specify an email address identity, the request returns a <c>BadRequestException</c>.
    /// If the domain identity doesn't exist in your account, the request returns a <c>NotFoundException</c>.
    /// </para><para>
    /// If the domain's DNS provider doesn't support automatic setup, the request returns
    /// a <c>DnsSetupNotSupportedException</c>.
    /// </para>
    /// </summary>
    [Cmdlet("New", "SES2DnsSetupUrl", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse")]
    [AWSCmdlet("Calls the Amazon Simple Email Service CreateDnsSetupUrl API operation.", Operation = new[] {"CreateDnsSetupUrl"}, SelectReturnType = typeof(Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse))]
    [AWSCmdletOutput("Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse",
        "This cmdlet returns an Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse object containing multiple properties."
    )]
    public partial class NewSES2DnsSetupUrlCmdlet : AmazonSimpleEmailServiceV2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Bimi_CertificateUrl
        /// <summary>
        /// <para>
        /// <para>The HTTPS URL of the Verified Mark Certificate (VMC) to reference in the BIMI record.
        /// This value is optional.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Bimi_CertificateUrl { get; set; }
        #endregion
        
        #region Parameter Dkim
        /// <summary>
        /// <para>
        /// <para>Include this block to request the Easy DKIM CNAME records for the identity.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.SimpleEmailV2.Model.DnsSetupDkim Dkim { get; set; }
        #endregion
        
        #region Parameter Dmarc
        /// <summary>
        /// <para>
        /// <para>Include this block to request a Domain-based Message Authentication, Reporting, and
        /// Conformance (DMARC) record for the identity. Amazon SES leaves this record out when
        /// a DMARC record already exists at the identity, or at a parent domain whose DMARC policy
        /// a receiver would apply.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.SimpleEmailV2.Model.DnsSetupDmarc Dmarc { get; set; }
        #endregion
        
        #region Parameter EmailIdentity
        /// <summary>
        /// <para>
        /// <para>The domain identity that the DNS records apply to. This must be a domain identity
        /// in your account.</para>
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
        public System.String EmailIdentity { get; set; }
        #endregion
        
        #region Parameter Bimi_LogoUrl
        /// <summary>
        /// <para>
        /// <para>The HTTPS URL of the brand logo to reference in the BIMI record. This value is required
        /// when you request a BIMI record.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Bimi_LogoUrl { get; set; }
        #endregion
        
        #region Parameter MailFrom
        /// <summary>
        /// <para>
        /// <para>Include this block to request the MX and Sender Policy Framework (SPF) records for
        /// the identity's custom MAIL FROM domain.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.SimpleEmailV2.Model.DnsSetupMailFrom MailFrom { get; set; }
        #endregion
        
        #region Parameter Tracking_SubdomainPrefix
        /// <summary>
        /// <para>
        /// <para>The subdomain where the open and click tracking record is published, below the domain
        /// identity.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Tracking_SubdomainPrefix { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse).
        /// Specifying the name of a property of type Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EmailIdentity), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SES2DnsSetupUrl (CreateDnsSetupUrl)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse, NewSES2DnsSetupUrlCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Bimi_CertificateUrl = this.Bimi_CertificateUrl;
            context.Bimi_LogoUrl = this.Bimi_LogoUrl;
            context.Dkim = this.Dkim;
            context.Dmarc = this.Dmarc;
            context.EmailIdentity = this.EmailIdentity;
            #if MODULAR
            if (this.EmailIdentity == null && ParameterWasBound(nameof(this.EmailIdentity)))
            {
                WriteWarning("You are passing $null as a value for parameter EmailIdentity which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MailFrom = this.MailFrom;
            context.Tracking_SubdomainPrefix = this.Tracking_SubdomainPrefix;
            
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
            var request = new Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlRequest();
            
            
             // populate Bimi
            var requestBimiIsNull = true;
            request.Bimi = new Amazon.SimpleEmailV2.Model.DnsSetupBimi();
            System.String requestBimi_bimi_CertificateUrl = null;
            if (cmdletContext.Bimi_CertificateUrl != null)
            {
                requestBimi_bimi_CertificateUrl = cmdletContext.Bimi_CertificateUrl;
            }
            if (requestBimi_bimi_CertificateUrl != null)
            {
                request.Bimi.CertificateUrl = requestBimi_bimi_CertificateUrl;
                requestBimiIsNull = false;
            }
            System.String requestBimi_bimi_LogoUrl = null;
            if (cmdletContext.Bimi_LogoUrl != null)
            {
                requestBimi_bimi_LogoUrl = cmdletContext.Bimi_LogoUrl;
            }
            if (requestBimi_bimi_LogoUrl != null)
            {
                request.Bimi.LogoUrl = requestBimi_bimi_LogoUrl;
                requestBimiIsNull = false;
            }
             // determine if request.Bimi should be set to null
            if (requestBimiIsNull)
            {
                request.Bimi = null;
            }
            if (cmdletContext.Dkim != null)
            {
                request.Dkim = cmdletContext.Dkim;
            }
            if (cmdletContext.Dmarc != null)
            {
                request.Dmarc = cmdletContext.Dmarc;
            }
            if (cmdletContext.EmailIdentity != null)
            {
                request.EmailIdentity = cmdletContext.EmailIdentity;
            }
            if (cmdletContext.MailFrom != null)
            {
                request.MailFrom = cmdletContext.MailFrom;
            }
            
             // populate Tracking
            var requestTrackingIsNull = true;
            request.Tracking = new Amazon.SimpleEmailV2.Model.DnsSetupTracking();
            System.String requestTracking_tracking_SubdomainPrefix = null;
            if (cmdletContext.Tracking_SubdomainPrefix != null)
            {
                requestTracking_tracking_SubdomainPrefix = cmdletContext.Tracking_SubdomainPrefix;
            }
            if (requestTracking_tracking_SubdomainPrefix != null)
            {
                request.Tracking.SubdomainPrefix = requestTracking_tracking_SubdomainPrefix;
                requestTrackingIsNull = false;
            }
             // determine if request.Tracking should be set to null
            if (requestTrackingIsNull)
            {
                request.Tracking = null;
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
        
        private Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse CallAWSServiceOperation(IAmazonSimpleEmailServiceV2 client, Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Simple Email Service", "CreateDnsSetupUrl");
            try
            {
                return client.CreateDnsSetupUrlAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Bimi_CertificateUrl { get; set; }
            public System.String Bimi_LogoUrl { get; set; }
            public Amazon.SimpleEmailV2.Model.DnsSetupDkim Dkim { get; set; }
            public Amazon.SimpleEmailV2.Model.DnsSetupDmarc Dmarc { get; set; }
            public System.String EmailIdentity { get; set; }
            public Amazon.SimpleEmailV2.Model.DnsSetupMailFrom MailFrom { get; set; }
            public System.String Tracking_SubdomainPrefix { get; set; }
            public System.Func<Amazon.SimpleEmailV2.Model.CreateDnsSetupUrlResponse, NewSES2DnsSetupUrlCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
