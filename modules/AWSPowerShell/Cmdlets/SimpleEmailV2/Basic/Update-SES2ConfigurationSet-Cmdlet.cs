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
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SES2
{
    /// <summary>
    /// Updates an existing configuration set.
    /// 
    ///  
    /// <para>
    /// This operation performs a partial update. Only the attributes that you include in
    /// the request are updated; any omitted attribute is left unchanged.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "SES2ConfigurationSet", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Amazon Simple Email Service UpdateConfigurationSet API operation.", Operation = new[] {"UpdateConfigurationSet"}, SelectReturnType = typeof(Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse))]
    [AWSCmdletOutput("None or Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse) be returned by specifying '-Select *'."
    )]
    public partial class UpdateSES2ConfigurationSetCmdlet : AmazonSimpleEmailServiceV2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ConfigurationSetName
        /// <summary>
        /// <para>
        /// <para>The name of the configuration set to update.</para>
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
        public System.String ConfigurationSetName { get; set; }
        #endregion
        
        #region Parameter ContactListOptions_ListManagementOptions_ContactListName
        /// <summary>
        /// <para>
        /// <para>The name of the contact list.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ContactListOptions_ListManagementOptions_ContactListName { get; set; }
        #endregion
        
        #region Parameter TrackingOptions_CustomRedirectDomain
        /// <summary>
        /// <para>
        /// <para>The domain to use for tracking open and click events. This value is optional when
        /// you specify <c>MessageThreading</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TrackingOptions_CustomRedirectDomain { get; set; }
        #endregion
        
        #region Parameter MessageSecurityOptions_SigningScheme_DefaultScheme
        /// <summary>
        /// <para>
        /// <para>Use the default signing behavior. When you select this option, Amazon SES API v2 doesn't
        /// add an S/MIME signature to messages sent with the configuration set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.SimpleEmailV2.Model.DefaultSigningScheme MessageSecurityOptions_SigningScheme_DefaultScheme { get; set; }
        #endregion
        
        #region Parameter TrackingOptions_HttpsPolicy
        /// <summary>
        /// <para>
        /// <para>The https policy to use for tracking open and click events.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.HttpsPolicy")]
        public Amazon.SimpleEmailV2.HttpsPolicy TrackingOptions_HttpsPolicy { get; set; }
        #endregion
        
        #region Parameter ContactListOptions_NoContactListOption
        /// <summary>
        /// <para>
        /// <para>Specifies that Amazon SES applies no contact list or topic to emails that you send
        /// using the configuration set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ContactListOptions_NoContactListOptions")]
        public Amazon.SimpleEmailV2.Model.NoContactListOptions ContactListOptions_NoContactListOption { get; set; }
        #endregion
        
        #region Parameter TrackingOptions_MessageThreading_ReplyRuleSetArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Mail Manager rule set that processes the replies
        /// to your emails. The rule set must exist in your account, in the same Amazon Web Services
        /// Region and partition as the configuration set. For example, <c>arn:aws:ses:us-east-1:123456789012:mailmanager-rule-set/rs-wpdy6onuostm2jc5eluoqv61</c>.</para><para>You must specify this value when you create a configuration set that uses message
        /// threading.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TrackingOptions_MessageThreading_ReplyRuleSetArn { get; set; }
        #endregion
        
        #region Parameter TrackingOptions_MessageThreading_ReplyToDisplayName
        /// <summary>
        /// <para>
        /// Amazon.SimpleEmailV2.Model.MessageThreading.ReplyToDisplayName
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TrackingOptions_MessageThreading_ReplyToDisplayName { get; set; }
        #endregion
        
        #region Parameter TrackingOptions_MessageThreading_ReplyToLocalPartPrefix
        /// <summary>
        /// <para>
        /// <para>The prefix of the local part of the <c>Reply-To</c> address that Amazon SES API v2
        /// adds to your emails. Amazon SES API v2 adds a hyphen and a unique token after the
        /// prefix. For example, the prefix <c>support</c> results in a local part such as <c>support-kNq7z3xQ1FbTvY8m_cPqRs2LwXaHdEuJgVoTiZbK</c>.</para><para>The prefix can have a maximum of 16 characters. It can contain letters (A-Z, a-z),
        /// digits (0-9), hyphens (-), and underscores (_). It must start and end with a letter
        /// or a digit. An empty value, or no value, means that the local part has the token only.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TrackingOptions_MessageThreading_ReplyToLocalPartPrefix { get; set; }
        #endregion
        
        #region Parameter MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat
        /// <summary>
        /// <para>
        /// <para>The format of the S/MIME signature that Amazon SES API v2 applies to messages.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.SignatureFormat")]
        public Amazon.SimpleEmailV2.SignatureFormat MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat { get; set; }
        #endregion
        
        #region Parameter TrackingOptions_MessageThreading_Status
        /// <summary>
        /// <para>
        /// <para>Specifies whether message threading is enabled for the configuration set. If the value
        /// is <c>ENABLED</c>, Amazon SES API v2 applies message threading to the emails that
        /// you send using the configuration set. If the value is <c>DISABLED</c>, Amazon SES
        /// API v2 does not apply message threading, and removes any <c>X-SES-CONVERSATION-ID</c>
        /// header from your emails. You must specify this value when you create a configuration
        /// set that uses message threading.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.FeatureStatus")]
        public Amazon.SimpleEmailV2.FeatureStatus TrackingOptions_MessageThreading_Status { get; set; }
        #endregion
        
        #region Parameter ContactListOptions_ListManagementOptions_TopicName
        /// <summary>
        /// <para>
        /// <para>The name of the topic.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ContactListOptions_ListManagementOptions_TopicName { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.ConfigurationSetName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-SES2ConfigurationSet (UpdateConfigurationSet)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse, UpdateSES2ConfigurationSetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ConfigurationSetName = this.ConfigurationSetName;
            #if MODULAR
            if (this.ConfigurationSetName == null && ParameterWasBound(nameof(this.ConfigurationSetName)))
            {
                WriteWarning("You are passing $null as a value for parameter ConfigurationSetName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ContactListOptions_ListManagementOptions_ContactListName = this.ContactListOptions_ListManagementOptions_ContactListName;
            context.ContactListOptions_ListManagementOptions_TopicName = this.ContactListOptions_ListManagementOptions_TopicName;
            context.ContactListOptions_NoContactListOption = this.ContactListOptions_NoContactListOption;
            context.MessageSecurityOptions_SigningScheme_DefaultScheme = this.MessageSecurityOptions_SigningScheme_DefaultScheme;
            context.MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat = this.MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat;
            context.TrackingOptions_CustomRedirectDomain = this.TrackingOptions_CustomRedirectDomain;
            context.TrackingOptions_HttpsPolicy = this.TrackingOptions_HttpsPolicy;
            context.TrackingOptions_MessageThreading_ReplyRuleSetArn = this.TrackingOptions_MessageThreading_ReplyRuleSetArn;
            context.TrackingOptions_MessageThreading_ReplyToDisplayName = this.TrackingOptions_MessageThreading_ReplyToDisplayName;
            context.TrackingOptions_MessageThreading_ReplyToLocalPartPrefix = this.TrackingOptions_MessageThreading_ReplyToLocalPartPrefix;
            context.TrackingOptions_MessageThreading_Status = this.TrackingOptions_MessageThreading_Status;
            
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
            var request = new Amazon.SimpleEmailV2.Model.UpdateConfigurationSetRequest();
            
            if (cmdletContext.ConfigurationSetName != null)
            {
                request.ConfigurationSetName = cmdletContext.ConfigurationSetName;
            }
            
             // populate ContactListOptions
            var requestContactListOptionsIsNull = true;
            request.ContactListOptions = new Amazon.SimpleEmailV2.Model.ContactListOptions();
            Amazon.SimpleEmailV2.Model.NoContactListOptions requestContactListOptions_contactListOptions_NoContactListOption = null;
            if (cmdletContext.ContactListOptions_NoContactListOption != null)
            {
                requestContactListOptions_contactListOptions_NoContactListOption = cmdletContext.ContactListOptions_NoContactListOption;
            }
            if (requestContactListOptions_contactListOptions_NoContactListOption != null)
            {
                request.ContactListOptions.NoContactListOptions = requestContactListOptions_contactListOptions_NoContactListOption;
                requestContactListOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.ConfigurationSetListManagementOptions requestContactListOptions_contactListOptions_ListManagementOptions = null;
            
             // populate ListManagementOptions
            var requestContactListOptions_contactListOptions_ListManagementOptionsIsNull = true;
            requestContactListOptions_contactListOptions_ListManagementOptions = new Amazon.SimpleEmailV2.Model.ConfigurationSetListManagementOptions();
            System.String requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_ContactListName = null;
            if (cmdletContext.ContactListOptions_ListManagementOptions_ContactListName != null)
            {
                requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_ContactListName = cmdletContext.ContactListOptions_ListManagementOptions_ContactListName;
            }
            if (requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_ContactListName != null)
            {
                requestContactListOptions_contactListOptions_ListManagementOptions.ContactListName = requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_ContactListName;
                requestContactListOptions_contactListOptions_ListManagementOptionsIsNull = false;
            }
            System.String requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_TopicName = null;
            if (cmdletContext.ContactListOptions_ListManagementOptions_TopicName != null)
            {
                requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_TopicName = cmdletContext.ContactListOptions_ListManagementOptions_TopicName;
            }
            if (requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_TopicName != null)
            {
                requestContactListOptions_contactListOptions_ListManagementOptions.TopicName = requestContactListOptions_contactListOptions_ListManagementOptions_contactListOptions_ListManagementOptions_TopicName;
                requestContactListOptions_contactListOptions_ListManagementOptionsIsNull = false;
            }
             // determine if requestContactListOptions_contactListOptions_ListManagementOptions should be set to null
            if (requestContactListOptions_contactListOptions_ListManagementOptionsIsNull)
            {
                requestContactListOptions_contactListOptions_ListManagementOptions = null;
            }
            if (requestContactListOptions_contactListOptions_ListManagementOptions != null)
            {
                request.ContactListOptions.ListManagementOptions = requestContactListOptions_contactListOptions_ListManagementOptions;
                requestContactListOptionsIsNull = false;
            }
             // determine if request.ContactListOptions should be set to null
            if (requestContactListOptionsIsNull)
            {
                request.ContactListOptions = null;
            }
            
             // populate MessageSecurityOptions
            var requestMessageSecurityOptionsIsNull = true;
            request.MessageSecurityOptions = new Amazon.SimpleEmailV2.Model.MessageSecurityOptions();
            Amazon.SimpleEmailV2.Model.SigningScheme requestMessageSecurityOptions_messageSecurityOptions_SigningScheme = null;
            
             // populate SigningScheme
            var requestMessageSecurityOptions_messageSecurityOptions_SigningSchemeIsNull = true;
            requestMessageSecurityOptions_messageSecurityOptions_SigningScheme = new Amazon.SimpleEmailV2.Model.SigningScheme();
            Amazon.SimpleEmailV2.Model.DefaultSigningScheme requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_DefaultScheme = null;
            if (cmdletContext.MessageSecurityOptions_SigningScheme_DefaultScheme != null)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_DefaultScheme = cmdletContext.MessageSecurityOptions_SigningScheme_DefaultScheme;
            }
            if (requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_DefaultScheme != null)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme.DefaultScheme = requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_DefaultScheme;
                requestMessageSecurityOptions_messageSecurityOptions_SigningSchemeIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.SmimeSigningScheme requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme = null;
            
             // populate SmimeScheme
            var requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeSchemeIsNull = true;
            requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme = new Amazon.SimpleEmailV2.Model.SmimeSigningScheme();
            Amazon.SimpleEmailV2.SignatureFormat requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme_messageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat = null;
            if (cmdletContext.MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat != null)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme_messageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat = cmdletContext.MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat;
            }
            if (requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme_messageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat != null)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme.SignatureFormat = requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme_messageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat;
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeSchemeIsNull = false;
            }
             // determine if requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme should be set to null
            if (requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeSchemeIsNull)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme = null;
            }
            if (requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme != null)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme.SmimeScheme = requestMessageSecurityOptions_messageSecurityOptions_SigningScheme_messageSecurityOptions_SigningScheme_SmimeScheme;
                requestMessageSecurityOptions_messageSecurityOptions_SigningSchemeIsNull = false;
            }
             // determine if requestMessageSecurityOptions_messageSecurityOptions_SigningScheme should be set to null
            if (requestMessageSecurityOptions_messageSecurityOptions_SigningSchemeIsNull)
            {
                requestMessageSecurityOptions_messageSecurityOptions_SigningScheme = null;
            }
            if (requestMessageSecurityOptions_messageSecurityOptions_SigningScheme != null)
            {
                request.MessageSecurityOptions.SigningScheme = requestMessageSecurityOptions_messageSecurityOptions_SigningScheme;
                requestMessageSecurityOptionsIsNull = false;
            }
             // determine if request.MessageSecurityOptions should be set to null
            if (requestMessageSecurityOptionsIsNull)
            {
                request.MessageSecurityOptions = null;
            }
            
             // populate TrackingOptions
            var requestTrackingOptionsIsNull = true;
            request.TrackingOptions = new Amazon.SimpleEmailV2.Model.TrackingOptions();
            System.String requestTrackingOptions_trackingOptions_CustomRedirectDomain = null;
            if (cmdletContext.TrackingOptions_CustomRedirectDomain != null)
            {
                requestTrackingOptions_trackingOptions_CustomRedirectDomain = cmdletContext.TrackingOptions_CustomRedirectDomain;
            }
            if (requestTrackingOptions_trackingOptions_CustomRedirectDomain != null)
            {
                request.TrackingOptions.CustomRedirectDomain = requestTrackingOptions_trackingOptions_CustomRedirectDomain;
                requestTrackingOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.HttpsPolicy requestTrackingOptions_trackingOptions_HttpsPolicy = null;
            if (cmdletContext.TrackingOptions_HttpsPolicy != null)
            {
                requestTrackingOptions_trackingOptions_HttpsPolicy = cmdletContext.TrackingOptions_HttpsPolicy;
            }
            if (requestTrackingOptions_trackingOptions_HttpsPolicy != null)
            {
                request.TrackingOptions.HttpsPolicy = requestTrackingOptions_trackingOptions_HttpsPolicy;
                requestTrackingOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.MessageThreading requestTrackingOptions_trackingOptions_MessageThreading = null;
            
             // populate MessageThreading
            var requestTrackingOptions_trackingOptions_MessageThreadingIsNull = true;
            requestTrackingOptions_trackingOptions_MessageThreading = new Amazon.SimpleEmailV2.Model.MessageThreading();
            System.String requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyRuleSetArn = null;
            if (cmdletContext.TrackingOptions_MessageThreading_ReplyRuleSetArn != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyRuleSetArn = cmdletContext.TrackingOptions_MessageThreading_ReplyRuleSetArn;
            }
            if (requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyRuleSetArn != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading.ReplyRuleSetArn = requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyRuleSetArn;
                requestTrackingOptions_trackingOptions_MessageThreadingIsNull = false;
            }
            System.String requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToDisplayName = null;
            if (cmdletContext.TrackingOptions_MessageThreading_ReplyToDisplayName != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToDisplayName = cmdletContext.TrackingOptions_MessageThreading_ReplyToDisplayName;
            }
            if (requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToDisplayName != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading.ReplyToDisplayName = requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToDisplayName;
                requestTrackingOptions_trackingOptions_MessageThreadingIsNull = false;
            }
            System.String requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToLocalPartPrefix = null;
            if (cmdletContext.TrackingOptions_MessageThreading_ReplyToLocalPartPrefix != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToLocalPartPrefix = cmdletContext.TrackingOptions_MessageThreading_ReplyToLocalPartPrefix;
            }
            if (requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToLocalPartPrefix != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading.ReplyToLocalPartPrefix = requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_ReplyToLocalPartPrefix;
                requestTrackingOptions_trackingOptions_MessageThreadingIsNull = false;
            }
            Amazon.SimpleEmailV2.FeatureStatus requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_Status = null;
            if (cmdletContext.TrackingOptions_MessageThreading_Status != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_Status = cmdletContext.TrackingOptions_MessageThreading_Status;
            }
            if (requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_Status != null)
            {
                requestTrackingOptions_trackingOptions_MessageThreading.Status = requestTrackingOptions_trackingOptions_MessageThreading_trackingOptions_MessageThreading_Status;
                requestTrackingOptions_trackingOptions_MessageThreadingIsNull = false;
            }
             // determine if requestTrackingOptions_trackingOptions_MessageThreading should be set to null
            if (requestTrackingOptions_trackingOptions_MessageThreadingIsNull)
            {
                requestTrackingOptions_trackingOptions_MessageThreading = null;
            }
            if (requestTrackingOptions_trackingOptions_MessageThreading != null)
            {
                request.TrackingOptions.MessageThreading = requestTrackingOptions_trackingOptions_MessageThreading;
                requestTrackingOptionsIsNull = false;
            }
             // determine if request.TrackingOptions should be set to null
            if (requestTrackingOptionsIsNull)
            {
                request.TrackingOptions = null;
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
        
        private Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse CallAWSServiceOperation(IAmazonSimpleEmailServiceV2 client, Amazon.SimpleEmailV2.Model.UpdateConfigurationSetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Simple Email Service", "UpdateConfigurationSet");
            try
            {
                return client.UpdateConfigurationSetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ConfigurationSetName { get; set; }
            public System.String ContactListOptions_ListManagementOptions_ContactListName { get; set; }
            public System.String ContactListOptions_ListManagementOptions_TopicName { get; set; }
            public Amazon.SimpleEmailV2.Model.NoContactListOptions ContactListOptions_NoContactListOption { get; set; }
            public Amazon.SimpleEmailV2.Model.DefaultSigningScheme MessageSecurityOptions_SigningScheme_DefaultScheme { get; set; }
            public Amazon.SimpleEmailV2.SignatureFormat MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat { get; set; }
            public System.String TrackingOptions_CustomRedirectDomain { get; set; }
            public Amazon.SimpleEmailV2.HttpsPolicy TrackingOptions_HttpsPolicy { get; set; }
            public System.String TrackingOptions_MessageThreading_ReplyRuleSetArn { get; set; }
            public System.String TrackingOptions_MessageThreading_ReplyToDisplayName { get; set; }
            public System.String TrackingOptions_MessageThreading_ReplyToLocalPartPrefix { get; set; }
            public Amazon.SimpleEmailV2.FeatureStatus TrackingOptions_MessageThreading_Status { get; set; }
            public System.Func<Amazon.SimpleEmailV2.Model.UpdateConfigurationSetResponse, UpdateSES2ConfigurationSetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
