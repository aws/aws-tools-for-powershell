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
using Amazon.KiroAdmin;
using Amazon.KiroAdmin.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.KIROA
{
    /// <summary>
    /// Updates the name, description, code reference configuration, or encryption key of
    /// a Kiro profile. The update is asynchronous: the profile status is `UPDATING` until
    /// the update finishes, and then `ACTIVE`.
    /// </summary>
    [Cmdlet("Update", "KIROAProfile", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Kiro Admin UpdateProfile API operation.", Operation = new[] {"UpdateProfile"}, SelectReturnType = typeof(Amazon.KiroAdmin.Model.UpdateProfileResponse))]
    [AWSCmdletOutput("System.String or Amazon.KiroAdmin.Model.UpdateProfileResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.KiroAdmin.Model.UpdateProfileResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateKIROAProfileCmdlet : AmazonKiroAdminClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// The new description of the profile. If you
        /// don't specify a description, the profile keeps its current description.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of a customer
        /// managed AWS KMS key that Kiro uses to encrypt the profile's data. Specify a key ARN,
        /// not a key ID, alias name, or alias ARN. If you don't specify a key, Kiro uses an AWS
        /// owned key, even if the profile currently uses a customer managed key. To keep using
        /// a customer managed key, specify its ARN in every UpdateProfile request.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter ProfileArn
        /// <summary>
        /// <para>
        /// The Amazon Resource Name (ARN) of the profile
        /// to update.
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
        public System.String ProfileArn { get; set; }
        #endregion
        
        #region Parameter Profile
        /// <summary>
        /// <para>
        /// The new name of the profile. If you don't
        /// specify a name, the profile keeps its current name.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Profile { get; set; }
        #endregion
        
        #region Parameter ReferenceTrackerConfiguration_RecommendationsWithReference
        /// <summary>
        /// <para>
        /// Whether Kiro returns code
        /// suggestions that match public code and include a reference to it. - `ALLOW` - Return
        /// these suggestions, with their references. - `BLOCK` - Don't return these suggestions.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ReferenceTrackerConfiguration_RecommendationsWithReferences")]
        [AWSConstantClassSource("Amazon.KiroAdmin.RecommendationsWithReferencesPreference")]
        public Amazon.KiroAdmin.RecommendationsWithReferencesPreference ReferenceTrackerConfiguration_RecommendationsWithReference { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'ProfileArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.KiroAdmin.Model.UpdateProfileResponse).
        /// Specifying the name of a property of type Amazon.KiroAdmin.Model.UpdateProfileResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "ProfileArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ProfileArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-KIROAProfile (UpdateProfile)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.KiroAdmin.Model.UpdateProfileResponse, UpdateKIROAProfileCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Description = this.Description;
            context.KmsKeyArn = this.KmsKeyArn;
            context.ProfileArn = this.ProfileArn;
            #if MODULAR
            if (this.ProfileArn == null && ParameterWasBound(nameof(this.ProfileArn)))
            {
                WriteWarning("You are passing $null as a value for parameter ProfileArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.Profile = this.Profile;
            context.ReferenceTrackerConfiguration_RecommendationsWithReference = this.ReferenceTrackerConfiguration_RecommendationsWithReference;
            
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
            var request = new Amazon.KiroAdmin.Model.UpdateProfileRequest();
            
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.ProfileArn != null)
            {
                request.ProfileArn = cmdletContext.ProfileArn;
            }
            if (cmdletContext.Profile != null)
            {
                request.ProfileName = cmdletContext.Profile;
            }
            
             // populate ReferenceTrackerConfiguration
            var requestReferenceTrackerConfigurationIsNull = true;
            request.ReferenceTrackerConfiguration = new Amazon.KiroAdmin.Model.ReferenceTrackerConfiguration();
            Amazon.KiroAdmin.RecommendationsWithReferencesPreference requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference = null;
            if (cmdletContext.ReferenceTrackerConfiguration_RecommendationsWithReference != null)
            {
                requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference = cmdletContext.ReferenceTrackerConfiguration_RecommendationsWithReference;
            }
            if (requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference != null)
            {
                request.ReferenceTrackerConfiguration.RecommendationsWithReferences = requestReferenceTrackerConfiguration_referenceTrackerConfiguration_RecommendationsWithReference;
                requestReferenceTrackerConfigurationIsNull = false;
            }
             // determine if request.ReferenceTrackerConfiguration should be set to null
            if (requestReferenceTrackerConfigurationIsNull)
            {
                request.ReferenceTrackerConfiguration = null;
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
        
        private Amazon.KiroAdmin.Model.UpdateProfileResponse CallAWSServiceOperation(IAmazonKiroAdmin client, Amazon.KiroAdmin.Model.UpdateProfileRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Kiro Admin", "UpdateProfile");
            try
            {
                return client.UpdateProfileAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String KmsKeyArn { get; set; }
            public System.String ProfileArn { get; set; }
            public System.String Profile { get; set; }
            public Amazon.KiroAdmin.RecommendationsWithReferencesPreference ReferenceTrackerConfiguration_RecommendationsWithReference { get; set; }
            public System.Func<Amazon.KiroAdmin.Model.UpdateProfileResponse, UpdateKIROAProfileCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.ProfileArn;
        }
        
    }
}
