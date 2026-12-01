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
    /// Updates the description, maximum session duration, or maximum sign-in session duration
    /// of a role. You cannot change the maximum sign-in session duration of a service-linked
    /// role.
    /// </summary>
    [Cmdlet("Update", "IAMRole", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Identity and Access Management UpdateRole API operation.", Operation = new[] {"UpdateRole"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.UpdateRoleResponse))]
    [AWSCmdletOutput("None or Amazon.IdentityManagement.Model.UpdateRoleResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.IdentityManagement.Model.UpdateRoleResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateIAMRoleCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The new description that you want to apply to the specified role.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter MaxSessionDuration
        /// <summary>
        /// <para>
        /// <para>The maximum session duration (in seconds) that you want to set for the specified role.
        /// If you do not specify a value for this setting, the default value of one hour is applied.
        /// This setting can have a value from 1 hour to 12 hours.</para><para>Anyone who assumes the role from the CLI or API can use the <c>DurationSeconds</c>
        /// API parameter or the <c>duration-seconds</c> CLI parameter to request a longer session.
        /// The <c>MaxSessionDuration</c> setting determines the maximum duration that can be
        /// requested using the <c>DurationSeconds</c> parameter. If users don't specify a value
        /// for the <c>DurationSeconds</c> parameter, their security credentials are valid for
        /// one hour by default. This applies when you use the <c>AssumeRole*</c> API operations
        /// or the <c>assume-role*</c> CLI operations but does not apply when you use those operations
        /// to create a console URL. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html">Using
        /// IAM roles</a> in the <i>IAM User Guide</i>.</para><note><para>IAM role credentials provided by Amazon EC2 instances assigned to the role are not
        /// subject to the specified maximum session duration.</para></note>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? MaxSessionDuration { get; set; }
        #endregion
        
        #region Parameter MaxSigninSessionDuration
        /// <summary>
        /// <para>
        /// <para>The maximum Amazon Web Services Sign-In duration (in seconds) for users who authenticate
        /// with the specified role through OAuth-based flows (<c>signin:CreateOAuth2Token</c>),
        /// such as the AWS CLI (<c>aws login</c>), Amazon Web Services SDKs, and MCP clients.
        /// This setting does not affect Amazon Web Services Management Console browser sessions
        /// or traditional STS sessions. This setting can have a value from 1 hour (3600 seconds)
        /// to 90 days (7776000 seconds), inclusive, and overrides any value currently configured
        /// for the role. This setting is independent of <c>MaxSessionDuration</c>. If this parameter
        /// is not set, the default session duration equals the role's <c>MaxSessionDuration</c>.</para><para>If you omit both this parameter and <c>ResetMaxSigninSessionDuration</c>, the current
        /// setting is unchanged. You cannot specify this parameter and set <c>ResetMaxSigninSessionDuration</c>
        /// to <c>true</c> in the same request.</para><para>Changes to this setting apply to new sign-in sessions. Sessions that are already established
        /// are not affected.</para><note><para>You cannot set this value on a service-linked role.</para></note>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? MaxSigninSessionDuration { get; set; }
        #endregion
        
        #region Parameter ResetMaxSigninSessionDuration
        /// <summary>
        /// <para>
        /// <para>Specifies whether to clear the role's maximum sign-in session duration. Set this value
        /// to <c>true</c> to return the setting to its unset state, so that the existing sign-in
        /// session behavior applies.</para><para>If you set this value to <c>false</c> or omit it, the current setting is not cleared.
        /// You cannot set this value to <c>true</c> and specify <c>MaxSigninSessionDuration</c>
        /// in the same request. Clearing a setting that is already unset has no effect.</para><note><para>You cannot reset this value on a service-linked role.</para></note>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ResetMaxSigninSessionDuration { get; set; }
        #endregion
        
        #region Parameter RoleName
        /// <summary>
        /// <para>
        /// <para>The name of the role that you want to modify.</para>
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
        public System.String RoleName { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.UpdateRoleResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.RoleName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-IAMRole (UpdateRole)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.UpdateRoleResponse, UpdateIAMRoleCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Description = this.Description;
            context.MaxSessionDuration = this.MaxSessionDuration;
            context.MaxSigninSessionDuration = this.MaxSigninSessionDuration;
            context.ResetMaxSigninSessionDuration = this.ResetMaxSigninSessionDuration;
            context.RoleName = this.RoleName;
            #if MODULAR
            if (this.RoleName == null && ParameterWasBound(nameof(this.RoleName)))
            {
                WriteWarning("You are passing $null as a value for parameter RoleName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.IdentityManagement.Model.UpdateRoleRequest();
            
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.MaxSessionDuration != null)
            {
                request.MaxSessionDuration = cmdletContext.MaxSessionDuration.Value;
            }
            if (cmdletContext.MaxSigninSessionDuration != null)
            {
                request.MaxSigninSessionDuration = cmdletContext.MaxSigninSessionDuration.Value;
            }
            if (cmdletContext.ResetMaxSigninSessionDuration != null)
            {
                request.ResetMaxSigninSessionDuration = cmdletContext.ResetMaxSigninSessionDuration.Value;
            }
            if (cmdletContext.RoleName != null)
            {
                request.RoleName = cmdletContext.RoleName;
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
        
        private Amazon.IdentityManagement.Model.UpdateRoleResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.UpdateRoleRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "UpdateRole");
            try
            {
                return client.UpdateRoleAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.Int32? MaxSessionDuration { get; set; }
            public System.Int32? MaxSigninSessionDuration { get; set; }
            public System.Boolean? ResetMaxSigninSessionDuration { get; set; }
            public System.String RoleName { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.UpdateRoleResponse, UpdateIAMRoleCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
