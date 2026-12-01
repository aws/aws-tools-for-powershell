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
    /// Updates an environment for a Gen 3 app.
    /// </summary>
    [Cmdlet("Update", "AMPG3Environment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 UpdateEnvironment API operation.", Operation = new[] {"UpdateEnvironment"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse))]
    [AWSCmdletOutput("None or Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateAMPG3EnvironmentCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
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
        /// <para>The authentication settings for the environment's backend, as a JSON document. If
        /// you omit this, the stored settings are unchanged. Specify an empty JSON object ({})
        /// to reset the settings to the defaults.</para>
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
        
        #region Parameter Backend_DatabaseLogConfig_S3Config_BucketArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the S3 bucket to deliver the database logs to. Required
        /// when Status is ENABLED, unless a bucket is already stored. If you omit this, the stored
        /// bucket is used. If you specify a different bucket, delivery moves to that bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Backend_DatabaseLogConfig_S3Config_BucketArn { get; set; }
        #endregion
        
        #region Parameter Web_AccessLogConfig_S3Config_BucketArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Amazon S3 bucket. If you specify a different
        /// bucket while S3 delivery is enabled, delivery moves to that bucket. Logs written during
        /// the move may be lost.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Web_AccessLogConfig_S3Config_BucketArn { get; set; }
        #endregion
        
        #region Parameter NetworkConfig_BuildNetworkConnectorArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the network connector used for VPC access during
        /// builds. Set an empty value to remove it.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NetworkConfig_BuildNetworkConnectorArn { get; set; }
        #endregion
        
        #region Parameter NetworkConfig_ComputeNetworkConnectorArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the network connector used for VPC access at runtime.
        /// Set an empty value to remove it.</para>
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
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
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
        
        #region Parameter SourceConfig_NoSource
        /// <summary>
        /// <para>
        /// <para>Removes the configured source repository.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.AmplifyGen3.Model.NoSource SourceConfig_NoSource { get; set; }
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
        
        #region Parameter Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate
        /// <summary>
        /// <para>
        /// <para>The percentage of database log lines to deliver to CloudWatch Logs. When Status is
        /// ENABLED, specify a value from 1 to 100. When Status is DISABLED, omit this or specify
        /// 0. If you omit this, the stored rate is used, or 100 if no rate is stored.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate { get; set; }
        #endregion
        
        #region Parameter Backend_DatabaseLogConfig_S3Config_SamplingRate
        /// <summary>
        /// <para>
        /// <para>The percentage of database log lines to deliver to Amazon S3. When Status is ENABLED,
        /// specify a value from 1 to 100. When Status is DISABLED, omit this or specify 0. If
        /// you omit this, the stored rate is used, or 100 if no rate is stored.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Backend_DatabaseLogConfig_S3Config_SamplingRate { get; set; }
        #endregion
        
        #region Parameter Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate
        /// <summary>
        /// <para>
        /// <para>The percentage of requests to log.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate { get; set; }
        #endregion
        
        #region Parameter Web_AccessLogConfig_S3Config_SamplingRate
        /// <summary>
        /// <para>
        /// <para>The percentage of requests to log.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Web_AccessLogConfig_S3Config_SamplingRate { get; set; }
        #endregion
        
        #region Parameter Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status
        /// <summary>
        /// <para>
        /// <para>Specifies whether to deliver database logs to CloudWatch Logs.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.DatabaseCloudWatchLogsDeliveryStatus")]
        public Amazon.AmplifyGen3.DatabaseCloudWatchLogsDeliveryStatus Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status { get; set; }
        #endregion
        
        #region Parameter Backend_DatabaseLogConfig_S3Config_Status
        /// <summary>
        /// <para>
        /// <para>Specifies whether to deliver database logs to Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.DatabaseS3DeliveryStatus")]
        public Amazon.AmplifyGen3.DatabaseS3DeliveryStatus Backend_DatabaseLogConfig_S3Config_Status { get; set; }
        #endregion
        
        #region Parameter Web_AccessLogConfig_CloudWatchLogsConfig_Status
        /// <summary>
        /// <para>
        /// <para>The status of the resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.CloudWatchLogsDeliveryStatus")]
        public Amazon.AmplifyGen3.CloudWatchLogsDeliveryStatus Web_AccessLogConfig_CloudWatchLogsConfig_Status { get; set; }
        #endregion
        
        #region Parameter Web_AccessLogConfig_S3Config_Status
        /// <summary>
        /// <para>
        /// <para>The status of the resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.S3DeliveryStatus")]
        public Amazon.AmplifyGen3.S3DeliveryStatus Web_AccessLogConfig_S3Config_Status { get; set; }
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
        
        #region Parameter WafLogConfig
        /// <summary>
        /// <para>
        /// <para>A list of the environment's AWS WAF log configurations.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("WafLogConfigs")]
        public Amazon.AmplifyGen3.Model.WafLogConfigRequest[] WafLogConfig { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EnvironmentName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-AMPG3Environment (UpdateEnvironment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse, UpdateAMPG3EnvironmentCmdlet>(Select) ??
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
            context.Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate = this.Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate;
            context.Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status = this.Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status;
            context.Backend_DatabaseLogConfig_S3Config_BucketArn = this.Backend_DatabaseLogConfig_S3Config_BucketArn;
            context.Backend_DatabaseLogConfig_S3Config_SamplingRate = this.Backend_DatabaseLogConfig_S3Config_SamplingRate;
            context.Backend_DatabaseLogConfig_S3Config_Status = this.Backend_DatabaseLogConfig_S3Config_Status;
            context.EnvironmentName = this.EnvironmentName;
            #if MODULAR
            if (this.EnvironmentName == null && ParameterWasBound(nameof(this.EnvironmentName)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentRoleArn = this.EnvironmentRoleArn;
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
            context.SourceConfig_NoSource = this.SourceConfig_NoSource;
            if (this.WafLogConfig != null)
            {
                context.WafLogConfig = new List<Amazon.AmplifyGen3.Model.WafLogConfigRequest>(this.WafLogConfig);
            }
            context.Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate = this.Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate;
            context.Web_AccessLogConfig_CloudWatchLogsConfig_Status = this.Web_AccessLogConfig_CloudWatchLogsConfig_Status;
            context.Web_AccessLogConfig_S3Config_BucketArn = this.Web_AccessLogConfig_S3Config_BucketArn;
            context.Web_AccessLogConfig_S3Config_SamplingRate = this.Web_AccessLogConfig_S3Config_SamplingRate;
            context.Web_AccessLogConfig_S3Config_Status = this.Web_AccessLogConfig_S3Config_Status;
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
            var request = new Amazon.AmplifyGen3.Model.UpdateEnvironmentRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            
             // populate Backend
            var requestBackendIsNull = true;
            request.Backend = new Amazon.AmplifyGen3.Model.EnvironmentUpdateBackendRequest();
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
            Amazon.AmplifyGen3.Model.DatabaseLogConfigRequest requestBackend_backend_DatabaseLogConfig = null;
            
             // populate DatabaseLogConfig
            var requestBackend_backend_DatabaseLogConfigIsNull = true;
            requestBackend_backend_DatabaseLogConfig = new Amazon.AmplifyGen3.Model.DatabaseLogConfigRequest();
            Amazon.AmplifyGen3.Model.DatabaseCloudWatchLogsDeliveryConfigRequest requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig = null;
            
             // populate CloudWatchLogsConfig
            var requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfigIsNull = true;
            requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig = new Amazon.AmplifyGen3.Model.DatabaseCloudWatchLogsDeliveryConfigRequest();
            System.Int32? requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate = null;
            if (cmdletContext.Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate = cmdletContext.Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate.Value;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig.SamplingRate = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate.Value;
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfigIsNull = false;
            }
            Amazon.AmplifyGen3.DatabaseCloudWatchLogsDeliveryStatus requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_Status = null;
            if (cmdletContext.Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_Status = cmdletContext.Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_Status != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig.Status = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig_Status;
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfigIsNull = false;
            }
             // determine if requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig should be set to null
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfigIsNull)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig = null;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig != null)
            {
                requestBackend_backend_DatabaseLogConfig.CloudWatchLogsConfig = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_CloudWatchLogsConfig;
                requestBackend_backend_DatabaseLogConfigIsNull = false;
            }
            Amazon.AmplifyGen3.Model.DatabaseS3DeliveryConfigRequest requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config = null;
            
             // populate S3Config
            var requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3ConfigIsNull = true;
            requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config = new Amazon.AmplifyGen3.Model.DatabaseS3DeliveryConfigRequest();
            System.String requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_BucketArn = null;
            if (cmdletContext.Backend_DatabaseLogConfig_S3Config_BucketArn != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_BucketArn = cmdletContext.Backend_DatabaseLogConfig_S3Config_BucketArn;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_BucketArn != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config.BucketArn = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_BucketArn;
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3ConfigIsNull = false;
            }
            System.Int32? requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_SamplingRate = null;
            if (cmdletContext.Backend_DatabaseLogConfig_S3Config_SamplingRate != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_SamplingRate = cmdletContext.Backend_DatabaseLogConfig_S3Config_SamplingRate.Value;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_SamplingRate != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config.SamplingRate = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_SamplingRate.Value;
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3ConfigIsNull = false;
            }
            Amazon.AmplifyGen3.DatabaseS3DeliveryStatus requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_Status = null;
            if (cmdletContext.Backend_DatabaseLogConfig_S3Config_Status != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_Status = cmdletContext.Backend_DatabaseLogConfig_S3Config_Status;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_Status != null)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config.Status = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config_backend_DatabaseLogConfig_S3Config_Status;
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3ConfigIsNull = false;
            }
             // determine if requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config should be set to null
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3ConfigIsNull)
            {
                requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config = null;
            }
            if (requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config != null)
            {
                requestBackend_backend_DatabaseLogConfig.S3Config = requestBackend_backend_DatabaseLogConfig_backend_DatabaseLogConfig_S3Config;
                requestBackend_backend_DatabaseLogConfigIsNull = false;
            }
             // determine if requestBackend_backend_DatabaseLogConfig should be set to null
            if (requestBackend_backend_DatabaseLogConfigIsNull)
            {
                requestBackend_backend_DatabaseLogConfig = null;
            }
            if (requestBackend_backend_DatabaseLogConfig != null)
            {
                request.Backend.DatabaseLogConfig = requestBackend_backend_DatabaseLogConfig;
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
            request.NetworkConfig = new Amazon.AmplifyGen3.Model.EnvironmentUpdateNetworkConfigRequest();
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
            request.SourceConfig = new Amazon.AmplifyGen3.Model.EnvironmentUpdateSourceConfigRequest();
            Amazon.AmplifyGen3.Model.NoSource requestSourceConfig_sourceConfig_NoSource = null;
            if (cmdletContext.SourceConfig_NoSource != null)
            {
                requestSourceConfig_sourceConfig_NoSource = cmdletContext.SourceConfig_NoSource;
            }
            if (requestSourceConfig_sourceConfig_NoSource != null)
            {
                request.SourceConfig.NoSource = requestSourceConfig_sourceConfig_NoSource;
                requestSourceConfigIsNull = false;
            }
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
            if (cmdletContext.WafLogConfig != null)
            {
                request.WafLogConfigs = cmdletContext.WafLogConfig;
            }
            
             // populate Web
            var requestWebIsNull = true;
            request.Web = new Amazon.AmplifyGen3.Model.EnvironmentUpdateWebConfigRequest();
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
            Amazon.AmplifyGen3.Model.AccessLogConfigRequest requestWeb_web_AccessLogConfig = null;
            
             // populate AccessLogConfig
            var requestWeb_web_AccessLogConfigIsNull = true;
            requestWeb_web_AccessLogConfig = new Amazon.AmplifyGen3.Model.AccessLogConfigRequest();
            Amazon.AmplifyGen3.Model.CloudWatchLogsDeliveryConfigRequest requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig = null;
            
             // populate CloudWatchLogsConfig
            var requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfigIsNull = true;
            requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig = new Amazon.AmplifyGen3.Model.CloudWatchLogsDeliveryConfigRequest();
            System.Int32? requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate = null;
            if (cmdletContext.Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate = cmdletContext.Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate.Value;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig.SamplingRate = requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate.Value;
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfigIsNull = false;
            }
            Amazon.AmplifyGen3.CloudWatchLogsDeliveryStatus requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_Status = null;
            if (cmdletContext.Web_AccessLogConfig_CloudWatchLogsConfig_Status != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_Status = cmdletContext.Web_AccessLogConfig_CloudWatchLogsConfig_Status;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_Status != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig.Status = requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig_web_AccessLogConfig_CloudWatchLogsConfig_Status;
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfigIsNull = false;
            }
             // determine if requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig should be set to null
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfigIsNull)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig = null;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig != null)
            {
                requestWeb_web_AccessLogConfig.CloudWatchLogsConfig = requestWeb_web_AccessLogConfig_web_AccessLogConfig_CloudWatchLogsConfig;
                requestWeb_web_AccessLogConfigIsNull = false;
            }
            Amazon.AmplifyGen3.Model.S3DeliveryConfigRequest requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config = null;
            
             // populate S3Config
            var requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3ConfigIsNull = true;
            requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config = new Amazon.AmplifyGen3.Model.S3DeliveryConfigRequest();
            System.String requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_BucketArn = null;
            if (cmdletContext.Web_AccessLogConfig_S3Config_BucketArn != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_BucketArn = cmdletContext.Web_AccessLogConfig_S3Config_BucketArn;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_BucketArn != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config.BucketArn = requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_BucketArn;
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3ConfigIsNull = false;
            }
            System.Int32? requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_SamplingRate = null;
            if (cmdletContext.Web_AccessLogConfig_S3Config_SamplingRate != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_SamplingRate = cmdletContext.Web_AccessLogConfig_S3Config_SamplingRate.Value;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_SamplingRate != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config.SamplingRate = requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_SamplingRate.Value;
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3ConfigIsNull = false;
            }
            Amazon.AmplifyGen3.S3DeliveryStatus requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_Status = null;
            if (cmdletContext.Web_AccessLogConfig_S3Config_Status != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_Status = cmdletContext.Web_AccessLogConfig_S3Config_Status;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_Status != null)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config.Status = requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config_web_AccessLogConfig_S3Config_Status;
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3ConfigIsNull = false;
            }
             // determine if requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config should be set to null
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3ConfigIsNull)
            {
                requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config = null;
            }
            if (requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config != null)
            {
                requestWeb_web_AccessLogConfig.S3Config = requestWeb_web_AccessLogConfig_web_AccessLogConfig_S3Config;
                requestWeb_web_AccessLogConfigIsNull = false;
            }
             // determine if requestWeb_web_AccessLogConfig should be set to null
            if (requestWeb_web_AccessLogConfigIsNull)
            {
                requestWeb_web_AccessLogConfig = null;
            }
            if (requestWeb_web_AccessLogConfig != null)
            {
                request.Web.AccessLogConfig = requestWeb_web_AccessLogConfig;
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
        
        private Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.UpdateEnvironmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "UpdateEnvironment");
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
            public System.String AppName { get; set; }
            public System.String Backend_Auth { get; set; }
            public System.Int32? Backend_Database_BackupRetentionDay { get; set; }
            public System.Int32? Backend_Database_MaxBackendCapacityUnit { get; set; }
            public System.Int32? Backend_DatabaseLogConfig_CloudWatchLogsConfig_SamplingRate { get; set; }
            public Amazon.AmplifyGen3.DatabaseCloudWatchLogsDeliveryStatus Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status { get; set; }
            public System.String Backend_DatabaseLogConfig_S3Config_BucketArn { get; set; }
            public System.Int32? Backend_DatabaseLogConfig_S3Config_SamplingRate { get; set; }
            public Amazon.AmplifyGen3.DatabaseS3DeliveryStatus Backend_DatabaseLogConfig_S3Config_Status { get; set; }
            public System.String EnvironmentName { get; set; }
            public System.String EnvironmentRoleArn { get; set; }
            public Amazon.AmplifyGen3.EnvironmentRolePermissionMode EnvironmentRolePermissionMode { get; set; }
            public Amazon.AmplifyGen3.RolloutPreset GradualRolloutConfig_PresetConfig_Preset { get; set; }
            public System.String NetworkConfig_BuildNetworkConnectorArn { get; set; }
            public System.String NetworkConfig_ComputeNetworkConnectorArn { get; set; }
            public List<System.String> SourceConfig_GitSource_BranchMatchPattern { get; set; }
            public List<System.String> SourceConfig_GitSource_DeploymentTriggerEvent { get; set; }
            public Amazon.AmplifyGen3.Model.NoSource SourceConfig_NoSource { get; set; }
            public List<Amazon.AmplifyGen3.Model.WafLogConfigRequest> WafLogConfig { get; set; }
            public System.Int32? Web_AccessLogConfig_CloudWatchLogsConfig_SamplingRate { get; set; }
            public Amazon.AmplifyGen3.CloudWatchLogsDeliveryStatus Web_AccessLogConfig_CloudWatchLogsConfig_Status { get; set; }
            public System.String Web_AccessLogConfig_S3Config_BucketArn { get; set; }
            public System.Int32? Web_AccessLogConfig_S3Config_SamplingRate { get; set; }
            public Amazon.AmplifyGen3.S3DeliveryStatus Web_AccessLogConfig_S3Config_Status { get; set; }
            public Amazon.AmplifyGen3.EnvironmentAliasRoutingMode Web_EnvironmentAliasConfig_RoutingMode { get; set; }
            public System.Int32? Web_SkewProtectionConfig_CookieMaxAgeSecond { get; set; }
            public Amazon.AmplifyGen3.SkewProtectionStatus Web_SkewProtectionConfig_Status { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.UpdateEnvironmentResponse, UpdateAMPG3EnvironmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
