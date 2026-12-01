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
using Amazon.DLM;
using Amazon.DLM.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.DLM
{
    /// <summary>
    /// Gets summary information about all or the specified data lifecycle policies.
    /// 
    ///  
    /// <para>
    /// To get complete information about a policy, use <a href="https://docs.aws.amazon.com/dlm/latest/APIReference/API_GetLifecyclePolicy.html">GetLifecyclePolicy</a>.
    /// </para>
    /// </summary>
    [Cmdlet("Get", "DLMLifecyclePolicySummary")]
    [OutputType("Amazon.DLM.Model.LifecyclePolicySummary")]
    [AWSCmdlet("Calls the Amazon Data Lifecycle Manager GetLifecyclePolicies API operation.", Operation = new[] {"GetLifecyclePolicies"}, SelectReturnType = typeof(Amazon.DLM.Model.GetLifecyclePoliciesResponse))]
    [AWSCmdletOutput("Amazon.DLM.Model.LifecyclePolicySummary or Amazon.DLM.Model.GetLifecyclePoliciesResponse",
        "This cmdlet returns a collection of Amazon.DLM.Model.LifecyclePolicySummary objects.",
        "The service call response (type Amazon.DLM.Model.GetLifecyclePoliciesResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetDLMLifecyclePolicySummaryCmdlet : AmazonDLMClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DefaultPolicyType
        /// <summary>
        /// <para>
        /// <para><b>[Default policies only]</b> Specifies the type of default policy to get. Specify
        /// one of the following:</para><ul><li><para><c>VOLUME</c> - To get only the default policy for EBS snapshots</para></li><li><para><c>INSTANCE</c> - To get only the default policy for EBS-backed AMIs</para></li><li><para><c>ALL</c> - To get all default policies</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DLM.DefaultPoliciesTypeValues")]
        public Amazon.DLM.DefaultPoliciesTypeValues DefaultPolicyType { get; set; }
        #endregion
        
        #region Parameter PolicyClass
        /// <summary>
        /// <para>
        /// <para>Specifies the class of policies to get. A policy's class defines its overall behavior,
        /// including target selection, cadence, and retention. Currently, the only supported
        /// value is:</para><ul><li><para><c>MULTI_AVAILABILITY_ZONE_POLICY</c> - To get only the MultiAvailabilityZone policy.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DLM.PolicyClassValues")]
        public Amazon.DLM.PolicyClassValues PolicyClass { get; set; }
        #endregion
        
        #region Parameter PolicyId
        /// <summary>
        /// <para>
        /// <para>The identifiers of the data lifecycle policies.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("PolicyIds")]
        public System.String[] PolicyId { get; set; }
        #endregion
        
        #region Parameter ResourceType
        /// <summary>
        /// <para>
        /// <para>The resource type.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ResourceTypes")]
        public System.String[] ResourceType { get; set; }
        #endregion
        
        #region Parameter State
        /// <summary>
        /// <para>
        /// <para>The activation state.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.DLM.GettablePolicyStateValues")]
        public Amazon.DLM.GettablePolicyStateValues State { get; set; }
        #endregion
        
        #region Parameter TagsToAdd
        /// <summary>
        /// <para>
        /// <para>The tags to add to objects created by the policy.</para><para>Tags are strings in the format <c>key=value</c>.</para><para>These user-defined tags are added in addition to the Amazon Web Services-added lifecycle
        /// tags.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] TagsToAdd { get; set; }
        #endregion
        
        #region Parameter TargetTag
        /// <summary>
        /// <para>
        /// <para>The target tag for a policy.</para><para>Tags are strings in the format <c>key=value</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetTags")]
        public System.String[] TargetTag { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Policies'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.DLM.Model.GetLifecyclePoliciesResponse).
        /// Specifying the name of a property of type Amazon.DLM.Model.GetLifecyclePoliciesResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Policies";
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
                context.Select = CreateSelectDelegate<Amazon.DLM.Model.GetLifecyclePoliciesResponse, GetDLMLifecyclePolicySummaryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DefaultPolicyType = this.DefaultPolicyType;
            context.PolicyClass = this.PolicyClass;
            if (this.PolicyId != null)
            {
                context.PolicyId = new List<System.String>(this.PolicyId);
            }
            if (this.ResourceType != null)
            {
                context.ResourceType = new List<System.String>(this.ResourceType);
            }
            context.State = this.State;
            if (this.TagsToAdd != null)
            {
                context.TagsToAdd = new List<System.String>(this.TagsToAdd);
            }
            if (this.TargetTag != null)
            {
                context.TargetTag = new List<System.String>(this.TargetTag);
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
            var request = new Amazon.DLM.Model.GetLifecyclePoliciesRequest();
            
            if (cmdletContext.DefaultPolicyType != null)
            {
                request.DefaultPolicyType = cmdletContext.DefaultPolicyType;
            }
            if (cmdletContext.PolicyClass != null)
            {
                request.PolicyClass = cmdletContext.PolicyClass;
            }
            if (cmdletContext.PolicyId != null)
            {
                request.PolicyIds = cmdletContext.PolicyId;
            }
            if (cmdletContext.ResourceType != null)
            {
                request.ResourceTypes = cmdletContext.ResourceType;
            }
            if (cmdletContext.State != null)
            {
                request.State = cmdletContext.State;
            }
            if (cmdletContext.TagsToAdd != null)
            {
                request.TagsToAdd = cmdletContext.TagsToAdd;
            }
            if (cmdletContext.TargetTag != null)
            {
                request.TargetTags = cmdletContext.TargetTag;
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
        
        private Amazon.DLM.Model.GetLifecyclePoliciesResponse CallAWSServiceOperation(IAmazonDLM client, Amazon.DLM.Model.GetLifecyclePoliciesRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Data Lifecycle Manager", "GetLifecyclePolicies");
            try
            {
                return client.GetLifecyclePoliciesAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.DLM.DefaultPoliciesTypeValues DefaultPolicyType { get; set; }
            public Amazon.DLM.PolicyClassValues PolicyClass { get; set; }
            public List<System.String> PolicyId { get; set; }
            public List<System.String> ResourceType { get; set; }
            public Amazon.DLM.GettablePolicyStateValues State { get; set; }
            public List<System.String> TagsToAdd { get; set; }
            public List<System.String> TargetTag { get; set; }
            public System.Func<Amazon.DLM.Model.GetLifecyclePoliciesResponse, GetDLMLifecyclePolicySummaryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Policies;
        }
        
    }
}
