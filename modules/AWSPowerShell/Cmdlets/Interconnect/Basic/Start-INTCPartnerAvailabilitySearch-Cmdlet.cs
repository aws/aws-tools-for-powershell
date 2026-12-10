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
using Amazon.Interconnect;
using Amazon.Interconnect.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.INTC
{
    /// <summary>
    /// Starts a search for Last Mile partners that can provide connectivity at the specified
    /// address.
    /// 
    ///  
    /// <para>
    /// The search runs in the background. Use <a>GetPartnerAvailabilitySearch</a> with the
    /// returned identifier to get the results.
    /// </para><important><para>
    /// By calling <c>StartPartnerAvailabilitySearch</c>, you authorize Amazon Web Services
    /// to share the address, Amazon Web Services Region, and bandwidth in your request with
    /// the partners that Amazon Web Services queries for availability. You certify that you
    /// have the authority to share this information. Providing the partner with your information
    /// might involve transferring it to another country or region.
    /// </para></important>
    /// </summary>
    [Cmdlet("Start", "INTCPartnerAvailabilitySearch", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse")]
    [AWSCmdlet("Calls the Interconnect StartPartnerAvailabilitySearch API operation.", Operation = new[] {"StartPartnerAvailabilitySearch"}, SelectReturnType = typeof(Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse))]
    [AWSCmdletOutput("Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse",
        "This cmdlet returns an Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse object containing multiple properties."
    )]
    public partial class StartINTCPartnerAvailabilitySearchCmdlet : AmazonInterconnectClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Address_AddressNumber
        /// <summary>
        /// <para>
        /// <para>The building or street number.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Address_AddressNumber { get; set; }
        #endregion
        
        #region Parameter Bandwidth
        /// <summary>
        /// <para>
        /// <para>Limit results to partners that offer this bandwidth, for example <c>1Gbps</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Bandwidth { get; set; }
        #endregion
        
        #region Parameter Address_Country
        /// <summary>
        /// <para>
        /// <para>The ISO 3166 two-letter or three-letter country code.</para>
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
        public System.String Address_Country { get; set; }
        #endregion
        
        #region Parameter Address_Locality
        /// <summary>
        /// <para>
        /// <para>The city or locality.</para>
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
        public System.String Address_Locality { get; set; }
        #endregion
        
        #region Parameter Address_PostalCode
        /// <summary>
        /// <para>
        /// <para>The postal code.</para>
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
        public System.String Address_PostalCode { get; set; }
        #endregion
        
        #region Parameter Address_Region
        /// <summary>
        /// <para>
        /// <para>The state, province or region.</para>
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
        public System.String Address_Region { get; set; }
        #endregion
        
        #region Parameter Address_Street
        /// <summary>
        /// <para>
        /// <para>The street name.</para>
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
        public System.String Address_Street { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier to ensure that the operation completes no more
        /// than one time. If this token matches a previous request, the service returns the result
        /// of the original request and does not start a new search.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse).
        /// Specifying the name of a property of type Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Start-INTCPartnerAvailabilitySearch (StartPartnerAvailabilitySearch)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse, StartINTCPartnerAvailabilitySearchCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Address_AddressNumber = this.Address_AddressNumber;
            context.Address_Country = this.Address_Country;
            #if MODULAR
            if (this.Address_Country == null && ParameterWasBound(nameof(this.Address_Country)))
            {
                WriteWarning("You are passing $null as a value for parameter Address_Country which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Address_Locality = this.Address_Locality;
            #if MODULAR
            if (this.Address_Locality == null && ParameterWasBound(nameof(this.Address_Locality)))
            {
                WriteWarning("You are passing $null as a value for parameter Address_Locality which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Address_PostalCode = this.Address_PostalCode;
            #if MODULAR
            if (this.Address_PostalCode == null && ParameterWasBound(nameof(this.Address_PostalCode)))
            {
                WriteWarning("You are passing $null as a value for parameter Address_PostalCode which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Address_Region = this.Address_Region;
            #if MODULAR
            if (this.Address_Region == null && ParameterWasBound(nameof(this.Address_Region)))
            {
                WriteWarning("You are passing $null as a value for parameter Address_Region which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Address_Street = this.Address_Street;
            #if MODULAR
            if (this.Address_Street == null && ParameterWasBound(nameof(this.Address_Street)))
            {
                WriteWarning("You are passing $null as a value for parameter Address_Street which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Bandwidth = this.Bandwidth;
            context.ClientToken = this.ClientToken;
            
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
            var request = new Amazon.Interconnect.Model.StartPartnerAvailabilitySearchRequest();
            
            
             // populate Address
            var requestAddressIsNull = true;
            request.Address = new Amazon.Interconnect.Model.Address();
            System.String requestAddress_address_AddressNumber = null;
            if (cmdletContext.Address_AddressNumber != null)
            {
                requestAddress_address_AddressNumber = cmdletContext.Address_AddressNumber;
            }
            if (requestAddress_address_AddressNumber != null)
            {
                request.Address.AddressNumber = requestAddress_address_AddressNumber;
                requestAddressIsNull = false;
            }
            System.String requestAddress_address_Country = null;
            if (cmdletContext.Address_Country != null)
            {
                requestAddress_address_Country = cmdletContext.Address_Country;
            }
            if (requestAddress_address_Country != null)
            {
                request.Address.Country = requestAddress_address_Country;
                requestAddressIsNull = false;
            }
            System.String requestAddress_address_Locality = null;
            if (cmdletContext.Address_Locality != null)
            {
                requestAddress_address_Locality = cmdletContext.Address_Locality;
            }
            if (requestAddress_address_Locality != null)
            {
                request.Address.Locality = requestAddress_address_Locality;
                requestAddressIsNull = false;
            }
            System.String requestAddress_address_PostalCode = null;
            if (cmdletContext.Address_PostalCode != null)
            {
                requestAddress_address_PostalCode = cmdletContext.Address_PostalCode;
            }
            if (requestAddress_address_PostalCode != null)
            {
                request.Address.PostalCode = requestAddress_address_PostalCode;
                requestAddressIsNull = false;
            }
            System.String requestAddress_address_Region = null;
            if (cmdletContext.Address_Region != null)
            {
                requestAddress_address_Region = cmdletContext.Address_Region;
            }
            if (requestAddress_address_Region != null)
            {
                request.Address.Region = requestAddress_address_Region;
                requestAddressIsNull = false;
            }
            System.String requestAddress_address_Street = null;
            if (cmdletContext.Address_Street != null)
            {
                requestAddress_address_Street = cmdletContext.Address_Street;
            }
            if (requestAddress_address_Street != null)
            {
                request.Address.Street = requestAddress_address_Street;
                requestAddressIsNull = false;
            }
             // determine if request.Address should be set to null
            if (requestAddressIsNull)
            {
                request.Address = null;
            }
            if (cmdletContext.Bandwidth != null)
            {
                request.Bandwidth = cmdletContext.Bandwidth;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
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
        
        private Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse CallAWSServiceOperation(IAmazonInterconnect client, Amazon.Interconnect.Model.StartPartnerAvailabilitySearchRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Interconnect", "StartPartnerAvailabilitySearch");
            try
            {
                return client.StartPartnerAvailabilitySearchAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Address_AddressNumber { get; set; }
            public System.String Address_Country { get; set; }
            public System.String Address_Locality { get; set; }
            public System.String Address_PostalCode { get; set; }
            public System.String Address_Region { get; set; }
            public System.String Address_Street { get; set; }
            public System.String Bandwidth { get; set; }
            public System.String ClientToken { get; set; }
            public System.Func<Amazon.Interconnect.Model.StartPartnerAvailabilitySearchResponse, StartINTCPartnerAvailabilitySearchCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
