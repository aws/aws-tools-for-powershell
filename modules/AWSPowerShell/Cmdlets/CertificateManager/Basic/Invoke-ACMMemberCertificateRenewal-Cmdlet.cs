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
    /// Renews an AWS Certificate Manager (ACM) certificate in a member account of the caller's
    /// organization. ACM applies the rules of its RenewCertificate operation, including which
    /// certificates it can renew. For details, see RenewCertificate in the AWS Certificate
    /// Manager API Reference. The caller must be the organization's management account or
    /// its delegated administrator. The operation acts in the member account and Region that
    /// the certificate ARN names. It returns AccessDeniedException in these cases, and, except
    /// where noted, the message names the unmet condition: - The caller's account is not
    /// in an organization, or the organization is not active in AWS Certificate Manager.
    /// - The caller is neither the management account nor the delegated administrator. -
    /// The certificate is in the caller's own account. Call the ACM operation in that account
    /// instead. - The organization has no certificate inventory configuration. - Certificate
    /// actions for organizations are turned off. Certificate actions are the operations that
    /// act on certificates and certificate authorities in member accounts. Turn them on with
    /// LifecycleManagement in PutInventoryConfiguration. - The certificate's Region is outside
    /// the RegionalScope of the configuration. - The certificate's account is not an active
    /// member of the organization, or is outside the AccountScope of the configuration. -
    /// The Regions enabled for the certificate's account are not recorded yet. - AWS Certificate
    /// Manager is not authorized to act in the certificate's account, because the account
    /// is not in the organization or access setup there has not finished. If member operations
    /// are not available in the Region you call, the operation returns AccessDeniedException
    /// with the message Unauthorized, before any of the checks above. An ARN that is malformed,
    /// does not name an ACM certificate, is in another partition, or names an unknown Region
    /// also returns AccessDeniedException with the message Unauthorized. A call outside the
    /// organization's home Region returns ResourceNotFoundException, and the message names
    /// the home Region. A certificate ARN whose Region is not enabled for its account, or
    /// where ACM is not available, returns ValidationException. A certificate ARN that is
    /// too long for the operation to act on, even within the length limit of CertificateArn,
    /// also returns ValidationException. Errors that ACM returns in the member account are
    /// returned as these errors: - ResourceNotFoundException: ACM did not find the certificate.
    /// - ConflictException: ACM reports a conflict, such as a certificate state that does
    /// not allow the change. - ValidationException: ACM rejects the request, or reports that
    /// a quota is reached. - ThrottlingException: ACM throttles the call. Any other error
    /// returns InternalServerException.
    /// </summary>
    [Cmdlet("Invoke", "ACMMemberCertificateRenewal", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Certificate Manager RenewMemberCertificate API operation.", Operation = new[] {"RenewMemberCertificate"}, SelectReturnType = typeof(Amazon.CertificateManager.Model.RenewMemberCertificateResponse))]
    [AWSCmdletOutput("None or Amazon.CertificateManager.Model.RenewMemberCertificateResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.CertificateManager.Model.RenewMemberCertificateResponse) be returned by specifying '-Select *'."
    )]
    public partial class InvokeACMMemberCertificateRenewalCmdlet : AmazonCertificateManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter CertificateArn
        /// <summary>
        /// <para>
        /// The ARN of the certificate to renew.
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CertificateManager.Model.RenewMemberCertificateResponse).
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Invoke-ACMMemberCertificateRenewal (RenewMemberCertificate)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CertificateManager.Model.RenewMemberCertificateResponse, InvokeACMMemberCertificateRenewalCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.CertificateArn = this.CertificateArn;
            #if MODULAR
            if (this.CertificateArn == null && ParameterWasBound(nameof(this.CertificateArn)))
            {
                WriteWarning("You are passing $null as a value for parameter CertificateArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CertificateManager.Model.RenewMemberCertificateRequest();
            
            if (cmdletContext.CertificateArn != null)
            {
                request.CertificateArn = cmdletContext.CertificateArn;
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
        
        private Amazon.CertificateManager.Model.RenewMemberCertificateResponse CallAWSServiceOperation(IAmazonCertificateManager client, Amazon.CertificateManager.Model.RenewMemberCertificateRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Certificate Manager", "RenewMemberCertificate");
            try
            {
                return client.RenewMemberCertificateAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Func<Amazon.CertificateManager.Model.RenewMemberCertificateResponse, InvokeACMMemberCertificateRenewalCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
