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
using Amazon.Organizations;
using Amazon.Organizations.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ORG
{
    /// <summary>
    /// Accepts a handshake by sending an <c>ACCEPTED</c> response to the sender. You can
    /// view accepted handshakes in API responses for 30 days before they are deleted.
    /// 
    ///  
    /// <para><b>Only the management account can accept the following handshakes</b>:
    /// </para><ul><li><para>
    /// Enable all features final confirmation (<c>APPROVE_ALL_FEATURES</c>)
    /// </para></li><li><para>
    /// Billing transfer (<c>TRANSFER_RESPONSIBILITY</c>)
    /// </para></li></ul><para>
    /// For more information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/manage-begin-all-features-standard-migration.html#manage-approve-all-features-invite">Enabling
    /// all features</a> and <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_transfer_billing-respond-invitation.html">Responding
    /// to a billing transfer invitation</a> in the <i>Organizations User Guide</i>.
    /// </para><para><b>Only a member account can accept the following handshakes</b>:
    /// </para><ul><li><para>
    /// Invitation to join (<c>INVITE</c>)
    /// </para></li><li><para>
    /// Approve all features request (<c>ENABLE_ALL_FEATURES</c>)
    /// </para></li></ul><para>
    /// For more information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_accounts_accept-decline-invite.html">Responding
    /// to invitations</a> and <a href="https://docs.aws.amazon.com/organizations/latest/userguide/manage-begin-all-features-standard-migration.html#manage-approve-all-features-invite">Enabling
    /// all features</a> in the <i>Organizations User Guide</i>.
    /// </para><para>
    /// Some invitation handshakes require a one-time passcode to join an organization. For
    /// these invitations, the handshake's <c>Resources</c> includes a <c>VERIFICATION_METHOD</c>
    /// entry with the value <c>ONE_TIME_PASSCODE</c>, and we send a one-time passcode to
    /// the primary email address of the invited account. To accept the invitation, specify
    /// the passcode in the <c>OneTimePasscode</c> parameter. A passcode is valid for 15 minutes.
    /// To get a new passcode, call <a>ResendOneTimePasscode</a>.
    /// </para><para>
    /// When a handshake is accepted, Organizations logs membership events in CloudTrail,
    /// available only in the management account's event history. If the account was standalone
    /// and joined a new organization, an <c>AccountJoinedOrganization</c> event is logged
    /// with <c>joinedMethod:INVITED</c> and <c>joinedTime</c> fields. If the account departed
    /// one organization and joined another, both an <c>AccountDepartedOrganization</c> event
    /// with <c>departureMethod:LEFT</c> and <c>departureTime</c> and an <c>AccountJoinedOrganization</c>
    /// event with <c>joinedMethod:INVITED</c> and <c>joinedTime</c> are logged in their respective
    /// management accounts.
    /// </para><para>
    /// When a billing transfer (<c>TRANSFER_RESPONSIBILITY</c>) handshake is accepted, Organizations
    /// publishes a <c>ResponsibilityTransferAccepted</c> service event to CloudTrail. Each
    /// affected account receives this event, including upstream participants such as distributors
    /// in a chained transfer. For an example log entry, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_cloudtrail-integration.html#Log-entries-accept-responsibility-transfer">Example
    /// log entries: AcceptResponsibilityTransfer</a> in the <i>Organizations User Guide</i>.
    /// </para>
    /// </summary>
    [Cmdlet("Confirm", "ORGHandshake", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Organizations.Model.Handshake")]
    [AWSCmdlet("Calls the AWS Organizations AcceptHandshake API operation.", Operation = new[] {"AcceptHandshake"}, SelectReturnType = typeof(Amazon.Organizations.Model.AcceptHandshakeResponse))]
    [AWSCmdletOutput("Amazon.Organizations.Model.Handshake or Amazon.Organizations.Model.AcceptHandshakeResponse",
        "This cmdlet returns an Amazon.Organizations.Model.Handshake object.",
        "The service call response (type Amazon.Organizations.Model.AcceptHandshakeResponse) can be returned by specifying '-Select *'."
    )]
    public partial class ConfirmORGHandshakeCmdlet : AmazonOrganizationsClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter HandshakeId
        /// <summary>
        /// <para>
        /// <para>ID for the handshake that you want to accept.</para><para>The <a href="http://wikipedia.org/wiki/regex">regex pattern</a> for handshake ID string
        /// requires "h-" followed by from 8 to 32 lowercase letters or digits.</para>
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
        public System.String HandshakeId { get; set; }
        #endregion
        
        #region Parameter OneTimePasscode
        /// <summary>
        /// <para>
        /// <para>The one-time passcode that we sent to the primary email address of the invited account.
        /// Required only when the handshake's <c>Resources</c> includes a <c>VERIFICATION_METHOD</c>
        /// entry with the value <c>ONE_TIME_PASSCODE</c>. If you requested a new passcode, specify
        /// the most recent one. If you specify this parameter for a handshake that doesn't require
        /// a passcode, the operation fails with <c>ConstraintViolationException</c> and the reason
        /// <c>ONE_TIME_PASSCODE_NOT_APPLICABLE</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OneTimePasscode { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Handshake'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Organizations.Model.AcceptHandshakeResponse).
        /// Specifying the name of a property of type Amazon.Organizations.Model.AcceptHandshakeResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Handshake";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.HandshakeId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Confirm-ORGHandshake (AcceptHandshake)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Organizations.Model.AcceptHandshakeResponse, ConfirmORGHandshakeCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.HandshakeId = this.HandshakeId;
            #if MODULAR
            if (this.HandshakeId == null && ParameterWasBound(nameof(this.HandshakeId)))
            {
                WriteWarning("You are passing $null as a value for parameter HandshakeId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.OneTimePasscode = this.OneTimePasscode;
            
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
            var request = new Amazon.Organizations.Model.AcceptHandshakeRequest();
            
            if (cmdletContext.HandshakeId != null)
            {
                request.HandshakeId = cmdletContext.HandshakeId;
            }
            if (cmdletContext.OneTimePasscode != null)
            {
                request.OneTimePasscode = cmdletContext.OneTimePasscode;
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
        
        private Amazon.Organizations.Model.AcceptHandshakeResponse CallAWSServiceOperation(IAmazonOrganizations client, Amazon.Organizations.Model.AcceptHandshakeRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Organizations", "AcceptHandshake");
            try
            {
                return client.AcceptHandshakeAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String HandshakeId { get; set; }
            public System.String OneTimePasscode { get; set; }
            public System.Func<Amazon.Organizations.Model.AcceptHandshakeResponse, ConfirmORGHandshakeCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Handshake;
        }
        
    }
}
