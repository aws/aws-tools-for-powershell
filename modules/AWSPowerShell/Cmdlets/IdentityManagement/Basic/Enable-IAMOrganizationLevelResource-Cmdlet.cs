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
using Amazon.IdentityManagement;
using Amazon.IdentityManagement.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.IAM
{
    /// <summary>
    /// Enables your organization to create organization-level resources. An organization-level
    /// resource is an IAM resource that your organization owns instead of an individual Amazon
    /// Web Services account owning it.
    /// 
    ///  
    /// <para>
    /// Creating organization-level resources is an opt-in capability. Your organization cannot
    /// create organization-level resources until the management account enables the capability
    /// by calling this operation.
    /// </para><para>
    /// The organization-level resources that this capability governs include workload identity
    /// providers and workload identity templates that you create with a <c>ResourceScope</c>
    /// of <c>ORGANIZATION</c>. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProvider.html">CreateWorkloadIdentityProvider</a>
    /// and <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityTemplate.html">CreateWorkloadIdentityTemplate</a>.
    /// </para><para>
    /// This operation acts on the organization that the calling account belongs to. Only
    /// the management account of that organization can call this operation. A delegated administrator
    /// for IAM cannot call it.
    /// </para><para>
    /// Before you call this operation, your organization must be configured with the following
    /// settings:
    /// </para><ul><li><para>
    /// You must manage your Amazon Web Services accounts in <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_introduction.html">Organizations</a>.
    /// </para></li><li><para>
    /// Your organization must have All features enabled. For more information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_getting-started_concepts.html#feature-set">Available
    /// feature sets</a> in the <i>Organizations User Guide</i>.
    /// </para></li><li><para>
    /// Enable trusted access for Identity and Access Management in Organizations. For details,
    /// see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/services-that-can-integrate-iam.html">IAM
    /// and Organizations</a> in the <i>Organizations User Guide</i>.
    /// </para></li></ul>
    /// </summary>
    [Cmdlet("Enable", "IAMOrganizationLevelResource", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse")]
    [AWSCmdlet("Calls the AWS Identity and Access Management EnableOrganizationLevelResources API operation.", Operation = new[] {"EnableOrganizationLevelResources"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse))]
    [AWSCmdletOutput("Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse",
        "This cmdlet returns an Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse object containing multiple properties."
    )]
    public partial class EnableIAMOrganizationLevelResourceCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse).
        /// Specifying the name of a property of type Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Enable-IAMOrganizationLevelResource (EnableOrganizationLevelResources)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse, EnableIAMOrganizationLevelResourceCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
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
            var request = new Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesRequest();
            
            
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
        
        private Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "EnableOrganizationLevelResources");
            try
            {
                return client.EnableOrganizationLevelResourcesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Func<Amazon.IdentityManagement.Model.EnableOrganizationLevelResourcesResponse, EnableIAMOrganizationLevelResourceCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
