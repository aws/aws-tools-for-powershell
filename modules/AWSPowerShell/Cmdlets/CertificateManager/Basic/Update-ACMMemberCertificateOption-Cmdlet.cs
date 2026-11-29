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
    /// Updates the options of an AWS Certificate Manager (ACM) certificate in a member account
    /// of the caller's organization. ACM applies the rules of its UpdateCertificateOptions
    /// operation, including which options can change after a certificate is created. For
    /// details, see UpdateCertificateOptions in the AWS Certificate Manager API Reference.
    /// An option you omit is not sent to ACM, so it is unchanged. A request that sets neither
    /// Export nor ValidationMethod returns ValidationException. The caller must be the organization's
    /// management account or its delegated administrator, Certificate actions for organizations
    /// must be on, and the call must be made in the organization's home Region. For every
    /// check and error, see RenewMemberCertificate.
    /// </summary>
    [Cmdlet("Update", "ACMMemberCertificateOption", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Certificate Manager UpdateMemberCertificateOptions API operation.", Operation = new[] {"UpdateMemberCertificateOptions"}, SelectReturnType = typeof(Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse))]
    [AWSCmdletOutput("None or Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateACMMemberCertificateOptionCmdlet : AmazonCertificateManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CertificateArn
        /// <summary>
        /// <para>
        /// The ARN of the certificate to update.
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
        public System.String CertificateArn { get; set; }
        #endregion
        
        #region Parameter Options_Export
        /// <summary>
        /// <para>
        /// Whether the certificate can be exported. ACM decides
        /// whether this value can change. For details, see CertificateOptions in the AWS Certificate
        /// Manager API Reference.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.AcmCertificateExport")]
        public Amazon.CertificateManager.AcmCertificateExport Options_Export { get; set; }
        #endregion
        
        #region Parameter Options_ValidationMethod
        /// <summary>
        /// <para>
        /// How ACM validates that the certificate's
        /// owner controls its domains.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.AcmValidationMethod")]
        public Amazon.CertificateManager.AcmValidationMethod Options_ValidationMethod { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.CertificateArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-ACMMemberCertificateOption (UpdateMemberCertificateOptions)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse, UpdateACMMemberCertificateOptionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CertificateArn = this.CertificateArn;
            #if MODULAR
            if (this.CertificateArn == null && ParameterWasBound(nameof(this.CertificateArn)))
            {
                WriteWarning("You are passing $null as a value for parameter CertificateArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Options_Export = this.Options_Export;
            context.Options_ValidationMethod = this.Options_ValidationMethod;
            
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
            var request = new Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsRequest();
            
            if (cmdletContext.CertificateArn != null)
            {
                request.CertificateArn = cmdletContext.CertificateArn;
            }
            
             // populate Options
            var requestOptionsIsNull = true;
            request.Options = new Amazon.CertificateManager.Model.AcmCertificateOptions();
            Amazon.CertificateManager.AcmCertificateExport requestOptions_options_Export = null;
            if (cmdletContext.Options_Export != null)
            {
                requestOptions_options_Export = cmdletContext.Options_Export;
            }
            if (requestOptions_options_Export != null)
            {
                request.Options.Export = requestOptions_options_Export;
                requestOptionsIsNull = false;
            }
            Amazon.CertificateManager.AcmValidationMethod requestOptions_options_ValidationMethod = null;
            if (cmdletContext.Options_ValidationMethod != null)
            {
                requestOptions_options_ValidationMethod = cmdletContext.Options_ValidationMethod;
            }
            if (requestOptions_options_ValidationMethod != null)
            {
                request.Options.ValidationMethod = requestOptions_options_ValidationMethod;
                requestOptionsIsNull = false;
            }
             // determine if request.Options should be set to null
            if (requestOptionsIsNull)
            {
                request.Options = null;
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
        
        private Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse CallAWSServiceOperation(IAmazonCertificateManager client, Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Certificate Manager", "UpdateMemberCertificateOptions");
            try
            {
                return client.UpdateMemberCertificateOptionsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CertificateArn { get; set; }
            public Amazon.CertificateManager.AcmCertificateExport Options_Export { get; set; }
            public Amazon.CertificateManager.AcmValidationMethod Options_ValidationMethod { get; set; }
            public System.Func<Amazon.CertificateManager.Model.UpdateMemberCertificateOptionsResponse, UpdateACMMemberCertificateOptionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
