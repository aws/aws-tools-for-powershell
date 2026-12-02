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
using Amazon.NetworkManager;
using Amazon.NetworkManager.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.NMGR
{
    /// <summary>
    /// Updates the name or the Regions of a network scope. You must specify at least one
    /// of <c>Name</c> or <c>NetworkScopeRegions</c>. The network scope must be in the <c>AVAILABLE</c>
    /// state. You can't change the access mode of a network scope.
    /// 
    ///  
    /// <para>
    /// A change to the Regions takes effect asynchronously, and the network scope is in the
    /// <c>UPDATING</c> state until the change is complete. A change to the name only takes
    /// effect immediately.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "NMGRNetworkScope", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.NetworkManager.Model.NetworkScope")]
    [AWSCmdlet("Calls the AWS Network Manager UpdateNetworkScope API operation.", Operation = new[] {"UpdateNetworkScope"}, SelectReturnType = typeof(Amazon.NetworkManager.Model.UpdateNetworkScopeResponse))]
    [AWSCmdletOutput("Amazon.NetworkManager.Model.NetworkScope or Amazon.NetworkManager.Model.UpdateNetworkScopeResponse",
        "This cmdlet returns an Amazon.NetworkManager.Model.NetworkScope object.",
        "The service call response (type Amazon.NetworkManager.Model.UpdateNetworkScopeResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateNMGRNetworkScopeCmdlet : AmazonNetworkManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The new name of the network scope. The name can be up to 128 characters long and can
        /// contain letters, numbers, and spaces, as well as the following characters: . _ : /
        /// + = @ -. If you omit this parameter, the name is unchanged.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter NetworkScopeId
        /// <summary>
        /// <para>
        /// <para>The ID of the network scope to update.</para>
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
        public System.String NetworkScopeId { get; set; }
        #endregion
        
        #region Parameter NetworkScopeRegion
        /// <summary>
        /// <para>
        /// <para>The complete set of AWS Regions for the network scope. The Regions that you specify
        /// replace the existing Regions of the network scope. Each Region must be one where AWS
        /// Ops Agent for networking is available. If you omit this parameter, the Regions are
        /// unchanged.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NetworkScopeRegions")]
        public System.String[] NetworkScopeRegion { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'NetworkScope'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.NetworkManager.Model.UpdateNetworkScopeResponse).
        /// Specifying the name of a property of type Amazon.NetworkManager.Model.UpdateNetworkScopeResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "NetworkScope";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.NetworkScopeId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-NMGRNetworkScope (UpdateNetworkScope)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.NetworkManager.Model.UpdateNetworkScopeResponse, UpdateNMGRNetworkScopeCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Name = this.Name;
            context.NetworkScopeId = this.NetworkScopeId;
            #if MODULAR
            if (this.NetworkScopeId == null && ParameterWasBound(nameof(this.NetworkScopeId)))
            {
                WriteWarning("You are passing $null as a value for parameter NetworkScopeId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.NetworkScopeRegion != null)
            {
                context.NetworkScopeRegion = new List<System.String>(this.NetworkScopeRegion);
            }
            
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
            var request = new Amazon.NetworkManager.Model.UpdateNetworkScopeRequest();
            
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.NetworkScopeId != null)
            {
                request.NetworkScopeId = cmdletContext.NetworkScopeId;
            }
            if (cmdletContext.NetworkScopeRegion != null)
            {
                request.NetworkScopeRegions = cmdletContext.NetworkScopeRegion;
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
        
        private Amazon.NetworkManager.Model.UpdateNetworkScopeResponse CallAWSServiceOperation(IAmazonNetworkManager client, Amazon.NetworkManager.Model.UpdateNetworkScopeRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Network Manager", "UpdateNetworkScope");
            try
            {
                return client.UpdateNetworkScopeAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Name { get; set; }
            public System.String NetworkScopeId { get; set; }
            public List<System.String> NetworkScopeRegion { get; set; }
            public System.Func<Amazon.NetworkManager.Model.UpdateNetworkScopeResponse, UpdateNMGRNetworkScopeCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.NetworkScope;
        }
        
    }
}
