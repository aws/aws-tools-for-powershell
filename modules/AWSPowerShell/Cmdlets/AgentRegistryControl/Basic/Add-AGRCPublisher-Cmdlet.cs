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
using Amazon.AgentRegistryControl;
using Amazon.AgentRegistryControl.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AGRC
{
    /// <summary>
    /// Associates a registry record in Amazon Web Services Agent Registry with a publisher
    /// and assigns the record a public identifier under the publisher's verified domain.
    /// The registry record must be <c>APPROVED</c>, and the publisher must be <c>ACTIVE</c>.
    /// A registry record supports only one publisher association. The new association starts
    /// in <c>PENDING_APPROVAL</c>. A curator approves or rejects it by calling <c>UpdatePublisherAssociationApprovalStatus</c>.
    /// 
    ///  
    /// <para>
    /// The request fails with <c>ConflictException</c> in these cases:
    /// </para><ul><li><para>
    /// The publisher isn't <c>ACTIVE</c>. Call <c>GetPublisher</c> to check its status.
    /// </para></li><li><para>
    /// The registry record already has an association. To change it, call <c>DisassociatePublisher</c>
    /// first.
    /// </para></li><li><para>
    /// Another registry record already uses the same public identifier. Specify a different
    /// <c>subdomain</c> or different <c>categories</c>.
    /// </para></li></ul><para>
    /// To retry safely, repeat the request with the same <c>clientToken</c>. A retry returns
    /// the original association instead of failing.
    /// </para><para>
    /// If the publisher has reached its association quota, the request fails with <c>ServiceQuotaExceededException</c>.
    /// You can remove an unused association or request a quota increase.
    /// </para><para>
    /// If your account doesn't own the registry record, the request fails with <c>AccessDeniedException</c>.
    /// Call the operation from the account that owns the registry record.
    /// </para><para>
    /// If a service that the request depends on is temporarily unavailable, the request fails
    /// with <c>DependencyException</c>. Retry the request.
    /// </para>
    /// </summary>
    [Cmdlet("Add", "AGRCPublisher", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AgentRegistryControl.Model.AssociatePublisherResponse")]
    [AWSCmdlet("Calls the Agent Registry Control AssociatePublisher API operation.", Operation = new[] {"AssociatePublisher"}, SelectReturnType = typeof(Amazon.AgentRegistryControl.Model.AssociatePublisherResponse))]
    [AWSCmdletOutput("Amazon.AgentRegistryControl.Model.AssociatePublisherResponse",
        "This cmdlet returns an Amazon.AgentRegistryControl.Model.AssociatePublisherResponse object containing multiple properties."
    )]
    public partial class AddAGRCPublisherCmdlet : AmazonAgentRegistryControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Category
        /// <summary>
        /// <para>
        /// <para>An optional ordered list of categories to include in the public identifier, after
        /// the domain. You can specify up to 8 categories. Each category can be up to 64 characters
        /// long and can contain lowercase letters, digits, periods (.), underscores (_), and
        /// hyphens (-).</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Categories")]
        public System.String[] Category { get; set; }
        #endregion
        
        #region Parameter PublisherArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the publisher to associate the registry record with.
        /// The publisher must be <c>ACTIVE</c>.</para>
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
        public System.String PublisherArn { get; set; }
        #endregion
        
        #region Parameter RecordArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the registry record to associate with the publisher.
        /// The registry record must be <c>APPROVED</c>.</para>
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
        public System.String RecordArn { get; set; }
        #endregion
        
        #region Parameter Subdomain
        /// <summary>
        /// <para>
        /// <para>An optional Domain Name System (DNS) label to place in front of the publisher's domain
        /// in the public identifier. For example, <c>agents</c> with the domain <c>example.com</c>
        /// produces the authority <c>agents.example.com</c>. If you omit it, the public identifier
        /// uses the publisher's domain. The label can contain letters, digits, and hyphens, can't
        /// start or end with a hyphen, and can be up to 63 characters long.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Subdomain { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same client token,
        /// the service returns the original association instead of creating a new one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AgentRegistryControl.Model.AssociatePublisherResponse).
        /// Specifying the name of a property of type Amazon.AgentRegistryControl.Model.AssociatePublisherResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.PublisherArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Add-AGRCPublisher (AssociatePublisher)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AgentRegistryControl.Model.AssociatePublisherResponse, AddAGRCPublisherCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Category != null)
            {
                context.Category = new List<System.String>(this.Category);
            }
            context.ClientToken = this.ClientToken;
            context.PublisherArn = this.PublisherArn;
            #if MODULAR
            if (this.PublisherArn == null && ParameterWasBound(nameof(this.PublisherArn)))
            {
                WriteWarning("You are passing $null as a value for parameter PublisherArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RecordArn = this.RecordArn;
            #if MODULAR
            if (this.RecordArn == null && ParameterWasBound(nameof(this.RecordArn)))
            {
                WriteWarning("You are passing $null as a value for parameter RecordArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Subdomain = this.Subdomain;
            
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
            var request = new Amazon.AgentRegistryControl.Model.AssociatePublisherRequest();
            
            if (cmdletContext.Category != null)
            {
                request.Categories = cmdletContext.Category;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.PublisherArn != null)
            {
                request.PublisherArn = cmdletContext.PublisherArn;
            }
            if (cmdletContext.RecordArn != null)
            {
                request.RecordArn = cmdletContext.RecordArn;
            }
            if (cmdletContext.Subdomain != null)
            {
                request.Subdomain = cmdletContext.Subdomain;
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
        
        private Amazon.AgentRegistryControl.Model.AssociatePublisherResponse CallAWSServiceOperation(IAmazonAgentRegistryControl client, Amazon.AgentRegistryControl.Model.AssociatePublisherRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Agent Registry Control", "AssociatePublisher");
            try
            {
                return client.AssociatePublisherAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> Category { get; set; }
            public System.String ClientToken { get; set; }
            public System.String PublisherArn { get; set; }
            public System.String RecordArn { get; set; }
            public System.String Subdomain { get; set; }
            public System.Func<Amazon.AgentRegistryControl.Model.AssociatePublisherResponse, AddAGRCPublisherCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
