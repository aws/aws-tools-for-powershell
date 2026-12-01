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
    /// Creates a new governance environment with the specified name and service role. If
    /// you provide <c>identityStore</c>, AWS Assurance creates an IAM Identity Center managed
    /// application for the environment.
    /// </summary>
    [Cmdlet("New", "ASUREnvironment", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Assurance CreateEnvironment API operation.", Operation = new[] {"CreateEnvironment"}, SelectReturnType = typeof(Amazon.Assurance.Model.CreateEnvironmentResponse))]
    [AWSCmdletOutput("System.String or Amazon.Assurance.Model.CreateEnvironmentResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.Assurance.Model.CreateEnvironmentResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewASUREnvironmentCmdlet : AmazonAssuranceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the environment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter DomainPrefix
        /// <summary>
        /// <para>
        /// <para>The optional custom domain prefix for the environment portal URL. The prefix must
        /// be unique within the AWS Region. If you don't specify a prefix, AWS Assurance uses
        /// the environment ID. You can't change the prefix after you create the environment.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DomainPrefix { get; set; }
        #endregion
        
        #region Parameter EnvironmentName
        /// <summary>
        /// <para>
        /// <para>The name of the environment.</para>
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
        public System.String EnvironmentName { get; set; }
        #endregion
        
        #region Parameter EnvironmentScope
        /// <summary>
        /// <para>
        /// <para>The set of AWS accounts that the new environment evaluates. If you omit the scope,
        /// AWS Assurance uses <c>SINGLE_ACCOUNT</c>. Valid values:</para><ul><li><para><c>ORGANIZATION</c> – Evaluates the member accounts in your organization in AWS Organizations.
        /// Call this operation from the management account or a delegated administrator account,
        /// with trusted access for AWS Assurance turned on.</para></li><li><para><c>SINGLE_ACCOUNT</c> – Evaluates only the account where you create the environment.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Assurance.EnvironmentScope")]
        public Amazon.Assurance.EnvironmentScope EnvironmentScope { get; set; }
        #endregion
        
        #region Parameter IdentityStore_IdentityCenterRole
        /// <summary>
        /// <para>
        /// <para>The IAM role assumed through Trusted Identity Propagation to issue temporary credentials
        /// for IAM Identity Center users. Trust policy must allow the AWS Assurance service principal
        /// to sts:AssumeRole and sts:SetContext.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityStore_IdentityCenterRole { get; set; }
        #endregion
        
        #region Parameter IdentityStore_InstanceArn
        /// <summary>
        /// <para>
        /// <para>The ARN of your IAM Identity Center instance.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String IdentityStore_InstanceArn { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The ARN of an optional AWS KMS key that encrypts evidence. The AWS Assurance service
        /// role must have <c>kms:Decrypt</c> and <c>kms:GenerateDataKey</c> permissions on this
        /// key.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter OperatorRole
        /// <summary>
        /// <para>
        /// <para>The AWS Identity and Access Management (IAM) role that AWS Assurance assumes to issue
        /// temporary credentials to operators who use your application. You must specify this
        /// role to support operator sessions. The role's trust policy must allow the AWS Assurance
        /// service principal to call <c>sts:AssumeRole</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OperatorRole { get; set; }
        #endregion
        
        #region Parameter OrganizationalUnitId
        /// <summary>
        /// <para>
        /// <para>The organizational units to scope the organization environment's evaluation to. Only
        /// valid when the environment scope is ORGANIZATION. When omitted, the entire organization
        /// is in scope. Must contain at least one OU when provided. Accounts in nested OUs under
        /// a listed OU are included.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("OrganizationalUnitIds")]
        public System.String[] OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter Regions
        /// <summary>
        /// <para>
        /// <para>The AWS Regions to evaluate across. When empty or omitted, the environment evaluates
        /// all generally available Regions in the partition. Applies to all accounts in scope.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Regions { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags attached to the resource, as key-value pairs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.Assurance.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'EnvironmentArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Assurance.Model.CreateEnvironmentResponse).
        /// Specifying the name of a property of type Amazon.Assurance.Model.CreateEnvironmentResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "EnvironmentArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.EnvironmentName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-ASUREnvironment (CreateEnvironment)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Assurance.Model.CreateEnvironmentResponse, NewASUREnvironmentCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Description = this.Description;
            context.DomainPrefix = this.DomainPrefix;
            context.EnvironmentName = this.EnvironmentName;
            #if MODULAR
            if (this.EnvironmentName == null && ParameterWasBound(nameof(this.EnvironmentName)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.EnvironmentScope = this.EnvironmentScope;
            context.IdentityStore_IdentityCenterRole = this.IdentityStore_IdentityCenterRole;
            context.IdentityStore_InstanceArn = this.IdentityStore_InstanceArn;
            context.KmsKeyArn = this.KmsKeyArn;
            context.OperatorRole = this.OperatorRole;
            if (this.OrganizationalUnitId != null)
            {
                context.OrganizationalUnitId = new List<System.String>(this.OrganizationalUnitId);
            }
            if (this.Regions != null)
            {
                context.Regions = new List<System.String>(this.Regions);
            }
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.Assurance.Model.Tag>(this.Tag);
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
            var request = new Amazon.Assurance.Model.CreateEnvironmentRequest();
            
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.DomainPrefix != null)
            {
                request.DomainPrefix = cmdletContext.DomainPrefix;
            }
            if (cmdletContext.EnvironmentName != null)
            {
                request.EnvironmentName = cmdletContext.EnvironmentName;
            }
            if (cmdletContext.EnvironmentScope != null)
            {
                request.EnvironmentScope = cmdletContext.EnvironmentScope;
            }
            
             // populate IdentityStore
            var requestIdentityStoreIsNull = true;
            request.IdentityStore = new Amazon.Assurance.Model.IdentityStoreConfig();
            System.String requestIdentityStore_identityStore_IdentityCenterRole = null;
            if (cmdletContext.IdentityStore_IdentityCenterRole != null)
            {
                requestIdentityStore_identityStore_IdentityCenterRole = cmdletContext.IdentityStore_IdentityCenterRole;
            }
            if (requestIdentityStore_identityStore_IdentityCenterRole != null)
            {
                request.IdentityStore.IdentityCenterRole = requestIdentityStore_identityStore_IdentityCenterRole;
                requestIdentityStoreIsNull = false;
            }
            System.String requestIdentityStore_identityStore_InstanceArn = null;
            if (cmdletContext.IdentityStore_InstanceArn != null)
            {
                requestIdentityStore_identityStore_InstanceArn = cmdletContext.IdentityStore_InstanceArn;
            }
            if (requestIdentityStore_identityStore_InstanceArn != null)
            {
                request.IdentityStore.InstanceArn = requestIdentityStore_identityStore_InstanceArn;
                requestIdentityStoreIsNull = false;
            }
             // determine if request.IdentityStore should be set to null
            if (requestIdentityStoreIsNull)
            {
                request.IdentityStore = null;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.OperatorRole != null)
            {
                request.OperatorRole = cmdletContext.OperatorRole;
            }
            if (cmdletContext.OrganizationalUnitId != null)
            {
                request.OrganizationalUnitIds = cmdletContext.OrganizationalUnitId;
            }
            if (cmdletContext.Regions != null)
            {
                request.Regions = cmdletContext.Regions;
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
        
        private Amazon.Assurance.Model.CreateEnvironmentResponse CallAWSServiceOperation(IAmazonAssurance client, Amazon.Assurance.Model.CreateEnvironmentRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Assurance", "CreateEnvironment");
            try
            {
                return client.CreateEnvironmentAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.String DomainPrefix { get; set; }
            public System.String EnvironmentName { get; set; }
            public Amazon.Assurance.EnvironmentScope EnvironmentScope { get; set; }
            public System.String IdentityStore_IdentityCenterRole { get; set; }
            public System.String IdentityStore_InstanceArn { get; set; }
            public System.String KmsKeyArn { get; set; }
            public System.String OperatorRole { get; set; }
            public List<System.String> OrganizationalUnitId { get; set; }
            public List<System.String> Regions { get; set; }
            public List<Amazon.Assurance.Model.Tag> Tag { get; set; }
            public System.Func<Amazon.Assurance.Model.CreateEnvironmentResponse, NewASUREnvironmentCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.EnvironmentArn;
        }
        
    }
}
