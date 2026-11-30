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
    /// Returns intents for a profile. Predictive Intent analyzes the recent web clickstream
    /// activity of the profile to generate the requested intents. The profile is identified
    /// using a search key, which consists of a <c>KeyName</c> and a <c>KeyValues</c> list.
    /// 
    ///  
    /// <para>
    /// The search key must match exactly one profile. If no profile matches the search key,
    /// the operation returns a <c>ResourceNotFoundException</c>. If more than one profile
    /// matches the search key, the operation returns a <c>BadRequestException</c>.
    /// </para><para>
    /// The operation supports partial success. Intents that can't be generated, for example
    /// because the intent type isn't enabled in the intent definition or the profile doesn't
    /// have enough recent activity, are returned in <c>Errors</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Get", "CPFIntentForProfileBatch")]
    [OutputType("Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse")]
    [AWSCmdlet("Calls the Amazon Connect Customer Profiles BatchGetIntentForProfile API operation.", Operation = new[] {"BatchGetIntentForProfile"}, SelectReturnType = typeof(Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse))]
    [AWSCmdletOutput("Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse",
        "This cmdlet returns an Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse object containing multiple properties."
    )]
    public partial class GetCPFIntentForProfileBatchCmdlet : AmazonCustomerProfilesClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DomainName
        /// <summary>
        /// <para>
        /// <para>The unique name of the Customer Profiles domain.</para>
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
        
        #region Parameter IntentDomain
        /// <summary>
        /// <para>
        /// <para>The intent domain of the intent definition. The only supported value is <c>DEFAULT</c>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CustomerProfiles.IntentDomain")]
        public Amazon.CustomerProfiles.IntentDomain IntentDomain { get; set; }
        #endregion
        
        #region Parameter Intent
        /// <summary>
        /// <para>
        /// <para>A list of intent types to generate. Intent types that aren't enabled in the intent
        /// definition are returned in <c>Errors</c> with the <c>INTENT_NOT_ENABLED</c> error
        /// code.</para><para />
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
        [Alias("Intents")]
        public System.String[] Intent { get; set; }
        #endregion
        
        #region Parameter KeyName
        /// <summary>
        /// <para>
        /// <para>A searchable identifier of a customer profile. You can use a predefined key, such
        /// as <c>_profileId</c>, <c>_phone</c>, or <c>_email</c>, or a custom-defined key. For
        /// more information, see <a href="https://docs.aws.amazon.com/connect/latest/adminguide/mapping-key-definitions.html#object-type-mapping-default-search-keys">Key
        /// definitions in Customer Profiles object type mappings</a>.</para>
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
        public System.String KeyName { get; set; }
        #endregion
        
        #region Parameter KeyValue
        /// <summary>
        /// <para>
        /// <para>A list of key values. Provide one value for each field of the search key.</para><para />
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
        [Alias("KeyValues")]
        public System.String[] KeyValue { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse).
        /// Specifying the name of a property of type Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse will result in that property being returned.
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
                context.Select = CreateSelectDelegate<Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse, GetCPFIntentForProfileBatchCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DomainName = this.DomainName;
            #if MODULAR
            if (this.DomainName == null && ParameterWasBound(nameof(this.DomainName)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.IntentDomain = this.IntentDomain;
            #if MODULAR
            if (this.IntentDomain == null && ParameterWasBound(nameof(this.IntentDomain)))
            {
                WriteWarning("You are passing $null as a value for parameter IntentDomain which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Intent != null)
            {
                context.Intent = new List<System.String>(this.Intent);
            }
            #if MODULAR
            if (this.Intent == null && ParameterWasBound(nameof(this.Intent)))
            {
                WriteWarning("You are passing $null as a value for parameter Intent which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.KeyName = this.KeyName;
            #if MODULAR
            if (this.KeyName == null && ParameterWasBound(nameof(this.KeyName)))
            {
                WriteWarning("You are passing $null as a value for parameter KeyName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.KeyValue != null)
            {
                context.KeyValue = new List<System.String>(this.KeyValue);
            }
            #if MODULAR
            if (this.KeyValue == null && ParameterWasBound(nameof(this.KeyValue)))
            {
                WriteWarning("You are passing $null as a value for parameter KeyValue which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CustomerProfiles.Model.BatchGetIntentForProfileRequest();
            
            if (cmdletContext.DomainName != null)
            {
                request.DomainName = cmdletContext.DomainName;
            }
            if (cmdletContext.IntentDomain != null)
            {
                request.IntentDomain = cmdletContext.IntentDomain;
            }
            if (cmdletContext.Intent != null)
            {
                request.Intents = cmdletContext.Intent;
            }
            if (cmdletContext.KeyName != null)
            {
                request.KeyName = cmdletContext.KeyName;
            }
            if (cmdletContext.KeyValue != null)
            {
                request.KeyValues = cmdletContext.KeyValue;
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
        
        private Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse CallAWSServiceOperation(IAmazonCustomerProfiles client, Amazon.CustomerProfiles.Model.BatchGetIntentForProfileRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Connect Customer Profiles", "BatchGetIntentForProfile");
            try
            {
                return client.BatchGetIntentForProfileAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DomainName { get; set; }
            public Amazon.CustomerProfiles.IntentDomain IntentDomain { get; set; }
            public List<System.String> Intent { get; set; }
            public System.String KeyName { get; set; }
            public List<System.String> KeyValue { get; set; }
            public System.Func<Amazon.CustomerProfiles.Model.BatchGetIntentForProfileResponse, GetCPFIntentForProfileBatchCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
