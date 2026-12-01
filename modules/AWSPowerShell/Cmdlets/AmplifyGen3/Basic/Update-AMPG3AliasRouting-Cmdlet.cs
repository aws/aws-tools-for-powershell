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
    /// Updates the traffic routing for an alias of an environment.
    /// </summary>
    [Cmdlet("Update", "AMPG3AliasRouting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AmplifyGen3.Model.GradualRolloutState")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 UpdateAliasRouting API operation.", Operation = new[] {"UpdateAliasRouting"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse))]
    [AWSCmdletOutput("Amazon.AmplifyGen3.Model.GradualRolloutState or Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse",
        "This cmdlet returns an Amazon.AmplifyGen3.Model.GradualRolloutState object.",
        "The service call response (type Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateAMPG3AliasRoutingCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AliasName
        /// <summary>
        /// <para>
        /// <para>The name of the alias.</para>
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
        public System.String AliasName { get; set; }
        #endregion
        
        #region Parameter AppName
        /// <summary>
        /// <para>
        /// <para>The name of the app.</para>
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
        public System.String AppName { get; set; }
        #endregion
        
        #region Parameter EnvironmentName
        /// <summary>
        /// <para>
        /// <para>The name of the environment.</para>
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
        public System.String EnvironmentName { get; set; }
        #endregion
        
        #region Parameter GradualRolloutConfig_PresetConfig_Preset
        /// <summary>
        /// <para>
        /// <para>The predefined gradual rollout schedule to use.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.RolloutPreset")]
        public Amazon.AmplifyGen3.RolloutPreset GradualRolloutConfig_PresetConfig_Preset { get; set; }
        #endregion
        
        #region Parameter RoutingConfig
        /// <summary>
        /// <para>
        /// <para>The traffic routing configuration to apply to the alias.</para><para />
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
        public Amazon.AmplifyGen3.Model.RoutingConfigEntry[] RoutingConfig { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'GradualRolloutState'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "GradualRolloutState";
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.AliasName),
                nameof(this.AppName),
                nameof(this.EnvironmentName)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-AMPG3AliasRouting (UpdateAliasRouting)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse, UpdateAMPG3AliasRoutingCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AliasName = this.AliasName;
            #if MODULAR
            if (this.AliasName == null && ParameterWasBound(nameof(this.AliasName)))
            {
                WriteWarning("You are passing $null as a value for parameter AliasName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentName = this.EnvironmentName;
            #if MODULAR
            if (this.EnvironmentName == null && ParameterWasBound(nameof(this.EnvironmentName)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.GradualRolloutConfig_PresetConfig_Preset = this.GradualRolloutConfig_PresetConfig_Preset;
            if (this.RoutingConfig != null)
            {
                context.RoutingConfig = new List<Amazon.AmplifyGen3.Model.RoutingConfigEntry>(this.RoutingConfig);
            }
            #if MODULAR
            if (this.RoutingConfig == null && ParameterWasBound(nameof(this.RoutingConfig)))
            {
                WriteWarning("You are passing $null as a value for parameter RoutingConfig which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AmplifyGen3.Model.UpdateAliasRoutingRequest();
            
            if (cmdletContext.AliasName != null)
            {
                request.AliasName = cmdletContext.AliasName;
            }
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            if (cmdletContext.EnvironmentName != null)
            {
                request.EnvironmentName = cmdletContext.EnvironmentName;
            }
            
             // populate GradualRolloutConfig
            var requestGradualRolloutConfigIsNull = true;
            request.GradualRolloutConfig = new Amazon.AmplifyGen3.Model.GradualRolloutConfig();
            Amazon.AmplifyGen3.Model.PresetConfig requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig = null;
            
             // populate PresetConfig
            var requestGradualRolloutConfig_gradualRolloutConfig_PresetConfigIsNull = true;
            requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig = new Amazon.AmplifyGen3.Model.PresetConfig();
            Amazon.AmplifyGen3.RolloutPreset requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset = null;
            if (cmdletContext.GradualRolloutConfig_PresetConfig_Preset != null)
            {
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset = cmdletContext.GradualRolloutConfig_PresetConfig_Preset;
            }
            if (requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset != null)
            {
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig.Preset = requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig_gradualRolloutConfig_PresetConfig_Preset;
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfigIsNull = false;
            }
             // determine if requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig should be set to null
            if (requestGradualRolloutConfig_gradualRolloutConfig_PresetConfigIsNull)
            {
                requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig = null;
            }
            if (requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig != null)
            {
                request.GradualRolloutConfig.PresetConfig = requestGradualRolloutConfig_gradualRolloutConfig_PresetConfig;
                requestGradualRolloutConfigIsNull = false;
            }
             // determine if request.GradualRolloutConfig should be set to null
            if (requestGradualRolloutConfigIsNull)
            {
                request.GradualRolloutConfig = null;
            }
            if (cmdletContext.RoutingConfig != null)
            {
                request.RoutingConfig = cmdletContext.RoutingConfig;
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
        
        private Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.UpdateAliasRoutingRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "UpdateAliasRouting");
            try
            {
                return client.UpdateAliasRoutingAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AliasName { get; set; }
            public System.String AppName { get; set; }
            public System.String EnvironmentName { get; set; }
            public Amazon.AmplifyGen3.RolloutPreset GradualRolloutConfig_PresetConfig_Preset { get; set; }
            public List<Amazon.AmplifyGen3.Model.RoutingConfigEntry> RoutingConfig { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.UpdateAliasRoutingResponse, UpdateAMPG3AliasRoutingCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.GradualRolloutState;
        }
        
    }
}
