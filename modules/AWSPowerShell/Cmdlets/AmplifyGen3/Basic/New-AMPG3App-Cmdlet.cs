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
    /// Creates a new Amplify Gen 3 app.
    /// </summary>
    [Cmdlet("New", "AMPG3App", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 CreateApp API operation.", Operation = new[] {"CreateApp"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.CreateAppResponse))]
    [AWSCmdletOutput("System.String or Amazon.AmplifyGen3.Model.CreateAppResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.AmplifyGen3.Model.CreateAppResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAMPG3AppCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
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
        
        #region Parameter DefaultEnvironmentsConfiguration
        /// <summary>
        /// <para>
        /// <para>The settings for the Production and Preview environments that Amplify creates for
        /// the app. Specify one entry for each environment.</para><para />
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
        public Amazon.AmplifyGen3.Model.DefaultEnvironmentConfiguration[] DefaultEnvironmentsConfiguration { get; set; }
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
        
        #region Parameter SourceConfig_GitHubSource_ProductionBranch
        /// <summary>
        /// <para>
        /// <para>The name of the production branch. CreateApp uses this only to set the branch patterns
        /// of the Production and Preview environments that it creates. The app doesn't store
        /// it. To change the branches that an environment tracks, use UpdateEnvironment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_GitHubSource_ProductionBranch { get; set; }
        #endregion
        
        #region Parameter SourceConfig_GitLabSource_ProductionBranch
        /// <summary>
        /// <para>
        /// <para>The name of the production branch. CreateApp uses this only to set the branch patterns
        /// of the Production and Preview environments that it creates. The app doesn't store
        /// it. To change the branches that an environment tracks, use UpdateEnvironment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceConfig_GitLabSource_ProductionBranch { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'AppArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.CreateAppResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.CreateAppResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "AppArn";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AMPG3App (CreateApp)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.CreateAppResponse, NewAMPG3AppCmdlet>(Select) ??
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
            if (this.DefaultEnvironmentsConfiguration != null)
            {
                context.DefaultEnvironmentsConfiguration = new List<Amazon.AmplifyGen3.Model.DefaultEnvironmentConfiguration>(this.DefaultEnvironmentsConfiguration);
            }
            #if MODULAR
            if (this.DefaultEnvironmentsConfiguration == null && ParameterWasBound(nameof(this.DefaultEnvironmentsConfiguration)))
            {
                WriteWarning("You are passing $null as a value for parameter DefaultEnvironmentsConfiguration which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SourceConfig_GitHubSource_ProductionBranch = this.SourceConfig_GitHubSource_ProductionBranch;
            context.SourceConfig_GitHubSource_RepositoryUrl = this.SourceConfig_GitHubSource_RepositoryUrl;
            context.SourceConfig_GitLabSource_Owner = this.SourceConfig_GitLabSource_Owner;
            context.SourceConfig_GitLabSource_ProductionBranch = this.SourceConfig_GitLabSource_ProductionBranch;
            context.SourceConfig_GitLabSource_RepositoryUrl = this.SourceConfig_GitLabSource_RepositoryUrl;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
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
            var request = new Amazon.AmplifyGen3.Model.CreateAppRequest();
            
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
            if (cmdletContext.DefaultEnvironmentsConfiguration != null)
            {
                request.DefaultEnvironmentsConfiguration = cmdletContext.DefaultEnvironmentsConfiguration;
            }
            
             // populate SourceConfig
            var requestSourceConfigIsNull = true;
            request.SourceConfig = new Amazon.AmplifyGen3.Model.AppSourceConfigRequest();
            Amazon.AmplifyGen3.Model.AppGitHubSourceRequest requestSourceConfig_sourceConfig_GitHubSource = null;
            
             // populate GitHubSource
            var requestSourceConfig_sourceConfig_GitHubSourceIsNull = true;
            requestSourceConfig_sourceConfig_GitHubSource = new Amazon.AmplifyGen3.Model.AppGitHubSourceRequest();
            System.String requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_ProductionBranch = null;
            if (cmdletContext.SourceConfig_GitHubSource_ProductionBranch != null)
            {
                requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_ProductionBranch = cmdletContext.SourceConfig_GitHubSource_ProductionBranch;
            }
            if (requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_ProductionBranch != null)
            {
                requestSourceConfig_sourceConfig_GitHubSource.ProductionBranch = requestSourceConfig_sourceConfig_GitHubSource_sourceConfig_GitHubSource_ProductionBranch;
                requestSourceConfig_sourceConfig_GitHubSourceIsNull = false;
            }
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
            Amazon.AmplifyGen3.Model.AppGitLabSourceRequest requestSourceConfig_sourceConfig_GitLabSource = null;
            
             // populate GitLabSource
            var requestSourceConfig_sourceConfig_GitLabSourceIsNull = true;
            requestSourceConfig_sourceConfig_GitLabSource = new Amazon.AmplifyGen3.Model.AppGitLabSourceRequest();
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
            System.String requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_ProductionBranch = null;
            if (cmdletContext.SourceConfig_GitLabSource_ProductionBranch != null)
            {
                requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_ProductionBranch = cmdletContext.SourceConfig_GitLabSource_ProductionBranch;
            }
            if (requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_ProductionBranch != null)
            {
                requestSourceConfig_sourceConfig_GitLabSource.ProductionBranch = requestSourceConfig_sourceConfig_GitLabSource_sourceConfig_GitLabSource_ProductionBranch;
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
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate Web
            var requestWebIsNull = true;
            request.Web = new Amazon.AmplifyGen3.Model.AppWebConfigRequest();
            Amazon.AmplifyGen3.Model.AppBuildConfigRequest requestWeb_web_BuildConfig = null;
            
             // populate BuildConfig
            var requestWeb_web_BuildConfigIsNull = true;
            requestWeb_web_BuildConfig = new Amazon.AmplifyGen3.Model.AppBuildConfigRequest();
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
        
        private Amazon.AmplifyGen3.Model.CreateAppResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.CreateAppRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "CreateApp");
            try
            {
                return client.CreateAppAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.AmplifyGen3.Model.DefaultEnvironmentConfiguration> DefaultEnvironmentsConfiguration { get; set; }
            public System.String SourceConfig_GitHubSource_ProductionBranch { get; set; }
            public System.String SourceConfig_GitHubSource_RepositoryUrl { get; set; }
            public System.String SourceConfig_GitLabSource_Owner { get; set; }
            public System.String SourceConfig_GitLabSource_ProductionBranch { get; set; }
            public System.String SourceConfig_GitLabSource_RepositoryUrl { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String Web_BuildConfig_BuildCommand { get; set; }
            public System.String Web_BuildConfig_InstallCommand { get; set; }
            public System.String Web_BuildConfig_OutputDirectory { get; set; }
            public System.String Web_BuildConfig_RootDirectory { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.CreateAppResponse, NewAMPG3AppCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.AppArn;
        }
        
    }
}
