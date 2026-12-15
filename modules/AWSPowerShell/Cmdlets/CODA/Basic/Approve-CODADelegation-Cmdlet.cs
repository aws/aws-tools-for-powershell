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
using Amazon.CODA;
using Amazon.CODA.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CODA
{
    /// <summary>
    /// Accepts a delegation that was offered to your account or organization. Only the customer
    /// that the delegation targets can call this operation, and only while the delegation
    /// is <c>REQUESTED</c>. If the delegation is already <c>ACCEPTED</c>, the operation returns
    /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
    /// 
    ///  
    /// <para>
    /// You must have permission to create and view CloudFormation stacks and stack sets and
    /// to create the IAM CODA service-linked role in the target account. For an organization
    /// or OU target, you must call from the organization's management account and have permission
    /// to view the organization, list the accounts in each OU, and activate trusted access
    /// for CloudFormation StackSets, which this operation activates if it is not active.
    /// If provisioning cannot start, the operation fails with <c>ValidationException</c>
    /// or <c>ConflictException</c>. If acceptance would exceed the service provider's quota
    /// for active delegations, the operation fails with <c>ServiceQuotaExceededException</c>.
    /// In all cases, the delegation remains <c>REQUESTED</c>.
    /// </para><para>
    /// After acceptance, IAM CODA creates a capability grant for each capability in the delegated
    /// package in each account that the delegation covers, and associates the grants with
    /// the delegation's default access group.
    /// </para>
    /// </summary>
    [Cmdlet("Approve", "CODADelegation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CODA.Model.DelegationTransition")]
    [AWSCmdlet("Calls the AWS IAM CODA AcceptDelegation API operation.", Operation = new[] {"AcceptDelegation"}, SelectReturnType = typeof(Amazon.CODA.Model.AcceptDelegationResponse))]
    [AWSCmdletOutput("Amazon.CODA.Model.DelegationTransition or Amazon.CODA.Model.AcceptDelegationResponse",
        "This cmdlet returns an Amazon.CODA.Model.DelegationTransition object.",
        "The service call response (type Amazon.CODA.Model.AcceptDelegationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class ApproveCODADelegationCmdlet : AmazonCODAClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Acknowledgment
        /// <summary>
        /// <para>
        /// <para>The acknowledgments that you make when accepting the delegation. The list must contain
        /// <c>POLICY_AND_SCOPE_REVIEWED</c>; otherwise, the request fails. By providing this
        /// value, you confirm that you have reviewed the request description and the underlying
        /// policies, and that you understand the scope of access being granted. You understand
        /// that you are responsible for all actions taken by the delegated party using credentials
        /// issued under this delegation.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("Acknowledgments")]
        public System.String[] Acknowledgment { get; set; }
        #endregion
        
        #region Parameter CapabilityParameter
        /// <summary>
        /// <para>
        /// <para>Per-capability inputs, keyed by capability ARN. You can set only <c>RoleName</c>,
        /// which replaces the role name set on CreateDelegation. <c>RoleName</c> is required
        /// for a capability that provisions an IAM role and has no role name set, and is not
        /// allowed for a capability that provisions no IAM role. If an entry sets <c>Parameters</c>
        /// or sets neither member, the request fails.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CapabilityParameters")]
        public Amazon.CODA.Model.DelegationCapabilityParameter[] CapabilityParameter { get; set; }
        #endregion
        
        #region Parameter DelegationArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the delegation to accept.</para>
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
        public System.String DelegationArn { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Delegation'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CODA.Model.AcceptDelegationResponse).
        /// Specifying the name of a property of type Amazon.CODA.Model.AcceptDelegationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Delegation";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DelegationArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Approve-CODADelegation (AcceptDelegation)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CODA.Model.AcceptDelegationResponse, ApproveCODADelegationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Acknowledgment != null)
            {
                context.Acknowledgment = new List<System.String>(this.Acknowledgment);
            }
            #if MODULAR
            if (this.Acknowledgment == null && ParameterWasBound(nameof(this.Acknowledgment)))
            {
                WriteWarning("You are passing $null as a value for parameter Acknowledgment which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.CapabilityParameter != null)
            {
                context.CapabilityParameter = new List<Amazon.CODA.Model.DelegationCapabilityParameter>(this.CapabilityParameter);
            }
            context.ClientToken = this.ClientToken;
            context.DelegationArn = this.DelegationArn;
            #if MODULAR
            if (this.DelegationArn == null && ParameterWasBound(nameof(this.DelegationArn)))
            {
                WriteWarning("You are passing $null as a value for parameter DelegationArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CODA.Model.AcceptDelegationRequest();
            
            if (cmdletContext.Acknowledgment != null)
            {
                request.Acknowledgments = cmdletContext.Acknowledgment;
            }
            if (cmdletContext.CapabilityParameter != null)
            {
                request.CapabilityParameters = cmdletContext.CapabilityParameter;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DelegationArn != null)
            {
                request.DelegationArn = cmdletContext.DelegationArn;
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
        
        private Amazon.CODA.Model.AcceptDelegationResponse CallAWSServiceOperation(IAmazonCODA client, Amazon.CODA.Model.AcceptDelegationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CODA", "AcceptDelegation");
            try
            {
                return client.AcceptDelegationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> Acknowledgment { get; set; }
            public List<Amazon.CODA.Model.DelegationCapabilityParameter> CapabilityParameter { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DelegationArn { get; set; }
            public System.Func<Amazon.CODA.Model.AcceptDelegationResponse, ApproveCODADelegationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Delegation;
        }
        
    }
}
