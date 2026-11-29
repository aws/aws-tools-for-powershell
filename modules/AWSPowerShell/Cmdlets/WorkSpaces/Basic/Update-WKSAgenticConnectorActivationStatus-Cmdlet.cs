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
using Amazon.WorkSpaces;
using Amazon.WorkSpaces.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.WKS
{
    /// <summary>
    /// Activates or deactivates an agentic connector for your account. Your account setup
    /// must be <c>READY</c> first. The change is asynchronous. To track it, check the connector's
    /// <c>ActivationStatus</c>. You can repeat the same change safely. An account can have
    /// up to 25 activated connectors. If activating a connector would exceed this limit,
    /// the operation returns <c>ServiceQuotaExceededException</c>.
    /// </summary>
    [Cmdlet("Update", "WKSAgenticConnectorActivationStatus", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.WorkSpaces.Model.AgenticConnector")]
    [AWSCmdlet("Calls the Amazon WorkSpaces UpdateAgenticConnectorActivationStatus API operation.", Operation = new[] {"UpdateAgenticConnectorActivationStatus"}, SelectReturnType = typeof(Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse))]
    [AWSCmdletOutput("Amazon.WorkSpaces.Model.AgenticConnector or Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse",
        "This cmdlet returns an Amazon.WorkSpaces.Model.AgenticConnector object.",
        "The service call response (type Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateWKSAgenticConnectorActivationStatusCmdlet : AmazonWorkSpacesClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ActivationStatus
        /// <summary>
        /// <para>
        /// <para>The activation status to set:</para><ul><li><para><c>ACTIVATED</c> – You activated the connector.</para></li><li><para><c>DEACTIVATED</c> – You deactivated the connector.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.WorkSpaces.AgenticConnectorTargetActivationStatus")]
        public Amazon.WorkSpaces.AgenticConnectorTargetActivationStatus ActivationStatus { get; set; }
        #endregion
        
        #region Parameter AgenticConnectorId
        /// <summary>
        /// <para>
        /// <para>The identifier of the connector.</para>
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
        public System.String AgenticConnectorId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'AgenticConnector'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse).
        /// Specifying the name of a property of type Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "AgenticConnector";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgenticConnectorId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-WKSAgenticConnectorActivationStatus (UpdateAgenticConnectorActivationStatus)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse, UpdateWKSAgenticConnectorActivationStatusCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ActivationStatus = this.ActivationStatus;
            #if MODULAR
            if (this.ActivationStatus == null && ParameterWasBound(nameof(this.ActivationStatus)))
            {
                WriteWarning("You are passing $null as a value for parameter ActivationStatus which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AgenticConnectorId = this.AgenticConnectorId;
            #if MODULAR
            if (this.AgenticConnectorId == null && ParameterWasBound(nameof(this.AgenticConnectorId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgenticConnectorId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusRequest();
            
            if (cmdletContext.ActivationStatus != null)
            {
                request.ActivationStatus = cmdletContext.ActivationStatus;
            }
            if (cmdletContext.AgenticConnectorId != null)
            {
                request.AgenticConnectorId = cmdletContext.AgenticConnectorId;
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
        
        private Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse CallAWSServiceOperation(IAmazonWorkSpaces client, Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon WorkSpaces", "UpdateAgenticConnectorActivationStatus");
            try
            {
                return client.UpdateAgenticConnectorActivationStatusAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.WorkSpaces.AgenticConnectorTargetActivationStatus ActivationStatus { get; set; }
            public System.String AgenticConnectorId { get; set; }
            public System.Func<Amazon.WorkSpaces.Model.UpdateAgenticConnectorActivationStatusResponse, UpdateWKSAgenticConnectorActivationStatusCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.AgenticConnector;
        }
        
    }
}
