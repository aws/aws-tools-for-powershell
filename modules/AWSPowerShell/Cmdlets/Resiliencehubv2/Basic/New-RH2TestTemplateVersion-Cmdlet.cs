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
using Amazon.Resiliencehubv2;
using Amazon.Resiliencehubv2.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RH2
{
    /// <summary>
    /// Creates a new version of a custom test template. You must specify at least one of
    /// <c>evaluationCriteria</c>, <c>actions</c>, or <c>versionDescription</c>. Every request
    /// creates a new version, even if it matches the previous version. The new version becomes
    /// the latest version of the template, and fields that you don't specify keep their values
    /// from the previous latest version.
    /// 
    ///  
    /// <para>
    /// Tests that you pinned to an earlier version keep using that version until you update
    /// them. You can't create versions of recommended test templates.
    /// </para>
    /// </summary>
    [Cmdlet("New", "RH2TestTemplateVersion", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Resiliencehubv2.Model.TestTemplate")]
    [AWSCmdlet("Calls the AWS Resilience Hub V2 CreateTestTemplateVersion API operation.", Operation = new[] {"CreateTestTemplateVersion"}, SelectReturnType = typeof(Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse))]
    [AWSCmdletOutput("Amazon.Resiliencehubv2.Model.TestTemplate or Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse",
        "This cmdlet returns an Amazon.Resiliencehubv2.Model.TestTemplate object.",
        "The service call response (type Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewRH2TestTemplateVersionCmdlet : AmazonResiliencehubv2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Action
        /// <summary>
        /// <para>
        /// <para>The fault actions for the new version. When specified, this list replaces all of the
        /// actions of the previous version.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Actions")]
        public Amazon.Resiliencehubv2.Model.TestTemplateActionInput[] Action { get; set; }
        #endregion
        
        #region Parameter EvaluationCriterion
        /// <summary>
        /// <para>
        /// <para>How AWS Resilience Hub evaluates the runs of tests that use this version.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EvaluationCriteria")]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.TestTemplateEvaluationCriteria")]
        public Amazon.Resiliencehubv2.TestTemplateEvaluationCriteria EvaluationCriterion { get; set; }
        #endregion
        
        #region Parameter TestTemplateArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the test template to create a version of.</para>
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
        public System.String TestTemplateArn { get; set; }
        #endregion
        
        #region Parameter VersionDescription
        /// <summary>
        /// <para>
        /// <para>A description of the changes in this version.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VersionDescription { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If this token matches a previous request, AWS Resilience
        /// Hub ignores the request, but doesn't return an error.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'TestTemplate'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse).
        /// Specifying the name of a property of type Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "TestTemplate";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TestTemplateArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-RH2TestTemplateVersion (CreateTestTemplateVersion)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse, NewRH2TestTemplateVersionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Action != null)
            {
                context.Action = new List<Amazon.Resiliencehubv2.Model.TestTemplateActionInput>(this.Action);
            }
            context.ClientToken = this.ClientToken;
            context.EvaluationCriterion = this.EvaluationCriterion;
            context.TestTemplateArn = this.TestTemplateArn;
            #if MODULAR
            if (this.TestTemplateArn == null && ParameterWasBound(nameof(this.TestTemplateArn)))
            {
                WriteWarning("You are passing $null as a value for parameter TestTemplateArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.VersionDescription = this.VersionDescription;
            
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
            var request = new Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionRequest();
            
            if (cmdletContext.Action != null)
            {
                request.Actions = cmdletContext.Action;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.EvaluationCriterion != null)
            {
                request.EvaluationCriteria = cmdletContext.EvaluationCriterion;
            }
            if (cmdletContext.TestTemplateArn != null)
            {
                request.TestTemplateArn = cmdletContext.TestTemplateArn;
            }
            if (cmdletContext.VersionDescription != null)
            {
                request.VersionDescription = cmdletContext.VersionDescription;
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
        
        private Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse CallAWSServiceOperation(IAmazonResiliencehubv2 client, Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Resilience Hub V2", "CreateTestTemplateVersion");
            try
            {
                return client.CreateTestTemplateVersionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.Resiliencehubv2.Model.TestTemplateActionInput> Action { get; set; }
            public System.String ClientToken { get; set; }
            public Amazon.Resiliencehubv2.TestTemplateEvaluationCriteria EvaluationCriterion { get; set; }
            public System.String TestTemplateArn { get; set; }
            public System.String VersionDescription { get; set; }
            public System.Func<Amazon.Resiliencehubv2.Model.CreateTestTemplateVersionResponse, NewRH2TestTemplateVersionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.TestTemplate;
        }
        
    }
}
