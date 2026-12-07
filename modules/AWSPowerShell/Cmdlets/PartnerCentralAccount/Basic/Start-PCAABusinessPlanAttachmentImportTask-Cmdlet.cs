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
using Amazon.PartnerCentralAccount;
using Amazon.PartnerCentralAccount.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.PCAA
{
    /// <summary>
    /// Starts a task that attaches a file to a business plan. In <c>FileUrl</c>, provide
    /// an HTTPS URL for the file. The plan must be in <c>DRAFT</c> or <c>ACTIVE</c> status.
    /// 
    ///  
    /// <para>
    /// The attachment's file name is the last segment of the URL path. If the plan already
    /// has an attachment with that name, the new file replaces it. To check whether the file
    /// was attached, call <c>GetBusinessPlanAttachmentImportTask</c>. The <i>Attachments
    /// per business plan</i> quota limits how many attachments a plan can contain, including
    /// imports in progress. For more information, see <a href="https://docs.aws.amazon.com/partner-central/latest/developer-guide/account-quotas.html">Quotas
    /// for the AWS Partner Central Account API</a>.
    /// </para>
    /// </summary>
    [Cmdlet("Start", "PCAABusinessPlanAttachmentImportTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse")]
    [AWSCmdlet("Calls the Partner Central Account API StartBusinessPlanAttachmentImportTask API operation.", Operation = new[] {"StartBusinessPlanAttachmentImportTask"}, SelectReturnType = typeof(Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse))]
    [AWSCmdletOutput("Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse",
        "This cmdlet returns an Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse object containing multiple properties."
    )]
    public partial class StartPCAABusinessPlanAttachmentImportTaskCmdlet : AmazonPartnerCentralAccountClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Catalog
        /// <summary>
        /// <para>
        /// <para>The catalog of the business plan. Use one of the following values:</para><ul><li><para><c>AWS</c> - For production.</para></li><li><para><c>Sandbox</c> - For testing.</para></li></ul>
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
        public System.String Catalog { get; set; }
        #endregion
        
        #region Parameter FileUrl
        /// <summary>
        /// <para>
        /// <para>The HTTPS URL of the file to attach. AWS Partner Central must be able to download
        /// the file from this URL without credentials, for example from a presigned Amazon S3
        /// URL. Responses don't include this value.</para><para>The file must be a PDF, Word (.docx), Excel (.xlsx), PowerPoint (.pptx), PNG, JPEG,
        /// or CSV file, and it can be up to 25 MB. The file's content, not its extension, determines
        /// its type. The file name of the attachment is the last segment of the URL path.</para>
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
        public System.String FileUrl { get; set; }
        #endregion
        
        #region Parameter PlanIdentifier
        /// <summary>
        /// <para>
        /// <para>The business plan. Specify one of the following:</para><ul><li><para>The plan ID, for example <c>bp-a1b2c3d4e5f6g</c>.</para></li><li><para>The plan's Amazon Resource Name (ARN). Its catalog must match <c>Catalog</c>.</para></li></ul>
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
        public System.String PlanIdentifier { get; set; }
        #endregion
        
        #region Parameter PlanItemId
        /// <summary>
        /// <para>
        /// <para>The ID of the business plan item that the attachment relates to. If you don't provide
        /// it, the attachment relates to the whole plan.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PlanItemId { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If you retry a request with the same token and the
        /// same parameters, the operation doesn't make the change again and returns the result
        /// of the first request. If you use the same token with different parameters, the operation
        /// returns a <c>ConflictException</c>. If you use an AWS SDK and don't provide a token,
        /// the SDK generates one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse).
        /// Specifying the name of a property of type Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.PlanIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Start-PCAABusinessPlanAttachmentImportTask (StartBusinessPlanAttachmentImportTask)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse, StartPCAABusinessPlanAttachmentImportTaskCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Catalog = this.Catalog;
            #if MODULAR
            if (this.Catalog == null && ParameterWasBound(nameof(this.Catalog)))
            {
                WriteWarning("You are passing $null as a value for parameter Catalog which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.FileUrl = this.FileUrl;
            #if MODULAR
            if (this.FileUrl == null && ParameterWasBound(nameof(this.FileUrl)))
            {
                WriteWarning("You are passing $null as a value for parameter FileUrl which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PlanIdentifier = this.PlanIdentifier;
            #if MODULAR
            if (this.PlanIdentifier == null && ParameterWasBound(nameof(this.PlanIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter PlanIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PlanItemId = this.PlanItemId;
            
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
            var request = new Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskRequest();
            
            if (cmdletContext.Catalog != null)
            {
                request.Catalog = cmdletContext.Catalog;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.FileUrl != null)
            {
                request.FileUrl = cmdletContext.FileUrl;
            }
            if (cmdletContext.PlanIdentifier != null)
            {
                request.PlanIdentifier = cmdletContext.PlanIdentifier;
            }
            if (cmdletContext.PlanItemId != null)
            {
                request.PlanItemId = cmdletContext.PlanItemId;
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
        
        private Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse CallAWSServiceOperation(IAmazonPartnerCentralAccount client, Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Partner Central Account API", "StartBusinessPlanAttachmentImportTask");
            try
            {
                return client.StartBusinessPlanAttachmentImportTaskAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Catalog { get; set; }
            public System.String ClientToken { get; set; }
            public System.String FileUrl { get; set; }
            public System.String PlanIdentifier { get; set; }
            public System.String PlanItemId { get; set; }
            public System.Func<Amazon.PartnerCentralAccount.Model.StartBusinessPlanAttachmentImportTaskResponse, StartPCAABusinessPlanAttachmentImportTaskCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
