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
    /// Deletes a connection from a governance environment. Specify the connection in <c>providerConfig</c>.
    /// Deleting a connection doesn't delete any evidence.
    /// 
    ///  
    /// <para>
    /// If the connection doesn't exist, the operation succeeds without returning an error.
    /// </para>
    /// </summary>
    [Cmdlet("Remove", "ASUREnvironmentConnection", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.High)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Assurance DeleteEnvironmentConnection API operation.", Operation = new[] {"DeleteEnvironmentConnection"}, SelectReturnType = typeof(Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse))]
    [AWSCmdletOutput("None or Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse) be returned by specifying '-Select *'."
    )]
    public partial class RemoveASUREnvironmentConnectionCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ProviderConfig_Github_Account
        /// <summary>
        /// <para>
        /// <para>The name of the GitHub organization or user account. This is the <c>github.account</c>
        /// value in <c>ListEnvironmentConnections</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_Github_Account { get; set; }
        #endregion
        
        #region Parameter ConnectionId
        /// <summary>
        /// <para>
        /// <para>The ID of the GitHub or SharePoint connection to delete, as returned by <c>ListEnvironmentConnections</c>.
        /// An Amazon S3 connection has no ID. To delete one, use <c>providerConfig</c>.</para><para>Specify either <c>connectionId</c> or <c>providerConfig</c>, but not both.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ConnectionId { get; set; }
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
        
        #region Parameter ProviderConfig_S3_SourceUri
        /// <summary>
        /// <para>
        /// <para>The Amazon S3 URI of the connection. To find it, call <c>ListEnvironmentConnections</c>
        /// and read <c>s3.sourceUri</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_S3_SourceUri { get; set; }
        #endregion
        
        #region Parameter ProviderConfig_Sharepoint_TenantId
        /// <summary>
        /// <para>
        /// <para>The ID of the Microsoft Entra tenant. This is the <c>sharepoint.tenantId</c> value
        /// in <c>ListEnvironmentConnections</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProviderConfig_Sharepoint_TenantId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse).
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Remove-ASUREnvironmentConnection (DeleteEnvironmentConnection)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse, RemoveASUREnvironmentConnectionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ConnectionId = this.ConnectionId;
            context.EnvironmentArn = this.EnvironmentArn;
            #if MODULAR
            if (this.EnvironmentArn == null && ParameterWasBound(nameof(this.EnvironmentArn)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ProviderConfig_Github_Account = this.ProviderConfig_Github_Account;
            context.ProviderConfig_S3_SourceUri = this.ProviderConfig_S3_SourceUri;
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
            var request = new Amazon.Assurance.Model.DeleteEnvironmentConnectionRequest();
            
            if (cmdletContext.ConnectionId != null)
            {
                request.ConnectionId = cmdletContext.ConnectionId;
            }
            if (cmdletContext.EnvironmentArn != null)
            {
                request.EnvironmentArn = cmdletContext.EnvironmentArn;
            }
            
             // populate ProviderConfig
            var requestProviderConfigIsNull = true;
            request.ProviderConfig = new Amazon.Assurance.Model.ConnectionProviderKey();
            Amazon.Assurance.Model.GitHubConnectionKey requestProviderConfig_providerConfig_Github = null;
            
             // populate Github
            var requestProviderConfig_providerConfig_GithubIsNull = true;
            requestProviderConfig_providerConfig_Github = new Amazon.Assurance.Model.GitHubConnectionKey();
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
            Amazon.Assurance.Model.S3ConnectionKey requestProviderConfig_providerConfig_S3 = null;
            
             // populate S3
            var requestProviderConfig_providerConfig_S3IsNull = true;
            requestProviderConfig_providerConfig_S3 = new Amazon.Assurance.Model.S3ConnectionKey();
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
            Amazon.Assurance.Model.SharePointConnectionKey requestProviderConfig_providerConfig_Sharepoint = null;
            
             // populate Sharepoint
            var requestProviderConfig_providerConfig_SharepointIsNull = true;
            requestProviderConfig_providerConfig_Sharepoint = new Amazon.Assurance.Model.SharePointConnectionKey();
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
        
        private Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.DeleteEnvironmentConnectionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "DeleteEnvironmentConnection");
            try
            {
                return client.DeleteEnvironmentConnectionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ConnectionId { get; set; }
            public System.String EnvironmentArn { get; set; }
            public System.String ProviderConfig_Github_Account { get; set; }
            public System.String ProviderConfig_S3_SourceUri { get; set; }
            public System.String ProviderConfig_Sharepoint_TenantId { get; set; }
            public System.Func<Amazon.Assurance.Model.DeleteEnvironmentConnectionResponse, RemoveASUREnvironmentConnectionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
