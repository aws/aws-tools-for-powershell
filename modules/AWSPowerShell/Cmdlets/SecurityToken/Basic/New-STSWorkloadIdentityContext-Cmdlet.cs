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
    /// Issues a workload identity context for a workload that an Amazon Web Services service
    /// runs for you. The service passes the context to <a>AssumeRole</a> in <c>ProvidedContexts</c>
    /// to get temporary security credentials for the workload. The resulting role session
    /// has the workload identity. If the workload identity provider uses the SPIFFE naming
    /// scheme, your workload can then call <a>GetCertificate</a>, or <a>GetWebIdentityToken</a>
    /// with a <c>TokenType</c> of <c>JWT_SVID</c>.
    /// 
    ///  
    /// <para>
    /// Amazon Web Services services that run workloads call this operation with their own
    /// service credentials. You don't call it yourself. The service describes the workload
    /// in an attestation document, and names a workload identity template in <c>WorkloadIdentityTemplateArn</c>.
    /// Amazon Web Services STS builds the identity of the workload from the template and
    /// the attested values.
    /// </para><para>
    /// The service must also name the account and the resource that it acts for, which Amazon
    /// Web Services STS makes available as the <c>aws:SourceAccount</c> and <c>aws:SourceArn</c>
    /// condition keys. For a template that an account owns, the source account must be that
    /// account. For one that an organization owns, the source account must be a member of
    /// that organization.
    /// </para><para>
    /// Amazon Web Services STS issues the context only if the template has an attestation
    /// policy, and that policy allows the calling service to issue it for the attested values.
    /// The attestation policy sees each attested value as a condition key whose name begins
    /// with <c>aws:WorkloadAttestation/aws/</c>. If the policy doesn't allow the request,
    /// or the template doesn't exist, the request fails with <c>AccessDenied</c>.
    /// </para><para>
    /// A context can be redeemed only by the service that requested it, with the same source
    /// account and source ARN, only for the role in <c>TargetRoleArn</c>, and only until
    /// <c>Expiration</c>. The role session that <c>AssumeRole</c> returns ends no later than
    /// <c>SessionExpiration</c>. The trust policy of the role must allow the <c>sts:AssumeRole</c>
    /// action for the calling service.
    /// </para><note><para>
    /// The <c>IssueWorkloadIdentityContext</c> API is not available on the STS global endpoint
    /// or in every partition. Send requests to an STS endpoint in an Amazon Web Services
    /// Region where the API is available.
    /// </para></note>
    /// </summary>
    [Cmdlet("New", "STSWorkloadIdentityContext", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse")]
    [AWSCmdlet("Calls the AWS Security Token Service IssueWorkloadIdentityContext API operation.", Operation = new[] {"IssueWorkloadIdentityContext"}, SelectReturnType = typeof(Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse))]
    [AWSCmdletOutput("Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse",
        "This cmdlet returns an Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse object containing multiple properties."
    )]
    public partial class NewSTSWorkloadIdentityContextCmdlet : AmazonSecurityTokenServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AttestationDocument
        /// <summary>
        /// <para>
        /// <para>The facts that the calling service attests about the workload, as a JSON object. The
        /// keys and value types that the document can contain are set for each calling service.
        /// The document must be a single JSON object of up to 2,048 characters, with at least
        /// one key. Each value is a non-empty string of printable characters.</para><para>Amazon Web Services STS records the attestation document in the CloudTrail event for
        /// the request, so don't put secrets in it. If the document isn't valid, the request
        /// fails with <c>InvalidAttestationDocumentException</c>.</para>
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
        public System.String AttestationDocument { get; set; }
        #endregion
        
        #region Parameter DurationSecond
        /// <summary>
        /// <para>
        /// <para>The time, in seconds, during which the calling service can pass the context to <c>AssumeRole</c>.
        /// The value can range from 60 seconds (1 minute) to 300 seconds (5 minutes). If you
        /// don't specify a value, the value is 60 seconds.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DurationSeconds")]
        public System.Int32? DurationSecond { get; set; }
        #endregion
        
        #region Parameter SessionDurationSecond
        /// <summary>
        /// <para>
        /// <para>The longest time, in seconds, that a role session from this context can last, counted
        /// from when Amazon Web Services STS issues the context. The value can range from 900
        /// seconds (15 minutes) to 43,200 seconds (12 hours). The role session that <c>AssumeRole</c>
        /// returns ends at the earlier of this time and the session duration that the <c>AssumeRole</c>
        /// request sets.</para><para>If you don't specify a value, the context doesn't limit the session duration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SessionDurationSeconds")]
        public System.Int32? SessionDurationSecond { get; set; }
        #endregion
        
        #region Parameter TargetRoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the role that the calling service assumes with the
        /// context. The role must be in the account that owns the template. For a template that
        /// an organization owns, the role must be in the source account. If the role doesn't
        /// exist or is in another account, the request fails with <c>AccessDenied</c>.</para><para>If you don't specify a role, the response contains only the <c>Subject</c> and the
        /// <c>ProviderArn</c>, with no context assertion to pass to <c>AssumeRole</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetRoleArn { get; set; }
        #endregion
        
        #region Parameter WorkloadIdentityTemplateArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the workload identity template that Amazon Web Services
        /// STS uses to build the identity of the workload from the attested values. The ARN of
        /// a template that an organization owns contains the organization ID in place of the
        /// account ID.</para><para>If you don't specify a template, the request fails with a validation error.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkloadIdentityTemplateArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse).
        /// Specifying the name of a property of type Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AttestationDocument), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-STSWorkloadIdentityContext (IssueWorkloadIdentityContext)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse, NewSTSWorkloadIdentityContextCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AttestationDocument = this.AttestationDocument;
            #if MODULAR
            if (this.AttestationDocument == null && ParameterWasBound(nameof(this.AttestationDocument)))
            {
                WriteWarning("You are passing $null as a value for parameter AttestationDocument which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DurationSecond = this.DurationSecond;
            context.SessionDurationSecond = this.SessionDurationSecond;
            context.TargetRoleArn = this.TargetRoleArn;
            context.WorkloadIdentityTemplateArn = this.WorkloadIdentityTemplateArn;
            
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
            var request = new Amazon.SecurityToken.Model.IssueWorkloadIdentityContextRequest();
            
            if (cmdletContext.AttestationDocument != null)
            {
                request.AttestationDocument = cmdletContext.AttestationDocument;
            }
            if (cmdletContext.DurationSecond != null)
            {
                request.DurationSeconds = cmdletContext.DurationSecond.Value;
            }
            if (cmdletContext.SessionDurationSecond != null)
            {
                request.SessionDurationSeconds = cmdletContext.SessionDurationSecond.Value;
            }
            if (cmdletContext.TargetRoleArn != null)
            {
                request.TargetRoleArn = cmdletContext.TargetRoleArn;
            }
            if (cmdletContext.WorkloadIdentityTemplateArn != null)
            {
                request.WorkloadIdentityTemplateArn = cmdletContext.WorkloadIdentityTemplateArn;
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
        
        private Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse CallAWSServiceOperation(IAmazonSecurityTokenService client, Amazon.SecurityToken.Model.IssueWorkloadIdentityContextRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Security Token Service", "IssueWorkloadIdentityContext");
            try
            {
                return client.IssueWorkloadIdentityContextAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AttestationDocument { get; set; }
            public System.Int32? DurationSecond { get; set; }
            public System.Int32? SessionDurationSecond { get; set; }
            public System.String TargetRoleArn { get; set; }
            public System.String WorkloadIdentityTemplateArn { get; set; }
            public System.Func<Amazon.SecurityToken.Model.IssueWorkloadIdentityContextResponse, NewSTSWorkloadIdentityContextCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
