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
    /// Returns information about a model monitor configuration. You identify the configuration
    /// by its name or Amazon Resource Name (ARN).
    /// 
    ///  <note><para>
    /// This operation is in public preview release for Amazon SageMaker AI and is subject
    /// to change. This feature is not recommended for production environments.
    /// </para></note>
    /// </summary>
    [Cmdlet("Get", "SMModelMonitorConfig")]
    [OutputType("Amazon.SageMaker.Model.GetModelMonitorConfigResponse")]
    [AWSCmdlet("Calls the Amazon SageMaker Service GetModelMonitorConfig API operation.", Operation = new[] {"GetModelMonitorConfig"}, SelectReturnType = typeof(Amazon.SageMaker.Model.GetModelMonitorConfigResponse))]
    [AWSCmdletOutput("Amazon.SageMaker.Model.GetModelMonitorConfigResponse",
        "This cmdlet returns an Amazon.SageMaker.Model.GetModelMonitorConfigResponse object containing multiple properties."
    )]
    public partial class GetSMModelMonitorConfigCmdlet : AmazonSageMakerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ModelMonitorConfigNameOrArn
        /// <summary>
        /// <para>
        /// <para>The name or Amazon Resource Name (ARN) of the model monitor configuration. Specify
        /// one of the following:</para><ul><li><para>The name of the model monitor configuration.</para></li><li><para>The Amazon Resource Name (ARN) of the model monitor configuration.</para></li></ul>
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
        public System.String ModelMonitorConfigNameOrArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SageMaker.Model.GetModelMonitorConfigResponse).
        /// Specifying the name of a property of type Amazon.SageMaker.Model.GetModelMonitorConfigResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.SageMaker.Model.GetModelMonitorConfigResponse, GetSMModelMonitorConfigCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ModelMonitorConfigNameOrArn = this.ModelMonitorConfigNameOrArn;
            #if MODULAR
            if (this.ModelMonitorConfigNameOrArn == null && ParameterWasBound(nameof(this.ModelMonitorConfigNameOrArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ModelMonitorConfigNameOrArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.SageMaker.Model.GetModelMonitorConfigRequest();
            
            if (cmdletContext.ModelMonitorConfigNameOrArn != null)
            {
                request.ModelMonitorConfigNameOrArn = cmdletContext.ModelMonitorConfigNameOrArn;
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
        
        private Amazon.SageMaker.Model.GetModelMonitorConfigResponse CallAWSServiceOperation(IAmazonSageMaker client, Amazon.SageMaker.Model.GetModelMonitorConfigRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon SageMaker Service", "GetModelMonitorConfig");
            try
            {
                return client.GetModelMonitorConfigAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ModelMonitorConfigNameOrArn { get; set; }
            public System.Func<Amazon.SageMaker.Model.GetModelMonitorConfigResponse, GetSMModelMonitorConfigCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
