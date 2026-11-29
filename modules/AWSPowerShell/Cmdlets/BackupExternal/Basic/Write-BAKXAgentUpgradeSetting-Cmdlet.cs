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
using Amazon.BackupExternal;
using Amazon.BackupExternal.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.BAKX
{
    /// <summary>
    /// Configures per-appliance daily auto-upgrade settings. When `EnableAutoUpgrade` is
    /// true, `StartHourUtc` and `EndHourUtc` are required and define the daily UTC window
    /// during which the appliance may be upgraded automatically. The upgrade fires once daily
    /// at a random time within the configured window. Validation rules: - If EnableAutoUpgrade=true,
    /// StartHourUtc and EndHourUtc MUST both be provided. - If EnableAutoUpgrade=false, StartHourUtc
    /// and EndHourUtc are ignored. - Wrap-around is supported (e.g., StartHourUtc=22, EndHourUtc=4
    /// means 10pm-4am UTC). - Window must be ≥1 hour (StartHourUtc != EndHourUtc).
    /// </summary>
    [Cmdlet("Write", "BAKXAgentUpgradeSetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Backup External PutAgentUpgradeSettings API operation.", Operation = new[] {"PutAgentUpgradeSettings"}, SelectReturnType = typeof(Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse))]
    [AWSCmdletOutput("None or Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse) be returned by specifying '-Select *'."
    )]
    public partial class WriteBAKXAgentUpgradeSettingCmdlet : AmazonBackupExternalClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ApplianceArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the appliance.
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
        public System.String ApplianceArn { get; set; }
        #endregion
        
        #region Parameter EnableAutoUpgrade
        /// <summary>
        /// <para>
        /// Specifies whether automatic agent upgrades
        /// are enabled for the appliance.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Boolean? EnableAutoUpgrade { get; set; }
        #endregion
        
        #region Parameter EndHourUtc
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? EndHourUtc { get; set; }
        #endregion
        
        #region Parameter StartHourUtc
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? StartHourUtc { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ApplianceArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-BAKXAgentUpgradeSetting (PutAgentUpgradeSettings)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse, WriteBAKXAgentUpgradeSettingCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ApplianceArn = this.ApplianceArn;
            #if MODULAR
            if (this.ApplianceArn == null && ParameterWasBound(nameof(this.ApplianceArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ApplianceArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnableAutoUpgrade = this.EnableAutoUpgrade;
            #if MODULAR
            if (this.EnableAutoUpgrade == null && ParameterWasBound(nameof(this.EnableAutoUpgrade)))
            {
                WriteWarning("You are passing $null as a value for parameter EnableAutoUpgrade which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EndHourUtc = this.EndHourUtc;
            context.StartHourUtc = this.StartHourUtc;
            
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
            var request = new Amazon.BackupExternal.Model.PutAgentUpgradeSettingsRequest();
            
            if (cmdletContext.ApplianceArn != null)
            {
                request.ApplianceArn = cmdletContext.ApplianceArn;
            }
            if (cmdletContext.EnableAutoUpgrade != null)
            {
                request.EnableAutoUpgrade = cmdletContext.EnableAutoUpgrade.Value;
            }
            if (cmdletContext.EndHourUtc != null)
            {
                request.EndHourUtc = cmdletContext.EndHourUtc.Value;
            }
            if (cmdletContext.StartHourUtc != null)
            {
                request.StartHourUtc = cmdletContext.StartHourUtc.Value;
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
        
        private Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse CallAWSServiceOperation(IAmazonBackupExternal client, Amazon.BackupExternal.Model.PutAgentUpgradeSettingsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Backup External", "PutAgentUpgradeSettings");
            try
            {
                return client.PutAgentUpgradeSettingsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ApplianceArn { get; set; }
            public System.Boolean? EnableAutoUpgrade { get; set; }
            public System.Int32? EndHourUtc { get; set; }
            public System.Int32? StartHourUtc { get; set; }
            public System.Func<Amazon.BackupExternal.Model.PutAgentUpgradeSettingsResponse, WriteBAKXAgentUpgradeSettingCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
