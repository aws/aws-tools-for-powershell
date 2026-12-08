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
using Amazon.Invoicing;
using Amazon.Invoicing.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.INV
{
    /// <summary>
    /// <i><b>This feature API is subject to changing at any time. For more information,
    /// see the <a href="https://aws.amazon.com/service-terms/">Amazon Web Services Service
    /// Terms</a> (Betas and Previews).</b></i><para>
    /// Returns one of your e-invoices as a document in a standard e-invoicing format. You
    /// can import the document into procurement or accounts payable systems that accept Universal
    /// Business Language (UBL) 2.1 or Commerce eXtensible Markup Language (cXML) 1.2. These
    /// systems can then process your Amazon Web Services invoices without manual data entry.
    /// </para><para>
    /// You can get only the e-invoices that belong to the Amazon Web Services account that
    /// makes the request. If the e-invoice doesn't exist or belongs to another account, you
    /// receive a <c>ResourceNotFoundException</c>. E-invoices for billing periods that start
    /// before January 1, 2024 (UTC) aren't supported, and you receive a <c>ValidationException</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Get", "INVEinvoiceDocument")]
    [OutputType("Amazon.Invoicing.Model.GetEinvoiceDocumentResponse")]
    [AWSCmdlet("Calls the AWS Invoicing GetEinvoiceDocument API operation.", Operation = new[] {"GetEinvoiceDocument"}, SelectReturnType = typeof(Amazon.Invoicing.Model.GetEinvoiceDocumentResponse))]
    [AWSCmdletOutput("Amazon.Invoicing.Model.GetEinvoiceDocumentResponse",
        "This cmdlet returns an Amazon.Invoicing.Model.GetEinvoiceDocumentResponse object containing multiple properties."
    )]
    public partial class GetINVEinvoiceDocumentCmdlet : AmazonInvoicingClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DocumentFormat
        /// <summary>
        /// <para>
        /// <para>The standard format to return the e-invoice document in.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Invoicing.DocumentFormat")]
        public Amazon.Invoicing.DocumentFormat DocumentFormat { get; set; }
        #endregion
        
        #region Parameter EinvoiceId
        /// <summary>
        /// <para>
        /// <para>The ID of the e-invoice to get the document for.</para>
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
        public System.String EinvoiceId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Invoicing.Model.GetEinvoiceDocumentResponse).
        /// Specifying the name of a property of type Amazon.Invoicing.Model.GetEinvoiceDocumentResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.Invoicing.Model.GetEinvoiceDocumentResponse, GetINVEinvoiceDocumentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DocumentFormat = this.DocumentFormat;
            #if MODULAR
            if (this.DocumentFormat == null && ParameterWasBound(nameof(this.DocumentFormat)))
            {
                WriteWarning("You are passing $null as a value for parameter DocumentFormat which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EinvoiceId = this.EinvoiceId;
            #if MODULAR
            if (this.EinvoiceId == null && ParameterWasBound(nameof(this.EinvoiceId)))
            {
                WriteWarning("You are passing $null as a value for parameter EinvoiceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.Invoicing.Model.GetEinvoiceDocumentRequest();
            
            if (cmdletContext.DocumentFormat != null)
            {
                request.DocumentFormat = cmdletContext.DocumentFormat;
            }
            if (cmdletContext.EinvoiceId != null)
            {
                request.EinvoiceId = cmdletContext.EinvoiceId;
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
        
        private Amazon.Invoicing.Model.GetEinvoiceDocumentResponse CallAWSServiceOperation(IAmazonInvoicing client, Amazon.Invoicing.Model.GetEinvoiceDocumentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Invoicing", "GetEinvoiceDocument");
            try
            {
                return client.GetEinvoiceDocumentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.Invoicing.DocumentFormat DocumentFormat { get; set; }
            public System.String EinvoiceId { get; set; }
            public System.Func<Amazon.Invoicing.Model.GetEinvoiceDocumentResponse, GetINVEinvoiceDocumentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
