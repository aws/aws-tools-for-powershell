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
using Amazon.BackupExternal;
using Amazon.BackupExternal.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.BAKX
{
    /// <summary>
    /// Creates an appliance with the specified network configuration and returns its activation
    /// information.
    /// </summary>
    [Cmdlet("New", "BAKXAppliance", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BackupExternal.Model.CreateApplianceResponse")]
    [AWSCmdlet("Calls the AWS Backup External CreateAppliance API operation.", Operation = new[] {"CreateAppliance"}, SelectReturnType = typeof(Amazon.BackupExternal.Model.CreateApplianceResponse))]
    [AWSCmdletOutput("Amazon.BackupExternal.Model.CreateApplianceResponse",
        "This cmdlet returns an Amazon.BackupExternal.Model.CreateApplianceResponse object containing multiple properties."
    )]
    public partial class NewBAKXApplianceCmdlet : AmazonBackupExternalClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ApplianceIamRoleArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of
        /// the AWS Identity and Access Management (IAM) role used by the appliance.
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
        public System.String ApplianceIamRoleArn { get; set; }
        #endregion
        
        #region Parameter ApplianceName
        /// <summary>
        /// <para>
        /// The name of the appliance.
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
        public System.String ApplianceName { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_DnsServer
        /// <summary>
        /// <para>
        /// The Domain Name System (DNS) servers for the
        /// appliance.
        /// <para />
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
        [Alias("NetworkConfiguration_DnsServers")]
        public System.String[] NetworkConfiguration_DnsServer { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_DomainName
        /// <summary>
        /// <para>
        /// The domain name for the appliance.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NetworkConfiguration_DomainName { get; set; }
        #endregion
        
        #region Parameter EnvironmentType
        /// <summary>
        /// <para>
        /// The environment in which the appliance
        /// runs.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BackupExternal.ApplianceEnvironmentType")]
        public Amazon.BackupExternal.ApplianceEnvironmentType EnvironmentType { get; set; }
        #endregion
        
        #region Parameter NodeFaultTolerance
        /// <summary>
        /// <para>
        /// The number of node failures that the
        /// appliance can tolerate.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.Int32? NodeFaultTolerance { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_NtpServer
        /// <summary>
        /// <para>
        /// The Network Time Protocol (NTP) servers for
        /// the appliance.
        /// <para />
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
        [Alias("NetworkConfiguration_NtpServers")]
        public System.String[] NetworkConfiguration_NtpServer { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_SearchDomain
        /// <summary>
        /// <para>
        /// The domain search list for the appliance.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NetworkConfiguration_SearchDomains")]
        public System.String[] NetworkConfiguration_SearchDomain { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_SubnetGateway
        /// <summary>
        /// <para>
        /// The subnet gateway for the appliance.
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
        public System.String NetworkConfiguration_SubnetGateway { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_SubnetMask
        /// <summary>
        /// <para>
        /// The subnet mask for the appliance.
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
        public System.String NetworkConfiguration_SubnetMask { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// The tags to associate with the appliance.
        /// <para />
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
        /// A unique, case-sensitive identifier that you
        /// provide to ensure that the request is idempotent.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BackupExternal.Model.CreateApplianceResponse).
        /// Specifying the name of a property of type Amazon.BackupExternal.Model.CreateApplianceResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ApplianceName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-BAKXAppliance (CreateAppliance)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BackupExternal.Model.CreateApplianceResponse, NewBAKXApplianceCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ApplianceIamRoleArn = this.ApplianceIamRoleArn;
            #if MODULAR
            if (this.ApplianceIamRoleArn == null && ParameterWasBound(nameof(this.ApplianceIamRoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ApplianceIamRoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ApplianceName = this.ApplianceName;
            #if MODULAR
            if (this.ApplianceName == null && ParameterWasBound(nameof(this.ApplianceName)))
            {
                WriteWarning("You are passing $null as a value for parameter ApplianceName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ClientToken = this.ClientToken;
            context.EnvironmentType = this.EnvironmentType;
            #if MODULAR
            if (this.EnvironmentType == null && ParameterWasBound(nameof(this.EnvironmentType)))
            {
                WriteWarning("You are passing $null as a value for parameter EnvironmentType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.NetworkConfiguration_DnsServer != null)
            {
                context.NetworkConfiguration_DnsServer = new List<System.String>(this.NetworkConfiguration_DnsServer);
            }
            #if MODULAR
            if (this.NetworkConfiguration_DnsServer == null && ParameterWasBound(nameof(this.NetworkConfiguration_DnsServer)))
            {
                WriteWarning("You are passing $null as a value for parameter NetworkConfiguration_DnsServer which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.NetworkConfiguration_DomainName = this.NetworkConfiguration_DomainName;
            if (this.NetworkConfiguration_NtpServer != null)
            {
                context.NetworkConfiguration_NtpServer = new List<System.String>(this.NetworkConfiguration_NtpServer);
            }
            #if MODULAR
            if (this.NetworkConfiguration_NtpServer == null && ParameterWasBound(nameof(this.NetworkConfiguration_NtpServer)))
            {
                WriteWarning("You are passing $null as a value for parameter NetworkConfiguration_NtpServer which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.NetworkConfiguration_SearchDomain != null)
            {
                context.NetworkConfiguration_SearchDomain = new List<System.String>(this.NetworkConfiguration_SearchDomain);
            }
            context.NetworkConfiguration_SubnetGateway = this.NetworkConfiguration_SubnetGateway;
            #if MODULAR
            if (this.NetworkConfiguration_SubnetGateway == null && ParameterWasBound(nameof(this.NetworkConfiguration_SubnetGateway)))
            {
                WriteWarning("You are passing $null as a value for parameter NetworkConfiguration_SubnetGateway which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.NetworkConfiguration_SubnetMask = this.NetworkConfiguration_SubnetMask;
            #if MODULAR
            if (this.NetworkConfiguration_SubnetMask == null && ParameterWasBound(nameof(this.NetworkConfiguration_SubnetMask)))
            {
                WriteWarning("You are passing $null as a value for parameter NetworkConfiguration_SubnetMask which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.NodeFaultTolerance = this.NodeFaultTolerance;
            #if MODULAR
            if (this.NodeFaultTolerance == null && ParameterWasBound(nameof(this.NodeFaultTolerance)))
            {
                WriteWarning("You are passing $null as a value for parameter NodeFaultTolerance which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.BackupExternal.Model.CreateApplianceRequest();
            
            if (cmdletContext.ApplianceIamRoleArn != null)
            {
                request.ApplianceIamRoleArn = cmdletContext.ApplianceIamRoleArn;
            }
            if (cmdletContext.ApplianceName != null)
            {
                request.ApplianceName = cmdletContext.ApplianceName;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.EnvironmentType != null)
            {
                request.EnvironmentType = cmdletContext.EnvironmentType;
            }
            
             // populate NetworkConfiguration
            var requestNetworkConfigurationIsNull = true;
            request.NetworkConfiguration = new Amazon.BackupExternal.Model.ApplianceNetworkConfigurationForCreate();
            List<System.String> requestNetworkConfiguration_networkConfiguration_DnsServer = null;
            if (cmdletContext.NetworkConfiguration_DnsServer != null)
            {
                requestNetworkConfiguration_networkConfiguration_DnsServer = cmdletContext.NetworkConfiguration_DnsServer;
            }
            if (requestNetworkConfiguration_networkConfiguration_DnsServer != null)
            {
                request.NetworkConfiguration.DnsServers = requestNetworkConfiguration_networkConfiguration_DnsServer;
                requestNetworkConfigurationIsNull = false;
            }
            System.String requestNetworkConfiguration_networkConfiguration_DomainName = null;
            if (cmdletContext.NetworkConfiguration_DomainName != null)
            {
                requestNetworkConfiguration_networkConfiguration_DomainName = cmdletContext.NetworkConfiguration_DomainName;
            }
            if (requestNetworkConfiguration_networkConfiguration_DomainName != null)
            {
                request.NetworkConfiguration.DomainName = requestNetworkConfiguration_networkConfiguration_DomainName;
                requestNetworkConfigurationIsNull = false;
            }
            List<System.String> requestNetworkConfiguration_networkConfiguration_NtpServer = null;
            if (cmdletContext.NetworkConfiguration_NtpServer != null)
            {
                requestNetworkConfiguration_networkConfiguration_NtpServer = cmdletContext.NetworkConfiguration_NtpServer;
            }
            if (requestNetworkConfiguration_networkConfiguration_NtpServer != null)
            {
                request.NetworkConfiguration.NtpServers = requestNetworkConfiguration_networkConfiguration_NtpServer;
                requestNetworkConfigurationIsNull = false;
            }
            List<System.String> requestNetworkConfiguration_networkConfiguration_SearchDomain = null;
            if (cmdletContext.NetworkConfiguration_SearchDomain != null)
            {
                requestNetworkConfiguration_networkConfiguration_SearchDomain = cmdletContext.NetworkConfiguration_SearchDomain;
            }
            if (requestNetworkConfiguration_networkConfiguration_SearchDomain != null)
            {
                request.NetworkConfiguration.SearchDomains = requestNetworkConfiguration_networkConfiguration_SearchDomain;
                requestNetworkConfigurationIsNull = false;
            }
            System.String requestNetworkConfiguration_networkConfiguration_SubnetGateway = null;
            if (cmdletContext.NetworkConfiguration_SubnetGateway != null)
            {
                requestNetworkConfiguration_networkConfiguration_SubnetGateway = cmdletContext.NetworkConfiguration_SubnetGateway;
            }
            if (requestNetworkConfiguration_networkConfiguration_SubnetGateway != null)
            {
                request.NetworkConfiguration.SubnetGateway = requestNetworkConfiguration_networkConfiguration_SubnetGateway;
                requestNetworkConfigurationIsNull = false;
            }
            System.String requestNetworkConfiguration_networkConfiguration_SubnetMask = null;
            if (cmdletContext.NetworkConfiguration_SubnetMask != null)
            {
                requestNetworkConfiguration_networkConfiguration_SubnetMask = cmdletContext.NetworkConfiguration_SubnetMask;
            }
            if (requestNetworkConfiguration_networkConfiguration_SubnetMask != null)
            {
                request.NetworkConfiguration.SubnetMask = requestNetworkConfiguration_networkConfiguration_SubnetMask;
                requestNetworkConfigurationIsNull = false;
            }
             // determine if request.NetworkConfiguration should be set to null
            if (requestNetworkConfigurationIsNull)
            {
                request.NetworkConfiguration = null;
            }
            if (cmdletContext.NodeFaultTolerance != null)
            {
                request.NodeFaultTolerance = cmdletContext.NodeFaultTolerance.Value;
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
        
        private Amazon.BackupExternal.Model.CreateApplianceResponse CallAWSServiceOperation(IAmazonBackupExternal client, Amazon.BackupExternal.Model.CreateApplianceRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Backup External", "CreateAppliance");
            try
            {
                return client.CreateApplianceAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ApplianceIamRoleArn { get; set; }
            public System.String ApplianceName { get; set; }
            public System.String ClientToken { get; set; }
            public Amazon.BackupExternal.ApplianceEnvironmentType EnvironmentType { get; set; }
            public List<System.String> NetworkConfiguration_DnsServer { get; set; }
            public System.String NetworkConfiguration_DomainName { get; set; }
            public List<System.String> NetworkConfiguration_NtpServer { get; set; }
            public List<System.String> NetworkConfiguration_SearchDomain { get; set; }
            public System.String NetworkConfiguration_SubnetGateway { get; set; }
            public System.String NetworkConfiguration_SubnetMask { get; set; }
            public System.Int32? NodeFaultTolerance { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.BackupExternal.Model.CreateApplianceResponse, NewBAKXApplianceCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
