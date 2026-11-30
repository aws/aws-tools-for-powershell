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
using Amazon.SageMaker;
using Amazon.SageMaker.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SM
{
    /// <summary>
    /// Creates an MLflow Tracking Server using a general purpose Amazon S3 bucket as the
    /// artifact store.
    /// </summary>
    [Cmdlet("New", "SMMlflowApp", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Amazon SageMaker Service CreateMlflowApp API operation.", Operation = new[] {"CreateMlflowApp"}, SelectReturnType = typeof(Amazon.SageMaker.Model.CreateMlflowAppResponse))]
    [AWSCmdletOutput("System.String or Amazon.SageMaker.Model.CreateMlflowAppResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.SageMaker.Model.CreateMlflowAppResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewSMMlflowAppCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccountDefaultStatus
        /// <summary>
        /// <para>
        /// <para>Indicates whether this MLflow app is the default for the entire account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SageMaker.AccountDefaultStatus")]
        public Amazon.SageMaker.AccountDefaultStatus AccountDefaultStatus { get; set; }
        #endregion
        
        #region Parameter AccessControlConfiguration_AdminPrincipalArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the IAM role that you designate as the Platform Admin for the MLflow App.
        /// When you use this role while FGAC is enabled, you have unrestricted access inside
        /// the app. You can set the Platform Admin only with <c>CreateMlflowApp</c> or <c>UpdateMlflowApp</c>,
        /// not from the MLflow UI or MLflow APIs.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AccessControlConfiguration_AdminPrincipalArn { get; set; }
        #endregion
        
        #region Parameter ArtifactStoreUri
        /// <summary>
        /// <para>
        /// <para>The S3 URI for a general purpose bucket to use as the MLflow App artifact store.</para>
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
        public System.String ArtifactStoreUri { get; set; }
        #endregion
        
        #region Parameter DefaultDomainIdList
        /// <summary>
        /// <para>
        /// <para>List of SageMaker domain IDs for which this MLflow App is used as the default.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] DefaultDomainIdList { get; set; }
        #endregion
        
        #region Parameter KmsKeyId
        /// <summary>
        /// <para>
        /// <para>The ID of the Amazon Web Services KMS key used to encrypt the data at rest associated
        /// with the MLflow App. If you don't specify a value, the MLflow App is not encrypted
        /// with a customer-managed key.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyId { get; set; }
        #endregion
        
        #region Parameter ModelRegistrationMode
        /// <summary>
        /// <para>
        /// <para>Whether to enable or disable automatic registration of new MLflow models to the SageMaker
        /// Model Registry. To enable automatic model registration, set this value to <c>AutoModelRegistrationEnabled</c>.
        /// To disable automatic model registration, set this value to <c>AutoModelRegistrationDisabled</c>.
        /// If not specified, <c>AutomaticModelRegistration</c> defaults to <c>AutoModelRegistrationDisabled</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SageMaker.ModelRegistrationMode")]
        public Amazon.SageMaker.ModelRegistrationMode ModelRegistrationMode { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>A string identifying the MLflow app name. This string is not part of the tracking
        /// server ARN.</para>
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
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) for an IAM role in your account that the MLflow App
        /// uses to access the artifact store in Amazon S3. The role should have the <c>AmazonS3FullAccess</c>
        /// permission.</para>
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
        public System.String RoleArn { get; set; }
        #endregion
        
        #region Parameter AccessControlConfiguration_Status
        /// <summary>
        /// <para>
        /// <para>Specifies whether the MLflow App uses fine-grained access control (FGAC). If you don't
        /// specify this parameter, the app doesn't use FGAC. Valid values:</para><ul><li><para><c>ENABLED</c> – You must register each principal other than the Platform Admin and
        /// grant it access before it has permissions in the app.</para></li><li><para><c>DISABLED</c> – The app uses IAM-only access.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SageMaker.AccessControlStatus")]
        public Amazon.SageMaker.AccessControlStatus AccessControlConfiguration_Status { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags consisting of key-value pairs used to manage metadata for the MLflow App.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.SageMaker.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter WeeklyMaintenanceWindowStart
        /// <summary>
        /// <para>
        /// <para>The day and time of the week in Coordinated Universal Time (UTC) 24-hour standard
        /// time that weekly maintenance updates are scheduled. For example: TUE:03:30.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WeeklyMaintenanceWindowStart { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Arn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.CreateMlflowAppResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.CreateMlflowAppResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Arn";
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
                nameof(this.RoleArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SMMlflowApp (CreateMlflowApp)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.CreateMlflowAppResponse, NewSMMlflowAppCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AccessControlConfiguration_AdminPrincipalArn = this.AccessControlConfiguration_AdminPrincipalArn;
            context.AccessControlConfiguration_Status = this.AccessControlConfiguration_Status;
            context.AccountDefaultStatus = this.AccountDefaultStatus;
            context.ArtifactStoreUri = this.ArtifactStoreUri;
            #if MODULAR
            if (this.ArtifactStoreUri == null && ParameterWasBound(nameof(this.ArtifactStoreUri)))
            {
                WriteWarning("You are passing $null as a value for parameter ArtifactStoreUri which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.DefaultDomainIdList != null)
            {
                context.DefaultDomainIdList = new List<System.String>(this.DefaultDomainIdList);
            }
            context.KmsKeyId = this.KmsKeyId;
            context.ModelRegistrationMode = this.ModelRegistrationMode;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RoleArn = this.RoleArn;
            #if MODULAR
            if (this.RoleArn == null && ParameterWasBound(nameof(this.RoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter RoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.SageMaker.Model.Tag>(this.Tag);
            }
            context.WeeklyMaintenanceWindowStart = this.WeeklyMaintenanceWindowStart;
            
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
            var request = new Amazon.SageMaker.Model.CreateMlflowAppRequest();
            
            
             // populate AccessControlConfiguration
            var requestAccessControlConfigurationIsNull = true;
            request.AccessControlConfiguration = new Amazon.SageMaker.Model.AccessControlConfiguration();
            System.String requestAccessControlConfiguration_accessControlConfiguration_AdminPrincipalArn = null;
            if (cmdletContext.AccessControlConfiguration_AdminPrincipalArn != null)
            {
                requestAccessControlConfiguration_accessControlConfiguration_AdminPrincipalArn = cmdletContext.AccessControlConfiguration_AdminPrincipalArn;
            }
            if (requestAccessControlConfiguration_accessControlConfiguration_AdminPrincipalArn != null)
            {
                request.AccessControlConfiguration.AdminPrincipalArn = requestAccessControlConfiguration_accessControlConfiguration_AdminPrincipalArn;
                requestAccessControlConfigurationIsNull = false;
            }
            Amazon.SageMaker.AccessControlStatus requestAccessControlConfiguration_accessControlConfiguration_Status = null;
            if (cmdletContext.AccessControlConfiguration_Status != null)
            {
                requestAccessControlConfiguration_accessControlConfiguration_Status = cmdletContext.AccessControlConfiguration_Status;
            }
            if (requestAccessControlConfiguration_accessControlConfiguration_Status != null)
            {
                request.AccessControlConfiguration.Status = requestAccessControlConfiguration_accessControlConfiguration_Status;
                requestAccessControlConfigurationIsNull = false;
            }
             // determine if request.AccessControlConfiguration should be set to null
            if (requestAccessControlConfigurationIsNull)
            {
                request.AccessControlConfiguration = null;
            }
            if (cmdletContext.AccountDefaultStatus != null)
            {
                request.AccountDefaultStatus = cmdletContext.AccountDefaultStatus;
            }
            if (cmdletContext.ArtifactStoreUri != null)
            {
                request.ArtifactStoreUri = cmdletContext.ArtifactStoreUri;
            }
            if (cmdletContext.DefaultDomainIdList != null)
            {
                request.DefaultDomainIdList = cmdletContext.DefaultDomainIdList;
            }
            if (cmdletContext.KmsKeyId != null)
            {
                request.KmsKeyId = cmdletContext.KmsKeyId;
            }
            if (cmdletContext.ModelRegistrationMode != null)
            {
                request.ModelRegistrationMode = cmdletContext.ModelRegistrationMode;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.RoleArn != null)
            {
                request.RoleArn = cmdletContext.RoleArn;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.WeeklyMaintenanceWindowStart != null)
            {
                request.WeeklyMaintenanceWindowStart = cmdletContext.WeeklyMaintenanceWindowStart;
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
        
        private Amazon.SageMaker.Model.CreateMlflowAppResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.CreateMlflowAppRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "CreateMlflowApp");
            try
            {
                return client.CreateMlflowAppAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AccessControlConfiguration_AdminPrincipalArn { get; set; }
            public Amazon.SageMaker.AccessControlStatus AccessControlConfiguration_Status { get; set; }
            public Amazon.SageMaker.AccountDefaultStatus AccountDefaultStatus { get; set; }
            public System.String ArtifactStoreUri { get; set; }
            public List<System.String> DefaultDomainIdList { get; set; }
            public System.String KmsKeyId { get; set; }
            public Amazon.SageMaker.ModelRegistrationMode ModelRegistrationMode { get; set; }
            public System.String Name { get; set; }
            public System.String RoleArn { get; set; }
            public List<Amazon.SageMaker.Model.Tag> Tag { get; set; }
            public System.String WeeklyMaintenanceWindowStart { get; set; }
            public System.Func<Amazon.SageMaker.Model.CreateMlflowAppResponse, NewSMMlflowAppCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Arn;
        }
        
    }
}
