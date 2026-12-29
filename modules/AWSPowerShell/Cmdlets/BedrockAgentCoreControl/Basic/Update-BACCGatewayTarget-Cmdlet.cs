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
    /// Updates an existing gateway target.
    /// 
    ///  
    /// <para>
    /// You cannot update a target that is in a pending authorization state (<c>CREATE_PENDING_AUTH</c>,
    /// <c>UPDATE_PENDING_AUTH</c>, or <c>SYNCHRONIZE_PENDING_AUTH</c>). Wait for the authorization
    /// to complete or fail before updating the target.
    /// </para>
    /// </summary>
    [Cmdlet("Update", "BACCGatewayTarget", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse")]
    [AWSCmdlet("Calls the Amazon Bedrock AgentCore Control UpdateGatewayTarget API operation.", Operation = new[] {"UpdateGatewayTarget"}, SelectReturnType = typeof(Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse))]
    [AWSCmdletOutput("Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse",
        "This cmdlet returns an Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse object containing multiple properties."
    )]
    public partial class UpdateBACCGatewayTargetCmdlet : AmazonBedrockAgentCoreControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter MetadataConfiguration_AllowedQueryParameter
        /// <summary>
        /// <para>
        /// <para>A list of URL query parameters that are allowed to be propagated from incoming gateway
        /// URL to the target.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MetadataConfiguration_AllowedQueryParameters")]
        public System.String[] MetadataConfiguration_AllowedQueryParameter { get; set; }
        #endregion
        
        #region Parameter MetadataConfiguration_AllowedRequestHeader
        /// <summary>
        /// <para>
        /// <para>A list of HTTP headers that are allowed to be propagated from incoming client requests
        /// to the target.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MetadataConfiguration_AllowedRequestHeaders")]
        public System.String[] MetadataConfiguration_AllowedRequestHeader { get; set; }
        #endregion
        
        #region Parameter MetadataConfiguration_AllowedResponseHeader
        /// <summary>
        /// <para>
        /// <para>A list of HTTP headers that are allowed to be propagated from the target response
        /// back to the client.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("MetadataConfiguration_AllowedResponseHeaders")]
        public System.String[] MetadataConfiguration_AllowedResponseHeader { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_AgentcoreRuntime_Arn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the AgentCore Runtime to route requests to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_AgentcoreRuntime_Arn { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access
        /// to the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access
        /// to the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId { get; set; }
        #endregion
        
        #region Parameter Lambda_ToolSchema_S3_BucketOwnerAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access
        /// to the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_Lambda_ToolSchema_S3_BucketOwnerAccountId")]
        public System.String Lambda_ToolSchema_S3_BucketOwnerAccountId { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access
        /// to the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId { get; set; }
        #endregion
        
        #region Parameter OpenApiSchema_S3_BucketOwnerAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access
        /// to the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_OpenApiSchema_S3_BucketOwnerAccountId")]
        public System.String OpenApiSchema_S3_BucketOwnerAccountId { get; set; }
        #endregion
        
        #region Parameter SmithyModel_S3_BucketOwnerAccountId
        /// <summary>
        /// <para>
        /// <para>The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access
        /// to the bucket.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_SmithyModel_S3_BucketOwnerAccountId")]
        public System.String SmithyModel_S3_BucketOwnerAccountId { get; set; }
        #endregion
        
        #region Parameter CertificateConfiguration
        /// <summary>
        /// <para>
        /// <para>The private certificate authority (CA) configurations for the gateway target. Use
        /// this to have the gateway trust a private CA when it establishes TLS connections to
        /// the target endpoint. Provide each certificate by reference to an Amazon S3 object
        /// or an Amazon Web Services Secrets Manager secret. You can specify only one certificate
        /// authority configuration in this list. To remove a previously configured certificate
        /// authority, omit this field on update.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CertificateConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration[] CertificateConfiguration { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier
        /// <summary>
        /// <para>
        /// <para>Additional headers to include in session affinity routing. When set, requests are
        /// only considered part of the same session if both the <c>identifier</c> and all composite
        /// identifier values match.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_Connector_Configuration
        /// <summary>
        /// <para>
        /// <para>A list of per-tool configurations for the connector.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_Connector_Configurations")]
        public Amazon.BedrockAgentCoreControl.Model.ConnectorConfiguration[] TargetConfiguration_Mcp_Connector_Configuration { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Connector_Source_ConnectorId
        /// <summary>
        /// <para>
        /// <para>The identifier for the HTTP connector integration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_Connector_Source_ConnectorId { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Inference_Connector_Source_ConnectorId
        /// <summary>
        /// <para>
        /// <para>The identifier for the inference connector (for example, <c>bedrock-mantle</c>, <c>openai</c>,
        /// or <c>anthropic</c>).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Inference_Connector_Source_ConnectorId { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_Connector_Source_ConnectorId
        /// <summary>
        /// <para>
        /// <para>The identifier for the connector integration (for example, <c>bedrock-knowledge-bases</c>).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Mcp_Connector_Source_ConnectorId { get; set; }
        #endregion
        
        #region Parameter CredentialProviderConfiguration
        /// <summary>
        /// <para>
        /// <para>The updated credential provider configurations for the gateway target.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CredentialProviderConfigurations")]
        public Amazon.BedrockAgentCoreControl.Model.CredentialProviderConfiguration[] CredentialProviderConfiguration { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The updated description for the gateway target.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_Connector_Enabled
        /// <summary>
        /// <para>
        /// <para>A list of tool names to enable from this connector. If absent, all tools provided
        /// by the connector are enabled.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] TargetConfiguration_Mcp_Connector_Enabled { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_Endpoint
        /// <summary>
        /// <para>
        /// <para>The HTTPS endpoint that the gateway forwards requests to for this passthrough target.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_Passthrough_Endpoint { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Inference_Provider_Endpoint
        /// <summary>
        /// <para>
        /// <para>The HTTPS endpoint of the inference provider that the gateway forwards requests to.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Inference_Provider_Endpoint { get; set; }
        #endregion
        
        #region Parameter McpServer_Endpoint
        /// <summary>
        /// <para>
        /// <para>The endpoint for the MCP server target configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_McpServer_Endpoint")]
        public System.String McpServer_Endpoint { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType
        /// <summary>
        /// <para>
        /// <para>The IP address type for the resource configuration endpoint.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.EndpointIpAddressType")]
        public Amazon.BedrockAgentCoreControl.EndpointIpAddressType PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType { get; set; }
        #endregion
        
        #region Parameter GatewayIdentifier
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the gateway associated with the target.</para>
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
        
        #region Parameter TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier
        /// <summary>
        /// <para>
        /// <para>The expression that identifies where to extract the session identifier from the request
        /// (for example, <c>$context.header.x-session-id</c>).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload
        /// <summary>
        /// <para>
        /// <para>The inline payload containing the API schema definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload
        /// <summary>
        /// <para>
        /// <para>The inline payload containing the API schema definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload { get; set; }
        #endregion
        
        #region Parameter ToolSchema_InlinePayload
        /// <summary>
        /// <para>
        /// <para>The inline payload of the tool schema. This payload contains the schema definition
        /// directly in the request.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_Lambda_ToolSchema_InlinePayload")]
        public Amazon.BedrockAgentCoreControl.Model.ToolDefinition[] ToolSchema_InlinePayload { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload
        /// <summary>
        /// <para>
        /// <para>The inline payload containing the MCP tool schema definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload { get; set; }
        #endregion
        
        #region Parameter OpenApiSchema_InlinePayload
        /// <summary>
        /// <para>
        /// <para>The inline payload containing the API schema definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_OpenApiSchema_InlinePayload")]
        public System.String OpenApiSchema_InlinePayload { get; set; }
        #endregion
        
        #region Parameter SmithyModel_InlinePayload
        /// <summary>
        /// <para>
        /// <para>The inline payload containing the API schema definition.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_SmithyModel_InlinePayload")]
        public System.String SmithyModel_InlinePayload { get; set; }
        #endregion
        
        #region Parameter Lambda_LambdaArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the Lambda function. This function is invoked by
        /// the gateway to communicate with the target.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_Lambda_LambdaArn")]
        public System.String Lambda_LambdaArn { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_McpServer_ListingMode
        /// <summary>
        /// <para>
        /// <para>The listing mode for the MCP server target configuration. MCP resources for default
        /// targets are cached at the control plane for faster access. MCP resources for dynamic
        /// targets will be dynamically retrieved when listing tools.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.ListingMode")]
        public Amazon.BedrockAgentCoreControl.ListingMode TargetConfiguration_Mcp_McpServer_ListingMode { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The updated name for the gateway target.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Inference_Provider_Operation
        /// <summary>
        /// <para>
        /// <para>A list of per-operation configurations that map request paths to the models supported
        /// for each operation.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Inference_Provider_Operations")]
        public Amazon.BedrockAgentCoreControl.Model.InferenceOperationConfiguration[] TargetConfiguration_Inference_Provider_Operation { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Connector_Parameter
        /// <summary>
        /// <para>
        /// <para>The resource parameters for this connector (for example, <c>memoryId</c>). The service
        /// validates these parameters against the request path at runtime.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Http_Connector_Parameters")]
        public System.Collections.Hashtable TargetConfiguration_Http_Connector_Parameter { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding
        /// <summary>
        /// <para>
        /// <para>Specifies how the gateway encodes propagated headers and query parameters in the Lambda
        /// context object. The gateway adds propagated headers and query parameters to the context
        /// object as the <c>bedrockAgentCorePropagatedHeaders</c> and <c>bedrockAgentCorePropagatedQueryParameters</c>
        /// fields. If you don't specify a value, the gateway uses <c>JSON_NESTED</c>.</para><para>If your Lambda function uses a strongly typed runtime, such as the Java managed runtime,
        /// you must set this value to <c>JSON_STRING</c> so that your function can parse each
        /// propagated field into a typed object. If you use <c>JSON_NESTED</c> with a strongly
        /// typed runtime, the function fails before your handler runs. To resolve the failure,
        /// update the target and set this value to <c>JSON_STRING</c>. When you update the target
        /// and include the Lambda configuration, omitting this field resets the encoding to <c>JSON_NESTED</c>.
        /// For more information about propagated headers and query parameters encoding, see <a href="https://docs.aws.amazon.com/bedrock-agentcore/latest/devguide/gateway-add-target-lambda.html#gateway-lambda-propagated-headers-encoding">Propagated
        /// headers and query parameters encoding</a>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PropagatedHeadersEncoding")]
        public Amazon.BedrockAgentCoreControl.PropagatedHeadersEncoding TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_ProtocolType
        /// <summary>
        /// <para>
        /// <para>The application protocol that the passthrough target implements. This value is required
        /// for passthrough targets:</para><ul><li><para><c>MCP</c> - The Model Context Protocol.</para></li><li><para><c>A2A</c> - The Agent-to-Agent protocol.</para></li><li><para><c>INFERENCE</c> - The protocol for routing requests to a large language model (LLM)
        /// provider.</para></li><li><para><c>CUSTOM</c> - A custom application protocol.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.PassthroughProtocolType")]
        public Amazon.BedrockAgentCoreControl.PassthroughProtocolType TargetConfiguration_Http_Passthrough_ProtocolType { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_AgentcoreRuntime_Qualifier
        /// <summary>
        /// <para>
        /// <para>The qualifier for the agent runtime, used to target a specific endpoint version. If
        /// not specified, the default endpoint is used.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_AgentcoreRuntime_Qualifier { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier
        /// <summary>
        /// <para>
        /// <para>The ARN or ID of the VPC Lattice resource configuration.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_McpServer_ResourcePriority
        /// <summary>
        /// <para>
        /// <para>Priority for resolving MCP server targets with shared resource URIs. Lower values
        /// take precedence. Defaults to 1000 when not set.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? TargetConfiguration_Mcp_McpServer_ResourcePriority { get; set; }
        #endregion
        
        #region Parameter ApiGateway_RestApiId
        /// <summary>
        /// <para>
        /// <para>The ID of the API Gateway REST API.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_ApiGateway_RestApiId")]
        public System.String ApiGateway_RestApiId { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_ManagedVpcResource_RoutingDomain
        /// <summary>
        /// <para>
        /// <para>An intermediate domain to use as the resource configuration endpoint instead of the
        /// actual target domain. Use this when you want to route traffic through an intermediate
        /// component such as a VPC endpoint or internal load balancer. For more information,
        /// see xref:lattice-vpc-egress-routing-domain[Route traffic through an intermediate domain].</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PrivateEndpoint_ManagedVpcResource_RoutingDomain { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_ManagedVpcResource_SecurityGroupId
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
        [Alias("PrivateEndpoint_ManagedVpcResource_SecurityGroupIds")]
        public System.String[] PrivateEndpoint_ManagedVpcResource_SecurityGroupId { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator
        /// <summary>
        /// <para>
        /// <para>The single character that separates the provider prefix from the model name (for example,
        /// <c>.</c>). The default is <c>.</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator { get; set; }
        #endregion
        
        #region Parameter ApiGateway_Stage
        /// <summary>
        /// <para>
        /// <para>The ID of the stage of the REST API to add as a target.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_ApiGateway_Stage")]
        public System.String ApiGateway_Stage { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution
        /// <summary>
        /// <para>
        /// <para>Controls precedence when a client request supplies a query parameter whose name matches
        /// a configured static query parameter. If not set, defaults to <c>CLIENT_OVERRIDE</c>:</para><ul><li><para><c>CLIENT_OVERRIDE</c> - The client-supplied value overrides the configured static
        /// value for that parameter name.</para></li><li><para><c>STATIC_OVERRIDE</c> - The configured static value is retained, overriding the
        /// client-supplied value for that parameter name.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.BedrockAgentCoreControl.StaticQueryParameterConflictResolution")]
        public Amazon.BedrockAgentCoreControl.StaticQueryParameterConflictResolution TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_StaticQueryParameter
        /// <summary>
        /// <para>
        /// <para>A map of static query parameters that the gateway always appends to the outbound URL
        /// when forwarding requests to the target. The total outbound URL length, which includes
        /// the endpoint and the percent-encoded query parameters, is enforced by the service.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Http_Passthrough_StaticQueryParameters")]
        public System.Collections.Hashtable TargetConfiguration_Http_Passthrough_StaticQueryParameter { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip
        /// <summary>
        /// <para>
        /// <para>Whether clients can omit the provider prefix from model IDs. If <c>true</c>, the gateway
        /// accepts model IDs without the prefix and restores the full prefixed form before forwarding
        /// to the provider. The default is <c>false</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_ManagedVpcResource_SubnetId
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
        [Alias("PrivateEndpoint_ManagedVpcResource_SubnetIds")]
        public System.String[] PrivateEndpoint_ManagedVpcResource_SubnetId { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_ManagedVpcResource_Tag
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
        [Alias("PrivateEndpoint_ManagedVpcResource_Tags")]
        public System.Collections.Hashtable PrivateEndpoint_ManagedVpcResource_Tag { get; set; }
        #endregion
        
        #region Parameter TargetId
        /// <summary>
        /// <para>
        /// <para>The unique identifier of the gateway target to update.</para>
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
        public System.String TargetId { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout
        /// <summary>
        /// <para>
        /// <para>The session stickiness timeout, in seconds. After this duration of inactivity, the
        /// session affinity expires. Valid values range from 1 to 86400.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout { get; set; }
        #endregion
        
        #region Parameter ApiGatewayToolConfiguration_ToolFilter
        /// <summary>
        /// <para>
        /// <para>A list of path and method patterns to expose as tools using metadata from the REST
        /// API's OpenAPI specification.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_ToolFilters")]
        public Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolFilter[] ApiGatewayToolConfiguration_ToolFilter { get; set; }
        #endregion
        
        #region Parameter ApiGatewayToolConfiguration_ToolOverride
        /// <summary>
        /// <para>
        /// <para>A list of explicit tool definitions with optional custom names and descriptions.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_ToolOverrides")]
        public Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolOverride[] ApiGatewayToolConfiguration_ToolOverride { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri
        /// <summary>
        /// <para>
        /// <para>The URI of the Amazon S3 object. This URI specifies the location of the object in
        /// Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri
        /// <summary>
        /// <para>
        /// <para>The URI of the Amazon S3 object. This URI specifies the location of the object in
        /// Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri { get; set; }
        #endregion
        
        #region Parameter Lambda_ToolSchema_S3_Uri
        /// <summary>
        /// <para>
        /// <para>The URI of the Amazon S3 object. This URI specifies the location of the object in
        /// Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_Lambda_ToolSchema_S3_Uri")]
        public System.String Lambda_ToolSchema_S3_Uri { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri
        /// <summary>
        /// <para>
        /// <para>The URI of the Amazon S3 object. This URI specifies the location of the object in
        /// Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri { get; set; }
        #endregion
        
        #region Parameter OpenApiSchema_S3_Uri
        /// <summary>
        /// <para>
        /// <para>The URI of the Amazon S3 object. This URI specifies the location of the object in
        /// Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_OpenApiSchema_S3_Uri")]
        public System.String OpenApiSchema_S3_Uri { get; set; }
        #endregion
        
        #region Parameter SmithyModel_S3_Uri
        /// <summary>
        /// <para>
        /// <para>The URI of the Amazon S3 object. This URI specifies the location of the object in
        /// Amazon S3.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("TargetConfiguration_Mcp_SmithyModel_S3_Uri")]
        public System.String SmithyModel_S3_Uri { get; set; }
        #endregion
        
        #region Parameter TargetConfiguration_Mcp_Connector_Source_Version
        /// <summary>
        /// <para>
        /// <para>The version of the connector to use (for example, <c>1.1.0</c>). If you don't specify
        /// a version, the service uses the latest available version.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String TargetConfiguration_Mcp_Connector_Source_Version { get; set; }
        #endregion
        
        #region Parameter PrivateEndpoint_ManagedVpcResource_VpcIdentifier
        /// <summary>
        /// <para>
        /// <para>The ID of the VPC that contains your private resource.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PrivateEndpoint_ManagedVpcResource_VpcIdentifier { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse).
        /// Specifying the name of a property of type Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse will result in that property being returned.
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.TargetId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Update-BACCGatewayTarget (UpdateGatewayTarget)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse, UpdateBACCGatewayTargetCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.CertificateConfiguration != null)
            {
                context.CertificateConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration>(this.CertificateConfiguration);
            }
            if (this.CredentialProviderConfiguration != null)
            {
                context.CredentialProviderConfiguration = new List<Amazon.BedrockAgentCoreControl.Model.CredentialProviderConfiguration>(this.CredentialProviderConfiguration);
            }
            context.Description = this.Description;
            context.GatewayIdentifier = this.GatewayIdentifier;
            #if MODULAR
            if (this.GatewayIdentifier == null && ParameterWasBound(nameof(this.GatewayIdentifier)))
            {
                WriteWarning("You are passing $null as a value for parameter GatewayIdentifier which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.MetadataConfiguration_AllowedQueryParameter != null)
            {
                context.MetadataConfiguration_AllowedQueryParameter = new List<System.String>(this.MetadataConfiguration_AllowedQueryParameter);
            }
            if (this.MetadataConfiguration_AllowedRequestHeader != null)
            {
                context.MetadataConfiguration_AllowedRequestHeader = new List<System.String>(this.MetadataConfiguration_AllowedRequestHeader);
            }
            if (this.MetadataConfiguration_AllowedResponseHeader != null)
            {
                context.MetadataConfiguration_AllowedResponseHeader = new List<System.String>(this.MetadataConfiguration_AllowedResponseHeader);
            }
            context.Name = this.Name;
            context.PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = this.PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
            context.PrivateEndpoint_ManagedVpcResource_RoutingDomain = this.PrivateEndpoint_ManagedVpcResource_RoutingDomain;
            if (this.PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                context.PrivateEndpoint_ManagedVpcResource_SecurityGroupId = new List<System.String>(this.PrivateEndpoint_ManagedVpcResource_SecurityGroupId);
            }
            if (this.PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                context.PrivateEndpoint_ManagedVpcResource_SubnetId = new List<System.String>(this.PrivateEndpoint_ManagedVpcResource_SubnetId);
            }
            if (this.PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                context.PrivateEndpoint_ManagedVpcResource_Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.PrivateEndpoint_ManagedVpcResource_Tag.Keys)
                {
                    context.PrivateEndpoint_ManagedVpcResource_Tag.Add((String)hashKey, (System.String)(this.PrivateEndpoint_ManagedVpcResource_Tag[hashKey]));
                }
            }
            context.PrivateEndpoint_ManagedVpcResource_VpcIdentifier = this.PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
            context.PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = this.PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
            context.TargetConfiguration_Http_AgentcoreRuntime_Arn = this.TargetConfiguration_Http_AgentcoreRuntime_Arn;
            context.TargetConfiguration_Http_AgentcoreRuntime_Qualifier = this.TargetConfiguration_Http_AgentcoreRuntime_Qualifier;
            context.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload = this.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload;
            context.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId = this.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId;
            context.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri = this.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri;
            if (this.TargetConfiguration_Http_Connector_Parameter != null)
            {
                context.TargetConfiguration_Http_Connector_Parameter = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.TargetConfiguration_Http_Connector_Parameter.Keys)
                {
                    context.TargetConfiguration_Http_Connector_Parameter.Add((String)hashKey, (System.String)(this.TargetConfiguration_Http_Connector_Parameter[hashKey]));
                }
            }
            context.TargetConfiguration_Http_Connector_Source_ConnectorId = this.TargetConfiguration_Http_Connector_Source_ConnectorId;
            context.TargetConfiguration_Http_Passthrough_Endpoint = this.TargetConfiguration_Http_Passthrough_Endpoint;
            context.TargetConfiguration_Http_Passthrough_ProtocolType = this.TargetConfiguration_Http_Passthrough_ProtocolType;
            context.TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload = this.TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload;
            context.TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId = this.TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId;
            context.TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri = this.TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri;
            context.TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution = this.TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution;
            if (this.TargetConfiguration_Http_Passthrough_StaticQueryParameter != null)
            {
                context.TargetConfiguration_Http_Passthrough_StaticQueryParameter = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.TargetConfiguration_Http_Passthrough_StaticQueryParameter.Keys)
                {
                    context.TargetConfiguration_Http_Passthrough_StaticQueryParameter.Add((String)hashKey, (System.String)(this.TargetConfiguration_Http_Passthrough_StaticQueryParameter[hashKey]));
                }
            }
            if (this.TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier != null)
            {
                context.TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier = new List<System.String>(this.TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier);
            }
            context.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier = this.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier;
            context.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout = this.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout;
            context.TargetConfiguration_Inference_Connector_Source_ConnectorId = this.TargetConfiguration_Inference_Connector_Source_ConnectorId;
            context.TargetConfiguration_Inference_Provider_Endpoint = this.TargetConfiguration_Inference_Provider_Endpoint;
            context.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator = this.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator;
            context.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip = this.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip;
            if (this.TargetConfiguration_Inference_Provider_Operation != null)
            {
                context.TargetConfiguration_Inference_Provider_Operation = new List<Amazon.BedrockAgentCoreControl.Model.InferenceOperationConfiguration>(this.TargetConfiguration_Inference_Provider_Operation);
            }
            if (this.ApiGatewayToolConfiguration_ToolFilter != null)
            {
                context.ApiGatewayToolConfiguration_ToolFilter = new List<Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolFilter>(this.ApiGatewayToolConfiguration_ToolFilter);
            }
            if (this.ApiGatewayToolConfiguration_ToolOverride != null)
            {
                context.ApiGatewayToolConfiguration_ToolOverride = new List<Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolOverride>(this.ApiGatewayToolConfiguration_ToolOverride);
            }
            context.ApiGateway_RestApiId = this.ApiGateway_RestApiId;
            context.ApiGateway_Stage = this.ApiGateway_Stage;
            if (this.TargetConfiguration_Mcp_Connector_Configuration != null)
            {
                context.TargetConfiguration_Mcp_Connector_Configuration = new List<Amazon.BedrockAgentCoreControl.Model.ConnectorConfiguration>(this.TargetConfiguration_Mcp_Connector_Configuration);
            }
            if (this.TargetConfiguration_Mcp_Connector_Enabled != null)
            {
                context.TargetConfiguration_Mcp_Connector_Enabled = new List<System.String>(this.TargetConfiguration_Mcp_Connector_Enabled);
            }
            context.TargetConfiguration_Mcp_Connector_Source_ConnectorId = this.TargetConfiguration_Mcp_Connector_Source_ConnectorId;
            context.TargetConfiguration_Mcp_Connector_Source_Version = this.TargetConfiguration_Mcp_Connector_Source_Version;
            context.Lambda_LambdaArn = this.Lambda_LambdaArn;
            context.TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding = this.TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding;
            if (this.ToolSchema_InlinePayload != null)
            {
                context.ToolSchema_InlinePayload = new List<Amazon.BedrockAgentCoreControl.Model.ToolDefinition>(this.ToolSchema_InlinePayload);
            }
            context.Lambda_ToolSchema_S3_BucketOwnerAccountId = this.Lambda_ToolSchema_S3_BucketOwnerAccountId;
            context.Lambda_ToolSchema_S3_Uri = this.Lambda_ToolSchema_S3_Uri;
            context.McpServer_Endpoint = this.McpServer_Endpoint;
            context.TargetConfiguration_Mcp_McpServer_ListingMode = this.TargetConfiguration_Mcp_McpServer_ListingMode;
            context.TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload = this.TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload;
            context.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId = this.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId;
            context.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri = this.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri;
            context.TargetConfiguration_Mcp_McpServer_ResourcePriority = this.TargetConfiguration_Mcp_McpServer_ResourcePriority;
            context.OpenApiSchema_InlinePayload = this.OpenApiSchema_InlinePayload;
            context.OpenApiSchema_S3_BucketOwnerAccountId = this.OpenApiSchema_S3_BucketOwnerAccountId;
            context.OpenApiSchema_S3_Uri = this.OpenApiSchema_S3_Uri;
            context.SmithyModel_InlinePayload = this.SmithyModel_InlinePayload;
            context.SmithyModel_S3_BucketOwnerAccountId = this.SmithyModel_S3_BucketOwnerAccountId;
            context.SmithyModel_S3_Uri = this.SmithyModel_S3_Uri;
            context.TargetId = this.TargetId;
            #if MODULAR
            if (this.TargetId == null && ParameterWasBound(nameof(this.TargetId)))
            {
                WriteWarning("You are passing $null as a value for parameter TargetId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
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
            var request = new Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetRequest();
            
            if (cmdletContext.CertificateConfiguration != null)
            {
                request.CertificateConfigurations = cmdletContext.CertificateConfiguration;
            }
            if (cmdletContext.CredentialProviderConfiguration != null)
            {
                request.CredentialProviderConfigurations = cmdletContext.CredentialProviderConfiguration;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.GatewayIdentifier != null)
            {
                request.GatewayIdentifier = cmdletContext.GatewayIdentifier;
            }
            
             // populate MetadataConfiguration
            var requestMetadataConfigurationIsNull = true;
            request.MetadataConfiguration = new Amazon.BedrockAgentCoreControl.Model.MetadataConfiguration();
            List<System.String> requestMetadataConfiguration_metadataConfiguration_AllowedQueryParameter = null;
            if (cmdletContext.MetadataConfiguration_AllowedQueryParameter != null)
            {
                requestMetadataConfiguration_metadataConfiguration_AllowedQueryParameter = cmdletContext.MetadataConfiguration_AllowedQueryParameter;
            }
            if (requestMetadataConfiguration_metadataConfiguration_AllowedQueryParameter != null)
            {
                request.MetadataConfiguration.AllowedQueryParameters = requestMetadataConfiguration_metadataConfiguration_AllowedQueryParameter;
                requestMetadataConfigurationIsNull = false;
            }
            List<System.String> requestMetadataConfiguration_metadataConfiguration_AllowedRequestHeader = null;
            if (cmdletContext.MetadataConfiguration_AllowedRequestHeader != null)
            {
                requestMetadataConfiguration_metadataConfiguration_AllowedRequestHeader = cmdletContext.MetadataConfiguration_AllowedRequestHeader;
            }
            if (requestMetadataConfiguration_metadataConfiguration_AllowedRequestHeader != null)
            {
                request.MetadataConfiguration.AllowedRequestHeaders = requestMetadataConfiguration_metadataConfiguration_AllowedRequestHeader;
                requestMetadataConfigurationIsNull = false;
            }
            List<System.String> requestMetadataConfiguration_metadataConfiguration_AllowedResponseHeader = null;
            if (cmdletContext.MetadataConfiguration_AllowedResponseHeader != null)
            {
                requestMetadataConfiguration_metadataConfiguration_AllowedResponseHeader = cmdletContext.MetadataConfiguration_AllowedResponseHeader;
            }
            if (requestMetadataConfiguration_metadataConfiguration_AllowedResponseHeader != null)
            {
                request.MetadataConfiguration.AllowedResponseHeaders = requestMetadataConfiguration_metadataConfiguration_AllowedResponseHeader;
                requestMetadataConfigurationIsNull = false;
            }
             // determine if request.MetadataConfiguration should be set to null
            if (requestMetadataConfigurationIsNull)
            {
                request.MetadataConfiguration = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            
             // populate PrivateEndpoint
            var requestPrivateEndpointIsNull = true;
            request.PrivateEndpoint = new Amazon.BedrockAgentCoreControl.Model.PrivateEndpoint();
            Amazon.BedrockAgentCoreControl.Model.SelfManagedLatticeResource requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource = null;
            
             // populate SelfManagedLatticeResource
            var requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResourceIsNull = true;
            requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource = new Amazon.BedrockAgentCoreControl.Model.SelfManagedLatticeResource();
            System.String requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource_privateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = null;
            if (cmdletContext.PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier != null)
            {
                requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource_privateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = cmdletContext.PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
            }
            if (requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource_privateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier != null)
            {
                requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource.ResourceConfigurationIdentifier = requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource_privateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
                requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResourceIsNull = false;
            }
             // determine if requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource should be set to null
            if (requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResourceIsNull)
            {
                requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource = null;
            }
            if (requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource != null)
            {
                request.PrivateEndpoint.SelfManagedLatticeResource = requestPrivateEndpoint_privateEndpoint_SelfManagedLatticeResource;
                requestPrivateEndpointIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ManagedVpcResource requestPrivateEndpoint_privateEndpoint_ManagedVpcResource = null;
            
             // populate ManagedVpcResource
            var requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = true;
            requestPrivateEndpoint_privateEndpoint_ManagedVpcResource = new Amazon.BedrockAgentCoreControl.Model.ManagedVpcResource();
            Amazon.BedrockAgentCoreControl.EndpointIpAddressType requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_EndpointIpAddressType = null;
            if (cmdletContext.PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_EndpointIpAddressType = cmdletContext.PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_EndpointIpAddressType != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource.EndpointIpAddressType = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_EndpointIpAddressType;
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = false;
            }
            System.String requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_RoutingDomain = null;
            if (cmdletContext.PrivateEndpoint_ManagedVpcResource_RoutingDomain != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_RoutingDomain = cmdletContext.PrivateEndpoint_ManagedVpcResource_RoutingDomain;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_RoutingDomain != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource.RoutingDomain = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_RoutingDomain;
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = false;
            }
            List<System.String> requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SecurityGroupId = null;
            if (cmdletContext.PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SecurityGroupId = cmdletContext.PrivateEndpoint_ManagedVpcResource_SecurityGroupId;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource.SecurityGroupIds = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SecurityGroupId;
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = false;
            }
            List<System.String> requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SubnetId = null;
            if (cmdletContext.PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SubnetId = cmdletContext.PrivateEndpoint_ManagedVpcResource_SubnetId;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource.SubnetIds = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_SubnetId;
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = false;
            }
            Dictionary<System.String, System.String> requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_Tag = null;
            if (cmdletContext.PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_Tag = cmdletContext.PrivateEndpoint_ManagedVpcResource_Tag;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_Tag != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource.Tags = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_Tag;
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = false;
            }
            System.String requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_VpcIdentifier = null;
            if (cmdletContext.PrivateEndpoint_ManagedVpcResource_VpcIdentifier != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_VpcIdentifier = cmdletContext.PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_VpcIdentifier != null)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource.VpcIdentifier = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource_privateEndpoint_ManagedVpcResource_VpcIdentifier;
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull = false;
            }
             // determine if requestPrivateEndpoint_privateEndpoint_ManagedVpcResource should be set to null
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResourceIsNull)
            {
                requestPrivateEndpoint_privateEndpoint_ManagedVpcResource = null;
            }
            if (requestPrivateEndpoint_privateEndpoint_ManagedVpcResource != null)
            {
                request.PrivateEndpoint.ManagedVpcResource = requestPrivateEndpoint_privateEndpoint_ManagedVpcResource;
                requestPrivateEndpointIsNull = false;
            }
             // determine if request.PrivateEndpoint should be set to null
            if (requestPrivateEndpointIsNull)
            {
                request.PrivateEndpoint = null;
            }
            
             // populate TargetConfiguration
            var requestTargetConfigurationIsNull = true;
            request.TargetConfiguration = new Amazon.BedrockAgentCoreControl.Model.TargetConfiguration();
            Amazon.BedrockAgentCoreControl.Model.InferenceTargetConfiguration requestTargetConfiguration_targetConfiguration_Inference = null;
            
             // populate Inference
            var requestTargetConfiguration_targetConfiguration_InferenceIsNull = true;
            requestTargetConfiguration_targetConfiguration_Inference = new Amazon.BedrockAgentCoreControl.Model.InferenceTargetConfiguration();
            Amazon.BedrockAgentCoreControl.Model.InferenceConnectorTargetConfiguration requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector = null;
            
             // populate Connector
            var requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ConnectorIsNull = true;
            requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector = new Amazon.BedrockAgentCoreControl.Model.InferenceConnectorTargetConfiguration();
            Amazon.BedrockAgentCoreControl.Model.InferenceConnectorSource requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source = null;
            
             // populate Source
            var requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_SourceIsNull = true;
            requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source = new Amazon.BedrockAgentCoreControl.Model.InferenceConnectorSource();
            System.String requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source_targetConfiguration_Inference_Connector_Source_ConnectorId = null;
            if (cmdletContext.TargetConfiguration_Inference_Connector_Source_ConnectorId != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source_targetConfiguration_Inference_Connector_Source_ConnectorId = cmdletContext.TargetConfiguration_Inference_Connector_Source_ConnectorId;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source_targetConfiguration_Inference_Connector_Source_ConnectorId != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source.ConnectorId = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source_targetConfiguration_Inference_Connector_Source_ConnectorId;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_SourceIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source should be set to null
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_SourceIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector.Source = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector_targetConfiguration_Inference_Connector_Source;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ConnectorIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector should be set to null
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ConnectorIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference.Connector = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Connector;
                requestTargetConfiguration_targetConfiguration_InferenceIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.InferenceProviderTargetConfiguration requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider = null;
            
             // populate Provider
            var requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ProviderIsNull = true;
            requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider = new Amazon.BedrockAgentCoreControl.Model.InferenceProviderTargetConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Endpoint = null;
            if (cmdletContext.TargetConfiguration_Inference_Provider_Endpoint != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Endpoint = cmdletContext.TargetConfiguration_Inference_Provider_Endpoint;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Endpoint != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider.Endpoint = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Endpoint;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ProviderIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.InferenceOperationConfiguration> requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Operation = null;
            if (cmdletContext.TargetConfiguration_Inference_Provider_Operation != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Operation = cmdletContext.TargetConfiguration_Inference_Provider_Operation;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Operation != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider.Operations = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_Operation;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ProviderIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ModelMapping requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping = null;
            
             // populate ModelMapping
            var requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMappingIsNull = true;
            requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping = new Amazon.BedrockAgentCoreControl.Model.ModelMapping();
            Amazon.BedrockAgentCoreControl.Model.ProviderPrefix requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix = null;
            
             // populate ProviderPrefix
            var requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefixIsNull = true;
            requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix = new Amazon.BedrockAgentCoreControl.Model.ProviderPrefix();
            System.String requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator = null;
            if (cmdletContext.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator = cmdletContext.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix.Separator = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefixIsNull = false;
            }
            System.Boolean? requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip = null;
            if (cmdletContext.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip = cmdletContext.TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix.Strip = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip.Value;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefixIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix should be set to null
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefixIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping.ProviderPrefix = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping_targetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMappingIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping should be set to null
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMappingIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider.ModelMapping = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider_targetConfiguration_Inference_Provider_ModelMapping;
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ProviderIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider should be set to null
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_ProviderIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider != null)
            {
                requestTargetConfiguration_targetConfiguration_Inference.Provider = requestTargetConfiguration_targetConfiguration_Inference_targetConfiguration_Inference_Provider;
                requestTargetConfiguration_targetConfiguration_InferenceIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Inference should be set to null
            if (requestTargetConfiguration_targetConfiguration_InferenceIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Inference = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Inference != null)
            {
                request.TargetConfiguration.Inference = requestTargetConfiguration_targetConfiguration_Inference;
                requestTargetConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.HttpTargetConfiguration requestTargetConfiguration_targetConfiguration_Http = null;
            
             // populate Http
            var requestTargetConfiguration_targetConfiguration_HttpIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http = new Amazon.BedrockAgentCoreControl.Model.HttpTargetConfiguration();
            Amazon.BedrockAgentCoreControl.Model.HttpConnectorTargetConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector = null;
            
             // populate Connector
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_ConnectorIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector = new Amazon.BedrockAgentCoreControl.Model.HttpConnectorTargetConfiguration();
            Dictionary<System.String, System.String> requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Parameter = null;
            if (cmdletContext.TargetConfiguration_Http_Connector_Parameter != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Parameter = cmdletContext.TargetConfiguration_Http_Connector_Parameter;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Parameter != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector.Parameters = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Parameter;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_ConnectorIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.HttpConnectorSource requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source = null;
            
             // populate Source
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_SourceIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source = new Amazon.BedrockAgentCoreControl.Model.HttpConnectorSource();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source_targetConfiguration_Http_Connector_Source_ConnectorId = null;
            if (cmdletContext.TargetConfiguration_Http_Connector_Source_ConnectorId != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source_targetConfiguration_Http_Connector_Source_ConnectorId = cmdletContext.TargetConfiguration_Http_Connector_Source_ConnectorId;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source_targetConfiguration_Http_Connector_Source_ConnectorId != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source.ConnectorId = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source_targetConfiguration_Http_Connector_Source_ConnectorId;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_SourceIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_SourceIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector.Source = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector_targetConfiguration_Http_Connector_Source;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_ConnectorIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_ConnectorIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector != null)
            {
                requestTargetConfiguration_targetConfiguration_Http.Connector = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Connector;
                requestTargetConfiguration_targetConfiguration_HttpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.RuntimeTargetConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime = null;
            
             // populate AgentcoreRuntime
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntimeIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime = new Amazon.BedrockAgentCoreControl.Model.RuntimeTargetConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Arn = null;
            if (cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Arn != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Arn = cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Arn;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Arn != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime.Arn = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Arn;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntimeIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Qualifier = null;
            if (cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Qualifier != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Qualifier = cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Qualifier;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Qualifier != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime.Qualifier = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Qualifier;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntimeIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.HttpApiSchemaConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema = null;
            
             // populate Schema
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_SchemaIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema = new Amazon.BedrockAgentCoreControl.Model.HttpApiSchemaConfiguration();
            Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source = null;
            
             // populate Source
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_SourceIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source = new Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload = null;
            if (cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload = cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source.InlinePayload = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_SourceIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.S3Configuration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3 = null;
            
             // populate S3
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3IsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Configuration();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId = null;
            if (cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId = cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3.BucketOwnerAccountId = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3IsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri = null;
            if (cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri = cmdletContext.TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3.Uri = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3IsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3 should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3IsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3 = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3 != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source.S3 = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_targetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_SourceIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_SourceIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema.Source = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema_targetConfiguration_Http_AgentcoreRuntime_Schema_Source;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_SchemaIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_SchemaIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime.Schema = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime_targetConfiguration_Http_AgentcoreRuntime_Schema;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntimeIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntimeIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime != null)
            {
                requestTargetConfiguration_targetConfiguration_Http.AgentcoreRuntime = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_AgentcoreRuntime;
                requestTargetConfiguration_targetConfiguration_HttpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.PassthroughTargetConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough = null;
            
             // populate Passthrough
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough = new Amazon.BedrockAgentCoreControl.Model.PassthroughTargetConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Endpoint = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_Endpoint != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Endpoint = cmdletContext.TargetConfiguration_Http_Passthrough_Endpoint;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Endpoint != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough.Endpoint = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Endpoint;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.PassthroughProtocolType requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_ProtocolType = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_ProtocolType != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_ProtocolType = cmdletContext.TargetConfiguration_Http_Passthrough_ProtocolType;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_ProtocolType != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough.ProtocolType = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_ProtocolType;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.StaticQueryParameterConflictResolution requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution = cmdletContext.TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough.StaticQueryParameterConflictResolution = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = false;
            }
            Dictionary<System.String, System.String> requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameter = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_StaticQueryParameter != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameter = cmdletContext.TargetConfiguration_Http_Passthrough_StaticQueryParameter;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameter != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough.StaticQueryParameters = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StaticQueryParameter;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.HttpApiSchemaConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema = null;
            
             // populate Schema
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_SchemaIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema = new Amazon.BedrockAgentCoreControl.Model.HttpApiSchemaConfiguration();
            Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source = null;
            
             // populate Source
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_SourceIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source = new Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_InlinePayload = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_InlinePayload = cmdletContext.TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source.InlinePayload = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_InlinePayload;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_SourceIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.S3Configuration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3 = null;
            
             // populate S3
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3IsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Configuration();
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId = cmdletContext.TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3.BucketOwnerAccountId = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3IsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_Uri = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_Uri = cmdletContext.TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3.Uri = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3_targetConfiguration_Http_Passthrough_Schema_Source_S3_Uri;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3IsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3 should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3IsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3 = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3 != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source.S3 = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source_targetConfiguration_Http_Passthrough_Schema_Source_S3;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_SourceIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_SourceIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema.Source = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema_targetConfiguration_Http_Passthrough_Schema_Source;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_SchemaIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_SchemaIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough.Schema = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_Schema;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.StickinessConfiguration requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration = null;
            
             // populate StickinessConfiguration
            var requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfigurationIsNull = true;
            requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration = new Amazon.BedrockAgentCoreControl.Model.StickinessConfiguration();
            List<System.String> requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier = cmdletContext.TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration.CompositeIdentifier = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfigurationIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier = cmdletContext.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration.Identifier = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfigurationIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout = null;
            if (cmdletContext.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout = cmdletContext.TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration.Timeout = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration_targetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout.Value;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfigurationIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfigurationIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration != null)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough.StickinessConfiguration = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough_targetConfiguration_Http_Passthrough_StickinessConfiguration;
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough should be set to null
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_PassthroughIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough != null)
            {
                requestTargetConfiguration_targetConfiguration_Http.Passthrough = requestTargetConfiguration_targetConfiguration_Http_targetConfiguration_Http_Passthrough;
                requestTargetConfiguration_targetConfiguration_HttpIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Http should be set to null
            if (requestTargetConfiguration_targetConfiguration_HttpIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Http = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Http != null)
            {
                request.TargetConfiguration.Http = requestTargetConfiguration_targetConfiguration_Http;
                requestTargetConfigurationIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.McpTargetConfiguration requestTargetConfiguration_targetConfiguration_Mcp = null;
            
             // populate Mcp
            var requestTargetConfiguration_targetConfiguration_McpIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp = new Amazon.BedrockAgentCoreControl.Model.McpTargetConfiguration();
            Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema = null;
            
             // populate OpenApiSchema
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchemaIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema = new Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_openApiSchema_InlinePayload = null;
            if (cmdletContext.OpenApiSchema_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_openApiSchema_InlinePayload = cmdletContext.OpenApiSchema_InlinePayload;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_openApiSchema_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema.InlinePayload = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_openApiSchema_InlinePayload;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchemaIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.S3Configuration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3 = null;
            
             // populate S3
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3IsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Configuration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_BucketOwnerAccountId = null;
            if (cmdletContext.OpenApiSchema_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_BucketOwnerAccountId = cmdletContext.OpenApiSchema_S3_BucketOwnerAccountId;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3.BucketOwnerAccountId = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_BucketOwnerAccountId;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3IsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_Uri = null;
            if (cmdletContext.OpenApiSchema_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_Uri = cmdletContext.OpenApiSchema_S3_Uri;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3.Uri = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3_openApiSchema_S3_Uri;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3IsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3 should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3IsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3 = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3 != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema.S3 = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema_targetConfiguration_Mcp_OpenApiSchema_S3;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchemaIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchemaIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp.OpenApiSchema = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_OpenApiSchema;
                requestTargetConfiguration_targetConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel = null;
            
             // populate SmithyModel
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModelIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel = new Amazon.BedrockAgentCoreControl.Model.ApiSchemaConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_smithyModel_InlinePayload = null;
            if (cmdletContext.SmithyModel_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_smithyModel_InlinePayload = cmdletContext.SmithyModel_InlinePayload;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_smithyModel_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel.InlinePayload = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_smithyModel_InlinePayload;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModelIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.S3Configuration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3 = null;
            
             // populate S3
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3IsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Configuration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_BucketOwnerAccountId = null;
            if (cmdletContext.SmithyModel_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_BucketOwnerAccountId = cmdletContext.SmithyModel_S3_BucketOwnerAccountId;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3.BucketOwnerAccountId = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_BucketOwnerAccountId;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3IsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_Uri = null;
            if (cmdletContext.SmithyModel_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_Uri = cmdletContext.SmithyModel_S3_Uri;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3.Uri = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3_smithyModel_S3_Uri;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3IsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3 should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3IsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3 = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3 != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel.S3 = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel_targetConfiguration_Mcp_SmithyModel_S3;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModelIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModelIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp.SmithyModel = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_SmithyModel;
                requestTargetConfiguration_targetConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ApiGatewayTargetConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway = null;
            
             // populate ApiGateway
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGatewayIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway = new Amazon.BedrockAgentCoreControl.Model.ApiGatewayTargetConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_RestApiId = null;
            if (cmdletContext.ApiGateway_RestApiId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_RestApiId = cmdletContext.ApiGateway_RestApiId;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_RestApiId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway.RestApiId = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_RestApiId;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGatewayIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_Stage = null;
            if (cmdletContext.ApiGateway_Stage != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_Stage = cmdletContext.ApiGateway_Stage;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_Stage != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway.Stage = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_apiGateway_Stage;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGatewayIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration = null;
            
             // populate ApiGatewayToolConfiguration
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfigurationIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration = new Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolConfiguration();
            List<Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolFilter> requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolFilter = null;
            if (cmdletContext.ApiGatewayToolConfiguration_ToolFilter != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolFilter = cmdletContext.ApiGatewayToolConfiguration_ToolFilter;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolFilter != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration.ToolFilters = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolFilter;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfigurationIsNull = false;
            }
            List<Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolOverride> requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolOverride = null;
            if (cmdletContext.ApiGatewayToolConfiguration_ToolOverride != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolOverride = cmdletContext.ApiGatewayToolConfiguration_ToolOverride;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolOverride != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration.ToolOverrides = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration_apiGatewayToolConfiguration_ToolOverride;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfigurationIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfigurationIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway.ApiGatewayToolConfiguration = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway_targetConfiguration_Mcp_ApiGateway_ApiGatewayToolConfiguration;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGatewayIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGatewayIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp.ApiGateway = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ApiGateway;
                requestTargetConfiguration_targetConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ConnectorTargetConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector = null;
            
             // populate Connector
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ConnectorIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector = new Amazon.BedrockAgentCoreControl.Model.ConnectorTargetConfiguration();
            List<Amazon.BedrockAgentCoreControl.Model.ConnectorConfiguration> requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Configuration = null;
            if (cmdletContext.TargetConfiguration_Mcp_Connector_Configuration != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Configuration = cmdletContext.TargetConfiguration_Mcp_Connector_Configuration;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Configuration != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector.Configurations = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Configuration;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ConnectorIsNull = false;
            }
            List<System.String> requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Enabled = null;
            if (cmdletContext.TargetConfiguration_Mcp_Connector_Enabled != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Enabled = cmdletContext.TargetConfiguration_Mcp_Connector_Enabled;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Enabled != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector.Enabled = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Enabled;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ConnectorIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ConnectorSource requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source = null;
            
             // populate Source
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_SourceIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source = new Amazon.BedrockAgentCoreControl.Model.ConnectorSource();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_ConnectorId = null;
            if (cmdletContext.TargetConfiguration_Mcp_Connector_Source_ConnectorId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_ConnectorId = cmdletContext.TargetConfiguration_Mcp_Connector_Source_ConnectorId;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_ConnectorId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source.ConnectorId = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_ConnectorId;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_SourceIsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_Version = null;
            if (cmdletContext.TargetConfiguration_Mcp_Connector_Source_Version != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_Version = cmdletContext.TargetConfiguration_Mcp_Connector_Source_Version;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_Version != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source.Version = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source_targetConfiguration_Mcp_Connector_Source_Version;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_SourceIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_SourceIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector.Source = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector_targetConfiguration_Mcp_Connector_Source;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ConnectorIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_ConnectorIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp.Connector = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Connector;
                requestTargetConfiguration_targetConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.McpLambdaTargetConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda = null;
            
             // populate Lambda
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_LambdaIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda = new Amazon.BedrockAgentCoreControl.Model.McpLambdaTargetConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_lambda_LambdaArn = null;
            if (cmdletContext.Lambda_LambdaArn != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_lambda_LambdaArn = cmdletContext.Lambda_LambdaArn;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_lambda_LambdaArn != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda.LambdaArn = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_lambda_LambdaArn;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_LambdaIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.PropagatedHeadersEncoding requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding = null;
            if (cmdletContext.TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding = cmdletContext.TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda.PropagatedHeadersEncoding = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_LambdaIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.ToolSchema requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema = null;
            
             // populate ToolSchema
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchemaIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema = new Amazon.BedrockAgentCoreControl.Model.ToolSchema();
            List<Amazon.BedrockAgentCoreControl.Model.ToolDefinition> requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_toolSchema_InlinePayload = null;
            if (cmdletContext.ToolSchema_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_toolSchema_InlinePayload = cmdletContext.ToolSchema_InlinePayload;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_toolSchema_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema.InlinePayload = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_toolSchema_InlinePayload;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchemaIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.S3Configuration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3 = null;
            
             // populate S3
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3IsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Configuration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_BucketOwnerAccountId = null;
            if (cmdletContext.Lambda_ToolSchema_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_BucketOwnerAccountId = cmdletContext.Lambda_ToolSchema_S3_BucketOwnerAccountId;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3.BucketOwnerAccountId = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_BucketOwnerAccountId;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3IsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_Uri = null;
            if (cmdletContext.Lambda_ToolSchema_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_Uri = cmdletContext.Lambda_ToolSchema_S3_Uri;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3.Uri = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3_lambda_ToolSchema_S3_Uri;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3IsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3 should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3IsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3 = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3 != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema.S3 = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema_targetConfiguration_Mcp_Lambda_ToolSchema_S3;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchemaIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchemaIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda.ToolSchema = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda_targetConfiguration_Mcp_Lambda_ToolSchema;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_LambdaIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_LambdaIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp.Lambda = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_Lambda;
                requestTargetConfiguration_targetConfiguration_McpIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.McpServerTargetConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer = null;
            
             // populate McpServer
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServerIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer = new Amazon.BedrockAgentCoreControl.Model.McpServerTargetConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_mcpServer_Endpoint = null;
            if (cmdletContext.McpServer_Endpoint != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_mcpServer_Endpoint = cmdletContext.McpServer_Endpoint;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_mcpServer_Endpoint != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer.Endpoint = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_mcpServer_Endpoint;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServerIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.ListingMode requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ListingMode = null;
            if (cmdletContext.TargetConfiguration_Mcp_McpServer_ListingMode != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ListingMode = cmdletContext.TargetConfiguration_Mcp_McpServer_ListingMode;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ListingMode != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer.ListingMode = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ListingMode;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServerIsNull = false;
            }
            System.Int32? requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ResourcePriority = null;
            if (cmdletContext.TargetConfiguration_Mcp_McpServer_ResourcePriority != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ResourcePriority = cmdletContext.TargetConfiguration_Mcp_McpServer_ResourcePriority.Value;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ResourcePriority != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer.ResourcePriority = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_ResourcePriority.Value;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServerIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.McpToolSchemaConfiguration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema = null;
            
             // populate McpToolSchema
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchemaIsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema = new Amazon.BedrockAgentCoreControl.Model.McpToolSchemaConfiguration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload = null;
            if (cmdletContext.TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload = cmdletContext.TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema.InlinePayload = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchemaIsNull = false;
            }
            Amazon.BedrockAgentCoreControl.Model.S3Configuration requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3 = null;
            
             // populate S3
            var requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3IsNull = true;
            requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3 = new Amazon.BedrockAgentCoreControl.Model.S3Configuration();
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId = null;
            if (cmdletContext.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId = cmdletContext.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3.BucketOwnerAccountId = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3IsNull = false;
            }
            System.String requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri = null;
            if (cmdletContext.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri = cmdletContext.TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3.Uri = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_targetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3IsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3 should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3IsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3 = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3 != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema.S3 = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema_targetConfiguration_Mcp_McpServer_McpToolSchema_S3;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchemaIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchemaIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer.McpToolSchema = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer_targetConfiguration_Mcp_McpServer_McpToolSchema;
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServerIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer should be set to null
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServerIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer != null)
            {
                requestTargetConfiguration_targetConfiguration_Mcp.McpServer = requestTargetConfiguration_targetConfiguration_Mcp_targetConfiguration_Mcp_McpServer;
                requestTargetConfiguration_targetConfiguration_McpIsNull = false;
            }
             // determine if requestTargetConfiguration_targetConfiguration_Mcp should be set to null
            if (requestTargetConfiguration_targetConfiguration_McpIsNull)
            {
                requestTargetConfiguration_targetConfiguration_Mcp = null;
            }
            if (requestTargetConfiguration_targetConfiguration_Mcp != null)
            {
                request.TargetConfiguration.Mcp = requestTargetConfiguration_targetConfiguration_Mcp;
                requestTargetConfigurationIsNull = false;
            }
             // determine if request.TargetConfiguration should be set to null
            if (requestTargetConfigurationIsNull)
            {
                request.TargetConfiguration = null;
            }
            if (cmdletContext.TargetId != null)
            {
                request.TargetId = cmdletContext.TargetId;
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
        
        private Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse CallAWSServiceOperation(IAmazonBedrockAgentCoreControl client, Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Bedrock AgentCore Control", "UpdateGatewayTarget");
            try
            {
                return client.UpdateGatewayTargetAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.BedrockAgentCoreControl.Model.CertificateConfiguration> CertificateConfiguration { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.CredentialProviderConfiguration> CredentialProviderConfiguration { get; set; }
            public System.String Description { get; set; }
            public System.String GatewayIdentifier { get; set; }
            public List<System.String> MetadataConfiguration_AllowedQueryParameter { get; set; }
            public List<System.String> MetadataConfiguration_AllowedRequestHeader { get; set; }
            public List<System.String> MetadataConfiguration_AllowedResponseHeader { get; set; }
            public System.String Name { get; set; }
            public Amazon.BedrockAgentCoreControl.EndpointIpAddressType PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType { get; set; }
            public System.String PrivateEndpoint_ManagedVpcResource_RoutingDomain { get; set; }
            public List<System.String> PrivateEndpoint_ManagedVpcResource_SecurityGroupId { get; set; }
            public List<System.String> PrivateEndpoint_ManagedVpcResource_SubnetId { get; set; }
            public Dictionary<System.String, System.String> PrivateEndpoint_ManagedVpcResource_Tag { get; set; }
            public System.String PrivateEndpoint_ManagedVpcResource_VpcIdentifier { get; set; }
            public System.String PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier { get; set; }
            public System.String TargetConfiguration_Http_AgentcoreRuntime_Arn { get; set; }
            public System.String TargetConfiguration_Http_AgentcoreRuntime_Qualifier { get; set; }
            public System.String TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload { get; set; }
            public System.String TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId { get; set; }
            public System.String TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri { get; set; }
            public Dictionary<System.String, System.String> TargetConfiguration_Http_Connector_Parameter { get; set; }
            public System.String TargetConfiguration_Http_Connector_Source_ConnectorId { get; set; }
            public System.String TargetConfiguration_Http_Passthrough_Endpoint { get; set; }
            public Amazon.BedrockAgentCoreControl.PassthroughProtocolType TargetConfiguration_Http_Passthrough_ProtocolType { get; set; }
            public System.String TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload { get; set; }
            public System.String TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId { get; set; }
            public System.String TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri { get; set; }
            public Amazon.BedrockAgentCoreControl.StaticQueryParameterConflictResolution TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution { get; set; }
            public Dictionary<System.String, System.String> TargetConfiguration_Http_Passthrough_StaticQueryParameter { get; set; }
            public List<System.String> TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier { get; set; }
            public System.String TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier { get; set; }
            public System.Int32? TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout { get; set; }
            public System.String TargetConfiguration_Inference_Connector_Source_ConnectorId { get; set; }
            public System.String TargetConfiguration_Inference_Provider_Endpoint { get; set; }
            public System.String TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator { get; set; }
            public System.Boolean? TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.InferenceOperationConfiguration> TargetConfiguration_Inference_Provider_Operation { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolFilter> ApiGatewayToolConfiguration_ToolFilter { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.ApiGatewayToolOverride> ApiGatewayToolConfiguration_ToolOverride { get; set; }
            public System.String ApiGateway_RestApiId { get; set; }
            public System.String ApiGateway_Stage { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.ConnectorConfiguration> TargetConfiguration_Mcp_Connector_Configuration { get; set; }
            public List<System.String> TargetConfiguration_Mcp_Connector_Enabled { get; set; }
            public System.String TargetConfiguration_Mcp_Connector_Source_ConnectorId { get; set; }
            public System.String TargetConfiguration_Mcp_Connector_Source_Version { get; set; }
            public System.String Lambda_LambdaArn { get; set; }
            public Amazon.BedrockAgentCoreControl.PropagatedHeadersEncoding TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding { get; set; }
            public List<Amazon.BedrockAgentCoreControl.Model.ToolDefinition> ToolSchema_InlinePayload { get; set; }
            public System.String Lambda_ToolSchema_S3_BucketOwnerAccountId { get; set; }
            public System.String Lambda_ToolSchema_S3_Uri { get; set; }
            public System.String McpServer_Endpoint { get; set; }
            public Amazon.BedrockAgentCoreControl.ListingMode TargetConfiguration_Mcp_McpServer_ListingMode { get; set; }
            public System.String TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload { get; set; }
            public System.String TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId { get; set; }
            public System.String TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri { get; set; }
            public System.Int32? TargetConfiguration_Mcp_McpServer_ResourcePriority { get; set; }
            public System.String OpenApiSchema_InlinePayload { get; set; }
            public System.String OpenApiSchema_S3_BucketOwnerAccountId { get; set; }
            public System.String OpenApiSchema_S3_Uri { get; set; }
            public System.String SmithyModel_InlinePayload { get; set; }
            public System.String SmithyModel_S3_BucketOwnerAccountId { get; set; }
            public System.String SmithyModel_S3_Uri { get; set; }
            public System.String TargetId { get; set; }
            public System.Func<Amazon.BedrockAgentCoreControl.Model.UpdateGatewayTargetResponse, UpdateBACCGatewayTargetCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
