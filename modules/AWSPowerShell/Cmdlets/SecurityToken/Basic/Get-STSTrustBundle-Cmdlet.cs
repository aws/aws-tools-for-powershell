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
using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.STS
{
    /// <summary>
    /// Returns the trust bundles for a workload identity provider. Relying parties use a
    /// trust bundle to verify the X509-SVIDs and JWT-SVIDs of the workloads of that provider.
    /// For more information, see <a>GetCertificate</a> and <a>GetWebIdentityToken</a>.
    /// 
    ///  
    /// <para>
    /// A trust bundle contains the public keys that the provider currently publishes. Amazon
    /// Web Services STS publishes the key of a new signer before the signer starts signing.
    /// After a signer stops signing, Amazon Web Services STS continues to publish its key
    /// for at least as long as any certificate or token that it signed is valid. Get the
    /// trust bundle again at the interval in its <c>spiffe_refresh_hint</c> value, and trust
    /// every key that it contains. If the provider has no signers, the trust bundle contains
    /// no keys.
    /// </para><para>
    /// You can get the trust bundles for a provider that your account owns. For a provider
    /// that an organization owns, you can get its trust bundles from any account in that
    /// organization. If you specify a provider that doesn't exist or that is outside that
    /// scope, the request fails with <c>ResourceNotFoundException</c>.
    /// </para><para>
    /// You can call <c>GetTrustBundles</c> with long-term or temporary credentials. You must
    /// have permission for the <c>sts:GetTrustBundles</c> action. The action doesn't support
    /// resource-level permissions.
    /// </para><note><para>
    /// The <c>GetTrustBundles</c> API is not available on the STS global endpoint. Send requests
    /// to an STS endpoint in an Amazon Web Services Region.
    /// </para></note>
    /// </summary>
    [Cmdlet("Get", "STSTrustBundle")]
    [OutputType("Amazon.SecurityToken.Model.TrustBundleEntry")]
    [AWSCmdlet("Calls the AWS Security Token Service GetTrustBundles API operation.", Operation = new[] {"GetTrustBundles"}, SelectReturnType = typeof(Amazon.SecurityToken.Model.GetTrustBundlesResponse))]
    [AWSCmdletOutput("Amazon.SecurityToken.Model.TrustBundleEntry or Amazon.SecurityToken.Model.GetTrustBundlesResponse",
        "This cmdlet returns a collection of Amazon.SecurityToken.Model.TrustBundleEntry objects.",
        "The service call response (type Amazon.SecurityToken.Model.GetTrustBundlesResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetSTSTrustBundleCmdlet : AmazonSecurityTokenServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the workload identity provider. The ARN of a provider
        /// that an account owns contains the account ID, and the ARN of a provider that an organization
        /// owns contains the organization ID in place of the account ID. For example:</para><ul><li><para><c>arn:aws:iam::444455556666:workload-identity-provider/provider-id</c></para></li><li><para><c>arn:aws:iam::o-a1b2c3d4e5:workload-identity-provider/provider-id</c></para></li></ul><para>If the value isn't a valid workload identity provider ARN, the request fails with
        /// a validation error.</para>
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
        public System.String ProviderArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'TrustBundles'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SecurityToken.Model.GetTrustBundlesResponse).
        /// Specifying the name of a property of type Amazon.SecurityToken.Model.GetTrustBundlesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "TrustBundles";
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SecurityToken.Model.GetTrustBundlesResponse, GetSTSTrustBundleCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ProviderArn = this.ProviderArn;
            #if MODULAR
            if (this.ProviderArn == null && ParameterWasBound(nameof(this.ProviderArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ProviderArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            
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
            var request = new Amazon.SecurityToken.Model.GetTrustBundlesRequest();
            
            if (cmdletContext.ProviderArn != null)
            {
                request.ProviderArn = cmdletContext.ProviderArn;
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
        
        private Amazon.SecurityToken.Model.GetTrustBundlesResponse CallAWSServiceOperation(IAmazonSecurityTokenService client, Amazon.SecurityToken.Model.GetTrustBundlesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Security Token Service", "GetTrustBundles");
            try
            {
                return client.GetTrustBundlesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ProviderArn { get; set; }
            public System.Func<Amazon.SecurityToken.Model.GetTrustBundlesResponse, GetSTSTrustBundleCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.TrustBundles;
        }
        
    }
}
