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
    /// Create a configuration set. <i>Configuration sets</i> are groups of rules that you
    /// can apply to the emails that you send. You apply a configuration set to an email by
    /// specifying the name of the configuration set when you call the Amazon SES API v2.
    /// When you apply a configuration set to an email, all of the rules in that configuration
    /// set are applied to the email.
    /// </summary>
    [Cmdlet("New", "SES2ConfigurationSet", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Amazon Simple Email Service CreateConfigurationSet API operation.", Operation = new[] {"CreateConfigurationSet"}, SelectReturnType = typeof(Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse))]
    [AWSCmdletOutput("None or Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse) be returned by specifying '-Select *'."
    )]
    public partial class NewSES2ConfigurationSetCmdlet : AmazonSimpleEmailServiceV2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ArchivingOptions_ArchiveArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the MailManager archive where the Amazon SES API
        /// v2 will archive sent emails.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ArchivingOptions_ArchiveArn { get; set; }
        #endregion
        
        #region Parameter SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled
        /// <summary>
        /// <para>
        /// <para>Indicates whether Auto Validation is enabled for suppression. Set to <c>ENABLED</c>
        /// to enable the Auto Validation feature, or set to <c>DISABLED</c> to disable it.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.FeatureStatus")]
        public Amazon.SimpleEmailV2.FeatureStatus SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled { get; set; }
        #endregion
        
        #region Parameter SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold
        /// <summary>
        /// <para>
        /// <para>The confidence level threshold for suppression decisions.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.SuppressionConfidenceVerdictThreshold")]
        public Amazon.SimpleEmailV2.SuppressionConfidenceVerdictThreshold SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold { get; set; }
        #endregion
        
        #region Parameter ConfigurationSetName
        /// <summary>
        /// <para>
        /// <para>The name of the configuration set. The name can contain up to 64 alphanumeric characters,
        /// including letters, numbers, hyphens (-) and underscores (_) only.</para>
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
        
        #region Parameter DashboardOptions_EngagementMetric
        /// <summary>
        /// <para>
        /// <para>Specifies the status of your VDM engagement metrics collection. Can be one of the
        /// following:</para><ul><li><para><c>ENABLED</c> – Amazon SES enables engagement metrics for the configuration set.</para></li><li><para><c>DISABLED</c> – Amazon SES disables engagement metrics for the configuration set.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("VdmOptions_DashboardOptions_EngagementMetrics")]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.FeatureStatus")]
        public Amazon.SimpleEmailV2.FeatureStatus DashboardOptions_EngagementMetric { get; set; }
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
        
        #region Parameter ReputationOptions_LastFreshStart
        /// <summary>
        /// <para>
        /// <para>The date and time (in Unix time) when the reputation metrics were last given a fresh
        /// start. When your account is given a fresh start, your reputation metrics are calculated
        /// starting from the date of the fresh start.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? ReputationOptions_LastFreshStart { get; set; }
        #endregion
        
        #region Parameter DeliveryOptions_MaxDeliverySecond
        /// <summary>
        /// <para>
        /// <para>The maximum amount of time, in seconds, that Amazon SES API v2 will attempt delivery
        /// of email. If specified, the value must greater than or equal to 300 seconds (5 minutes)
        /// and less than or equal to 50400 seconds (840 minutes). </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DeliveryOptions_MaxDeliverySeconds")]
        public System.Int64? DeliveryOptions_MaxDeliverySecond { get; set; }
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
        
        #region Parameter GuardianOptions_OptimizedSharedDelivery
        /// <summary>
        /// <para>
        /// <para>Specifies the status of your VDM optimized shared delivery. Can be one of the following:</para><ul><li><para><c>ENABLED</c> – Amazon SES enables optimized shared delivery for the configuration
        /// set.</para></li><li><para><c>DISABLED</c> – Amazon SES disables optimized shared delivery for the configuration
        /// set.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("VdmOptions_GuardianOptions_OptimizedSharedDelivery")]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.FeatureStatus")]
        public Amazon.SimpleEmailV2.FeatureStatus GuardianOptions_OptimizedSharedDelivery { get; set; }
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
        
        #region Parameter ReputationOptions_ReputationMetricsEnabled
        /// <summary>
        /// <para>
        /// <para>If <c>true</c>, tracking of reputation metrics is enabled for the configuration set.
        /// If <c>false</c>, tracking of reputation metrics is disabled for the configuration
        /// set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ReputationOptions_ReputationMetricsEnabled { get; set; }
        #endregion
        
        #region Parameter SendingOptions_SendingEnabled
        /// <summary>
        /// <para>
        /// <para>If <c>true</c>, email sending is enabled for the configuration set. If <c>false</c>,
        /// email sending is disabled for the configuration set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? SendingOptions_SendingEnabled { get; set; }
        #endregion
        
        #region Parameter DeliveryOptions_SendingPoolName
        /// <summary>
        /// <para>
        /// <para>The name of the dedicated IP pool to associate with the configuration set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DeliveryOptions_SendingPoolName { get; set; }
        #endregion
        
        #region Parameter DeliveryOptions_SharedPoolDeliveryMode
        /// <summary>
        /// <para>
        /// <para>The shared pool delivery mode for email that you send with the configuration set from
        /// shared IP addresses. This setting overrides the shared pool delivery mode of your
        /// account. Can be one of the following:</para><ul><li><para><c>GLOBAL</c> – Amazon SES delivers from your sending Region first and, when it improves
        /// your deliverability, also uses Amazon SES shared IP addresses with established sending
        /// history in other Amazon Web Services Regions within the same Amazon Web Services partition.</para></li><li><para><c>REGIONAL</c> – Amazon SES delivers your email only from shared IP addresses in
        /// your sending Region.</para></li><li><para><c>ACCOUNT</c> – The configuration set uses the shared pool delivery mode of your
        /// account.</para></li></ul><para>If you don't specify a value, the configuration set uses the shared pool delivery
        /// mode of your account.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.SharedPoolDeliveryMode")]
        public Amazon.SimpleEmailV2.SharedPoolDeliveryMode DeliveryOptions_SharedPoolDeliveryMode { get; set; }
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
        
        #region Parameter SuppressionOptions_SuppressedReason
        /// <summary>
        /// <para>
        /// <para>A list that contains the reasons that email addresses are automatically added to the
        /// suppression list for your account or for a specific tenant. This list can contain
        /// any or all of the following:</para><ul><li><para><c>COMPLAINT</c> – Amazon SES adds an email address to the suppression list for your
        /// account or for a specific tenant when a message sent to that address results in a
        /// complaint.</para></li><li><para><c>BOUNCE</c> – Amazon SES adds an email address to the suppression list for your
        /// account or for a specific tenant when a message sent to that address results in a
        /// hard bounce.</para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SuppressionOptions_SuppressedReasons")]
        public System.String[] SuppressionOptions_SuppressedReason { get; set; }
        #endregion
        
        #region Parameter SuppressionOptions_SuppressionScope
        /// <summary>
        /// <para>
        /// <para>The suppression scope for the configuration set. This overrides the tenant or account
        /// suppression scope for emails sent using this configuration set. Can be one of the
        /// following:</para><ul><li><para><c>TENANT</c> – Use the tenant's suppression list.</para></li><li><para><c>ACCOUNT</c> – Use the account-level suppression list.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.SuppressionListScope")]
        public Amazon.SimpleEmailV2.SuppressionListScope SuppressionOptions_SuppressionScope { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>An array of objects that define the tags (keys and values) to associate with the configuration
        /// set.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.SimpleEmailV2.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter DeliveryOptions_TlsPolicy
        /// <summary>
        /// <para>
        /// <para>Specifies whether messages that use the configuration set are required to use Transport
        /// Layer Security (TLS). If the value is <c>REQUIRE</c>, messages are only delivered
        /// if a TLS connection can be established. If the value is <c>OPTIONAL</c>, messages
        /// can be delivered in plain text if a TLS connection can't be established.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.TlsPolicy")]
        public Amazon.SimpleEmailV2.TlsPolicy DeliveryOptions_TlsPolicy { get; set; }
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
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse).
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
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-SES2ConfigurationSet (CreateConfigurationSet)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse, NewSES2ConfigurationSetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ArchivingOptions_ArchiveArn = this.ArchivingOptions_ArchiveArn;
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
            context.DeliveryOptions_MaxDeliverySecond = this.DeliveryOptions_MaxDeliverySecond;
            context.DeliveryOptions_SendingPoolName = this.DeliveryOptions_SendingPoolName;
            context.DeliveryOptions_SharedPoolDeliveryMode = this.DeliveryOptions_SharedPoolDeliveryMode;
            context.DeliveryOptions_TlsPolicy = this.DeliveryOptions_TlsPolicy;
            context.MessageSecurityOptions_SigningScheme_DefaultScheme = this.MessageSecurityOptions_SigningScheme_DefaultScheme;
            context.MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat = this.MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat;
            context.ReputationOptions_LastFreshStart = this.ReputationOptions_LastFreshStart;
            context.ReputationOptions_ReputationMetricsEnabled = this.ReputationOptions_ReputationMetricsEnabled;
            context.SendingOptions_SendingEnabled = this.SendingOptions_SendingEnabled;
            if (this.SuppressionOptions_SuppressedReason != null)
            {
                context.SuppressionOptions_SuppressedReason = new List<System.String>(this.SuppressionOptions_SuppressedReason);
            }
            context.SuppressionOptions_SuppressionScope = this.SuppressionOptions_SuppressionScope;
            context.SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled = this.SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled;
            context.SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold = this.SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold;
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.SimpleEmailV2.Model.Tag>(this.Tag);
            }
            context.TrackingOptions_CustomRedirectDomain = this.TrackingOptions_CustomRedirectDomain;
            context.TrackingOptions_HttpsPolicy = this.TrackingOptions_HttpsPolicy;
            context.TrackingOptions_MessageThreading_ReplyRuleSetArn = this.TrackingOptions_MessageThreading_ReplyRuleSetArn;
            context.TrackingOptions_MessageThreading_ReplyToDisplayName = this.TrackingOptions_MessageThreading_ReplyToDisplayName;
            context.TrackingOptions_MessageThreading_ReplyToLocalPartPrefix = this.TrackingOptions_MessageThreading_ReplyToLocalPartPrefix;
            context.TrackingOptions_MessageThreading_Status = this.TrackingOptions_MessageThreading_Status;
            context.DashboardOptions_EngagementMetric = this.DashboardOptions_EngagementMetric;
            context.GuardianOptions_OptimizedSharedDelivery = this.GuardianOptions_OptimizedSharedDelivery;
            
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
            var request = new Amazon.SimpleEmailV2.Model.CreateConfigurationSetRequest();
            
            
             // populate ArchivingOptions
            var requestArchivingOptionsIsNull = true;
            request.ArchivingOptions = new Amazon.SimpleEmailV2.Model.ArchivingOptions();
            System.String requestArchivingOptions_archivingOptions_ArchiveArn = null;
            if (cmdletContext.ArchivingOptions_ArchiveArn != null)
            {
                requestArchivingOptions_archivingOptions_ArchiveArn = cmdletContext.ArchivingOptions_ArchiveArn;
            }
            if (requestArchivingOptions_archivingOptions_ArchiveArn != null)
            {
                request.ArchivingOptions.ArchiveArn = requestArchivingOptions_archivingOptions_ArchiveArn;
                requestArchivingOptionsIsNull = false;
            }
             // determine if request.ArchivingOptions should be set to null
            if (requestArchivingOptionsIsNull)
            {
                request.ArchivingOptions = null;
            }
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
            
             // populate DeliveryOptions
            var requestDeliveryOptionsIsNull = true;
            request.DeliveryOptions = new Amazon.SimpleEmailV2.Model.DeliveryOptions();
            System.Int64? requestDeliveryOptions_deliveryOptions_MaxDeliverySecond = null;
            if (cmdletContext.DeliveryOptions_MaxDeliverySecond != null)
            {
                requestDeliveryOptions_deliveryOptions_MaxDeliverySecond = cmdletContext.DeliveryOptions_MaxDeliverySecond.Value;
            }
            if (requestDeliveryOptions_deliveryOptions_MaxDeliverySecond != null)
            {
                request.DeliveryOptions.MaxDeliverySeconds = requestDeliveryOptions_deliveryOptions_MaxDeliverySecond.Value;
                requestDeliveryOptionsIsNull = false;
            }
            System.String requestDeliveryOptions_deliveryOptions_SendingPoolName = null;
            if (cmdletContext.DeliveryOptions_SendingPoolName != null)
            {
                requestDeliveryOptions_deliveryOptions_SendingPoolName = cmdletContext.DeliveryOptions_SendingPoolName;
            }
            if (requestDeliveryOptions_deliveryOptions_SendingPoolName != null)
            {
                request.DeliveryOptions.SendingPoolName = requestDeliveryOptions_deliveryOptions_SendingPoolName;
                requestDeliveryOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.SharedPoolDeliveryMode requestDeliveryOptions_deliveryOptions_SharedPoolDeliveryMode = null;
            if (cmdletContext.DeliveryOptions_SharedPoolDeliveryMode != null)
            {
                requestDeliveryOptions_deliveryOptions_SharedPoolDeliveryMode = cmdletContext.DeliveryOptions_SharedPoolDeliveryMode;
            }
            if (requestDeliveryOptions_deliveryOptions_SharedPoolDeliveryMode != null)
            {
                request.DeliveryOptions.SharedPoolDeliveryMode = requestDeliveryOptions_deliveryOptions_SharedPoolDeliveryMode;
                requestDeliveryOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.TlsPolicy requestDeliveryOptions_deliveryOptions_TlsPolicy = null;
            if (cmdletContext.DeliveryOptions_TlsPolicy != null)
            {
                requestDeliveryOptions_deliveryOptions_TlsPolicy = cmdletContext.DeliveryOptions_TlsPolicy;
            }
            if (requestDeliveryOptions_deliveryOptions_TlsPolicy != null)
            {
                request.DeliveryOptions.TlsPolicy = requestDeliveryOptions_deliveryOptions_TlsPolicy;
                requestDeliveryOptionsIsNull = false;
            }
             // determine if request.DeliveryOptions should be set to null
            if (requestDeliveryOptionsIsNull)
            {
                request.DeliveryOptions = null;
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
            
             // populate ReputationOptions
            var requestReputationOptionsIsNull = true;
            request.ReputationOptions = new Amazon.SimpleEmailV2.Model.ReputationOptions();
            System.DateTime? requestReputationOptions_reputationOptions_LastFreshStart = null;
            if (cmdletContext.ReputationOptions_LastFreshStart != null)
            {
                requestReputationOptions_reputationOptions_LastFreshStart = cmdletContext.ReputationOptions_LastFreshStart.Value;
            }
            if (requestReputationOptions_reputationOptions_LastFreshStart != null)
            {
                request.ReputationOptions.LastFreshStart = requestReputationOptions_reputationOptions_LastFreshStart.Value;
                requestReputationOptionsIsNull = false;
            }
            System.Boolean? requestReputationOptions_reputationOptions_ReputationMetricsEnabled = null;
            if (cmdletContext.ReputationOptions_ReputationMetricsEnabled != null)
            {
                requestReputationOptions_reputationOptions_ReputationMetricsEnabled = cmdletContext.ReputationOptions_ReputationMetricsEnabled.Value;
            }
            if (requestReputationOptions_reputationOptions_ReputationMetricsEnabled != null)
            {
                request.ReputationOptions.ReputationMetricsEnabled = requestReputationOptions_reputationOptions_ReputationMetricsEnabled.Value;
                requestReputationOptionsIsNull = false;
            }
             // determine if request.ReputationOptions should be set to null
            if (requestReputationOptionsIsNull)
            {
                request.ReputationOptions = null;
            }
            
             // populate SendingOptions
            var requestSendingOptionsIsNull = true;
            request.SendingOptions = new Amazon.SimpleEmailV2.Model.SendingOptions();
            System.Boolean? requestSendingOptions_sendingOptions_SendingEnabled = null;
            if (cmdletContext.SendingOptions_SendingEnabled != null)
            {
                requestSendingOptions_sendingOptions_SendingEnabled = cmdletContext.SendingOptions_SendingEnabled.Value;
            }
            if (requestSendingOptions_sendingOptions_SendingEnabled != null)
            {
                request.SendingOptions.SendingEnabled = requestSendingOptions_sendingOptions_SendingEnabled.Value;
                requestSendingOptionsIsNull = false;
            }
             // determine if request.SendingOptions should be set to null
            if (requestSendingOptionsIsNull)
            {
                request.SendingOptions = null;
            }
            
             // populate SuppressionOptions
            var requestSuppressionOptionsIsNull = true;
            request.SuppressionOptions = new Amazon.SimpleEmailV2.Model.SuppressionOptions();
            List<System.String> requestSuppressionOptions_suppressionOptions_SuppressedReason = null;
            if (cmdletContext.SuppressionOptions_SuppressedReason != null)
            {
                requestSuppressionOptions_suppressionOptions_SuppressedReason = cmdletContext.SuppressionOptions_SuppressedReason;
            }
            if (requestSuppressionOptions_suppressionOptions_SuppressedReason != null)
            {
                request.SuppressionOptions.SuppressedReasons = requestSuppressionOptions_suppressionOptions_SuppressedReason;
                requestSuppressionOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.SuppressionListScope requestSuppressionOptions_suppressionOptions_SuppressionScope = null;
            if (cmdletContext.SuppressionOptions_SuppressionScope != null)
            {
                requestSuppressionOptions_suppressionOptions_SuppressionScope = cmdletContext.SuppressionOptions_SuppressionScope;
            }
            if (requestSuppressionOptions_suppressionOptions_SuppressionScope != null)
            {
                request.SuppressionOptions.SuppressionScope = requestSuppressionOptions_suppressionOptions_SuppressionScope;
                requestSuppressionOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.SuppressionValidationOptions requestSuppressionOptions_suppressionOptions_ValidationOptions = null;
            
             // populate ValidationOptions
            var requestSuppressionOptions_suppressionOptions_ValidationOptionsIsNull = true;
            requestSuppressionOptions_suppressionOptions_ValidationOptions = new Amazon.SimpleEmailV2.Model.SuppressionValidationOptions();
            Amazon.SimpleEmailV2.Model.SuppressionConditionThreshold requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold = null;
            
             // populate ConditionThreshold
            var requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThresholdIsNull = true;
            requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold = new Amazon.SimpleEmailV2.Model.SuppressionConditionThreshold();
            Amazon.SimpleEmailV2.FeatureStatus requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled = null;
            if (cmdletContext.SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled != null)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled = cmdletContext.SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled;
            }
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled != null)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold.ConditionThresholdEnabled = requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled;
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThresholdIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.SuppressionConfidenceThreshold requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold = null;
            
             // populate OverallConfidenceThreshold
            var requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThresholdIsNull = true;
            requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold = new Amazon.SimpleEmailV2.Model.SuppressionConfidenceThreshold();
            Amazon.SimpleEmailV2.SuppressionConfidenceVerdictThreshold requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold = null;
            if (cmdletContext.SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold != null)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold = cmdletContext.SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold;
            }
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold != null)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold.ConfidenceVerdictThreshold = requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold;
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThresholdIsNull = false;
            }
             // determine if requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold should be set to null
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThresholdIsNull)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold = null;
            }
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold != null)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold.OverallConfidenceThreshold = requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold_suppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold;
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThresholdIsNull = false;
            }
             // determine if requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold should be set to null
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThresholdIsNull)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold = null;
            }
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold != null)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions.ConditionThreshold = requestSuppressionOptions_suppressionOptions_ValidationOptions_suppressionOptions_ValidationOptions_ConditionThreshold;
                requestSuppressionOptions_suppressionOptions_ValidationOptionsIsNull = false;
            }
             // determine if requestSuppressionOptions_suppressionOptions_ValidationOptions should be set to null
            if (requestSuppressionOptions_suppressionOptions_ValidationOptionsIsNull)
            {
                requestSuppressionOptions_suppressionOptions_ValidationOptions = null;
            }
            if (requestSuppressionOptions_suppressionOptions_ValidationOptions != null)
            {
                request.SuppressionOptions.ValidationOptions = requestSuppressionOptions_suppressionOptions_ValidationOptions;
                requestSuppressionOptionsIsNull = false;
            }
             // determine if request.SuppressionOptions should be set to null
            if (requestSuppressionOptionsIsNull)
            {
                request.SuppressionOptions = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
            
             // populate VdmOptions
            var requestVdmOptionsIsNull = true;
            request.VdmOptions = new Amazon.SimpleEmailV2.Model.VdmOptions();
            Amazon.SimpleEmailV2.Model.DashboardOptions requestVdmOptions_vdmOptions_DashboardOptions = null;
            
             // populate DashboardOptions
            var requestVdmOptions_vdmOptions_DashboardOptionsIsNull = true;
            requestVdmOptions_vdmOptions_DashboardOptions = new Amazon.SimpleEmailV2.Model.DashboardOptions();
            Amazon.SimpleEmailV2.FeatureStatus requestVdmOptions_vdmOptions_DashboardOptions_dashboardOptions_EngagementMetric = null;
            if (cmdletContext.DashboardOptions_EngagementMetric != null)
            {
                requestVdmOptions_vdmOptions_DashboardOptions_dashboardOptions_EngagementMetric = cmdletContext.DashboardOptions_EngagementMetric;
            }
            if (requestVdmOptions_vdmOptions_DashboardOptions_dashboardOptions_EngagementMetric != null)
            {
                requestVdmOptions_vdmOptions_DashboardOptions.EngagementMetrics = requestVdmOptions_vdmOptions_DashboardOptions_dashboardOptions_EngagementMetric;
                requestVdmOptions_vdmOptions_DashboardOptionsIsNull = false;
            }
             // determine if requestVdmOptions_vdmOptions_DashboardOptions should be set to null
            if (requestVdmOptions_vdmOptions_DashboardOptionsIsNull)
            {
                requestVdmOptions_vdmOptions_DashboardOptions = null;
            }
            if (requestVdmOptions_vdmOptions_DashboardOptions != null)
            {
                request.VdmOptions.DashboardOptions = requestVdmOptions_vdmOptions_DashboardOptions;
                requestVdmOptionsIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.GuardianOptions requestVdmOptions_vdmOptions_GuardianOptions = null;
            
             // populate GuardianOptions
            var requestVdmOptions_vdmOptions_GuardianOptionsIsNull = true;
            requestVdmOptions_vdmOptions_GuardianOptions = new Amazon.SimpleEmailV2.Model.GuardianOptions();
            Amazon.SimpleEmailV2.FeatureStatus requestVdmOptions_vdmOptions_GuardianOptions_guardianOptions_OptimizedSharedDelivery = null;
            if (cmdletContext.GuardianOptions_OptimizedSharedDelivery != null)
            {
                requestVdmOptions_vdmOptions_GuardianOptions_guardianOptions_OptimizedSharedDelivery = cmdletContext.GuardianOptions_OptimizedSharedDelivery;
            }
            if (requestVdmOptions_vdmOptions_GuardianOptions_guardianOptions_OptimizedSharedDelivery != null)
            {
                requestVdmOptions_vdmOptions_GuardianOptions.OptimizedSharedDelivery = requestVdmOptions_vdmOptions_GuardianOptions_guardianOptions_OptimizedSharedDelivery;
                requestVdmOptions_vdmOptions_GuardianOptionsIsNull = false;
            }
             // determine if requestVdmOptions_vdmOptions_GuardianOptions should be set to null
            if (requestVdmOptions_vdmOptions_GuardianOptionsIsNull)
            {
                requestVdmOptions_vdmOptions_GuardianOptions = null;
            }
            if (requestVdmOptions_vdmOptions_GuardianOptions != null)
            {
                request.VdmOptions.GuardianOptions = requestVdmOptions_vdmOptions_GuardianOptions;
                requestVdmOptionsIsNull = false;
            }
             // determine if request.VdmOptions should be set to null
            if (requestVdmOptionsIsNull)
            {
                request.VdmOptions = null;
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
        
        private Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse CallAWSServiceOperation(IAmazonSimpleEmailServiceV2 client, Amazon.SimpleEmailV2.Model.CreateConfigurationSetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Simple Email Service", "CreateConfigurationSet");
            try
            {
                return client.CreateConfigurationSetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ArchivingOptions_ArchiveArn { get; set; }
            public System.String ConfigurationSetName { get; set; }
            public System.String ContactListOptions_ListManagementOptions_ContactListName { get; set; }
            public System.String ContactListOptions_ListManagementOptions_TopicName { get; set; }
            public Amazon.SimpleEmailV2.Model.NoContactListOptions ContactListOptions_NoContactListOption { get; set; }
            public System.Int64? DeliveryOptions_MaxDeliverySecond { get; set; }
            public System.String DeliveryOptions_SendingPoolName { get; set; }
            public Amazon.SimpleEmailV2.SharedPoolDeliveryMode DeliveryOptions_SharedPoolDeliveryMode { get; set; }
            public Amazon.SimpleEmailV2.TlsPolicy DeliveryOptions_TlsPolicy { get; set; }
            public Amazon.SimpleEmailV2.Model.DefaultSigningScheme MessageSecurityOptions_SigningScheme_DefaultScheme { get; set; }
            public Amazon.SimpleEmailV2.SignatureFormat MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat { get; set; }
            public System.DateTime? ReputationOptions_LastFreshStart { get; set; }
            public System.Boolean? ReputationOptions_ReputationMetricsEnabled { get; set; }
            public System.Boolean? SendingOptions_SendingEnabled { get; set; }
            public List<System.String> SuppressionOptions_SuppressedReason { get; set; }
            public Amazon.SimpleEmailV2.SuppressionListScope SuppressionOptions_SuppressionScope { get; set; }
            public Amazon.SimpleEmailV2.FeatureStatus SuppressionOptions_ValidationOptions_ConditionThreshold_ConditionThresholdEnabled { get; set; }
            public Amazon.SimpleEmailV2.SuppressionConfidenceVerdictThreshold SuppressionOptions_ValidationOptions_ConditionThreshold_OverallConfidenceThreshold_ConfidenceVerdictThreshold { get; set; }
            public List<Amazon.SimpleEmailV2.Model.Tag> Tag { get; set; }
            public System.String TrackingOptions_CustomRedirectDomain { get; set; }
            public Amazon.SimpleEmailV2.HttpsPolicy TrackingOptions_HttpsPolicy { get; set; }
            public System.String TrackingOptions_MessageThreading_ReplyRuleSetArn { get; set; }
            public System.String TrackingOptions_MessageThreading_ReplyToDisplayName { get; set; }
            public System.String TrackingOptions_MessageThreading_ReplyToLocalPartPrefix { get; set; }
            public Amazon.SimpleEmailV2.FeatureStatus TrackingOptions_MessageThreading_Status { get; set; }
            public Amazon.SimpleEmailV2.FeatureStatus DashboardOptions_EngagementMetric { get; set; }
            public Amazon.SimpleEmailV2.FeatureStatus GuardianOptions_OptimizedSharedDelivery { get; set; }
            public System.Func<Amazon.SimpleEmailV2.Model.CreateConfigurationSetResponse, NewSES2ConfigurationSetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
