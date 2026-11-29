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
using Amazon.CloudWatchOmni;
using Amazon.CloudWatchOmni.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CWOM
{
    /// <summary>
    /// Creates the IAM roles that an organization member account needs before a space can
    /// be set up in it: the provisioning role, the space data access role, and the dataset
    /// integration role. It also creates an AgentCore evaluation role when `agentCoreEvaluationRoleConfiguration`
    /// is set. The provisioning role is reused when it already exists in the target account.
    /// The other roles are created once per `clientToken`: retrying with the same token and
    /// input returns the same roles. The caller must be the organization's management account
    /// or a delegated administrator with an access grant on the organization domain. The
    /// target account must be an active member of the same organization as the domain, and
    /// must not be the management account. Fails with ServiceQuotaExceededException when
    /// the target member account already has the maximum number of roles of a type the call
    /// creates, or has reached an IAM quota.
    /// </summary>
    [Cmdlet("New", "CWOMProvisioningRolesForOrganization", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse")]
    [AWSCmdlet("Calls the CloudWatch Omni CreateProvisioningRolesForOrganization API operation.", Operation = new[] {"CreateProvisioningRolesForOrganization"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse object containing multiple properties."
    )]
    public partial class NewCWOMProvisioningRolesForOrganizationCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentCoreEvaluationRoleConfiguration
        /// <summary>
        /// <para>
        /// Settings for the
        /// AgentCore evaluation role. Omit this to create none.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.CloudWatchOmni.Model.AgentCoreEvaluationRoleConfiguration AgentCoreEvaluationRoleConfiguration { get; set; }
        #endregion
        
        #region Parameter DomainId
        /// <summary>
        /// <para>
        /// The ID of the organization domain.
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
        public System.String DomainId { get; set; }
        #endregion
        
        #region Parameter SpaceDataAccessRoleConfiguration_IncludePolicy
        /// <summary>
        /// <para>
        /// Optional AWS managed policies to attach
        /// to the space data access role. Omit or leave empty for none.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SpaceDataAccessRoleConfiguration_IncludePolicies")]
        public System.String[] SpaceDataAccessRoleConfiguration_IncludePolicy { get; set; }
        #endregion
        
        #region Parameter TargetAccountId
        /// <summary>
        /// <para>
        /// The ID of the member account to create
        /// the roles in.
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
        public System.String TargetAccountId { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// A unique token that makes retries create a
        /// single set of roles. Reusing a token with different input is an error. A concurrent
        /// request with the same token returns a ConflictException and can be retried.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse will result in that property being returned.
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.DomainId),
                nameof(this.TargetAccountId)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CWOMProvisioningRolesForOrganization (CreateProvisioningRolesForOrganization)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse, NewCWOMProvisioningRolesForOrganizationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentCoreEvaluationRoleConfiguration = this.AgentCoreEvaluationRoleConfiguration;
            context.ClientToken = this.ClientToken;
            context.DomainId = this.DomainId;
            #if MODULAR
            if (this.DomainId == null && ParameterWasBound(nameof(this.DomainId)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.SpaceDataAccessRoleConfiguration_IncludePolicy != null)
            {
                context.SpaceDataAccessRoleConfiguration_IncludePolicy = new List<System.String>(this.SpaceDataAccessRoleConfiguration_IncludePolicy);
            }
            context.TargetAccountId = this.TargetAccountId;
            #if MODULAR
            if (this.TargetAccountId == null && ParameterWasBound(nameof(this.TargetAccountId)))
            {
                WriteWarning("You are passing $null as a value for parameter TargetAccountId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationRequest();
            
            if (cmdletContext.AgentCoreEvaluationRoleConfiguration != null)
            {
                request.AgentCoreEvaluationRoleConfiguration = cmdletContext.AgentCoreEvaluationRoleConfiguration;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DomainId != null)
            {
                request.DomainId = cmdletContext.DomainId;
            }
            
             // populate SpaceDataAccessRoleConfiguration
            var requestSpaceDataAccessRoleConfigurationIsNull = true;
            request.SpaceDataAccessRoleConfiguration = new Amazon.CloudWatchOmni.Model.SpaceDataAccessRoleConfiguration();
            List<System.String> requestSpaceDataAccessRoleConfiguration_spaceDataAccessRoleConfiguration_IncludePolicy = null;
            if (cmdletContext.SpaceDataAccessRoleConfiguration_IncludePolicy != null)
            {
                requestSpaceDataAccessRoleConfiguration_spaceDataAccessRoleConfiguration_IncludePolicy = cmdletContext.SpaceDataAccessRoleConfiguration_IncludePolicy;
            }
            if (requestSpaceDataAccessRoleConfiguration_spaceDataAccessRoleConfiguration_IncludePolicy != null)
            {
                request.SpaceDataAccessRoleConfiguration.IncludePolicies = requestSpaceDataAccessRoleConfiguration_spaceDataAccessRoleConfiguration_IncludePolicy;
                requestSpaceDataAccessRoleConfigurationIsNull = false;
            }
             // determine if request.SpaceDataAccessRoleConfiguration should be set to null
            if (requestSpaceDataAccessRoleConfigurationIsNull)
            {
                request.SpaceDataAccessRoleConfiguration = null;
            }
            if (cmdletContext.TargetAccountId != null)
            {
                request.TargetAccountId = cmdletContext.TargetAccountId;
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
        
        private Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "CreateProvisioningRolesForOrganization");
            try
            {
                return client.CreateProvisioningRolesForOrganizationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.CloudWatchOmni.Model.AgentCoreEvaluationRoleConfiguration AgentCoreEvaluationRoleConfiguration { get; set; }
            public System.String ClientToken { get; set; }
            public System.String DomainId { get; set; }
            public List<System.String> SpaceDataAccessRoleConfiguration_IncludePolicy { get; set; }
            public System.String TargetAccountId { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.CreateProvisioningRolesForOrganizationResponse, NewCWOMProvisioningRolesForOrganizationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
