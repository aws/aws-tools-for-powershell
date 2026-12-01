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
using Amazon.Assurance;
using Amazon.Assurance.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ASUR
{
    /// <summary>
    /// Creates a connection between a governance environment and an evidence source. Specify
    /// the source in <c>providerConfig</c>.
    /// 
    ///  
    /// <para>
    /// If you call this operation again for a source that is already connected, AWS Assurance
    /// returns the current status of the connection and doesn't create a second one.
    /// </para>
    /// </summary>
    [Cmdlet("New", "ASUREnvironmentConnection", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Assurance.Model.CreateEnvironmentConnectionResponse")]
    [AWSCmdlet("Calls the AWS Assurance CreateEnvironmentConnection API operation.", Operation = new[] {"CreateEnvironmentConnection"}, SelectReturnType = typeof(Amazon.Assurance.Model.CreateEnvironmentConnectionResponse))]
    [AWSCmdletOutput("Amazon.Assurance.Model.CreateEnvironmentConnectionResponse",
        "This cmdlet returns an Amazon.Assurance.Model.CreateEnvironmentConnectionResponse object containing multiple properties."
    )]
    public partial class NewASUREnvironmentConnectionCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ProviderConfig_Github_Account
        /// <summary>
        /// <para>
        /// <para>The name of the GitHub organization or user account to connect. You can omit it for
        /// the first connection to an account. Specify it if another environment already installed
        /// the AWS Assurance app on the account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_Github_Account { get; set; }
        #endregion
        
        #region Parameter EnvironmentArn
        /// <summary>
        /// <para>
        /// <para>The ARN of this governance environment.</para>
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
        public System.String EnvironmentArn { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_S3_ExpectedBucketOwner
        /// <summary>
        /// <para>
        /// <para>The ID of the AWS account that must own the bucket. Required for a bucket in another
        /// account. AWS Assurance sends this value with each request to the bucket, and the request
        /// fails if a different account owns the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_S3_ExpectedBucketOwner { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_Sharepoint_Site
        /// <summary>
        /// <para>
        /// <para>The URLs of the SharePoint sites that the connection can read, from 1 to 50. Ask a
        /// SharePoint administrator to grant the AWS Assurance application read access to each
        /// site. The connection can't discover which sites your administrator granted, so list
        /// each one here.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProviderConfig_Sharepoint_Sites")]
        public System.String[] ProviderConfig_Sharepoint_Site { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_S3_SourceUri
        /// <summary>
        /// <para>
        /// <para>The S3 URI of the bucket or prefix, for example <c>s3://amzn-s3-demo-bucket/compliance/</c>.
        /// The bucket must be in the same AWS Region as the governance environment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_S3_SourceUri { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_Sharepoint_TenantId
        /// <summary>
        /// <para>
        /// <para>The ID of the Microsoft Entra tenant, in globally unique identifier (GUID) format.
        /// If you specify it, your administrator approves access in one visit to Microsoft. If
        /// you omit it, your administrator approves access in two visits.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_Sharepoint_TenantId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.CreateEnvironmentConnectionResponse).
        /// Specifying the name of a property of type Amazon.Assurance.Model.CreateEnvironmentConnectionResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EnvironmentArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-ASUREnvironmentConnection (CreateEnvironmentConnection)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.CreateEnvironmentConnectionResponse, NewASUREnvironmentConnectionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.EnvironmentArn = this.EnvironmentArn;
            #if MODULAR
            if (this.EnvironmentArn == null && ParameterWasBound(nameof(this.EnvironmentArn)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ProviderConfig_Github_Account = this.ProviderConfig_Github_Account;
            context.ProviderConfig_S3_ExpectedBucketOwner = this.ProviderConfig_S3_ExpectedBucketOwner;
            context.ProviderConfig_S3_SourceUri = this.ProviderConfig_S3_SourceUri;
            if (this.ProviderConfig_Sharepoint_Site != null)
            {
                context.ProviderConfig_Sharepoint_Site = new List<System.String>(this.ProviderConfig_Sharepoint_Site);
            }
            context.ProviderConfig_Sharepoint_TenantId = this.ProviderConfig_Sharepoint_TenantId;
            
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
            var request = new Amazon.Assurance.Model.CreateEnvironmentConnectionRequest();
            
            if (cmdletContext.EnvironmentArn != null)
            {
                request.EnvironmentArn = cmdletContext.EnvironmentArn;
            }
            
             // populate ProviderConfig
            var requestProviderConfigIsNull = true;
            request.ProviderConfig = new Amazon.Assurance.Model.ConnectionProviderConfig();
            Amazon.Assurance.Model.GitHubConnectionConfig requestProviderConfig_providerConfig_Github = null;
            
             // populate Github
            var requestProviderConfig_providerConfig_GithubIsNull = true;
            requestProviderConfig_providerConfig_Github = new Amazon.Assurance.Model.GitHubConnectionConfig();
            System.String requestProviderConfig_providerConfig_Github_providerConfig_Github_Account = null;
            if (cmdletContext.ProviderConfig_Github_Account != null)
            {
                requestProviderConfig_providerConfig_Github_providerConfig_Github_Account = cmdletContext.ProviderConfig_Github_Account;
            }
            if (requestProviderConfig_providerConfig_Github_providerConfig_Github_Account != null)
            {
                requestProviderConfig_providerConfig_Github.Account = requestProviderConfig_providerConfig_Github_providerConfig_Github_Account;
                requestProviderConfig_providerConfig_GithubIsNull = false;
            }
             // determine if requestProviderConfig_providerConfig_Github should be set to null
            if (requestProviderConfig_providerConfig_GithubIsNull)
            {
                requestProviderConfig_providerConfig_Github = null;
            }
            if (requestProviderConfig_providerConfig_Github != null)
            {
                request.ProviderConfig.Github = requestProviderConfig_providerConfig_Github;
                requestProviderConfigIsNull = false;
            }
            Amazon.Assurance.Model.S3ConnectionConfig requestProviderConfig_providerConfig_S3 = null;
            
             // populate S3
            var requestProviderConfig_providerConfig_S3IsNull = true;
            requestProviderConfig_providerConfig_S3 = new Amazon.Assurance.Model.S3ConnectionConfig();
            System.String requestProviderConfig_providerConfig_S3_providerConfig_S3_ExpectedBucketOwner = null;
            if (cmdletContext.ProviderConfig_S3_ExpectedBucketOwner != null)
            {
                requestProviderConfig_providerConfig_S3_providerConfig_S3_ExpectedBucketOwner = cmdletContext.ProviderConfig_S3_ExpectedBucketOwner;
            }
            if (requestProviderConfig_providerConfig_S3_providerConfig_S3_ExpectedBucketOwner != null)
            {
                requestProviderConfig_providerConfig_S3.ExpectedBucketOwner = requestProviderConfig_providerConfig_S3_providerConfig_S3_ExpectedBucketOwner;
                requestProviderConfig_providerConfig_S3IsNull = false;
            }
            System.String requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri = null;
            if (cmdletContext.ProviderConfig_S3_SourceUri != null)
            {
                requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri = cmdletContext.ProviderConfig_S3_SourceUri;
            }
            if (requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri != null)
            {
                requestProviderConfig_providerConfig_S3.SourceUri = requestProviderConfig_providerConfig_S3_providerConfig_S3_SourceUri;
                requestProviderConfig_providerConfig_S3IsNull = false;
            }
             // determine if requestProviderConfig_providerConfig_S3 should be set to null
            if (requestProviderConfig_providerConfig_S3IsNull)
            {
                requestProviderConfig_providerConfig_S3 = null;
            }
            if (requestProviderConfig_providerConfig_S3 != null)
            {
                request.ProviderConfig.S3 = requestProviderConfig_providerConfig_S3;
                requestProviderConfigIsNull = false;
            }
            Amazon.Assurance.Model.SharePointConnectionConfig requestProviderConfig_providerConfig_Sharepoint = null;
            
             // populate Sharepoint
            var requestProviderConfig_providerConfig_SharepointIsNull = true;
            requestProviderConfig_providerConfig_Sharepoint = new Amazon.Assurance.Model.SharePointConnectionConfig();
            List<System.String> requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_Site = null;
            if (cmdletContext.ProviderConfig_Sharepoint_Site != null)
            {
                requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_Site = cmdletContext.ProviderConfig_Sharepoint_Site;
            }
            if (requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_Site != null)
            {
                requestProviderConfig_providerConfig_Sharepoint.Sites = requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_Site;
                requestProviderConfig_providerConfig_SharepointIsNull = false;
            }
            System.String requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId = null;
            if (cmdletContext.ProviderConfig_Sharepoint_TenantId != null)
            {
                requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId = cmdletContext.ProviderConfig_Sharepoint_TenantId;
            }
            if (requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId != null)
            {
                requestProviderConfig_providerConfig_Sharepoint.TenantId = requestProviderConfig_providerConfig_Sharepoint_providerConfig_Sharepoint_TenantId;
                requestProviderConfig_providerConfig_SharepointIsNull = false;
            }
             // determine if requestProviderConfig_providerConfig_Sharepoint should be set to null
            if (requestProviderConfig_providerConfig_SharepointIsNull)
            {
                requestProviderConfig_providerConfig_Sharepoint = null;
            }
            if (requestProviderConfig_providerConfig_Sharepoint != null)
            {
                request.ProviderConfig.Sharepoint = requestProviderConfig_providerConfig_Sharepoint;
                requestProviderConfigIsNull = false;
            }
             // determine if request.ProviderConfig should be set to null
            if (requestProviderConfigIsNull)
            {
                request.ProviderConfig = null;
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
        
        private Amazon.Assurance.Model.CreateEnvironmentConnectionResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.CreateEnvironmentConnectionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "CreateEnvironmentConnection");
            try
            {
                return client.CreateEnvironmentConnectionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String EnvironmentArn { get; set; }
            public System.String ProviderConfig_Github_Account { get; set; }
            public System.String ProviderConfig_S3_ExpectedBucketOwner { get; set; }
            public System.String ProviderConfig_S3_SourceUri { get; set; }
            public List<System.String> ProviderConfig_Sharepoint_Site { get; set; }
            public System.String ProviderConfig_Sharepoint_TenantId { get; set; }
            public System.Func<Amazon.Assurance.Model.CreateEnvironmentConnectionResponse, NewASUREnvironmentConnectionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
