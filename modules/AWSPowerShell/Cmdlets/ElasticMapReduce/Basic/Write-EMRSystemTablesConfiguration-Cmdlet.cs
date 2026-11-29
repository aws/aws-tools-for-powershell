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
using Amazon.ElasticMapReduce;
using Amazon.ElasticMapReduce.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.EMR
{
    /// <summary>
    /// Enables or disables system tables for one or more Amazon EMR platforms in your account
    /// in the current Region. System tables store Amazon EMR operational data as Apache Iceberg
    /// tables in Amazon S3 Tables in your account. For each platform in the request, the
    /// operation replaces that platform's system tables configuration; platforms that you
    /// don't specify are unchanged. The operation isn't atomic across platforms: if it returns
    /// an error, some of the platforms in the request might already be updated. Call <c>GetSystemTablesConfiguration</c>
    /// to see the current configuration of each platform before you retry. Tables are set
    /// up asynchronously: a table that you enable reports <c>PROVISIONING</c> until it is
    /// ready. Use <c>GetSystemTablesConfiguration</c> to check its status. If the storage
    /// for your system tables is still transitioning after a recent deletion, the operation
    /// returns a <c>ConflictException</c>. Wait a few minutes and retry.
    /// </summary>
    [Cmdlet("Write", "EMRSystemTablesConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.ElasticMapReduce.Model.SystemTablesConfigurationSummary")]
    [AWSCmdlet("Calls the Amazon EMR PutSystemTablesConfiguration API operation.", Operation = new[] {"PutSystemTablesConfiguration"}, SelectReturnType = typeof(Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse))]
    [AWSCmdletOutput("Amazon.ElasticMapReduce.Model.SystemTablesConfigurationSummary or Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse",
        "This cmdlet returns a collection of Amazon.ElasticMapReduce.Model.SystemTablesConfigurationSummary objects.",
        "The service call response (type Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteEMRSystemTablesConfigurationCmdlet : AmazonElasticMapReduceClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Platform
        /// <summary>
        /// <para>
        /// <para>The system tables configuration to apply to each platform. Specify each platform at
        /// most once.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("Platforms")]
        public Amazon.ElasticMapReduce.Model.SystemTablesConfiguration[] Platform { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Configurations'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse).
        /// Specifying the name of a property of type Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Configurations";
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
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-EMRSystemTablesConfiguration (PutSystemTablesConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse, WriteEMRSystemTablesConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Platform != null)
            {
                context.Platform = new List<Amazon.ElasticMapReduce.Model.SystemTablesConfiguration>(this.Platform);
            }
            #if MODULAR
            if (this.Platform == null && ParameterWasBound(nameof(this.Platform)))
            {
                WriteWarning("You are passing $null as a value for parameter Platform which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationRequest();
            
            if (cmdletContext.Platform != null)
            {
                request.Platforms = cmdletContext.Platform;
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
        
        private Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse CallAWSServiceOperation(IAmazonElasticMapReduce client, Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon EMR", "PutSystemTablesConfiguration");
            try
            {
                return client.PutSystemTablesConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.ElasticMapReduce.Model.SystemTablesConfiguration> Platform { get; set; }
            public System.Func<Amazon.ElasticMapReduce.Model.PutSystemTablesConfigurationResponse, WriteEMRSystemTablesConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Configurations;
        }
        
    }
}
