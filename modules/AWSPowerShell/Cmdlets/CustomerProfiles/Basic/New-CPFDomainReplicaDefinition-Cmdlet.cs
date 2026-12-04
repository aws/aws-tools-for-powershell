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
using Amazon.CustomerProfiles;
using Amazon.CustomerProfiles.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CPF
{
    /// <summary>
    /// Creates a replica definition for a domain. The replica definition enables replication
    /// of the domain's Customer Profiles configuration to the specified replica Region.
    /// 
    ///  
    /// <para>
    /// This API is available only to Amazon Connect Global Resiliency customers. To onboard
    /// Customer Profiles to Amazon Connect Global Resiliency, contact AWS Support.
    /// </para><para>
    /// A domain can have only one replica definition. Replication is supported between US
    /// East (N. Virginia) and US West (Oregon), so the replica Region is the other Region
    /// of this pair. You can create a replica definition only for a domain that contains
    /// no profiles, and you cannot create one for a domain that was itself created by replication.
    /// After you create a replica definition, you cannot change its <c>KmsKey</c>.
    /// </para><para>
    /// If the domain is associated with an Amazon Connect instance, it must be an Amazon
    /// Connect Customer instance, and the caller must have permission to call <c>connect:DescribeInstanceAttribute</c>
    /// on it.
    /// </para>
    /// </summary>
    [Cmdlet("New", "CPFDomainReplicaDefinition", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CustomerProfiles.Model.DomainReplicaDefinition")]
    [AWSCmdlet("Calls the Amazon Connect Customer Profiles CreateDomainReplicaDefinition API operation.", Operation = new[] {"CreateDomainReplicaDefinition"}, SelectReturnType = typeof(Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse))]
    [AWSCmdletOutput("Amazon.CustomerProfiles.Model.DomainReplicaDefinition or Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse",
        "This cmdlet returns an Amazon.CustomerProfiles.Model.DomainReplicaDefinition object.",
        "The service call response (type Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewCPFDomainReplicaDefinitionCmdlet : AmazonCustomerProfilesClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DeadLetterQueueUrl
        /// <summary>
        /// <para>
        /// <para>The URL of the SQS dead letter queue in the replica Region, which is used for reporting
        /// errors associated with ingesting data from third party applications.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeadLetterQueueUrl { get; set; }
        #endregion
        
        #region Parameter DomainName
        /// <summary>
        /// <para>
        /// <para>The unique name of the domain.</para>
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
        public System.String DomainName { get; set; }
        #endregion
        
        #region Parameter KmsKey
        /// <summary>
        /// <para>
        /// <para>The customer managed AWS Key Management Service key ARN in the replica Region. Customer
        /// Profiles uses this key to encrypt the domain's data in the replica Region. You cannot
        /// change this value after the replica definition is created.</para>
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
        public System.String KmsKey { get; set; }
        #endregion
        
        #region Parameter DomainReplicaDefinitionRegion
        /// <summary>
        /// <para>
        /// <para>The Region to replicate the domain to. If you call this API in US East (N. Virginia),
        /// this must be US West (Oregon), and the other way around.</para>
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
        public System.String DomainReplicaDefinitionRegion { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DomainReplicaDefinition'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse).
        /// Specifying the name of a property of type Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "DomainReplicaDefinition";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DomainName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CPFDomainReplicaDefinition (CreateDomainReplicaDefinition)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse, NewCPFDomainReplicaDefinitionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DeadLetterQueueUrl = this.DeadLetterQueueUrl;
            context.DomainName = this.DomainName;
            #if MODULAR
            if (this.DomainName == null && ParameterWasBound(nameof(this.DomainName)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.KmsKey = this.KmsKey;
            #if MODULAR
            if (this.KmsKey == null && ParameterWasBound(nameof(this.KmsKey)))
            {
                WriteWarning("You are passing $null as a value for parameter KmsKey which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DomainReplicaDefinitionRegion = this.DomainReplicaDefinitionRegion;
            #if MODULAR
            if (this.DomainReplicaDefinitionRegion == null && ParameterWasBound(nameof(this.DomainReplicaDefinitionRegion)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainReplicaDefinitionRegion which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            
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
            var request = new Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionRequest();
            
            if (cmdletContext.DeadLetterQueueUrl != null)
            {
                request.DeadLetterQueueUrl = cmdletContext.DeadLetterQueueUrl;
            }
            if (cmdletContext.DomainName != null)
            {
                request.DomainName = cmdletContext.DomainName;
            }
            if (cmdletContext.KmsKey != null)
            {
                request.KmsKey = cmdletContext.KmsKey;
            }
            if (cmdletContext.DomainReplicaDefinitionRegion != null)
            {
                request.Region = cmdletContext.DomainReplicaDefinitionRegion;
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
        
        private Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse CallAWSServiceOperation(IAmazonCustomerProfiles client, Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Connect Customer Profiles", "CreateDomainReplicaDefinition");
            try
            {
                return client.CreateDomainReplicaDefinitionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DeadLetterQueueUrl { get; set; }
            public System.String DomainName { get; set; }
            public System.String KmsKey { get; set; }
            public System.String DomainReplicaDefinitionRegion { get; set; }
            public System.Func<Amazon.CustomerProfiles.Model.CreateDomainReplicaDefinitionResponse, NewCPFDomainReplicaDefinitionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DomainReplicaDefinition;
        }
        
    }
}
