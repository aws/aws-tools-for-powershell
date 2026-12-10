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
using Amazon.EndUserMessaging;
using Amazon.EndUserMessaging.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.EUM
{
    /// <summary>
    /// Retrieves an agreement acceptance.
    /// </summary>
    [Cmdlet("Get", "EUMAgreementAcceptance")]
    [OutputType("Amazon.EndUserMessaging.Model.AgreementAcceptance")]
    [AWSCmdlet("Calls the AWS End User Messaging GetAgreementAcceptance API operation.", Operation = new[] {"GetAgreementAcceptance"}, SelectReturnType = typeof(Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse))]
    [AWSCmdletOutput("Amazon.EndUserMessaging.Model.AgreementAcceptance or Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse",
        "This cmdlet returns an Amazon.EndUserMessaging.Model.AgreementAcceptance object.",
        "The service call response (type Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetEUMAgreementAcceptanceCmdlet : AmazonEndUserMessagingClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AcceptanceId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the agreement acceptance. You can specify one of the following:</para><ul><li><para>The bare ID</para></li><li><para>The full Amazon Resource Name (ARN)</para></li></ul>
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
        public System.String AcceptanceId { get; set; }
        #endregion
        
        #region Parameter IncludeAgreement
        /// <summary>
        /// <para>
        /// <para>Specifies whether to include the agreement, with a presigned URL for its document,
        /// in the response. The default is false.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? IncludeAgreement { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'AgreementAcceptance'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse).
        /// Specifying the name of a property of type Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "AgreementAcceptance";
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
                context.Select = CreateSelectDelegate<Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse, GetEUMAgreementAcceptanceCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AcceptanceId = this.AcceptanceId;
            #if MODULAR
            if (this.AcceptanceId == null && ParameterWasBound(nameof(this.AcceptanceId)))
            {
                WriteWarning("You are passing $null as a value for parameter AcceptanceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.IncludeAgreement = this.IncludeAgreement;
            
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
            var request = new Amazon.EndUserMessaging.Model.GetAgreementAcceptanceRequest();
            
            if (cmdletContext.AcceptanceId != null)
            {
                request.AcceptanceId = cmdletContext.AcceptanceId;
            }
            if (cmdletContext.IncludeAgreement != null)
            {
                request.IncludeAgreement = cmdletContext.IncludeAgreement.Value;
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
        
        private Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse CallAWSServiceOperation(IAmazonEndUserMessaging client, Amazon.EndUserMessaging.Model.GetAgreementAcceptanceRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS End User Messaging", "GetAgreementAcceptance");
            try
            {
                return client.GetAgreementAcceptanceAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AcceptanceId { get; set; }
            public System.Boolean? IncludeAgreement { get; set; }
            public System.Func<Amazon.EndUserMessaging.Model.GetAgreementAcceptanceResponse, GetEUMAgreementAcceptanceCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.AgreementAcceptance;
        }
        
    }
}
