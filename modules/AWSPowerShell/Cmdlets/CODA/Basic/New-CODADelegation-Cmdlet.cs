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
    /// Offers a package of capabilities to a customer account, or to an organization or organizational
    /// units (OUs) in Organizations. Your account must have an eligible Amazon Web Services
    /// Support plan; otherwise, the operation fails with <c>AccessDeniedException</c>. The
    /// delegation starts in <c>REQUESTED</c> status. If the customer does not accept or reject
    /// it within 7 days, it moves to <c>REQUEST_EXPIRED</c>. If the request would exceed
    /// your quota for pending delegations, or for the rate of delegations offered to the
    /// same target account, the operation fails with <c>ServiceQuotaExceededException</c>.
    /// </summary>
    [Cmdlet("New", "CODADelegation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CODA.Model.DelegationDetail")]
    [AWSCmdlet("Calls the AWS IAM CODA CreateDelegation API operation.", Operation = new[] {"CreateDelegation"}, SelectReturnType = typeof(Amazon.CODA.Model.CreateDelegationResponse))]
    [AWSCmdletOutput("Amazon.CODA.Model.DelegationDetail or Amazon.CODA.Model.CreateDelegationResponse",
        "This cmdlet returns an Amazon.CODA.Model.DelegationDetail object.",
        "The service call response (type Amazon.CODA.Model.CreateDelegationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCODADelegationCmdlet : AmazonCODAClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Target_Account
        /// <summary>
        /// <para>
        /// <para>A single customer account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Account { get; set; }
        #endregion
        
        #region Parameter CapabilityParameter
        /// <summary>
        /// <para>
        /// <para>Per-capability inputs for the package's capabilities, one entry per capability, keyed
        /// by capability ARN. An entry can set parameter values and a <c>RoleName</c> to use
        /// for the capability in place of its <c>DefaultRoleName</c>. An entry that sets neither
        /// has no effect.</para><para />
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
        
        #region Parameter DefaultAccessGroupArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the access group that capability grants are associated with when the delegation
        /// is accepted. You must own the access group.</para>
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
        public System.String DefaultAccessGroupArn { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the delegation, shown to the customer.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter ExpiresAt
        /// <summary>
        /// <para>
        /// <para>The date and time when the delegation and its grants expire. The value must be at
        /// least 8 days after the request and no later than 23:59:59 UTC on the date 3 calendar
        /// years after the UTC date of the request (February 28 for a request on February 29).
        /// Both bounds are inclusive.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.DateTime? ExpiresAt { get; set; }
        #endregion
        
        #region Parameter Target_Organization_ManagementAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the organization's management account. The delegation can be accepted
        /// only from this account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_Organization_ManagementAccountId { get; set; }
        #endregion
        
        #region Parameter Target_OrganizationalUnits_ManagementAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the organization's management account. The delegation can be accepted
        /// only from this account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Target_OrganizationalUnits_ManagementAccountId { get; set; }
        #endregion
        
        #region Parameter Message
        /// <summary>
        /// <para>
        /// <para>A message delivered to the customer with the offer.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Message { get; set; }
        #endregion
        
        #region Parameter Target_OrganizationalUnits_OrganizationalUnitId
        /// <summary>
        /// <para>
        /// <para>The IDs of the organizational units (OUs) that the delegation targets. Specify at
        /// least one, each only once. Every OU must belong to the organization whose management
        /// account is <c>ManagementAccountId</c>; otherwise, the delegation cannot be accepted.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Target_OrganizationalUnits_OrganizationalUnitIds")]
        public System.String[] Target_OrganizationalUnits_OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter PackageArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the package to delegate. You must own the package.</para>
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
        public System.String PackageArn { get; set; }
        #endregion
        
        #region Parameter RoleTag
        /// <summary>
        /// <para>
        /// <para>The tags to apply to the IAM roles provisioned in linked accounts. Tag keys cannot
        /// begin with <c>aws:</c> or <c>coda:</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoleTags")]
        public System.Collections.Hashtable RoleTag { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to attach to the delegation.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter TargetName
        /// <summary>
        /// <para>
        /// <para>A label that you assign to the delegation's target, such as the customer's name. It
        /// cannot be changed after creation.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetName { get; set; }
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CODA.Model.CreateDelegationResponse).
        /// Specifying the name of a property of type Amazon.CODA.Model.CreateDelegationResponse will result in that property being returned.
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.DefaultAccessGroupArn),
                nameof(this.PackageArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CODADelegation (CreateDelegation)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CODA.Model.CreateDelegationResponse, NewCODADelegationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.CapabilityParameter != null)
            {
                context.CapabilityParameter = new List<Amazon.CODA.Model.DelegationCapabilityParameter>(this.CapabilityParameter);
            }
            context.ClientToken = this.ClientToken;
            context.DefaultAccessGroupArn = this.DefaultAccessGroupArn;
            #if MODULAR
            if (this.DefaultAccessGroupArn == null && ParameterWasBound(nameof(this.DefaultAccessGroupArn)))
            {
                WriteWarning("You are passing $null as a value for parameter DefaultAccessGroupArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Description = this.Description;
            context.ExpiresAt = this.ExpiresAt;
            #if MODULAR
            if (this.ExpiresAt == null && ParameterWasBound(nameof(this.ExpiresAt)))
            {
                WriteWarning("You are passing $null as a value for parameter ExpiresAt which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Message = this.Message;
            context.PackageArn = this.PackageArn;
            #if MODULAR
            if (this.PackageArn == null && ParameterWasBound(nameof(this.PackageArn)))
            {
                WriteWarning("You are passing $null as a value for parameter PackageArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.RoleTag != null)
            {
                context.RoleTag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.RoleTag.Keys)
                {
                    context.RoleTag.Add((String)hashKey, (System.String)(this.RoleTag[hashKey]));
                }
            }
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.Target_Account = this.Target_Account;
            context.Target_Organization_ManagementAccountId = this.Target_Organization_ManagementAccountId;
            context.Target_OrganizationalUnits_ManagementAccountId = this.Target_OrganizationalUnits_ManagementAccountId;
            if (this.Target_OrganizationalUnits_OrganizationalUnitId != null)
            {
                context.Target_OrganizationalUnits_OrganizationalUnitId = new List<System.String>(this.Target_OrganizationalUnits_OrganizationalUnitId);
            }
            context.TargetName = this.TargetName;
            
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
            var request = new Amazon.CODA.Model.CreateDelegationRequest();
            
            if (cmdletContext.CapabilityParameter != null)
            {
                request.CapabilityParameters = cmdletContext.CapabilityParameter;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DefaultAccessGroupArn != null)
            {
                request.DefaultAccessGroupArn = cmdletContext.DefaultAccessGroupArn;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.ExpiresAt != null)
            {
                request.ExpiresAt = cmdletContext.ExpiresAt.Value;
            }
            if (cmdletContext.Message != null)
            {
                request.Message = cmdletContext.Message;
            }
            if (cmdletContext.PackageArn != null)
            {
                request.PackageArn = cmdletContext.PackageArn;
            }
            if (cmdletContext.RoleTag != null)
            {
                request.RoleTags = cmdletContext.RoleTag;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate Target
            var requestTargetIsNull = true;
            request.Target = new Amazon.CODA.Model.DelegationTarget();
            System.String requestTarget_target_Account = null;
            if (cmdletContext.Target_Account != null)
            {
                requestTarget_target_Account = cmdletContext.Target_Account;
            }
            if (requestTarget_target_Account != null)
            {
                request.Target.Account = requestTarget_target_Account;
                requestTargetIsNull = false;
            }
            Amazon.CODA.Model.OrganizationTarget requestTarget_target_Organization = null;
            
             // populate Organization
            var requestTarget_target_OrganizationIsNull = true;
            requestTarget_target_Organization = new Amazon.CODA.Model.OrganizationTarget();
            System.String requestTarget_target_Organization_target_Organization_ManagementAccountId = null;
            if (cmdletContext.Target_Organization_ManagementAccountId != null)
            {
                requestTarget_target_Organization_target_Organization_ManagementAccountId = cmdletContext.Target_Organization_ManagementAccountId;
            }
            if (requestTarget_target_Organization_target_Organization_ManagementAccountId != null)
            {
                requestTarget_target_Organization.ManagementAccountId = requestTarget_target_Organization_target_Organization_ManagementAccountId;
                requestTarget_target_OrganizationIsNull = false;
            }
             // determine if requestTarget_target_Organization should be set to null
            if (requestTarget_target_OrganizationIsNull)
            {
                requestTarget_target_Organization = null;
            }
            if (requestTarget_target_Organization != null)
            {
                request.Target.Organization = requestTarget_target_Organization;
                requestTargetIsNull = false;
            }
            Amazon.CODA.Model.OrganizationalUnitsTarget requestTarget_target_OrganizationalUnits = null;
            
             // populate OrganizationalUnits
            var requestTarget_target_OrganizationalUnitsIsNull = true;
            requestTarget_target_OrganizationalUnits = new Amazon.CODA.Model.OrganizationalUnitsTarget();
            System.String requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_ManagementAccountId = null;
            if (cmdletContext.Target_OrganizationalUnits_ManagementAccountId != null)
            {
                requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_ManagementAccountId = cmdletContext.Target_OrganizationalUnits_ManagementAccountId;
            }
            if (requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_ManagementAccountId != null)
            {
                requestTarget_target_OrganizationalUnits.ManagementAccountId = requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_ManagementAccountId;
                requestTarget_target_OrganizationalUnitsIsNull = false;
            }
            List<System.String> requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_OrganizationalUnitId = null;
            if (cmdletContext.Target_OrganizationalUnits_OrganizationalUnitId != null)
            {
                requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_OrganizationalUnitId = cmdletContext.Target_OrganizationalUnits_OrganizationalUnitId;
            }
            if (requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_OrganizationalUnitId != null)
            {
                requestTarget_target_OrganizationalUnits.OrganizationalUnitIds = requestTarget_target_OrganizationalUnits_target_OrganizationalUnits_OrganizationalUnitId;
                requestTarget_target_OrganizationalUnitsIsNull = false;
            }
             // determine if requestTarget_target_OrganizationalUnits should be set to null
            if (requestTarget_target_OrganizationalUnitsIsNull)
            {
                requestTarget_target_OrganizationalUnits = null;
            }
            if (requestTarget_target_OrganizationalUnits != null)
            {
                request.Target.OrganizationalUnits = requestTarget_target_OrganizationalUnits;
                requestTargetIsNull = false;
            }
             // determine if request.Target should be set to null
            if (requestTargetIsNull)
            {
                request.Target = null;
            }
            if (cmdletContext.TargetName != null)
            {
                request.TargetName = cmdletContext.TargetName;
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
        
        private Amazon.CODA.Model.CreateDelegationResponse CallAWSServiceOperation(IAmazonCODA client, Amazon.CODA.Model.CreateDelegationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CODA", "CreateDelegation");
            try
            {
                return client.CreateDelegationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.CODA.Model.DelegationCapabilityParameter> CapabilityParameter { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DefaultAccessGroupArn { get; set; }
            public System.String Description { get; set; }
            public System.DateTime? ExpiresAt { get; set; }
            public System.String Message { get; set; }
            public System.String PackageArn { get; set; }
            public Dictionary<System.String, System.String> RoleTag { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String Target_Account { get; set; }
            public System.String Target_Organization_ManagementAccountId { get; set; }
            public System.String Target_OrganizationalUnits_ManagementAccountId { get; set; }
            public List<System.String> Target_OrganizationalUnits_OrganizationalUnitId { get; set; }
            public System.String TargetName { get; set; }
            public System.Func<Amazon.CODA.Model.CreateDelegationResponse, NewCODADelegationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Delegation;
        }
        
    }
}
