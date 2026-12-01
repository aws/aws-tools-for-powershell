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
using Amazon.BedrockAgentCoreControl;
using Amazon.BedrockAgentCoreControl.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.BACC
{
    /// <summary>
    /// Updates an existing Amazon Secure Agent.
    /// </summary>
    [Cmdlet("Update", "BACCAgentRuntime", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore Control UpdateAgentRuntime API operation.", Operation = new[] {"UpdateAgentRuntime"}, SelectReturnType = typeof(Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse",
        "This cmdlet returns an Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse object containing multiple properties."
    )]
    public partial class UpdateBACCAgentRuntimeCmdlet : AmazonBedrockAgentCoreControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping
        /// <summary>
        /// <para>
        /// <para>A map that associates each scope in <c>allowedScopes</c> with a corresponding advertised
        /// scope value. The advertised scope appears in OAuth protected resource metadata and
        /// <c>WWW-Authenticate</c> response headers. Use this parameter when the scope that clients
        /// request from your identity provider differs from the scope in the validated token.
        /// Each key is a scope from <c>allowedScopes</c> that the service uses for token validation.
        /// Each value is the corresponding scope that the service advertises to clients. Scopes
        /// without a mapping entry appear unchanged to clients.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping { get; set; }
        #endregion
        
        #region Parameter AgentRuntimeId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the AgentCore Runtime to update.</para>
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
        public System.String AgentRuntimeId { get; set; }
        #endregion
        
        #region Parameter CustomJWTAuthorizer_AllowedAudience
        /// <summary>
        /// <para>
        /// <para>Represents individual audience values that are validated in the incoming JWT token
        /// validation process.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience")]
        public System.String[] CustomJWTAuthorizer_AllowedAudience { get; set; }
        #endregion
        
        #region Parameter CustomJWTAuthorizer_AllowedClient
        /// <summary>
        /// <para>
        /// <para>Represents individual client IDs that are validated in the incoming JWT token validation
        /// process.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClients")]
        public System.String[] CustomJWTAuthorizer_AllowedClient { get; set; }
        #endregion
        
        #region Parameter AllowedPort
        /// <summary>
        /// <para>
        /// <para>The updated additional ports on the AgentCore Runtime that are reachable through the
        /// runtime's session URL. Specify one to five non-overlapping entries, each containing
        /// either a single port or an inclusive port range. Ports must be between <c>8000</c>
        /// and <c>12000</c>, excluding the reserved port <c>8443</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AllowedPorts")]
        public Amazon.BedrockAgentCoreControl.Model.AllowedPort[] AllowedPort { get; set; }
        #endregion
        
        #region Parameter CustomJWTAuthorizer_AllowedScope
        /// <summary>
        /// <para>
        /// <para>An array of scopes that are allowed to access the token.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScopes")]
        public System.String[] CustomJWTAuthorizer_AllowedScope { get; set; }
        #endregion
        
        #region Parameter S3_Bucket
        /// <summary>
        /// <para>
        /// <para>The name of the Amazon S3 bucket. This bucket contains the stored data.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgentRuntimeArtifact_CodeConfiguration_Code_S3_Bucket")]
        public System.String S3_Bucket { get; set; }
        #endregion
        
        #region Parameter CapacityProviderConfiguration_CapacityProviderArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the capacity provider to use for the AgentCore Runtime.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CapacityProviderConfiguration_CapacityProviderArn { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration
        /// <summary>
        /// <para>
        /// <para>The private certificate authority (CA) configurations for the identity provider. Use
        /// this to have AgentCore Identity trust a private CA when establishing TLS connections
        /// to identity provider endpoints. You can specify only one certificate authority configuration
        /// in this list. Provide the certificate by reference to an Amazon S3 object or an Amazon
        /// Web Services Secrets Manager secret. You can use this only together with <c>privateEndpoint</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration[] AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration { get; set; }
        #endregion
        
        #region Parameter ContainerConfiguration_ContainerUri
        /// <summary>
        /// <para>
        /// <para>The ECR URI of the container.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgentRuntimeArtifact_ContainerConfiguration_ContainerUri")]
        public System.String ContainerConfiguration_ContainerUri { get; set; }
        #endregion
        
        #region Parameter CpuConfiguration
        /// <summary>
        /// <para>
        /// <para>The CPU configurations for the AgentCore Runtime. Immutable after creation. Supported
        /// only with Runtime platform version V2.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CpuConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.CpuConfiguration[] CpuConfiguration { get; set; }
        #endregion
        
        #region Parameter CustomJWTAuthorizer_CustomClaim
        /// <summary>
        /// <para>
        /// <para>An array of objects that define a custom claim validation name, value, and operation
        /// </para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaims")]
        public Amazon.BedrockAgentCoreControl.Model.CustomClaimValidationType[] CustomJWTAuthorizer_CustomClaim { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The updated description of the AgentCore Runtime.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter CustomJWTAuthorizer_DiscoveryUrl
        /// <summary>
        /// <para>
        /// <para>This URL is used to fetch OpenID Connect configuration or authorization server metadata
        /// for validating incoming tokens.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl")]
        public System.String CustomJWTAuthorizer_DiscoveryUrl { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType
        /// <summary>
        /// <para>
        /// <para>The IP address type for the resource configuration endpoint.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.EndpointIpAddressType")]
        public Amazon.BedrockAgentCoreControl.EndpointIpAddressType AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType { get; set; }
        #endregion
        
        #region Parameter CodeConfiguration_EntryPoint
        /// <summary>
        /// <para>
        /// <para>The entry point for the code execution, specifying the function or method that should
        /// be invoked when the code runs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgentRuntimeArtifact_CodeConfiguration_EntryPoint")]
        public System.String[] CodeConfiguration_EntryPoint { get; set; }
        #endregion
        
        #region Parameter EnvironmentVariable
        /// <summary>
        /// <para>
        /// <para>Updated environment variables to set in the AgentCore Runtime environment.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("EnvironmentVariables")]
        public System.Collections.Hashtable EnvironmentVariable { get; set; }
        #endregion
        
        #region Parameter FilesystemConfiguration
        /// <summary>
        /// <para>
        /// <para>The updated filesystem configurations to mount into the AgentCore Runtime.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("FilesystemConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.FilesystemConfiguration[] FilesystemConfiguration { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment
        /// <summary>
        /// <para>
        /// <para>The list of hosting environments whose workloads are allowed to invoke the target.
        /// At launch, the only supported hosting environment is AgentCore Gateway.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironments")]
        public Amazon.BedrockAgentCoreControl.Model.HostingEnvironment[] AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment { get; set; }
        #endregion
        
        #region Parameter LifecycleConfiguration_IdleRuntimeSessionTimeout
        /// <summary>
        /// <para>
        /// <para>Timeout in seconds for idle runtime sessions. When a session remains idle for this
        /// duration, it will be automatically terminated. Default: 900 seconds (15 minutes).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? LifecycleConfiguration_IdleRuntimeSessionTimeout { get; set; }
        #endregion
        
        #region Parameter LifecycleConfiguration_MaxLifetime
        /// <summary>
        /// <para>
        /// <para>Maximum lifetime for the instance in seconds. Once reached, instances will be automatically
        /// terminated and replaced. Default: 28800 seconds (8 hours).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? LifecycleConfiguration_MaxLifetime { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_NetworkMode
        /// <summary>
        /// <para>
        /// <para>The network mode for the AgentCore Runtime.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.NetworkMode")]
        public Amazon.BedrockAgentCoreControl.NetworkMode NetworkConfiguration_NetworkMode { get; set; }
        #endregion
        
        #region Parameter HooksConfiguration_Build_Warmup_Action_HttpPost_Path
        /// <summary>
        /// <para>
        /// <para>The path in the agent's container that AgentCore Runtime sends the <c>POST</c> request
        /// to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String HooksConfiguration_Build_Warmup_Action_HttpPost_Path { get; set; }
        #endregion
        
        #region Parameter ProtocolConfiguration_Path
        /// <summary>
        /// <para>
        /// <para>The path on which the agent server accepts requests. The path must begin with <c>/</c>.
        /// When this field is omitted, the default is <c>/invocations</c> for <c>HTTP</c> and
        /// <c>AGUI</c>, <c>/mcp</c> for <c>MCP</c>, and <c>/</c> for <c>A2A</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ProtocolConfiguration_Path { get; set; }
        #endregion
        
        #region Parameter PlatformVersion
        /// <summary>
        /// <para>
        /// <para>The updated version of the runtime platform to use for the AgentCore Runtime.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PlatformVersion { get; set; }
        #endregion
        
        #region Parameter HooksConfiguration_Build_Warmup_Action_HttpPost_Port
        /// <summary>
        /// <para>
        /// <para>The port in the agent's container that AgentCore Runtime sends the <c>POST</c> request
        /// to. If you don't specify a port, the default is the runtime's server port: the port
        /// in the protocol configuration if one is set, otherwise the protocol's default port.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? HooksConfiguration_Build_Warmup_Action_HttpPost_Port { get; set; }
        #endregion
        
        #region Parameter ProtocolConfiguration_Port
        /// <summary>
        /// <para>
        /// <para>The port on which the agent server listens. The port must be between <c>8000</c> and
        /// <c>12000</c>, excluding the reserved port <c>8443</c>. When this field is omitted,
        /// the default is <c>8080</c> for <c>HTTP</c> and <c>AGUI</c>, <c>8000</c> for <c>MCP</c>,
        /// and <c>9000</c> for <c>A2A</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ProtocolConfiguration_Port { get; set; }
        #endregion
        
        #region Parameter S3_Prefix
        /// <summary>
        /// <para>
        /// <para>The prefix for objects in the Amazon S3 bucket. This prefix is added to the object
        /// keys to organize the data.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgentRuntimeArtifact_CodeConfiguration_Code_S3_Prefix")]
        public System.String S3_Prefix { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride
        /// <summary>
        /// <para>
        /// <para>The private endpoint overrides for the custom JWT authorizer configuration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverrides")]
        public Amazon.BedrockAgentCoreControl.Model.PrivateEndpointOverride[] AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride { get; set; }
        #endregion
        
        #region Parameter CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode
        /// <summary>
        /// <para>
        /// <para>The privilege mode of the agents. If you omit this field, the agents run in <c>STANDARD</c>
        /// privilege mode. The following values are possible:</para><ul><li><para><c>STANDARD</c> – The agent runs without elevated privileges. This is the default.</para></li><li><para><c>PRIVILEGED</c> – The agent runs with elevated privileges on its instance. Use
        /// this mode for agents that build container images, run containers, or install system
        /// packages. A session that runs a <c>PRIVILEGED</c> agent runs only that agent.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PrivilegeMode")]
        public Amazon.BedrockAgentCoreControl.PrivilegeMode CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode { get; set; }
        #endregion
        
        #region Parameter RequestHeaderConfiguration_RequestHeaderAllowlist
        /// <summary>
        /// <para>
        /// <para>A list of HTTP request headers that are allowed to be passed through to the runtime.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] RequestHeaderConfiguration_RequestHeaderAllowlist { get; set; }
        #endregion
        
        #region Parameter MetadataConfiguration_RequireMMDSV2
        /// <summary>
        /// <para>
        /// <para>Enables MMDSv2 (microVM Metadata Service Version 2) requirement for the agent runtime.
        /// When set to <c>true</c>, the runtime microVM will only accept MMDSv2 requests.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? MetadataConfiguration_RequireMMDSV2 { get; set; }
        #endregion
        
        #region Parameter NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint
        /// <summary>
        /// <para>
        /// <note><para>This field applies only to Agent Runtimes. It is not applicable to Browsers or Code
        /// Interpreters.</para></note><para>Controls whether a service-managed Amazon S3 gateway endpoint is provisioned in the
        /// VPC network topology for the agent runtime. This gateway is used by Amazon Bedrock
        /// AgentCore Runtime to download code and container images during agent startup.</para><para>Starting May 5, 2026, Amazon Bedrock AgentCore Runtime is gradually rolling out a
        /// change to how network isolation is configured for VPC mode agents. Agent runtimes
        /// created on or after this rollout will no longer include the service-managed Amazon
        /// S3 gateway. Instead, all network access, including to Amazon S3, is governed exclusively
        /// by your VPC configuration. This field cannot be set on agent runtimes created after
        /// the rollout. Passing this field in an <c>UpdateAgentRuntime</c> request for these
        /// agent runtimes returns a <c>ValidationException</c>.</para><para>Agent runtimes created before the rollout are not affected and continue to operate
        /// with the service-managed Amazon S3 gateway. To enforce full VPC network isolation
        /// on these existing agent runtimes, set this field to <c>false</c> via the <c>UpdateAgentRuntime</c>
        /// API. Before opting out, ensure your VPC provides the Amazon S3 access required for
        /// agent startup. If this field is not specified or is set to <c>true</c>, the service-managed
        /// Amazon S3 gateway remains provisioned.</para><para>This field is only supported in the <c>UpdateAgentRuntime</c> API for pre-rollout
        /// agent runtimes. Passing this field in a <c>CreateAgentRuntime</c> request returns
        /// a <c>ValidationException</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier
        /// <summary>
        /// <para>
        /// <para>The ARN or ID of the VPC Lattice resource configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier { get; set; }
        #endregion
        
        #region Parameter ResourceConfiguration
        /// <summary>
        /// <para>
        /// <para>The updated resource configurations for the AgentCore Runtime. You can specify at
        /// most one resource configuration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ResourceConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.ResourceConfiguration[] ResourceConfiguration { get; set; }
        #endregion
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// <para>The updated IAM role ARN that provides permissions for the AgentCore Runtime.</para>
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
        public System.String RoleArn { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain
        /// <summary>
        /// <para>
        /// <para>An intermediate domain to use as the resource configuration endpoint instead of the
        /// actual target domain. Use this when you want to route traffic through an intermediate
        /// component such as a VPC endpoint or internal load balancer. For more information,
        /// see xref:lattice-vpc-egress-routing-domain[Route traffic through an intermediate domain].</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain { get; set; }
        #endregion
        
        #region Parameter CodeConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The runtime environment for executing the agent code. Specify the programming language
        /// and version to use for the agent runtime. For valid values, see the list of supported
        /// runtimes.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgentRuntimeArtifact_CodeConfiguration_Runtime")]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.AgentManagedRuntimeType")]
        public Amazon.BedrockAgentCoreControl.AgentManagedRuntimeType CodeConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId
        /// <summary>
        /// <para>
        /// <para>The security group IDs to associate with the VPC Lattice resource gateway. If not
        /// specified, the default security group for the VPC is used.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupIds")]
        public System.String[] AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId { get; set; }
        #endregion
        
        #region Parameter NetworkModeConfig_SecurityGroup
        /// <summary>
        /// <para>
        /// <para>The security groups associated with the VPC configuration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NetworkConfiguration_NetworkModeConfig_SecurityGroups")]
        public System.String[] NetworkModeConfig_SecurityGroup { get; set; }
        #endregion
        
        #region Parameter ProtocolConfiguration_ServerProtocol
        /// <summary>
        /// <para>
        /// <para>The server protocol for the agent runtime. This field specifies which protocol the
        /// agent runtime uses to communicate with clients.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.ServerProtocol")]
        public Amazon.BedrockAgentCoreControl.ServerProtocol ProtocolConfiguration_ServerProtocol { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId
        /// <summary>
        /// <para>
        /// <para>The subnet IDs within the VPC where the VPC Lattice resource gateway is placed.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetIds")]
        public System.String[] AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId { get; set; }
        #endregion
        
        #region Parameter NetworkModeConfig_Subnet
        /// <summary>
        /// <para>
        /// <para>The subnets associated with the VPC configuration.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("NetworkConfiguration_NetworkModeConfig_Subnets")]
        public System.String[] NetworkModeConfig_Subnet { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag
        /// <summary>
        /// <para>
        /// <para>Tags to apply to the managed VPC Lattice resource gateway.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tags")]
        public System.Collections.Hashtable AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag { get; set; }
        #endregion
        
        #region Parameter S3_VersionId
        /// <summary>
        /// <para>
        /// <para>The version ID of the Amazon Amazon S3 object. If not specified, the latest version
        /// of the object is used.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AgentRuntimeArtifact_CodeConfiguration_Code_S3_VersionId")]
        public System.String S3_VersionId { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier
        /// <summary>
        /// <para>
        /// <para>The ID of the VPC that contains your private resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier { get; set; }
        #endregion
        
        #region Parameter AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity
        /// <summary>
        /// <para>
        /// <para>The list of workload identities that are allowed to invoke the target.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentities")]
        public System.String[] AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity { get; set; }
        #endregion
        
        #region Parameter WorkloadIdentityTemplateArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of a workload identity template to replace the runtime's
        /// current template. You can change the template only on a runtime that was created with
        /// one; a runtime created without a template can't have one added. Omit this field to
        /// keep the runtime's current template. The new template must be in your own account
        /// or owned by your organization, and you need the <c>iam:PassWorkloadIdentityTemplate</c>
        /// permission to pass it.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkloadIdentityTemplateArn { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier to ensure idempotency of the request.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.AgentRuntimeId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-BACCAgentRuntime (UpdateAgentRuntime)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse, UpdateBACCAgentRuntimeCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.S3_Bucket = this.S3_Bucket;
            context.S3_Prefix = this.S3_Prefix;
            context.S3_VersionId = this.S3_VersionId;
            if (this.CodeConfiguration_EntryPoint != null)
            {
                context.CodeConfiguration_EntryPoint = new List<System.String>(this.CodeConfiguration_EntryPoint);
            }
            context.CodeConfiguration_Runtime = this.CodeConfiguration_Runtime;
            context.ContainerConfiguration_ContainerUri = this.ContainerConfiguration_ContainerUri;
            context.AgentRuntimeId = this.AgentRuntimeId;
            #if MODULAR
            if (this.AgentRuntimeId == null && ParameterWasBound(nameof(this.AgentRuntimeId)))
            {
                WriteWarning("You are passing $null as a value for parameter AgentRuntimeId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.AllowedPort != null)
            {
                context.AllowedPort = new List<Amazon.BedrockAgentCoreControl.Model.AllowedPort>(this.AllowedPort);
            }
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.Keys)
                {
                    context.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.Add((String)hashKey, (System.String)(this.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping[hashKey]));
                }
            }
            if (this.CustomJWTAuthorizer_AllowedAudience != null)
            {
                context.CustomJWTAuthorizer_AllowedAudience = new List<System.String>(this.CustomJWTAuthorizer_AllowedAudience);
            }
            if (this.CustomJWTAuthorizer_AllowedClient != null)
            {
                context.CustomJWTAuthorizer_AllowedClient = new List<System.String>(this.CustomJWTAuthorizer_AllowedClient);
            }
            if (this.CustomJWTAuthorizer_AllowedScope != null)
            {
                context.CustomJWTAuthorizer_AllowedScope = new List<System.String>(this.CustomJWTAuthorizer_AllowedScope);
            }
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment = new List<Amazon.BedrockAgentCoreControl.Model.HostingEnvironment>(this.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment);
            }
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity = new List<System.String>(this.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity);
            }
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration>(this.AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration);
            }
            if (this.CustomJWTAuthorizer_CustomClaim != null)
            {
                context.CustomJWTAuthorizer_CustomClaim = new List<Amazon.BedrockAgentCoreControl.Model.CustomClaimValidationType>(this.CustomJWTAuthorizer_CustomClaim);
            }
            context.CustomJWTAuthorizer_DiscoveryUrl = this.CustomJWTAuthorizer_DiscoveryUrl;
            context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
            context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain = this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain;
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId = new List<System.String>(this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId);
            }
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId = new List<System.String>(this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId);
            }
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag.Keys)
                {
                    context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag.Add((String)hashKey, (System.String)(this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag[hashKey]));
                }
            }
            context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier = this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
            context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
            if (this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride != null)
            {
                context.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride = new List<Amazon.BedrockAgentCoreControl.Model.PrivateEndpointOverride>(this.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride);
            }
            context.CapacityProviderConfiguration_CapacityProviderArn = this.CapacityProviderConfiguration_CapacityProviderArn;
            context.CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode = this.CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode;
            context.ClientToken = this.ClientToken;
            if (this.CpuConfiguration != null)
            {
                context.CpuConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.CpuConfiguration>(this.CpuConfiguration);
            }
            context.Description = this.Description;
            if (this.EnvironmentVariable != null)
            {
                context.EnvironmentVariable = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.EnvironmentVariable.Keys)
                {
                    context.EnvironmentVariable.Add((String)hashKey, (System.String)(this.EnvironmentVariable[hashKey]));
                }
            }
            if (this.FilesystemConfiguration != null)
            {
                context.FilesystemConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.FilesystemConfiguration>(this.FilesystemConfiguration);
            }
            context.HooksConfiguration_Build_Warmup_Action_HttpPost_Path = this.HooksConfiguration_Build_Warmup_Action_HttpPost_Path;
            context.HooksConfiguration_Build_Warmup_Action_HttpPost_Port = this.HooksConfiguration_Build_Warmup_Action_HttpPost_Port;
            context.LifecycleConfiguration_IdleRuntimeSessionTimeout = this.LifecycleConfiguration_IdleRuntimeSessionTimeout;
            context.LifecycleConfiguration_MaxLifetime = this.LifecycleConfiguration_MaxLifetime;
            context.MetadataConfiguration_RequireMMDSV2 = this.MetadataConfiguration_RequireMMDSV2;
            context.NetworkConfiguration_NetworkMode = this.NetworkConfiguration_NetworkMode;
            context.NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint = this.NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint;
            if (this.NetworkModeConfig_SecurityGroup != null)
            {
                context.NetworkModeConfig_SecurityGroup = new List<System.String>(this.NetworkModeConfig_SecurityGroup);
            }
            if (this.NetworkModeConfig_Subnet != null)
            {
                context.NetworkModeConfig_Subnet = new List<System.String>(this.NetworkModeConfig_Subnet);
            }
            context.PlatformVersion = this.PlatformVersion;
            context.ProtocolConfiguration_Path = this.ProtocolConfiguration_Path;
            context.ProtocolConfiguration_Port = this.ProtocolConfiguration_Port;
            context.ProtocolConfiguration_ServerProtocol = this.ProtocolConfiguration_ServerProtocol;
            if (this.RequestHeaderConfiguration_RequestHeaderAllowlist != null)
            {
                context.RequestHeaderConfiguration_RequestHeaderAllowlist = new List<System.String>(this.RequestHeaderConfiguration_RequestHeaderAllowlist);
            }
            if (this.ResourceConfiguration != null)
            {
                context.ResourceConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.ResourceConfiguration>(this.ResourceConfiguration);
            }
            context.RoleArn = this.RoleArn;
            #if MODULAR
            if (this.RoleArn == null && ParameterWasBound(nameof(this.RoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter RoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.WorkloadIdentityTemplateArn = this.WorkloadIdentityTemplateArn;
            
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
            var request = new Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeRequest();
            
            
             // populate AgentRuntimeArtifact
            var requestAgentRuntimeArtifactIsNull = true;
            request.AgentRuntimeArtifact = new Amazon.BedrockAgentCoreControl.Model.AgentRuntimeArtifact();
            Amazon.BedrockAgentCoreControl.Model.ContainerConfiguration requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration = null;
            
             // populate ContainerConfiguration
            var requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfigurationIsNull = true;
            requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration = new Amazon.BedrockAgentCoreControl.Model.ContainerConfiguration();
            System.String requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration_containerConfiguration_ContainerUri = null;
            if (cmdletContext.ContainerConfiguration_ContainerUri != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration_containerConfiguration_ContainerUri = cmdletContext.ContainerConfiguration_ContainerUri;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration_containerConfiguration_ContainerUri != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration.ContainerUri = requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration_containerConfiguration_ContainerUri;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfigurationIsNull = false;
            }
             // determine if requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration should be set to null
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfigurationIsNull)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration = null;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration != null)
            {
                request.AgentRuntimeArtifact.ContainerConfiguration = requestAgentRuntimeArtifact_agentRuntimeArtifact_ContainerConfiguration;
                requestAgentRuntimeArtifactIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.CodeConfiguration requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration = null;
            
             // populate CodeConfiguration
            var requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfigurationIsNull = true;
            requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration = new Amazon.BedrockAgentCoreControl.Model.CodeConfiguration();
            List<System.String> requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_EntryPoint = null;
            if (cmdletContext.CodeConfiguration_EntryPoint != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_EntryPoint = cmdletContext.CodeConfiguration_EntryPoint;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_EntryPoint != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration.EntryPoint = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_EntryPoint;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.AgentManagedRuntimeType requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_Runtime = null;
            if (cmdletContext.CodeConfiguration_Runtime != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_Runtime = cmdletContext.CodeConfiguration_Runtime;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_Runtime != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration.Runtime = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_codeConfiguration_Runtime;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.Code requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code = null;
            
             // populate Code
            var requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_CodeIsNull = true;
            requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code = new Amazon.BedrockAgentCoreControl.Model.Code();
            Amazon.BedrockAgentCoreControl.Model.S3Location requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3 = null;
            
             // populate S3
            var requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3IsNull = true;
            requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Location();
            System.String requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Bucket = null;
            if (cmdletContext.S3_Bucket != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Bucket = cmdletContext.S3_Bucket;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Bucket != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3.Bucket = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Bucket;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3IsNull = false;
            }
            System.String requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Prefix = null;
            if (cmdletContext.S3_Prefix != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Prefix = cmdletContext.S3_Prefix;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Prefix != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3.Prefix = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_Prefix;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3IsNull = false;
            }
            System.String requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_VersionId = null;
            if (cmdletContext.S3_VersionId != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_VersionId = cmdletContext.S3_VersionId;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_VersionId != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3.VersionId = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3_s3_VersionId;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3IsNull = false;
            }
             // determine if requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3 should be set to null
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3IsNull)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3 = null;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3 != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code.S3 = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code_agentRuntimeArtifact_CodeConfiguration_Code_S3;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_CodeIsNull = false;
            }
             // determine if requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code should be set to null
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_CodeIsNull)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code = null;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code != null)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration.Code = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration_agentRuntimeArtifact_CodeConfiguration_Code;
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfigurationIsNull = false;
            }
             // determine if requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration should be set to null
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfigurationIsNull)
            {
                requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration = null;
            }
            if (requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration != null)
            {
                request.AgentRuntimeArtifact.CodeConfiguration = requestAgentRuntimeArtifact_agentRuntimeArtifact_CodeConfiguration;
                requestAgentRuntimeArtifactIsNull = false;
            }
             // determine if request.AgentRuntimeArtifact should be set to null
            if (requestAgentRuntimeArtifactIsNull)
            {
                request.AgentRuntimeArtifact = null;
            }
            if (cmdletContext.AgentRuntimeId != null)
            {
                request.AgentRuntimeId = cmdletContext.AgentRuntimeId;
            }
            if (cmdletContext.AllowedPort != null)
            {
                request.AllowedPorts = cmdletContext.AllowedPort;
            }
            
             // populate AuthorizerConfiguration
            var requestAuthorizerConfigurationIsNull = true;
            request.AuthorizerConfiguration = new Amazon.BedrockAgentCoreControl.Model.AuthorizerConfiguration();
            Amazon.BedrockAgentCoreControl.Model.CustomJWTAuthorizerConfiguration requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer = null;
            
             // populate CustomJWTAuthorizer
            var requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = true;
            requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer = new Amazon.BedrockAgentCoreControl.Model.CustomJWTAuthorizerConfiguration();
            Dictionary<System.String, System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.AdvertisedScopeMapping = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedAudience = null;
            if (cmdletContext.CustomJWTAuthorizer_AllowedAudience != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedAudience = cmdletContext.CustomJWTAuthorizer_AllowedAudience;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedAudience != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.AllowedAudience = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedAudience;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedClient = null;
            if (cmdletContext.CustomJWTAuthorizer_AllowedClient != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedClient = cmdletContext.CustomJWTAuthorizer_AllowedClient;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedClient != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.AllowedClients = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedClient;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedScope = null;
            if (cmdletContext.CustomJWTAuthorizer_AllowedScope != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedScope = cmdletContext.CustomJWTAuthorizer_AllowedScope;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedScope != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.AllowedScopes = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_AllowedScope;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.CertificateConfigurations = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.CustomClaimValidationType> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_CustomClaim = null;
            if (cmdletContext.CustomJWTAuthorizer_CustomClaim != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_CustomClaim = cmdletContext.CustomJWTAuthorizer_CustomClaim;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_CustomClaim != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.CustomClaims = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_CustomClaim;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            System.String requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_DiscoveryUrl = null;
            if (cmdletContext.CustomJWTAuthorizer_DiscoveryUrl != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_DiscoveryUrl = cmdletContext.CustomJWTAuthorizer_DiscoveryUrl;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_DiscoveryUrl != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.DiscoveryUrl = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_customJWTAuthorizer_DiscoveryUrl;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.PrivateEndpointOverride> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.PrivateEndpointOverrides = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.AllowedWorkloadConfiguration requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration = null;
            
             // populate AllowedWorkloadConfiguration
            var requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfigurationIsNull = true;
            requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration = new Amazon.BedrockAgentCoreControl.Model.AllowedWorkloadConfiguration();
            List<Amazon.BedrockAgentCoreControl.Model.HostingEnvironment> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration.HostingEnvironments = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfigurationIsNull = false;
            }
            List<System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration.WorkloadIdentities = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfigurationIsNull = false;
            }
             // determine if requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration should be set to null
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfigurationIsNull)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration = null;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.AllowedWorkloadConfiguration = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.PrivateEndpoint requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint = null;
            
             // populate PrivateEndpoint
            var requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull = true;
            requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint = new Amazon.BedrockAgentCoreControl.Model.PrivateEndpoint();
            Amazon.BedrockAgentCoreControl.Model.SelfManagedLatticeResource requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource = null;
            
             // populate SelfManagedLatticeResource
            var requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResourceIsNull = true;
            requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource = new Amazon.BedrockAgentCoreControl.Model.SelfManagedLatticeResource();
            System.String requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource.ResourceConfigurationIdentifier = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResourceIsNull = false;
            }
             // determine if requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource should be set to null
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResourceIsNull)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource = null;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint.SelfManagedLatticeResource = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ManagedVpcResource requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource = null;
            
             // populate ManagedVpcResource
            var requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = true;
            requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource = new Amazon.BedrockAgentCoreControl.Model.ManagedVpcResource();
            Amazon.BedrockAgentCoreControl.EndpointIpAddressType requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.EndpointIpAddressType = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            System.String requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.RoutingDomain = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            List<System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.SecurityGroupIds = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            List<System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.SubnetIds = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            Dictionary<System.String, System.String> requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.Tags = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            System.String requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier = null;
            if (cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier = cmdletContext.AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.VpcIdentifier = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
             // determine if requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource should be set to null
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource = null;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint.ManagedVpcResource = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull = false;
            }
             // determine if requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint should be set to null
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint = null;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint != null)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer.PrivateEndpoint = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer_authorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint;
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
             // determine if requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer should be set to null
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizerIsNull)
            {
                requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer = null;
            }
            if (requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer != null)
            {
                request.AuthorizerConfiguration.CustomJWTAuthorizer = requestAuthorizerConfiguration_authorizerConfiguration_CustomJWTAuthorizer;
                requestAuthorizerConfigurationIsNull = false;
            }
             // determine if request.AuthorizerConfiguration should be set to null
            if (requestAuthorizerConfigurationIsNull)
            {
                request.AuthorizerConfiguration = null;
            }
            
             // populate CapacityProviderConfiguration
            var requestCapacityProviderConfigurationIsNull = true;
            request.CapacityProviderConfiguration = new Amazon.BedrockAgentCoreControl.Model.CapacityProviderConfiguration();
            System.String requestCapacityProviderConfiguration_capacityProviderConfiguration_CapacityProviderArn = null;
            if (cmdletContext.CapacityProviderConfiguration_CapacityProviderArn != null)
            {
                requestCapacityProviderConfiguration_capacityProviderConfiguration_CapacityProviderArn = cmdletContext.CapacityProviderConfiguration_CapacityProviderArn;
            }
            if (requestCapacityProviderConfiguration_capacityProviderConfiguration_CapacityProviderArn != null)
            {
                request.CapacityProviderConfiguration.CapacityProviderArn = requestCapacityProviderConfiguration_capacityProviderConfiguration_CapacityProviderArn;
                requestCapacityProviderConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.OperatingSystemConfiguration requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration = null;
            
             // populate OperatingSystemConfiguration
            var requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfigurationIsNull = true;
            requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration = new Amazon.BedrockAgentCoreControl.Model.OperatingSystemConfiguration();
            Amazon.BedrockAgentCoreControl.Model.LinuxOperatingSystemConfiguration requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux = null;
            
             // populate Linux
            var requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_LinuxIsNull = true;
            requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux = new Amazon.BedrockAgentCoreControl.Model.LinuxOperatingSystemConfiguration();
            Amazon.BedrockAgentCoreControl.PrivilegeMode requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode = null;
            if (cmdletContext.CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode != null)
            {
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode = cmdletContext.CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode;
            }
            if (requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode != null)
            {
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux.PrivilegeMode = requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_capacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode;
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_LinuxIsNull = false;
            }
             // determine if requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux should be set to null
            if (requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_LinuxIsNull)
            {
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux = null;
            }
            if (requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux != null)
            {
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration.Linux = requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration_Linux;
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfigurationIsNull = false;
            }
             // determine if requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration should be set to null
            if (requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfigurationIsNull)
            {
                requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration = null;
            }
            if (requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration != null)
            {
                request.CapacityProviderConfiguration.OperatingSystemConfiguration = requestCapacityProviderConfiguration_capacityProviderConfiguration_OperatingSystemConfiguration;
                requestCapacityProviderConfigurationIsNull = false;
            }
             // determine if request.CapacityProviderConfiguration should be set to null
            if (requestCapacityProviderConfigurationIsNull)
            {
                request.CapacityProviderConfiguration = null;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            if (cmdletContext.CpuConfiguration != null)
            {
                request.CpuConfigurations = cmdletContext.CpuConfiguration;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.EnvironmentVariable != null)
            {
                request.EnvironmentVariables = cmdletContext.EnvironmentVariable;
            }
            if (cmdletContext.FilesystemConfiguration != null)
            {
                request.FilesystemConfigurations = cmdletContext.FilesystemConfiguration;
            }
            
             // populate HooksConfiguration
            var requestHooksConfigurationIsNull = true;
            request.HooksConfiguration = new Amazon.BedrockAgentCoreControl.Model.RuntimeHooksConfiguration();
            Amazon.BedrockAgentCoreControl.Model.BuildLifecycleHooks requestHooksConfiguration_hooksConfiguration_Build = null;
            
             // populate Build
            var requestHooksConfiguration_hooksConfiguration_BuildIsNull = true;
            requestHooksConfiguration_hooksConfiguration_Build = new Amazon.BedrockAgentCoreControl.Model.BuildLifecycleHooks();
            Amazon.BedrockAgentCoreControl.Model.LifecycleHook requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup = null;
            
             // populate Warmup
            var requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_WarmupIsNull = true;
            requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup = new Amazon.BedrockAgentCoreControl.Model.LifecycleHook();
            Amazon.BedrockAgentCoreControl.Model.LifecycleHookAction requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action = null;
            
             // populate Action
            var requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_ActionIsNull = true;
            requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action = new Amazon.BedrockAgentCoreControl.Model.LifecycleHookAction();
            Amazon.BedrockAgentCoreControl.Model.HttpPostLifecycleHookAction requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost = null;
            
             // populate HttpPost
            var requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPostIsNull = true;
            requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost = new Amazon.BedrockAgentCoreControl.Model.HttpPostLifecycleHookAction();
            System.String requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Path = null;
            if (cmdletContext.HooksConfiguration_Build_Warmup_Action_HttpPost_Path != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Path = cmdletContext.HooksConfiguration_Build_Warmup_Action_HttpPost_Path;
            }
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Path != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost.Path = requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Path;
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPostIsNull = false;
            }
            System.Int32? requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Port = null;
            if (cmdletContext.HooksConfiguration_Build_Warmup_Action_HttpPost_Port != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Port = cmdletContext.HooksConfiguration_Build_Warmup_Action_HttpPost_Port.Value;
            }
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Port != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost.Port = requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost_hooksConfiguration_Build_Warmup_Action_HttpPost_Port.Value;
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPostIsNull = false;
            }
             // determine if requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost should be set to null
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPostIsNull)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost = null;
            }
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action.HttpPost = requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action_hooksConfiguration_Build_Warmup_Action_HttpPost;
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_ActionIsNull = false;
            }
             // determine if requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action should be set to null
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_ActionIsNull)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action = null;
            }
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup.Action = requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup_hooksConfiguration_Build_Warmup_Action;
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_WarmupIsNull = false;
            }
             // determine if requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup should be set to null
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_WarmupIsNull)
            {
                requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup = null;
            }
            if (requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup != null)
            {
                requestHooksConfiguration_hooksConfiguration_Build.Warmup = requestHooksConfiguration_hooksConfiguration_Build_hooksConfiguration_Build_Warmup;
                requestHooksConfiguration_hooksConfiguration_BuildIsNull = false;
            }
             // determine if requestHooksConfiguration_hooksConfiguration_Build should be set to null
            if (requestHooksConfiguration_hooksConfiguration_BuildIsNull)
            {
                requestHooksConfiguration_hooksConfiguration_Build = null;
            }
            if (requestHooksConfiguration_hooksConfiguration_Build != null)
            {
                request.HooksConfiguration.Build = requestHooksConfiguration_hooksConfiguration_Build;
                requestHooksConfigurationIsNull = false;
            }
             // determine if request.HooksConfiguration should be set to null
            if (requestHooksConfigurationIsNull)
            {
                request.HooksConfiguration = null;
            }
            
             // populate LifecycleConfiguration
            var requestLifecycleConfigurationIsNull = true;
            request.LifecycleConfiguration = new Amazon.BedrockAgentCoreControl.Model.LifecycleConfiguration();
            System.Int32? requestLifecycleConfiguration_lifecycleConfiguration_IdleRuntimeSessionTimeout = null;
            if (cmdletContext.LifecycleConfiguration_IdleRuntimeSessionTimeout != null)
            {
                requestLifecycleConfiguration_lifecycleConfiguration_IdleRuntimeSessionTimeout = cmdletContext.LifecycleConfiguration_IdleRuntimeSessionTimeout.Value;
            }
            if (requestLifecycleConfiguration_lifecycleConfiguration_IdleRuntimeSessionTimeout != null)
            {
                request.LifecycleConfiguration.IdleRuntimeSessionTimeout = requestLifecycleConfiguration_lifecycleConfiguration_IdleRuntimeSessionTimeout.Value;
                requestLifecycleConfigurationIsNull = false;
            }
            System.Int32? requestLifecycleConfiguration_lifecycleConfiguration_MaxLifetime = null;
            if (cmdletContext.LifecycleConfiguration_MaxLifetime != null)
            {
                requestLifecycleConfiguration_lifecycleConfiguration_MaxLifetime = cmdletContext.LifecycleConfiguration_MaxLifetime.Value;
            }
            if (requestLifecycleConfiguration_lifecycleConfiguration_MaxLifetime != null)
            {
                request.LifecycleConfiguration.MaxLifetime = requestLifecycleConfiguration_lifecycleConfiguration_MaxLifetime.Value;
                requestLifecycleConfigurationIsNull = false;
            }
             // determine if request.LifecycleConfiguration should be set to null
            if (requestLifecycleConfigurationIsNull)
            {
                request.LifecycleConfiguration = null;
            }
            
             // populate MetadataConfiguration
            var requestMetadataConfigurationIsNull = true;
            request.MetadataConfiguration = new Amazon.BedrockAgentCoreControl.Model.RuntimeMetadataConfiguration();
            System.Boolean? requestMetadataConfiguration_metadataConfiguration_RequireMMDSV2 = null;
            if (cmdletContext.MetadataConfiguration_RequireMMDSV2 != null)
            {
                requestMetadataConfiguration_metadataConfiguration_RequireMMDSV2 = cmdletContext.MetadataConfiguration_RequireMMDSV2.Value;
            }
            if (requestMetadataConfiguration_metadataConfiguration_RequireMMDSV2 != null)
            {
                request.MetadataConfiguration.RequireMMDSV2 = requestMetadataConfiguration_metadataConfiguration_RequireMMDSV2.Value;
                requestMetadataConfigurationIsNull = false;
            }
             // determine if request.MetadataConfiguration should be set to null
            if (requestMetadataConfigurationIsNull)
            {
                request.MetadataConfiguration = null;
            }
            
             // populate NetworkConfiguration
            var requestNetworkConfigurationIsNull = true;
            request.NetworkConfiguration = new Amazon.BedrockAgentCoreControl.Model.NetworkConfiguration();
            Amazon.BedrockAgentCoreControl.NetworkMode requestNetworkConfiguration_networkConfiguration_NetworkMode = null;
            if (cmdletContext.NetworkConfiguration_NetworkMode != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkMode = cmdletContext.NetworkConfiguration_NetworkMode;
            }
            if (requestNetworkConfiguration_networkConfiguration_NetworkMode != null)
            {
                request.NetworkConfiguration.NetworkMode = requestNetworkConfiguration_networkConfiguration_NetworkMode;
                requestNetworkConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.VpcConfig requestNetworkConfiguration_networkConfiguration_NetworkModeConfig = null;
            
             // populate NetworkModeConfig
            var requestNetworkConfiguration_networkConfiguration_NetworkModeConfigIsNull = true;
            requestNetworkConfiguration_networkConfiguration_NetworkModeConfig = new Amazon.BedrockAgentCoreControl.Model.VpcConfig();
            System.Boolean? requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint = null;
            if (cmdletContext.NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint = cmdletContext.NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint.Value;
            }
            if (requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig.RequireServiceS3Endpoint = requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint.Value;
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfigIsNull = false;
            }
            List<System.String> requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_SecurityGroup = null;
            if (cmdletContext.NetworkModeConfig_SecurityGroup != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_SecurityGroup = cmdletContext.NetworkModeConfig_SecurityGroup;
            }
            if (requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_SecurityGroup != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig.SecurityGroups = requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_SecurityGroup;
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfigIsNull = false;
            }
            List<System.String> requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_Subnet = null;
            if (cmdletContext.NetworkModeConfig_Subnet != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_Subnet = cmdletContext.NetworkModeConfig_Subnet;
            }
            if (requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_Subnet != null)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig.Subnets = requestNetworkConfiguration_networkConfiguration_NetworkModeConfig_networkModeConfig_Subnet;
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfigIsNull = false;
            }
             // determine if requestNetworkConfiguration_networkConfiguration_NetworkModeConfig should be set to null
            if (requestNetworkConfiguration_networkConfiguration_NetworkModeConfigIsNull)
            {
                requestNetworkConfiguration_networkConfiguration_NetworkModeConfig = null;
            }
            if (requestNetworkConfiguration_networkConfiguration_NetworkModeConfig != null)
            {
                request.NetworkConfiguration.NetworkModeConfig = requestNetworkConfiguration_networkConfiguration_NetworkModeConfig;
                requestNetworkConfigurationIsNull = false;
            }
             // determine if request.NetworkConfiguration should be set to null
            if (requestNetworkConfigurationIsNull)
            {
                request.NetworkConfiguration = null;
            }
            if (cmdletContext.PlatformVersion != null)
            {
                request.PlatformVersion = cmdletContext.PlatformVersion;
            }
            
             // populate ProtocolConfiguration
            var requestProtocolConfigurationIsNull = true;
            request.ProtocolConfiguration = new Amazon.BedrockAgentCoreControl.Model.ProtocolConfiguration();
            System.String requestProtocolConfiguration_protocolConfiguration_Path = null;
            if (cmdletContext.ProtocolConfiguration_Path != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Path = cmdletContext.ProtocolConfiguration_Path;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Path != null)
            {
                request.ProtocolConfiguration.Path = requestProtocolConfiguration_protocolConfiguration_Path;
                requestProtocolConfigurationIsNull = false;
            }
            System.Int32? requestProtocolConfiguration_protocolConfiguration_Port = null;
            if (cmdletContext.ProtocolConfiguration_Port != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Port = cmdletContext.ProtocolConfiguration_Port.Value;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Port != null)
            {
                request.ProtocolConfiguration.Port = requestProtocolConfiguration_protocolConfiguration_Port.Value;
                requestProtocolConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.ServerProtocol requestProtocolConfiguration_protocolConfiguration_ServerProtocol = null;
            if (cmdletContext.ProtocolConfiguration_ServerProtocol != null)
            {
                requestProtocolConfiguration_protocolConfiguration_ServerProtocol = cmdletContext.ProtocolConfiguration_ServerProtocol;
            }
            if (requestProtocolConfiguration_protocolConfiguration_ServerProtocol != null)
            {
                request.ProtocolConfiguration.ServerProtocol = requestProtocolConfiguration_protocolConfiguration_ServerProtocol;
                requestProtocolConfigurationIsNull = false;
            }
             // determine if request.ProtocolConfiguration should be set to null
            if (requestProtocolConfigurationIsNull)
            {
                request.ProtocolConfiguration = null;
            }
            
             // populate RequestHeaderConfiguration
            var requestRequestHeaderConfigurationIsNull = true;
            request.RequestHeaderConfiguration = new Amazon.BedrockAgentCoreControl.Model.RequestHeaderConfiguration();
            List<System.String> requestRequestHeaderConfiguration_requestHeaderConfiguration_RequestHeaderAllowlist = null;
            if (cmdletContext.RequestHeaderConfiguration_RequestHeaderAllowlist != null)
            {
                requestRequestHeaderConfiguration_requestHeaderConfiguration_RequestHeaderAllowlist = cmdletContext.RequestHeaderConfiguration_RequestHeaderAllowlist;
            }
            if (requestRequestHeaderConfiguration_requestHeaderConfiguration_RequestHeaderAllowlist != null)
            {
                request.RequestHeaderConfiguration.RequestHeaderAllowlist = requestRequestHeaderConfiguration_requestHeaderConfiguration_RequestHeaderAllowlist;
                requestRequestHeaderConfigurationIsNull = false;
            }
             // determine if request.RequestHeaderConfiguration should be set to null
            if (requestRequestHeaderConfigurationIsNull)
            {
                request.RequestHeaderConfiguration = null;
            }
            if (cmdletContext.ResourceConfiguration != null)
            {
                request.ResourceConfigurations = cmdletContext.ResourceConfiguration;
            }
            if (cmdletContext.RoleArn != null)
            {
                request.RoleArn = cmdletContext.RoleArn;
            }
            if (cmdletContext.WorkloadIdentityTemplateArn != null)
            {
                request.WorkloadIdentityTemplateArn = cmdletContext.WorkloadIdentityTemplateArn;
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
        
        private Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse CallAWSServiceOperation(IAmazonBedrockAgentCoreControl client, Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore Control", "UpdateAgentRuntime");
            try
            {
                return client.UpdateAgentRuntimeAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String S3_Bucket { get; set; }
            public System.String S3_Prefix { get; set; }
            public System.String S3_VersionId { get; set; }
            public List<System.String> CodeConfiguration_EntryPoint { get; set; }
            public Amazon.BedrockAgentCoreControl.AgentManagedRuntimeType CodeConfiguration_Runtime { get; set; }
            public System.String ContainerConfiguration_ContainerUri { get; set; }
            public System.String AgentRuntimeId { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.AllowedPort> AllowedPort { get; set; }
            public Dictionary<System.String, System.String> AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping { get; set; }
            public List<System.String> CustomJWTAuthorizer_AllowedAudience { get; set; }
            public List<System.String> CustomJWTAuthorizer_AllowedClient { get; set; }
            public List<System.String> CustomJWTAuthorizer_AllowedScope { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.HostingEnvironment> AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment { get; set; }
            public List<System.String> AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration> AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.CustomClaimValidationType> CustomJWTAuthorizer_CustomClaim { get; set; }
            public System.String CustomJWTAuthorizer_DiscoveryUrl { get; set; }
            public Amazon.BedrockAgentCoreControl.EndpointIpAddressType AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType { get; set; }
            public System.String AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain { get; set; }
            public List<System.String> AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId { get; set; }
            public List<System.String> AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId { get; set; }
            public Dictionary<System.String, System.String> AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag { get; set; }
            public System.String AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier { get; set; }
            public System.String AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.PrivateEndpointOverride> AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride { get; set; }
            public System.String CapacityProviderConfiguration_CapacityProviderArn { get; set; }
            public Amazon.BedrockAgentCoreControl.PrivilegeMode CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode { get; set; }
            public System.String ClientToken { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.CpuConfiguration> CpuConfiguration { get; set; }
            public System.String Description { get; set; }
            public Dictionary<System.String, System.String> EnvironmentVariable { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.FilesystemConfiguration> FilesystemConfiguration { get; set; }
            public System.String HooksConfiguration_Build_Warmup_Action_HttpPost_Path { get; set; }
            public System.Int32? HooksConfiguration_Build_Warmup_Action_HttpPost_Port { get; set; }
            public System.Int32? LifecycleConfiguration_IdleRuntimeSessionTimeout { get; set; }
            public System.Int32? LifecycleConfiguration_MaxLifetime { get; set; }
            public System.Boolean? MetadataConfiguration_RequireMMDSV2 { get; set; }
            public Amazon.BedrockAgentCoreControl.NetworkMode NetworkConfiguration_NetworkMode { get; set; }
            public System.Boolean? NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint { get; set; }
            public List<System.String> NetworkModeConfig_SecurityGroup { get; set; }
            public List<System.String> NetworkModeConfig_Subnet { get; set; }
            public System.String PlatformVersion { get; set; }
            public System.String ProtocolConfiguration_Path { get; set; }
            public System.Int32? ProtocolConfiguration_Port { get; set; }
            public Amazon.BedrockAgentCoreControl.ServerProtocol ProtocolConfiguration_ServerProtocol { get; set; }
            public List<System.String> RequestHeaderConfiguration_RequestHeaderAllowlist { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.ResourceConfiguration> ResourceConfiguration { get; set; }
            public System.String RoleArn { get; set; }
            public System.String WorkloadIdentityTemplateArn { get; set; }
            public System.Func<Amazon.BedrockAgentCoreControl.Model.UpdateAgentRuntimeResponse, UpdateBACCAgentRuntimeCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
