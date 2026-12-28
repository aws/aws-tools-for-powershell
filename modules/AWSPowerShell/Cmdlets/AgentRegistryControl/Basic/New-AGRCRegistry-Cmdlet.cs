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
using Amazon.AgentRegistryControl;
using Amazon.AgentRegistryControl.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.AGRC
{
    /// <summary>
    /// Creates a new registry, a catalog that organizes registry records and defines their
    /// discovery authorization and record approval behavior. Creation is asynchronous: the
    /// registry begins in the CREATING status and becomes usable once it reaches READY.
    /// </summary>
    [Cmdlet("New", "AGRCRegistry", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("System.String")]
    [AWSCmdlet("Calls the Agent Registry Control CreateRegistry API operation.", Operation = new[] {"CreateRegistry"}, SelectReturnType = typeof(Amazon.AgentRegistryControl.Model.CreateRegistryResponse))]
    [AWSCmdletOutput("System.String or Amazon.AgentRegistryControl.Model.CreateRegistryResponse",
        "This cmdlet returns a System.String object.",
        "The service call response (type Amazon.AgentRegistryControl.Model.CreateRegistryResponse) can be returned by specifying '-Select *'."
    )]
    public partial class NewAGRCRegistryCmdlet : AmazonAgentRegistryControlClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience
        /// <summary>
        /// <para>
        /// <para>The audience values accepted during JWT validation. A token is rejected if none of
        /// its audience claims match.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient
        /// <summary>
        /// <para>
        /// <para>The client identifiers accepted during JWT validation. A token is rejected if it was
        /// not issued to one of these clients.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClients")]
        public System.String[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope
        /// <summary>
        /// <para>
        /// <para>The scopes accepted during JWT validation. A token is rejected if it does not carry
        /// one of these scopes.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScopes")]
        public System.String[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerType
        /// <summary>
        /// <para>
        /// <para>The type of authorizer that controls how consumers access the registry's search and
        /// MCP invoke operations.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AgentRegistryControl.RegistryAuthorizerType")]
        public Amazon.AgentRegistryControl.RegistryAuthorizerType DiscoveryConfiguration_AuthorizerType { get; set; }
        #endregion
        
        #region Parameter ApprovalConfiguration_AutoApprovalRule
        /// <summary>
        /// <para>
        /// <para>The rules that determine which registry records are automatically approved on submission.
        /// When omitted or empty, submitted records require manual review.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ApprovalConfiguration_AutoApprovalRules")]
        public System.String[] ApprovalConfiguration_AutoApprovalRule { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim
        /// <summary>
        /// <para>
        /// <para>Additional custom claim validations applied to the inbound JWT.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaims")]
        public Amazon.AgentRegistryControl.Model.CustomClaimValidationType[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim { get; set; }
        #endregion
        
        #region Parameter CustomMetadataSchemaConfiguration_DefaultSchema
        /// <summary>
        /// <para>
        /// <para>A JSON Schema with the common attributes: fields that records of every record type
        /// can carry.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String CustomMetadataSchemaConfiguration_DefaultSchema { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>The description of the registry</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl
        /// <summary>
        /// <para>
        /// <para>The OpenID Connect discovery or OAuth 2.0 authorization server metadata URL used to
        /// retrieve the identity provider's metadata and signing keys.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl { get; set; }
        #endregion
        
        #region Parameter AutoDetectionConfiguration_Enabled
        /// <summary>
        /// <para>
        /// <para>Specifies whether auto-detection is requested for the registry. Setting this to <c>true</c>
        /// is necessary but not sufficient for auto-detection to become active; the preconditions
        /// of the configured scope must also be met.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Boolean? AutoDetectionConfiguration_Enabled { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType
        /// <summary>
        /// <para>
        /// <para>The IP address type used by the private endpoint, either IPV4 or IPV6.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AgentRegistryControl.EndpointIpAddressType")]
        public Amazon.AgentRegistryControl.EndpointIpAddressType DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType { get; set; }
        #endregion
        
        #region Parameter EncryptionConfiguration_KmsKeyArn
        /// <summary>
        /// <para>
        /// <para>The Amazon Resource Name (ARN) of the customer-managed Amazon Web Services KMS key
        /// used to encrypt the registry's content. The key must be a symmetric encryption key
        /// in the same Amazon Web Services account and Region as the registry.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String EncryptionConfiguration_KmsKeyArn { get; set; }
        #endregion
        
        #region Parameter Name
        /// <summary>
        /// <para>
        /// <para>The name of the registry</para>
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
        public System.String Name { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride
        /// <summary>
        /// <para>
        /// <para>Per-domain private endpoint overrides that route specific identity provider domains
        /// through distinct private endpoints.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverrides")]
        public Amazon.AgentRegistryControl.Model.PrivateEndpointOverride[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride { get; set; }
        #endregion
        
        #region Parameter CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride
        /// <summary>
        /// <para>
        /// <para>The fields for individual record types. Records of a record type can carry the common
        /// attributes defined in <c>defaultSchema</c> plus that record type's fields.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("CustomMetadataSchemaConfiguration_RecordTypeSchemaOverrides")]
        public Amazon.AgentRegistryControl.Model.RecordTypeSchemaOverride[] CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride { get; set; }
        #endregion
        
        #region Parameter RecordVisibilityConfiguration
        /// <summary>
        /// <para>
        /// <para>The registry's record visibility configuration, as a stringified JSON object. It controls
        /// which records each caller can discover. To use this field, you must also have the
        /// <c>agent-registry:PutRecordVisibilityConfiguration</c> permission on <c>registry/*</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String RecordVisibilityConfiguration { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the VPC Lattice resource configuration, specified as a resource
        /// configuration ID or ARN.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain
        /// <summary>
        /// <para>
        /// <para>The routing domain used to resolve traffic through the private endpoint.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain { get; set; }
        #endregion
        
        #region Parameter AutoDetectionConfiguration_Scope
        /// <summary>
        /// <para>
        /// <para>The registry detects resources from this source. Valid values are:</para><ul><li><para><c>ORGANIZATION</c> – Sources resources from the management account and all member
        /// accounts of an Amazon Web Services organization.</para></li><li><para><c>ACCOUNT</c> – Sources resources from only the Amazon Web Services account that
        /// owns the registry, and doesn't require an organization.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AgentRegistryControl.AutoDetectionScope")]
        public Amazon.AgentRegistryControl.AutoDetectionScope AutoDetectionConfiguration_Scope { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId
        /// <summary>
        /// <para>
        /// <para>The identifiers of the security groups associated with the private endpoint network
        /// interfaces.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupIds")]
        public System.String[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId
        /// <summary>
        /// <para>
        /// <para>The identifiers of the subnets in which the private endpoint network interfaces are
        /// placed.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetIds")]
        public System.String[] DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId { get; set; }
        #endregion
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag
        /// <summary>
        /// <para>
        /// <para>The tags applied to the service-managed VPC resource.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tags")]
        public System.Collections.Hashtable DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>Tags to associate with the registry</para><para />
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
        
        #region Parameter DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier
        /// <summary>
        /// <para>
        /// <para>The identifier of the VPC in which the private endpoint is provisioned.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier { get; set; }
        #endregion
        
        #region Parameter ClientToken
        /// <summary>
        /// <para>
        /// <para>A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. The Amazon Web Services SDKs and the Amazon Web Services
        /// CLI generate one for you. If you call the API directly, you must provide one. If you
        /// retry a request with the same client token and the same parameters, the service returns
        /// the original registry instead of creating a new one.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String ClientToken { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'RegistryArn'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AgentRegistryControl.Model.CreateRegistryResponse).
        /// Specifying the name of a property of type Amazon.AgentRegistryControl.Model.CreateRegistryResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "RegistryArn";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.Name), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "New-AGRCRegistry (CreateRegistry)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.AgentRegistryControl.Model.CreateRegistryResponse, NewAGRCRegistryCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.ApprovalConfiguration_AutoApprovalRule != null)
            {
                context.ApprovalConfiguration_AutoApprovalRule = new List<System.String>(this.ApprovalConfiguration_AutoApprovalRule);
            }
            context.AutoDetectionConfiguration_Enabled = this.AutoDetectionConfiguration_Enabled;
            context.AutoDetectionConfiguration_Scope = this.AutoDetectionConfiguration_Scope;
            context.ClientToken = this.ClientToken;
            context.CustomMetadataSchemaConfiguration_DefaultSchema = this.CustomMetadataSchemaConfiguration_DefaultSchema;
            if (this.CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride != null)
            {
                context.CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride = new List<Amazon.AgentRegistryControl.Model.RecordTypeSchemaOverride>(this.CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride);
            }
            context.Description = this.Description;
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience = new List<System.String>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience);
            }
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient = new List<System.String>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient);
            }
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope = new List<System.String>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope);
            }
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim = new List<Amazon.AgentRegistryControl.Model.CustomClaimValidationType>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim);
            }
            context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl = this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl;
            context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
            context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain = this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain;
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId = new List<System.String>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId);
            }
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId = new List<System.String>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId);
            }
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag.Keys)
                {
                    context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag.Add((String)hashKey, (System.String)(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag[hashKey]));
                }
            }
            context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier = this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
            context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
            if (this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride != null)
            {
                context.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride = new List<Amazon.AgentRegistryControl.Model.PrivateEndpointOverride>(this.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride);
            }
            context.DiscoveryConfiguration_AuthorizerType = this.DiscoveryConfiguration_AuthorizerType;
            context.EncryptionConfiguration_KmsKeyArn = this.EncryptionConfiguration_KmsKeyArn;
            context.Name = this.Name;
            #if MODULAR
            if (this.Name == null && ParameterWasBound(nameof(this.Name)))
            {
                WriteWarning("You are passing $null as a value for parameter Name which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.RecordVisibilityConfiguration = this.RecordVisibilityConfiguration;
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
            var request = new Amazon.AgentRegistryControl.Model.CreateRegistryRequest();
            
            
             // populate ApprovalConfiguration
            var requestApprovalConfigurationIsNull = true;
            request.ApprovalConfiguration = new Amazon.AgentRegistryControl.Model.ApprovalConfiguration();
            List<System.String> requestApprovalConfiguration_approvalConfiguration_AutoApprovalRule = null;
            if (cmdletContext.ApprovalConfiguration_AutoApprovalRule != null)
            {
                requestApprovalConfiguration_approvalConfiguration_AutoApprovalRule = cmdletContext.ApprovalConfiguration_AutoApprovalRule;
            }
            if (requestApprovalConfiguration_approvalConfiguration_AutoApprovalRule != null)
            {
                request.ApprovalConfiguration.AutoApprovalRules = requestApprovalConfiguration_approvalConfiguration_AutoApprovalRule;
                requestApprovalConfigurationIsNull = false;
            }
             // determine if request.ApprovalConfiguration should be set to null
            if (requestApprovalConfigurationIsNull)
            {
                request.ApprovalConfiguration = null;
            }
            
             // populate AutoDetectionConfiguration
            var requestAutoDetectionConfigurationIsNull = true;
            request.AutoDetectionConfiguration = new Amazon.AgentRegistryControl.Model.AutoDetectionConfiguration();
            System.Boolean? requestAutoDetectionConfiguration_autoDetectionConfiguration_Enabled = null;
            if (cmdletContext.AutoDetectionConfiguration_Enabled != null)
            {
                requestAutoDetectionConfiguration_autoDetectionConfiguration_Enabled = cmdletContext.AutoDetectionConfiguration_Enabled.Value;
            }
            if (requestAutoDetectionConfiguration_autoDetectionConfiguration_Enabled != null)
            {
                request.AutoDetectionConfiguration.Enabled = requestAutoDetectionConfiguration_autoDetectionConfiguration_Enabled.Value;
                requestAutoDetectionConfigurationIsNull = false;
            }
            Amazon.AgentRegistryControl.AutoDetectionScope requestAutoDetectionConfiguration_autoDetectionConfiguration_Scope = null;
            if (cmdletContext.AutoDetectionConfiguration_Scope != null)
            {
                requestAutoDetectionConfiguration_autoDetectionConfiguration_Scope = cmdletContext.AutoDetectionConfiguration_Scope;
            }
            if (requestAutoDetectionConfiguration_autoDetectionConfiguration_Scope != null)
            {
                request.AutoDetectionConfiguration.Scope = requestAutoDetectionConfiguration_autoDetectionConfiguration_Scope;
                requestAutoDetectionConfigurationIsNull = false;
            }
             // determine if request.AutoDetectionConfiguration should be set to null
            if (requestAutoDetectionConfigurationIsNull)
            {
                request.AutoDetectionConfiguration = null;
            }
            if (cmdletContext.ClientToken != null)
            {
                request.ClientToken = cmdletContext.ClientToken;
            }
            
             // populate CustomMetadataSchemaConfiguration
            var requestCustomMetadataSchemaConfigurationIsNull = true;
            request.CustomMetadataSchemaConfiguration = new Amazon.AgentRegistryControl.Model.CustomMetadataSchemaConfiguration();
            System.String requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_DefaultSchema = null;
            if (cmdletContext.CustomMetadataSchemaConfiguration_DefaultSchema != null)
            {
                requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_DefaultSchema = cmdletContext.CustomMetadataSchemaConfiguration_DefaultSchema;
            }
            if (requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_DefaultSchema != null)
            {
                request.CustomMetadataSchemaConfiguration.DefaultSchema = requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_DefaultSchema;
                requestCustomMetadataSchemaConfigurationIsNull = false;
            }
            List<Amazon.AgentRegistryControl.Model.RecordTypeSchemaOverride> requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_RecordTypeSchemaOverride = null;
            if (cmdletContext.CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride != null)
            {
                requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_RecordTypeSchemaOverride = cmdletContext.CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride;
            }
            if (requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_RecordTypeSchemaOverride != null)
            {
                request.CustomMetadataSchemaConfiguration.RecordTypeSchemaOverrides = requestCustomMetadataSchemaConfiguration_customMetadataSchemaConfiguration_RecordTypeSchemaOverride;
                requestCustomMetadataSchemaConfigurationIsNull = false;
            }
             // determine if request.CustomMetadataSchemaConfiguration should be set to null
            if (requestCustomMetadataSchemaConfigurationIsNull)
            {
                request.CustomMetadataSchemaConfiguration = null;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            
             // populate DiscoveryConfiguration
            var requestDiscoveryConfigurationIsNull = true;
            request.DiscoveryConfiguration = new Amazon.AgentRegistryControl.Model.DiscoveryConfiguration();
            Amazon.AgentRegistryControl.RegistryAuthorizerType requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerType = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerType != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerType = cmdletContext.DiscoveryConfiguration_AuthorizerType;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerType != null)
            {
                request.DiscoveryConfiguration.AuthorizerType = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerType;
                requestDiscoveryConfigurationIsNull = false;
            }
            Amazon.AgentRegistryControl.Model.AuthorizerConfiguration requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration = null;
            
             // populate AuthorizerConfiguration
            var requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfigurationIsNull = true;
            requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration = new Amazon.AgentRegistryControl.Model.AuthorizerConfiguration();
            Amazon.AgentRegistryControl.Model.CustomJWTAuthorizerConfiguration requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer = null;
            
             // populate CustomJWTAuthorizer
            var requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = true;
            requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer = new Amazon.AgentRegistryControl.Model.CustomJWTAuthorizerConfiguration();
            List<System.String> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.AllowedAudience = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<System.String> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.AllowedClients = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<System.String> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.AllowedScopes = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<Amazon.AgentRegistryControl.Model.CustomClaimValidationType> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.CustomClaims = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            System.String requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.DiscoveryUrl = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            List<Amazon.AgentRegistryControl.Model.PrivateEndpointOverride> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.PrivateEndpointOverrides = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
            Amazon.AgentRegistryControl.Model.PrivateEndpoint requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint = null;
            
             // populate PrivateEndpoint
            var requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull = true;
            requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint = new Amazon.AgentRegistryControl.Model.PrivateEndpoint();
            Amazon.AgentRegistryControl.Model.SelfManagedLatticeResource requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource = null;
            
             // populate SelfManagedLatticeResource
            var requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResourceIsNull = true;
            requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource = new Amazon.AgentRegistryControl.Model.SelfManagedLatticeResource();
            System.String requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource.ResourceConfigurationIdentifier = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResourceIsNull = false;
            }
             // determine if requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource should be set to null
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResourceIsNull)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource = null;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint.SelfManagedLatticeResource = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull = false;
            }
            Amazon.AgentRegistryControl.Model.ManagedVpcResource requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource = null;
            
             // populate ManagedVpcResource
            var requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = true;
            requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource = new Amazon.AgentRegistryControl.Model.ManagedVpcResource();
            Amazon.AgentRegistryControl.EndpointIpAddressType requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.EndpointIpAddressType = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            System.String requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.RoutingDomain = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            List<System.String> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.SecurityGroupIds = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            List<System.String> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.SubnetIds = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            Dictionary<System.String, System.String> requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.Tags = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
            System.String requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier = null;
            if (cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier = cmdletContext.DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource.VpcIdentifier = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull = false;
            }
             // determine if requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource should be set to null
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResourceIsNull)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource = null;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint.ManagedVpcResource = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull = false;
            }
             // determine if requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint should be set to null
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointIsNull)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint = null;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer.PrivateEndpoint = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull = false;
            }
             // determine if requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer should be set to null
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizerIsNull)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer = null;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer != null)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration.CustomJWTAuthorizer = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration_discoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer;
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfigurationIsNull = false;
            }
             // determine if requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration should be set to null
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfigurationIsNull)
            {
                requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration = null;
            }
            if (requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration != null)
            {
                request.DiscoveryConfiguration.AuthorizerConfiguration = requestDiscoveryConfiguration_discoveryConfiguration_AuthorizerConfiguration;
                requestDiscoveryConfigurationIsNull = false;
            }
             // determine if request.DiscoveryConfiguration should be set to null
            if (requestDiscoveryConfigurationIsNull)
            {
                request.DiscoveryConfiguration = null;
            }
            
             // populate EncryptionConfiguration
            var requestEncryptionConfigurationIsNull = true;
            request.EncryptionConfiguration = new Amazon.AgentRegistryControl.Model.EncryptionConfiguration();
            System.String requestEncryptionConfiguration_encryptionConfiguration_KmsKeyArn = null;
            if (cmdletContext.EncryptionConfiguration_KmsKeyArn != null)
            {
                requestEncryptionConfiguration_encryptionConfiguration_KmsKeyArn = cmdletContext.EncryptionConfiguration_KmsKeyArn;
            }
            if (requestEncryptionConfiguration_encryptionConfiguration_KmsKeyArn != null)
            {
                request.EncryptionConfiguration.KmsKeyArn = requestEncryptionConfiguration_encryptionConfiguration_KmsKeyArn;
                requestEncryptionConfigurationIsNull = false;
            }
             // determine if request.EncryptionConfiguration should be set to null
            if (requestEncryptionConfigurationIsNull)
            {
                request.EncryptionConfiguration = null;
            }
            if (cmdletContext.Name != null)
            {
                request.Name = cmdletContext.Name;
            }
            if (cmdletContext.RecordVisibilityConfiguration != null)
            {
                request.RecordVisibilityConfiguration = cmdletContext.RecordVisibilityConfiguration;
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
        
        private Amazon.AgentRegistryControl.Model.CreateRegistryResponse CallAWSServiceOperation(IAmazonAgentRegistryControl client, Amazon.AgentRegistryControl.Model.CreateRegistryRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Agent Registry Control", "CreateRegistry");
            try
            {
                return client.CreateRegistryAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> ApprovalConfiguration_AutoApprovalRule { get; set; }
            public System.Boolean? AutoDetectionConfiguration_Enabled { get; set; }
            public Amazon.AgentRegistryControl.AutoDetectionScope AutoDetectionConfiguration_Scope { get; set; }
            public System.String ClientToken { get; set; }
            public System.String CustomMetadataSchemaConfiguration_DefaultSchema { get; set; }
            public List<Amazon.AgentRegistryControl.Model.RecordTypeSchemaOverride> CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride { get; set; }
            public System.String Description { get; set; }
            public List<System.String> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedAudience { get; set; }
            public List<System.String> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedClient { get; set; }
            public List<System.String> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_AllowedScope { get; set; }
            public List<Amazon.AgentRegistryControl.Model.CustomClaimValidationType> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_CustomClaim { get; set; }
            public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_DiscoveryUrl { get; set; }
            public Amazon.AgentRegistryControl.EndpointIpAddressType DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType { get; set; }
            public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain { get; set; }
            public List<System.String> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId { get; set; }
            public List<System.String> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId { get; set; }
            public Dictionary<System.String, System.String> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag { get; set; }
            public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier { get; set; }
            public System.String DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier { get; set; }
            public List<Amazon.AgentRegistryControl.Model.PrivateEndpointOverride> DiscoveryConfiguration_AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride { get; set; }
            public Amazon.AgentRegistryControl.RegistryAuthorizerType DiscoveryConfiguration_AuthorizerType { get; set; }
            public System.String EncryptionConfiguration_KmsKeyArn { get; set; }
            public System.String Name { get; set; }
            public System.String RecordVisibilityConfiguration { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.Func<Amazon.AgentRegistryControl.Model.CreateRegistryResponse, NewAGRCRegistryCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.RegistryArn;
        }
        
    }
}
