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
using Amazon.Context;
using Amazon.Context.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CTX
{
    /// <summary>
    /// Proposes a change to an agent context, as ChangeSetOperation items (the same items
    /// that ListChangeSetOperations returns), each setting one of <c>put</c>, <c>update</c>,
    /// or <c>delete</c>.
    /// </summary>
    [Cmdlet("New", "CTXChangeSet", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.CreateChangeSetResponse")]
    [AWSCmdlet("Calls the AWS Context CreateChangeSet API operation.", Operation = new[] {"CreateChangeSet"}, SelectReturnType = typeof(Amazon.Context.Model.CreateChangeSetResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.CreateChangeSetResponse",
        "This cmdlet returns an Amazon.Context.Model.CreateChangeSetResponse object containing multiple properties."
    )]
    public partial class NewCTXChangeSetCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessControlConfig_AccessControlList
        /// <summary>
        /// <para>
        /// <para>Entries, each allowing or denying one principal.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Context.Model.AccessControlEntry[] AccessControlConfig_AccessControlList { get; set; }
        #endregion
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context to change, by its ID or ARN.</para>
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
        public System.String AgentContextId { get; set; }
        #endregion
        
        #region Parameter Operation
        /// <summary>
        /// <para>
        /// <para>The operations to write, each a <c>ChangeSetOperation</c>, from 1 to 1,000. If the
        /// list is empty or names the same entity twice, the request fails with <c>ValidationException</c>.</para><para />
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
        [Alias("Operations")]
        public Amazon.Context.Model.ChangeSetOperation[] Operation { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// A retry with the same token returns the same change set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.CreateChangeSetResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.CreateChangeSetResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentContextId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CTXChangeSet (CreateChangeSet)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.CreateChangeSetResponse, NewCTXChangeSetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AccessControlConfig_AccessControlList != null)
            {
                context.AccessControlConfig_AccessControlList = new List<Amazon.Context.Model.AccessControlEntry>(this.AccessControlConfig_AccessControlList);
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            if (this.Operation != null)
            {
                context.Operation = new List<Amazon.Context.Model.ChangeSetOperation>(this.Operation);
            }
            #if MODULAR
            if (this.Operation == null && ParameterWasBound(nameof(this.Operation)))
            {
                WriteWarning("You are passing $null as a value for parameter Operation which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.Context.Model.CreateChangeSetRequest();
            
            
             // populate AccessControlConfig
            var requestAccessControlConfigIsNull = true;
            request.AccessControlConfig = new Amazon.Context.Model.AccessControlConfig();
            List<Amazon.Context.Model.AccessControlEntry> requestAccessControlConfig_accessControlConfig_AccessControlList = null;
            if (cmdletContext.AccessControlConfig_AccessControlList != null)
            {
                requestAccessControlConfig_accessControlConfig_AccessControlList = cmdletContext.AccessControlConfig_AccessControlList;
            }
            if (requestAccessControlConfig_accessControlConfig_AccessControlList != null)
            {
                request.AccessControlConfig.AccessControlList = requestAccessControlConfig_accessControlConfig_AccessControlList;
                requestAccessControlConfigIsNull = false;
            }
             // determine if request.AccessControlConfig should be set to null
            if (requestAccessControlConfigIsNull)
            {
                request.AccessControlConfig = null;
            }
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Operation != null)
            {
                request.Operations = cmdletContext.Operation;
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
        
        private Amazon.Context.Model.CreateChangeSetResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.CreateChangeSetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "CreateChangeSet");
            try
            {
                return client.CreateChangeSetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.Context.Model.AccessControlEntry> AccessControlConfig_AccessControlList { get; set; }
            public System.String AgentContextId { get; set; }
            public System.String ClientToken { get; set; }
            public List<Amazon.Context.Model.ChangeSetOperation> Operation { get; set; }
            public System.Func<Amazon.Context.Model.CreateChangeSetResponse, NewCTXChangeSetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
