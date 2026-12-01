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
    /// Starts a task that imports a data dictionary, verified queries, or ontologies into
    /// an agent context. The task runs asynchronously and records the changes it makes as
    /// change sets. GetTask returns its status.
    /// </summary>
    [Cmdlet("Start", "CTXTask", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Context.Model.StartTaskResponse")]
    [AWSCmdlet("Calls the AWS Context StartTask API operation.", Operation = new[] {"StartTask"}, SelectReturnType = typeof(Amazon.Context.Model.StartTaskResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.StartTaskResponse",
        "This cmdlet returns an Amazon.Context.Model.StartTaskResponse object containing multiple properties."
    )]
    public partial class StartCTXTaskCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccessControlConfig_AccessControlList
        /// <summary>
        /// <para>
        /// <para>Entries, each allowing or denying one principal.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.Context.Model.AccessControlEntry[] AccessControlConfig_AccessControlList { get; set; }
        #endregion
        
        #region Parameter AgentContextId
        /// <summary>
        /// <para>
        /// <para>The agent context, as an ID or ARN.</para>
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
        public System.String AgentContextId { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the task. Up to 1,024 characters, with no control characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter InputConfiguration_ImportDataDictionary_Document
        /// <summary>
        /// <para>
        /// <para>The documents to import the data dictionary from, sent inline: 1–10 documents of type
        /// <c>CSV</c>, <c>JSON</c>, <c>YAML</c>, or <c>MARKDOWN</c>, with at most 10,485,760
        /// bytes (10 MiB) of content in total.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("InputConfiguration_ImportDataDictionary_Documents")]
        public Amazon.Context.Model.InputDocument[] InputConfiguration_ImportDataDictionary_Document { get; set; }
        #endregion
        
        #region Parameter InputConfiguration_ImportVerifiedQueries_Document
        /// <summary>
        /// <para>
        /// <para>The documents to import the verified queries from, sent inline: 1–10 documents of
        /// type <c>SQL</c>, <c>CSV</c>, <c>JSON</c>, or <c>TXT</c>, with at most 10,485,760 bytes
        /// (10 MiB) of content in total.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("InputConfiguration_ImportVerifiedQueries_Documents")]
        public Amazon.Context.Model.InputDocument[] InputConfiguration_ImportVerifiedQueries_Document { get; set; }
        #endregion
        
        #region Parameter InputConfiguration_ImportOntology_Ontology
        /// <summary>
        /// <para>
        /// <para>The ontologies to import, in import order. Each ARN can appear only once.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("InputConfiguration_ImportOntology_Ontologies")]
        public Amazon.Context.Model.OntologyReference[] InputConfiguration_ImportOntology_Ontology { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the request completes
        /// no more than one time. The token is scoped to your account and the agent context.
        /// If you reuse a token on the same agent context with different parameters, the request
        /// fails with <c>ValidationException</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.StartTaskResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.StartTaskResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentContextId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Start-CTXTask (StartTask)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.StartTaskResponse, StartCTXTaskCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AccessControlConfig_AccessControlList != null)
            {
                context.AccessControlConfig_AccessControlList = new List<Amazon.Context.Model.AccessControlEntry>(this.AccessControlConfig_AccessControlList);
            }
            context.AgentContextId = this.AgentContextId;
            #if MODULAR
            if (this.AgentContextId == null && ParameterWasBound(nameof(this.AgentContextId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentContextId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            if (this.InputConfiguration_ImportDataDictionary_Document != null)
            {
                context.InputConfiguration_ImportDataDictionary_Document = new List<Amazon.Context.Model.InputDocument>(this.InputConfiguration_ImportDataDictionary_Document);
            }
            if (this.InputConfiguration_ImportOntology_Ontology != null)
            {
                context.InputConfiguration_ImportOntology_Ontology = new List<Amazon.Context.Model.OntologyReference>(this.InputConfiguration_ImportOntology_Ontology);
            }
            if (this.InputConfiguration_ImportVerifiedQueries_Document != null)
            {
                context.InputConfiguration_ImportVerifiedQueries_Document = new List<Amazon.Context.Model.InputDocument>(this.InputConfiguration_ImportVerifiedQueries_Document);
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
            var request = new Amazon.Context.Model.StartTaskRequest();
            
            
             // populate AccessControlConfig
            var requestAccessControlConfigIsNull = true;
            request.AccessControlConfig = new Amazon.Context.Model.AccessControlConfig();
            List<Amazon.Context.Model.AccessControlEntry> requestAccessControlConfig_accessControlConfig_AccessControlList = null;
            if (cmdletContext.AccessControlConfig_AccessControlList != null)
            {
                requestAccessControlConfig_accessControlConfig_AccessControlList = cmdletContext.AccessControlConfig_AccessControlList;
            }
            if (requestAccessControlConfig_accessControlConfig_AccessControlList != null)
            {
                request.AccessControlConfig.AccessControlList = requestAccessControlConfig_accessControlConfig_AccessControlList;
                requestAccessControlConfigIsNull = false;
            }
             // determine if request.AccessControlConfig should be set to null
            if (requestAccessControlConfigIsNull)
            {
                request.AccessControlConfig = null;
            }
            if (cmdletContext.AgentContextId != null)
            {
                request.AgentContextId = cmdletContext.AgentContextId;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate InputConfiguration
            var requestInputConfigurationIsNull = true;
            request.InputConfiguration = new Amazon.Context.Model.TaskInputConfiguration();
            Amazon.Context.Model.ImportDataDictionaryTaskConfiguration requestInputConfiguration_inputConfiguration_ImportDataDictionary = null;
            
             // populate ImportDataDictionary
            var requestInputConfiguration_inputConfiguration_ImportDataDictionaryIsNull = true;
            requestInputConfiguration_inputConfiguration_ImportDataDictionary = new Amazon.Context.Model.ImportDataDictionaryTaskConfiguration();
            List<Amazon.Context.Model.InputDocument> requestInputConfiguration_inputConfiguration_ImportDataDictionary_inputConfiguration_ImportDataDictionary_Document = null;
            if (cmdletContext.InputConfiguration_ImportDataDictionary_Document != null)
            {
                requestInputConfiguration_inputConfiguration_ImportDataDictionary_inputConfiguration_ImportDataDictionary_Document = cmdletContext.InputConfiguration_ImportDataDictionary_Document;
            }
            if (requestInputConfiguration_inputConfiguration_ImportDataDictionary_inputConfiguration_ImportDataDictionary_Document != null)
            {
                requestInputConfiguration_inputConfiguration_ImportDataDictionary.Documents = requestInputConfiguration_inputConfiguration_ImportDataDictionary_inputConfiguration_ImportDataDictionary_Document;
                requestInputConfiguration_inputConfiguration_ImportDataDictionaryIsNull = false;
            }
             // determine if requestInputConfiguration_inputConfiguration_ImportDataDictionary should be set to null
            if (requestInputConfiguration_inputConfiguration_ImportDataDictionaryIsNull)
            {
                requestInputConfiguration_inputConfiguration_ImportDataDictionary = null;
            }
            if (requestInputConfiguration_inputConfiguration_ImportDataDictionary != null)
            {
                request.InputConfiguration.ImportDataDictionary = requestInputConfiguration_inputConfiguration_ImportDataDictionary;
                requestInputConfigurationIsNull = false;
            }
            Amazon.Context.Model.ImportOntologyTaskConfiguration requestInputConfiguration_inputConfiguration_ImportOntology = null;
            
             // populate ImportOntology
            var requestInputConfiguration_inputConfiguration_ImportOntologyIsNull = true;
            requestInputConfiguration_inputConfiguration_ImportOntology = new Amazon.Context.Model.ImportOntologyTaskConfiguration();
            List<Amazon.Context.Model.OntologyReference> requestInputConfiguration_inputConfiguration_ImportOntology_inputConfiguration_ImportOntology_Ontology = null;
            if (cmdletContext.InputConfiguration_ImportOntology_Ontology != null)
            {
                requestInputConfiguration_inputConfiguration_ImportOntology_inputConfiguration_ImportOntology_Ontology = cmdletContext.InputConfiguration_ImportOntology_Ontology;
            }
            if (requestInputConfiguration_inputConfiguration_ImportOntology_inputConfiguration_ImportOntology_Ontology != null)
            {
                requestInputConfiguration_inputConfiguration_ImportOntology.Ontologies = requestInputConfiguration_inputConfiguration_ImportOntology_inputConfiguration_ImportOntology_Ontology;
                requestInputConfiguration_inputConfiguration_ImportOntologyIsNull = false;
            }
             // determine if requestInputConfiguration_inputConfiguration_ImportOntology should be set to null
            if (requestInputConfiguration_inputConfiguration_ImportOntologyIsNull)
            {
                requestInputConfiguration_inputConfiguration_ImportOntology = null;
            }
            if (requestInputConfiguration_inputConfiguration_ImportOntology != null)
            {
                request.InputConfiguration.ImportOntology = requestInputConfiguration_inputConfiguration_ImportOntology;
                requestInputConfigurationIsNull = false;
            }
            Amazon.Context.Model.ImportVerifiedQueriesTaskConfiguration requestInputConfiguration_inputConfiguration_ImportVerifiedQueries = null;
            
             // populate ImportVerifiedQueries
            var requestInputConfiguration_inputConfiguration_ImportVerifiedQueriesIsNull = true;
            requestInputConfiguration_inputConfiguration_ImportVerifiedQueries = new Amazon.Context.Model.ImportVerifiedQueriesTaskConfiguration();
            List<Amazon.Context.Model.InputDocument> requestInputConfiguration_inputConfiguration_ImportVerifiedQueries_inputConfiguration_ImportVerifiedQueries_Document = null;
            if (cmdletContext.InputConfiguration_ImportVerifiedQueries_Document != null)
            {
                requestInputConfiguration_inputConfiguration_ImportVerifiedQueries_inputConfiguration_ImportVerifiedQueries_Document = cmdletContext.InputConfiguration_ImportVerifiedQueries_Document;
            }
            if (requestInputConfiguration_inputConfiguration_ImportVerifiedQueries_inputConfiguration_ImportVerifiedQueries_Document != null)
            {
                requestInputConfiguration_inputConfiguration_ImportVerifiedQueries.Documents = requestInputConfiguration_inputConfiguration_ImportVerifiedQueries_inputConfiguration_ImportVerifiedQueries_Document;
                requestInputConfiguration_inputConfiguration_ImportVerifiedQueriesIsNull = false;
            }
             // determine if requestInputConfiguration_inputConfiguration_ImportVerifiedQueries should be set to null
            if (requestInputConfiguration_inputConfiguration_ImportVerifiedQueriesIsNull)
            {
                requestInputConfiguration_inputConfiguration_ImportVerifiedQueries = null;
            }
            if (requestInputConfiguration_inputConfiguration_ImportVerifiedQueries != null)
            {
                request.InputConfiguration.ImportVerifiedQueries = requestInputConfiguration_inputConfiguration_ImportVerifiedQueries;
                requestInputConfigurationIsNull = false;
            }
             // determine if request.InputConfiguration should be set to null
            if (requestInputConfigurationIsNull)
            {
                request.InputConfiguration = null;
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
        
        private Amazon.Context.Model.StartTaskResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.StartTaskRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "StartTask");
            try
            {
                return client.StartTaskAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.Context.Model.AccessControlEntry> AccessControlConfig_AccessControlList { get; set; }
            public System.String AgentContextId { get; set; }
            public System.String ClientToken { get; set; }
            public System.String Description { get; set; }
            public List<Amazon.Context.Model.InputDocument> InputConfiguration_ImportDataDictionary_Document { get; set; }
            public List<Amazon.Context.Model.OntologyReference> InputConfiguration_ImportOntology_Ontology { get; set; }
            public List<Amazon.Context.Model.InputDocument> InputConfiguration_ImportVerifiedQueries_Document { get; set; }
            public System.Func<Amazon.Context.Model.StartTaskResponse, StartCTXTaskCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
