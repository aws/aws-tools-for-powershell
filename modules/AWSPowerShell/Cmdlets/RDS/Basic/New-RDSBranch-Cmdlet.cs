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
    /// Creates a branch of an Amazon Aurora PostgreSQL DB cluster, called the root DB cluster
    /// of the branch. Amazon Relational Database Service (Amazon RDS) creates the branch
    /// as an isolated, writable copy of the DB cluster with its own endpoint, for development
    /// and testing.
    /// 
    ///  
    /// <para>
    /// Every branch has a time to live (TTL). When the TTL ends, Amazon RDS deletes the branch.
    /// </para><para>
    /// A DB cluster can have up to 50 branches, or up to 10 branches for a free plan account.
    /// Branches that are being deleted count toward this quota. For the quota on branches
    /// per account, see <a href="https://docs.aws.amazon.com/AmazonRDS/latest/AuroraUserGuide/CHAP_Limits.html">Quotas
    /// for Amazon Aurora</a> in the <i>Amazon Aurora User Guide</i>.
    /// </para><para>
    /// CreateBranch returns the branch with the status <c>creating</c>.
    /// </para>
    /// </summary>
    [Cmdlet("New", "RDSBranch", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RDS.Model.Branch")]
    [AWSCmdlet("Calls the Amazon Relational Database Service CreateBranch API operation.", Operation = new[] {"CreateBranch"}, SelectReturnType = typeof(Amazon.RDS.Model.CreateBranchResponse))]
    [AWSCmdletOutput("Amazon.RDS.Model.Branch or Amazon.RDS.Model.CreateBranchResponse",
        "This cmdlet returns an Amazon.RDS.Model.Branch object.",
        "The service call response (type Amazon.RDS.Model.CreateBranchResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewRDSBranchCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter BranchName
        /// <summary>
        /// <para>
        /// <para>The name of the branch. The name must be unique among the branches of the root DB
        /// cluster.</para><para>Branch names aren't case-sensitive. Amazon RDS keeps the name in the case that you
        /// specify, but a DB cluster can't have two branches whose names differ only in case.</para><para>The following constraints apply to this parameter:</para><ul><li><para>Must contain from 1 to 63 alphanumeric characters or hyphens.</para></li><li><para>First character must be a letter.</para></li></ul><para>Example: <c>my-feature-branch</c></para>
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
        public System.String BranchName { get; set; }
        #endregion
        
        #region Parameter ScalingConfiguration_MaxCapacity
        /// <summary>
        /// <para>
        /// <para>The maximum capacity of the branch, in Aurora capacity units (ACUs).</para><para>Default: 16</para><para>The following constraints apply to this parameter:</para><ul><li><para>Must be a value from 1 to 64, in steps of 0.5.</para></li><li><para>For a free plan account, must be a value from 1 to 4. The default is 4.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? ScalingConfiguration_MaxCapacity { get; set; }
        #endregion
        
        #region Parameter ScalingConfiguration_SecondsUntilAutoPause
        /// <summary>
        /// <para>
        /// <para>The number of seconds the branch can be idle before it pauses.</para><para>Default: 300 (5 minutes)</para><para>Constraints: Must be a value from 300 (5 minutes) to 86400 (24 hours).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ScalingConfiguration_SecondsUntilAutoPause { get; set; }
        #endregion
        
        #region Parameter SourceBranchName
        /// <summary>
        /// <para>
        /// <para>The name or Amazon Resource Name (ARN) of the branch to create the branch from. The
        /// source branch must belong to the DB cluster that you specify in <c>SourceDBClusterIdentifier</c>.</para><para>If you don't specify this parameter, Amazon RDS creates the branch from the DB cluster.</para><para>The following constraints apply to this parameter:</para><ul><li><para>A branch name must contain from 1 to 63 alphanumeric characters or hyphens, and start
        /// with a letter.</para></li><li><para>A branch ARN must be the ARN of a branch in your Amazon Web Services account and Amazon
        /// Web Services Region.</para></li><li><para>The source branch must be available.</para></li><li><para>The source branch can't itself have been created from a branch.</para></li><li><para>The source branch must expire in at least 3600 seconds (1 hour).</para></li><li><para>Can't be specified with <c>TtlSeconds</c>.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String SourceBranchName { get; set; }
        #endregion
        
        #region Parameter SourceDBClusterIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the DB cluster to create the branch from. If you specify <c>SourceBranchName</c>,
        /// this is the root DB cluster of the source branch.</para><para>You can specify either of the following:</para><ul><li><para>The name of the DB cluster.</para></li><li><para>The Amazon Resource Name (ARN) of the DB cluster.</para></li></ul><para>You can't specify the DB cluster of a branch.</para><para>The following constraints apply to this parameter:</para><ul><li><para>Must match the identifier of an existing DB cluster.</para></li><li><para>The DB cluster and its writer DB instance must be available.</para></li><li><para>A DB cluster ARN must be the ARN of a DB cluster in your Amazon Web Services account
        /// and Amazon Web Services Region.</para></li></ul>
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
        public System.String SourceDBClusterIdentifier { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to assign to the branch.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public Amazon.RDS.Model.Tag[] Tag { get; set; }
        #endregion
        
        #region Parameter TtlSecond
        /// <summary>
        /// <para>
        /// <para>The number of seconds after the branch is created that Amazon RDS deletes it.</para><para>Default: 86400 (24 hours)</para><para>The following constraints apply to this parameter:</para><ul><li><para>Must be a value from 3600 (1 hour) to 7776000 (90 days).</para></li><li><para>Can't be specified with <c>SourceBranchName</c>. A branch created from a branch expires
        /// when its source branch expires.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TtlSeconds")]
        public System.Int64? TtlSecond { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Branch'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.CreateBranchResponse).
        /// Specifying the name of a property of type Amazon.RDS.Model.CreateBranchResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Branch";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.BranchName), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-RDSBranch (CreateBranch)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.CreateBranchResponse, NewRDSBranchCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.BranchName = this.BranchName;
            #if MODULAR
            if (this.BranchName == null && ParameterWasBound(nameof(this.BranchName)))
            {
                WriteWarning("You are passing $null as a value for parameter BranchName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ScalingConfiguration_MaxCapacity = this.ScalingConfiguration_MaxCapacity;
            context.ScalingConfiguration_SecondsUntilAutoPause = this.ScalingConfiguration_SecondsUntilAutoPause;
            context.SourceBranchName = this.SourceBranchName;
            context.SourceDBClusterIdentifier = this.SourceDBClusterIdentifier;
            #if MODULAR
            if (this.SourceDBClusterIdentifier == null && ParameterWasBound(nameof(this.SourceDBClusterIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter SourceDBClusterIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Tag != null)
            {
                context.Tag = new List<Amazon.RDS.Model.Tag>(this.Tag);
            }
            context.TtlSecond = this.TtlSecond;
            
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
            var request = new Amazon.RDS.Model.CreateBranchRequest();
            
            if (cmdletContext.BranchName != null)
            {
                request.BranchName = cmdletContext.BranchName;
            }
            
             // populate ScalingConfiguration
            var requestScalingConfigurationIsNull = true;
            request.ScalingConfiguration = new Amazon.RDS.Model.BranchScalingConfiguration();
            System.Double? requestScalingConfiguration_scalingConfiguration_MaxCapacity = null;
            if (cmdletContext.ScalingConfiguration_MaxCapacity != null)
            {
                requestScalingConfiguration_scalingConfiguration_MaxCapacity = cmdletContext.ScalingConfiguration_MaxCapacity.Value;
            }
            if (requestScalingConfiguration_scalingConfiguration_MaxCapacity != null)
            {
                request.ScalingConfiguration.MaxCapacity = requestScalingConfiguration_scalingConfiguration_MaxCapacity.Value;
                requestScalingConfigurationIsNull = false;
            }
            System.Int32? requestScalingConfiguration_scalingConfiguration_SecondsUntilAutoPause = null;
            if (cmdletContext.ScalingConfiguration_SecondsUntilAutoPause != null)
            {
                requestScalingConfiguration_scalingConfiguration_SecondsUntilAutoPause = cmdletContext.ScalingConfiguration_SecondsUntilAutoPause.Value;
            }
            if (requestScalingConfiguration_scalingConfiguration_SecondsUntilAutoPause != null)
            {
                request.ScalingConfiguration.SecondsUntilAutoPause = requestScalingConfiguration_scalingConfiguration_SecondsUntilAutoPause.Value;
                requestScalingConfigurationIsNull = false;
            }
             // determine if request.ScalingConfiguration should be set to null
            if (requestScalingConfigurationIsNull)
            {
                request.ScalingConfiguration = null;
            }
            if (cmdletContext.SourceBranchName != null)
            {
                request.SourceBranchName = cmdletContext.SourceBranchName;
            }
            if (cmdletContext.SourceDBClusterIdentifier != null)
            {
                request.SourceDBClusterIdentifier = cmdletContext.SourceDBClusterIdentifier;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            if (cmdletContext.TtlSecond != null)
            {
                request.TtlSeconds = cmdletContext.TtlSecond.Value;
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
        
        private Amazon.RDS.Model.CreateBranchResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.CreateBranchRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "CreateBranch");
            try
            {
                return client.CreateBranchAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String BranchName { get; set; }
            public System.Double? ScalingConfiguration_MaxCapacity { get; set; }
            public System.Int32? ScalingConfiguration_SecondsUntilAutoPause { get; set; }
            public System.String SourceBranchName { get; set; }
            public System.String SourceDBClusterIdentifier { get; set; }
            public List<Amazon.RDS.Model.Tag> Tag { get; set; }
            public System.Int64? TtlSecond { get; set; }
            public System.Func<Amazon.RDS.Model.CreateBranchResponse, NewRDSBranchCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Branch;
        }
        
    }
}
