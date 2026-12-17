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
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.CWL
{
    /// <summary>
    /// Creates or updates a subscription filter and associates it with the specified log
    /// group. With subscription filters, you can subscribe to a real-time stream of log events
    /// ingested through <a href="https://docs.aws.amazon.com/AmazonCloudWatchLogs/latest/APIReference/API_PutLogEvents.html">PutLogEvents</a>
    /// and have them delivered to a specific destination. CloudWatch Logs Base64 encodes
    /// log events and compresses them with the GZIP format before it sends them to an Amazon
    /// Web Services destination. For an OpenTelemetry Protocol (OTLP) endpoint, CloudWatch
    /// Logs sends OTLP protobuf payloads compressed with the GZIP format.
    /// 
    ///  
    /// <para>
    /// The following destinations are supported for subscription filters:
    /// </para><ul><li><para>
    /// An Amazon Kinesis data stream belonging to the same account as the subscription filter,
    /// for same-account delivery.
    /// </para></li><li><para>
    /// A logical destination created with <a href="https://docs.aws.amazon.com/AmazonCloudWatchLogs/latest/APIReference/API_PutDestination.html">PutDestination</a>
    /// that belongs to a different account, for cross-account delivery. We currently support
    /// Kinesis Data Streams and Firehose as logical destinations.
    /// </para></li><li><para>
    /// An Amazon Kinesis Data Firehose delivery stream that belongs to the same account as
    /// the subscription filter, for same-account delivery.
    /// </para></li><li><para>
    /// An Lambda function that belongs to the same account as the subscription filter, for
    /// same-account delivery.
    /// </para></li><li><para>
    /// An HTTPS endpoint that accepts OpenTelemetry Protocol (OTLP) data, such as a third-party
    /// observability platform. Specify it with <c>otlpDestination</c> instead of <c>destinationArn</c>.
    /// </para></li></ul><para>
    /// Each log group can have up to five subscription filters associated with it. If you
    /// are updating an existing filter, you must specify the correct name in <c>filterName</c>.
    /// 
    /// </para><para>
    /// Using regular expressions in filter patterns is supported. For these filters, there
    /// is a quota of two regular expression patterns within a single filter pattern. There
    /// is also a quota of five regular expression patterns per log group. For more information
    /// about using regular expressions in filter patterns, see <a href="https://docs.aws.amazon.com/AmazonCloudWatch/latest/logs/FilterAndPatternSyntax.html">
    /// Filter pattern syntax for metric filters, subscription filters, filter log events,
    /// and Live Tail</a>.
    /// </para><para>
    /// To perform a <c>PutSubscriptionFilter</c> operation for any destination except a Lambda
    /// function or an OTLP endpoint, you must also have the <c>iam:PassRole</c> permission.
    /// For an OTLP endpoint, you don't need <c>iam:PassRole</c>. Instead, you must also have
    /// permission to read the secret referenced in <c>otlpDestination</c>: <c>secretsmanager:GetSecretValue</c>
    /// on the secret and <c>kms:Decrypt</c> on its key. If you can't read the secret, the
    /// request fails with <c>AccessDeniedException</c>.
    /// </para>
    /// </summary>
    [Cmdlet("Write", "CWLSubscriptionFilter", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Amazon CloudWatch Logs PutSubscriptionFilter API operation.", Operation = new[] {"PutSubscriptionFilter"}, SelectReturnType = typeof(Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse))]
    [AWSCmdletOutput("None or Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse) be returned by specifying '-Select *'."
    )]
    public partial class WriteCWLSubscriptionFilterCmdlet : AmazonCloudWatchLogsClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ApplyOnTransformedLog
        /// <summary>
        /// <para>
        /// <para>This parameter is valid only for log groups that have an active log transformer. For
        /// more information about log transformers, see <a href="https://docs.aws.amazon.com/AmazonCloudWatchLogs/latest/APIReference/API_PutTransformer.html">PutTransformer</a>.</para><para>If the log group uses either a log-group level or account-level transformer, and you
        /// specify <c>true</c>, the subscription filter will be applied on the transformed version
        /// of the log events instead of the original ingested log events.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ApplyOnTransformedLogs")]
        public System.Boolean? ApplyOnTransformedLog { get; set; }
        #endregion
        
        #region Parameter DestinationArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the destination to deliver matching log events to. You must specify exactly
        /// one of <c>destinationArn</c> and <c>otlpDestination</c>. The supported destinations
        /// for <c>destinationArn</c> are:</para><ul><li><para>An Amazon Kinesis stream belonging to the same account as the subscription filter,
        /// for same-account delivery.</para></li><li><para>A logical destination (specified using an ARN) belonging to a different account, for
        /// cross-account delivery.</para><para>If you're setting up a cross-account subscription, the destination must have an IAM
        /// policy associated with it. The IAM policy must allow the sender to send logs to the
        /// destination. For more information, see <a href="https://docs.aws.amazon.com/AmazonCloudWatchLogs/latest/APIReference/API_PutDestinationPolicy.html">PutDestinationPolicy</a>.</para></li><li><para>A Kinesis Data Firehose delivery stream belonging to the same account as the subscription
        /// filter, for same-account delivery.</para></li><li><para>A Lambda function belonging to the same account as the subscription filter, for same-account
        /// delivery.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DestinationArn { get; set; }
        #endregion
        
        #region Parameter Distribution
        /// <summary>
        /// <para>
        /// <para>The method used to distribute log data to the destination. By default, log data is
        /// grouped by log stream, but the grouping can be set to random for a more even distribution.
        /// This property is only applicable when the destination is an Amazon Kinesis data stream.
        /// It is ignored with <c>otlpDestination</c>. </para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.CloudWatchLogs.Distribution")]
        public Amazon.CloudWatchLogs.Distribution Distribution { get; set; }
        #endregion
        
        #region Parameter EmitSystemField
        /// <summary>
        /// <para>
        /// <para>A list of system fields to include in the log events sent to the subscription destination.
        /// Valid values are <c>@aws.account</c>, <c>@aws.region</c>, and <c>@source.log</c>.
        /// These fields provide source information for centralized log data in the forwarded
        /// payload. Don't specify <c>emitSystemFields</c> with <c>otlpDestination</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EmitSystemFields")]
        public System.String[] EmitSystemField { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Endpoint
        /// <summary>
        /// <para>
        /// <para>The base HTTPS URL of the OTLP endpoint. CloudWatch Logs appends <c>/v1/logs</c> for
        /// logs and <c>/v1/traces</c> for traces. If you also specify <c>logsEndpoint</c> or
        /// <c>tracesEndpoint</c>, that URL is used for its signal instead.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_Endpoint { get; set; }
        #endregion
        
        #region Parameter FieldSelectionCriterion
        /// <summary>
        /// <para>
        /// <para>A filter expression that specifies which log events should be processed by this subscription
        /// filter based on system fields such as source account and source region. Uses selection
        /// criteria syntax with operators like <c>=</c>, <c>!=</c>, <c>AND</c>, <c>OR</c>, <c>IN</c>,
        /// <c>NOT IN</c>. Example: <c>@aws.region NOT IN ["cn-north-1"]</c> or <c>@aws.account
        /// = "123456789012" AND @aws.region = "us-east-1"</c>. Maximum length: 2000 characters.</para><para>With <c>otlpDestination</c>, you can also select on <c>@data_format</c>. For example,
        /// <c>@data_format = "AWS-OTEL-TRACE-V1"</c> delivers only spans, and <c>@data_format
        /// != "AWS-OTEL-TRACE-V1"</c> delivers only log events. You can't use <c>@data_format</c>
        /// with <c>destinationArn</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("FieldSelectionCriteria")]
        public System.String FieldSelectionCriterion { get; set; }
        #endregion
        
        #region Parameter FilterName
        /// <summary>
        /// <para>
        /// <para>A name for the subscription filter. If you are updating an existing filter, you must
        /// specify the correct name in <c>filterName</c>. To find the name of the filter currently
        /// associated with a log group, use <a href="https://docs.aws.amazon.com/AmazonCloudWatchLogs/latest/APIReference/API_DescribeSubscriptionFilters.html">DescribeSubscriptionFilters</a>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 1, ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(Position = 1, ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String FilterName { get; set; }
        #endregion
        
        #region Parameter FilterPattern
        /// <summary>
        /// <para>
        /// <para>A filter pattern for subscribing to a filtered stream of log events.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 2, ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(Position = 2, ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String FilterPattern { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Authentication_ApiKey_HeaderName
        /// <summary>
        /// <para>
        /// <para>The name of the HTTP header that carries the API key. The name can't start with <c>x-amz-</c>
        /// or <c>proxy-</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_Authentication_ApiKey_HeaderName { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Header
        /// <summary>
        /// <para>
        /// <para>Up to 20 additional HTTP headers to send with every request, for example vendor-specific
        /// settings. Header names can't be standard HTTP header names, can't start with <c>x-amz-</c>
        /// or <c>proxy-</c>, and can't be the header that <c>authentication</c> sets. Don't use
        /// headers for credentials. Use <c>authentication</c> instead.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("OtlpDestination_Headers")]
        public System.Collections.Hashtable OtlpDestination_Header { get; set; }
        #endregion
        
        #region Parameter LogGroupName
        /// <summary>
        /// <para>
        /// <para>The name of the log group.</para>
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
        public System.String LogGroupName { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_LogsEndpoint
        /// <summary>
        /// <para>
        /// <para>The full HTTPS URL to send logs to. CloudWatch Logs uses this URL exactly as given.
        /// If you specify both <c>endpoint</c> and <c>logsEndpoint</c>, logs are sent to <c>logsEndpoint</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_LogsEndpoint { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_MaxPayloadSizeInByte
        /// <summary>
        /// <para>
        /// <para>The maximum uncompressed size, in bytes, of the body of one request to the endpoint.
        /// Valid values are from 65,536 to 4,194,304. The default is 1,048,576.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("OtlpDestination_MaxPayloadSizeInBytes")]
        public System.Int32? OtlpDestination_MaxPayloadSizeInByte { get; set; }
        #endregion
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// <para>The ARN of an IAM role that grants CloudWatch Logs permissions to deliver ingested
        /// log events to the destination stream. You don't need to provide the ARN when you are
        /// working with a logical destination for cross-account delivery. Don't specify <c>roleArn</c>
        /// with <c>otlpDestination</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RoleArn { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Authentication_ApiKey_SecretArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the Secrets Manager secret whose value is the API key, exactly as the endpoint
        /// expects it.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_Authentication_ApiKey_SecretArn { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Authentication_BearerToken_SecretArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the Secrets Manager secret whose value is the bearer token.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_Authentication_BearerToken_SecretArn { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Authentication_HttpBasic_SecretArn
        /// <summary>
        /// <para>
        /// <para>The ARN of the Secrets Manager secret whose value is the password.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_Authentication_HttpBasic_SecretArn { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_TracesEndpoint
        /// <summary>
        /// <para>
        /// <para>The full HTTPS URL to send traces to. CloudWatch Logs uses this URL exactly as given.
        /// If you specify both <c>endpoint</c> and <c>tracesEndpoint</c>, traces are sent to
        /// <c>tracesEndpoint</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_TracesEndpoint { get; set; }
        #endregion
        
        #region Parameter OtlpDestination_Authentication_HttpBasic_Username
        /// <summary>
        /// <para>
        /// <para>The user name for HTTP basic authentication. The user name can't contain a colon (<c>:</c>).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String OtlpDestination_Authentication_HttpBasic_Username { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse).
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.LogGroupName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-CWLSubscriptionFilter (PutSubscriptionFilter)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse, WriteCWLSubscriptionFilterCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ApplyOnTransformedLog = this.ApplyOnTransformedLog;
            context.DestinationArn = this.DestinationArn;
            context.Distribution = this.Distribution;
            if (this.EmitSystemField != null)
            {
                context.EmitSystemField = new List<System.String>(this.EmitSystemField);
            }
            context.FieldSelectionCriterion = this.FieldSelectionCriterion;
            context.FilterName = this.FilterName;
            #if MODULAR
            if (this.FilterName == null && ParameterWasBound(nameof(this.FilterName)))
            {
                WriteWarning("You are passing $null as a value for parameter FilterName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.FilterPattern = this.FilterPattern;
            #if MODULAR
            if (this.FilterPattern == null && ParameterWasBound(nameof(this.FilterPattern)))
            {
                WriteWarning("You are passing $null as a value for parameter FilterPattern which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.LogGroupName = this.LogGroupName;
            #if MODULAR
            if (this.LogGroupName == null && ParameterWasBound(nameof(this.LogGroupName)))
            {
                WriteWarning("You are passing $null as a value for parameter LogGroupName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.OtlpDestination_Authentication_ApiKey_HeaderName = this.OtlpDestination_Authentication_ApiKey_HeaderName;
            context.OtlpDestination_Authentication_ApiKey_SecretArn = this.OtlpDestination_Authentication_ApiKey_SecretArn;
            context.OtlpDestination_Authentication_BearerToken_SecretArn = this.OtlpDestination_Authentication_BearerToken_SecretArn;
            context.OtlpDestination_Authentication_HttpBasic_SecretArn = this.OtlpDestination_Authentication_HttpBasic_SecretArn;
            context.OtlpDestination_Authentication_HttpBasic_Username = this.OtlpDestination_Authentication_HttpBasic_Username;
            context.OtlpDestination_Endpoint = this.OtlpDestination_Endpoint;
            if (this.OtlpDestination_Header != null)
            {
                context.OtlpDestination_Header = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.OtlpDestination_Header.Keys)
                {
                    context.OtlpDestination_Header.Add((String)hashKey, (System.String)(this.OtlpDestination_Header[hashKey]));
                }
            }
            context.OtlpDestination_LogsEndpoint = this.OtlpDestination_LogsEndpoint;
            context.OtlpDestination_MaxPayloadSizeInByte = this.OtlpDestination_MaxPayloadSizeInByte;
            context.OtlpDestination_TracesEndpoint = this.OtlpDestination_TracesEndpoint;
            context.RoleArn = this.RoleArn;
            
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
            var request = new Amazon.CloudWatchLogs.Model.PutSubscriptionFilterRequest();
            
            if (cmdletContext.ApplyOnTransformedLog != null)
            {
                request.ApplyOnTransformedLogs = cmdletContext.ApplyOnTransformedLog.Value;
            }
            if (cmdletContext.DestinationArn != null)
            {
                request.DestinationArn = cmdletContext.DestinationArn;
            }
            if (cmdletContext.Distribution != null)
            {
                request.Distribution = cmdletContext.Distribution;
            }
            if (cmdletContext.EmitSystemField != null)
            {
                request.EmitSystemFields = cmdletContext.EmitSystemField;
            }
            if (cmdletContext.FieldSelectionCriterion != null)
            {
                request.FieldSelectionCriteria = cmdletContext.FieldSelectionCriterion;
            }
            if (cmdletContext.FilterName != null)
            {
                request.FilterName = cmdletContext.FilterName;
            }
            if (cmdletContext.FilterPattern != null)
            {
                request.FilterPattern = cmdletContext.FilterPattern;
            }
            if (cmdletContext.LogGroupName != null)
            {
                request.LogGroupName = cmdletContext.LogGroupName;
            }
            
             // populate OtlpDestination
            var requestOtlpDestinationIsNull = true;
            request.OtlpDestination = new Amazon.CloudWatchLogs.Model.OtlpDestinationConfiguration();
            System.String requestOtlpDestination_otlpDestination_Endpoint = null;
            if (cmdletContext.OtlpDestination_Endpoint != null)
            {
                requestOtlpDestination_otlpDestination_Endpoint = cmdletContext.OtlpDestination_Endpoint;
            }
            if (requestOtlpDestination_otlpDestination_Endpoint != null)
            {
                request.OtlpDestination.Endpoint = requestOtlpDestination_otlpDestination_Endpoint;
                requestOtlpDestinationIsNull = false;
            }
            Dictionary<System.String, System.String> requestOtlpDestination_otlpDestination_Header = null;
            if (cmdletContext.OtlpDestination_Header != null)
            {
                requestOtlpDestination_otlpDestination_Header = cmdletContext.OtlpDestination_Header;
            }
            if (requestOtlpDestination_otlpDestination_Header != null)
            {
                request.OtlpDestination.Headers = requestOtlpDestination_otlpDestination_Header;
                requestOtlpDestinationIsNull = false;
            }
            System.String requestOtlpDestination_otlpDestination_LogsEndpoint = null;
            if (cmdletContext.OtlpDestination_LogsEndpoint != null)
            {
                requestOtlpDestination_otlpDestination_LogsEndpoint = cmdletContext.OtlpDestination_LogsEndpoint;
            }
            if (requestOtlpDestination_otlpDestination_LogsEndpoint != null)
            {
                request.OtlpDestination.LogsEndpoint = requestOtlpDestination_otlpDestination_LogsEndpoint;
                requestOtlpDestinationIsNull = false;
            }
            System.Int32? requestOtlpDestination_otlpDestination_MaxPayloadSizeInByte = null;
            if (cmdletContext.OtlpDestination_MaxPayloadSizeInByte != null)
            {
                requestOtlpDestination_otlpDestination_MaxPayloadSizeInByte = cmdletContext.OtlpDestination_MaxPayloadSizeInByte.Value;
            }
            if (requestOtlpDestination_otlpDestination_MaxPayloadSizeInByte != null)
            {
                request.OtlpDestination.MaxPayloadSizeInBytes = requestOtlpDestination_otlpDestination_MaxPayloadSizeInByte.Value;
                requestOtlpDestinationIsNull = false;
            }
            System.String requestOtlpDestination_otlpDestination_TracesEndpoint = null;
            if (cmdletContext.OtlpDestination_TracesEndpoint != null)
            {
                requestOtlpDestination_otlpDestination_TracesEndpoint = cmdletContext.OtlpDestination_TracesEndpoint;
            }
            if (requestOtlpDestination_otlpDestination_TracesEndpoint != null)
            {
                request.OtlpDestination.TracesEndpoint = requestOtlpDestination_otlpDestination_TracesEndpoint;
                requestOtlpDestinationIsNull = false;
            }
            Amazon.CloudWatchLogs.Model.HttpAuthentication requestOtlpDestination_otlpDestination_Authentication = null;
            
             // populate Authentication
            var requestOtlpDestination_otlpDestination_AuthenticationIsNull = true;
            requestOtlpDestination_otlpDestination_Authentication = new Amazon.CloudWatchLogs.Model.HttpAuthentication();
            Amazon.CloudWatchLogs.Model.BearerTokenAuthentication requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken = null;
            
             // populate BearerToken
            var requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerTokenIsNull = true;
            requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken = new Amazon.CloudWatchLogs.Model.BearerTokenAuthentication();
            System.String requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken_otlpDestination_Authentication_BearerToken_SecretArn = null;
            if (cmdletContext.OtlpDestination_Authentication_BearerToken_SecretArn != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken_otlpDestination_Authentication_BearerToken_SecretArn = cmdletContext.OtlpDestination_Authentication_BearerToken_SecretArn;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken_otlpDestination_Authentication_BearerToken_SecretArn != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken.SecretArn = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken_otlpDestination_Authentication_BearerToken_SecretArn;
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerTokenIsNull = false;
            }
             // determine if requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken should be set to null
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerTokenIsNull)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken = null;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken != null)
            {
                requestOtlpDestination_otlpDestination_Authentication.BearerToken = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_BearerToken;
                requestOtlpDestination_otlpDestination_AuthenticationIsNull = false;
            }
            Amazon.CloudWatchLogs.Model.ApiKeyAuthentication requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey = null;
            
             // populate ApiKey
            var requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKeyIsNull = true;
            requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey = new Amazon.CloudWatchLogs.Model.ApiKeyAuthentication();
            System.String requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_HeaderName = null;
            if (cmdletContext.OtlpDestination_Authentication_ApiKey_HeaderName != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_HeaderName = cmdletContext.OtlpDestination_Authentication_ApiKey_HeaderName;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_HeaderName != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey.HeaderName = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_HeaderName;
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKeyIsNull = false;
            }
            System.String requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_SecretArn = null;
            if (cmdletContext.OtlpDestination_Authentication_ApiKey_SecretArn != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_SecretArn = cmdletContext.OtlpDestination_Authentication_ApiKey_SecretArn;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_SecretArn != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey.SecretArn = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey_otlpDestination_Authentication_ApiKey_SecretArn;
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKeyIsNull = false;
            }
             // determine if requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey should be set to null
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKeyIsNull)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey = null;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey != null)
            {
                requestOtlpDestination_otlpDestination_Authentication.ApiKey = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_ApiKey;
                requestOtlpDestination_otlpDestination_AuthenticationIsNull = false;
            }
            Amazon.CloudWatchLogs.Model.HttpBasicAuthentication requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic = null;
            
             // populate HttpBasic
            var requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasicIsNull = true;
            requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic = new Amazon.CloudWatchLogs.Model.HttpBasicAuthentication();
            System.String requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_SecretArn = null;
            if (cmdletContext.OtlpDestination_Authentication_HttpBasic_SecretArn != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_SecretArn = cmdletContext.OtlpDestination_Authentication_HttpBasic_SecretArn;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_SecretArn != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic.SecretArn = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_SecretArn;
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasicIsNull = false;
            }
            System.String requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_Username = null;
            if (cmdletContext.OtlpDestination_Authentication_HttpBasic_Username != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_Username = cmdletContext.OtlpDestination_Authentication_HttpBasic_Username;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_Username != null)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic.Username = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic_otlpDestination_Authentication_HttpBasic_Username;
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasicIsNull = false;
            }
             // determine if requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic should be set to null
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasicIsNull)
            {
                requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic = null;
            }
            if (requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic != null)
            {
                requestOtlpDestination_otlpDestination_Authentication.HttpBasic = requestOtlpDestination_otlpDestination_Authentication_otlpDestination_Authentication_HttpBasic;
                requestOtlpDestination_otlpDestination_AuthenticationIsNull = false;
            }
             // determine if requestOtlpDestination_otlpDestination_Authentication should be set to null
            if (requestOtlpDestination_otlpDestination_AuthenticationIsNull)
            {
                requestOtlpDestination_otlpDestination_Authentication = null;
            }
            if (requestOtlpDestination_otlpDestination_Authentication != null)
            {
                request.OtlpDestination.Authentication = requestOtlpDestination_otlpDestination_Authentication;
                requestOtlpDestinationIsNull = false;
            }
             // determine if request.OtlpDestination should be set to null
            if (requestOtlpDestinationIsNull)
            {
                request.OtlpDestination = null;
            }
            if (cmdletContext.RoleArn != null)
            {
                request.RoleArn = cmdletContext.RoleArn;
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
        
        private Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse CallAWSServiceOperation(IAmazonCloudWatchLogs client, Amazon.CloudWatchLogs.Model.PutSubscriptionFilterRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon CloudWatch Logs", "PutSubscriptionFilter");
            try
            {
                return client.PutSubscriptionFilterAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.Boolean? ApplyOnTransformedLog { get; set; }
            public System.String DestinationArn { get; set; }
            public Amazon.CloudWatchLogs.Distribution Distribution { get; set; }
            public List<System.String> EmitSystemField { get; set; }
            public System.String FieldSelectionCriterion { get; set; }
            public System.String FilterName { get; set; }
            public System.String FilterPattern { get; set; }
            public System.String LogGroupName { get; set; }
            public System.String OtlpDestination_Authentication_ApiKey_HeaderName { get; set; }
            public System.String OtlpDestination_Authentication_ApiKey_SecretArn { get; set; }
            public System.String OtlpDestination_Authentication_BearerToken_SecretArn { get; set; }
            public System.String OtlpDestination_Authentication_HttpBasic_SecretArn { get; set; }
            public System.String OtlpDestination_Authentication_HttpBasic_Username { get; set; }
            public System.String OtlpDestination_Endpoint { get; set; }
            public Dictionary<System.String, System.String> OtlpDestination_Header { get; set; }
            public System.String OtlpDestination_LogsEndpoint { get; set; }
            public System.Int32? OtlpDestination_MaxPayloadSizeInByte { get; set; }
            public System.String OtlpDestination_TracesEndpoint { get; set; }
            public System.String RoleArn { get; set; }
            public System.Func<Amazon.CloudWatchLogs.Model.PutSubscriptionFilterResponse, WriteCWLSubscriptionFilterCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
