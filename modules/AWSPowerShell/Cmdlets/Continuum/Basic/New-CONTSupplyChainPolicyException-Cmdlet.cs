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
    /// Creates a policy exception that suppresses specific rules of one policy, customer-managed
    /// or service-managed, for packages that match a package identity, until the exception
    /// expires. An exception never produces an allow decision on its own.
    /// </summary>
    [Cmdlet("New", "CONTSupplyChainPolicyException", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse")]
    [AWSCmdlet("Calls the AWS Continuum CreateSupplyChainPolicyException API operation.", Operation = new[] {"CreateSupplyChainPolicyException"}, SelectReturnType = typeof(Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse))]
    [AWSCmdletOutput("Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse",
        "This cmdlet returns an Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse object containing multiple properties."
    )]
    public partial class NewCONTSupplyChainPolicyExceptionCmdlet : AmazonContinuumClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Exception_Package_Ecosystem
        /// <summary>
        /// <para>
        /// <para>The package ecosystem, such as <c>npm</c> or <c>pypi</c>.</para>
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
        public System.String Exception_Package_Ecosystem { get; set; }
        #endregion
        
        #region Parameter Exception_ExpiresAt
        /// <summary>
        /// <para>
        /// <para>Must be in the future and no later than 365 days after the exception was originally
        /// created.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.DateTime? Exception_ExpiresAt { get; set; }
        #endregion
        
        #region Parameter Exception_Justification
        /// <summary>
        /// <para>
        /// <para>Why the exception is needed.</para>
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
        public System.String Exception_Justification { get; set; }
        #endregion
        
        #region Parameter Exception_Name
        /// <summary>
        /// <para>
        /// <para>Customer-chosen display name.</para>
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
        public System.String Exception_Name { get; set; }
        #endregion
        
        #region Parameter Exception_Package_Name
        /// <summary>
        /// <para>
        /// <para>The package name, as used in its ecosystem.</para>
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
        public System.String Exception_Package_Name { get; set; }
        #endregion
        
        #region Parameter Exception_PolicyArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the policy that the exception applies to, either a customer-managed or
        /// a service-managed policy in the same account and Region.</para>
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
        public System.String Exception_PolicyArn { get; set; }
        #endregion
        
        #region Parameter Exception_RuleId
        /// <summary>
        /// <para>
        /// <para>The IDs of the rules in that policy to suppress.</para><para />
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
        [Alias("Exception_RuleIds")]
        public System.String[] Exception_RuleId { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to add to the policy exception when it's created.</para><para />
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
        
        #region Parameter Exception_Package_Version
        /// <summary>
        /// <para>
        /// <para>Exact version. Mutually exclusive with versionRange, validated server-side.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Exception_Package_Version { get; set; }
        #endregion
        
        #region Parameter Exception_Package_VersionRange
        /// <summary>
        /// <para>
        /// <para>A version range as one or more comparisons separated by commas, such as <c>&gt;=1.0,
        /// &lt;2.0</c>. Each comparison is <c>=</c>, <c>&gt;</c>, <c>&gt;=</c>, <c>&lt;</c>,
        /// or <c>&lt;=</c> followed by a version in the ecosystem's own format. Ecosystem shorthands
        /// such as <c>^1.0</c> or <c>~=1.2</c> aren't accepted. Mutually exclusive with version.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Exception_Package_VersionRange { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>Idempotency token. Generated SDKs fill it automatically. Within one hour, the same
        /// token with the same exception returns the exception it created. The same token with
        /// a different exception, or after that exception was deleted, returns ConflictException.
        /// Tags are not compared, and a repeated create leaves the exception's tags unchanged.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse).
        /// Specifying the name of a property of type Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CONTSupplyChainPolicyException (CreateSupplyChainPolicyException)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse, NewCONTSupplyChainPolicyExceptionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.Exception_ExpiresAt = this.Exception_ExpiresAt;
            #if MODULAR
            if (this.Exception_ExpiresAt == null && ParameterWasBound(nameof(this.Exception_ExpiresAt)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_ExpiresAt which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Exception_Justification = this.Exception_Justification;
            #if MODULAR
            if (this.Exception_Justification == null && ParameterWasBound(nameof(this.Exception_Justification)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_Justification which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Exception_Name = this.Exception_Name;
            #if MODULAR
            if (this.Exception_Name == null && ParameterWasBound(nameof(this.Exception_Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Exception_Package_Ecosystem = this.Exception_Package_Ecosystem;
            #if MODULAR
            if (this.Exception_Package_Ecosystem == null && ParameterWasBound(nameof(this.Exception_Package_Ecosystem)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_Package_Ecosystem which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Exception_Package_Name = this.Exception_Package_Name;
            #if MODULAR
            if (this.Exception_Package_Name == null && ParameterWasBound(nameof(this.Exception_Package_Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_Package_Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Exception_Package_Version = this.Exception_Package_Version;
            context.Exception_Package_VersionRange = this.Exception_Package_VersionRange;
            context.Exception_PolicyArn = this.Exception_PolicyArn;
            #if MODULAR
            if (this.Exception_PolicyArn == null && ParameterWasBound(nameof(this.Exception_PolicyArn)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_PolicyArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Exception_RuleId != null)
            {
                context.Exception_RuleId = new List<System.String>(this.Exception_RuleId);
            }
            #if MODULAR
            if (this.Exception_RuleId == null && ParameterWasBound(nameof(this.Exception_RuleId)))
            {
                WriteWarning("You are passing $null as a value for parameter Exception_RuleId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate Exception
            var requestExceptionIsNull = true;
            request.Exception = new Amazon.Continuum.Model.SupplyChainPolicyException();
            System.DateTime? requestException_exception_ExpiresAt = null;
            if (cmdletContext.Exception_ExpiresAt != null)
            {
                requestException_exception_ExpiresAt = cmdletContext.Exception_ExpiresAt.Value;
            }
            if (requestException_exception_ExpiresAt != null)
            {
                request.Exception.ExpiresAt = requestException_exception_ExpiresAt.Value;
                requestExceptionIsNull = false;
            }
            System.String requestException_exception_Justification = null;
            if (cmdletContext.Exception_Justification != null)
            {
                requestException_exception_Justification = cmdletContext.Exception_Justification;
            }
            if (requestException_exception_Justification != null)
            {
                request.Exception.Justification = requestException_exception_Justification;
                requestExceptionIsNull = false;
            }
            System.String requestException_exception_Name = null;
            if (cmdletContext.Exception_Name != null)
            {
                requestException_exception_Name = cmdletContext.Exception_Name;
            }
            if (requestException_exception_Name != null)
            {
                request.Exception.Name = requestException_exception_Name;
                requestExceptionIsNull = false;
            }
            System.String requestException_exception_PolicyArn = null;
            if (cmdletContext.Exception_PolicyArn != null)
            {
                requestException_exception_PolicyArn = cmdletContext.Exception_PolicyArn;
            }
            if (requestException_exception_PolicyArn != null)
            {
                request.Exception.PolicyArn = requestException_exception_PolicyArn;
                requestExceptionIsNull = false;
            }
            List<System.String> requestException_exception_RuleId = null;
            if (cmdletContext.Exception_RuleId != null)
            {
                requestException_exception_RuleId = cmdletContext.Exception_RuleId;
            }
            if (requestException_exception_RuleId != null)
            {
                request.Exception.RuleIds = requestException_exception_RuleId;
                requestExceptionIsNull = false;
            }
            Amazon.Continuum.Model.PackageIdentity requestException_exception_Package = null;
            
             // populate Package
            var requestException_exception_PackageIsNull = true;
            requestException_exception_Package = new Amazon.Continuum.Model.PackageIdentity();
            System.String requestException_exception_Package_exception_Package_Ecosystem = null;
            if (cmdletContext.Exception_Package_Ecosystem != null)
            {
                requestException_exception_Package_exception_Package_Ecosystem = cmdletContext.Exception_Package_Ecosystem;
            }
            if (requestException_exception_Package_exception_Package_Ecosystem != null)
            {
                requestException_exception_Package.Ecosystem = requestException_exception_Package_exception_Package_Ecosystem;
                requestException_exception_PackageIsNull = false;
            }
            System.String requestException_exception_Package_exception_Package_Name = null;
            if (cmdletContext.Exception_Package_Name != null)
            {
                requestException_exception_Package_exception_Package_Name = cmdletContext.Exception_Package_Name;
            }
            if (requestException_exception_Package_exception_Package_Name != null)
            {
                requestException_exception_Package.Name = requestException_exception_Package_exception_Package_Name;
                requestException_exception_PackageIsNull = false;
            }
            System.String requestException_exception_Package_exception_Package_Version = null;
            if (cmdletContext.Exception_Package_Version != null)
            {
                requestException_exception_Package_exception_Package_Version = cmdletContext.Exception_Package_Version;
            }
            if (requestException_exception_Package_exception_Package_Version != null)
            {
                requestException_exception_Package.Version = requestException_exception_Package_exception_Package_Version;
                requestException_exception_PackageIsNull = false;
            }
            System.String requestException_exception_Package_exception_Package_VersionRange = null;
            if (cmdletContext.Exception_Package_VersionRange != null)
            {
                requestException_exception_Package_exception_Package_VersionRange = cmdletContext.Exception_Package_VersionRange;
            }
            if (requestException_exception_Package_exception_Package_VersionRange != null)
            {
                requestException_exception_Package.VersionRange = requestException_exception_Package_exception_Package_VersionRange;
                requestException_exception_PackageIsNull = false;
            }
             // determine if requestException_exception_Package should be set to null
            if (requestException_exception_PackageIsNull)
            {
                requestException_exception_Package = null;
            }
            if (requestException_exception_Package != null)
            {
                request.Exception.Package = requestException_exception_Package;
                requestExceptionIsNull = false;
            }
             // determine if request.Exception should be set to null
            if (requestExceptionIsNull)
            {
                request.Exception = null;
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
        
        private Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse CallAWSServiceOperation(IAmazonContinuum client, Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Continuum", "CreateSupplyChainPolicyException");
            try
            {
                return client.CreateSupplyChainPolicyExceptionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.DateTime? Exception_ExpiresAt { get; set; }
            public System.String Exception_Justification { get; set; }
            public System.String Exception_Name { get; set; }
            public System.String Exception_Package_Ecosystem { get; set; }
            public System.String Exception_Package_Name { get; set; }
            public System.String Exception_Package_Version { get; set; }
            public System.String Exception_Package_VersionRange { get; set; }
            public System.String Exception_PolicyArn { get; set; }
            public List<System.String> Exception_RuleId { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.Continuum.Model.CreateSupplyChainPolicyExceptionResponse, NewCONTSupplyChainPolicyExceptionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
