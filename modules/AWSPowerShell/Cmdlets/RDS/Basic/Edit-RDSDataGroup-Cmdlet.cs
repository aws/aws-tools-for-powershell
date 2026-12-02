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
using Amazon.RDS;
using Amazon.RDS.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RDS
{
    /// <summary>
    /// Modifies the settings of a data group. You can enable the data group endpoint, rename
    /// it, or disable it.
    /// 
    ///  
    /// <para>
    /// You can modify a data group only when its status is <c>active</c>. To move a data
    /// group to another DB cluster, use <c>MoveDataGroup</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Edit", "RDSDataGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RDS.Model.DataGroup")]
    [AWSCmdlet("Calls the Amazon Relational Database Service ModifyDataGroup API operation.", Operation = new[] {"ModifyDataGroup"}, SelectReturnType = typeof(Amazon.RDS.Model.ModifyDataGroupResponse))]
    [AWSCmdletOutput("Amazon.RDS.Model.DataGroup or Amazon.RDS.Model.ModifyDataGroupResponse",
        "This cmdlet returns an Amazon.RDS.Model.DataGroup object.",
        "The service call response (type Amazon.RDS.Model.ModifyDataGroupResponse) can be returned by specifying '-Select *'."
    )]
    public partial class EditRDSDataGroupCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DataGroupEndpointName
        /// <summary>
        /// <para>
        /// <para>The name of the data group endpoint. The name must be unique in your Amazon Web Services
        /// account in the current Amazon Web Services Region.</para><para>To rename an existing endpoint, specify the new name without <c>EnableEndpoint</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DataGroupEndpointName { get; set; }
        #endregion
        
        #region Parameter DataGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The data group to modify. You can specify:</para><ul><li><para>The data group identifier.</para></li><li><para>The data group ARN.</para></li></ul>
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
        public System.String DataGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter EnableEndpoint
        /// <summary>
        /// <para>
        /// <para>Specifies whether to enable the data group endpoint. To enable the endpoint, specify
        /// <c>true</c> and <c>DataGroupEndpointName</c>. To disable it, specify <c>false</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? EnableEndpoint { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DataGroup'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.ModifyDataGroupResponse).
        /// Specifying the name of a property of type Amazon.RDS.Model.ModifyDataGroupResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "DataGroup";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DataGroupIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Edit-RDSDataGroup (ModifyDataGroup)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.ModifyDataGroupResponse, EditRDSDataGroupCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DataGroupEndpointName = this.DataGroupEndpointName;
            context.DataGroupIdentifier = this.DataGroupIdentifier;
            #if MODULAR
            if (this.DataGroupIdentifier == null && ParameterWasBound(nameof(this.DataGroupIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DataGroupIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnableEndpoint = this.EnableEndpoint;
            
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
            var request = new Amazon.RDS.Model.ModifyDataGroupRequest();
            
            if (cmdletContext.DataGroupEndpointName != null)
            {
                request.DataGroupEndpointName = cmdletContext.DataGroupEndpointName;
            }
            if (cmdletContext.DataGroupIdentifier != null)
            {
                request.DataGroupIdentifier = cmdletContext.DataGroupIdentifier;
            }
            if (cmdletContext.EnableEndpoint != null)
            {
                request.EnableEndpoint = cmdletContext.EnableEndpoint.Value;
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
        
        private Amazon.RDS.Model.ModifyDataGroupResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.ModifyDataGroupRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "ModifyDataGroup");
            try
            {
                return client.ModifyDataGroupAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DataGroupEndpointName { get; set; }
            public System.String DataGroupIdentifier { get; set; }
            public System.Boolean? EnableEndpoint { get; set; }
            public System.Func<Amazon.RDS.Model.ModifyDataGroupResponse, EditRDSDataGroupCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DataGroup;
        }
        
    }
}
