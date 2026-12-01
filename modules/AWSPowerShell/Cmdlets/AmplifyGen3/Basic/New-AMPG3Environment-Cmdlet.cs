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
using Amazon.AmplifyGen3;
using Amazon.AmplifyGen3.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AMPG3
{
    /// <summary>
    /// Creates an environment for a Gen 3 app.
    /// </summary>
    [Cmdlet("New", "AMPG3Environment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 CreateEnvironment API operation.", Operation = new[] {"CreateEnvironment"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.CreateEnvironmentResponse))]
    [AWSCmdletOutput("System.String or Amazon.AmplifyGen3.Model.CreateEnvironmentResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.AmplifyGen3.Model.CreateEnvironmentResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAMPG3EnvironmentCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppName
        /// <summary>
        /// <para>
        /// <para>The name of the app.</para>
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
        public System.String AppName { get; set; }
        #endregion
        
        #region Parameter Backend_Auth
        /// <summary>
        /// <para>
        /// <para>The authentication settings for the environment's backend, as a JSON document. A secret
        /// value must be a reference to a BACKEND-scoped environment variable, in the form ${env:NAME}.
        /// If you omit this, the default settings are used.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Backend_Auth { get; set; }
        #endregion
        
        #region Parameter Backend_Database_BackupRetentionDay
        /// <summary>
        /// <para>
        /// <para>The number of days to keep automated backups. This is also how far back the environment's
        /// database can be restored.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Backend_Database_BackupRetentionDays")]
        public System.Int32? Backend_Database_BackupRetentionDay { get; set; }
        #endregion
        
        #region Parameter SourceConfig_GitSource_BranchMatchPattern
        /// <summary>
        /// <para>
        /// <para>The branch name patterns that trigger a deployment.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SourceConfig_GitSource_BranchMatchPatterns")]
        public System.String[] SourceConfig_GitSource_BranchMatchPattern { get; set; }
        #endregion
        
        #region Parameter NetworkConfig_BuildNetworkConnectorArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the network connector used for VPC access during
        /// builds.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NetworkConfig_BuildNetworkConnectorArn { get; set; }
        #endregion
        
        #region Parameter NetworkConfig_ComputeNetworkConnectorArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the network connector used for VPC access at runtime.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NetworkConfig_ComputeNetworkConnectorArn { get; set; }
        #endregion
        
        #region Parameter Web_SkewProtectionConfig_CookieMaxAgeSecond
        /// <summary>
        /// <para>
        /// <para>The maximum age, in seconds, of the version skew protection cookie.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Web_SkewProtectionConfig_CookieMaxAgeSeconds")]
        public System.Int32? Web_SkewProtectionConfig_CookieMaxAgeSecond { get; set; }
        #endregion
        
        #region Parameter SourceConfig_GitSource_DeploymentTriggerEvent
        /// <summary>
        /// <para>
        /// <para>The Git events that trigger a deployment.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SourceConfig_GitSource_DeploymentTriggerEvents")]
        public System.String[] SourceConfig_GitSource_DeploymentTriggerEvent { get; set; }
        #endregion
        
        #region Parameter EnvironmentName
        /// <summary>
        /// <para>
        /// <para>The name of the environment.</para>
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
        public System.String EnvironmentName { get; set; }
        #endregion
        
        #region Parameter EnvironmentRoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the IAM role for the environment.</para>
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
        public System.String EnvironmentRoleArn { get; set; }
        #endregion
        
        #region Parameter EnvironmentRolePermissionMode
        /// <summary>
        /// <para>
        /// <para>The permission mode for the environment's IAM role.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.EnvironmentRolePermissionMode")]
        public Amazon.AmplifyGen3.EnvironmentRolePermissionMode EnvironmentRolePermissionMode { get; set; }
        #endregion
        
        #region Parameter Backend_Database_MaxBackendCapacityUnit
        /// <summary>
        /// <para>
        /// <para>The maximum number of backend capacity units that the environment's database can scale
        /// to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Backend_Database_MaxBackendCapacityUnits")]
        public System.Int32? Backend_Database_MaxBackendCapacityUnit { get; set; }
        #endregion
        
        #region Parameter GradualRolloutConfig_PresetConfig_Preset
        /// <summary>
        /// <para>
        /// <para>The predefined gradual rollout schedule to use.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.RolloutPreset")]
        public Amazon.AmplifyGen3.RolloutPreset GradualRolloutConfig_PresetConfig_Preset { get; set; }
        #endregion
        
        #region Parameter Web_EnvironmentAliasConfig_RoutingMode
        /// <summary>
        /// <para>
        /// <para>How the environment alias routes traffic to deployments.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.EnvironmentAliasRoutingMode")]
        public Amazon.AmplifyGen3.EnvironmentAliasRoutingMode Web_EnvironmentAliasConfig_RoutingMode { get; set; }
        #endregion
        
        #region Parameter Web_SkewProtectionConfig_Status
        /// <summary>
        /// <para>
        /// <para>The status of the resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.SkewProtectionStatus")]
        public Amazon.AmplifyGen3.SkewProtectionStatus Web_SkewProtectionConfig_Status { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to apply to the resource.</para><para />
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'EnvironmentArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.CreateEnvironmentResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.CreateEnvironmentResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "EnvironmentArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EnvironmentName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AMPG3Environment (CreateEnvironment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.CreateEnvironmentResponse, NewAMPG3EnvironmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Backend_Auth = this.Backend_Auth;
            context.Backend_Database_BackupRetentionDay = this.Backend_Database_BackupRetentionDay;
            context.Backend_Database_MaxBackendCapacityUnit = this.Backend_Database_MaxBackendCapacityUnit;
            context.EnvironmentName = this.EnvironmentName;
            #if MODULAR
            if (this.EnvironmentName == null && ParameterWasBound(nameof(this.EnvironmentName)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentRoleArn = this.EnvironmentRoleArn;
            #if MODULAR
            if (this.EnvironmentRoleArn == null && ParameterWasBound(nameof(this.EnvironmentRoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentRoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentRolePermissionMode = this.EnvironmentRolePermissionMode;
            context.GradualRolloutConfig_PresetConfig_Preset = this.GradualRolloutConfig_PresetConfig_Preset;
            context.NetworkConfig_BuildNetworkConnectorArn = this.NetworkConfig_BuildNetworkConnectorArn;
            context.NetworkConfig_ComputeNetworkConnectorArn = this.NetworkConfig_ComputeNetworkConnectorArn;
            if (this.SourceConfig_GitSource_BranchMatchPattern != null)
            {
                context.SourceConfig_GitSource_BranchMatchPattern = new List<System.String>(this.SourceConfig_GitSource_BranchMatchPattern);
            }
            if (this.SourceConfig_GitSource_DeploymentTriggerEvent != null)
            {
                context.SourceConfig_GitSource_DeploymentTriggerEvent = new List<System.String>(this.SourceConfig_GitSource_DeploymentTriggerEvent);
            }
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.Web_EnvironmentAliasConfig_RoutingMode = this.Web_EnvironmentAliasConfig_RoutingMode;
            context.Web_SkewProtectionConfig_CookieMaxAgeSecond = this.Web_SkewProtectionConfig_CookieMaxAgeSecond;
            context.Web_SkewProtectionConfig_Status = this.Web_SkewProtectionConfig_Status;
            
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
            var request = new Amazon.AmplifyGen3.Model.CreateEnvironmentRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            
             // populate Backend
            var requestBackendIsNull = true;
            request.Backend = new Amazon.AmplifyGen3.Model.EnvironmentBackendConfigRequest();
            System.String requestBackend_backend_Auth = null;
            if (cmdletContext.Backend_Auth != null)
            {
                requestBackend_backend_Auth = cmdletContext.Backend_Auth;
            }
            if (requestBackend_backend_Auth != null)
            {
                request.Backend.Auth = requestBackend_backend_Auth;
                requestBackendIsNull = false;
            }
            Amazon.AmplifyGen3.Model.DatabaseConfigRequest requestBackend_backend_Database = null;
            
             // populate Database
            var requestBackend_backend_DatabaseIsNull = true;
            requestBackend_backend_Database = new Amazon.AmplifyGen3.Model.DatabaseConfigRequest();
            System.Int32? requestBackend_backend_Database_backend_Database_BackupRetentionDay = null;
            if (cmdletContext.Backend_Database_BackupRetentionDay != null)
            {
                requestBackend_backend_Database_backend_Database_BackupRetentionDay = cmdletContext.Backend_Database_BackupRetentionDay.Value;
            }
            if (requestBackend_backend_Database_backend_Database_BackupRetentionDay != null)
            {
                requestBackend_backend_Database.BackupRetentionDays = requestBackend_backend_Database_backend_Database_BackupRetentionDay.Value;
                requestBackend_backend_DatabaseIsNull = false;
            }
            System.Int32? requestBackend_backend_Database_backend_Database_MaxBackendCapacityUnit = null;
            if (cmdletContext.Backend_Database_MaxBackendCapacityUnit != null)
            {
                requestBackend_backend_Database_backend_Database_MaxBackendCapacityUnit = cmdletContext.Backend_Database_MaxBackendCapacityUnit.Value;
            }
            if (requestBackend_backend_Database_backend_Database_MaxBackendCapacityUnit != null)
            {
                requestBackend_backend_Database.MaxBackendCapacityUnits = requestBackend_backend_Database_backend_Database_MaxBackendCapacityUnit.Value;
                requestBackend_backend_DatabaseIsNull = false;
            }
             // determine if requestBackend_backend_Database should be set to null
            if (requestBackend_backend_DatabaseIsNull)
            {
                requestBackend_backend_Database = null;
            }
            if (requestBackend_backend_Database != null)
            {
                request.Backend.Database = requestBackend_backend_Database;
                requestBackendIsNull = false;
            }
             // determine if request.Backend should be set to null
            if (requestBackendIsNull)
            {
                request.Backend = null;
            }
            if (cmdletContext.EnvironmentName != null)
            {
                request.EnvironmentName = cmdletContext.EnvironmentName;
            }
            if (cmdletContext.EnvironmentRoleArn != null)
            {
                request.EnvironmentRoleArn = cmdletContext.EnvironmentRoleArn;
            }
            if (cmdletContext.EnvironmentRolePermissionMode != null)
            {
                request.EnvironmentRolePermissionMode = cmdletContext.EnvironmentRolePermissionMode;
            }
            
             // populate GradualRolloutConfig
            var requestGradualRolloutConfigIsNull = true;
            request.GradualRolloutConfig = new Amazon.AmplifyGen3.Model.GradualRolloutConfig();
            Amazon.AmplifyGen3.Model.PresetConfig requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig = null;
            
             // populate PresetConfig
            var requestGradualRolloutConfig_gradualRolloutConfig_PresetConfigIsNull = true;
            requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig = new Amazon.AmplifyGen3.Model.PresetConfig();
            Amazon.AmplifyGen3.RolloutPreset requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset = null;
            if (cmdletContext.GradualRolloutConfig_PresetConfig_Preset != null)
            {
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset = cmdletContext.GradualRolloutConfig_PresetConfig_Preset;
            }
            if (requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset != null)
            {
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig.Preset = requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset;
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfigIsNull = false;
            }
             // determine if requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig should be set to null
            if (requestGradualRolloutConfig_gradualRolloutConfig_PresetConfigIsNull)
            {
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig = null;
            }
            if (requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig != null)
            {
                request.GradualRolloutConfig.PresetConfig = requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig;
                requestGradualRolloutConfigIsNull = false;
            }
             // determine if request.GradualRolloutConfig should be set to null
            if (requestGradualRolloutConfigIsNull)
            {
                request.GradualRolloutConfig = null;
            }
            
             // populate NetworkConfig
            var requestNetworkConfigIsNull = true;
            request.NetworkConfig = new Amazon.AmplifyGen3.Model.EnvironmentNetworkConfigRequest();
            System.String requestNetworkConfig_networkConfig_BuildNetworkConnectorArn = null;
            if (cmdletContext.NetworkConfig_BuildNetworkConnectorArn != null)
            {
                requestNetworkConfig_networkConfig_BuildNetworkConnectorArn = cmdletContext.NetworkConfig_BuildNetworkConnectorArn;
            }
            if (requestNetworkConfig_networkConfig_BuildNetworkConnectorArn != null)
            {
                request.NetworkConfig.BuildNetworkConnectorArn = requestNetworkConfig_networkConfig_BuildNetworkConnectorArn;
                requestNetworkConfigIsNull = false;
            }
            System.String requestNetworkConfig_networkConfig_ComputeNetworkConnectorArn = null;
            if (cmdletContext.NetworkConfig_ComputeNetworkConnectorArn != null)
            {
                requestNetworkConfig_networkConfig_ComputeNetworkConnectorArn = cmdletContext.NetworkConfig_ComputeNetworkConnectorArn;
            }
            if (requestNetworkConfig_networkConfig_ComputeNetworkConnectorArn != null)
            {
                request.NetworkConfig.ComputeNetworkConnectorArn = requestNetworkConfig_networkConfig_ComputeNetworkConnectorArn;
                requestNetworkConfigIsNull = false;
            }
             // determine if request.NetworkConfig should be set to null
            if (requestNetworkConfigIsNull)
            {
                request.NetworkConfig = null;
            }
            
             // populate SourceConfig
            var requestSourceConfigIsNull = true;
            request.SourceConfig = new Amazon.AmplifyGen3.Model.EnvironmentSourceConfigRequest();
            Amazon.AmplifyGen3.Model.EnvironmentGitSourceRequest requestSourceConfig_sourceConfig_GitSource = null;
            
             // populate GitSource
            var requestSourceConfig_sourceConfig_GitSourceIsNull = true;
            requestSourceConfig_sourceConfig_GitSource = new Amazon.AmplifyGen3.Model.EnvironmentGitSourceRequest();
            List<System.String> requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_BranchMatchPattern = null;
            if (cmdletContext.SourceConfig_GitSource_BranchMatchPattern != null)
            {
                requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_BranchMatchPattern = cmdletContext.SourceConfig_GitSource_BranchMatchPattern;
            }
            if (requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_BranchMatchPattern != null)
            {
                requestSourceConfig_sourceConfig_GitSource.BranchMatchPatterns = requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_BranchMatchPattern;
                requestSourceConfig_sourceConfig_GitSourceIsNull = false;
            }
            List<System.String> requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_DeploymentTriggerEvent = null;
            if (cmdletContext.SourceConfig_GitSource_DeploymentTriggerEvent != null)
            {
                requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_DeploymentTriggerEvent = cmdletContext.SourceConfig_GitSource_DeploymentTriggerEvent;
            }
            if (requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_DeploymentTriggerEvent != null)
            {
                requestSourceConfig_sourceConfig_GitSource.DeploymentTriggerEvents = requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_DeploymentTriggerEvent;
                requestSourceConfig_sourceConfig_GitSourceIsNull = false;
            }
             // determine if requestSourceConfig_sourceConfig_GitSource should be set to null
            if (requestSourceConfig_sourceConfig_GitSourceIsNull)
            {
                requestSourceConfig_sourceConfig_GitSource = null;
            }
            if (requestSourceConfig_sourceConfig_GitSource != null)
            {
                request.SourceConfig.GitSource = requestSourceConfig_sourceConfig_GitSource;
                requestSourceConfigIsNull = false;
            }
             // determine if request.SourceConfig should be set to null
            if (requestSourceConfigIsNull)
            {
                request.SourceConfig = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate Web
            var requestWebIsNull = true;
            request.Web = new Amazon.AmplifyGen3.Model.EnvironmentWebConfigRequest();
            Amazon.AmplifyGen3.Model.EnvironmentAliasConfig requestWeb_web_EnvironmentAliasConfig = null;
            
             // populate EnvironmentAliasConfig
            var requestWeb_web_EnvironmentAliasConfigIsNull = true;
            requestWeb_web_EnvironmentAliasConfig = new Amazon.AmplifyGen3.Model.EnvironmentAliasConfig();
            Amazon.AmplifyGen3.EnvironmentAliasRoutingMode requestWeb_web_EnvironmentAliasConfig_web_EnvironmentAliasConfig_RoutingMode = null;
            if (cmdletContext.Web_EnvironmentAliasConfig_RoutingMode != null)
            {
                requestWeb_web_EnvironmentAliasConfig_web_EnvironmentAliasConfig_RoutingMode = cmdletContext.Web_EnvironmentAliasConfig_RoutingMode;
            }
            if (requestWeb_web_EnvironmentAliasConfig_web_EnvironmentAliasConfig_RoutingMode != null)
            {
                requestWeb_web_EnvironmentAliasConfig.RoutingMode = requestWeb_web_EnvironmentAliasConfig_web_EnvironmentAliasConfig_RoutingMode;
                requestWeb_web_EnvironmentAliasConfigIsNull = false;
            }
             // determine if requestWeb_web_EnvironmentAliasConfig should be set to null
            if (requestWeb_web_EnvironmentAliasConfigIsNull)
            {
                requestWeb_web_EnvironmentAliasConfig = null;
            }
            if (requestWeb_web_EnvironmentAliasConfig != null)
            {
                request.Web.EnvironmentAliasConfig = requestWeb_web_EnvironmentAliasConfig;
                requestWebIsNull = false;
            }
            Amazon.AmplifyGen3.Model.SkewProtectionConfig requestWeb_web_SkewProtectionConfig = null;
            
             // populate SkewProtectionConfig
            var requestWeb_web_SkewProtectionConfigIsNull = true;
            requestWeb_web_SkewProtectionConfig = new Amazon.AmplifyGen3.Model.SkewProtectionConfig();
            System.Int32? requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_CookieMaxAgeSecond = null;
            if (cmdletContext.Web_SkewProtectionConfig_CookieMaxAgeSecond != null)
            {
                requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_CookieMaxAgeSecond = cmdletContext.Web_SkewProtectionConfig_CookieMaxAgeSecond.Value;
            }
            if (requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_CookieMaxAgeSecond != null)
            {
                requestWeb_web_SkewProtectionConfig.CookieMaxAgeSeconds = requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_CookieMaxAgeSecond.Value;
                requestWeb_web_SkewProtectionConfigIsNull = false;
            }
            Amazon.AmplifyGen3.SkewProtectionStatus requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_Status = null;
            if (cmdletContext.Web_SkewProtectionConfig_Status != null)
            {
                requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_Status = cmdletContext.Web_SkewProtectionConfig_Status;
            }
            if (requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_Status != null)
            {
                requestWeb_web_SkewProtectionConfig.Status = requestWeb_web_SkewProtectionConfig_web_SkewProtectionConfig_Status;
                requestWeb_web_SkewProtectionConfigIsNull = false;
            }
             // determine if requestWeb_web_SkewProtectionConfig should be set to null
            if (requestWeb_web_SkewProtectionConfigIsNull)
            {
                requestWeb_web_SkewProtectionConfig = null;
            }
            if (requestWeb_web_SkewProtectionConfig != null)
            {
                request.Web.SkewProtectionConfig = requestWeb_web_SkewProtectionConfig;
                requestWebIsNull = false;
            }
             // determine if request.Web should be set to null
            if (requestWebIsNull)
            {
                request.Web = null;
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
        
        private Amazon.AmplifyGen3.Model.CreateEnvironmentResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.CreateEnvironmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "CreateEnvironment");
            try
            {
                return client.CreateEnvironmentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AppName { get; set; }
            public System.String Backend_Auth { get; set; }
            public System.Int32? Backend_Database_BackupRetentionDay { get; set; }
            public System.Int32? Backend_Database_MaxBackendCapacityUnit { get; set; }
            public System.String EnvironmentName { get; set; }
            public System.String EnvironmentRoleArn { get; set; }
            public Amazon.AmplifyGen3.EnvironmentRolePermissionMode EnvironmentRolePermissionMode { get; set; }
            public Amazon.AmplifyGen3.RolloutPreset GradualRolloutConfig_PresetConfig_Preset { get; set; }
            public System.String NetworkConfig_BuildNetworkConnectorArn { get; set; }
            public System.String NetworkConfig_ComputeNetworkConnectorArn { get; set; }
            public List<System.String> SourceConfig_GitSource_BranchMatchPattern { get; set; }
            public List<System.String> SourceConfig_GitSource_DeploymentTriggerEvent { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public Amazon.AmplifyGen3.EnvironmentAliasRoutingMode Web_EnvironmentAliasConfig_RoutingMode { get; set; }
            public System.Int32? Web_SkewProtectionConfig_CookieMaxAgeSecond { get; set; }
            public Amazon.AmplifyGen3.SkewProtectionStatus Web_SkewProtectionConfig_Status { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.CreateEnvironmentResponse, NewAMPG3EnvironmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.EnvironmentArn;
        }
        
    }
}
