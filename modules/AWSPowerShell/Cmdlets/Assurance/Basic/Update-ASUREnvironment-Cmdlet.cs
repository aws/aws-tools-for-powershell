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
using Amazon.Assurance;
using Amazon.Assurance.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ASUR
{
    /// <summary>
    /// Updates a governance environment.
    /// </summary>
    [Cmdlet("Update", "ASUREnvironment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Assurance UpdateEnvironment API operation.", Operation = new[] {"UpdateEnvironment"}, SelectReturnType = typeof(Amazon.Assurance.Model.UpdateEnvironmentResponse))]
    [AWSCmdletOutput("None or Amazon.Assurance.Model.UpdateEnvironmentResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.Assurance.Model.UpdateEnvironmentResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateASUREnvironmentCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter OrganizationalUnitIds_Cleared
        /// <summary>
        /// <para>
        /// <para>Specifies whether to clear OU scoping and evaluate the entire organization.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? OrganizationalUnitIds_Cleared { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the environment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter IdentityStore_Disabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether to disable or remove identity store configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? IdentityStore_Disabled { get; set; }
        #endregion
        
        #region Parameter EnvironmentArn
        /// <summary>
        /// <para>
        /// <para>The ARN of this governance environment.</para>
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
        public System.String EnvironmentArn { get; set; }
        #endregion
        
        #region Parameter EnvironmentScope
        /// <summary>
        /// <para>
        /// <para>The set of AWS accounts this environment evaluates.</para><para>ORGANIZATION: convert the environment into an organization environment. Only valid
        /// when the environment is owned by the organization's management account and AWS Organizations
        /// trusted access for AWS Assurance is enabled; you must be in that organization. Idempotent
        /// when the scope is already ORGANIZATION.</para><para>SINGLE_ACCOUNT: revert the environment to evaluating only its own account. This operation
        /// is idempotent when the scope is already SINGLE_ACCOUNT. After this change, the environment
        /// no longer evaluates organization member accounts.</para><para>null or omitted: leaves the environment's scope unchanged.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Assurance.EnvironmentScope")]
        public Amazon.Assurance.EnvironmentScope EnvironmentScope { get; set; }
        #endregion
        
        #region Parameter IdentityStore_Config_IdentityCenterRole
        /// <summary>
        /// <para>
        /// <para>The IAM role assumed through Trusted Identity Propagation to issue temporary credentials
        /// for IAM Identity Center users. Trust policy must allow the AWS Assurance service principal
        /// to sts:AssumeRole and sts:SetContext.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityStore_Config_IdentityCenterRole { get; set; }
        #endregion
        
        #region Parameter IdentityStore_Config_InstanceArn
        /// <summary>
        /// <para>
        /// <para>The ARN of your IAM Identity Center instance.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityStore_Config_InstanceArn { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the AWS KMS key that encrypts evidence. To change the key, specify a new
        /// ARN. To remove the key, specify an empty string.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter OperatorRole
        /// <summary>
        /// <para>
        /// <para>The IAM role that AWS Assurance assumes to issue temporary credentials to operators
        /// who use your application. The role's trust policy must allow the AWS Assurance service
        /// principal to call <c>sts:AssumeRole</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OperatorRole { get; set; }
        #endregion
        
        #region Parameter OrganizationalUnitIds_OrganizationalUnitId
        /// <summary>
        /// <para>
        /// <para>The replacement list of organizational units. Accounts in nested organizational units
        /// under a listed organizational unit are included.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("OrganizationalUnitIds_OrganizationalUnitIds")]
        public System.String[] OrganizationalUnitIds_OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter Regions
        /// <summary>
        /// <para>
        /// <para>The AWS Regions to evaluate across. Replaces existing list. Send empty list to revert
        /// to all generally available Regions in the partition.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Regions { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.UpdateEnvironmentResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EnvironmentArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-ASUREnvironment (UpdateEnvironment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.UpdateEnvironmentResponse, UpdateASUREnvironmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Description = this.Description;
            context.EnvironmentArn = this.EnvironmentArn;
            #if MODULAR
            if (this.EnvironmentArn == null && ParameterWasBound(nameof(this.EnvironmentArn)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentScope = this.EnvironmentScope;
            context.IdentityStore_Config_IdentityCenterRole = this.IdentityStore_Config_IdentityCenterRole;
            context.IdentityStore_Config_InstanceArn = this.IdentityStore_Config_InstanceArn;
            context.IdentityStore_Disabled = this.IdentityStore_Disabled;
            context.KmsKeyArn = this.KmsKeyArn;
            context.OperatorRole = this.OperatorRole;
            context.OrganizationalUnitIds_Cleared = this.OrganizationalUnitIds_Cleared;
            if (this.OrganizationalUnitIds_OrganizationalUnitId != null)
            {
                context.OrganizationalUnitIds_OrganizationalUnitId = new List<System.String>(this.OrganizationalUnitIds_OrganizationalUnitId);
            }
            if (this.Regions != null)
            {
                context.Regions = new List<System.String>(this.Regions);
            }
            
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
            var request = new Amazon.Assurance.Model.UpdateEnvironmentRequest();
            
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.EnvironmentArn != null)
            {
                request.EnvironmentArn = cmdletContext.EnvironmentArn;
            }
            if (cmdletContext.EnvironmentScope != null)
            {
                request.EnvironmentScope = cmdletContext.EnvironmentScope;
            }
            
             // populate IdentityStore
            var requestIdentityStoreIsNull = true;
            request.IdentityStore = new Amazon.Assurance.Model.IdentityStoreUpdate();
            System.Boolean? requestIdentityStore_identityStore_Disabled = null;
            if (cmdletContext.IdentityStore_Disabled != null)
            {
                requestIdentityStore_identityStore_Disabled = cmdletContext.IdentityStore_Disabled.Value;
            }
            if (requestIdentityStore_identityStore_Disabled != null)
            {
                request.IdentityStore.Disabled = requestIdentityStore_identityStore_Disabled.Value;
                requestIdentityStoreIsNull = false;
            }
            Amazon.Assurance.Model.IdentityStoreConfig requestIdentityStore_identityStore_Config = null;
            
             // populate Config
            var requestIdentityStore_identityStore_ConfigIsNull = true;
            requestIdentityStore_identityStore_Config = new Amazon.Assurance.Model.IdentityStoreConfig();
            System.String requestIdentityStore_identityStore_Config_identityStore_Config_IdentityCenterRole = null;
            if (cmdletContext.IdentityStore_Config_IdentityCenterRole != null)
            {
                requestIdentityStore_identityStore_Config_identityStore_Config_IdentityCenterRole = cmdletContext.IdentityStore_Config_IdentityCenterRole;
            }
            if (requestIdentityStore_identityStore_Config_identityStore_Config_IdentityCenterRole != null)
            {
                requestIdentityStore_identityStore_Config.IdentityCenterRole = requestIdentityStore_identityStore_Config_identityStore_Config_IdentityCenterRole;
                requestIdentityStore_identityStore_ConfigIsNull = false;
            }
            System.String requestIdentityStore_identityStore_Config_identityStore_Config_InstanceArn = null;
            if (cmdletContext.IdentityStore_Config_InstanceArn != null)
            {
                requestIdentityStore_identityStore_Config_identityStore_Config_InstanceArn = cmdletContext.IdentityStore_Config_InstanceArn;
            }
            if (requestIdentityStore_identityStore_Config_identityStore_Config_InstanceArn != null)
            {
                requestIdentityStore_identityStore_Config.InstanceArn = requestIdentityStore_identityStore_Config_identityStore_Config_InstanceArn;
                requestIdentityStore_identityStore_ConfigIsNull = false;
            }
             // determine if requestIdentityStore_identityStore_Config should be set to null
            if (requestIdentityStore_identityStore_ConfigIsNull)
            {
                requestIdentityStore_identityStore_Config = null;
            }
            if (requestIdentityStore_identityStore_Config != null)
            {
                request.IdentityStore.Config = requestIdentityStore_identityStore_Config;
                requestIdentityStoreIsNull = false;
            }
             // determine if request.IdentityStore should be set to null
            if (requestIdentityStoreIsNull)
            {
                request.IdentityStore = null;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.OperatorRole != null)
            {
                request.OperatorRole = cmdletContext.OperatorRole;
            }
            
             // populate OrganizationalUnitIds
            var requestOrganizationalUnitIdsIsNull = true;
            request.OrganizationalUnitIds = new Amazon.Assurance.Model.OrganizationalUnitIdsUpdate();
            System.Boolean? requestOrganizationalUnitIds_organizationalUnitIds_Cleared = null;
            if (cmdletContext.OrganizationalUnitIds_Cleared != null)
            {
                requestOrganizationalUnitIds_organizationalUnitIds_Cleared = cmdletContext.OrganizationalUnitIds_Cleared.Value;
            }
            if (requestOrganizationalUnitIds_organizationalUnitIds_Cleared != null)
            {
                request.OrganizationalUnitIds.Cleared = requestOrganizationalUnitIds_organizationalUnitIds_Cleared.Value;
                requestOrganizationalUnitIdsIsNull = false;
            }
            List<System.String> requestOrganizationalUnitIds_organizationalUnitIds_OrganizationalUnitId = null;
            if (cmdletContext.OrganizationalUnitIds_OrganizationalUnitId != null)
            {
                requestOrganizationalUnitIds_organizationalUnitIds_OrganizationalUnitId = cmdletContext.OrganizationalUnitIds_OrganizationalUnitId;
            }
            if (requestOrganizationalUnitIds_organizationalUnitIds_OrganizationalUnitId != null)
            {
                request.OrganizationalUnitIds.OrganizationalUnitIds = requestOrganizationalUnitIds_organizationalUnitIds_OrganizationalUnitId;
                requestOrganizationalUnitIdsIsNull = false;
            }
             // determine if request.OrganizationalUnitIds should be set to null
            if (requestOrganizationalUnitIdsIsNull)
            {
                request.OrganizationalUnitIds = null;
            }
            if (cmdletContext.Regions != null)
            {
                request.Regions = cmdletContext.Regions;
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
        
        private Amazon.Assurance.Model.UpdateEnvironmentResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.UpdateEnvironmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "UpdateEnvironment");
            try
            {
                return client.UpdateEnvironmentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String EnvironmentArn { get; set; }
            public Amazon.Assurance.EnvironmentScope EnvironmentScope { get; set; }
            public System.String IdentityStore_Config_IdentityCenterRole { get; set; }
            public System.String IdentityStore_Config_InstanceArn { get; set; }
            public System.Boolean? IdentityStore_Disabled { get; set; }
            public System.String KmsKeyArn { get; set; }
            public System.String OperatorRole { get; set; }
            public System.Boolean? OrganizationalUnitIds_Cleared { get; set; }
            public List<System.String> OrganizationalUnitIds_OrganizationalUnitId { get; set; }
            public List<System.String> Regions { get; set; }
            public System.Func<Amazon.Assurance.Model.UpdateEnvironmentResponse, UpdateASUREnvironmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
