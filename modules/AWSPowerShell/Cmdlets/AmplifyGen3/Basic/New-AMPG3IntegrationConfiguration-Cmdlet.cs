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
using Amazon.AmplifyGen3;
using Amazon.AmplifyGen3.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AMPG3
{
    /// <summary>
    /// Creates an integration configuration that makes an external resource available to
    /// app environments. Amplify Gen 3 handles IAM permissions and credential management
    /// automatically, so there are no role assumptions in your application code.
    /// </summary>
    [Cmdlet("New", "AMPG3IntegrationConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the AWS Amplify Gen 3 CreateIntegrationConfiguration API operation.", Operation = new[] {"CreateIntegrationConfiguration"}, SelectReturnType = typeof(Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse))]
    [AWSCmdletOutput("System.String or Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAMPG3IntegrationConfigurationCmdlet : AmazonAmplifyGen3ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ResourceConfiguration_S3_BucketArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Amazon S3 bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ResourceConfiguration_S3_BucketArn { get; set; }
        #endregion
        
        #region Parameter ResourceConfiguration_Dsql_ClusterArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Amazon Aurora DSQL cluster.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ResourceConfiguration_Dsql_ClusterArn { get; set; }
        #endregion
        
        #region Parameter ResourceConfiguration_Dsql_DatabaseUser
        /// <summary>
        /// <para>
        /// <para>The database user to connect as.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ResourceConfiguration_Dsql_DatabaseUser { get; set; }
        #endregion
        
        #region Parameter EnvironmentVariable
        /// <summary>
        /// <para>
        /// <para>The environment variables.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EnvironmentVariables")]
        public Amazon.AmplifyGen3.Model.IntegrationEnvironmentVariableInput[] EnvironmentVariable { get; set; }
        #endregion
        
        #region Parameter IntegrationName
        /// <summary>
        /// <para>
        /// <para>The name of the integration.</para>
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
        public System.String IntegrationName { get; set; }
        #endregion
        
        #region Parameter IntegrationTypeId
        /// <summary>
        /// <para>
        /// <para>The ID of the integration type.</para>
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
        public System.String IntegrationTypeId { get; set; }
        #endregion
        
        #region Parameter ResourceConfiguration_Bedrock_ModelId
        /// <summary>
        /// <para>
        /// <para>The ID of the Amazon Bedrock model.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ResourceConfiguration_Bedrock_ModelId { get; set; }
        #endregion
        
        #region Parameter ResourceConfiguration_Bedrock_RegionName
        /// <summary>
        /// <para>
        /// <para>The AWS Region of the resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ResourceConfiguration_Bedrock_RegionName { get; set; }
        #endregion
        
        #region Parameter ResourceConfiguration_Custom_ResourceArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ResourceConfiguration_Custom_ResourceArn { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to apply to the resource.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'IntegrationArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse).
        /// Specifying the name of a property of type Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "IntegrationArn";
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
                nameof(this.IntegrationTypeId),
                nameof(this.IntegrationName)
            };
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(targetParameterNames, MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AMPG3IntegrationConfiguration (CreateIntegrationConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse, NewAMPG3IntegrationConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.EnvironmentVariable != null)
            {
                context.EnvironmentVariable = new List<Amazon.AmplifyGen3.Model.IntegrationEnvironmentVariableInput>(this.EnvironmentVariable);
            }
            context.IntegrationName = this.IntegrationName;
            #if MODULAR
            if (this.IntegrationName == null && ParameterWasBound(nameof(this.IntegrationName)))
            {
                WriteWarning("You are passing $null as a value for parameter IntegrationName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.IntegrationTypeId = this.IntegrationTypeId;
            #if MODULAR
            if (this.IntegrationTypeId == null && ParameterWasBound(nameof(this.IntegrationTypeId)))
            {
                WriteWarning("You are passing $null as a value for parameter IntegrationTypeId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ResourceConfiguration_Bedrock_ModelId = this.ResourceConfiguration_Bedrock_ModelId;
            context.ResourceConfiguration_Bedrock_RegionName = this.ResourceConfiguration_Bedrock_RegionName;
            context.ResourceConfiguration_Custom_ResourceArn = this.ResourceConfiguration_Custom_ResourceArn;
            context.ResourceConfiguration_Dsql_ClusterArn = this.ResourceConfiguration_Dsql_ClusterArn;
            context.ResourceConfiguration_Dsql_DatabaseUser = this.ResourceConfiguration_Dsql_DatabaseUser;
            context.ResourceConfiguration_S3_BucketArn = this.ResourceConfiguration_S3_BucketArn;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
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
            var request = new Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationRequest();
            
            if (cmdletContext.EnvironmentVariable != null)
            {
                request.EnvironmentVariables = cmdletContext.EnvironmentVariable;
            }
            if (cmdletContext.IntegrationName != null)
            {
                request.IntegrationName = cmdletContext.IntegrationName;
            }
            if (cmdletContext.IntegrationTypeId != null)
            {
                request.IntegrationTypeId = cmdletContext.IntegrationTypeId;
            }
            
             // populate ResourceConfiguration
            var requestResourceConfigurationIsNull = true;
            request.ResourceConfiguration = new Amazon.AmplifyGen3.Model.ResourceConfiguration();
            Amazon.AmplifyGen3.Model.CustomConfiguration requestResourceConfiguration_resourceConfiguration_Custom = null;
            
             // populate Custom
            var requestResourceConfiguration_resourceConfiguration_CustomIsNull = true;
            requestResourceConfiguration_resourceConfiguration_Custom = new Amazon.AmplifyGen3.Model.CustomConfiguration();
            System.String requestResourceConfiguration_resourceConfiguration_Custom_resourceConfiguration_Custom_ResourceArn = null;
            if (cmdletContext.ResourceConfiguration_Custom_ResourceArn != null)
            {
                requestResourceConfiguration_resourceConfiguration_Custom_resourceConfiguration_Custom_ResourceArn = cmdletContext.ResourceConfiguration_Custom_ResourceArn;
            }
            if (requestResourceConfiguration_resourceConfiguration_Custom_resourceConfiguration_Custom_ResourceArn != null)
            {
                requestResourceConfiguration_resourceConfiguration_Custom.ResourceArn = requestResourceConfiguration_resourceConfiguration_Custom_resourceConfiguration_Custom_ResourceArn;
                requestResourceConfiguration_resourceConfiguration_CustomIsNull = false;
            }
             // determine if requestResourceConfiguration_resourceConfiguration_Custom should be set to null
            if (requestResourceConfiguration_resourceConfiguration_CustomIsNull)
            {
                requestResourceConfiguration_resourceConfiguration_Custom = null;
            }
            if (requestResourceConfiguration_resourceConfiguration_Custom != null)
            {
                request.ResourceConfiguration.Custom = requestResourceConfiguration_resourceConfiguration_Custom;
                requestResourceConfigurationIsNull = false;
            }
            Amazon.AmplifyGen3.Model.S3Configuration requestResourceConfiguration_resourceConfiguration_S3 = null;
            
             // populate S3
            var requestResourceConfiguration_resourceConfiguration_S3IsNull = true;
            requestResourceConfiguration_resourceConfiguration_S3 = new Amazon.AmplifyGen3.Model.S3Configuration();
            System.String requestResourceConfiguration_resourceConfiguration_S3_resourceConfiguration_S3_BucketArn = null;
            if (cmdletContext.ResourceConfiguration_S3_BucketArn != null)
            {
                requestResourceConfiguration_resourceConfiguration_S3_resourceConfiguration_S3_BucketArn = cmdletContext.ResourceConfiguration_S3_BucketArn;
            }
            if (requestResourceConfiguration_resourceConfiguration_S3_resourceConfiguration_S3_BucketArn != null)
            {
                requestResourceConfiguration_resourceConfiguration_S3.BucketArn = requestResourceConfiguration_resourceConfiguration_S3_resourceConfiguration_S3_BucketArn;
                requestResourceConfiguration_resourceConfiguration_S3IsNull = false;
            }
             // determine if requestResourceConfiguration_resourceConfiguration_S3 should be set to null
            if (requestResourceConfiguration_resourceConfiguration_S3IsNull)
            {
                requestResourceConfiguration_resourceConfiguration_S3 = null;
            }
            if (requestResourceConfiguration_resourceConfiguration_S3 != null)
            {
                request.ResourceConfiguration.S3 = requestResourceConfiguration_resourceConfiguration_S3;
                requestResourceConfigurationIsNull = false;
            }
            Amazon.AmplifyGen3.Model.BedrockConfiguration requestResourceConfiguration_resourceConfiguration_Bedrock = null;
            
             // populate Bedrock
            var requestResourceConfiguration_resourceConfiguration_BedrockIsNull = true;
            requestResourceConfiguration_resourceConfiguration_Bedrock = new Amazon.AmplifyGen3.Model.BedrockConfiguration();
            System.String requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_ModelId = null;
            if (cmdletContext.ResourceConfiguration_Bedrock_ModelId != null)
            {
                requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_ModelId = cmdletContext.ResourceConfiguration_Bedrock_ModelId;
            }
            if (requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_ModelId != null)
            {
                requestResourceConfiguration_resourceConfiguration_Bedrock.ModelId = requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_ModelId;
                requestResourceConfiguration_resourceConfiguration_BedrockIsNull = false;
            }
            System.String requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_RegionName = null;
            if (cmdletContext.ResourceConfiguration_Bedrock_RegionName != null)
            {
                requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_RegionName = cmdletContext.ResourceConfiguration_Bedrock_RegionName;
            }
            if (requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_RegionName != null)
            {
                requestResourceConfiguration_resourceConfiguration_Bedrock.RegionName = requestResourceConfiguration_resourceConfiguration_Bedrock_resourceConfiguration_Bedrock_RegionName;
                requestResourceConfiguration_resourceConfiguration_BedrockIsNull = false;
            }
             // determine if requestResourceConfiguration_resourceConfiguration_Bedrock should be set to null
            if (requestResourceConfiguration_resourceConfiguration_BedrockIsNull)
            {
                requestResourceConfiguration_resourceConfiguration_Bedrock = null;
            }
            if (requestResourceConfiguration_resourceConfiguration_Bedrock != null)
            {
                request.ResourceConfiguration.Bedrock = requestResourceConfiguration_resourceConfiguration_Bedrock;
                requestResourceConfigurationIsNull = false;
            }
            Amazon.AmplifyGen3.Model.DsqlConfiguration requestResourceConfiguration_resourceConfiguration_Dsql = null;
            
             // populate Dsql
            var requestResourceConfiguration_resourceConfiguration_DsqlIsNull = true;
            requestResourceConfiguration_resourceConfiguration_Dsql = new Amazon.AmplifyGen3.Model.DsqlConfiguration();
            System.String requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_ClusterArn = null;
            if (cmdletContext.ResourceConfiguration_Dsql_ClusterArn != null)
            {
                requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_ClusterArn = cmdletContext.ResourceConfiguration_Dsql_ClusterArn;
            }
            if (requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_ClusterArn != null)
            {
                requestResourceConfiguration_resourceConfiguration_Dsql.ClusterArn = requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_ClusterArn;
                requestResourceConfiguration_resourceConfiguration_DsqlIsNull = false;
            }
            System.String requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_DatabaseUser = null;
            if (cmdletContext.ResourceConfiguration_Dsql_DatabaseUser != null)
            {
                requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_DatabaseUser = cmdletContext.ResourceConfiguration_Dsql_DatabaseUser;
            }
            if (requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_DatabaseUser != null)
            {
                requestResourceConfiguration_resourceConfiguration_Dsql.DatabaseUser = requestResourceConfiguration_resourceConfiguration_Dsql_resourceConfiguration_Dsql_DatabaseUser;
                requestResourceConfiguration_resourceConfiguration_DsqlIsNull = false;
            }
             // determine if requestResourceConfiguration_resourceConfiguration_Dsql should be set to null
            if (requestResourceConfiguration_resourceConfiguration_DsqlIsNull)
            {
                requestResourceConfiguration_resourceConfiguration_Dsql = null;
            }
            if (requestResourceConfiguration_resourceConfiguration_Dsql != null)
            {
                request.ResourceConfiguration.Dsql = requestResourceConfiguration_resourceConfiguration_Dsql;
                requestResourceConfigurationIsNull = false;
            }
             // determine if request.ResourceConfiguration should be set to null
            if (requestResourceConfigurationIsNull)
            {
                request.ResourceConfiguration = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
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
        
        private Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse CallAWSServiceOperation(IAmazonAmplifyGen3 client, Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Amplify Gen 3", "CreateIntegrationConfiguration");
            try
            {
                return client.CreateIntegrationConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.AmplifyGen3.Model.IntegrationEnvironmentVariableInput> EnvironmentVariable { get; set; }
            public System.String IntegrationName { get; set; }
            public System.String IntegrationTypeId { get; set; }
            public System.String ResourceConfiguration_Bedrock_ModelId { get; set; }
            public System.String ResourceConfiguration_Bedrock_RegionName { get; set; }
            public System.String ResourceConfiguration_Custom_ResourceArn { get; set; }
            public System.String ResourceConfiguration_Dsql_ClusterArn { get; set; }
            public System.String ResourceConfiguration_Dsql_DatabaseUser { get; set; }
            public System.String ResourceConfiguration_S3_BucketArn { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.AmplifyGen3.Model.CreateIntegrationConfigurationResponse, NewAMPG3IntegrationConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.IntegrationArn;
        }
        
    }
}
