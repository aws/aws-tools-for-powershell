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
using Amazon.Continuum;
using Amazon.Continuum.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CONT
{
    /// <summary>
    /// Creates a Supply Chain policy in the calling account and Region. A policy holds up
    /// to five deny rules, which CreatePackageDecision evaluates for every package.
    /// </summary>
    [Cmdlet("New", "CONTSupplyChainPolicy", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Continuum.Model.CreateSupplyChainPolicyResponse")]
    [AWSCmdlet("Calls the AWS Continuum CreateSupplyChainPolicy API operation.", Operation = new[] {"CreateSupplyChainPolicy"}, SelectReturnType = typeof(Amazon.Continuum.Model.CreateSupplyChainPolicyResponse))]
    [AWSCmdletOutput("Amazon.Continuum.Model.CreateSupplyChainPolicyResponse",
        "This cmdlet returns an Amazon.Continuum.Model.CreateSupplyChainPolicyResponse object containing multiple properties."
    )]
    public partial class NewCONTSupplyChainPolicyCmdlet : AmazonContinuumClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Policy_Description
        /// <summary>
        /// <para>
        /// <para>A description of the policy.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Policy_Description { get; set; }
        #endregion
        
        #region Parameter Policy_Name
        /// <summary>
        /// <para>
        /// <para>The display name of the policy.</para>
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
        public System.String Policy_Name { get; set; }
        #endregion
        
        #region Parameter Policy_Rule
        /// <summary>
        /// <para>
        /// <para>The deny rules of the policy, from 1 to 5.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("Policy_Rules")]
        public Amazon.Continuum.Model.Rule[] Policy_Rule { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to add to the policy when it's created.</para><para />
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
        /// <para>Idempotency token. Generated SDKs fill it automatically. Within one hour, the same
        /// token with the same policy returns the policy it created. The same token with a different
        /// policy, or after that policy was deleted, returns ConflictException. Tags are not
        /// compared, and a repeated create leaves the policy's tags unchanged.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Continuum.Model.CreateSupplyChainPolicyResponse).
        /// Specifying the name of a property of type Amazon.Continuum.Model.CreateSupplyChainPolicyResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Policy_Name), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CONTSupplyChainPolicy (CreateSupplyChainPolicy)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Continuum.Model.CreateSupplyChainPolicyResponse, NewCONTSupplyChainPolicyCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Policy_Description = this.Policy_Description;
            context.Policy_Name = this.Policy_Name;
            #if MODULAR
            if (this.Policy_Name == null && ParameterWasBound(nameof(this.Policy_Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Policy_Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Policy_Rule != null)
            {
                context.Policy_Rule = new List<Amazon.Continuum.Model.Rule>(this.Policy_Rule);
            }
            #if MODULAR
            if (this.Policy_Rule == null && ParameterWasBound(nameof(this.Policy_Rule)))
            {
                WriteWarning("You are passing $null as a value for parameter Policy_Rule which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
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
            var request = new Amazon.Continuum.Model.CreateSupplyChainPolicyRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate Policy
            var requestPolicyIsNull = true;
            request.Policy = new Amazon.Continuum.Model.SupplyChainPolicy();
            System.String requestPolicy_policy_Description = null;
            if (cmdletContext.Policy_Description != null)
            {
                requestPolicy_policy_Description = cmdletContext.Policy_Description;
            }
            if (requestPolicy_policy_Description != null)
            {
                request.Policy.Description = requestPolicy_policy_Description;
                requestPolicyIsNull = false;
            }
            System.String requestPolicy_policy_Name = null;
            if (cmdletContext.Policy_Name != null)
            {
                requestPolicy_policy_Name = cmdletContext.Policy_Name;
            }
            if (requestPolicy_policy_Name != null)
            {
                request.Policy.Name = requestPolicy_policy_Name;
                requestPolicyIsNull = false;
            }
            List<Amazon.Continuum.Model.Rule> requestPolicy_policy_Rule = null;
            if (cmdletContext.Policy_Rule != null)
            {
                requestPolicy_policy_Rule = cmdletContext.Policy_Rule;
            }
            if (requestPolicy_policy_Rule != null)
            {
                request.Policy.Rules = requestPolicy_policy_Rule;
                requestPolicyIsNull = false;
            }
             // determine if request.Policy should be set to null
            if (requestPolicyIsNull)
            {
                request.Policy = null;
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
        
        private Amazon.Continuum.Model.CreateSupplyChainPolicyResponse CallAWSServiceOperation(IAmazonContinuum client, Amazon.Continuum.Model.CreateSupplyChainPolicyRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Continuum", "CreateSupplyChainPolicy");
            try
            {
                return client.CreateSupplyChainPolicyAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Policy_Description { get; set; }
            public System.String Policy_Name { get; set; }
            public List<Amazon.Continuum.Model.Rule> Policy_Rule { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.Continuum.Model.CreateSupplyChainPolicyResponse, NewCONTSupplyChainPolicyCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
