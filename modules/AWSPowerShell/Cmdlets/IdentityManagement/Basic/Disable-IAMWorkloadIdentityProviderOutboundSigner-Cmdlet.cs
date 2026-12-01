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
    /// Immediately stops a workload identity provider from issuing X.509 credentials.
    /// 
    ///  
    /// <para>
    /// For an organization-scoped provider, only the organization's management account or
    /// a delegated administrator can call this operation.
    /// </para><ul><li><para><b>It stops every X.509 signer that is signing or waiting to sign</b> – That includes
    /// both halves of a rotation in progress, across all slots. A signing entry gets an <c>EndSigningTime</c>
    /// of now, and an entry still in <c>IN_TRANSITION</c> stops before it ever signs.
    /// </para></li><li><para><b>It keeps trust material published for 12 hours</b> – Every stopped entry gets
    /// a <c>DiscoveryExpirationTime</c> of now plus 12 hours, so credentials it already issued
    /// keep verifying. Stopped entries become <c>VALIDATING</c>, then <c>INACTIVE</c> after
    /// 12 hours.
    /// </para></li><li><para><b>It removes nothing</b> – IAM keeps the certificate authority associations and
    /// the signer configuration, so <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_EnableWorkloadIdentityProviderOutboundSigner.html">EnableWorkloadIdentityProviderOutboundSigner</a>
    /// can resume signing.
    /// </para></li><li><para><b>It is idempotent</b> – Calling it again while a signer is still <c>VALIDATING</c>
    /// succeeds and changes nothing.
    /// </para></li></ul>
    /// </summary>
    [Cmdlet("Disable", "IAMWorkloadIdentityProviderOutboundSigner", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Identity and Access Management DisableWorkloadIdentityProviderOutboundSigner API operation.", Operation = new[] {"DisableWorkloadIdentityProviderOutboundSigner"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse))]
    [AWSCmdletOutput("None or Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse) be returned by specifying '-Select *'."
    )]
    public partial class DisableIAMWorkloadIdentityProviderOutboundSignerCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SignerType
        /// <summary>
        /// <para>
        /// <para>The credential format to disable. The value must be <c>X509</c>. IAM rejects <c>JWT</c>,
        /// because IAM manages the outbound signers for JWT credentials, and you cannot disable,
        /// enable or delete them.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.IdentityManagement.WorkloadIdentityOutboundSignerTypeType")]
        public Amazon.IdentityManagement.WorkloadIdentityOutboundSignerTypeType SignerType { get; set; }
        #endregion
        
        #region Parameter WorkloadIdentityProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the workload identity provider.</para>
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
        public System.String WorkloadIdentityProviderArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse).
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Disable-IAMWorkloadIdentityProviderOutboundSigner (DisableWorkloadIdentityProviderOutboundSigner)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse, DisableIAMWorkloadIdentityProviderOutboundSignerCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.SignerType = this.SignerType;
            #if MODULAR
            if (this.SignerType == null && ParameterWasBound(nameof(this.SignerType)))
            {
                WriteWarning("You are passing $null as a value for parameter SignerType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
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
            var request = new Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerRequest();
            
            if (cmdletContext.SignerType != null)
            {
                request.SignerType = cmdletContext.SignerType;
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
        
        private Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "DisableWorkloadIdentityProviderOutboundSigner");
            try
            {
                return client.DisableWorkloadIdentityProviderOutboundSignerAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.IdentityManagement.WorkloadIdentityOutboundSignerTypeType SignerType { get; set; }
            public System.String WorkloadIdentityProviderArn { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.DisableWorkloadIdentityProviderOutboundSignerResponse, DisableIAMWorkloadIdentityProviderOutboundSignerCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
