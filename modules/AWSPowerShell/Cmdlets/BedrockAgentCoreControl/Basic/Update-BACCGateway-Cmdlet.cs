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
    /// Updates an existing gateway.
    /// 
    ///  
    /// <para>
    /// Replaces the entire gateway configuration. Any optional field that you omit, including
    /// fields in <c>protocolConfiguration</c>, is reset. For information about retrieving
    /// the current configuration, see <a href="https://docs.aws.amazon.com/bedrock-agentcore-control/latest/APIReference/API_GetGateway.html">GetGateway</a>.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "BACCGateway", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore Control UpdateGateway API operation.", Operation = new[] {"UpdateGateway"}, SelectReturnType = typeof(Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse",
        "This cmdlet returns an Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse object containing multiple properties."
    )]
    public partial class UpdateBACCGatewayCmdlet : AmazonBedrockAgentCoreControlClientCmdlet, IExecutor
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
        
        #region Parameter DomainOverride_AlternateDomain
        /// <summary>
        /// <para>
        /// <para>Additional public domain names for the gateway, up to 10. Don't repeat the default
        /// domain or list a domain more than once. A request can select one of these domains,
        /// or the default domain, with the <c>x-amzn-bedrock-agentcore-gateway-domain</c> header.
        /// The gateway rejects a request that selects a domain that isn't configured.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DomainOverride_AlternateDomains")]
        public System.String[] DomainOverride_AlternateDomain { get; set; }
        #endregion
        
        #region Parameter CustomTransformConfiguration_Lambda_Arn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Lambda function. This function is invoked by
        /// the gateway to transform data.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CustomTransformConfiguration_Lambda_Arn { get; set; }
        #endregion
        
        #region Parameter PolicyEngineConfiguration_Arn
        /// <summary>
        /// <para>
        /// <para>The ARN of the policy engine. The policy engine contains Cedar or Dogwood policies
        /// that define fine-grained authorization rules specifying who can perform what actions
        /// on which resources as agents interact through the gateway.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PolicyEngineConfiguration_Arn { get; set; }
        #endregion
        
        #region Parameter AuthorizerType
        /// <summary>
        /// <para>
        /// <para>The updated authorizer type for the gateway.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.AuthorizerType")]
        public Amazon.BedrockAgentCoreControl.AuthorizerType AuthorizerType { get; set; }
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
        
        #region Parameter DomainOverride_DefaultDomain
        /// <summary>
        /// <para>
        /// <para>The default public domain name for the gateway. The gateway advertises this domain
        /// when a request doesn't select a specific domain.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DomainOverride_DefaultDomain { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The updated description for the gateway.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter ProtocolConfiguration_Mcp_DisableMcpListToolsPagination
        /// <summary>
        /// <para>
        /// <para>Specifies whether the gateway disables pagination for the Model Context Protocol (MCP)
        /// <c>tools/list</c> operation. When set to <c>true</c>, the gateway returns the complete
        /// list of tools (up to 200) in a single response without a pagination cursor. When set
        /// to <c>false</c> or omitted, the gateway returns tools in paginated responses. To set
        /// this value to <c>true</c>, the account must be allowlisted. The <c>tools/list</c>
        /// request with pagination disabled fails if the gateway has more than 200 tools. For
        /// information about changing this value on an existing gateway, see <a href="https://docs.aws.amazon.com/bedrock-agentcore-control/latest/APIReference/API_UpdateGateway.html">UpdateGateway</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ProtocolConfiguration_Mcp_DisableMcpListToolsPagination { get; set; }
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
        
        #region Parameter ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming
        /// <summary>
        /// <para>
        /// <para>Indicates whether response streaming is enabled for the gateway. When set to <c>true</c>,
        /// the gateway streams responses from targets back to the client.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming { get; set; }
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
        
        #region Parameter ExceptionLevel
        /// <summary>
        /// <para>
        /// <para>The level of detail in error messages returned when invoking the gateway.</para><ul><li><para>If the value is <c>DEBUG</c>, granular exception messages are returned to help a user
        /// debug the gateway.</para></li><li><para>If the value is omitted, a generic error message is returned to the end user.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.ExceptionLevel")]
        public Amazon.BedrockAgentCoreControl.ExceptionLevel ExceptionLevel { get; set; }
        #endregion
        
        #region Parameter WafConfiguration_FailureMode
        /// <summary>
        /// <para>
        /// <para>The failure mode that determines how the gateway handles requests when Amazon Web
        /// Services WAF is unreachable or times out. Valid values include:</para><ul><li><para><c>FAIL_CLOSE</c> - The gateway blocks requests when Amazon Web Services WAF cannot
        /// be evaluated.</para></li><li><para><c>FAIL_OPEN</c> - The gateway allows requests when Amazon Web Services WAF cannot
        /// be evaluated.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.WafFailureMode")]
        public Amazon.BedrockAgentCoreControl.WafFailureMode WafConfiguration_FailureMode { get; set; }
        #endregion
        
        #region Parameter GatewayIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the gateway to update.</para>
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
        public System.String GatewayIdentifier { get; set; }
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
        
        #region Parameter Mcp_Instruction
        /// <summary>
        /// <para>
        /// <para>The instructions for using the Model Context Protocol gateway. These instructions
        /// provide guidance on how to interact with the gateway.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProtocolConfiguration_Mcp_Instructions")]
        public System.String Mcp_Instruction { get; set; }
        #endregion
        
        #region Parameter InterceptorConfiguration
        /// <summary>
        /// <para>
        /// <para>The updated interceptor configurations for the gateway.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("InterceptorConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.GatewayInterceptorConfiguration[] InterceptorConfiguration { get; set; }
        #endregion
        
        #region Parameter KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The updated ARN of the KMS key used to encrypt the gateway.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter ProtocolConfiguration_Mcp_ListingFailureMode
        /// <summary>
        /// <para>
        /// <para>Specifies what the gateway does when an MCP server target that lists its capabilities
        /// dynamically fails during a Model Context Protocol (MCP) list operation (<c>tools/list</c>,
        /// <c>prompts/list</c>, <c>resources/list</c>, or <c>resources/templates/list</c>). The
        /// setting applies to all such targets on the gateway. If you don't specify a value,
        /// the gateway uses <c>FAIL_FAST</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.ListingFailureMode")]
        public Amazon.BedrockAgentCoreControl.ListingFailureMode ProtocolConfiguration_Mcp_ListingFailureMode { get; set; }
        #endregion
        
        #region Parameter PolicyEngineConfiguration_Mode
        /// <summary>
        /// <para>
        /// <para>The enforcement mode for the policy engine. Valid values include:</para><ul><li><para><c>LOG_ONLY</c> - The policy engine evaluates each action against your policies and
        /// adds traces on whether tool calls would be allowed or denied, but does not enforce
        /// the decision. Use this mode to test and validate policies before enabling enforcement.</para></li><li><para><c>ENFORCE</c> - The policy engine evaluates actions against your policies and enforces
        /// decisions by allowing or denying agent operations. Test and validate policies in <c>LOG_ONLY</c>
        /// mode before enabling enforcement to avoid unintended denials or adversely affecting
        /// production traffic.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.GatewayPolicyEngineMode")]
        public Amazon.BedrockAgentCoreControl.GatewayPolicyEngineMode PolicyEngineConfiguration_Mode { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the gateway. This name must be the same as the one when the gateway was
        /// created.</para>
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
        public System.String Name { get; set; }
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
        
        #region Parameter ProtocolType
        /// <summary>
        /// <para>
        /// <para>The updated protocol type for the gateway.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.GatewayProtocolType")]
        public Amazon.BedrockAgentCoreControl.GatewayProtocolType ProtocolType { get; set; }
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
        
        #region Parameter RoleArn
        /// <summary>
        /// <para>
        /// <para>The updated IAM role ARN that provides permissions for the gateway.</para>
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
        
        #region Parameter Mcp_SearchType
        /// <summary>
        /// <para>
        /// <para>The search type for the Model Context Protocol gateway. This field specifies how the
        /// gateway handles search operations.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProtocolConfiguration_Mcp_SearchType")]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.SearchType")]
        public Amazon.BedrockAgentCoreControl.SearchType Mcp_SearchType { get; set; }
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
        
        #region Parameter ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond
        /// <summary>
        /// <para>
        /// <para>The session timeout in seconds. After this timeout, the session expires and subsequent
        /// requests to this session will receive an error. The minimum value is 900 seconds (15
        /// minutes), the maximum value is 28800 seconds (8 hours), and the default value is 3600
        /// seconds (1 hour).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSeconds")]
        public System.Int32? ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond { get; set; }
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
        
        #region Parameter Mcp_SupportedVersion
        /// <summary>
        /// <para>
        /// <para>The supported versions of the Model Context Protocol. This field specifies which versions
        /// of the protocol the gateway can use.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ProtocolConfiguration_Mcp_SupportedVersions")]
        public System.String[] Mcp_SupportedVersion { get; set; }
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
        /// <para>The updated Amazon Resource Name (ARN) of the IAM workload identity template for the
        /// gateway. The template defines the workload identity format of the gateway and grants
        /// permission for the gateway to render the workload identity.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String WorkloadIdentityTemplateArn { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.GatewayIdentifier), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-BACCGateway (UpdateGateway)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse, UpdateBACCGatewayCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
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
            context.AuthorizerType = this.AuthorizerType;
            #if MODULAR
            if (this.AuthorizerType == null && ParameterWasBound(nameof(this.AuthorizerType)))
            {
                WriteWarning("You are passing $null as a value for parameter AuthorizerType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.CustomTransformConfiguration_Lambda_Arn = this.CustomTransformConfiguration_Lambda_Arn;
            context.Description = this.Description;
            if (this.DomainOverride_AlternateDomain != null)
            {
                context.DomainOverride_AlternateDomain = new List<System.String>(this.DomainOverride_AlternateDomain);
            }
            context.DomainOverride_DefaultDomain = this.DomainOverride_DefaultDomain;
            context.ExceptionLevel = this.ExceptionLevel;
            context.GatewayIdentifier = this.GatewayIdentifier;
            #if MODULAR
            if (this.GatewayIdentifier == null && ParameterWasBound(nameof(this.GatewayIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter GatewayIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.InterceptorConfiguration != null)
            {
                context.InterceptorConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.GatewayInterceptorConfiguration>(this.InterceptorConfiguration);
            }
            context.KmsKeyArn = this.KmsKeyArn;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.PolicyEngineConfiguration_Arn = this.PolicyEngineConfiguration_Arn;
            context.PolicyEngineConfiguration_Mode = this.PolicyEngineConfiguration_Mode;
            context.ProtocolConfiguration_Mcp_DisableMcpListToolsPagination = this.ProtocolConfiguration_Mcp_DisableMcpListToolsPagination;
            context.Mcp_Instruction = this.Mcp_Instruction;
            context.ProtocolConfiguration_Mcp_ListingFailureMode = this.ProtocolConfiguration_Mcp_ListingFailureMode;
            context.Mcp_SearchType = this.Mcp_SearchType;
            context.ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond = this.ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond;
            context.ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming = this.ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming;
            if (this.Mcp_SupportedVersion != null)
            {
                context.Mcp_SupportedVersion = new List<System.String>(this.Mcp_SupportedVersion);
            }
            context.ProtocolType = this.ProtocolType;
            context.RoleArn = this.RoleArn;
            #if MODULAR
            if (this.RoleArn == null && ParameterWasBound(nameof(this.RoleArn)))
            {
                WriteWarning("You are passing $null as a value for parameter RoleArn which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.WafConfiguration_FailureMode = this.WafConfiguration_FailureMode;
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
            var request = new Amazon.BedrockAgentCoreControl.Model.UpdateGatewayRequest();
            
            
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
            if (cmdletContext.AuthorizerType != null)
            {
                request.AuthorizerType = cmdletContext.AuthorizerType;
            }
            
             // populate CustomTransformConfiguration
            var requestCustomTransformConfigurationIsNull = true;
            request.CustomTransformConfiguration = new Amazon.BedrockAgentCoreControl.Model.CustomTransformConfiguration();
            Amazon.BedrockAgentCoreControl.Model.LambdaTransformConfiguration requestCustomTransformConfiguration_customTransformConfiguration_Lambda = null;
            
             // populate Lambda
            var requestCustomTransformConfiguration_customTransformConfiguration_LambdaIsNull = true;
            requestCustomTransformConfiguration_customTransformConfiguration_Lambda = new Amazon.BedrockAgentCoreControl.Model.LambdaTransformConfiguration();
            System.String requestCustomTransformConfiguration_customTransformConfiguration_Lambda_customTransformConfiguration_Lambda_Arn = null;
            if (cmdletContext.CustomTransformConfiguration_Lambda_Arn != null)
            {
                requestCustomTransformConfiguration_customTransformConfiguration_Lambda_customTransformConfiguration_Lambda_Arn = cmdletContext.CustomTransformConfiguration_Lambda_Arn;
            }
            if (requestCustomTransformConfiguration_customTransformConfiguration_Lambda_customTransformConfiguration_Lambda_Arn != null)
            {
                requestCustomTransformConfiguration_customTransformConfiguration_Lambda.Arn = requestCustomTransformConfiguration_customTransformConfiguration_Lambda_customTransformConfiguration_Lambda_Arn;
                requestCustomTransformConfiguration_customTransformConfiguration_LambdaIsNull = false;
            }
             // determine if requestCustomTransformConfiguration_customTransformConfiguration_Lambda should be set to null
            if (requestCustomTransformConfiguration_customTransformConfiguration_LambdaIsNull)
            {
                requestCustomTransformConfiguration_customTransformConfiguration_Lambda = null;
            }
            if (requestCustomTransformConfiguration_customTransformConfiguration_Lambda != null)
            {
                request.CustomTransformConfiguration.Lambda = requestCustomTransformConfiguration_customTransformConfiguration_Lambda;
                requestCustomTransformConfigurationIsNull = false;
            }
             // determine if request.CustomTransformConfiguration should be set to null
            if (requestCustomTransformConfigurationIsNull)
            {
                request.CustomTransformConfiguration = null;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate DomainOverride
            var requestDomainOverrideIsNull = true;
            request.DomainOverride = new Amazon.BedrockAgentCoreControl.Model.DomainOverride();
            List<System.String> requestDomainOverride_domainOverride_AlternateDomain = null;
            if (cmdletContext.DomainOverride_AlternateDomain != null)
            {
                requestDomainOverride_domainOverride_AlternateDomain = cmdletContext.DomainOverride_AlternateDomain;
            }
            if (requestDomainOverride_domainOverride_AlternateDomain != null)
            {
                request.DomainOverride.AlternateDomains = requestDomainOverride_domainOverride_AlternateDomain;
                requestDomainOverrideIsNull = false;
            }
            System.String requestDomainOverride_domainOverride_DefaultDomain = null;
            if (cmdletContext.DomainOverride_DefaultDomain != null)
            {
                requestDomainOverride_domainOverride_DefaultDomain = cmdletContext.DomainOverride_DefaultDomain;
            }
            if (requestDomainOverride_domainOverride_DefaultDomain != null)
            {
                request.DomainOverride.DefaultDomain = requestDomainOverride_domainOverride_DefaultDomain;
                requestDomainOverrideIsNull = false;
            }
             // determine if request.DomainOverride should be set to null
            if (requestDomainOverrideIsNull)
            {
                request.DomainOverride = null;
            }
            if (cmdletContext.ExceptionLevel != null)
            {
                request.ExceptionLevel = cmdletContext.ExceptionLevel;
            }
            if (cmdletContext.GatewayIdentifier != null)
            {
                request.GatewayIdentifier = cmdletContext.GatewayIdentifier;
            }
            if (cmdletContext.InterceptorConfiguration != null)
            {
                request.InterceptorConfigurations = cmdletContext.InterceptorConfiguration;
            }
            if (cmdletContext.KmsKeyArn != null)
            {
                request.KmsKeyArn = cmdletContext.KmsKeyArn;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate PolicyEngineConfiguration
            var requestPolicyEngineConfigurationIsNull = true;
            request.PolicyEngineConfiguration = new Amazon.BedrockAgentCoreControl.Model.GatewayPolicyEngineConfiguration();
            System.String requestPolicyEngineConfiguration_policyEngineConfiguration_Arn = null;
            if (cmdletContext.PolicyEngineConfiguration_Arn != null)
            {
                requestPolicyEngineConfiguration_policyEngineConfiguration_Arn = cmdletContext.PolicyEngineConfiguration_Arn;
            }
            if (requestPolicyEngineConfiguration_policyEngineConfiguration_Arn != null)
            {
                request.PolicyEngineConfiguration.Arn = requestPolicyEngineConfiguration_policyEngineConfiguration_Arn;
                requestPolicyEngineConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.GatewayPolicyEngineMode requestPolicyEngineConfiguration_policyEngineConfiguration_Mode = null;
            if (cmdletContext.PolicyEngineConfiguration_Mode != null)
            {
                requestPolicyEngineConfiguration_policyEngineConfiguration_Mode = cmdletContext.PolicyEngineConfiguration_Mode;
            }
            if (requestPolicyEngineConfiguration_policyEngineConfiguration_Mode != null)
            {
                request.PolicyEngineConfiguration.Mode = requestPolicyEngineConfiguration_policyEngineConfiguration_Mode;
                requestPolicyEngineConfigurationIsNull = false;
            }
             // determine if request.PolicyEngineConfiguration should be set to null
            if (requestPolicyEngineConfigurationIsNull)
            {
                request.PolicyEngineConfiguration = null;
            }
            
             // populate ProtocolConfiguration
            var requestProtocolConfigurationIsNull = true;
            request.ProtocolConfiguration = new Amazon.BedrockAgentCoreControl.Model.GatewayProtocolConfiguration();
            Amazon.BedrockAgentCoreControl.Model.MCPGatewayConfiguration requestProtocolConfiguration_protocolConfiguration_Mcp = null;
            
             // populate Mcp
            var requestProtocolConfiguration_protocolConfiguration_McpIsNull = true;
            requestProtocolConfiguration_protocolConfiguration_Mcp = new Amazon.BedrockAgentCoreControl.Model.MCPGatewayConfiguration();
            System.Boolean? requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_DisableMcpListToolsPagination = null;
            if (cmdletContext.ProtocolConfiguration_Mcp_DisableMcpListToolsPagination != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_DisableMcpListToolsPagination = cmdletContext.ProtocolConfiguration_Mcp_DisableMcpListToolsPagination.Value;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_DisableMcpListToolsPagination != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.DisableMcpListToolsPagination = requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_DisableMcpListToolsPagination.Value;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
            System.String requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_Instruction = null;
            if (cmdletContext.Mcp_Instruction != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_Instruction = cmdletContext.Mcp_Instruction;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_Instruction != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.Instructions = requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_Instruction;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.ListingFailureMode requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_ListingFailureMode = null;
            if (cmdletContext.ProtocolConfiguration_Mcp_ListingFailureMode != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_ListingFailureMode = cmdletContext.ProtocolConfiguration_Mcp_ListingFailureMode;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_ListingFailureMode != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.ListingFailureMode = requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_ListingFailureMode;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.SearchType requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SearchType = null;
            if (cmdletContext.Mcp_SearchType != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SearchType = cmdletContext.Mcp_SearchType;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SearchType != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.SearchType = requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SearchType;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
            List<System.String> requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SupportedVersion = null;
            if (cmdletContext.Mcp_SupportedVersion != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SupportedVersion = cmdletContext.Mcp_SupportedVersion;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SupportedVersion != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.SupportedVersions = requestProtocolConfiguration_protocolConfiguration_Mcp_mcp_SupportedVersion;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.SessionConfiguration requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration = null;
            
             // populate SessionConfiguration
            var requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfigurationIsNull = true;
            requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration = new Amazon.BedrockAgentCoreControl.Model.SessionConfiguration();
            System.Int32? requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration_protocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond = null;
            if (cmdletContext.ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration_protocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond = cmdletContext.ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond.Value;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration_protocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration.SessionTimeoutInSeconds = requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration_protocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond.Value;
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfigurationIsNull = false;
            }
             // determine if requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration should be set to null
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfigurationIsNull)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration = null;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.SessionConfiguration = requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_SessionConfiguration;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.StreamingConfiguration requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration = null;
            
             // populate StreamingConfiguration
            var requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfigurationIsNull = true;
            requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration = new Amazon.BedrockAgentCoreControl.Model.StreamingConfiguration();
            System.Boolean? requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration_protocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming = null;
            if (cmdletContext.ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration_protocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming = cmdletContext.ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming.Value;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration_protocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration.EnableResponseStreaming = requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration_protocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming.Value;
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfigurationIsNull = false;
            }
             // determine if requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration should be set to null
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfigurationIsNull)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration = null;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration != null)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp.StreamingConfiguration = requestProtocolConfiguration_protocolConfiguration_Mcp_protocolConfiguration_Mcp_StreamingConfiguration;
                requestProtocolConfiguration_protocolConfiguration_McpIsNull = false;
            }
             // determine if requestProtocolConfiguration_protocolConfiguration_Mcp should be set to null
            if (requestProtocolConfiguration_protocolConfiguration_McpIsNull)
            {
                requestProtocolConfiguration_protocolConfiguration_Mcp = null;
            }
            if (requestProtocolConfiguration_protocolConfiguration_Mcp != null)
            {
                request.ProtocolConfiguration.Mcp = requestProtocolConfiguration_protocolConfiguration_Mcp;
                requestProtocolConfigurationIsNull = false;
            }
             // determine if request.ProtocolConfiguration should be set to null
            if (requestProtocolConfigurationIsNull)
            {
                request.ProtocolConfiguration = null;
            }
            if (cmdletContext.ProtocolType != null)
            {
                request.ProtocolType = cmdletContext.ProtocolType;
            }
            if (cmdletContext.RoleArn != null)
            {
                request.RoleArn = cmdletContext.RoleArn;
            }
            
             // populate WafConfiguration
            var requestWafConfigurationIsNull = true;
            request.WafConfiguration = new Amazon.BedrockAgentCoreControl.Model.WafConfiguration();
            Amazon.BedrockAgentCoreControl.WafFailureMode requestWafConfiguration_wafConfiguration_FailureMode = null;
            if (cmdletContext.WafConfiguration_FailureMode != null)
            {
                requestWafConfiguration_wafConfiguration_FailureMode = cmdletContext.WafConfiguration_FailureMode;
            }
            if (requestWafConfiguration_wafConfiguration_FailureMode != null)
            {
                request.WafConfiguration.FailureMode = requestWafConfiguration_wafConfiguration_FailureMode;
                requestWafConfigurationIsNull = false;
            }
             // determine if request.WafConfiguration should be set to null
            if (requestWafConfigurationIsNull)
            {
                request.WafConfiguration = null;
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
        
        private Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse CallAWSServiceOperation(IAmazonBedrockAgentCoreControl client, Amazon.BedrockAgentCoreControl.Model.UpdateGatewayRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore Control", "UpdateGateway");
            try
            {
                return client.UpdateGatewayAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public Amazon.BedrockAgentCoreControl.AuthorizerType AuthorizerType { get; set; }
            public System.String CustomTransformConfiguration_Lambda_Arn { get; set; }
            public System.String Description { get; set; }
            public List<System.String> DomainOverride_AlternateDomain { get; set; }
            public System.String DomainOverride_DefaultDomain { get; set; }
            public Amazon.BedrockAgentCoreControl.ExceptionLevel ExceptionLevel { get; set; }
            public System.String GatewayIdentifier { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.GatewayInterceptorConfiguration> InterceptorConfiguration { get; set; }
            public System.String KmsKeyArn { get; set; }
            public System.String Name { get; set; }
            public System.String PolicyEngineConfiguration_Arn { get; set; }
            public Amazon.BedrockAgentCoreControl.GatewayPolicyEngineMode PolicyEngineConfiguration_Mode { get; set; }
            public System.Boolean? ProtocolConfiguration_Mcp_DisableMcpListToolsPagination { get; set; }
            public System.String Mcp_Instruction { get; set; }
            public Amazon.BedrockAgentCoreControl.ListingFailureMode ProtocolConfiguration_Mcp_ListingFailureMode { get; set; }
            public Amazon.BedrockAgentCoreControl.SearchType Mcp_SearchType { get; set; }
            public System.Int32? ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond { get; set; }
            public System.Boolean? ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming { get; set; }
            public List<System.String> Mcp_SupportedVersion { get; set; }
            public Amazon.BedrockAgentCoreControl.GatewayProtocolType ProtocolType { get; set; }
            public System.String RoleArn { get; set; }
            public Amazon.BedrockAgentCoreControl.WafFailureMode WafConfiguration_FailureMode { get; set; }
            public System.String WorkloadIdentityTemplateArn { get; set; }
            public System.Func<Amazon.BedrockAgentCoreControl.Model.UpdateGatewayResponse, UpdateBACCGatewayCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
