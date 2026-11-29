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
using Amazon.CloudExtensions;
using Amazon.CloudExtensions.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CEXT
{
    /// <summary>
    /// Creates a profile entry that binds an extension to a profile. The extension must exist
    /// and the profile must not already have an entry for that extension.
    /// </summary>
    [Cmdlet("New", "CEXTProfileEntry", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudExtensions.Model.CreateProfileEntryResponse")]
    [AWSCmdlet("Calls the AWS Cloud Extensions CreateProfileEntry API operation.", Operation = new[] {"CreateProfileEntry"}, SelectReturnType = typeof(Amazon.CloudExtensions.Model.CreateProfileEntryResponse))]
    [AWSCmdletOutput("Amazon.CloudExtensions.Model.CreateProfileEntryResponse",
        "This cmdlet returns an Amazon.CloudExtensions.Model.CreateProfileEntryResponse object containing multiple properties."
    )]
    public partial class NewCEXTProfileEntryCmdlet : AmazonCloudExtensionsClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Approve
        /// <summary>
        /// <para>
        /// A list of capability paths to approve. Each path
        /// must correspond to a capability instance declared by the extension.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Approve { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// A description of the entry's purpose.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter ExecutionRole
        /// <summary>
        /// <para>
        /// The IAM role an extension assumes when calling
        /// AWS services. The role must be assumable by the Cloud Extensions Runtime's principal.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExecutionRole { get; set; }
        #endregion
        
        #region Parameter ExtensionIdentifier
        /// <summary>
        /// <para>
        /// The id of the extension to bind, such
        /// as aws:secretsmanager.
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
        public System.String ExtensionIdentifier { get; set; }
        #endregion
        
        #region Parameter Interface
        /// <summary>
        /// <para>
        /// Per-interface options, keyed by the id of an
        /// interface the extension declares.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Interfaces")]
        public System.Collections.Hashtable Interface { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// The entry's name, unique within the profile. Defaults
        /// to the name in the extension's id.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter ProfileIdentifier
        /// <summary>
        /// <para>
        /// The identifier (id or name) of the profile
        /// to bind the extension to.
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
        public System.String ProfileIdentifier { get; set; }
        #endregion
        
        #region Parameter Setting
        /// <summary>
        /// <para>
        /// The setting values to use for this extension,
        /// as free-form JSON. Keys are the extension's setting ids and the values are validated
        /// against the extension's settings definitions. A setting that is omitted or null takes
        /// its default, if it has one. A null inside an array is rejected.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Settings")]
        public System.Management.Automation.PSObject Setting { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// Tags to assign to the profile entry.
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
        
        #region Parameter VersionPolicy_UpdateStrategy
        /// <summary>
        /// <para>
        /// The update strategy to use when a new extension
        /// version is available.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudExtensions.UpdateStrategy")]
        public Amazon.CloudExtensions.UpdateStrategy VersionPolicy_UpdateStrategy { get; set; }
        #endregion
        
        #region Parameter VersionPolicy_VersionSelector
        /// <summary>
        /// <para>
        /// An optional version selector that constrains
        /// which versions are eligible. If the strategy is AUTOMATIC, this allows limiting updates
        /// to patches within a minor version. When MANUAL, the value must correspond to a specific
        /// Extension version
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VersionPolicy_VersionSelector { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// The service has not provided documentation for this parameter; please refer to the service's API reference documentation for the latest available information.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudExtensions.Model.CreateProfileEntryResponse).
        /// Specifying the name of a property of type Amazon.CloudExtensions.Model.CreateProfileEntryResponse will result in that property being returned.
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
                nameof(this.ExtensionIdentifier),
                nameof(this.ProfileIdentifier)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-CEXTProfileEntry (CreateProfileEntry)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudExtensions.Model.CreateProfileEntryResponse, NewCEXTProfileEntryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Approve != null)
            {
                context.Approve = new List<System.String>(this.Approve);
            }
            context.ClientToken = this.ClientToken;
            context.Description = this.Description;
            context.ExecutionRole = this.ExecutionRole;
            context.ExtensionIdentifier = this.ExtensionIdentifier;
            #if MODULAR
            if (this.ExtensionIdentifier == null && ParameterWasBound(nameof(this.ExtensionIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter ExtensionIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Interface != null)
            {
                context.Interface = new Dictionary<System.String, Amazon.CloudExtensions.Model.InterfaceOptions>(StringComparer.Ordinal);
                foreach (var hashKey in this.Interface.Keys)
                {
                    context.Interface.Add((String)hashKey, (Amazon.CloudExtensions.Model.InterfaceOptions)(this.Interface[hashKey]));
                }
            }
            context.Name = this.Name;
            context.ProfileIdentifier = this.ProfileIdentifier;
            #if MODULAR
            if (this.ProfileIdentifier == null && ParameterWasBound(nameof(this.ProfileIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter ProfileIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Setting = this.Setting;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.VersionPolicy_UpdateStrategy = this.VersionPolicy_UpdateStrategy;
            context.VersionPolicy_VersionSelector = this.VersionPolicy_VersionSelector;
            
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
            var request = new Amazon.CloudExtensions.Model.CreateProfileEntryRequest();
            
            if (cmdletContext.Approve != null)
            {
                request.Approve = cmdletContext.Approve;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.ExecutionRole != null)
            {
                request.ExecutionRole = cmdletContext.ExecutionRole;
            }
            if (cmdletContext.ExtensionIdentifier != null)
            {
                request.ExtensionIdentifier = cmdletContext.ExtensionIdentifier;
            }
            if (cmdletContext.Interface != null)
            {
                request.Interfaces = cmdletContext.Interface;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.ProfileIdentifier != null)
            {
                request.ProfileIdentifier = cmdletContext.ProfileIdentifier;
            }
            if (cmdletContext.Setting != null)
            {
                request.Settings = Amazon.PowerShell.Common.DocumentHelper.ToDocument(cmdletContext.Setting);
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate VersionPolicy
            var requestVersionPolicyIsNull = true;
            request.VersionPolicy = new Amazon.CloudExtensions.Model.VersionPolicy();
            Amazon.CloudExtensions.UpdateStrategy requestVersionPolicy_versionPolicy_UpdateStrategy = null;
            if (cmdletContext.VersionPolicy_UpdateStrategy != null)
            {
                requestVersionPolicy_versionPolicy_UpdateStrategy = cmdletContext.VersionPolicy_UpdateStrategy;
            }
            if (requestVersionPolicy_versionPolicy_UpdateStrategy != null)
            {
                request.VersionPolicy.UpdateStrategy = requestVersionPolicy_versionPolicy_UpdateStrategy;
                requestVersionPolicyIsNull = false;
            }
            System.String requestVersionPolicy_versionPolicy_VersionSelector = null;
            if (cmdletContext.VersionPolicy_VersionSelector != null)
            {
                requestVersionPolicy_versionPolicy_VersionSelector = cmdletContext.VersionPolicy_VersionSelector;
            }
            if (requestVersionPolicy_versionPolicy_VersionSelector != null)
            {
                request.VersionPolicy.VersionSelector = requestVersionPolicy_versionPolicy_VersionSelector;
                requestVersionPolicyIsNull = false;
            }
             // determine if request.VersionPolicy should be set to null
            if (requestVersionPolicyIsNull)
            {
                request.VersionPolicy = null;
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
        
        private Amazon.CloudExtensions.Model.CreateProfileEntryResponse CallAWSServiceOperation(IAmazonCloudExtensions client, Amazon.CloudExtensions.Model.CreateProfileEntryRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Cloud Extensions", "CreateProfileEntry");
            try
            {
                return client.CreateProfileEntryAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> Approve { get; set; }
            public System.String ClientToken { get; set; }
            public System.String Description { get; set; }
            public System.String ExecutionRole { get; set; }
            public System.String ExtensionIdentifier { get; set; }
            public Dictionary<System.String, Amazon.CloudExtensions.Model.InterfaceOptions> Interface { get; set; }
            public System.String Name { get; set; }
            public System.String ProfileIdentifier { get; set; }
            public System.Management.Automation.PSObject Setting { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public Amazon.CloudExtensions.UpdateStrategy VersionPolicy_UpdateStrategy { get; set; }
            public System.String VersionPolicy_VersionSelector { get; set; }
            public System.Func<Amazon.CloudExtensions.Model.CreateProfileEntryResponse, NewCEXTProfileEntryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
