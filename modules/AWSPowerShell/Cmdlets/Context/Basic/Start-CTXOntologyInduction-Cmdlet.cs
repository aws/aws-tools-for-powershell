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
    /// Starts an ontology induction, which induces a draft ontology from the documents that
    /// you provide. The induction runs asynchronously. To get its status, call GetOntologyInduction.
    /// When the induction's status is <c>DRAFT</c>, AWS Context has created the ontology
    /// as a <c>DRAFT</c>: GetOntologyInduction returns the ontology's ID, and GetOntology
    /// returns the draft. To publish the draft, use the AWS Context console. Because AWS
    /// Context creates the ontology on your behalf, you need <c>context:CreateOntology</c>
    /// permission in addition to <c>context:StartOntologyInduction</c>. If you specify tags,
    /// you also need <c>context:TagResource</c> permission.
    /// </summary>
    [Cmdlet("Start", "CTXOntologyInduction", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.StartOntologyInductionResponse")]
    [AWSCmdlet("Calls the AWS Context StartOntologyInduction API operation.", Operation = new[] {"StartOntologyInduction"}, SelectReturnType = typeof(Amazon.Context.Model.StartOntologyInductionResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.StartOntologyInductionResponse",
        "This cmdlet returns an Amazon.Context.Model.StartOntologyInductionResponse object containing multiple properties."
    )]
    public partial class StartCTXOntologyInductionCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter InputConfig_Document
        /// <summary>
        /// <para>
        /// <para>Documents uploaded in the request.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("InputConfig_Documents")]
        public Amazon.Context.Model.OntologyInductionDocument[] InputConfig_Document { get; set; }
        #endregion
        
        #region Parameter OntologyDescription
        /// <summary>
        /// <para>
        /// <para>Optional. The new ontology's description. An empty string is the same as none.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OntologyDescription { get; set; }
        #endregion
        
        #region Parameter OntologyName
        /// <summary>
        /// <para>
        /// <para>The new ontology's display name.</para>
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
        public System.String OntologyName { get; set; }
        #endregion
        
        #region Parameter OntologyTag
        /// <summary>
        /// <para>
        /// <para>Tags to add to the ontology the induction creates at DRAFT, with the same limits and
        /// rules as <c>tags</c>. They are checked here, and supplying them also requires <c>context:TagResource</c>
        /// on the new ontology. These tags go on the ontology only. <c>tags</c> go on the induction.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("OntologyTags")]
        public System.Collections.Hashtable OntologyTag { get; set; }
        #endregion
        
        #region Parameter Prompt
        /// <summary>
        /// <para>
        /// <para>Optional. Instructions for the induction.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Prompt { get; set; }
        #endregion
        
        #region Parameter SeedOntologyId
        /// <summary>
        /// <para>
        /// <para>Optional. An existing ontology to start from, by ID or ARN. If you omit it, AWS Context
        /// induces the ontology from the documents alone. The seed must be an ontology that you
        /// own, it must be <c>PUBLISHED</c>, and its current version must be derived from a Turtle
        /// source document. You also need <c>context:GetOntology</c> permission on the seed.
        /// If the seed doesn't exist, the request fails with <c>ResourceNotFoundException</c>.
        /// If it can't be used, the request fails with <c>ValidationException</c>. If the seed's
        /// source document is deleted while the induction runs, is larger than 400,000 bytes,
        /// or doesn't parse, the induction fails with <c>SEED_INVALID</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SeedOntologyId { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to add to the induction when you create it: up to 200 in the request, of which
        /// at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags, you also
        /// need <c>context:TagResource</c> permission on the new induction. If you specify more
        /// than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>, as
        /// on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>. These tags go on the induction only. <c>ontologyTags</c>
        /// go on the ontology.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// A retry of the same request with the same token returns the induction that the first
        /// request created, and the same token used with a different request returns a <c>ValidationException</c>.
        /// If that induction, or the ontology it created, was deleted since, a retry with the
        /// token fails with <c>ConflictException</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.StartOntologyInductionResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.StartOntologyInductionResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.OntologyName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Start-CTXOntologyInduction (StartOntologyInduction)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.StartOntologyInductionResponse, StartCTXOntologyInductionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            if (this.InputConfig_Document != null)
            {
                context.InputConfig_Document = new List<Amazon.Context.Model.OntologyInductionDocument>(this.InputConfig_Document);
            }
            context.OntologyDescription = this.OntologyDescription;
            context.OntologyName = this.OntologyName;
            #if MODULAR
            if (this.OntologyName == null && ParameterWasBound(nameof(this.OntologyName)))
            {
                WriteWarning("You are passing $null as a value for parameter OntologyName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.OntologyTag != null)
            {
                context.OntologyTag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.OntologyTag.Keys)
                {
                    context.OntologyTag.Add((String)hashKey, (System.String)(this.OntologyTag[hashKey]));
                }
            }
            context.Prompt = this.Prompt;
            context.SeedOntologyId = this.SeedOntologyId;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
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
            var request = new Amazon.Context.Model.StartOntologyInductionRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate InputConfig
            var requestInputConfigIsNull = true;
            request.InputConfig = new Amazon.Context.Model.OntologyInductionInputConfig();
            List<Amazon.Context.Model.OntologyInductionDocument> requestInputConfig_inputConfig_Document = null;
            if (cmdletContext.InputConfig_Document != null)
            {
                requestInputConfig_inputConfig_Document = cmdletContext.InputConfig_Document;
            }
            if (requestInputConfig_inputConfig_Document != null)
            {
                request.InputConfig.Documents = requestInputConfig_inputConfig_Document;
                requestInputConfigIsNull = false;
            }
             // determine if request.InputConfig should be set to null
            if (requestInputConfigIsNull)
            {
                request.InputConfig = null;
            }
            if (cmdletContext.OntologyDescription != null)
            {
                request.OntologyDescription = cmdletContext.OntologyDescription;
            }
            if (cmdletContext.OntologyName != null)
            {
                request.OntologyName = cmdletContext.OntologyName;
            }
            if (cmdletContext.OntologyTag != null)
            {
                request.OntologyTags = cmdletContext.OntologyTag;
            }
            if (cmdletContext.Prompt != null)
            {
                request.Prompt = cmdletContext.Prompt;
            }
            if (cmdletContext.SeedOntologyId != null)
            {
                request.SeedOntologyId = cmdletContext.SeedOntologyId;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.Context.Model.StartOntologyInductionResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.StartOntologyInductionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "StartOntologyInduction");
            try
            {
                return client.StartOntologyInductionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ClientToken { get; set; }
            public List<Amazon.Context.Model.OntologyInductionDocument> InputConfig_Document { get; set; }
            public System.String OntologyDescription { get; set; }
            public System.String OntologyName { get; set; }
            public Dictionary<System.String, System.String> OntologyTag { get; set; }
            public System.String Prompt { get; set; }
            public System.String SeedOntologyId { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.Context.Model.StartOntologyInductionResponse, StartCTXOntologyInductionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
