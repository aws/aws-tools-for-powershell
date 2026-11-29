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
    /// Associates a disk with the specified appliance node for data or metadata storage.
    /// </summary>
    [Cmdlet("Add", "BAKXDisk", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the AWS Backup External AssociateDisk API operation.", Operation = new[] {"AssociateDisk"}, SelectReturnType = typeof(Amazon.BackupExternal.Model.AssociateDiskResponse))]
    [AWSCmdletOutput("None or Amazon.BackupExternal.Model.AssociateDiskResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.BackupExternal.Model.AssociateDiskResponse) be returned by specifying '-Select *'."
    )]
    public partial class AddBAKXDiskCmdlet : AmazonBackupExternalClientCmdlet, IExecutor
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
        
        #region Parameter DiskIdentifier
        /// <summary>
        /// <para>
        /// The identifier of the disk attached to
        /// the appliance node.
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
        public System.String DiskIdentifier { get; set; }
        #endregion
        
        #region Parameter DiskType
        /// <summary>
        /// <para>
        /// The type of storage provided by the disk.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BackupExternal.DiskType")]
        public Amazon.BackupExternal.DiskType DiskType { get; set; }
        #endregion
        
        #region Parameter NodeArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the appliance
        /// node.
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
        public System.String NodeArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BackupExternal.Model.AssociateDiskResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DiskIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Add-BAKXDisk (AssociateDisk)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BackupExternal.Model.AssociateDiskResponse, AddBAKXDiskCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ApplianceArn = this.ApplianceArn;
            #if MODULAR
            if (this.ApplianceArn == null && ParameterWasBound(nameof(this.ApplianceArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ApplianceArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DiskIdentifier = this.DiskIdentifier;
            #if MODULAR
            if (this.DiskIdentifier == null && ParameterWasBound(nameof(this.DiskIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DiskIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DiskType = this.DiskType;
            #if MODULAR
            if (this.DiskType == null && ParameterWasBound(nameof(this.DiskType)))
            {
                WriteWarning("You are passing $null as a value for parameter DiskType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.NodeArn = this.NodeArn;
            #if MODULAR
            if (this.NodeArn == null && ParameterWasBound(nameof(this.NodeArn)))
            {
                WriteWarning("You are passing $null as a value for parameter NodeArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.BackupExternal.Model.AssociateDiskRequest();
            
            if (cmdletContext.ApplianceArn != null)
            {
                request.ApplianceArn = cmdletContext.ApplianceArn;
            }
            if (cmdletContext.DiskIdentifier != null)
            {
                request.DiskIdentifier = cmdletContext.DiskIdentifier;
            }
            if (cmdletContext.DiskType != null)
            {
                request.DiskType = cmdletContext.DiskType;
            }
            if (cmdletContext.NodeArn != null)
            {
                request.NodeArn = cmdletContext.NodeArn;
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
        
        private Amazon.BackupExternal.Model.AssociateDiskResponse CallAWSServiceOperation(IAmazonBackupExternal client, Amazon.BackupExternal.Model.AssociateDiskRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Backup External", "AssociateDisk");
            try
            {
                return client.AssociateDiskAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DiskIdentifier { get; set; }
            public Amazon.BackupExternal.DiskType DiskType { get; set; }
            public System.String NodeArn { get; set; }
            public System.Func<Amazon.BackupExternal.Model.AssociateDiskResponse, AddBAKXDiskCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
