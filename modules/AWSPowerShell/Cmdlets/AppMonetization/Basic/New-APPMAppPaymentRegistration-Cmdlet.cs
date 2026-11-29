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
    /// Creates a hosted URL that an app owner uses to register payment and tax details.
    /// </summary>
    [Cmdlet("New", "APPMAppPaymentRegistration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse")]
    [AWSCmdlet("Calls the AWS App Monetization CreateAppPaymentRegistration API operation.", Operation = new[] {"CreateAppPaymentRegistration"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse object containing multiple properties."
    )]
    public partial class NewAPPMAppPaymentRegistrationCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app being registered for payment.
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
        
        #region Parameter BusinessType
        /// <summary>
        /// <para>
        /// Whether the seller is an individual or a
        /// registered business.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.BusinessType")]
        public Amazon.AppMonetization.BusinessType BusinessType { get; set; }
        #endregion
        
        #region Parameter DeveloperAddress_City
        /// <summary>
        /// <para>
        /// The city of the street address.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeveloperAddress_City { get; set; }
        #endregion
        
        #region Parameter DeveloperAddress_Country
        /// <summary>
        /// <para>
        /// The ISO 3166-1 alpha-2 country code.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeveloperAddress_Country { get; set; }
        #endregion
        
        #region Parameter DisplayName
        /// <summary>
        /// <para>
        /// Customer-facing name (doing-business-as) shown
        /// to buyers on invoices, distinct from legalName.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DisplayName { get; set; }
        #endregion
        
        #region Parameter Email
        /// <summary>
        /// <para>
        /// Your primary contact email for this registration,
        /// distinct from supportEmail (the address shown to customers). If you omit it, AWS App
        /// Monetization uses supportEmail.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Email { get; set; }
        #endregion
        
        #region Parameter InvoiceLogo
        /// <summary>
        /// <para>
        /// Logo printed on the seller's invoices: raw
        /// PNG or JPEG bytes, up to 100 KiB. The image type is detected from the bytes. Write-only:
        /// the logo is not returned by GetAppPaymentRegistration.
        /// </para>
        /// <para>The cmdlet will automatically convert the supplied parameter of type string, string[], System.IO.FileInfo or System.IO.Stream to byte[] before supplying it to the service.</para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Amazon.PowerShell.Common.MemoryStreamParameterConverter]
        public byte[] InvoiceLogo { get; set; }
        #endregion
        
        #region Parameter LegalName
        /// <summary>
        /// <para>
        /// Your registered legal name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String LegalName { get; set; }
        #endregion
        
        #region Parameter DeveloperAddress_PostalCode
        /// <summary>
        /// <para>
        /// The postal or ZIP code.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeveloperAddress_PostalCode { get; set; }
        #endregion
        
        #region Parameter RefreshUrl
        /// <summary>
        /// <para>
        /// The URL the seller's browser is redirected
        /// to if the hosted registration session expires.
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
        /// The URL the seller's browser is redirected to
        /// after completing hosted registration.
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
        
        #region Parameter DeveloperAddress_State
        /// <summary>
        /// <para>
        /// The state or province.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeveloperAddress_State { get; set; }
        #endregion
        
        #region Parameter DeveloperAddress_Street1
        /// <summary>
        /// <para>
        /// The first line of the street address.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeveloperAddress_Street1 { get; set; }
        #endregion
        
        #region Parameter DeveloperAddress_Street2
        /// <summary>
        /// <para>
        /// The second line of the street address.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeveloperAddress_Street2 { get; set; }
        #endregion
        
        #region Parameter SupportEmail
        /// <summary>
        /// <para>
        /// Your support email address, displayed in
        /// the invoice footer.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SupportEmail { get; set; }
        #endregion
        
        #region Parameter SupportPhone
        /// <summary>
        /// <para>
        /// Customer-facing support phone number shown
        /// to buyers on invoices.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SupportPhone { get; set; }
        #endregion
        
        #region Parameter TaxRegistrationNumber
        /// <summary>
        /// <para>
        /// Your tax registration number (for
        /// example, VAT, GST, or EIN).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TaxRegistrationNumber { get; set; }
        #endregion
        
        #region Parameter TaxRegistration
        /// <summary>
        /// <para>
        /// The jurisdictions where the seller is
        /// registered to collect tax.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TaxRegistrations")]
        public Amazon.AppMonetization.Model.TaxRegistration[] TaxRegistration { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// A unique, case-sensitive identifier to ensure
        /// that the operation completes no more than one time.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AppId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-APPMAppPaymentRegistration (CreateAppPaymentRegistration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse, NewAPPMAppPaymentRegistrationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppId = this.AppId;
            #if MODULAR
            if (this.AppId == null && ParameterWasBound(nameof(this.AppId)))
            {
                WriteWarning("You are passing $null as a value for parameter AppId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.BusinessType = this.BusinessType;
            context.ClientToken = this.ClientToken;
            context.DeveloperAddress_City = this.DeveloperAddress_City;
            context.DeveloperAddress_Country = this.DeveloperAddress_Country;
            context.DeveloperAddress_PostalCode = this.DeveloperAddress_PostalCode;
            context.DeveloperAddress_State = this.DeveloperAddress_State;
            context.DeveloperAddress_Street1 = this.DeveloperAddress_Street1;
            context.DeveloperAddress_Street2 = this.DeveloperAddress_Street2;
            context.DisplayName = this.DisplayName;
            context.Email = this.Email;
            context.InvoiceLogo = this.InvoiceLogo;
            context.LegalName = this.LegalName;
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
            context.SupportEmail = this.SupportEmail;
            context.SupportPhone = this.SupportPhone;
            context.TaxRegistrationNumber = this.TaxRegistrationNumber;
            if (this.TaxRegistration != null)
            {
                context.TaxRegistration = new List<Amazon.AppMonetization.Model.TaxRegistration>(this.TaxRegistration);
            }
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            System.IO.MemoryStream _InvoiceLogoStream = null;
            
            try
            {
                var cmdletContext = context as CmdletContext;
                // create request
                var request = new Amazon.AppMonetization.Model.CreateAppPaymentRegistrationRequest();
                
                if (cmdletContext.AppId != null)
                {
                    request.AppId = cmdletContext.AppId;
                }
                if (cmdletContext.BusinessType != null)
                {
                    request.BusinessType = cmdletContext.BusinessType;
                }
                if (cmdletContext.ClientToken != null)
                {
                    request.ClientToken = cmdletContext.ClientToken;
                }
                
                 // populate DeveloperAddress
                var requestDeveloperAddressIsNull = true;
                request.DeveloperAddress = new Amazon.AppMonetization.Model.DeveloperAddress();
                System.String requestDeveloperAddress_developerAddress_City = null;
                if (cmdletContext.DeveloperAddress_City != null)
                {
                    requestDeveloperAddress_developerAddress_City = cmdletContext.DeveloperAddress_City;
                }
                if (requestDeveloperAddress_developerAddress_City != null)
                {
                    request.DeveloperAddress.City = requestDeveloperAddress_developerAddress_City;
                    requestDeveloperAddressIsNull = false;
                }
                System.String requestDeveloperAddress_developerAddress_Country = null;
                if (cmdletContext.DeveloperAddress_Country != null)
                {
                    requestDeveloperAddress_developerAddress_Country = cmdletContext.DeveloperAddress_Country;
                }
                if (requestDeveloperAddress_developerAddress_Country != null)
                {
                    request.DeveloperAddress.Country = requestDeveloperAddress_developerAddress_Country;
                    requestDeveloperAddressIsNull = false;
                }
                System.String requestDeveloperAddress_developerAddress_PostalCode = null;
                if (cmdletContext.DeveloperAddress_PostalCode != null)
                {
                    requestDeveloperAddress_developerAddress_PostalCode = cmdletContext.DeveloperAddress_PostalCode;
                }
                if (requestDeveloperAddress_developerAddress_PostalCode != null)
                {
                    request.DeveloperAddress.PostalCode = requestDeveloperAddress_developerAddress_PostalCode;
                    requestDeveloperAddressIsNull = false;
                }
                System.String requestDeveloperAddress_developerAddress_State = null;
                if (cmdletContext.DeveloperAddress_State != null)
                {
                    requestDeveloperAddress_developerAddress_State = cmdletContext.DeveloperAddress_State;
                }
                if (requestDeveloperAddress_developerAddress_State != null)
                {
                    request.DeveloperAddress.State = requestDeveloperAddress_developerAddress_State;
                    requestDeveloperAddressIsNull = false;
                }
                System.String requestDeveloperAddress_developerAddress_Street1 = null;
                if (cmdletContext.DeveloperAddress_Street1 != null)
                {
                    requestDeveloperAddress_developerAddress_Street1 = cmdletContext.DeveloperAddress_Street1;
                }
                if (requestDeveloperAddress_developerAddress_Street1 != null)
                {
                    request.DeveloperAddress.Street1 = requestDeveloperAddress_developerAddress_Street1;
                    requestDeveloperAddressIsNull = false;
                }
                System.String requestDeveloperAddress_developerAddress_Street2 = null;
                if (cmdletContext.DeveloperAddress_Street2 != null)
                {
                    requestDeveloperAddress_developerAddress_Street2 = cmdletContext.DeveloperAddress_Street2;
                }
                if (requestDeveloperAddress_developerAddress_Street2 != null)
                {
                    request.DeveloperAddress.Street2 = requestDeveloperAddress_developerAddress_Street2;
                    requestDeveloperAddressIsNull = false;
                }
                 // determine if request.DeveloperAddress should be set to null
                if (requestDeveloperAddressIsNull)
                {
                    request.DeveloperAddress = null;
                }
                if (cmdletContext.DisplayName != null)
                {
                    request.DisplayName = cmdletContext.DisplayName;
                }
                if (cmdletContext.Email != null)
                {
                    request.Email = cmdletContext.Email;
                }
                if (cmdletContext.InvoiceLogo != null)
                {
                    _InvoiceLogoStream = new System.IO.MemoryStream(cmdletContext.InvoiceLogo);
                    request.InvoiceLogo = _InvoiceLogoStream;
                }
                if (cmdletContext.LegalName != null)
                {
                    request.LegalName = cmdletContext.LegalName;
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
                if (cmdletContext.SupportEmail != null)
                {
                    request.SupportEmail = cmdletContext.SupportEmail;
                }
                if (cmdletContext.SupportPhone != null)
                {
                    request.SupportPhone = cmdletContext.SupportPhone;
                }
                if (cmdletContext.TaxRegistrationNumber != null)
                {
                    request.TaxRegistrationNumber = cmdletContext.TaxRegistrationNumber;
                }
                if (cmdletContext.TaxRegistration != null)
                {
                    request.TaxRegistrations = cmdletContext.TaxRegistration;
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
            finally
            {
                if( _InvoiceLogoStream != null)
                {
                    _InvoiceLogoStream.Dispose();
                }
            }
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.CreateAppPaymentRegistrationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "CreateAppPaymentRegistration");
            try
            {
                return client.CreateAppPaymentRegistrationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.AppMonetization.BusinessType BusinessType { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DeveloperAddress_City { get; set; }
            public System.String DeveloperAddress_Country { get; set; }
            public System.String DeveloperAddress_PostalCode { get; set; }
            public System.String DeveloperAddress_State { get; set; }
            public System.String DeveloperAddress_Street1 { get; set; }
            public System.String DeveloperAddress_Street2 { get; set; }
            public System.String DisplayName { get; set; }
            public System.String Email { get; set; }
            public byte[] InvoiceLogo { get; set; }
            public System.String LegalName { get; set; }
            public System.String RefreshUrl { get; set; }
            public System.String ReturnUrl { get; set; }
            public Amazon.AppMonetization.RequestScope Scope { get; set; }
            public System.String SupportEmail { get; set; }
            public System.String SupportPhone { get; set; }
            public System.String TaxRegistrationNumber { get; set; }
            public List<Amazon.AppMonetization.Model.TaxRegistration> TaxRegistration { get; set; }
            public System.Func<Amazon.AppMonetization.Model.CreateAppPaymentRegistrationResponse, NewAPPMAppPaymentRegistrationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
