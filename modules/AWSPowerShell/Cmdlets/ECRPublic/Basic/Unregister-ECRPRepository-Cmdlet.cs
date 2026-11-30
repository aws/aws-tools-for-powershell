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
using Amazon.ECRPublic;
using Amazon.ECRPublic.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ECRP
{
    /// <summary>
    /// Removes the association between two repositories in a public registry. One repository
    /// must be <c>FREE</c> and the other must be <c>PREMIUM</c>.
    /// </summary>
    [Cmdlet("Unregister", "ECRPRepository", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.ECRPublic.Model.DisassociateRepositoriesResponse")]
    [AWSCmdlet("Calls the Amazon Elastic Container Registry Public DisassociateRepositories API operation.", Operation = new[] {"DisassociateRepositories"}, SelectReturnType = typeof(Amazon.ECRPublic.Model.DisassociateRepositoriesResponse))]
    [AWSCmdletOutput("Amazon.ECRPublic.Model.DisassociateRepositoriesResponse",
        "This cmdlet returns an Amazon.ECRPublic.Model.DisassociateRepositoriesResponse object containing multiple properties."
    )]
    public partial class UnregisterECRPRepositoryCmdlet : AmazonECRPublicClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AssociatedRepositoryName
        /// <summary>
        /// <para>
        /// <para>The name of the repository to disassociate from the source repository.</para>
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
        public System.String AssociatedRepositoryName { get; set; }
        #endregion
        
        #region Parameter AssociatedRepositoryType
        /// <summary>
        /// <para>
        /// <para>The type of the repository to disassociate from the source repository. Valid values:</para><ul><li><para><c>FREE</c>: A free repository.</para></li><li><para><c>PREMIUM</c>: A premium repository that holds paid content.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.ECRPublic.RepositoryType")]
        public Amazon.ECRPublic.RepositoryType AssociatedRepositoryType { get; set; }
        #endregion
        
        #region Parameter RegistryId
        /// <summary>
        /// <para>
        /// <para>The Amazon Web Services account ID that's associated with the public registry that
        /// contains the repositories to disassociate. If you do not specify a registry, the default
        /// public registry is assumed. You can specify only your own account ID. Cross-account
        /// access through a repository policy isn't supported for this operation.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RegistryId { get; set; }
        #endregion
        
        #region Parameter RepositoryName
        /// <summary>
        /// <para>
        /// <para>The name of the source repository.</para>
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
        public System.String RepositoryName { get; set; }
        #endregion
        
        #region Parameter RepositoryType
        /// <summary>
        /// <para>
        /// <para>The type of the source repository. Valid values:</para><ul><li><para><c>FREE</c>: A free repository.</para></li><li><para><c>PREMIUM</c>: A premium repository that holds paid content.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.ECRPublic.RepositoryType")]
        public Amazon.ECRPublic.RepositoryType RepositoryType { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.ECRPublic.Model.DisassociateRepositoriesResponse).
        /// Specifying the name of a property of type Amazon.ECRPublic.Model.DisassociateRepositoriesResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.RepositoryName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Unregister-ECRPRepository (DisassociateRepositories)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.ECRPublic.Model.DisassociateRepositoriesResponse, UnregisterECRPRepositoryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AssociatedRepositoryName = this.AssociatedRepositoryName;
            #if MODULAR
            if (this.AssociatedRepositoryName == null && ParameterWasBound(nameof(this.AssociatedRepositoryName)))
            {
                WriteWarning("You are passing $null as a value for parameter AssociatedRepositoryName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.AssociatedRepositoryType = this.AssociatedRepositoryType;
            #if MODULAR
            if (this.AssociatedRepositoryType == null && ParameterWasBound(nameof(this.AssociatedRepositoryType)))
            {
                WriteWarning("You are passing $null as a value for parameter AssociatedRepositoryType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RegistryId = this.RegistryId;
            context.RepositoryName = this.RepositoryName;
            #if MODULAR
            if (this.RepositoryName == null && ParameterWasBound(nameof(this.RepositoryName)))
            {
                WriteWarning("You are passing $null as a value for parameter RepositoryName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RepositoryType = this.RepositoryType;
            #if MODULAR
            if (this.RepositoryType == null && ParameterWasBound(nameof(this.RepositoryType)))
            {
                WriteWarning("You are passing $null as a value for parameter RepositoryType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.ECRPublic.Model.DisassociateRepositoriesRequest();
            
            if (cmdletContext.AssociatedRepositoryName != null)
            {
                request.AssociatedRepositoryName = cmdletContext.AssociatedRepositoryName;
            }
            if (cmdletContext.AssociatedRepositoryType != null)
            {
                request.AssociatedRepositoryType = cmdletContext.AssociatedRepositoryType;
            }
            if (cmdletContext.RegistryId != null)
            {
                request.RegistryId = cmdletContext.RegistryId;
            }
            if (cmdletContext.RepositoryName != null)
            {
                request.RepositoryName = cmdletContext.RepositoryName;
            }
            if (cmdletContext.RepositoryType != null)
            {
                request.RepositoryType = cmdletContext.RepositoryType;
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
        
        private Amazon.ECRPublic.Model.DisassociateRepositoriesResponse CallAWSServiceOperation(IAmazonECRPublic client, Amazon.ECRPublic.Model.DisassociateRepositoriesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Elastic Container Registry Public", "DisassociateRepositories");
            try
            {
                return client.DisassociateRepositoriesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AssociatedRepositoryName { get; set; }
            public Amazon.ECRPublic.RepositoryType AssociatedRepositoryType { get; set; }
            public System.String RegistryId { get; set; }
            public System.String RepositoryName { get; set; }
            public Amazon.ECRPublic.RepositoryType RepositoryType { get; set; }
            public System.Func<Amazon.ECRPublic.Model.DisassociateRepositoriesResponse, UnregisterECRPRepositoryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
