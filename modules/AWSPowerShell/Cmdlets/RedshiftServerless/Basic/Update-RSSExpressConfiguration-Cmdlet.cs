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
using Amazon.RedshiftServerless;
using Amazon.RedshiftServerless.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RSS
{
    /// <summary>
    /// Updates the configuration of Amazon Redshift Serverless with express configuration.
    /// Each request can update only one of <c>configParameters</c>, <c>maxCapacity</c>, or
    /// <c>loggingConfiguration</c>.
    /// </summary>
    [Cmdlet("Update", "RSSExpressConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RedshiftServerless.Model.ExpressConfiguration")]
    [AWSCmdlet("Calls the Redshift Serverless UpdateExpressConfiguration API operation.", Operation = new[] {"UpdateExpressConfiguration"}, SelectReturnType = typeof(Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse))]
    [AWSCmdletOutput("Amazon.RedshiftServerless.Model.ExpressConfiguration or Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse",
        "This cmdlet returns an Amazon.RedshiftServerless.Model.ExpressConfiguration object.",
        "The service call response (type Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class UpdateRSSExpressConfigurationCmdlet : AmazonRedshiftServerlessClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ConfigParameter
        /// <summary>
        /// <para>
        /// <para>An array of parameters to set for advanced control over a database. The update merges
        /// with the current parameters: a parameter that you leave out of the request keeps its
        /// current value. You can set the following parameters:</para><ul><li><para><c>datestyle</c>, <c>enable_case_sensitive_identifier</c>, <c>enable_large_strings_opt_in</c>,
        /// <c>enable_user_activity_logging</c>, <c>query_group</c>, <c>search_path</c>, and <c>use_fips_ssl</c>.</para></li><li><para>Query monitoring rules. To remove a rule, set its value to <c>-1</c>. Setting <c>max_query_execution_time</c>
        /// to <c>-1</c> also removes its default limit. The rules and their valid ranges are
        /// as follows:</para><ul><li><para><c>max_io_skew</c> – 0–99</para></li><li><para><c>max_join_row_count</c> – 0–999,999,999,999,999</para></li><li><para><c>max_nested_loop_join_row_count</c> – 0–999,999,999,999,999</para></li><li><para><c>max_query_blocks_read</c> – 0–1,048,575 (1 MB blocks)</para></li><li><para><c>max_query_execution_time</c> – 0–86,399 seconds (default <c>14400</c>)</para></li><li><para><c>max_query_queue_time</c> – 0–86,399 seconds</para></li><li><para><c>max_query_temp_blocks_to_disk</c> – 0–319,815,679 (1 MB blocks)</para></li><li><para><c>max_return_row_count</c> – 0–999,999,999,999,999</para></li><li><para><c>max_scan_row_count</c> – 0–999,999,999,999,999</para></li></ul></li></ul><para>The following parameters, which Amazon Redshift Serverless supports, aren't supported
        /// on the express configuration: <c>wlm_json_configuration</c>, <c>require_ssl</c>, <c>max_query_cpu_time</c>,
        /// <c>max_query_cpu_usage_percent</c>, and <c>max_cpu_skew</c>. TLS is always required.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ConfigParameters")]
        public Amazon.RedshiftServerless.Model.ConfigParameter[] ConfigParameter { get; set; }
        #endregion
        
        #region Parameter LoggingConfiguration_LogDestinationType
        /// <summary>
        /// <para>
        /// <para>The destination for the log data. Valid values:</para><ul><li><para><c>cloudwatch</c> - Exports audit logs to Amazon CloudWatch. This is the default.</para></li><li><para><c>s3table</c> - Publishes system tables to Amazon S3 Tables.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.RedshiftServerless.LogDestinationType")]
        public Amazon.RedshiftServerless.LogDestinationType LoggingConfiguration_LogDestinationType { get; set; }
        #endregion
        
        #region Parameter LoggingConfiguration_LogExport
        /// <summary>
        /// <para>
        /// <para>The types of logs to export to Amazon CloudWatch. Available export types are <c>userlog</c>,
        /// <c>connectionlog</c>, and <c>useractivitylog</c>. Specify an empty list to stop exporting
        /// logs. Required when <c>logDestinationType</c> is <c>cloudwatch</c> or omitted. Can't
        /// be specified when <c>logDestinationType</c> is <c>s3table</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("LoggingConfiguration_LogExports")]
        public System.String[] LoggingConfiguration_LogExport { get; set; }
        #endregion
        
        #region Parameter MaxCapacity
        /// <summary>
        /// <para>
        /// <para>The maximum capacity that Amazon Redshift Serverless with express configuration uses
        /// to serve queries, in Redshift Processing Units (RPUs). Valid values are 64–1024, in
        /// multiples of 8. To remove a previously set maximum capacity, specify <c>-1</c>. Without
        /// a maximum capacity, capacity scales up to 512 RPUs.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        public System.Int32? MaxCapacity { get; set; }
        #endregion
        
        #region Parameter LoggingConfiguration_S3TableAction
        /// <summary>
        /// <para>
        /// <para>Whether to enable or disable publishing system tables to Amazon S3 Tables. Valid values
        /// are <c>Enable</c> and <c>Disable</c>, and they are case-sensitive. When omitted, defaults
        /// to <c>Enable</c>. Valid only when <c>logDestinationType</c> is <c>s3table</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.RedshiftServerless.S3TableAction")]
        public Amazon.RedshiftServerless.S3TableAction LoggingConfiguration_S3TableAction { get; set; }
        #endregion
        
        #region Parameter LoggingConfiguration_S3TableGranularity
        /// <summary>
        /// <para>
        /// <para>The scope of the Amazon S3 Tables destination. Valid only when <c>logDestinationType</c>
        /// is <c>s3table</c>. Valid values are case-sensitive:</para><ul><li><para><c>workgroup</c> - Scopes the published tables to Amazon Redshift Serverless with
        /// express configuration. This is the default.</para></li><li><para><c>account</c> - Scopes the published tables to the Amazon Web Services account.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.RedshiftServerless.ExpressS3TableGranularity")]
        public Amazon.RedshiftServerless.ExpressS3TableGranularity LoggingConfiguration_S3TableGranularity { get; set; }
        #endregion
        
        #region Parameter LoggingConfiguration_S3TableKmsKeyId
        /// <summary>
        /// <para>
        /// <para>The identifier of the Key Management Service key used to encrypt the published Amazon
        /// S3 Tables data. When omitted, the data is encrypted with SSE-S3 (Amazon S3 managed
        /// keys). Valid only when <c>logDestinationType</c> is <c>s3table</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String LoggingConfiguration_S3TableKmsKeyId { get; set; }
        #endregion
        
        #region Parameter LoggingConfiguration_S3TableName
        /// <summary>
        /// <para>
        /// <para>The system tables to publish (on enable) or to stop publishing (on disable). Each
        /// value is either a system table view name that begins with <c>sys_</c> or the keyword
        /// <c>all</c>, in lowercase. Omitting this field, passing an empty list, or including
        /// <c>all</c> each select every current and future system table. Each name must be 1-128
        /// characters, and the list can contain up to 256 names. Valid only when <c>logDestinationType</c>
        /// is <c>s3table</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("LoggingConfiguration_S3TableNames")]
        public System.String[] LoggingConfiguration_S3TableName { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'ExpressConfiguration'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse).
        /// Specifying the name of a property of type Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "ExpressConfiguration";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.MaxCapacity), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-RSSExpressConfiguration (UpdateExpressConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse, UpdateRSSExpressConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.ConfigParameter != null)
            {
                context.ConfigParameter = new List<Amazon.RedshiftServerless.Model.ConfigParameter>(this.ConfigParameter);
            }
            context.LoggingConfiguration_LogDestinationType = this.LoggingConfiguration_LogDestinationType;
            if (this.LoggingConfiguration_LogExport != null)
            {
                context.LoggingConfiguration_LogExport = new List<System.String>(this.LoggingConfiguration_LogExport);
            }
            context.LoggingConfiguration_S3TableAction = this.LoggingConfiguration_S3TableAction;
            context.LoggingConfiguration_S3TableGranularity = this.LoggingConfiguration_S3TableGranularity;
            context.LoggingConfiguration_S3TableKmsKeyId = this.LoggingConfiguration_S3TableKmsKeyId;
            if (this.LoggingConfiguration_S3TableName != null)
            {
                context.LoggingConfiguration_S3TableName = new List<System.String>(this.LoggingConfiguration_S3TableName);
            }
            context.MaxCapacity = this.MaxCapacity;
            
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
            var request = new Amazon.RedshiftServerless.Model.UpdateExpressConfigurationRequest();
            
            if (cmdletContext.ConfigParameter != null)
            {
                request.ConfigParameters = cmdletContext.ConfigParameter;
            }
            
             // populate LoggingConfiguration
            var requestLoggingConfigurationIsNull = true;
            request.LoggingConfiguration = new Amazon.RedshiftServerless.Model.LoggingConfiguration();
            Amazon.RedshiftServerless.LogDestinationType requestLoggingConfiguration_loggingConfiguration_LogDestinationType = null;
            if (cmdletContext.LoggingConfiguration_LogDestinationType != null)
            {
                requestLoggingConfiguration_loggingConfiguration_LogDestinationType = cmdletContext.LoggingConfiguration_LogDestinationType;
            }
            if (requestLoggingConfiguration_loggingConfiguration_LogDestinationType != null)
            {
                request.LoggingConfiguration.LogDestinationType = requestLoggingConfiguration_loggingConfiguration_LogDestinationType;
                requestLoggingConfigurationIsNull = false;
            }
            List<System.String> requestLoggingConfiguration_loggingConfiguration_LogExport = null;
            if (cmdletContext.LoggingConfiguration_LogExport != null)
            {
                requestLoggingConfiguration_loggingConfiguration_LogExport = cmdletContext.LoggingConfiguration_LogExport;
            }
            if (requestLoggingConfiguration_loggingConfiguration_LogExport != null)
            {
                request.LoggingConfiguration.LogExports = requestLoggingConfiguration_loggingConfiguration_LogExport;
                requestLoggingConfigurationIsNull = false;
            }
            Amazon.RedshiftServerless.S3TableAction requestLoggingConfiguration_loggingConfiguration_S3TableAction = null;
            if (cmdletContext.LoggingConfiguration_S3TableAction != null)
            {
                requestLoggingConfiguration_loggingConfiguration_S3TableAction = cmdletContext.LoggingConfiguration_S3TableAction;
            }
            if (requestLoggingConfiguration_loggingConfiguration_S3TableAction != null)
            {
                request.LoggingConfiguration.S3TableAction = requestLoggingConfiguration_loggingConfiguration_S3TableAction;
                requestLoggingConfigurationIsNull = false;
            }
            Amazon.RedshiftServerless.ExpressS3TableGranularity requestLoggingConfiguration_loggingConfiguration_S3TableGranularity = null;
            if (cmdletContext.LoggingConfiguration_S3TableGranularity != null)
            {
                requestLoggingConfiguration_loggingConfiguration_S3TableGranularity = cmdletContext.LoggingConfiguration_S3TableGranularity;
            }
            if (requestLoggingConfiguration_loggingConfiguration_S3TableGranularity != null)
            {
                request.LoggingConfiguration.S3TableGranularity = requestLoggingConfiguration_loggingConfiguration_S3TableGranularity;
                requestLoggingConfigurationIsNull = false;
            }
            System.String requestLoggingConfiguration_loggingConfiguration_S3TableKmsKeyId = null;
            if (cmdletContext.LoggingConfiguration_S3TableKmsKeyId != null)
            {
                requestLoggingConfiguration_loggingConfiguration_S3TableKmsKeyId = cmdletContext.LoggingConfiguration_S3TableKmsKeyId;
            }
            if (requestLoggingConfiguration_loggingConfiguration_S3TableKmsKeyId != null)
            {
                request.LoggingConfiguration.S3TableKmsKeyId = requestLoggingConfiguration_loggingConfiguration_S3TableKmsKeyId;
                requestLoggingConfigurationIsNull = false;
            }
            List<System.String> requestLoggingConfiguration_loggingConfiguration_S3TableName = null;
            if (cmdletContext.LoggingConfiguration_S3TableName != null)
            {
                requestLoggingConfiguration_loggingConfiguration_S3TableName = cmdletContext.LoggingConfiguration_S3TableName;
            }
            if (requestLoggingConfiguration_loggingConfiguration_S3TableName != null)
            {
                request.LoggingConfiguration.S3TableNames = requestLoggingConfiguration_loggingConfiguration_S3TableName;
                requestLoggingConfigurationIsNull = false;
            }
             // determine if request.LoggingConfiguration should be set to null
            if (requestLoggingConfigurationIsNull)
            {
                request.LoggingConfiguration = null;
            }
            if (cmdletContext.MaxCapacity != null)
            {
                request.MaxCapacity = cmdletContext.MaxCapacity.Value;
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
        
        private Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse CallAWSServiceOperation(IAmazonRedshiftServerless client, Amazon.RedshiftServerless.Model.UpdateExpressConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Redshift Serverless", "UpdateExpressConfiguration");
            try
            {
                return client.UpdateExpressConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.RedshiftServerless.Model.ConfigParameter> ConfigParameter { get; set; }
            public Amazon.RedshiftServerless.LogDestinationType LoggingConfiguration_LogDestinationType { get; set; }
            public List<System.String> LoggingConfiguration_LogExport { get; set; }
            public Amazon.RedshiftServerless.S3TableAction LoggingConfiguration_S3TableAction { get; set; }
            public Amazon.RedshiftServerless.ExpressS3TableGranularity LoggingConfiguration_S3TableGranularity { get; set; }
            public System.String LoggingConfiguration_S3TableKmsKeyId { get; set; }
            public List<System.String> LoggingConfiguration_S3TableName { get; set; }
            public System.Int32? MaxCapacity { get; set; }
            public System.Func<Amazon.RedshiftServerless.Model.UpdateExpressConfigurationResponse, UpdateRSSExpressConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.ExpressConfiguration;
        }
        
    }
}
