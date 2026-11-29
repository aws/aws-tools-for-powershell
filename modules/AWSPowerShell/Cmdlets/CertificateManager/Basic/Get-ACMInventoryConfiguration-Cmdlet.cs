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
using Amazon.CertificateManager;
using Amazon.CertificateManager.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ACM
{
    /// <summary>
    /// Returns the organization's configuration for Certificate inventory for organizations.
    /// The certificate inventory is the set of certificates observed in the organization's
    /// accounts. The configuration says which Regions and accounts are collected, how long
    /// data is kept, and whether collection is on. It also shows how far setup has progressed,
    /// the organization's AWS Certificate Manager (ACM) plan (Essentials or Pro), and whether
    /// Certificate actions for organizations are on. Certificate actions are the operations
    /// that act on certificates and certificate authorities in the organization's member
    /// accounts. The caller must be the organization's management account or its delegated
    /// administrator. If the caller's account is not in an organization, or the caller is
    /// neither of these accounts, the operation returns AccessDeniedException. The message
    /// names the unmet condition. Before the first PutInventoryConfiguration call, the operation
    /// returns ResourceNotFoundException.
    /// </summary>
    [Cmdlet("Get", "ACMInventoryConfiguration")]
    [OutputType("Amazon.CertificateManager.Model.InventoryConfiguration")]
    [AWSCmdlet("Calls the AWS Certificate Manager GetInventoryConfiguration API operation.", Operation = new[] {"GetInventoryConfiguration"}, SelectReturnType = typeof(Amazon.CertificateManager.Model.GetInventoryConfigurationResponse))]
    [AWSCmdletOutput("Amazon.CertificateManager.Model.InventoryConfiguration or Amazon.CertificateManager.Model.GetInventoryConfigurationResponse",
        "This cmdlet returns an Amazon.CertificateManager.Model.InventoryConfiguration object.",
        "The service call response (type Amazon.CertificateManager.Model.GetInventoryConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetACMInventoryConfigurationCmdlet : AmazonCertificateManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Configuration'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CertificateManager.Model.GetInventoryConfigurationResponse).
        /// Specifying the name of a property of type Amazon.CertificateManager.Model.GetInventoryConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Configuration";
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
                context.Select = CreateSelectDelegate<Amazon.CertificateManager.Model.GetInventoryConfigurationResponse, GetACMInventoryConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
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
            var request = new Amazon.CertificateManager.Model.GetInventoryConfigurationRequest();
            
            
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
        
        private Amazon.CertificateManager.Model.GetInventoryConfigurationResponse CallAWSServiceOperation(IAmazonCertificateManager client, Amazon.CertificateManager.Model.GetInventoryConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Certificate Manager", "GetInventoryConfiguration");
            try
            {
                return client.GetInventoryConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Func<Amazon.CertificateManager.Model.GetInventoryConfigurationResponse, GetACMInventoryConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Configuration;
        }
        
    }
}
