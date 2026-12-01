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
using Amazon.Assurance;
using Amazon.Assurance.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ASUR
{
    /// <summary>
    /// Adds evidence to support a compliance assessment. To add a new version of existing
    /// evidence, specify <c>evidenceId</c>.
    /// 
    ///  
    /// <para>
    /// Provide either the file content in <c>content</c> or a link to the document in <c>reference</c>,
    /// but not both.
    /// </para>
    /// </summary>
    [Cmdlet("Write", "ASUREvidence", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Assurance.Model.PutEvidenceResponse")]
    [AWSCmdlet("Calls the AWS Assurance PutEvidence API operation.", Operation = new[] {"PutEvidence"}, SelectReturnType = typeof(Amazon.Assurance.Model.PutEvidenceResponse))]
    [AWSCmdletOutput("Amazon.Assurance.Model.PutEvidenceResponse",
        "This cmdlet returns an Amazon.Assurance.Model.PutEvidenceResponse object containing multiple properties."
    )]
    public partial class WriteASUREvidenceCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ConnectionId
        /// <summary>
        /// <para>
        /// <para>The ID of the connection to read <c>reference</c> through, as returned by <c>ListEnvironmentConnections</c>.
        /// Each new version of the document uses this connection too.</para><para>Use this parameter only with <c>reference</c>.</para><para>If you omit this parameter, the operation uses the single connection that can read
        /// the document. If the environment has more than one connection to the same provider,
        /// specify this parameter.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ConnectionId { get; set; }
        #endregion
        
        #region Parameter Content
        /// <summary>
        /// <para>
        /// <para>The file content. Required for a direct upload. You can't specify both <c>content</c>
        /// and <c>reference</c>.</para>
        /// </para>
        /// <para>The cmdlet will automatically convert the supplied parameter of type string, string[], System.IO.FileInfo or System.IO.Stream to byte[] before supplying it to the service.</para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Amazon.PowerShell.Common.MemoryStreamParameterConverter]
        public byte[] Content { get; set; }
        #endregion
        
        #region Parameter ContentMIMEType
        /// <summary>
        /// <para>
        /// <para>The declared Multipurpose Internet Mail Extensions (MIME) type of the file, for example
        /// <c>application/pdf</c>. AWS Assurance checks the declared type against the actual
        /// file content. For the list of registered types, see <a href="https://www.iana.org/assignments/media-types/media-types.xhtml">Media
        /// Types</a> on the IANA website.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ContentMIMEType { get; set; }
        #endregion
        
        #region Parameter ControlReference
        /// <summary>
        /// <para>
        /// <para>The controls to link the evidence to when you add it. You can specify control links
        /// only when <c>purpose</c> is <c>CONTROL_EVIDENCE</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ControlReferences")]
        public Amazon.Assurance.Model.ControlReference[] ControlReference { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The optional description of the evidence.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter EnvironmentArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of this governance environment.</para>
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
        public System.String EnvironmentArn { get; set; }
        #endregion
        
        #region Parameter EvidenceId
        /// <summary>
        /// <para>
        /// <para>The ID of existing evidence. Specify it to add a new version of that evidence. Omit
        /// it to create new evidence.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EvidenceId { get; set; }
        #endregion
        
        #region Parameter LinkMode
        /// <summary>
        /// <para>
        /// <para>Specifies whether AWS Assurance analyzes the evidence and links it to relevant controls.
        /// A link shows that the evidence is relevant to a control, not that you meet the control.
        /// An assessment determines whether you meet the control. Specify one of the following
        /// values:</para><ul><li><para><c>AUTO</c> – AWS Assurance analyzes the evidence and adds control links.</para></li><li><para><c>MANUAL</c> – AWS Assurance doesn't analyze the evidence. You add control links
        /// yourself.</para></li></ul><para>Automatic linking is available only to some accounts during the preview. If you omit
        /// this parameter, the default is <c>AUTO</c> for those accounts and <c>MANUAL</c> for
        /// all other accounts. Evidence whose <c>purpose</c> isn't <c>CONTROL_EVIDENCE</c> always
        /// has the mode <c>DISABLED</c>, which means that it can't be linked to controls. You
        /// can't specify <c>AUTO</c> for that evidence.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Assurance.LinkMode")]
        public Amazon.Assurance.LinkMode LinkMode { get; set; }
        #endregion
        
        #region Parameter Project
        /// <summary>
        /// <para>
        /// <para>Project scope for the evidence.</para>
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
        public System.String Project { get; set; }
        #endregion
        
        #region Parameter Purpose
        /// <summary>
        /// <para>
        /// <para>What the evidence is for. Specify one of the following values:</para><ul><li><para><c>CONTROL_EVIDENCE</c> – Evidence that supports controls.</para></li><li><para><c>FRAMEWORK_SOURCE</c> – The document that you create a custom framework from. AWS
        /// Assurance never links this evidence to controls.</para></li></ul><para>You can't specify <c>SCAN_EVIDENCE</c>. If you omit this parameter, a new version
        /// keeps the purpose of the existing evidence, and new evidence uses <c>CONTROL_EVIDENCE</c>.
        /// You can't change the purpose in a new version.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Assurance.EvidencePurpose")]
        public Amazon.Assurance.EvidencePurpose Purpose { get; set; }
        #endregion
        
        #region Parameter Reference
        /// <summary>
        /// <para>
        /// <para>A link to the document. You can't specify both <c>reference</c> and <c>content</c>.
        /// Supported formats:</para><ul><li><para>For a file in GitHub, a link in the form https://github.com/{owner}/{repo}/blob/{ref}/{path}.</para></li><li><para>For a document in SharePoint, any link to the document in the form https://{tenant}.sharepoint.com/{path},
        /// including a sharing link.</para></li><li><para>For an object in Amazon S3, a URI in the form s3://{bucket}/{key}. The bucket must
        /// be the evidence bucket configured for the environment.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Reference { get; set; }
        #endregion
        
        #region Parameter Title
        /// <summary>
        /// <para>
        /// <para>The title of the evidence. When you create new evidence, AWS Assurance derives the
        /// evidence ID from the title, in the form <c>assurance://{sanitized-title}</c>.</para><para>Required when you specify <c>content</c>. Optional when you specify <c>reference</c>.
        /// If you omit it, AWS Assurance uses the name of the referenced document.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Title { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.PutEvidenceResponse).
        /// Specifying the name of a property of type Amazon.Assurance.Model.PutEvidenceResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EnvironmentArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-ASUREvidence (PutEvidence)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.PutEvidenceResponse, WriteASUREvidenceCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ConnectionId = this.ConnectionId;
            context.Content = this.Content;
            context.ContentMIMEType = this.ContentMIMEType;
            if (this.ControlReference != null)
            {
                context.ControlReference = new List<Amazon.Assurance.Model.ControlReference>(this.ControlReference);
            }
            context.Description = this.Description;
            context.EnvironmentArn = this.EnvironmentArn;
            #if MODULAR
            if (this.EnvironmentArn == null && ParameterWasBound(nameof(this.EnvironmentArn)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EvidenceId = this.EvidenceId;
            context.LinkMode = this.LinkMode;
            context.Project = this.Project;
            #if MODULAR
            if (this.Project == null && ParameterWasBound(nameof(this.Project)))
            {
                WriteWarning("You are passing $null as a value for parameter Project which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Purpose = this.Purpose;
            context.Reference = this.Reference;
            context.Title = this.Title;
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            System.IO.MemoryStream _ContentStream = null;
            
            try
            {
                var cmdletContext = context as CmdletContext;
                // create request
                var request = new Amazon.Assurance.Model.PutEvidenceRequest();
                
                if (cmdletContext.ConnectionId != null)
                {
                    request.ConnectionId = cmdletContext.ConnectionId;
                }
                if (cmdletContext.Content != null)
                {
                    _ContentStream = new System.IO.MemoryStream(cmdletContext.Content);
                    request.Content = _ContentStream;
                }
                if (cmdletContext.ContentMIMEType != null)
                {
                    request.ContentMIMEType = cmdletContext.ContentMIMEType;
                }
                if (cmdletContext.ControlReference != null)
                {
                    request.ControlReferences = cmdletContext.ControlReference;
                }
                if (cmdletContext.Description != null)
                {
                    request.Description = cmdletContext.Description;
                }
                if (cmdletContext.EnvironmentArn != null)
                {
                    request.EnvironmentArn = cmdletContext.EnvironmentArn;
                }
                if (cmdletContext.EvidenceId != null)
                {
                    request.EvidenceId = cmdletContext.EvidenceId;
                }
                if (cmdletContext.LinkMode != null)
                {
                    request.LinkMode = cmdletContext.LinkMode;
                }
                if (cmdletContext.Project != null)
                {
                    request.Project = cmdletContext.Project;
                }
                if (cmdletContext.Purpose != null)
                {
                    request.Purpose = cmdletContext.Purpose;
                }
                if (cmdletContext.Reference != null)
                {
                    request.Reference = cmdletContext.Reference;
                }
                if (cmdletContext.Title != null)
                {
                    request.Title = cmdletContext.Title;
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
            finally
            {
                if( _ContentStream != null)
                {
                    _ContentStream.Dispose();
                }
            }
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.Assurance.Model.PutEvidenceResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.PutEvidenceRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "PutEvidence");
            try
            {
                return client.PutEvidenceAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ConnectionId { get; set; }
            public byte[] Content { get; set; }
            public System.String ContentMIMEType { get; set; }
            public List<Amazon.Assurance.Model.ControlReference> ControlReference { get; set; }
            public System.String Description { get; set; }
            public System.String EnvironmentArn { get; set; }
            public System.String EvidenceId { get; set; }
            public Amazon.Assurance.LinkMode LinkMode { get; set; }
            public System.String Project { get; set; }
            public Amazon.Assurance.EvidencePurpose Purpose { get; set; }
            public System.String Reference { get; set; }
            public System.String Title { get; set; }
            public System.Func<Amazon.Assurance.Model.PutEvidenceResponse, WriteASUREvidenceCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
