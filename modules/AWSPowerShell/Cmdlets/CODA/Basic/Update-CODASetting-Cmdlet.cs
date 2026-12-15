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
using Amazon.CODA;
using Amazon.CODA.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CODA
{
    /// <summary>
    /// Replaces the session context mapping of your service provider account. The operation
    /// replaces the entire mapping.
    /// </summary>
    [Cmdlet("Update", "CODASetting", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CODA.Model.SettingsDetail")]
    [AWSCmdlet("Calls the AWS IAM CODA UpdateSettings API operation.", Operation = new[] {"UpdateSettings"}, SelectReturnType = typeof(Amazon.CODA.Model.UpdateSettingsResponse))]
    [AWSCmdletOutput("Amazon.CODA.Model.SettingsDetail or Amazon.CODA.Model.UpdateSettingsResponse",
        "This cmdlet returns an Amazon.CODA.Model.SettingsDetail object.",
        "The service call response (type Amazon.CODA.Model.UpdateSettingsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateCODASettingCmdlet : AmazonCODAClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter SessionContextMapping_Operator
        /// <summary>
        /// <para>
        /// <para>The value expression for the operator, which sets <c>aws:CodaOperator</c>.</para>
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
        public System.String SessionContextMapping_Operator { get; set; }
        #endregion
        
        #region Parameter SessionContextMapping_OperatorDepartment
        /// <summary>
        /// <para>
        /// <para>The value expression for the operator department, which sets <c>aws:CodaOperatorDepartment</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SessionContextMapping_OperatorDepartment { get; set; }
        #endregion
        
        #region Parameter SessionContextMapping_OperatorEntity
        /// <summary>
        /// <para>
        /// <para>The value expression for the operator entity, which sets <c>aws:CodaOperatorEntity</c>.</para>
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
        public System.String SessionContextMapping_OperatorEntity { get; set; }
        #endregion
        
        #region Parameter SessionContextMapping_OperatorTeam
        /// <summary>
        /// <para>
        /// <para>The value expression for the operator team, which sets <c>aws:CodaOperatorTeam</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SessionContextMapping_OperatorTeam { get; set; }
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
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Settings'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CODA.Model.UpdateSettingsResponse).
        /// Specifying the name of a property of type Amazon.CODA.Model.UpdateSettingsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Settings";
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-CODASetting (UpdateSettings)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CODA.Model.UpdateSettingsResponse, UpdateCODASettingCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ClientToken = this.ClientToken;
            context.SessionContextMapping_Operator = this.SessionContextMapping_Operator;
            #if MODULAR
            if (this.SessionContextMapping_Operator == null && ParameterWasBound(nameof(this.SessionContextMapping_Operator)))
            {
                WriteWarning("You are passing $null as a value for parameter SessionContextMapping_Operator which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SessionContextMapping_OperatorDepartment = this.SessionContextMapping_OperatorDepartment;
            context.SessionContextMapping_OperatorEntity = this.SessionContextMapping_OperatorEntity;
            #if MODULAR
            if (this.SessionContextMapping_OperatorEntity == null && ParameterWasBound(nameof(this.SessionContextMapping_OperatorEntity)))
            {
                WriteWarning("You are passing $null as a value for parameter SessionContextMapping_OperatorEntity which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.SessionContextMapping_OperatorTeam = this.SessionContextMapping_OperatorTeam;
            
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
            var request = new Amazon.CODA.Model.UpdateSettingsRequest();
            
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate SessionContextMapping
            var requestSessionContextMappingIsNull = true;
            request.SessionContextMapping = new Amazon.CODA.Model.SessionContextMapping();
            System.String requestSessionContextMapping_sessionContextMapping_Operator = null;
            if (cmdletContext.SessionContextMapping_Operator != null)
            {
                requestSessionContextMapping_sessionContextMapping_Operator = cmdletContext.SessionContextMapping_Operator;
            }
            if (requestSessionContextMapping_sessionContextMapping_Operator != null)
            {
                request.SessionContextMapping.Operator = requestSessionContextMapping_sessionContextMapping_Operator;
                requestSessionContextMappingIsNull = false;
            }
            System.String requestSessionContextMapping_sessionContextMapping_OperatorDepartment = null;
            if (cmdletContext.SessionContextMapping_OperatorDepartment != null)
            {
                requestSessionContextMapping_sessionContextMapping_OperatorDepartment = cmdletContext.SessionContextMapping_OperatorDepartment;
            }
            if (requestSessionContextMapping_sessionContextMapping_OperatorDepartment != null)
            {
                request.SessionContextMapping.OperatorDepartment = requestSessionContextMapping_sessionContextMapping_OperatorDepartment;
                requestSessionContextMappingIsNull = false;
            }
            System.String requestSessionContextMapping_sessionContextMapping_OperatorEntity = null;
            if (cmdletContext.SessionContextMapping_OperatorEntity != null)
            {
                requestSessionContextMapping_sessionContextMapping_OperatorEntity = cmdletContext.SessionContextMapping_OperatorEntity;
            }
            if (requestSessionContextMapping_sessionContextMapping_OperatorEntity != null)
            {
                request.SessionContextMapping.OperatorEntity = requestSessionContextMapping_sessionContextMapping_OperatorEntity;
                requestSessionContextMappingIsNull = false;
            }
            System.String requestSessionContextMapping_sessionContextMapping_OperatorTeam = null;
            if (cmdletContext.SessionContextMapping_OperatorTeam != null)
            {
                requestSessionContextMapping_sessionContextMapping_OperatorTeam = cmdletContext.SessionContextMapping_OperatorTeam;
            }
            if (requestSessionContextMapping_sessionContextMapping_OperatorTeam != null)
            {
                request.SessionContextMapping.OperatorTeam = requestSessionContextMapping_sessionContextMapping_OperatorTeam;
                requestSessionContextMappingIsNull = false;
            }
             // determine if request.SessionContextMapping should be set to null
            if (requestSessionContextMappingIsNull)
            {
                request.SessionContextMapping = null;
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
        
        private Amazon.CODA.Model.UpdateSettingsResponse CallAWSServiceOperation(IAmazonCODA client, Amazon.CODA.Model.UpdateSettingsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS IAM CODA", "UpdateSettings");
            try
            {
                return client.UpdateSettingsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String SessionContextMapping_Operator { get; set; }
            public System.String SessionContextMapping_OperatorDepartment { get; set; }
            public System.String SessionContextMapping_OperatorEntity { get; set; }
            public System.String SessionContextMapping_OperatorTeam { get; set; }
            public System.Func<Amazon.CODA.Model.UpdateSettingsResponse, UpdateCODASettingCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Settings;
        }
        
    }
}
