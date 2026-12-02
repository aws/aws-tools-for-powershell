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
using Amazon.RDS;
using Amazon.RDS.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RDS
{
    /// <summary>
    /// Returns the times to which you can restore a data group.
    /// 
    ///  
    /// <para>
    /// Specify <c>DataGroupIdentifier</c> to return the restore windows of a data group.
    /// To return only the restore window that contains a specific time, also specify <c>RestoreToTime</c>.
    /// Or specify <c>DBClusterAutomatedBackupsArn</c> and <c>RestoreToTime</c> to return
    /// the data groups that an automated backup contains at that time.
    /// </para><br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "RDSDataGroupRestoreWindowDetail")]
    [OutputType("Amazon.RDS.Model.DataGroupRestoreWindow")]
    [AWSCmdlet("Calls the Amazon Relational Database Service DescribeDataGroupRestoreWindows API operation.", Operation = new[] {"DescribeDataGroupRestoreWindows"}, SelectReturnType = typeof(Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse))]
    [AWSCmdletOutput("Amazon.RDS.Model.DataGroupRestoreWindow or Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse",
        "This cmdlet returns a collection of Amazon.RDS.Model.DataGroupRestoreWindow objects.",
        "The service call response (type Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetRDSDataGroupRestoreWindowDetailCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DataGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The data group to return restore windows for. You can specify:</para><ul><li><para>The data group identifier.</para></li><li><para>The data group ARN.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DataGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter DBClusterAutomatedBackupsArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the automated backup of the DB cluster to return
        /// data group restore windows for.</para><para>If you specify this parameter, you must also specify <c>RestoreToTime</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DBClusterAutomatedBackupsArn { get; set; }
        #endregion
        
        #region Parameter RestoreToTime
        /// <summary>
        /// <para>
        /// <para>The time to return restore windows for, in Universal Coordinated Time (UTC).</para><para>If you specify <c>DataGroupIdentifier</c>, Amazon RDS returns the restore window of
        /// the data group that contains this time. If you specify <c>DBClusterAutomatedBackupsArn</c>,
        /// Amazon RDS returns the data groups that the automated backup contains at this time.</para><para>Required if you specify <c>DBClusterAutomatedBackupsArn</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.DateTime? RestoreToTime { get; set; }
        #endregion
        
        #region Parameter Marker
        /// <summary>
        /// <para>
        /// <para>An optional pagination token provided by a previous <c>DescribeDataGroupRestoreWindows</c>
        /// request. If this parameter is specified, the response includes only records beyond
        /// the marker, up to the value specified by <c>MaxRecords</c>.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> This parameter is only used if you are manually controlling output pagination of the service API call.
        /// <br/>'Marker' is only returned by the cmdlet when '-Select *' is specified. In order to manually control output pagination, set '-Marker' to null for the first call then set the 'Marker' using the same property output from the previous call for subsequent calls.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NextToken")]
        public System.String Marker { get; set; }
        #endregion
        
        #region Parameter MaxRecord
        /// <summary>
        /// <para>
        /// <para>The maximum number of records to include in the response. If more records exist than
        /// the specified <c>MaxRecords</c> value, the response includes a pagination token called
        /// a marker that you can use to retrieve the remaining results.</para><para>Default: 100</para><para>Constraints: Minimum 20, maximum 100.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> In AWSPowerShell and AWSPowerShell.NetCore this parameter is used to limit the total number of items returned by the cmdlet.
        /// <br/>In AWS.Tools this parameter is simply passed to the service to specify how many items should be returned by each service call.
        /// <br/>Pipe the output of this cmdlet into Select-Object -First to terminate retrieving data pages early and control the number of items returned.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MaxItems","MaxRecords")]
        public int? MaxRecord { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DataGroupRestoreWindows'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse).
        /// Specifying the name of a property of type Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "DataGroupRestoreWindows";
        #endregion
        
        #region Parameter NoAutoIteration
        /// <summary>
        /// By default the cmdlet will auto-iterate and retrieve all results to the pipeline by performing multiple
        /// service calls. If set, the cmdlet will retrieve only the next 'page' of results using the value of Marker
        /// as the start point.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter NoAutoIteration { get; set; }
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse, GetRDSDataGroupRestoreWindowDetailCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.DBClusterAutomatedBackupsArn = this.DBClusterAutomatedBackupsArn;
            context.DataGroupIdentifier = this.DataGroupIdentifier;
            context.Marker = this.Marker;
            context.MaxRecord = this.MaxRecord;
            #if !MODULAR
            if (ParameterWasBound(nameof(this.MaxRecord)) && this.MaxRecord.HasValue)
            {
                WriteWarning("AWSPowerShell and AWSPowerShell.NetCore use the MaxRecord parameter to limit the total number of items returned by the cmdlet." +
                    " This behavior is obsolete and will be removed in a future version of these modules. Pipe the output of this cmdlet into Select-Object -First to terminate" +
                    " retrieving data pages early and control the number of items returned. AWS.Tools already implements the new behavior of simply passing MaxRecord" +
                    " to the service to specify how many items should be returned by each service call.");
            }
            #endif
            context.RestoreToTime = this.RestoreToTime;
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            var useParameterSelect = this.Select.StartsWith("^");
            
            // create request and set iteration invariants
            var request = new Amazon.RDS.Model.DescribeDataGroupRestoreWindowsRequest();
            
            if (cmdletContext.DBClusterAutomatedBackupsArn != null)
            {
                request.DBClusterAutomatedBackupsArn = cmdletContext.DBClusterAutomatedBackupsArn;
            }
            if (cmdletContext.DataGroupIdentifier != null)
            {
                request.DataGroupIdentifier = cmdletContext.DataGroupIdentifier;
            }
            if (cmdletContext.MaxRecord != null)
            {
                request.MaxRecords = AutoIterationHelpers.ConvertEmitLimitToServiceTypeInt32(cmdletContext.MaxRecord.Value);
            }
            if (cmdletContext.RestoreToTime != null)
            {
                request.RestoreToTime = cmdletContext.RestoreToTime.Value;
            }
            
            // Initialize loop variant and commence piping
            var _nextToken = cmdletContext.Marker;
            var _userControllingPaging = this.NoAutoIteration.IsPresent || ParameterWasBound(nameof(this.Marker));
            
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            do
            {
                request.Marker = _nextToken;
                
                CmdletOutput output;
                
                try
                {
                    
                    var response = CallAWSServiceOperation(client, request);
                    
                    object pipelineOutput = null;
                    if (!useParameterSelect)
                    {
                        pipelineOutput = cmdletContext.Select(response, this);
                    }
                    output = new CmdletOutput
                    {
                        PipelineOutput = pipelineOutput,
                        ServiceResponse = response
                    };
                    
                    _nextToken = response.Marker;
                }
                catch (Exception e)
                {
                    output = new CmdletOutput { ErrorResponse = e };
                }
                
                ProcessOutput(output);
                
            } while (!_userControllingPaging && AutoIterationHelpers.HasValue(_nextToken));
            
            if (useParameterSelect)
            {
                WriteObject(cmdletContext.Select(null, this));
            }
            
            
            return null;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.DescribeDataGroupRestoreWindowsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "DescribeDataGroupRestoreWindows");
            try
            {
                return client.DescribeDataGroupRestoreWindowsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String DBClusterAutomatedBackupsArn { get; set; }
            public System.String DataGroupIdentifier { get; set; }
            public System.String Marker { get; set; }
            public int? MaxRecord { get; set; }
            public System.DateTime? RestoreToTime { get; set; }
            public System.Func<Amazon.RDS.Model.DescribeDataGroupRestoreWindowsResponse, GetRDSDataGroupRestoreWindowDetailCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DataGroupRestoreWindows;
        }
        
    }
}
