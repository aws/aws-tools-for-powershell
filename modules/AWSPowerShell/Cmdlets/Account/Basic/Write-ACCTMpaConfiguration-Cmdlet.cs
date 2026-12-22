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
using Amazon.Account;
using Amazon.Account.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ACCT
{
    /// <summary>
    /// Enables multi-party approval for the calling management account, or changes its approval
    /// team. The operation starts the required approval sessions and returns an HTTP 202
    /// response. The change takes effect only after every session is approved.
    /// 
    ///  
    /// <para>
    /// To enable multi-party approval, the new team must approve. To change the team, both
    /// the new team and the currently associated team must approve.
    /// </para><para>
    /// Each approval session lasts 24 hours. If a session is rejected or expires, the configuration
    /// doesn't change. The account can have only one pending configuration request at a time.
    /// </para><para>
    /// When multi-party approval isn't yet enabled, the request must come from the root user
    /// of the management account.
    /// </para>
    /// </summary>
    [Cmdlet("Write", "ACCTMpaConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Account.Model.PutMpaConfigurationResponse")]
    [AWSCmdlet("Calls the AWS Account PutMpaConfiguration API operation.", Operation = new[] {"PutMpaConfiguration"}, SelectReturnType = typeof(Amazon.Account.Model.PutMpaConfigurationResponse))]
    [AWSCmdletOutput("Amazon.Account.Model.PutMpaConfigurationResponse",
        "This cmdlet returns an Amazon.Account.Model.PutMpaConfigurationResponse object containing multiple properties."
    )]
    public partial class WriteACCTMpaConfigurationCmdlet : AmazonAccountClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter MpaApprovalTeamArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the multi-party approval team to associate with
        /// the account. The team must be an <c>AWS::MPA::ApprovalTeam</c> in the calling account,
        /// must be active, and must not be pending deletion. It must be different from the team
        /// that is currently associated with the account.</para>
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
        public System.String MpaApprovalTeamArn { get; set; }
        #endregion
        
        #region Parameter ProtectedActionsVersion
        /// <summary>
        /// <para>
        /// <para>The version of protected actions to apply to the account. When you enable multi-party
        /// approval, including when you re-enable it after removing it, you must specify the
        /// newest version (<c>V1</c>). When you change an existing configuration, you can keep
        /// the current version or move to a newer version. You can't move to an older version.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Account.ProtectedActionsVersion")]
        public Amazon.Account.ProtectedActionsVersion ProtectedActionsVersion { get; set; }
        #endregion
        
        #region Parameter RequesterComment
        /// <summary>
        /// <para>
        /// <para>An optional comment, up to 200 characters, that the approvers see with the approval
        /// request. Use it to explain why you're making the change.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RequesterComment { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If you retry a request with the same client token and the same parameters,
        /// the operation returns the result of the original request without an error and doesn't
        /// start new approval sessions. If you use the same client token with different parameters,
        /// the operation returns a <c>ConflictException</c>. Amazon Web Services SDKs generate
        /// a client token for you if you don't specify one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Account.Model.PutMpaConfigurationResponse).
        /// Specifying the name of a property of type Amazon.Account.Model.PutMpaConfigurationResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.MpaApprovalTeamArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-ACCTMpaConfiguration (PutMpaConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Account.Model.PutMpaConfigurationResponse, WriteACCTMpaConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.MpaApprovalTeamArn = this.MpaApprovalTeamArn;
            #if MODULAR
            if (this.MpaApprovalTeamArn == null && ParameterWasBound(nameof(this.MpaApprovalTeamArn)))
            {
                WriteWarning("You are passing $null as a value for parameter MpaApprovalTeamArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ProtectedActionsVersion = this.ProtectedActionsVersion;
            #if MODULAR
            if (this.ProtectedActionsVersion == null && ParameterWasBound(nameof(this.ProtectedActionsVersion)))
            {
                WriteWarning("You are passing $null as a value for parameter ProtectedActionsVersion which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RequesterComment = this.RequesterComment;
            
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
            var request = new Amazon.Account.Model.PutMpaConfigurationRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.MpaApprovalTeamArn != null)
            {
                request.MpaApprovalTeamArn = cmdletContext.MpaApprovalTeamArn;
            }
            if (cmdletContext.ProtectedActionsVersion != null)
            {
                request.ProtectedActionsVersion = cmdletContext.ProtectedActionsVersion;
            }
            if (cmdletContext.RequesterComment != null)
            {
                request.RequesterComment = cmdletContext.RequesterComment;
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
        
        private Amazon.Account.Model.PutMpaConfigurationResponse CallAWSServiceOperation(IAmazonAccount client, Amazon.Account.Model.PutMpaConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Account", "PutMpaConfiguration");
            try
            {
                return client.PutMpaConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public System.String MpaApprovalTeamArn { get; set; }
            public Amazon.Account.ProtectedActionsVersion ProtectedActionsVersion { get; set; }
            public System.String RequesterComment { get; set; }
            public System.Func<Amazon.Account.Model.PutMpaConfigurationResponse, WriteACCTMpaConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
