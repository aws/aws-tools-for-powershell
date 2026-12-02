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
    /// Runs one step of moving a data group from its DB cluster to another Aurora DB cluster
    /// in the same Amazon Web Services account and Amazon Web Services Region.
    /// 
    ///  
    /// <para>
    /// A move has two steps. First, run <c>prepare-move</c>. When the data group status is
    /// <c>ready-to-move</c>, run <c>execute-move</c> with the same target DB cluster to complete
    /// the move. To cancel a move before you execute it, run <c>cancel-move</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Move", "RDSDataGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RDS.Model.DataGroup")]
    [AWSCmdlet("Calls the Amazon Relational Database Service MoveDataGroup API operation.", Operation = new[] {"MoveDataGroup"}, SelectReturnType = typeof(Amazon.RDS.Model.MoveDataGroupResponse))]
    [AWSCmdletOutput("Amazon.RDS.Model.DataGroup or Amazon.RDS.Model.MoveDataGroupResponse",
        "This cmdlet returns an Amazon.RDS.Model.DataGroup object.",
        "The service call response (type Amazon.RDS.Model.MoveDataGroupResponse) can be returned by specifying '-Select *'."
    )]
    public partial class MoveRDSDataGroupCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DataGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The data group to move. You can specify:</para><ul><li><para>The data group identifier.</para></li><li><para>The data group ARN.</para></li></ul>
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
        public System.String DataGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter MoveOperation
        /// <summary>
        /// <para>
        /// <para>The move step to run.</para><para>Valid Values:</para><ul><li><para><c>prepare-move</c> – Prepares the target DB cluster for the data group. The data
        /// group status changes to <c>preparing-for-move</c>, and then to <c>ready-to-move</c>.</para></li><li><para><c>execute-move</c> – Moves the data group to the target DB cluster. Specify the
        /// same <c>TargetDBClusterIdentifier</c> that you specified for <c>prepare-move</c>.</para></li><li><para><c>cancel-move</c> – Cancels a move before you execute it, when the data group status
        /// is <c>preparing-for-move</c> or <c>ready-to-move</c>. The data group returns to <c>active</c>
        /// on its current DB cluster. You can't cancel a move after the status is <c>move-in-progress</c>.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.RDS.MoveDataGroupOperation")]
        public Amazon.RDS.MoveDataGroupOperation MoveOperation { get; set; }
        #endregion
        
        #region Parameter TargetDBClusterIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the DB cluster to move the data group to.</para><para>Required for <c>prepare-move</c> and <c>execute-move</c>. For <c>execute-move</c>,
        /// specify the same DB cluster that you specified for <c>prepare-move</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetDBClusterIdentifier { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DataGroup'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.MoveDataGroupResponse).
        /// Specifying the name of a property of type Amazon.RDS.Model.MoveDataGroupResponse will result in that property being returned.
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Move-RDSDataGroup (MoveDataGroup)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.MoveDataGroupResponse, MoveRDSDataGroupCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DataGroupIdentifier = this.DataGroupIdentifier;
            #if MODULAR
            if (this.DataGroupIdentifier == null && ParameterWasBound(nameof(this.DataGroupIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DataGroupIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.MoveOperation = this.MoveOperation;
            #if MODULAR
            if (this.MoveOperation == null && ParameterWasBound(nameof(this.MoveOperation)))
            {
                WriteWarning("You are passing $null as a value for parameter MoveOperation which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.TargetDBClusterIdentifier = this.TargetDBClusterIdentifier;
            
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
            var request = new Amazon.RDS.Model.MoveDataGroupRequest();
            
            if (cmdletContext.DataGroupIdentifier != null)
            {
                request.DataGroupIdentifier = cmdletContext.DataGroupIdentifier;
            }
            if (cmdletContext.MoveOperation != null)
            {
                request.MoveOperation = cmdletContext.MoveOperation;
            }
            if (cmdletContext.TargetDBClusterIdentifier != null)
            {
                request.TargetDBClusterIdentifier = cmdletContext.TargetDBClusterIdentifier;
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
        
        private Amazon.RDS.Model.MoveDataGroupResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.MoveDataGroupRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "MoveDataGroup");
            try
            {
                return client.MoveDataGroupAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DataGroupIdentifier { get; set; }
            public Amazon.RDS.MoveDataGroupOperation MoveOperation { get; set; }
            public System.String TargetDBClusterIdentifier { get; set; }
            public System.Func<Amazon.RDS.Model.MoveDataGroupResponse, MoveRDSDataGroupCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DataGroup;
        }
        
    }
}
