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
using Amazon.Continuum;
using Amazon.Continuum.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CONT
{
    /// <summary>
    /// Creates an environment and starts its validation and any requested provisioning. Storage
    /// provisioning and dependency checks may continue after the initial 201 response; use
    /// GetEnvironment to observe completion.
    /// </summary>
    [Cmdlet("New", "CONTEnvironment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Continuum.Model.CreateEnvironmentResponse")]
    [AWSCmdlet("Calls the AWS Continuum CreateEnvironment API operation.", Operation = new[] {"CreateEnvironment"}, SelectReturnType = typeof(Amazon.Continuum.Model.CreateEnvironmentResponse))]
    [AWSCmdletOutput("Amazon.Continuum.Model.CreateEnvironmentResponse",
        "This cmdlet returns an Amazon.Continuum.Model.CreateEnvironmentResponse object containing multiple properties."
    )]
    public partial class NewCONTEnvironmentCmdlet : AmazonContinuumClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain
        /// <summary>
        /// <para>
        /// <para>The allowed Domains.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomains")]
        public System.String[] Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain { get; set; }
        #endregion
        
        #region Parameter Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode
        /// <summary>
        /// <para>
        /// <para>Which findings Continuum pursues, by the severity reported when the finding is created.
        /// Defaults to COMPREHENSIVE.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Continuum.FocusMode")]
        public Amazon.Continuum.FocusMode Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode { get; set; }
        #endregion
        
        #region Parameter Configuration_PentestConfiguration_AwsResources_IamRole
        /// <summary>
        /// <para>
        /// <para>IAM role ARNs. The caller must have <c>iam:PassRole</c> permission for every role
        /// supplied.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_AwsResources_IamRoles")]
        public System.String[] Configuration_PentestConfiguration_AwsResources_IamRole { get; set; }
        #endregion
        
        #region Parameter Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn
        /// <summary>
        /// <para>
        /// <para>Lambda function ARNs used to retrieve tester credentials for pentests.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_AwsResources_LambdaFunctionArns")]
        public System.String[] Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn { get; set; }
        #endregion
        
        #region Parameter Configuration_PentestConfiguration_AwsResources_LogGroup
        /// <summary>
        /// <para>
        /// <para>CloudWatch log group ARNs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_AwsResources_LogGroups")]
        public System.String[] Configuration_PentestConfiguration_AwsResources_LogGroup { get; set; }
        #endregion
        
        #region Parameter Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan
        /// <summary>
        /// <para>
        /// <para>Maximum new issues per scan, 1 to 1000. 0 removes the cap.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the resource.</para>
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
        
        #region Parameter Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy
        /// <summary>
        /// <para>
        /// <para>The patch Creation Policy.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Continuum.PatchCreationPolicy")]
        public Amazon.Continuum.PatchCreationPolicy Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy { get; set; }
        #endregion
        
        #region Parameter Configuration_CodeConfiguration_SourceConfiguration_RepositorySource
        /// <summary>
        /// <para>
        /// <para>The repository Sources.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_CodeConfiguration_SourceConfiguration_RepositorySources")]
        public Amazon.Continuum.Model.EnvironmentRepositorySource[] Configuration_CodeConfiguration_SourceConfiguration_RepositorySource { get; set; }
        #endregion
        
        #region Parameter Configuration_PentestConfiguration_AwsResources_S3Bucket
        /// <summary>
        /// <para>
        /// <para>S3 bucket ARNs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_AwsResources_S3Buckets")]
        public System.String[] Configuration_PentestConfiguration_AwsResources_S3Bucket { get; set; }
        #endregion
        
        #region Parameter Configuration_CodeConfiguration_SourceConfiguration_S3Source
        /// <summary>
        /// <para>
        /// <para>The s3 Sources.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_CodeConfiguration_SourceConfiguration_S3Sources")]
        public Amazon.Continuum.Model.EnvironmentS3IntegrationSource[] Configuration_CodeConfiguration_SourceConfiguration_S3Source { get; set; }
        #endregion
        
        #region Parameter Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency
        /// <summary>
        /// <para>
        /// <para>The scan Frequency.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency { get; set; }
        #endregion
        
        #region Parameter Configuration_PentestConfiguration_AwsResources_SecretArn
        /// <summary>
        /// <para>
        /// <para>SecretsManager secret ARNs used to store tester credentials for pentests.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_AwsResources_SecretArns")]
        public System.String[] Configuration_PentestConfiguration_AwsResources_SecretArn { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// Tags to add to the environment when it is created.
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
        
        #region Parameter Configuration_PentestConfiguration_TargetDomainId
        /// <summary>
        /// <para>
        /// <para>List of target domain IDs that can be used in pentests. Each ID names a target domain
        /// in the caller's account, with the ARN <c>arn:{partition}:continuum:{region}:{account}:pentest-target-domain/{targetDomainId}</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_TargetDomainIds")]
        public System.String[] Configuration_PentestConfiguration_TargetDomainId { get; set; }
        #endregion
        
        #region Parameter Configuration_PentestConfiguration_AwsResources_Vpc
        /// <summary>
        /// <para>
        /// <para>VPC configurations.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Configuration_PentestConfiguration_AwsResources_Vpcs")]
        public Amazon.Continuum.Model.PentestVpc[] Configuration_PentestConfiguration_AwsResources_Vpc { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Continuum.Model.CreateEnvironmentResponse).
        /// Specifying the name of a property of type Amazon.Continuum.Model.CreateEnvironmentResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CONTEnvironment (CreateEnvironment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Continuum.Model.CreateEnvironmentResponse, NewCONTEnvironmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode = this.Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode;
            context.Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan = this.Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan;
            if (this.Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain != null)
            {
                context.Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain = new List<System.String>(this.Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain);
            }
            context.Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy = this.Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy;
            context.Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency = this.Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency;
            if (this.Configuration_CodeConfiguration_SourceConfiguration_RepositorySource != null)
            {
                context.Configuration_CodeConfiguration_SourceConfiguration_RepositorySource = new List<Amazon.Continuum.Model.EnvironmentRepositorySource>(this.Configuration_CodeConfiguration_SourceConfiguration_RepositorySource);
            }
            if (this.Configuration_CodeConfiguration_SourceConfiguration_S3Source != null)
            {
                context.Configuration_CodeConfiguration_SourceConfiguration_S3Source = new List<Amazon.Continuum.Model.EnvironmentS3IntegrationSource>(this.Configuration_CodeConfiguration_SourceConfiguration_S3Source);
            }
            if (this.Configuration_PentestConfiguration_AwsResources_IamRole != null)
            {
                context.Configuration_PentestConfiguration_AwsResources_IamRole = new List<System.String>(this.Configuration_PentestConfiguration_AwsResources_IamRole);
            }
            if (this.Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn != null)
            {
                context.Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn = new List<System.String>(this.Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn);
            }
            if (this.Configuration_PentestConfiguration_AwsResources_LogGroup != null)
            {
                context.Configuration_PentestConfiguration_AwsResources_LogGroup = new List<System.String>(this.Configuration_PentestConfiguration_AwsResources_LogGroup);
            }
            if (this.Configuration_PentestConfiguration_AwsResources_S3Bucket != null)
            {
                context.Configuration_PentestConfiguration_AwsResources_S3Bucket = new List<System.String>(this.Configuration_PentestConfiguration_AwsResources_S3Bucket);
            }
            if (this.Configuration_PentestConfiguration_AwsResources_SecretArn != null)
            {
                context.Configuration_PentestConfiguration_AwsResources_SecretArn = new List<System.String>(this.Configuration_PentestConfiguration_AwsResources_SecretArn);
            }
            if (this.Configuration_PentestConfiguration_AwsResources_Vpc != null)
            {
                context.Configuration_PentestConfiguration_AwsResources_Vpc = new List<Amazon.Continuum.Model.PentestVpc>(this.Configuration_PentestConfiguration_AwsResources_Vpc);
            }
            if (this.Configuration_PentestConfiguration_TargetDomainId != null)
            {
                context.Configuration_PentestConfiguration_TargetDomainId = new List<System.String>(this.Configuration_PentestConfiguration_TargetDomainId);
            }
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
            var request = new Amazon.Continuum.Model.CreateEnvironmentRequest();
            
            
             // populate Configuration
            var requestConfigurationIsNull = true;
            request.Configuration = new Amazon.Continuum.Model.CreateEnvironmentConfiguration();
            Amazon.Continuum.Model.CreateCodeConfiguration requestConfiguration_configuration_CodeConfiguration = null;
            
             // populate CodeConfiguration
            var requestConfiguration_configuration_CodeConfigurationIsNull = true;
            requestConfiguration_configuration_CodeConfiguration = new Amazon.Continuum.Model.CreateCodeConfiguration();
            Amazon.Continuum.Model.EnvironmentSourceConfiguration requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration = null;
            
             // populate SourceConfiguration
            var requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfigurationIsNull = true;
            requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration = new Amazon.Continuum.Model.EnvironmentSourceConfiguration();
            List<Amazon.Continuum.Model.EnvironmentRepositorySource> requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_RepositorySource = null;
            if (cmdletContext.Configuration_CodeConfiguration_SourceConfiguration_RepositorySource != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_RepositorySource = cmdletContext.Configuration_CodeConfiguration_SourceConfiguration_RepositorySource;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_RepositorySource != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration.RepositorySources = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_RepositorySource;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfigurationIsNull = false;
            }
            List<Amazon.Continuum.Model.EnvironmentS3IntegrationSource> requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_S3Source = null;
            if (cmdletContext.Configuration_CodeConfiguration_SourceConfiguration_S3Source != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_S3Source = cmdletContext.Configuration_CodeConfiguration_SourceConfiguration_S3Source;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_S3Source != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration.S3Sources = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration_configuration_CodeConfiguration_SourceConfiguration_S3Source;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfigurationIsNull = false;
            }
             // determine if requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration should be set to null
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfigurationIsNull)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration = null;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration != null)
            {
                requestConfiguration_configuration_CodeConfiguration.SourceConfiguration = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_SourceConfiguration;
                requestConfiguration_configuration_CodeConfigurationIsNull = false;
            }
            Amazon.Continuum.Model.EnvironmentConfiguration requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration = null;
            
             // populate EnvironmentConfiguration
            var requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull = true;
            requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration = new Amazon.Continuum.Model.EnvironmentConfiguration();
            Amazon.Continuum.FocusMode requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode = null;
            if (cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode = cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration.FocusMode = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull = false;
            }
            Amazon.Continuum.PatchCreationPolicy requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy = null;
            if (cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy = cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration.PatchCreationPolicy = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull = false;
            }
            System.String requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency = null;
            if (cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency = cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration.ScanFrequency = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull = false;
            }
            Amazon.Continuum.Model.IssueBudget requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget = null;
            
             // populate IssueBudget
            var requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudgetIsNull = true;
            requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget = new Amazon.Continuum.Model.IssueBudget();
            System.Int32? requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan = null;
            if (cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan = cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan.Value;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget.MaxIssuesPerScan = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan.Value;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudgetIsNull = false;
            }
             // determine if requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget should be set to null
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudgetIsNull)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget = null;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration.IssueBudget = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull = false;
            }
            Amazon.Continuum.Model.EnvironmentNetworkConfiguration requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network = null;
            
             // populate Network
            var requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_NetworkIsNull = true;
            requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network = new Amazon.Continuum.Model.EnvironmentNetworkConfiguration();
            List<System.String> requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network_configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain = null;
            if (cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network_configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain = cmdletContext.Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network_configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network.AllowedDomains = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network_configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_NetworkIsNull = false;
            }
             // determine if requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network should be set to null
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_NetworkIsNull)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network = null;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network != null)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration.Network = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration_Network;
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull = false;
            }
             // determine if requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration should be set to null
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfigurationIsNull)
            {
                requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration = null;
            }
            if (requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration != null)
            {
                requestConfiguration_configuration_CodeConfiguration.EnvironmentConfiguration = requestConfiguration_configuration_CodeConfiguration_configuration_CodeConfiguration_EnvironmentConfiguration;
                requestConfiguration_configuration_CodeConfigurationIsNull = false;
            }
             // determine if requestConfiguration_configuration_CodeConfiguration should be set to null
            if (requestConfiguration_configuration_CodeConfigurationIsNull)
            {
                requestConfiguration_configuration_CodeConfiguration = null;
            }
            if (requestConfiguration_configuration_CodeConfiguration != null)
            {
                request.Configuration.CodeConfiguration = requestConfiguration_configuration_CodeConfiguration;
                requestConfigurationIsNull = false;
            }
            Amazon.Continuum.Model.PentestConfigurationInput requestConfiguration_configuration_PentestConfiguration = null;
            
             // populate PentestConfiguration
            var requestConfiguration_configuration_PentestConfigurationIsNull = true;
            requestConfiguration_configuration_PentestConfiguration = new Amazon.Continuum.Model.PentestConfigurationInput();
            List<System.String> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_TargetDomainId = null;
            if (cmdletContext.Configuration_PentestConfiguration_TargetDomainId != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_TargetDomainId = cmdletContext.Configuration_PentestConfiguration_TargetDomainId;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_TargetDomainId != null)
            {
                requestConfiguration_configuration_PentestConfiguration.TargetDomainIds = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_TargetDomainId;
                requestConfiguration_configuration_PentestConfigurationIsNull = false;
            }
            Amazon.Continuum.Model.PentestAwsResources requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources = null;
            
             // populate AwsResources
            var requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = true;
            requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources = new Amazon.Continuum.Model.PentestAwsResources();
            List<System.String> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_IamRole = null;
            if (cmdletContext.Configuration_PentestConfiguration_AwsResources_IamRole != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_IamRole = cmdletContext.Configuration_PentestConfiguration_AwsResources_IamRole;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_IamRole != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources.IamRoles = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_IamRole;
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LambdaFunctionArn = null;
            if (cmdletContext.Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LambdaFunctionArn = cmdletContext.Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LambdaFunctionArn != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources.LambdaFunctionArns = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LambdaFunctionArn;
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LogGroup = null;
            if (cmdletContext.Configuration_PentestConfiguration_AwsResources_LogGroup != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LogGroup = cmdletContext.Configuration_PentestConfiguration_AwsResources_LogGroup;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LogGroup != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources.LogGroups = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_LogGroup;
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_S3Bucket = null;
            if (cmdletContext.Configuration_PentestConfiguration_AwsResources_S3Bucket != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_S3Bucket = cmdletContext.Configuration_PentestConfiguration_AwsResources_S3Bucket;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_S3Bucket != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources.S3Buckets = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_S3Bucket;
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = false;
            }
            List<System.String> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_SecretArn = null;
            if (cmdletContext.Configuration_PentestConfiguration_AwsResources_SecretArn != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_SecretArn = cmdletContext.Configuration_PentestConfiguration_AwsResources_SecretArn;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_SecretArn != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources.SecretArns = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_SecretArn;
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = false;
            }
            List<Amazon.Continuum.Model.PentestVpc> requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_Vpc = null;
            if (cmdletContext.Configuration_PentestConfiguration_AwsResources_Vpc != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_Vpc = cmdletContext.Configuration_PentestConfiguration_AwsResources_Vpc;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_Vpc != null)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources.Vpcs = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources_configuration_PentestConfiguration_AwsResources_Vpc;
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull = false;
            }
             // determine if requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources should be set to null
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResourcesIsNull)
            {
                requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources = null;
            }
            if (requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources != null)
            {
                requestConfiguration_configuration_PentestConfiguration.AwsResources = requestConfiguration_configuration_PentestConfiguration_configuration_PentestConfiguration_AwsResources;
                requestConfiguration_configuration_PentestConfigurationIsNull = false;
            }
             // determine if requestConfiguration_configuration_PentestConfiguration should be set to null
            if (requestConfiguration_configuration_PentestConfigurationIsNull)
            {
                requestConfiguration_configuration_PentestConfiguration = null;
            }
            if (requestConfiguration_configuration_PentestConfiguration != null)
            {
                request.Configuration.PentestConfiguration = requestConfiguration_configuration_PentestConfiguration;
                requestConfigurationIsNull = false;
            }
             // determine if request.Configuration should be set to null
            if (requestConfigurationIsNull)
            {
                request.Configuration = null;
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
        
        private Amazon.Continuum.Model.CreateEnvironmentResponse CallAWSServiceOperation(IAmazonContinuum client, Amazon.Continuum.Model.CreateEnvironmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Continuum", "CreateEnvironment");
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
            public Amazon.Continuum.FocusMode Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode { get; set; }
            public System.Int32? Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan { get; set; }
            public List<System.String> Configuration_CodeConfiguration_EnvironmentConfiguration_Network_AllowedDomain { get; set; }
            public Amazon.Continuum.PatchCreationPolicy Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy { get; set; }
            public System.String Configuration_CodeConfiguration_EnvironmentConfiguration_ScanFrequency { get; set; }
            public List<Amazon.Continuum.Model.EnvironmentRepositorySource> Configuration_CodeConfiguration_SourceConfiguration_RepositorySource { get; set; }
            public List<Amazon.Continuum.Model.EnvironmentS3IntegrationSource> Configuration_CodeConfiguration_SourceConfiguration_S3Source { get; set; }
            public List<System.String> Configuration_PentestConfiguration_AwsResources_IamRole { get; set; }
            public List<System.String> Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn { get; set; }
            public List<System.String> Configuration_PentestConfiguration_AwsResources_LogGroup { get; set; }
            public List<System.String> Configuration_PentestConfiguration_AwsResources_S3Bucket { get; set; }
            public List<System.String> Configuration_PentestConfiguration_AwsResources_SecretArn { get; set; }
            public List<Amazon.Continuum.Model.PentestVpc> Configuration_PentestConfiguration_AwsResources_Vpc { get; set; }
            public List<System.String> Configuration_PentestConfiguration_TargetDomainId { get; set; }
            public System.String Name { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.Continuum.Model.CreateEnvironmentResponse, NewCONTEnvironmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
