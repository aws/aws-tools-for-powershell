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
    /// Modifies the settings of a DB cluster group.
    /// </summary>
    [Cmdlet("Edit", "RDSDBClusterGroup", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.RDS.Model.DBClusterGroup")]
    [AWSCmdlet("Calls the Amazon Relational Database Service ModifyDBClusterGroup API operation.", Operation = new[] {"ModifyDBClusterGroup"}, SelectReturnType = typeof(Amazon.RDS.Model.ModifyDBClusterGroupResponse))]
    [AWSCmdletOutput("Amazon.RDS.Model.DBClusterGroup or Amazon.RDS.Model.ModifyDBClusterGroupResponse",
        "This cmdlet returns an Amazon.RDS.Model.DBClusterGroup object.",
        "The service call response (type Amazon.RDS.Model.ModifyDBClusterGroupResponse) can be returned by specifying '-Select *'."
    )]
    public partial class EditRDSDBClusterGroupCmdlet : AmazonRDSClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AdminUsername
        /// <summary>
        /// <para>
        /// <para>The name of the admin user that the routing endpoint uses to connect to the member
        /// DB clusters.</para><para>If you specify <c>AdminUsername</c>, you must also specify <c>AdminUserPassword</c>.</para><para>Default: None. An admin user is required when you enable routing.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AdminUsername { get; set; }
        #endregion
        
        #region Parameter AdminUserPassword
        /// <summary>
        /// <para>
        /// <para>The password for the admin user that the routing endpoint uses to connect to the member
        /// DB clusters.</para><para>If you specify <c>AdminUserPassword</c>, you must also specify <c>AdminUsername</c>.</para><para>Default: None. An admin user is required when you enable routing.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AdminUserPassword { get; set; }
        #endregion
        
        #region Parameter ApplyImmediately
        /// <summary>
        /// <para>
        /// <para>Specifies whether to apply the engine version upgrade as soon as possible, regardless
        /// of the <c>PreferredMaintenanceWindow</c> setting for the DB cluster group. If this
        /// parameter is disabled, the upgrade is applied during the next maintenance window.</para><para>Default: <c>false</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ApplyImmediately { get; set; }
        #endregion
        
        #region Parameter BackupRetentionPeriod
        /// <summary>
        /// <para>
        /// <para>The number of days for which automated backups of the DB cluster group are retained.</para><para>Constraints: Must be a value from 1 to 35. Can't be greater than the backup retention
        /// period of any member DB cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? BackupRetentionPeriod { get; set; }
        #endregion
        
        #region Parameter CopyTagsToSnapshot
        /// <summary>
        /// <para>
        /// <para>Specifies whether to copy all tags from the DB cluster group to snapshots of the DB
        /// cluster group. The default is not to copy them.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? CopyTagsToSnapshot { get; set; }
        #endregion
        
        #region Parameter DBClusterGroupIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the DB cluster group to modify.</para>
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
        public System.String DBClusterGroupIdentifier { get; set; }
        #endregion
        
        #region Parameter DeletionProtection
        /// <summary>
        /// <para>
        /// <para>Specifies whether the DB cluster group has deletion protection enabled. You can't
        /// delete the DB cluster group when deletion protection is enabled. By default, deletion
        /// protection isn't enabled.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? DeletionProtection { get; set; }
        #endregion
        
        #region Parameter EnableRouting
        /// <summary>
        /// <para>
        /// <para>Specifies whether to enable or disable routing for the DB cluster group.</para><para>When you enable routing, you must specify <c>VpcSubnetIds</c> in <c>RoutingEndpointConfiguration</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? EnableRouting { get; set; }
        #endregion
        
        #region Parameter EngineVersion
        /// <summary>
        /// <para>
        /// <para>The engine version to upgrade the member DB clusters of the DB cluster group to. Until
        /// the upgrade is applied, the version is shown in the <c>PendingModifiedValues</c> of
        /// the DB cluster group.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EngineVersion { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_NetworkType
        /// <summary>
        /// <para>
        /// <para>The network type of the routing endpoint.</para><para>Default: <c>IPV4</c></para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.RDS.EndpointNetworkType")]
        public Amazon.RDS.EndpointNetworkType RoutingEndpointConfiguration_NetworkType { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_Parameter
        /// <summary>
        /// <para>
        /// <para>The routing parameters to set, as name-value pairs. The valid names depend on the
        /// database engine of the DB cluster group. For any parameter that you don't specify,
        /// Amazon RDS uses the default value for the engine.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoutingEndpointConfiguration_Parameters")]
        public System.Collections.Hashtable RoutingEndpointConfiguration_Parameter { get; set; }
        #endregion
        
        #region Parameter PreferredBackupWindow
        /// <summary>
        /// <para>
        /// <para>The daily time range during which automated backups are created for the DB cluster
        /// group, in Universal Coordinated Time (UTC).</para><para>Format: <c>hh24:mi-hh24:mi</c></para><para>Constraints: Must be at least 30 minutes. Must not overlap the preferred maintenance
        /// window of the DB cluster group or the preferred maintenance window of any member DB
        /// cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PreferredBackupWindow { get; set; }
        #endregion
        
        #region Parameter PreferredMaintenanceWindow
        /// <summary>
        /// <para>
        /// <para>The weekly time range during which system maintenance can occur for the DB cluster
        /// group, in Universal Coordinated Time (UTC).</para><para>Format: <c>ddd:hh24:mi-ddd:hh24:mi</c></para><para>Valid Days: Mon, Tue, Wed, Thu, Fri, Sat, Sun.</para><para>Constraints: Must be at least 30 minutes. Must not overlap the preferred backup window.</para><para>The maintenance window of the DB cluster group can overlap the maintenance windows
        /// of its member DB clusters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PreferredMaintenanceWindow { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_VpcSecurityGroupId
        /// <summary>
        /// <para>
        /// <para>The IDs of the VPC security groups to associate with the routing endpoint. The default
        /// is the default security group for the VPC.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoutingEndpointConfiguration_VpcSecurityGroupIds")]
        public System.String[] RoutingEndpointConfiguration_VpcSecurityGroupId { get; set; }
        #endregion
        
        #region Parameter RoutingEndpointConfiguration_VpcSubnetId
        /// <summary>
        /// <para>
        /// <para>The IDs of the subnets in which to create the routing endpoint. Specify subnets in
        /// at least two Availability Zones of the same VPC.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("RoutingEndpointConfiguration_VpcSubnetIds")]
        public System.String[] RoutingEndpointConfiguration_VpcSubnetId { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'DBClusterGroup'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.RDS.Model.ModifyDBClusterGroupResponse).
        /// Specifying the name of a property of type Amazon.RDS.Model.ModifyDBClusterGroupResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "DBClusterGroup";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.DBClusterGroupIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Edit-RDSDBClusterGroup (ModifyDBClusterGroup)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.RDS.Model.ModifyDBClusterGroupResponse, EditRDSDBClusterGroupCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AdminUserPassword = this.AdminUserPassword;
            context.AdminUsername = this.AdminUsername;
            context.ApplyImmediately = this.ApplyImmediately;
            context.BackupRetentionPeriod = this.BackupRetentionPeriod;
            context.CopyTagsToSnapshot = this.CopyTagsToSnapshot;
            context.DBClusterGroupIdentifier = this.DBClusterGroupIdentifier;
            #if MODULAR
            if (this.DBClusterGroupIdentifier == null && ParameterWasBound(nameof(this.DBClusterGroupIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter DBClusterGroupIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.DeletionProtection = this.DeletionProtection;
            context.EnableRouting = this.EnableRouting;
            context.EngineVersion = this.EngineVersion;
            context.PreferredBackupWindow = this.PreferredBackupWindow;
            context.PreferredMaintenanceWindow = this.PreferredMaintenanceWindow;
            context.RoutingEndpointConfiguration_NetworkType = this.RoutingEndpointConfiguration_NetworkType;
            if (this.RoutingEndpointConfiguration_Parameter != null)
            {
                context.RoutingEndpointConfiguration_Parameter = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.RoutingEndpointConfiguration_Parameter.Keys)
                {
                    context.RoutingEndpointConfiguration_Parameter.Add((String)hashKey, (System.String)(this.RoutingEndpointConfiguration_Parameter[hashKey]));
                }
            }
            if (this.RoutingEndpointConfiguration_VpcSecurityGroupId != null)
            {
                context.RoutingEndpointConfiguration_VpcSecurityGroupId = new List<System.String>(this.RoutingEndpointConfiguration_VpcSecurityGroupId);
            }
            if (this.RoutingEndpointConfiguration_VpcSubnetId != null)
            {
                context.RoutingEndpointConfiguration_VpcSubnetId = new List<System.String>(this.RoutingEndpointConfiguration_VpcSubnetId);
            }
            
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
            var request = new Amazon.RDS.Model.ModifyDBClusterGroupRequest();
            
            if (cmdletContext.AdminUserPassword != null)
            {
                request.AdminUserPassword = cmdletContext.AdminUserPassword;
            }
            if (cmdletContext.AdminUsername != null)
            {
                request.AdminUsername = cmdletContext.AdminUsername;
            }
            if (cmdletContext.ApplyImmediately != null)
            {
                request.ApplyImmediately = cmdletContext.ApplyImmediately.Value;
            }
            if (cmdletContext.BackupRetentionPeriod != null)
            {
                request.BackupRetentionPeriod = cmdletContext.BackupRetentionPeriod.Value;
            }
            if (cmdletContext.CopyTagsToSnapshot != null)
            {
                request.CopyTagsToSnapshot = cmdletContext.CopyTagsToSnapshot.Value;
            }
            if (cmdletContext.DBClusterGroupIdentifier != null)
            {
                request.DBClusterGroupIdentifier = cmdletContext.DBClusterGroupIdentifier;
            }
            if (cmdletContext.DeletionProtection != null)
            {
                request.DeletionProtection = cmdletContext.DeletionProtection.Value;
            }
            if (cmdletContext.EnableRouting != null)
            {
                request.EnableRouting = cmdletContext.EnableRouting.Value;
            }
            if (cmdletContext.EngineVersion != null)
            {
                request.EngineVersion = cmdletContext.EngineVersion;
            }
            if (cmdletContext.PreferredBackupWindow != null)
            {
                request.PreferredBackupWindow = cmdletContext.PreferredBackupWindow;
            }
            if (cmdletContext.PreferredMaintenanceWindow != null)
            {
                request.PreferredMaintenanceWindow = cmdletContext.PreferredMaintenanceWindow;
            }
            
             // populate RoutingEndpointConfiguration
            var requestRoutingEndpointConfigurationIsNull = true;
            request.RoutingEndpointConfiguration = new Amazon.RDS.Model.RoutingEndpointConfiguration();
            Amazon.RDS.EndpointNetworkType requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType = null;
            if (cmdletContext.RoutingEndpointConfiguration_NetworkType != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType = cmdletContext.RoutingEndpointConfiguration_NetworkType;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType != null)
            {
                request.RoutingEndpointConfiguration.NetworkType = requestRoutingEndpointConfiguration_routingEndpointConfiguration_NetworkType;
                requestRoutingEndpointConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter = null;
            if (cmdletContext.RoutingEndpointConfiguration_Parameter != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter = cmdletContext.RoutingEndpointConfiguration_Parameter;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter != null)
            {
                request.RoutingEndpointConfiguration.Parameters = requestRoutingEndpointConfiguration_routingEndpointConfiguration_Parameter;
                requestRoutingEndpointConfigurationIsNull = false;
            }
            List<System.String> requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId = null;
            if (cmdletContext.RoutingEndpointConfiguration_VpcSecurityGroupId != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId = cmdletContext.RoutingEndpointConfiguration_VpcSecurityGroupId;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId != null)
            {
                request.RoutingEndpointConfiguration.VpcSecurityGroupIds = requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSecurityGroupId;
                requestRoutingEndpointConfigurationIsNull = false;
            }
            List<System.String> requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId = null;
            if (cmdletContext.RoutingEndpointConfiguration_VpcSubnetId != null)
            {
                requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId = cmdletContext.RoutingEndpointConfiguration_VpcSubnetId;
            }
            if (requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId != null)
            {
                request.RoutingEndpointConfiguration.VpcSubnetIds = requestRoutingEndpointConfiguration_routingEndpointConfiguration_VpcSubnetId;
                requestRoutingEndpointConfigurationIsNull = false;
            }
             // determine if request.RoutingEndpointConfiguration should be set to null
            if (requestRoutingEndpointConfigurationIsNull)
            {
                request.RoutingEndpointConfiguration = null;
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
        
        private Amazon.RDS.Model.ModifyDBClusterGroupResponse CallAWSServiceOperation(IAmazonRDS client, Amazon.RDS.Model.ModifyDBClusterGroupRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Relational Database Service", "ModifyDBClusterGroup");
            try
            {
                return client.ModifyDBClusterGroupAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AdminUserPassword { get; set; }
            public System.String AdminUsername { get; set; }
            public System.Boolean? ApplyImmediately { get; set; }
            public System.Int32? BackupRetentionPeriod { get; set; }
            public System.Boolean? CopyTagsToSnapshot { get; set; }
            public System.String DBClusterGroupIdentifier { get; set; }
            public System.Boolean? DeletionProtection { get; set; }
            public System.Boolean? EnableRouting { get; set; }
            public System.String EngineVersion { get; set; }
            public System.String PreferredBackupWindow { get; set; }
            public System.String PreferredMaintenanceWindow { get; set; }
            public Amazon.RDS.EndpointNetworkType RoutingEndpointConfiguration_NetworkType { get; set; }
            public Dictionary<System.String, System.String> RoutingEndpointConfiguration_Parameter { get; set; }
            public List<System.String> RoutingEndpointConfiguration_VpcSecurityGroupId { get; set; }
            public List<System.String> RoutingEndpointConfiguration_VpcSubnetId { get; set; }
            public System.Func<Amazon.RDS.Model.ModifyDBClusterGroupResponse, EditRDSDBClusterGroupCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.DBClusterGroup;
        }
        
    }
}
