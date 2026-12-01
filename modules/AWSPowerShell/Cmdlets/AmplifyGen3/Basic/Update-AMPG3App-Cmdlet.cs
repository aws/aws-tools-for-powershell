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
    /// Updates a Gen 3 app.
    /// </summary>
    [Cmdlet("Update", "AMPG3App", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 UpdateApp API operation.", Operation = new[] {"UpdateApp"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.UpdateAppResponse))]
    [AWSCmdletOutput("None or Amazon.AmplifyGen3.Model.UpdateAppResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.AmplifyGen3.Model.UpdateAppResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateAMPG3AppCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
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
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String AppName { get; set; }
        #endregion
        
        #region Parameter Web_BuildConfig_BuildCommand
        /// <summary>
        /// <para>
        /// <para>The command that builds the application.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Web_BuildConfig_BuildCommand { get; set; }
        #endregion
        
        #region Parameter Web_BuildConfig_InstallCommand
        /// <summary>
        /// <para>
        /// <para>The command that installs dependencies during the build.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Web_BuildConfig_InstallCommand { get; set; }
        #endregion
        
        #region Parameter Backend_MigrationsDirectory
        /// <summary>
        /// <para>
        /// <para>The directory that contains the migration files, relative to the root of the source.
        /// The default is migrations. Specify an empty string to reset to the default.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Backend_MigrationsDirectory { get; set; }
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
        
        #region Parameter Web_BuildConfig_OutputDirectory
        /// <summary>
        /// <para>
        /// <para>The directory that contains the build output to deploy.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Web_BuildConfig_OutputDirectory { get; set; }
        #endregion
        
        #region Parameter SourceConfig_GitLabSource_Owner
        /// <summary>
        /// <para>
        /// <para>The owner of the repository in the Git provider.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_GitLabSource_Owner { get; set; }
        #endregion
        
        #region Parameter SourceConfig_GitHubSource_RepositoryUrl
        /// <summary>
        /// <para>
        /// <para>The URL of the source repository.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_GitHubSource_RepositoryUrl { get; set; }
        #endregion
        
        #region Parameter SourceConfig_GitLabSource_RepositoryUrl
        /// <summary>
        /// <para>
        /// <para>The URL of the source repository.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_GitLabSource_RepositoryUrl { get; set; }
        #endregion
        
        #region Parameter Web_BuildConfig_RootDirectory
        /// <summary>
        /// <para>
        /// <para>The directory in the repository that contains the application source.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Web_BuildConfig_RootDirectory { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.UpdateAppResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AppName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-AMPG3App (UpdateApp)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.UpdateAppResponse, UpdateAMPG3AppCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Backend_MigrationsDirectory = this.Backend_MigrationsDirectory;
            context.SourceConfig_GitHubSource_RepositoryUrl = this.SourceConfig_GitHubSource_RepositoryUrl;
            context.SourceConfig_GitLabSource_Owner = this.SourceConfig_GitLabSource_Owner;
            context.SourceConfig_GitLabSource_RepositoryUrl = this.SourceConfig_GitLabSource_RepositoryUrl;
            context.SourceConfig_NoSource = this.SourceConfig_NoSource;
            context.Web_BuildConfig_BuildCommand = this.Web_BuildConfig_BuildCommand;
            context.Web_BuildConfig_InstallCommand = this.Web_BuildConfig_InstallCommand;
            context.Web_BuildConfig_OutputDirectory = this.Web_BuildConfig_OutputDirectory;
            context.Web_BuildConfig_RootDirectory = this.Web_BuildConfig_RootDirectory;
            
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
            var request = new Amazon.AmplifyGen3.Model.UpdateAppRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            
             // populate Backend
            var requestBackendIsNull = true;
            request.Backend = new Amazon.AmplifyGen3.Model.AppBackendRequest();
            System.String requestBackend_backend_MigrationsDirectory = null;
            if (cmdletContext.Backend_MigrationsDirectory != null)
            {
                requestBackend_backend_MigrationsDirectory = cmdletContext.Backend_MigrationsDirectory;
            }
            if (requestBackend_backend_MigrationsDirectory != null)
            {
                request.Backend.MigrationsDirectory = requestBackend_backend_MigrationsDirectory;
                requestBackendIsNull = false;
            }
             // determine if request.Backend should be set to null
            if (requestBackendIsNull)
            {
                request.Backend = null;
            }
            
             // populate SourceConfig
            var requestSourceConfigIsNull = true;
            request.SourceConfig = new Amazon.AmplifyGen3.Model.AppUpdateSourceConfigRequest();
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
            Amazon.AmplifyGen3.Model.AppUpdateGitHubSourceRequest requestSourceConfig_sourceConfig_GitHubSource = null;
            
             // populate GitHubSource
            var requestSourceConfig_sourceConfig_GitHubSourceIsNull = true;
            requestSourceConfig_sourceConfig_GitHubSource = new Amazon.AmplifyGen3.Model.AppUpdateGitHubSourceRequest();
            System.String requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_RepositoryUrl = null;
            if (cmdletContext.SourceConfig_GitHubSource_RepositoryUrl != null)
            {
                requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_RepositoryUrl = cmdletContext.SourceConfig_GitHubSource_RepositoryUrl;
            }
            if (requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_RepositoryUrl != null)
            {
                requestSourceConfig_sourceConfig_GitHubSource.RepositoryUrl = requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_RepositoryUrl;
                requestSourceConfig_sourceConfig_GitHubSourceIsNull = false;
            }
             // determine if requestSourceConfig_sourceConfig_GitHubSource should be set to null
            if (requestSourceConfig_sourceConfig_GitHubSourceIsNull)
            {
                requestSourceConfig_sourceConfig_GitHubSource = null;
            }
            if (requestSourceConfig_sourceConfig_GitHubSource != null)
            {
                request.SourceConfig.GitHubSource = requestSourceConfig_sourceConfig_GitHubSource;
                requestSourceConfigIsNull = false;
            }
            Amazon.AmplifyGen3.Model.AppUpdateGitLabSourceRequest requestSourceConfig_sourceConfig_GitLabSource = null;
            
             // populate GitLabSource
            var requestSourceConfig_sourceConfig_GitLabSourceIsNull = true;
            requestSourceConfig_sourceConfig_GitLabSource = new Amazon.AmplifyGen3.Model.AppUpdateGitLabSourceRequest();
            System.String requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_Owner = null;
            if (cmdletContext.SourceConfig_GitLabSource_Owner != null)
            {
                requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_Owner = cmdletContext.SourceConfig_GitLabSource_Owner;
            }
            if (requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_Owner != null)
            {
                requestSourceConfig_sourceConfig_GitLabSource.Owner = requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_Owner;
                requestSourceConfig_sourceConfig_GitLabSourceIsNull = false;
            }
            System.String requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_RepositoryUrl = null;
            if (cmdletContext.SourceConfig_GitLabSource_RepositoryUrl != null)
            {
                requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_RepositoryUrl = cmdletContext.SourceConfig_GitLabSource_RepositoryUrl;
            }
            if (requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_RepositoryUrl != null)
            {
                requestSourceConfig_sourceConfig_GitLabSource.RepositoryUrl = requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_RepositoryUrl;
                requestSourceConfig_sourceConfig_GitLabSourceIsNull = false;
            }
             // determine if requestSourceConfig_sourceConfig_GitLabSource should be set to null
            if (requestSourceConfig_sourceConfig_GitLabSourceIsNull)
            {
                requestSourceConfig_sourceConfig_GitLabSource = null;
            }
            if (requestSourceConfig_sourceConfig_GitLabSource != null)
            {
                request.SourceConfig.GitLabSource = requestSourceConfig_sourceConfig_GitLabSource;
                requestSourceConfigIsNull = false;
            }
             // determine if request.SourceConfig should be set to null
            if (requestSourceConfigIsNull)
            {
                request.SourceConfig = null;
            }
            
             // populate Web
            var requestWebIsNull = true;
            request.Web = new Amazon.AmplifyGen3.Model.AppUpdateWebConfigRequest();
            Amazon.AmplifyGen3.Model.AppUpdateBuildConfigRequest requestWeb_web_BuildConfig = null;
            
             // populate BuildConfig
            var requestWeb_web_BuildConfigIsNull = true;
            requestWeb_web_BuildConfig = new Amazon.AmplifyGen3.Model.AppUpdateBuildConfigRequest();
            System.String requestWeb_web_BuildConfig_web_BuildConfig_BuildCommand = null;
            if (cmdletContext.Web_BuildConfig_BuildCommand != null)
            {
                requestWeb_web_BuildConfig_web_BuildConfig_BuildCommand = cmdletContext.Web_BuildConfig_BuildCommand;
            }
            if (requestWeb_web_BuildConfig_web_BuildConfig_BuildCommand != null)
            {
                requestWeb_web_BuildConfig.BuildCommand = requestWeb_web_BuildConfig_web_BuildConfig_BuildCommand;
                requestWeb_web_BuildConfigIsNull = false;
            }
            System.String requestWeb_web_BuildConfig_web_BuildConfig_InstallCommand = null;
            if (cmdletContext.Web_BuildConfig_InstallCommand != null)
            {
                requestWeb_web_BuildConfig_web_BuildConfig_InstallCommand = cmdletContext.Web_BuildConfig_InstallCommand;
            }
            if (requestWeb_web_BuildConfig_web_BuildConfig_InstallCommand != null)
            {
                requestWeb_web_BuildConfig.InstallCommand = requestWeb_web_BuildConfig_web_BuildConfig_InstallCommand;
                requestWeb_web_BuildConfigIsNull = false;
            }
            System.String requestWeb_web_BuildConfig_web_BuildConfig_OutputDirectory = null;
            if (cmdletContext.Web_BuildConfig_OutputDirectory != null)
            {
                requestWeb_web_BuildConfig_web_BuildConfig_OutputDirectory = cmdletContext.Web_BuildConfig_OutputDirectory;
            }
            if (requestWeb_web_BuildConfig_web_BuildConfig_OutputDirectory != null)
            {
                requestWeb_web_BuildConfig.OutputDirectory = requestWeb_web_BuildConfig_web_BuildConfig_OutputDirectory;
                requestWeb_web_BuildConfigIsNull = false;
            }
            System.String requestWeb_web_BuildConfig_web_BuildConfig_RootDirectory = null;
            if (cmdletContext.Web_BuildConfig_RootDirectory != null)
            {
                requestWeb_web_BuildConfig_web_BuildConfig_RootDirectory = cmdletContext.Web_BuildConfig_RootDirectory;
            }
            if (requestWeb_web_BuildConfig_web_BuildConfig_RootDirectory != null)
            {
                requestWeb_web_BuildConfig.RootDirectory = requestWeb_web_BuildConfig_web_BuildConfig_RootDirectory;
                requestWeb_web_BuildConfigIsNull = false;
            }
             // determine if requestWeb_web_BuildConfig should be set to null
            if (requestWeb_web_BuildConfigIsNull)
            {
                requestWeb_web_BuildConfig = null;
            }
            if (requestWeb_web_BuildConfig != null)
            {
                request.Web.BuildConfig = requestWeb_web_BuildConfig;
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
        
        private Amazon.AmplifyGen3.Model.UpdateAppResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.UpdateAppRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "UpdateApp");
            try
            {
                return client.UpdateAppAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Backend_MigrationsDirectory { get; set; }
            public System.String SourceConfig_GitHubSource_RepositoryUrl { get; set; }
            public System.String SourceConfig_GitLabSource_Owner { get; set; }
            public System.String SourceConfig_GitLabSource_RepositoryUrl { get; set; }
            public Amazon.AmplifyGen3.Model.NoSource SourceConfig_NoSource { get; set; }
            public System.String Web_BuildConfig_BuildCommand { get; set; }
            public System.String Web_BuildConfig_InstallCommand { get; set; }
            public System.String Web_BuildConfig_OutputDirectory { get; set; }
            public System.String Web_BuildConfig_RootDirectory { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.UpdateAppResponse, UpdateAMPG3AppCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
