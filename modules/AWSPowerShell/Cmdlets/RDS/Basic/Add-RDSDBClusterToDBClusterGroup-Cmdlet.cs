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
    /// Adds an Aurora DB cluster to a DB cluster group.
    /// 
    ///  
    /// <para>
    /// The DB cluster must use the same database engine as the DB cluster group. The DB cluster's
    /// maintenance window can't overlap the backup window of the DB cluster group, and its
    /// backup retention period must be at least the backup retention period of the DB cluster
    /// group.
    /// </para>
    /// </summary>
    [Cmdlet("Add", "RDSDBClusterToDBClusterGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Amazon Relational Database Service AddDBClusterToDBClusterGroup API operation.", Operation = new[] {"AddDBClusterToDBClusterGroup"}, SelectReturnType = typeof(Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse))]
    [AWSCmdletOutput("None or Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse) be returned by specifying '-Select *'."
    )]
    public partial class AddRDSDBClusterToDBClusterGroupCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DBClusterGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the DB cluster group to add the DB cluster to.</para>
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
        public System.String DBClusterGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter DBClusterGroupUpgradeWave
        /// <summary>
        /// <para>
        /// <para>The upgrade wave to assign to the DB cluster in the DB cluster group. When the DB
        /// cluster group is upgraded, Amazon RDS upgrades its member DB clusters in waves, in
        /// ascending order of wave number. To change the wave later, use <c>ModifyDBCluster</c>.</para><para>Default: <c>1</c></para><para>Constraints: Must be a value from 1 to 10.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? DBClusterGroupUpgradeWave { get; set; }
        #endregion
        
        #region Parameter DBClusterIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the DB cluster to add to the DB cluster group.</para>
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
        public System.String DBClusterIdentifier { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse).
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.DBClusterGroupIdentifier),
                nameof(this.DBClusterIdentifier)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Add-RDSDBClusterToDBClusterGroup (AddDBClusterToDBClusterGroup)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse, AddRDSDBClusterToDBClusterGroupCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DBClusterGroupIdentifier = this.DBClusterGroupIdentifier;
            #if MODULAR
            if (this.DBClusterGroupIdentifier == null && ParameterWasBound(nameof(this.DBClusterGroupIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DBClusterGroupIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DBClusterGroupUpgradeWave = this.DBClusterGroupUpgradeWave;
            context.DBClusterIdentifier = this.DBClusterIdentifier;
            #if MODULAR
            if (this.DBClusterIdentifier == null && ParameterWasBound(nameof(this.DBClusterIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DBClusterIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.RDS.Model.AddDBClusterToDBClusterGroupRequest();
            
            if (cmdletContext.DBClusterGroupIdentifier != null)
            {
                request.DBClusterGroupIdentifier = cmdletContext.DBClusterGroupIdentifier;
            }
            if (cmdletContext.DBClusterGroupUpgradeWave != null)
            {
                request.DBClusterGroupUpgradeWave = cmdletContext.DBClusterGroupUpgradeWave.Value;
            }
            if (cmdletContext.DBClusterIdentifier != null)
            {
                request.DBClusterIdentifier = cmdletContext.DBClusterIdentifier;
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
        
        private Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.AddDBClusterToDBClusterGroupRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "AddDBClusterToDBClusterGroup");
            try
            {
                return client.AddDBClusterToDBClusterGroupAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DBClusterGroupIdentifier { get; set; }
            public System.Int32? DBClusterGroupUpgradeWave { get; set; }
            public System.String DBClusterIdentifier { get; set; }
            public System.Func<Amazon.RDS.Model.AddDBClusterToDBClusterGroupResponse, AddRDSDBClusterToDBClusterGroupCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
