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
using Amazon.S3Tables;
using Amazon.S3Tables.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.S3T
{
    /// <summary>
    /// The <c>PutRows</c> operation writes rows to a channel of a table in Amazon S3 Tables,
    /// so that you can stream data into the table.
    /// 
    ///  
    /// <para>
    /// The following limits apply to each request:
    /// </para><ul><li><para>
    /// The maximum payload size is 50 MiB (52,428,800 bytes). If the payload is larger, the
    /// request fails with a <c>BadRequestException</c> error.
    /// </para></li><li><para>
    /// The maximum number of rows in a payload is 100,000. If the payload contains more rows,
    /// the request fails with a <c>BadRequestException</c> error.
    /// </para></li><li><para>
    /// Only the <c>default</c> channel is supported. If you specify any other <c>channelId</c>,
    /// the request fails with a <c>BadRequestException</c> error.
    /// </para></li></ul><para>
    /// You can gzip-compress the request body and set <c>Content-Encoding: gzip</c>. The
    /// 50 MiB limit applies to the request body and, if the body is compressed, also to the
    /// decompressed body. The data decoded from the payload is also limited to 50 MiB.
    /// </para><para>
    /// To send Avro, set <c>payloadFormat</c> to <c>AVRO</c>. The payload of each request
    /// must be a single Apache Avro Object Container File (OCF) with at least one row. To
    /// write more files, send a separate request for each one. Each field of the writer schema
    /// must match a column of the table. The row limit counts the rows in the file.
    /// </para><dl><dt>Permissions</dt><dd><para>
    /// To use this operation, you must have all of the following permissions on the table.
    /// Amazon S3 Tables doesn't have a separate <c>s3tables:PutRows</c> permission.
    /// </para><ul><li><para><c>s3tables:GetTableData</c></para></li><li><para><c>s3tables:PutTableData</c></para></li><li><para><c>s3tables:GetTableMetadataLocation</c></para></li><li><para><c>s3tables:UpdateTableMetadataLocation</c></para></li></ul></dd></dl>
    /// </summary>
    [Cmdlet("Write", "S3TRow", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.Int64")]
    [AWSCmdlet("Calls the Amazon S3 Tables PutRows API operation.", Operation = new[] {"PutRows"}, SelectReturnType = typeof(Amazon.S3Tables.Model.PutRowsResponse))]
    [AWSCmdletOutput("System.Int64 or Amazon.S3Tables.Model.PutRowsResponse",
        "This cmdlet returns a collection of System.Int64 objects.",
        "The service call response (type Amazon.S3Tables.Model.PutRowsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteS3TRowCmdlet : AmazonS3TablesClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ChannelId
        /// <summary>
        /// <para>
        /// <para>The identifier of the channel to write rows to. If you don't specify a channel, the
        /// operation uses <c>default</c>. Only <c>default</c> is supported.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ChannelId { get; set; }
        #endregion
        
        #region Parameter ChecksumAlgorithm
        /// <summary>
        /// <para>
        /// <para>(Optional) The algorithm to use to calculate the checksum of the payload. Each <c>PutRows</c>
        /// request must include a payload checksum. If you use an AWS SDK, the SDK calculates
        /// the checksum for you. If the checksum doesn't match the payload, the request fails
        /// with a <c>BadRequestException</c> error.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.S3Tables.ChecksumAlgorithm")]
        public Amazon.S3Tables.ChecksumAlgorithm ChecksumAlgorithm { get; set; }
        #endregion
        
        #region Parameter Payload
        /// <summary>
        /// <para>
        /// <para>The rows to write, encoded in the format that you specify in <c>payloadFormat</c>.
        /// The maximum payload size is 50 MiB (52,428,800 bytes), and the maximum number of rows
        /// is 100,000.</para>
        /// </para>
        /// <para>The cmdlet will automatically convert the supplied parameter of type string, string[], System.IO.FileInfo or System.IO.Stream to byte[] before supplying it to the service.</para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Amazon.PowerShell.Common.MemoryStreamParameterConverter]
        public byte[] Payload { get; set; }
        #endregion
        
        #region Parameter PayloadFormat
        /// <summary>
        /// <para>
        /// <para>Specifies the format of the rows in <c>payload</c>. The following values are valid:</para><ul><li><para><c>JSON</c> – Newline-delimited JSON: each row is one JSON object on its own line.</para></li><li><para><c>AVRO</c> – Apache Avro data in the Object Container File (OCF) format. Other Avro
        /// encodings, such as single-object encoding or Avro data without the container, aren't
        /// accepted. Each field of the writer schema must match a column of the table.</para></li></ul>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.S3Tables.PayloadFormat")]
        public Amazon.S3Tables.PayloadFormat PayloadFormat { get; set; }
        #endregion
        
        #region Parameter TableARN
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the table to write rows to.</para>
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
        public System.String TableARN { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'AcceptedRows'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.S3Tables.Model.PutRowsResponse).
        /// Specifying the name of a property of type Amazon.S3Tables.Model.PutRowsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "AcceptedRows";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TableARN), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-S3TRow (PutRows)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.S3Tables.Model.PutRowsResponse, WriteS3TRowCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.ChannelId = this.ChannelId;
            context.ChecksumAlgorithm = this.ChecksumAlgorithm;
            context.Payload = this.Payload;
            #if MODULAR
            if (this.Payload == null && ParameterWasBound(nameof(this.Payload)))
            {
                WriteWarning("You are passing $null as a value for parameter Payload which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PayloadFormat = this.PayloadFormat;
            #if MODULAR
            if (this.PayloadFormat == null && ParameterWasBound(nameof(this.PayloadFormat)))
            {
                WriteWarning("You are passing $null as a value for parameter PayloadFormat which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.TableARN = this.TableARN;
            #if MODULAR
            if (this.TableARN == null && ParameterWasBound(nameof(this.TableARN)))
            {
                WriteWarning("You are passing $null as a value for parameter TableARN which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            System.IO.MemoryStream _PayloadStream = null;
            
            try
            {
                var cmdletContext = context as CmdletContext;
                // create request
                var request = new Amazon.S3Tables.Model.PutRowsRequest();
                
                if (cmdletContext.ChannelId != null)
                {
                    request.ChannelId = cmdletContext.ChannelId;
                }
                if (cmdletContext.ChecksumAlgorithm != null)
                {
                    request.ChecksumAlgorithm = cmdletContext.ChecksumAlgorithm;
                }
                if (cmdletContext.Payload != null)
                {
                    _PayloadStream = new System.IO.MemoryStream(cmdletContext.Payload);
                    request.Payload = _PayloadStream;
                }
                if (cmdletContext.PayloadFormat != null)
                {
                    request.PayloadFormat = cmdletContext.PayloadFormat;
                }
                if (cmdletContext.TableARN != null)
                {
                    request.TableARN = cmdletContext.TableARN;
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
            finally
            {
                if( _PayloadStream != null)
                {
                    _PayloadStream.Dispose();
                }
            }
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.S3Tables.Model.PutRowsResponse CallAWSServiceOperation(IAmazonS3Tables client, Amazon.S3Tables.Model.PutRowsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon S3 Tables", "PutRows");
            try
            {
                return client.PutRowsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String ChannelId { get; set; }
            public Amazon.S3Tables.ChecksumAlgorithm ChecksumAlgorithm { get; set; }
            public byte[] Payload { get; set; }
            public Amazon.S3Tables.PayloadFormat PayloadFormat { get; set; }
            public System.String TableARN { get; set; }
            public System.Func<Amazon.S3Tables.Model.PutRowsResponse, WriteS3TRowCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.AcceptedRows;
        }
        
    }
}
