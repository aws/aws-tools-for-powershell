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
    /// Restores the data of the production branch to a point in time in a new branch of the
    /// Production environment. The production branch isn't changed, and no deployment uses
    /// the new branch. The name of the new branch is production- followed by the restore
    /// time in seconds since the epoch. The restore runs asynchronously. To connect to the
    /// new branch, call GetBranch with the returned branch ARN until it returns a DatabaseConnection.
    /// When you no longer need the branch, delete it with DeleteBranch. A request to restore
    /// to the same time as an earlier request returns the branch that the earlier request
    /// created.
    /// </summary>
    [Cmdlet("Restore", "AMPG3Branch", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 RestoreBranch API operation.", Operation = new[] {"RestoreBranch"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.RestoreBranchResponse))]
    [AWSCmdletOutput("System.String or Amazon.AmplifyGen3.Model.RestoreBranchResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.AmplifyGen3.Model.RestoreBranchResponse) can be returned by specifying '-Select *'."
    )]
    public partial class RestoreAMPG3BranchCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter BranchArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the production branch of the Production environment.
        /// Other branches can't be restored.</para>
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
        public System.String BranchArn { get; set; }
        #endregion
        
        #region Parameter RestoreToTime
        /// <summary>
        /// <para>
        /// <para>The point in time to restore the production branch to. The time must be within the
        /// window that GetRestoreWindow returns and can't be in the future. Fractions of a second
        /// are ignored.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.DateTime? RestoreToTime { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'BranchArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.RestoreBranchResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.RestoreBranchResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "BranchArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.BranchArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Restore-AMPG3Branch (RestoreBranch)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.RestoreBranchResponse, RestoreAMPG3BranchCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BranchArn = this.BranchArn;
            #if MODULAR
            if (this.BranchArn == null && ParameterWasBound(nameof(this.BranchArn)))
            {
                WriteWarning("You are passing $null as a value for parameter BranchArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RestoreToTime = this.RestoreToTime;
            #if MODULAR
            if (this.RestoreToTime == null && ParameterWasBound(nameof(this.RestoreToTime)))
            {
                WriteWarning("You are passing $null as a value for parameter RestoreToTime which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.AmplifyGen3.Model.RestoreBranchRequest();
            
            if (cmdletContext.BranchArn != null)
            {
                request.BranchArn = cmdletContext.BranchArn;
            }
            if (cmdletContext.RestoreToTime != null)
            {
                request.RestoreToTime = cmdletContext.RestoreToTime.Value;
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
        
        private Amazon.AmplifyGen3.Model.RestoreBranchResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.RestoreBranchRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "RestoreBranch");
            try
            {
                return client.RestoreBranchAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String BranchArn { get; set; }
            public System.DateTime? RestoreToTime { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.RestoreBranchResponse, RestoreAMPG3BranchCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.BranchArn;
        }
        
    }
}
