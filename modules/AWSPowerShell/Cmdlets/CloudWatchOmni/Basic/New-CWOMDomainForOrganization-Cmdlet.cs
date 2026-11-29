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
    /// Creates an organization-scoped domain for the caller's AWS Organization. Only the
    /// organization's management account can call this operation.
    /// </summary>
    [Cmdlet("New", "CWOMDomainForOrganization", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.OrganizationDomain")]
    [AWSCmdlet("Calls the CloudWatch Omni CreateDomainForOrganization API operation.", Operation = new[] {"CreateDomainForOrganization"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.OrganizationDomain or Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.OrganizationDomain object.",
        "The service call response (type Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCWOMDomainForOrganizationCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DomainAccessRoleArn
        /// <summary>
        /// <para>
        /// The ARN of an IAM role in the management
        /// account used for domain access. You must create this role, and its trust policy must
        /// allow the service principal to assume it.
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
        public System.String DomainAccessRoleArn { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled
        /// <summary>
        /// <para>
        /// Whether Spaces in this domain may use Identity
        /// Center in a different Region.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled { get; set; }
        #endregion
        
        #region Parameter IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn
        /// <summary>
        /// <para>
        /// Identity Center instance ARN
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn { get; set; }
        #endregion
        
        #region Parameter IdentityProvider
        /// <summary>
        /// <para>
        /// The identity providers to configure
        /// for the domain.
        /// <para />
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
        [Alias("IdentityProviders")]
        public System.String[] IdentityProvider { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// A name that identifies the organization domain. Must
        /// be 3-63 characters: lowercase letters, numbers, and hyphens. It must begin and end
        /// with a letter or number and cannot contain consecutive hyphens.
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
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// The tags to associate with the domain.
        /// <para />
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
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// Idempotency token for safe retries. Repeated
        /// requests with the same token return the original result instead of creating a duplicate.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'OrganizationDomain'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "OrganizationDomain";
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
                nameof(this.Name),
                nameof(this.DomainAccessRoleArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CWOMDomainForOrganization (CreateDomainForOrganization)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse, NewCWOMDomainForOrganizationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.DomainAccessRoleArn = this.DomainAccessRoleArn;
            #if MODULAR
            if (this.DomainAccessRoleArn == null && ParameterWasBound(nameof(this.DomainAccessRoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainAccessRoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled = this.IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled;
            context.IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn = this.IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn;
            if (this.IdentityProvider != null)
            {
                context.IdentityProvider = new List<System.String>(this.IdentityProvider);
            }
            #if MODULAR
            if (this.IdentityProvider == null && ParameterWasBound(nameof(this.IdentityProvider)))
            {
                WriteWarning("You are passing $null as a value for parameter IdentityProvider which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.DomainAccessRoleArn != null)
            {
                request.DomainAccessRoleArn = cmdletContext.DomainAccessRoleArn;
            }
            
             // populate IdentityProviderConfiguration
            var requestIdentityProviderConfigurationIsNull = true;
            request.IdentityProviderConfiguration = new Amazon.CloudWatchOmni.Model.IdentityProviderConfiguration();
            Amazon.CloudWatchOmni.Model.IdentityCenterConfiguration requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration = null;
            
             // populate IdentityCenterConfiguration
            var requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfigurationIsNull = true;
            requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration = new Amazon.CloudWatchOmni.Model.IdentityCenterConfiguration();
            System.String requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn = null;
            if (cmdletContext.IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn != null)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn = cmdletContext.IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn;
            }
            if (requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn != null)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration.IdentityCenterInstanceArn = requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn;
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfigurationIsNull = false;
            }
            Amazon.CloudWatchOmni.Model.IdentityCenterCrossRegionConfiguration requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration = null;
            
             // populate CrossRegionConfiguration
            var requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfigurationIsNull = true;
            requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration = new Amazon.CloudWatchOmni.Model.IdentityCenterCrossRegionConfiguration();
            System.Boolean? requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled = null;
            if (cmdletContext.IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled != null)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled = cmdletContext.IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled.Value;
            }
            if (requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled != null)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration.Enabled = requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled.Value;
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfigurationIsNull = false;
            }
             // determine if requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration should be set to null
            if (requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfigurationIsNull)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration = null;
            }
            if (requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration != null)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration.CrossRegionConfiguration = requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_identityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration;
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfigurationIsNull = false;
            }
             // determine if requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration should be set to null
            if (requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfigurationIsNull)
            {
                requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration = null;
            }
            if (requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration != null)
            {
                request.IdentityProviderConfiguration.IdentityCenterConfiguration = requestIdentityProviderConfiguration_identityProviderConfiguration_IdentityCenterConfiguration;
                requestIdentityProviderConfigurationIsNull = false;
            }
             // determine if request.IdentityProviderConfiguration should be set to null
            if (requestIdentityProviderConfigurationIsNull)
            {
                request.IdentityProviderConfiguration = null;
            }
            if (cmdletContext.IdentityProvider != null)
            {
                request.IdentityProviders = cmdletContext.IdentityProvider;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "CreateDomainForOrganization");
            try
            {
                return client.CreateDomainForOrganizationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DomainAccessRoleArn { get; set; }
            public System.Boolean? IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled { get; set; }
            public System.String IdentityProviderConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceArn { get; set; }
            public List<System.String> IdentityProvider { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.CreateDomainForOrganizationResponse, NewCWOMDomainForOrganizationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.OrganizationDomain;
        }
        
    }
}
