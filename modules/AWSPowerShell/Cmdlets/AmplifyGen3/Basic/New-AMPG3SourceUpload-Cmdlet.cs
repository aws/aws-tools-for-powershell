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
    /// Creates a source upload and returns a presigned URL for uploading application source
    /// artifacts from .zip files.
    /// </summary>
    [Cmdlet("New", "AMPG3SourceUpload", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AmplifyGen3.Model.CreateSourceUploadResponse")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 CreateSourceUpload API operation.", Operation = new[] {"CreateSourceUpload"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.CreateSourceUploadResponse))]
    [AWSCmdletOutput("Amazon.AmplifyGen3.Model.CreateSourceUploadResponse",
        "This cmdlet returns an Amazon.AmplifyGen3.Model.CreateSourceUploadResponse object containing multiple properties."
    )]
    public partial class NewAMPG3SourceUploadCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ZipUpload_Digest
        /// <summary>
        /// <para>
        /// <para>The digest of the uploaded .zip file.</para>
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
        public System.String ZipUpload_Digest { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.CreateSourceUploadResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.CreateSourceUploadResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ZipUpload_Digest), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AMPG3SourceUpload (CreateSourceUpload)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.CreateSourceUploadResponse, NewAMPG3SourceUploadCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ZipUpload_Digest = this.ZipUpload_Digest;
            #if MODULAR
            if (this.ZipUpload_Digest == null && ParameterWasBound(nameof(this.ZipUpload_Digest)))
            {
                WriteWarning("You are passing $null as a value for parameter ZipUpload_Digest which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AmplifyGen3.Model.CreateSourceUploadRequest();
            
            
             // populate ZipUpload
            var requestZipUploadIsNull = true;
            request.ZipUpload = new Amazon.AmplifyGen3.Model.ZipUploadRequest();
            System.String requestZipUpload_zipUpload_Digest = null;
            if (cmdletContext.ZipUpload_Digest != null)
            {
                requestZipUpload_zipUpload_Digest = cmdletContext.ZipUpload_Digest;
            }
            if (requestZipUpload_zipUpload_Digest != null)
            {
                request.ZipUpload.Digest = requestZipUpload_zipUpload_Digest;
                requestZipUploadIsNull = false;
            }
             // determine if request.ZipUpload should be set to null
            if (requestZipUploadIsNull)
            {
                request.ZipUpload = null;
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
        
        private Amazon.AmplifyGen3.Model.CreateSourceUploadResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.CreateSourceUploadRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "CreateSourceUpload");
            try
            {
                return client.CreateSourceUploadAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ZipUpload_Digest { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.CreateSourceUploadResponse, NewAMPG3SourceUploadCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
