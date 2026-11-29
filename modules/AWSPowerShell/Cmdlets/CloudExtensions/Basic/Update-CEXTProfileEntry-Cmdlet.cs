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
    /// Updates a profile entry's configuration. Only provided fields are changed; omitted
    /// fields remain unchanged.
    /// </summary>
    [Cmdlet("Update", "CEXTProfileEntry", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudExtensions.Model.UpdateProfileEntryResponse")]
    [AWSCmdlet("Calls the AWS Cloud Extensions UpdateProfileEntry API operation.", Operation = new[] {"UpdateProfileEntry"}, SelectReturnType = typeof(Amazon.CloudExtensions.Model.UpdateProfileEntryResponse))]
    [AWSCmdletOutput("Amazon.CloudExtensions.Model.UpdateProfileEntryResponse",
        "This cmdlet returns an Amazon.CloudExtensions.Model.UpdateProfileEntryResponse object containing multiple properties."
    )]
    public partial class UpdateCEXTProfileEntryCmdlet : AmazonCloudExtensionsClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Approve
        /// <summary>
        /// <para>
        /// The complete list of capability paths to approve,
        /// replacing the entry's current approvals. A capability left out of the list is no longer
        /// approved. Omit approve to keep the current approvals.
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
        /// A new description of the entry's purpose.
        /// An empty string removes the description.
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
        /// An empty string removes the entry's role, so the profile's default applies.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExecutionRole { get; set; }
        #endregion
        
        #region Parameter Identifier
        /// <summary>
        /// <para>
        /// The identifier of the profile entry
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
        public System.String Identifier { get; set; }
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
        /// A new name for the entry, unique within the profile.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter ProfileIdentifier
        /// <summary>
        /// <para>
        /// The identifier of the owning profile.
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
        /// Changes to the entry's setting values, applied
        /// as a JSON merge patch (RFC 7396). An omitted setting is unchanged, null removes a
        /// setting so it takes its default if it has one, an object merges into a group's stored
        /// values, and any other value replaces the stored one. An array replaces the whole stored
        /// array, and a null inside an array is rejected. Keys are the extension's setting ids
        /// and the merged values are validated against the extension's settings definitions.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Settings")]
        public System.Management.Automation.PSObject Setting { get; set; }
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
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudExtensions.Model.UpdateProfileEntryResponse).
        /// Specifying the name of a property of type Amazon.CloudExtensions.Model.UpdateProfileEntryResponse will result in that property being returned.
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
                nameof(this.Identifier),
                nameof(this.ProfileIdentifier)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-CEXTProfileEntry (UpdateProfileEntry)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudExtensions.Model.UpdateProfileEntryResponse, UpdateCEXTProfileEntryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Approve != null)
            {
                context.Approve = new List<System.String>(this.Approve);
            }
            context.Description = this.Description;
            context.ExecutionRole = this.ExecutionRole;
            context.Identifier = this.Identifier;
            #if MODULAR
            if (this.Identifier == null && ParameterWasBound(nameof(this.Identifier)))
            {
                WriteWarning("You are passing $null as a value for parameter Identifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CloudExtensions.Model.UpdateProfileEntryRequest();
            
            if (cmdletContext.Approve != null)
            {
                request.Approve = cmdletContext.Approve;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.ExecutionRole != null)
            {
                request.ExecutionRole = cmdletContext.ExecutionRole;
            }
            if (cmdletContext.Identifier != null)
            {
                request.Identifier = cmdletContext.Identifier;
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
        
        private Amazon.CloudExtensions.Model.UpdateProfileEntryResponse CallAWSServiceOperation(IAmazonCloudExtensions client, Amazon.CloudExtensions.Model.UpdateProfileEntryRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Cloud Extensions", "UpdateProfileEntry");
            try
            {
                return client.UpdateProfileEntryAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String Description { get; set; }
            public System.String ExecutionRole { get; set; }
            public System.String Identifier { get; set; }
            public Dictionary<System.String, Amazon.CloudExtensions.Model.InterfaceOptions> Interface { get; set; }
            public System.String Name { get; set; }
            public System.String ProfileIdentifier { get; set; }
            public System.Management.Automation.PSObject Setting { get; set; }
            public Amazon.CloudExtensions.UpdateStrategy VersionPolicy_UpdateStrategy { get; set; }
            public System.String VersionPolicy_VersionSelector { get; set; }
            public System.Func<Amazon.CloudExtensions.Model.UpdateProfileEntryResponse, UpdateCEXTProfileEntryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
