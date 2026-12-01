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
using Amazon.AmplifyGen3;
using Amazon.AmplifyGen3.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AMPG3
{
    /// <summary>
    /// Enables access control for an environment of a Gen 3 app so that only authorized users
    /// can access it.
    /// </summary>
    [Cmdlet("Enable", "AMPG3AccessControl", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AmplifyGen3.Model.EnableAccessControlResponse")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 EnableAccessControl API operation.", Operation = new[] {"EnableAccessControl"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.EnableAccessControlResponse))]
    [AWSCmdletOutput("Amazon.AmplifyGen3.Model.EnableAccessControlResponse",
        "This cmdlet returns an Amazon.AmplifyGen3.Model.EnableAccessControlResponse object containing multiple properties."
    )]
    public partial class EnableAMPG3AccessControlCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Rule_AnyAuthenticatedUser
        /// <summary>
        /// <para>
        /// <para>Admits any user who signs in successfully.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.AmplifyGen3.Model.Unit Rule_AnyAuthenticatedUser { get; set; }
        #endregion
        
        #region Parameter AppName
        /// <summary>
        /// <para>
        /// <para>The name of the app.</para>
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
        public System.String AppName { get; set; }
        #endregion
        
        #region Parameter EnvironmentName
        /// <summary>
        /// <para>
        /// <para>The name of the environment.</para>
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
        public System.String EnvironmentName { get; set; }
        #endregion
        
        #region Parameter Scope
        /// <summary>
        /// <para>
        /// <para>The scope that the access control configuration applies to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.AccessControlScope")]
        public Amazon.AmplifyGen3.AccessControlScope Scope { get; set; }
        #endregion
        
        #region Parameter Rule_UserClaim
        /// <summary>
        /// <para>
        /// <para>Admits users whose token claims match the specified conditions.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Rule_UserClaims")]
        public Amazon.AmplifyGen3.Model.AccessRuleCondition[] Rule_UserClaim { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.EnableAccessControlResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.EnableAccessControlResponse will result in that property being returned.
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
            
            var targetParameterNames = new string[]
            {
                nameof(this.AppName),
                nameof(this.EnvironmentName)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Enable-AMPG3AccessControl (EnableAccessControl)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.EnableAccessControlResponse, EnableAMPG3AccessControlCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.EnvironmentName = this.EnvironmentName;
            #if MODULAR
            if (this.EnvironmentName == null && ParameterWasBound(nameof(this.EnvironmentName)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Rule_AnyAuthenticatedUser = this.Rule_AnyAuthenticatedUser;
            if (this.Rule_UserClaim != null)
            {
                context.Rule_UserClaim = new List<Amazon.AmplifyGen3.Model.AccessRuleCondition>(this.Rule_UserClaim);
            }
            context.Scope = this.Scope;
            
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
            var request = new Amazon.AmplifyGen3.Model.EnableAccessControlRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.EnvironmentName != null)
            {
                request.EnvironmentName = cmdletContext.EnvironmentName;
            }
            
             // populate Rule
            var requestRuleIsNull = true;
            request.Rule = new Amazon.AmplifyGen3.Model.AccessControlRule();
            Amazon.AmplifyGen3.Model.Unit requestRule_rule_AnyAuthenticatedUser = null;
            if (cmdletContext.Rule_AnyAuthenticatedUser != null)
            {
                requestRule_rule_AnyAuthenticatedUser = cmdletContext.Rule_AnyAuthenticatedUser;
            }
            if (requestRule_rule_AnyAuthenticatedUser != null)
            {
                request.Rule.AnyAuthenticatedUser = requestRule_rule_AnyAuthenticatedUser;
                requestRuleIsNull = false;
            }
            List<Amazon.AmplifyGen3.Model.AccessRuleCondition> requestRule_rule_UserClaim = null;
            if (cmdletContext.Rule_UserClaim != null)
            {
                requestRule_rule_UserClaim = cmdletContext.Rule_UserClaim;
            }
            if (requestRule_rule_UserClaim != null)
            {
                request.Rule.UserClaims = requestRule_rule_UserClaim;
                requestRuleIsNull = false;
            }
             // determine if request.Rule should be set to null
            if (requestRuleIsNull)
            {
                request.Rule = null;
            }
            if (cmdletContext.Scope != null)
            {
                request.Scope = cmdletContext.Scope;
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
        
        private Amazon.AmplifyGen3.Model.EnableAccessControlResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.EnableAccessControlRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "EnableAccessControl");
            try
            {
                return client.EnableAccessControlAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AppName { get; set; }
            public System.String ClientToken { get; set; }
            public System.String EnvironmentName { get; set; }
            public Amazon.AmplifyGen3.Model.Unit Rule_AnyAuthenticatedUser { get; set; }
            public List<Amazon.AmplifyGen3.Model.AccessRuleCondition> Rule_UserClaim { get; set; }
            public Amazon.AmplifyGen3.AccessControlScope Scope { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.EnableAccessControlResponse, EnableAMPG3AccessControlCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
