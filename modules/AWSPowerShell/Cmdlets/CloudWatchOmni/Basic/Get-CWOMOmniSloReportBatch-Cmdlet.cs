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
using Amazon.CloudWatchOmni;
using Amazon.CloudWatchOmni.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CWOM
{
    /// <summary>
    /// Returns the current measurements of up to 50 SLOs in one space: state, attainment,
    /// error budget consumed, burn rate over one recent window, and the estimated time the
    /// budget runs out. GetOmniSlo and ListOmniSlos report the measurement taken when the
    /// state last changed; this operation reports it as of now. Each requested SLO appears
    /// exactly once, in reports or in errors. An SLO that does not exist in the space is
    /// a NOT_FOUND entry in errors, not a failure of the call.
    /// </summary>
    [Cmdlet("Get", "CWOMOmniSloReportBatch")]
    [OutputType("Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse")]
    [AWSCmdlet("Calls the CloudWatch Omni BatchGetOmniSloReport API operation.", Operation = new[] {"BatchGetOmniSloReport"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse object containing multiple properties."
    )]
    public partial class GetCWOMOmniSloReportBatchCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SloId
        /// <summary>
        /// <para>
        /// The SLOs to report on: 1 to 50 identifiers, each
        /// at most once.
        /// <para />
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
        [Alias("SloIds")]
        public System.String[] SloId { get; set; }
        #endregion
        
        #region Parameter SpaceId
        /// <summary>
        /// <para>
        /// The unique ID of the space that owns the SLOs.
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
        public System.String SpaceId { get; set; }
        #endregion
        
        #region Parameter BurnRate_WindowMinute
        /// <summary>
        /// <para>
        /// The window in minutes: 10 to 10080 (7 days),
        /// a multiple of 5. Defaults to 60.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("BurnRate_WindowMinutes")]
        public System.Int32? BurnRate_WindowMinute { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse, GetCWOMOmniSloReportBatchCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BurnRate_WindowMinute = this.BurnRate_WindowMinute;
            if (this.SloId != null)
            {
                context.SloId = new List<System.String>(this.SloId);
            }
            #if MODULAR
            if (this.SloId == null && ParameterWasBound(nameof(this.SloId)))
            {
                WriteWarning("You are passing $null as a value for parameter SloId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SpaceId = this.SpaceId;
            #if MODULAR
            if (this.SpaceId == null && ParameterWasBound(nameof(this.SpaceId)))
            {
                WriteWarning("You are passing $null as a value for parameter SpaceId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportRequest();
            
            
             // populate BurnRate
            var requestBurnRateIsNull = true;
            request.BurnRate = new Amazon.CloudWatchOmni.Model.SloReportBurnRateInput();
            System.Int32? requestBurnRate_burnRate_WindowMinute = null;
            if (cmdletContext.BurnRate_WindowMinute != null)
            {
                requestBurnRate_burnRate_WindowMinute = cmdletContext.BurnRate_WindowMinute.Value;
            }
            if (requestBurnRate_burnRate_WindowMinute != null)
            {
                request.BurnRate.WindowMinutes = requestBurnRate_burnRate_WindowMinute.Value;
                requestBurnRateIsNull = false;
            }
             // determine if request.BurnRate should be set to null
            if (requestBurnRateIsNull)
            {
                request.BurnRate = null;
            }
            if (cmdletContext.SloId != null)
            {
                request.SloIds = cmdletContext.SloId;
            }
            if (cmdletContext.SpaceId != null)
            {
                request.SpaceId = cmdletContext.SpaceId;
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
        
        private Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "BatchGetOmniSloReport");
            try
            {
                return client.BatchGetOmniSloReportAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Int32? BurnRate_WindowMinute { get; set; }
            public List<System.String> SloId { get; set; }
            public System.String SpaceId { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.BatchGetOmniSloReportResponse, GetCWOMOmniSloReportBatchCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
