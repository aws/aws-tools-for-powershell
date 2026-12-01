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
    /// Returns an ontology's status and one of its versions.
    /// </summary>
    [Cmdlet("Get", "CTXOntology")]
    [OutputType("Amazon.Context.Model.GetOntologyResponse")]
    [AWSCmdlet("Calls the AWS Context GetOntology API operation.", Operation = new[] {"GetOntology"}, SelectReturnType = typeof(Amazon.Context.Model.GetOntologyResponse))]
    [AWSCmdletOutput("Amazon.Context.Model.GetOntologyResponse",
        "This cmdlet returns an Amazon.Context.Model.GetOntologyResponse object containing multiple properties."
    )]
    public partial class GetCTXOntologyCmdlet : AmazonContextClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter OntologyId
        /// <summary>
        /// <para>
        /// <para>The ontology to return, by its ID or ARN (see <c>OntologyIdentifier</c>).</para>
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
        public System.String OntologyId { get; set; }
        #endregion
        
        #region Parameter SourceFormat
        /// <summary>
        /// <para>
        /// <para>Return the version's source document in <c>source</c>, in this format, in place of
        /// the template. The response then has no <c>template</c>. The format must be the version's
        /// <c>sourceFormat</c>. On a <c>DRAFT</c> ontology, GetOntology returns the draft, with
        /// or without <c>version</c> (its only version is 1.0.0). If the ontology is AWS managed,
        /// whose source is never returned, or the version has no source document, the request
        /// fails with <c>ValidationException</c>. If you omit it, the response has the template
        /// and no source.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Context.OntologySourceFormat")]
        public Amazon.Context.OntologySourceFormat SourceFormat { get; set; }
        #endregion
        
        #region Parameter Version
        /// <summary>
        /// <para>
        /// <para>The version to return, in MAJOR.MINOR.PATCH form, for example <c>1.0.0</c>. If you
        /// omit it, GetOntology returns the current default version.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Version { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Context.Model.GetOntologyResponse).
        /// Specifying the name of a property of type Amazon.Context.Model.GetOntologyResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Context.Model.GetOntologyResponse, GetCTXOntologyCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.OntologyId = this.OntologyId;
            #if MODULAR
            if (this.OntologyId == null && ParameterWasBound(nameof(this.OntologyId)))
            {
                WriteWarning("You are passing $null as a value for parameter OntologyId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SourceFormat = this.SourceFormat;
            context.Version = this.Version;
            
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
            var request = new Amazon.Context.Model.GetOntologyRequest();
            
            if (cmdletContext.OntologyId != null)
            {
                request.OntologyId = cmdletContext.OntologyId;
            }
            if (cmdletContext.SourceFormat != null)
            {
                request.SourceFormat = cmdletContext.SourceFormat;
            }
            if (cmdletContext.Version != null)
            {
                request.Version = cmdletContext.Version;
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
        
        private Amazon.Context.Model.GetOntologyResponse CallAWSServiceOperation(IAmazonContext client, Amazon.Context.Model.GetOntologyRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Context", "GetOntology");
            try
            {
                return client.GetOntologyAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String OntologyId { get; set; }
            public Amazon.Context.OntologySourceFormat SourceFormat { get; set; }
            public System.String Version { get; set; }
            public System.Func<Amazon.Context.Model.GetOntologyResponse, GetCTXOntologyCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
