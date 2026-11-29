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
using Amazon.CloudWatchOmni;
using Amazon.CloudWatchOmni.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CWOM
{
    /// <summary>
    /// Creates or updates the intelligence configuration for the calling account in the current
    /// Region. The account is the account of the caller's credentials; the request does not
    /// name it. Set intelligenceEnabled to true to enable Observations, or to false to disable
    /// it. A request that sets no setting fails with ValidationException. Each setting that
    /// the request sends replaces the stored value, and each setting that it omits stays
    /// unchanged. An automatic-investigation entry for the stored integration sent without
    /// minimumSeverity keeps the stored minimumSeverity. The service does not check whether
    /// the configuration changed after the caller last read it. The request carries no version,
    /// so a request based on an earlier GetIntelligenceConfiguration response replaces any
    /// change saved after that read, and no error is returned. One exception is a notification
    /// target sent with a targetId that is no longer stored, for example because another
    /// save removed it, which fails with ValidationException. ConflictException means only
    /// that another update was saved while this request was being processed, after the service
    /// read the configuration for this request and before it saved the result. The service
    /// checks for such a change to the notification targets when the request carries notificationTargets,
    /// to the automatic-investigation entries when it carries autoInvestigations, and to
    /// the KMS key when it sets a new key or removes the key. A request that adds a notification
    /// target or changes its filter also fails with ConflictException if Observations is
    /// turned off while the request is being processed. Other updates saved while the request
    /// is being processed can also cause ConflictException. When the request fails with ConflictException,
    /// nothing is saved. To lower the chance of replacing another caller's change, call GetIntelligenceConfiguration
    /// right before saving, and omit each setting that you do not mean to change. The service
    /// does not use clientToken to recognize a retry, so a retried request is processed again
    /// like a new one (see clientToken).
    /// </summary>
    [Cmdlet("Write", "CWOMIntelligenceConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse")]
    [AWSCmdlet("Calls the CloudWatch Omni PutIntelligenceConfiguration API operation.", Operation = new[] {"PutIntelligenceConfiguration"}, SelectReturnType = typeof(Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse))]
    [AWSCmdletOutput("Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse",
        "This cmdlet returns an Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse object containing multiple properties."
    )]
    public partial class WriteCWOMIntelligenceConfigurationCmdlet : AmazonCloudWatchOmniClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AutoInvestigation
        /// <summary>
        /// <para>
        /// The automatic-investigation entries
        /// for the account in this Region. Omit it to leave the stored entries unchanged, send
        /// an empty list to turn automatic investigations off, and send any other list to replace
        /// the stored entries in full. An entry for the stored integration sent without minimumSeverity
        /// keeps the stored minimumSeverity. Each entry names the ARN of an active AWS DevOps
        /// Agent integration in the account and Region. For each entry that the request adds,
        /// or whose integration or effective minimumSeverity it changes, the caller needs permission
        /// to view and to invoke that integration. At most one entry is accepted, and it covers
        /// the entire account. If any check fails, the request fails and nothing is stored. If
        /// the stored entries change while the request is being saved, the request fails with
        /// ConflictException and nothing is stored, so the caller reads the configuration again
        /// and retries. There is no version member to send for these entries: the service compares
        /// against the entries it read for this request. Observations is in preview release and
        /// is subject to change.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AutoInvestigations")]
        public Amazon.CloudWatchOmni.Model.AutoInvestigationEntry[] AutoInvestigation { get; set; }
        #endregion
        
        #region Parameter IntelligenceEnabled
        /// <summary>
        /// <para>
        /// Whether to enable Observations, which
        /// detects anomalies and correlates them into observations, for the calling account.
        /// Set it to true to enable and to false to disable. Observations is in preview release
        /// and is subject to change.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? IntelligenceEnabled { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// Optional KMS key ARN to configure customer-managed
        /// encryption for anomaly data. The key must be in the calling account and in the current
        /// Region. A key in another account or another Region fails with ValidationException
        /// and nothing is saved.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter NotificationTarget
        /// <summary>
        /// <para>
        /// The destinations Intelligence notifications
        /// are sent to. Omit it to leave the stored targets unchanged, send an empty list to
        /// remove all targets, and send any other list to replace the stored list in full. Send
        /// a new entry without a targetId; the service assigns one. For an existing entry, echo
        /// its targetId and its target, including metadata, unchanged; its filter may change.
        /// Every write that changes the list re-validates all of its targets, and if any target
        /// fails, the request fails with ValidationException and nothing is stored. A save that
        /// adds a target, or changes the filter of a stored target, needs Intelligence already
        /// enabled on the account and not turned off by the same request, permission to view
        /// observations (cloudwatch:ListObservations), and kms:Decrypt on the configuration's
        /// customer managed key when one is set. A save that adds a slack or pagerduty target,
        /// or changes its filter, also needs cloudwatch:InvokeIntegration on its integration.
        /// A save that adds an sns target also needs sns:GetTopicAttributes on its topic. Removing
        /// targets and sending an empty list need none of these. The list replaces the targets
        /// stored when the service reads the configuration for this request, so of two requests
        /// that change the targets one after the other, the later one replaces the list the earlier
        /// one saved. If the stored targets change while the request is being saved, the request
        /// fails with ConflictException and nothing is stored, so the caller reads the configuration
        /// again and retries. There is no version member to send for the targets: the service
        /// compares against the targets it read for this request. Observations is in preview
        /// release and is subject to change.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NotificationTargets")]
        public Amazon.CloudWatchOmni.Model.IntelligenceNotificationTargetEntry[] NotificationTarget { get; set; }
        #endregion
        
        #region Parameter RemoveKmsKey
        /// <summary>
        /// <para>
        /// Set to true to disassociate the configured
        /// KMS key. Mutually exclusive with kmsKeyArn; the service returns ValidationException
        /// if both are provided.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? RemoveKmsKey { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// A token that identifies the request: 1 to
        /// 64 printable ASCII characters, with no spaces. For this operation, the token does
        /// not make a retry safe: the service checks only its format, and does not store the
        /// token or compare it with earlier requests, so a request sent again with the same token
        /// is processed again as a new request, not answered with the first result. Sending the
        /// same settings again saves them again, and a notification target sent without a targetId
        /// is added again with a new targetId. A retry fails with ConflictException only if another
        /// update of the configuration is saved while the retry is being processed. To find out
        /// whether an earlier attempt was saved, call GetIntelligenceConfiguration.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse).
        /// Specifying the name of a property of type Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.KmsKeyArn), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-CWOMIntelligenceConfiguration (PutIntelligenceConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse, WriteCWOMIntelligenceConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AutoInvestigation != null)
            {
                context.AutoInvestigation = new List<Amazon.CloudWatchOmni.Model.AutoInvestigationEntry>(this.AutoInvestigation);
            }
            context.ClientToken = this.ClientToken;
            context.IntelligenceEnabled = this.IntelligenceEnabled;
            context.KmsKeyArn = this.KmsKeyArn;
            if (this.NotificationTarget != null)
            {
                context.NotificationTarget = new List<Amazon.CloudWatchOmni.Model.IntelligenceNotificationTargetEntry>(this.NotificationTarget);
            }
            context.RemoveKmsKey = this.RemoveKmsKey;
            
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
            var request = new Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationRequest();
            
            if (cmdletContext.AutoInvestigation != null)
            {
                request.AutoInvestigations = cmdletContext.AutoInvestigation;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.IntelligenceEnabled != null)
            {
                request.IntelligenceEnabled = cmdletContext.IntelligenceEnabled.Value;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.NotificationTarget != null)
            {
                request.NotificationTargets = cmdletContext.NotificationTarget;
            }
            if (cmdletContext.RemoveKmsKey != null)
            {
                request.RemoveKmsKey = cmdletContext.RemoveKmsKey.Value;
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
        
        private Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse CallAWSServiceOperation(IAmazonCloudWatchOmni client, Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "CloudWatch Omni", "PutIntelligenceConfiguration");
            try
            {
                return client.PutIntelligenceConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.CloudWatchOmni.Model.AutoInvestigationEntry> AutoInvestigation { get; set; }
            public System.String ClientToken { get; set; }
            public System.Boolean? IntelligenceEnabled { get; set; }
            public System.String KmsKeyArn { get; set; }
            public List<Amazon.CloudWatchOmni.Model.IntelligenceNotificationTargetEntry> NotificationTarget { get; set; }
            public System.Boolean? RemoveKmsKey { get; set; }
            public System.Func<Amazon.CloudWatchOmni.Model.PutIntelligenceConfigurationResponse, WriteCWOMIntelligenceConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
