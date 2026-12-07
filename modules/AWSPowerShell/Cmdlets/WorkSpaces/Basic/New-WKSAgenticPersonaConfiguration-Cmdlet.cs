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
using Amazon.WorkSpaces;
using Amazon.WorkSpaces.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.WKS
{
    /// <summary>
    /// Creates an Amazon WorkSpaces agentic persona configuration with the specified models,
    /// connectors, contexts, and enforced policies. The name must be unique among the persona
    /// configurations in your account.
    /// 
    ///  
    /// <para>
    /// If the name is in use, the operation returns <c>ConflictException</c>, and its <c>ResourceId</c>
    /// identifies the existing persona configuration. If you exceed the persona or tag limit,
    /// it returns <c>ServiceQuotaExceededException</c>.
    /// </para>
    /// </summary>
    [Cmdlet("New", "WKSAgenticPersonaConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Amazon WorkSpaces CreateAgenticPersonaConfiguration API operation.", Operation = new[] {"CreateAgenticPersonaConfiguration"}, SelectReturnType = typeof(Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse))]
    [AWSCmdletOutput("System.String or Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewWKSAgenticPersonaConfigurationCmdlet : AmazonWorkSpacesClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AgentEnforcedPolicyId
        /// <summary>
        /// <para>
        /// <para>The identifier of the agent-enforced policy to apply to WorkSpaces created with this
        /// configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AgentEnforcedPolicyId { get; set; }
        #endregion
        
        #region Parameter AgenticConnectorId
        /// <summary>
        /// <para>
        /// <para>The identifiers of the connectors to add to WorkSpaces created with this configuration.
        /// The connectors must be activated for your account.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgenticConnectorIds")]
        public System.String[] AgenticConnectorId { get; set; }
        #endregion
        
        #region Parameter AgenticContextId
        /// <summary>
        /// <para>
        /// <para>The identifiers of the contexts to add to WorkSpaces created with this configuration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgenticContextIds")]
        public System.String[] AgenticContextId { get; set; }
        #endregion
        
        #region Parameter AgenticManagementMode
        /// <summary>
        /// <para>
        /// <para>The management mode of WorkSpaces that you create with this persona configuration.
        /// The management mode specifies who manages the agent. Valid values:</para><ul><li><para><c>AMAZON_MANAGED</c> – WorkSpaces applies the configuration's models, connectors,
        /// contexts, and policies to the WorkSpace, and routes the agent's model requests through
        /// the WorkSpaces gateway.</para></li><li><para><c>SELF_MANAGED</c> – You manage how the agent is configured and used, and users
        /// sign in with the methods that you allow. WorkSpaces stores the configuration but doesn't
        /// apply any of it or use the WorkSpaces gateway. WorkSpaces that you create with this
        /// configuration don't enforce its WorkSpace-enforced or agent-enforced policies.</para></li></ul><para>If you don't specify a management mode, the persona configuration is <c>AMAZON_MANAGED</c>.</para><para>You can't change the management mode after you create the configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.WorkSpaces.AgenticManagementMode")]
        public Amazon.WorkSpaces.AgenticManagementMode AgenticManagementMode { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the persona configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter ModelId
        /// <summary>
        /// <para>
        /// <para>The identifiers of the models that WorkSpaces created with this configuration can
        /// use. Specify 1–25 models. The models must be on your account's model list.</para><para />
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
        [Alias("ModelIds")]
        public System.String[] ModelId { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the persona configuration.</para>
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
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to add to the persona configuration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.WorkSpaces.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter WorkspaceEnforcedPolicyId
        /// <summary>
        /// <para>
        /// <para>The identifier of the WorkSpace-enforced policy to apply to WorkSpaces created with
        /// this configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkspaceEnforcedPolicyId { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If this token matches a previous request with the
        /// same parameters, the service returns the result of that request and doesn't create
        /// another persona configuration.</para><para>If you reuse the token with different parameters, the operation returns <c>ValidationException</c>.
        /// If you deleted the persona configuration created with this token, the operation returns
        /// <c>ResourceNotFoundException</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'AgenticPersonaConfigurationId'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse).
        /// Specifying the name of a property of type Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "AgenticPersonaConfigurationId";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-WKSAgenticPersonaConfiguration (CreateAgenticPersonaConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse, NewWKSAgenticPersonaConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AgentEnforcedPolicyId = this.AgentEnforcedPolicyId;
            if (this.AgenticConnectorId != null)
            {
                context.AgenticConnectorId = new List<System.String>(this.AgenticConnectorId);
            }
            if (this.AgenticContextId != null)
            {
                context.AgenticContextId = new List<System.String>(this.AgenticContextId);
            }
            context.AgenticManagementMode = this.AgenticManagementMode;
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            if (this.ModelId != null)
            {
                context.ModelId = new List<System.String>(this.ModelId);
            }
            #if MODULAR
            if (this.ModelId == null && ParameterWasBound(nameof(this.ModelId)))
            {
                WriteWarning("You are passing $null as a value for parameter ModelId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
                context.Tag = new List<Amazon.WorkSpaces.Model.Tag>(this.Tag);
            }
            context.WorkspaceEnforcedPolicyId = this.WorkspaceEnforcedPolicyId;
            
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
            var request = new Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationRequest();
            
            if (cmdletContext.AgentEnforcedPolicyId != null)
            {
                request.AgentEnforcedPolicyId = cmdletContext.AgentEnforcedPolicyId;
            }
            if (cmdletContext.AgenticConnectorId != null)
            {
                request.AgenticConnectorIds = cmdletContext.AgenticConnectorId;
            }
            if (cmdletContext.AgenticContextId != null)
            {
                request.AgenticContextIds = cmdletContext.AgenticContextId;
            }
            if (cmdletContext.AgenticManagementMode != null)
            {
                request.AgenticManagementMode = cmdletContext.AgenticManagementMode;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.ModelId != null)
            {
                request.ModelIds = cmdletContext.ModelId;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.WorkspaceEnforcedPolicyId != null)
            {
                request.WorkspaceEnforcedPolicyId = cmdletContext.WorkspaceEnforcedPolicyId;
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
        
        private Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse CallAWSServiceOperation(IAmazonWorkSpaces client, Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon WorkSpaces", "CreateAgenticPersonaConfiguration");
            try
            {
                return client.CreateAgenticPersonaConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AgentEnforcedPolicyId { get; set; }
            public List<System.String> AgenticConnectorId { get; set; }
            public List<System.String> AgenticContextId { get; set; }
            public Amazon.WorkSpaces.AgenticManagementMode AgenticManagementMode { get; set; }
            public System.String ClientToken { get; set; }
            public System.String Description { get; set; }
            public List<System.String> ModelId { get; set; }
            public System.String Name { get; set; }
            public List<Amazon.WorkSpaces.Model.Tag> Tag { get; set; }
            public System.String WorkspaceEnforcedPolicyId { get; set; }
            public System.Func<Amazon.WorkSpaces.Model.CreateAgenticPersonaConfigurationResponse, NewWKSAgenticPersonaConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.AgenticPersonaConfigurationId;
        }
        
    }
}
