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
    /// Grants permission to create a connectorV2 based on input parameters.
    /// 
    ///  
    /// <para>
    /// To create an Azure connector, the Security Hub Essentials plan must be enabled for
    /// your account. Otherwise, this operation returns an <c>AccessDeniedException</c>.
    /// </para>
    /// </summary>
    [Cmdlet("New", "SHUBConnectorV2", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.SecurityHub.Model.CreateConnectorV2Response")]
    [AWSCmdlet("Calls the AWS SecurityHub CreateConnectorV2 API operation.", Operation = new[] {"CreateConnectorV2"}, SelectReturnType = typeof(Amazon.SecurityHub.Model.CreateConnectorV2Response))]
    [AWSCmdletOutput("Amazon.SecurityHub.Model.CreateConnectorV2Response",
        "This cmdlet returns an Amazon.SecurityHub.Model.CreateConnectorV2Response object containing multiple properties."
    )]
    public partial class NewSHUBConnectorV2Cmdlet : AmazonSecurityHubClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Provider_Azure_AWSConfigConnectorArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the multi-cloud configuration connector used to establish the connection
        /// to Azure.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Provider_Azure_AWSConfigConnectorArn { get; set; }
        #endregion
        
        #region Parameter Provider_GCP_AWSConfigConnectorArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the multi-cloud configuration connector used to establish the connection
        /// to GCP.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Provider_GCP_AWSConfigConnectorArn { get; set; }
        #endregion
        
        #region Parameter Provider_Azure_AzureRegion
        /// <summary>
        /// <para>
        /// <para>The list of Azure regions to monitor.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_Azure_AzureRegions")]
        public System.String[] Provider_Azure_AzureRegion { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the connectorV2.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Provider_GCP_GCPRegion
        /// <summary>
        /// <para>
        /// <para>The list of GCP regions to monitor.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_GCP_GCPRegions")]
        public System.String[] Provider_GCP_GCPRegion { get; set; }
        #endregion
        
        #region Parameter ServiceNow_InstanceName
        /// <summary>
        /// <para>
        /// <para>The instance name of ServiceNow ITSM.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_ServiceNow_InstanceName")]
        public System.String ServiceNow_InstanceName { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of KMS key used to encrypt secrets for the connectorV2.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The unique name of the connectorV2.</para>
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
        
        #region Parameter JiraCloud_ProjectKey
        /// <summary>
        /// <para>
        /// <para>The project key for a JiraCloud instance.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_JiraCloud_ProjectKey")]
        public System.String JiraCloud_ProjectKey { get; set; }
        #endregion
        
        #region Parameter Provider_Azure_ScopeConfiguration_ScopeType
        /// <summary>
        /// <para>
        /// <para>The type of scope. Valid values are <c>tenant</c> and <c>subscription</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.ScopeType")]
        public Amazon.SecurityHub.ScopeType Provider_Azure_ScopeConfiguration_ScopeType { get; set; }
        #endregion
        
        #region Parameter Provider_GCP_ScopeConfiguration_ScopeType
        /// <summary>
        /// <para>
        /// <para>The type of scope. Valid values are <c>ORGANIZATION</c> and <c>PROJECT</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SecurityHub.GcpScopeType")]
        public Amazon.SecurityHub.GcpScopeType Provider_GCP_ScopeConfiguration_ScopeType { get; set; }
        #endregion
        
        #region Parameter Provider_Azure_ScopeConfiguration_ScopeValue
        /// <summary>
        /// <para>
        /// <para>The list of scope values, such as subscription IDs, when the scope type is <c>subscription</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_Azure_ScopeConfiguration_ScopeValues")]
        public System.String[] Provider_Azure_ScopeConfiguration_ScopeValue { get; set; }
        #endregion
        
        #region Parameter Provider_GCP_ScopeConfiguration_ScopeValue
        /// <summary>
        /// <para>
        /// <para>The list of scope values. Use an organization ID when the scope type is <c>ORGANIZATION</c>,
        /// or project IDs when the scope type is <c>PROJECT</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_GCP_ScopeConfiguration_ScopeValues")]
        public System.String[] Provider_GCP_ScopeConfiguration_ScopeValue { get; set; }
        #endregion
        
        #region Parameter ServiceNow_SecretArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Amazon Web Services Secrets Manager secret that
        /// contains the ServiceNow credentials.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Provider_ServiceNow_SecretArn")]
        public System.String ServiceNow_SecretArn { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to add to the connectorV2 when you create.</para><para />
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
        /// <para>A unique identifier used to ensure idempotency.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityHub.Model.CreateConnectorV2Response).
        /// Specifying the name of a property of type Amazon.SecurityHub.Model.CreateConnectorV2Response will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Name), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SHUBConnectorV2 (CreateConnectorV2)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityHub.Model.CreateConnectorV2Response, NewSHUBConnectorV2Cmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.KmsKeyArn = this.KmsKeyArn;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Provider_Azure_AWSConfigConnectorArn = this.Provider_Azure_AWSConfigConnectorArn;
            if (this.Provider_Azure_AzureRegion != null)
            {
                context.Provider_Azure_AzureRegion = new List<System.String>(this.Provider_Azure_AzureRegion);
            }
            context.Provider_Azure_ScopeConfiguration_ScopeType = this.Provider_Azure_ScopeConfiguration_ScopeType;
            if (this.Provider_Azure_ScopeConfiguration_ScopeValue != null)
            {
                context.Provider_Azure_ScopeConfiguration_ScopeValue = new List<System.String>(this.Provider_Azure_ScopeConfiguration_ScopeValue);
            }
            context.Provider_GCP_AWSConfigConnectorArn = this.Provider_GCP_AWSConfigConnectorArn;
            if (this.Provider_GCP_GCPRegion != null)
            {
                context.Provider_GCP_GCPRegion = new List<System.String>(this.Provider_GCP_GCPRegion);
            }
            context.Provider_GCP_ScopeConfiguration_ScopeType = this.Provider_GCP_ScopeConfiguration_ScopeType;
            if (this.Provider_GCP_ScopeConfiguration_ScopeValue != null)
            {
                context.Provider_GCP_ScopeConfiguration_ScopeValue = new List<System.String>(this.Provider_GCP_ScopeConfiguration_ScopeValue);
            }
            context.JiraCloud_ProjectKey = this.JiraCloud_ProjectKey;
            context.ServiceNow_InstanceName = this.ServiceNow_InstanceName;
            context.ServiceNow_SecretArn = this.ServiceNow_SecretArn;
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
            var request = new Amazon.SecurityHub.Model.CreateConnectorV2Request();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate Provider
            var requestProviderIsNull = true;
            request.Provider = new Amazon.SecurityHub.Model.ProviderConfiguration();
            Amazon.SecurityHub.Model.JiraCloudProviderConfiguration requestProvider_provider_JiraCloud = null;
            
             // populate JiraCloud
            var requestProvider_provider_JiraCloudIsNull = true;
            requestProvider_provider_JiraCloud = new Amazon.SecurityHub.Model.JiraCloudProviderConfiguration();
            System.String requestProvider_provider_JiraCloud_jiraCloud_ProjectKey = null;
            if (cmdletContext.JiraCloud_ProjectKey != null)
            {
                requestProvider_provider_JiraCloud_jiraCloud_ProjectKey = cmdletContext.JiraCloud_ProjectKey;
            }
            if (requestProvider_provider_JiraCloud_jiraCloud_ProjectKey != null)
            {
                requestProvider_provider_JiraCloud.ProjectKey = requestProvider_provider_JiraCloud_jiraCloud_ProjectKey;
                requestProvider_provider_JiraCloudIsNull = false;
            }
             // determine if requestProvider_provider_JiraCloud should be set to null
            if (requestProvider_provider_JiraCloudIsNull)
            {
                requestProvider_provider_JiraCloud = null;
            }
            if (requestProvider_provider_JiraCloud != null)
            {
                request.Provider.JiraCloud = requestProvider_provider_JiraCloud;
                requestProviderIsNull = false;
            }
            Amazon.SecurityHub.Model.ServiceNowProviderConfiguration requestProvider_provider_ServiceNow = null;
            
             // populate ServiceNow
            var requestProvider_provider_ServiceNowIsNull = true;
            requestProvider_provider_ServiceNow = new Amazon.SecurityHub.Model.ServiceNowProviderConfiguration();
            System.String requestProvider_provider_ServiceNow_serviceNow_InstanceName = null;
            if (cmdletContext.ServiceNow_InstanceName != null)
            {
                requestProvider_provider_ServiceNow_serviceNow_InstanceName = cmdletContext.ServiceNow_InstanceName;
            }
            if (requestProvider_provider_ServiceNow_serviceNow_InstanceName != null)
            {
                requestProvider_provider_ServiceNow.InstanceName = requestProvider_provider_ServiceNow_serviceNow_InstanceName;
                requestProvider_provider_ServiceNowIsNull = false;
            }
            System.String requestProvider_provider_ServiceNow_serviceNow_SecretArn = null;
            if (cmdletContext.ServiceNow_SecretArn != null)
            {
                requestProvider_provider_ServiceNow_serviceNow_SecretArn = cmdletContext.ServiceNow_SecretArn;
            }
            if (requestProvider_provider_ServiceNow_serviceNow_SecretArn != null)
            {
                requestProvider_provider_ServiceNow.SecretArn = requestProvider_provider_ServiceNow_serviceNow_SecretArn;
                requestProvider_provider_ServiceNowIsNull = false;
            }
             // determine if requestProvider_provider_ServiceNow should be set to null
            if (requestProvider_provider_ServiceNowIsNull)
            {
                requestProvider_provider_ServiceNow = null;
            }
            if (requestProvider_provider_ServiceNow != null)
            {
                request.Provider.ServiceNow = requestProvider_provider_ServiceNow;
                requestProviderIsNull = false;
            }
            Amazon.SecurityHub.Model.AzureProviderConfiguration requestProvider_provider_Azure = null;
            
             // populate Azure
            var requestProvider_provider_AzureIsNull = true;
            requestProvider_provider_Azure = new Amazon.SecurityHub.Model.AzureProviderConfiguration();
            System.String requestProvider_provider_Azure_provider_Azure_AWSConfigConnectorArn = null;
            if (cmdletContext.Provider_Azure_AWSConfigConnectorArn != null)
            {
                requestProvider_provider_Azure_provider_Azure_AWSConfigConnectorArn = cmdletContext.Provider_Azure_AWSConfigConnectorArn;
            }
            if (requestProvider_provider_Azure_provider_Azure_AWSConfigConnectorArn != null)
            {
                requestProvider_provider_Azure.AWSConfigConnectorArn = requestProvider_provider_Azure_provider_Azure_AWSConfigConnectorArn;
                requestProvider_provider_AzureIsNull = false;
            }
            List<System.String> requestProvider_provider_Azure_provider_Azure_AzureRegion = null;
            if (cmdletContext.Provider_Azure_AzureRegion != null)
            {
                requestProvider_provider_Azure_provider_Azure_AzureRegion = cmdletContext.Provider_Azure_AzureRegion;
            }
            if (requestProvider_provider_Azure_provider_Azure_AzureRegion != null)
            {
                requestProvider_provider_Azure.AzureRegions = requestProvider_provider_Azure_provider_Azure_AzureRegion;
                requestProvider_provider_AzureIsNull = false;
            }
            Amazon.SecurityHub.Model.AzureScopeConfiguration requestProvider_provider_Azure_provider_Azure_ScopeConfiguration = null;
            
             // populate ScopeConfiguration
            var requestProvider_provider_Azure_provider_Azure_ScopeConfigurationIsNull = true;
            requestProvider_provider_Azure_provider_Azure_ScopeConfiguration = new Amazon.SecurityHub.Model.AzureScopeConfiguration();
            Amazon.SecurityHub.ScopeType requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeType = null;
            if (cmdletContext.Provider_Azure_ScopeConfiguration_ScopeType != null)
            {
                requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeType = cmdletContext.Provider_Azure_ScopeConfiguration_ScopeType;
            }
            if (requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeType != null)
            {
                requestProvider_provider_Azure_provider_Azure_ScopeConfiguration.ScopeType = requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeType;
                requestProvider_provider_Azure_provider_Azure_ScopeConfigurationIsNull = false;
            }
            List<System.String> requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeValue = null;
            if (cmdletContext.Provider_Azure_ScopeConfiguration_ScopeValue != null)
            {
                requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeValue = cmdletContext.Provider_Azure_ScopeConfiguration_ScopeValue;
            }
            if (requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeValue != null)
            {
                requestProvider_provider_Azure_provider_Azure_ScopeConfiguration.ScopeValues = requestProvider_provider_Azure_provider_Azure_ScopeConfiguration_provider_Azure_ScopeConfiguration_ScopeValue;
                requestProvider_provider_Azure_provider_Azure_ScopeConfigurationIsNull = false;
            }
             // determine if requestProvider_provider_Azure_provider_Azure_ScopeConfiguration should be set to null
            if (requestProvider_provider_Azure_provider_Azure_ScopeConfigurationIsNull)
            {
                requestProvider_provider_Azure_provider_Azure_ScopeConfiguration = null;
            }
            if (requestProvider_provider_Azure_provider_Azure_ScopeConfiguration != null)
            {
                requestProvider_provider_Azure.ScopeConfiguration = requestProvider_provider_Azure_provider_Azure_ScopeConfiguration;
                requestProvider_provider_AzureIsNull = false;
            }
             // determine if requestProvider_provider_Azure should be set to null
            if (requestProvider_provider_AzureIsNull)
            {
                requestProvider_provider_Azure = null;
            }
            if (requestProvider_provider_Azure != null)
            {
                request.Provider.Azure = requestProvider_provider_Azure;
                requestProviderIsNull = false;
            }
            Amazon.SecurityHub.Model.GcpProviderConfiguration requestProvider_provider_GCP = null;
            
             // populate GCP
            var requestProvider_provider_GCPIsNull = true;
            requestProvider_provider_GCP = new Amazon.SecurityHub.Model.GcpProviderConfiguration();
            System.String requestProvider_provider_GCP_provider_GCP_AWSConfigConnectorArn = null;
            if (cmdletContext.Provider_GCP_AWSConfigConnectorArn != null)
            {
                requestProvider_provider_GCP_provider_GCP_AWSConfigConnectorArn = cmdletContext.Provider_GCP_AWSConfigConnectorArn;
            }
            if (requestProvider_provider_GCP_provider_GCP_AWSConfigConnectorArn != null)
            {
                requestProvider_provider_GCP.AWSConfigConnectorArn = requestProvider_provider_GCP_provider_GCP_AWSConfigConnectorArn;
                requestProvider_provider_GCPIsNull = false;
            }
            List<System.String> requestProvider_provider_GCP_provider_GCP_GCPRegion = null;
            if (cmdletContext.Provider_GCP_GCPRegion != null)
            {
                requestProvider_provider_GCP_provider_GCP_GCPRegion = cmdletContext.Provider_GCP_GCPRegion;
            }
            if (requestProvider_provider_GCP_provider_GCP_GCPRegion != null)
            {
                requestProvider_provider_GCP.GCPRegions = requestProvider_provider_GCP_provider_GCP_GCPRegion;
                requestProvider_provider_GCPIsNull = false;
            }
            Amazon.SecurityHub.Model.GcpScopeConfiguration requestProvider_provider_GCP_provider_GCP_ScopeConfiguration = null;
            
             // populate ScopeConfiguration
            var requestProvider_provider_GCP_provider_GCP_ScopeConfigurationIsNull = true;
            requestProvider_provider_GCP_provider_GCP_ScopeConfiguration = new Amazon.SecurityHub.Model.GcpScopeConfiguration();
            Amazon.SecurityHub.GcpScopeType requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeType = null;
            if (cmdletContext.Provider_GCP_ScopeConfiguration_ScopeType != null)
            {
                requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeType = cmdletContext.Provider_GCP_ScopeConfiguration_ScopeType;
            }
            if (requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeType != null)
            {
                requestProvider_provider_GCP_provider_GCP_ScopeConfiguration.ScopeType = requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeType;
                requestProvider_provider_GCP_provider_GCP_ScopeConfigurationIsNull = false;
            }
            List<System.String> requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeValue = null;
            if (cmdletContext.Provider_GCP_ScopeConfiguration_ScopeValue != null)
            {
                requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeValue = cmdletContext.Provider_GCP_ScopeConfiguration_ScopeValue;
            }
            if (requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeValue != null)
            {
                requestProvider_provider_GCP_provider_GCP_ScopeConfiguration.ScopeValues = requestProvider_provider_GCP_provider_GCP_ScopeConfiguration_provider_GCP_ScopeConfiguration_ScopeValue;
                requestProvider_provider_GCP_provider_GCP_ScopeConfigurationIsNull = false;
            }
             // determine if requestProvider_provider_GCP_provider_GCP_ScopeConfiguration should be set to null
            if (requestProvider_provider_GCP_provider_GCP_ScopeConfigurationIsNull)
            {
                requestProvider_provider_GCP_provider_GCP_ScopeConfiguration = null;
            }
            if (requestProvider_provider_GCP_provider_GCP_ScopeConfiguration != null)
            {
                requestProvider_provider_GCP.ScopeConfiguration = requestProvider_provider_GCP_provider_GCP_ScopeConfiguration;
                requestProvider_provider_GCPIsNull = false;
            }
             // determine if requestProvider_provider_GCP should be set to null
            if (requestProvider_provider_GCPIsNull)
            {
                requestProvider_provider_GCP = null;
            }
            if (requestProvider_provider_GCP != null)
            {
                request.Provider.GCP = requestProvider_provider_GCP;
                requestProviderIsNull = false;
            }
             // determine if request.Provider should be set to null
            if (requestProviderIsNull)
            {
                request.Provider = null;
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
        
        private Amazon.SecurityHub.Model.CreateConnectorV2Response CallAWSServiceOperation(IAmazonSecurityHub client, Amazon.SecurityHub.Model.CreateConnectorV2Request request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS SecurityHub", "CreateConnectorV2");
            try
            {
                return client.CreateConnectorV2Async(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.String KmsKeyArn { get; set; }
            public System.String Name { get; set; }
            public System.String Provider_Azure_AWSConfigConnectorArn { get; set; }
            public List<System.String> Provider_Azure_AzureRegion { get; set; }
            public Amazon.SecurityHub.ScopeType Provider_Azure_ScopeConfiguration_ScopeType { get; set; }
            public List<System.String> Provider_Azure_ScopeConfiguration_ScopeValue { get; set; }
            public System.String Provider_GCP_AWSConfigConnectorArn { get; set; }
            public List<System.String> Provider_GCP_GCPRegion { get; set; }
            public Amazon.SecurityHub.GcpScopeType Provider_GCP_ScopeConfiguration_ScopeType { get; set; }
            public List<System.String> Provider_GCP_ScopeConfiguration_ScopeValue { get; set; }
            public System.String JiraCloud_ProjectKey { get; set; }
            public System.String ServiceNow_InstanceName { get; set; }
            public System.String ServiceNow_SecretArn { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.SecurityHub.Model.CreateConnectorV2Response, NewSHUBConnectorV2Cmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
