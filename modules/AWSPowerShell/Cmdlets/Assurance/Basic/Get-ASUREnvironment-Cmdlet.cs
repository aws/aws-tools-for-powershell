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
    /// Retrieves a governance environment by ARN or domain. Provide exactly one of <c>environmentArn</c>
    /// or <c>domain</c>.
    /// </summary>
    [Cmdlet("Get", "ASUREnvironment")]
    [OutputType("Amazon.Assurance.Model.Environment")]
    [AWSCmdlet("Calls the AWS Assurance GetEnvironment API operation.", Operation = new[] {"GetEnvironment"}, SelectReturnType = typeof(Amazon.Assurance.Model.GetEnvironmentResponse))]
    [AWSCmdletOutput("Amazon.Assurance.Model.Environment or Amazon.Assurance.Model.GetEnvironmentResponse",
        "This cmdlet returns an Amazon.Assurance.Model.Environment object.",
        "The service call response (type Amazon.Assurance.Model.GetEnvironmentResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetASUREnvironmentCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Lookup_Domain
        /// <summary>
        /// <para>
        /// <para>Specifies lookup by domain prefix or UUID.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Lookup_Domain { get; set; }
        #endregion
        
        #region Parameter Lookup_EnvironmentArn
        /// <summary>
        /// <para>
        /// <para>Specifies lookup by environment ARN.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Lookup_EnvironmentArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Environment'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.GetEnvironmentResponse).
        /// Specifying the name of a property of type Amazon.Assurance.Model.GetEnvironmentResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Environment";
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
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.GetEnvironmentResponse, GetASUREnvironmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Lookup_Domain = this.Lookup_Domain;
            context.Lookup_EnvironmentArn = this.Lookup_EnvironmentArn;
            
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
            var request = new Amazon.Assurance.Model.GetEnvironmentRequest();
            
            
             // populate Lookup
            var requestLookupIsNull = true;
            request.Lookup = new Amazon.Assurance.Model.EnvironmentLookup();
            System.String requestLookup_lookup_Domain = null;
            if (cmdletContext.Lookup_Domain != null)
            {
                requestLookup_lookup_Domain = cmdletContext.Lookup_Domain;
            }
            if (requestLookup_lookup_Domain != null)
            {
                request.Lookup.Domain = requestLookup_lookup_Domain;
                requestLookupIsNull = false;
            }
            System.String requestLookup_lookup_EnvironmentArn = null;
            if (cmdletContext.Lookup_EnvironmentArn != null)
            {
                requestLookup_lookup_EnvironmentArn = cmdletContext.Lookup_EnvironmentArn;
            }
            if (requestLookup_lookup_EnvironmentArn != null)
            {
                request.Lookup.EnvironmentArn = requestLookup_lookup_EnvironmentArn;
                requestLookupIsNull = false;
            }
             // determine if request.Lookup should be set to null
            if (requestLookupIsNull)
            {
                request.Lookup = null;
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
        
        private Amazon.Assurance.Model.GetEnvironmentResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.GetEnvironmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "GetEnvironment");
            try
            {
                return client.GetEnvironmentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Lookup_Domain { get; set; }
            public System.String Lookup_EnvironmentArn { get; set; }
            public System.Func<Amazon.Assurance.Model.GetEnvironmentResponse, GetASUREnvironmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Environment;
        }
        
    }
}
