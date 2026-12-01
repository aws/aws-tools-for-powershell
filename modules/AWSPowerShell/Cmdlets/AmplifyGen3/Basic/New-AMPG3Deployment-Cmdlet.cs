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
    /// Creates a deployment for an environment of a Gen 3 app.
    /// </summary>
    [Cmdlet("New", "AMPG3Deployment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AmplifyGen3.Model.CreateDeploymentResponse")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 CreateDeployment API operation.", Operation = new[] {"CreateDeployment"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.CreateDeploymentResponse))]
    [AWSCmdletOutput("Amazon.AmplifyGen3.Model.CreateDeploymentResponse",
        "This cmdlet returns an Amazon.AmplifyGen3.Model.CreateDeploymentResponse object containing multiple properties."
    )]
    public partial class NewAMPG3DeploymentCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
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
        
        #region Parameter BranchArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the branch to deploy to. This applies only to an
        /// app with a backend. The branch must belong to the same app and environment. In the
        /// Production environment, it must be the production branch. If you omit this, Amplify
        /// chooses the branch and creates it if it doesn't exist.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String BranchArn { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the deployment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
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
        
        #region Parameter SourceConfig_GitSource_GitRef
        /// <summary>
        /// <para>
        /// <para>The Git reference to deploy, such as a branch or tag.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_GitSource_GitRef { get; set; }
        #endregion
        
        #region Parameter PublishableKeyAction
        /// <summary>
        /// <para>
        /// <para>Specifies what the deployment does with the branch's publishable key, for an app with
        /// a backend. CREATE_NEW creates a new key that this deployment and later deployments
        /// use. The previous key stays active until you revoke it with RevokeApiKey. REUSE, the
        /// default, uses the branch's current key.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.PublishableKeyAction")]
        public Amazon.AmplifyGen3.PublishableKeyAction PublishableKeyAction { get; set; }
        #endregion
        
        #region Parameter SourceConfig_ManualUploadSource_SourceType
        /// <summary>
        /// <para>
        /// <para>The type of source, such as source code or a prebuilt artifact.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.SourceType")]
        public Amazon.AmplifyGen3.SourceType SourceConfig_ManualUploadSource_SourceType { get; set; }
        #endregion
        
        #region Parameter SourceConfig_ManualUploadSource_SourceUploadId
        /// <summary>
        /// <para>
        /// <para>The ID of the source upload.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_ManualUploadSource_SourceUploadId { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.CreateDeploymentResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.CreateDeploymentResponse will result in that property being returned.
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
                nameof(this.AppName),
                nameof(this.EnvironmentName)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AMPG3Deployment (CreateDeployment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.CreateDeploymentResponse, NewAMPG3DeploymentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.BranchArn = this.BranchArn;
            context.Description = this.Description;
            context.EnvironmentName = this.EnvironmentName;
            #if MODULAR
            if (this.EnvironmentName == null && ParameterWasBound(nameof(this.EnvironmentName)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PublishableKeyAction = this.PublishableKeyAction;
            context.SourceConfig_GitSource_GitRef = this.SourceConfig_GitSource_GitRef;
            context.SourceConfig_ManualUploadSource_SourceType = this.SourceConfig_ManualUploadSource_SourceType;
            context.SourceConfig_ManualUploadSource_SourceUploadId = this.SourceConfig_ManualUploadSource_SourceUploadId;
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
            var request = new Amazon.AmplifyGen3.Model.CreateDeploymentRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            if (cmdletContext.BranchArn != null)
            {
                request.BranchArn = cmdletContext.BranchArn;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.EnvironmentName != null)
            {
                request.EnvironmentName = cmdletContext.EnvironmentName;
            }
            if (cmdletContext.PublishableKeyAction != null)
            {
                request.PublishableKeyAction = cmdletContext.PublishableKeyAction;
            }
            
             // populate SourceConfig
            var requestSourceConfigIsNull = true;
            request.SourceConfig = new Amazon.AmplifyGen3.Model.DeploymentSourceConfigRequest();
            Amazon.AmplifyGen3.Model.DeploymentGitSourceRequest requestSourceConfig_sourceConfig_GitSource = null;
            
             // populate GitSource
            var requestSourceConfig_sourceConfig_GitSourceIsNull = true;
            requestSourceConfig_sourceConfig_GitSource = new Amazon.AmplifyGen3.Model.DeploymentGitSourceRequest();
            System.String requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_GitRef = null;
            if (cmdletContext.SourceConfig_GitSource_GitRef != null)
            {
                requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_GitRef = cmdletContext.SourceConfig_GitSource_GitRef;
            }
            if (requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_GitRef != null)
            {
                requestSourceConfig_sourceConfig_GitSource.GitRef = requestSourceConfig_sourceConfig_GitSource_sourceConfig_GitSource_GitRef;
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
            Amazon.AmplifyGen3.Model.DeploymentManualUploadSourceRequest requestSourceConfig_sourceConfig_ManualUploadSource = null;
            
             // populate ManualUploadSource
            var requestSourceConfig_sourceConfig_ManualUploadSourceIsNull = true;
            requestSourceConfig_sourceConfig_ManualUploadSource = new Amazon.AmplifyGen3.Model.DeploymentManualUploadSourceRequest();
            Amazon.AmplifyGen3.SourceType requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceType = null;
            if (cmdletContext.SourceConfig_ManualUploadSource_SourceType != null)
            {
                requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceType = cmdletContext.SourceConfig_ManualUploadSource_SourceType;
            }
            if (requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceType != null)
            {
                requestSourceConfig_sourceConfig_ManualUploadSource.SourceType = requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceType;
                requestSourceConfig_sourceConfig_ManualUploadSourceIsNull = false;
            }
            System.String requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceUploadId = null;
            if (cmdletContext.SourceConfig_ManualUploadSource_SourceUploadId != null)
            {
                requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceUploadId = cmdletContext.SourceConfig_ManualUploadSource_SourceUploadId;
            }
            if (requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceUploadId != null)
            {
                requestSourceConfig_sourceConfig_ManualUploadSource.SourceUploadId = requestSourceConfig_sourceConfig_ManualUploadSource_sourceConfig_ManualUploadSource_SourceUploadId;
                requestSourceConfig_sourceConfig_ManualUploadSourceIsNull = false;
            }
             // determine if requestSourceConfig_sourceConfig_ManualUploadSource should be set to null
            if (requestSourceConfig_sourceConfig_ManualUploadSourceIsNull)
            {
                requestSourceConfig_sourceConfig_ManualUploadSource = null;
            }
            if (requestSourceConfig_sourceConfig_ManualUploadSource != null)
            {
                request.SourceConfig.ManualUploadSource = requestSourceConfig_sourceConfig_ManualUploadSource;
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
        
        private Amazon.AmplifyGen3.Model.CreateDeploymentResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.CreateDeploymentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "CreateDeployment");
            try
            {
                return client.CreateDeploymentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String BranchArn { get; set; }
            public System.String Description { get; set; }
            public System.String EnvironmentName { get; set; }
            public Amazon.AmplifyGen3.PublishableKeyAction PublishableKeyAction { get; set; }
            public System.String SourceConfig_GitSource_GitRef { get; set; }
            public Amazon.AmplifyGen3.SourceType SourceConfig_ManualUploadSource_SourceType { get; set; }
            public System.String SourceConfig_ManualUploadSource_SourceUploadId { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.CreateDeploymentResponse, NewAMPG3DeploymentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
