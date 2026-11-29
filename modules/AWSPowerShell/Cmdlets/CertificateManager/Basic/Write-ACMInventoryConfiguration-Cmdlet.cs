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
using Amazon.CertificateManager;
using Amazon.CertificateManager.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.ACM
{
    /// <summary>
    /// Sets the organization's configuration for Certificate inventory for organizations,
    /// and returns it. The certificate inventory is the set of certificates observed in the
    /// organization's accounts. The first call with Status ENABLED creates the configuration.
    /// The Region of that call becomes the home Region, and later calls must be made there.
    /// Setup in the organization's accounts continues after the call returns. To follow it,
    /// read ProvisioningStatus with GetInventoryConfiguration. The caller must be the organization's
    /// management account or its delegated administrator in AWS Organizations. Otherwise,
    /// the operation returns AccessDeniedException. The first call starts the organization's
    /// AWS Certificate Manager (ACM) plan (Essentials or Pro), so only the management account
    /// can make it. A delegated administrator can make later calls as soon as it is registered.
    /// The call does not require that AWS Organizations trusted access is on, that all features
    /// are enabled in the organization, or that a delegated administrator is registered.
    /// Setup requires them. If a requirement is not met, GetInventoryConfiguration shows
    /// ProvisioningStatus FAILED, with a reason code and a message. The operation returns
    /// ConflictException for these calls: - A first call with Status DISABLED. - A call from
    /// a Region other than the home Region. - A call while a previous change is still being
    /// set up, unless it repeats the stored configuration. DataRetentionDays is not kept
    /// when you omit it. A call without it sets retention to 90 days, even if a different
    /// value is stored. LifecycleManagement turns Certificate actions for organizations on
    /// or off. Certificate actions are the operations that act on certificates and certificate
    /// authorities in the organization's member accounts. Omit LifecycleManagement to keep
    /// the stored value. The first call can turn certificate actions on, and no registered
    /// delegated administrator is needed. Status DISABLED also turns certificate actions
    /// off. Turning them on while Status is DISABLED returns ValidationException. To follow
    /// setup in the member accounts, read LifecycleManagement.ProvisioningStatus with GetInventoryConfiguration.
    /// ExpiryNotification sets certificate expiry notifications. Omit it to keep the stored
    /// setting, or set Enabled to false to turn notifications off. With Enabled true, Channel
    /// and TopicArn are required. The topic must be a standard (non-FIFO) Amazon SNS topic
    /// in the management account and the home Region. It must also be in the partition of
    /// the endpoint you call. Otherwise, the operation returns ValidationException. Each
    /// save with Enabled true verifies the topic again after the call returns. To follow
    /// it, read LastDeliveryStatus with GetInventoryConfiguration. A call that repeats the
    /// stored configuration returns it, even while a previous change is still being set up.
    /// To retry a failed setup, repeat the call with Status ENABLED after ProvisioningStatus
    /// is FAILED. With ExpiryNotification Enabled true, a repeated call also verifies the
    /// topic again. InventoryTier names the organization's ACM plan: Essentials or Pro. It
    /// is optional. Omit it to keep the current plan. While the organization has no plan,
    /// such as on the first call, a call with Status ENABLED must name one. Otherwise, it
    /// returns ValidationException. With Status ENABLED, the named plan is the plan to subscribe
    /// to. The first plan and a higher plan take effect immediately. A lower plan takes effect
    /// at the end of the billing period. With Status DISABLED, InventoryTier is ignored.
    /// Certificate actions turn off immediately. The plan ends at the end of the billing
    /// period, and collection stays on until then. Repeating the DISABLED call before then
    /// does not change the plan again. If the organization has no plan, a DISABLED call turns
    /// collection off immediately. Until the plan ends, a Status ENABLED call that omits
    /// InventoryTier leaves the end in place. To read the scheduled end, use InventoryTierConfiguration.ScheduledChange
    /// in GetInventoryConfiguration. A call that names the ending plan returns ConflictException.
    /// A call that names the other plan replaces the scheduled end with that plan. A scheduled
    /// downgrade cannot be taken back either. While one is scheduled, a call that names the
    /// plan in effect returns ConflictException. Only the management account can start, change,
    /// or end the plan. A delegated administrator call that would do so returns AccessDeniedException.
    /// A delegated administrator call succeeds when it omits InventoryTier or names the plan
    /// last requested. While the plan is scheduled to end, there is no requested plan, so
    /// a delegated administrator call that names any plan returns AccessDeniedException.
    /// The response does not include the plan. Read InventoryTierConfiguration with GetInventoryConfiguration,
    /// which can take a few seconds to show a change.
    /// </summary>
    [Cmdlet("Write", "ACMInventoryConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CertificateManager.Model.InventoryConfiguration")]
    [AWSCmdlet("Calls the AWS Certificate Manager PutInventoryConfiguration API operation.", Operation = new[] {"PutInventoryConfiguration"}, SelectReturnType = typeof(Amazon.CertificateManager.Model.PutInventoryConfigurationResponse))]
    [AWSCmdletOutput("Amazon.CertificateManager.Model.InventoryConfiguration or Amazon.CertificateManager.Model.PutInventoryConfigurationResponse",
        "This cmdlet returns an Amazon.CertificateManager.Model.InventoryConfiguration object.",
        "The service call response (type Amazon.CertificateManager.Model.PutInventoryConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteACMInventoryConfigurationCmdlet : AmazonCertificateManagerClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AccountScope_AccountId
        /// <summary>
        /// <para>
        /// The accounts to include or exclude.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AccountScope_AccountIds")]
        public System.String[] AccountScope_AccountId { get; set; }
        #endregion
        
        #region Parameter ExpiryNotification_Channel
        /// <summary>
        /// <para>
        /// Where notifications are delivered. Set together
        /// with TopicArn.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.InventoryNotificationChannel")]
        public Amazon.CertificateManager.InventoryNotificationChannel ExpiryNotification_Channel { get; set; }
        #endregion
        
        #region Parameter DataRetentionDay
        /// <summary>
        /// <para>
        /// How many days inventory data is kept,
        /// 90 to 365. When omitted, retention is set to 90 days, even if a different value is
        /// stored.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DataRetentionDays")]
        public System.Int32? DataRetentionDay { get; set; }
        #endregion
        
        #region Parameter ExpiryNotification_Enabled
        /// <summary>
        /// <para>
        /// Whether notifications are sent. Defaults to false.
        /// When true, Channel and TopicArn are required.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ExpiryNotification_Enabled { get; set; }
        #endregion
        
        #region Parameter ExpiryNotification_Frequency
        /// <summary>
        /// <para>
        /// How often a notification is sent for a certificate
        /// within LeadTimeDays. Defaults to ONCE.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.InventoryNotificationFrequency")]
        public Amazon.CertificateManager.InventoryNotificationFrequency ExpiryNotification_Frequency { get; set; }
        #endregion
        
        #region Parameter InventoryTier
        /// <summary>
        /// <para>
        /// The organization's ACM plan: Essentials
        /// or Pro. This API calls the ACM plan the inventory tier. Omit it to keep the current
        /// plan. With Status ENABLED, this is the plan to subscribe to. While the organization
        /// has no plan, such as on the first call, a call with Status ENABLED must name one.
        /// Otherwise, it returns ValidationException. With Status DISABLED, it is ignored, and
        /// the plan ends at the end of the billing period. Only the organization's management
        /// account can start, change, or end the plan. A delegated administrator call that would
        /// do so returns AccessDeniedException, even when its IAM policy allows the action. PutInventoryConfiguration
        /// never returns the plan. A template or script that always sends the same plan undoes
        /// a plan set another way. For example, it changes an upgrade made in the console back
        /// to the plan it sends. To leave the plan as it is, omit InventoryTier.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.InventoryTier")]
        public Amazon.CertificateManager.InventoryTier InventoryTier { get; set; }
        #endregion
        
        #region Parameter ExpiryNotification_LeadTimeDay
        /// <summary>
        /// <para>
        /// Days before NotAfter that notifications start:
        /// 7, 30, 60, or 90. Defaults to 7.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ExpiryNotification_LeadTimeDays")]
        public System.Int32? ExpiryNotification_LeadTimeDay { get; set; }
        #endregion
        
        #region Parameter AccountScope_Mode
        /// <summary>
        /// <para>
        /// How AccountIds and OrganizationalUnitIds are applied.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CertificateManager.AccountScopeMode")]
        public Amazon.CertificateManager.AccountScopeMode AccountScope_Mode { get; set; }
        #endregion
        
        #region Parameter RegionalScope_Mode
        /// <summary>
        /// <para>
        /// How the Regions list is applied.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CertificateManager.RegionalScopeMode")]
        public Amazon.CertificateManager.RegionalScopeMode RegionalScope_Mode { get; set; }
        #endregion
        
        #region Parameter AccountScope_OrganizationalUnitId
        /// <summary>
        /// <para>
        /// The organizational units to include
        /// or exclude.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AccountScope_OrganizationalUnitIds")]
        public System.String[] AccountScope_OrganizationalUnitId { get; set; }
        #endregion
        
        #region Parameter RegionalScope_Region
        /// <summary>
        /// <para>
        /// The Regions to include or exclude. Required when
        /// Mode is INCLUDE or EXCLUDE, and not allowed when Mode is ALL_REGIONS.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RegionalScope_Regions")]
        public System.String[] RegionalScope_Region { get; set; }
        #endregion
        
        #region Parameter LifecycleManagement_Status
        /// <summary>
        /// <para>
        /// ENABLED turns Certificate actions for organizations
        /// on. DISABLED turns them off.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CertificateManager.LifecycleManagementStatus")]
        public Amazon.CertificateManager.LifecycleManagementStatus LifecycleManagement_Status { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// ENABLED turns collection on. DISABLED turns collection
        /// off and keeps an existing configuration. If the organization has an ACM plan, DISABLED
        /// instead ends the plan at the end of the billing period. Collection stays on until
        /// then, and the configuration's Status stays ENABLED. To see when the plan ends, read
        /// InventoryTierConfiguration.ScheduledChange with GetInventoryConfiguration. Certificate
        /// actions for organizations still turn off immediately. Without a plan, DISABLED turns
        /// collection off immediately. DISABLED cannot create the organization's first configuration.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.CertificateManager.InventoryStatus")]
        public Amazon.CertificateManager.InventoryStatus Status { get; set; }
        #endregion
        
        #region Parameter ExpiryNotification_TopicArn
        /// <summary>
        /// <para>
        /// The Amazon SNS topic to publish to. Set together
        /// with Channel.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ExpiryNotification_TopicArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Configuration'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CertificateManager.Model.PutInventoryConfigurationResponse).
        /// Specifying the name of a property of type Amazon.CertificateManager.Model.PutInventoryConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Configuration";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Status), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-ACMInventoryConfiguration (PutInventoryConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CertificateManager.Model.PutInventoryConfigurationResponse, WriteACMInventoryConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AccountScope_AccountId != null)
            {
                context.AccountScope_AccountId = new List<System.String>(this.AccountScope_AccountId);
            }
            context.AccountScope_Mode = this.AccountScope_Mode;
            #if MODULAR
            if (this.AccountScope_Mode == null && ParameterWasBound(nameof(this.AccountScope_Mode)))
            {
                WriteWarning("You are passing $null as a value for parameter AccountScope_Mode which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.AccountScope_OrganizationalUnitId != null)
            {
                context.AccountScope_OrganizationalUnitId = new List<System.String>(this.AccountScope_OrganizationalUnitId);
            }
            context.DataRetentionDay = this.DataRetentionDay;
            context.ExpiryNotification_Channel = this.ExpiryNotification_Channel;
            context.ExpiryNotification_Enabled = this.ExpiryNotification_Enabled;
            context.ExpiryNotification_Frequency = this.ExpiryNotification_Frequency;
            context.ExpiryNotification_LeadTimeDay = this.ExpiryNotification_LeadTimeDay;
            context.ExpiryNotification_TopicArn = this.ExpiryNotification_TopicArn;
            context.InventoryTier = this.InventoryTier;
            context.LifecycleManagement_Status = this.LifecycleManagement_Status;
            context.RegionalScope_Mode = this.RegionalScope_Mode;
            #if MODULAR
            if (this.RegionalScope_Mode == null && ParameterWasBound(nameof(this.RegionalScope_Mode)))
            {
                WriteWarning("You are passing $null as a value for parameter RegionalScope_Mode which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.RegionalScope_Region != null)
            {
                context.RegionalScope_Region = new List<System.String>(this.RegionalScope_Region);
            }
            context.Status = this.Status;
            #if MODULAR
            if (this.Status == null && ParameterWasBound(nameof(this.Status)))
            {
                WriteWarning("You are passing $null as a value for parameter Status which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.CertificateManager.Model.PutInventoryConfigurationRequest();
            
            
             // populate AccountScope
            var requestAccountScopeIsNull = true;
            request.AccountScope = new Amazon.CertificateManager.Model.AccountScope();
            List<System.String> requestAccountScope_accountScope_AccountId = null;
            if (cmdletContext.AccountScope_AccountId != null)
            {
                requestAccountScope_accountScope_AccountId = cmdletContext.AccountScope_AccountId;
            }
            if (requestAccountScope_accountScope_AccountId != null)
            {
                request.AccountScope.AccountIds = requestAccountScope_accountScope_AccountId;
                requestAccountScopeIsNull = false;
            }
            Amazon.CertificateManager.AccountScopeMode requestAccountScope_accountScope_Mode = null;
            if (cmdletContext.AccountScope_Mode != null)
            {
                requestAccountScope_accountScope_Mode = cmdletContext.AccountScope_Mode;
            }
            if (requestAccountScope_accountScope_Mode != null)
            {
                request.AccountScope.Mode = requestAccountScope_accountScope_Mode;
                requestAccountScopeIsNull = false;
            }
            List<System.String> requestAccountScope_accountScope_OrganizationalUnitId = null;
            if (cmdletContext.AccountScope_OrganizationalUnitId != null)
            {
                requestAccountScope_accountScope_OrganizationalUnitId = cmdletContext.AccountScope_OrganizationalUnitId;
            }
            if (requestAccountScope_accountScope_OrganizationalUnitId != null)
            {
                request.AccountScope.OrganizationalUnitIds = requestAccountScope_accountScope_OrganizationalUnitId;
                requestAccountScopeIsNull = false;
            }
             // determine if request.AccountScope should be set to null
            if (requestAccountScopeIsNull)
            {
                request.AccountScope = null;
            }
            if (cmdletContext.DataRetentionDay != null)
            {
                request.DataRetentionDays = cmdletContext.DataRetentionDay.Value;
            }
            
             // populate ExpiryNotification
            var requestExpiryNotificationIsNull = true;
            request.ExpiryNotification = new Amazon.CertificateManager.Model.InventoryExpiryNotification();
            Amazon.CertificateManager.InventoryNotificationChannel requestExpiryNotification_expiryNotification_Channel = null;
            if (cmdletContext.ExpiryNotification_Channel != null)
            {
                requestExpiryNotification_expiryNotification_Channel = cmdletContext.ExpiryNotification_Channel;
            }
            if (requestExpiryNotification_expiryNotification_Channel != null)
            {
                request.ExpiryNotification.Channel = requestExpiryNotification_expiryNotification_Channel;
                requestExpiryNotificationIsNull = false;
            }
            System.Boolean? requestExpiryNotification_expiryNotification_Enabled = null;
            if (cmdletContext.ExpiryNotification_Enabled != null)
            {
                requestExpiryNotification_expiryNotification_Enabled = cmdletContext.ExpiryNotification_Enabled.Value;
            }
            if (requestExpiryNotification_expiryNotification_Enabled != null)
            {
                request.ExpiryNotification.Enabled = requestExpiryNotification_expiryNotification_Enabled.Value;
                requestExpiryNotificationIsNull = false;
            }
            Amazon.CertificateManager.InventoryNotificationFrequency requestExpiryNotification_expiryNotification_Frequency = null;
            if (cmdletContext.ExpiryNotification_Frequency != null)
            {
                requestExpiryNotification_expiryNotification_Frequency = cmdletContext.ExpiryNotification_Frequency;
            }
            if (requestExpiryNotification_expiryNotification_Frequency != null)
            {
                request.ExpiryNotification.Frequency = requestExpiryNotification_expiryNotification_Frequency;
                requestExpiryNotificationIsNull = false;
            }
            System.Int32? requestExpiryNotification_expiryNotification_LeadTimeDay = null;
            if (cmdletContext.ExpiryNotification_LeadTimeDay != null)
            {
                requestExpiryNotification_expiryNotification_LeadTimeDay = cmdletContext.ExpiryNotification_LeadTimeDay.Value;
            }
            if (requestExpiryNotification_expiryNotification_LeadTimeDay != null)
            {
                request.ExpiryNotification.LeadTimeDays = requestExpiryNotification_expiryNotification_LeadTimeDay.Value;
                requestExpiryNotificationIsNull = false;
            }
            System.String requestExpiryNotification_expiryNotification_TopicArn = null;
            if (cmdletContext.ExpiryNotification_TopicArn != null)
            {
                requestExpiryNotification_expiryNotification_TopicArn = cmdletContext.ExpiryNotification_TopicArn;
            }
            if (requestExpiryNotification_expiryNotification_TopicArn != null)
            {
                request.ExpiryNotification.TopicArn = requestExpiryNotification_expiryNotification_TopicArn;
                requestExpiryNotificationIsNull = false;
            }
             // determine if request.ExpiryNotification should be set to null
            if (requestExpiryNotificationIsNull)
            {
                request.ExpiryNotification = null;
            }
            if (cmdletContext.InventoryTier != null)
            {
                request.InventoryTier = cmdletContext.InventoryTier;
            }
            
             // populate LifecycleManagement
            var requestLifecycleManagementIsNull = true;
            request.LifecycleManagement = new Amazon.CertificateManager.Model.LifecycleManagement();
            Amazon.CertificateManager.LifecycleManagementStatus requestLifecycleManagement_lifecycleManagement_Status = null;
            if (cmdletContext.LifecycleManagement_Status != null)
            {
                requestLifecycleManagement_lifecycleManagement_Status = cmdletContext.LifecycleManagement_Status;
            }
            if (requestLifecycleManagement_lifecycleManagement_Status != null)
            {
                request.LifecycleManagement.Status = requestLifecycleManagement_lifecycleManagement_Status;
                requestLifecycleManagementIsNull = false;
            }
             // determine if request.LifecycleManagement should be set to null
            if (requestLifecycleManagementIsNull)
            {
                request.LifecycleManagement = null;
            }
            
             // populate RegionalScope
            var requestRegionalScopeIsNull = true;
            request.RegionalScope = new Amazon.CertificateManager.Model.RegionalScope();
            Amazon.CertificateManager.RegionalScopeMode requestRegionalScope_regionalScope_Mode = null;
            if (cmdletContext.RegionalScope_Mode != null)
            {
                requestRegionalScope_regionalScope_Mode = cmdletContext.RegionalScope_Mode;
            }
            if (requestRegionalScope_regionalScope_Mode != null)
            {
                request.RegionalScope.Mode = requestRegionalScope_regionalScope_Mode;
                requestRegionalScopeIsNull = false;
            }
            List<System.String> requestRegionalScope_regionalScope_Region = null;
            if (cmdletContext.RegionalScope_Region != null)
            {
                requestRegionalScope_regionalScope_Region = cmdletContext.RegionalScope_Region;
            }
            if (requestRegionalScope_regionalScope_Region != null)
            {
                request.RegionalScope.Regions = requestRegionalScope_regionalScope_Region;
                requestRegionalScopeIsNull = false;
            }
             // determine if request.RegionalScope should be set to null
            if (requestRegionalScopeIsNull)
            {
                request.RegionalScope = null;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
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
        
        private Amazon.CertificateManager.Model.PutInventoryConfigurationResponse CallAWSServiceOperation(IAmazonCertificateManager client, Amazon.CertificateManager.Model.PutInventoryConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Certificate Manager", "PutInventoryConfiguration");
            try
            {
                return client.PutInventoryConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> AccountScope_AccountId { get; set; }
            public Amazon.CertificateManager.AccountScopeMode AccountScope_Mode { get; set; }
            public List<System.String> AccountScope_OrganizationalUnitId { get; set; }
            public System.Int32? DataRetentionDay { get; set; }
            public Amazon.CertificateManager.InventoryNotificationChannel ExpiryNotification_Channel { get; set; }
            public System.Boolean? ExpiryNotification_Enabled { get; set; }
            public Amazon.CertificateManager.InventoryNotificationFrequency ExpiryNotification_Frequency { get; set; }
            public System.Int32? ExpiryNotification_LeadTimeDay { get; set; }
            public System.String ExpiryNotification_TopicArn { get; set; }
            public Amazon.CertificateManager.InventoryTier InventoryTier { get; set; }
            public Amazon.CertificateManager.LifecycleManagementStatus LifecycleManagement_Status { get; set; }
            public Amazon.CertificateManager.RegionalScopeMode RegionalScope_Mode { get; set; }
            public List<System.String> RegionalScope_Region { get; set; }
            public Amazon.CertificateManager.InventoryStatus Status { get; set; }
            public System.Func<Amazon.CertificateManager.Model.PutInventoryConfigurationResponse, WriteACMInventoryConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Configuration;
        }
        
    }
}
