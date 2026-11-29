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
using Amazon.AppMonetization;
using Amazon.AppMonetization.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.APPM
{
    /// <summary>
    /// Updates an existing app. This operation is idempotent.
    /// </summary>
    [Cmdlet("Update", "APPMApp", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AppMonetization.Model.App")]
    [AWSCmdlet("Calls the AWS App Monetization UpdateApp API operation.", Operation = new[] {"UpdateApp"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.UpdateAppResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.App or Amazon.AppMonetization.Model.UpdateAppResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.App object.",
        "The service call response (type Amazon.AppMonetization.Model.UpdateAppResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateAPPMAppCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AppId
        /// <summary>
        /// <para>
        /// The ID of the app to update. You can identify the
        /// app by either its ID or its Amazon Resource Name (ARN). If you provide both, they
        /// must refer to the same app.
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
        public System.String AppId { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// The new description. An empty string clears
        /// it; omitting the member keeps the current one.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Identifier
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the app.
        /// You can identify the app by either its ID or its ARN. If you provide both, they must
        /// refer to the same app. A sandbox ARN names the app's sandbox; if you also send scope,
        /// the two must name the same environment.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Identifier { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// A human-readable display name for the app.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter CostTracking_RoleArn
        /// <summary>
        /// <para>
        /// The ARN of an IAM role that AWS App Monetization
        /// assumes in your account to create and manage the AWS Data Exports export for this
        /// app. The role must be in your account and partition, and its name (after any path)
        /// must start with AppMonetizationCostTracking. You need iam:PassRole on it. Its trust
        /// policy must allow appmonetization.amazonaws.com to assume it, with conditions that
        /// pin aws:SourceAccount to your account ID and aws:SourceArn to your account's apps
        /// (arn:aws:appmonetization:&lt;Region&gt;:&lt;account&gt;:apps/*). The setup runs in
        /// the background after the call returns, and cost data starts arriving within 24-48
        /// hours. Calling UpdateApp with a role again re-runs the setup. A CreateApp retry with
        /// the same clientToken must carry the same role: a different role, or a role added or
        /// dropped, fails with IdempotencyConflictException.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CostTracking_RoleArn { get; set; }
        #endregion
        
        #region Parameter Scope
        /// <summary>
        /// <para>
        /// The environment to act on: live or sandbox. Optional.
        /// You can name the environment with this member, with a sandbox resource ARN, or both;
        /// if you send both they must name the same environment, or the request is rejected.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.RequestScope")]
        public Amazon.AppMonetization.RequestScope Scope { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'App'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.UpdateAppResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.UpdateAppResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "App";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AppId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-APPMApp (UpdateApp)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.UpdateAppResponse, UpdateAPPMAppCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppId = this.AppId;
            #if MODULAR
            if (this.AppId == null && ParameterWasBound(nameof(this.AppId)))
            {
                WriteWarning("You are passing $null as a value for parameter AppId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CostTracking_RoleArn = this.CostTracking_RoleArn;
            context.Description = this.Description;
            context.Identifier = this.Identifier;
            context.Name = this.Name;
            context.Scope = this.Scope;
            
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
            var request = new Amazon.AppMonetization.Model.UpdateAppRequest();
            
            if (cmdletContext.AppId != null)
            {
                request.AppId = cmdletContext.AppId;
            }
            
             // populate CostTracking
            var requestCostTrackingIsNull = true;
            request.CostTracking = new Amazon.AppMonetization.Model.CostTrackingConfiguration();
            System.String requestCostTracking_costTracking_RoleArn = null;
            if (cmdletContext.CostTracking_RoleArn != null)
            {
                requestCostTracking_costTracking_RoleArn = cmdletContext.CostTracking_RoleArn;
            }
            if (requestCostTracking_costTracking_RoleArn != null)
            {
                request.CostTracking.RoleArn = requestCostTracking_costTracking_RoleArn;
                requestCostTrackingIsNull = false;
            }
             // determine if request.CostTracking should be set to null
            if (requestCostTrackingIsNull)
            {
                request.CostTracking = null;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.Identifier != null)
            {
                request.Identifier = cmdletContext.Identifier;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.Scope != null)
            {
                request.Scope = cmdletContext.Scope;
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
        
        private Amazon.AppMonetization.Model.UpdateAppResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.UpdateAppRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "UpdateApp");
            try
            {
                return client.UpdateAppAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AppId { get; set; }
            public System.String CostTracking_RoleArn { get; set; }
            public System.String Description { get; set; }
            public System.String Identifier { get; set; }
            public System.String Name { get; set; }
            public Amazon.AppMonetization.RequestScope Scope { get; set; }
            public System.Func<Amazon.AppMonetization.Model.UpdateAppResponse, UpdateAPPMAppCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.App;
        }
        
    }
}
