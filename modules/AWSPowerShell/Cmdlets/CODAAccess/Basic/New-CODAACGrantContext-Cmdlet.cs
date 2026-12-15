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
using Amazon.CODAAccess;
using Amazon.CODAAccess.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CODAAC
{
    /// <summary>
    /// Returns a grant context for a capability grant. To assume the grant's role, call the
    /// STS AssumeRole operation with the grant context's <c>RoleArn</c> as the role to assume
    /// and its <c>ProvidedContext</c> as an entry in <c>ProvidedContexts</c>. You must have
    /// permission for <c>sts:AssumeRole</c> and <c>sts:SetContext</c> on the role.
    /// 
    ///  
    /// <para>
    /// The access group's resource policy must allow you, and the grant must be associated
    /// with the access group. The grant must be <c>ACTIVE</c> and of type <c>DELEGATION_AND_ACCESS</c>,
    /// and its delegation must be <c>ACCEPTED</c> and not about to expire. Otherwise, or
    /// if the access group or the grant does not exist or is not in your account, the operation
    /// fails with <c>AccessDeniedException</c>. The session context mapping of your account
    /// must set <c>Operator</c> and <c>OperatorEntity</c>, and both must resolve for the
    /// calling principal; otherwise, the operation fails with <c>ValidationException</c>.
    /// </para><para>
    /// The grant context is valid only for the calling principal and only for the role in
    /// its <c>RoleArn</c>. The session that you obtain lasts up to 1 hour and ends no later
    /// than the delegation's <c>ExpiresAt</c>. IAM CODA does not issue credentials, and a
    /// grant context does not guarantee that the role's trust policy allows you to assume
    /// the role. Each call returns a new grant context, and an unused grant context expires.
    /// </para>
    /// </summary>
    [Cmdlet("New", "CODAACGrantContext", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CODAAccess.Model.GrantContext")]
    [AWSCmdlet("Calls the AWS IAM CODA Access IssueGrantContext API operation.", Operation = new[] {"IssueGrantContext"}, SelectReturnType = typeof(Amazon.CODAAccess.Model.IssueGrantContextResponse))]
    [AWSCmdletOutput("Amazon.CODAAccess.Model.GrantContext or Amazon.CODAAccess.Model.IssueGrantContextResponse",
        "This cmdlet returns an Amazon.CODAAccess.Model.GrantContext object.",
        "The service call response (type Amazon.CODAAccess.Model.IssueGrantContextResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCODAACGrantContextCmdlet : AmazonCODAAccessClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessGroupArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the access group to issue the grant context for.</para>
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
        public System.String AccessGroupArn { get; set; }
        #endregion
        
        #region Parameter CapabilityGrantArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the capability grant to issue the grant context for.</para>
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
        public System.String CapabilityGrantArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'GrantContext'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CODAAccess.Model.IssueGrantContextResponse).
        /// Specifying the name of a property of type Amazon.CODAAccess.Model.IssueGrantContextResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "GrantContext";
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.AccessGroupArn),
                nameof(this.CapabilityGrantArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CODAACGrantContext (IssueGrantContext)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CODAAccess.Model.IssueGrantContextResponse, NewCODAACGrantContextCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AccessGroupArn = this.AccessGroupArn;
            #if MODULAR
            if (this.AccessGroupArn == null && ParameterWasBound(nameof(this.AccessGroupArn)))
            {
                WriteWarning("You are passing $null as a value for parameter AccessGroupArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CapabilityGrantArn = this.CapabilityGrantArn;
            #if MODULAR
            if (this.CapabilityGrantArn == null && ParameterWasBound(nameof(this.CapabilityGrantArn)))
            {
                WriteWarning("You are passing $null as a value for parameter CapabilityGrantArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CODAAccess.Model.IssueGrantContextRequest();
            
            if (cmdletContext.AccessGroupArn != null)
            {
                request.AccessGroupArn = cmdletContext.AccessGroupArn;
            }
            if (cmdletContext.CapabilityGrantArn != null)
            {
                request.CapabilityGrantArn = cmdletContext.CapabilityGrantArn;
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
        
        private Amazon.CODAAccess.Model.IssueGrantContextResponse CallAWSServiceOperation(IAmazonCODAAccess client, Amazon.CODAAccess.Model.IssueGrantContextRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CODA Access", "IssueGrantContext");
            try
            {
                return client.IssueGrantContextAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AccessGroupArn { get; set; }
            public System.String CapabilityGrantArn { get; set; }
            public System.Func<Amazon.CODAAccess.Model.IssueGrantContextResponse, NewCODAACGrantContextCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.GrantContext;
        }
        
    }
}
