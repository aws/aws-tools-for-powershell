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
using Amazon.S3Vectors;
using Amazon.S3Vectors.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.S3V
{
    /// <summary>
    /// Sets, updates, or removes the server access logging configuration for a vector bucket.
    /// When logging is enabled, Amazon S3 delivers a record of the requests made to the vector
    /// bucket and its vector indexes to the target general purpose bucket that you specify.
    /// To disable logging, call this operation with an empty <c>vectorBucketLoggingStatus</c>.
    /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-vectors-server-logs.html">Server
    /// access logging for vector buckets</a> in the <i>Amazon Simple Storage Service User
    /// Guide</i>.
    /// 
    ///  
    /// <para>
    /// To specify the vector bucket, use either the vector bucket name or the vector bucket
    /// Amazon Resource Name (ARN).
    /// </para><para>
    /// When you enable or update logging, <c>PutVectorBucketLogging</c> checks that the target
    /// bucket is in the same Amazon Web Services Region and owned by the same Amazon Web
    /// Services account as the vector bucket, doesn't use SSE-KMS or DSSE-KMS default encryption,
    /// and doesn't have S3 Object Lock enabled. If a check fails, the request returns a <c>ValidationException</c>
    /// that identifies the failed requirement.
    /// </para><dl><dt>Permissions</dt><dd><para>
    /// You must have the <c>s3vectors:PutVectorBucketLogging</c> permission to use this operation.
    /// </para><para>
    /// To enable or update logging, you also need the <c>s3:ListBucket</c>, <c>s3:GetBucketLocation</c>,
    /// <c>s3:GetEncryptionConfiguration</c>, and <c>s3:GetBucketObjectLockConfiguration</c>
    /// permissions on the target bucket. S3 Vectors uses your permissions to check the target
    /// bucket requirements.
    /// </para><para>
    /// To deliver logs, the target bucket must have a bucket policy that grants <c>s3:PutObject</c>
    /// to the logging service principal (<c>logging.s3.amazonaws.com</c>). If you enable
    /// logging with the Amazon Web Services SDKs, the Amazon Web Services CLI, or the S3
    /// Vectors API, you must add this bucket policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-vectors-server-logs.html">Server
    /// access logging for vector buckets</a> in the <i>Amazon Simple Storage Service User
    /// Guide</i>.
    /// </para></dd></dl>
    /// </summary>
    [Cmdlet("Write", "S3VVectorBucketLogging", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("None")]
    [AWSCmdlet("Calls the Amazon S3 Vectors PutVectorBucketLogging API operation.", Operation = new[] {"PutVectorBucketLogging"}, SelectReturnType = typeof(Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse))]
    [AWSCmdletOutput("None or Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse",
        "This cmdlet does not generate any output." +
        "The service response (type Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse) be returned by specifying '-Select *'."
    )]
    public partial class WriteS3VVectorBucketLoggingCmdlet : AmazonS3VectorsClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource
        /// <summary>
        /// <para>
        /// <para>The date to use for the log object key partitions. Valid values are <c>EventTime</c>,
        /// the time that the requests in the log were made, and <c>DeliveryTime</c>, the time
        /// that the log was delivered.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Vectors.PartitionDateSource")]
        public Amazon.S3Vectors.PartitionDateSource VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource { get; set; }
        #endregion
        
        #region Parameter VectorBucketLoggingStatus_LoggingEnabled_TargetBucket
        /// <summary>
        /// <para>
        /// <para>The name of the general purpose bucket that logs are delivered to. The bucket must
        /// be in the same Amazon Web Services Region and owned by the same Amazon Web Services
        /// account as the vector bucket. The bucket can't use SSE-KMS or DSSE-KMS default encryption
        /// and can't have S3 Object Lock enabled.</para><para>The bucket also can't have Requester Pays enabled. S3 Vectors doesn't check for Requester
        /// Pays when you enable or update logging. If the target bucket has Requester Pays enabled,
        /// log records can't be delivered and are lost.</para><para>You can deliver logs from multiple vector buckets to the same target bucket. In this
        /// case, choose a different <c>targetPrefix</c> for each vector bucket so that you can
        /// tell their log objects apart.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VectorBucketLoggingStatus_LoggingEnabled_TargetBucket { get; set; }
        #endregion
        
        #region Parameter VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix
        /// <summary>
        /// <para>
        /// <para>The prefix for the keys of the log objects that are delivered to the target bucket.
        /// Specify an empty string if you don't want to add a prefix. The prefix can be up to
        /// 800 bytes in UTF-8 encoding.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix { get; set; }
        #endregion
        
        #region Parameter VectorBucketArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the vector bucket. Specify either <c>vectorBucketName</c>
        /// or <c>vectorBucketArn</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VectorBucketArn { get; set; }
        #endregion
        
        #region Parameter VectorBucketName
        /// <summary>
        /// <para>
        /// <para>The name of the vector bucket. Specify either <c>vectorBucketName</c> or <c>vectorBucketArn</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VectorBucketName { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The cmdlet doesn't have a return value by default.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse).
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
                nameof(this.VectorBucketName),
                nameof(this.VectorBucketArn)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-S3VVectorBucketLogging (PutVectorBucketLogging)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse, WriteS3VVectorBucketLoggingCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.VectorBucketArn = this.VectorBucketArn;
            context.VectorBucketLoggingStatus_LoggingEnabled_TargetBucket = this.VectorBucketLoggingStatus_LoggingEnabled_TargetBucket;
            context.VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource = this.VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource;
            context.VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix = this.VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix;
            context.VectorBucketName = this.VectorBucketName;
            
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
            var request = new Amazon.S3Vectors.Model.PutVectorBucketLoggingRequest();
            
            if (cmdletContext.VectorBucketArn != null)
            {
                request.VectorBucketArn = cmdletContext.VectorBucketArn;
            }
            
             // populate VectorBucketLoggingStatus
            var requestVectorBucketLoggingStatusIsNull = true;
            request.VectorBucketLoggingStatus = new Amazon.S3Vectors.Model.VectorBucketLoggingStatus();
            Amazon.S3Vectors.Model.LoggingEnabled requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled = null;
            
             // populate LoggingEnabled
            var requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabledIsNull = true;
            requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled = new Amazon.S3Vectors.Model.LoggingEnabled();
            System.String requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetBucket = null;
            if (cmdletContext.VectorBucketLoggingStatus_LoggingEnabled_TargetBucket != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetBucket = cmdletContext.VectorBucketLoggingStatus_LoggingEnabled_TargetBucket;
            }
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetBucket != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled.TargetBucket = requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetBucket;
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabledIsNull = false;
            }
            System.String requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetPrefix = null;
            if (cmdletContext.VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetPrefix = cmdletContext.VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix;
            }
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetPrefix != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled.TargetPrefix = requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetPrefix;
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabledIsNull = false;
            }
            Amazon.S3Vectors.Model.TargetObjectKeyFormat requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat = null;
            
             // populate TargetObjectKeyFormat
            var requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormatIsNull = true;
            requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat = new Amazon.S3Vectors.Model.TargetObjectKeyFormat();
            Amazon.S3Vectors.Model.PartitionedPrefix requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix = null;
            
             // populate PartitionedPrefix
            var requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefixIsNull = true;
            requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix = new Amazon.S3Vectors.Model.PartitionedPrefix();
            Amazon.S3Vectors.PartitionDateSource requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource = null;
            if (cmdletContext.VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource = cmdletContext.VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource;
            }
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix.PartitionDateSource = requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource;
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefixIsNull = false;
            }
             // determine if requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix should be set to null
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefixIsNull)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix = null;
            }
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat.PartitionedPrefix = requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix;
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormatIsNull = false;
            }
             // determine if requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat should be set to null
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormatIsNull)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat = null;
            }
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat != null)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled.TargetObjectKeyFormat = requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled_vectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat;
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabledIsNull = false;
            }
             // determine if requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled should be set to null
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabledIsNull)
            {
                requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled = null;
            }
            if (requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled != null)
            {
                request.VectorBucketLoggingStatus.LoggingEnabled = requestVectorBucketLoggingStatus_vectorBucketLoggingStatus_LoggingEnabled;
                requestVectorBucketLoggingStatusIsNull = false;
            }
             // determine if request.VectorBucketLoggingStatus should be set to null
            if (requestVectorBucketLoggingStatusIsNull)
            {
                request.VectorBucketLoggingStatus = null;
            }
            if (cmdletContext.VectorBucketName != null)
            {
                request.VectorBucketName = cmdletContext.VectorBucketName;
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
        
        private Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse CallAWSServiceOperation(IAmazonS3Vectors client, Amazon.S3Vectors.Model.PutVectorBucketLoggingRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon S3 Vectors", "PutVectorBucketLogging");
            try
            {
                return client.PutVectorBucketLoggingAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String VectorBucketArn { get; set; }
            public System.String VectorBucketLoggingStatus_LoggingEnabled_TargetBucket { get; set; }
            public Amazon.S3Vectors.PartitionDateSource VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource { get; set; }
            public System.String VectorBucketLoggingStatus_LoggingEnabled_TargetPrefix { get; set; }
            public System.String VectorBucketName { get; set; }
            public System.Func<Amazon.S3Vectors.Model.PutVectorBucketLoggingResponse, WriteS3VVectorBucketLoggingCmdlet, object> Select { get; set; } =
                (response, cmdlet) => null;
        }
        
    }
}
