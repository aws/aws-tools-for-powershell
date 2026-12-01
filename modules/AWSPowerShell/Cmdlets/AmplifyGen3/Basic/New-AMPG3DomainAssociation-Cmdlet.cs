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
    /// Creates a domain association that connects a custom domain to a Gen 3 app.
    /// </summary>
    [Cmdlet("New", "AMPG3DomainAssociation", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 CreateDomainAssociation API operation.", Operation = new[] {"CreateDomainAssociation"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse))]
    [AWSCmdletOutput("Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse",
        "This cmdlet returns an Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse object containing multiple properties."
    )]
    public partial class NewAMPG3DomainAssociationCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Routing_Alias_AliasArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the alias.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Routing_Alias_AliasArn { get; set; }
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
        
        #region Parameter DnsManagementType
        /// <summary>
        /// <para>
        /// <para>How DNS records for the domain are managed.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AmplifyGen3.DnsManagementType")]
        public Amazon.AmplifyGen3.DnsManagementType DnsManagementType { get; set; }
        #endregion
        
        #region Parameter DomainName
        /// <summary>
        /// <para>
        /// <para>The fully qualified domain name.</para>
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
        
        #region Parameter Routing_Redirect_StatusCode
        /// <summary>
        /// <para>
        /// <para>The HTTP status code to return for the redirect.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AmplifyGen3.RedirectStatusCode")]
        public Amazon.AmplifyGen3.RedirectStatusCode Routing_Redirect_StatusCode { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to apply to the resource.</para><para />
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
        
        #region Parameter Routing_Redirect_TargetUrl
        /// <summary>
        /// <para>
        /// <para>The URL to redirect requests to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Routing_Redirect_TargetUrl { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse will result in that property being returned.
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
                nameof(this.DomainName)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AMPG3DomainAssociation (CreateDomainAssociation)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse, NewAMPG3DomainAssociationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AppName = this.AppName;
            #if MODULAR
            if (this.AppName == null && ParameterWasBound(nameof(this.AppName)))
            {
                WriteWarning("You are passing $null as a value for parameter AppName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DnsManagementType = this.DnsManagementType;
            #if MODULAR
            if (this.DnsManagementType == null && ParameterWasBound(nameof(this.DnsManagementType)))
            {
                WriteWarning("You are passing $null as a value for parameter DnsManagementType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DomainName = this.DomainName;
            #if MODULAR
            if (this.DomainName == null && ParameterWasBound(nameof(this.DomainName)))
            {
                WriteWarning("You are passing $null as a value for parameter DomainName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Routing_Alias_AliasArn = this.Routing_Alias_AliasArn;
            context.Routing_Redirect_StatusCode = this.Routing_Redirect_StatusCode;
            context.Routing_Redirect_TargetUrl = this.Routing_Redirect_TargetUrl;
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
            var request = new Amazon.AmplifyGen3.Model.CreateDomainAssociationRequest();
            
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            if (cmdletContext.DnsManagementType != null)
            {
                request.DnsManagementType = cmdletContext.DnsManagementType;
            }
            if (cmdletContext.DomainName != null)
            {
                request.DomainName = cmdletContext.DomainName;
            }
            
             // populate Routing
            var requestRoutingIsNull = true;
            request.Routing = new Amazon.AmplifyGen3.Model.Routing();
            Amazon.AmplifyGen3.Model.AliasRouting requestRouting_routing_Alias = null;
            
             // populate Alias
            var requestRouting_routing_AliasIsNull = true;
            requestRouting_routing_Alias = new Amazon.AmplifyGen3.Model.AliasRouting();
            System.String requestRouting_routing_Alias_routing_Alias_AliasArn = null;
            if (cmdletContext.Routing_Alias_AliasArn != null)
            {
                requestRouting_routing_Alias_routing_Alias_AliasArn = cmdletContext.Routing_Alias_AliasArn;
            }
            if (requestRouting_routing_Alias_routing_Alias_AliasArn != null)
            {
                requestRouting_routing_Alias.AliasArn = requestRouting_routing_Alias_routing_Alias_AliasArn;
                requestRouting_routing_AliasIsNull = false;
            }
             // determine if requestRouting_routing_Alias should be set to null
            if (requestRouting_routing_AliasIsNull)
            {
                requestRouting_routing_Alias = null;
            }
            if (requestRouting_routing_Alias != null)
            {
                request.Routing.Alias = requestRouting_routing_Alias;
                requestRoutingIsNull = false;
            }
            Amazon.AmplifyGen3.Model.RedirectRouting requestRouting_routing_Redirect = null;
            
             // populate Redirect
            var requestRouting_routing_RedirectIsNull = true;
            requestRouting_routing_Redirect = new Amazon.AmplifyGen3.Model.RedirectRouting();
            Amazon.AmplifyGen3.RedirectStatusCode requestRouting_routing_Redirect_routing_Redirect_StatusCode = null;
            if (cmdletContext.Routing_Redirect_StatusCode != null)
            {
                requestRouting_routing_Redirect_routing_Redirect_StatusCode = cmdletContext.Routing_Redirect_StatusCode;
            }
            if (requestRouting_routing_Redirect_routing_Redirect_StatusCode != null)
            {
                requestRouting_routing_Redirect.StatusCode = requestRouting_routing_Redirect_routing_Redirect_StatusCode;
                requestRouting_routing_RedirectIsNull = false;
            }
            System.String requestRouting_routing_Redirect_routing_Redirect_TargetUrl = null;
            if (cmdletContext.Routing_Redirect_TargetUrl != null)
            {
                requestRouting_routing_Redirect_routing_Redirect_TargetUrl = cmdletContext.Routing_Redirect_TargetUrl;
            }
            if (requestRouting_routing_Redirect_routing_Redirect_TargetUrl != null)
            {
                requestRouting_routing_Redirect.TargetUrl = requestRouting_routing_Redirect_routing_Redirect_TargetUrl;
                requestRouting_routing_RedirectIsNull = false;
            }
             // determine if requestRouting_routing_Redirect should be set to null
            if (requestRouting_routing_RedirectIsNull)
            {
                requestRouting_routing_Redirect = null;
            }
            if (requestRouting_routing_Redirect != null)
            {
                request.Routing.Redirect = requestRouting_routing_Redirect;
                requestRoutingIsNull = false;
            }
             // determine if request.Routing should be set to null
            if (requestRoutingIsNull)
            {
                request.Routing = null;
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
        
        private Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.CreateDomainAssociationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "CreateDomainAssociation");
            try
            {
                return client.CreateDomainAssociationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.AmplifyGen3.DnsManagementType DnsManagementType { get; set; }
            public System.String DomainName { get; set; }
            public System.String Routing_Alias_AliasArn { get; set; }
            public Amazon.AmplifyGen3.RedirectStatusCode Routing_Redirect_StatusCode { get; set; }
            public System.String Routing_Redirect_TargetUrl { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.CreateDomainAssociationResponse, NewAMPG3DomainAssociationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
