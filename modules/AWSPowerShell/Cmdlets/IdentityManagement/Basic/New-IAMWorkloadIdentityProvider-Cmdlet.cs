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
    /// Creates a workload identity provider in your account or in your organization, according
    /// to <c>ResourceScope</c>. A provider is the issuer and the trust boundary for every
    /// workload identifier minted under it.
    /// 
    ///  
    /// <para>
    /// The provider's name must be unique within the collection it is created in. A name
    /// conflict returns <c>EntityAlreadyExistsException</c>.
    /// </para><para>
    /// IAM creates one JSON Web Token (JWT) outbound signer for each supported signing algorithm
    /// along with the provider.
    /// </para>
    /// </summary>
    [Cmdlet("New", "IAMWorkloadIdentityProvider", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse")]
    [AWSCmdlet("Calls the AWS Identity and Access Management CreateWorkloadIdentityProvider API operation.", Operation = new[] {"CreateWorkloadIdentityProvider"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse))]
    [AWSCmdletOutput("Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse",
        "This cmdlet returns an Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse object containing multiple properties."
    )]
    public partial class NewIAMWorkloadIdentityProviderCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the provider. If you omit it, the provider carries no description
        /// and responses omit the <c>Description</c> element.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter ProviderName
        /// <summary>
        /// <para>
        /// <para>The friendly name of the provider to create. The name must be unique within the collection
        /// the provider is created in, and it becomes the resource name segment of the provider's
        /// ARN.</para>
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
        public System.String ProviderName { get; set; }
        #endregion
        
        #region Parameter ResourceScope
        /// <summary>
        /// <para>
        /// <para>The scope the provider is created at, which is fixed at creation. <c>ACCOUNT</c> creates
        /// the provider in your account and <c>ORGANIZATION</c> creates it in your organization.
        /// If you do not include this parameter, it defaults to <c>ACCOUNT</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.IdentityManagement.WorkloadIdentityProviderScopeType")]
        public Amazon.IdentityManagement.WorkloadIdentityProviderScopeType ResourceScope { get; set; }
        #endregion
        
        #region Parameter Scheme
        /// <summary>
        /// <para>
        /// <para>The naming scheme of the identifiers minted under the provider.</para><ul><li><para><c>SPIFFE</c> – Renders the identifier in the form defined by SPIFFE (Secure Production
        /// Identity Framework For Everyone), an open standard for workload identity, rooted at
        /// the provider's <c>WorkloadIdentityDomain</c>.</para></li><li><para><c>NONE</c> – Renders the path alone, with neither the <c>spiffe://</c> prefix nor
        /// the domain.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.IdentityManagement.WorkloadIdentityProviderSchemeType")]
        public Amazon.IdentityManagement.WorkloadIdentityProviderSchemeType Scheme { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>A list of tags that you want to attach to the new provider. Each tag consists of a
        /// key name and an associated value. Both members of a tag are required. Tag keys are
        /// case sensitive, and two tag keys that differ only in case are rejected with <c>InvalidInputException</c>.
        /// For more information about tagging, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_tags.html">Tagging
        /// IAM resources</a> in the <i>IAM User Guide</i>.</para><note><para>If any one of the tags is invalid or if you exceed the allowed maximum number of tags,
        /// then the entire request fails and the resource is not created.</para></note><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.IdentityManagement.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter WorkloadIdentityDomain
        /// <summary>
        /// <para>
        /// <para>The domain that roots the identifiers minted under the provider. Use lowercase characters
        /// only.</para><para>This parameter is required when <c>Scheme</c> is <c>SPIFFE</c>, because the domain
        /// is the naming root rendered into every identifier. Do not include it when <c>Scheme</c>
        /// is <c>NONE</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkloadIdentityDomain { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse).
        /// Specifying the name of a property of type Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ProviderName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-IAMWorkloadIdentityProvider (CreateWorkloadIdentityProvider)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse, NewIAMWorkloadIdentityProviderCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Description = this.Description;
            context.ProviderName = this.ProviderName;
            #if MODULAR
            if (this.ProviderName == null && ParameterWasBound(nameof(this.ProviderName)))
            {
                WriteWarning("You are passing $null as a value for parameter ProviderName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ResourceScope = this.ResourceScope;
            context.Scheme = this.Scheme;
            #if MODULAR
            if (this.Scheme == null && ParameterWasBound(nameof(this.Scheme)))
            {
                WriteWarning("You are passing $null as a value for parameter Scheme which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.IdentityManagement.Model.Tag>(this.Tag);
            }
            context.WorkloadIdentityDomain = this.WorkloadIdentityDomain;
            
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
            var request = new Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderRequest();
            
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.ProviderName != null)
            {
                request.ProviderName = cmdletContext.ProviderName;
            }
            if (cmdletContext.ResourceScope != null)
            {
                request.ResourceScope = cmdletContext.ResourceScope;
            }
            if (cmdletContext.Scheme != null)
            {
                request.Scheme = cmdletContext.Scheme;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.WorkloadIdentityDomain != null)
            {
                request.WorkloadIdentityDomain = cmdletContext.WorkloadIdentityDomain;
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
        
        private Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "CreateWorkloadIdentityProvider");
            try
            {
                return client.CreateWorkloadIdentityProviderAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.String ProviderName { get; set; }
            public Amazon.IdentityManagement.WorkloadIdentityProviderScopeType ResourceScope { get; set; }
            public Amazon.IdentityManagement.WorkloadIdentityProviderSchemeType Scheme { get; set; }
            public List<Amazon.IdentityManagement.Model.Tag> Tag { get; set; }
            public System.String WorkloadIdentityDomain { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.CreateWorkloadIdentityProviderResponse, NewIAMWorkloadIdentityProviderCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
