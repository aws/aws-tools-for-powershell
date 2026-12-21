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
    /// Creates a provider deployment. A provider deployment is a configuration that you can
    /// deploy to the accounts in your organization. It deploys one capability of an Extended
    /// plan product.
    /// 
    ///  
    /// <para>
    /// Only the Security Hub delegated administrator account can call this operation. For
    /// more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
    /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
    /// </para>
    /// </summary>
    [Cmdlet("New", "SHUBProviderDeployment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityHub.Model.CreateProviderDeploymentResponse")]
    [AWSCmdlet("Calls the AWS SecurityHub CreateProviderDeployment API operation.", Operation = new[] {"CreateProviderDeployment"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.CreateProviderDeploymentResponse))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.CreateProviderDeploymentResponse",
        "This cmdlet returns an Amazon.SecurityHub.Model.CreateProviderDeploymentResponse object containing multiple properties."
    )]
    public partial class NewSHUBProviderDeploymentCmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AutoDeploymentMode
        /// <summary>
        /// <para>
        /// <para>Specifies whether Security Hub starts the deployment automatically. If the value is
        /// <c>ENABLED</c>, Security Hub starts the deployment after the provider completes the
        /// provisioning. If the value is <c>DISABLED</c>, you start the deployment with <c>StartProviderDeployment</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.AutoDeploymentMode")]
        public Amazon.SecurityHub.AutoDeploymentMode AutoDeploymentMode { get; set; }
        #endregion
        
        #region Parameter CapabilityId
        /// <summary>
        /// <para>
        /// <para>The identifier of the capability to include in the provider deployment. The capability
        /// must belong to the product of the tenant that you specify in <c>TenantId</c>. For
        /// the capabilities of each product, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html#securityhub-v2-extended-plan-deployment-supported-products">Supported
        /// products</a> in the <i>Security Hub User Guide</i>.</para>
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
        public System.String CapabilityId { get; set; }
        #endregion
        
        #region Parameter CrossAccountRoleArn
        /// <summary>
        /// <para>
        /// <para>The ARN of a role in the management account of your organization. Security Hub assumes
        /// this role by chaining from the deployment invoker role. If the capability deploys
        /// from the management account, you must specify this parameter. Otherwise, don't specify
        /// it. For the account that each capability deploys from, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html#securityhub-v2-extended-plan-deployment-supported-products">Supported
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
        
        #region Parameter DeploymentParameter
        /// <summary>
        /// <para>
        /// <para>Values for the parameters of the capability template, as key-value pairs. You can
        /// specify up to 100 parameters. Security Hub validates the parameters against the capability
        /// template. For the parameters of each capability, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-setup.html#securityhub-v2-extended-plan-deployment-prereqs-provider-keys">Tenant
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
        /// have <c>iam:PassRole</c> permission on this role. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-prereqs.html">Prerequisites
        /// for auto deployment of Extended plan products</a> in the <i>Security Hub User Guide</i>.</para>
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
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("DeploymentTargets_OrganizationalUnitIds")]
        public System.String[] DeploymentTargets_OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to add to the provider deployment.</para><para />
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
        
        #region Parameter TargetRegion
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services Regions to deploy to. If the capability supports multiple
        /// Regions, specify 1–50 unique Regions. Otherwise, specify only the Region of the endpoint
        /// that you call.</para><para />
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
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.SecurityHub.DeploymentTargetType")]
        public Amazon.SecurityHub.DeploymentTargetType DeploymentTargets_TargetType { get; set; }
        #endregion
        
        #region Parameter TenantId
        /// <summary>
        /// <para>
        /// <para>The identifier of the provider tenant to create the deployment for. The tenant must
        /// be in your account.</para>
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
        public System.String TenantId { get; set; }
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.CreateProviderDeploymentResponse).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.CreateProviderDeploymentResponse will result in that property being returned.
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
                nameof(this.CapabilityId),
                nameof(this.TenantId),
                nameof(this.InvokerRoleArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SHUBProviderDeployment (CreateProviderDeployment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.CreateProviderDeploymentResponse, NewSHUBProviderDeploymentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AutoDeploymentMode = this.AutoDeploymentMode;
            context.CapabilityId = this.CapabilityId;
            #if MODULAR
            if (this.CapabilityId == null && ParameterWasBound(nameof(this.CapabilityId)))
            {
                WriteWarning("You are passing $null as a value for parameter CapabilityId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            if (this.CrossAccountRoleArn != null)
            {
                context.CrossAccountRoleArn = new List<System.String>(this.CrossAccountRoleArn);
            }
            if (this.DeploymentParameter != null)
            {
                context.DeploymentParameter = new List<Amazon.SecurityHub.Model.DeploymentParameter>(this.DeploymentParameter);
            }
            if (this.DeploymentTargets_OrganizationalUnitId != null)
            {
                context.DeploymentTargets_OrganizationalUnitId = new List<System.String>(this.DeploymentTargets_OrganizationalUnitId);
            }
            #if MODULAR
            if (this.DeploymentTargets_OrganizationalUnitId == null && ParameterWasBound(nameof(this.DeploymentTargets_OrganizationalUnitId)))
            {
                WriteWarning("You are passing $null as a value for parameter DeploymentTargets_OrganizationalUnitId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DeploymentTargets_TargetType = this.DeploymentTargets_TargetType;
            #if MODULAR
            if (this.DeploymentTargets_TargetType == null && ParameterWasBound(nameof(this.DeploymentTargets_TargetType)))
            {
                WriteWarning("You are passing $null as a value for parameter DeploymentTargets_TargetType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.InvokerRoleArn = this.InvokerRoleArn;
            #if MODULAR
            if (this.InvokerRoleArn == null && ParameterWasBound(nameof(this.InvokerRoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter InvokerRoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            if (this.TargetRegion != null)
            {
                context.TargetRegion = new List<System.String>(this.TargetRegion);
            }
            #if MODULAR
            if (this.TargetRegion == null && ParameterWasBound(nameof(this.TargetRegion)))
            {
                WriteWarning("You are passing $null as a value for parameter TargetRegion which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.TenantId = this.TenantId;
            #if MODULAR
            if (this.TenantId == null && ParameterWasBound(nameof(this.TenantId)))
            {
                WriteWarning("You are passing $null as a value for parameter TenantId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SecurityHub.Model.CreateProviderDeploymentRequest();
            
            if (cmdletContext.AutoDeploymentMode != null)
            {
                request.AutoDeploymentMode = cmdletContext.AutoDeploymentMode;
            }
            if (cmdletContext.CapabilityId != null)
            {
                request.CapabilityId = cmdletContext.CapabilityId;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.CrossAccountRoleArn != null)
            {
                request.CrossAccountRoleArns = cmdletContext.CrossAccountRoleArn;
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
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.TargetRegion != null)
            {
                request.TargetRegions = cmdletContext.TargetRegion;
            }
            if (cmdletContext.TenantId != null)
            {
                request.TenantId = cmdletContext.TenantId;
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
        
        private Amazon.SecurityHub.Model.CreateProviderDeploymentResponse CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.CreateProviderDeploymentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "CreateProviderDeployment");
            try
            {
                return client.CreateProviderDeploymentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String CapabilityId { get; set; }
            public System.String ClientToken { get; set; }
            public List<System.String> CrossAccountRoleArn { get; set; }
            public List<Amazon.SecurityHub.Model.DeploymentParameter> DeploymentParameter { get; set; }
            public List<System.String> DeploymentTargets_OrganizationalUnitId { get; set; }
            public Amazon.SecurityHub.DeploymentTargetType DeploymentTargets_TargetType { get; set; }
            public System.String InvokerRoleArn { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public List<System.String> TargetRegion { get; set; }
            public System.String TenantId { get; set; }
            public System.Func<Amazon.SecurityHub.Model.CreateProviderDeploymentResponse, NewSHUBProviderDeploymentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
