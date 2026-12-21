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
using Amazon.SecurityHub;
using Amazon.SecurityHub.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SHUB
{
    /// <summary>
    /// Updates a provider deployment. Specify only the parameters that you want to change.
    /// The update doesn't change the resources in your accounts. The changes apply the next
    /// time the deployment starts, when you call <c>StartProviderDeployment</c> or when Security
    /// Hub starts it automatically.
    /// 
    ///  
    /// <para>
    /// Only the Security Hub delegated administrator account can call this operation. You
    /// can't update a deployment if its status is <c>CAPABILITY_PROVISIONING_IN_PROGRESS</c>,
    /// <c>DEPLOYING</c>, <c>DELETING</c>, or <c>DELETE_FAILED</c>. For more information,
    /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-update.html#securityhub-v2-extended-plan-deployment-setup-update">Updating
    /// a deployment</a> in the <i>Security Hub User Guide</i>.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "SHUBProviderDeployment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse")]
    [AWSCmdlet("Calls the AWS SecurityHub UpdateProviderDeployment API operation.", Operation = new[] {"UpdateProviderDeployment"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse",
        "This cmdlet returns an Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse object containing multiple properties."
    )]
    public partial class UpdateSHUBProviderDeploymentCmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AutoDeploymentMode
        /// <summary>
        /// <para>
        /// <para>Specifies whether Security Hub starts the deployment automatically after the provider
        /// completes the provisioning. If you don't specify this parameter, the current mode
        /// doesn't change.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.AutoDeploymentMode")]
        public Amazon.SecurityHub.AutoDeploymentMode AutoDeploymentMode { get; set; }
        #endregion
        
        #region Parameter CrossAccountRoleArn
        /// <summary>
        /// <para>
        /// <para>The ARN of a role in the management account of your organization. Security Hub assumes
        /// this role by chaining from the deployment invoker role. If you don't specify this
        /// parameter, the current role doesn't change. If you specify it and the capability deploys
        /// from the management account, the list must contain one ARN in the management account
        /// of your organization. If the capability doesn't deploy from the management account,
        /// don't specify an ARN. For the account that each capability deploys from, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html#securityhub-v2-extended-plan-deployment-supported-products">Supported
        /// products</a> in the <i>Security Hub User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CrossAccountRoleArns")]
        public System.String[] CrossAccountRoleArn { get; set; }
        #endregion
        
        #region Parameter DeploymentId
        /// <summary>
        /// <para>
        /// <para>The identifier of the provider deployment to update.</para>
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
        public System.String DeploymentId { get; set; }
        #endregion
        
        #region Parameter DeploymentParameter
        /// <summary>
        /// <para>
        /// <para>Values for the parameters of the capability template, as key-value pairs. You can
        /// specify up to 100 parameters. Security Hub validates the parameters against the capability
        /// template version of the deployment. This list replaces all current deployment parameters.
        /// Include each parameter that you want to keep. If you don't specify this parameter,
        /// the current deployment parameters don't change. For the parameters of each capability,
        /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-setup.html#securityhub-v2-extended-plan-deployment-prereqs-provider-keys">Tenant
        /// data and deployment parameters</a> in the <i>Security Hub User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DeploymentParameters")]
        public Amazon.SecurityHub.Model.DeploymentParameter[] DeploymentParameter { get; set; }
        #endregion
        
        #region Parameter InvokerRoleArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the deployment invoker role. The principal that calls this operation must
        /// have <c>iam:PassRole</c> permission on this role. If you don't specify this parameter,
        /// the current role doesn't change. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-prereqs.html">Prerequisites
        /// for auto deployment of Extended plan products</a> in the <i>Security Hub User Guide</i>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String InvokerRoleArn { get; set; }
        #endregion
        
        #region Parameter DeploymentTargets_OrganizationalUnitId
        /// <summary>
        /// <para>
        /// <para>The IDs of the target OUs, or the ID of the organization root. If <c>TargetType</c>
        /// is <c>ALL_ACCOUNTS</c>, specify only the ID of the organization root (<c>r-*</c>).
        /// If <c>TargetType</c> is <c>ORGANIZATIONAL_UNITS</c>, specify 1–50 OU IDs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DeploymentTargets_OrganizationalUnitIds")]
        public System.String[] DeploymentTargets_OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter TargetRegion
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services Regions to deploy to. If the capability supports multiple
        /// Regions, specify 1–50 unique Regions. Otherwise, specify only the Region of the endpoint
        /// that you call. This list replaces the current Regions. If you don't specify this parameter,
        /// the current Regions don't change.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetRegions")]
        public System.String[] TargetRegion { get; set; }
        #endregion
        
        #region Parameter DeploymentTargets_TargetType
        /// <summary>
        /// <para>
        /// <para>The type of target. If the value is <c>ALL_ACCOUNTS</c>, the deployment targets all
        /// accounts in the organization. If the value is <c>ORGANIZATIONAL_UNITS</c>, the deployment
        /// targets the accounts in the OUs that you specify.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.DeploymentTargetType")]
        public Amazon.SecurityHub.DeploymentTargetType DeploymentTargets_TargetType { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to make sure that the operation
        /// completes no more than one time. If this token matches a previous request, Security
        /// Hub returns the result of the first request and doesn't perform the operation again.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DeploymentId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SHUBProviderDeployment (UpdateProviderDeployment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse, UpdateSHUBProviderDeploymentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AutoDeploymentMode = this.AutoDeploymentMode;
            context.ClientToken = this.ClientToken;
            if (this.CrossAccountRoleArn != null)
            {
                context.CrossAccountRoleArn = new List<System.String>(this.CrossAccountRoleArn);
            }
            context.DeploymentId = this.DeploymentId;
            #if MODULAR
            if (this.DeploymentId == null && ParameterWasBound(nameof(this.DeploymentId)))
            {
                WriteWarning("You are passing $null as a value for parameter DeploymentId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.DeploymentParameter != null)
            {
                context.DeploymentParameter = new List<Amazon.SecurityHub.Model.DeploymentParameter>(this.DeploymentParameter);
            }
            if (this.DeploymentTargets_OrganizationalUnitId != null)
            {
                context.DeploymentTargets_OrganizationalUnitId = new List<System.String>(this.DeploymentTargets_OrganizationalUnitId);
            }
            context.DeploymentTargets_TargetType = this.DeploymentTargets_TargetType;
            context.InvokerRoleArn = this.InvokerRoleArn;
            if (this.TargetRegion != null)
            {
                context.TargetRegion = new List<System.String>(this.TargetRegion);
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
            var request = new Amazon.SecurityHub.Model.UpdateProviderDeploymentRequest();
            
            if (cmdletContext.AutoDeploymentMode != null)
            {
                request.AutoDeploymentMode = cmdletContext.AutoDeploymentMode;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.CrossAccountRoleArn != null)
            {
                request.CrossAccountRoleArns = cmdletContext.CrossAccountRoleArn;
            }
            if (cmdletContext.DeploymentId != null)
            {
                request.DeploymentId = cmdletContext.DeploymentId;
            }
            if (cmdletContext.DeploymentParameter != null)
            {
                request.DeploymentParameters = cmdletContext.DeploymentParameter;
            }
            
             // populate DeploymentTargets
            var requestDeploymentTargetsIsNull = true;
            request.DeploymentTargets = new Amazon.SecurityHub.Model.DeploymentTargets();
            List<System.String> requestDeploymentTargets_deploymentTargets_OrganizationalUnitId = null;
            if (cmdletContext.DeploymentTargets_OrganizationalUnitId != null)
            {
                requestDeploymentTargets_deploymentTargets_OrganizationalUnitId = cmdletContext.DeploymentTargets_OrganizationalUnitId;
            }
            if (requestDeploymentTargets_deploymentTargets_OrganizationalUnitId != null)
            {
                request.DeploymentTargets.OrganizationalUnitIds = requestDeploymentTargets_deploymentTargets_OrganizationalUnitId;
                requestDeploymentTargetsIsNull = false;
            }
            Amazon.SecurityHub.DeploymentTargetType requestDeploymentTargets_deploymentTargets_TargetType = null;
            if (cmdletContext.DeploymentTargets_TargetType != null)
            {
                requestDeploymentTargets_deploymentTargets_TargetType = cmdletContext.DeploymentTargets_TargetType;
            }
            if (requestDeploymentTargets_deploymentTargets_TargetType != null)
            {
                request.DeploymentTargets.TargetType = requestDeploymentTargets_deploymentTargets_TargetType;
                requestDeploymentTargetsIsNull = false;
            }
             // determine if request.DeploymentTargets should be set to null
            if (requestDeploymentTargetsIsNull)
            {
                request.DeploymentTargets = null;
            }
            if (cmdletContext.InvokerRoleArn != null)
            {
                request.InvokerRoleArn = cmdletContext.InvokerRoleArn;
            }
            if (cmdletContext.TargetRegion != null)
            {
                request.TargetRegions = cmdletContext.TargetRegion;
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
        
        private Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.UpdateProviderDeploymentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "UpdateProviderDeployment");
            try
            {
                return client.UpdateProviderDeploymentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.SecurityHub.AutoDeploymentMode AutoDeploymentMode { get; set; }
            public System.String ClientToken { get; set; }
            public List<System.String> CrossAccountRoleArn { get; set; }
            public System.String DeploymentId { get; set; }
            public List<Amazon.SecurityHub.Model.DeploymentParameter> DeploymentParameter { get; set; }
            public List<System.String> DeploymentTargets_OrganizationalUnitId { get; set; }
            public Amazon.SecurityHub.DeploymentTargetType DeploymentTargets_TargetType { get; set; }
            public System.String InvokerRoleArn { get; set; }
            public List<System.String> TargetRegion { get; set; }
            public System.Func<Amazon.SecurityHub.Model.UpdateProviderDeploymentResponse, UpdateSHUBProviderDeploymentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
