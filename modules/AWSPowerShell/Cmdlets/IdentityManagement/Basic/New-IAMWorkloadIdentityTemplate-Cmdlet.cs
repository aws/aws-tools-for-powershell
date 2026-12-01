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
    /// Creates a workload identity template under a workload identity provider.
    /// 
    ///  
    /// <para>
    /// The operation accepts two mutually exclusive modes, and the member you supply decides
    /// which one you are in. <c>TemplateDefinition</c> puts the request in template definition
    /// mode, and <c>PathPattern</c> puts it in direct authoring mode.
    /// </para><para>
    /// Use template definition mode when a service-owned definition already covers the workload
    /// you are onboarding. IAM then renders the pattern and the attestation policy for you,
    /// so there is less to get wrong. Use direct authoring mode when no definition covers
    /// your case, or when you need a pattern or an attestation policy that the available
    /// definitions do not offer.
    /// </para><ul><li><para><b>Template definition mode</b> – You name a service-owned definition through <c>TemplateDefinition</c>
    /// and supply only the values that definition leaves open. <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityTemplateDefinitionType.html">WorkloadIdentityTemplateDefinitionType</a>
    /// carries which values a given definition leaves open and the name it gives each one.
    /// IAM renders <c>PathPattern</c> and <c>AttestationPolicy</c> from the definition, so
    /// you author neither. In this mode, <c>Tags</c> is the only other request parameter
    /// you can supply.
    /// </para></li><li><para><b>Direct authoring mode</b> – You must supply <c>Name</c>, <c>WorkloadIdentityProviderArn</c>
    /// and <c>PathPattern</c> yourself, and you can supply <c>Description</c>, <c>PathPrefix</c>,
    /// <c>AttestationPolicy</c> and <c>Tags</c>.
    /// </para></li></ul><para>
    /// Because the two modes make different members mandatory, no member of this request
    /// is unconditionally required, and every parameter below therefore reads <c>Required:
    /// No</c>. The per-mode rules are what govern. <c>TemplateDefinition</c> is required
    /// in template definition mode and forbidden in direct authoring mode. <c>Name</c>, <c>WorkloadIdentityProviderArn</c>
    /// and <c>PathPattern</c> are required in direct authoring mode and forbidden in template
    /// definition mode, where IAM renders all three from the definition.
    /// </para><para><c>AttestationPolicy</c> is optional on this operation. A policy supplied here is
    /// equivalent to one supplied later by <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_PutWorkloadIdentityTemplateAttestationPolicy.html">PutWorkloadIdentityTemplateAttestationPolicy</a>,
    /// and a template created without one admits nothing until a policy is set.
    /// </para>
    /// </summary>
    [Cmdlet("New", "IAMWorkloadIdentityTemplate", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse")]
    [AWSCmdlet("Calls the AWS Identity and Access Management CreateWorkloadIdentityTemplate API operation.", Operation = new[] {"CreateWorkloadIdentityTemplate"}, SelectReturnType = typeof(Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse))]
    [AWSCmdletOutput("Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse",
        "This cmdlet returns an Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse object containing multiple properties."
    )]
    public partial class NewIAMWorkloadIdentityTemplateCmdlet : AmazonIdentityManagementServiceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AttestationPolicy
        /// <summary>
        /// <para>
        /// <para>The attestation policy that decides which workloads can be attested through the template.
        /// A policy supplied here is equivalent to one supplied later by <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_PutWorkloadIdentityTemplateAttestationPolicy.html">PutWorkloadIdentityTemplateAttestationPolicy</a>.</para><para>Forbidden in template definition mode, where the service renders the policy from the
        /// definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AttestationPolicy { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the template. If you omit it, the template carries no description
        /// and responses omit the <c>Description</c> element.</para><para>Forbidden in template definition mode.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the template. It is the leaf of the template's own resource ARN and it
        /// does not appear in any rendered identifier.</para><para>Required in direct authoring mode, and forbidden in template definition mode.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter PathPattern
        /// <summary>
        /// <para>
        /// <para>The pattern that workload identifiers are rendered from. For the pattern grammar,
        /// and for the checks the regular expression cannot express, see <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_WorkloadIdentityTemplatePathPatternType.html">WorkloadIdentityTemplatePathPatternType</a>.</para><para>Required in direct authoring mode, and forbidden in template definition mode, where
        /// the service renders it from the definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PathPattern { get; set; }
        #endregion
        
        #region Parameter PathPrefix
        /// <summary>
        /// <para>
        /// <para>The namespace between the provider's naming root and the rendered pattern. Segments
        /// only, with no leading slash, no trailing slash and no empty segment.</para><para>Forbidden in template definition mode.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PathPrefix { get; set; }
        #endregion
        
        #region Parameter TemplateDefinition_ReplacementValue
        /// <summary>
        /// <para>
        /// <para>The values the definition leaves open, keyed by the name the definition gives each
        /// one.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TemplateDefinition_ReplacementValues")]
        public System.Collections.Hashtable TemplateDefinition_ReplacementValue { get; set; }
        #endregion
        
        #region Parameter ResourceScope
        /// <summary>
        /// <para>
        /// <para>The scope the template is created at. An <c>ORGANIZATION</c>-scoped template belongs
        /// to your organization. If you do not include this parameter, it defaults to <c>ACCOUNT</c>.</para><para>An <c>ORGANIZATION</c>-scoped template must reference an organization-scoped provider.
        /// An <c>ACCOUNT</c>-scoped template can reference an account-scoped provider in your
        /// account or an organization-scoped provider in your organization.</para><para>Forbidden in template definition mode.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.IdentityManagement.WorkloadIdentityResourceScopeType")]
        public Amazon.IdentityManagement.WorkloadIdentityResourceScopeType ResourceScope { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>A list of tags that you want to attach to the new template. Each tag consists of a
        /// key name and an associated value. Tag keys are case sensitive, and two tag keys that
        /// differ only in case are rejected with <c>InvalidInputException</c>. For more information
        /// about tagging, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_tags.html">Tagging
        /// IAM resources</a> in the <i>IAM User Guide</i>.</para><para><c>Tags</c> is accepted in both modes. A template definition never carries tags of
        /// its own.</para><note><para>If any one of the tags is invalid or if you exceed the allowed maximum number of tags,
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
        
        #region Parameter TemplateDefinition_TemplateDefinitionArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the service-owned template definition to render
        /// from.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TemplateDefinition_TemplateDefinitionArn { get; set; }
        #endregion
        
        #region Parameter WorkloadIdentityProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the workload identity provider to create the template
        /// under.</para><para>Required in direct authoring mode, and forbidden in template definition mode, where
        /// the service renders it from the definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkloadIdentityProviderArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse).
        /// Specifying the name of a property of type Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse will result in that property being returned.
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
                nameof(this.Name),
                nameof(this.WorkloadIdentityProviderArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-IAMWorkloadIdentityTemplate (CreateWorkloadIdentityTemplate)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse, NewIAMWorkloadIdentityTemplateCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AttestationPolicy = this.AttestationPolicy;
            context.Description = this.Description;
            context.Name = this.Name;
            context.PathPattern = this.PathPattern;
            context.PathPrefix = this.PathPrefix;
            context.ResourceScope = this.ResourceScope;
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.IdentityManagement.Model.Tag>(this.Tag);
            }
            if (this.TemplateDefinition_ReplacementValue != null)
            {
                context.TemplateDefinition_ReplacementValue = new Dictionary<System.String, Amazon.IdentityManagement.Model.WorkloadIdentityReplacementValueEntry>(StringComparer.Ordinal);
                foreach (var hashKey in this.TemplateDefinition_ReplacementValue.Keys)
                {
                    context.TemplateDefinition_ReplacementValue.Add((String)hashKey, (Amazon.IdentityManagement.Model.WorkloadIdentityReplacementValueEntry)(this.TemplateDefinition_ReplacementValue[hashKey]));
                }
            }
            context.TemplateDefinition_TemplateDefinitionArn = this.TemplateDefinition_TemplateDefinitionArn;
            context.WorkloadIdentityProviderArn = this.WorkloadIdentityProviderArn;
            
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
            var request = new Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateRequest();
            
            if (cmdletContext.AttestationPolicy != null)
            {
                request.AttestationPolicy = cmdletContext.AttestationPolicy;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.PathPattern != null)
            {
                request.PathPattern = cmdletContext.PathPattern;
            }
            if (cmdletContext.PathPrefix != null)
            {
                request.PathPrefix = cmdletContext.PathPrefix;
            }
            if (cmdletContext.ResourceScope != null)
            {
                request.ResourceScope = cmdletContext.ResourceScope;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate TemplateDefinition
            var requestTemplateDefinitionIsNull = true;
            request.TemplateDefinition = new Amazon.IdentityManagement.Model.WorkloadIdentityTemplateDefinitionType();
            Dictionary<System.String, Amazon.IdentityManagement.Model.WorkloadIdentityReplacementValueEntry> requestTemplateDefinition_templateDefinition_ReplacementValue = null;
            if (cmdletContext.TemplateDefinition_ReplacementValue != null)
            {
                requestTemplateDefinition_templateDefinition_ReplacementValue = cmdletContext.TemplateDefinition_ReplacementValue;
            }
            if (requestTemplateDefinition_templateDefinition_ReplacementValue != null)
            {
                request.TemplateDefinition.ReplacementValues = requestTemplateDefinition_templateDefinition_ReplacementValue;
                requestTemplateDefinitionIsNull = false;
            }
            System.String requestTemplateDefinition_templateDefinition_TemplateDefinitionArn = null;
            if (cmdletContext.TemplateDefinition_TemplateDefinitionArn != null)
            {
                requestTemplateDefinition_templateDefinition_TemplateDefinitionArn = cmdletContext.TemplateDefinition_TemplateDefinitionArn;
            }
            if (requestTemplateDefinition_templateDefinition_TemplateDefinitionArn != null)
            {
                request.TemplateDefinition.TemplateDefinitionArn = requestTemplateDefinition_templateDefinition_TemplateDefinitionArn;
                requestTemplateDefinitionIsNull = false;
            }
             // determine if request.TemplateDefinition should be set to null
            if (requestTemplateDefinitionIsNull)
            {
                request.TemplateDefinition = null;
            }
            if (cmdletContext.WorkloadIdentityProviderArn != null)
            {
                request.WorkloadIdentityProviderArn = cmdletContext.WorkloadIdentityProviderArn;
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
        
        private Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse CallAWSServiceOperation(IAmazonIdentityManagementService client, Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Identity and Access Management", "CreateWorkloadIdentityTemplate");
            try
            {
                return client.CreateWorkloadIdentityTemplateAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AttestationPolicy { get; set; }
            public System.String Description { get; set; }
            public System.String Name { get; set; }
            public System.String PathPattern { get; set; }
            public System.String PathPrefix { get; set; }
            public Amazon.IdentityManagement.WorkloadIdentityResourceScopeType ResourceScope { get; set; }
            public List<Amazon.IdentityManagement.Model.Tag> Tag { get; set; }
            public Dictionary<System.String, Amazon.IdentityManagement.Model.WorkloadIdentityReplacementValueEntry> TemplateDefinition_ReplacementValue { get; set; }
            public System.String TemplateDefinition_TemplateDefinitionArn { get; set; }
            public System.String WorkloadIdentityProviderArn { get; set; }
            public System.Func<Amazon.IdentityManagement.Model.CreateWorkloadIdentityTemplateResponse, NewIAMWorkloadIdentityTemplateCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
