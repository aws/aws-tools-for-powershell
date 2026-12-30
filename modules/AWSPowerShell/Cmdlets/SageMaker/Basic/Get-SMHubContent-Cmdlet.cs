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
    /// Describe the content of a hub.
    /// 
    ///  <important><para>
    /// To read hub content metadata without <c>kms:Decrypt</c> permission on the hub's customer
    /// managed key in KMS, set <c>IncludedData</c> to <c>MetadataOnly</c>. The default is
    /// <c>AllData</c>, which returns the full hub content. If the hub uses a customer managed
    /// key, you need <c>kms:Decrypt</c> permission on the key for <c>AllData</c>.
    /// </para></important>
    /// </summary>
    [Cmdlet("Get", "SMHubContent")]
    [OutputType("Amazon.SageMaker.Model.DescribeHubContentResponse")]
    [AWSCmdlet("Calls the Amazon SageMaker Service DescribeHubContent API operation.", Operation = new[] {"DescribeHubContent"}, SelectReturnType = typeof(Amazon.SageMaker.Model.DescribeHubContentResponse))]
    [AWSCmdletOutput("Amazon.SageMaker.Model.DescribeHubContentResponse",
        "This cmdlet returns an Amazon.SageMaker.Model.DescribeHubContentResponse object containing multiple properties."
    )]
    public partial class GetSMHubContentCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter HubContentName
        /// <summary>
        /// <para>
        /// <para>The name of the content to describe.</para>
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
        public System.String HubContentName { get; set; }
        #endregion
        
        #region Parameter HubContentType
        /// <summary>
        /// <para>
        /// <para>The type of content in the hub.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.SageMaker.HubContentType")]
        public Amazon.SageMaker.HubContentType HubContentType { get; set; }
        #endregion
        
        #region Parameter HubContentVersion
        /// <summary>
        /// <para>
        /// <para>The version of the content to describe.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String HubContentVersion { get; set; }
        #endregion
        
        #region Parameter HubName
        /// <summary>
        /// <para>
        /// <para>The name of the hub that contains the content to describe.</para>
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
        public System.String HubName { get; set; }
        #endregion
        
        #region Parameter IncludedData
        /// <summary>
        /// <para>
        /// <para>The hub content data to include in the response. Use this parameter to call <c>DescribeHubContent</c>
        /// without <c>kms:Decrypt</c> permission on the hub's customer managed key in KMS.</para><ul><li><para><c>AllData</c>: Returns the full hub content, including the full <c>HubContentDocument</c>
        /// and <c>HubContentMarkdown</c>. If the hub uses a customer managed key, you need <c>kms:Decrypt</c>
        /// permission on the key. This is the default.</para></li><li><para><c>MetadataOnly</c>: Returns a <c>HubContentDocument</c> that holds only the document
        /// fields that a customer managed key doesn't protect, and no <c>HubContentMarkdown</c>.
        /// For hub content encrypted with a customer managed key, it also returns no <c>HubContentDependencies</c>.
        /// The response includes every other member that <c>AllData</c> returns. This option
        /// makes no call to the key, so you don't need any KMS permission. For the document fields
        /// that it returns, see <c>HubContentDocument</c>.</para></li></ul><para>If you don't specify a value, SageMaker returns <c>AllData</c>.</para><para>If a hub that another account shares with you uses a customer managed key, SageMaker
        /// doesn't support <c>MetadataOnly</c> for DataSet content in that hub and returns a
        /// <c>ValidationException</c>. To read that content, set <c>IncludedData</c> to <c>AllData</c>.
        /// For that read, you need <c>kms:Decrypt</c> permission on the hub's customer managed
        /// key.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SageMaker.IncludedData")]
        public Amazon.SageMaker.IncludedData IncludedData { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.DescribeHubContentResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.DescribeHubContentResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.DescribeHubContentResponse, GetSMHubContentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.HubContentName = this.HubContentName;
            #if MODULAR
            if (this.HubContentName == null && ParameterWasBound(nameof(this.HubContentName)))
            {
                WriteWarning("You are passing $null as a value for parameter HubContentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.HubContentType = this.HubContentType;
            #if MODULAR
            if (this.HubContentType == null && ParameterWasBound(nameof(this.HubContentType)))
            {
                WriteWarning("You are passing $null as a value for parameter HubContentType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.HubContentVersion = this.HubContentVersion;
            context.HubName = this.HubName;
            #if MODULAR
            if (this.HubName == null && ParameterWasBound(nameof(this.HubName)))
            {
                WriteWarning("You are passing $null as a value for parameter HubName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.IncludedData = this.IncludedData;
            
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
            var request = new Amazon.SageMaker.Model.DescribeHubContentRequest();
            
            if (cmdletContext.HubContentName != null)
            {
                request.HubContentName = cmdletContext.HubContentName;
            }
            if (cmdletContext.HubContentType != null)
            {
                request.HubContentType = cmdletContext.HubContentType;
            }
            if (cmdletContext.HubContentVersion != null)
            {
                request.HubContentVersion = cmdletContext.HubContentVersion;
            }
            if (cmdletContext.HubName != null)
            {
                request.HubName = cmdletContext.HubName;
            }
            if (cmdletContext.IncludedData != null)
            {
                request.IncludedData = cmdletContext.IncludedData;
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
        
        private Amazon.SageMaker.Model.DescribeHubContentResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.DescribeHubContentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "DescribeHubContent");
            try
            {
                return client.DescribeHubContentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String HubContentName { get; set; }
            public Amazon.SageMaker.HubContentType HubContentType { get; set; }
            public System.String HubContentVersion { get; set; }
            public System.String HubName { get; set; }
            public Amazon.SageMaker.IncludedData IncludedData { get; set; }
            public System.Func<Amazon.SageMaker.Model.DescribeHubContentResponse, GetSMHubContentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
