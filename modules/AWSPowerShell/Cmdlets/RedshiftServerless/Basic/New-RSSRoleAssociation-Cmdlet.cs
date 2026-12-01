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
using Amazon.RedshiftServerless;
using Amazon.RedshiftServerless.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RSS
{
    /// <summary>
    /// Associates an IAM principal with an Amazon Redshift system-defined role on Amazon
    /// Redshift Serverless with express configuration. When the principal connects to the
    /// regional endpoint, its database user gets the associated system-defined role for monitoring,
    /// operational, or administrative tasks. A role association doesn't give access to your
    /// data. You must also have separate permissions to obtain credentials and connect to
    /// the regional endpoint. To associate multiple principals or role types, submit a separate
    /// request for each association. You can associate up to 10 principals with each role
    /// type.
    /// </summary>
    [Cmdlet("New", "RSSRoleAssociation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse")]
    [AWSCmdlet("Calls the Redshift Serverless CreateRoleAssociation API operation.", Operation = new[] {"CreateRoleAssociation"}, SelectReturnType = typeof(Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse))]
    [AWSCmdletOutput("Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse",
        "This cmdlet returns an Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse object containing multiple properties."
    )]
    public partial class NewRSSRoleAssociationCmdlet : AmazonRedshiftServerlessClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Principal_Iam_Arn
        /// <summary>
        /// <para>
        /// <para>The ARN of the IAM role or IAM user. The principal must be in the same account as
        /// the caller.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Principal_Iam_Arn { get; set; }
        #endregion
        
        #region Parameter RoleType
        /// <summary>
        /// <para>
        /// <para>The case-sensitive system-defined role to associate the principal with. Valid values
        /// are <c>sys:superuser</c>, <c>sys:operator</c>, <c>sys:dba</c>, <c>sys:secadmin</c>,
        /// and <c>sys:monitor</c>. On the express configuration, <c>sys:operator</c>, <c>sys:dba</c>,
        /// and <c>sys:superuser</c> give the same permissions.</para>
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
        public System.String RoleType { get; set; }
        #endregion
        
        #region Parameter TargetArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the default endpoint. Only <c>express-default</c>
        /// is supported, and it must be in the same Amazon Web Services account as the caller.
        /// The ARN format is <c>arn:aws-partition:redshift-serverless:region:account-id:workgroup/express/express-default</c>,
        /// for example <c>arn:aws:redshift-serverless:us-east-1:111122223333:workgroup/express/express-default</c>.</para>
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
        public System.String TargetArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse).
        /// Specifying the name of a property of type Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TargetArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-RSSRoleAssociation (CreateRoleAssociation)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse, NewRSSRoleAssociationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Principal_Iam_Arn = this.Principal_Iam_Arn;
            context.RoleType = this.RoleType;
            #if MODULAR
            if (this.RoleType == null && ParameterWasBound(nameof(this.RoleType)))
            {
                WriteWarning("You are passing $null as a value for parameter RoleType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.TargetArn = this.TargetArn;
            #if MODULAR
            if (this.TargetArn == null && ParameterWasBound(nameof(this.TargetArn)))
            {
                WriteWarning("You are passing $null as a value for parameter TargetArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.RedshiftServerless.Model.CreateRoleAssociationRequest();
            
            
             // populate Principal
            var requestPrincipalIsNull = true;
            request.Principal = new Amazon.RedshiftServerless.Model.PrincipalInput();
            Amazon.RedshiftServerless.Model.IamPrincipalInput requestPrincipal_principal_Iam = null;
            
             // populate Iam
            var requestPrincipal_principal_IamIsNull = true;
            requestPrincipal_principal_Iam = new Amazon.RedshiftServerless.Model.IamPrincipalInput();
            System.String requestPrincipal_principal_Iam_principal_Iam_Arn = null;
            if (cmdletContext.Principal_Iam_Arn != null)
            {
                requestPrincipal_principal_Iam_principal_Iam_Arn = cmdletContext.Principal_Iam_Arn;
            }
            if (requestPrincipal_principal_Iam_principal_Iam_Arn != null)
            {
                requestPrincipal_principal_Iam.Arn = requestPrincipal_principal_Iam_principal_Iam_Arn;
                requestPrincipal_principal_IamIsNull = false;
            }
             // determine if requestPrincipal_principal_Iam should be set to null
            if (requestPrincipal_principal_IamIsNull)
            {
                requestPrincipal_principal_Iam = null;
            }
            if (requestPrincipal_principal_Iam != null)
            {
                request.Principal.Iam = requestPrincipal_principal_Iam;
                requestPrincipalIsNull = false;
            }
             // determine if request.Principal should be set to null
            if (requestPrincipalIsNull)
            {
                request.Principal = null;
            }
            if (cmdletContext.RoleType != null)
            {
                request.RoleType = cmdletContext.RoleType;
            }
            if (cmdletContext.TargetArn != null)
            {
                request.TargetArn = cmdletContext.TargetArn;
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
        
        private Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse CallAWSServiceOperation(IAmazonRedshiftServerless client, Amazon.RedshiftServerless.Model.CreateRoleAssociationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Redshift Serverless", "CreateRoleAssociation");
            try
            {
                return client.CreateRoleAssociationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Principal_Iam_Arn { get; set; }
            public System.String RoleType { get; set; }
            public System.String TargetArn { get; set; }
            public System.Func<Amazon.RedshiftServerless.Model.CreateRoleAssociationResponse, NewRSSRoleAssociationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
