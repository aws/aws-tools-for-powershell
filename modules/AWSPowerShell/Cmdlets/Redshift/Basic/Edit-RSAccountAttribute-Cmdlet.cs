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
using Amazon.Redshift;
using Amazon.Redshift.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RS
{
    /// <summary>
    /// Modifies the account-level settings for Amazon Redshift in the current Amazon Web
    /// Services Region. Account-level settings are the default for provisioned clusters and
    /// Redshift Serverless namespaces in the Region that don't override them.
    /// </summary>
    [Cmdlet("Edit", "RSAccountAttribute", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Redshift.Model.AccountIdentityConfiguration")]
    [AWSCmdlet("Calls the Amazon Redshift ModifyAccountAttributes API operation.", Operation = new[] {"ModifyAccountAttributes"}, SelectReturnType = typeof(Amazon.Redshift.Model.ModifyAccountAttributesResponse))]
    [AWSCmdletOutput("Amazon.Redshift.Model.AccountIdentityConfiguration or Amazon.Redshift.Model.ModifyAccountAttributesResponse",
        "This cmdlet returns an Amazon.Redshift.Model.AccountIdentityConfiguration object.",
        "The service call response (type Amazon.Redshift.Model.ModifyAccountAttributesResponse) can be returned by specifying '-Select *'."
    )]
    public partial class EditRSAccountAttributeCmdlet : AmazonRedshiftClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter IdentityConfiguration_IdentityFederation_Mode
        /// <summary>
        /// <para>
        /// <para>The identity federation mode for the account, which determines how a TIP for IAM federated
        /// user's login is handled. This is the default mode for provisioned clusters and Redshift
        /// Serverless namespaces in the Region that don't override it.</para><para>Default: <c>DEFAULT</c></para><para>Valid values are:</para><ul><li><para><c>DEFAULT</c> – Preserves existing IAM role-based access and records the IAM federated
        /// user's subject in <a href="https://docs.aws.amazon.com/redshift/latest/dg/r_STL_CONNECTION_LOG.html">STL_CONNECTION_LOG</a>.
        /// If the IAM role has no database user, the federated user logs in as the database user
        /// with the same name, which is created if it doesn't exist. The login fails if that
        /// database user exists but is not enabled for federation. Does not associate IdP groups
        /// with database roles.</para></li><li><para><c>FEDERATED</c> – Logs the IAM federated user in as the database user with the same
        /// name, or creates that user if none exists. Does not associate IdP groups with database
        /// roles.</para></li><li><para><c>FEDERATED_WITH_GROUPS</c> – Everything in <c>FEDERATED</c>. In addition, associates
        /// each IdP group with the existing database role with the same name. Associates a group
        /// with a system-defined role only if the system roles federation setting allows it.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        [AWSConstantClassSource("Amazon.Redshift.IdentityFederationValue")]
        public Amazon.Redshift.IdentityFederationValue IdentityConfiguration_IdentityFederation_Mode { get; set; }
        #endregion
        
        #region Parameter IdentityConfiguration_SystemRolesFederation_Role
        /// <summary>
        /// <para>
        /// <para>The Amazon Redshift system-defined roles that an identity provider (IdP) group can
        /// grant to a TIP for IAM federated user with groups. An empty list means no system-defined
        /// roles. For the available roles, see <a href="https://docs.aws.amazon.com/redshift/latest/dg/r_roles-default.html">System-defined
        /// roles</a> in the Amazon Redshift Database Developer Guide.</para><para>Default: no system-defined roles</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("IdentityConfiguration_SystemRolesFederation_Roles")]
        public System.String[] IdentityConfiguration_SystemRolesFederation_Role { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'IdentityConfiguration'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Redshift.Model.ModifyAccountAttributesResponse).
        /// Specifying the name of a property of type Amazon.Redshift.Model.ModifyAccountAttributesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "IdentityConfiguration";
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Edit-RSAccountAttribute (ModifyAccountAttributes)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Redshift.Model.ModifyAccountAttributesResponse, EditRSAccountAttributeCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.IdentityConfiguration_IdentityFederation_Mode = this.IdentityConfiguration_IdentityFederation_Mode;
            if (this.IdentityConfiguration_SystemRolesFederation_Role != null)
            {
                context.IdentityConfiguration_SystemRolesFederation_Role = new List<System.String>(this.IdentityConfiguration_SystemRolesFederation_Role);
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
            var request = new Amazon.Redshift.Model.ModifyAccountAttributesRequest();
            
            
             // populate IdentityConfiguration
            var requestIdentityConfigurationIsNull = true;
            request.IdentityConfiguration = new Amazon.Redshift.Model.AccountIdentityConfiguration();
            Amazon.Redshift.Model.AccountIdentityFederation requestIdentityConfiguration_identityConfiguration_IdentityFederation = null;
            
             // populate IdentityFederation
            var requestIdentityConfiguration_identityConfiguration_IdentityFederationIsNull = true;
            requestIdentityConfiguration_identityConfiguration_IdentityFederation = new Amazon.Redshift.Model.AccountIdentityFederation();
            Amazon.Redshift.IdentityFederationValue requestIdentityConfiguration_identityConfiguration_IdentityFederation_identityConfiguration_IdentityFederation_Mode = null;
            if (cmdletContext.IdentityConfiguration_IdentityFederation_Mode != null)
            {
                requestIdentityConfiguration_identityConfiguration_IdentityFederation_identityConfiguration_IdentityFederation_Mode = cmdletContext.IdentityConfiguration_IdentityFederation_Mode;
            }
            if (requestIdentityConfiguration_identityConfiguration_IdentityFederation_identityConfiguration_IdentityFederation_Mode != null)
            {
                requestIdentityConfiguration_identityConfiguration_IdentityFederation.Mode = requestIdentityConfiguration_identityConfiguration_IdentityFederation_identityConfiguration_IdentityFederation_Mode;
                requestIdentityConfiguration_identityConfiguration_IdentityFederationIsNull = false;
            }
             // determine if requestIdentityConfiguration_identityConfiguration_IdentityFederation should be set to null
            if (requestIdentityConfiguration_identityConfiguration_IdentityFederationIsNull)
            {
                requestIdentityConfiguration_identityConfiguration_IdentityFederation = null;
            }
            if (requestIdentityConfiguration_identityConfiguration_IdentityFederation != null)
            {
                request.IdentityConfiguration.IdentityFederation = requestIdentityConfiguration_identityConfiguration_IdentityFederation;
                requestIdentityConfigurationIsNull = false;
            }
            Amazon.Redshift.Model.AccountSystemRolesFederation requestIdentityConfiguration_identityConfiguration_SystemRolesFederation = null;
            
             // populate SystemRolesFederation
            var requestIdentityConfiguration_identityConfiguration_SystemRolesFederationIsNull = true;
            requestIdentityConfiguration_identityConfiguration_SystemRolesFederation = new Amazon.Redshift.Model.AccountSystemRolesFederation();
            List<System.String> requestIdentityConfiguration_identityConfiguration_SystemRolesFederation_identityConfiguration_SystemRolesFederation_Role = null;
            if (cmdletContext.IdentityConfiguration_SystemRolesFederation_Role != null)
            {
                requestIdentityConfiguration_identityConfiguration_SystemRolesFederation_identityConfiguration_SystemRolesFederation_Role = cmdletContext.IdentityConfiguration_SystemRolesFederation_Role;
            }
            if (requestIdentityConfiguration_identityConfiguration_SystemRolesFederation_identityConfiguration_SystemRolesFederation_Role != null)
            {
                requestIdentityConfiguration_identityConfiguration_SystemRolesFederation.Roles = requestIdentityConfiguration_identityConfiguration_SystemRolesFederation_identityConfiguration_SystemRolesFederation_Role;
                requestIdentityConfiguration_identityConfiguration_SystemRolesFederationIsNull = false;
            }
             // determine if requestIdentityConfiguration_identityConfiguration_SystemRolesFederation should be set to null
            if (requestIdentityConfiguration_identityConfiguration_SystemRolesFederationIsNull)
            {
                requestIdentityConfiguration_identityConfiguration_SystemRolesFederation = null;
            }
            if (requestIdentityConfiguration_identityConfiguration_SystemRolesFederation != null)
            {
                request.IdentityConfiguration.SystemRolesFederation = requestIdentityConfiguration_identityConfiguration_SystemRolesFederation;
                requestIdentityConfigurationIsNull = false;
            }
             // determine if request.IdentityConfiguration should be set to null
            if (requestIdentityConfigurationIsNull)
            {
                request.IdentityConfiguration = null;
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
        
        private Amazon.Redshift.Model.ModifyAccountAttributesResponse CallAWSServiceOperation(IAmazonRedshift client, Amazon.Redshift.Model.ModifyAccountAttributesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Redshift", "ModifyAccountAttributes");
            try
            {
                return client.ModifyAccountAttributesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.Redshift.IdentityFederationValue IdentityConfiguration_IdentityFederation_Mode { get; set; }
            public List<System.String> IdentityConfiguration_SystemRolesFederation_Role { get; set; }
            public System.Func<Amazon.Redshift.Model.ModifyAccountAttributesResponse, EditRSAccountAttributeCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.IdentityConfiguration;
        }
        
    }
}
