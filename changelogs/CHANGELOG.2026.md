### 5.0.368 (2026-12-30 20:06Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.33.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCEvaluator: added parameters EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode, EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode and EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode.
    * Modified cmdlet Update-BACCEvaluator: added parameters EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode, EvaluatorConfig_LlmAsAJudge_ModelConfig_BedrockEvaluatorModelConfig_PromptCachingConfig_Mode and EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_PromptCachingConfig_Mode.
  * Amazon Connect Service
    * Added cmdlet Search-CONNTaskTemplate leveraging the SearchTaskTemplates service API.
    * Modified cmdlet New-CONNTaskTemplate: added parameter Tag.
  * Amazon EMR Containers
    * Modified cmdlet New-EMRCJobTemplate: added parameters JobTemplateData_ConfigurationOverrides_MonitoringConfiguration_ManagedLogs_AllowAWSToRetainLog, JobTemplateData_ConfigurationOverrides_MonitoringConfiguration_ManagedLogs_EncryptionKeyArn and JobTemplateData_ConfigurationOverrides_MonitoringConfiguration_S3MonitoringConfiguration_EncryptionKeyArn.
  * Amazon SageMaker Service
    * Modified cmdlet Get-SMHubContent: added parameter IncludedData.
    * Modified cmdlet New-SMHub: added parameter SecurityConfig_KmsKeyId.

### 5.0.367 (2026-12-29 19:52Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.32.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Aurora DSQL
    * Modified cmdlet Update-DSQLCluster: added parameter Version.
  * Amazon Bedrock AgentCore
    * Modified cmdlet Complete-BACResourceTokenAuth: added parameter CompletionCode.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding.
    * Modified cmdlet Update-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_Lambda_PropagatedHeadersEncoding.
  * Amazon Connect Service
    * Modified cmdlet Get-CONNMetricDataV2: added parameter SnapshotTime.
    * Modified cmdlet New-CONNMetric: added parameters PrimaryEventSource and RelatedEventSource.
    * Modified cmdlet Search-CONNMetric: added parameters SearchCriteria_DateTimeCondition_ComparisonType, SearchCriteria_DateTimeCondition_FieldName, SearchCriteria_DateTimeCondition_MaxValue and SearchCriteria_DateTimeCondition_MinValue.
    * Modified cmdlet Update-CONNMetricContent: added parameters PrimaryEventSource and RelatedEventSource.
  * Amazon Neptune Graph
    * Modified cmdlet Update-NEPTGGraph: added parameter ReplicaCount.
  * AWS Elemental MediaPackage v2
    * Modified cmdlet New-MPV2OriginEndpoint: added parameter Segment_TsId3Configuration_SampleAesAudioSetupInformationTag.
    * Modified cmdlet Update-MPV2OriginEndpoint: added parameter Segment_TsId3Configuration_SampleAesAudioSetupInformationTag.

### 5.0.366 (2026-12-28 19:54Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.31.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Modified cmdlet Update-CONNContact: added parameter AgentContactHandlingConfig_AfterContactWorkHandling.
  * Amazon WorkSpaces
    * Added cmdlet Edit-WKSWorkspaceIamProperty leveraging the ModifyWorkspaceIamProperties service API.
  * Kiro Admin. Added cmdlets to support the service. Cmdlets for the service have the noun prefix KIROA and can be listed using the command 'Get-AWSCmdletName -Service KIROA'.

### 5.0.365 (2026-12-23 19:49Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.30.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Cognito Identity Provider
    * Added cmdlet Add-CGIPManagedLoginBranding leveraging the AssociateManagedLoginBranding service API.
    * Added cmdlet Add-CGIPTerm leveraging the AssociateTerms service API.
    * Added cmdlet Get-CGIPManagedLoginBrandingAssociationList leveraging the ListManagedLoginBrandingAssociations service API.
    * Added cmdlet Get-CGIPManagedLoginBrandingList leveraging the ListManagedLoginBrandings service API.
    * Added cmdlet Get-CGIPTermsAssociationList leveraging the ListTermsAssociations service API.
    * Added cmdlet Unregister-CGIPManagedLoginBranding leveraging the DisassociateManagedLoginBranding service API.
    * Added cmdlet Unregister-CGIPTerm leveraging the DisassociateTerms service API.
    * Modified cmdlet New-CGIPManagedLoginBranding: added parameter ManagedLoginBrandingName.
    * Modified cmdlet Reset-CGIPUserPasswordAdmin: added parameter MessageAction.
    * Modified cmdlet Update-CGIPManagedLoginBranding: added parameter ManagedLoginBrandingName.
  * AmazonConnectCampaignServiceV2
    * Modified cmdlet New-CCS2Campaign: added parameters ChannelSubtypeConfig_Task_Capacity, ChannelSubtypeConfig_Task_ConnectQueueId, ChannelSubtypeConfig_Task_DefaultOutboundConfig_ContactFlowId, ChannelSubtypeConfig_Task_DefaultOutboundConfig_TaskTemplateId and ChannelSubtypeConfig_Task_OutboundMode_Agentless.
    * Modified cmdlet Update-CCS2CampaignChannelSubtypeConfig: added parameters ChannelSubtypeConfig_Task_Capacity, ChannelSubtypeConfig_Task_ConnectQueueId, ChannelSubtypeConfig_Task_DefaultOutboundConfig_ContactFlowId, ChannelSubtypeConfig_Task_DefaultOutboundConfig_TaskTemplateId and ChannelSubtypeConfig_Task_OutboundMode_Agentless.
  * AWS MediaTailor
    * Modified cmdlet Write-EMTFunction: added parameters DashNodeProcessorConfiguration_NodeFilter, DashNodeProcessorConfiguration_Output, DashNodeProcessorConfiguration_RunCondition and DashNodeProcessorConfiguration_Runtime.

### 5.0.364 (2026-12-22 19:49Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.29.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Aurora DSQL
    * Modified cmdlet New-DSQLCluster: added parameters EarlyAccess, Ephemeral and Version.
  * Amazon Connect Service
    * Added cmdlet Get-CONNAnalyticsDashboardDetail leveraging the DescribeAnalyticsDashboard service API.
    * Added cmdlet Get-CONNAnalyticsDashboardList leveraging the ListAnalyticsDashboards service API.
    * Added cmdlet Get-CONNAnalyticsWidgetDetail leveraging the DescribeAnalyticsWidget service API.
    * Added cmdlet Get-CONNAnalyticsWidgetList leveraging the ListAnalyticsWidgets service API.
    * Added cmdlet New-CONNAnalyticsDashboard leveraging the CreateAnalyticsDashboard service API.
    * Added cmdlet New-CONNAnalyticsWidget leveraging the CreateAnalyticsWidget service API.
    * Added cmdlet Remove-CONNAnalyticsDashboard leveraging the DeleteAnalyticsDashboard service API.
    * Added cmdlet Remove-CONNAnalyticsWidget leveraging the DeleteAnalyticsWidget service API.
    * Added cmdlet Search-CONNAnalyticsDashboard leveraging the SearchAnalyticsDashboards service API.
    * Added cmdlet Search-CONNAnalyticsWidget leveraging the SearchAnalyticsWidgets service API.
    * Added cmdlet Update-CONNAnalyticsDashboardContent leveraging the UpdateAnalyticsDashboardContent service API.
    * Added cmdlet Update-CONNAnalyticsDashboardMetadata leveraging the UpdateAnalyticsDashboardMetadata service API.
    * Added cmdlet Update-CONNAnalyticsWidgetContent leveraging the UpdateAnalyticsWidgetContent service API.
    * Added cmdlet Update-CONNAnalyticsWidgetMetadata leveraging the UpdateAnalyticsWidgetMetadata service API.
  * AWS Account
    * Added cmdlet Get-ACCTMpaConfiguration leveraging the GetMpaConfiguration service API.
    * Added cmdlet Remove-ACCTMpaConfiguration leveraging the DeleteMpaConfiguration service API.
    * Added cmdlet Write-ACCTMpaConfiguration leveraging the PutMpaConfiguration service API.
    * Modified cmdlet Approve-ACCTPrimaryEmailUpdate: added parameter RequesterComment.

### 5.0.363 (2026-12-21 23:34Z)
  * Fixed the S3 drive (Mount-S3PSDrive) so that wildcard and pipeline operations such as Get-ChildItem, Get-Content, Set-Content and Remove-Item always act on the objects that were listed. Previously, an object whose key contained an empty, '.' or '..' path segment (for example 'logs/../data.txt' or 'logs//data.txt'), or a key that started with 'AWS.S3::', could make these operations read, write or delete a different object, prefix or bucket. Drive listings now skip such objects and show a warning. Use Get-S3Object to list them and Remove-S3Object -KeyCollection to delete them. Keys that only contain dots in a name, such as 'notes.txt', '.config' or 'v1..v2', are not affected.

### 5.0.362 (2026-12-21 19:49Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.28.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon WorkSpaces
    * Modified cmdlet Restore-WKSWorkspace: added parameter SelectedSnapshotTimestamp.
  * AWS Continuum
    * Modified cmdlet New-CONTIntegration: added parameter ProviderConfiguration_Github_AccessToken.
  * AWS SecurityHub
    * Added cmdlet Get-SHUBProviderDeployment leveraging the GetProviderDeployment service API.
    * Added cmdlet Get-SHUBProviderDeploymentList leveraging the ListProviderDeployments service API.
    * Added cmdlet Get-SHUBProviderTenant leveraging the GetProviderTenant service API.
    * Added cmdlet Get-SHUBProviderTenantList leveraging the ListProviderTenants service API.
    * Added cmdlet New-SHUBProviderDeployment leveraging the CreateProviderDeployment service API.
    * Added cmdlet New-SHUBProviderTenant leveraging the CreateProviderTenant service API.
    * Added cmdlet Remove-SHUBProviderDeployment leveraging the DeleteProviderDeployment service API.
    * Added cmdlet Remove-SHUBProviderTenant leveraging the DeleteProviderTenant service API.
    * Added cmdlet Start-SHUBProviderDeployment leveraging the StartProviderDeployment service API.
    * Added cmdlet Update-SHUBProviderDeployment leveraging the UpdateProviderDeployment service API.
    * Added cmdlet Update-SHUBProviderTenant leveraging the UpdateProviderTenant service API.
    * Added cmdlet Write-SHUBProviderParameter leveraging the PutProviderParameters service API.

### 5.0.361 (2026-12-18 20:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.27.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMAIRecommendationJob: added parameters ComputeSpec_ClusterConfig_ClusterArn, ComputeSpec_ClusterConfig_ComputeAllowance_NodeLimit, ComputeSpec_ClusterConfig_Namespace, ComputeSpec_ClusterConfig_PriorityClassName and ComputeSpec_ClusterConfig_QueueName.
  * AWS IAM CODA
    * [Breaking Change] Modified cmdlet Deny-CODADelegation: removed parameter StatusReason.
    * [Breaking Change] Modified cmdlet Deny-CODADelegationRenewal: removed parameter StatusReason.
    * [Breaking Change] Modified cmdlet New-CODADelegation: removed parameter Message.
    * [Breaking Change] Modified cmdlet New-CODADelegationRenewal: removed parameter Message.
    * [Breaking Change] Modified cmdlet Revoke-CODADelegation: removed parameter StatusReason.

### 5.0.360 (2026-12-17 20:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.26.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Aurora DSQL
    * Modified cmdlet New-DSQLCluster: added parameter MultiRegionProperties_MultiRegionEnabled.
    * Modified cmdlet Update-DSQLCluster: added parameter MultiRegionProperties_MultiRegionEnabled.
  * Amazon Connect Cases
    * Modified cmdlet Get-CCASCase: added parameter IdentifierType.
    * Modified cmdlet Get-CCASLayout: added parameter IdentifierType.
    * Modified cmdlet Get-CCASTemplate: added parameter IdentifierType.
    * Modified cmdlet New-CCASCase: added parameters CustomerId, Status, TemplateName and Title.
    * Modified cmdlet New-CCASRelatedItem: added parameters Content_Sla_SlaInputConfiguration_FieldName and IdentifierType.
    * Modified cmdlet New-CCASRelatedItemBatch: added parameter Content_Sla_SlaInputConfiguration_FieldName.
    * Modified cmdlet New-CCASTemplate: added parameter LayoutConfiguration_DefaultLayoutName.
    * Modified cmdlet Remove-CCASCase: added parameter IdentifierType.
    * Modified cmdlet Remove-CCASCaseRule: added parameter IdentifierType.
    * Modified cmdlet Remove-CCASField: added parameter IdentifierType.
    * Modified cmdlet Remove-CCASLayout: added parameter IdentifierType.
    * Modified cmdlet Remove-CCASRelatedItem: added parameter IdentifierType.
    * Modified cmdlet Remove-CCASTemplate: added parameter IdentifierType.
    * Modified cmdlet Search-CCASRelatedItem: added parameter IdentifierType.
    * Modified cmdlet Update-CCASCase: added parameters CustomerId, IdentifierType, Status and Title.
    * Modified cmdlet Update-CCASCaseRule: added parameter IdentifierType.
    * Modified cmdlet Update-CCASField: added parameter IdentifierType.
    * Modified cmdlet Update-CCASLayout: added parameter IdentifierType.
    * Modified cmdlet Update-CCASRelatedItem: added parameter IdentifierType.
    * Modified cmdlet Update-CCASTemplate: added parameters IdentifierType and LayoutConfiguration_DefaultLayoutName.
  * AWS CodeDeploy
    * Modified cmdlet New-CDDeployment: added parameter Priority.
    * Modified cmdlet New-CDDeploymentGroup: added parameter DeploymentQueue_Status.
    * Modified cmdlet Update-CDDeploymentGroup: added parameter DeploymentQueue_Status.
  * IAM Toolbox
    * Added cmdlet Test-IAMTBRequestAuthorizationPolicy leveraging the TestRequestAuthorizationPolicies service API.

### 5.0.359 (2026-12-16 20:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.25.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameter Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_TokenRefreshConfig_RefreshBeforeExpirySecond.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameter Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_TokenRefreshConfig_RefreshBeforeExpirySecond.
  * Amazon CloudWatch Logs
    * Modified cmdlet Write-CWLSubscriptionFilter: added parameters OtlpDestination_Authentication_ApiKey_HeaderName, OtlpDestination_Authentication_ApiKey_SecretArn, OtlpDestination_Authentication_BearerToken_SecretArn, OtlpDestination_Authentication_HttpBasic_SecretArn, OtlpDestination_Authentication_HttpBasic_Username, OtlpDestination_Endpoint, OtlpDestination_Header, OtlpDestination_LogsEndpoint, OtlpDestination_MaxPayloadSizeInByte and OtlpDestination_TracesEndpoint.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameters ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_Iops, ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_ThroughputMiBp and ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_VolumeType.
    * Modified cmdlet Update-ECSCapacityProvider: added parameters ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_Iops, ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_ThroughputMiBp and ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_VolumeType.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2SecurityGroupAttribute leveraging the ModifySecurityGroupAttribute service API.
    * Added cmdlet Reset-EC2SecurityGroupAttribute leveraging the ResetSecurityGroupAttribute service API.
    * Modified cmdlet New-EC2SecurityGroup: added parameter MaxRule.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMAIRecommendationJob: added parameter ComputeSpec_ResourceLimits_AcceleratorLimit.
  * Amazon Simple Email Service
    * Added cmdlet Get-SES2Health leveraging the GetHealth service API.
    * Added cmdlet Get-SES2Recommendation leveraging the GetRecommendation service API.
    * Added cmdlet Get-SES2RecommendationEventList leveraging the ListRecommendationEvents service API.
    * Added cmdlet New-SES2DnsSetupUrl leveraging the CreateDnsSetupUrl service API.
    * Added cmdlet Update-SES2Recommendation leveraging the UpdateRecommendation service API.
    * Modified cmdlet Get-SES2ContactCollection: added parameters AttributesToGet, Filter_AttributeFilter_FilterGroup and Filter_AttributeFilter_LogicalOperator.
    * Modified cmdlet New-SES2ConfigurationSet: added parameters ContactListOptions_ListManagementOptions_ContactListName, ContactListOptions_ListManagementOptions_TopicName and ContactListOptions_NoContactListOption.
    * Modified cmdlet New-SES2Contact: added parameter DefaultSubscriptionStatus.
    * Modified cmdlet New-SES2ContactList: added parameter AttributesSchema.
    * Modified cmdlet New-SES2ImportJob: added parameters ImportDestination_ContactListDestination_EmailAddressValidation_ConfidenceVerdictThreshold and ImportDestination_ContactListDestination_EmailAddressValidation_Status.
    * Modified cmdlet Update-SES2ConfigurationSet: added parameters ContactListOptions_ListManagementOptions_ContactListName, ContactListOptions_ListManagementOptions_TopicName and ContactListOptions_NoContactListOption.
    * Modified cmdlet Update-SES2Contact: added parameter DefaultSubscriptionStatus.
    * Modified cmdlet Update-SES2ContactList: added parameter AttributesSchema.
    * Modified cmdlet Write-SES2AccountVdmAttribute: added parameter VdmAttributes_GuardianAttributes_ActionMode.
  * AWS Lambda
    * Added cmdlet Get-LMDurableExecutionJob leveraging the GetDurableExecutionJob service API.
    * Added cmdlet Get-LMDurableExecutionJobList leveraging the ListDurableExecutionJobs service API.
    * Added cmdlet Stop-LMDurableExecutionJob leveraging the CancelDurableExecutionJob service API.
    * Added cmdlet Stop-LMDurableExecutionsByFunction leveraging the StopDurableExecutionsByFunction service API.
  * Payment Cryptography Data Plane
    * Modified cmdlet Test-PAYCDPinData: added parameters VerificationAttributes_StoredPinBlock_EncryptedPinBlock and VerificationAttributes_StoredPinBlock_PinBlockFormat.

### 5.0.358 (2026-12-15 20:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.24.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Modified cmdlet New-APSStack: added parameter NetworkOptimizerConfiguration_Status.
    * Modified cmdlet Update-APSStack: added parameter NetworkOptimizerConfiguration_Status.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCGateway: added parameter ProtocolConfiguration_Mcp_ListingFailureMode.
    * Modified cmdlet Update-BACCGateway: added parameter ProtocolConfiguration_Mcp_ListingFailureMode.
  * Amazon Connect Service
    * Modified cmdlet Update-CONNTrafficDistribution: added parameter ChannelsConfig_Distribution.
  * Amazon Relational Database Service
    * Modified cmdlet Restore-RDSDBInstanceFromDBSnapshot: added parameter KmsKeyId.
    * Modified cmdlet Restore-RDSDBInstanceToPointInTime: added parameter KmsKeyId.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMPartnerApp: added parameter ApplicationConfig_EventBridgeConfiguration_EventBusName.
    * Modified cmdlet Update-SMPartnerApp: added parameter ApplicationConfig_EventBridgeConfiguration_EventBusName.
  * AWS DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters NotificationPolicy_Delivery, NotificationPolicy_Filter_ExcludedTriageOutcome, NotificationPolicy_Filter_Priority and NotificationPolicy_Filter_SourceAssociationId.
    * Modified cmdlet Update-DOPSAssociation: added parameters NotificationPolicy_Delivery, NotificationPolicy_Filter_ExcludedTriageOutcome, NotificationPolicy_Filter_Priority and NotificationPolicy_Filter_SourceAssociationId.
  * AWS IAM CODA. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CODA and can be listed using the command 'Get-AWSCmdletName -Service CODA'.
  * AWS IAM CODA Access. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CODAAC and can be listed using the command 'Get-AWSCmdletName -Service CODAAC'.
  * AWS Marketplace Catalog Service
    * Modified cmdlet Get-MCATEntityList: added parameters EntityTypeFilters_PrincipalOfferFilters_AcceptanceStrategy_ValueList, EntityTypeFilters_PrincipalOfferFilters_AvailabilityEndDate_DateRange_AfterValue, EntityTypeFilters_PrincipalOfferFilters_AvailabilityEndDate_DateRange_BeforeValue, EntityTypeFilters_PrincipalOfferFilters_BuyerAccounts_WildCardValue, EntityTypeFilters_PrincipalOfferFilters_EntityId_ValueList, EntityTypeFilters_PrincipalOfferFilters_LastModifiedDate_DateRange_AfterValue, EntityTypeFilters_PrincipalOfferFilters_LastModifiedDate_DateRange_BeforeValue, EntityTypeFilters_PrincipalOfferFilters_Name_ValueList, EntityTypeFilters_PrincipalOfferFilters_Name_WildCardValue, EntityTypeFilters_PrincipalOfferFilters_ReleaseDate_DateRange_AfterValue, EntityTypeFilters_PrincipalOfferFilters_ReleaseDate_DateRange_BeforeValue, EntityTypeFilters_PrincipalOfferFilters_State_ValueList, EntityTypeFilters_PrincipalOfferFilters_TargetAgreementId_ValueList, EntityTypeFilters_PrincipalOfferFilters_TargetAgreementIntent_ValueList, EntityTypeSort_PrincipalOfferSort_SortBy and EntityTypeSort_PrincipalOfferSort_SortOrder.
  * AWS Marketplace Discovery
    * Added cmdlet Get-MKTDOfferBatch leveraging the BatchGetOffer service API.
    * Added cmdlet Get-MKTDPrincipalOffer leveraging the GetPrincipalOffer service API.
    * Added cmdlet Get-MKTDPrincipalOfferTerm leveraging the GetPrincipalOfferTerms service API.
    * Added cmdlet Get-MKTDProductBatch leveraging the BatchGetProduct service API.
  * AWS SecurityHub
    * Added cmdlet Update-SHUBSecurityHubV2 leveraging the UpdateSecurityHubV2 service API.
    * Modified cmdlet Enable-SHUBSecurityHubV2: added parameter SecurityHubPlan.

### 5.0.357 (2026-12-14 20:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.23.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Route 53
    * [Breaking Change] Modified cmdlet Get-R53HostedZonesByVPC: the type of parameter MaxItem changed from System.String to System.Int32; added parameter NoAutoIteration.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMTrainingJob: added parameters DetailedObservabilityConfig_DcgmMetrics_MetricLevel, DetailedObservabilityConfig_HostMetrics_MetricLevel, DetailedObservabilityConfig_NcclMetrics_MetricLevel and DetailedObservabilityConfig_NetworkMetrics_MetricLevel.
  * Amazon VPC Lattice
    * Modified cmdlet New-VPCLService: added parameter MaxRequestDurationSecond.
    * Modified cmdlet Update-VPCLService: added parameter MaxRequestDurationSecond.
  * AWS Continuum
    * Added cmdlet Confirm-CONTTargetDomain leveraging the VerifyTargetDomain service API.
    * Added cmdlet Get-CONTPentestActorMessageList leveraging the ListPentestActorMessages service API.
    * Added cmdlet Get-CONTPentestBatch leveraging the BatchGetPentests service API.
    * Added cmdlet Get-CONTPentestDiscoveredEndpointList leveraging the ListPentestDiscoveredEndpoints service API.
    * Added cmdlet Get-CONTPentestFindingBatch leveraging the BatchGetPentestFindings service API.
    * Added cmdlet Get-CONTPentestFindingList leveraging the ListPentestFindings service API.
    * Added cmdlet Get-CONTPentestIntegratedResourceList leveraging the ListPentestIntegratedResources service API.
    * Added cmdlet Get-CONTPentestJobBatch leveraging the BatchGetPentestJobs service API.
    * Added cmdlet Get-CONTPentestJobList leveraging the ListPentestJobs service API.
    * Added cmdlet Get-CONTPentestJobTaskBatch leveraging the BatchGetPentestJobTasks service API.
    * Added cmdlet Get-CONTPentestJobTaskList leveraging the ListPentestJobTasks service API.
    * Added cmdlet Get-CONTPentestList leveraging the ListPentests service API.
    * Added cmdlet Get-CONTPentestThreatBatch leveraging the BatchGetPentestThreats service API.
    * Added cmdlet Get-CONTPentestThreatList leveraging the ListPentestThreats service API.
    * Added cmdlet Get-CONTPentestThreatModelRunBatch leveraging the BatchGetPentestThreatModelRuns service API.
    * Added cmdlet Get-CONTPentestThreatModelRunList leveraging the ListPentestThreatModelRuns service API.
    * Added cmdlet Get-CONTTargetDomainBatch leveraging the BatchGetTargetDomains service API.
    * Added cmdlet Get-CONTTargetDomainList leveraging the ListTargetDomains service API.
    * Added cmdlet New-CONTPentest leveraging the CreatePentest service API.
    * Added cmdlet New-CONTTargetDomain leveraging the CreateTargetDomain service API.
    * Added cmdlet Remove-CONTPentestBatch leveraging the BatchDeletePentests service API.
    * Added cmdlet Remove-CONTTargetDomain leveraging the DeleteTargetDomain service API.
    * Added cmdlet Start-CONTPentestCodeRemediation leveraging the StartPentestCodeRemediation service API.
    * Added cmdlet Start-CONTPentestJob leveraging the StartPentestJob service API.
    * Added cmdlet Start-CONTPentestThreatModelRun leveraging the StartPentestThreatModelRun service API.
    * Added cmdlet Stop-CONTPentestJob leveraging the StopPentestJob service API.
    * Added cmdlet Stop-CONTPentestThreatModelRun leveraging the StopPentestThreatModelRun service API.
    * Added cmdlet Update-CONTPentest leveraging the UpdatePentest service API.
    * Added cmdlet Update-CONTPentestFinding leveraging the UpdatePentestFinding service API.
    * Added cmdlet Update-CONTPentestIntegratedResource leveraging the UpdatePentestIntegratedResources service API.
    * Added cmdlet Update-CONTTargetDomain leveraging the UpdateTargetDomain service API.
    * Modified cmdlet New-CONTCollector: added parameter Tag.
    * Modified cmdlet New-CONTEnvironment: added parameters Configuration_PentestConfiguration_AwsResources_IamRole, Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn, Configuration_PentestConfiguration_AwsResources_LogGroup, Configuration_PentestConfiguration_AwsResources_S3Bucket, Configuration_PentestConfiguration_AwsResources_SecretArn, Configuration_PentestConfiguration_AwsResources_Vpc, Configuration_PentestConfiguration_TargetDomainId and Tag.
    * Modified cmdlet Update-CONTEnvironment: added parameters Configuration_PentestConfiguration_AwsResources_IamRole, Configuration_PentestConfiguration_AwsResources_LambdaFunctionArn, Configuration_PentestConfiguration_AwsResources_LogGroup, Configuration_PentestConfiguration_AwsResources_S3Bucket, Configuration_PentestConfiguration_AwsResources_SecretArn, Configuration_PentestConfiguration_AwsResources_Vpc and Configuration_PentestConfiguration_TargetDomainId.
  * AWS Resilience Hub V2
    * Added cmdlet Get-RH2TestTemplateVersionList leveraging the ListTestTemplateVersions service API.
    * Added cmdlet New-RH2TestTemplate leveraging the CreateTestTemplate service API.
    * Added cmdlet New-RH2TestTemplateVersion leveraging the CreateTestTemplateVersion service API.
    * Added cmdlet Remove-RH2TestTemplate leveraging the DeleteTestTemplate service API.
    * Added cmdlet Update-RH2TestTemplate leveraging the UpdateTestTemplate service API.
    * Modified cmdlet Get-RH2TestTemplate: added parameter TestTemplateVersion.
    * Modified cmdlet Get-RH2TestTemplateList: added parameter Source.
    * Modified cmdlet New-RH2Report: added parameter TestRunId.
    * Modified cmdlet New-RH2Test: added parameter TestTemplateVersion.
    * Modified cmdlet Update-RH2Test: added parameter TestTemplateVersion.
  * AWSDeadlineCloud
    * Modified cmdlet New-ADCFleet: added parameter Configuration_ServiceManagedEc2_MultiRegionConfiguration_RegionSelection_Region.
    * Modified cmdlet New-ADCQueue: added parameter JobAttachmentSettings_MultiRegionSettings_Region.
    * Modified cmdlet Update-ADCFleet: added parameter Configuration_ServiceManagedEc2_MultiRegionConfiguration_RegionSelection_Region.
    * Modified cmdlet Update-ADCQueue: added parameter JobAttachmentSettings_MultiRegionSettings_Region.
  * CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNTelemetryRule: added parameter Rule_DestinationConfiguration_VPCFlowLogParameters_TagFieldSpecification.
    * Modified cmdlet New-CWOADMNTelemetryRuleForOrganization: added parameter Rule_DestinationConfiguration_VPCFlowLogParameters_TagFieldSpecification.
    * Modified cmdlet Update-CWOADMNTelemetryRule: added parameter Rule_DestinationConfiguration_VPCFlowLogParameters_TagFieldSpecification.
    * Modified cmdlet Update-CWOADMNTelemetryRuleForOrganization: added parameter Rule_DestinationConfiguration_VPCFlowLogParameters_TagFieldSpecification.
  * Inspector Scan
    * Modified cmdlet Invoke-ISCANSbomScan: added parameters ScanDuplicate, Truncated and UseVendorAdvisory.
  * Payment Cryptography Data Plane
    * Modified cmdlet Convert-PAYCDPinData: added parameters IncomingZkaAttributes_RandomValue and OutgoingZkaAttributes_RandomValue.
    * Modified cmdlet New-PAYCDMac: added parameters GenerationAttributes_ZkaGenerate_Algorithm, GenerationAttributes_ZkaGenerate_RandomValue, GenerationAttributes_ZkaVerify_Algorithm and GenerationAttributes_ZkaVerify_RandomValue.
    * Modified cmdlet Protect-PAYCDData: added parameters EncryptionAttributes_ZkaDecrypt_InitializationVector, EncryptionAttributes_ZkaDecrypt_Mode, EncryptionAttributes_ZkaDecrypt_RandomValue, EncryptionAttributes_ZkaEncrypt_InitializationVector, EncryptionAttributes_ZkaEncrypt_Mode and EncryptionAttributes_ZkaEncrypt_RandomValue.
    * Modified cmdlet Test-PAYCDMac: added parameters VerificationAttributes_ZkaGenerate_Algorithm, VerificationAttributes_ZkaGenerate_RandomValue, VerificationAttributes_ZkaVerify_Algorithm and VerificationAttributes_ZkaVerify_RandomValue.
    * Modified cmdlet Unprotect-PAYCDData: added parameters DecryptionAttributes_ZkaDecrypt_InitializationVector, DecryptionAttributes_ZkaDecrypt_Mode, DecryptionAttributes_ZkaDecrypt_RandomValue, DecryptionAttributes_ZkaEncrypt_InitializationVector, DecryptionAttributes_ZkaEncrypt_Mode and DecryptionAttributes_ZkaEncrypt_RandomValue.

### 5.0.356 (2026-12-10 20:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.22.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * [Breaking Change] Removed support for Amazon Lookout for Equipment
  * [Breaking Change] Removed support for AWS Proton
  * Amazon Aurora DSQL
    * Modified cmdlet Get-DSQLCluster: added parameter IncludeDeleted.
    * Modified cmdlet Get-DSQLClusterList: added parameter IncludeDeleted.
    * Modified cmdlet New-DSQLCluster: added parameters RecoveryPeriodInDay, Source_PointInTime_SourceClusterIdentifier, Source_PointInTime_Target_Timespec_Nanosecond, Source_PointInTime_Target_Timespec_Second and Source_PointInTime_Target_Timestamp.
    * Modified cmdlet Update-DSQLCluster: added parameter RecoveryPeriodInDay.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2Volume: added parameters VolumePlacement_GroupId and VolumePlacement_PartitionNumber.
  * Amazon OpenSearch Service
    * Added cmdlet Get-OSIngestionJob leveraging the GetIngestionJob service API.
    * Added cmdlet Get-OSIngestionJobList leveraging the ListIngestionJobs service API.
    * Added cmdlet Get-OSIngestionStream leveraging the GetIngestionStream service API.
    * Added cmdlet Get-OSIngestionStreamList leveraging the ListIngestionStreams service API.
    * Added cmdlet New-OSIngestionJob leveraging the CreateIngestionJob service API.
    * Added cmdlet New-OSIngestionStream leveraging the CreateIngestionStream service API.
    * Added cmdlet Remove-OSIngestionStream leveraging the DeleteIngestionStream service API.
    * Added cmdlet Stop-OSIngestionJob leveraging the CancelIngestionJob service API.
  * Amazon S3 Vectors
    * Added cmdlet Get-S3VVectorBucketLogging leveraging the GetVectorBucketLogging service API.
    * Added cmdlet Write-S3VVectorBucketLogging leveraging the PutVectorBucketLogging service API.
  * AWS End User Messaging
    * Added cmdlet Get-EUMAgreement leveraging the GetAgreement service API.
    * Added cmdlet Get-EUMAgreementAcceptance leveraging the GetAgreementAcceptance service API.
    * Added cmdlet Get-EUMAgreementAcceptanceList leveraging the ListAgreementAcceptances service API.
    * Added cmdlet Get-EUMAgreementList leveraging the ListAgreements service API.
    * Added cmdlet New-EUMAgreementAcceptance leveraging the CreateAgreementAcceptance service API.
    * Added cmdlet Remove-EUMAgreementAcceptance leveraging the DeleteAgreementAcceptance service API.
    * Added cmdlet Update-EUMAgreementAcceptance leveraging the UpdateAgreementAcceptance service API.
  * AWS End User Messaging Social
    * Added cmdlet Get-SOCIALWhatsAppUsernameSuggestionList leveraging the ListWhatsAppUsernameSuggestions service API.
    * Added cmdlet Remove-SOCIALWhatsAppUsername leveraging the DeleteWhatsAppUsername service API.
    * Added cmdlet Update-SOCIALWhatsAppUsername leveraging the UpdateWhatsAppUsername service API.
  * AWS Marketplace Agreement Service
    * Modified cmdlet Send-MASAgreementPaymentRequest: added parameter InvoiceDescription.
  * Elastic Load Balancing
    * Modified cmdlet New-ELB2TargetGroup: added parameter QuicCidEncryptionEnabled.
  * Interconnect
    * Added cmdlet Get-INTCPartnerAvailabilitySearch leveraging the GetPartnerAvailabilitySearch service API.
    * Added cmdlet Get-INTCPartnerAvailabilitySearchList leveraging the ListPartnerAvailabilitySearches service API.
    * Added cmdlet Start-INTCPartnerAvailabilitySearch leveraging the StartPartnerAvailabilitySearch service API.

### 5.0.355 (2026-12-09 20:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.21.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DataZone
    * Modified cmdlet Get-DZSubscriptionGrantList: added parameter RequesterId.
    * Modified cmdlet Get-DZSubscriptionList: added parameter RequesterId.
    * Modified cmdlet Get-DZSubscriptionRequestList: added parameter RequesterId.
    * Modified cmdlet New-DZSubscriptionGrant: added parameters SubscribedLocation_AccountId, SubscribedLocation_Region, SubscribedPrincipal_Group_Identifier, SubscribedPrincipal_Iam_Identifier, SubscribedPrincipal_Project_Identifier and SubscribedPrincipal_User_Identifier.
    * Modified cmdlet New-DZSubscriptionRequest: added parameters DefaultSubscribedLocation_AccountId and DefaultSubscribedLocation_Region.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Disable-EC2AwsOrganizationsFeature leveraging the DisableAwsOrganizationsFeature service API.
    * Added cmdlet Disable-EC2AwsOrganizationsManagement leveraging the DisableAwsOrganizationsManagement service API.
    * Added cmdlet Enable-EC2AwsOrganizationsFeature leveraging the EnableAwsOrganizationsFeature service API.
    * Added cmdlet Enable-EC2AwsOrganizationsManagement leveraging the EnableAwsOrganizationsManagement service API.
    * Added cmdlet Get-EC2AwsOrganizationsFeatureState leveraging the GetAwsOrganizationsFeatureState service API.
  * Amazon Simple Email Service
    * Modified cmdlet New-SES2ConfigurationSet: added parameters TrackingOptions_MessageThreading_ReplyRuleSetArn, TrackingOptions_MessageThreading_ReplyToDisplayName, TrackingOptions_MessageThreading_ReplyToLocalPartPrefix and TrackingOptions_MessageThreading_Status.
    * Modified cmdlet Update-SES2ConfigurationSet: added parameters TrackingOptions_CustomRedirectDomain, TrackingOptions_HttpsPolicy, TrackingOptions_MessageThreading_ReplyRuleSetArn, TrackingOptions_MessageThreading_ReplyToDisplayName, TrackingOptions_MessageThreading_ReplyToLocalPartPrefix and TrackingOptions_MessageThreading_Status.
  * AWS CloudFormation
    * Added cmdlet Get-CFNTypePolicy leveraging the GetTypePolicy service API.
    * Added cmdlet Remove-CFNTypePolicy leveraging the DeleteTypePolicy service API.
    * Added cmdlet Write-CFNTypePolicy leveraging the PutTypePolicy service API.
  * AWS IoT SiteWise
    * Added cmdlet Remove-IOTSWPipelineExecutionArtifact leveraging the DeletePipelineExecutionArtifacts service API.
    * Added cmdlet Restart-IOTSWPipelineExecution leveraging the RedrivePipelineExecution service API.
    * Modified cmdlet New-IOTSWPipeline: added parameter ArtifactsPersistenceConfiguration_FailedExecutionRetentionInHour.
    * Modified cmdlet Start-IOTSWPipelineExecution: added parameter ExecutionArtifactsPersistenceConfigurationOverrides_FailedExecutionRetentionInHour.
    * Modified cmdlet Update-IOTSWPipeline: added parameter ArtifactsPersistenceConfiguration_FailedExecutionRetentionInHour.
  * AWS Lambda
    * Added cmdlet Get-LMLayer leveraging the GetLayer service API.
    * Added cmdlet New-LMLayer leveraging the CreateLayer service API.
    * Added cmdlet Remove-LMLayer leveraging the DeleteLayer service API.
    * Added cmdlet Update-LMLayer leveraging the UpdateLayer service API.
    * Modified cmdlet Get-LMLayerList: added parameter State.
  * AWS MediaTailor
    * Modified cmdlet New-EMTProgram: added parameters Scte35Markers_ProgramStartEndMarkers_SegmentationUpid and Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType.
    * Modified cmdlet Update-EMTProgram: added parameters Scte35Markers_ProgramStartEndMarkers_SegmentationUpid and Scte35Markers_ProgramStartEndMarkers_SegmentationUpidType.
  * MailManager
    * Modified cmdlet Get-MMGRRuleSetList: added parameter Filter.

### 5.0.354 (2026-12-08 20:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.20.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * AWS Invoicing
    * Added cmdlet Get-INVEinvoiceDocument leveraging the GetEinvoiceDocument service API.
  * AWS Resilience Hub V2
    * Added cmdlet Get-RH2ResilienceScore leveraging the GetResilienceScore service API.
    * Added cmdlet Get-RH2ScoringConfiguration leveraging the GetScoringConfiguration service API.
    * Added cmdlet Get-RH2ServiceScoreEventList leveraging the ListServiceScoreEvents service API.
    * Added cmdlet Write-RH2ScoringConfiguration leveraging the PutScoringConfiguration service API.
  * Startups. Added cmdlets to support the service. Cmdlets for the service have the noun prefix STUP and can be listed using the command 'Get-AWSCmdletName -Service STUP'.

### 5.0.353 (2026-12-07 20:00Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.19.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon SageMaker Service
    * Added cmdlet Update-SMTrainingPlan leveraging the UpdateTrainingPlan service API.
  * Amazon WorkSpaces
    * Modified cmdlet New-WKSAgenticPersonaConfiguration: added parameter AgenticManagementMode.
  * AWS Organizations
    * Added cmdlet Send-ORGOneTimePasscode leveraging the ResendOneTimePasscode service API.
    * Modified cmdlet Confirm-ORGHandshake: added parameter OneTimePasscode.
  * AWS Storage Gateway
    * Added cmdlet Update-SGSMBLdapsSetting leveraging the UpdateSMBLdapsSettings service API.
    * Modified cmdlet Update-SGGatewaySoftwareNow: added parameter TargetSoftwareVersion.
  * Partner Central Account API
    * Added cmdlet Add-PCAABusinessPlan leveraging the AssociateBusinessPlan service API.
    * Added cmdlet Get-PCAABusinessPlan leveraging the GetBusinessPlan service API.
    * Added cmdlet Get-PCAABusinessPlanAssociationList leveraging the ListBusinessPlanAssociations service API.
    * Added cmdlet Get-PCAABusinessPlanAttachment leveraging the GetBusinessPlanAttachment service API.
    * Added cmdlet Get-PCAABusinessPlanAttachmentImportTask leveraging the GetBusinessPlanAttachmentImportTask service API.
    * Added cmdlet Get-PCAABusinessPlanAttachmentImportTaskList leveraging the ListBusinessPlanAttachmentImportTasks service API.
    * Added cmdlet Get-PCAABusinessPlanAttachmentList leveraging the ListBusinessPlanAttachments service API.
    * Added cmdlet Get-PCAABusinessPlanHistoryList leveraging the ListBusinessPlanHistory service API.
    * Added cmdlet Get-PCAABusinessPlanItem leveraging the GetBusinessPlanItem service API.
    * Added cmdlet Get-PCAABusinessPlanItemList leveraging the ListBusinessPlanItems service API.
    * Added cmdlet Get-PCAABusinessPlanItemSchema leveraging the GetBusinessPlanItemSchema service API.
    * Added cmdlet Get-PCAABusinessPlanList leveraging the ListBusinessPlans service API.
    * Added cmdlet Get-PCAABusinessPlanSetting leveraging the GetBusinessPlanSettings service API.
    * Added cmdlet Get-PCAABusinessPlanSubmissionTask leveraging the GetBusinessPlanSubmissionTask service API.
    * Added cmdlet Get-PCAABusinessPlanSubmissionTaskList leveraging the ListBusinessPlanSubmissionTasks service API.
    * Added cmdlet New-PCAABusinessPlan leveraging the CreateBusinessPlan service API.
    * Added cmdlet New-PCAABusinessPlanItem leveraging the CreateBusinessPlanItem service API.
    * Added cmdlet Remove-PCAABusinessPlan leveraging the DisassociateBusinessPlan service API.
    * Added cmdlet Remove-PCAABusinessPlanAttachment leveraging the DeleteBusinessPlanAttachment service API.
    * Added cmdlet Remove-PCAABusinessPlanItem leveraging the DeleteBusinessPlanItem service API.
    * Added cmdlet Start-PCAABusinessPlanAttachmentImportTask leveraging the StartBusinessPlanAttachmentImportTask service API.
    * Added cmdlet Start-PCAABusinessPlanSubmissionTask leveraging the StartBusinessPlanSubmissionTask service API.
    * Added cmdlet Stop-PCAABusinessPlan leveraging the CancelBusinessPlan service API.
    * Added cmdlet Stop-PCAABusinessPlanSubmissionTask leveraging the CancelBusinessPlanSubmissionTask service API.
    * Added cmdlet Update-PCAABusinessPlan leveraging the UpdateBusinessPlan service API.
    * Added cmdlet Update-PCAABusinessPlanItem leveraging the UpdateBusinessPlanItem service API.
    * Added cmdlet Write-PCAABusinessPlanSetting leveraging the PutBusinessPlanSettings service API.

### 5.0.352 (2026-12-04 20:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.18.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Customer Profiles
    * Added cmdlet Get-CPFDomainReplicaDefinition leveraging the GetDomainReplicaDefinition service API.
    * Added cmdlet Get-CPFDomainReplicaDefinitionList leveraging the ListDomainReplicaDefinitions service API.
    * Added cmdlet New-CPFDomainReplicaDefinition leveraging the CreateDomainReplicaDefinition service API.
    * Added cmdlet Update-CPFDomainReplicaDefinition leveraging the UpdateDomainReplicaDefinition service API.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_ACPAgent, Capabilities_AmazonSellingPartnerAction, Capabilities_AmplitudeAction, Capabilities_AWSEventsCentralAction, Capabilities_Briefing, Capabilities_BrowserAutomation, Capabilities_ChatNotification, Capabilities_ClioAction, Capabilities_CodeExecution, Capabilities_CreateAndUpdateAmazonSellingPartnerAction, Capabilities_CreateAndUpdateAmplitudeAction, Capabilities_CreateAndUpdateAWSEventsCentralAction, Capabilities_CreateAndUpdateBrandKit, Capabilities_CreateAndUpdateClioAction, Capabilities_CreateAndUpdateDocusignAction, Capabilities_CreateAndUpdateEpiqAIAction, Capabilities_CreateAndUpdateHarveyLegalAIAction, Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction, Capabilities_CreateAndUpdateInformaticaDataExplorerAction, Capabilities_CreateAndUpdateLegoraAction, Capabilities_CreateAndUpdateMetaAdsAction, Capabilities_CreateAndUpdateNetDocumentsAction, Capabilities_CreateAndUpdateTableauAction, Capabilities_CreateAndUpdateVeriskAction, Capabilities_DocusignAction, Capabilities_EngramBuilder, Capabilities_EpiqAIAction, Capabilities_HarveyLegalAIAction, Capabilities_ImageGeneration, Capabilities_InformaticaCatalogDiscoveryAction, Capabilities_InformaticaDataExplorerAction, Capabilities_KnowledgeMemory, Capabilities_LegoraAction, Capabilities_ManageTrigger, Capabilities_MetaAdsAction, Capabilities_NetDocumentsAction, Capabilities_Plugin, Capabilities_QuickDesktop, Capabilities_RemoteManagedBrowserAutomation, Capabilities_SetChatAgentDefaultInstall, Capabilities_SetSkillDefaultInstall, Capabilities_SetSkillDefaultInstallForNamespace, Capabilities_ShareAmazonSellingPartnerAction, Capabilities_ShareAmplitudeAction, Capabilities_ShareAWSEventsCentralAction, Capabilities_ShareClioAction, Capabilities_ShareDocusignAction, Capabilities_ShareEpiqAIAction, Capabilities_ShareFlow, Capabilities_ShareFlowsWithNamespace, Capabilities_ShareHarveyLegalAIAction, Capabilities_ShareInformaticaCatalogDiscoveryAction, Capabilities_ShareInformaticaDataExplorerAction, Capabilities_ShareLegoraAction, Capabilities_ShareMetaAdsAction, Capabilities_ShareNetDocumentsAction, Capabilities_SharePlugin, Capabilities_ShareSkill, Capabilities_ShareSkillWithNamespace, Capabilities_ShareTableauAction, Capabilities_ShareVeriskAction, Capabilities_Skill, Capabilities_TableauAction, Capabilities_TaskManagement, Capabilities_UseAmazonSellingPartnerAction, Capabilities_UseAmplitudeAction, Capabilities_UseAWSEventsCentralAction, Capabilities_UseClioAction, Capabilities_UseDocusignAction, Capabilities_UseEpiqAIAction, Capabilities_UseHarveyLegalAIAction, Capabilities_UseInformaticaCatalogDiscoveryAction, Capabilities_UseInformaticaDataExplorerAction, Capabilities_UseLegoraAction, Capabilities_UseMetaAdsAction, Capabilities_UseNetDocumentsAction, Capabilities_UseSmartApproval, Capabilities_UseTableauAction, Capabilities_UseVeriskAction, Capabilities_UseVoiceMode and Capabilities_VeriskAction.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_ACPAgent, Capabilities_AmazonSellingPartnerAction, Capabilities_AmplitudeAction, Capabilities_AWSEventsCentralAction, Capabilities_Briefing, Capabilities_BrowserAutomation, Capabilities_ChatNotification, Capabilities_ClioAction, Capabilities_CodeExecution, Capabilities_CreateAndUpdateAmazonSellingPartnerAction, Capabilities_CreateAndUpdateAmplitudeAction, Capabilities_CreateAndUpdateAWSEventsCentralAction, Capabilities_CreateAndUpdateBrandKit, Capabilities_CreateAndUpdateClioAction, Capabilities_CreateAndUpdateDocusignAction, Capabilities_CreateAndUpdateEpiqAIAction, Capabilities_CreateAndUpdateHarveyLegalAIAction, Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction, Capabilities_CreateAndUpdateInformaticaDataExplorerAction, Capabilities_CreateAndUpdateLegoraAction, Capabilities_CreateAndUpdateMetaAdsAction, Capabilities_CreateAndUpdateNetDocumentsAction, Capabilities_CreateAndUpdateTableauAction, Capabilities_CreateAndUpdateVeriskAction, Capabilities_DocusignAction, Capabilities_EngramBuilder, Capabilities_EpiqAIAction, Capabilities_HarveyLegalAIAction, Capabilities_ImageGeneration, Capabilities_InformaticaCatalogDiscoveryAction, Capabilities_InformaticaDataExplorerAction, Capabilities_KnowledgeMemory, Capabilities_LegoraAction, Capabilities_ManageTrigger, Capabilities_MetaAdsAction, Capabilities_NetDocumentsAction, Capabilities_Plugin, Capabilities_QuickDesktop, Capabilities_RemoteManagedBrowserAutomation, Capabilities_SetChatAgentDefaultInstall, Capabilities_SetSkillDefaultInstall, Capabilities_SetSkillDefaultInstallForNamespace, Capabilities_ShareAmazonSellingPartnerAction, Capabilities_ShareAmplitudeAction, Capabilities_ShareAWSEventsCentralAction, Capabilities_ShareClioAction, Capabilities_ShareDocusignAction, Capabilities_ShareEpiqAIAction, Capabilities_ShareFlow, Capabilities_ShareFlowsWithNamespace, Capabilities_ShareHarveyLegalAIAction, Capabilities_ShareInformaticaCatalogDiscoveryAction, Capabilities_ShareInformaticaDataExplorerAction, Capabilities_ShareLegoraAction, Capabilities_ShareMetaAdsAction, Capabilities_ShareNetDocumentsAction, Capabilities_SharePlugin, Capabilities_ShareSkill, Capabilities_ShareSkillWithNamespace, Capabilities_ShareTableauAction, Capabilities_ShareVeriskAction, Capabilities_Skill, Capabilities_TableauAction, Capabilities_TaskManagement, Capabilities_UseAmazonSellingPartnerAction, Capabilities_UseAmplitudeAction, Capabilities_UseAWSEventsCentralAction, Capabilities_UseClioAction, Capabilities_UseDocusignAction, Capabilities_UseEpiqAIAction, Capabilities_UseHarveyLegalAIAction, Capabilities_UseInformaticaCatalogDiscoveryAction, Capabilities_UseInformaticaDataExplorerAction, Capabilities_UseLegoraAction, Capabilities_UseMetaAdsAction, Capabilities_UseNetDocumentsAction, Capabilities_UseSmartApproval, Capabilities_UseTableauAction, Capabilities_UseVeriskAction, Capabilities_UseVoiceMode and Capabilities_VeriskAction.
  * AWS Invoicing
    * Modified cmdlet New-INVProcurementPortalPreference: added parameters EinvoiceDeliveryEmail and TestEnvPreference_EinvoiceDeliveryEmail.
    * Modified cmdlet Write-INVProcurementPortalPreference: added parameter TestEnvPreference_EinvoiceDeliveryEmail.
  * AWS Marketplace Reporting Service
    * Added cmdlet Add-MRResourceTag leveraging the TagResource service API.
    * Added cmdlet Get-MRDataSubscription leveraging the GetDataSubscription service API.
    * Added cmdlet Get-MRDataSubscriptionList leveraging the ListDataSubscriptions service API.
    * Added cmdlet Get-MRResourceTag leveraging the ListTagsForResource service API.
    * Added cmdlet New-MRDataSubscription leveraging the CreateDataSubscription service API.
    * Added cmdlet Remove-MRDataSubscription leveraging the DeleteDataSubscription service API.
    * Added cmdlet Remove-MRResourceTag leveraging the UntagResource service API.
  * AWS Wickr Admin API
    * Added cmdlet Add-WICResourceTag leveraging the TagResource service API.
    * Added cmdlet Get-WICResourceTag leveraging the ListTagsForResource service API.
    * Added cmdlet Get-WICServerlessDataRetentionResource leveraging the GetServerlessDataRetentionResources service API.
    * Added cmdlet Register-WICServerlessDataRetentionPortfolio leveraging the RegisterServerlessDataRetentionPortfolio service API.
    * Added cmdlet Remove-WICResourceTag leveraging the UntagResource service API.
    * Added cmdlet Start-WICServerlessDataRetentionBotDevice leveraging the StartServerlessDataRetentionBotDevice service API.
    * Added cmdlet Stop-WICDataRetentionBotDevice leveraging the StopDataRetentionBotDevice service API.
    * Added cmdlet Write-WICServerlessDataRetentionResource leveraging the PutServerlessDataRetentionResources service API.
    * Modified cmdlet New-WICNetwork: added parameters ClientToken and Tag.
  * Partner Central Analytics API. Added cmdlets to support the service. Cmdlets for the service have the noun prefix PCAN and can be listed using the command 'Get-AWSCmdletName -Service PCAN'.

### 5.0.351 (2026-12-02 17:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.17.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Relational Database Service
    * Added cmdlet Add-RDSDBClusterToDBClusterGroup leveraging the AddDBClusterToDBClusterGroup service API.
    * Added cmdlet Edit-RDSDataGroup leveraging the ModifyDataGroup service API.
    * Added cmdlet Edit-RDSDBClusterGroup leveraging the ModifyDBClusterGroup service API.
    * Added cmdlet Get-RDSBranchDetail leveraging the DescribeBranches service API.
    * Added cmdlet Get-RDSDataGroupDetail leveraging the DescribeDataGroups service API.
    * Added cmdlet Get-RDSDataGroupRestoreWindowDetail leveraging the DescribeDataGroupRestoreWindows service API.
    * Added cmdlet Get-RDSDBClusterGroupAutomatedBackupDetail leveraging the DescribeDBClusterGroupAutomatedBackups service API.
    * Added cmdlet Get-RDSDBClusterGroupAutomatedBackupMemberDetail leveraging the DescribeDBClusterGroupAutomatedBackupMembers service API.
    * Added cmdlet Get-RDSDBClusterGroupDetail leveraging the DescribeDBClusterGroups service API.
    * Added cmdlet Get-RDSDBClusterGroupSnapshotDetail leveraging the DescribeDBClusterGroupSnapshots service API.
    * Added cmdlet Get-RDSDBClusterSnapshotDataGroupDetail leveraging the DescribeDBClusterSnapshotDataGroups service API.
    * Added cmdlet Move-RDSDataGroup leveraging the MoveDataGroup service API.
    * Added cmdlet New-RDSBranch leveraging the CreateBranch service API.
    * Added cmdlet New-RDSDataGroup leveraging the CreateDataGroup service API.
    * Added cmdlet New-RDSDBClusterGroup leveraging the CreateDBClusterGroup service API.
    * Added cmdlet New-RDSDBClusterGroupSnapshot leveraging the CreateDBClusterGroupSnapshot service API.
    * Added cmdlet Remove-RDSBranch leveraging the DeleteBranch service API.
    * Added cmdlet Remove-RDSDataGroup leveraging the DeleteDataGroup service API.
    * Added cmdlet Remove-RDSDBClusterFromDBClusterGroup leveraging the RemoveDBClusterFromDBClusterGroup service API.
    * Added cmdlet Remove-RDSDBClusterGroup leveraging the DeleteDBClusterGroup service API.
    * Added cmdlet Remove-RDSDBClusterGroupAutomatedBackup leveraging the DeleteDBClusterGroupAutomatedBackup service API.
    * Added cmdlet Remove-RDSDBClusterGroupSnapshot leveraging the DeleteDBClusterGroupSnapshot service API.
    * Added cmdlet Restore-RDSDBClusterGroupFromSnapshot leveraging the RestoreDBClusterGroupFromSnapshot service API.
    * Added cmdlet Restore-RDSDBClusterGroupToPointInTime leveraging the RestoreDBClusterGroupToPointInTime service API.
    * Added cmdlet Sync-RDSIntegration leveraging the ResyncIntegration service API.
    * Modified cmdlet Edit-RDSDBCluster: added parameter DBClusterGroupUpgradeWave.
    * Modified cmdlet Edit-RDSIntegration: added parameter DataRule.
    * Modified cmdlet New-RDSIntegration: added parameter DataRule.
    * Modified cmdlet Restore-RDSDBClusterFromSnapshot: added parameter DataGroupRestoreConfiguration.
    * Modified cmdlet Restore-RDSDBClusterToPointInTime: added parameter DataGroupRestoreConfiguration.
  * AWS DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Agentspace_RelationshipType, Configuration_Agentspace_TargetAgentSpaceArn, Configuration_Agentspace_TargetAgentSpaceDescription and Configuration_Agentspace_TargetAgentSpaceName.
    * Modified cmdlet Register-DOPSService: added parameter ServiceDetails_Agentspace_AssumableRoleArn.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Agentspace_RelationshipType, Configuration_Agentspace_TargetAgentSpaceArn, Configuration_Agentspace_TargetAgentSpaceDescription and Configuration_Agentspace_TargetAgentSpaceName.
  * AWS Network Manager
    * Added cmdlet Add-NMGRNetworkScopePrincipal leveraging the AssociateNetworkScopePrincipal service API.
    * Added cmdlet Get-NMGRCoreNetworkDryRunRouteList leveraging the ListCoreNetworkDryRunRoutes service API.
    * Added cmdlet Get-NMGRNetworkScope leveraging the GetNetworkScope service API.
    * Added cmdlet Get-NMGRNetworkScopeList leveraging the ListNetworkScopes service API.
    * Added cmdlet Get-NMGRNetworkScopePrincipalList leveraging the ListNetworkScopePrincipals service API.
    * Added cmdlet New-NMGRNetworkScope leveraging the CreateNetworkScope service API.
    * Added cmdlet Remove-NMGRNetworkScope leveraging the DeleteNetworkScope service API.
    * Added cmdlet Remove-NMGRNetworkScopePrincipal leveraging the DisassociateNetworkScopePrincipal service API.
    * Added cmdlet Start-NMGRCoreNetworkPolicyDryRun leveraging the StartCoreNetworkPolicyDryRun service API.
    * Added cmdlet Update-NMGRNetworkScope leveraging the UpdateNetworkScope service API.

### 5.0.350 (2026-12-01 16:56Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.16.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Agent Registry Control
    * Added cmdlet Invoke-AGRCQuarantineRegisteredWorkload leveraging the QuarantineRegisteredWorkload service API.
    * Added cmdlet Invoke-AGRCUnquarantineRegisteredWorkload leveraging the UnquarantineRegisteredWorkload service API.
    * Modified cmdlet New-AGRCRegistry: added parameter RecordVisibilityConfiguration.
    * Modified cmdlet Update-AGRCRegistry: added parameters RecordVisibilityConfiguration_Delete_Revision, RecordVisibilityConfiguration_Put_Document and RecordVisibilityConfiguration_Put_Revision.
  * Amazon Athena
    * Added cmdlet Get-ATHQueryResultStream leveraging the GetQueryResultStream service API.
    * Modified cmdlet Start-ATHQueryExecution: added parameter EngineVersion.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCAgentRuntime: added parameter WorkloadIdentityTemplateArn.
    * Modified cmdlet New-BACCGateway: added parameter WorkloadIdentityTemplateArn.
    * Modified cmdlet New-BACCPolicyEngine: added parameter PolicyInformationProviderConfiguration.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter WorkloadIdentityTemplateArn.
    * Modified cmdlet Update-BACCGateway: added parameter WorkloadIdentityTemplateArn.
    * Modified cmdlet Update-BACCPolicyEngine: added parameter PolicyInformationProviderConfiguration.
  * Amazon Elastic Kubernetes Service
    * Modified cmdlet New-EKSPodIdentityAssociation: added parameters WorkloadIdentityConfig_Enabled, WorkloadIdentityConfig_ProviderArn and WorkloadIdentityConfig_TemplateArn.
    * Modified cmdlet Update-EKSPodIdentityAssociation: added parameters WorkloadIdentityConfig_Enabled, WorkloadIdentityConfig_ProviderArn and WorkloadIdentityConfig_TemplateArn.
  * AWS Assurance. Added cmdlets to support the service. Cmdlets for the service have the noun prefix ASUR and can be listed using the command 'Get-AWSCmdletName -Service ASUR'.
  * AWS Budgets
    * Added cmdlet Get-BGTBudgetSpendDetail leveraging the DescribeBudgetSpend service API.
    * Added cmdlet Get-BGTBudgetSpendForPrincipalDetail leveraging the DescribeBudgetSpendForPrincipal service API.
    * Modified cmdlet Get-BGTBudgetActionsForAccount: added parameter Metric.
    * Modified cmdlet Get-BGTBudgetList: added parameter Metric.
    * Modified cmdlet Get-BGTBudgetNotificationsForAccount: added parameter Metric.
    * Modified cmdlet Get-BGTSubscribersForNotification: added parameter Notification_InAlarmCount.
    * Modified cmdlet New-BGTBudget: added parameters Budget_BudgetLimitDimension, Budget_SpendAttribution, Budget_SpendSummary_LastUpdatedTime, Budget_SpendSummary_LimitsReached, Budget_SpendSummary_PrincipalsWithSpend, Budget_SpendSummary_TotalSpend_Amount and Budget_SpendSummary_TotalSpend_Unit.
    * Modified cmdlet New-BGTBudgetAction: added parameter Definition_BlockServiceActionDefinition_Service.
    * Modified cmdlet New-BGTNotification: added parameter Notification_InAlarmCount.
    * Modified cmdlet New-BGTSubscriber: added parameter Notification_InAlarmCount.
    * Modified cmdlet Remove-BGTNotification: added parameter Notification_InAlarmCount.
    * Modified cmdlet Remove-BGTSubscriber: added parameter Notification_InAlarmCount.
    * Modified cmdlet Update-BGTBudget: added parameters NewBudget_BudgetLimitDimension, NewBudget_SpendAttribution, NewBudget_SpendSummary_LastUpdatedTime, NewBudget_SpendSummary_LimitsReached, NewBudget_SpendSummary_PrincipalsWithSpend, NewBudget_SpendSummary_TotalSpend_Amount and NewBudget_SpendSummary_TotalSpend_Unit.
    * Modified cmdlet Update-BGTBudgetAction: added parameter Definition_BlockServiceActionDefinition_Service.
    * Modified cmdlet Update-BGTNotification: added parameters NewNotification_InAlarmCount and OldNotification_InAlarmCount.
    * Modified cmdlet Update-BGTSubscriber: added parameter Notification_InAlarmCount.
  * AWS Certificate Manager Private Certificate Authority
    * Added cmdlet Get-PCACertificateAuthorityAssociationList leveraging the ListCertificateAuthorityAssociations service API.
    * Added cmdlet Get-PCACertificateAuthorityReplicaList leveraging the ListCertificateAuthorityReplicas service API.
    * Added cmdlet New-PCACertificateAuthorityAssociation leveraging the CreateCertificateAuthorityAssociation service API.
    * Added cmdlet New-PCACertificateAuthorityReplica leveraging the CreateCertificateAuthorityReplica service API.
    * Added cmdlet New-PCACertificateAuthorityReplicaBatch leveraging the BatchCreateCertificateAuthorityReplica service API.
    * Added cmdlet Remove-PCACertificateAuthorityAssociation leveraging the DeleteCertificateAuthorityAssociation service API.
    * Modified cmdlet New-PCACertificate: added parameter ReturnValue.
    * Modified cmdlet New-PCACertificateAuthority: added parameter ServiceAffiliation_ServiceAffiliationCode.
  * AWS Context. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CTX and can be listed using the command 'Get-AWSCmdletName -Service CTX'.
  * AWS Continuum
    * Added cmdlet Add-CONTResourceTag leveraging the TagResource service API.
    * Added cmdlet Get-CONTDecisionEvidenceList leveraging the ListDecisionEvidence service API.
    * Added cmdlet Get-CONTPackageDecision leveraging the GetPackageDecision service API.
    * Added cmdlet Get-CONTPackageDecisionList leveraging the ListPackageDecisions service API.
    * Added cmdlet Get-CONTResourceTag leveraging the ListTagsForResource service API.
    * Added cmdlet Get-CONTSupplyChainManagedPolicy leveraging the GetSupplyChainManagedPolicy service API.
    * Added cmdlet Get-CONTSupplyChainPolicy leveraging the GetSupplyChainPolicy service API.
    * Added cmdlet Get-CONTSupplyChainPolicyException leveraging the GetSupplyChainPolicyException service API.
    * Added cmdlet Get-CONTSupplyChainPolicyExceptionList leveraging the ListSupplyChainPolicyExceptions service API.
    * Added cmdlet Get-CONTSupplyChainPolicyList leveraging the ListSupplyChainPolicies service API.
    * Added cmdlet Get-CONTVulnerability leveraging the GetVulnerability service API.
    * Added cmdlet New-CONTPackageDecision leveraging the CreatePackageDecision service API.
    * Added cmdlet New-CONTSupplyChainPolicy leveraging the CreateSupplyChainPolicy service API.
    * Added cmdlet New-CONTSupplyChainPolicyException leveraging the CreateSupplyChainPolicyException service API.
    * Added cmdlet Remove-CONTResourceTag leveraging the UntagResource service API.
    * Added cmdlet Remove-CONTSupplyChainPolicy leveraging the DeleteSupplyChainPolicy service API.
    * Added cmdlet Remove-CONTSupplyChainPolicyException leveraging the DeleteSupplyChainPolicyException service API.
    * Added cmdlet Update-CONTSupplyChainPolicy leveraging the UpdateSupplyChainPolicy service API.
    * Added cmdlet Update-CONTSupplyChainPolicyException leveraging the UpdateSupplyChainPolicyException service API.
    * Modified cmdlet New-CONTEnvironment: added parameters Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode and Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan.
    * Modified cmdlet New-CONTIntegration: added parameters KmsKeyId and Tag.
    * Modified cmdlet Update-CONTEnvironment: added parameters Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode and Configuration_CodeConfiguration_EnvironmentConfiguration_IssueBudget_MaxIssuesPerScan.
  * AWS Identity and Access Management
    * Added cmdlet Add-IAMWorkloadIdentityProviderTag leveraging the TagWorkloadIdentityProvider service API.
    * Added cmdlet Add-IAMWorkloadIdentityTemplateTag leveraging the TagWorkloadIdentityTemplate service API.
    * Added cmdlet Disable-IAMOrganizationLevelResource leveraging the DisableOrganizationLevelResources service API.
    * Added cmdlet Disable-IAMWorkloadIdentityProviderOutboundSigner leveraging the DisableWorkloadIdentityProviderOutboundSigner service API.
    * Added cmdlet Enable-IAMOrganizationLevelResource leveraging the EnableOrganizationLevelResources service API.
    * Added cmdlet Enable-IAMWorkloadIdentityProviderOutboundSigner leveraging the EnableWorkloadIdentityProviderOutboundSigner service API.
    * Added cmdlet Get-IAMWorkloadIdentityProvider leveraging the GetWorkloadIdentityProvider service API.
    * Added cmdlet Get-IAMWorkloadIdentityProviderDeletionStatus leveraging the GetWorkloadIdentityProviderDeletionStatus service API.
    * Added cmdlet Get-IAMWorkloadIdentityProviderList leveraging the ListWorkloadIdentityProviders service API.
    * Added cmdlet Get-IAMWorkloadIdentityProviderOutboundSignerList leveraging the ListWorkloadIdentityProviderOutboundSigners service API.
    * Added cmdlet Get-IAMWorkloadIdentityProviderResourcePolicy leveraging the GetWorkloadIdentityProviderResourcePolicy service API.
    * Added cmdlet Get-IAMWorkloadIdentityProviderTagList leveraging the ListWorkloadIdentityProviderTags service API.
    * Added cmdlet Get-IAMWorkloadIdentityTemplate leveraging the GetWorkloadIdentityTemplate service API.
    * Added cmdlet Get-IAMWorkloadIdentityTemplateAttestationPolicy leveraging the GetWorkloadIdentityTemplateAttestationPolicy service API.
    * Added cmdlet Get-IAMWorkloadIdentityTemplateList leveraging the ListWorkloadIdentityTemplates service API.
    * Added cmdlet Get-IAMWorkloadIdentityTemplateTagList leveraging the ListWorkloadIdentityTemplateTags service API.
    * Added cmdlet New-IAMWorkloadIdentityProvider leveraging the CreateWorkloadIdentityProvider service API.
    * Added cmdlet New-IAMWorkloadIdentityProviderOutboundSigner leveraging the CreateWorkloadIdentityProviderOutboundSigner service API.
    * Added cmdlet New-IAMWorkloadIdentityTemplate leveraging the CreateWorkloadIdentityTemplate service API.
    * Added cmdlet Remove-IAMWorkloadIdentityProvider leveraging the DeleteWorkloadIdentityProvider service API.
    * Added cmdlet Remove-IAMWorkloadIdentityProviderOutboundSigner leveraging the DeleteWorkloadIdentityProviderOutboundSigner service API.
    * Added cmdlet Remove-IAMWorkloadIdentityProviderResourcePolicy leveraging the DeleteWorkloadIdentityProviderResourcePolicy service API.
    * Added cmdlet Remove-IAMWorkloadIdentityProviderTag leveraging the UntagWorkloadIdentityProvider service API.
    * Added cmdlet Remove-IAMWorkloadIdentityTemplate leveraging the DeleteWorkloadIdentityTemplate service API.
    * Added cmdlet Remove-IAMWorkloadIdentityTemplateAttestationPolicy leveraging the DeleteWorkloadIdentityTemplateAttestationPolicy service API.
    * Added cmdlet Remove-IAMWorkloadIdentityTemplateTag leveraging the UntagWorkloadIdentityTemplate service API.
    * Added cmdlet Update-IAMWorkloadIdentityProviderOutboundSigner leveraging the UpdateWorkloadIdentityProviderOutboundSigner service API.
    * Added cmdlet Write-IAMWorkloadIdentityProviderResourcePolicy leveraging the PutWorkloadIdentityProviderResourcePolicy service API.
    * Added cmdlet Write-IAMWorkloadIdentityTemplateAttestationPolicy leveraging the PutWorkloadIdentityTemplateAttestationPolicy service API.
  * AWS Security Token Service
    * Added cmdlet Get-STSCertificate leveraging the GetCertificate service API.
    * Added cmdlet Get-STSTrustBundle leveraging the GetTrustBundles service API.
    * Added cmdlet New-STSWorkloadIdentityContext leveraging the IssueWorkloadIdentityContext service API.
    * Modified cmdlet Get-STSWebIdentityToken: added parameter TokenType.
  * Redshift Serverless
    * Added cmdlet Get-RSSExpressConfiguration leveraging the GetExpressConfiguration service API.
    * Added cmdlet Get-RSSRoleAssociationList leveraging the ListRoleAssociations service API.
    * Added cmdlet New-RSSRoleAssociation leveraging the CreateRoleAssociation service API.
    * Added cmdlet Remove-RSSRoleAssociation leveraging the DeleteRoleAssociation service API.
    * Added cmdlet Update-RSSExpressConfiguration leveraging the UpdateExpressConfiguration service API.

### 5.0.349 (2026-12-01 03:35Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.15.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Agents for Amazon Bedrock
    * Modified cmdlet New-AABKnowledgeBase: added parameters TrustedIdentitySource and UserContextModeForRetrieval.
    * Modified cmdlet Update-AABKnowledgeBase: added parameters TrustedIdentitySource and UserContextModeForRetrieval.
  * Amazon Data Lifecycle Manager
    * Modified cmdlet Get-DLMLifecyclePolicySummary: added parameter PolicyClass.
    * Modified cmdlet New-DLMLifecyclePolicy: added parameters CrossRegionCopyConfiguration_CopyInterval_Interval, CrossRegionCopyConfiguration_CopyInterval_IntervalUnit, CrossRegionCopyConfiguration_Destination, PolicyClass, PolicyDetails_CrossRegionCopyConfiguration_CopyInterval_Interval, PolicyDetails_CrossRegionCopyConfiguration_CopyInterval_IntervalUnit and PolicyDetails_CrossRegionCopyConfiguration_Destination.
    * Modified cmdlet Update-DLMLifecyclePolicy: added parameters CrossRegionCopyConfiguration_CopyInterval_Interval, CrossRegionCopyConfiguration_CopyInterval_IntervalUnit, CrossRegionCopyConfiguration_Destination, PolicyDetails_CrossRegionCopyConfiguration_CopyInterval_Interval, PolicyDetails_CrossRegionCopyConfiguration_CopyInterval_IntervalUnit and PolicyDetails_CrossRegionCopyConfiguration_Destination.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Switch-EC2Volume leveraging the FailoverVolumes service API.
    * Modified cmdlet Edit-EC2Volume: added parameters MultiAvailabilityZoneConfiguration_ConfigurationType, MultiAvailabilityZoneConfiguration_ForceDetachStandby, MultiAvailabilityZoneConfiguration_StandbyAvailabilityZone and TrimOnAttach.
    * Modified cmdlet New-EC2Volume: added parameters MultiAvailabilityZoneConfiguration_ConfigurationType, MultiAvailabilityZoneConfiguration_StandbyAvailabilityZone and TrimOnAttach.
  * AWS Amplify Gen 3. Added cmdlets to support the service. Cmdlets for the service have the noun prefix AMPG3 and can be listed using the command 'Get-AWSCmdletName -Service AMPG3'.
  * AWS Lake Formation
    * Added cmdlet Invoke-LKFAccessAnalysis leveraging the AnalyzeAccess service API.
    * Modified cmdlet Write-LKFDataLakeSetting: added parameters DataLakeSettings_IdpSettings_Scope and DataLakeSettings_IdpSettings_UseIAMRoleGrant.

### 5.0.348 (2026-11-30 07:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.14.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore
    * Added cmdlet Approve-BACPaymentIntent leveraging the AuthorizePaymentIntent service API.
    * Added cmdlet Get-BACPaymentIntent leveraging the GetPaymentIntent service API.
    * Added cmdlet Invoke-BACCapturePaymentIntent leveraging the CapturePaymentIntent service API.
    * Added cmdlet New-BACBuyerApprovalUrl leveraging the CreateBuyerApprovalUrl service API.
    * Added cmdlet New-BACPaymentIntent leveraging the CreatePaymentIntent service API.
    * Added cmdlet Start-BACPaymentIntent leveraging the InitiatePaymentIntent service API.
    * Added cmdlet Stop-BACPaymentIntent leveraging the CancelPaymentIntent service API.
    * Modified cmdlet Get-BACResourcePaymentToken: added parameters PaymentTokenRequest_PayPalTokenRequest and PaymentTokenRequest_StripeTokenRequest.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCAgentRuntime: added parameter CpuConfiguration.
    * Modified cmdlet New-BACCPaymentCredentialProvider: added parameters ProviderConfigurationInput_AmazonPayConfiguration_AmazonPayRegion, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationToken, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationTokenConfig_JsonKey, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationTokenConfig_SecretId, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationTokenSource, ProviderConfigurationInput_AmazonPayConfiguration_Environment, ProviderConfigurationInput_AmazonPayConfiguration_MerchantId, ProviderConfigurationInput_AmazonPayConfiguration_StoreId, ProviderConfigurationInput_PayPalConfiguration_ClientId, ProviderConfigurationInput_PayPalConfiguration_ClientSecret, ProviderConfigurationInput_PayPalConfiguration_ClientSecretConfig_JsonKey, ProviderConfigurationInput_PayPalConfiguration_ClientSecretConfig_SecretId, ProviderConfigurationInput_PayPalConfiguration_ClientSecretSource, ProviderConfigurationInput_PayPalConfiguration_Environment, ProviderConfigurationInput_StripeConfiguration_PublishableKey, ProviderConfigurationInput_StripeConfiguration_RestrictedKey, ProviderConfigurationInput_StripeConfiguration_RestrictedKeyConfig_JsonKey, ProviderConfigurationInput_StripeConfiguration_RestrictedKeyConfig_SecretId and ProviderConfigurationInput_StripeConfiguration_RestrictedKeySource.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter CpuConfiguration.
    * Modified cmdlet Update-BACCPaymentCredentialProvider: added parameters ProviderConfigurationInput_AmazonPayConfiguration_AmazonPayRegion, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationToken, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationTokenConfig_JsonKey, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationTokenConfig_SecretId, ProviderConfigurationInput_AmazonPayConfiguration_AuthorizationTokenSource, ProviderConfigurationInput_AmazonPayConfiguration_Environment, ProviderConfigurationInput_AmazonPayConfiguration_MerchantId, ProviderConfigurationInput_AmazonPayConfiguration_StoreId, ProviderConfigurationInput_PayPalConfiguration_ClientId, ProviderConfigurationInput_PayPalConfiguration_ClientSecret, ProviderConfigurationInput_PayPalConfiguration_ClientSecretConfig_JsonKey, ProviderConfigurationInput_PayPalConfiguration_ClientSecretConfig_SecretId, ProviderConfigurationInput_PayPalConfiguration_ClientSecretSource, ProviderConfigurationInput_PayPalConfiguration_Environment, ProviderConfigurationInput_StripeConfiguration_PublishableKey, ProviderConfigurationInput_StripeConfiguration_RestrictedKey, ProviderConfigurationInput_StripeConfiguration_RestrictedKeyConfig_JsonKey, ProviderConfigurationInput_StripeConfiguration_RestrictedKeyConfig_SecretId and ProviderConfigurationInput_StripeConfiguration_RestrictedKeySource.
  * Amazon Connect Customer Profiles
    * Added cmdlet Get-CPFIntentDefinition leveraging the GetIntentDefinition service API.
    * Added cmdlet Get-CPFIntentForProfileBatch leveraging the BatchGetIntentForProfile service API.
    * Added cmdlet Get-CPFIntentTypeList leveraging the ListIntentTypes service API.
    * Added cmdlet Remove-CPFIntentDefinition leveraging the DeleteIntentDefinition service API.
    * Added cmdlet Write-CPFIntentDefinition leveraging the PutIntentDefinition service API.
    * Modified cmdlet New-CPFEventTrigger: added parameters IntentFilterDefinition_Group and IntentFilterDefinition_LogicalOperator.
    * Modified cmdlet Update-CPFEventTrigger: added parameters IntentFilterDefinition_Group and IntentFilterDefinition_LogicalOperator.
  * Amazon Connect Service
    * Modified cmdlet New-CONNEvaluationForm: added parameter TargetConfiguration_AutomatedParticipantRole.
    * Modified cmdlet New-CONNTestCase: added parameters EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode, SyntheticCustomerConfiguration_Enabled, SyntheticCustomerConfiguration_Persona_CommunicationStyle, SyntheticCustomerConfiguration_Persona_Cooperativeness, SyntheticCustomerConfiguration_Persona_DomainKnowledge, SyntheticCustomerConfiguration_Persona_EmotionalState, SyntheticCustomerConfiguration_Persona_Language, SyntheticCustomerConfiguration_Persona_Name, SyntheticCustomerConfiguration_Persona_Voice, SyntheticCustomerConfiguration_Persona_VoiceEngine, SyntheticCustomerConfiguration_Scenario_ExpectedOutcome, SyntheticCustomerConfiguration_Scenario_Goal, SyntheticCustomerConfiguration_Scenario_InitialQuery, SyntheticCustomerConfiguration_Scenario_KnownInput, SyntheticCustomerConfiguration_Scenario_Name and SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn.
    * Modified cmdlet Start-CONNContactEvaluation: added parameters ContactParticipant_ContactParticipantId and ContactParticipant_ContactParticipantRole.
    * Modified cmdlet Update-CONNEvaluationForm: added parameter TargetConfiguration_AutomatedParticipantRole.
    * Modified cmdlet Update-CONNTestCase: added parameters EntryPoint_VoiceCallEntryPointParameters_TranscriptionLanguageCode, SyntheticCustomerConfiguration_Enabled, SyntheticCustomerConfiguration_Persona_CommunicationStyle, SyntheticCustomerConfiguration_Persona_Cooperativeness, SyntheticCustomerConfiguration_Persona_DomainKnowledge, SyntheticCustomerConfiguration_Persona_EmotionalState, SyntheticCustomerConfiguration_Persona_Language, SyntheticCustomerConfiguration_Persona_Name, SyntheticCustomerConfiguration_Persona_Voice, SyntheticCustomerConfiguration_Persona_VoiceEngine, SyntheticCustomerConfiguration_Scenario_ExpectedOutcome, SyntheticCustomerConfiguration_Scenario_Goal, SyntheticCustomerConfiguration_Scenario_InitialQuery, SyntheticCustomerConfiguration_Scenario_KnownInput, SyntheticCustomerConfiguration_Scenario_Name and SyntheticCustomerConfiguration_Scenario_StopConditions_MaxTurn.
  * Amazon Elastic Container Registry
    * Modified cmdlet New-ECRPullThroughCacheRule: added parameter UpstreamRoleArn.
    * Modified cmdlet Update-ECRPullThroughCacheRule: added parameter UpstreamRoleArn.
  * Amazon Elastic Container Registry Public
    * Added cmdlet Add-ECRPRepository leveraging the AssociateRepositories service API.
    * Added cmdlet Get-ECRPDownloadUrlForPublisherReport leveraging the GetDownloadUrlForPublisherReport service API.
    * Added cmdlet Get-ECRPEntitledImageDetail leveraging the DescribeEntitledImages service API.
    * Added cmdlet Get-ECRPEntitledImageTagDetail leveraging the DescribeEntitledImageTags service API.
    * Added cmdlet Get-ECRPEntitledRepositoryDetail leveraging the DescribeEntitledRepositories service API.
    * Added cmdlet Get-ECRPImageScanFindingDetail leveraging the DescribeImageScanFindings service API.
    * Added cmdlet Get-ECRPPremiumRepositoryCatalogData leveraging the GetPremiumRepositoryCatalogData service API.
    * Added cmdlet Get-ECRPPremiumRepositoryDetail leveraging the DescribePremiumRepositories service API.
    * Added cmdlet Get-ECRPPremiumRepositoryPolicy leveraging the GetPremiumRepositoryPolicy service API.
    * Added cmdlet Get-ECRPPublisherReportList leveraging the ListPublisherReports service API.
    * Added cmdlet New-ECRPPremiumRepository leveraging the CreatePremiumRepository service API.
    * Added cmdlet Remove-ECRPPremiumRepository leveraging the DeletePremiumRepository service API.
    * Added cmdlet Remove-ECRPPremiumRepositoryPolicy leveraging the DeletePremiumRepositoryPolicy service API.
    * Added cmdlet Set-ECRPImageStatus leveraging the SetImageStatus service API.
    * Added cmdlet Set-ECRPPremiumRepositoryPolicy leveraging the SetPremiumRepositoryPolicy service API.
    * Added cmdlet Set-ECRPRepositoryState leveraging the SetRepositoryState service API.
    * Added cmdlet Unregister-ECRPRepository leveraging the DisassociateRepositories service API.
    * Added cmdlet Write-ECRPPremiumRepositoryCatalogData leveraging the PutPremiumRepositoryCatalogData service API.
    * Added cmdlet Write-ECRPPremiumRepositoryProduct leveraging the PutPremiumRepositoryProducts service API.
    * Modified cmdlet Complete-ECRPLayerUpload: added parameter RepositoryType.
    * Modified cmdlet Get-ECRPImage: added parameter RepositoryType.
    * Modified cmdlet Get-ECRPImageTag: added parameter RepositoryType.
    * Modified cmdlet Get-ECRPLayerAvailabilityBatch: added parameter RepositoryType.
    * Modified cmdlet New-ECRPRepository: added parameter CatalogData_Category.
    * Modified cmdlet Remove-ECRPImageBatch: added parameter RepositoryType.
    * Modified cmdlet Send-ECRPLayerPart: added parameter RepositoryType.
    * Modified cmdlet Start-ECRPLayerUpload: added parameter RepositoryType.
    * Modified cmdlet Write-ECRPImage: added parameter RepositoryType.
    * Modified cmdlet Write-ECRPRegistryCatalogData: added parameters Description and LogoImageBlob.
    * Modified cmdlet Write-ECRPRepositoryCatalogData: added parameter CatalogData_Category.
  * Amazon Q Connect
    * Modified cmdlet New-QCAIAgent: added parameters Configuration_OrchestrationAIAgentConfiguration_ContextConfiguration_Entry and Configuration_OrchestrationAIAgentConfiguration_ContextConfiguration_MaxMergedContextCharacter.
    * Modified cmdlet Update-QCAIAgent: added parameters Configuration_OrchestrationAIAgentConfiguration_ContextConfiguration_Entry and Configuration_OrchestrationAIAgentConfiguration_ContextConfiguration_MaxMergedContextCharacter.
  * Amazon SageMaker Service
    * Added cmdlet Add-SMCandidate leveraging the AddCandidate service API.
    * Added cmdlet Get-SMCandidate leveraging the GetCandidate service API.
    * Added cmdlet Get-SMCandidateList leveraging the ListCandidates service API.
    * Added cmdlet Get-SMLeaderboard leveraging the GetLeaderboard service API.
    * Added cmdlet Get-SMLeaderboardList leveraging the ListLeaderboards service API.
    * Added cmdlet Get-SMModelMonitorConfig leveraging the GetModelMonitorConfig service API.
    * Added cmdlet Get-SMModelMonitorConfigList leveraging the ListModelMonitorConfigs service API.
    * Added cmdlet Get-SMModelMonitorExecution leveraging the GetModelMonitorExecution service API.
    * Added cmdlet Get-SMModelMonitorExecutionList leveraging the ListModelMonitorExecutions service API.
    * Added cmdlet New-SMLeaderboard leveraging the CreateLeaderboard service API.
    * Added cmdlet New-SMModelMonitorConfig leveraging the CreateModelMonitorConfig service API.
    * Added cmdlet Remove-SMCandidate leveraging the DeleteCandidate service API.
    * Added cmdlet Remove-SMLeaderboard leveraging the DeleteLeaderboard service API.
    * Added cmdlet Remove-SMModelMonitorConfig leveraging the DeleteModelMonitorConfig service API.
    * Added cmdlet Update-SMModelMonitorConfig leveraging the UpdateModelMonitorConfig service API.
    * Modified cmdlet Find-SMLineage: added parameter IncludeSource.
    * Modified cmdlet Get-SMProjectList: added parameter ProjectType.
    * Modified cmdlet New-SMEndpointConfig: added parameters TracingConfig_EnableTracing, TracingConfig_InitialSamplingPercentage, TracingConfig_KmsKeyId and TracingConfig_LargePayloadDeliveryS3Uri.
    * Modified cmdlet New-SMMlflowApp: added parameters AccessControlConfiguration_AdminPrincipalArn and AccessControlConfiguration_Status.
    * Modified cmdlet New-SMProject: added parameters ProjectConfig_LeaderboardArn and ProjectConfig_RepositoryConfig_CodeCommitConfig_RepositoryName.
    * Modified cmdlet Update-SMMlflowApp: added parameters AccessControlConfiguration_AdminPrincipalArn and AccessControlConfiguration_Status.
  * AWS CloudFormation
    * Modified cmdlet Get-CFNHookResult: added parameter HookCategory.

### 5.0.347 (2026-11-29 22:20Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.13.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Approve-EC2TransitGatewaySseConnectAttachment leveraging the AcceptTransitGatewaySseConnectAttachment service API.
    * Added cmdlet Deny-EC2TransitGatewaySseConnectAttachment leveraging the RejectTransitGatewaySseConnectAttachment service API.
    * Added cmdlet Get-EC2SecondaryNetworkAclAssociationDetail leveraging the DescribeSecondaryNetworkAclAssociations service API.
    * Added cmdlet Get-EC2SecondaryNetworkAclDetail leveraging the DescribeSecondaryNetworkAcls service API.
    * Added cmdlet Get-EC2SecondaryNetworkAclEntryDetail leveraging the DescribeSecondaryNetworkAclEntries service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayAllowedAdvertisementDetail leveraging the DescribeVirtualEdgeNetworkGatewayAllowedAdvertisements service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayDetail leveraging the DescribeVirtualEdgeNetworkGateways service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayRouteDetail leveraging the DescribeVirtualEdgeNetworkGatewayRoutes service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayRouteTableAssociationDetail leveraging the DescribeVirtualEdgeNetworkGatewayRouteTableAssociations service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayRouteTableDetail leveraging the DescribeVirtualEdgeNetworkGatewayRouteTables service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayRouteTableFibDetail leveraging the DescribeVirtualEdgeNetworkGatewayRouteTableFib service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkGatewayRouteTableRibDetail leveraging the DescribeVirtualEdgeNetworkGatewayRouteTableRib service API.
    * Added cmdlet Get-EC2VirtualEdgeNetworkRouteServerPeerDetail leveraging the DescribeVirtualEdgeNetworkRouteServerPeers service API.
    * Added cmdlet New-EC2SecondaryNetworkAcl leveraging the CreateSecondaryNetworkAcl service API.
    * Added cmdlet New-EC2SecondaryNetworkAclAssociation leveraging the CreateSecondaryNetworkAclAssociation service API.
    * Added cmdlet New-EC2SecondaryNetworkAclEntry leveraging the CreateSecondaryNetworkAclEntries service API.
    * Added cmdlet New-EC2VirtualEdgeNetworkGateway leveraging the CreateVirtualEdgeNetworkGateway service API.
    * Added cmdlet New-EC2VirtualEdgeNetworkGatewayAllowedAdvertisement leveraging the CreateVirtualEdgeNetworkGatewayAllowedAdvertisement service API.
    * Added cmdlet New-EC2VirtualEdgeNetworkGatewayRoute leveraging the CreateVirtualEdgeNetworkGatewayRoutes service API.
    * Added cmdlet New-EC2VirtualEdgeNetworkGatewayRouteTable leveraging the CreateVirtualEdgeNetworkGatewayRouteTable service API.
    * Added cmdlet New-EC2VirtualEdgeNetworkGatewayRouteTableAssociation leveraging the CreateVirtualEdgeNetworkGatewayRouteTableAssociation service API.
    * Added cmdlet New-EC2VirtualEdgeNetworkRouteServerPeer leveraging the CreateVirtualEdgeNetworkRouteServerPeer service API.
    * Added cmdlet Remove-EC2SecondaryNetworkAcl leveraging the DeleteSecondaryNetworkAcl service API.
    * Added cmdlet Remove-EC2SecondaryNetworkAclAssociation leveraging the DeleteSecondaryNetworkAclAssociation service API.
    * Added cmdlet Remove-EC2SecondaryNetworkAclEntry leveraging the DeleteSecondaryNetworkAclEntries service API.
    * Added cmdlet Remove-EC2VirtualEdgeNetworkGateway leveraging the DeleteVirtualEdgeNetworkGateway service API.
    * Added cmdlet Remove-EC2VirtualEdgeNetworkGatewayAllowedAdvertisement leveraging the DeleteVirtualEdgeNetworkGatewayAllowedAdvertisement service API.
    * Added cmdlet Remove-EC2VirtualEdgeNetworkGatewayRoute leveraging the DeleteVirtualEdgeNetworkGatewayRoutes service API.
    * Added cmdlet Remove-EC2VirtualEdgeNetworkGatewayRouteTable leveraging the DeleteVirtualEdgeNetworkGatewayRouteTable service API.
    * Added cmdlet Remove-EC2VirtualEdgeNetworkGatewayRouteTableAssociation leveraging the DeleteVirtualEdgeNetworkGatewayRouteTableAssociation service API.
    * Added cmdlet Remove-EC2VirtualEdgeNetworkRouteServerPeer leveraging the DeleteVirtualEdgeNetworkRouteServerPeer service API.
    * Modified cmdlet New-EC2SecondaryNetwork: added parameters AvailabilityZone, AvailabilityZoneId, DefaultNativeVlan and VlanMode.
    * Modified cmdlet New-EC2SecondarySubnet: added parameter Ipv6CidrBlock.
  * Amazon Elastic File System
    * Added cmdlet New-EFSMountSession leveraging the CreateMountSession service API.
  * Amazon EMR
    * Added cmdlet Get-EMRSystemTablesConfiguration leveraging the GetSystemTablesConfiguration service API.
    * Added cmdlet Write-EMRSystemTablesConfiguration leveraging the PutSystemTablesConfiguration service API.
  * Amazon Redshift
    * Added cmdlet Edit-RSAccountAttribute leveraging the ModifyAccountAttributes service API.
    * Modified cmdlet Edit-RSCluster: added parameters IdentityConfiguration_IdentityFederation_Inherited, IdentityConfiguration_IdentityFederation_Mode, IdentityConfiguration_SystemRolesFederation_Inherited and IdentityConfiguration_SystemRolesFederation_Role.
    * Modified cmdlet New-RSCluster: added parameters IdentityConfiguration_IdentityFederation_Inherited, IdentityConfiguration_IdentityFederation_Mode, IdentityConfiguration_SystemRolesFederation_Inherited and IdentityConfiguration_SystemRolesFederation_Role.
    * Modified cmdlet Restore-RSFromClusterSnapshot: added parameters IdentityConfiguration_IdentityFederation_Inherited, IdentityConfiguration_IdentityFederation_Mode, IdentityConfiguration_SystemRolesFederation_Inherited and IdentityConfiguration_SystemRolesFederation_Role.
  * Amazon S3 Files
    * Added cmdlet New-S3FMountSession leveraging the CreateMountSession service API.
  * Amazon S3 Tables
    * Added cmdlet Get-S3TChannel leveraging the GetChannel service API.
    * Added cmdlet Get-S3TStorageLensConfiguration leveraging the GetStorageLensConfiguration service API.
    * Added cmdlet Get-S3TStorageLensConfigurationList leveraging the ListStorageLensConfigurations service API.
    * Added cmdlet Remove-S3TStorageLensConfiguration leveraging the DeleteStorageLensConfiguration service API.
    * Added cmdlet Write-S3TRow leveraging the PutRows service API.
    * Added cmdlet Write-S3TStorageLensConfiguration leveraging the PutStorageLensConfiguration service API.
  * Amazon Simple Storage Service
    * Added cmdlet Get-S3BucketDefaultStorageClass leveraging the GetBucketDefaultStorageClass service API.
    * Added cmdlet Write-S3BucketDefaultStorageClass leveraging the PutBucketDefaultStorageClass service API.
    * Modified cmdlet Get-S3PreSignedURL: added parameters PartNumber and UploadId.
  * Amazon WorkSpaces
    * Added cmdlet Get-WKSAccountModelList leveraging the ListAccountModels service API.
    * Added cmdlet Get-WKSAgentEnforcedPolicyBatch leveraging the BatchGetAgentEnforcedPolicy service API.
    * Added cmdlet Get-WKSAgentEnforcedPolicyList leveraging the ListAgentEnforcedPolicies service API.
    * Added cmdlet Get-WKSAgenticAccountSetup leveraging the GetAgenticAccountSetup service API.
    * Added cmdlet Get-WKSAgenticConnectorBatch leveraging the BatchGetAgenticConnector service API.
    * Added cmdlet Get-WKSAgenticConnectorList leveraging the ListAgenticConnectors service API.
    * Added cmdlet Get-WKSAgenticContext leveraging the GetAgenticContext service API.
    * Added cmdlet Get-WKSAgenticContextList leveraging the ListAgenticContexts service API.
    * Added cmdlet Get-WKSAgenticContextMetadataBatch leveraging the BatchGetAgenticContextMetadata service API.
    * Added cmdlet Get-WKSAgenticPersonaConfigurationBatch leveraging the BatchGetAgenticPersonaConfiguration service API.
    * Added cmdlet Get-WKSAgenticPersonaConfigurationList leveraging the ListAgenticPersonaConfigurations service API.
    * Added cmdlet Get-WKSAgenticWorkspaceConfiguration leveraging the GetAgenticWorkspaceConfiguration service API.
    * Added cmdlet Get-WKSAgentRuntimeBatch leveraging the BatchGetAgentRuntime service API.
    * Added cmdlet Get-WKSModelBatch leveraging the BatchGetModel service API.
    * Added cmdlet Get-WKSSupportedModelList leveraging the ListSupportedModels service API.
    * Added cmdlet Get-WKSWorkspaceEnforcedPolicyBatch leveraging the BatchGetWorkspaceEnforcedPolicy service API.
    * Added cmdlet Get-WKSWorkspaceEnforcedPolicyList leveraging the ListWorkspaceEnforcedPolicies service API.
    * Added cmdlet New-WKSAgentEnforcedPolicy leveraging the CreateAgentEnforcedPolicy service API.
    * Added cmdlet New-WKSAgenticContext leveraging the CreateAgenticContext service API.
    * Added cmdlet New-WKSAgenticPersonaConfiguration leveraging the CreateAgenticPersonaConfiguration service API.
    * Added cmdlet New-WKSWorkspaceEnforcedPolicy leveraging the CreateWorkspaceEnforcedPolicy service API.
    * Added cmdlet Register-WKSAccountModel leveraging the AssociateAccountModels service API.
    * Added cmdlet Register-WKSAgentEnforcedPolicy leveraging the AssociateAgentEnforcedPolicy service API.
    * Added cmdlet Register-WKSWorkspaceAgenticConnector leveraging the AssociateWorkspaceAgenticConnectors service API.
    * Added cmdlet Register-WKSWorkspaceAgenticContext leveraging the AssociateWorkspaceAgenticContexts service API.
    * Added cmdlet Register-WKSWorkspaceEnforcedPolicy leveraging the AssociateWorkspaceEnforcedPolicy service API.
    * Added cmdlet Register-WKSWorkspaceModel leveraging the AssociateWorkspaceModels service API.
    * Added cmdlet Remove-WKSAgentEnforcedPolicy leveraging the DeleteAgentEnforcedPolicy service API.
    * Added cmdlet Remove-WKSAgenticContext leveraging the DeleteAgenticContext service API.
    * Added cmdlet Remove-WKSAgenticPersonaConfiguration leveraging the DeleteAgenticPersonaConfiguration service API.
    * Added cmdlet Remove-WKSWorkspaceEnforcedPolicy leveraging the DeleteWorkspaceEnforcedPolicy service API.
    * Added cmdlet Start-WKSAgenticAccountSetup leveraging the StartAgenticAccountSetup service API.
    * Added cmdlet Unregister-WKSAccountModel leveraging the DisassociateAccountModels service API.
    * Added cmdlet Unregister-WKSWorkspaceAgenticConnector leveraging the DisassociateWorkspaceAgenticConnectors service API.
    * Added cmdlet Unregister-WKSWorkspaceAgenticContext leveraging the DisassociateWorkspaceAgenticContexts service API.
    * Added cmdlet Unregister-WKSWorkspaceModel leveraging the DisassociateWorkspaceModels service API.
    * Added cmdlet Update-WKSAgenticConnectorActivationStatus leveraging the UpdateAgenticConnectorActivationStatus service API.
  * AmazonMWAAServerless
    * Modified cmdlet New-MWAASWorkflow: added parameter OnBehalfOf.
    * Modified cmdlet Update-MWAASWorkflow: added parameter OnBehalfOf.
  * AWS App Monetization. Added cmdlets to support the service. Cmdlets for the service have the noun prefix APPM and can be listed using the command 'Get-AWSCmdletName -Service APPM'.
  * AWS AppConfig Cloud Extension. Added cmdlets to support the service. Cmdlets for the service have the noun prefix APPCE and can be listed using the command 'Get-AWSCmdletName -Service APPCE'.
  * AWS Backup
    * Added cmdlet New-BAKLocalBackupVault leveraging the CreateLocalBackupVault service API.
    * Modified cmdlet Write-BAKBackupVaultNotification: added parameters ReportsInS3_BucketName, ReportsInS3_ExpectedBucketOwner, ReportsInS3_KeyPrefix and ReportsInS3_ResourceType.
  * AWS Backup External. Added cmdlets to support the service. Cmdlets for the service have the noun prefix BAKX and can be listed using the command 'Get-AWSCmdletName -Service BAKX'.
  * AWS Certificate Manager
    * Added cmdlet Get-ACMInventoryConfiguration leveraging the GetInventoryConfiguration service API.
    * Added cmdlet Get-ACMInventoryFindingList leveraging the ListInventoryFindings service API.
    * Added cmdlet Get-ACMInventoryInsight leveraging the GetInventoryInsights service API.
    * Added cmdlet Get-ACMInventoryRelatedResourceList leveraging the ListInventoryRelatedResources service API.
    * Added cmdlet Get-ACMInventoryUsageList leveraging the ListInventoryUsages service API.
    * Added cmdlet Invoke-ACMMemberCertificateRenewal leveraging the RenewMemberCertificate service API.
    * Added cmdlet Remove-ACMMemberCertificate leveraging the DeleteMemberCertificate service API.
    * Added cmdlet Remove-ACMMemberCertificateAuthority leveraging the DeleteMemberCertificateAuthority service API.
    * Added cmdlet Restore-ACMMemberCertificateAuthority leveraging the RestoreMemberCertificateAuthority service API.
    * Added cmdlet Revoke-ACMMemberCertificate leveraging the RevokeMemberCertificate service API.
    * Added cmdlet Revoke-ACMMemberIssuedCertificate leveraging the RevokeMemberIssuedCertificate service API.
    * Added cmdlet Search-ACMInventory leveraging the SearchInventory service API.
    * Added cmdlet Update-ACMMemberCertificateAuthority leveraging the UpdateMemberCertificateAuthority service API.
    * Added cmdlet Update-ACMMemberCertificateOption leveraging the UpdateMemberCertificateOptions service API.
    * Added cmdlet Write-ACMInventoryConfiguration leveraging the PutInventoryConfiguration service API.
  * AWS Cloud Extensions. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CEXT and can be listed using the command 'Get-AWSCmdletName -Service CEXT'.
  * AWS Glue
    * Added cmdlet Get-GLUECatalogDiscovery leveraging the GetCatalogDiscovery service API.
    * Added cmdlet Get-GLUELineageNode leveraging the GetLineageNode service API.
    * Added cmdlet Get-GLUESystemTable leveraging the GetSystemTable service API.
    * Added cmdlet Send-GLUELineageEvent leveraging the PostLineageEvent service API.
    * Added cmdlet Update-GLUESystemTable leveraging the UpdateSystemTable service API.
    * Added cmdlet Write-GLUECatalogDiscovery leveraging the PutCatalogDiscovery service API.
    * Modified cmdlet New-GLUECatalog: added parameters CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_CrawlerArn, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Error_ErrorCode, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Error_ErrorMessage, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Status, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_RefreshIntervalMinute, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_Status, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_CrawlerArn, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Error_ErrorCode, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Error_ErrorMessage, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Status, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_RefreshIntervalMinute, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_Status and CatalogInput_FederatedCatalog_SyncConfiguration_RoleArn.
    * Modified cmdlet Test-GLUEConnection: added parameters TestConnectionInput_AuthenticationConfiguration_CredentialBrokerProperties_CredentialProviderArn, TestConnectionInput_AuthenticationConfiguration_CredentialBrokerProperties_OAuth2GrantType and TestConnectionInput_AuthenticationConfiguration_CredentialBrokerProperties_Scope.
    * Modified cmdlet Update-GLUECatalog: added parameters CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_CrawlerArn, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Error_ErrorCode, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Error_ErrorMessage, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Status, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_RefreshIntervalMinute, CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_Status, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_CrawlerArn, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Error_ErrorCode, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Error_ErrorMessage, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Status, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_RefreshIntervalMinute, CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_Status and CatalogInput_FederatedCatalog_SyncConfiguration_RoleArn.
    * Modified cmdlet Write-GLUEDataCatalogExportConfiguration: added parameters DataQuality_S3TablesExport and Lineage_S3TablesExport.
  * AWS IAM CredentialBroker. Added cmdlets to support the service. Cmdlets for the service have the noun prefix IAMCR and can be listed using the command 'Get-AWSCmdletName -Service IAMCR'.
  * AWS IAM CredentialBroker Control. Added cmdlets to support the service. Cmdlets for the service have the noun prefix IAMCB and can be listed using the command 'Get-AWSCmdletName -Service IAMCB'.
  * AWS Network Manager
    * Added cmdlet Get-NMGRSseConnect leveraging the GetSseConnect service API.
    * Added cmdlet Get-NMGRSseConnectAttachment leveraging the GetSseConnectAttachment service API.
    * Added cmdlet Get-NMGRSseConnectList leveraging the ListSseConnects service API.
    * Added cmdlet Get-NMGRSseConnectRoute leveraging the GetSseConnectRoutes service API.
    * Added cmdlet Get-NMGRSseConnectTransitGatewayAttachment leveraging the GetSseConnectTransitGatewayAttachment service API.
    * Added cmdlet Get-NMGRSseConnectTransitGatewayAttachmentList leveraging the ListSseConnectTransitGatewayAttachments service API.
    * Added cmdlet Get-NMGRSSERegionList leveraging the ListSSERegions service API.
    * Added cmdlet New-NMGRSseConnect leveraging the CreateSseConnect service API.
    * Added cmdlet New-NMGRSseConnectAttachment leveraging the CreateSseConnectAttachment service API.
    * Added cmdlet New-NMGRSseConnectTransitGatewayAttachment leveraging the CreateSseConnectTransitGatewayAttachment service API.
    * Added cmdlet Remove-NMGRSseConnect leveraging the DeleteSseConnect service API.
    * Added cmdlet Remove-NMGRSseConnectTransitGatewayAttachment leveraging the DeleteSseConnectTransitGatewayAttachment service API.
    * Added cmdlet Update-NMGRSseConnect leveraging the UpdateSseConnect service API.
  * CloudWatch Omni
    * Added cmdlet Complete-CWOMExperimentRun leveraging the CompleteExperimentRun service API.
    * Added cmdlet Get-CWOMAnomalyList leveraging the ListAnomalies service API.
    * Added cmdlet Get-CWOMExperiment leveraging the GetExperiment service API.
    * Added cmdlet Get-CWOMExperimentList leveraging the ListExperiments service API.
    * Added cmdlet Get-CWOMExperimentRun leveraging the GetExperimentRun service API.
    * Added cmdlet Get-CWOMExperimentRunList leveraging the ListExperimentRuns service API.
    * Added cmdlet Get-CWOMLookup leveraging the GetLookup service API.
    * Added cmdlet Get-CWOMLookupData leveraging the GetLookupData service API.
    * Added cmdlet Get-CWOMLookupList leveraging the ListLookups service API.
    * Added cmdlet Get-CWOMObservationList leveraging the ListObservations service API.
    * Added cmdlet Get-CWOMOmniSlo leveraging the GetOmniSlo service API.
    * Added cmdlet Get-CWOMOmniSloList leveraging the ListOmniSlos service API.
    * Added cmdlet Get-CWOMOmniSloReportBatch leveraging the BatchGetOmniSloReport service API.
    * Added cmdlet New-CWOMExperiment leveraging the CreateExperiment service API.
    * Added cmdlet New-CWOMLookup leveraging the CreateLookup service API.
    * Added cmdlet New-CWOMOmniSlo leveraging the CreateOmniSlo service API.
    * Added cmdlet New-CWOMProvisioningRolesForOrganization leveraging the CreateProvisioningRolesForOrganization service API.
    * Added cmdlet Remove-CWOMExperiment leveraging the DeleteExperiment service API.
    * Added cmdlet Remove-CWOMExperimentRun leveraging the DeleteExperimentRun service API.
    * Added cmdlet Remove-CWOMLookup leveraging the DeleteLookup service API.
    * Added cmdlet Remove-CWOMOmniSlo leveraging the DeleteOmniSlo service API.
    * Added cmdlet Start-CWOMExperimentRun leveraging the StartExperimentRun service API.
    * Added cmdlet Stop-CWOMExperimentRun leveraging the StopExperimentRun service API.
    * Added cmdlet Submit-CWOMFeedback leveraging the SubmitFeedback service API.
    * Added cmdlet Update-CWOMExperiment leveraging the UpdateExperiment service API.
    * Added cmdlet Update-CWOMLookup leveraging the UpdateLookup service API.
    * Added cmdlet Update-CWOMOmniSlo leveraging the UpdateOmniSlo service API.
    * Added cmdlet Write-CWOMExperimentRunResult leveraging the PutExperimentRunResults service API.
    * Modified cmdlet Get-CWOMAlertList: added parameter FilterCriteria_SloId.
    * Modified cmdlet New-CWOMAlert: added parameters Rule_SloRule_Condition_BurnRate_CriticalThreshold, Rule_SloRule_Condition_BurnRate_ShortWindowMinute, Rule_SloRule_Condition_BurnRate_WarningThreshold, Rule_SloRule_Condition_BurnRate_WindowMinute, Rule_SloRule_Condition_ErrorBudget_CriticalThreshold, Rule_SloRule_Condition_ErrorBudget_WarningThreshold, Rule_SloRule_Evaluation_IntervalSecond, Rule_SloRule_Evaluation_PendingDurationSecond, Rule_SloRule_Evaluation_RecoveryDurationSecond, Rule_SloRule_NoData_TreatAs and Rule_SloRule_SloId.
    * Modified cmdlet New-CWOMDomain: added parameter IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled.
    * Modified cmdlet New-CWOMDomainForOrganization: added parameter IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled.
    * Modified cmdlet New-CWOMSpace: added parameter IdentityCenterConfiguration_Region.
    * Modified cmdlet Update-CWOMAlert: added parameters Rule_SloRule_Condition_BurnRate_CriticalThreshold, Rule_SloRule_Condition_BurnRate_ShortWindowMinute, Rule_SloRule_Condition_BurnRate_WarningThreshold, Rule_SloRule_Condition_BurnRate_WindowMinute, Rule_SloRule_Condition_ErrorBudget_CriticalThreshold, Rule_SloRule_Condition_ErrorBudget_WarningThreshold, Rule_SloRule_Evaluation_IntervalSecond, Rule_SloRule_Evaluation_PendingDurationSecond, Rule_SloRule_Evaluation_RecoveryDurationSecond, Rule_SloRule_NoData_TreatAs and Rule_SloRule_SloId.
    * Modified cmdlet Update-CWOMDomain: added parameter IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled.
    * Modified cmdlet Update-CWOMDomainForOrganization: added parameter IdentityProviderConfiguration_IdentityCenterConfiguration_CrossRegionConfiguration_Enabled.
    * Modified cmdlet Update-CWOMSpace: added parameter IdentityCenterConfiguration_Region.
    * Modified cmdlet Write-CWOMIntelligenceConfiguration: added parameters AutoInvestigation, IntelligenceEnabled and NotificationTarget.
  * Redshift Serverless
    * Modified cmdlet New-RSSNamespace: added parameters IdentityConfiguration_IdentityFederation_Inherited, IdentityConfiguration_IdentityFederation_Mode, IdentityConfiguration_SystemRolesFederation_Inherited and IdentityConfiguration_SystemRolesFederation_Role.
    * Modified cmdlet Update-RSSNamespace: added parameters IdentityConfiguration_IdentityFederation_Inherited, IdentityConfiguration_IdentityFederation_Mode, IdentityConfiguration_SystemRolesFederation_Inherited and IdentityConfiguration_SystemRolesFederation_Role.
  * Get-S3PreSignedURL now supports the GetPart operation. Setting both UploadId and PartNumber with a Verb of GET produces a url that reads a part of an in-progress multipart upload. With a Verb of PUT the same pair produces an UploadPart url, and UploadId without PartNumber produces a ListParts url, so existing urls are unchanged.

### 5.0.346 (2026-11-27 20:02Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.12.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch
    * Modified cmdlet Start-CWOTelEnrichment: added parameter EnableTagEnrichment.
    * Modified cmdlet Update-CWOTelEnrichment: added parameter EnableTagEnrichment.
  * Amazon Elasticsearch Service
    * Modified cmdlet New-ESDomain: added parameters CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_Enabled, CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_KmsKeyArn and CatalogOptions_Enabled.
    * Modified cmdlet Update-ESDomainConfig: added parameters CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_Enabled, CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_KmsKeyArn and CatalogOptions_Enabled.
  * Amazon Neptune Graph
    * Modified cmdlet New-NEPTGGraph: added parameters ComputeConfiguration_GraphSession_MinMemory and ComputeConfiguration_ProvisionedGraph_Memory.
    * Modified cmdlet Restore-NEPTGGraphFromSnapshot: added parameters ComputeConfiguration_GraphSession_MinMemory and ComputeConfiguration_ProvisionedGraph_Memory.
    * Modified cmdlet Update-NEPTGGraph: added parameters ComputeConfiguration_GraphSession_MinMemory and ComputeConfiguration_ProvisionedGraph_Memory.
  * Amazon OpenSearch Service
    * Modified cmdlet New-OSDomain: added parameters CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_Enabled, CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_KmsKeyArn and CatalogOptions_Enabled.
    * Modified cmdlet Update-OSDomainConfig: added parameters CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_Enabled, CatalogOptions_Catalog_ServiceManagedS3Tables_EncryptionConfiguration_KmsKeyArn and CatalogOptions_Enabled.
  * Amazon Relational Database Service
    * Modified cmdlet Remove-RDSDBCluster: added parameter DeleteDBInstance.

### 5.0.345 (2026-11-25 19:58Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.11.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Elastic Load Balancing for Envoy. Added cmdlets to support the service. Cmdlets for the service have the noun prefix ELBP and can be listed using the command 'Get-AWSCmdletName -Service ELBP'.

### 5.0.344 (2026-11-24 20:00Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.10.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore
    * Modified cmdlet Invoke-BACWebSearch: added parameter UserLocation_Country.
  * Cmdlets that run in a PowerShell remoting or job session now write a warning, once per cmdlet per session, when their output contains values the service marks sensitive. The session that receives the output hides those values from display only if it has imported the AWS Tools for PowerShell modules. Cmdlet output is unchanged. To silence the warning, use -WarningAction SilentlyContinue.
  * The text shown in place of a sensitive value changed from `*** sensitive data redacted from host ***` to `*** sensitive data hidden from display ***`. Scripts that match the old text need to be updated.

### 5.0.343 (2026-11-23 21:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.9.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon FSx
    * Added cmdlet Get-FSXClusterPeerDetail leveraging the DescribeClusterPeers service API.
    * Added cmdlet Get-FSXSnapmirrorPolicyDetail leveraging the DescribeSnapmirrorPolicies service API.
    * Added cmdlet Get-FSXSnapmirrorRelationshipDetail leveraging the DescribeSnapmirrorRelationships service API.
    * Added cmdlet Get-FSXSnapshotPolicyDetail leveraging the DescribeSnapshotPolicies service API.
    * Added cmdlet Get-FSXStorageVirtualMachinePeerDetail leveraging the DescribeStorageVirtualMachinePeers service API.
    * Added cmdlet New-FSXClusterPeer leveraging the CreateClusterPeer service API.
    * Added cmdlet New-FSXSnapmirrorPolicy leveraging the CreateSnapmirrorPolicy service API.
    * Added cmdlet New-FSXSnapmirrorRelationship leveraging the CreateSnapmirrorRelationship service API.
    * Added cmdlet New-FSXSnapshotPolicy leveraging the CreateSnapshotPolicy service API.
    * Added cmdlet New-FSXStorageVirtualMachinePeer leveraging the CreateStorageVirtualMachinePeer service API.
    * Added cmdlet Remove-FSXClusterPeer leveraging the DeleteClusterPeer service API.
    * Added cmdlet Remove-FSXSnapmirrorPolicy leveraging the DeleteSnapmirrorPolicy service API.
    * Added cmdlet Remove-FSXSnapmirrorRelationship leveraging the DeleteSnapmirrorRelationship service API.
    * Added cmdlet Remove-FSXSnapshotPolicy leveraging the DeleteSnapshotPolicy service API.
    * Added cmdlet Remove-FSXStorageVirtualMachinePeer leveraging the DeleteStorageVirtualMachinePeer service API.
    * Added cmdlet Update-FSXClusterPeer leveraging the UpdateClusterPeer service API.
    * Added cmdlet Update-FSXSnapmirrorPolicy leveraging the UpdateSnapmirrorPolicy service API.
    * Added cmdlet Update-FSXSnapmirrorRelationship leveraging the UpdateSnapmirrorRelationship service API.
    * Added cmdlet Update-FSXSnapshotPolicy leveraging the UpdateSnapshotPolicy service API.
    * Added cmdlet Update-FSXStorageVirtualMachinePeer leveraging the UpdateStorageVirtualMachinePeer service API.
    * Modified cmdlet New-FSXSnapshot: added parameters OntapConfiguration_ExpiryTime, OntapConfiguration_SnaplockExpiryTime and OntapConfiguration_SnapmirrorLabel.
    * Modified cmdlet New-FSXVolume: added parameters OntapConfiguration_CloneConfiguration_ParentVolumeId and OntapConfiguration_CloneConfiguration_SnapshotId.
    * Modified cmdlet New-FSXVolumeFromBackup: added parameters OntapConfiguration_CloneConfiguration_ParentVolumeId and OntapConfiguration_CloneConfiguration_SnapshotId.
    * Modified cmdlet Update-FSXSnapshot: added parameters OntapConfiguration_ExpiryTime, OntapConfiguration_SnaplockExpiryTime and OntapConfiguration_SnapmirrorLabel.
    * Modified cmdlet Update-FSXVolume: added parameter OntapConfiguration_CloneConfiguration_SplitAction.

### 5.0.342 (2026-11-21 01:22Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.8.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon QuickSight
    * Added cmdlet Get-QSAccessControlApplicationDetail leveraging the DescribeAccessControlApplication service API.
    * Added cmdlet Get-QSAccessControlApplicationList leveraging the ListAccessControlApplications service API.
    * Added cmdlet Get-QSInboundConnectorApplicationAssociationList leveraging the ListInboundConnectorApplicationAssociations service API.
    * Added cmdlet Get-QSInboundConnectorDetail leveraging the DescribeInboundConnector service API.
    * Added cmdlet Get-QSInboundConnectorList leveraging the ListInboundConnectors service API.
    * Added cmdlet Get-QSKnowledgeBaseRefreshScheduleDetail leveraging the DescribeKnowledgeBaseRefreshSchedule service API.
    * Added cmdlet Get-QSKnowledgeBaseRefreshScheduleList leveraging the ListKnowledgeBaseRefreshSchedules service API.
    * Added cmdlet Get-QSPolicyAssignment leveraging the GetPolicyAssignment service API.
    * Added cmdlet Get-QSPrincipalsForPolicyList leveraging the ListPrincipalsForPolicy service API.
    * Added cmdlet New-QSAccessControlApplication leveraging the CreateAccessControlApplication service API.
    * Added cmdlet New-QSAccessControlApplicationSecret leveraging the CreateAccessControlApplicationSecret service API.
    * Added cmdlet New-QSInboundConnector leveraging the CreateInboundConnector service API.
    * Added cmdlet New-QSKnowledgeBaseRefreshSchedule leveraging the CreateKnowledgeBaseRefreshSchedule service API.
    * Added cmdlet Remove-QSAccessControlApplication leveraging the DeleteAccessControlApplication service API.
    * Added cmdlet Remove-QSAccessControlApplicationSecret leveraging the DeleteAccessControlApplicationSecret service API.
    * Added cmdlet Remove-QSInboundConnector leveraging the DeleteInboundConnector service API.
    * Added cmdlet Remove-QSKnowledgeBaseRefreshSchedule leveraging the DeleteKnowledgeBaseRefreshSchedule service API.
    * Added cmdlet Remove-QSPolicyAssignment leveraging the DeletePolicyAssignment service API.
    * Added cmdlet Remove-QSPolicyAssignmentByPolicyBatch leveraging the BatchDeletePolicyAssignmentByPolicy service API.
    * Added cmdlet Update-QSAccessControlApplication leveraging the UpdateAccessControlApplication service API.
    * Added cmdlet Update-QSAccessControlApplicationSecret leveraging the UpdateAccessControlApplicationSecret service API.
    * Added cmdlet Update-QSInboundConnector leveraging the UpdateInboundConnector service API.
    * Added cmdlet Update-QSInboundConnectorApplicationAssociation leveraging the UpdateInboundConnectorApplicationAssociations service API.
    * Added cmdlet Update-QSKnowledgeBaseRefreshSchedule leveraging the UpdateKnowledgeBaseRefreshSchedule service API.
    * Added cmdlet Write-QSPolicyAssignment leveraging the PutPolicyAssignment service API.
    * Added cmdlet Write-QSPolicyAssignmentByPolicyBatch leveraging the BatchPutPolicyAssignmentByPolicy service API.
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_CreateAndUpdateLocalMCPAction, Capabilities_LocalMCPAction and Capabilities_UseLocalMCPAction.
    * Modified cmdlet New-QSDataSet: added parameter UnmaterializedCalculatedColumn.
    * Modified cmdlet New-QSDataSource: added parameter DataSourceParameters_RedshiftParameters_FederatedCatalog.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_CreateAndUpdateLocalMCPAction, Capabilities_LocalMCPAction and Capabilities_UseLocalMCPAction.
    * Modified cmdlet Update-QSDataSet: added parameter UnmaterializedCalculatedColumn.
    * Modified cmdlet Update-QSDataSource: added parameter DataSourceParameters_RedshiftParameters_FederatedCatalog.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMCapacityReservationDetail leveraging the DescribeCapacityReservation service API.
    * Added cmdlet Get-SMCapacityReservationList leveraging the ListCapacityReservations service API.
    * Added cmdlet Get-SMCapacityReservationUsage leveraging the GetCapacityReservationUsage service API.
    * Added cmdlet Get-SMResourceAssociationDetail leveraging the DescribeResourceAssociations service API.

### 5.0.341 (2026-11-20 20:46Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.7.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Agent Discovery. Added cmdlets to support the service. Cmdlets for the service have the noun prefix AGDS and can be listed using the command 'Get-AWSCmdletName -Service AGDS'.
  * Agent Registry Control
    * Added cmdlet Add-AGRCPublisher leveraging the AssociatePublisher service API.
    * Added cmdlet Get-AGRCPublisher leveraging the GetPublisher service API.
    * Added cmdlet Get-AGRCPublisherAssociationList leveraging the ListPublisherAssociations service API.
    * Added cmdlet Get-AGRCPublisherList leveraging the ListPublishers service API.
    * Added cmdlet New-AGRCPublisher leveraging the CreatePublisher service API.
    * Added cmdlet Remove-AGRCPublisher leveraging the DeletePublisher service API.
    * Added cmdlet Test-AGRCPublisher leveraging the ValidatePublisher service API.
    * Added cmdlet Unregister-AGRCPublisher leveraging the DisassociatePublisher service API.
    * Added cmdlet Update-AGRCPublisherAssociationApprovalStatus leveraging the UpdatePublisherAssociationApprovalStatus service API.
    * Modified cmdlet New-AGRCRegistryRecord: added parameters Descriptors_SignatureAgentCard_AdditionalData_Category, Descriptors_SignatureAgentCard_Data, Descriptors_SignatureAgentCard_DataSchemaVersion, Descriptors_SignatureAgentCard_Source_FromUrl_CredentialProviderConfiguration and Descriptors_SignatureAgentCard_Source_FromUrl_Url.
    * Modified cmdlet Update-AGRCRegistryRecord: added parameters Descriptors_OptionalValue_SignatureAgentCard_OptionalValue_AdditionalData_OptionalValue_Category_OptionalValue, Descriptors_OptionalValue_SignatureAgentCard_OptionalValue_Data_OptionalValue, Descriptors_OptionalValue_SignatureAgentCard_OptionalValue_DataSchemaVersion_OptionalValue, Descriptors_OptionalValue_SignatureAgentCard_OptionalValue_Source_OptionalValue_FromUrl_CredentialProviderConfiguration and Descriptors_OptionalValue_SignatureAgentCard_OptionalValue_Source_OptionalValue_FromUrl_Url.
  * Amazon Bedrock
    * Added cmdlet Get-BDRAccountDataRetentionStorage leveraging the GetAccountDataRetentionStorage service API.
    * Added cmdlet Get-BDROrganizationDataRetentionStorage leveraging the GetOrganizationDataRetentionStorage service API.
    * Added cmdlet Get-BDRProject leveraging the GetProject service API.
    * Added cmdlet Get-BDRProjectDataRetentionStorage leveraging the GetProjectDataRetentionStorage service API.
    * Added cmdlet Get-BDRProjectList leveraging the ListProjects service API.
    * Added cmdlet Get-BDRTrustedAccessProgram leveraging the GetTrustedAccessProgram service API.
    * Added cmdlet Get-BDRTrustedAccessProgramAccountEnrollment leveraging the GetTrustedAccessProgramAccountEnrollment service API.
    * Added cmdlet Get-BDRTrustedAccessProgramList leveraging the ListTrustedAccessPrograms service API.
    * Added cmdlet Get-BDRTrustedAccessProgramOrganizationEnrollment leveraging the GetTrustedAccessProgramOrganizationEnrollment service API.
    * Added cmdlet Get-BDRTrustedAccessProgramProjectEnrollment leveraging the GetTrustedAccessProgramProjectEnrollment service API.
    * Added cmdlet New-BDRProject leveraging the CreateProject service API.
    * Added cmdlet Remove-BDRAccountDataRetentionStorage leveraging the DeleteAccountDataRetentionStorage service API.
    * Added cmdlet Remove-BDROrganizationDataRetentionStorage leveraging the DeleteOrganizationDataRetentionStorage service API.
    * Added cmdlet Remove-BDRProjectDataRetentionStorage leveraging the DeleteProjectDataRetentionStorage service API.
    * Added cmdlet Set-BDRProjectAsArchived leveraging the ArchiveProject service API.
    * Added cmdlet Start-BDRTrustedAccessProgramAccountApplication leveraging the StartTrustedAccessProgramAccountApplication service API.
    * Added cmdlet Start-BDRTrustedAccessProgramOrganizationApplication leveraging the StartTrustedAccessProgramOrganizationApplication service API.
    * Added cmdlet Start-BDRTrustedAccessProgramProjectApplication leveraging the StartTrustedAccessProgramProjectApplication service API.
    * Added cmdlet Update-BDRProject leveraging the UpdateProject service API.
    * Added cmdlet Write-BDRAccountDataRetentionStorage leveraging the PutAccountDataRetentionStorage service API.
    * Added cmdlet Write-BDROrganizationDataRetentionStorage leveraging the PutOrganizationDataRetentionStorage service API.
    * Added cmdlet Write-BDRProjectDataRetentionStorage leveraging the PutProjectDataRetentionStorage service API.
    * Added cmdlet Write-BDRTrustedAccessProgramAccountEnrollment leveraging the PutTrustedAccessProgramAccountEnrollment service API.
    * Added cmdlet Write-BDRTrustedAccessProgramOrganizationEnrollment leveraging the PutTrustedAccessProgramOrganizationEnrollment service API.
    * Added cmdlet Write-BDRTrustedAccessProgramProjectEnrollment leveraging the PutTrustedAccessProgramProjectEnrollment service API.
    * Modified cmdlet Get-BDRFoundationModel: added parameter ProjectIdentifier.
    * Modified cmdlet Get-BDRFoundationModelList: added parameter ProjectIdentifier.
    * Modified cmdlet Get-BDRInferenceProfile: added parameter ProjectIdentifier.
    * Modified cmdlet Get-BDRInferenceProfileList: added parameter ProjectIdentifier.
  * Amazon Bedrock Runtime
    * Modified cmdlet Invoke-BDRRConverse: added parameter ProjectIdentifier.
    * Modified cmdlet Invoke-BDRRConverseStream: added parameter ProjectIdentifier.
    * Modified cmdlet Invoke-BDRRModel: added parameter ProjectIdentifier.
    * Modified cmdlet Invoke-BDRRModelWithResponseStream: added parameter ProjectIdentifier.
  * Amazon DataZone
    * Added cmdlet Update-DZAssetOwner leveraging the UpdateAssetOwner service API.
    * Modified cmdlet Update-DZProject: added parameter ProjectProfileAction.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRun: added parameters ParametersUri and RequesterPaysEnabled.
    * Modified cmdlet Start-OMICSRunBatch: added parameter DefaultRunSetting_RequesterPaysEnabled.
  * Amazon Route 53
    * Added cmdlet Get-R53HostedZoneChangeBatch leveraging the GetHostedZoneChangeBatch service API.
    * Added cmdlet Get-R53HostedZoneChangeBatchList leveraging the ListHostedZoneChangeBatches service API.
    * Added cmdlet Get-R53ResourceRecordSetChangeList leveraging the ListResourceRecordSetChanges service API.
    * Added cmdlet Update-R53HostedZoneTier leveraging the UpdateHostedZoneTier service API.
    * Modified cmdlet New-R53HostedZone: added parameters ChangeGuardrail, EnablePublicDNSFallback and HostedZoneConfig_HostedZoneTier.
    * Modified cmdlet Update-R53HostedZoneFeature: added parameters ChangeGuardrail, DryRun and EnablePublicDNSFallback.
  * Amazon SageMaker Gateway Runtime. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SMGWR and can be listed using the command 'Get-AWSCmdletName -Service SMGWR'.
  * Amazon SageMaker Service
    * Added cmdlet Add-SMInferenceGateway leveraging the AddInferenceGateway service API.
    * Added cmdlet Get-SMGlobalInferenceGatewayDetail leveraging the DescribeGlobalInferenceGateway service API.
    * Added cmdlet Get-SMGlobalInferenceGatewayList leveraging the ListGlobalInferenceGateways service API.
    * Added cmdlet Get-SMInferenceGatewayList leveraging the ListInferenceGateways service API.
    * Added cmdlet Move-SMClusterNode leveraging the MoveClusterNodes service API.
    * Added cmdlet New-SMGlobalInferenceGateway leveraging the CreateGlobalInferenceGateway service API.
    * Added cmdlet Remove-SMGlobalInferenceGateway leveraging the DeleteGlobalInferenceGateway service API.
    * Added cmdlet Remove-SMInferenceGateway leveraging the RemoveInferenceGateway service API.
    * Added cmdlet Update-SMGlobalInferenceGateway leveraging the UpdateGlobalInferenceGateway service API.
  * Amazon Simple Systems Manager (SSM)
    * Modified cmdlet New-SSMDocument: added parameter CloudProvider.
    * Modified cmdlet Update-SSMDocument: added parameter CloudProvider.
  * Amazon Textract
    * Added cmdlet Get-TXTBlueprint leveraging the GetBlueprint service API.
    * Added cmdlet Get-TXTBlueprintList leveraging the ListBlueprints service API.
    * Added cmdlet Get-TXTDocumentInsight leveraging the GetDocumentInsights service API.
    * Added cmdlet Get-TXTProject leveraging the GetProject service API.
    * Added cmdlet Get-TXTProjectList leveraging the ListProjects service API.
    * Added cmdlet New-TXTBlueprint leveraging the CreateBlueprint service API.
    * Added cmdlet New-TXTBlueprintVersion leveraging the CreateBlueprintVersion service API.
    * Added cmdlet New-TXTProject leveraging the CreateProject service API.
    * Added cmdlet Remove-TXTBlueprint leveraging the DeleteBlueprint service API.
    * Added cmdlet Remove-TXTProject leveraging the DeleteProject service API.
    * Added cmdlet Start-TXTDocumentInsight leveraging the StartDocumentInsights service API.
    * Added cmdlet Update-TXTBlueprint leveraging the UpdateBlueprint service API.
    * Added cmdlet Update-TXTProject leveraging the UpdateProject service API.
  * Amazon Transcribe Service
    * Added cmdlet Invoke-TRSTranscribeAudio leveraging the TranscribeAudio service API.
  * APIPortal. Added cmdlets to support the service. Cmdlets for the service have the noun prefix APIP and can be listed using the command 'Get-AWSCmdletName -Service APIP'.
  * AWS Backup
    * Modified cmdlet Update-BAKRegionSetting: added parameter ResourceTypeOptInIncremental.
  * GLUE
    * [Breaking Change] Removed cmdlets Remove-GLUEAssetType and Write-GLUEAssetType.
    * [Breaking Change] Modified cmdlet Search-GLUEAsset: removed parameter FilterClause_AttributeFilter_Operator; added parameter FilterClause_AttributeFilter_Comparator.
    * [Breaking Change] Modified cmdlet Write-GLUEAttachment: removed parameter FormTypeId; added parameter FormTypeIdentifier.
  * AWS Marketplace Discovery
    * Added cmdlet Get-MKTDListingAttributeList leveraging the ListListingAttributes service API.
  * AWS Network Firewall
    * Modified cmdlet Get-NWFWFirewall: added parameter FirewallType.
    * Modified cmdlet Get-NWFWFirewallList: added parameter FirewallType.
    * Modified cmdlet Get-NWFWLoggingConfiguration: added parameter FirewallType.
    * Modified cmdlet Join-NWFWAvailabilityZone: added parameter FirewallType.
    * Modified cmdlet New-NWFWFirewall: added parameter IgwFirewallConfiguration_EnforcementMode.
    * Modified cmdlet Register-NWFWFirewallPolicy: added parameter FirewallType.
    * Modified cmdlet Remove-NWFWAvailabilityZone: added parameter FirewallType.
    * Modified cmdlet Remove-NWFWFirewall: added parameter FirewallType.
    * Modified cmdlet Update-NWFWFirewallAnalysisSetting: added parameter FirewallType.
    * Modified cmdlet Update-NWFWFirewallDeleteProtection: added parameter FirewallType.
    * Modified cmdlet Update-NWFWFirewallDescription: added parameter FirewallType.
    * Modified cmdlet Update-NWFWFirewallEncryptionConfiguration: added parameter FirewallType.
    * Modified cmdlet Update-NWFWFirewallPolicyChangeProtection: added parameter FirewallType.
    * Modified cmdlet Update-NWFWLoggingConfiguration: added parameter FirewallType.
  * AWS Network Security Manager Customer API
    * Added cmdlet Get-NSMEntityCoverageList leveraging the ListEntityCoverages service API.
    * Added cmdlet Get-NSMProtectedResourceCoverageList leveraging the ListProtectedResourceCoverages service API.
    * Modified cmdlet Get-NSMTemplateList: added parameter TemplateOwner.
    * Modified cmdlet New-NSMPolicy: added parameters PolicyConfiguration_IgwFirewallConfig_DefaultSubnetConnectivity and PolicyConfiguration_IgwFirewallConfig_SubnetConnectivityOverride.
    * Modified cmdlet New-NSMScope: added parameter SpecializedScopeType.
    * Modified cmdlet Update-NSMPolicy: added parameters PolicyConfiguration_IgwFirewallConfig_DefaultSubnetConnectivity and PolicyConfiguration_IgwFirewallConfig_SubnetConnectivityOverride.
  * AWS Parallel Computing Service
    * Modified cmdlet New-PCSComputeNodeGroup: added parameters InstanceHealthChecks_DeepHealthChecks_OnStart_Profile, InstanceHealthChecks_DeepHealthChecks_OnStart_RepairAction, InstanceHealthChecks_HealthMonitoring_Mode and InstanceHealthChecks_HealthMonitoring_RepairAction.
    * Modified cmdlet Update-PCSComputeNodeGroup: added parameters InstanceHealthChecks_DeepHealthChecks_OnStart_Profile, InstanceHealthChecks_DeepHealthChecks_OnStart_RepairAction, InstanceHealthChecks_HealthMonitoring_Mode and InstanceHealthChecks_HealthMonitoring_RepairAction.
  * AWS Payments. Added cmdlets to support the service. Cmdlets for the service have the noun prefix PAYM and can be listed using the command 'Get-AWSCmdletName -Service PAYM'.
  * AWS WAFV2
    * Added cmdlet Get-WAF2Event leveraging the GetEvent service API.
    * Added cmdlet Get-WAF2EventActor leveraging the GetEventActor service API.
    * Added cmdlet Get-WAF2EventActorList leveraging the ListEventActors service API.
    * Added cmdlet Get-WAF2EventList leveraging the ListEvents service API.
    * Added cmdlet Get-WAF2EventsByWebACLList leveraging the ListEventsByWebACL service API.
  * CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Source_SourceLogsConfiguration_CentralizeWithDataProtection.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Source_SourceLogsConfiguration_CentralizeWithDataProtection.
  * Compute Optimizer Automation
    * Added cmdlet Get-COAOrganizationalUnitList leveraging the ListOrganizationalUnits service API.
    * Added cmdlet Get-COAOrganizationEnrollmentConfigurationList leveraging the ListOrganizationEnrollmentConfigurations service API.
    * Added cmdlet Remove-COAOrganizationEnrollmentConfiguration leveraging the DeleteOrganizationEnrollmentConfiguration service API.
    * Added cmdlet Write-COAOrganizationEnrollmentConfiguration leveraging the PutOrganizationEnrollmentConfiguration service API.
    * Modified cmdlet Get-COAAutomationEventList: added parameter OrganizationalUnitId.
    * Modified cmdlet Get-COAAutomationEventSummaryList: added parameter OrganizationalUnitId.
    * Modified cmdlet Get-COAAutomationRulePreviewList: added parameters OrganizationScope_ExcludedAccountId, OrganizationScope_ExcludedOrganizationalUnitId and OrganizationScope_OrganizationalUnitId.
    * Modified cmdlet Get-COAAutomationRulePreviewSummaryList: added parameters OrganizationScope_ExcludedAccountId, OrganizationScope_ExcludedOrganizationalUnitId and OrganizationScope_OrganizationalUnitId.
    * Modified cmdlet Get-COARecommendedActionList: added parameter OrganizationalUnitId.
    * Modified cmdlet Get-COARecommendedActionSummaryList: added parameter OrganizationalUnitId.
    * Modified cmdlet New-COAAutomationRule: added parameters OrganizationConfiguration_ExcludedAccountId, OrganizationConfiguration_ExcludedOrganizationalUnitId and OrganizationConfiguration_OrganizationalUnitId.
    * Modified cmdlet Update-COAAutomationRule: added parameters OrganizationConfiguration_ExcludedAccountId, OrganizationConfiguration_ExcludedOrganizationalUnitId and OrganizationConfiguration_OrganizationalUnitId.
  * Lambda MicroVMs
    * Modified cmdlet Invoke-LMVM2MicrovmRun: added parameter KmsKeyIdentifier.
    * Modified cmdlet New-LMVM2MicrovmImage: added parameter KmsKeyIdentifier.
    * Modified cmdlet Update-LMVM2MicrovmImage: added parameter KmsKeyIdentifier.
  * odb
    * Added cmdlet Get-ODBAutonomousDatabaseRefreshableCloneList leveraging the ListAutonomousDatabaseRefreshableClones service API.
    * Added cmdlet Start-ODBAutonomousDatabaseRefresh leveraging the StartAutonomousDatabaseRefresh service API.
  * Partner Central Channel API
    * Added cmdlet Get-PCCChannelContract leveraging the GetChannelContract service API.
    * Added cmdlet Get-PCCChannelContractList leveraging the ListChannelContracts service API.
    * Added cmdlet New-PCCChannelContract leveraging the CreateChannelContract service API.
    * Added cmdlet Stop-PCCChannelContract leveraging the CancelChannelContract service API.
    * Modified cmdlet Get-PCCProgramManagementAccountList: added parameter Type.
    * Modified cmdlet New-PCCProgramManagementAccount: added parameter Type.
    * Modified cmdlet New-PCCRelationship: added parameters AccountScope and StartDate.
  * Tax Settings
    * Modified cmdlet Write-TSATaxRegistration: added parameters TaxRegistrationEntry_AdditionalTaxInformation_NewZealandAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_NorwayAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_NorwayAdditionalInfo_TaxRegistrationNumberType, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_EmiratesId, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_TaxRegistrationNumberType, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_TradeLicenseNumber and TaxRegistrationEntry_AdditionalTaxInformation_VietnamAdditionalInfo_VatCreditMethod.
    * Modified cmdlet Write-TSATaxRegistrationBatch: added parameters TaxRegistrationEntry_AdditionalTaxInformation_NewZealandAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_NorwayAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_NorwayAdditionalInfo_TaxRegistrationNumberType, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_EmiratesId, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_TaxRegistrationNumberType, TaxRegistrationEntry_AdditionalTaxInformation_UnitedArabEmiratesAdditionalInfo_TradeLicenseNumber and TaxRegistrationEntry_AdditionalTaxInformation_VietnamAdditionalInfo_VatCreditMethod.

### 5.0.340 (2026-11-19 20:20Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.6.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Agent Registry
    * Modified cmdlet Search-AGRGDiscoverableRegistryRecord: added parameters NextToken, NoAutoIteration and SearchType.
  * Agent Registry Control
    * Modified cmdlet New-AGRCRegistryRecord: added parameters Artifact_Content, Artifact_Sha256, Descriptors_AgentSkillsDefinition_AdditionalData_RepositoryProvider, Descriptors_AgentSkillsDefinition_AdditionalData_SkillPackage_Source_FromUrl_CredentialProviderConfiguration, Descriptors_AgentSkillsDefinition_AdditionalData_SkillPackage_Source_FromUrl_Url and Descriptors_AgentSkillsDefinition_AdditionalData_SourceConfiguration_S3_BucketOwnerAccountId.
    * Modified cmdlet Update-AGRCRegistryRecord: added parameters Artifact_OptionalValue_Content, Artifact_OptionalValue_Sha256, Descriptors_OptionalValue_AgentSkillsDefinition_OptionalValue_AdditionalData_OptionalValue_RepositoryProvider_OptionalValue, Descriptors_OptionalValue_AgentSkillsDefinition_OptionalValue_AdditionalData_OptionalValue_SkillPackage_OptionalValue_Source_FromUrl_CredentialProviderConfiguration, Descriptors_OptionalValue_AgentSkillsDefinition_OptionalValue_AdditionalData_OptionalValue_SkillPackage_OptionalValue_Source_FromUrl_Url, Descriptors_OptionalValue_AgentSkillsDefinition_OptionalValue_AdditionalData_OptionalValue_SourceConfiguration_OptionalValue_S3_BucketOwnerAccountId and ForceAuthentication.
  * Amazon AppStream
    * Modified cmdlet New-APSStack: added parameters WebAuthnRedirection_Enabled and WebAuthnRedirection_ProcessCompatibilityList.
    * Modified cmdlet Update-APSStack: added parameters WebAuthnRedirection_Enabled and WebAuthnRedirection_ProcessCompatibilityList.
  * Amazon Bedrock AgentCore
    * Modified cmdlet Invoke-BACPayment: added parameters PaymentInput_AwsBillingX402_Options_DpopJwk_Crv, PaymentInput_AwsBillingX402_Options_DpopJwk_Kty, PaymentInput_AwsBillingX402_Options_DpopJwk_X, PaymentInput_AwsBillingX402_Options_DpopJwk_Y, PaymentInput_AwsBillingX402_Payload and PaymentInput_AwsBillingX402_Version.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCCapacityProvider: added parameter ComputeConfiguration_Ec2Configuration_LaunchTemplateSource_LaunchParameters_CpuOptions_NestedVirtualization.
  * Amazon CloudFront
    * Modified cmdlet New-CFConnectionGroup: added parameter ViewerFallback_DistributionId.
    * Modified cmdlet New-CFDistributionTenant: added parameter OnDomainTakeover.
    * Modified cmdlet Update-CFConnectionGroup: added parameter ViewerFallback_DistributionId.
    * Modified cmdlet Update-CFDistributionTenant: added parameter OnDomainTakeover.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPCIMDPolicyDetail leveraging the DescribeCIMDPolicy service API.
    * Added cmdlet Get-CGIPCIMDPolicyList leveraging the ListCIMDPolicies service API.
    * Added cmdlet Get-CGIPClientMetadataURLsList leveraging the ListClientMetadataURLs service API.
    * Added cmdlet New-CGIPCIMDPolicy leveraging the CreateCIMDPolicy service API.
    * Added cmdlet Remove-CGIPCIMDPolicy leveraging the DeleteCIMDPolicy service API.
    * Added cmdlet Update-CGIPCIMDPolicy leveraging the UpdateCIMDPolicy service API.
    * Added cmdlet Update-CGIPClientMetadataURLState leveraging the UpdateClientMetadataURLState service API.
    * Modified cmdlet New-CGIPUserPoolClient: added parameter PublishSecretsInAWSSecretsManager.
    * Modified cmdlet Update-CGIPUserPoolClient: added parameter PublishSecretsInAWSSecretsManager.
  * Amazon Connect Cases
    * Modified cmdlet Update-CCASRelatedItem: added parameter Content_Sla_SlaUpdateConfiguration_TargetSlaMinute.
  * Amazon EventBridgeV2
    * Added cmdlet Invoke-EVBV2WebhookCredentialRotation leveraging the RotateWebhookCredentials service API.
    * Modified cmdlet New-EVBV2EventSource: added parameters Configuration_WebhookEventsConfiguration_AuthConfiguration_BasicHttpAuthConfiguration_Password, Configuration_WebhookEventsConfiguration_AuthConfiguration_BasicHttpAuthConfiguration_Username, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_Algorithm, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_Delimiter, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_Encoding, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_MessageIdHttpHeader, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SecretEncoding, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SecretValue, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SignatureHttpHeader, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SignaturePrefix, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SignedMessageComposition, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_TimestampHttpHeader, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_TimestampPrefix, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_TimestampToleranceInSecond, Configuration_WebhookEventsConfiguration_AuthConfiguration_StaticTokenAuthConfiguration_SecretValue, Configuration_WebhookEventsConfiguration_AuthConfiguration_StaticTokenAuthConfiguration_TokenHttpHeader, Configuration_WebhookEventsConfiguration_DeduplicationConfiguration_DeduplicationType, Configuration_WebhookEventsConfiguration_KmsKeyIdentifier, Configuration_WebhookEventsConfiguration_LogConfiguration_IncludePayload, Configuration_WebhookEventsConfiguration_LogConfiguration_Level, Configuration_WebhookEventsConfiguration_MetadataHttpHeader and Configuration_WebhookEventsConfiguration_RoleArn.
    * Modified cmdlet New-EVBV2Subscriber: added parameters InvokeConfiguration_MskParameters_Ack, InvokeConfiguration_MskParameters_ClientId, InvokeConfiguration_MskParameters_Compression, InvokeConfiguration_MskParameters_Connectivity, InvokeConfiguration_MskParameters_Header, InvokeConfiguration_MskParameters_PartitionKey and InvokeConfiguration_MskParameters_TopicName.
    * Modified cmdlet Update-EVBV2EventSource: added parameters Configuration_WebhookEventsConfiguration_AuthConfiguration_BasicHttpAuthConfiguration_Password, Configuration_WebhookEventsConfiguration_AuthConfiguration_BasicHttpAuthConfiguration_Username, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_Algorithm, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_Delimiter, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_Encoding, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_MessageIdHttpHeader, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SecretEncoding, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SecretValue, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SignatureHttpHeader, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SignaturePrefix, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_SignedMessageComposition, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_TimestampHttpHeader, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_TimestampPrefix, Configuration_WebhookEventsConfiguration_AuthConfiguration_HmacAuthConfiguration_TimestampToleranceInSecond, Configuration_WebhookEventsConfiguration_AuthConfiguration_StaticTokenAuthConfiguration_SecretValue, Configuration_WebhookEventsConfiguration_AuthConfiguration_StaticTokenAuthConfiguration_TokenHttpHeader, Configuration_WebhookEventsConfiguration_DeduplicationConfiguration_DeduplicationType, Configuration_WebhookEventsConfiguration_KmsKeyIdentifier, Configuration_WebhookEventsConfiguration_LogConfiguration_IncludePayload, Configuration_WebhookEventsConfiguration_LogConfiguration_Level, Configuration_WebhookEventsConfiguration_MetadataHttpHeader and Configuration_WebhookEventsConfiguration_RoleArn.
    * Modified cmdlet Update-EVBV2Subscriber: added parameters InvokeConfiguration_MskParameters_Ack, InvokeConfiguration_MskParameters_ClientId, InvokeConfiguration_MskParameters_Compression, InvokeConfiguration_MskParameters_Connectivity, InvokeConfiguration_MskParameters_Header, InvokeConfiguration_MskParameters_PartitionKey and InvokeConfiguration_MskParameters_TopicName.
  * Amazon Polly
    * Added cmdlet Get-POLVoiceDetail leveraging the GetVoice service API.
    * Added cmdlet New-POLVoice leveraging the CreateVoice service API.
    * Added cmdlet Remove-POLVoice leveraging the DeleteVoice service API.
  * Amazon Relational Database Service
    * Modified cmdlet Edit-RDSDBCluster: added parameters DBSubnetGroupName, EnableInternetAccessGateway and EnableVPCNetworking.
    * Modified cmdlet New-RDSDBCluster: added parameters EnableInternetAccessGateway and EnableVPCNetworking.
  * Amazon Route 53
    * Added cmdlet Get-R53HealthChecksBySourceList leveraging the ListHealthChecksBySource service API.
    * Added cmdlet Get-R53HealthCheckSource leveraging the GetHealthCheckSource service API.
    * Added cmdlet Get-R53HealthCheckSourceList leveraging the ListHealthCheckSources service API.
    * Added cmdlet New-R53HealthCheckSource leveraging the CreateHealthCheckSource service API.
    * Added cmdlet Remove-R53HealthCheckSource leveraging the DeleteHealthCheckSource service API.
    * Modified cmdlet New-R53HealthCheck: added parameters HealthCheckConfig_EndpointType and HealthCheckConfig_HealthCheckSourceId.
    * Modified cmdlet Update-R53HealthCheck: added parameter HealthCheckSourceId.
  * Amazon Route 53 Resolver
    * Added cmdlet Get-R53RFirewallRuleDomainList leveraging the ListFirewallRuleDomains service API.
    * Modified cmdlet Edit-R53RFirewallRule: added parameters FirewallRuleType_AutoAllowlist_AutoAllowlistFirewallDomainListId, FirewallRuleType_AutoAllowlist_ImportFromFirewallDomainListId and FirewallRuleType_AutoAllowlist_InitialDataTimeframeHour.
    * Modified cmdlet New-R53RFirewallRule: added parameters FirewallRuleType_AutoAllowlist_AutoAllowlistFirewallDomainListId, FirewallRuleType_AutoAllowlist_ImportFromFirewallDomainListId and FirewallRuleType_AutoAllowlist_InitialDataTimeframeHour.
  * Amazon S3 Tables
    * Added cmdlet Unregister-S3TTableReplication leveraging the DisassociateTableReplication service API.
  * AWS Billing and Cost Management Pricing Calculator
    * Added cmdlet Get-BCMPCUsageLinesEstimatedCost leveraging the GetUsageLinesEstimatedCost service API.
  * AWS Certificate Manager
    * Modified cmdlet Get-ACMCertificateList: added parameter RootHierarchyType.
    * Modified cmdlet New-ACMCertificate: added parameters CertificateUsage and RootHierarchyType.
  * AWS CloudFormation
    * Modified cmdlet New-CFNStackSet: added parameters ExecutionRoleTemplateBody, ExecutionRoleTemplateUrl and StackSetOutputBucket.
    * Modified cmdlet Update-CFNStackSet: added parameters ExecutionRoleTemplateBody, ExecutionRoleTemplateUrl, StackSetOutputBucket and UseAdminExecutionRole.
  * AWS CodeConnections
    * Modified cmdlet New-CCONConnection: added parameter ProviderEndpoint.
  * AWS DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Aws_ServiceManagementRoleArn, Configuration_SourceAwsOrg_AccountType, Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount, Configuration_SourceAwsOrg_DeploymentState_Issue, Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt, Configuration_SourceAwsOrg_OrganizationalUnit_AccountId and Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId.
    * Modified cmdlet New-DOPSAgentSpace: added parameter AwsSourceMode.
    * Modified cmdlet Update-DOPSAgentSpace: added parameter AwsSourceMode.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Aws_ServiceManagementRoleArn, Configuration_SourceAwsOrg_AccountType, Configuration_SourceAwsOrg_DeploymentState_DeployedAccountCount, Configuration_SourceAwsOrg_DeploymentState_Issue, Configuration_SourceAwsOrg_DeploymentState_LastEvaluatedAt, Configuration_SourceAwsOrg_OrganizationalUnit_AccountId and Configuration_SourceAwsOrg_OrganizationalUnit_OrganizationalUnitId.
  * AWS Elemental MediaLive
    * Modified cmdlet New-EMLChannel: added parameters JpegXsInputSpecification_Codec, JpegXsInputSpecification_MaximumBitrate and JpegXsInputSpecification_Resolution.
    * Modified cmdlet Update-EMLChannel: added parameters JpegXsInputSpecification_Codec, JpegXsInputSpecification_MaximumBitrate and JpegXsInputSpecification_Resolution.
  * AWS Identity and Access Management
    * Added cmdlet Update-IAMOpenIDConnectProvider leveraging the UpdateOpenIDConnectProvider service API.
    * Modified cmdlet New-IAMOpenIDConnectProvider: added parameters ContextProvider_KeyDefinitionList, ContextProvider_SubjectSourceKey, ContextProvider_SubjectTypeSourceKey, ContextProvider_SubjectTypeValue and IdentityCenterInstanceArn.
    * Modified cmdlet New-IAMSAMLProvider: added parameters ContextProvider_KeyDefinitionList, ContextProvider_SubjectSourceKey, ContextProvider_SubjectTypeSourceKey, ContextProvider_SubjectTypeValue and IdentityCenterInstanceArn.
    * Modified cmdlet Update-IAMSAMLProvider: added parameters ContextProvider_KeyDefinitionList, ContextProvider_SubjectSourceKey, ContextProvider_SubjectTypeSourceKey, ContextProvider_SubjectTypeValue, IdentityCenterInstanceArn, RemoveContextProvider and RemoveIdentityCenterInstance.
  * AWS Marketplace Catalog Service
    * Added cmdlet Start-MCATAssessment leveraging the StartAssessment service API.
    * Modified cmdlet Get-MCATAssessmentList: added parameter AssessmentTargetFilter_EntityIds.
    * Modified cmdlet Get-MCATEntityList: added parameter EntityTypeFilters_OfferFilters_SubsidiaryAuthorizationId_ValueList.
  * AWS Marketplace Deployment Service
    * Added cmdlet Get-MDDeploymentConfiguration leveraging the GetDeploymentConfiguration service API.
    * Added cmdlet Get-MDDeploymentConfigurationJob leveraging the GetDeploymentConfigurationJob service API.
    * Added cmdlet Get-MDDeploymentConfigurationJobList leveraging the ListDeploymentConfigurationJobs service API.
    * Added cmdlet Start-MDDeploymentConfigurationJob leveraging the StartDeploymentConfigurationJob service API.
  * AWS Parallel Computing Service
    * Modified cmdlet New-PCSCluster: added parameter SlurmConfiguration_JobSubmitPlugin.
    * Modified cmdlet Update-PCSCluster: added parameter SlurmConfiguration_JobSubmitPlugin.
  * AWS Security Token Service
    * Added cmdlet Get-STSScopedCredential leveraging the GetScopedCredentials service API.
    * Modified cmdlet Get-STSWebIdentityToken: added parameters Scope and SubjectMode.
  * Elastic Load Balancing
    * Modified cmdlet Edit-ELB2Listener: added parameter MutualAuthentication_ClientCertificateIdentityFilter.
    * Modified cmdlet New-ELB2Listener: added parameter MutualAuthentication_ClientCertificateIdentityFilter.
  * IAM Roles Anywhere
    * Modified cmdlet New-IAMRAProfile: added parameters TipConfiguration_Status, TipConfiguration_SubjectSource and TipConfiguration_SubjectType.
    * Modified cmdlet Update-IAMRAProfile: added parameters TipConfiguration_Status, TipConfiguration_SubjectSource and TipConfiguration_SubjectType.
  * Inspector2
    * Modified cmdlet New-INS2CodeSecurityIntegration: added parameters Details_GithubEnterprise_InstanceUrl, Details_GithubEnterprise_VpcConfiguration_CodeConnectionsHostArn, Details_GithubEnterprise_VpcConfiguration_SecurityGroup, Details_GithubEnterprise_VpcConfiguration_SubnetId, Details_GithubEnterprise_VpcConfiguration_TlsCertificate, Details_GithubEnterprise_VpcConfiguration_VpcEndpointId, Details_GithubEnterprise_VpcConfiguration_VpcId, Details_GitlabSelfManaged_VpcConfiguration_CodeConnectionsHostArn, Details_GitlabSelfManaged_VpcConfiguration_SecurityGroup, Details_GitlabSelfManaged_VpcConfiguration_SubnetId, Details_GitlabSelfManaged_VpcConfiguration_TlsCertificate, Details_GitlabSelfManaged_VpcConfiguration_VpcEndpointId and Details_GitlabSelfManaged_VpcConfiguration_VpcId.
    * Modified cmdlet Update-INS2CodeSecurityIntegration: added parameters Details_Github_StateToken, Details_GithubEnterpriseServer_AppInstallation_Code, Details_GithubEnterpriseServer_AppInstallation_InstallationId, Details_GithubEnterpriseServer_AppInstallation_StateToken, Details_GithubEnterpriseServer_AppRegistration_ManifestCode and Details_GitlabSelfManaged_StateToken.
  * Managed Streaming for Kafka
    * Added cmdlet Get-MSKAssessmentDetail leveraging the DescribeAssessment service API.
    * Added cmdlet Get-MSKAssessmentFindingList leveraging the ListAssessmentFindings service API.
    * Added cmdlet Get-MSKAssessmentList leveraging the ListAssessments service API.
    * Added cmdlet Get-MSKTopicReassignmentDetail leveraging the DescribeTopicReassignment service API.
    * Added cmdlet Get-MSKTopicReassignmentList leveraging the ListTopicReassignments service API.
    * Added cmdlet New-MSKAssessment leveraging the CreateAssessment service API.
    * Added cmdlet Remove-MSKAssessment leveraging the DeleteAssessment service API.
    * Added cmdlet Start-MSKTopicReassignment leveraging the StartTopicReassignment service API.
    * Added cmdlet Stop-MSKTopicReassignment leveraging the StopTopicReassignment service API.
    * Modified cmdlet Update-MSKBrokerType: added parameter TopicReassignment.
  * Partner Central Marketing API. Added cmdlets to support the service. Cmdlets for the service have the noun prefix PCMG and can be listed using the command 'Get-AWSCmdletName -Service PCMG'.
  * Partner Central Revenue Measurement API
    * Added cmdlet Update-PCRMMarketplaceRevenueShare leveraging the UpdateMarketplaceRevenueShare service API.
    * [Breaking Change] Modified cmdlet Get-PCRMMarketplaceRevenueShare: removed parameter ProductId; the type of parameter Revision changed from System.Int32 to System.String; added parameter Identifier.
    * [Breaking Change] Modified cmdlet Get-PCRMMarketplaceRevenueShareAllocation: removed parameter ProductId; added parameter MarketplaceRevenueShareIdentifier.
    * [Breaking Change] Modified cmdlet Get-PCRMMarketplaceRevenueShareAllocationList: removed parameters ProductId and Status; added parameters AfterEffectiveUntil, BeforeEffectiveUntil, MarketplaceRevenueShareIdentifier and StatusFilter.
    * Modified cmdlet Get-PCRMMarketplaceRevenueShareList: added parameter Identifier.
    * Modified cmdlet Get-PCRMRevenueAttributionList: added parameter ContextFilter.
    * [Breaking Change] Modified cmdlet New-PCRMMarketplaceRevenueShare: removed parameter ProductId; added parameter Product.
    * [Breaking Change] Modified cmdlet New-PCRMMarketplaceRevenueShareAllocation: removed parameter ProductId; added parameters MarketplaceRevenueShareIdentifier and MarketplaceRevenueShareRevision.
    * Modified cmdlet New-PCRMRevenueAttribution: added parameter Context.
    * [Breaking Change] Modified cmdlet Update-PCRMMarketplaceRevenueShareAllocation: removed parameters EffectiveFrom, EffectiveUntil and ProductId; added parameter MarketplaceRevenueShareIdentifier.
    * Modified cmdlet Update-PCRMRevenueAttribution: added parameter Context.
  * Partner Central Selling API
    * Added cmdlet Get-PCCustomerAccount leveraging the GetCustomerAccount service API.
    * Added cmdlet Get-PCCustomerAccountBulkJob leveraging the GetCustomerAccountBulkJob service API.
    * Added cmdlet Get-PCCustomerAccountBulkJobList leveraging the ListCustomerAccountBulkJobs service API.
    * Added cmdlet Get-PCCustomerAccountBulkJobReportUrl leveraging the GetCustomerAccountBulkJobReportUrl service API.
    * Added cmdlet Get-PCCustomerAccountBulkJobResultList leveraging the ListCustomerAccountBulkJobResults service API.
    * Added cmdlet Get-PCCustomerAccountStatistic leveraging the GetCustomerAccountStatistics service API.
    * Added cmdlet Get-PCEngagementGroupList leveraging the ListEngagementGroups service API.
    * Added cmdlet Get-PCOpportunityBulkJobList leveraging the ListOpportunityBulkJobs service API.
    * Added cmdlet Get-PCOpportunityBulkJobReportUrl leveraging the GetOpportunityBulkJobReportUrl service API.
    * Added cmdlet Get-PCOpportunityBulkJobResultList leveraging the ListOpportunityBulkJobResults service API.
    * Added cmdlet New-PCCustomerAccount leveraging the CreateCustomerAccount service API.
    * Added cmdlet Remove-PCCustomerAccount leveraging the DeleteCustomerAccount service API.
    * Added cmdlet Search-PCCustomerAccount leveraging the SearchCustomerAccounts service API.
    * Added cmdlet Search-PCEngagement leveraging the SearchEngagements service API.
    * Added cmdlet Search-PCOpportunity leveraging the SearchOpportunities service API.
    * Added cmdlet Start-PCCustomerAccountBulkJob leveraging the StartCustomerAccountBulkJob service API.
    * Added cmdlet Start-PCOpportunityBulkJob leveraging the StartOpportunityBulkJob service API.
    * Added cmdlet Update-PCCustomerAccount leveraging the UpdateCustomerAccount service API.
    * Modified cmdlet Invoke-PCCreateEngagementInvitation: added parameters Invitation_Payload_AccountPlanningInvitation_AccountIdentifier, Invitation_Payload_AccountPlanningInvitation_Customer_CompanyName, Invitation_Payload_AccountPlanningInvitation_Customer_CountryCode, Invitation_Payload_AccountPlanningInvitation_Customer_Industry, Invitation_Payload_AccountPlanningInvitation_Customer_WebsiteUrl, Invitation_Payload_AccountPlanningInvitation_PreferredContact_Timezone, Invitation_Payload_AccountPlanningInvitation_PreferredContact_Window, Invitation_Payload_AccountPlanningInvitation_SenderContact and Invitation_Payload_OpportunityInvitation_OpportunityType.
    * Modified cmdlet New-PCEngagementContext: added parameters Payload_CustomerAccount_AccountIdentifier, Payload_CustomerAccount_Customer_CompanyName, Payload_CustomerAccount_Customer_CountryCode, Payload_CustomerAccount_Customer_Industry, Payload_CustomerAccount_Customer_WebsiteUrl, Payload_Lead_Insights_ChannelRecommendation_BestOutreachWindow and Payload_Lead_Insights_ChannelRecommendation_RecommendedChannel.
    * Modified cmdlet Update-PCEngagementContext: added parameters Payload_Lead_Insights_ChannelRecommendation_BestOutreachWindow and Payload_Lead_Insights_ChannelRecommendation_RecommendedChannel.
  * RTBFabric
    * Added cmdlet Get-RTBAvailableModule leveraging the GetAvailableModule service API.
    * Added cmdlet Get-RTBAvailableModuleList leveraging the ListAvailableModules service API.
    * Added cmdlet Get-RTBAvailableModuleVersion leveraging the GetAvailableModuleVersion service API.
    * Added cmdlet Get-RTBAvailableModuleVersionList leveraging the ListAvailableModuleVersions service API.
    * Added cmdlet Get-RTBUpdate leveraging the GetUpdate service API.
    * Added cmdlet Get-RTBUpdateList leveraging the ListUpdates service API.
    * Added cmdlet Write-RTBLinkFlow leveraging the PutLinkFlows service API.
    * Modified cmdlet Update-RTBLink: added parameter ClientToken.
    * Modified cmdlet Update-RTBLinkRoutingRule: added parameter ClientToken.

### 5.0.339 (2026-11-18 20:28Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.5.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Control
    * Modified cmdlet New-BACCAgentRuntime: added parameter CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter CapacityProviderConfiguration_OperatingSystemConfiguration_Linux_PrivilegeMode.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPPointInTimeRecoveryDetail leveraging the DescribePointInTimeRecovery service API.
    * Added cmdlet Get-CGIPPointInTimeRecoveryList leveraging the ListPointInTimeRecoveries service API.
    * Added cmdlet Initialize-CGIPPointInTimeRecovery leveraging the InitiatePointInTimeRecovery service API.
    * Added cmdlet Start-CGIPPointInTimeRecovery leveraging the StartPointInTimeRecovery service API.
    * Added cmdlet Stop-CGIPPointInTimeRecovery leveraging the CancelPointInTimeRecovery service API.
  * Amazon Neptune
    * Added cmdlet Get-NPTServerlessV2PlatformVersionDetail leveraging the DescribeServerlessV2PlatformVersions service API.
  * Amazon Simple Email Service
    * Added cmdlet Write-SES2AccountDeliveryAttribute leveraging the PutAccountDeliveryAttributes service API.
    * Modified cmdlet New-SES2ConfigurationSet: added parameter DeliveryOptions_SharedPoolDeliveryMode.
    * Modified cmdlet Write-SES2ConfigurationSetDeliveryOption: added parameter SharedPoolDeliveryMode.
  * AWS Abuse Signal API. Added cmdlets to support the service. Cmdlets for the service have the noun prefix ABS and can be listed using the command 'Get-AWSCmdletName -Service ABS'.
  * AWS Clean Rooms Service
    * Modified cmdlet Import-CRSIntermediateTable: added parameters ComputeConfiguration_JobComputeConfiguration_Worker_Number, ComputeConfiguration_JobComputeConfiguration_Worker_Properties_Spark and ComputeConfiguration_JobComputeConfiguration_Worker_Type.
    * Modified cmdlet New-CRSIntermediateTable: added parameter PopulationAnalysisConfiguration_JobParameters_AnalysisTemplateArn.
  * AWS Health APIs and Notifications
    * [Breaking Change] Modified cmdlet Update-HLTHTag: the type of parameter TagKey changed from Amazon.AWSHealth.Model.ResourceTagKey[] to Amazon.AWSHealth.Model.ConfigureTagsTagKey[].
    * [Breaking Change] Modified cmdlet Update-HLTHTagsForOrganization: output changed from Amazon.AWSHealth.Model.TagKeyForOrganization to Amazon.AWSHealth.Model.OrganizationTagKey.
  * AWS Identity and Access Management
    * Modified cmdlet New-IAMLoginProfile: added parameter MaxSigninSessionDuration.
    * Modified cmdlet New-IAMRole: added parameter MaxSigninSessionDuration.
    * Modified cmdlet Update-IAMLoginProfile: added parameters MaxSigninSessionDuration and ResetMaxSigninSessionDuration.
    * Modified cmdlet Update-IAMRole: added parameters MaxSigninSessionDuration and ResetMaxSigninSessionDuration.
  * AWS Resilience Hub V2
    * Modified cmdlet Get-RH2TestTemplateList: added parameters MaxResult, NextToken and NoAutoIteration.
  * AWS Security Agent
    * Added cmdlet Resume-SECAGPentestJob leveraging the ResumePentestJob service API.
    * Modified cmdlet Stop-SECAGPentestJob: added parameter Pause.
  * AWS Sign-In Service
    * Added cmdlet Get-AMSPSession leveraging the GetSession service API.
    * Added cmdlet Get-AMSPSessionList leveraging the ListSessions service API.
    * Added cmdlet Revoke-AMSPSessionBatch leveraging the BatchRevokeSessions service API.
    * Modified cmdlet New-AMSPOAuth2TokenWithTokenExchange: added parameters Assertion and ClientId.
  * AWS WAFV2
    * Modified cmdlet New-WAF2WebACL: added parameter AnalyticsConfig_Mode.
    * Modified cmdlet Update-WAF2WebACL: added parameter AnalyticsConfig_Mode.

### 5.0.338 (2026-11-17 20:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.4.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon API Gateway
    * Modified cmdlet New-AGAuthorizer: added parameters JwtConfiguration_DefaultAlgorithm and JwtConfiguration_Issuer.
  * Amazon Bedrock AgentCore
    * Added cmdlet Get-BACAgentInsight leveraging the GetAgentInsight service API.
    * Added cmdlet Get-BACAgentInsightList leveraging the ListAgentInsights service API.
    * Added cmdlet Get-BACDatasetGeneration leveraging the GetDatasetGeneration service API.
    * Added cmdlet Get-BACDatasetGenerationList leveraging the ListDatasetGenerations service API.
    * Added cmdlet Remove-BACDatasetGeneration leveraging the DeleteDatasetGeneration service API.
    * Added cmdlet Start-BACDatasetGeneration leveraging the StartDatasetGeneration service API.
    * Added cmdlet Update-BACAgentInsight leveraging the UpdateAgentInsight service API.
    * Modified cmdlet Start-BACBatchEvaluation: added parameters DatasetExecutionConfig_AgentInvocation_AgentCoreRuntime_AgentRuntimeEndpointArn, DatasetExecutionConfig_AgentInvocation_AgentCoreRuntime_RequestTemplate, DatasetExecutionConfig_Dataset_DatasetId and DatasetExecutionConfig_Dataset_DatasetVersion.
  * Amazon Bedrock AgentCore Control
    * Added cmdlet Get-BACCAgentInsightStore leveraging the GetAgentInsightStore service API.
    * Added cmdlet Get-BACCAgentInsightStoreList leveraging the ListAgentInsightStores service API.
    * Added cmdlet Update-BACCAgentInsightStore leveraging the UpdateAgentInsightStore service API.
    * Modified cmdlet Get-BACCDatasetExampleList: added parameters Filter_ExampleField and Filter_GenerationId.
    * Modified cmdlet Get-BACCDatasetList: added parameter Filter_ExampleCountByField.
    * Modified cmdlet Get-BACCDatasetVersionList: added parameter Filter_ExampleCountByField.
  * Amazon Connect Cases
    * Modified cmdlet Write-CCASCaseEventConfiguration: added parameter EventBridge_IncludedData_CaseData_AutoIncludeField.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2TransitGatewayPeeringAttachment leveraging the ModifyTransitGatewayPeeringAttachment service API.
    * Modified cmdlet Edit-EC2VpcPeeringConnectionOption: added parameters AccepterPeeringConnectionOptions_AllowMultipathResilience, AccepterPeeringConnectionOptions_MultipathResilienceMode, RequesterPeeringConnectionOptions_AllowMultipathResilience and RequesterPeeringConnectionOptions_MultipathResilienceMode.
    * Modified cmdlet Edit-EC2VpnTunnelOption: added parameters TunnelOptions_Phase1AdditionalKeyExchange and TunnelOptions_Phase2AdditionalKeyExchange.
    * Modified cmdlet Get-EC2CapacityBlockOffering: added parameter InstanceTypePreference.
    * Modified cmdlet New-EC2TransitGatewayPeeringAttachment: added parameters Options_AllowMultipathResilience and Options_MultipathResilienceMode.
    * Modified cmdlet New-EC2VpcPeeringConnection: added parameters RequesterPeeringConnectionOptions_AllowMultipathResilience and RequesterPeeringConnectionOptions_MultipathResilienceMode.
  * Amazon ElastiCache
    * Modified cmdlet New-ECServerlessCache: added parameter Integration.
  * Amazon Kinesis
    * Added cmdlet Confirm-KINDeadLetterQueueRecord leveraging the AcknowledgeDeadLetterQueueRecords service API.
    * Added cmdlet Confirm-KINQueueRecord leveraging the AcknowledgeQueueRecords service API.
    * Added cmdlet Get-KINQueueDetail leveraging the DescribeQueue service API.
    * Added cmdlet Get-KINQueueList leveraging the ListQueues service API.
    * Added cmdlet New-KINQueue leveraging the CreateQueue service API.
    * Added cmdlet Receive-KINDeadLetterQueueRecord leveraging the ReceiveDeadLetterQueueRecords service API.
    * Added cmdlet Receive-KINQueueRecord leveraging the ReceiveQueueRecords service API.
    * Added cmdlet Remove-KINQueue leveraging the DeleteQueue service API.
    * Added cmdlet Restore-KINDeadLetterQueueRecord leveraging the RestoreDeadLetterQueueRecords service API.
    * Added cmdlet Update-KINDeadLetterQueueRecordsVisibility leveraging the UpdateDeadLetterQueueRecordsVisibility service API.
    * Added cmdlet Update-KINQueue leveraging the UpdateQueue service API.
    * Added cmdlet Update-KINQueueRecordsVisibility leveraging the UpdateQueueRecordsVisibility service API.
  * Amazon Route 53 Global Resolver
    * Added cmdlet Get-R53GRCoreNetworkEndpoint leveraging the GetCoreNetworkEndpoint service API.
    * Added cmdlet Get-R53GRCoreNetworkEndpointList leveraging the ListCoreNetworkEndpoints service API.
    * Added cmdlet New-R53GRCoreNetworkEndpoint leveraging the CreateCoreNetworkEndpoint service API.
    * Added cmdlet Remove-R53GRCoreNetworkEndpoint leveraging the DeleteCoreNetworkEndpoint service API.
    * Added cmdlet Update-R53GRCoreNetworkEndpoint leveraging the UpdateCoreNetworkEndpoint service API.
    * Modified cmdlet New-R53GRAccessSource: added parameters CoreNetworkEndpointId and Segment.
    * Modified cmdlet New-R53GRGlobalResolver: added parameter PublicIpStatus.
    * Modified cmdlet Update-R53GRAccessSource: added parameter DnsViewId.
    * Modified cmdlet Update-R53GRGlobalResolver: added parameter PublicIpStatus.
  * Amazon WorkSpaces
    * Modified cmdlet Edit-WKSSelfservicePermission: added parameters SelfservicePermissions_EnableEndUserAdvisor and SelfservicePermissions_NestedVirtualization.
  * Application Migration Service
    * Added cmdlet Get-MGNLaunchConfigurationDefault leveraging the GetLaunchConfigurationDefaults service API.
    * Added cmdlet Get-MGNNetworkMigrationInsightList leveraging the ListNetworkMigrationInsights service API.
    * Added cmdlet Get-MGNRemoteSourceActionInvocationList leveraging the ListRemoteSourceActionInvocations service API.
    * Added cmdlet Get-MGNRemoteSourceActionInvocationResultList leveraging the ListRemoteSourceActionInvocationResults service API.
    * Added cmdlet Get-MGNRemoteSourceActionJobList leveraging the ListRemoteSourceActionJobs service API.
    * Added cmdlet Get-MGNRemoteSourceActionList leveraging the ListRemoteSourceActions service API.
    * Added cmdlet New-MGNRemoteSourceAction leveraging the CreateRemoteSourceAction service API.
    * Added cmdlet Remove-MGNRemoteSourceAction leveraging the DeleteRemoteSourceAction service API.
    * Added cmdlet Start-MGNRemoteSourceActionJob leveraging the StartRemoteSourceActionJob service API.
    * Added cmdlet Update-MGNLaunchConfigurationDefault leveraging the UpdateLaunchConfigurationDefaults service API.
    * Added cmdlet Update-MGNRemoteSourceAction leveraging the UpdateRemoteSourceAction service API.
    * Modified cmdlet Get-MGNNetworkMigrationMapperSegmentConstructList: added parameters IncludeConfiguration and IncludeEnrichedProperty.
    * Modified cmdlet New-MGNLaunchConfigurationTemplate: added parameter MapAutoTaggingKey.
    * Modified cmdlet New-MGNNetworkMigrationDefinition: added parameter DefinitionType.
    * Modified cmdlet New-MGNReplicationConfigurationTemplate: added parameter OutpostSnapshotLocation.
    * Modified cmdlet Update-MGNLaunchConfiguration: added parameter MapAutoTaggingKey.
    * Modified cmdlet Update-MGNLaunchConfigurationTemplate: added parameter MapAutoTaggingKey.
    * Modified cmdlet Update-MGNNetworkMigrationDefinition: added parameter DefinitionType.
    * Modified cmdlet Update-MGNReplicationConfiguration: added parameter OutpostSnapshotLocation.
    * Modified cmdlet Update-MGNReplicationConfigurationTemplate: added parameter OutpostSnapshotLocation.
  * AWS Billing
    * Added cmdlet Invoke-AWSBCreditTransfer leveraging the TransferCredit service API.
    * Added cmdlet Split-AWSBCredit leveraging the SplitCredit service API.
  * AWS Config
    * Modified cmdlet Get-CFGConformancePack: added parameter Filters_Type.
    * Modified cmdlet Get-CFGConformancePackStatus: added parameter Filters_Type.
    * Modified cmdlet Write-CFGConformancePack: added parameters Scope_TagKey, Scope_TagValue and Source_SourceIdentifier.
  * AWS Control Tower
    * Modified cmdlet Get-ACTEnabledBaselineList: added parameter Filter_SourceDriftStatus.
  * AWS DevOps Agent Service
    * Added cmdlet Get-DOPSChat leveraging the GetChat service API.
    * Added cmdlet Update-DOPSChat leveraging the UpdateChat service API.
    * Modified cmdlet Get-DOPSChatList: added parameter ArchiveStatus.
  * AWS Elemental Inference
    * Added cmdlet Get-EMIFunction leveraging the GetFunction service API.
    * Added cmdlet Get-EMIFunctionList leveraging the ListFunctions service API.
    * Added cmdlet Get-EMIQuestionSet leveraging the GetQuestionSet service API.
    * Added cmdlet Get-EMIQuestionSetList leveraging the ListQuestionSets service API.
    * Added cmdlet Get-EMIQuestionSetVersionList leveraging the ListQuestionSetVersions service API.
    * Added cmdlet New-EMIFunction leveraging the CreateFunction service API.
    * Added cmdlet New-EMIQuestionSet leveraging the CreateQuestionSet service API.
    * Added cmdlet New-EMIQuestionSetVersion leveraging the CreateQuestionSetVersion service API.
    * Added cmdlet Remove-EMIFunction leveraging the DeleteFunction service API.
    * Added cmdlet Remove-EMIQuestionSet leveraging the DeleteQuestionSet service API.
    * Added cmdlet Remove-EMIQuestionSetVersion leveraging the DeleteQuestionSetVersion service API.
    * Added cmdlet Update-EMIFunction leveraging the UpdateFunction service API.
    * Added cmdlet Update-EMIQuestionSet leveraging the UpdateQuestionSet service API.
  * AWS Lambda
    * Added cmdlet Remove-LMDurableExecution leveraging the DeleteDurableExecution service API.
    * Added cmdlet Resume-LMDurableExecution leveraging the ResumeDurableExecution service API.
    * Added cmdlet Suspend-LMDurableExecution leveraging the PauseDurableExecution service API.
  * AWS Marketplace Agreement Service
    * Added cmdlet Approve-MASAgreementApproval leveraging the AcceptAgreementApproval service API.
    * Added cmdlet Deny-MASAgreementApproval leveraging the RejectAgreementApproval service API.
    * Added cmdlet Get-MASAgreementApproval leveraging the GetAgreementApproval service API.
    * Added cmdlet Get-MASAgreementApprovalList leveraging the ListAgreementApprovals service API.
    * Added cmdlet Get-MASAgreementContact leveraging the GetAgreementContacts service API.
    * Added cmdlet Get-MASAgreementRequest leveraging the GetAgreementRequest service API.
    * Added cmdlet Get-MASAgreementRequestApprovalPlan leveraging the GetAgreementRequestApprovalPlans service API.
    * Added cmdlet Get-MASAgreementRequestList leveraging the ListAgreementRequests service API.
    * Added cmdlet Get-MASAgreementRequestTerm leveraging the GetAgreementRequestTerms service API.
    * Added cmdlet Start-MASAgreementApproval leveraging the StartAgreementApprovals service API.
    * Added cmdlet Stop-MASAgreementRequest leveraging the CancelAgreementRequest service API.
    * Modified cmdlet New-MASAgreementRequest: added parameters AcceptorContact_CompanyName, AcceptorContact_CountryCode, AcceptorContact_EmailAddress, AcceptorContact_FirstName and AcceptorContact_LastName.
  * AWS S3 Control
    * Modified cmdlet Write-S3CStorageLensConfiguration: added parameters StorageLensConfiguration_CostAndUsageReportsPublish_PrefixLevel_IsEnabled, StorageLensConfiguration_CostAndUsageReportsPublish_PrefixLevel_SelectionCriteria_MaxDepth, StorageLensConfiguration_CostAndUsageReportsPublish_PrefixLevel_SelectionCriteria_MinDepth and StorageLensConfiguration_IntAccessTiers_IsEnabled.
  * AWS SecurityHub
    * Modified cmdlet New-SHUBConnector: added parameters Provider_GCP_AWSConfigConnectorArn, Provider_GCP_GCPRegion, Provider_GCP_ScopeConfiguration_ScopeType and Provider_GCP_ScopeConfiguration_ScopeValue.
    * Modified cmdlet New-SHUBConnectorV2: added parameters Provider_GCP_AWSConfigConnectorArn, Provider_GCP_GCPRegion, Provider_GCP_ScopeConfiguration_ScopeType and Provider_GCP_ScopeConfiguration_ScopeValue.
    * Modified cmdlet Update-SHUBConnector: added parameters Provider_GCP_GCPRegion, Provider_GCP_ScopeConfiguration_ScopeType and Provider_GCP_ScopeConfiguration_ScopeValue.
    * Modified cmdlet Update-SHUBConnectorV2: added parameters Provider_GCP_GCPRegion, Provider_GCP_ScopeConfiguration_ScopeType and Provider_GCP_ScopeConfiguration_ScopeValue.
  * CloudWatch Observability Admin Service
    * Added cmdlet Get-CWOADMNConnector leveraging the GetConnector service API.
    * Added cmdlet Get-CWOADMNConnectorList leveraging the ListConnectors service API.
    * Added cmdlet Get-CWOADMNConnectorTelemetryManifest leveraging the GetConnectorTelemetryManifest service API.
    * Added cmdlet Get-CWOADMNConnectorTelemetrySetup leveraging the GetConnectorTelemetrySetup service API.
    * Added cmdlet Get-CWOADMNResourcesByConnectorList leveraging the ListResourcesByConnector service API.
    * Added cmdlet Get-CWOADMNThirdPartyTelemetryEnrichment leveraging the GetThirdPartyTelemetryEnrichment service API.
    * Added cmdlet Get-CWOADMNThirdPartyTelemetryEnrichmentList leveraging the ListThirdPartyTelemetryEnrichments service API.
    * Added cmdlet New-CWOADMNConnector leveraging the CreateConnector service API.
    * Added cmdlet Remove-CWOADMNConnector leveraging the DeleteConnector service API.
    * Added cmdlet Start-CWOADMNTelemetryPipelineRefresh leveraging the StartTelemetryPipelineRefresh service API.
    * Added cmdlet Start-CWOADMNThirdPartyTelemetryEnrichment leveraging the StartThirdPartyTelemetryEnrichment service API.
    * Added cmdlet Stop-CWOADMNThirdPartyTelemetryEnrichment leveraging the StopThirdPartyTelemetryEnrichment service API.
    * Added cmdlet Write-CWOADMNConnectorTelemetryManifest leveraging the PutConnectorTelemetryManifest service API.
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameters Rule_Destination_DestinationProfilesConfiguration_BackupConfiguration_Region and Rule_Source_SourceProfilesConfiguration_ProfilesSelectionCriterion.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameters Rule_Destination_DestinationProfilesConfiguration_BackupConfiguration_Region and Rule_Source_SourceProfilesConfiguration_ProfilesSelectionCriterion.
  * CloudWatch RUM
    * Modified cmdlet Write-CWRUMRumEvent: added parameter SessionMetadata.
  * Inspector2
    * Modified cmdlet New-INS2Connector: added parameters ProviderDetail_Gcp_AutoInstallVMScanner, ProviderDetail_Gcp_AwsConfigConnectorArn, ProviderDetail_Gcp_GcpRegion, ProviderDetail_Gcp_ScopeConfiguration_ContainerImageScanning_ScopeType, ProviderDetail_Gcp_ScopeConfiguration_ContainerImageScanning_ScopeValue, ProviderDetail_Gcp_ScopeConfiguration_ServerlessScanning_ScopeType, ProviderDetail_Gcp_ScopeConfiguration_ServerlessScanning_ScopeValue, ProviderDetail_Gcp_ScopeConfiguration_VmScanning_ScopeType and ProviderDetail_Gcp_ScopeConfiguration_VmScanning_ScopeValue.
    * Modified cmdlet Update-INS2Connector: added parameters ProviderDetail_Gcp_AutoInstallVMScanner, ProviderDetail_Gcp_GcpRegion, ProviderDetail_Gcp_ScopeConfiguration_ContainerImageScanning_ScopeType, ProviderDetail_Gcp_ScopeConfiguration_ContainerImageScanning_ScopeValue, ProviderDetail_Gcp_ScopeConfiguration_ServerlessScanning_ScopeType, ProviderDetail_Gcp_ScopeConfiguration_ServerlessScanning_ScopeValue, ProviderDetail_Gcp_ScopeConfiguration_VmScanning_ScopeType and ProviderDetail_Gcp_ScopeConfiguration_VmScanning_ScopeValue.

### 5.0.337 (2026-11-16 20:39Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.3.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Athena
    * Modified cmdlet Get-ATHDatabasisList: added parameter AttributesToGet.
    * Modified cmdlet Get-ATHTableMetadataList: added parameter AttributesToGet.
  * Amazon Aurora DSQL
    * Modified cmdlet New-DSQLCluster: added parameter MetricGroup.
    * Modified cmdlet Update-DSQLCluster: added parameter MetricGroup.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPDerivedToken leveraging the GetDerivedToken service API.
  * Amazon Connect Scheduling. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CNSCH and can be listed using the command 'Get-AWSCmdletName -Service CNSCH'.
  * Amazon Connect Service
    * Added cmdlet Remove-CONNAllEntitySession leveraging the DeleteAllEntitySessions service API.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2TransitGatewayNetworkFunctionAttachment leveraging the ModifyTransitGatewayNetworkFunctionAttachment service API.
    * Added cmdlet Get-EC2TransitGatewayNetworkFunctionAttachmentDetail leveraging the DescribeTransitGatewayNetworkFunctionAttachments service API.
    * Added cmdlet New-EC2TransitGatewayNetworkFunctionAttachment leveraging the CreateTransitGatewayNetworkFunctionAttachment service API.
    * Added cmdlet Register-EC2KmsKeyId leveraging the AssociateKmsKeyId service API.
    * Added cmdlet Remove-EC2TransitGatewayNetworkFunctionAttachment leveraging the DeleteTransitGatewayNetworkFunctionAttachment service API.
    * Added cmdlet Unregister-EC2KmsKeyId leveraging the DisassociateKmsKeyId service API.
    * Modified cmdlet Approve-EC2EndpointConnection: added parameter TransitGatewayAttachmentId.
    * Modified cmdlet Deny-EC2EndpointConnection: added parameter TransitGatewayAttachmentId.
    * Modified cmdlet Edit-EC2EndpointServicePermission: added parameter PermissionType.
  * Amazon OpenSearch Memory. Added cmdlets to support the service. Cmdlets for the service have the noun prefix OSM and can be listed using the command 'Get-AWSCmdletName -Service OSM'.
  * Amazon S3 Vectors
    * Added cmdlet Update-S3VMetadataConfiguration leveraging the UpdateMetadataConfiguration service API.
    * Modified cmdlet New-S3VIndex: added parameter MetadataConfiguration_TextSearchConfiguration.
    * Modified cmdlet Search-S3VVector: added parameters QueryText and ReturnScore.
  * Amazon SageMaker Inference Router Runtime. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SMIRR and can be listed using the command 'Get-AWSCmdletName -Service SMIRR'.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMEndpointPolicy leveraging the GetEndpointPolicy service API.
    * Added cmdlet Get-SMInferenceRouterDetail leveraging the DescribeInferenceRouter service API.
    * Added cmdlet Get-SMInferenceRouterList leveraging the ListInferenceRouters service API.
    * Added cmdlet New-SMInferenceRouter leveraging the CreateInferenceRouter service API.
    * Added cmdlet Remove-SMEndpointPolicy leveraging the DeleteEndpointPolicy service API.
    * Added cmdlet Remove-SMInferenceRouter leveraging the DeleteInferenceRouter service API.
    * Added cmdlet Update-SMInferenceRouter leveraging the UpdateInferenceRouter service API.
    * Added cmdlet Write-SMEndpointPolicy leveraging the PutEndpointPolicy service API.
    * Modified cmdlet New-SMEndpointConfig: added parameters CrossRegionTrafficConfig_MaxCrossRegionPercentPerEndpoint and CrossRegionTrafficConfig_MaxInvocationsPerSecondPerInstance.
  * Amazon WorkSpaces
    * Modified cmdlet Register-WKSWorkspaceDirectory: added parameter WorkspaceOsUserMode.
  * AWS Health APIs and Notifications
    * Added cmdlet Disable-HLTHTag leveraging the DisableTags service API.
    * Added cmdlet Disable-HLTHTagsForOrganization leveraging the DisableTagsForOrganization service API.
    * Added cmdlet Enable-HLTHTag leveraging the EnableTags service API.
    * Added cmdlet Enable-HLTHTagsForOrganization leveraging the EnableTagsForOrganization service API.
    * Added cmdlet Get-HLTHTagDetail leveraging the DescribeTags service API.
    * Added cmdlet Get-HLTHTagKeyDetail leveraging the DescribeTagKeys service API.
    * Added cmdlet Get-HLTHTagKeysForOrganizationDetail leveraging the DescribeTagKeysForOrganization service API.
    * Added cmdlet Get-HLTHTagsForOrganizationDetail leveraging the DescribeTagsForOrganization service API.
    * Added cmdlet Get-HLTHTagsOnboardingStatusDetail leveraging the DescribeTagsOnboardingStatus service API.
    * Added cmdlet Get-HLTHTagsOnboardingStatusForOrganizationDetail leveraging the DescribeTagsOnboardingStatusForOrganization service API.
    * Added cmdlet Update-HLTHTag leveraging the ConfigureTags service API.
    * Added cmdlet Update-HLTHTagsForOrganization leveraging the ConfigureTagsForOrganization service API.
    * Modified cmdlet Get-HLTHAffectedAccountsForOrganization: added parameters Filter_EventArn and Filter_Tag.
    * [Breaking Change] Modified cmdlet Get-HLTHAffectedEntity: the type of parameter Filter_Tag changed from System.Collections.Hashtable[] to System.Collections.Hashtable.
    * Modified cmdlet Get-HLTHEntityAggregate: added parameter Filter_Tag.
    * Modified cmdlet Get-HLTHEntityAggregatesForOrganization: added parameter Filter_Tag.
    * [Breaking Change] Modified cmdlet Get-HLTHEvent: the type of parameter Filter_Tag changed from System.Collections.Hashtable[] to System.Collections.Hashtable.
    * [Breaking Change] Modified cmdlet Get-HLTHEventAggregate: the type of parameter Filter_Tag changed from System.Collections.Hashtable[] to System.Collections.Hashtable.
    * Modified cmdlet Get-HLTHEventsForOrganization: added parameter Filter_Tag.
  * AWS Key Management Service
    * Modified cmdlet Get-KMSKeyList: added parameter ResourceOwner.
  * AWS Lambda
    * Modified cmdlet Publish-LMFunction: added parameter AcceleratorConfig_AcceleratorMemorySize.
    * Modified cmdlet Update-LMFunctionConfiguration: added parameter AcceleratorConfig_AcceleratorMemorySize.
  * AWS Lambda Core
    * Modified cmdlet New-LMCNetworkConnector: added parameter Configuration_VpcEgressConfiguration_ElasticIpConfiguration_Type.
    * Modified cmdlet Update-LMCNetworkConnector: added parameter Configuration_VpcEgressConfiguration_ElasticIpConfiguration_Type.
  * AWS Network Firewall
    * Added cmdlet Get-NWFWContextStoreList leveraging the ListContextStores service API.
    * Added cmdlet Get-NWFWResourcesInContextStoreList leveraging the ListResourcesInContextStore service API.
    * Modified cmdlet New-NWFWRuleGroup: added parameters FirewallRuleGroup_RuleVariables_ContextSet, IpsRuleGroup_RuleVariables_ContextSet and RuleGroup_RuleVariables_ContextSet.
    * Modified cmdlet Update-NWFWRuleGroup: added parameters FirewallRuleGroup_RuleVariables_ContextSet, IpsRuleGroup_RuleVariables_ContextSet and RuleGroup_RuleVariables_ContextSet.
  * AWS Network Manager
    * Added cmdlet Add-NMGRContextStore leveraging the AssociateContextStore service API.
    * Added cmdlet Get-NMGRContextChangeList leveraging the ListContextChanges service API.
    * Added cmdlet Get-NMGRContextList leveraging the ListContexts service API.
    * Added cmdlet Get-NMGRContextStore leveraging the GetContextStore service API.
    * Added cmdlet Get-NMGRContextStoreAssociation leveraging the GetContextStoreAssociation service API.
    * Added cmdlet Get-NMGRContextStoreAssociationList leveraging the ListContextStoreAssociations service API.
    * Added cmdlet Get-NMGRContextStoreList leveraging the ListContextStores service API.
    * Added cmdlet Get-NMGRContextVersion leveraging the GetContextVersion service API.
    * Added cmdlet New-NMGRContextStore leveraging the CreateContextStore service API.
    * Added cmdlet Remove-NMGRContextStore leveraging the DeleteContextStore service API.
    * Added cmdlet Unregister-NMGRContextStore leveraging the DisassociateContextStore service API.
    * Added cmdlet Update-NMGRContextStore leveraging the UpdateContextStore service API.
  * AWS Well-Architected Tool
    * Added cmdlet Get-WATAgentOrganizationalReport leveraging the GetAgentOrganizationalReport service API.
    * Added cmdlet Get-WATAgentOrganizationalReportData leveraging the GetAgentOrganizationalReportData service API.
    * Added cmdlet Get-WATAgentOrganizationalReportList leveraging the ListAgentOrganizationalReports service API.
    * Added cmdlet Get-WATAgentPreference leveraging the GetAgentPreferences service API.
    * Added cmdlet Get-WATAgentProfilePolicy leveraging the GetAgentProfilePolicy service API.
    * Added cmdlet Get-WATAgentRecommendationPolicy leveraging the GetAgentRecommendationPolicy service API.
    * Added cmdlet New-WATAgentBasicProfile leveraging the CreateAgentBasicProfile service API.
    * Added cmdlet New-WATAgentOrganizationalProfile leveraging the CreateAgentOrganizationalProfile service API.
    * Added cmdlet New-WATAgentOrganizationalReport leveraging the CreateAgentOrganizationalReport service API.
    * Added cmdlet Remove-WATAgentOrganizationalReport leveraging the DeleteAgentOrganizationalReport service API.
    * Added cmdlet Remove-WATAgentProfilePolicy leveraging the DeleteAgentProfilePolicy service API.
    * Added cmdlet Remove-WATAgentRecommendationPolicy leveraging the DeleteAgentRecommendationPolicy service API.
    * Added cmdlet Send-WATAgentOrganizationalReportDataToS3 leveraging the SendAgentOrganizationalReportDataToS3 service API.
    * Added cmdlet Update-WATAgentOrganizationalProfile leveraging the UpdateAgentOrganizationalProfile service API.
    * Added cmdlet Write-WATAgentPreference leveraging the PutAgentPreferences service API.
    * Added cmdlet Write-WATAgentProfilePolicy leveraging the PutAgentProfilePolicy service API.
    * Added cmdlet Write-WATAgentRecommendationPolicy leveraging the PutAgentRecommendationPolicy service API.
    * Modified cmdlet New-WATAgentContext: added parameter Content_OrganizationalUnitId.
    * Modified cmdlet Update-WATAgentContext: added parameter Content_OrganizationalUnitId.
  * Connect Health
    * Added cmdlet Get-CNHDataset leveraging the GetDataset service API.
    * Added cmdlet Get-CNHDatasetList leveraging the ListDatasets service API.
    * Added cmdlet Get-CNHMedicalCodingJob leveraging the GetMedicalCodingJob service API.
    * Added cmdlet New-CNHDataset leveraging the CreateDataset service API.
    * Added cmdlet Remove-CNHDataset leveraging the DeleteDataset service API.
    * Added cmdlet Start-CNHMedicalCodingJob leveraging the StartMedicalCodingJob service API.
    * Added cmdlet Submit-CNHFeedback leveraging the SubmitFeedback service API.
  * EMR Serverless
    * Modified cmdlet Start-EMRServerlessJobRun: added parameter FlexExecution_Enabled.
  * IAM Toolbox (Preview)
    * Added cmdlet Get-IAMTBRequestAuthorizationPolicy leveraging the GetRequestAuthorizationPolicy service API.
  * Network Flow Monitor
    * Added cmdlet Get-NFMMonitorScopeSuggestion leveraging the GetMonitorScopeSuggestions service API.
    * Added cmdlet Get-NFMPerformanceMonitor leveraging the GetPerformanceMonitor service API.
    * Added cmdlet Get-NFMPerformanceMonitorList leveraging the ListPerformanceMonitors service API.
    * Added cmdlet Get-NFMQueryResultsPerformanceMonitor leveraging the GetQueryResultsPerformanceMonitor service API.
    * Added cmdlet Get-NFMQueryStatusPerformanceMonitor leveraging the GetQueryStatusPerformanceMonitor service API.
    * Added cmdlet New-NFMPerformanceMonitor leveraging the CreatePerformanceMonitor service API.
    * Added cmdlet Remove-NFMPerformanceMonitor leveraging the DeletePerformanceMonitor service API.
    * Added cmdlet Start-NFMQueryPerformanceMonitor leveraging the StartQueryPerformanceMonitor service API.
    * Added cmdlet Stop-NFMQueryPerformanceMonitor leveraging the StopQueryPerformanceMonitor service API.
    * Added cmdlet Update-NFMPerformanceMonitor leveraging the UpdatePerformanceMonitor service API.

### 5.0.336 (2026-11-13 20:11Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.2.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Added cmdlet Update-APSImageBuilder leveraging the UpdateImageBuilder service API.
    * Modified cmdlet New-APSImageBuilder: added parameters AgentAccessConfig_S3BucketArn, AgentAccessConfig_ScreenImageFormat, AgentAccessConfig_ScreenResolution, AgentAccessConfig_ScreenshotsUploadEnabled, AgentAccessConfig_Setting and AgentAccessConfig_UserControlMode.
    * Modified cmdlet New-APSStack: added parameters AgentAccessConfig_KmsKeyArn and AgentAccessConfig_ReplaySessionEnabled.
    * Modified cmdlet Update-APSStack: added parameters AgentAccessConfig_KmsKeyArn and AgentAccessConfig_ReplaySessionEnabled.
  * Amazon Cognito Identity Provider
    * Modified cmdlet Get-CGIPUserPoolClientList: added parameter ClientType.
    * Modified cmdlet New-CGIPUserPool: added parameters DcrConfiguration_AllowedScope, DcrConfiguration_AuthenticatedGrantType, DcrConfiguration_EnableStatus, DcrConfiguration_OpenDcrEnabled and DcrConfiguration_OpenDcrGrantType.
    * Modified cmdlet Update-CGIPUserPool: added parameters DcrConfiguration_AllowedScope, DcrConfiguration_AuthenticatedGrantType, DcrConfiguration_EnableStatus, DcrConfiguration_OpenDcrEnabled and DcrConfiguration_OpenDcrGrantType.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2NetworkingFlexCostAllocationPolicy leveraging the ModifyNetworkingFlexCostAllocationPolicy service API.
    * Added cmdlet Get-EC2NetworkingFlexCostAllocationPolicyAssociationDetail leveraging the DescribeNetworkingFlexCostAllocationPolicyAssociations service API.
    * Added cmdlet Get-EC2NetworkingFlexCostAllocationPolicyDetail leveraging the DescribeNetworkingFlexCostAllocationPolicies service API.
    * Added cmdlet Get-EC2NetworkingFlexCostAllocationPolicyVersion leveraging the GetNetworkingFlexCostAllocationPolicyVersions service API.
    * Added cmdlet New-EC2NetworkingFlexCostAllocationPolicy leveraging the CreateNetworkingFlexCostAllocationPolicy service API.
    * Added cmdlet Register-EC2NetworkingFlexCostAllocationPolicy leveraging the AssociateNetworkingFlexCostAllocationPolicy service API.
    * Added cmdlet Remove-EC2NetworkingFlexCostAllocationPolicy leveraging the DeleteNetworkingFlexCostAllocationPolicies service API.
    * Added cmdlet Unregister-EC2NetworkingFlexCostAllocationPolicy leveraging the DisassociateNetworkingFlexCostAllocationPolicy service API.
  * Amazon EventBridge Scheduler
    * Modified cmdlet New-SCHSchedule: added parameters Target_EventBridgePutEventsV2Parameters_DetailType, Target_EventBridgePutEventsV2Parameters_Source and Target_EventBridgePutRawEventsParameters_Metadata.
    * Modified cmdlet Update-SCHSchedule: added parameters Target_EventBridgePutEventsV2Parameters_DetailType, Target_EventBridgePutEventsV2Parameters_Source and Target_EventBridgePutRawEventsParameters_Metadata.
  * Amazon Q Connect
    * Modified cmdlet Invoke-QCMessageTemplate: added parameters Attributes_CaseAttribute, Attributes_CustomerProfileAttributes_CalculatedAttribute and Attributes_CustomerProfileAttributes_Recommendation.
    * Modified cmdlet New-QCMessageTemplate: added parameters DefaultAttributes_CaseAttribute, DefaultAttributes_CustomerProfileAttributes_CalculatedAttribute and DefaultAttributes_CustomerProfileAttributes_Recommendation.
    * Modified cmdlet Update-QCMessageTemplate: added parameters DefaultAttributes_CaseAttribute, DefaultAttributes_CustomerProfileAttributes_CalculatedAttribute and DefaultAttributes_CustomerProfileAttributes_Recommendation.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMClusterExtensionVersionList leveraging the ListClusterExtensionVersions service API.
    * Added cmdlet Get-SMClusterOperationDetail leveraging the DescribeClusterOperation service API.
    * Added cmdlet Get-SMClusterOperationList leveraging the ListClusterOperations service API.
    * Modified cmdlet Get-SMClusterEventList: added parameter OperationId.
  * Amazon Simple Systems Manager (SSM)
    * Modified cmdlet New-SSMCloudConnector: added parameters Configuration_GcpConfiguration_OrganizationId, Configuration_GcpConfiguration_ServiceAccountEmail, Configuration_GcpConfiguration_Targets_Project and Configuration_GcpConfiguration_WorkloadIdentityPoolProvider.
    * Modified cmdlet Update-SSMCloudConnector: added parameters Configuration_GcpConfiguration_OrganizationId, Configuration_GcpConfiguration_ServiceAccountEmail, Configuration_GcpConfiguration_Targets_Project and Configuration_GcpConfiguration_WorkloadIdentityPoolProvider.
  * Amazon VPC Lattice
    * Modified cmdlet Update-VPCLResourceGateway: added parameter ResourceConfigDnsResolution.
  * AWS CloudFormation
    * Added cmdlet Remove-CFNAlias leveraging the RemoveAlias service API.
    * Added cmdlet Set-CFNAlias leveraging the SetAlias service API.
  * AWS DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Msteams_Bidirectional_Enabled and Configuration_Msteams_Bidirectional_RoleArn.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Msteams_Bidirectional_Enabled and Configuration_Msteams_Bidirectional_RoleArn.
  * AWS Lambda
    * Modified cmdlet Publish-LMFunction: added parameters RuntimeConfig_RuntimeAlias and RuntimeConfig_RuntimeArn.
    * Modified cmdlet Update-LMFunctionConfiguration: added parameters RuntimeConfig_RuntimeAlias and RuntimeConfig_RuntimeArn.
  * AWS Lambda Core
    * Added cmdlet Get-LMCRuntime leveraging the GetRuntime service API.
    * Added cmdlet Get-LMCRuntimeAlias leveraging the GetRuntimeAlias service API.
    * Added cmdlet Get-LMCRuntimeAliasList leveraging the ListRuntimeAliases service API.
    * Added cmdlet Get-LMCRuntimeList leveraging the ListRuntimes service API.
    * Added cmdlet Get-LMCRuntimeVersion leveraging the GetRuntimeVersion service API.
    * Added cmdlet Get-LMCRuntimeVersionList leveraging the ListRuntimeVersions service API.
    * Added cmdlet New-LMCRuntime leveraging the CreateRuntime service API.
    * Added cmdlet New-LMCRuntimeAlias leveraging the CreateRuntimeAlias service API.
    * Added cmdlet New-LMCRuntimeVersion leveraging the CreateRuntimeVersion service API.
    * Added cmdlet Remove-LMCRuntime leveraging the DeleteRuntime service API.
    * Added cmdlet Remove-LMCRuntimeAlias leveraging the DeleteRuntimeAlias service API.
    * Added cmdlet Remove-LMCRuntimeVersion leveraging the DeleteRuntimeVersion service API.
    * Added cmdlet Restore-LMCRuntime leveraging the RestoreRuntime service API.
    * Added cmdlet Update-LMCRuntime leveraging the UpdateRuntime service API.
    * Added cmdlet Update-LMCRuntimeAlias leveraging the UpdateRuntimeAlias service API.
    * Added cmdlet Update-LMCRuntimeVersion leveraging the UpdateRuntimeVersion service API.
  * NWFW
    * [Breaking Change] Removed cmdlets Dismount-NWFWRuleGroupsFromProxyConfiguration, Get-NWFWProxyConfigurationDetail, Get-NWFWProxyConfigurationList, Get-NWFWProxyList, Get-NWFWProxyRuleDetail, Get-NWFWProxyRuleGroupDetail, Get-NWFWProxyRuleGroupList, Mount-NWFWRuleGroupsToProxyConfiguration, New-NWFWProxy, New-NWFWProxyConfiguration, New-NWFWProxyRule, New-NWFWProxyRuleGroup, Remove-NWFWProxyConfiguration, Remove-NWFWProxyRule, Remove-NWFWProxyRuleGroup, Update-NWFWProxy, Update-NWFWProxyConfiguration, Update-NWFWProxyRule, Update-NWFWProxyRuleGroupPriority and Update-NWFWProxyRulePriority.
    * [Breaking Change] Modified cmdlet New-NWFWFirewall: removed parameters NatGatewayMapping and NoSourcePreservation; added parameters NatGatewayCreateMapping, ProxySettings_CertificateArn, ProxySettings_DomainName and TransparentFilteringNatScope.
    * Modified cmdlet Register-NWFWSubnet: added parameter NatGatewayCreateMapping.
    * Modified cmdlet Remove-NWFWFirewall: added parameter DeleteAssociatedNatGateway.
    * Modified cmdlet Update-NWFWProxySetting: added parameters ProxySettings_CertificateArn and ProxySettings_DomainName.
  * IAM Roles Anywhere
    * Modified cmdlet Import-IAMRACrl: added parameter AliasName.
    * Modified cmdlet New-IAMRAProfile: added parameter AliasName.
    * Modified cmdlet New-IAMRATrustAnchor: added parameter AliasName.
    * Modified cmdlet Update-IAMRACrl: added parameter AliasName.
    * Modified cmdlet Update-IAMRAProfile: added parameter AliasName.
    * Modified cmdlet Update-IAMRATrustAnchor: added parameter AliasName.
  * Service display names (ServiceName, as shown by Get-AWSService and in cmdlet help) now follow each service's model and may change when a service is renamed. Services whose display name differs from their model switch to the model's name the next time they are updated. Scripts that look up services by display name (`Get-AWSService -Service "<name>"`, `Get-AWSCmdletName -Service "<name>"`) may stop matching; use the noun prefix (for example `-Service CONN`) for stable lookups.

### 5.0.335 (2026-11-12 20:44Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.1.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * [Breaking Change] Removed support for AWS Import/Export
  * Amazon CloudWatch
    * Added cmdlet Get-CWMetricDataQueryDefinition leveraging the GetMetricDataQueryDefinition service API.
    * Added cmdlet Get-CWMetricDataQueryDefinitionList leveraging the ListMetricDataQueryDefinitions service API.
    * Added cmdlet Remove-CWMetricDataQueryDefinition leveraging the DeleteMetricDataQueryDefinition service API.
    * Added cmdlet Write-CWMetricDataQueryDefinition leveraging the PutMetricDataQueryDefinition service API.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2MetricCategory leveraging the ModifyMetricCategory service API.
    * Added cmdlet Get-EC2MetricCategoryDetail leveraging the DescribeMetricCategories service API.
    * Added cmdlet New-EC2MetricCategory leveraging the CreateMetricCategory service API.
    * Added cmdlet Remove-EC2MetricCategory leveraging the DeleteMetricCategory service API.
    * Modified cmdlet Edit-EC2AccountVpcEncryptionControl: added parameters ApiGatewayV2 and GlobalAccelerator.
    * Modified cmdlet Edit-EC2VpcEncryptionControl: added parameters ApiGatewayV2Exclusion and GlobalAcceleratorExclusion.
    * Modified cmdlet New-EC2Vpc: added parameters VpcEncryptionControl_ApiGatewayV2Exclusion and VpcEncryptionControl_GlobalAcceleratorExclusion.
    * Modified cmdlet Start-EC2InstanceMonitoring: added parameter MetricCategoryId.
    * Modified cmdlet Stop-EC2InstanceMonitoring: added parameter MetricCategoryId.
  * Amazon GuardDuty
    * Added cmdlet Get-GDInvestigationRecordList leveraging the ListInvestigationRecords service API.
    * Modified cmdlet Get-GDInvestigation: added parameter SummaryFormat.
    * Modified cmdlet Get-GDInvestigationList: added parameter FilterCriteria_Criterion.
  * Amazon Lightsail
    * Added cmdlet Get-LSSubdomain leveraging the GetSubdomains service API.
    * Added cmdlet New-LSSubdomain leveraging the CreateSubdomain service API.
    * Added cmdlet Remove-LSSubdomain leveraging the DeleteSubdomain service API.
    * Added cmdlet Test-LSSubdomainAvailability leveraging the CheckSubdomainAvailability service API.
    * Added cmdlet Update-LSSubdomainAssociation leveraging the UpdateSubdomainAssociation service API.
    * Modified cmdlet New-LSDistribution: added parameter SubdomainName.
  * Amazon Route 53
    * Added cmdlet Get-R53ResourceRecordSetProtectionList leveraging the ListResourceRecordSetProtections service API.
    * Added cmdlet New-R53ResourceRecordSetProtection leveraging the CreateResourceRecordSetProtections service API.
    * Added cmdlet Remove-R53ResourceRecordSetProtection leveraging the DeleteResourceRecordSetProtections service API.
  * AmazonMWAA
    * Modified cmdlet New-MWAAEnvironment: added parameters IdentityCenterConfiguration_IdentityStoreId, IdentityCenterConfiguration_StartUrl and Team.
    * Modified cmdlet Update-MWAAEnvironment: added parameters IdentityCenterConfiguration_IdentityStoreId, IdentityCenterConfiguration_StartUrl, Teams_AddOrUpdate and Teams_Remove.
  * AmazonMWAAServerless
    * Added cmdlet New-MWAASAirflowUiUrl leveraging the CreateAirflowUiUrl service API.
  * AWS Elemental MediaConnect
    * Modified cmdlet New-EMCNRouterInput: added parameters Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingConfiguration_Automatic, Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingConfiguration_Manual_ApplicationName, Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingConfiguration_Manual_StreamName, Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingType and Configuration_Standard_ProtocolConfiguration_RtmpPush_Port.
    * Modified cmdlet New-EMCNRouterOutput: added parameters FabricConfiguration_SwitchingConfiguration_Immediate, FabricConfiguration_SwitchingConfiguration_KeyFrame_KeyFrameWaitMillisecond, FabricConfiguration_SwitchingMode, Processors_SingleProgramTransportStreamPidMap_Auto_PidsPerProgram, Processors_SingleProgramTransportStreamPidMap_Auto_StartPid, Processors_SingleProgramTransportStreamPidMap_DefaultAction, Processors_SingleProgramTransportStreamPidMap_ProgramClockReferencePid_Passthrough, Processors_SingleProgramTransportStreamPidMap_ProgramClockReferencePid_Set, Processors_SingleProgramTransportStreamPidMap_ProgramMapTablePid_Passthrough, Processors_SingleProgramTransportStreamPidMap_ProgramMapTablePid_Set, Processors_SingleProgramTransportStreamPidMap_ProgramNumber_Passthrough, Processors_SingleProgramTransportStreamPidMap_ProgramNumber_Set, Processors_SingleProgramTransportStreamPidMap_Rule, Processors_SingleProgramTransportStreamPidMap_TransportStreamId_Passthrough and Processors_SingleProgramTransportStreamPidMap_TransportStreamId_Set.
    * Modified cmdlet Update-EMCNFlowOutput: added parameters RtmpPushSettings_ApplicationName, RtmpPushSettings_StreamName, RtmpPushSettings_TlsEncryption_EncryptionConfiguration_Public and RtmpPushSettings_TlsEncryption_EncryptionType.
    * Modified cmdlet Update-EMCNFlowSource: added parameters RtmpPushSettings_NamingConfiguration_Automatic, RtmpPushSettings_NamingConfiguration_Manual_ApplicationName and RtmpPushSettings_NamingConfiguration_Manual_StreamName.
    * Modified cmdlet Update-EMCNRouterInput: added parameters Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingConfiguration_Automatic, Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingConfiguration_Manual_ApplicationName, Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingConfiguration_Manual_StreamName, Configuration_Standard_ProtocolConfiguration_RtmpPush_NamingType and Configuration_Standard_ProtocolConfiguration_RtmpPush_Port.
    * Modified cmdlet Update-EMCNRouterOutput: added parameters FabricConfiguration_SwitchingConfiguration_Immediate, FabricConfiguration_SwitchingConfiguration_KeyFrame_KeyFrameWaitMillisecond, FabricConfiguration_SwitchingMode, Processors_SingleProgramTransportStreamPidMap_Auto_PidsPerProgram, Processors_SingleProgramTransportStreamPidMap_Auto_StartPid, Processors_SingleProgramTransportStreamPidMap_DefaultAction, Processors_SingleProgramTransportStreamPidMap_ProgramClockReferencePid_Passthrough, Processors_SingleProgramTransportStreamPidMap_ProgramClockReferencePid_Set, Processors_SingleProgramTransportStreamPidMap_ProgramMapTablePid_Passthrough, Processors_SingleProgramTransportStreamPidMap_ProgramMapTablePid_Set, Processors_SingleProgramTransportStreamPidMap_ProgramNumber_Passthrough, Processors_SingleProgramTransportStreamPidMap_ProgramNumber_Set, Processors_SingleProgramTransportStreamPidMap_Rule, Processors_SingleProgramTransportStreamPidMap_TransportStreamId_Passthrough and Processors_SingleProgramTransportStreamPidMap_TransportStreamId_Set.
  * AWS Elemental MediaTailor
    * Modified cmdlet Write-EMTFunction: added parameters HlsTagProcessorConfiguration_Output, HlsTagProcessorConfiguration_RunCondition, HlsTagProcessorConfiguration_Runtime and HlsTagProcessorConfiguration_TagFilter.
  * AWS Secrets Manager
    * Added cmdlet Add-SECCrossAccountReplica leveraging the AssociateCrossAccountReplica service API.
    * Added cmdlet Get-SECResourcePolicyList leveraging the ListResourcePolicies service API.
    * Added cmdlet Remove-SECCrossAccountReplica leveraging the DisassociateCrossAccountReplica service API.
    * Modified cmdlet Get-SECResourcePolicy: added parameter PolicyName.
    * Modified cmdlet New-SECSecret: added parameter CrossAccountPrimaryARN.
    * Modified cmdlet Remove-SECResourcePolicy: added parameter PolicyName.
    * Modified cmdlet Write-SECResourcePolicy: added parameter PolicyName.
  * AWS Security Agent
    * Modified cmdlet New-SECAGPentest: added parameter CleanUpStrategy.
    * Modified cmdlet Update-SECAGPentest: added parameter CleanUpStrategy.
  * AWS Single Sign-On Admin
    * Modified cmdlet Update-SSOADMNInstance: added parameters NetworkConfiguration_AllowSourceIp, NetworkConfiguration_ExcludeApplicationArn, NetworkConfiguration_RestrictSourceVpc and NetworkConfiguration_VpceAccessRequired.
  * Oracle Database@Amazon Web Services
    * Added cmdlet Add-ODBVirtualMachinesToCloudVmCluster leveraging the AssociateVirtualMachinesToCloudVmCluster service API.
    * Added cmdlet Remove-ODBVirtualMachinesFromCloudVmCluster leveraging the DisassociateVirtualMachinesFromCloudVmCluster service API.
    * Added cmdlet Update-ODBCloudAutonomousVmCluster leveraging the UpdateCloudAutonomousVmCluster service API.
    * Added cmdlet Update-ODBCloudExadataInfrastructureStorageCapacity leveraging the UpdateCloudExadataInfrastructureStorageCapacity service API.
    * Added cmdlet Update-ODBCloudVmCluster leveraging the UpdateCloudVmCluster service API.
    * Modified cmdlet Update-ODBCloudExadataInfrastructure: added parameters ComputeCount, DisplayName and StorageCount.

### 5.0.334 (2026-11-12 00:38Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.1.0.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.333 (2026-11-11 20:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.368.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCAgentRuntime: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet New-BACCGateway: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet New-BACCHarness: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameter Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_CertificateConfiguration.
    * Modified cmdlet New-BACCPaymentManager: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet New-BACCRegistry: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet Update-BACCGateway: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet Update-BACCHarness: added parameter AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameter Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_CertificateConfiguration.
    * Modified cmdlet Update-BACCPaymentManager: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_CertificateConfiguration.
    * Modified cmdlet Update-BACCRegistry: added parameter AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_CertificateConfiguration.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPUserPoolClientSessionConfiguration leveraging the GetUserPoolClientSessionConfiguration service API.
    * Added cmdlet Get-CGIPUserPoolSessionConfiguration leveraging the GetUserPoolSessionConfiguration service API.
    * Added cmdlet Get-CGIPUserSessionList leveraging the ListUserSessions service API.
    * Added cmdlet Get-CGIPUserSessionListAdmin leveraging the AdminListUserSessions service API.
    * Added cmdlet Revoke-CGIPUserSession leveraging the RevokeUserSession service API.
    * Added cmdlet Revoke-CGIPUserSessionAdmin leveraging the AdminRevokeUserSession service API.
    * Added cmdlet Set-CGIPUserPoolClientSessionConfiguration leveraging the SetUserPoolClientSessionConfiguration service API.
    * Added cmdlet Set-CGIPUserPoolSessionConfiguration leveraging the SetUserPoolSessionConfiguration service API.
    * Modified cmdlet Revoke-CGIPToken: added parameter RevokeAssociatedSession.
  * Amazon Config
    * Modified cmdlet Write-CFGConnector: added parameters ConnectorConfiguration_Gcp_GcpOrganizationId, ConnectorConfiguration_Gcp_ServiceAccountEmail and ConnectorConfiguration_Gcp_WorkloadIdentityPoolProvider.
  * Amazon Connect Cases
    * Added cmdlet Get-CCASMergeCasesStatus leveraging the GetMergeCasesStatus service API.
    * Added cmdlet Start-CCASMergeCase leveraging the StartMergeCases service API.
  * Amazon Kinesis Analytics V2
    * Added cmdlet Export-KINA2Snapshot leveraging the ExportSnapshot service API.
    * Added cmdlet Get-KINA2SnapshotDetail leveraging the DescribeSnapshot service API.
    * Added cmdlet Get-KINA2SnapshotList leveraging the ListSnapshots service API.
    * Added cmdlet Get-KINA2SnapshotOperationDetail leveraging the DescribeSnapshotOperation service API.
    * Added cmdlet Get-KINA2SnapshotOperationList leveraging the ListSnapshotOperations service API.
    * Added cmdlet Import-KINA2Snapshot leveraging the ImportSnapshot service API.
    * Added cmdlet New-KINA2Snapshot leveraging the CreateSnapshot service API.
    * Added cmdlet Remove-KINA2Snapshot leveraging the DeleteSnapshot service API.
  * Amazon Marketplace Metering
    * Modified cmdlet Send-MMMeteringData: added parameter UsageQuantityAsDecimal.

### 5.0.332 (2026-11-10 20:00Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.367.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCAgentRuntime: added parameters HooksConfiguration_Build_Warmup_Action_HttpPost_Path, HooksConfiguration_Build_Warmup_Action_HttpPost_Port and ResourceConfiguration.
    * Modified cmdlet New-BACCGateway: added parameters DomainOverride_AlternateDomain and DomainOverride_DefaultDomain.
    * Modified cmdlet Update-BACCAgentRuntime: added parameters HooksConfiguration_Build_Warmup_Action_HttpPost_Path, HooksConfiguration_Build_Warmup_Action_HttpPost_Port and ResourceConfiguration.
    * Modified cmdlet Update-BACCGateway: added parameters DomainOverride_AlternateDomain and DomainOverride_DefaultDomain.
  * Amazon CloudWatch Omni
    * Added cmdlet Get-CWOMSpaceDataAccess leveraging the GetSpaceDataAccess service API.
  * Amazon GameLift Service
    * Modified cmdlet New-GMLGameSessionQueue: added parameter LogConfiguration_DeliveryDestination.
    * Modified cmdlet Update-GMLGameSessionQueue: added parameters AddLogDeliveryDestination and RemoveLogDeliveryDestination.
  * Amazon Lake Formation
    * Added cmdlet Get-LKFGlueFunctionSessionContext leveraging the GetGlueFunctionSessionContext service API.
    * Added cmdlet Get-LKFTemporaryGlueFunctionCredential leveraging the GetTemporaryGlueFunctionCredentials service API.
    * Modified cmdlet Add-LKFLFTagsToResource: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Dismount-LKFRLSPolicy: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Get-LKFLakeFormationOptInList: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Get-LKFPermissionList: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Get-LKFResourceLFTag: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Get-LKFRLSPolicyAttachmentList: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Grant-LKFPermission: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Mount-LKFRLSPolicy: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet New-LKFLakeFormationOptIn: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Remove-LKFLakeFormationOptIn: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Remove-LKFLFTagsFromResource: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
    * Modified cmdlet Revoke-LKFPermission: added parameters Resource_AnyResource_CatalogId, Resource_AnyResource_ResourceType, Resource_UserDefinedFunction_CatalogId, Resource_UserDefinedFunction_DatabaseName, Resource_UserDefinedFunction_Name and Resource_UserDefinedFunction_UserDefinedFunctionWildcard.
  * Amazon Network Firewall
    * Added cmdlet Get-NWFWFirewallPoliciesV2List leveraging the ListFirewallPoliciesV2 service API.
    * Added cmdlet Get-NWFWFirewallPolicyV2Detail leveraging the DescribeFirewallPolicyV2 service API.
    * Added cmdlet New-NWFWFirewallPolicyV2 leveraging the CreateFirewallPolicyV2 service API.
    * Added cmdlet Remove-NWFWFirewallPolicyV2 leveraging the DeleteFirewallPolicyV2 service API.
    * Added cmdlet Update-NWFWFirewallPolicyV2 leveraging the UpdateFirewallPolicyV2 service API.
    * Modified cmdlet Get-NWFWRuleGroup: added parameter RuleOutputFormat.
    * Modified cmdlet New-NWFWRuleGroup: added parameters FirewallRuleGroup_ReferenceSets_IPSetReference, FirewallRuleGroup_RulesSource_FirewallRule, FirewallRuleGroup_RulesSource_RulesSourceList_GeneratedRulesType, FirewallRuleGroup_RulesSource_RulesSourceList_Target, FirewallRuleGroup_RulesSource_RulesSourceList_TargetType, FirewallRuleGroup_RulesSource_RulesString, FirewallRuleGroup_RuleVariables_IPSet, FirewallRuleGroup_RuleVariables_PortSet, IpsRuleGroup_ReferenceSets_IPSetReference, IpsRuleGroup_RulesSource_RulesString, IpsRuleGroup_RuleVariables_IPSet and IpsRuleGroup_RuleVariables_PortSet.
    * Modified cmdlet Update-NWFWRuleGroup: added parameters FirewallRuleGroup_ReferenceSets_IPSetReference, FirewallRuleGroup_RulesSource_FirewallRule, FirewallRuleGroup_RulesSource_RulesSourceList_GeneratedRulesType, FirewallRuleGroup_RulesSource_RulesSourceList_Target, FirewallRuleGroup_RulesSource_RulesSourceList_TargetType, FirewallRuleGroup_RulesSource_RulesString, FirewallRuleGroup_RuleVariables_IPSet, FirewallRuleGroup_RuleVariables_PortSet, IpsRuleGroup_ReferenceSets_IPSetReference, IpsRuleGroup_RulesSource_RulesString, IpsRuleGroup_RuleVariables_IPSet and IpsRuleGroup_RuleVariables_PortSet.
  * Amazon Parallel Computing Service
    * Modified cmdlet New-PCSComputeNodeGroup: added parameters LaunchTemplateMode, SecurityGroupId and SshKeyName.
    * Modified cmdlet Update-PCSComputeNodeGroup: added parameters LaunchTemplateMode, SecurityGroupId and SshKeyName.
  * Amazon Route 53 Profiles
    * Added cmdlet Update-R53PProfileAssociation leveraging the UpdateProfileAssociation service API.
    * Modified cmdlet Get-R53PProfileResourceAssociationList: added parameter ResourceArn.
    * Modified cmdlet New-R53PProfileAssociation: added parameter Priority.
  * Amazon S3 Tables
    * Added cmdlet Get-S3TTableBucketLogging leveraging the GetTableBucketLogging service API.
    * Added cmdlet Write-S3TTableBucketLogging leveraging the PutTableBucketLogging service API.
  * **BREAKING CHANGE**: Cmdlets whose default output is a single property marked sensitive by the service now redact it on display. For these 57 cmdlets, `Out-File`, `>`, `Out-String`, native pipes and captured child `pwsh` output now write the redaction text (for example `Get-SECRandomPassword > pw.txt`). To get the value, use `-Select <PropertyName>` (for example `-Select RandomPassword`) or run `Set-AWSSensitiveDataConfiguration -ShowSensitiveData $true`. The first time each of these cmdlets redacts in a session, it also writes a host note naming the `-Select` property, which `-InformationAction Ignore` silences. `Format-Table` and `Format-List` now mask sensitive properties on any response type. With redaction on, `Format-Table Key,Value` on a returned tag map prints blank rows. Pipe `.GetEnumerator()` instead.

### 5.0.331 (2026-11-09 20:29Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.366.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Batch
    * Modified cmdlet Register-BATJobDefinition: added parameters EksProperties_PodProperties_SecurityContext_FsGroup, EksProperties_PodProperties_SecurityContext_RunAsGroup, EksProperties_PodProperties_SecurityContext_RunAsNonRoot, EksProperties_PodProperties_SecurityContext_RunAsUser, EksProperties_PodProperties_SecurityContext_SeccompProfile_LocalhostProfile and EksProperties_PodProperties_SecurityContext_SeccompProfile_Type.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Invoke-BACWebSearch leveraging the InvokeWebSearch service API.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameter ManagedInstancesProvider_InstanceLaunchTemplate_NitroEnclavesEnabled.
    * Modified cmdlet Register-ECSTaskDefinition: added parameters TrustedExecutionConfiguration_AttestationPolicy and TrustedExecutionConfiguration_IsolationMode.
  * Amazon Elasticsearch
    * Added cmdlet Update-ESClone leveraging the UpdateClone service API.
    * Modified cmdlet Update-ESElasticsearchDomain: added parameters DeploymentStrategyOptions_ClonedBlueGreenOptions_RetentionOptions_RetentionAction, DeploymentStrategyOptions_ClonedBlueGreenOptions_RetentionOptions_RetentionInHour and DeploymentStrategyOptions_DeploymentStrategy.
  * Amazon Glue
    * Added cmdlet Get-GLUEDataQualityEvaluationConfig leveraging the GetDataQualityEvaluationConfig service API.
    * Added cmdlet Get-GLUEDataQualityEvaluationConfigList leveraging the ListDataQualityEvaluationConfigs service API.
    * Added cmdlet New-GLUEDataQualityEvaluationConfig leveraging the CreateDataQualityEvaluationConfig service API.
    * Added cmdlet Remove-GLUEDataQualityEvaluationConfig leveraging the DeleteDataQualityEvaluationConfig service API.
    * Added cmdlet Update-GLUEDataQualityEvaluationConfig leveraging the UpdateDataQualityEvaluationConfig service API.
    * Modified cmdlet Get-GLUEDataQualityResultList: added parameters Filter_DataQualityEvaluationConfig and Filter_EvaluationRunMode.
    * Modified cmdlet Get-GLUEDataQualityResultsV2List: added parameters Filter_DataQualityEvaluationConfig and Filter_EvaluationRunMode.
  * Amazon OpenSearch Service
    * Added cmdlet Update-OSClone leveraging the UpdateClone service API.
    * Modified cmdlet Update-OSDomain: added parameters DeploymentStrategyOptions_ClonedBlueGreenOptions_RetentionOptions_RetentionAction, DeploymentStrategyOptions_ClonedBlueGreenOptions_RetentionOptions_RetentionInHour and DeploymentStrategyOptions_DeploymentStrategy.
  * Amazon S3 Control
    * Modified cmdlet Get-S3CCallerAccessGrantList: added parameter InstanceScope.
    * Modified cmdlet Get-S3CDataAccess: added parameter InstanceScope.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMClusterExtensionDetail leveraging the DescribeClusterExtension service API.
    * Added cmdlet Get-SMClusterExtensionList leveraging the ListClusterExtensions service API.
    * Added cmdlet New-SMClusterExtension leveraging the CreateClusterExtension service API.
    * Added cmdlet Remove-SMClusterExtension leveraging the DeleteClusterExtension service API.
    * Added cmdlet Update-SMClusterExtension leveraging the UpdateClusterExtension service API.
    * Modified cmdlet Get-SMPipeline: added parameter PipelineVersionAlias.
    * Modified cmdlet Get-SMPipelineExecutionList: added parameter PipelineVersionAlias.
    * Modified cmdlet Get-SMPipelineList: added parameter ManagedBy.
    * Modified cmdlet New-SMPipeline: added parameter PipelineVersionAlias.
    * Modified cmdlet Start-SMPipelineExecution: added parameters PipelineVersionAlias and RoleArn.
    * Modified cmdlet Update-SMPipeline: added parameter PipelineVersionAlias.
    * Modified cmdlet Update-SMPipelineVersion: added parameters PipelineVersionAliasOperations_Add and PipelineVersionAliasOperations_Remove.
  * Amazon Sign-In Data Plane
    * Added cmdlet New-AMSPBearerToken leveraging the CreateBearerToken service API.

### 5.0.330 (2026-11-06 20:30Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.365.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agents for Amazon Bedrock
    * Modified cmdlet Update-AABKnowledgeBase: added parameter MetadataConfiguration.
  * Amazon Athena
    * Added cmdlet Get-ATHSystemTableConfiguration leveraging the GetSystemTableConfiguration service API.
    * Added cmdlet Get-ATHSystemTableStatusList leveraging the ListSystemTableStatuses service API.
    * Added cmdlet New-ATHSystemTableConfiguration leveraging the CreateSystemTableConfiguration service API.
    * Added cmdlet Remove-ATHSystemTableConfiguration leveraging the DeleteSystemTableConfiguration service API.
    * Added cmdlet Update-ATHSystemTableConfiguration leveraging the UpdateSystemTableConfiguration service API.
    * Modified cmdlet New-ATHWorkGroup: added parameter Configuration_SystemTableStatus.
  * Amazon Auto Scaling
    * Modified cmdlet Get-ASAutoScalingGroup: added parameter IncludeManagedResource.
    * Modified cmdlet Get-ASAutoScalingInstance: added parameter IncludeManagedResource.
    * Modified cmdlet Get-ASNotificationConfiguration: added parameter IncludeManagedResource.
    * Modified cmdlet Get-ASPolicy: added parameter IncludeManagedResource.
    * Modified cmdlet Get-ASScalingActivity: added parameter IncludeManagedResource.
    * Modified cmdlet Get-ASScheduledAction: added parameter IncludeManagedResource.
    * Modified cmdlet Get-ASTag: added parameter IncludeManagedResource.
  * Amazon Connect Cases
    * Added cmdlet New-CCASRelatedItemBatch leveraging the BatchCreateRelatedItem service API.
    * Added cmdlet Update-CCASCaseBatch leveraging the BatchUpdateCase service API.
  * Amazon DataZone
    * Modified cmdlet Update-DZConnection: added parameters Props_GlueProperties_GlueConnectionInput_AuthenticationConfiguration_OAuth2Properties_OAuth2ClientApplication_AWSManagedClientApplicationReference, Props_GlueProperties_GlueConnectionInput_AuthenticationConfiguration_OAuth2Properties_OAuth2ClientApplication_UserManagedClientApplicationClientId, Props_GlueProperties_GlueConnectionInput_AuthenticationConfiguration_OAuth2Properties_OAuth2GrantType, Props_GlueProperties_GlueConnectionInput_AuthenticationConfiguration_OAuth2Properties_TokenUrl, Props_GlueProperties_GlueConnectionInput_AuthenticationConfiguration_OAuth2Properties_TokenUrlParametersMap, Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_OAuth2Properties_OAuth2ClientApplication_AWSManagedClientApplicationReference, Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_OAuth2Properties_OAuth2ClientApplication_UserManagedClientApplicationClientId, Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_OAuth2Properties_OAuth2GrantType, Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_OAuth2Properties_TokenUrl and Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_OAuth2Properties_TokenUrlParametersMap.
  * Amazon Elemental MediaConvert
    * Modified cmdlet New-EMCJob: added parameter ElementalInferenceSettings_FeedConfigurationSource_FeedArn.
    * Modified cmdlet New-EMCJobTemplate: added parameter ElementalInferenceSettings_FeedConfigurationSource_FeedArn.
    * Modified cmdlet Update-EMCJobTemplate: added parameter ElementalInferenceSettings_FeedConfigurationSource_FeedArn.
  * Amazon Resource Access Manager (RAM)
    * Added cmdlet Update-RAMPermission leveraging the UpdatePermission service API.
    * Modified cmdlet Add-RAMPermissionToResourceShare: added parameter PermissionTemplateParameter.
    * Modified cmdlet Edit-RAMPermissionAssociation: added parameter PermissionTemplateParameter.
    * Modified cmdlet Get-RAMPermission: added parameter PermissionTemplateParameter.
    * Modified cmdlet Get-RAMPermissionAssociationList: added parameters ResourceOwner and ResourceShareArn.
    * Modified cmdlet Get-RAMPermissionList: added parameters PermissionStatus and ResourceOwner.
    * Modified cmdlet New-RAMPermission: added parameter PermissionTemplateParameter.
    * Modified cmdlet New-RAMPermissionVersion: added parameter PermissionTemplateParameter.
    * Modified cmdlet New-RAMResourceShare: added parameter PermissionTemplateParameter.
  * Amazon Systems Manager
    * Added cmdlet Register-SSMDefaultHostManagementConfiguration leveraging the RegisterDefaultHostManagementConfiguration service API.
    * Added cmdlet Unregister-SSMDefaultHostManagementConfiguration leveraging the DeregisterDefaultHostManagementConfiguration service API.

### 5.0.329 (2026-11-05 20:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.364.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Account Access Runtime. Added cmdlets to support the service. Cmdlets for the service have the noun prefix ACCAR and can be listed using the command 'Get-AWSCmdletName -Service ACCAR'.
  * Amazon Bedrock Agent Runtime
    * Modified cmdlet Get-BARDocumentContent: added parameter MediaId.
  * Amazon DataSync
    * Modified cmdlet New-DSYNLocationAzureBlob: added parameters FederatedIdentity_AwsIamRole, FederatedIdentity_AzureOidc_ClientId and FederatedIdentity_AzureOidc_TenantId.
    * Modified cmdlet New-DSYNLocationObjectStorage: added parameters FederatedIdentity_AwsIamRole, FederatedIdentity_ExternalIdentity_GoogleOidc_IdentityPoolName, FederatedIdentity_ExternalIdentity_GoogleOidc_IdentityProviderName, FederatedIdentity_ExternalIdentity_GoogleOidc_ProjectName and FederatedIdentity_ExternalIdentity_GoogleOidc_ProjectNumber.
    * Modified cmdlet Update-DSYNLocationAzureBlob: added parameters FederatedIdentity_AwsIamRole, FederatedIdentity_AzureOidc_ClientId and FederatedIdentity_AzureOidc_TenantId.
    * Modified cmdlet Update-DSYNLocationObjectStorage: added parameters FederatedIdentity_AwsIamRole, FederatedIdentity_ExternalIdentity_GoogleOidc_IdentityPoolName, FederatedIdentity_ExternalIdentity_GoogleOidc_IdentityProviderName, FederatedIdentity_ExternalIdentity_GoogleOidc_ProjectName and FederatedIdentity_ExternalIdentity_GoogleOidc_ProjectNumber.
  * Amazon Glue
    * Added cmdlet Get-GLUEJobUpgradeAnalysis leveraging the GetJobUpgradeAnalysis service API.
    * Added cmdlet Start-GLUEJobUpgradeAnalysis leveraging the StartJobUpgradeAnalysis service API.
    * Added cmdlet Stop-GLUEJobUpgradeAnalysis leveraging the StopJobUpgradeAnalysis service API.
  * Amazon Q Connect
    * Added cmdlet Register-QCAssistantReplicaKey leveraging the RegisterAssistantReplicaKey service API.
    * Added cmdlet Register-QCKnowledgeBaseReplicaKey leveraging the RegisterKnowledgeBaseReplicaKey service API.
    * Modified cmdlet New-QCAssistant: added parameter ServerSideEncryptionConfiguration_ReplicaKmsKey.
    * Modified cmdlet New-QCKnowledgeBase: added parameter ServerSideEncryptionConfiguration_ReplicaKmsKey.
  * Amazon QuickSight
    * Added cmdlet Get-QSResourcePermissionDetail leveraging the DescribeResourcePermissions service API.
    * Added cmdlet Update-QSResourcePermission leveraging the UpdateResourcePermissions service API.
  * Amazon Route 53 Domains
    * Added cmdlet Restore-R53DDomain leveraging the RestoreDomain service API.
  * Amazon WAF V2
    * Modified cmdlet New-WAF2RuleGroup: added parameter MonetizationConfig_ConnectedAccountConfig.
    * Modified cmdlet New-WAF2WebACL: added parameter MonetizationConfig_ConnectedAccountConfig.
    * Modified cmdlet Update-WAF2RuleGroup: added parameter MonetizationConfig_ConnectedAccountConfig.
    * Modified cmdlet Update-WAF2WebACL: added parameter MonetizationConfig_ConnectedAccountConfig.

### 5.0.328 (2026-11-04 21:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.363.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AmazonMWAAServerless
    * Modified cmdlet New-MWAASWorkflow: added parameter Environment_Variable.
    * Modified cmdlet Update-MWAASWorkflow: added parameter Environment_Variable.
  * Amazon Application Migration Service
    * Modified cmdlet New-MGNNetworkMigrationDefinition: added parameter ClientToken.
  * Amazon Connect Contact Lens
    * Modified cmdlet Get-CCLRealtimeContactAnalysisSegmentList: added parameters ListFilter_CategoriesAttributeFilter_AndCondition_TagCondition, ListFilter_CategoriesAttributeFilter_OrCondition, ListFilter_CategoriesAttributeFilter_TagCondition_ComparisonType, ListFilter_CategoriesAttributeFilter_TagCondition_TagKey and ListFilter_CategoriesAttributeFilter_TagCondition_TagValue.
  * Amazon DynamoDB
    * Added cmdlet Get-DDBBulkOperationDetail leveraging the DescribeBulkOperation service API.
    * Added cmdlet Get-DDBBulkOperationList leveraging the ListBulkOperations service API.
    * Added cmdlet Start-DDBBulkPutItem leveraging the StartBulkPutItems service API.
    * Added cmdlet Stop-DDBBulkOperation leveraging the CancelBulkOperation service API.
  * Amazon IAM Roles Anywhere
    * Modified cmdlet New-IAMRATrustAnchor: added parameter CrlDpRevocationEnabled.
    * Modified cmdlet Update-IAMRATrustAnchor: added parameter CrlDpRevocationEnabled.
  * Amazon IoT SiteWise
    * Modified cmdlet New-IOTSWDatasetExportJob: added parameter JobName.
  * Amazon Polly
    * Added cmdlet Add-POLResourceTag leveraging the TagResource service API.
    * Added cmdlet Get-POLResourceTag leveraging the ListTagsForResource service API.
    * Added cmdlet Remove-POLResourceTag leveraging the UntagResource service API.
    * Modified cmdlet Write-POLLexicon: added parameter Tag.
  * Amazon Relational Database Service
    * Modified cmdlet Copy-RDSDBSnapshot: added parameter TagSpecification.
  * Amazon S3 Tables
    * Added cmdlet Complete-S3TTableMigration leveraging the CompleteTableMigration service API.
    * Added cmdlet Get-S3TTableMigration leveraging the GetTableMigration service API.
    * Added cmdlet Get-S3TTableMigrationList leveraging the ListTableMigrations service API.
    * Added cmdlet Start-S3TTableMigration leveraging the StartTableMigration service API.
    * Added cmdlet Sync-S3TTableMigration leveraging the SyncTableMigration service API.
    * Added cmdlet Update-S3TTableMigration leveraging the UpdateTableMigration service API.
  * Amazon Security Hub
    * Added cmdlet Get-SHUBSoftwareResourcesV2 leveraging the GetSoftwareResourcesV2 service API.
    * Added cmdlet Get-SHUBSoftwareStatisticsV2 leveraging the GetSoftwareStatisticsV2 service API.
    * Added cmdlet Get-SHUBSoftwareV2 leveraging the GetSoftwareV2 service API.

### 5.0.327 (2026-10-30 19:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.362.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Logs
    * Modified cmdlet Remove-CWLAccountPolicy: added parameter DryRun.
    * Modified cmdlet Write-CWLAccountPolicy: added parameter DryRun.
  * Amazon Connect Service
    * Modified cmdlet Get-CONNRealtimeContactAnalysisSegmentsV2List: added parameters ListFilter_CategoriesAttributeFilter_AndCondition_TagCondition, ListFilter_CategoriesAttributeFilter_OrCondition, ListFilter_CategoriesAttributeFilter_TagCondition_TagKey and ListFilter_CategoriesAttributeFilter_TagCondition_TagValue.
  * Amazon DocumentDB (with MongoDB compatibility)
    * Added cmdlet Get-DOCServerlessV2PlatformVersionDetail leveraging the DescribeServerlessV2PlatformVersions service API.
  * Amazon Lambda
    * Modified cmdlet New-LMEventSourceMapping: added parameter SelfManagedKafkaEventSourceConfig_ConsumptionMode.
    * Modified cmdlet Update-LMEventSourceMapping: added parameter SelfManagedKafkaEventSourceConfig_ConsumptionMode.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRun: added parameter OutputUriPrefixMode.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMInferenceComponent: added parameter Specification_ComputeResourceRequirements_AcceleratorPartitionType.
    * Modified cmdlet Update-SMInferenceComponent: added parameter Specification_ComputeResourceRequirements_AcceleratorPartitionType.
  * Amazon Timestream InfluxDB
    * Modified cmdlet New-TIDBDbCluster: added parameter DeploymentConfiguration_InfluxDBv3Enterprise_NodeGroup.
    * Modified cmdlet Update-TIDBDbCluster: added parameter DeploymentConfiguration_InfluxDBv3Enterprise_NodeGroup.

### 5.0.326 (2026-10-29 18:54Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.361.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCAgentRuntime: added parameters AllowedPort, ProtocolConfiguration_Path and ProtocolConfiguration_Port.
    * Modified cmdlet Update-BACCAgentRuntime: added parameters AllowedPort, ProtocolConfiguration_Path and ProtocolConfiguration_Port.
  * Amazon Clean Rooms Service
    * Modified cmdlet New-CRSMembership: added parameter DefaultJobResultConfiguration_OutputConfiguration_S3_ResultFormat.
    * Modified cmdlet Update-CRSMembership: added parameter DefaultJobResultConfiguration_OutputConfiguration_S3_ResultFormat.
  * Amazon EC2 Image Builder
    * Modified cmdlet New-EC2IBImage: added parameters ImageScanningConfiguration_ImageScanningType, ImageScanningConfiguration_ScanResultCondition_FixAvailable and ImageScanningConfiguration_ScanResultCondition_MaximumSeverityLabel.
    * Modified cmdlet New-EC2IBImagePipeline: added parameters ImageScanningConfiguration_ImageScanningType, ImageScanningConfiguration_ScanResultCondition_FixAvailable and ImageScanningConfiguration_ScanResultCondition_MaximumSeverityLabel.
    * Modified cmdlet Update-EC2IBImagePipeline: added parameters ImageScanningConfiguration_ImageScanningType, ImageScanningConfiguration_ScanResultCondition_FixAvailable and ImageScanningConfiguration_ScanResultCondition_MaximumSeverityLabel.
  * Amazon Elastic MapReduce
    * Modified cmdlet Write-EMRBlockPublicAccessConfiguration: added parameters BlockPublicAccessConfiguration_Classification, BlockPublicAccessConfiguration_Configuration and BlockPublicAccessConfiguration_Property.
  * Amazon Lightsail
    * Modified cmdlet Get-LSInstance: added parameter IncludeHealthStatus.
    * Modified cmdlet Get-LSInstanceList: added parameter IncludeHealthStatus.
  * Amazon WAF V2
    * Modified cmdlet New-WAF2WebACL: added parameter AssociationConfig_ChallengeJavascriptSdkInjection.
    * Modified cmdlet Update-WAF2WebACL: added parameter AssociationConfig_ChallengeJavascriptSdkInjection.

### 5.0.325 (2026-10-28 19:02Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.360.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Participant Service
    * Modified cmdlet Get-CONNPAttachment: added parameter UrlContentDisposition.
  * Amazon Connect Service
    * Modified cmdlet New-CONNTaskTemplate: added parameter ContactHooks_WrapUpFlowId.
    * Modified cmdlet Update-CONNTaskTemplate: added parameter ContactHooks_WrapUpFlowId.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Get-EC2CapacityManagerSupportabilityScore leveraging the GetCapacityManagerSupportabilityScores service API.
    * Modified cmdlet New-EC2CapacityReservationFleet: added parameters AvailabilityZone, AvailabilityZoneId, InstanceRequirements_AcceleratorCount_Max, InstanceRequirements_AcceleratorCount_Min, InstanceRequirements_AcceleratorManufacturer, InstanceRequirements_AcceleratorName, InstanceRequirements_AcceleratorTotalMemoryMiB_Max, InstanceRequirements_AcceleratorTotalMemoryMiB_Min, InstanceRequirements_AcceleratorType, InstanceRequirements_AllowedInstanceType, InstanceRequirements_BareMetal, InstanceRequirements_BaselineEbsBandwidthMbps_Max, InstanceRequirements_BaselineEbsBandwidthMbps_Min, InstanceRequirements_BaselinePerformanceFactors_Cpu_Reference, InstanceRequirements_BurstablePerformance, InstanceRequirements_CpuManufacturer, InstanceRequirements_ExcludedInstanceType, InstanceRequirements_InstanceGeneration, InstanceRequirements_LocalStorage, InstanceRequirements_LocalStorageType, InstanceRequirements_MaxSpotPriceAsPercentageOfOptimalOnDemandPrice, InstanceRequirements_MemoryGiBPerVCpu_Max, InstanceRequirements_MemoryGiBPerVCpu_Min, InstanceRequirements_MemoryMiB_Max, InstanceRequirements_MemoryMiB_Min, InstanceRequirements_NetworkBandwidthGbps_Max, InstanceRequirements_NetworkBandwidthGbps_Min, InstanceRequirements_NetworkInterfaceCount_Max, InstanceRequirements_NetworkInterfaceCount_Min, InstanceRequirements_OnDemandMaxPricePercentageOverLowestPrice, InstanceRequirements_RequireEncryptionInTransit, InstanceRequirements_RequireHibernateSupport, InstanceRequirements_SpotMaxPricePercentageOverLowestPrice, InstanceRequirements_TotalLocalStorageGB_Max, InstanceRequirements_TotalLocalStorageGB_Min, InstanceRequirements_VCpuCount_Max and InstanceRequirements_VCpuCount_Min.
  * Amazon Interactive Video Service
    * Modified cmdlet Add-IVSAdBreak: added parameters AdBreakId and TargetStartAt.
  * Amazon Managed Streaming for Kafka Connect
    * Modified cmdlet Update-MSKCConnector: added parameters Plugin, UseDefaultWorkerConfiguration, WorkerConfiguration_Revision and WorkerConfiguration_WorkerConfigurationArn.
  * Amazon NeptuneData
    * Added cmdlet Get-NEPTIndexRebuildList leveraging the ListIndexRebuilds service API.
    * Added cmdlet Get-NEPTIndexRebuildStatus leveraging the GetIndexRebuildStatus service API.
    * Added cmdlet Get-NEPTStorageInfo leveraging the GetStorageInfo service API.
    * Added cmdlet Start-NEPTIndexRebuild leveraging the StartIndexRebuild service API.
    * Added cmdlet Stop-NEPTIndexRebuild leveraging the CancelIndexRebuild service API.
  * Amazon OpenSearch Service
    * Added cmdlet Add-OSReplicationPeer leveraging the AddReplicationPeer service API.
    * Added cmdlet Compare-OSDomainConfiguration leveraging the CompareDomainConfiguration service API.
    * Added cmdlet Get-OSDomainReplication leveraging the DescribeDomainReplication service API.
    * Added cmdlet Remove-OSReplicationPeer leveraging the RemoveReplicationPeer service API.
    * Added cmdlet Start-OSReplicationFailover leveraging the FailoverReplication service API.
    * Added cmdlet Start-OSReplicationSwitchover leveraging the SwitchoverReplication service API.
  * Amazon Security Agent
    * Modified cmdlet New-SECAGCodeReview: added parameter Assets_ClientCertificate.
    * Modified cmdlet New-SECAGPentest: added parameter Assets_ClientCertificate.
    * Modified cmdlet New-SECAGThreatModel: added parameter Assets_ClientCertificate.
    * Modified cmdlet Update-SECAGCodeReview: added parameter Assets_ClientCertificate.
    * Modified cmdlet Update-SECAGPentest: added parameter Assets_ClientCertificate.
    * Modified cmdlet Update-SECAGThreatModel: added parameter Assets_ClientCertificate.

### 5.0.324 (2026-10-27 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.359.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Reset-BACCTokenVaultKeyMaterial leveraging the ResetTokenVaultKeyMaterial service API.
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameter Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_OnBehalfOfAuthenticationConfig_ClientAuthenticationMethod.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameter Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_OnBehalfOfAuthenticationConfig_ClientAuthenticationMethod.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Get-EC2ImageFinding leveraging the GetImageFindings service API.
  * Amazon Inspector2
    * Added cmdlet Get-INS2OnDemandScanList leveraging the ListOnDemandScans service API.
    * Added cmdlet Get-INS2OnDemandScanStatus leveraging the GetOnDemandScanStatus service API.
    * Added cmdlet Start-INS2OnDemandScan leveraging the StartOnDemandScan service API.
    * Modified cmdlet Get-INS2CoverageList: added parameter FilterCriteria_MachineImageTag.
    * Modified cmdlet Get-INS2CoverageStatisticList: added parameter FilterCriteria_MachineImageTag.
    * Modified cmdlet Get-INS2FindingAggregationList: added parameter AggregationRequest_AmiAggregation_ScanSource.
    * Modified cmdlet Get-INS2FindingList: added parameters FilterCriteria_MachineImageId, FilterCriteria_MachineImageName, FilterCriteria_MachineImageOwnerAccountId and FilterCriteria_MachineImagePlatform.
    * Modified cmdlet New-INS2Filter: added parameters FilterCriteria_MachineImageId, FilterCriteria_MachineImageName, FilterCriteria_MachineImageOwnerAccountId and FilterCriteria_MachineImagePlatform.
    * Modified cmdlet New-INS2FindingsReport: added parameters FilterCriteria_MachineImageId, FilterCriteria_MachineImageName, FilterCriteria_MachineImageOwnerAccountId, FilterCriteria_MachineImagePlatform and S3Destination_ExpectedBucketOwner.
    * Modified cmdlet New-INS2SbomExport: added parameter S3Destination_ExpectedBucketOwner.
    * Modified cmdlet Update-INS2Configuration: added parameters AmiConfiguration_CreatedWithin, AmiConfiguration_LastLaunchedWithin, AmiConfiguration_ScanModeConfiguration_ExcludeBackupDlmAmi, AmiConfiguration_ScanModeConfiguration_ExcludeCopiedAmi, AmiConfiguration_ScanModeConfiguration_ScanMode, AmiConfiguration_ScanModeConfiguration_Tag and UpdateConfigurationInheritance_AmiConfiguration.
    * Modified cmdlet Update-INS2Filter: added parameters FilterCriteria_MachineImageId, FilterCriteria_MachineImageName, FilterCriteria_MachineImageOwnerAccountId and FilterCriteria_MachineImagePlatform.
    * Modified cmdlet Update-INS2OrganizationConfiguration: added parameter AutoEnable_Ami.
  * Amazon License Manager
    * Modified cmdlet New-LICMGrant: added parameters GrantType, Options_ActivationOverrideBehavior and Options_DesiredStatus.
    * Modified cmdlet New-LICMGrantVersion: added parameter Options_DesiredStatus.
  * Amazon Lightsail
    * Modified cmdlet Start-LSInstance: added parameter AttributeUpdates_BundleId.

### 5.0.323 (2026-10-26 19:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.358.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Billing
    * Added cmdlet Add-AWSBContract leveraging the AssociateContract service API.
    * Added cmdlet Get-AWSBContractInformation leveraging the GetContractInformation service API.
    * Added cmdlet Get-AWSBContractList leveraging the ListContracts service API.
    * Added cmdlet Get-AWSBContractualInvestmentAttestationList leveraging the ListContractualInvestmentAttestations service API.
    * Added cmdlet Get-AWSBContractualInvestmentList leveraging the ListContractualInvestments service API.
    * Added cmdlet Get-AWSBContractualInvestmentSummaryList leveraging the ListContractualInvestmentSummaries service API.
    * Added cmdlet New-AWSBContractualInvestmentAttestation leveraging the CreateContractualInvestmentAttestation service API.
    * Added cmdlet Remove-AWSBContract leveraging the DisassociateContract service API.
    * Added cmdlet Stop-AWSBContractualInvestmentAttestation leveraging the CancelContractualInvestmentAttestation service API.
  * Amazon Connect Service
    * Added cmdlet Update-CONNOutboundEmailContactMessage leveraging the UpdateOutboundEmailContactMessage service API.
    * Modified cmdlet Update-CONNContact: added parameter AdditionalRecipients_CcEmailAddress.
  * Amazon EC2 Container Registry
    * Added cmdlet Get-ECRReplicationBackfillList leveraging the ListReplicationBackfills service API.
    * Added cmdlet Get-ECRReplicationBackfillResultDetail leveraging the DescribeReplicationBackfillResults service API.
    * Added cmdlet Start-ECRReplicationBackfill leveraging the StartReplicationBackfill service API.
    * Added cmdlet Stop-ECRReplicationBackfill leveraging the StopReplicationBackfill service API.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSCluster: added parameter KubernetesNetworkConfig_ElasticLoadBalancing_GatewayApi_Crds_Managed.
    * Modified cmdlet Update-EKSClusterConfig: added parameter KubernetesNetworkConfig_ElasticLoadBalancing_GatewayApi_Crds_Managed.
  * Amazon Elemental MediaConnect
    * Added cmdlet Connect-EMCNEndpoint leveraging the ConnectEndpoints service API.
    * Added cmdlet Disconnect-EMCNEndpoint leveraging the DisconnectEndpoints service API.
    * Added cmdlet Get-EMCNDestinationEndpoint leveraging the GetDestinationEndpoint service API.
    * Added cmdlet Get-EMCNDestinationEndpointBatch leveraging the BatchGetDestinationEndpoint service API.
    * Added cmdlet Get-EMCNDestinationEndpointList leveraging the ListDestinationEndpoints service API.
    * Added cmdlet Get-EMCNSourceEndpoint leveraging the GetSourceEndpoint service API.
    * Added cmdlet Get-EMCNSourceEndpointBatch leveraging the BatchGetSourceEndpoint service API.
    * Added cmdlet Get-EMCNSourceEndpointList leveraging the ListSourceEndpoints service API.
    * Added cmdlet Register-EMCNDestinationEndpoint leveraging the RegisterDestinationEndpoint service API.
    * Added cmdlet Register-EMCNSourceEndpoint leveraging the RegisterSourceEndpoint service API.
    * Added cmdlet Unregister-EMCNDestinationEndpoint leveraging the DeregisterDestinationEndpoint service API.
    * Added cmdlet Unregister-EMCNSourceEndpoint leveraging the DeregisterSourceEndpoint service API.
    * Added cmdlet Update-EMCNDestinationEndpoint leveraging the UpdateDestinationEndpoint service API.
    * Added cmdlet Update-EMCNSourceEndpoint leveraging the UpdateSourceEndpoint service API.
    * Modified cmdlet New-EMCNRouterInput: added parameters Configuration_DestinationEndpoint_EndpointLifecycleManagement, Configuration_DestinationEndpoint_SourceTransitDecryption_Automatic, Configuration_DestinationEndpoint_SourceTransitDecryption_SecretsManager_EncryptionSecret_SecretArn, Configuration_DestinationEndpoint_SourceTransitDecryption_SecretsManager_EncryptionSecretType and Configuration_DestinationEndpoint_SourceTransitDecryptionType.
    * Modified cmdlet New-EMCNRouterOutput: added parameters Configuration_SourceEndpoint_DestinationTransitEncryption_Automatic, Configuration_SourceEndpoint_DestinationTransitEncryption_SecretsManager_EncryptionSecret_SecretArn, Configuration_SourceEndpoint_DestinationTransitEncryption_SecretsManager_EncryptionSecretType, Configuration_SourceEndpoint_DestinationTransitEncryptionType and Configuration_SourceEndpoint_EndpointLifecycleManagement.
    * Modified cmdlet Update-EMCNRouterInput: added parameters Configuration_DestinationEndpoint_EndpointLifecycleManagement, Configuration_DestinationEndpoint_SourceTransitDecryption_Automatic, Configuration_DestinationEndpoint_SourceTransitDecryption_SecretsManager_EncryptionSecret_SecretArn, Configuration_DestinationEndpoint_SourceTransitDecryption_SecretsManager_EncryptionSecretType and Configuration_DestinationEndpoint_SourceTransitDecryptionType.
    * Modified cmdlet Update-EMCNRouterOutput: added parameters Configuration_SourceEndpoint_DestinationTransitEncryption_Automatic, Configuration_SourceEndpoint_DestinationTransitEncryption_SecretsManager_EncryptionSecret_SecretArn, Configuration_SourceEndpoint_DestinationTransitEncryption_SecretsManager_EncryptionSecretType, Configuration_SourceEndpoint_DestinationTransitEncryptionType and Configuration_SourceEndpoint_EndpointLifecycleManagement.
  * Amazon Interactive Video Service
    * Added cmdlet Get-IVSFailoverSlateConfiguration leveraging the GetFailoverSlateConfiguration service API.
    * Added cmdlet Get-IVSFailoverSlateConfigurationList leveraging the ListFailoverSlateConfigurations service API.
    * Added cmdlet New-IVSFailoverSlateConfiguration leveraging the CreateFailoverSlateConfiguration service API.
    * Added cmdlet Remove-IVSFailoverSlateConfiguration leveraging the DeleteFailoverSlateConfiguration service API.
    * Added cmdlet Update-IVSFailoverSlateConfiguration leveraging the UpdateFailoverSlateConfiguration service API.
    * Modified cmdlet Get-IVSChannelList: added parameter FilterByFailoverSlateConfigurationArn.
    * Modified cmdlet New-IVSChannel: added parameter FailoverSlateConfigurationArn.
    * Modified cmdlet Update-IVSChannel: added parameter FailoverSlateConfigurationArn.
  * Amazon Key Management Service
    * Added cmdlet Invoke-KMSDecapsulate leveraging the Decapsulate service API.
    * Added cmdlet Invoke-KMSEncapsulate leveraging the Encapsulate service API.
  * Amazon Lightsail
    * Modified cmdlet New-LSDistribution: added parameters EnableWaf and WafRule.
    * Modified cmdlet Update-LSDistribution: added parameters EnableWaf and WafRule.
  * Amazon Marketplace Catalog Service
    * Modified cmdlet Get-MCATEntityList: added parameters EntityTypeFilters_SubsidiaryAuthorizationFilters_CreatedDate_DateRange_AfterValue, EntityTypeFilters_SubsidiaryAuthorizationFilters_CreatedDate_DateRange_BeforeValue, EntityTypeFilters_SubsidiaryAuthorizationFilters_EntityId_ValueList, EntityTypeFilters_SubsidiaryAuthorizationFilters_LastModifiedDate_DateRange_AfterValue, EntityTypeFilters_SubsidiaryAuthorizationFilters_LastModifiedDate_DateRange_BeforeValue, EntityTypeFilters_SubsidiaryAuthorizationFilters_Name_ValueList, EntityTypeFilters_SubsidiaryAuthorizationFilters_Name_WildCardValue, EntityTypeFilters_SubsidiaryAuthorizationFilters_ResourceId_ValueList, EntityTypeFilters_SubsidiaryAuthorizationFilters_ResourceName_ValueList, EntityTypeFilters_SubsidiaryAuthorizationFilters_ResourceName_WildCardValue, EntityTypeFilters_SubsidiaryAuthorizationFilters_Status_ValueList, EntityTypeFilters_SubsidiaryAuthorizationFilters_SubsidiaryAccountId_ValueList, EntityTypeSort_SubsidiaryAuthorizationSort_SortBy and EntityTypeSort_SubsidiaryAuthorizationSort_SortOrder.
  * Amazon Oracle Database@Amazon Web Services
    * Added cmdlet Update-ODBExascaleCloudExadataInfrastructure leveraging the UpdateExascaleCloudExadataInfrastructure service API.
    * Modified cmdlet Get-ODBExascaleDbStorageVaultList: added parameters CloudExadataInfrastructureId and VaultType.
    * Modified cmdlet New-ODBCloudVmCluster: added parameters ExascaleDbStorageVaultId, FileSystemConfigurationDetail, VmBackupStorageType and VmFileSystemStorageType.
    * Modified cmdlet New-ODBExascaleDbStorageVault: added parameter CloudExadataInfrastructureId.
  * Amazon Sign-In Data Plane
    * Added cmdlet New-AMSPOAuth2TokenWithTokenExchange leveraging the CreateOAuth2TokenWithTokenExchange service API.
  * Amazon Single Sign-On Admin
    * Modified cmdlet Get-SSOADMNInstanceList: added parameter RegionScope.
  * Amazon Tax Settings
    * Modified cmdlet Write-TSATaxRegistration: added parameters TaxRegistrationEntry_AdditionalTaxInformation_GermanyAdditionalInfo_EconomicIdentificationNumber, TaxRegistrationEntry_AdditionalTaxInformation_GermanyAdditionalInfo_Steuernummer, TaxRegistrationEntry_AdditionalTaxInformation_MexicoAdditionalInfo_CfdiUsageCode, TaxRegistrationEntry_AdditionalTaxInformation_MexicoAdditionalInfo_TaxRegime and TaxRegistrationEntry_AdditionalTaxInformation_MexicoAdditionalInfo_TaxRegimeFullName.
    * Modified cmdlet Write-TSATaxRegistrationBatch: added parameters TaxRegistrationEntry_AdditionalTaxInformation_GermanyAdditionalInfo_EconomicIdentificationNumber, TaxRegistrationEntry_AdditionalTaxInformation_GermanyAdditionalInfo_Steuernummer, TaxRegistrationEntry_AdditionalTaxInformation_MexicoAdditionalInfo_CfdiUsageCode, TaxRegistrationEntry_AdditionalTaxInformation_MexicoAdditionalInfo_TaxRegime and TaxRegistrationEntry_AdditionalTaxInformation_MexicoAdditionalInfo_TaxRegimeFullName.

### 5.0.322 (2026-10-22 19:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.357.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCEvaluator: added parameter EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional.
    * Modified cmdlet Update-BACCEvaluator: added parameter EvaluatorConfig_LlmAsAJudge_RatingScale_MultiDimensional.
  * Amazon Connect Service
    * Added cmdlet Get-CONNReplicationFindingList leveraging the ListReplicationFindings service API.
  * Amazon Continuum. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CONT and can be listed using the command 'Get-AWSCmdletName -Service CONT'.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2TransitGatewayAttachmentNatConfiguration leveraging the ModifyTransitGatewayAttachmentNatConfiguration service API.
    * Added cmdlet Get-EC2TransitGatewayAttachmentNatConfiguration leveraging the GetTransitGatewayAttachmentNatConfiguration service API.
  * Amazon Elemental Inference
    * Added cmdlet Get-EMIScheduleActionList leveraging the ListScheduleActions service API.
    * Added cmdlet New-EMIScheduleAction leveraging the CreateScheduleAction service API.
    * Added cmdlet Remove-EMIScheduleAction leveraging the DeleteScheduleAction service API.
  * Amazon Interactive Video Service RealTime
    * Added cmdlet Revoke-IVSRTConnectionToken leveraging the RevokeConnectionToken service API.
  * Amazon Managed Streaming for Kafka Connect
    * Added cmdlet Resume-MSKCConnector leveraging the ResumeConnector service API.
    * Added cmdlet Suspend-MSKCConnector leveraging the PauseConnector service API.
    * Modified cmdlet Update-MSKCConnector: added parameter SkipHealthValidation.
  * Amazon Network Manager
    * Added cmdlet Get-NMGRAttachmentNatConfigurationList leveraging the ListAttachmentNatConfigurations service API.
    * Added cmdlet Update-NMGRAttachmentNatConfiguration leveraging the UpdateAttachmentNatConfiguration service API.
    * Modified cmdlet Get-NMGRCoreNetworkRoutingInformationList: added parameters ExactPrefixMatch, LongestPrefixMatch, SubnetOfMatch and SupernetOfMatch.
    * Modified cmdlet Get-NMGRNetworkRoute: added parameters MaxResult, NextToken and NoAutoIteration.
    * Modified cmdlet New-NMGRConnectAttachment: added parameters NatGatewayRule and NatGatewaySupport.
    * Modified cmdlet New-NMGRDirectConnectGatewayAttachment: added parameters NatGatewayRule, NatGatewaySupport and NatSystemRouteSupport.
    * Modified cmdlet New-NMGRSiteToSiteVpnAttachment: added parameters NatGatewayRule, NatGatewaySupport and NatSystemRouteSupport.
    * Modified cmdlet New-NMGRVpcAttachment: added parameters NatGatewayRule and NatGatewaySupport.
  * Amazon OpenSearch Serverless
    * Added cmdlet Get-OSSIngestionJob leveraging the GetIngestionJob service API.
    * Added cmdlet Get-OSSIngestionJobList leveraging the ListIngestionJobs service API.
    * Added cmdlet Get-OSSIngestionStream leveraging the GetIngestionStream service API.
    * Added cmdlet Get-OSSIngestionStreamList leveraging the ListIngestionStreams service API.
    * Added cmdlet New-OSSIngestionJob leveraging the CreateIngestionJob service API.
    * Added cmdlet New-OSSIngestionStream leveraging the CreateIngestionStream service API.
    * Added cmdlet Remove-OSSIngestionStream leveraging the DeleteIngestionStream service API.
    * Added cmdlet Stop-OSSIngestionJob leveraging the CancelIngestionJob service API.
    * Modified cmdlet Update-OSSCollection: added parameters EncryptionConfig_AWSOwnedKey and EncryptionConfig_KmsKeyArn.

### 5.0.321 (2026-10-21 19:06Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.356.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * 
    * Added cmdlet Get-AWSSigV4PreSignedURL.
    * Added cmdlet Get-AWSSigV4Signature.
    * Added cmdlet Get-AWSSigV4SignedRequest.
  * Amazon Auto Scaling
    * Added cmdlet Get-ASAccountSettingDetail leveraging the DescribeAccountSettings service API.
    * Added cmdlet Write-ASAccountSetting leveraging the PutAccountSetting service API.
  * Amazon DataZone
    * Added cmdlet Get-DZDesignation leveraging the GetDesignation service API.
    * Added cmdlet Get-DZDesignationList leveraging the ListDesignations service API.
    * Added cmdlet New-DZDesignation leveraging the CreateDesignation service API.
    * Added cmdlet Remove-DZDesignation leveraging the DeleteDesignation service API.
    * Added cmdlet Update-DZDesignation leveraging the UpdateDesignation service API.
    * Modified cmdlet Add-DZPolicyGrant: added parameter Principal_Project_UserCreatedDesignationId.
    * Modified cmdlet New-DZProjectMembership: added parameter UserCreatedDesignationId.
    * Modified cmdlet Remove-DZPolicyGrant: added parameter Principal_Project_UserCreatedDesignationId.
  * Amazon DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Msteams_TeamId, Configuration_Msteams_TeamName, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName, Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId and Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Msteams_TeamId, Configuration_Msteams_TeamName, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName, Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId and Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName.
  * AHL
    * [Breaking Change] Removed cmdlet Update-AHLProfileWithAgent.
  * Amazon Network Firewall
    * Modified cmdlet Get-NWFWFlowOperation: added parameter AvailabilityZoneId.
    * Modified cmdlet Get-NWFWFlowOperationList: added parameter AvailabilityZoneId.
    * Modified cmdlet Get-NWFWFlowOperationResultList: added parameter AvailabilityZoneId.
    * Modified cmdlet New-NWFWFirewallPolicy: added parameters FirewallPolicy_Route53ResolvedIPValidation_Action, FirewallPolicy_Route53ResolvedIPValidation_BypassDestinationValidationIPRange, FirewallPolicy_Route53ResolvedIPValidation_DNSExpiryExceptionPolicy, FirewallPolicy_Route53ResolvedIPValidation_DNSFirewallRuleGroupId and FirewallPolicy_Route53ResolvedIPValidation_SourceIPRange.
    * Modified cmdlet Start-NWFWFlowCapture: added parameter AvailabilityZoneId.
    * Modified cmdlet Start-NWFWFlowFlush: added parameter AvailabilityZoneId.
    * Modified cmdlet Update-NWFWFirewallPolicy: added parameters FirewallPolicy_Route53ResolvedIPValidation_Action, FirewallPolicy_Route53ResolvedIPValidation_BypassDestinationValidationIPRange, FirewallPolicy_Route53ResolvedIPValidation_DNSExpiryExceptionPolicy, FirewallPolicy_Route53ResolvedIPValidation_DNSFirewallRuleGroupId and FirewallPolicy_Route53ResolvedIPValidation_SourceIPRange.
  * Amazon QuickSight
    * Modified cmdlet New-QSDataSource: added parameters Credentials_OneDriveClientCredentials_CertThumbprint, Credentials_OneDriveClientCredentials_KmsKeyArn, Credentials_ServiceAccountCredentials_AdminAccountEmail, Credentials_ServiceAccountCredentials_ClientEmail, Credentials_ServiceAccountCredentials_ServiceAccountPrivateKey, Credentials_SharePointClientCredentials_CertThumbprint and Credentials_SharePointClientCredentials_KmsKeyArn.
    * Modified cmdlet Update-QSDataSource: added parameters Credentials_OneDriveClientCredentials_CertThumbprint, Credentials_OneDriveClientCredentials_KmsKeyArn, Credentials_ServiceAccountCredentials_AdminAccountEmail, Credentials_ServiceAccountCredentials_ClientEmail, Credentials_ServiceAccountCredentials_ServiceAccountPrivateKey, Credentials_SharePointClientCredentials_CertThumbprint and Credentials_SharePointClientCredentials_KmsKeyArn.
  * Added Get-AWSSigV4Signature, Get-AWSSigV4SignedRequest and Get-AWSSigV4PreSignedURL cmdlets to sign arbitrary HTTP requests with AWS Signature Version 4, for example to call Amazon API Gateway APIs with IAM authorization using Invoke-RestMethod.

### 5.0.320 (2026-10-20 19:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.355.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock
    * Modified cmdlet New-BDRGuardrail: added parameter ContextualGroundingPolicyConfig_TierConfig_TierName.
    * Modified cmdlet Update-BDRGuardrail: added parameter ContextualGroundingPolicyConfig_TierConfig_TierName.
  * Amazon Clean Rooms Service
    * Modified cmdlet New-CRSConfiguredTable: added parameters TableReference_Databricks_ConnectionType_DeltaSharing_DeltaShareEndpoint, TableReference_Databricks_ConnectionType_DeltaSharing_ShareName, TableReference_Databricks_SchemaName, TableReference_Databricks_TableName and TableReference_Databricks_WorkspaceUrl.
    * Modified cmdlet Update-CRSConfiguredTable: added parameters TableReference_Databricks_ConnectionType_DeltaSharing_DeltaShareEndpoint, TableReference_Databricks_ConnectionType_DeltaSharing_ShareName, TableReference_Databricks_SchemaName, TableReference_Databricks_TableName and TableReference_Databricks_WorkspaceUrl.
  * Amazon CloudWatch
    * Modified cmdlet Write-CWAnomalyDetector: added parameters Configuration_AdaptationSpeed and Configuration_OutlierFilteringStrength.
  * Amazon DynamoDB
    * Modified cmdlet Update-DDBTable: added parameter DisassociationProtectionEnabled.
  * Amazon EC2 Container Service
    * Added cmdlet Add-ECSGatewayWithCluster leveraging the AssociateGatewayWithCluster service API.
    * Added cmdlet Get-ECSGatewayClusterAssociationList leveraging the ListGatewayClusterAssociations service API.
    * Added cmdlet Get-ECSGatewayDetail leveraging the DescribeGateway service API.
    * Added cmdlet Get-ECSGatewayList leveraging the ListGateways service API.
    * Added cmdlet Get-ECSGatewayResourceDetail leveraging the DescribeGatewayResources service API.
    * Added cmdlet Get-ECSGatewayRouteDetail leveraging the DescribeGatewayRoute service API.
    * Added cmdlet Get-ECSGatewayRouteList leveraging the ListGatewayRoutes service API.
    * Added cmdlet New-ECSGateway leveraging the CreateGateway service API.
    * Added cmdlet Remove-ECSGateway leveraging the DeleteGateway service API.
    * Added cmdlet Remove-ECSGatewayFromCluster leveraging the DisassociateGatewayFromCluster service API.
    * Added cmdlet Update-ECSGateway leveraging the UpdateGateway service API.
    * Modified cmdlet New-ECSService: added parameter GatewayConnector.
    * Modified cmdlet Update-ECSService: added parameter GatewayConnector.
  * Amazon ElastiCache
    * Added cmdlet Initialize-ECMigration leveraging the PrepareMigration service API.
    * Added cmdlet Stop-ECMigration leveraging the StopMigration service API.
    * Modified cmdlet Complete-ECMigration: added parameter ServerlessCacheName.
    * Modified cmdlet Start-ECMigration: added parameters AutoCutover, ClearTargetCacheData and ServerlessCacheName.
  * Amazon Marketplace Catalog Service
    * Modified cmdlet Get-MCATEntityList: added parameters EntityTypeFilters_ExpressPrivateOfferConfigurationFilters_EntityId_ValueList, EntityTypeFilters_ExpressPrivateOfferConfigurationFilters_ProductId_ValueList, EntityTypeFilters_ExpressPrivateOfferConfigurationFilters_State_ValueList, EntityTypeSort_ExpressPrivateOfferConfigurationSort_SortBy and EntityTypeSort_ExpressPrivateOfferConfigurationSort_SortOrder.
  * Amazon Relational Database Service
    * Added cmdlet Edit-RDSDBCapacityReservation leveraging the ModifyDBCapacityReservation service API.
    * Added cmdlet Get-RDSDBCapacityReservationDetail leveraging the DescribeDBCapacityReservations service API.
    * Added cmdlet New-RDSDBCapacityReservation leveraging the CreateDBCapacityReservation service API.
    * Added cmdlet Stop-RDSDBCapacityReservation leveraging the CancelDBCapacityReservation service API.
    * Modified cmdlet Edit-RDSDBInstance: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet New-RDSDBInstance: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet New-RDSDBInstanceReadReplica: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet Restore-RDSDBInstanceFromDBSnapshot: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet Restore-RDSDBInstanceFromS3: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet Restore-RDSDBInstanceToPointInTime: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet Start-RDSDBInstance: added parameter DBCapacityReservationIdentifier.
    * Modified cmdlet Stop-RDSDBInstance: added parameter DetachFromDBCapacityReservation.

### 5.0.319 (2026-10-19 19:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.354.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * [Breaking Change] Removed support for Amazon FinSpace Public API
  * [Breaking Change] Removed support for Amazon FinSpace User Environment Management Service
  * [Breaking Change] Removed support for Amazon Telco Network Builder
  * Amazon Agents for Amazon Bedrock
    * Added cmdlet Get-AABRetrievalInstruction leveraging the GetRetrievalInstruction service API.
    * Added cmdlet Get-AABRetrievalInstructionList leveraging the ListRetrievalInstructions service API.
    * Added cmdlet Get-AABRetrievalInstructionVersionList leveraging the ListRetrievalInstructionVersions service API.
    * Added cmdlet New-AABRetrievalInstruction leveraging the CreateRetrievalInstruction service API.
    * Added cmdlet New-AABRetrievalInstructionVersion leveraging the CreateRetrievalInstructionVersion service API.
    * Added cmdlet Remove-AABRetrievalInstruction leveraging the DeleteRetrievalInstruction service API.
    * Added cmdlet Update-AABRetrievalInstruction leveraging the UpdateRetrievalInstruction service API.
  * Amazon Bedrock Agent Runtime
    * Modified cmdlet Invoke-BARAgenticRetrieveStream: added parameters RetrievalInstructionConfiguration_RetrievalInstructionId and RetrievalInstructionConfiguration_Version.
  * Amazon CloudWatch
    * Modified cmdlet Write-CWCompositeAlarm: added parameters ActionConfiguration_AlarmTagsPropagation_Enabled, ActionConfiguration_AlarmTagsPropagation_ExcludedTagKey and ActionConfiguration_AlarmTagsPropagation_IncludedTagKey.
    * Modified cmdlet Write-CWLogAlarm: added parameters ActionConfiguration_AlarmTagsPropagation_Enabled, ActionConfiguration_AlarmTagsPropagation_ExcludedTagKey and ActionConfiguration_AlarmTagsPropagation_IncludedTagKey.
    * Modified cmdlet Write-CWMetricAlarm: added parameters ActionConfiguration_AlarmTagsPropagation_Enabled, ActionConfiguration_AlarmTagsPropagation_ExcludedTagKey and ActionConfiguration_AlarmTagsPropagation_IncludedTagKey.
  * Amazon CloudWatch Logs
    * Modified cmdlet Find-CWLDelivery: added parameter DeliverySourceName.
    * Modified cmdlet Find-CWLDeliveryDestination: added parameter Name.
    * Modified cmdlet Find-CWLDeliverySource: added parameter ResourceArn.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Destination_DestinationLogsConfiguration_LogGroupDeletionProtection.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Destination_DestinationLogsConfiguration_LogGroupDeletionProtection.
  * Amazon CodeDeploy
    * Modified cmdlet New-CDDeployment: added parameter Ec2DeploymentOptions_AutoScalingGroupProcessesToSuspend.
    * Modified cmdlet New-CDDeploymentGroup: added parameter Ec2DeploymentOptions_AutoScalingGroupProcessesToSuspend.
    * Modified cmdlet Update-CDDeploymentGroup: added parameter Ec2DeploymentOptions_AutoScalingGroupProcessesToSuspend.
  * Amazon Connect Service
    * Modified cmdlet Get-CONNAttachedFile: added parameter UrlContentDisposition.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSService: added parameter ServiceConnectConfiguration_ContainerConfiguration.
    * Modified cmdlet Update-ECSService: added parameter ServiceConnectConfiguration_ContainerConfiguration.
  * Amazon GuardDuty
    * Modified cmdlet New-GDPublishingDestination: added parameter DestinationProperties_ExpectedBucketOwner.
    * Modified cmdlet Update-GDPublishingDestination: added parameter DestinationProperties_ExpectedBucketOwner.
  * Amazon Timestream InfluxDB
    * Modified cmdlet New-TIDBDbParameterGroup: added parameters Parameters_InfluxDBv3Enterprise_SnapshotDuration_DurationType, Parameters_InfluxDBv3Enterprise_SnapshotDuration_Value, Parameters_InfluxDBv3Enterprise_SnapshotSize_Absolute, Parameters_InfluxDBv3Enterprise_SnapshotSize_Percent, Parameters_InfluxDBv3Enterprise_UpgradePachaTree and Parameters_InfluxDBv3Enterprise_WalBufferSize.
  * Amazon WorkSpaces
    * Modified cmdlet Import-WKSCustomWorkspaceImage: added parameter ImageValidationMode.
  * Amazon Workspaces Instances
    * Added cmdlet Edit-WKSIVolume leveraging the ModifyVolume service API.
  * Amazon X-Ray
    * Modified cmdlet Update-XRTraceSegmentDestination: added parameter CloudWatchLogsConfiguration_SpansLogGroupKmsKeyId.

### 5.0.318 (2026-10-14 19:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.353.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudFront
    * Modified cmdlet New-CFVpcOrigin: added parameter VpcOriginEndpointConfig_IpAddressType.
    * Modified cmdlet Update-CFVpcOrigin: added parameter VpcOriginEndpointConfig_IpAddressType.
  * Amazon EC2 Image Builder
    * Modified cmdlet New-EC2IBInfrastructureConfiguration: added parameters ParentInstance_AutoScalingGroup_CapacityWaitTimeoutSecond, ParentInstance_AutoScalingGroup_Name and TerminateInstanceOnCompletion.
    * Modified cmdlet Update-EC2IBInfrastructureConfiguration: added parameters ParentInstance_AutoScalingGroup_CapacityWaitTimeoutSecond, ParentInstance_AutoScalingGroup_Name and TerminateInstanceOnCompletion.
  * Amazon Transfer for SFTP
    * Modified cmdlet Import-TFRHostKey: added parameters KmsKey and StorageType.
    * Modified cmdlet New-TFRServer: added parameter HostKeyStorageType.
    * Modified cmdlet Update-TFRHostKey: added parameters KmsKey and StorageType.

### 5.0.317 (2026-10-13 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.352.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppIntegrations Service
    * Modified cmdlet New-AISApplication: added parameter AuthConfig_AudienceOverride.
    * Modified cmdlet Update-AISApplication: added parameter AuthConfig_AudienceOverride.
  * Amazon AppStream
    * Modified cmdlet New-APSStack: added parameter StorageConnectorAuthentication.
    * Modified cmdlet Update-APSStack: added parameter StorageConnectorAuthentication.
  * Amazon Connect Service
    * Added cmdlet Get-CONNContactFlowAliasDetail leveraging the DescribeContactFlowAlias service API.
    * Added cmdlet Get-CONNContactFlowAliasList leveraging the ListContactFlowAliases service API.
    * Added cmdlet New-CONNContactFlowAlias leveraging the CreateContactFlowAlias service API.
    * Added cmdlet Remove-CONNContactFlowAlias leveraging the DeleteContactFlowAlias service API.
    * Added cmdlet Update-CONNContactFlowAlias leveraging the UpdateContactFlowAlias service API.
  * Amazon Glue
    * Modified cmdlet Edit-GLUEIntegration: added parameter IntegrationConfig_TargetNamespace.
    * Modified cmdlet New-GLUEIntegration: added parameter IntegrationConfig_TargetNamespace.
  * Amazon Lake Formation
    * Added cmdlet Dismount-LKFRLSPolicy leveraging the DetachRLSPolicy service API.
    * Added cmdlet Get-LKFRLSPolicy leveraging the GetRLSPolicy service API.
    * Added cmdlet Get-LKFRLSPolicyAttachmentList leveraging the ListRLSPolicyAttachments service API.
    * Added cmdlet Get-LKFRLSPolicyList leveraging the ListRLSPolicies service API.
    * Added cmdlet Mount-LKFRLSPolicy leveraging the AttachRLSPolicy service API.
    * Added cmdlet New-LKFRLSPolicy leveraging the CreateRLSPolicy service API.
    * Added cmdlet Remove-LKFRLSPolicy leveraging the DeleteRLSPolicy service API.
    * Added cmdlet Update-LKFRLSPolicy leveraging the UpdateRLSPolicy service API.
    * Modified cmdlet Add-LKFLFTagsToResource: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Get-LKFLakeFormationOptInList: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Get-LKFPermissionList: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Get-LKFResourceLFTag: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Grant-LKFPermission: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet New-LKFLakeFormationOptIn: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Remove-LKFLakeFormationOptIn: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Remove-LKFLFTagsFromResource: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
    * Modified cmdlet Revoke-LKFPermission: added parameters Resource_RLSPolicy_CatalogId and Resource_RLSPolicy_Name.
  * Amazon Resilience Hub V2
    * Modified cmdlet New-RH2Service: added parameter DevOpsAgentConfiguration_AgentSpaceArn.
    * Modified cmdlet Update-RH2Service: added parameter DevOpsAgentConfiguration_AgentSpaceArn.
  * Amazon Route 53 Domains
    * Added cmdlet Get-R53DDomainPrice leveraging the GetDomainPrices service API.
    * Modified cmdlet Get-R53DDomainSuggestion: added parameter OnlyStandardPrice.
    * Modified cmdlet Invoke-R53DDomainTransfer: added parameters Consent_Currency and Consent_MaxPrice.
    * Modified cmdlet Register-R53DDomain: added parameters Consent_Currency and Consent_MaxPrice.
    * Modified cmdlet Update-R53DDomainRenewal: added parameters Consent_Currency and Consent_MaxPrice.
  * Amazon Security Hub
    * Modified cmdlet New-SHUBAutomationRuleV2: added parameters Criteria_ResourceCriteria_CompositeFilter and Criteria_ResourceCriteria_CompositeOperator.
    * Modified cmdlet Update-SHUBAutomationRuleV2: added parameters Criteria_ResourceCriteria_CompositeFilter and Criteria_ResourceCriteria_CompositeOperator.

### 5.0.316 (2026-10-12 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.351.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet New-BACBatchMemoryRecord: added parameters RecordExpirySpecification_Action and RecordExpirySpecification_RecordExpiryDurationDay.
    * Modified cmdlet Update-BACBatchMemoryRecord: added parameters RecordExpirySpecification_Action and RecordExpirySpecification_RecordExpiryDurationDay.
  * Amazon CloudWatch Omni
    * Modified cmdlet Update-CWOMSpace: added parameter AgentCoreEvaluationRoleArn.
  * Amazon DevOps Agent Service
    * Modified cmdlet Get-DOPSAgentSpace: added parameter IncludedData.
    * Modified cmdlet Get-DOPSAgentSpaceList: added parameter IncludedData.
    * Modified cmdlet Register-DOPSService: added parameters ServiceDetails_Mcpserver_AuthorizationConfig_CustomHeaders_Header, ServiceDetails_Mcpservergrafana_AuthorizationConfig_CustomHeaders_Header and ServiceDetails_Mcpserversplunk_AuthorizationConfig_CustomHeaders_Header.
  * Amazon Elemental MediaConnect
    * Modified cmdlet Update-EMCNFlowOutput: added parameter NdiAudioReferenceLevel.
    * Modified cmdlet Update-EMCNFlowSource: added parameter NdiSourceSettings_AudioReferenceLevel.
  * Amazon Glue
    * Added cmdlet Get-GLUEDataQualityResultsV2List leveraging the ListDataQualityResultsV2 service API.
    * Added cmdlet Get-GLUEDataQualityResultV2 leveraging the GetDataQualityResultV2 service API.
    * Added cmdlet Get-GLUEDataQualityResultV2Batch leveraging the BatchGetDataQualityResultV2 service API.
    * Added cmdlet Publish-GLUEDataQualityResultV2 leveraging the PublishDataQualityResultV2 service API.
  * Amazon Lambda Core
    * Added cmdlet Get-LMCNetworkConnectorVersionList leveraging the ListNetworkConnectorVersions service API.
  * Amazon Lambda Web
    * Added cmdlet Add-LWEBResourceTag leveraging the TagResource service API.
    * Added cmdlet Get-LWEBResourcePolicy leveraging the GetResourcePolicy service API.
    * Added cmdlet Get-LWEBTag leveraging the ListTags service API.
    * Added cmdlet Get-LWEBWebFunction leveraging the GetWebFunction service API.
    * Added cmdlet Get-LWEBWebFunctionEndpoint leveraging the GetWebFunctionEndpoint service API.
    * Added cmdlet Get-LWEBWebFunctionEndpointList leveraging the ListWebFunctionEndpoints service API.
    * Added cmdlet Get-LWEBWebFunctionList leveraging the ListWebFunctions service API.
    * Added cmdlet Get-LWEBWebFunctionRevision leveraging the GetWebFunctionRevision service API.
    * Added cmdlet Get-LWEBWebFunctionRevisionList leveraging the ListWebFunctionRevisions service API.
    * Added cmdlet New-LWEBWebFunction leveraging the CreateWebFunction service API.
    * Added cmdlet New-LWEBWebFunctionEndpoint leveraging the CreateWebFunctionEndpoint service API.
    * Added cmdlet New-LWEBWebFunctionRevision leveraging the CreateWebFunctionRevision service API.
    * Added cmdlet Remove-LWEBResourcePolicy leveraging the DeleteResourcePolicy service API.
    * Added cmdlet Remove-LWEBResourceTag leveraging the UntagResource service API.
    * Added cmdlet Remove-LWEBWebFunction leveraging the DeleteWebFunction service API.
    * Added cmdlet Remove-LWEBWebFunctionEndpoint leveraging the DeleteWebFunctionEndpoint service API.
    * Added cmdlet Remove-LWEBWebFunctionRevision leveraging the DeleteWebFunctionRevision service API.
    * Added cmdlet Update-LWEBWebFunctionEndpoint leveraging the UpdateWebFunctionEndpoint service API.
    * Added cmdlet Write-LWEBResourcePolicy leveraging the PutResourcePolicy service API.
  * Amazon Omics
    * Modified cmdlet New-OMICSConfiguration: added parameter RunConfigurations_VpcConfig_VpcOwnerAccountId.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMTrainingSessionDetail leveraging the DescribeTrainingSession service API.
    * Added cmdlet Get-SMTrainingSessionList leveraging the ListTrainingSessions service API.
    * Added cmdlet New-SMTrainingSession leveraging the CreateTrainingSession service API.
    * Added cmdlet Remove-SMTrainingSession leveraging the DeleteTrainingSession service API.
    * Added cmdlet Stop-SMTrainingSession leveraging the StopTrainingSession service API.
  * Amazon SageMaker Training Session Runtime. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SMTSR and can be listed using the command 'Get-AWSCmdletName -Service SMTSR'.
  * Amazon Security Agent
    * Added cmdlet Export-SECAGFindingBatch leveraging the BatchExportFindings service API.
    * Added cmdlet Remove-SECAGFindingIssueBatch leveraging the BatchDisassociateFindingIssue service API.
    * Modified cmdlet New-SECAGIntegration: added parameters Input_Jira_Code, Input_Jira_InstallationId, Input_Jira_SiteUrl and Input_Jira_State.

### 5.0.315 (2026-10-09 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.350.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Added cmdlet Get-ADCMembershipList leveraging the ListMemberships service API.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Write-EMTFunction: added parameters AwsServiceRequestConfiguration_Cache_Key, AwsServiceRequestConfiguration_Cache_TtlMaximumSecond, AwsServiceRequestConfiguration_Cache_TtlMinimumSecond, HttpRequestConfiguration_Cache_Key, HttpRequestConfiguration_Cache_TtlMaximumSecond, HttpRequestConfiguration_Cache_TtlMinimumSecond, VastRequestConfiguration_Cache_Key, VastRequestConfiguration_Cache_TtlMaximumSecond and VastRequestConfiguration_Cache_TtlMinimumSecond.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_AdobeAnalyticsDataSource, Capabilities_AthenaDataSource, Capabilities_AuroraDataSource, Capabilities_CreateAdobeAnalyticsDataSource, Capabilities_CreateAndUpdateGongAction, Capabilities_CreateAthenaDataSource, Capabilities_CreateAuroraDataSource, Capabilities_CreateDatabricksDataSource, Capabilities_CreateDb2DataSource, Capabilities_CreateDenodoDataSource, Capabilities_CreateDocumentDbDataSource, Capabilities_CreateDremioDataSource, Capabilities_CreateDynamoDbDataSource, Capabilities_CreateExasolDataSource, Capabilities_CreateFileDataSource, Capabilities_CreateGitHubDataSource, Capabilities_CreateGoogleAnalyticsDataSource, Capabilities_CreateGoogleBigQueryDataSource, Capabilities_CreateGoogleSheetsDataSource, Capabilities_CreateImpalaDataSource, Capabilities_CreateJiraDataSource, Capabilities_CreateMariaDbDataSource, Capabilities_CreateMongoAtlasDataSource, Capabilities_CreateMongoDbDataSource, Capabilities_CreateMySqlDataSource, Capabilities_CreateOpenSearchDataSource, Capabilities_CreateOracleDataSource, Capabilities_CreatePayPalDataSource, Capabilities_CreatePostgreSqlDataSource, Capabilities_CreatePrestoDataSource, Capabilities_CreateRadiantDataSource, Capabilities_CreateRdsDataSource, Capabilities_CreateRedshiftAutoDiscoveredDataSource, Capabilities_CreateRedshiftManualDataSource, Capabilities_CreateS3AnalyticsDataSource, Capabilities_CreateS3DataSource, Capabilities_CreateS3TablesDataSource, Capabilities_CreateSalesforceDataSource, Capabilities_CreateSapHanaDataSource, Capabilities_CreateServiceNowDataSource, Capabilities_CreateSnowflakeDataSource, Capabilities_CreateSparkDataSource, Capabilities_CreateSqlServerDataSource, Capabilities_CreateSquareDataSource, Capabilities_CreateStarburstDataSource, Capabilities_CreateTeradataDataSource, Capabilities_CreateTimestreamDataSource, Capabilities_CreateTrinoDataSource, Capabilities_CreateTwitterDataSource, Capabilities_DatabricksDataSource, Capabilities_Db2DataSource, Capabilities_DenodoDataSource, Capabilities_DocumentDbDataSource, Capabilities_DremioDataSource, Capabilities_DynamoDbDataSource, Capabilities_ExasolDataSource, Capabilities_FileDataSource, Capabilities_GitHubDataSource, Capabilities_GongAction, Capabilities_GoogleAnalyticsDataSource, Capabilities_GoogleBigQueryDataSource, Capabilities_GoogleSheetsDataSource, Capabilities_ImpalaDataSource, Capabilities_JiraDataSource, Capabilities_MariaDbDataSource, Capabilities_MongoAtlasDataSource, Capabilities_MongoDbDataSource, Capabilities_MySqlDataSource, Capabilities_OpenSearchDataSource, Capabilities_OracleDataSource, Capabilities_PayPalDataSource, Capabilities_PostgreSqlDataSource, Capabilities_PrestoDataSource, Capabilities_RadiantDataSource, Capabilities_RdsDataSource, Capabilities_RedshiftAutoDiscoveredDataSource, Capabilities_RedshiftManualDataSource, Capabilities_S3AnalyticsDataSource, Capabilities_S3DataSource, Capabilities_S3TablesDataSource, Capabilities_SalesforceDataSource, Capabilities_SapHanaDataSource, Capabilities_ServiceNowDataSource, Capabilities_ShareAdobeAnalyticsDataSource, Capabilities_ShareAthenaDataSource, Capabilities_ShareAuroraDataSource, Capabilities_ShareDatabricksDataSource, Capabilities_ShareDb2DataSource, Capabilities_ShareDenodoDataSource, Capabilities_ShareDocumentDbDataSource, Capabilities_ShareDremioDataSource, Capabilities_ShareDynamoDbDataSource, Capabilities_ShareExasolDataSource, Capabilities_ShareFileDataSource, Capabilities_ShareGitHubDataSource, Capabilities_ShareGongAction, Capabilities_ShareGoogleAnalyticsDataSource, Capabilities_ShareGoogleBigQueryDataSource, Capabilities_ShareGoogleSheetsDataSource, Capabilities_ShareImpalaDataSource, Capabilities_ShareJiraDataSource, Capabilities_ShareMariaDbDataSource, Capabilities_ShareMongoAtlasDataSource, Capabilities_ShareMongoDbDataSource, Capabilities_ShareMySqlDataSource, Capabilities_ShareOpenSearchDataSource, Capabilities_ShareOracleDataSource, Capabilities_SharePayPalDataSource, Capabilities_SharePostgreSqlDataSource, Capabilities_SharePrestoDataSource, Capabilities_ShareRadiantDataSource, Capabilities_ShareRdsDataSource, Capabilities_ShareRedshiftAutoDiscoveredDataSource, Capabilities_ShareRedshiftManualDataSource, Capabilities_ShareS3AnalyticsDataSource, Capabilities_ShareS3DataSource, Capabilities_ShareS3TablesDataSource, Capabilities_ShareSalesforceDataSource, Capabilities_ShareSapHanaDataSource, Capabilities_ShareServiceNowDataSource, Capabilities_ShareSnowflakeDataSource, Capabilities_ShareSparkDataSource, Capabilities_ShareSqlServerDataSource, Capabilities_ShareSquareDataSource, Capabilities_ShareStarburstDataSource, Capabilities_ShareTeradataDataSource, Capabilities_ShareTimestreamDataSource, Capabilities_ShareTrinoDataSource, Capabilities_ShareTwitterDataSource, Capabilities_SnowflakeDataSource, Capabilities_SparkDataSource, Capabilities_SqlServerDataSource, Capabilities_SquareDataSource, Capabilities_StarburstDataSource, Capabilities_TeradataDataSource, Capabilities_TimestreamDataSource, Capabilities_TrinoDataSource, Capabilities_TwitterDataSource, Capabilities_UpdateAdobeAnalyticsDataSource, Capabilities_UpdateAthenaDataSource, Capabilities_UpdateAuroraDataSource, Capabilities_UpdateDatabricksDataSource, Capabilities_UpdateDb2DataSource, Capabilities_UpdateDenodoDataSource, Capabilities_UpdateDocumentDbDataSource, Capabilities_UpdateDremioDataSource, Capabilities_UpdateDynamoDbDataSource, Capabilities_UpdateExasolDataSource, Capabilities_UpdateFileDataSource, Capabilities_UpdateGitHubDataSource, Capabilities_UpdateGoogleAnalyticsDataSource, Capabilities_UpdateGoogleBigQueryDataSource, Capabilities_UpdateGoogleSheetsDataSource, Capabilities_UpdateImpalaDataSource, Capabilities_UpdateJiraDataSource, Capabilities_UpdateMariaDbDataSource, Capabilities_UpdateMongoAtlasDataSource, Capabilities_UpdateMongoDbDataSource, Capabilities_UpdateMySqlDataSource, Capabilities_UpdateOpenSearchDataSource, Capabilities_UpdateOracleDataSource, Capabilities_UpdatePayPalDataSource, Capabilities_UpdatePostgreSqlDataSource, Capabilities_UpdatePrestoDataSource, Capabilities_UpdateRadiantDataSource, Capabilities_UpdateRdsDataSource, Capabilities_UpdateRedshiftAutoDiscoveredDataSource, Capabilities_UpdateRedshiftManualDataSource, Capabilities_UpdateS3AnalyticsDataSource, Capabilities_UpdateS3DataSource, Capabilities_UpdateS3TablesDataSource, Capabilities_UpdateSalesforceDataSource, Capabilities_UpdateSapHanaDataSource, Capabilities_UpdateServiceNowDataSource, Capabilities_UpdateSnowflakeDataSource, Capabilities_UpdateSparkDataSource, Capabilities_UpdateSqlServerDataSource, Capabilities_UpdateSquareDataSource, Capabilities_UpdateStarburstDataSource, Capabilities_UpdateTeradataDataSource, Capabilities_UpdateTimestreamDataSource, Capabilities_UpdateTrinoDataSource, Capabilities_UpdateTwitterDataSource and Capabilities_UseGongAction.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_AdobeAnalyticsDataSource, Capabilities_AthenaDataSource, Capabilities_AuroraDataSource, Capabilities_CreateAdobeAnalyticsDataSource, Capabilities_CreateAndUpdateGongAction, Capabilities_CreateAthenaDataSource, Capabilities_CreateAuroraDataSource, Capabilities_CreateDatabricksDataSource, Capabilities_CreateDb2DataSource, Capabilities_CreateDenodoDataSource, Capabilities_CreateDocumentDbDataSource, Capabilities_CreateDremioDataSource, Capabilities_CreateDynamoDbDataSource, Capabilities_CreateExasolDataSource, Capabilities_CreateFileDataSource, Capabilities_CreateGitHubDataSource, Capabilities_CreateGoogleAnalyticsDataSource, Capabilities_CreateGoogleBigQueryDataSource, Capabilities_CreateGoogleSheetsDataSource, Capabilities_CreateImpalaDataSource, Capabilities_CreateJiraDataSource, Capabilities_CreateMariaDbDataSource, Capabilities_CreateMongoAtlasDataSource, Capabilities_CreateMongoDbDataSource, Capabilities_CreateMySqlDataSource, Capabilities_CreateOpenSearchDataSource, Capabilities_CreateOracleDataSource, Capabilities_CreatePayPalDataSource, Capabilities_CreatePostgreSqlDataSource, Capabilities_CreatePrestoDataSource, Capabilities_CreateRadiantDataSource, Capabilities_CreateRdsDataSource, Capabilities_CreateRedshiftAutoDiscoveredDataSource, Capabilities_CreateRedshiftManualDataSource, Capabilities_CreateS3AnalyticsDataSource, Capabilities_CreateS3DataSource, Capabilities_CreateS3TablesDataSource, Capabilities_CreateSalesforceDataSource, Capabilities_CreateSapHanaDataSource, Capabilities_CreateServiceNowDataSource, Capabilities_CreateSnowflakeDataSource, Capabilities_CreateSparkDataSource, Capabilities_CreateSqlServerDataSource, Capabilities_CreateSquareDataSource, Capabilities_CreateStarburstDataSource, Capabilities_CreateTeradataDataSource, Capabilities_CreateTimestreamDataSource, Capabilities_CreateTrinoDataSource, Capabilities_CreateTwitterDataSource, Capabilities_DatabricksDataSource, Capabilities_Db2DataSource, Capabilities_DenodoDataSource, Capabilities_DocumentDbDataSource, Capabilities_DremioDataSource, Capabilities_DynamoDbDataSource, Capabilities_ExasolDataSource, Capabilities_FileDataSource, Capabilities_GitHubDataSource, Capabilities_GongAction, Capabilities_GoogleAnalyticsDataSource, Capabilities_GoogleBigQueryDataSource, Capabilities_GoogleSheetsDataSource, Capabilities_ImpalaDataSource, Capabilities_JiraDataSource, Capabilities_MariaDbDataSource, Capabilities_MongoAtlasDataSource, Capabilities_MongoDbDataSource, Capabilities_MySqlDataSource, Capabilities_OpenSearchDataSource, Capabilities_OracleDataSource, Capabilities_PayPalDataSource, Capabilities_PostgreSqlDataSource, Capabilities_PrestoDataSource, Capabilities_RadiantDataSource, Capabilities_RdsDataSource, Capabilities_RedshiftAutoDiscoveredDataSource, Capabilities_RedshiftManualDataSource, Capabilities_S3AnalyticsDataSource, Capabilities_S3DataSource, Capabilities_S3TablesDataSource, Capabilities_SalesforceDataSource, Capabilities_SapHanaDataSource, Capabilities_ServiceNowDataSource, Capabilities_ShareAdobeAnalyticsDataSource, Capabilities_ShareAthenaDataSource, Capabilities_ShareAuroraDataSource, Capabilities_ShareDatabricksDataSource, Capabilities_ShareDb2DataSource, Capabilities_ShareDenodoDataSource, Capabilities_ShareDocumentDbDataSource, Capabilities_ShareDremioDataSource, Capabilities_ShareDynamoDbDataSource, Capabilities_ShareExasolDataSource, Capabilities_ShareFileDataSource, Capabilities_ShareGitHubDataSource, Capabilities_ShareGongAction, Capabilities_ShareGoogleAnalyticsDataSource, Capabilities_ShareGoogleBigQueryDataSource, Capabilities_ShareGoogleSheetsDataSource, Capabilities_ShareImpalaDataSource, Capabilities_ShareJiraDataSource, Capabilities_ShareMariaDbDataSource, Capabilities_ShareMongoAtlasDataSource, Capabilities_ShareMongoDbDataSource, Capabilities_ShareMySqlDataSource, Capabilities_ShareOpenSearchDataSource, Capabilities_ShareOracleDataSource, Capabilities_SharePayPalDataSource, Capabilities_SharePostgreSqlDataSource, Capabilities_SharePrestoDataSource, Capabilities_ShareRadiantDataSource, Capabilities_ShareRdsDataSource, Capabilities_ShareRedshiftAutoDiscoveredDataSource, Capabilities_ShareRedshiftManualDataSource, Capabilities_ShareS3AnalyticsDataSource, Capabilities_ShareS3DataSource, Capabilities_ShareS3TablesDataSource, Capabilities_ShareSalesforceDataSource, Capabilities_ShareSapHanaDataSource, Capabilities_ShareServiceNowDataSource, Capabilities_ShareSnowflakeDataSource, Capabilities_ShareSparkDataSource, Capabilities_ShareSqlServerDataSource, Capabilities_ShareSquareDataSource, Capabilities_ShareStarburstDataSource, Capabilities_ShareTeradataDataSource, Capabilities_ShareTimestreamDataSource, Capabilities_ShareTrinoDataSource, Capabilities_ShareTwitterDataSource, Capabilities_SnowflakeDataSource, Capabilities_SparkDataSource, Capabilities_SqlServerDataSource, Capabilities_SquareDataSource, Capabilities_StarburstDataSource, Capabilities_TeradataDataSource, Capabilities_TimestreamDataSource, Capabilities_TrinoDataSource, Capabilities_TwitterDataSource, Capabilities_UpdateAdobeAnalyticsDataSource, Capabilities_UpdateAthenaDataSource, Capabilities_UpdateAuroraDataSource, Capabilities_UpdateDatabricksDataSource, Capabilities_UpdateDb2DataSource, Capabilities_UpdateDenodoDataSource, Capabilities_UpdateDocumentDbDataSource, Capabilities_UpdateDremioDataSource, Capabilities_UpdateDynamoDbDataSource, Capabilities_UpdateExasolDataSource, Capabilities_UpdateFileDataSource, Capabilities_UpdateGitHubDataSource, Capabilities_UpdateGoogleAnalyticsDataSource, Capabilities_UpdateGoogleBigQueryDataSource, Capabilities_UpdateGoogleSheetsDataSource, Capabilities_UpdateImpalaDataSource, Capabilities_UpdateJiraDataSource, Capabilities_UpdateMariaDbDataSource, Capabilities_UpdateMongoAtlasDataSource, Capabilities_UpdateMongoDbDataSource, Capabilities_UpdateMySqlDataSource, Capabilities_UpdateOpenSearchDataSource, Capabilities_UpdateOracleDataSource, Capabilities_UpdatePayPalDataSource, Capabilities_UpdatePostgreSqlDataSource, Capabilities_UpdatePrestoDataSource, Capabilities_UpdateRadiantDataSource, Capabilities_UpdateRdsDataSource, Capabilities_UpdateRedshiftAutoDiscoveredDataSource, Capabilities_UpdateRedshiftManualDataSource, Capabilities_UpdateS3AnalyticsDataSource, Capabilities_UpdateS3DataSource, Capabilities_UpdateS3TablesDataSource, Capabilities_UpdateSalesforceDataSource, Capabilities_UpdateSapHanaDataSource, Capabilities_UpdateServiceNowDataSource, Capabilities_UpdateSnowflakeDataSource, Capabilities_UpdateSparkDataSource, Capabilities_UpdateSqlServerDataSource, Capabilities_UpdateSquareDataSource, Capabilities_UpdateStarburstDataSource, Capabilities_UpdateTeradataDataSource, Capabilities_UpdateTimestreamDataSource, Capabilities_UpdateTrinoDataSource, Capabilities_UpdateTwitterDataSource and Capabilities_UseGongAction.
  * Amazon Security Agent
    * Modified cmdlet New-SECAGPentest: added parameter TestScope_Type.
    * Modified cmdlet Update-SECAGPentest: added parameter TestScope_Type.

### 5.0.314 (2026-10-08 19:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.349.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudFormation
    * Modified cmdlet Resume-CFNUpdateRollback: added parameter ForceRollback.
  * Amazon Cost Explorer
    * Modified cmdlet Get-CEDimensionValue: added parameter DimensionKey.
  * Amazon DataZone
    * Modified cmdlet Start-DZNotebookImport: added parameters SourceLocation_S3Files_Bucket, SourceLocation_S3Files_FileList and Type.
    * Modified cmdlet Start-DZNotebookSync: added parameters SourceLocation_S3Files_Bucket and SourceLocation_S3Files_FileList.
  * Amazon DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Github_ReleaseManagementAssociationId, Configuration_Gitlab_ReleaseManagementAssociationId, Configuration_ReleaseManagement_Name, Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName and Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn.
    * Modified cmdlet New-DOPSTrigger: added parameters Condition_Schedule_Spec_Cron_Expression, Condition_Schedule_Spec_TimeRange_Recurrence_Daily, Condition_Schedule_Spec_TimeRange_Recurrence_Monthly_DayOfMonth, Condition_Schedule_Spec_TimeRange_Recurrence_Weekly_DayOfWeek, Condition_Schedule_Spec_TimeRange_StartAfter and Condition_Schedule_Spec_TimeRange_StartBefore.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Github_ReleaseManagementAssociationId, Configuration_Gitlab_ReleaseManagementAssociationId, Configuration_ReleaseManagement_Name, Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_PrivateConnectionName and Configuration_ReleaseManagement_NetworkAccess_PrivateAccess_RuntimeRoleArn.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSCapability: added parameters Configuration_Ack_DisabledService and Configuration_Ack_EnableCrossNamespace.
    * Modified cmdlet Update-EKSCapability: added parameters Configuration_Ack_DisabledService and Configuration_Ack_EnableCrossNamespace.
  * Amazon EMR Serverless
    * Modified cmdlet Get-EMRServerlessResourceDashboard: added parameter AccessSystemProfileLog.
  * Amazon GameLift Service
    * Modified cmdlet New-GMLContainerGroupDefinition: added parameter GameServerContainerDefinition_Vcpu.
    * Modified cmdlet Update-GMLContainerGroupDefinition: added parameters GameServerContainerDefinition_Vcpu and RemoveAttribute.
  * Amazon Glue
    * Added cmdlet Get-GLUESystemLogsForJobRun leveraging the GetSystemLogsForJobRun service API.
    * Added cmdlet Get-GLUESystemLogsForSession leveraging the GetSystemLogsForSession service API.
  * Amazon OpenSearch Service
    * Modified cmdlet New-OSDomain: added parameter EncryptionAtRestOptions_EncryptionMode.
    * Modified cmdlet Update-OSDomainConfig: added parameter EncryptionAtRestOptions_EncryptionMode.
  * Amazon Security Hub
    * Added cmdlet Get-SHUBExportJobsV2List leveraging the ListExportJobsV2 service API.
    * Added cmdlet Get-SHUBExportJobV2 leveraging the GetExportJobV2 service API.
    * Added cmdlet Start-SHUBExportJobV2 leveraging the StartExportJobV2 service API.
    * Added cmdlet Stop-SHUBExportJobV2 leveraging the CancelExportJobV2 service API.
  * Amazon Security Incident Response
    * Added cmdlet Get-SecurityIRFindingMetric leveraging the GetFindingMetrics service API.

### 5.0.313 (2026-10-06 23:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.348.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * LWEB
    * [Breaking Change] Removed cmdlets Add-LWEBResourceTag, Get-LWEBResourcePolicy, Get-LWEBTag, Get-LWEBWebFunction, Get-LWEBWebFunctionEndpoint, Get-LWEBWebFunctionEndpointList, Get-LWEBWebFunctionList, Get-LWEBWebFunctionRevision, Get-LWEBWebFunctionRevisionList, New-LWEBWebFunction, New-LWEBWebFunctionEndpoint, New-LWEBWebFunctionRevision, Remove-LWEBResourcePolicy, Remove-LWEBResourceTag, Remove-LWEBWebFunction, Remove-LWEBWebFunctionEndpoint, Remove-LWEBWebFunctionRevision, Update-LWEBWebFunctionEndpoint and Write-LWEBResourcePolicy.

### 5.0.312 (2026-10-02 19:21Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.347.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Cognito Identity Provider
    * Modified cmdlet New-CGIPIdentityProvider: added parameter AcrMapping.
    * Modified cmdlet New-CGIPUserPool: added parameter AcrConfiguration.
    * Modified cmdlet Update-CGIPIdentityProvider: added parameter AcrMapping.
    * Modified cmdlet Update-CGIPUserPool: added parameter AcrConfiguration.
  * Amazon Invoicing
    * Modified cmdlet New-INVProcurementPortalPreference: added parameters MarketplacePunchOutEnabled and MarketplacePunchOutPreference_ApprovalRequestRedirectUrl.
    * Modified cmdlet Write-INVProcurementPortalPreference: added parameters MarketplacePunchOutEnabled and MarketplacePunchOutPreference_ApprovalRequestRedirectUrl.
  * Amazon Pinpoint SMS Voice V2
    * Modified cmdlet Use-SMSVCarrierLookup: added parameter EnableCleansing.

### 5.0.311 (2026-10-01 19:10Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.346.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon End User Messaging. Added cmdlets to support the service. Cmdlets for the service have the noun prefix EUM and can be listed using the command 'Get-AWSCmdletName -Service EUM'.
  * Amazon Health
    * Added cmdlet Get-HLTHServiceLifecycleDetail leveraging the DescribeServiceLifecycle service API.
  * Amazon Lambda Web. Added cmdlets to support the service. Cmdlets for the service have the noun prefix LWEB and can be listed using the command 'Get-AWSCmdletName -Service LWEB'.
  * Amazon QuickSight
    * Modified cmdlet New-QSDataSource: added parameters DataSourceParameters_DatabricksParameters_AuthenticationType, DataSourceParameters_DatabricksParameters_OAuthParameters_IdentityProviderCACertificatesBundleS3Uri, DataSourceParameters_DatabricksParameters_OAuthParameters_IdentityProviderResourceUri, DataSourceParameters_DatabricksParameters_OAuthParameters_IdentityProviderVpcConnectionProperties_VpcConnectionArn, DataSourceParameters_DatabricksParameters_OAuthParameters_OAuthScope and DataSourceParameters_DatabricksParameters_OAuthParameters_TokenProviderUrl.
    * Modified cmdlet Update-QSDataSource: added parameters DataSourceParameters_DatabricksParameters_AuthenticationType, DataSourceParameters_DatabricksParameters_OAuthParameters_IdentityProviderCACertificatesBundleS3Uri, DataSourceParameters_DatabricksParameters_OAuthParameters_IdentityProviderResourceUri, DataSourceParameters_DatabricksParameters_OAuthParameters_IdentityProviderVpcConnectionProperties_VpcConnectionArn, DataSourceParameters_DatabricksParameters_OAuthParameters_OAuthScope and DataSourceParameters_DatabricksParameters_OAuthParameters_TokenProviderUrl.
  * Amazon Security Hub
    * Added cmdlet Get-SHUBExposuresByRemediationV2List leveraging the ListExposuresByRemediationV2 service API.
    * Added cmdlet Get-SHUBRemediationsV2 leveraging the GetRemediationsV2 service API.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRWorkflow: added parameter StructuredLogDestination.

### 5.0.310 (2026-09-30 19:30Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.345.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Account
    * Added cmdlet Confirm-ACCTPhoneNumber leveraging the VerifyPhoneNumber service API.
    * Added cmdlet Send-ACCTPhoneNumberVerification leveraging the SendPhoneNumberVerification service API.
  * Amazon Batch
    * Modified cmdlet New-BATComputeEnvironment: added parameters EksConfiguration_AccessEntry_DesiredState and EksConfiguration_AccessEntry_Status.
    * Modified cmdlet Update-BATComputeEnvironment: added parameters EksConfiguration_AccessEntry_DesiredState and EksConfiguration_AccessEntry_Status.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameter CertificateConfiguration.
    * Modified cmdlet Update-BACCGatewayTarget: added parameter CertificateConfiguration.
  * Amazon CloudWatch Logs
    * Modified cmdlet Write-CWLDeliveryDestination: added parameter RoleArn.
  * Amazon DataZone
    * Modified cmdlet Start-DZNotebookRun: added parameter NotificationConfiguration_NotifyOn.
  * Amazon DynamoDB
    * Modified cmdlet Export-DDBTableToPointInTime: added parameters FilterSpecification_ExpressionAttributeName, FilterSpecification_ExpressionAttributeValue, FilterSpecification_FilterExpression, FilterSpecification_KeyConditionExpression and FilterSpecification_ProjectionExpression.
  * Amazon Glue
    * Modified cmdlet Get-GLUEColumnStatisticsTaskList: added parameter CatalogID.
    * Modified cmdlet Get-GLUEColumnStatisticsTaskSetting: added parameter CatalogID.
    * Modified cmdlet New-GLUECrawler: added parameter CatalogId.
    * Modified cmdlet Remove-GLUEColumnStatisticsTaskSetting: added parameter CatalogID.
    * Modified cmdlet Start-GLUEColumnStatisticsTaskRunSchedule: added parameter CatalogID.
    * Modified cmdlet Stop-GLUEColumnStatisticsTaskRun: added parameter CatalogID.
    * Modified cmdlet Stop-GLUEColumnStatisticsTaskRunSchedule: added parameter CatalogID.
    * Modified cmdlet Update-GLUECrawler: added parameter CatalogId.
  * Amazon S3 Vectors
    * Added cmdlet Update-S3VIndexMode leveraging the UpdateIndexMode service API.
    * Added cmdlet Write-S3VVectorBucketDefaultIndexMode leveraging the PutVectorBucketDefaultIndexMode service API.
    * Modified cmdlet Search-S3VVector: added parameter QueryMode.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMCluster: added parameters Orchestrator_Slurm_AccountingDatabase_Endpoint, Orchestrator_Slurm_AccountingDatabase_Name, Orchestrator_Slurm_AccountingDatabase_Port and Orchestrator_Slurm_AccountingDatabase_SecretArn.
    * Modified cmdlet Update-SMCluster: added parameters Orchestrator_Slurm_AccountingDatabase_Endpoint, Orchestrator_Slurm_AccountingDatabase_Name, Orchestrator_Slurm_AccountingDatabase_Port and Orchestrator_Slurm_AccountingDatabase_SecretArn.

### 5.0.309 (2026-09-29 19:27Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.344.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCFleet: added parameter Configuration_ServiceManagedEc2_InstanceCapabilities_SoftwareAddOn.
    * Modified cmdlet Update-ADCFleet: added parameter Configuration_ServiceManagedEc2_InstanceCapabilities_SoftwareAddOn.
  * Amazon Bedrock Agent Runtime
    * Modified cmdlet Invoke-BARAgenticRetrieveStream: added parameters AgenticRetrieveConfiguration_FoundationModelConfiguration_MantleFoundationModelConfiguration_ModelConfiguration_ModelArn and AgenticRetrieveConfiguration_FoundationModelConfiguration_MantleFoundationModelConfiguration_ModelConfiguration_ProjectId.
  * Amazon ElastiCache
    * Modified cmdlet New-ECServerlessCache: added parameter ConnectionType.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Set-EMTPlaybackConfiguration: added parameters BeaconingConfiguration_ClientSide_AdditionalEventType and BeaconingConfiguration_ClientSide_ReportingMode.
  * Amazon Identity Store
    * Added cmdlet Get-IDSIdentityStoreDetail leveraging the DescribeIdentityStore service API.
    * Added cmdlet Get-IDSIdentityStoreList leveraging the ListIdentityStores service API.
    * Added cmdlet Update-IDSIdentityStore leveraging the UpdateIdentityStore service API.
    * Modified cmdlet Remove-IDSGroup: added parameter Revision.
    * Modified cmdlet Remove-IDSUser: added parameter Revision.
    * Modified cmdlet Update-IDSGroup: added parameter Revision.
    * Modified cmdlet Update-IDSUser: added parameter Revision.
  * Amazon OpenSearch Service
    * Modified cmdlet Update-OSDomainConfig: added parameter AcceptedWarning.
  * Amazon Relational Database Service
    * Modified cmdlet New-RDSBlueGreenDeployment: added parameter TargetResourceConfiguration.
  * Amazon Security Agent
    * Added cmdlet Update-SECAGIntegration leveraging the UpdateIntegration service API.
    * Modified cmdlet New-SECAGIntegration: added parameters Input_AzureDevOps_Code, Input_AzureDevOps_OrganizationName, Input_AzureDevOps_State, Input_BitbucketDataCenter_Code, Input_BitbucketDataCenter_State and Input_BitbucketDataCenter_TargetUrl.
    * Modified cmdlet Start-SECAGProviderRegistration: added parameters ClientId, ClientSecret, OrganizationName and TargetUrl.
  * Amazon Simple Email Service V2 (SES V2)
    * Modified cmdlet Get-SES2ConfigurationSetList: added parameter Filter.
    * Modified cmdlet Get-SES2EmailIdentityList: added parameter Filter.
    * Modified cmdlet Get-SES2TenantList: added parameter Filter.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRServer: added parameter ProtocolDetails_SftpPort.
    * Modified cmdlet Update-TFRServer: added parameter ProtocolDetails_SftpPort.

### 5.0.308 (2026-09-28 19:31Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.343.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agent Registry Control
    * Modified cmdlet New-AGRCRegistry: added parameters CustomMetadataSchemaConfiguration_DefaultSchema and CustomMetadataSchemaConfiguration_RecordTypeSchemaOverride.
    * Modified cmdlet New-AGRCRegistryRecord: added parameter CustomMetadata.
    * Modified cmdlet Update-AGRCRegistry: added parameters CustomMetadataSchemaConfiguration_OptionalValue_DefaultSchema and CustomMetadataSchemaConfiguration_OptionalValue_RecordTypeSchemaOverride.
    * Modified cmdlet Update-AGRCRegistryRecord: added parameter CustomMetadata_OptionalValue.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGateway: added parameter ProtocolConfiguration_Mcp_DisableMcpListToolsPagination.
    * Modified cmdlet Update-BACCGateway: added parameter ProtocolConfiguration_Mcp_DisableMcpListToolsPagination.
  * Amazon Billing
    * Added cmdlet Get-AWSBBusinessSupportAccountChargeList leveraging the ListBusinessSupportAccountCharges service API.
    * Added cmdlet Get-AWSBBusinessSupportSubscriptionHistoryList leveraging the ListBusinessSupportSubscriptionHistory service API.
  * Amazon Connect Service
    * Modified cmdlet Start-CONNChatContact: added parameters ChatStreamingConfiguration_StreamingEndpointArn and ConnectionType.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2ClientVpnEndpointAuthorizationPolicy leveraging the ModifyClientVpnEndpointAuthorizationPolicy service API.
    * Added cmdlet Get-EC2ClientVpnEndpointAuthorizationPolicy leveraging the GetClientVpnEndpointAuthorizationPolicy service API.
    * Added cmdlet Remove-EC2ClientVpnEndpointAuthorizationPolicy leveraging the DeleteClientVpnEndpointAuthorizationPolicy service API.
    * Modified cmdlet Edit-EC2ClientVpnEndpoint: added parameters ConnectionLogOptions_IncludeAuthorizationPolicyContext, DevicePostureOptions_Enabled and DevicePostureOptions_TrustProvider.
    * Modified cmdlet New-EC2ClientVpnEndpoint: added parameters ConnectionLogOptions_IncludeAuthorizationPolicyContext, DevicePostureOptions_Enabled and DevicePostureOptions_TrustProvider.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSCapability: added parameter Configuration_ArgoCd_EndpointPrefix.
  * Amazon Security Agent
    * Modified cmdlet Get-SECAGPentestJobsForPentestList: added parameter JobType.
    * Modified cmdlet New-SECAGPentest: added parameter CicdConfiguration_Enabled.
    * Modified cmdlet Start-SECAGPentestJob: added parameter ScopeChange.
    * Modified cmdlet Update-SECAGPentest: added parameter CicdConfiguration_Enabled.
  * Amazon Systems Manager
    * Modified cmdlet Remove-SSMResourcePolicy: added parameter DeletionMode.

### 5.0.307 (2026-09-25 19:18Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.342.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agents for Amazon Bedrock
    * Added cmdlet Get-AABVpcConfiguration leveraging the GetVpcConfiguration service API.
    * Added cmdlet Get-AABVpcConfigurationList leveraging the ListVpcConfigurations service API.
    * Added cmdlet New-AABVpcConfiguration leveraging the CreateVpcConfiguration service API.
    * Added cmdlet Remove-AABVpcConfiguration leveraging the DeleteVpcConfiguration service API.
  * Amazon ARC - Region switch
    * Added cmdlet Get-ARCServiceQuotaWarningList leveraging the ListServiceQuotaWarnings service API.
    * Modified cmdlet New-ARCPlan: added parameter ServiceQuotaChecksEnabled.
    * Modified cmdlet Update-ARCPlan: added parameter ServiceQuotaChecksEnabled.
  * Amazon AWSBillingConductor
    * Modified cmdlet Get-ABCBillingGroupCostReport: added parameter NoAutoIteration.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Invoke-BACCPaymentConnectorCredentialRotation leveraging the RotatePaymentConnectorCredentials service API.
  * Amazon Elemental MediaConnect
    * Modified cmdlet New-EMCNRouterOutput: added parameters Configuration_Standard_ProtocolConfiguration_RtmpPush_ApplicationName, Configuration_Standard_ProtocolConfiguration_RtmpPush_DestinationAddress, Configuration_Standard_ProtocolConfiguration_RtmpPush_DestinationPort, Configuration_Standard_ProtocolConfiguration_RtmpPush_StreamName, Configuration_Standard_ProtocolConfiguration_RtmpPush_TlsEncryption_EncryptionConfiguration_Public and Configuration_Standard_ProtocolConfiguration_RtmpPush_TlsEncryption_EncryptionType.
    * Modified cmdlet Update-EMCNRouterOutput: added parameters Configuration_Standard_ProtocolConfiguration_RtmpPush_ApplicationName, Configuration_Standard_ProtocolConfiguration_RtmpPush_DestinationAddress, Configuration_Standard_ProtocolConfiguration_RtmpPush_DestinationPort, Configuration_Standard_ProtocolConfiguration_RtmpPush_StreamName, Configuration_Standard_ProtocolConfiguration_RtmpPush_TlsEncryption_EncryptionConfiguration_Public and Configuration_Standard_ProtocolConfiguration_RtmpPush_TlsEncryption_EncryptionType.
  * Amazon Glue
    * Modified cmdlet Get-GLUETableList: added parameter ResourceShareType.
  * Amazon Neptune Graph
    * Modified cmdlet Get-NEPTGImportTaskList: added parameter GraphIdentifier.
  * Amazon Q Connect
    * Modified cmdlet Update-QCAssistantAIAgent: added parameter Configuration_Enabled.
  * Amazon Security Agent
    * Added cmdlet Get-SECAGActorMessageList leveraging the ListActorMessages service API.

### 5.0.306 (2026-09-24 19:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.341.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch
    * Added cmdlet Get-CWResourceMetricsConfiguration leveraging the GetResourceMetricsConfiguration service API.
    * Added cmdlet New-CWResourceMetricsConfiguration leveraging the CreateResourceMetricsConfiguration service API.
    * Added cmdlet Remove-CWResourceMetricsConfiguration leveraging the DeleteResourceMetricsConfiguration service API.
    * Added cmdlet Update-CWOTelEnrichment leveraging the UpdateOTelEnrichment service API.
    * Added cmdlet Update-CWResourceMetricsConfiguration leveraging the UpdateResourceMetricsConfiguration service API.
    * Modified cmdlet Start-CWOTelEnrichment: added parameters ExcludeFilter and IncludeFilter.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameter Props_IamProperties_RoleArn.
    * Modified cmdlet New-DZEnvironmentBlueprint: added parameter BlueprintCategory.
    * Modified cmdlet Update-DZEnvironmentBlueprint: added parameter BlueprintCategory.
  * Amazon ElastiCache
    * Modified cmdlet New-ECGlobalReplicationGroup: added parameter Tag.
  * Amazon EventBridgeV2. Added cmdlets to support the service. Cmdlets for the service have the noun prefix EVBV2 and can be listed using the command 'Get-AWSCmdletName -Service EVBV2'.
  * Amazon Marketplace Discovery
    * Modified cmdlet Get-MKTDFulfillmentOptionList: added parameter Locale.
    * Modified cmdlet Get-MKTDListing: added parameter Locale.
    * Modified cmdlet Get-MKTDOffer: added parameter Locale.
    * Modified cmdlet Get-MKTDOfferSet: added parameter Locale.
    * Modified cmdlet Get-MKTDOfferTerm: added parameter Locale.
    * Modified cmdlet Get-MKTDProduct: added parameter Locale.
    * Modified cmdlet Get-MKTDPurchaseOptionList: added parameter Locale.
    * Modified cmdlet Search-MKTDFacet: added parameter Locale.
    * Modified cmdlet Search-MKTDListing: added parameter Locale.
  * Amazon Security Agent
    * Modified cmdlet New-SECAGCodeReview: added parameters ReportDestination_ContainerId, ReportDestination_DocumentId, ReportDestination_IntegrationId, ReportDestination_ParentId, ReportFilters_AnnotationNote, ReportFilters_ComplianceReport, ReportFilters_ConfidenceLevel, ReportFilters_FindingType, ReportFilters_RiskLevel, ReportFilters_RiskType, ReportFilters_Status and ReportFilters_TaskStatus.
    * Modified cmdlet New-SECAGPentest: added parameters ReportDestination_ContainerId, ReportDestination_DocumentId, ReportDestination_IntegrationId, ReportDestination_ParentId, ReportFilters_AnnotationNote, ReportFilters_ComplianceReport, ReportFilters_ConfidenceLevel, ReportFilters_FindingType, ReportFilters_RiskLevel, ReportFilters_RiskType, ReportFilters_Status and ReportFilters_TaskStatus.
    * Modified cmdlet Update-SECAGCodeReview: added parameters ReportDestination_ContainerId, ReportDestination_DocumentId, ReportDestination_IntegrationId, ReportDestination_ParentId, ReportFilters_AnnotationNote, ReportFilters_ComplianceReport, ReportFilters_ConfidenceLevel, ReportFilters_FindingType, ReportFilters_RiskLevel, ReportFilters_RiskType, ReportFilters_Status and ReportFilters_TaskStatus.
    * Modified cmdlet Update-SECAGPentest: added parameters ReportDestination_ContainerId, ReportDestination_DocumentId, ReportDestination_IntegrationId, ReportDestination_ParentId, ReportFilters_AnnotationNote, ReportFilters_ComplianceReport, ReportFilters_ConfidenceLevel, ReportFilters_FindingType, ReportFilters_RiskLevel, ReportFilters_RiskType, ReportFilters_Status and ReportFilters_TaskStatus.
    * Modified cmdlet Update-SECAGThreatModel: added parameters ReportDestination_ContainerId, ReportDestination_DocumentId, ReportDestination_IntegrationId and ReportDestination_ParentId.

### 5.0.305 (2026-09-23 19:11Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.340.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Billing
    * Added cmdlet Get-AWSBBillingViewSegmentList leveraging the ListBillingViewSegments service API.
  * Amazon Elemental MediaPackage v2
    * Modified cmdlet New-MPV2OriginEndpoint: added parameters Segment_Encryption_SpekeKeyProvider_ContentKeyPeriodConfiguration_ContentKeyPeriodTiming and Segment_Encryption_SpekeKeyProvider_SpekeVersion.
    * Modified cmdlet Update-MPV2OriginEndpoint: added parameters Segment_Encryption_SpekeKeyProvider_ContentKeyPeriodConfiguration_ContentKeyPeriodTiming and Segment_Encryption_SpekeKeyProvider_SpekeVersion.
  * Amazon Kinesis
    * Added cmdlet Update-KINStreamRecordDistributionStrategy leveraging the UpdateStreamRecordDistributionStrategy service API.
    * Modified cmdlet New-KINStream: added parameter RecordDistributionStrategy.
  * Amazon Lex Model Building V2
    * Modified cmdlet New-LMBV2BotLocale: added parameter SpeakerDiarizationSettings_Enabled.
    * Modified cmdlet Start-LMBV2Import: added parameter ResourceSpecification_BotLocaleImportSpecification_SpeakerDiarizationSettings_Enabled.
    * Modified cmdlet Update-LMBV2BotLocale: added parameter SpeakerDiarizationSettings_Enabled.
  * Amazon Network Security Manager Customer API. Added cmdlets to support the service. Cmdlets for the service have the noun prefix NSM and can be listed using the command 'Get-AWSCmdletName -Service NSM'.
  * Amazon Payment Cryptography Data
    * Modified cmdlet Update-PAYCDEncryptData: added parameters IncomingEncryptionAttributes_Asymmetric_PaddingType and OutgoingEncryptionAttributes_Asymmetric_PaddingType.

### 5.0.304 (2026-09-22 19:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.339.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Observability Admin Service
    * Added cmdlet Get-CWOADMNDatasetIntegration leveraging the GetDatasetIntegration service API.
    * Added cmdlet Get-CWOADMNDatasetIntegrationList leveraging the ListDatasetIntegrations service API.
    * Added cmdlet New-CWOADMNDatasetIntegration leveraging the CreateDatasetIntegration service API.
    * Added cmdlet Remove-CWOADMNDatasetIntegration leveraging the DeleteDatasetIntegration service API.
    * Added cmdlet Update-CWOADMNDatasetIntegration leveraging the UpdateDatasetIntegration service API.
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Source_SourceContextGraphConfiguration.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Source_SourceContextGraphConfiguration.
  * Amazon CloudWatch Omni. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CWOM and can be listed using the command 'Get-AWSCmdletName -Service CWOM'.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Get-EC2CapacityReservationDateChangeQuoteDetail leveraging the DescribeCapacityReservationDateChangeQuotes service API.
    * Added cmdlet New-EC2CapacityReservationDateChangeQuote leveraging the CreateCapacityReservationDateChangeQuote service API.
    * Modified cmdlet Edit-EC2CapacityReservation: added parameters AcceptModificationTerm, QuoteId and StartDate.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_AdobeAction, Capabilities_AirtableAction, Capabilities_BeeAction, Capabilities_CiscoWebexMeetingsAction, Capabilities_CiscoWebexVidcastAction, Capabilities_CreateAndUpdateAdobeAction, Capabilities_CreateAndUpdateAirtableAction, Capabilities_CreateAndUpdateBeeAction, Capabilities_CreateAndUpdateCiscoWebexMeetingsAction, Capabilities_CreateAndUpdateCiscoWebexVidcastAction, Capabilities_CreateAndUpdateDropboxAction, Capabilities_CreateAndUpdateDunAndBradstreetAction, Capabilities_CreateAndUpdateFigmaAction, Capabilities_CreateAndUpdateGmailAction, Capabilities_CreateAndUpdateGoogleAnalyticsAction, Capabilities_CreateAndUpdateGoogleChatAction, Capabilities_CreateAndUpdateGoogleDocsAction, Capabilities_CreateAndUpdateGoogleDriveAction, Capabilities_CreateAndUpdateGoogleMeetAction, Capabilities_CreateAndUpdateGoogleSheetsAction, Capabilities_CreateAndUpdateGoogleSlidesAction, Capabilities_CreateAndUpdateHGInsightsAction, Capabilities_CreateAndUpdateMoodysAction, Capabilities_CreateAndUpdateOneNoteAction, Capabilities_CreateAndUpdatePagerDutyAgentAction, Capabilities_CreateAndUpdateQuickBooksAction, Capabilities_CreateAndUpdateShopifyAction, Capabilities_CreateAndUpdateSnowFlakeAction, Capabilities_CreateAndUpdateVisierAgentAction, Capabilities_CreateAndUpdateWhatsAppAction, Capabilities_CreateAndUpdateZapierAction, Capabilities_CreateAndUpdateZoomAction, Capabilities_CreateAndUpdateZoomInfoAction, Capabilities_DropboxAction, Capabilities_DunAndBradstreetAction, Capabilities_FigmaAction, Capabilities_GmailAction, Capabilities_GoogleAnalyticsAction, Capabilities_GoogleChatAction, Capabilities_GoogleDocsAction, Capabilities_GoogleDriveAction, Capabilities_GoogleMeetAction, Capabilities_GoogleSheetsAction, Capabilities_GoogleSlidesAction, Capabilities_HGInsightsAction, Capabilities_MoodysAction, Capabilities_OneNoteAction, Capabilities_PagerDutyAgentAction, Capabilities_QuickBooksAction, Capabilities_ShareAdobeAction, Capabilities_ShareAirtableAction, Capabilities_ShareBeeAction, Capabilities_ShareCiscoWebexMeetingsAction, Capabilities_ShareCiscoWebexVidcastAction, Capabilities_ShareDropboxAction, Capabilities_ShareDunAndBradstreetAction, Capabilities_ShareFigmaAction, Capabilities_ShareGmailAction, Capabilities_ShareGoogleAnalyticsAction, Capabilities_ShareGoogleChatAction, Capabilities_ShareGoogleDocsAction, Capabilities_ShareGoogleDriveAction, Capabilities_ShareGoogleMeetAction, Capabilities_ShareGoogleSheetsAction, Capabilities_ShareGoogleSlidesAction, Capabilities_ShareHGInsightsAction, Capabilities_ShareMoodysAction, Capabilities_ShareOneNoteAction, Capabilities_SharePagerDutyAgentAction, Capabilities_ShareQuickBooksAction, Capabilities_ShareShopifyAction, Capabilities_ShareSnowFlakeAction, Capabilities_ShareVisierAgentAction, Capabilities_ShareWhatsAppAction, Capabilities_ShareZapierAction, Capabilities_ShareZoomAction, Capabilities_ShareZoomInfoAction, Capabilities_ShopifyAction, Capabilities_SnowFlakeAction, Capabilities_UseAdobeAction, Capabilities_UseAirtableAction, Capabilities_UseBeeAction, Capabilities_UseCiscoWebexMeetingsAction, Capabilities_UseCiscoWebexVidcastAction, Capabilities_UseDropboxAction, Capabilities_UseDunAndBradstreetAction, Capabilities_UseFigmaAction, Capabilities_UseGmailAction, Capabilities_UseGoogleAnalyticsAction, Capabilities_UseGoogleChatAction, Capabilities_UseGoogleDocsAction, Capabilities_UseGoogleDriveAction, Capabilities_UseGoogleMeetAction, Capabilities_UseGoogleSheetsAction, Capabilities_UseGoogleSlidesAction, Capabilities_UseHGInsightsAction, Capabilities_UseMoodysAction, Capabilities_UseOneNoteAction, Capabilities_UsePagerDutyAgentAction, Capabilities_UseQuickBooksAction, Capabilities_UseShopifyAction, Capabilities_UseSnowFlakeAction, Capabilities_UseVisierAgentAction, Capabilities_UseWhatsAppAction, Capabilities_UseZapierAction, Capabilities_UseZoomAction, Capabilities_UseZoomInfoAction, Capabilities_VisierAgentAction, Capabilities_WhatsAppAction, Capabilities_ZapierAction, Capabilities_ZoomAction and Capabilities_ZoomInfoAction.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_AdobeAction, Capabilities_AirtableAction, Capabilities_BeeAction, Capabilities_CiscoWebexMeetingsAction, Capabilities_CiscoWebexVidcastAction, Capabilities_CreateAndUpdateAdobeAction, Capabilities_CreateAndUpdateAirtableAction, Capabilities_CreateAndUpdateBeeAction, Capabilities_CreateAndUpdateCiscoWebexMeetingsAction, Capabilities_CreateAndUpdateCiscoWebexVidcastAction, Capabilities_CreateAndUpdateDropboxAction, Capabilities_CreateAndUpdateDunAndBradstreetAction, Capabilities_CreateAndUpdateFigmaAction, Capabilities_CreateAndUpdateGmailAction, Capabilities_CreateAndUpdateGoogleAnalyticsAction, Capabilities_CreateAndUpdateGoogleChatAction, Capabilities_CreateAndUpdateGoogleDocsAction, Capabilities_CreateAndUpdateGoogleDriveAction, Capabilities_CreateAndUpdateGoogleMeetAction, Capabilities_CreateAndUpdateGoogleSheetsAction, Capabilities_CreateAndUpdateGoogleSlidesAction, Capabilities_CreateAndUpdateHGInsightsAction, Capabilities_CreateAndUpdateMoodysAction, Capabilities_CreateAndUpdateOneNoteAction, Capabilities_CreateAndUpdatePagerDutyAgentAction, Capabilities_CreateAndUpdateQuickBooksAction, Capabilities_CreateAndUpdateShopifyAction, Capabilities_CreateAndUpdateSnowFlakeAction, Capabilities_CreateAndUpdateVisierAgentAction, Capabilities_CreateAndUpdateWhatsAppAction, Capabilities_CreateAndUpdateZapierAction, Capabilities_CreateAndUpdateZoomAction, Capabilities_CreateAndUpdateZoomInfoAction, Capabilities_DropboxAction, Capabilities_DunAndBradstreetAction, Capabilities_FigmaAction, Capabilities_GmailAction, Capabilities_GoogleAnalyticsAction, Capabilities_GoogleChatAction, Capabilities_GoogleDocsAction, Capabilities_GoogleDriveAction, Capabilities_GoogleMeetAction, Capabilities_GoogleSheetsAction, Capabilities_GoogleSlidesAction, Capabilities_HGInsightsAction, Capabilities_MoodysAction, Capabilities_OneNoteAction, Capabilities_PagerDutyAgentAction, Capabilities_QuickBooksAction, Capabilities_ShareAdobeAction, Capabilities_ShareAirtableAction, Capabilities_ShareBeeAction, Capabilities_ShareCiscoWebexMeetingsAction, Capabilities_ShareCiscoWebexVidcastAction, Capabilities_ShareDropboxAction, Capabilities_ShareDunAndBradstreetAction, Capabilities_ShareFigmaAction, Capabilities_ShareGmailAction, Capabilities_ShareGoogleAnalyticsAction, Capabilities_ShareGoogleChatAction, Capabilities_ShareGoogleDocsAction, Capabilities_ShareGoogleDriveAction, Capabilities_ShareGoogleMeetAction, Capabilities_ShareGoogleSheetsAction, Capabilities_ShareGoogleSlidesAction, Capabilities_ShareHGInsightsAction, Capabilities_ShareMoodysAction, Capabilities_ShareOneNoteAction, Capabilities_SharePagerDutyAgentAction, Capabilities_ShareQuickBooksAction, Capabilities_ShareShopifyAction, Capabilities_ShareSnowFlakeAction, Capabilities_ShareVisierAgentAction, Capabilities_ShareWhatsAppAction, Capabilities_ShareZapierAction, Capabilities_ShareZoomAction, Capabilities_ShareZoomInfoAction, Capabilities_ShopifyAction, Capabilities_SnowFlakeAction, Capabilities_UseAdobeAction, Capabilities_UseAirtableAction, Capabilities_UseBeeAction, Capabilities_UseCiscoWebexMeetingsAction, Capabilities_UseCiscoWebexVidcastAction, Capabilities_UseDropboxAction, Capabilities_UseDunAndBradstreetAction, Capabilities_UseFigmaAction, Capabilities_UseGmailAction, Capabilities_UseGoogleAnalyticsAction, Capabilities_UseGoogleChatAction, Capabilities_UseGoogleDocsAction, Capabilities_UseGoogleDriveAction, Capabilities_UseGoogleMeetAction, Capabilities_UseGoogleSheetsAction, Capabilities_UseGoogleSlidesAction, Capabilities_UseHGInsightsAction, Capabilities_UseMoodysAction, Capabilities_UseOneNoteAction, Capabilities_UsePagerDutyAgentAction, Capabilities_UseQuickBooksAction, Capabilities_UseShopifyAction, Capabilities_UseSnowFlakeAction, Capabilities_UseVisierAgentAction, Capabilities_UseWhatsAppAction, Capabilities_UseZapierAction, Capabilities_UseZoomAction, Capabilities_UseZoomInfoAction, Capabilities_VisierAgentAction, Capabilities_WhatsAppAction, Capabilities_ZapierAction, Capabilities_ZoomAction and Capabilities_ZoomInfoAction.

### 5.0.303 (2026-09-21 19:24Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.338.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSBillingConductor
    * Added cmdlet Get-ABCBillingTransferPreference leveraging the GetBillingTransferPreference service API.
    * Added cmdlet Update-ABCBillingTransferPreference leveraging the UpdateBillingTransferPreference service API.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCHarness: added parameters Hook and Model_OpenAiModelConfig_ApiBase.
    * Modified cmdlet Update-BACCHarness: added parameters Hook and Model_OpenAiModelConfig_ApiBase.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACHarness: added parameter Model_OpenAiModelConfig_ApiBase.
  * Amazon DocumentDB (with MongoDB compatibility)
    * Modified cmdlet Edit-DOCDBCluster: added parameter CopyTagsToSnapshot.
    * Modified cmdlet New-DOCDBCluster: added parameter CopyTagsToSnapshot.
    * Modified cmdlet Restore-DOCDBClusterFromSnapshot: added parameter CopyTagsToSnapshot.
    * Modified cmdlet Restore-DOCDBClusterToPointInTime: added parameter CopyTagsToSnapshot.

### 5.0.302 (2026-09-18 19:59Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.337.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppIntegrations Service
    * Modified cmdlet New-AISApplication: added parameters AuthConfig_AuthType and AuthConfig_CredentialProviderIdentifier.
    * Modified cmdlet Update-AISApplication: added parameters AuthConfig_AuthType and AuthConfig_CredentialProviderIdentifier.
  * Amazon Connect Service
    * Added cmdlet Get-CONNSecurityProfileAIAgentList leveraging the ListSecurityProfileAIAgents service API.
    * Modified cmdlet New-CONNSecurityProfile: added parameter AllowedAIAgent.
    * Modified cmdlet Update-CONNSecurityProfile: added parameter AllowedAIAgent.
  * Amazon DataZone
    * Modified cmdlet Get-DZNotebookList: added parameter Type.
    * Modified cmdlet New-DZNotebook: added parameter Type.
    * Modified cmdlet Update-DZNotebook: added parameter Type.
  * Amazon Glue
    * Modified cmdlet Start-GLUEDataQualityRuleRecommendationRun: added parameter RecommendationMode.
  * Amazon Q Connect
    * Modified cmdlet New-QCAIAgent: added parameters Configuration_OrchestrationAIAgentConfiguration_InputSchema, Configuration_OrchestrationAIAgentConfiguration_MultiAgentConfiguration and Configuration_OrchestrationAIAgentConfiguration_OutputSchema.
    * Modified cmdlet Send-QCMessage: added parameter Message_Value_Data.
    * Modified cmdlet Update-QCAIAgent: added parameters Configuration_OrchestrationAIAgentConfiguration_InputSchema, Configuration_OrchestrationAIAgentConfiguration_MultiAgentConfiguration and Configuration_OrchestrationAIAgentConfiguration_OutputSchema.
  * Amazon Transcribe Service
    * Added cmdlet Update-TRSLanguageModel leveraging the UpdateLanguageModel service API.
    * Modified cmdlet New-TRSLanguageModel: added parameters EncryptionConfiguration_KMSEncryptionContext and EncryptionConfiguration_KMSKey.
    * Modified cmdlet New-TRSVocabulary: added parameters EncryptionConfiguration_KMSEncryptionContext and EncryptionConfiguration_KMSKey.
    * Modified cmdlet New-TRSVocabularyFilter: added parameters EncryptionConfiguration_KMSEncryptionContext and EncryptionConfiguration_KMSKey.
    * Modified cmdlet Update-TRSVocabulary: added parameters EncryptionConfiguration_KMSEncryptionContext and EncryptionConfiguration_KMSKey.
    * Modified cmdlet Update-TRSVocabularyFilter: added parameters EncryptionConfiguration_KMSEncryptionContext and EncryptionConfiguration_KMSKey.

### 5.0.301 (2026-09-17 19:23Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.336.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACBatchEvaluation: added parameter DataSourceConfig_CloudWatchLogs_FilterConfig_SessionTraceId.
  * Amazon End User Messaging Social
    * Added cmdlet Get-SOCIALWhatsAppCallPermission leveraging the GetWhatsAppCallPermission service API.
    * Added cmdlet Send-SOCIALWhatsAppCallEvent leveraging the SendWhatsAppCallEvent service API.
    * Added cmdlet Update-SOCIALLinkedWhatsAppBusinessAccountPhoneNumber leveraging the UpdateLinkedWhatsAppBusinessAccountPhoneNumber service API.
  * Amazon IoT Wireless
    * Modified cmdlet Get-IOTWPositionEstimate: added parameters GnssMultiFrame_AssistAltitude, GnssMultiFrame_AssistPosition, GnssMultiFrame_Capture, GnssMultiFrame_CaptureTimeAccuracy and GnssMultiFrame_Use2DSolver.
  * Amazon Simple Email Service V2 (SES V2)
    * Modified cmdlet New-SES2ExportJob: added parameters ExportDataSource_MessageInsightsDataSource_Exclude_TenantName and ExportDataSource_MessageInsightsDataSource_Include_TenantName.
  * Amazon User Notifications
    * Added cmdlet Update-UNOManagedNotificationChannelAssociation leveraging the UpdateManagedNotificationChannelAssociation service API.
    * Modified cmdlet Add-UNOManagedNotificationAccountContact: added parameter IsSensitiveEventsSubscribed.
    * Modified cmdlet Add-UNOManagedNotificationAdditionalChannel: added parameter IsSensitiveEventsSubscribed.
    * Modified cmdlet Get-UNOManagedNotificationEventList: added parameter IncludeSensitiveEvent.
  * Amazon VPC Lattice
    * Modified cmdlet New-VPCLResourceConfiguration: added parameter ResourceConfigurationDefinition_CidrResource_CidrRange.
    * Modified cmdlet Update-VPCLResourceConfiguration: added parameter ResourceConfigurationDefinition_CidrResource_CidrRange.

### 5.0.300 (2026-09-16 19:40Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.335.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Customer Profiles
    * Added cmdlet Search-CPFRecommendation leveraging the SearchRecommendations service API.
  * Amazon Elastic Beanstalk
    * Modified cmdlet New-EBApplicationVersion: added parameters ImageConfiguration_Build_Architecture, ImageConfiguration_Build_Buildpack, ImageConfiguration_Build_CodeBuildServiceRole, ImageConfiguration_Build_ComputeType, ImageConfiguration_Build_DockerfileLocation, ImageConfiguration_Build_TimeoutInMinute, ImageConfiguration_Build_Type and ImageConfiguration_Source_Uri.
  * Amazon Marketplace Catalog Service
    * Modified cmdlet Get-MCATEntityList: added parameters EntityTypeFilters_ResaleAuthorizationFilters_IssuerAccountId_ValueList and EntityTypeFilters_ResaleAuthorizationFilters_SourceAuthorization_ValueList.
  * Amazon Resilience Hub V2
    * Added cmdlet Get-RH2DependencyInsight leveraging the GetDependencyInsights service API.
    * Added cmdlet Get-RH2PolicyEventList leveraging the ListPolicyEvents service API.
    * Added cmdlet Start-RH2DependencyInsight leveraging the StartDependencyInsights service API.
    * Modified cmdlet Get-RH2PolicyList: added parameter AccountId.
    * Modified cmdlet New-RH2Policy: added parameter SharingEnabled.
    * Modified cmdlet Update-RH2Policy: added parameter SharingEnabled.

### 5.0.299 (2026-09-15 19:06Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.334.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCAgentRuntime: added parameter PlatformVersion.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter PlatformVersion.
  * Amazon Direct Connect
    * Added cmdlet Add-DCConnectionsToResiliencyGroup leveraging the AssociateConnectionsToResiliencyGroup service API.
    * Added cmdlet Get-DCResiliencyGroup leveraging the GetResiliencyGroup service API.
    * Added cmdlet Get-DCResiliencyGroupAssociationList leveraging the ListResiliencyGroupAssociations service API.
    * Added cmdlet Get-DCResiliencyGroupList leveraging the ListResiliencyGroups service API.
    * Added cmdlet New-DCResiliencyGroup leveraging the CreateResiliencyGroup service API.
    * Added cmdlet Remove-DCConnectionsFromResiliencyGroup leveraging the DisassociateConnectionsFromResiliencyGroup service API.
    * Added cmdlet Remove-DCResiliencyGroup leveraging the DeleteResiliencyGroup service API.
    * Added cmdlet Update-DCConnectionsBillingMode leveraging the UpdateConnectionsBillingMode service API.
    * Added cmdlet Update-DCResiliencyGroup leveraging the UpdateResiliencyGroup service API.
    * Modified cmdlet New-DCConnection: added parameter BillingMode.
    * Modified cmdlet New-DCLag: added parameter BillingMode.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRServer: added parameter ProtocolDetails_ProxyConfig_SftpMode.
    * Modified cmdlet Update-TFRServer: added parameter ProtocolDetails_ProxyConfig_SftpMode.

### 5.0.298 (2026-09-14 19:56Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.333.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSBillingConductor
    * Modified cmdlet New-ABCPricingRule: added parameter Tiering_CustomTier.
    * Modified cmdlet Update-ABCPricingRule: added parameter Tiering_CustomTier.
  * Amazon EC2 Image Builder
    * Modified cmdlet New-EC2IBContainerRecipe: added parameter DryRun.
    * Modified cmdlet New-EC2IBDistributionConfiguration: added parameter DryRun.
    * Modified cmdlet New-EC2IBImagePipeline: added parameter DryRun.
    * Modified cmdlet New-EC2IBImageRecipe: added parameter DryRun.
    * Modified cmdlet New-EC2IBInfrastructureConfiguration: added parameter DryRun.
    * Modified cmdlet New-EC2IBLifecyclePolicy: added parameter DryRun.
  * Amazon Glue
    * Added cmdlet Get-GLUEIntegrationTablePropertyList leveraging the ListIntegrationTableProperties service API.
    * Modified cmdlet New-GLUEIntegrationTableProperty: added parameter TargetTableConfig_IntegrationArn.
    * Modified cmdlet Update-GLUEIntegrationTableProperty: added parameter TargetTableConfig_IntegrationArn.
  * Amazon Security Token Service
    * Modified cmdlet Get-STSFederationToken: added parameter MinimumSessionTokenSize.
    * Modified cmdlet Get-STSSessionToken: added parameter MinimumSessionTokenSize.
    * Modified cmdlet Use-STSRole: added parameter MinimumSessionTokenSize.
    * Modified cmdlet Use-STSRoot: added parameter MinimumSessionTokenSize.

### 5.0.297 (2026-09-11 19:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.332.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Batch
    * Added cmdlet Remove-BATJobCollection leveraging the TerminateJobs service API.
    * Added cmdlet Stop-BATJobCollection leveraging the CancelJobs service API.
    * Added cmdlet Stop-BATServiceJobCollection leveraging the TerminateServiceJobs service API.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSExpressGatewayService: added parameter CpuArchitecture.
    * Modified cmdlet Update-ECSExpressGatewayService: added parameter CpuArchitecture.
  * Amazon Invoicing
    * Added cmdlet Get-INVProcurementPortalList leveraging the ListProcurementPortals service API.
    * Added cmdlet Get-INVProcurementPortalSupplierList leveraging the ListProcurementPortalSuppliers service API.
  * Amazon Lightsail
    * Modified cmdlet New-LSDistribution: added parameters CustomErrorResponse, DefaultRootObject and EnablePrivateOriginAccess.
    * Modified cmdlet Update-LSDistribution: added parameters CustomErrorResponse, DefaultRootObject and EnablePrivateOriginAccess.

### 5.0.296 (2026-09-10 19:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.331.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agents for Amazon Bedrock
    * Modified cmdlet New-AABKnowledgeBase: added parameters KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_ModelConfiguration, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_SupplementalDataStorageConfiguration_StorageLocation and KnowledgeBaseConfiguration_VectorKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_ModelConfiguration.
    * Modified cmdlet Update-AABKnowledgeBase: added parameters KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_ModelConfiguration, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_SupplementalDataStorageConfiguration_StorageLocation and KnowledgeBaseConfiguration_VectorKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_ModelConfiguration.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2Image: added parameter BootModeOverride.
  * Amazon Resilience Hub V2
    * Added cmdlet Get-RH2TestRunDependencyList leveraging the ListTestRunDependencies service API.
    * Added cmdlet Get-RH2TestRunSourceEventList leveraging the ListTestRunSourceEvents service API.
    * Modified cmdlet New-RH2InputSource: added parameters ResourceConfiguration_Eks_LabelSelector_MatchExpression and ResourceConfiguration_Eks_LabelSelector_MatchLabel.
  * Amazon RTBFabric
    * Modified cmdlet New-RTBResponderGateway: added parameter ClientRoutingPolicy.
    * Modified cmdlet Update-RTBResponderGateway: added parameter ClientRoutingPolicy.
  * Amazon SageMaker Service
    * Added cmdlet Mount-SMClusterNodeNetworkInterface leveraging the AttachClusterNodeNetworkInterface service API.

### 5.0.295 (2026-09-09 19:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.330.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Get-CONNEvaluationFormAIVersionList leveraging the ListEvaluationFormAIVersions service API.
    * Modified cmdlet New-CONNEvaluationForm: added parameter AIVersion.
    * Modified cmdlet Update-CONNEvaluationForm: added parameter AIVersion.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Copy-EC2Volume: added parameters Encrypted and KmsKeyId.
  * Amazon Elemental Inference
    * Added cmdlet Get-EMIFeedPolicy leveraging the GetFeedPolicy service API.
    * Added cmdlet Remove-EMIFeedPolicy leveraging the DeleteFeedPolicy service API.
    * Added cmdlet Write-EMIFeedPolicy leveraging the PutFeedPolicy service API.
  * Amazon Elemental MediaLive
    * Modified cmdlet New-EMLChannel: added parameter InferenceSettings_EnrichmentMethod.
    * Modified cmdlet Update-EMLChannel: added parameter InferenceSettings_EnrichmentMethod.
  * Amazon Elemental MediaPackage v2
    * Modified cmdlet New-MPV2Channel: added parameters MultiviewConfiguration_AvailableLayout and MultiviewConfiguration_AvailableSource.
    * Modified cmdlet Update-MPV2Channel: added parameters MultiviewConfiguration_AvailableLayout and MultiviewConfiguration_AvailableSource.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Write-EMTFunction: added parameters AwsServiceRequestConfiguration_Body, AwsServiceRequestConfiguration_Header, AwsServiceRequestConfiguration_MethodType, AwsServiceRequestConfiguration_Output, AwsServiceRequestConfiguration_RequestTimeoutMillisecond, AwsServiceRequestConfiguration_Runtime, AwsServiceRequestConfiguration_TargetRegion, AwsServiceRequestConfiguration_TargetService and AwsServiceRequestConfiguration_Url.
  * Amazon Parallel Computing Service
    * Modified cmdlet New-PCSComputeNodeGroup: added parameter SlurmConfiguration_GresCustomSetting.
    * Modified cmdlet Update-PCSComputeNodeGroup: added parameter SlurmConfiguration_GresCustomSetting.

### 5.0.294 (2026-09-08 19:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.329.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Application Migration Service
    * Modified cmdlet New-MGNLaunchConfigurationTemplate: added parameters LargeVolumeConf_DeleteOnTermination, LargeVolumeConf_VolumeInitializationRate, SmallVolumeConf_DeleteOnTermination and SmallVolumeConf_VolumeInitializationRate.
    * Modified cmdlet Update-MGNLaunchConfigurationTemplate: added parameters LargeVolumeConf_DeleteOnTermination, LargeVolumeConf_VolumeInitializationRate, SmallVolumeConf_DeleteOnTermination and SmallVolumeConf_VolumeInitializationRate.
  * Amazon CloudTrail
    * Modified cmdlet New-CTTrail: added parameter RecursiveLogging.
    * Modified cmdlet Update-CTTrail: added parameter RecursiveLogging.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRun: added parameter SessionPolicy.
    * Modified cmdlet Start-OMICSRunBatch: added parameter DefaultRunSetting_SessionPolicy.
  * Amazon Pinpoint SMS Voice V2
    * Added cmdlet Get-SMSVAvailablePhoneNumberList leveraging the ListAvailablePhoneNumbers service API.
    * Modified cmdlet New-SMSVPhoneNumber: added parameter NumberPreference.
  * Amazon S3 Control
    * Modified cmdlet New-S3CJob: added parameters Operation_S3PutObjectCopy_AnnotationDirective, Operation_S3PutObjectCopy_ObjectLockEventHold, Operation_S3PutObjectCopy_ObjectLockEventHoldDuration_Day, Operation_S3PutObjectCopy_ObjectLockEventHoldDuration_Year, Operation_S3PutObjectRetention_Retention_EventHold, Operation_S3PutObjectRetention_Retention_EventHoldDuration_Day and Operation_S3PutObjectRetention_Retention_EventHoldDuration_Year.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMProcessingJob: added parameters ProcessingResources_ClusterConfig_InstancePreference, ProcessingResources_ClusterConfig_SelectedInstanceCount and ProcessingResources_ClusterConfig_SelectedInstanceType.
  * Amazon Simple Storage Service (S3)
    * Modified cmdlet Write-S3ObjectLockConfiguration: added parameters ObjectLockConfiguration_Rule_DefaultRetention_DefaultEventHold_Day and ObjectLockConfiguration_Rule_DefaultRetention_DefaultEventHold_Year.
    * Modified cmdlet Write-S3ObjectRetention: added parameters Retention_EventHold, Retention_EventHoldDuration_Day and Retention_EventHoldDuration_Year.

### 5.0.293 (2026-09-04 19:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.328.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Test-EC2SecurityGroupQuotasForInterface leveraging the ValidateSecurityGroupQuotasForInterface service API.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Set-EMTPlaybackConfiguration: added parameters YieldOptimizationConfiguration_MinimumUnfilledDuration, YieldOptimizationConfiguration_OpenRtbTemplate, YieldOptimizationConfiguration_PublisherId and YieldOptimizationConfiguration_Region.
    * Modified cmdlet Write-EMTFunction: added parameters VastRequestConfiguration_Body, VastRequestConfiguration_Header, VastRequestConfiguration_MethodType, VastRequestConfiguration_Output, VastRequestConfiguration_RequestTimeoutMillisecond, VastRequestConfiguration_Runtime and VastRequestConfiguration_Url.

### 5.0.292 (2026-09-03 19:11Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.327.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCConsentPortal leveraging the GetConsentPortal service API.
    * Added cmdlet Get-BACCConsentPortalList leveraging the ListConsentPortals service API.
    * Added cmdlet New-BACCConsentPortal leveraging the CreateConsentPortal service API.
    * Added cmdlet Remove-BACCConsentPortal leveraging the DeleteConsentPortal service API.
    * Added cmdlet Update-BACCConsentPortal leveraging the UpdateConsentPortal service API.
    * Modified cmdlet New-BACCOnlineEvaluationConfig: added parameters DataSourceConfig_CloudWatchLogs_LogGroupNamePrefix, OutputConfig_CloudWatchConfig_LogGroupName, OutputConfig_CloudWatchConfig_MetricsNamespace and OutputConfig_CloudWatchConfig_ResultDestination.
    * Modified cmdlet Update-BACCOnlineEvaluationConfig: added parameters DataSourceConfig_CloudWatchLogs_LogGroupNamePrefix, OutputConfig_CloudWatchConfig_LogGroupName, OutputConfig_CloudWatchConfig_MetricsNamespace and OutputConfig_CloudWatchConfig_ResultDestination.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACBatchEvaluation: added parameters DataSourceConfig_CloudWatchLogs_LogGroupNamePrefix, OutputConfig_CloudWatchConfig_LogGroupName, OutputConfig_CloudWatchConfig_LogStreamName, OutputConfig_CloudWatchConfig_MetricsNamespace and OutputConfig_CloudWatchConfig_ResultDestination.
  * Amazon Connect Service
    * Modified cmdlet New-CONNRule: added parameters PreEvaluationFilters_AndCondition and Tag.
    * Modified cmdlet Update-CONNRule: added parameter PreEvaluationFilters_AndCondition.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSDaemon: added parameter Critical.
    * Modified cmdlet Update-ECSDaemon: added parameter Critical.
  * Amazon Elastic VMware Service
    * Added cmdlet Get-EVSAccountSetting leveraging the GetAccountSettings service API.
    * Added cmdlet Write-EVSAccountSetting leveraging the PutAccountSettings service API.
  * Amazon End User Messaging Social
    * Added cmdlet Get-SOCIALWhatsAppBusinessPublicKey leveraging the GetWhatsAppBusinessPublicKey service API.
    * Added cmdlet Write-SOCIALWhatsAppBusinessPublicKey leveraging the PutWhatsAppBusinessPublicKey service API.
    * Modified cmdlet New-SOCIALWhatsAppFlow: added parameter EndpointUri.
    * Modified cmdlet Update-SOCIALWhatsAppFlow: added parameters EndpointUri and MetaAppId.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRConnector: added parameter SftpConfig_OrderedUserSecretVersionStage.
    * Modified cmdlet Update-TFRConnector: added parameter SftpConfig_OrderedUserSecretVersionStage.

### 5.0.291 (2026-09-02 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.326.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppIntegrations Service
    * Modified cmdlet Remove-AISApplication: added parameter ForceRemove.
  * Amazon Application Migration Service
    * Modified cmdlet New-MGNNetworkMigrationDefinition: added parameters CidrMapping and VpcProvisioningStrategy.
    * Modified cmdlet Update-MGNNetworkMigrationDefinition: added parameters CidrMapping and VpcProvisioningStrategy.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2InterruptibleCapacityReservationAllocation: added parameter ZeroSizePreference.
    * Modified cmdlet Update-EC2InterruptibleCapacityReservationAllocation: added parameter ZeroSizePreference.
  * Amazon Oracle Database@Amazon Web Services
    * Added cmdlet Get-ODBFlexComponentList leveraging the ListFlexComponents service API.
  * Amazon SageMaker Feature Store Runtime
    * Added cmdlet Update-SMFSRecord leveraging the UpdateRecord service API.
  * Amazon SageMaker Service
    * Modified cmdlet Update-SMFeatureGroup: added parameter OnlineStoreConfig_StorageType.

### 5.0.290 (2026-09-01 19:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.325.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon GuardDuty
    * Added cmdlet Get-GDCustomDetectionRule leveraging the GetCustomDetectionRule service API.
    * Added cmdlet Get-GDCustomDetectionRuleAssociation leveraging the GetCustomDetectionRuleAssociation service API.
    * Added cmdlet Get-GDCustomDetectionRuleAssociationList leveraging the ListCustomDetectionRuleAssociations service API.
    * Added cmdlet Get-GDCustomDetectionRuleList leveraging the ListCustomDetectionRules service API.
    * Added cmdlet Get-GDCustomDetectionRuleOrgConfiguration leveraging the GetCustomDetectionRuleOrgConfiguration service API.
    * Added cmdlet Get-GDCustomDetectionRuleOrgConfigurationList leveraging the ListCustomDetectionRuleOrgConfigurations service API.
    * Added cmdlet New-GDCustomDetectionRuleAssociation leveraging the CreateCustomDetectionRuleAssociation service API.
    * Added cmdlet New-GDCustomDetectionRuleOrgConfiguration leveraging the CreateCustomDetectionRuleOrgConfiguration service API.
    * Added cmdlet Remove-GDCustomDetectionRuleAssociation leveraging the DeleteCustomDetectionRuleAssociation service API.
    * Added cmdlet Remove-GDCustomDetectionRuleOrgConfiguration leveraging the DeleteCustomDetectionRuleOrgConfiguration service API.
    * Added cmdlet Update-GDCustomDetectionRuleAssociation leveraging the UpdateCustomDetectionRuleAssociation service API.
    * Added cmdlet Update-GDCustomDetectionRuleOrgConfiguration leveraging the UpdateCustomDetectionRuleOrgConfiguration service API.
  * Amazon IoT SiteWise
    * Modified cmdlet New-IOTSWTask: added parameters TaskConfiguration_ContainerTaskConfiguration_EphemeralStorageConfiguration_StorageClass, TaskConfiguration_ContainerTaskConfiguration_EphemeralStorageConfiguration_StorageSizeInGiB and TaskConfiguration_ContainerTaskConfiguration_Mount.
    * Modified cmdlet Start-IOTSWPipelineExecution: added parameter ExecutionMountOverrides_ComputeNode.
    * Modified cmdlet Update-IOTSWTask: added parameters TaskConfiguration_ContainerTaskConfiguration_EphemeralStorageConfiguration_StorageClass, TaskConfiguration_ContainerTaskConfiguration_EphemeralStorageConfiguration_StorageSizeInGiB and TaskConfiguration_ContainerTaskConfiguration_Mount.
  * Amazon Kinesis
    * Modified cmdlet Write-KINRecord: added parameter DryRun.
    * Modified cmdlet Get-KINRecord: added parameter DryRun.
    * Modified cmdlet Get-KINShardIterator: added parameter DryRun.
    * Modified cmdlet Write-KINMultipleRecord: added parameter DryRun.
  * Amazon Lightsail
    * Added cmdlet Get-LSProfile leveraging the GetProfile service API.
  * Amazon Simple Email Service V2 (SES V2)
    * Added cmdlet Add-SES2EmailIdentityCertificate leveraging the AssociateEmailIdentityCertificate service API.
    * Added cmdlet Get-SES2EmailIdentityCertificateList leveraging the ListEmailIdentityCertificates service API.
    * Added cmdlet Remove-SES2EmailIdentityCertificate leveraging the DisassociateEmailIdentityCertificate service API.
    * Added cmdlet Update-SES2ConfigurationSet leveraging the UpdateConfigurationSet service API.
    * Modified cmdlet New-SES2ConfigurationSet: added parameters MessageSecurityOptions_SigningScheme_DefaultScheme and MessageSecurityOptions_SigningScheme_SmimeScheme_SignatureFormat.
  * Amazon Tax Settings
    * Modified cmdlet Write-TSATaxRegistration: added parameters TaxRegistrationEntry_AdditionalTaxInformation_FranceAdditionalInfo_EInvoiceRoutingCode and TaxRegistrationEntry_AdditionalTaxInformation_MonacoAdditionalInfo_BusinessNumber.
    * Modified cmdlet Write-TSATaxRegistrationBatch: added parameters TaxRegistrationEntry_AdditionalTaxInformation_FranceAdditionalInfo_EInvoiceRoutingCode and TaxRegistrationEntry_AdditionalTaxInformation_MonacoAdditionalInfo_BusinessNumber.

### 5.0.289 (2026-08-31 23:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.324.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.288 (2026-08-31 19:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.323.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * 
    * Added cmdlet Dismount-S3PSDrive.
    * Added cmdlet Mount-S3PSDrive.
  * Amazon Agent Registry Control
    * Modified cmdlet New-AGRCRegistry: added parameters AutoDetectionConfiguration_Enabled, AutoDetectionConfiguration_Scope and EncryptionConfiguration_KmsKeyArn.
    * Modified cmdlet New-AGRCRegistryRecord: added parameters Descriptors_Agui_Source_FromUrl_CredentialProviderConfiguration, Descriptors_Agui_Source_FromUrl_Url, Descriptors_Http_Source_FromUrl_CredentialProviderConfiguration, Descriptors_Http_Source_FromUrl_Url and Provenance.
    * Modified cmdlet Update-AGRCRegistry: added parameters AutoDetectionConfiguration_OptionalValue_Enabled and AutoDetectionConfiguration_OptionalValue_Scope.
    * Modified cmdlet Update-AGRCRegistryRecord: added parameters Descriptors_OptionalValue_Agui_OptionalValue_Source_OptionalValue_FromUrl_CredentialProviderConfiguration, Descriptors_OptionalValue_Agui_OptionalValue_Source_OptionalValue_FromUrl_Url, Descriptors_OptionalValue_Http_OptionalValue_Source_OptionalValue_FromUrl_CredentialProviderConfiguration, Descriptors_OptionalValue_Http_OptionalValue_Source_OptionalValue_FromUrl_Url and Provenance.
  * Amazon Connect Customer Profiles
    * Added cmdlet Add-CPFStreamForSegment leveraging the AssociateStreamForSegments service API.
    * Added cmdlet Get-CPFSegmentSubscription leveraging the GetSegmentSubscription service API.
    * Added cmdlet Get-CPFSegmentSubscriptionEventList leveraging the ListSegmentSubscriptionEvents service API.
    * Added cmdlet Get-CPFStreamForSegment leveraging the GetStreamForSegments service API.
    * Added cmdlet Remove-CPFSegmentSubscription leveraging the DeleteSegmentSubscription service API.
    * Added cmdlet Remove-CPFStreamForSegment leveraging the DisassociateStreamForSegments service API.
    * Added cmdlet Write-CPFSegmentSubscription leveraging the PutSegmentSubscription service API.
  * Amazon Connect Service
    * Added cmdlet Get-CONNCrossRegionRouting leveraging the GetCrossRegionRouting service API.
    * Added cmdlet Update-CONNCrossRegionRouting leveraging the UpdateCrossRegionRouting service API.
  * Amazon DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Slack_Bidirectional_Enabled and Configuration_Slack_Bidirectional_RoleArn.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Slack_Bidirectional_Enabled and Configuration_Slack_Bidirectional_RoleArn.
  * Amazon Kinesis
    * Added cmdlet Get-KINChannelDetail leveraging the DescribeChannel service API.
    * Added cmdlet Get-KINChannelList leveraging the ListChannels service API.
    * Added cmdlet New-KINChannel leveraging the CreateChannel service API.
    * Added cmdlet Remove-KINChannel leveraging the DeleteChannel service API.
    * Added cmdlet Update-KINChannel leveraging the UpdateChannel service API.
  * Amazon Managed Streaming for Kafka Connect
    * Added cmdlet Restart-MSKCConnector leveraging the RestartConnector service API.
  * Amazon QuickSight
    * Added cmdlet Get-QSAppDetail leveraging the DescribeApp service API.
    * Added cmdlet Get-QSAppList leveraging the ListApps service API.
    * Added cmdlet Get-QSAppPermissionDetail leveraging the DescribeAppPermissions service API.
    * Added cmdlet Remove-QSApp leveraging the DeleteApp service API.
    * Added cmdlet Search-QSApp leveraging the SearchApps service API.
    * Added cmdlet Update-QSAppPermission leveraging the UpdateAppPermissions service API.
  * Amazon Support
    * Added cmdlet Complete-ASAAttachmentUpload leveraging the CompleteAttachmentUpload service API.
    * Added cmdlet Get-ASAAttachmentDownloadLink leveraging the GetAttachmentDownloadLink service API.
    * Added cmdlet Get-ASAAttachmentUploadLink leveraging the GetAttachmentUploadLinks service API.
    * Added cmdlet Get-ASAAttachmentUploadStatusDetail leveraging the DescribeAttachmentUploadStatus service API.
    * Modified cmdlet Add-ASAAttachmentsToSet: added parameter DryRun.
    * Modified cmdlet Add-ASACommunicationToCase: added parameters DryRun and UploadId.
    * Modified cmdlet Get-ASAAttachment: added parameter DryRun.
    * Modified cmdlet Get-ASACase: added parameter DryRun.
    * Modified cmdlet Get-ASACommunication: added parameter DryRun.
    * Modified cmdlet Get-ASACreateCaseOption: added parameter DryRun.
    * Modified cmdlet Get-ASAService: added parameter DryRun.
    * Modified cmdlet Get-ASASeverityLevel: added parameter DryRun.
    * Modified cmdlet Get-ASASupportedLanguage: added parameter DryRun.
    * Modified cmdlet New-ASACase: added parameters DryRun and UploadId.
    * Modified cmdlet Resolve-ASACase: added parameter DryRun.
  * Amazon Workspaces Instances
    * Modified cmdlet New-WKSIWorkspaceInstance: added parameter ManagedInstance_CpuOptions_NestedVirtualization.

### 5.0.287 (2026-08-28 19:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.322.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agents for Amazon Bedrock
    * Modified cmdlet New-AABDataSource: added parameters DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Daily, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Monthly_DayOfMonth_DayNumber, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Monthly_DayOfMonth_LastDayOfMonth and DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Weekly_DayOfWeek.
    * Modified cmdlet Update-AABDataSource: added parameters DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Daily, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Monthly_DayOfMonth_DayNumber, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Monthly_DayOfMonth_LastDayOfMonth and DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_SyncSchedule_Weekly_DayOfWeek.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Start-BACIngestion leveraging the IngestData service API.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPClientToken leveraging the GetClientToken service API.
    * Added cmdlet Get-CGIPTermsByClientDetail leveraging the DescribeTermsByClient service API.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSService: added parameters DeploymentConfiguration_EarlySuccessCriteria_Enable, DeploymentConfiguration_EarlySuccessCriteria_HealthyPercent and DeploymentConfiguration_EarlySuccessCriteria_SourceServiceRevisionCleanup.
    * Modified cmdlet Update-ECSService: added parameters DeploymentConfiguration_EarlySuccessCriteria_Enable, DeploymentConfiguration_EarlySuccessCriteria_HealthyPercent and DeploymentConfiguration_EarlySuccessCriteria_SourceServiceRevisionCleanup.
  * Amazon HealthLake
    * Added cmdlet Restore-AHLFHIRDatastore leveraging the RestoreFHIRDatastore service API.
    * Modified cmdlet New-AHLFHIRDatastore: added parameters BackupConfiguration_BackupTagsEnabled, BackupConfiguration_BackupType, BackupConfiguration_RetentionPeriodInDay and BackupConfiguration_Status.
    * Modified cmdlet Update-AHLFHIRDatastore: added parameters BackupConfiguration_BackupTagsEnabled, BackupConfiguration_BackupType, BackupConfiguration_RetentionPeriodInDay and BackupConfiguration_Status.

### 5.0.286 (2026-08-27 19:54Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.321.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CodeDeploy
    * Modified cmdlet New-CDDeployment: added parameter DeploymentMode.
  * Amazon Cognito Identity Provider
    * Added cmdlet Remove-CGIPAdminSoftwareToken leveraging the AdminDeleteSoftwareToken service API.
  * Amazon DataZone
    * Modified cmdlet Remove-DZDomain: added parameter CascadeDelete.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Set-EC2ImageInstanceTypeSpecification leveraging the ReplaceImageInstanceTypeSpecification service API.

### 5.0.285 (2026-08-26 19:30Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.320.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.284 (2026-08-25 20:21Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.319.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DevOps Agent Service
    * Added cmdlet Update-DOPSApprovalAction leveraging the UpdateApprovalAction service API.
    * [Breaking Change] Modified cmdlet Add-DOPSService: removed parameter Configuration_Mcpserverdatadog; added parameters Configuration_Aws_AgentElevatedRoleArn, Configuration_Aws_AgentElevatedRoleArnStatus, Configuration_Mcpserver_ToolDetail, Configuration_Mcpserverdatadog_EnabledElevatedTool, Configuration_Mcpservergrafana_EnabledElevatedTool, Configuration_Mcpserversigv4_ToolDetail, Configuration_SourceAws_AgentElevatedRoleArn and Configuration_SourceAws_AgentElevatedRoleArnStatus.
    * Modified cmdlet New-DOPSAgentSpace: added parameter Preference.
    * Modified cmdlet Send-DOPSMessage: added parameters Context_ApprovalAction_Action, Context_ApprovalAction_ApprovalId, Context_ApprovalAction_ButtonText, Context_ApprovalAction_InterruptId, Context_ApprovalAction_ToolUseId and ModelTier.
    * Modified cmdlet Update-DOPSAgentSpace: added parameter Preference.
    * [Breaking Change] Modified cmdlet Update-DOPSAssociation: removed parameter Configuration_Mcpserverdatadog; added parameters Configuration_Aws_AgentElevatedRoleArn, Configuration_Aws_AgentElevatedRoleArnStatus, Configuration_Mcpserver_ToolDetail, Configuration_Mcpserverdatadog_EnabledElevatedTool, Configuration_Mcpservergrafana_EnabledElevatedTool, Configuration_Mcpserversigv4_ToolDetail, Configuration_SourceAws_AgentElevatedRoleArn and Configuration_SourceAws_AgentElevatedRoleArnStatus.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2Fleet: added parameters ReservedCapacityOptions_AllocationStrategy, ReservedCapacityOptions_CapacityReservationTarget_CapacityReservationId, ReservedCapacityOptions_CapacityReservationTarget_CapacityReservationResourceGroupArn and ReservedCapacityOptions_ReservedCapacityFallbackOptions_MarketType.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSCluster: added parameter KubeControllerManagerConfig_PodGcControllerConfig_TerminatedPodGcThreshold.
    * Modified cmdlet Update-EKSClusterConfig: added parameter KubeControllerManagerConfig_PodGcControllerConfig_TerminatedPodGcThreshold.
  * Amazon IAM Toolbox (Preview). Added cmdlets to support the service. Cmdlets for the service have the noun prefix IAMTB and can be listed using the command 'Get-AWSCmdletName -Service IAMTB'.
  * Amazon IoT
    * Modified cmdlet New-IOTTopicRule: added parameters TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_BatchAcrossTopic, TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_MaxBatchOpenMs, TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_MaxBatchSize, TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_MaxBatchSizeByte, TopicRulePayload_ErrorAction_InfluxDB_DatabaseName, TopicRulePayload_ErrorAction_InfluxDB_DestinationArn, TopicRulePayload_ErrorAction_InfluxDB_Organization, TopicRulePayload_ErrorAction_InfluxDB_RoleArn, TopicRulePayload_ErrorAction_InfluxDB_TableName, TopicRulePayload_ErrorAction_InfluxDB_Tag and TopicRulePayload_ErrorAction_InfluxDB_TimestampUnit.
    * Modified cmdlet New-IOTTopicRuleDestination: added parameters DestinationConfiguration_InfluxDBConfiguration_Endpoint, DestinationConfiguration_InfluxDBConfiguration_InfluxDBVersion, DestinationConfiguration_InfluxDBConfiguration_SecretId, DestinationConfiguration_InfluxDBConfiguration_SecretKey and DestinationConfiguration_InfluxDBConfiguration_SecretType.
    * Modified cmdlet Set-IOTTopicRule: added parameters TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_BatchAcrossTopic, TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_MaxBatchOpenMs, TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_MaxBatchSize, TopicRulePayload_ErrorAction_InfluxDB_BatchConfig_MaxBatchSizeByte, TopicRulePayload_ErrorAction_InfluxDB_DatabaseName, TopicRulePayload_ErrorAction_InfluxDB_DestinationArn, TopicRulePayload_ErrorAction_InfluxDB_Organization, TopicRulePayload_ErrorAction_InfluxDB_RoleArn, TopicRulePayload_ErrorAction_InfluxDB_TableName, TopicRulePayload_ErrorAction_InfluxDB_Tag and TopicRulePayload_ErrorAction_InfluxDB_TimestampUnit.

### 5.0.283 (2026-08-24 19:21Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.318.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elemental Inference
    * Added cmdlet Get-EMIFixture leveraging the GetFixture service API.
  * Amazon Security Agent
    * Modified cmdlet New-SECAGCodeReview: added parameter Assets_TrustedCaCertificate.
    * Modified cmdlet New-SECAGPentest: added parameter Assets_TrustedCaCertificate.
    * Modified cmdlet New-SECAGThreatModel: added parameter Assets_TrustedCaCertificate.
    * Modified cmdlet Update-SECAGCodeReview: added parameter Assets_TrustedCaCertificate.
    * Modified cmdlet Update-SECAGPentest: added parameter Assets_TrustedCaCertificate.
    * Modified cmdlet Update-SECAGThreatModel: added parameter Assets_TrustedCaCertificate.

### 5.0.282 (2026-08-21 19:24Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.317.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSAccountUXSetting
    * [Breaking Change] Modified cmdlet Get-UXCServiceList: removed parameter MaxResult; added parameter MaxResult.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameters TargetConfiguration_Http_Passthrough_StaticQueryParameter, TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution and TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier.
    * Modified cmdlet Update-BACCGatewayTarget: added parameters TargetConfiguration_Http_Passthrough_StaticQueryParameter, TargetConfiguration_Http_Passthrough_StaticQueryParameterConflictResolution and TargetConfiguration_Http_Passthrough_StickinessConfiguration_CompositeIdentifier.
  * Amazon CloudWatch
    * Modified cmdlet Write-CWLogAlarm: added parameters WarmUpConfiguration_OnlyStartEvaluatingAfterWarmUpPeriodEnd and WarmUpConfiguration_WarmUpPeriodDurationInMinute.
    * Modified cmdlet Write-CWMetricAlarm: added parameters WarmUpConfiguration_OnlyStartEvaluatingAfterWarmUpPeriodEnd and WarmUpConfiguration_WarmUpPeriodDurationInMinute.
  * Amazon Device Farm
    * Modified cmdlet New-DFRemoteAccessSession: added parameter Configuration_Parameter.

### 5.0.281 (2026-08-20 19:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.316.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Batch
    * Modified cmdlet New-BATComputeEnvironment: added parameters ComputeResources_CapacityTag, ComputeResources_ManagedInstancesProvider_InfrastructureOptimization_ScaleInAfter, ComputeResources_ManagedInstancesProvider_InfrastructureRoleArn, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_CapacityOptionType, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationGroupArn, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationPreference, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_Ec2InstanceProfileArn, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_FipsEnabled, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_InstanceMetadataTagsPropagation, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_InstanceRequirements_AllowedInstanceType, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_LocalStorageConfiguration_UseLocalStorage, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_Monitoring, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_NetworkConfiguration_SecurityGroup, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_NetworkConfiguration_Subnet, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_StorageSizeGiB and ComputeResources_ManagedInstancesProvider_PropagateTag.
    * Modified cmdlet Update-BATComputeEnvironment: added parameters ComputeResources_CapacityTag, ComputeResources_ManagedInstancesProvider_InfrastructureOptimization_ScaleInAfter, ComputeResources_ManagedInstancesProvider_InfrastructureRoleArn, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationGroupArn, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationPreference, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_Ec2InstanceProfileArn, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_InstanceMetadataTagsPropagation, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_InstanceRequirements_AllowedInstanceType, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_LocalStorageConfiguration_UseLocalStorage, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_Monitoring, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_NetworkConfiguration_SecurityGroup, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_NetworkConfiguration_Subnet, ComputeResources_ManagedInstancesProvider_InstanceLaunchTemplate_StorageConfiguration_StorageSizeGiB and ComputeResources_ManagedInstancesProvider_PropagateTag.
  * Amazon Direct Connect
    * Modified cmdlet New-DCPrivateVirtualInterface: added parameters NewPrivateVirtualInterface_PrefixPoolAllocatedCountIpv4 and NewPrivateVirtualInterface_PrefixPoolAllocatedCountIpv6.
    * Modified cmdlet New-DCTransitVirtualInterface: added parameters NewTransitVirtualInterface_PrefixPoolAllocatedCountIpv4 and NewTransitVirtualInterface_PrefixPoolAllocatedCountIpv6.
    * Modified cmdlet Update-DCVirtualInterfaceAttribute: added parameters PrefixPoolAllocatedCountIpv4 and PrefixPoolAllocatedCountIpv6.
  * Amazon Lambda
    * Added cmdlet Get-LMResourcePolicy leveraging the GetResourcePolicy service API.
    * Added cmdlet Remove-LMResourcePolicy leveraging the DeleteResourcePolicy service API.
    * Added cmdlet Write-LMResourcePolicy leveraging the PutResourcePolicy service API.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMMlflowApp: added parameter KmsKeyId.
    * Modified cmdlet New-SMPartnerApp: added parameter IdcConfig_InstanceArn.
    * Modified cmdlet Update-SMPartnerApp: added parameters AuthType and IdcConfig_InstanceArn.
  * Amazon Simple Email Service V2 (SES V2)
    * Modified cmdlet Send-SES2BulkEmail: added parameters ConfigurationOverrides_Tracking_ClickTrackingEnabled and ConfigurationOverrides_Tracking_OpenTrackingEnabled.
    * Modified cmdlet Send-SES2Email: added parameters ConfigurationOverrides_Tracking_ClickTrackingEnabled and ConfigurationOverrides_Tracking_OpenTrackingEnabled.

### 5.0.280 (2026-08-19 19:48Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.315.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Batch
    * Modified cmdlet New-BATComputeEnvironment: added parameter EcsSettings_ContainerInsight.
    * Modified cmdlet Update-BATComputeEnvironment: added parameter EcsSettings_ContainerInsight.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCMemory: added parameter NamespaceKey.
    * Modified cmdlet Update-BACCMemory: added parameter NamespaceKey.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Get-BACMemoryRecord: added parameter Namespace.
    * Modified cmdlet New-BACEvent: added parameter ExtractionConfig_NamespaceVariable.
    * Modified cmdlet Remove-BACMemoryRecord: added parameter Namespace.
  * Amazon Elastic Container Service for Kubernetes
    * Added cmdlet Enable-EKSCertificateAuthority leveraging the ActivateCertificateAuthority service API.
    * Added cmdlet Get-EKSCertificateAuthorityDetail leveraging the DescribeCertificateAuthority service API.
    * Added cmdlet Get-EKSCertificateAuthorityList leveraging the ListCertificateAuthorities service API.
    * Added cmdlet New-EKSCertificateAuthority leveraging the CreateCertificateAuthority service API.
    * Added cmdlet Remove-EKSCertificateAuthority leveraging the DeleteCertificateAuthority service API.
  * Amazon Redshift
    * Modified cmdlet Disable-RSLogging: added parameters LogDestinationType and LogExport.
    * Modified cmdlet Enable-RSLogging: added parameters S3TableGranularity and S3TableKmsKeyId.
  * Amazon Redshift Serverless
    * Modified cmdlet Update-RSSNamespace: added parameters LogDestinationType, S3TableAction, S3TableGranularity, S3TableKmsKeyId and S3TableName.
  * Amazon VPC Lattice
    * Modified cmdlet Update-VPCLServiceNetworkVpcAssociation: added parameters DnsOptions_PrivateDnsPreference, DnsOptions_PrivateDnsSpecifiedDomain and PrivateDnsEnabled.

### 5.0.279 (2026-08-18 19:18Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.314.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Marketplace Catalog Service
    * Added cmdlet Get-MCATAssessmentDetail leveraging the DescribeAssessment service API.
    * Added cmdlet Get-MCATAssessmentList leveraging the ListAssessments service API.
  * Amazon Outposts
    * Added cmdlet Get-OUTPPrivateConnectivityConfig leveraging the GetPrivateConnectivityConfig service API.
    * Added cmdlet New-OUTPPrivateConnectivityConfig leveraging the CreatePrivateConnectivityConfig service API.
  * Amazon WorkSpaces
    * Modified cmdlet Edit-WKSWorkspaceProperty: added parameter WorkspaceProperties_NestedVirtualizationEnabled.

### 5.0.278 (2026-08-17 20:24Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.313.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCEvaluator: added parameters EvaluatorConfig_Derived_BaseEvaluatorId, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature and EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP.
    * Modified cmdlet Update-BACCEvaluator: added parameters EvaluatorConfig_Derived_BaseEvaluatorId, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_AdditionalModelRequestField, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_MaxToken, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_StopSequence, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_Temperature, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_InferenceConfig_TopP, EvaluatorConfig_Derived_ModelConfig_BedrockEvaluatorModelConfig_ModelId, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_ModelId, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort, EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_Temperature and EvaluatorConfig_Derived_ModelConfig_ResponsesEvaluatorModelConfig_TopP.
  * Amazon Bedrock Agent Runtime
    * Modified cmdlet Invoke-BARAgenticRetrieveStream: added parameters MemoryConfiguration_MemoryId, MemoryConfiguration_PersistenceMode, MemoryConfiguration_RetrievalConfig, MemoryConfiguration_SessionBinding_ActorId and MemoryConfiguration_SessionBinding_SessionId.
  * Amazon Connect Service
    * Added cmdlet Get-CONNExtractionDefinitionDetail leveraging the DescribeExtractionDefinition service API.
    * Added cmdlet Get-CONNExtractionDefinitionList leveraging the ListExtractionDefinitions service API.
    * Added cmdlet New-CONNExtractionDefinition leveraging the CreateExtractionDefinition service API.
    * Added cmdlet Remove-CONNExtractionDefinition leveraging the DeleteExtractionDefinition service API.
    * Added cmdlet Update-CONNExtractionDefinition leveraging the UpdateExtractionDefinition service API.
  * Amazon Elastic Disaster Recovery Service
    * Added cmdlet Get-EDRSRecoveryPlan leveraging the GetRecoveryPlan service API.
    * Added cmdlet Get-EDRSRecoveryPlanExecution leveraging the GetRecoveryPlanExecution service API.
    * Added cmdlet Get-EDRSRecoveryPlanExecutionList leveraging the ListRecoveryPlanExecutions service API.
    * Added cmdlet Get-EDRSRecoveryPlanExecutionStep leveraging the GetRecoveryPlanExecutionStep service API.
    * Added cmdlet Get-EDRSRecoveryPlanExecutionStepList leveraging the ListRecoveryPlanExecutionSteps service API.
    * Added cmdlet Get-EDRSRecoveryPlanList leveraging the ListRecoveryPlans service API.
    * Added cmdlet Get-EDRSRecoveryPlanStep leveraging the GetRecoveryPlanStep service API.
    * Added cmdlet Get-EDRSRecoveryPlanStepList leveraging the ListRecoveryPlanSteps service API.
    * Added cmdlet New-EDRSRecoveryPlan leveraging the CreateRecoveryPlan service API.
    * Added cmdlet New-EDRSRecoveryPlanStep leveraging the CreateRecoveryPlanStep service API.
    * Added cmdlet Redo-EDRSRecoveryPlanExecutionStep leveraging the RetryRecoveryPlanExecutionStep service API.
    * Added cmdlet Remove-EDRSRecoveryPlan leveraging the DeleteRecoveryPlan service API.
    * Added cmdlet Remove-EDRSRecoveryPlanExecution leveraging the DeleteRecoveryPlanExecution service API.
    * Added cmdlet Remove-EDRSRecoveryPlanStep leveraging the DeleteRecoveryPlanStep service API.
    * Added cmdlet Set-EDRSRecoveryPlanStepOrder leveraging the ReorderRecoveryPlanSteps service API.
    * Added cmdlet Start-EDRSRecoveryPlanExecution leveraging the StartRecoveryPlanExecution service API.
    * Added cmdlet Stop-EDRSRecoveryPlanExecution leveraging the CancelRecoveryPlanExecution service API.
    * Added cmdlet Update-EDRSRecoveryPlan leveraging the UpdateRecoveryPlan service API.
    * Added cmdlet Update-EDRSRecoveryPlanExecutionStep leveraging the UpdateRecoveryPlanExecutionStep service API.
    * Added cmdlet Update-EDRSRecoveryPlanStep leveraging the UpdateRecoveryPlanStep service API.
  * Amazon Location Service Maps V2
    * Modified cmdlet Get-GEOMStyleDescriptor: added parameters PoiCategory and PoiDensity.

### 5.0.277 (2026-08-14 19:10Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.312.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AmazonMWAAServerless
    * Modified cmdlet New-MWAASWorkflow: added parameters Code_S3Location_Bucket, Code_S3Location_ObjectKey and Code_S3Location_VersionId.
    * Modified cmdlet Update-MWAASWorkflow: added parameters Code_S3Location_Bucket, Code_S3Location_ObjectKey and Code_S3Location_VersionId.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCPaymentConnector: added parameter ProvisionMode.
    * Modified cmdlet New-BACCPaymentManager: added parameter KmsKeyArn.
    * Modified cmdlet Update-BACCPaymentManager: added parameter KmsKeyArn.
  * Amazon Bedrock Agent Runtime
    * Added cmdlet Get-BARIngestedDocumentAcl leveraging the GetIngestedDocumentAcl service API.
    * Added cmdlet Test-BARIngestedDocumentAcl leveraging the CheckIngestedDocumentAcl service API.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACPayment: added parameters PaymentInput_CryptoX402_Permit2AllowanceLimit, PaymentInput_Mpp_BuyerPaysGasFee, PaymentInput_Mpp_Version and PaymentInput_Mpp_WwwAuthenticateHeader.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameters Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_DestinationRoleArn and Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_TagConflictResolutionStrategy.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameters Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_DestinationRoleArn and Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_TagConflictResolutionStrategy.
  * Amazon Glue
    * Modified cmdlet Add-GLUEGlossaryTerm: added parameters ItemIdentifier and IterableFormName.
    * Modified cmdlet Unregister-GLUEGlossaryTerm: added parameters ItemIdentifier and IterableFormName.

### 5.0.276 (2026-08-13 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.311.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Auto Scaling
    * Modified cmdlet Stop-ASInstanceInAutoScalingGroup: added parameters AutoScalingGroupName and InstanceIds.
  * Amazon Certificate Manager
    * Added cmdlet Get-ACMCertificateDomainValidationList leveraging the ListCertificateDomainValidations service API.
    * Modified cmdlet New-ACMCertificate: added parameter Options_ValidationMethod.
    * Modified cmdlet Update-ACMCertificateOption: added parameter Options_ValidationMethod.
  * Amazon Clean Rooms Service
    * Modified cmdlet New-CRSConfiguredTableAnalysisRule: added parameters AnalysisRulePolicy_V1_Custom_AggregationThreshold, AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedColumnComparisonColumn and AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedLiteralComparisonColumn.
    * Modified cmdlet New-CRSIntermediateTableAnalysisRule: added parameters AnalysisRulePolicy_V1_Custom_AggregationThreshold, AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedColumnComparisonColumn and AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedLiteralComparisonColumn.
    * Modified cmdlet Update-CRSConfiguredTableAnalysisRule: added parameters AnalysisRulePolicy_V1_Custom_AggregationThreshold, AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedColumnComparisonColumn and AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedLiteralComparisonColumn.
    * Modified cmdlet Update-CRSIntermediateTableAnalysisRule: added parameters AnalysisRulePolicy_V1_Custom_AggregationThreshold, AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedColumnComparisonColumn and AnalysisRulePolicy_V1_Custom_ComparisonControls_AllowedLiteralComparisonColumn.
  * Amazon CodeCommit
    * Added cmdlet Get-CCBlobDifference leveraging the GetBlobDifferences service API.
  * Amazon Connect Service
    * Added cmdlet Start-CONNAssistantContact leveraging the StartAssistantContact service API.
    * Modified cmdlet Start-CONNWebRTCContact: added parameter SegmentAttribute.
  * Amazon Security Agent
    * Modified cmdlet New-SECAGCodeReview: added parameter MaxTaskHour.
    * Modified cmdlet New-SECAGPentest: added parameter MaxTaskHour.
    * Modified cmdlet Start-SECAGPentestJob: added parameters JobType and SelectedFindingId.
    * Modified cmdlet Update-SECAGCodeReview: added parameter MaxTaskHour.
    * Modified cmdlet Update-SECAGPentest: added parameter MaxTaskHour.

### 5.0.275 (2026-08-12 19:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.310.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elemental MediaConnect
    * Modified cmdlet New-EMCNRouterOutput: added parameter FabricConfiguration_RecoveryLatencyMode.
    * Modified cmdlet Update-EMCNRouterOutput: added parameter FabricConfiguration_RecoveryLatencyMode.
  * Amazon Identity and Access Management
    * Added cmdlet Get-IAMAccountProperty leveraging the GetAccountProperties service API.
    * Added cmdlet Get-IAMRoleTemplateVersion leveraging the GetRoleTemplateVersion service API.
    * Added cmdlet Invoke-IAMAcquireRole leveraging the AcquireRole service API.
    * Added cmdlet Write-IAMAccountProperty leveraging the PutAccountProperties service API.
  * Amazon Oracle Database@Amazon Web Services
    * Added cmdlet Add-ODBVirtualMachinesToExadbVmCluster leveraging the AssociateVirtualMachinesToExadbVmCluster service API.
    * Added cmdlet Get-ODBExadbVmCluster leveraging the GetExadbVmCluster service API.
    * Added cmdlet Get-ODBExadbVmClusterList leveraging the ListExadbVmClusters service API.
    * Added cmdlet Get-ODBExascaleDbStorageVault leveraging the GetExascaleDbStorageVault service API.
    * Added cmdlet Get-ODBExascaleDbStorageVaultList leveraging the ListExascaleDbStorageVaults service API.
    * Added cmdlet Get-ODBGiMinorVersionList leveraging the ListGiMinorVersions service API.
    * Added cmdlet New-ODBExadbVmCluster leveraging the CreateExadbVmCluster service API.
    * Added cmdlet New-ODBExascaleDbStorageVault leveraging the CreateExascaleDbStorageVault service API.
    * Added cmdlet Remove-ODBExadbVmCluster leveraging the DeleteExadbVmCluster service API.
    * Added cmdlet Remove-ODBExascaleDbStorageVault leveraging the DeleteExascaleDbStorageVault service API.
    * Added cmdlet Remove-ODBVirtualMachinesFromExadbVmCluster leveraging the DisassociateVirtualMachinesFromExadbVmCluster service API.
    * Added cmdlet Update-ODBExadbVmCluster leveraging the UpdateExadbVmCluster service API.
    * Added cmdlet Update-ODBExascaleDbStorageVault leveraging the UpdateExascaleDbStorageVault service API.
    * Modified cmdlet Get-ODBDbNode: added parameter ExadbVmClusterId.
    * Modified cmdlet Get-ODBDbNodeList: added parameter ExadbVmClusterId.
    * Modified cmdlet Get-ODBDbSystemShapeList: added parameter ShapeFamily.
    * Modified cmdlet Restart-ODBDbNode: added parameter ExadbVmClusterId.
    * Modified cmdlet Start-ODBDbNode: added parameter ExadbVmClusterId.
    * Modified cmdlet Stop-ODBDbNode: added parameter ExadbVmClusterId.
  * Amazon QuickSight
    * Added cmdlet Get-QSApprovalPolicyDetail leveraging the DescribeApprovalPolicy service API.
    * Added cmdlet Get-QSApprovalPolicyList leveraging the ListApprovalPolicies service API.
    * Added cmdlet Get-QSDlpSettingDetail leveraging the DescribeDlpSetting service API.
    * Added cmdlet Get-QSDlpSettingList leveraging the ListDlpSettings service API.
    * Added cmdlet Get-QSLimitsProfileDetail leveraging the DescribeLimitsProfile service API.
    * Added cmdlet Get-QSLimitsProfileList leveraging the ListLimitsProfiles service API.
    * Added cmdlet Get-QSUserLimitDetailBatch leveraging the BatchDescribeUserLimits service API.
    * Added cmdlet New-QSApprovalPolicy leveraging the CreateApprovalPolicy service API.
    * Added cmdlet New-QSDlpSetting leveraging the CreateDlpSetting service API.
    * Added cmdlet New-QSLimitsProfile leveraging the CreateLimitsProfile service API.
    * Added cmdlet Remove-QSApprovalPolicy leveraging the DeleteApprovalPolicy service API.
    * Added cmdlet Remove-QSDlpSetting leveraging the DeleteDlpSetting service API.
    * Added cmdlet Remove-QSLimitsProfile leveraging the DeleteLimitsProfile service API.
    * Added cmdlet Update-QSApprovalPolicy leveraging the UpdateApprovalPolicy service API.
    * Added cmdlet Update-QSDlpSetting leveraging the UpdateDlpSetting service API.
    * Added cmdlet Update-QSLimitsProfile leveraging the UpdateLimitsProfile service API.
    * Modified cmdlet Start-QSAssetBundleExportJob: added parameter CloudFormationOverridePropertyConfiguration_TopicsV2.
    * Modified cmdlet Start-QSAssetBundleImportJob: added parameters OverrideParameters_TopicsV2, OverridePermissions_TopicsV2 and OverrideTags_TopicsV2.
  * Amazon Well-Architected Tool
    * Added cmdlet Get-WATAgentContext leveraging the GetAgentContext service API.
    * Added cmdlet Get-WATAgentContextList leveraging the ListAgentContexts service API.
    * Added cmdlet Get-WATAgentGoal leveraging the GetAgentGoal service API.
    * Added cmdlet Get-WATAgentGoalList leveraging the ListAgentGoals service API.
    * Added cmdlet Get-WATAgentProfile leveraging the GetAgentProfile service API.
    * Added cmdlet Get-WATAgentProfileList leveraging the ListAgentProfiles service API.
    * Added cmdlet Get-WATAgentRecommendation leveraging the GetAgentRecommendation service API.
    * Added cmdlet Get-WATAgentRecommendationGeneration leveraging the GetAgentRecommendationGeneration service API.
    * Added cmdlet Get-WATAgentRecommendationGenerationList leveraging the ListAgentRecommendationGenerations service API.
    * Added cmdlet Get-WATAgentRecommendationItemList leveraging the ListAgentRecommendationItems service API.
    * Added cmdlet Get-WATAgentRecommendationList leveraging the ListAgentRecommendations service API.
    * Added cmdlet New-WATAgentContext leveraging the CreateAgentContext service API.
    * Added cmdlet New-WATAgentGoal leveraging the CreateAgentGoal service API.
    * Added cmdlet New-WATAgentProfile leveraging the CreateAgentProfile service API.
    * Added cmdlet Remove-WATAgentContext leveraging the DeleteAgentContext service API.
    * Added cmdlet Remove-WATAgentGoal leveraging the DeleteAgentGoal service API.
    * Added cmdlet Remove-WATAgentProfile leveraging the DeleteAgentProfile service API.
    * Added cmdlet Start-WATAgentRecommendationGeneration leveraging the StartAgentRecommendationGeneration service API.
    * Added cmdlet Update-WATAgentContext leveraging the UpdateAgentContext service API.
    * Added cmdlet Update-WATAgentGoal leveraging the UpdateAgentGoal service API.
    * Added cmdlet Update-WATAgentProfile leveraging the UpdateAgentProfile service API.
    * Added cmdlet Update-WATAgentRecommendationStatus leveraging the UpdateAgentRecommendationStatus service API.
    * Added cmdlet Write-WATAgentRecommendationFeedback leveraging the PutAgentRecommendationFeedback service API.

### 5.0.274 (2026-08-11 19:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.309.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Account Access. Added cmdlets to support the service. Cmdlets for the service have the noun prefix ACCAC and can be listed using the command 'Get-AWSCmdletName -Service ACCAC'.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACRecommendation: added parameters RecommendationConfig_SystemPromptRecommendationConfig_AgentTraces_OnlineEvaluation_EndTime, RecommendationConfig_SystemPromptRecommendationConfig_AgentTraces_OnlineEvaluation_OnlineEvaluationConfigArn, RecommendationConfig_SystemPromptRecommendationConfig_AgentTraces_OnlineEvaluation_StartTime, RecommendationConfig_ToolDescriptionRecommendationConfig_AgentTraces_OnlineEvaluation_EndTime, RecommendationConfig_ToolDescriptionRecommendationConfig_AgentTraces_OnlineEvaluation_OnlineEvaluationConfigArn and RecommendationConfig_ToolDescriptionRecommendationConfig_AgentTraces_OnlineEvaluation_StartTime.
  * Amazon Clean Rooms Service
    * Added cmdlet Get-CRSAnalysisLogExport leveraging the GetAnalysisLogExport service API.
    * Added cmdlet Get-CRSAnalysisLogExportList leveraging the ListAnalysisLogExports service API.
    * Added cmdlet Start-CRSAnalysisLogExport leveraging the StartAnalysisLogExport service API.
  * Amazon Connect Service
    * Added cmdlet Get-CONNMetricDetail leveraging the DescribeMetric service API.
    * Added cmdlet Get-CONNMetricList leveraging the ListMetrics service API.
    * Added cmdlet New-CONNMetric leveraging the CreateMetric service API.
    * Added cmdlet Remove-CONNMetric leveraging the DeleteMetric service API.
    * Added cmdlet Search-CONNMetric leveraging the SearchMetrics service API.
    * Added cmdlet Update-CONNMetricContent leveraging the UpdateMetricContent service API.
    * Added cmdlet Update-CONNMetricMetadata leveraging the UpdateMetricMetadata service API.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSCluster: added parameters KubeApiServerConfig_EventTtl, KubeApiServerConfig_ServiceNodePortRange_MaxPort, KubeApiServerConfig_ServiceNodePortRange_MinPort, KubeControllerManagerConfig_HorizontalPodAutoscalerControllerConfig_HorizontalPodAutoscalerSyncPeriod, KubeSchedulerConfig_NodeResourcesFit_ScoringStrategy_Resource and KubeSchedulerConfig_NodeResourcesFit_ScoringStrategy_Type.
    * Modified cmdlet Update-EKSClusterConfig: added parameters KubeApiServerConfig_EventTtl, KubeApiServerConfig_ServiceNodePortRange_MaxPort, KubeApiServerConfig_ServiceNodePortRange_MinPort, KubeControllerManagerConfig_HorizontalPodAutoscalerControllerConfig_HorizontalPodAutoscalerSyncPeriod, KubeSchedulerConfig_NodeResourcesFit_ScoringStrategy_Resource and KubeSchedulerConfig_NodeResourcesFit_ScoringStrategy_Type.

### 5.0.273 (2026-08-10 19:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.308.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elemental Inference
    * Added cmdlet Search-EMIFixture leveraging the SearchFixtures service API.
  * Amazon SageMaker Runtime
    * Modified cmdlet Invoke-SMREndpoint: added parameter PrefixAwareId.
    * Modified cmdlet Invoke-SMREndpointWithResponseStream: added parameter PrefixAwareId.

### 5.0.272 (2026-08-07 19:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.307.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Update-CONNContactTaskTemplate leveraging the UpdateContactTaskTemplate service API.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2IpamRoutingPolicyRegistration leveraging the ModifyIpamRoutingPolicyRegistration service API.
    * Added cmdlet Edit-EC2IpamRoutingPolicyRegistrationBatch leveraging the BatchModifyIpamRoutingPolicyRegistrations service API.
    * Added cmdlet Enable-EC2IpamInternetRegistryAssociation leveraging the EnableIpamInternetRegistryAssociation service API.
    * Added cmdlet Get-EC2IpamDiscoveredRoute leveraging the GetIpamDiscoveredRoutes service API.
    * Added cmdlet Get-EC2IpamInternetRegistryAssociationAsn leveraging the GetIpamInternetRegistryAssociationAsns service API.
    * Added cmdlet Get-EC2IpamInternetRegistryAssociationCidr leveraging the GetIpamInternetRegistryAssociationCidrs service API.
    * Added cmdlet Get-EC2IpamInternetRegistryAssociationDetail leveraging the DescribeIpamInternetRegistryAssociations service API.
    * Added cmdlet Get-EC2IpamRouteOriginAuthorization leveraging the GetIpamRouteOriginAuthorizations service API.
    * Added cmdlet Get-EC2IpamRouteProtectionFinding leveraging the GetIpamRouteProtectionFindings service API.
    * Added cmdlet Get-EC2IpamRoutingPolicyRegistration leveraging the GetIpamRoutingPolicyRegistrations service API.
    * Added cmdlet Get-EC2IpamRoutingPolicyRegistrationDelta leveraging the GetIpamRoutingPolicyRegistrationDeltas service API.
    * Added cmdlet New-EC2IpamInternetRegistryAssociation leveraging the CreateIpamInternetRegistryAssociation service API.
    * Added cmdlet New-EC2IpamRoutingPolicyRegistration leveraging the CreateIpamRoutingPolicyRegistration service API.
    * Added cmdlet Remove-EC2IpamInternetRegistryAssociation leveraging the DeleteIpamInternetRegistryAssociation service API.
    * Added cmdlet Remove-EC2IpamRoutingPolicyRegistration leveraging the DeleteIpamRoutingPolicyRegistration service API.
  * Amazon Elemental MediaPackage v2
    * Modified cmdlet New-MPV2OriginEndpoint: added parameter StreamNameOutputMode.
    * Modified cmdlet Update-MPV2OriginEndpoint: added parameter StreamNameOutputMode.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Set-EMTPlaybackConfiguration: added parameters AdDecisionServerConfiguration_VastResponse_AdSequencingMode and LivePreRollConfiguration_AdDecisionServerConfiguration_VastResponse_AdSequencingMode.
  * Amazon HealthLake
    * Modified cmdlet Start-AHLFHIRImportJob: added parameter ProvenanceEnabled.

### 5.0.271 (2026-08-06 19:26Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.306.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agent Registry. Added cmdlets to support the service. Cmdlets for the service have the noun prefix AGRG and can be listed using the command 'Get-AWSCmdletName -Service AGRG'.
  * Amazon Agent Registry Control. Added cmdlets to support the service. Cmdlets for the service have the noun prefix AGRC and can be listed using the command 'Get-AWSCmdletName -Service AGRC'.
  * Amazon Auto Scaling
    * Modified cmdlet New-ASAutoScalingGroup: added parameter Operator_Principal.
  * Amazon Backup
    * Added cmdlet Get-BAKBackupAccessPointDetail leveraging the DescribeBackupAccessPoint service API.
    * Added cmdlet Get-BAKBackupAccessPointList leveraging the ListBackupAccessPoints service API.
    * Added cmdlet Get-BAKBackupAccessPointsByRecoveryPointList leveraging the ListBackupAccessPointsByRecoveryPoint service API.
    * Added cmdlet Get-BAKBackupAccessPointsByResourceList leveraging the ListBackupAccessPointsByResource service API.
    * Added cmdlet New-BAKBackupAccessPoint leveraging the CreateBackupAccessPoint service API.
    * Added cmdlet Remove-BAKBackupAccessPoint leveraging the DeleteBackupAccessPoint service API.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCAgentRuntimeVersionsByCapacityProviderList leveraging the ListAgentRuntimeVersionsByCapacityProvider service API.
    * Added cmdlet Get-BACCCapacityProvider leveraging the GetCapacityProvider service API.
    * Added cmdlet Get-BACCCapacityProviderList leveraging the ListCapacityProviders service API.
    * Added cmdlet Get-BACCGatewayRateLimit leveraging the GetGatewayRateLimit service API.
    * Added cmdlet Get-BACCGatewayRateLimitList leveraging the ListGatewayRateLimits service API.
    * Added cmdlet New-BACCCapacityProvider leveraging the CreateCapacityProvider service API.
    * Added cmdlet New-BACCGatewayRateLimit leveraging the CreateGatewayRateLimit service API.
    * Added cmdlet Remove-BACCCapacityProvider leveraging the DeleteCapacityProvider service API.
    * Added cmdlet Remove-BACCGatewayRateLimit leveraging the DeleteGatewayRateLimit service API.
    * Added cmdlet Update-BACCCapacityProvider leveraging the UpdateCapacityProvider service API.
    * Added cmdlet Update-BACCGatewayRateLimit leveraging the UpdateGatewayRateLimit service API.
    * Added cmdlet Write-BACCGatewayRateLimitBatch leveraging the BatchPutGatewayRateLimits service API.
    * Modified cmdlet New-BACCAgentRuntime: added parameter CapacityProviderConfiguration_CapacityProviderArn.
    * Modified cmdlet Remove-BACCAgentRuntime: added parameter AgentRuntimeVersion.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter CapacityProviderConfiguration_CapacityProviderArn.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Remove-BACCapacityProviderSession leveraging the DeleteCapacityProviderSession service API.
  * Amazon CloudWatch Logs
    * Modified cmdlet Get-CWLFieldIndex: added parameter IndexCategory.
  * Amazon Device Farm
    * Modified cmdlet Get-DFDevicePoolCompatibility: added parameter Configuration_InsightsType.
    * Modified cmdlet Submit-DFTestRun: added parameter Configuration_InsightsType.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Get-EC2SpotPlacementScore: added parameter IncludeLocalZone.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Write-EMTFunction: added parameters ConcurrentExecutorConfiguration_FunctionList, ConcurrentExecutorConfiguration_MaxConcurrency, ConcurrentExecutorConfiguration_Output, ConcurrentExecutorConfiguration_Runtime and ConcurrentExecutorConfiguration_TimeoutMillisecond.
  * Amazon End User Messaging Social
    * Added cmdlet New-SOCIALWhatsAppDataset leveraging the CreateWhatsAppDataset service API.
    * Added cmdlet Send-SOCIALWhatsAppConversionEvent leveraging the SendWhatsAppConversionEvent service API.
  * Amazon Managed Streaming for Apache Kafka (MSK)
    * Modified cmdlet New-MSKCluster: added parameters LoggingInfo_AuthorizerLogs_CloudWatchLogs_Enabled, LoggingInfo_AuthorizerLogs_CloudWatchLogs_LogGroup, LoggingInfo_AuthorizerLogs_Firehose_DeliveryStream, LoggingInfo_AuthorizerLogs_Firehose_Enabled, LoggingInfo_AuthorizerLogs_S3_Bucket, LoggingInfo_AuthorizerLogs_S3_Enabled and LoggingInfo_AuthorizerLogs_S3_Prefix.
    * Modified cmdlet New-MSKClusterV2: added parameters Provisioned_LoggingInfo_AuthorizerLogs_CloudWatchLogs_Enabled, Provisioned_LoggingInfo_AuthorizerLogs_CloudWatchLogs_LogGroup, Provisioned_LoggingInfo_AuthorizerLogs_Firehose_DeliveryStream, Provisioned_LoggingInfo_AuthorizerLogs_Firehose_Enabled, Provisioned_LoggingInfo_AuthorizerLogs_S3_Bucket, Provisioned_LoggingInfo_AuthorizerLogs_S3_Enabled and Provisioned_LoggingInfo_AuthorizerLogs_S3_Prefix.
    * Modified cmdlet Update-MSKMonitoring: added parameters LoggingInfo_AuthorizerLogs_CloudWatchLogs_Enabled, LoggingInfo_AuthorizerLogs_CloudWatchLogs_LogGroup, LoggingInfo_AuthorizerLogs_Firehose_DeliveryStream, LoggingInfo_AuthorizerLogs_Firehose_Enabled, LoggingInfo_AuthorizerLogs_S3_Bucket, LoggingInfo_AuthorizerLogs_S3_Enabled and LoggingInfo_AuthorizerLogs_S3_Prefix.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMTrainingJob: added parameter ServerlessJobConfig_SequenceLength.
  * Amazon Security Hub
    * Added cmdlet Get-SHUBFreeTrialStatusesV2List leveraging the ListFreeTrialStatusesV2 service API.

### 5.0.270 (2026-08-05 19:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.305.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameters TargetConfiguration_Http_Connector_Parameter and TargetConfiguration_Http_Connector_Source_ConnectorId.
    * Modified cmdlet Update-BACCGatewayTarget: added parameters TargetConfiguration_Http_Connector_Parameter and TargetConfiguration_Http_Connector_Source_ConnectorId.
  * Amazon Glue
    * Added cmdlet Get-GLUEDataCatalogExportConfiguration leveraging the GetDataCatalogExportConfiguration service API.
    * Added cmdlet Write-GLUEDataCatalogExportConfiguration leveraging the PutDataCatalogExportConfiguration service API.

### 5.0.269 (2026-08-04 21:56Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.304.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DynamoDB
    * Added cmdlet Search-DDBVector leveraging the SearchVectors service API.
    * Modified cmdlet Import-DDBTable: added parameter TableCreationParameters_VectorIndex.
    * Modified cmdlet Restore-DDBTableFromBackup: added parameter VectorIndexOverride.
    * Modified cmdlet Restore-DDBTableToPointInTime: added parameter VectorIndexOverride.
    * Modified cmdlet Update-DDBTable: added parameter VectorIndexUpdate.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Disable-EC2ApplicationStatusCheckSuppression leveraging the DisableApplicationStatusCheckSuppression service API.
    * Added cmdlet Edit-EC2ApplicationStatusCheck leveraging the ModifyApplicationStatusCheck service API.
    * Added cmdlet Enable-EC2ApplicationStatusCheckSuppression leveraging the EnableApplicationStatusCheckSuppression service API.
    * Added cmdlet Get-EC2ApplicationStatusCheckAssociationDetail leveraging the DescribeApplicationStatusCheckAssociations service API.
    * Added cmdlet Get-EC2ApplicationStatusCheckDetail leveraging the DescribeApplicationStatusChecks service API.
    * Added cmdlet Get-EC2ApplicationStatusDetail leveraging the DescribeApplicationStatus service API.
    * Added cmdlet New-EC2ApplicationStatusCheck leveraging the CreateApplicationStatusCheck service API.
    * Added cmdlet Register-EC2ApplicationStatusCheck leveraging the AssociateApplicationStatusCheck service API.
    * Added cmdlet Remove-EC2ApplicationStatusCheck leveraging the DeleteApplicationStatusCheck service API.
    * Added cmdlet Unregister-EC2ApplicationStatusCheck leveraging the DisassociateApplicationStatusCheck service API.
  * Amazon Inspector2
    * Modified cmdlet New-INS2SbomExport: added parameters ResourceFilterCriteria_CloudContainerImageTag, ResourceFilterCriteria_CloudContainerRegistryName, ResourceFilterCriteria_CloudContainerRepositoryName, ResourceFilterCriteria_CloudProvider, ResourceFilterCriteria_CloudProviderAccountId, ResourceFilterCriteria_CloudProviderOrgId, ResourceFilterCriteria_CloudProviderRegion, ResourceFilterCriteria_CloudServerlessFunctionName, ResourceFilterCriteria_CloudServerlessFunctionRuntime, ResourceFilterCriteria_CloudServerlessFunctionTag and ResourceFilterCriteria_CloudVmInstanceTag.
  * Amazon Partner Central Selling API
    * [Breaking Change] Modified cmdlet Invoke-PCCreateEngagementInvitation: the type of parameter Customer_MarketSegment changed from Amazon.PartnerCentralSelling.MarketSegment to System.String; the type of parameter LeadInvitation_Customer_CountryCode changed from Amazon.PartnerCentralSelling.CountryCode to System.String; the type of parameter LeadInvitation_Customer_Industry changed from Amazon.PartnerCentralSelling.Industry to System.String.
    * [Breaking Change] Modified cmdlet New-PCEngagementContext: the type of parameter Address_CountryCode changed from Amazon.PartnerCentralSelling.CountryCode to System.String; the type of parameter Customer_MarketSegment changed from Amazon.PartnerCentralSelling.MarketSegment to System.String; the type of parameter Lead_Customer_Industry changed from Amazon.PartnerCentralSelling.Industry to System.String.
    * [Breaking Change] Modified cmdlet Update-PCEngagementContext: the type of parameter Address_CountryCode changed from Amazon.PartnerCentralSelling.CountryCode to System.String; the type of parameter Customer_MarketSegment changed from Amazon.PartnerCentralSelling.MarketSegment to System.String; the type of parameter Lead_Customer_Industry changed from Amazon.PartnerCentralSelling.Industry to System.String.
  * Amazon Single Sign-On Admin
    * Modified cmdlet Update-SSOADMNInstance: added parameter PermissionSetsEnabled.
  * Amazon WorkSpaces
    * Modified cmdlet Edit-WKSClientProperty: added parameter ClientProperties_ClientExperiencePolicy.

### AWS.Tools.Installer 2.0.2 (2026-08-04 21:56Z)
  * **[GENERAL AVAILABILITY]** AWS.Tools.Installer V2 is now generally available. V2 introduces a major architectural redesign to installation performance and reliability, downloading a single zip file and extracting modules in parallel.
  
  * **New Cmdlets**
    * Added cmdlet Install-AWSToolsInstaller for installing/updating the installer module itself
    * Added cmdlet Uninstall-AWSToolsInstaller for removing the installer module
  
  * **Enhanced Security**
    * Implemented SHA512 hash validation for all downloads by default
    * Added -SkipIntegrityCheck parameter to bypass validation when needed
    * Added -SourceHashPath parameter for local hash file validation in offline scenarios
  
  * **Improved Version Management**
    * Added support for installing prerelease versions of AWS Tools for PowerShell and AWS Tools Installer
    * Added support for installing latest major versions using wildcard patterns (e.g., "4.*" installs latest 4.x version)
    * Restored -MinimumVersion and -MaximumVersion parameters for backward compatibility (marked as deprecated)
    * Enhanced version resolution with better error messages and validation
  
  * **Offline Installation Support**
    * Enhanced -SourceZipPath parameter to support local AWS.Tools.zip files for air-gapped environments
    * Added local hash file validation via -SourceHashPath parameter
  
  * **Alternative V1 Cmdlets**
    * Added V1 compatibility cmdlets (Install-AWSToolsModuleV1, Update-AWSToolsModuleV1, Uninstall-AWSToolsModuleV1) that maintain PowerShellGallery-based behavior for scripts that require it
    * V1 cmdlets display deprecation warnings and will be removed in next major version
  
  * **Breaking Changes**
    * Install-AWSToolsModule now installs all modules by default when -Name parameter is not specified
    * Removed proxy support (-Proxy and -ProxyCredential parameters); workloads behind proxies should configure session proxy settings
    * Deprecated parameters: -SkipUpdate, -SkipPublisherCheck, -AllowClobber (ignored in V2, will be removed in V3)
  
  * **Module Source**
    * Changed module source from PowerShellGallery to CloudFront-hosted AWS.Tools.zip
  
  * **PowerShellGet Compatibility**
    * Modules installed by AWS.Tools.Installer can now be removed with Uninstall-Module and Uninstall-PSResource
  
  * **Additional Improvements**
    * Added automatic version check that warns when newer versions of AWS.Tools.Installer are available
    * Added support for cleaning up legacy AWSPowerShell and AWSPowerShell.NetCore modules via -CleanUpLegacyModuleScope parameter
    * Refactored codebase into modular function files for better maintainability
    * Enhanced progress reporting with detailed status updates
    * Improved error handling with retry logic and exponential backoff
    * Added comprehensive unit test coverage
    * Cross-platform compatibility improvements for Windows, Linux, and macOS
  
  * **Documentation**
    * For detailed information about V2, see: https://aws.amazon.com/blogs/developer/aws-tools-installer-v2-is-now-generally-available/
    * For migration guidance and feedback, see: https://github.com/aws/aws-tools-for-powershell/issues/411

### 5.0.268 (2026-08-03 19:25Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.303.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Destination_DestinationLogsConfiguration_LogsEncryptionConfiguration_EncryptionScope.
    * Modified cmdlet New-CWOADMNTelemetryRule: added parameter Rule_DestinationConfiguration_KmsKeyArn.
    * Modified cmdlet New-CWOADMNTelemetryRuleForOrganization: added parameter Rule_DestinationConfiguration_KmsKeyArn.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Destination_DestinationLogsConfiguration_LogsEncryptionConfiguration_EncryptionScope.
    * Modified cmdlet Update-CWOADMNTelemetryRule: added parameter Rule_DestinationConfiguration_KmsKeyArn.
    * Modified cmdlet Update-CWOADMNTelemetryRuleForOrganization: added parameter Rule_DestinationConfiguration_KmsKeyArn.
  * Amazon Direct Connect
    * Added cmdlet Get-DCVirtualInterfaceRouteList leveraging the ListVirtualInterfaceRoutes service API.
  * Amazon EKS Auth
    * Modified cmdlet Use-EKSAURoleForPodIdentity: added parameters EksNodeName, InstanceId and Zone.
  * Amazon Network Firewall
    * Added cmdlet Update-NWFWProxySetting leveraging the UpdateProxySettings service API.
    * Modified cmdlet New-NWFWFirewall: added parameters NatGatewayMapping, NoSourcePreservation, ProxySettings_ListenerProperty, VpcEndpoint_SubnetMapping and VpcEndpoint_VpcId.
  * Amazon Timestream InfluxDB
    * Added cmdlet Get-TIDBDbBackup leveraging the GetDbBackup service API.
    * Added cmdlet Get-TIDBDbBackupList leveraging the ListDbBackups service API.
    * Added cmdlet New-TIDBDbBackup leveraging the CreateDbBackup service API.
    * Added cmdlet Remove-TIDBDbBackup leveraging the DeleteDbBackup service API.
    * Added cmdlet Restore-TIDBFromDbBackup leveraging the RestoreFromDbBackup service API.
    * Modified cmdlet New-TIDBDbCluster: added parameters DbBackupConfiguration and KmsKeyId.
    * Modified cmdlet New-TIDBDbInstance: added parameters DbBackupConfiguration and KmsKeyId.
    * Modified cmdlet Remove-TIDBDbCluster: added parameter RetainAutomatedBackup.
    * Modified cmdlet Remove-TIDBDbInstance: added parameter RetainAutomatedBackup.
    * Modified cmdlet Update-TIDBDbCluster: added parameter DbBackupConfiguration.
    * Modified cmdlet Update-TIDBDbInstance: added parameter DbBackupConfiguration.

### 5.0.267 (2026-07-31 19:10Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.302.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AmazonConnectCampaignServiceV2
    * Modified cmdlet New-CCS2Campaign: added parameter ChannelSubtypeConfig_Telephony_OutboundMode_Predictive_PacingStrategy.
    * Modified cmdlet Update-CCS2CampaignChannelSubtypeConfig: added parameter ChannelSubtypeConfig_Telephony_OutboundMode_Predictive_PacingStrategy.
  * Amazon Bedrock Runtime
    * Modified cmdlet Invoke-BDRRConverse: added parameter OutputConfig_Effort.
    * Modified cmdlet Invoke-BDRRConverseStream: added parameter OutputConfig_Effort.
  * Amazon Billing
    * Added cmdlet Get-AWSBEnterpriseSupportChargeSummary leveraging the GetEnterpriseSupportChargeSummary service API.
    * Added cmdlet Get-AWSBEnterpriseSupportContractDetail leveraging the GetEnterpriseSupportContractDetails service API.
    * Added cmdlet Get-AWSBEnterpriseSupportLinkedAccountChargeList leveraging the ListEnterpriseSupportLinkedAccountCharges service API.
  * Amazon CloudWatch Logs
    * Modified cmdlet New-CWLLookupTable: added parameter QueryId.
    * Modified cmdlet New-CWLScheduledQuery: added parameters DestinationConfiguration_LookupTableConfiguration_Description, DestinationConfiguration_LookupTableConfiguration_KmsKeyId, DestinationConfiguration_LookupTableConfiguration_RoleArn, DestinationConfiguration_LookupTableConfiguration_TableName and DestinationConfiguration_LookupTableConfiguration_Tag.
    * Modified cmdlet Update-CWLLookupTable: added parameter QueryId.
    * Modified cmdlet Update-CWLScheduledQuery: added parameters DestinationConfiguration_LookupTableConfiguration_Description, DestinationConfiguration_LookupTableConfiguration_KmsKeyId, DestinationConfiguration_LookupTableConfiguration_RoleArn, DestinationConfiguration_LookupTableConfiguration_TableName and DestinationConfiguration_LookupTableConfiguration_Tag.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameters Props_GitProperties_CodeConnectionArn, Props_GitProperties_DefaultBranch and Props_GitProperties_RepositoryId.
    * Modified cmdlet Update-DZConnection: added parameters Props_GitProperties_CodeConnectionArn and Props_GitProperties_DefaultBranch.
  * Amazon Elemental Inference
    * Modified cmdlet New-EMIFeed: added parameter AccessRoleArn.
    * Modified cmdlet Update-EMIFeed: added parameter AccessRoleArn.
  * Amazon Marketplace Catalog Service
    * Modified cmdlet Get-MCATEntityList: added parameters EntityTypeFilters_OfferFilters_CreatedBySource_ValueList, EntityTypeFilters_OfferFilters_TargetAgreementId_ValueList and EntityTypeFilters_OfferFilters_TargetAgreementIntent_ValueList.
  * Amazon Prometheus Service
    * Modified cmdlet New-PROMScraper: added parameter Exporter.
    * Modified cmdlet Update-PROMScraper: added parameter Exporter.
  * Amazon QuickSight
    * Added cmdlet Get-QSTopicPermissionsV2Detail leveraging the DescribeTopicPermissionsV2 service API.
    * Added cmdlet Get-QSTopicsV2List leveraging the ListTopicsV2 service API.
    * Added cmdlet Get-QSTopicV2Detail leveraging the DescribeTopicV2 service API.
    * Added cmdlet New-QSTopicV2 leveraging the CreateTopicV2 service API.
    * Added cmdlet Remove-QSTopicV2 leveraging the DeleteTopicV2 service API.
    * Added cmdlet Search-QSTopicsV2 leveraging the SearchTopicsV2 service API.
    * Added cmdlet Update-QSTopicPermissionsV2 leveraging the UpdateTopicPermissionsV2 service API.
    * Added cmdlet Update-QSTopicV2 leveraging the UpdateTopicV2 service API.
    * Modified cmdlet New-QSAnalysis: added parameters Definition_Options_VisualMessages_NoDataMessage_Description, Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility, Definition_Options_VisualMessages_NoDataMessage_Enabled, Definition_Options_VisualMessages_NoDataMessage_LinkText, Definition_Options_VisualMessages_NoDataMessage_LinkUrl, Definition_Options_VisualMessages_NoDataMessage_LinkVisibility, Definition_Options_VisualMessages_NoDataMessage_Title, Definition_Options_VisualMessages_NoDataMessage_TitleVisibility, Definition_TopicIdentifierDeclaration and SourceEntity_SourceTemplate_TopicReference.
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_BedrockManagedKnowledgeBase, Capabilities_BoxKnowledgeBase, Capabilities_ConfluenceKnowledgeBase, Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase, Capabilities_CreateAndUpdateBoxKnowledgeBase, Capabilities_CreateAndUpdateConfluenceKnowledgeBase, Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase, Capabilities_CreateAndUpdateIDCKnowledgeBase, Capabilities_CreateAndUpdateKnowledgeBases, Capabilities_CreateAndUpdateOneDriveKnowledgeBase, Capabilities_CreateAndUpdateQBusinessKnowledgeBase, Capabilities_CreateAndUpdateS3KnowledgeBase, Capabilities_CreateAndUpdateSharePointKnowledgeBase, Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase, Capabilities_GoogleDriveKnowledgeBase, Capabilities_IDCKnowledgeBase, Capabilities_OneDriveKnowledgeBase, Capabilities_QBusinessKnowledgeBase, Capabilities_S3KnowledgeBase, Capabilities_ShareBedrockManagedKnowledgeBase, Capabilities_ShareBoxKnowledgeBase, Capabilities_ShareConfluenceKnowledgeBase, Capabilities_ShareGoogleDriveKnowledgeBase, Capabilities_ShareIDCKnowledgeBase, Capabilities_ShareKnowledgeBases, Capabilities_ShareOneDriveKnowledgeBase, Capabilities_SharePointKnowledgeBase, Capabilities_ShareQBusinessKnowledgeBase, Capabilities_ShareS3KnowledgeBase, Capabilities_ShareSharePointKnowledgeBase, Capabilities_ShareWebCrawlerKnowledgeBase, Capabilities_UseBedrockManagedKnowledgeBase, Capabilities_UseBoxKnowledgeBase, Capabilities_UseConfluenceKnowledgeBase, Capabilities_UseGoogleDriveKnowledgeBase, Capabilities_UseIDCKnowledgeBase, Capabilities_UseOneDriveKnowledgeBase, Capabilities_UseQBusinessKnowledgeBase, Capabilities_UseS3KnowledgeBase, Capabilities_UseSharePointKnowledgeBase, Capabilities_UseWebCrawlerKnowledgeBase and Capabilities_WebCrawlerKnowledgeBase.
    * Modified cmdlet New-QSDashboard: added parameters Definition_Options_VisualMessages_NoDataMessage_Description, Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility, Definition_Options_VisualMessages_NoDataMessage_Enabled, Definition_Options_VisualMessages_NoDataMessage_LinkText, Definition_Options_VisualMessages_NoDataMessage_LinkUrl, Definition_Options_VisualMessages_NoDataMessage_LinkVisibility, Definition_Options_VisualMessages_NoDataMessage_Title, Definition_Options_VisualMessages_NoDataMessage_TitleVisibility, Definition_TopicIdentifierDeclaration and SourceEntity_SourceTemplate_TopicReference.
    * Modified cmdlet New-QSTemplate: added parameters Definition_Options_VisualMessages_NoDataMessage_Description, Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility, Definition_Options_VisualMessages_NoDataMessage_Enabled, Definition_Options_VisualMessages_NoDataMessage_LinkText, Definition_Options_VisualMessages_NoDataMessage_LinkUrl, Definition_Options_VisualMessages_NoDataMessage_LinkVisibility, Definition_Options_VisualMessages_NoDataMessage_Title, Definition_Options_VisualMessages_NoDataMessage_TitleVisibility, Definition_TopicConfiguration and SourceEntity_SourceAnalysis_TopicReference.
    * Modified cmdlet Update-QSAnalysis: added parameters Definition_Options_VisualMessages_NoDataMessage_Description, Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility, Definition_Options_VisualMessages_NoDataMessage_Enabled, Definition_Options_VisualMessages_NoDataMessage_LinkText, Definition_Options_VisualMessages_NoDataMessage_LinkUrl, Definition_Options_VisualMessages_NoDataMessage_LinkVisibility, Definition_Options_VisualMessages_NoDataMessage_Title, Definition_Options_VisualMessages_NoDataMessage_TitleVisibility, Definition_TopicIdentifierDeclaration and SourceEntity_SourceTemplate_TopicReference.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_BedrockManagedKnowledgeBase, Capabilities_BoxKnowledgeBase, Capabilities_ConfluenceKnowledgeBase, Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase, Capabilities_CreateAndUpdateBoxKnowledgeBase, Capabilities_CreateAndUpdateConfluenceKnowledgeBase, Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase, Capabilities_CreateAndUpdateIDCKnowledgeBase, Capabilities_CreateAndUpdateKnowledgeBases, Capabilities_CreateAndUpdateOneDriveKnowledgeBase, Capabilities_CreateAndUpdateQBusinessKnowledgeBase, Capabilities_CreateAndUpdateS3KnowledgeBase, Capabilities_CreateAndUpdateSharePointKnowledgeBase, Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase, Capabilities_GoogleDriveKnowledgeBase, Capabilities_IDCKnowledgeBase, Capabilities_OneDriveKnowledgeBase, Capabilities_QBusinessKnowledgeBase, Capabilities_S3KnowledgeBase, Capabilities_ShareBedrockManagedKnowledgeBase, Capabilities_ShareBoxKnowledgeBase, Capabilities_ShareConfluenceKnowledgeBase, Capabilities_ShareGoogleDriveKnowledgeBase, Capabilities_ShareIDCKnowledgeBase, Capabilities_ShareKnowledgeBases, Capabilities_ShareOneDriveKnowledgeBase, Capabilities_SharePointKnowledgeBase, Capabilities_ShareQBusinessKnowledgeBase, Capabilities_ShareS3KnowledgeBase, Capabilities_ShareSharePointKnowledgeBase, Capabilities_ShareWebCrawlerKnowledgeBase, Capabilities_UseBedrockManagedKnowledgeBase, Capabilities_UseBoxKnowledgeBase, Capabilities_UseConfluenceKnowledgeBase, Capabilities_UseGoogleDriveKnowledgeBase, Capabilities_UseIDCKnowledgeBase, Capabilities_UseOneDriveKnowledgeBase, Capabilities_UseQBusinessKnowledgeBase, Capabilities_UseS3KnowledgeBase, Capabilities_UseSharePointKnowledgeBase, Capabilities_UseWebCrawlerKnowledgeBase and Capabilities_WebCrawlerKnowledgeBase.
    * Modified cmdlet Update-QSDashboard: added parameters Definition_Options_VisualMessages_NoDataMessage_Description, Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility, Definition_Options_VisualMessages_NoDataMessage_Enabled, Definition_Options_VisualMessages_NoDataMessage_LinkText, Definition_Options_VisualMessages_NoDataMessage_LinkUrl, Definition_Options_VisualMessages_NoDataMessage_LinkVisibility, Definition_Options_VisualMessages_NoDataMessage_Title, Definition_Options_VisualMessages_NoDataMessage_TitleVisibility, Definition_TopicIdentifierDeclaration and SourceEntity_SourceTemplate_TopicReference.
    * Modified cmdlet Update-QSTemplate: added parameters Definition_Options_VisualMessages_NoDataMessage_Description, Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility, Definition_Options_VisualMessages_NoDataMessage_Enabled, Definition_Options_VisualMessages_NoDataMessage_LinkText, Definition_Options_VisualMessages_NoDataMessage_LinkUrl, Definition_Options_VisualMessages_NoDataMessage_LinkVisibility, Definition_Options_VisualMessages_NoDataMessage_Title, Definition_Options_VisualMessages_NoDataMessage_TitleVisibility, Definition_TopicConfiguration and SourceEntity_SourceAnalysis_TopicReference.
  * Amazon Resilience Hub V2
    * Added cmdlet Get-RH2ResolvedTestRunTargetResourceList leveraging the ListResolvedTestRunTargetResources service API.
    * Added cmdlet Get-RH2Test leveraging the GetTest service API.
    * Added cmdlet Get-RH2TestList leveraging the ListTests service API.
    * Added cmdlet Get-RH2TestRun leveraging the GetTestRun service API.
    * Added cmdlet Get-RH2TestRunEventList leveraging the ListTestRunEvents service API.
    * Added cmdlet Get-RH2TestRunList leveraging the ListTestRuns service API.
    * Added cmdlet Get-RH2TestRunSourceList leveraging the ListTestRunSources service API.
    * Added cmdlet Get-RH2TestSourceList leveraging the ListTestSources service API.
    * Added cmdlet Get-RH2TestTemplate leveraging the GetTestTemplate service API.
    * Added cmdlet Get-RH2TestTemplateList leveraging the ListTestTemplates service API.
    * Added cmdlet New-RH2Test leveraging the CreateTest service API.
    * Added cmdlet Remove-RH2Test leveraging the DeleteTest service API.
    * Added cmdlet Remove-RH2TestSource leveraging the DeleteTestSources service API.
    * Added cmdlet Start-RH2TestRun leveraging the StartTestRun service API.
    * Added cmdlet Stop-RH2TestRun leveraging the StopTestRun service API.
    * Added cmdlet Update-RH2Test leveraging the UpdateTest service API.
    * Added cmdlet Write-RH2TestSource leveraging the PutTestSources service API.
    * Modified cmdlet Get-RH2ReportList: added parameter TestRunId.

### 5.0.266 (2026-07-31 03:50Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.301.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.265 (2026-07-30 19:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.300.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCEvaluator: added parameters EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken, EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId, EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort, EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature and EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP.
    * Modified cmdlet Update-BACCEvaluator: added parameters EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_MaxOutputToken, EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_ModelId, EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Reasoning_Effort, EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_Temperature and EvaluatorConfig_LlmAsAJudge_ModelConfig_ResponsesEvaluatorModelConfig_TopP.
  * Amazon Identity and Access Management
    * Modified cmdlet Test-IAMCustomPolicy: added parameter OrderedOrganizationPolicyInputList.
    * Modified cmdlet Test-IAMPrincipalPolicy: added parameter PolicyExclusionList.
  * Amazon Managed Streaming for Apache Kafka (MSK)
    * Added cmdlet Get-MSKChannelDetail leveraging the DescribeChannel service API.
    * Added cmdlet Get-MSKChannelList leveraging the ListChannels service API.
    * Added cmdlet New-MSKChannel leveraging the CreateChannel service API.
    * Added cmdlet Remove-MSKChannel leveraging the DeleteChannel service API.
    * Added cmdlet Update-MSKChannel leveraging the UpdateChannel service API.
  * Amazon PricingPlanManager. Added cmdlets to support the service. Cmdlets for the service have the noun prefix PPM and can be listed using the command 'Get-AWSCmdletName -Service PPM'.

### 5.0.264 (2026-07-29 19:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.299.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2TransitGatewayPolicyTableEntry leveraging the ModifyTransitGatewayPolicyTableEntry service API.
    * Added cmdlet New-EC2TransitGatewayPolicyTableEntry leveraging the CreateTransitGatewayPolicyTableEntry service API.
    * Added cmdlet Remove-EC2TransitGatewayPolicyTableEntry leveraging the DeleteTransitGatewayPolicyTableEntry service API.
    * Modified cmdlet Get-EC2TransitGatewayPolicyTableEntry: added parameter NoAutoIteration.
  * Amazon GameLiftStreams
    * Added cmdlet Get-GMLSApplicationShaderCacheList leveraging the ListApplicationShaderCaches service API.
    * Added cmdlet Get-GMLSStreamUrl leveraging the GetStreamUrl service API.
    * Added cmdlet Get-GMLSStreamUrlList leveraging the ListStreamUrls service API.
    * Added cmdlet New-GMLSStreamUrl leveraging the CreateStreamUrl service API.
    * Added cmdlet Revoke-GMLSStreamUrl leveraging the RevokeStreamUrl service API.
  * Amazon Glue
    * Modified cmdlet Register-GLUEConnectionType: added parameters ConnectionProperties_Url_Format, ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Password_Format, ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Username_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCode_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCodeUrl_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientId_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientSecret_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Prompt_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RedirectUri_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Scope_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_TokenUrl_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientId_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientSecret_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_Scope_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_TokenUrl_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_JwtToken_Format, ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_TokenUrl_Format, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_BetweenConfiguration_HighBoundKey, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_BetweenConfiguration_LowBoundKey, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_BetweenConfiguration_Template, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_DateTimeFormat, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_FilterMode, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_FilterStringConfiguration_QueryParameterName, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_FilterStringConfiguration_QuoteCharacter, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_FilterStringConfiguration_QuoteStringValue, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_OperatorMapping, RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_StripQuote, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_BetweenConfiguration_HighBoundKey, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_BetweenConfiguration_LowBoundKey, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_BetweenConfiguration_Template, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_DateTimeFormat, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_FilterMode, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_FilterStringConfiguration_QueryParameterName, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_FilterStringConfiguration_QuoteCharacter, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_FilterStringConfiguration_QuoteStringValue, RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_OperatorMapping and RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_StripQuote.
  * Amazon IoT SiteWise
    * Added cmdlet Add-IOTSWDataSegmentsToDatasetBatch leveraging the BatchAssociateDataSegmentsToDataset service API.
    * Added cmdlet Get-IOTSWApplication leveraging the DescribeApplication service API.
    * Added cmdlet Get-IOTSWApplicationList leveraging the ListApplications service API.
    * Added cmdlet Get-IOTSWCaptureData leveraging the GetCaptureData service API.
    * Added cmdlet Get-IOTSWDatasetDataSegmentList leveraging the ListDatasetDataSegments service API.
    * Added cmdlet Get-IOTSWDatasetDataSegmentRelationshipList leveraging the ListDatasetDataSegmentRelationships service API.
    * Added cmdlet Get-IOTSWDatasetExportJob leveraging the DescribeDatasetExportJob service API.
    * Added cmdlet Get-IOTSWDatasetExportJobList leveraging the ListDatasetExportJobs service API.
    * Added cmdlet Get-IOTSWEnrichmentJob leveraging the DescribeEnrichmentJob service API.
    * Added cmdlet Get-IOTSWEnrichmentJobList leveraging the ListEnrichmentJobs service API.
    * Added cmdlet Get-IOTSWPipeline leveraging the DescribePipeline service API.
    * Added cmdlet Get-IOTSWPipelineExecution leveraging the DescribePipelineExecution service API.
    * Added cmdlet Get-IOTSWPipelineExecutionList leveraging the ListPipelineExecutions service API.
    * Added cmdlet Get-IOTSWPipelineList leveraging the ListPipelines service API.
    * Added cmdlet Get-IOTSWQueryExecution leveraging the DescribeQuery service API.
    * Added cmdlet Get-IOTSWQueryExecutionList leveraging the ListQueries service API.
    * Added cmdlet Get-IOTSWQueryExecutionResult leveraging the GetQueryResults service API.
    * Added cmdlet Get-IOTSWSearch leveraging the DescribeSearch service API.
    * Added cmdlet Get-IOTSWSearchList leveraging the ListSearches service API.
    * Added cmdlet Get-IOTSWSearchResult leveraging the GetSearchResults service API.
    * Added cmdlet Get-IOTSWTask leveraging the DescribeTask service API.
    * Added cmdlet Get-IOTSWTaskList leveraging the ListTasks service API.
    * Added cmdlet Get-IOTSWWorkspace leveraging the DescribeWorkspace service API.
    * Added cmdlet Get-IOTSWWorkspaceList leveraging the ListWorkspaces service API.
    * Added cmdlet New-IOTSWApplication leveraging the CreateApplication service API.
    * Added cmdlet New-IOTSWDatasetExportJob leveraging the CreateDatasetExportJob service API.
    * Added cmdlet New-IOTSWEnrichmentJob leveraging the CreateEnrichmentJob service API.
    * Added cmdlet New-IOTSWPipeline leveraging the CreatePipeline service API.
    * Added cmdlet New-IOTSWTask leveraging the CreateTask service API.
    * Added cmdlet New-IOTSWWorkspace leveraging the CreateWorkspace service API.
    * Added cmdlet Remove-IOTSWApplication leveraging the DeleteApplication service API.
    * Added cmdlet Remove-IOTSWDataSegmentsFromDatasetBatch leveraging the BatchDisassociateDataSegmentsFromDataset service API.
    * Added cmdlet Remove-IOTSWDatasetDataSegmentBatch leveraging the BatchDeleteDatasetDataSegments service API.
    * Added cmdlet Remove-IOTSWPipeline leveraging the DeletePipeline service API.
    * Added cmdlet Remove-IOTSWTask leveraging the DeleteTask service API.
    * Added cmdlet Remove-IOTSWWorkspace leveraging the DeleteWorkspace service API.
    * Added cmdlet Start-IOTSWPipelineExecution leveraging the StartPipelineExecution service API.
    * Added cmdlet Start-IOTSWQueryExecution leveraging the StartQuery service API.
    * Added cmdlet Start-IOTSWSearch leveraging the StartSearch service API.
    * Added cmdlet Stop-IOTSWEnrichmentJob leveraging the CancelEnrichmentJob service API.
    * Added cmdlet Stop-IOTSWPipelineExecution leveraging the CancelPipelineExecution service API.
    * Added cmdlet Stop-IOTSWQueryExecution leveraging the CancelQuery service API.
    * Added cmdlet Update-IOTSWPipeline leveraging the UpdatePipeline service API.
    * Added cmdlet Update-IOTSWTask leveraging the UpdateTask service API.
    * Added cmdlet Update-IOTSWWorkspace leveraging the UpdateWorkspace service API.
    * Modified cmdlet Get-IOTSWBulkImportJob: added parameter WorkspaceName.
    * Modified cmdlet Get-IOTSWBulkImportJobList: added parameter WorkspaceName.
    * Modified cmdlet Get-IOTSWDataset: added parameters DatasetVersion and WorkspaceName.
    * Modified cmdlet Get-IOTSWDatasetList: added parameters DatasetType and WorkspaceName.
    * Modified cmdlet Get-IOTSWLoggingOption: added parameter WorkspaceName.
    * Modified cmdlet Get-IOTSWTimeSeries: added parameter WorkspaceName.
    * Modified cmdlet Get-IOTSWTimeSeriesList: added parameter WorkspaceName.
    * Modified cmdlet New-IOTSWBulkImportJob: added parameters DatasetId, JobConfiguration_FileFormat_Annotation, JobConfiguration_FileFormat_Mp4 and WorkspaceName.
    * Modified cmdlet New-IOTSWDataset: added parameters DatasetConfig_Session_SessionEndTimestamp_OffsetInNano, DatasetConfig_Session_SessionEndTimestamp_TimeInSecond, DatasetConfig_Session_SessionStartTimestamp_OffsetInNano, DatasetConfig_Session_SessionStartTimestamp_TimeInSecond, DatasetType, Metadata and WorkspaceName.
    * Modified cmdlet Remove-IOTSWDataset: added parameter WorkspaceName.
    * Modified cmdlet Remove-IOTSWTimeSeries: added parameter WorkspaceName.
    * Modified cmdlet Update-IOTSWDataset: added parameters DatasetConfig_Session_SessionEndTimestamp_OffsetInNano, DatasetConfig_Session_SessionEndTimestamp_TimeInSecond, DatasetConfig_Session_SessionStartTimestamp_OffsetInNano, DatasetConfig_Session_SessionStartTimestamp_TimeInSecond, Metadata and WorkspaceName.
    * Modified cmdlet Write-IOTSWLoggingOption: added parameter WorkspaceName.

### 5.0.263 (2026-07-28 19:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.298.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_AdditionalHeaderClaim, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_AdditionalPayloadClaim, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_PrivateKeySource_KmsKeySource_KmsKeyArn and Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_SigningAlgorithm.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_AdditionalHeaderClaim, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_AdditionalPayloadClaim, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_PrivateKeySource_KmsKeySource_KmsKeyArn and Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateKeyJwtConfig_SigningAlgorithm.
  * Amazon Trusted Advisor
    * Added cmdlet Get-TARecommendationsForResourceList leveraging the ListRecommendationsForResource service API.

### 5.0.262 (2026-07-27 19:15Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.297.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Account
    * Added cmdlet Get-ACCTPrimaryEmailUpdateStatus leveraging the GetPrimaryEmailUpdateStatus service API.
  * Amazon EMR Containers
    * Added cmdlet Update-EMRCVirtualCluster leveraging the UpdateVirtualCluster service API.
    * Modified cmdlet New-EMRCVirtualCluster: added parameters SchedulerConfiguration_MaxConcurrentJobRun and SchedulerConfiguration_MaxInQueueJobRun.
  * Amazon Glue
    * Added cmdlet Get-GLUEDataQualityRulesetEvaluationRunBatch leveraging the BatchGetDataQualityRulesetEvaluationRun service API.
    * Modified cmdlet Get-GLUEDataQualityRuleRecommendationRunList: added parameter Tag.
    * Modified cmdlet Start-GLUEDataQualityRuleRecommendationRun: added parameter AdditionalRunOptions_CustomLogGroupPrefix.
    * Modified cmdlet Start-GLUEDataQualityRulesetEvaluationRun: added parameters AdditionalRunOptions_DataQualityRuleResults_CatalogTableConfig_CatalogId, AdditionalRunOptions_DataQualityRuleResults_CatalogTableConfig_DatabaseName, AdditionalRunOptions_DataQualityRuleResults_CatalogTableConfig_S3Location, AdditionalRunOptions_DataQualityRuleResults_CatalogTableConfig_TableName, AdditionalRunOptions_DataQualityRuleResults_WriteDataQualityRuleResultsEnabled, AdditionalRunOptions_ObservationMode, AdditionalRunOptions_ObservationResults_CatalogTableConfig_CatalogId, AdditionalRunOptions_ObservationResults_CatalogTableConfig_DatabaseName, AdditionalRunOptions_ObservationResults_CatalogTableConfig_S3Location, AdditionalRunOptions_ObservationResults_CatalogTableConfig_TableName, AdditionalRunOptions_ObservationResults_WriteObservationResultsEnabled, AdditionalRunOptions_ObservationScope, AdditionalRunOptions_ProfilingResults_CatalogTableConfig_CatalogId, AdditionalRunOptions_ProfilingResults_CatalogTableConfig_DatabaseName, AdditionalRunOptions_ProfilingResults_CatalogTableConfig_S3Location, AdditionalRunOptions_ProfilingResults_CatalogTableConfig_TableName, AdditionalRunOptions_ProfilingResults_DistributionResults_CatalogTableConfig_CatalogId, AdditionalRunOptions_ProfilingResults_DistributionResults_CatalogTableConfig_DatabaseName, AdditionalRunOptions_ProfilingResults_DistributionResults_CatalogTableConfig_S3Location, AdditionalRunOptions_ProfilingResults_DistributionResults_CatalogTableConfig_TableName, AdditionalRunOptions_ProfilingResults_DistributionResults_WriteDistributionResultsEnabled, AdditionalRunOptions_ProfilingResults_WriteProfilingResultsEnabled, AdditionalRunOptions_RowLevelResults_CatalogTableConfig_CatalogId, AdditionalRunOptions_RowLevelResults_CatalogTableConfig_DatabaseName, AdditionalRunOptions_RowLevelResults_CatalogTableConfig_S3Location, AdditionalRunOptions_RowLevelResults_CatalogTableConfig_TableName, AdditionalRunOptions_RowLevelResults_MaxRowsToWrite and AdditionalRunOptions_RowLevelResults_ResultType.
  * Amazon Partner Central Account API
    * Modified cmdlet Start-PCAAProfileUpdateTask: added parameters TaskDetails_Headquarters_CountryCode and TaskDetails_Headquarters_SubdivisionCode.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameter Governance_DefaultCategoryEffect.
    * Modified cmdlet Update-QSCustomPermission: added parameter Governance_DefaultCategoryEffect.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMAIRecommendationJob: added parameters AdapterSource_ModelPackageArn and AdapterSource_S3Uris.
    * Modified cmdlet New-SMOptimizationJob: added parameter TrainingPlanArn.

### 5.0.261 (2026-07-24 19:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.296.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Artifact
    * Added cmdlet Write-ARTComplianceInquiryFeedback leveraging the PutComplianceInquiryFeedback service API.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPAdminUserAuthFactor leveraging the AdminGetUserAuthFactors service API.

### 5.0.260 (2026-07-23 19:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.295.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCBrowser: added parameter FilesystemConfiguration.
    * Modified cmdlet New-BACCCodeInterpreter: added parameter FilesystemConfiguration.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACBrowserSession: added parameter FilesystemConfiguration.
    * Modified cmdlet Start-BACCodeInterpreterSession: added parameter FilesystemConfiguration.
  * Amazon DataZone
    * Added cmdlet Start-DZNotebookSync leveraging the StartNotebookSync service API.
  * Amazon Elemental MediaPackage v2
    * Modified cmdlet New-MPV2Channel: added parameter OutputLockingMode.
    * Modified cmdlet New-MPV2OriginEndpoint: added parameter Segment_OutputTimestampMode.
    * Modified cmdlet Update-MPV2OriginEndpoint: added parameter Segment_OutputTimestampMode.
  * Amazon GameLiftStreams
    * Modified cmdlet Start-GMLSStreamSession: added parameters DisplayConfiguration_Resolution_Height and DisplayConfiguration_Resolution_Width.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_UseBrowserExtension, Capabilities_UseExcelAddInExtension, Capabilities_UseOutlookAddInExtension, Capabilities_UsePowerpointAddInExtension and Capabilities_UseWordAddInExtension.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_UseBrowserExtension, Capabilities_UseExcelAddInExtension, Capabilities_UseOutlookAddInExtension, Capabilities_UsePowerpointAddInExtension and Capabilities_UseWordAddInExtension.
  * Amazon Redshift Data API Service
    * Added cmdlet Get-RSDSessionList leveraging the ListSessions service API.
    * Modified cmdlet Get-RSDStatement: added parameter WaitTimeSecond.
    * Modified cmdlet Get-RSDStatementResult: added parameter WaitTimeSecond.
    * Modified cmdlet Get-RSDStatementResultV2: added parameter WaitTimeSecond.
    * Modified cmdlet Push-RSDBatchStatement: added parameters ExecutionMode and WaitTimeSecond.
    * Modified cmdlet Send-RSDStatement: added parameter WaitTimeSecond.

### 5.0.259 (2026-07-22 19:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.294.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon ARC - Region switch
    * Modified cmdlet Start-ARCPlanExecution: added parameter ClientToken.
  * Amazon Parallel Computing Service
    * Modified cmdlet New-PCSComputeNodeGroup: added parameters NodeLifecycleActions_ScriptCachingPolicy, NodeLifecycleActions_Stages_NodeBootstrapped and NodeLifecycleActions_Stages_NodeReady.
    * Modified cmdlet Update-PCSComputeNodeGroup: added parameters NodeLifecycleActions_ScriptCachingPolicy, NodeLifecycleActions_Stages_NodeBootstrapped and NodeLifecycleActions_Stages_NodeReady.
  * Amazon Partner Central Account API
    * Added cmdlet Get-PCAAQualificationsAssociationDetail leveraging the GetQualificationsAssociationDetails service API.
    * Added cmdlet Get-PCAAQualificationsAssociationTask leveraging the GetQualificationsAssociationTask service API.
    * Added cmdlet Get-PCAAQualificationsDisassociationTask leveraging the GetQualificationsDisassociationTask service API.
    * Added cmdlet Start-PCAAQualificationsAssociationTask leveraging the StartQualificationsAssociationTask service API.
    * Added cmdlet Start-PCAAQualificationsDisassociationTask leveraging the StartQualificationsDisassociationTask service API.
  * Amazon Prometheus Service
    * Modified cmdlet New-PROMScraper: added parameter Destination_CloudWatchConfiguration_DatasetArn.
    * Modified cmdlet Update-PROMScraper: added parameter Destination_CloudWatchConfiguration_DatasetArn.

### 5.0.258 (2026-07-21 19:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.293.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon EMR Containers
    * Added cmdlet Remove-EMRCSecurityConfiguration leveraging the DeleteSecurityConfiguration service API.
    * Modified cmdlet New-EMRCSecurityConfiguration: added parameters SecurityConfigurationData_AuthenticationConfiguration_IamConfiguration_SystemRole, SecurityConfigurationData_AuthenticationConfiguration_IdentityCenterConfiguration_EmrIdentityCenterApplicationARN, SecurityConfigurationData_AuthenticationConfiguration_IdentityCenterConfiguration_EnableIdentityCenter, SecurityConfigurationData_AuthenticationConfiguration_IdentityCenterConfiguration_IdentityCenterApplicationAssignmentRequired and SecurityConfigurationData_AuthenticationConfiguration_IdentityCenterConfiguration_IdentityCenterInstanceARN.
  * Amazon EntityResolution
    * Modified cmdlet New-ERESMatchingWorkflow: added parameter ResolutionTechniques_EnableRealTimeMatching.
    * Modified cmdlet Update-ERESMatchingWorkflow: added parameter ResolutionTechniques_EnableRealTimeMatching.
  * Amazon Invoicing
    * Added cmdlet Confirm-INVProcurementPortalValidation leveraging the VerifyProcurementPortalValidation service API.
    * Added cmdlet Send-INVProcurementPortalValidation leveraging the SendProcurementPortalValidation service API.
  * Amazon Redshift
    * Added cmdlet Edit-RSQev2IdcApplication leveraging the ModifyQev2IdcApplication service API.
    * Added cmdlet Get-RSQev2IdcApplication leveraging the DescribeQev2IdcApplications service API.
    * Added cmdlet New-RSQev2IdcApplication leveraging the CreateQev2IdcApplication service API.
    * Added cmdlet Remove-RSQev2IdcApplication leveraging the DeleteQev2IdcApplication service API.
  * Amazon Timestream InfluxDB
    * Modified cmdlet New-TIDBDbParameterGroup: added parameters Parameters_InfluxDBv3Core_PluginRepositorySecretArn, Parameters_InfluxDBv3Core_PluginRepositoryUrl, Parameters_InfluxDBv3Enterprise_PluginRepositorySecretArn and Parameters_InfluxDBv3Enterprise_PluginRepositoryUrl.

### 5.0.257 (2026-07-20 19:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.292.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_Connector_Source_Version.
    * Modified cmdlet Update-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_Connector_Source_Version.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACAgentRuntime: added parameters McpMethod and McpName.
    * Modified cmdlet Invoke-BACHarness: added parameters Baggage, Model_GeminiModelConfig_AdditionalParam, TraceId, TraceParent and TraceState.
  * Amazon Elemental MediaTailor
    * Modified cmdlet Set-EMTPlaybackConfiguration: added parameters AdsPersonalizationConcurrency_EnableVodVastParallelization, AdsPersonalizationConcurrency_MaxConcurrentAdsRequest, AdsPersonalizationTimeouts_AdsRequestTimeoutMillisecond, AdsPersonalizationTimeouts_LiveMaximumAdsPersonalizationTimeMillisecond, AdsPersonalizationTimeouts_PrefetchAdsRequestTimeoutMillisecond, AdsPersonalizationTimeouts_PrefetchMaximumAdsPersonalizationTimeMillisecond and AdsPersonalizationTimeouts_VodMaximumAdsPersonalizationTimeMillisecond.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_InboundEmailTrigger, Capabilities_QuickEventTrigger, Capabilities_ScheduleTrigger and Capabilities_Trigger.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_InboundEmailTrigger, Capabilities_QuickEventTrigger, Capabilities_ScheduleTrigger and Capabilities_Trigger.
  * Amazon Simple Email Service V2 (SES V2)
    * Added cmdlet Write-SES2AccountPricingAttribute leveraging the PutAccountPricingAttributes service API.

### 5.0.256 (2026-07-17 19:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.291.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Cognito Identity Provider
    * Modified cmdlet New-CGIPUserImportJob: added parameter PasswordHashingAlgorithm.
    * Modified cmdlet New-CGIPUserPool: added parameters SmsConfiguration_EumsSms_CallerArn, SmsConfiguration_EumsSms_ConfigurationSetName, SmsConfiguration_EumsSms_ExternalId, SmsConfiguration_EumsSms_InEntityId, SmsConfiguration_EumsSms_InTemplateId, SmsConfiguration_EumsSms_OriginationIdentity and SmsConfiguration_EumsSms_Region.
    * Modified cmdlet Update-CGIPUserPool: added parameters SmsConfiguration_EumsSms_CallerArn, SmsConfiguration_EumsSms_ConfigurationSetName, SmsConfiguration_EumsSms_ExternalId, SmsConfiguration_EumsSms_InEntityId, SmsConfiguration_EumsSms_InTemplateId, SmsConfiguration_EumsSms_OriginationIdentity and SmsConfiguration_EumsSms_Region.
  * Amazon GameLiftStreams
    * Modified cmdlet Start-GMLSStreamSession: added parameter RoleArn.
  * Amazon Oracle Database@Amazon Web Services
    * Modified cmdlet Initialize-ODBService: added parameter AutonomousDatabaseOciAwsSecretsManagerIntegration.
    * Modified cmdlet New-ODBAutonomousDatabase: added parameters AdminPasswordSource, AdminPasswordSourceConfiguration_CustomerManagedAwsSecret_ExternalIdType, AdminPasswordSourceConfiguration_CustomerManagedAwsSecret_IamRoleArn and AdminPasswordSourceConfiguration_CustomerManagedAwsSecret_SecretId.
    * Modified cmdlet New-ODBAutonomousDatabaseWallet: added parameters PasswordSource, PasswordSourceConfiguration_CustomerManagedAwsSecret_ExternalIdType, PasswordSourceConfiguration_CustomerManagedAwsSecret_IamRoleArn and PasswordSourceConfiguration_CustomerManagedAwsSecret_SecretId.
    * Modified cmdlet Update-ODBAutonomousDatabase: added parameters AdminPasswordSource, AdminPasswordSourceConfiguration_CustomerManagedAwsSecret_ExternalIdType, AdminPasswordSourceConfiguration_CustomerManagedAwsSecret_IamRoleArn and AdminPasswordSourceConfiguration_CustomerManagedAwsSecret_SecretId.
  * Amazon Relational Database Service
    * Modified cmdlet New-RDSDBCluster: added parameter AssociatedRole.
    * Modified cmdlet Restore-RDSDBClusterFromS3: added parameter AssociatedRole.
    * Modified cmdlet Restore-RDSDBClusterFromSnapshot: added parameter AssociatedRole.
    * Modified cmdlet Restore-RDSDBClusterToPointInTime: added parameter AssociatedRole.

### 5.0.255 (2026-07-16 19:11Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.290.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Chime SDK Voice
    * Modified cmdlet New-CHMVOVoiceConnectorGroup: added parameter CallDistributionType.
    * Modified cmdlet Update-CHMVOVoiceConnectorGroup: added parameter CallDistributionType.
  * Amazon Sustainability
    * Added cmdlet Get-SUSTEstimatedWaterAllocation leveraging the GetEstimatedWaterAllocation service API.
    * Added cmdlet Get-SUSTEstimatedWaterAllocationDimensionValue leveraging the GetEstimatedWaterAllocationDimensionValues service API.

### 5.0.254 (2026-07-15 19:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.289.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCHarness: added parameter Model_GeminiModelConfig_AdditionalParam.
    * Modified cmdlet Update-BACCHarness: added parameter Model_GeminiModelConfig_AdditionalParam.
  * Amazon HealthLake
    * Added cmdlet Get-AHLDataTransformationJobDetail leveraging the DescribeDataTransformationJob service API.
    * Added cmdlet Get-AHLDataTransformationJobList leveraging the ListDataTransformationJobs service API.
    * Added cmdlet Get-AHLDataTransformationProfile leveraging the GetDataTransformationProfile service API.
    * Added cmdlet Get-AHLDataTransformationProfileList leveraging the ListDataTransformationProfiles service API.
    * Added cmdlet Get-AHLDataTransformationProfileVersionList leveraging the ListDataTransformationProfileVersions service API.
    * Added cmdlet New-AHLDataTransformationProfile leveraging the CreateDataTransformationProfile service API.
    * Added cmdlet Publish-AHLDataTransformationProfile leveraging the PublishDataTransformationProfile service API.
    * Added cmdlet Remove-AHLDataTransformationProfile leveraging the DeleteDataTransformationProfile service API.
    * Added cmdlet Start-AHLDataTransformationJob leveraging the StartDataTransformationJob service API.
    * Added cmdlet Update-AHLDataTransformationProfile leveraging the UpdateDataTransformationProfile service API.
    * Added cmdlet Update-AHLProfileWithAgent leveraging the UpdateProfileWithAgent service API.
    * Modified cmdlet Start-AHLFHIRImportJob: added parameters DriftDetectionEnabled, InputFormat and ProfileId.
  * Amazon Payment Cryptography Data
    * Modified cmdlet New-PAYCDAuthRequestCryptogram: added parameters SessionKeyDerivationAttributes_UnionPay_ApplicationTransactionCounter, SessionKeyDerivationAttributes_UnionPay_PanSequenceNumber and SessionKeyDerivationAttributes_UnionPay_PrimaryAccountNumber.
    * Modified cmdlet Test-PAYCDAuthRequestCryptogram: added parameters SessionKeyDerivationAttributes_UnionPay_ApplicationTransactionCounter, SessionKeyDerivationAttributes_UnionPay_PanSequenceNumber and SessionKeyDerivationAttributes_UnionPay_PrimaryAccountNumber.
  * Amazon Relational Database Service
    * Modified cmdlet Edit-RDSDBCluster: added parameter EngineLifecycleSupport.
    * Modified cmdlet Edit-RDSDBInstance: added parameter EngineLifecycleSupport.

### 5.0.253 (2026-07-14 19:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.288.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Search-CONNRule leveraging the SearchRules service API.
  * Amazon Elastic Disaster Recovery Service
    * Modified cmdlet New-EDRSLaunchConfigurationTemplate: added parameter RecoveryMode.
    * Modified cmdlet Update-EDRSLaunchConfiguration: added parameter RecoveryMode.
    * Modified cmdlet Update-EDRSLaunchConfigurationTemplate: added parameter RecoveryMode.
  * Amazon EMR Containers
    * Modified cmdlet New-EMRCManagedEndpoint: added parameters ConfigurationOverrides_MonitoringConfiguration_S3MonitoringConfiguration_EncryptionKeyArn and SessionIdleTimeoutInMinute.
    * Modified cmdlet New-EMRCVirtualCluster: added parameter SessionEnabled.
    * Modified cmdlet Start-EMRCJobRun: added parameter ConfigurationOverrides_MonitoringConfiguration_S3MonitoringConfiguration_EncryptionKeyArn.
  * Amazon MQ
    * Modified cmdlet New-MQBroker: added parameter StorageSize.
    * Modified cmdlet Update-MQBroker: added parameter StorageSize.

### 5.0.252 (2026-07-13 19:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.287.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elasticsearch
    * Modified cmdlet New-ESDomain: added parameters EngineMode and UseCase.
    * Modified cmdlet Update-ESDomainConfig: added parameters EngineMode and UseCase.
  * Amazon Redshift Serverless
    * Modified cmdlet Restore-RSSFromRecoveryPoint: added parameter MaintainIntegration.
    * Modified cmdlet Restore-RSSFromSnapshot: added parameter MaintainIntegration.

### 5.0.251 (2026-07-10 19:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.286.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * 
    * Modified cmdlet Set-AWSSSOSessionConfiguration: parameter SSORegion is not mandatory anymore.
  * Amazon CloudWatch
    * Modified cmdlet Get-CWAnomalyDetector: added parameter AnomalyDetectorId.
    * Modified cmdlet Remove-CWAnomalyDetector: added parameter AnomalyDetectorId.
  * Amazon Lambda
    * Modified cmdlet New-LMCapacityProvider: added parameters TelemetryConfig_LoggingConfig_LogGroup and TelemetryConfig_LoggingConfig_SystemLogLevel.
    * Modified cmdlet Update-LMCapacityProvider: added parameters TelemetryConfig_LoggingConfig_LogGroup and TelemetryConfig_LoggingConfig_SystemLogLevel.
  * Amazon License Manager
    * Modified cmdlet New-LICMLicenseVersion: added parameter ResetUsage.
  * Amazon QuickSight
    * Added cmdlet New-QSKnowledgeBase leveraging the CreateKnowledgeBase service API.
    * Added cmdlet Update-QSKnowledgeBase leveraging the UpdateKnowledgeBase service API.
    * Modified cmdlet New-QSDataSource: added parameters DataSourceParameters_FMKBParameters_KnowledgeBaseArn, DataSourceParameters_FMKBParameters_LinkedDataSourceId, DataSourceParameters_GoogleDriveParameters_AuthType, DataSourceParameters_OneDriveParameters_AuthType, DataSourceParameters_OneDriveParameters_ClientId, DataSourceParameters_OneDriveParameters_TenantId, DataSourceParameters_SharePointParameters_AuthType, DataSourceParameters_SharePointParameters_ClientId, DataSourceParameters_SharePointParameters_SharePointDomain and DataSourceParameters_SharePointParameters_TenantId.
    * Modified cmdlet Update-QSDataSource: added parameters DataSourceParameters_FMKBParameters_KnowledgeBaseArn, DataSourceParameters_FMKBParameters_LinkedDataSourceId, DataSourceParameters_GoogleDriveParameters_AuthType, DataSourceParameters_OneDriveParameters_AuthType, DataSourceParameters_OneDriveParameters_ClientId, DataSourceParameters_OneDriveParameters_TenantId, DataSourceParameters_SharePointParameters_AuthType, DataSourceParameters_SharePointParameters_ClientId, DataSourceParameters_SharePointParameters_SharePointDomain and DataSourceParameters_SharePointParameters_TenantId.

### 5.0.250 (2026-07-09 19:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.285.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Synthetics
    * Modified cmdlet New-CWSYNCanary: added parameter KmsKeyArn.
    * Modified cmdlet Update-CWSYNCanary: added parameter KmsKeyArn.
  * Amazon Connect Service
    * Added cmdlet Remove-CONNContactData leveraging the DeleteContactData service API.
  * Amazon Interactive Video Service
    * Modified cmdlet New-IVSAdConfiguration: added parameters PostRollConfiguration_DurationSecond and PostRollConfiguration_Enabled.
    * Modified cmdlet Update-IVSAdConfiguration: added parameters PostRollConfiguration_DurationSecond and PostRollConfiguration_Enabled.

### 5.0.249 (2026-07-09 00:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.284.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Sign-In Data Plane
    * Added cmdlet Invoke-AMSPIntrospectOAuth2TokenWithIAM leveraging the IntrospectOAuth2TokenWithIAM service API.
    * Added cmdlet New-AMSPOAuth2TokenWithIAM leveraging the CreateOAuth2TokenWithIAM service API.
    * Added cmdlet Revoke-AMSPOAuth2TokenWithIAM leveraging the RevokeOAuth2TokenWithIAM service API.

### 5.0.248 (2026-07-08 19:28Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.283.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCAgentRuntime: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet New-BACCGateway: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet New-BACCHarness: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet New-BACCPaymentManager: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet New-BACCRegistry: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet Update-BACCGateway: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet Update-BACCHarness: added parameter AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet Update-BACCPaymentManager: added parameter AuthorizerConfiguration_CustomJWTAuthorizer_AdvertisedScopeMapping.
    * Modified cmdlet Update-BACCRegistry: added parameter AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_AdvertisedScopeMapping.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2ReplaceRootVolumeTask: added parameter VolumeId.
  * Amazon IoT Wireless
    * Modified cmdlet New-IOTWMulticastGroup: added parameters LoRaWAN_DefaultSessionParameters_DlDr and LoRaWAN_DefaultSessionParameters_DlFreq.
    * Modified cmdlet Update-IOTWMulticastGroup: added parameters LoRaWAN_DefaultSessionParameters_DlDr and LoRaWAN_DefaultSessionParameters_DlFreq.
  * Amazon Location Service Places V2
    * Modified cmdlet Get-GEOPPlace: added parameter AddressNamesMode.
    * Modified cmdlet Invoke-GEOPGeocode: added parameters AddressNamesMode, AddressTranslation and PostalCodeMode.
    * Modified cmdlet Invoke-GEOPReverseGeocode: added parameter AddressNamesMode.
    * Modified cmdlet Invoke-GEOPSuggest: added parameter TravelMode.
    * Modified cmdlet Search-GEOPText: added parameter TravelMode.
  * Amazon Resilience Hub V2
    * Modified cmdlet Get-RH2FailureModeAssessmentList: added parameters AssessmentStatus, EndedBefore, SortBy, SortOrder and StartedAfter.
    * Modified cmdlet Get-RH2ResourceList: added parameters Billable and ResourceType.

### 5.0.247 (2026-07-07 19:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.282.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Config
    * Added cmdlet Get-CFGConnector leveraging the GetConnector service API.
    * Added cmdlet Get-CFGConnectorList leveraging the ListConnectors service API.
    * Added cmdlet Remove-CFGConnector leveraging the DeleteConnector service API.
    * Added cmdlet Write-CFGConnector leveraging the PutConnector service API.
    * Added cmdlet Write-CFGThirdPartyServiceLinkedConfigurationRecorder leveraging the PutThirdPartyServiceLinkedConfigurationRecorder service API.
    * Modified cmdlet Remove-CFGServiceLinkedConfigurationRecorder: added parameter Arn.
    * Modified cmdlet Write-CFGConfigurationRecorder: added parameters ConfigurationRecorder_ConnectorArn, ConfigurationRecorder_ScopeConfiguration_AllRegion, ConfigurationRecorder_ScopeConfiguration_IncludedRegion, ConfigurationRecorder_ScopeConfiguration_ScopeType and ConfigurationRecorder_ScopeConfiguration_ScopeValue.
  * Amazon Connect Service
    * Added cmdlet New-CONNAuthCode leveraging the CreateAuthCode service API.
    * Added cmdlet Remove-CONNSession leveraging the DeleteSession service API.
  * Amazon Inspector2
    * Added cmdlet Get-INS2ConnectorList leveraging the ListConnectors service API.
    * Added cmdlet Get-INS2ConnectorScanConfigurationList leveraging the ListConnectorScanConfigurations service API.
    * Added cmdlet New-INS2Connector leveraging the CreateConnector service API.
    * Added cmdlet Remove-INS2Connector leveraging the DeleteConnector service API.
    * Added cmdlet Update-INS2Connector leveraging the UpdateConnector service API.
    * Added cmdlet Update-INS2ConnectorScanConfiguration leveraging the UpdateConnectorScanConfiguration service API.
    * Modified cmdlet Get-INS2Configuration: added parameter AccountId.
    * Modified cmdlet Get-INS2CoverageList: added parameters FilterCriteria_CloudContainerImageTag, FilterCriteria_CloudContainerRegistryName, FilterCriteria_CloudContainerRepositoryName, FilterCriteria_CloudProvider, FilterCriteria_CloudProviderAccountId, FilterCriteria_CloudProviderOrgId, FilterCriteria_CloudProviderRegion, FilterCriteria_CloudServerlessFunctionName, FilterCriteria_CloudServerlessFunctionRuntime, FilterCriteria_CloudServerlessFunctionTag and FilterCriteria_CloudVmInstanceTag.
    * Modified cmdlet Get-INS2CoverageStatisticList: added parameters FilterCriteria_CloudContainerImageTag, FilterCriteria_CloudContainerRegistryName, FilterCriteria_CloudContainerRepositoryName, FilterCriteria_CloudProvider, FilterCriteria_CloudProviderAccountId, FilterCriteria_CloudProviderOrgId, FilterCriteria_CloudProviderRegion, FilterCriteria_CloudServerlessFunctionName, FilterCriteria_CloudServerlessFunctionRuntime, FilterCriteria_CloudServerlessFunctionTag and FilterCriteria_CloudVmInstanceTag.
    * Modified cmdlet Get-INS2FindingAggregationList: added parameters AggregationRequest_ContainerImageAggregation_Architecture, AggregationRequest_ContainerImageAggregation_CloudAccountId, AggregationRequest_ContainerImageAggregation_CloudOrgId, AggregationRequest_ContainerImageAggregation_CloudPartition, AggregationRequest_ContainerImageAggregation_CloudProvider, AggregationRequest_ContainerImageAggregation_CloudRegion, AggregationRequest_ContainerImageAggregation_ImageDigest, AggregationRequest_ContainerImageAggregation_ImageTag, AggregationRequest_ContainerImageAggregation_InUseCount, AggregationRequest_ContainerImageAggregation_LastInUseAt, AggregationRequest_ContainerImageAggregation_Registry, AggregationRequest_ContainerImageAggregation_Repository, AggregationRequest_ContainerImageAggregation_ResourceId, AggregationRequest_ContainerImageAggregation_SortBy, AggregationRequest_ContainerImageAggregation_SortOrder, AggregationRequest_ImageLayerAggregation_CloudAccountId, AggregationRequest_ImageLayerAggregation_CloudOrgId, AggregationRequest_ImageLayerAggregation_CloudPartition, AggregationRequest_ImageLayerAggregation_CloudProvider, AggregationRequest_ImageLayerAggregation_CloudRegion, AggregationRequest_ServerlessFunctionAggregation_CloudAccountId, AggregationRequest_ServerlessFunctionAggregation_CloudOrgId, AggregationRequest_ServerlessFunctionAggregation_CloudPartition, AggregationRequest_ServerlessFunctionAggregation_CloudProvider, AggregationRequest_ServerlessFunctionAggregation_CloudRegion, AggregationRequest_ServerlessFunctionAggregation_FunctionName, AggregationRequest_ServerlessFunctionAggregation_FunctionTag, AggregationRequest_ServerlessFunctionAggregation_ResourceId, AggregationRequest_ServerlessFunctionAggregation_Runtime, AggregationRequest_ServerlessFunctionAggregation_SortBy, AggregationRequest_ServerlessFunctionAggregation_SortOrder, AggregationRequest_VmInstanceAggregation_CloudAccountId, AggregationRequest_VmInstanceAggregation_CloudOrgId, AggregationRequest_VmInstanceAggregation_CloudPartition, AggregationRequest_VmInstanceAggregation_CloudProvider, AggregationRequest_VmInstanceAggregation_CloudRegion, AggregationRequest_VmInstanceAggregation_InstanceTag, AggregationRequest_VmInstanceAggregation_OperatingSystem, AggregationRequest_VmInstanceAggregation_ResourceId, AggregationRequest_VmInstanceAggregation_SortBy, AggregationRequest_VmInstanceAggregation_SortOrder and AggregationRequest_VmInstanceAggregation_VmImageReference.
    * Modified cmdlet Get-INS2FindingList: added parameters FilterCriteria_CloudImageArchitecture, FilterCriteria_CloudImageDigest, FilterCriteria_CloudImageInUseCount, FilterCriteria_CloudImageLastInUseAt, FilterCriteria_CloudImagePushedAt, FilterCriteria_CloudImageRegistry, FilterCriteria_CloudImageRepositoryName, FilterCriteria_CloudImageTag, FilterCriteria_CloudProvider, FilterCriteria_CloudProviderAccountId, FilterCriteria_CloudProviderOrgId, FilterCriteria_CloudProviderRegion, FilterCriteria_CloudServerlessFunctionExecutionRole, FilterCriteria_CloudServerlessFunctionLastModifiedAt, FilterCriteria_CloudServerlessFunctionName, FilterCriteria_CloudServerlessFunctionRuntime, FilterCriteria_CloudVmImageReference, FilterCriteria_CloudVmNetworkId and FilterCriteria_CloudVmSubnetId.
    * Modified cmdlet New-INS2Filter: added parameters FilterCriteria_CloudImageArchitecture, FilterCriteria_CloudImageDigest, FilterCriteria_CloudImageInUseCount, FilterCriteria_CloudImageLastInUseAt, FilterCriteria_CloudImagePushedAt, FilterCriteria_CloudImageRegistry, FilterCriteria_CloudImageRepositoryName, FilterCriteria_CloudImageTag, FilterCriteria_CloudProvider, FilterCriteria_CloudProviderAccountId, FilterCriteria_CloudProviderOrgId, FilterCriteria_CloudProviderRegion, FilterCriteria_CloudServerlessFunctionExecutionRole, FilterCriteria_CloudServerlessFunctionLastModifiedAt, FilterCriteria_CloudServerlessFunctionName, FilterCriteria_CloudServerlessFunctionRuntime, FilterCriteria_CloudVmImageReference, FilterCriteria_CloudVmNetworkId and FilterCriteria_CloudVmSubnetId.
    * Modified cmdlet New-INS2FindingsReport: added parameters FilterCriteria_CloudImageArchitecture, FilterCriteria_CloudImageDigest, FilterCriteria_CloudImageInUseCount, FilterCriteria_CloudImageLastInUseAt, FilterCriteria_CloudImagePushedAt, FilterCriteria_CloudImageRegistry, FilterCriteria_CloudImageRepositoryName, FilterCriteria_CloudImageTag, FilterCriteria_CloudProvider, FilterCriteria_CloudProviderAccountId, FilterCriteria_CloudProviderOrgId, FilterCriteria_CloudProviderRegion, FilterCriteria_CloudServerlessFunctionExecutionRole, FilterCriteria_CloudServerlessFunctionLastModifiedAt, FilterCriteria_CloudServerlessFunctionName, FilterCriteria_CloudServerlessFunctionRuntime, FilterCriteria_CloudVmImageReference, FilterCriteria_CloudVmNetworkId and FilterCriteria_CloudVmSubnetId.
    * Modified cmdlet Update-INS2Configuration: added parameters AccountId, UpdateConfigurationInheritance_Ec2Configuration and UpdateConfigurationInheritance_EcrConfiguration.
    * Modified cmdlet Update-INS2Filter: added parameters FilterCriteria_CloudImageArchitecture, FilterCriteria_CloudImageDigest, FilterCriteria_CloudImageInUseCount, FilterCriteria_CloudImageLastInUseAt, FilterCriteria_CloudImagePushedAt, FilterCriteria_CloudImageRegistry, FilterCriteria_CloudImageRepositoryName, FilterCriteria_CloudImageTag, FilterCriteria_CloudProvider, FilterCriteria_CloudProviderAccountId, FilterCriteria_CloudProviderOrgId, FilterCriteria_CloudProviderRegion, FilterCriteria_CloudServerlessFunctionExecutionRole, FilterCriteria_CloudServerlessFunctionLastModifiedAt, FilterCriteria_CloudServerlessFunctionName, FilterCriteria_CloudServerlessFunctionRuntime, FilterCriteria_CloudVmImageReference, FilterCriteria_CloudVmNetworkId and FilterCriteria_CloudVmSubnetId.
  * Amazon Lambda
    * Modified cmdlet Publish-LMFunction: added parameter DurableConfig_KMSKeyArn.
    * Modified cmdlet Get-LMDurableExecution: added parameter IncludeExecutionData.
    * Modified cmdlet Update-LMFunctionConfiguration: added parameter DurableConfig_KMSKeyArn.
  * Amazon Marketplace Catalog Service
    * Modified cmdlet Get-MCATEntityList: added parameter EntityTypeFilters_ResaleAuthorizationFilters_ResellerRole_ValueList.
  * Amazon Partner Central Revenue Measurement API. Added cmdlets to support the service. Cmdlets for the service have the noun prefix PCRM and can be listed using the command 'Get-AWSCmdletName -Service PCRM'.
  * Amazon Route 53 Global Resolver
    * Added cmdlet Get-R53GRSharedDNSViewList leveraging the ListSharedDNSViews service API.
  * Amazon Security Hub
    * Added cmdlet Disable-SHUBSecurityHubFeatureV2 leveraging the DisableSecurityHubFeatureV2 service API.
    * Added cmdlet Enable-SHUBSecurityHubFeatureV2 leveraging the EnableSecurityHubFeatureV2 service API.
    * Added cmdlet Get-SHUBConnector leveraging the GetConnector service API.
    * Added cmdlet Get-SHUBConnectorList leveraging the ListConnectors service API.
    * Added cmdlet New-SHUBConnector leveraging the CreateConnector service API.
    * Added cmdlet Remove-SHUBConnector leveraging the DeleteConnector service API.
    * Added cmdlet Update-SHUBConnector leveraging the UpdateConnector service API.
    * Modified cmdlet Get-SHUBConnectorsV2List: added parameter EnablementStatus.
    * Modified cmdlet Get-SHUBEnabledStandard: added parameter Provider.
    * Modified cmdlet Get-SHUBSecurityControlDefinitionList: added parameter Provider.
    * Modified cmdlet Get-SHUBStandard: added parameter Provider.
    * Modified cmdlet New-SHUBAutomationRule: added parameters Criteria_ResourceOwnerAccountId, Criteria_ResourceOwnerOrgId and Criteria_ResourceProvider.
    * Modified cmdlet New-SHUBConnectorV2: added parameters Provider_Azure_AWSConfigConnectorArn, Provider_Azure_AzureRegion, Provider_Azure_ScopeConfiguration_ScopeType and Provider_Azure_ScopeConfiguration_ScopeValue.
    * Modified cmdlet Update-SHUBConnectorV2: added parameters Provider_Azure_AzureRegion, Provider_Azure_ScopeConfiguration_ScopeType and Provider_Azure_ScopeConfiguration_ScopeValue.
  * Amazon Systems Manager
    * Added cmdlet Get-SSMCloudConnector leveraging the GetCloudConnector service API.
    * Added cmdlet Get-SSMCloudConnectorList leveraging the ListCloudConnectors service API.
    * Added cmdlet New-SSMCloudConnector leveraging the CreateCloudConnector service API.
    * Added cmdlet Remove-SSMCloudConnector leveraging the DeleteCloudConnector service API.
    * Added cmdlet Test-SSMCloudConnector leveraging the ValidateCloudConnector service API.
    * Added cmdlet Update-SSMCloudConnector leveraging the UpdateCloudConnector service API.

### 5.0.246 (2026-07-06 19:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.281.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Billing
    * Added cmdlet Get-AWSBBillingPreference leveraging the GetBillingPreferences service API.
    * Added cmdlet Get-AWSBCredit leveraging the GetCredits service API.
    * Added cmdlet Get-AWSBCreditAllocationHistory leveraging the GetCreditAllocationHistory service API.
    * Added cmdlet Invoke-AWSBCreditRedemption leveraging the RedeemCredits service API.
    * Added cmdlet Update-AWSBBillingPreference leveraging the UpdateBillingPreferences service API.
  * Amazon CloudWatch Logs
    * Added cmdlet Get-CWLStorageTierPolicy leveraging the GetStorageTierPolicy service API.
    * Added cmdlet Write-CWLStorageTierPolicy leveraging the PutStorageTierPolicy service API.
  * Amazon OpenSearch Service
    * Added cmdlet Get-OSMigration leveraging the GetMigration service API.
    * Added cmdlet Get-OSMigrationList leveraging the ListMigrations service API.
    * Added cmdlet Start-OSMigration leveraging the StartMigration service API.

### 5.0.245 (2026-07-02 21:19Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.280.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPProvisionedLimit leveraging the GetProvisionedLimit service API.
    * Added cmdlet Update-CGIPProvisionedLimit leveraging the UpdateProvisionedLimit service API.
  * Amazon Config
    * Modified cmdlet Write-CFGOrganizationConfigRule: added parameter Tag.
    * Modified cmdlet Write-CFGOrganizationConformancePack: added parameter Tag.
  * Amazon Connect Customer Profiles
    * Modified cmdlet Get-CPFProfileRecommendation: added parameters DiversityConfig_Enabled and DiversityConfig_Value.
    * Modified cmdlet New-CPFRecommender: added parameter RecommenderConfig_DiversityConfig_DiversityColumn.
    * Modified cmdlet Update-CPFRecommender: added parameters RecommenderConfig_DiversityConfig_DiversityColumn and RecommenderVersionName.

### 5.0.244 (2026-07-01 19:18Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.279.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Artifact
    * Added cmdlet Add-ARTResourceTag leveraging the TagResource service API.
    * Added cmdlet Export-ARTComplianceInquiry leveraging the ExportComplianceInquiry service API.
    * Added cmdlet Get-ARTComplianceInquiryList leveraging the ListComplianceInquiries service API.
    * Added cmdlet Get-ARTComplianceInquiryMetadata leveraging the GetComplianceInquiryMetadata service API.
    * Added cmdlet Get-ARTComplianceInquiryQueryList leveraging the ListComplianceInquiryQueries service API.
    * Added cmdlet Get-ARTResourceTag leveraging the ListTagsForResource service API.
    * Added cmdlet New-ARTComplianceInquiry leveraging the CreateComplianceInquiry service API.
    * Added cmdlet Remove-ARTResourceTag leveraging the UntagResource service API.
  * Amazon Connect Service
    * Added cmdlet Send-CONNOutboundWebNotification leveraging the SendOutboundWebNotification service API.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2AccountVpcEncryptionControl leveraging the ModifyAccountVpcEncryptionControl service API.
    * Added cmdlet Get-EC2AccountVpcEncryptionControlDetail leveraging the DescribeAccountVpcEncryptionControl service API.
    * Modified cmdlet Get-EC2VolumeModification: added parameter IncludeManagedResource.
    * Modified cmdlet New-EC2Host: added parameter CpuOptions_AmdSevSnp.
  * Amazon GameLiftStreams
    * Added cmdlet New-GMLSStreamSessionAdminShell leveraging the CreateStreamSessionAdminShell service API.
  * Amazon OpenSearch Service
    * Added cmdlet Send-OSInsightFeedback leveraging the InsightFeedback service API.
    * Modified cmdlet New-OSDomain: added parameters EngineMode and UseCase.
    * Modified cmdlet Update-OSDomainConfig: added parameters EngineMode and UseCase.

### 5.0.243 (2026-06-30 19:35Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.278.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Certificate Manager
    * Added cmdlet Add-ACMResourceTag leveraging the TagResource service API.
    * Added cmdlet Get-ACMAcmeAccountDetail leveraging the DescribeAcmeAccount service API.
    * Added cmdlet Get-ACMAcmeAccountList leveraging the ListAcmeAccounts service API.
    * Added cmdlet Get-ACMAcmeDomainValidationDetail leveraging the DescribeAcmeDomainValidation service API.
    * Added cmdlet Get-ACMAcmeDomainValidationList leveraging the ListAcmeDomainValidations service API.
    * Added cmdlet Get-ACMAcmeEndpointDetail leveraging the DescribeAcmeEndpoint service API.
    * Added cmdlet Get-ACMAcmeEndpointList leveraging the ListAcmeEndpoints service API.
    * Added cmdlet Get-ACMAcmeExternalAccountBindingCredential leveraging the GetAcmeExternalAccountBindingCredentials service API.
    * Added cmdlet Get-ACMAcmeExternalAccountBindingDetail leveraging the DescribeAcmeExternalAccountBinding service API.
    * Added cmdlet Get-ACMAcmeExternalAccountBindingList leveraging the ListAcmeExternalAccountBindings service API.
    * Added cmdlet Get-ACMResourceTag leveraging the ListTagsForResource service API.
    * Added cmdlet New-ACMAcmeDomainValidation leveraging the CreateAcmeDomainValidation service API.
    * Added cmdlet New-ACMAcmeEndpoint leveraging the CreateAcmeEndpoint service API.
    * Added cmdlet New-ACMAcmeExternalAccountBinding leveraging the CreateAcmeExternalAccountBinding service API.
    * Added cmdlet Remove-ACMAcmeDomainValidation leveraging the DeleteAcmeDomainValidation service API.
    * Added cmdlet Remove-ACMAcmeEndpoint leveraging the DeleteAcmeEndpoint service API.
    * Added cmdlet Remove-ACMAcmeExternalAccountBinding leveraging the DeleteAcmeExternalAccountBinding service API.
    * Added cmdlet Remove-ACMResourceTag leveraging the UntagResource service API.
    * Added cmdlet Revoke-ACMAcmeAccount leveraging the RevokeAcmeAccount service API.
    * Added cmdlet Revoke-ACMAcmeExternalAccountBinding leveraging the RevokeAcmeExternalAccountBinding service API.
    * Added cmdlet Update-ACMAcmeDomainValidation leveraging the UpdateAcmeDomainValidation service API.
    * Added cmdlet Update-ACMAcmeEndpoint leveraging the UpdateAcmeEndpoint service API.
    * Modified cmdlet Get-ACMCertificateList: added parameter CertificateKeyPairOrigin.
  * Amazon Clean Rooms Service
    * Added cmdlet Disable-CRSIntermediateTable leveraging the DisallowIntermediateTable service API.
    * Added cmdlet Get-CRSIntermediateTable leveraging the GetIntermediateTable service API.
    * Added cmdlet Get-CRSIntermediateTableAnalysisRule leveraging the GetIntermediateTableAnalysisRule service API.
    * Added cmdlet Get-CRSIntermediateTableList leveraging the ListIntermediateTables service API.
    * Added cmdlet Get-CRSIntermediateTableVersionList leveraging the ListIntermediateTableVersions service API.
    * Added cmdlet Import-CRSIntermediateTable leveraging the PopulateIntermediateTable service API.
    * Added cmdlet New-CRSIntermediateTable leveraging the CreateIntermediateTable service API.
    * Added cmdlet New-CRSIntermediateTableAnalysisRule leveraging the CreateIntermediateTableAnalysisRule service API.
    * Added cmdlet Remove-CRSIntermediateTable leveraging the DeleteIntermediateTable service API.
    * Added cmdlet Remove-CRSIntermediateTableAnalysisRule leveraging the DeleteIntermediateTableAnalysisRule service API.
    * Added cmdlet Update-CRSIntermediateTable leveraging the UpdateIntermediateTable service API.
    * Added cmdlet Update-CRSIntermediateTableAnalysisRule leveraging the UpdateIntermediateTableAnalysisRule service API.
    * Modified cmdlet New-CRSConfiguredTableAnalysisRule: added parameters AnalysisRulePolicy_V1_Custom_AllowedAdditionalAnalyses and AnalysisRulePolicy_V1_Custom_AllowedResultReceiver.
    * Modified cmdlet Start-CRSProtectedQuery: added parameters ResultConfiguration_OutputConfiguration_IntermediateTable_Arn, ResultConfiguration_OutputConfiguration_IntermediateTable_Id and ResultConfiguration_OutputConfiguration_IntermediateTable_Name.
    * Modified cmdlet Update-CRSConfiguredTableAnalysisRule: added parameters AnalysisRulePolicy_V1_Custom_AllowedAdditionalAnalyses and AnalysisRulePolicy_V1_Custom_AllowedResultReceiver.
  * Amazon CloudFormation
    * Modified cmdlet New-CFNChangeSet: added parameters DeploymentConfig_DisableRollback, DeploymentConfig_Mode and DisableValidation.
    * Modified cmdlet New-CFNStack: added parameters DeploymentConfig_DisableRollback, DeploymentConfig_Mode and DisableValidation.
    * Modified cmdlet Remove-CFNStack: added parameters DeploymentConfig_DisableRollback and DeploymentConfig_Mode.
    * Modified cmdlet Undo-CFNStack: added parameters DeploymentConfig_DisableRollback and DeploymentConfig_Mode.
    * Modified cmdlet Update-CFNStack: added parameters DeploymentConfig_DisableRollback, DeploymentConfig_Mode and DisableValidation.
  * Amazon CloudWatch
    * Modified cmdlet Write-CWMetricAlarm: added parameters EvaluationWindow_SlidingWindow and EvaluationWindow_WallClockWindow_Timezone.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet Test-CWOADMNTelemetryPipeline: added parameter SignalType.
  * Amazon CodeBuild
    * Modified cmdlet New-CBProject: added parameter Environment_HostKernel.
    * Modified cmdlet Start-CBBuild: added parameter HostKernelOverride.
    * Modified cmdlet Update-CBProject: added parameter Environment_HostKernel.
  * Amazon Connect Service
    * Added cmdlet New-CONNAttachedFile leveraging the CreateAttachedFile service API.
    * Added cmdlet Start-CONNContactConversationalAnalyticsJob leveraging the StartContactConversationalAnalyticsJob service API.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameters Props_SnowflakeProperties_ConnectivityProperties_AthenaProperty, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_AuthenticationType, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_BasicAuthenticationCredentials_Password, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_BasicAuthenticationCredentials_UserName, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_CustomAuthenticationCredential, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_KmsKeyArn, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCode, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RedirectUri, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2ClientApplication_AWSManagedClientApplicationReference, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2ClientApplication_UserManagedClientApplicationClientId, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2Credentials_AccessToken, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2Credentials_JwtToken, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2Credentials_RefreshToken, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2Credentials_UserManagedClientApplicationClientSecret, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_OAuth2GrantType, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_TokenUrl, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_OAuth2Properties_TokenUrlParametersMap, Props_SnowflakeProperties_ConnectivityProperties_AuthenticationConfiguration_SecretArn, Props_SnowflakeProperties_ConnectivityProperties_ConnectionProperty, Props_SnowflakeProperties_ConnectivityProperties_Description, Props_SnowflakeProperties_ConnectivityProperties_Name, Props_SnowflakeProperties_ConnectivityProperties_PhysicalConnectionRequirements_AvailabilityZone, Props_SnowflakeProperties_ConnectivityProperties_PhysicalConnectionRequirements_SecurityGroupIdList, Props_SnowflakeProperties_ConnectivityProperties_PhysicalConnectionRequirements_SubnetId, Props_SnowflakeProperties_ConnectivityProperties_PhysicalConnectionRequirements_SubnetIdList, Props_SnowflakeProperties_ConnectivityProperties_PythonProperty, Props_SnowflakeProperties_ConnectivityProperties_SparkProperty, Props_SnowflakeProperties_ConnectivityProperties_ValidateCredential, Props_SnowflakeProperties_ConnectivityProperties_ValidateForComputeEnvironment, Props_SnowflakeProperties_IdentityMapping_Prefix, Props_SnowflakeProperties_IdentityMapping_UsernameAttribute, Props_SnowflakeProperties_LineageSync_Enabled, Props_SnowflakeProperties_LineageSync_Schedule, Props_SnowflakeProperties_LineageSync_Timezone and Props_SnowflakeProperties_SnowflakeRole.
    * Modified cmdlet Update-DZConnection: added parameters Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_BasicAuthenticationCredentials_Password, Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_BasicAuthenticationCredentials_UserName, Props_SnowflakeProperties_ConnectivityPropertiesPatch_AuthenticationConfiguration_SecretArn, Props_SnowflakeProperties_ConnectivityPropertiesPatch_ConnectionProperty, Props_SnowflakeProperties_ConnectivityPropertiesPatch_Description, Props_SnowflakeProperties_LineageSync_Enabled, Props_SnowflakeProperties_LineageSync_Schedule, Props_SnowflakeProperties_LineageSync_Timezone and Props_SnowflakeProperties_SnowflakeRole.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2VpcEndpointPayerResponsibility leveraging the ModifyVpcEndpointPayerResponsibility service API.
  * Amazon Elastic Container Service for Kubernetes
    * Added cmdlet Stop-EKSUpdate leveraging the CancelUpdate service API.
    * Modified cmdlet Update-EKSClusterVersion: added parameter RollbackConfig_TimeoutMinute.
  * Amazon Network Firewall
    * Added cmdlet Get-NWFWContainerAssociationDetail leveraging the DescribeContainerAssociation service API.
    * Added cmdlet Get-NWFWContainerAssociationList leveraging the ListContainerAssociations service API.
    * Added cmdlet New-NWFWContainerAssociation leveraging the CreateContainerAssociation service API.
    * Added cmdlet Remove-NWFWContainerAssociation leveraging the DeleteContainerAssociation service API.
    * Added cmdlet Update-NWFWContainerAssociation leveraging the UpdateContainerAssociation service API.
  * Amazon Partner Central Selling API
    * Modified cmdlet Get-PCSolutionList: added parameter AwsMarketplaceSolutionArn.
  * Amazon SupportAuthZ. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SUPAZ and can be listed using the command 'Get-AWSCmdletName -Service SUPAZ'.

### 5.0.242 (2026-06-29 19:21Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.277.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppConfig
    * Added cmdlet Get-APPCExperimentDefinition leveraging the GetExperimentDefinition service API.
    * Added cmdlet Get-APPCExperimentDefinitionList leveraging the ListExperimentDefinitions service API.
    * Added cmdlet Get-APPCExperimentRun leveraging the GetExperimentRun service API.
    * Added cmdlet Get-APPCExperimentRunEventList leveraging the ListExperimentRunEvents service API.
    * Added cmdlet Get-APPCExperimentRunList leveraging the ListExperimentRuns service API.
    * Added cmdlet New-APPCExperimentDefinition leveraging the CreateExperimentDefinition service API.
    * Added cmdlet Remove-APPCExperimentDefinition leveraging the DeleteExperimentDefinition service API.
    * Added cmdlet Start-APPCExperimentRun leveraging the StartExperimentRun service API.
    * Added cmdlet Stop-APPCExperimentRun leveraging the StopExperimentRun service API.
    * Added cmdlet Update-APPCExperimentDefinition leveraging the UpdateExperimentDefinition service API.
    * Added cmdlet Update-APPCExperimentRun leveraging the UpdateExperimentRun service API.
    * Modified cmdlet Start-APPCDeployment: added parameter LatestDeploymentNumber.
    * Modified cmdlet Update-APPCAccountSetting: added parameter VendedMetrics_Enabled.
  * Amazon CloudWatch
    * Added cmdlet Write-CWLogAlarm leveraging the PutLogAlarm service API.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSService: added parameters DeploymentConfiguration_DeploymentCircuitBreaker_ResetOnHealthyTask, DeploymentConfiguration_DeploymentCircuitBreaker_ThresholdConfiguration_Type and DeploymentConfiguration_DeploymentCircuitBreaker_ThresholdConfiguration_Value.
    * Modified cmdlet Update-ECSService: added parameters DeploymentConfiguration_DeploymentCircuitBreaker_ResetOnHealthyTask, DeploymentConfiguration_DeploymentCircuitBreaker_ThresholdConfiguration_Type and DeploymentConfiguration_DeploymentCircuitBreaker_ThresholdConfiguration_Value.
  * Amazon EC2 Image Builder
    * Modified cmdlet New-EC2IBImageRecipe: added parameter AmiWatermark.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2PlacementGroup: added parameter ParentGroupId.
  * Amazon Glue
    * Added cmdlet Update-GLUEAsset leveraging the UpdateAsset service API.
  * Amazon Lambda
    * Modified cmdlet Publish-LMFunction: added parameter Code_S3ObjectStorageMode.
    * Modified cmdlet Update-LMFunctionCode: added parameter S3ObjectStorageMode.
    * Modified cmdlet Publish-LMLayerVersion: added parameter Content_S3ObjectStorageMode.
  * Amazon Parallel Computing Service
    * Modified cmdlet Update-PCSCluster: added parameter Scheduler_Version.
  * Amazon Pinpoint SMS Voice V2
    * Added cmdlet Remove-SMSVRcsMessageSpendLimitOverride leveraging the DeleteRcsMessageSpendLimitOverride service API.
    * Added cmdlet Send-SMSVRcsMessage leveraging the SendRcsMessage service API.
    * Added cmdlet Set-SMSVRcsMessageSpendLimitOverride leveraging the SetRcsMessageSpendLimitOverride service API.
    * Modified cmdlet Update-SMSVRcsAgent: added parameters TwoWayMediaS3BucketName, TwoWayMediaS3KeyPrefix, TwoWayMediaS3Role and TwoWayRcsEventsEnabled.
  * Amazon SageMaker Feature Store Runtime
    * Added cmdlet Get-SMFSRecordList leveraging the ListRecords service API.
    * Added cmdlet Write-SMFSRecordBatch leveraging the BatchWriteRecord service API.
  * Amazon VPC Lattice
    * Modified cmdlet New-VPCLService: added parameter IdleTimeoutSecond.
    * Modified cmdlet Update-VPCLService: added parameter IdleTimeoutSecond.

### 5.0.241 (2026-06-23 03:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.276.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.240 (2026-06-22 22:56Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.275.1 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.239 (2026-06-22 20:22Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.275.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet New-BACEvent: added parameter ExtractionMode.
  * Amazon CloudWatch Application Signals
    * Added cmdlet Get-CWASInstrumentationConfiguration leveraging the GetInstrumentationConfiguration service API.
    * Added cmdlet Get-CWASInstrumentationConfigurationList leveraging the ListInstrumentationConfigurations service API.
    * Added cmdlet Get-CWASInstrumentationConfigurationStatus leveraging the GetInstrumentationConfigurationStatus service API.
    * Added cmdlet New-CWASInstrumentationConfiguration leveraging the CreateInstrumentationConfiguration service API.
    * Added cmdlet Remove-CWASInstrumentationConfiguration leveraging the DeleteInstrumentationConfiguration service API.
    * Added cmdlet Remove-CWASInstrumentationConfigurationBatch leveraging the BatchDeleteInstrumentationConfigurations service API.
    * Added cmdlet Write-CWASInstrumentationConfigurationStatus leveraging the ReportInstrumentationConfigurationStatus service API.
  * Amazon CloudWatch Logs
    * Added cmdlet Get-CWLSyslogConfigurationList leveraging the ListSyslogConfigurations service API.
    * Added cmdlet Remove-CWLSyslogConfiguration leveraging the DeleteSyslogConfiguration service API.
    * Added cmdlet Write-CWLSyslogConfiguration leveraging the PutSyslogConfiguration service API.
  * Amazon Elemental MediaConnect
    * Modified cmdlet New-EMCNRouterInput: added parameters ContentQualityAnalysisConfiguration_ContentLevel_BlackFrames_State, ContentQualityAnalysisConfiguration_ContentLevel_BlackFrames_ThresholdSecond, ContentQualityAnalysisConfiguration_ContentLevel_FrozenFrames_State, ContentQualityAnalysisConfiguration_ContentLevel_FrozenFrames_ThresholdSecond, ContentQualityAnalysisConfiguration_ContentLevel_SilentAudio_State and ContentQualityAnalysisConfiguration_ContentLevel_SilentAudio_ThresholdSecond.
    * Modified cmdlet Update-EMCNRouterInput: added parameters ContentQualityAnalysisConfiguration_ContentLevel_BlackFrames_State, ContentQualityAnalysisConfiguration_ContentLevel_BlackFrames_ThresholdSecond, ContentQualityAnalysisConfiguration_ContentLevel_FrozenFrames_State, ContentQualityAnalysisConfiguration_ContentLevel_FrozenFrames_ThresholdSecond, ContentQualityAnalysisConfiguration_ContentLevel_SilentAudio_State and ContentQualityAnalysisConfiguration_ContentLevel_SilentAudio_ThresholdSecond.
  * Amazon GuardDuty
    * Added cmdlet Get-GDInvestigation leveraging the GetInvestigation service API.
    * Added cmdlet Get-GDInvestigationList leveraging the ListInvestigations service API.
    * Added cmdlet New-GDInvestigation leveraging the CreateInvestigation service API.
  * Amazon Lambda Core. Added cmdlets to support the service. Cmdlets for the service have the noun prefix LMC and can be listed using the command 'Get-AWSCmdletName -Service LMC'.
  * Amazon Lambda MicroVMs. Added cmdlets to support the service. Cmdlets for the service have the noun prefix LMVM2 and can be listed using the command 'Get-AWSCmdletName -Service LMVM2'.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRun: added parameter ScratchStorageMode.
    * Modified cmdlet Start-OMICSRunBatch: added parameter DefaultRunSetting_ScratchStorageMode.

### 5.0.238 (2026-06-19 19:52Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.274.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agents for Amazon Bedrock
    * Modified cmdlet Get-AABFlow: added parameter IncludedData.
    * Modified cmdlet Get-AABFlowVersion: added parameter IncludedData.
    * Modified cmdlet Get-AABPrompt: added parameter IncludedData.
  * Amazon AppStream
    * Modified cmdlet New-APSStack: added parameter AgentAccessConfig_UserControlMode.
    * Modified cmdlet Update-APSStack: added parameter AgentAccessConfig_UserControlMode.
  * Amazon Connect Service
    * Added cmdlet Get-CONNEvaluationFormValidation leveraging the GetEvaluationFormValidation service API.
    * Added cmdlet Start-CONNEvaluationFormValidation leveraging the StartEvaluationFormValidation service API.
    * Modified cmdlet New-CONNEvaluationForm: added parameter ScoringStrategy_ScoreThreshold.
    * Modified cmdlet Search-CONNContactEvaluation: added parameters SearchFilter_ContactEvaluationAttributeFilter_AndCondition_AttributeCondition, SearchFilter_ContactEvaluationAttributeFilter_AndCondition_TagCondition, SearchFilter_ContactEvaluationAttributeFilter_ContactEvaluationAttributeCondition_AttributeKey, SearchFilter_ContactEvaluationAttributeFilter_ContactEvaluationAttributeCondition_AttributeValue_StringValue, SearchFilter_ContactEvaluationAttributeFilter_ContactEvaluationAttributeCondition_ComparisonType, SearchFilter_ContactEvaluationAttributeFilter_OrCondition, SearchFilter_ContactEvaluationAttributeFilter_TagCondition_TagKey and SearchFilter_ContactEvaluationAttributeFilter_TagCondition_TagValue.
    * Modified cmdlet Update-CONNEvaluationForm: added parameter ScoringStrategy_ScoreThreshold.
  * GLUE
    * [Breaking Change] Removed cmdlet Invoke-GLUESearch.
    * Added cmdlet Search-GLUEAsset leveraging the SearchAssets service API.
    * [Breaking Change] Modified cmdlet Add-GLUEGlossaryTerm: removed parameter Identifier; added parameter AssetIdentifier.
    * [Breaking Change] Modified cmdlet Remove-GLUEAttachment: removed parameter Identifier; added parameters AssetIdentifier, ItemIdentifier and IterableFormName.
    * [Breaking Change] Modified cmdlet Unregister-GLUEGlossaryTerm: removed parameter Identifier; added parameter AssetIdentifier.
  * Amazon OpenSearch Service
    * Added cmdlet Dismount-OSDataSource leveraging the DetachDataSource service API.
    * Added cmdlet Get-OSDataSourceAttachmentDetail leveraging the DescribeDataSourceAttachment service API.
    * Added cmdlet Get-OSDataSourceAttachmentList leveraging the ListDataSourceAttachments service API.
    * Added cmdlet Mount-OSDataSource leveraging the AttachDataSource service API.

### 5.0.237 (2026-06-18 19:44Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.273.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Logs
    * Modified cmdlet Get-CWLFilteredLogEvent: added parameter StartFromHead.
  * Amazon CloudWatch Synthetics
    * Modified cmdlet New-CWSYNCanary: added parameter AddReplicaLocation.
    * Modified cmdlet Update-CWSYNCanary: added parameters AddReplicaLocation and RemoveReplicaLocation.
  * Amazon Cognito Identity Provider
    * Modified cmdlet New-CGIPUserPoolDomain: added parameter CustomDomainConfig_SecurityPolicy.
    * Modified cmdlet Update-CGIPUserPoolDomain: added parameter CustomDomainConfig_SecurityPolicy.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSService: added parameter Monitoring_MetricConfiguration.
    * Modified cmdlet Update-ECSService: added parameter Monitoring_MetricConfiguration.
  * Amazon GameLift Service
    * Modified cmdlet New-GMLContainerGroupDefinition: added parameter GameServerContainerDefinition_LinuxCapabilities_Include.
    * Modified cmdlet Update-GMLContainerGroupDefinition: added parameter GameServerContainerDefinition_LinuxCapabilities_Include.
  * Amazon HealthLake
    * Modified cmdlet New-AHLFHIRDatastore: added parameters AnalyticsConfiguration_Status, NlpConfiguration_Status and ProfileConfiguration_DefaultProfile.

### 5.0.236 (2026-06-17 19:35Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.272.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Agents for Amazon Bedrock
    * Added cmdlet Get-AABResourcePolicy leveraging the GetResourcePolicy service API.
    * Added cmdlet Remove-AABResourcePolicy leveraging the DeleteResourcePolicy service API.
    * Added cmdlet Write-AABResourcePolicy leveraging the PutResourcePolicy service API.
    * Modified cmdlet New-AABDataSource: added parameters DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_ConnectorParameter, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_DeletionProtectionConfiguration_DeletionProtectionStatus, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_DeletionProtectionConfiguration_DeletionProtectionThreshold, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_MediaExtractionConfiguration_AudioExtractionConfiguration_AudioExtractionStatus, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_MediaExtractionConfiguration_ImageExtractionConfiguration_ImageExtractionStatus and DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionStatus.
    * Modified cmdlet New-AABKnowledgeBase: added parameters KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelArn, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_Audio, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_Dimension, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_EmbeddingDataType, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_Video, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelType and KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_ServerSideEncryptionConfiguration_KmsKeyArn.
    * Modified cmdlet Update-AABDataSource: added parameters DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_ConnectorParameter, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_DeletionProtectionConfiguration_DeletionProtectionStatus, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_DeletionProtectionConfiguration_DeletionProtectionThreshold, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_MediaExtractionConfiguration_AudioExtractionConfiguration_AudioExtractionStatus, DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_MediaExtractionConfiguration_ImageExtractionConfiguration_ImageExtractionStatus and DataSourceConfiguration_ManagedKnowledgeBaseConnectorConfiguration_MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionStatus.
    * Modified cmdlet Update-AABKnowledgeBase: added parameters KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelArn, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_Audio, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_Dimension, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_EmbeddingDataType, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelConfiguration_BedrockEmbeddingModelConfiguration_Video, KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_EmbeddingModelType and KnowledgeBaseConfiguration_ManagedKnowledgeBaseConfiguration_ServerSideEncryptionConfiguration_KmsKeyArn.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCHarnessEndpoint leveraging the GetHarnessEndpoint service API.
    * Added cmdlet Get-BACCHarnessEndpointList leveraging the ListHarnessEndpoints service API.
    * Added cmdlet Get-BACCHarnessVersionList leveraging the ListHarnessVersions service API.
    * Added cmdlet New-BACCHarnessEndpoint leveraging the CreateHarnessEndpoint service API.
    * Added cmdlet Remove-BACCHarnessEndpoint leveraging the DeleteHarnessEndpoint service API.
    * Added cmdlet Update-BACCHarnessEndpoint leveraging the UpdateHarnessEndpoint service API.
    * Modified cmdlet Get-BACCHarness: added parameter HarnessVersion.
    * Modified cmdlet New-BACCAgentRuntime: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
    * Modified cmdlet New-BACCGateway: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
    * Modified cmdlet New-BACCGatewayTarget: added parameters TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload, TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId, TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri, TargetConfiguration_Http_Passthrough_Endpoint, TargetConfiguration_Http_Passthrough_ProtocolType, TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload, TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId, TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri, TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier, TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout, TargetConfiguration_Inference_Connector_Source_ConnectorId, TargetConfiguration_Inference_Provider_Endpoint, TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator, TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip, TargetConfiguration_Inference_Provider_Operation, TargetConfiguration_Mcp_Connector_Configuration, TargetConfiguration_Mcp_Connector_Enabled and TargetConfiguration_Mcp_Connector_Source_ConnectorId.
    * Modified cmdlet New-BACCHarness: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment, AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity, Memory_Disabled, Memory_ManagedMemoryConfiguration_Arn, Memory_ManagedMemoryConfiguration_EncryptionKeyArn, Memory_ManagedMemoryConfiguration_EventExpiryDuration and Memory_ManagedMemoryConfiguration_Strategy.
    * Modified cmdlet New-BACCPaymentManager: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
    * Modified cmdlet New-BACCPolicy: added parameters Definition_Policy_Statement and EnforcementMode.
    * Modified cmdlet New-BACCRegistry: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
    * Modified cmdlet Remove-BACCHarness: added parameter DeleteManagedMemory.
    * Modified cmdlet Update-BACCAgentRuntime: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
    * Modified cmdlet Update-BACCGateway: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment, AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity, CustomTransformConfiguration_Lambda_Arn and WafConfiguration_FailureMode.
    * Modified cmdlet Update-BACCGatewayTarget: added parameters TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_InlinePayload, TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_BucketOwnerAccountId, TargetConfiguration_Http_AgentcoreRuntime_Schema_Source_S3_Uri, TargetConfiguration_Http_Passthrough_Endpoint, TargetConfiguration_Http_Passthrough_ProtocolType, TargetConfiguration_Http_Passthrough_Schema_Source_InlinePayload, TargetConfiguration_Http_Passthrough_Schema_Source_S3_BucketOwnerAccountId, TargetConfiguration_Http_Passthrough_Schema_Source_S3_Uri, TargetConfiguration_Http_Passthrough_StickinessConfiguration_Identifier, TargetConfiguration_Http_Passthrough_StickinessConfiguration_Timeout, TargetConfiguration_Inference_Connector_Source_ConnectorId, TargetConfiguration_Inference_Provider_Endpoint, TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Separator, TargetConfiguration_Inference_Provider_ModelMapping_ProviderPrefix_Strip, TargetConfiguration_Inference_Provider_Operation, TargetConfiguration_Mcp_Connector_Configuration, TargetConfiguration_Mcp_Connector_Enabled and TargetConfiguration_Mcp_Connector_Source_ConnectorId.
    * Modified cmdlet Update-BACCHarness: added parameters AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity, Memory_OptionalValue_Disabled, Memory_OptionalValue_ManagedMemoryConfiguration_Arn, Memory_OptionalValue_ManagedMemoryConfiguration_EncryptionKeyArn, Memory_OptionalValue_ManagedMemoryConfiguration_EventExpiryDuration and Memory_OptionalValue_ManagedMemoryConfiguration_Strategy.
    * Modified cmdlet Update-BACCPaymentManager: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
    * Modified cmdlet Update-BACCPolicy: added parameters Definition_Policy_Statement and EnforcementMode.
    * Modified cmdlet Update-BACCRegistry: added parameters AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_AllowedWorkloadConfiguration_HostingEnvironment and AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_AllowedWorkloadConfiguration_WorkloadIdentity.
  * Amazon Bedrock Agent Runtime
    * Added cmdlet Get-BARDocumentContent leveraging the GetDocumentContent service API.
    * Added cmdlet Invoke-BARAgenticRetrieveStream leveraging the AgenticRetrieveStream service API.
    * Modified cmdlet Invoke-BARRetrieve: added parameters RetrievalConfiguration_ManagedSearchConfiguration_Filter_AndAll, RetrievalConfiguration_ManagedSearchConfiguration_Filter_Equals_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_Equals_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThan_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThan_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThanOrEquals_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThanOrEquals_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_In_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_In_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThan_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThan_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThanOrEquals_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThanOrEquals_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_ListContains_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_ListContains_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotEquals_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotEquals_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotIn_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotIn_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_OrAll, RetrievalConfiguration_ManagedSearchConfiguration_Filter_StartsWith_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_StartsWith_Value, RetrievalConfiguration_ManagedSearchConfiguration_Filter_StringContains_Key, RetrievalConfiguration_ManagedSearchConfiguration_Filter_StringContains_Value, RetrievalConfiguration_ManagedSearchConfiguration_NumberOfResult, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectionMode, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectiveModeConfiguration_FieldsToExclude, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectiveModeConfiguration_FieldsToInclude, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_ModelConfiguration_AdditionalModelRequestField, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_ModelConfiguration_ModelArn, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_NumberOfRerankedResult, RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_Type, RetrievalConfiguration_ManagedSearchConfiguration_RerankingModelType and UserContext_UserId.
    * Modified cmdlet Invoke-BARRetrieveAndGenerate: added parameters RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_AndAll, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_Equals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_Equals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThan_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThan_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThanOrEquals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThanOrEquals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_In_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_In_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThan_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThan_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThanOrEquals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThanOrEquals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_ListContains_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_ListContains_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotEquals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotEquals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotIn_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotIn_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_OrAll, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StartsWith_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StartsWith_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StringContains_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StringContains_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_NumberOfResult, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectionMode, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectiveModeConfiguration_FieldsToExclude, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectiveModeConfiguration_FieldsToInclude, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_ModelConfiguration_AdditionalModelRequestField, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_ModelConfiguration_ModelArn, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_NumberOfRerankedResult, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_Type, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingModelType and UserContext_UserId.
    * Modified cmdlet Invoke-BARRetrieveAndGenerateStream: added parameters RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_AndAll, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_Equals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_Equals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThan_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThan_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThanOrEquals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_GreaterThanOrEquals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_In_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_In_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThan_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThan_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThanOrEquals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_LessThanOrEquals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_ListContains_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_ListContains_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotEquals_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotEquals_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotIn_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_NotIn_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_OrAll, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StartsWith_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StartsWith_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StringContains_Key, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_Filter_StringContains_Value, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_NumberOfResult, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectionMode, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectiveModeConfiguration_FieldsToExclude, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_MetadataConfiguration_SelectiveModeConfiguration_FieldsToInclude, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_ModelConfiguration_AdditionalModelRequestField, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_ModelConfiguration_ModelArn, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_BedrockRerankingConfiguration_NumberOfRerankedResult, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingConfiguration_Type, RetrieveAndGenerateConfiguration_KnowledgeBaseConfiguration_RetrievalConfiguration_ManagedSearchConfiguration_RerankingModelType and UserContext_UserId.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACHarness: added parameter Qualifier.
    * [Breaking Change] Modified cmdlet Start-BACBatchEvaluation: removed parameters DataSourceConfig_OnlineEvaluationConfigSource_SessionFilterConfig_EndTime and DataSourceConfig_OnlineEvaluationConfigSource_SessionFilterConfig_StartTime; added parameters DataSourceConfig_OnlineEvaluationConfigSource_TimeRange_EndTime and DataSourceConfig_OnlineEvaluationConfigSource_TimeRange_StartTime.
  * Amazon DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Capability, Configuration_Github_RuntimeRoleArn, Configuration_Gitlab_RuntimeRoleArn, Configuration_Remoteagent and Configuration_Remoteagentsigv4.
    * Modified cmdlet New-DOPSAsset: added parameter Content_SourceUrl_Url.
    * Modified cmdlet Register-DOPSService: added parameters ServiceDetails_Remoteagent_AuthorizationConfig_ApiKey_ApiKeyHeader, ServiceDetails_Remoteagent_AuthorizationConfig_ApiKey_ApiKeyName, ServiceDetails_Remoteagent_AuthorizationConfig_ApiKey_ApiKeyValue, ServiceDetails_Remoteagent_AuthorizationConfig_BearerToken_AuthorizationHeader, ServiceDetails_Remoteagent_AuthorizationConfig_BearerToken_TokenName, ServiceDetails_Remoteagent_AuthorizationConfig_BearerToken_TokenValue, ServiceDetails_Remoteagent_AuthorizationConfig_OAuthClientCredentials_ClientId, ServiceDetails_Remoteagent_AuthorizationConfig_OAuthClientCredentials_ClientName, ServiceDetails_Remoteagent_AuthorizationConfig_OAuthClientCredentials_ClientSecret, ServiceDetails_Remoteagent_AuthorizationConfig_OAuthClientCredentials_ExchangeParameter, ServiceDetails_Remoteagent_AuthorizationConfig_OAuthClientCredentials_ExchangeUrl, ServiceDetails_Remoteagent_AuthorizationConfig_OAuthClientCredentials_Scope, ServiceDetails_Remoteagent_Description, ServiceDetails_Remoteagent_Endpoint, ServiceDetails_Remoteagent_Name, ServiceDetails_Remoteagentsigv4_AuthorizationConfig_Region, ServiceDetails_Remoteagentsigv4_AuthorizationConfig_RoleArn, ServiceDetails_Remoteagentsigv4_AuthorizationConfig_Service, ServiceDetails_Remoteagentsigv4_Description, ServiceDetails_Remoteagentsigv4_Endpoint and ServiceDetails_Remoteagentsigv4_Name.
    * Modified cmdlet Update-DOPSAsset: added parameter Content_SourceUrl_Url.
    * Modified cmdlet Update-DOPSAssociation: added parameters Capability, Configuration_Github_RuntimeRoleArn, Configuration_Gitlab_RuntimeRoleArn, Configuration_Remoteagent and Configuration_Remoteagentsigv4.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSExpressGatewayService: added parameter TaskDefinitionArn.
    * Modified cmdlet Update-ECSExpressGatewayService: added parameter TaskDefinitionArn.
  * Amazon Glue
    * Added cmdlet Add-GLUEGlossaryTerm leveraging the AssociateGlossaryTerms service API.
    * Added cmdlet Get-GLUEAsset leveraging the GetAsset service API.
    * Added cmdlet Get-GLUEAssetType leveraging the GetAssetType service API.
    * Added cmdlet Get-GLUEAssetTypeList leveraging the ListAssetTypes service API.
    * Added cmdlet Get-GLUEFormType leveraging the GetFormType service API.
    * Added cmdlet Get-GLUEFormTypeList leveraging the ListFormTypes service API.
    * Added cmdlet Get-GLUEGlossary leveraging the GetGlossary service API.
    * Added cmdlet Get-GLUEGlossaryList leveraging the ListGlossaries service API.
    * Added cmdlet Get-GLUEGlossaryTerm leveraging the GetGlossaryTerm service API.
    * Added cmdlet Get-GLUEGlossaryTermList leveraging the ListGlossaryTerms service API.
    * Added cmdlet Get-GLUEIterableFormBatch leveraging the BatchGetIterableForms service API.
    * Added cmdlet Get-GLUEIterableFormList leveraging the ListIterableForms service API.
    * Added cmdlet Invoke-GLUESearch leveraging the Search service API.
    * Added cmdlet New-GLUEGlossary leveraging the CreateGlossary service API.
    * Added cmdlet New-GLUEGlossaryTerm leveraging the CreateGlossaryTerm service API.
    * Added cmdlet Remove-GLUEAsset leveraging the DeleteAsset service API.
    * Added cmdlet Remove-GLUEAssetType leveraging the DeleteAssetType service API.
    * Added cmdlet Remove-GLUEAttachment leveraging the DeleteAttachment service API.
    * Added cmdlet Remove-GLUEFormType leveraging the DeleteFormType service API.
    * Added cmdlet Remove-GLUEGlossary leveraging the DeleteGlossary service API.
    * Added cmdlet Remove-GLUEGlossaryTerm leveraging the DeleteGlossaryTerm service API.
    * Added cmdlet Unregister-GLUEGlossaryTerm leveraging the DisassociateGlossaryTerms service API.
    * Added cmdlet Update-GLUEGlossary leveraging the UpdateGlossary service API.
    * Added cmdlet Update-GLUEGlossaryTerm leveraging the UpdateGlossaryTerm service API.
    * Added cmdlet Write-GLUEAsset leveraging the PutAsset service API.
    * Added cmdlet Write-GLUEAssetType leveraging the PutAssetType service API.
    * Added cmdlet Write-GLUEAttachment leveraging the PutAttachment service API.
    * Added cmdlet Write-GLUEFormType leveraging the PutFormType service API.
  * Amazon MQ
    * Added cmdlet Get-MQSharedResourceDetail leveraging the DescribeSharedResources service API.
    * Modified cmdlet Update-MQBroker: added parameter ResourceShareArn.
  * Amazon OpenSearch Service
    * Modified cmdlet Update-OSApplication: added parameters IamIdentityCenterOptions_Enabled, IamIdentityCenterOptions_IamIdentityCenterInstanceArn and IamIdentityCenterOptions_IamRoleForIdentityCenterApplicationArn.
  * Amazon Security Agent
    * Added cmdlet Get-SECAGPrivateConnectionDetail leveraging the DescribePrivateConnection service API.
    * Added cmdlet Get-SECAGPrivateConnectionList leveraging the ListPrivateConnections service API.
    * Added cmdlet Get-SECAGSecurityRequirementBatch leveraging the BatchGetSecurityRequirements service API.
    * Added cmdlet Get-SECAGSecurityRequirementList leveraging the ListSecurityRequirements service API.
    * Added cmdlet Get-SECAGSecurityRequirementPack leveraging the GetSecurityRequirementPack service API.
    * Added cmdlet Get-SECAGSecurityRequirementPackList leveraging the ListSecurityRequirementPacks service API.
    * Added cmdlet Get-SECAGThreatBatch leveraging the BatchGetThreats service API.
    * Added cmdlet Get-SECAGThreatList leveraging the ListThreats service API.
    * Added cmdlet Get-SECAGThreatModelBatch leveraging the BatchGetThreatModels service API.
    * Added cmdlet Get-SECAGThreatModelJobBatch leveraging the BatchGetThreatModelJobs service API.
    * Added cmdlet Get-SECAGThreatModelJobList leveraging the ListThreatModelJobs service API.
    * Added cmdlet Get-SECAGThreatModelJobTaskBatch leveraging the BatchGetThreatModelJobTasks service API.
    * Added cmdlet Get-SECAGThreatModelJobTaskList leveraging the ListThreatModelJobTasks service API.
    * Added cmdlet Get-SECAGThreatModelList leveraging the ListThreatModels service API.
    * Added cmdlet Import-SECAGSecurityRequirement leveraging the ImportSecurityRequirements service API.
    * Added cmdlet New-SECAGPrivateConnection leveraging the CreatePrivateConnection service API.
    * Added cmdlet New-SECAGSecurityRequirementBatch leveraging the BatchCreateSecurityRequirements service API.
    * Added cmdlet New-SECAGSecurityRequirementPack leveraging the CreateSecurityRequirementPack service API.
    * Added cmdlet New-SECAGThreat leveraging the CreateThreat service API.
    * Added cmdlet New-SECAGThreatModel leveraging the CreateThreatModel service API.
    * Added cmdlet Remove-SECAGPrivateConnection leveraging the DeletePrivateConnection service API.
    * Added cmdlet Remove-SECAGSecurityRequirementBatch leveraging the BatchDeleteSecurityRequirements service API.
    * Added cmdlet Remove-SECAGSecurityRequirementPack leveraging the DeleteSecurityRequirementPack service API.
    * Added cmdlet Remove-SECAGThreatModelBatch leveraging the BatchDeleteThreatModels service API.
    * Added cmdlet Start-SECAGThreatModelJob leveraging the StartThreatModelJob service API.
    * Added cmdlet Stop-SECAGThreatModelJob leveraging the StopThreatModelJob service API.
    * Added cmdlet Update-SECAGPrivateConnectionCertificate leveraging the UpdatePrivateConnectionCertificate service API.
    * Added cmdlet Update-SECAGSecurityRequirementBatch leveraging the BatchUpdateSecurityRequirements service API.
    * Added cmdlet Update-SECAGSecurityRequirementPack leveraging the UpdateSecurityRequirementPack service API.
    * Added cmdlet Update-SECAGThreat leveraging the UpdateThreat service API.
    * Added cmdlet Update-SECAGThreatModel leveraging the UpdateThreatModel service API.
    * Modified cmdlet New-SECAGCodeReview: added parameter ValidationMode.
    * Modified cmdlet New-SECAGIntegration: added parameters Input_Bitbucket_Code, Input_Bitbucket_InstallationId, Input_Bitbucket_State, Input_Bitbucket_Workspace, Input_Confluence_Code, Input_Confluence_InstallationId, Input_Confluence_SiteUrl, Input_Confluence_State, Input_Github_InstallationId, Input_Github_TargetUrl, Input_Gitlab_AccessToken, Input_Gitlab_GroupId, Input_Gitlab_TargetUrl, Input_Gitlab_TokenType and PrivateConnectionName.
    * Modified cmdlet New-SECAGPentest: added parameter DisableManagedSkill.
    * Modified cmdlet Start-SECAGCodeReviewJob: added parameter DiffSource_S3Uri.
    * Modified cmdlet Update-SECAGCodeReview: added parameter ValidationMode.
    * Modified cmdlet Update-SECAGFinding: added parameters AttackScript, CustomerNote, Description, Name, Reasoning, RiskScore and RiskType.
    * Modified cmdlet Update-SECAGPentest: added parameter DisableManagedSkill.

### 5.0.235 (2026-06-16 20:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.271.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * [Breaking Change] Removed support for Amazon IoT Events
  * [Breaking Change] Removed support for Amazon IoT Events Data
  * [Breaking Change] Removed support for Amazon Panorama
  * [Breaking Change] Removed support for Amazon SimSpace Weaver
  * Amazon Direct Connect
    * Modified cmdlet Enable-DCPrivateVirtualInterface: added parameter NewPrivateVirtualInterfaceAllocation_RateLimit.
    * Modified cmdlet Enable-DCPublicVirtualInterface: added parameter NewPublicVirtualInterfaceAllocation_RateLimit.
    * Modified cmdlet Enable-DCTransitVirtualInterface: added parameter NewTransitVirtualInterfaceAllocation_RateLimit.
    * Modified cmdlet New-DCPrivateVirtualInterface: added parameter NewPrivateVirtualInterface_RateLimit.
    * Modified cmdlet New-DCPublicVirtualInterface: added parameter NewPublicVirtualInterface_RateLimit.
    * Modified cmdlet New-DCTransitVirtualInterface: added parameter NewTransitVirtualInterface_RateLimit.
    * Modified cmdlet Update-DCVirtualInterfaceAttribute: added parameter RateLimit.
  * Amazon Outposts
    * Modified cmdlet New-OUTPOrder: added parameters QuoteIdentifier and QuoteOptionIdentifier.
  * Amazon Partner Central Selling API
    * Added cmdlet Get-PCProspectingFromEngagementTask leveraging the GetProspectingFromEngagementTask service API.
    * Added cmdlet Get-PCProspectingFromEngagementTaskList leveraging the ListProspectingFromEngagementTasks service API.
    * Added cmdlet Start-PCProspectingFromEngagementTask leveraging the StartProspectingFromEngagementTask service API.
    * Modified cmdlet New-PCEngagementContext: added parameters Payload_Lead_Insights_LeadReadinessScore, Payload_ProspectingResult_Aws_Customer_AccountName, Payload_ProspectingResult_Aws_Customer_CompanySize, Payload_ProspectingResult_Aws_Customer_Country, Payload_ProspectingResult_Aws_Customer_EligibleProgram, Payload_ProspectingResult_Aws_Customer_Geo, Payload_ProspectingResult_Aws_Customer_Industry, Payload_ProspectingResult_Aws_Customer_PublicProfileSummary, Payload_ProspectingResult_Aws_Customer_Region, Payload_ProspectingResult_Aws_Customer_Segment, Payload_ProspectingResult_Aws_Customer_SubIndustry, Payload_ProspectingResult_Aws_Customer_SubRegion, Payload_ProspectingResult_Aws_EndTime, Payload_ProspectingResult_Aws_Insights_MarketplaceEngagementScore, Payload_ProspectingResult_Aws_Insights_SolutionCategory, Payload_ProspectingResult_Aws_Insights_SolutionScore, Payload_ProspectingResult_Aws_Insights_SolutionSubCategory, Payload_ProspectingResult_Aws_StartTime, Payload_ProspectingResult_Aws_TaskArn, Payload_ProspectingResult_Aws_TaskId and Payload_ProspectingResult_Aws_TaskName.
    * Modified cmdlet Update-PCEngagementContext: added parameters Payload_Lead_Insights_LeadReadinessScore, Payload_ProspectingResult_Aws_Customer_AccountName, Payload_ProspectingResult_Aws_Customer_CompanySize, Payload_ProspectingResult_Aws_Customer_Country, Payload_ProspectingResult_Aws_Customer_EligibleProgram, Payload_ProspectingResult_Aws_Customer_Geo, Payload_ProspectingResult_Aws_Customer_Industry, Payload_ProspectingResult_Aws_Customer_PublicProfileSummary, Payload_ProspectingResult_Aws_Customer_Region, Payload_ProspectingResult_Aws_Customer_Segment, Payload_ProspectingResult_Aws_Customer_SubIndustry, Payload_ProspectingResult_Aws_Customer_SubRegion, Payload_ProspectingResult_Aws_EndTime, Payload_ProspectingResult_Aws_Insights_MarketplaceEngagementScore, Payload_ProspectingResult_Aws_Insights_SolutionCategory, Payload_ProspectingResult_Aws_Insights_SolutionScore, Payload_ProspectingResult_Aws_Insights_SolutionSubCategory, Payload_ProspectingResult_Aws_StartTime, Payload_ProspectingResult_Aws_TaskArn, Payload_ProspectingResult_Aws_TaskId and Payload_ProspectingResult_Aws_TaskName.
  * Amazon Route 53 Resolver
    * Modified cmdlet Edit-R53RFirewallRule: added parameter FirewallRuleType_PartnerThreatProtection_Partner.
    * Modified cmdlet New-R53RFirewallRule: added parameter FirewallRuleType_PartnerThreatProtection_Partner.
  * Amazon S3 Vectors
    * Modified cmdlet Search-S3VVector: added parameters NextToken and NoAutoIteration.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMEndpointConfig: added parameter MetricsConfig_EnableDetailedObservability.
    * Modified cmdlet New-SMInferenceComponent: added parameter Specification_Container_ContainerMetricsConfig_MetricsEndpoint.
    * Modified cmdlet Update-SMInferenceComponent: added parameter Specification_Container_ContainerMetricsConfig_MetricsEndpoint.
  * Amazon Simple Storage Service (S3)
    * Added cmdlet Get-S3ObjectAnnotation leveraging the GetObjectAnnotation service API.
    * Added cmdlet Get-S3ObjectAnnotationList leveraging the ListObjectAnnotations service API.
    * Added cmdlet Remove-S3ObjectAnnotation leveraging the DeleteObjectAnnotation service API.
    * Added cmdlet Update-S3BucketMetadataAnnotationTableConfiguration leveraging the UpdateBucketMetadataAnnotationTableConfiguration service API.
    * Added cmdlet Write-S3ObjectAnnotation leveraging the PutObjectAnnotation service API.
    * Modified cmdlet New-S3BucketMetadataConfiguration: added parameters MetadataConfiguration_AnnotationTableConfiguration_ConfigurationState, MetadataConfiguration_AnnotationTableConfiguration_EncryptionConfiguration_KmsKeyArn, MetadataConfiguration_AnnotationTableConfiguration_EncryptionConfiguration_SseAlgorithm and MetadataConfiguration_AnnotationTableConfiguration_Role.

### 5.0.234 (2026-06-15 20:51Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.270.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Application Migration Service
    * Modified cmdlet New-MGNReplicationConfigurationTemplate: added parameters StorageConfiguration_FsxOntapConfiguration_CredentialsSecretArn, StorageConfiguration_FsxOntapConfiguration_StorageVirtualMachineId and StorageConfiguration_StorageType.
    * Modified cmdlet Update-MGNReplicationConfiguration: added parameters StorageConfiguration_FsxOntapConfiguration_CredentialsSecretArn, StorageConfiguration_FsxOntapConfiguration_StorageVirtualMachineId and StorageConfiguration_StorageType.
    * Modified cmdlet Update-MGNReplicationConfigurationTemplate: added parameters StorageConfiguration_FsxOntapConfiguration_CredentialsSecretArn, StorageConfiguration_FsxOntapConfiguration_StorageVirtualMachineId and StorageConfiguration_StorageType.
    * Modified cmdlet Update-MGNSourceServer: added parameters FqdnForActionFramework, Platform and UserProvidedID.
  * Amazon Bedrock Runtime
    * Added cmdlet Invoke-BDRRGuardrailCheck leveraging the InvokeGuardrailChecks service API.
  * Amazon CloudWatch Logs
    * Modified cmdlet Get-CWLScheduledQueryList: added parameter ScheduleType.
    * Modified cmdlet New-CWLScheduledQuery: added parameter EndTimeOffset.
    * Modified cmdlet Update-CWLScheduledQuery: added parameter EndTimeOffset.
  * Amazon DataZone
    * Added cmdlet Remove-DZLineageEvent leveraging the DeleteLineageEvent service API.
  * Amazon WAF V2
    * Added cmdlet Get-WAF2RevenueStatistic leveraging the GetRevenueStatistics service API.
    * Added cmdlet Get-WAF2RevenueStatisticsSummary leveraging the GetRevenueStatisticsSummary service API.
    * Added cmdlet Get-WAF2RevenueStatisticsTimeSeries leveraging the GetRevenueStatisticsTimeSeries service API.
    * Added cmdlet Get-WAF2SettlementRecordList leveraging the ListSettlementRecords service API.
    * Modified cmdlet New-WAF2RuleGroup: added parameters MonetizationConfig_CryptoConfig_PaymentNetwork and MonetizationConfig_CurrencyMode.
    * Modified cmdlet New-WAF2WebACL: added parameters MonetizationConfig_CryptoConfig_PaymentNetwork and MonetizationConfig_CurrencyMode.
    * Modified cmdlet Update-WAF2RuleGroup: added parameters MonetizationConfig_CryptoConfig_PaymentNetwork and MonetizationConfig_CurrencyMode.
    * Modified cmdlet Update-WAF2WebACL: added parameters MonetizationConfig_CryptoConfig_PaymentNetwork and MonetizationConfig_CurrencyMode.

### 5.0.233 (2026-06-12 19:33Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.269.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCConfigurationBundle: added parameter KmsKeyArn.
    * Modified cmdlet New-BACCOnlineEvaluationConfig: added parameters ClusteringConfig_Frequency and Insight.
    * Modified cmdlet Update-BACCConfigurationBundle: added parameter KmsKeyArn.
    * Modified cmdlet Update-BACCOnlineEvaluationConfig: added parameters ClusteringConfig_Frequency and Insight.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet New-BACABTest: added parameter Tag.
    * Modified cmdlet Start-BACBatchEvaluation: added parameters DataSourceConfig_OnlineEvaluationConfigSource_OnlineEvaluationConfigArn, DataSourceConfig_OnlineEvaluationConfigSource_SessionFilterConfig_EndTime, DataSourceConfig_OnlineEvaluationConfigSource_SessionFilterConfig_StartTime, Insight, KmsKeyArn and Tag.
    * Modified cmdlet Start-BACRecommendation: added parameters KmsKeyArn, RecommendationConfig_SystemPromptRecommendationConfig_AgentTraces_BatchEvaluation_BatchEvaluationArn, RecommendationConfig_ToolDescriptionRecommendationConfig_AgentTraces_BatchEvaluation_BatchEvaluationArn and Tag.
  * Amazon DevOps Agent Service
    * Added cmdlet Get-DOPSTrigger leveraging the GetTrigger service API.
    * Added cmdlet Get-DOPSTriggerList leveraging the ListTriggers service API.
    * Added cmdlet New-DOPSTrigger leveraging the CreateTrigger service API.
    * Added cmdlet Remove-DOPSTrigger leveraging the DeleteTrigger service API.
    * Added cmdlet Update-DOPSTrigger leveraging the UpdateTrigger service API.
  * Amazon Glue
    * Modified cmdlet Get-GLUETable: added parameter AttributesToGet.
  * Amazon SageMaker Runtime
    * Modified cmdlet Invoke-SMREndpointAsync: added parameter Body.

### 5.0.232 (2026-06-11 19:45Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.268.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * 
    * Modified cmdlet Invoke-AWSSSOLogin: added parameters ExecutionTimeout and UseDeviceCode.
    * Modified cmdlet Initialize-AWSSSOConfiguration: added parameter UseDeviceCode.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSCluster: added parameters OutpostConfig_ControlPlanePlacement_SpreadLevel, OutpostConfig_EtcdInstanceType and OutpostConfig_EtcdPlacement_SpreadLevel.
  * Amazon HealthLake
    * Added cmdlet Update-AHLFHIRDatastore leveraging the UpdateFHIRDatastore service API.
  * Amazon Neptune
    * Modified cmdlet Edit-NPTDBCluster: added parameter NetworkType.
    * Modified cmdlet New-NPTDBCluster: added parameter NetworkType.
    * Modified cmdlet Restore-NPTDBClusterFromSnapshot: added parameter NetworkType.
    * Modified cmdlet Restore-NPTDBClusterToPointInTime: added parameter NetworkType.
  * Modified cmdlets Initialize-AWSSSOConfiguration and Invoke-AWSSSOLogin to make Authorization Code flow (with PKCE) as the default flow since Device Authorization flow is susceptible to remote phishing attacks. Users can fallback to Device Authorization flow using -UseDeviceCode switch parameter.

### 5.0.231 (2026-06-10 19:57Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.267.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon EC2 Container Service
    * Modified cmdlet Register-ECSDaemonTaskDefinition: added parameters IpcMode and PidMode.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Dismount-EC2ImageWatermark leveraging the DetachImageWatermark service API.
    * Added cmdlet Mount-EC2ImageWatermark leveraging the AttachImageWatermark service API.
  * Amazon Prometheus Service
    * Modified cmdlet Update-PROMWorkspaceConfiguration: added parameters OutOfOrderTimeWindowInSecond and RuleQueryOffsetInSecond.
  * Amazon Sign-In Data Plane
    * Added cmdlet Get-AMSPConsoleAuthorizationConfiguration leveraging the GetConsoleAuthorizationConfiguration service API.
    * Added cmdlet Get-AMSPResourcePermissionStatementList leveraging the ListResourcePermissionStatements service API.
    * Added cmdlet Get-AMSPResourcePolicy leveraging the GetResourcePolicy service API.
    * Added cmdlet Remove-AMSPConsoleAuthorizationConfiguration leveraging the DeleteConsoleAuthorizationConfiguration service API.
    * Added cmdlet Remove-AMSPResourcePermissionStatement leveraging the DeleteResourcePermissionStatement service API.
    * Added cmdlet Write-AMSPConsoleAuthorizationConfiguration leveraging the PutConsoleAuthorizationConfiguration service API.
    * Added cmdlet Write-AMSPResourcePermissionStatement leveraging the PutResourcePermissionStatement service API.

### 5.0.230 (2026-06-09 19:39Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.266.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock
    * Added cmdlet Get-BDRAccountDataRetention leveraging the GetAccountDataRetention service API.
    * Added cmdlet Write-BDRAccountDataRetention leveraging the PutAccountDataRetention service API.
  * Amazon CloudWatch
    * Added cmdlet Add-CWDatasetKmsKey leveraging the AssociateDatasetKmsKey service API.
    * Added cmdlet Get-CWDataset leveraging the GetDataset service API.
    * Added cmdlet Remove-CWDatasetKmsKey leveraging the DisassociateDatasetKmsKey service API.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2FlowLog: added parameter TagFieldSpecification.
  * Amazon Oracle Database@Amazon Web Services
    * Added cmdlet Get-ODBAutonomousDatabase leveraging the GetAutonomousDatabase service API.
    * Added cmdlet Get-ODBAutonomousDatabaseBackup leveraging the GetAutonomousDatabaseBackup service API.
    * Added cmdlet Get-ODBAutonomousDatabaseBackupList leveraging the ListAutonomousDatabaseBackups service API.
    * Added cmdlet Get-ODBAutonomousDatabaseCharacterSetList leveraging the ListAutonomousDatabaseCharacterSets service API.
    * Added cmdlet Get-ODBAutonomousDatabaseCloneList leveraging the ListAutonomousDatabaseClones service API.
    * Added cmdlet Get-ODBAutonomousDatabaseList leveraging the ListAutonomousDatabases service API.
    * Added cmdlet Get-ODBAutonomousDatabasePeerList leveraging the ListAutonomousDatabasePeers service API.
    * Added cmdlet Get-ODBAutonomousDatabaseVersionList leveraging the ListAutonomousDatabaseVersions service API.
    * Added cmdlet Get-ODBAutonomousDatabaseWalletDetail leveraging the GetAutonomousDatabaseWalletDetails service API.
    * Added cmdlet Invoke-ODBAutonomousDatabaseShrink leveraging the ShrinkAutonomousDatabase service API.
    * Added cmdlet New-ODBAutonomousDatabase leveraging the CreateAutonomousDatabase service API.
    * Added cmdlet New-ODBAutonomousDatabaseBackup leveraging the CreateAutonomousDatabaseBackup service API.
    * Added cmdlet New-ODBAutonomousDatabaseWallet leveraging the CreateAutonomousDatabaseWallet service API.
    * Added cmdlet Remove-ODBAutonomousDatabase leveraging the DeleteAutonomousDatabase service API.
    * Added cmdlet Remove-ODBAutonomousDatabaseBackup leveraging the DeleteAutonomousDatabaseBackup service API.
    * Added cmdlet Restart-ODBAutonomousDatabase leveraging the RebootAutonomousDatabase service API.
    * Added cmdlet Restore-ODBAutonomousDatabase leveraging the RestoreAutonomousDatabase service API.
    * Added cmdlet Start-ODBAutonomousDatabase leveraging the StartAutonomousDatabase service API.
    * Added cmdlet Start-ODBAutonomousDatabaseFailover leveraging the FailoverAutonomousDatabase service API.
    * Added cmdlet Start-ODBAutonomousDatabaseSwitchover leveraging the SwitchoverAutonomousDatabase service API.
    * Added cmdlet Stop-ODBAutonomousDatabase leveraging the StopAutonomousDatabase service API.
    * Added cmdlet Update-ODBAutonomousDatabase leveraging the UpdateAutonomousDatabase service API.
    * Added cmdlet Update-ODBAutonomousDatabaseBackup leveraging the UpdateAutonomousDatabaseBackup service API.
  * Amazon Outposts
    * Added cmdlet Get-OUTPOrderableInstanceTypeList leveraging the ListOrderableInstanceTypes service API.
    * Added cmdlet Get-OUTPQuote leveraging the GetQuote service API.
    * Added cmdlet Get-OUTPQuoteList leveraging the ListQuotes service API.
    * Added cmdlet New-OUTPQuote leveraging the CreateQuote service API.
    * Added cmdlet Remove-OUTPQuote leveraging the DeleteQuote service API.
    * Added cmdlet Update-OUTPQuote leveraging the UpdateQuote service API.

### 5.0.229 (2026-06-08 20:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.265.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet Add-ADCMemberToFarm: added parameter IdentityCenterRegion.
    * Modified cmdlet Add-ADCMemberToFleet: added parameter IdentityCenterRegion.
    * Modified cmdlet Add-ADCMemberToJob: added parameter IdentityCenterRegion.
    * Modified cmdlet Add-ADCMemberToQueue: added parameter IdentityCenterRegion.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameters Rule_Destination_DestinationMetricsConfiguration_BackupConfiguration_Region and Rule_Source_SourceMetricsConfiguration_MetricsSelectionCriterion.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameters Rule_Destination_DestinationMetricsConfiguration_BackupConfiguration_Region and Rule_Source_SourceMetricsConfiguration_MetricsSelectionCriterion.
  * Amazon DevOps Agent Service
    * Added cmdlet Get-DOPSAsset leveraging the GetAsset service API.
    * Added cmdlet Get-DOPSAssetContent leveraging the GetAssetContent service API.
    * Added cmdlet Get-DOPSAssetFile leveraging the GetAssetFile service API.
    * Added cmdlet Get-DOPSAssetFileList leveraging the ListAssetFiles service API.
    * Added cmdlet Get-DOPSAssetList leveraging the ListAssets service API.
    * Added cmdlet Get-DOPSAssetTypeList leveraging the ListAssetTypes service API.
    * Added cmdlet Get-DOPSAssetVersionList leveraging the ListAssetVersions service API.
    * Added cmdlet New-DOPSAsset leveraging the CreateAsset service API.
    * Added cmdlet New-DOPSAssetFile leveraging the CreateAssetFile service API.
    * Added cmdlet Remove-DOPSAsset leveraging the DeleteAsset service API.
    * Added cmdlet Remove-DOPSAssetFile leveraging the DeleteAssetFile service API.
    * Added cmdlet Update-DOPSAsset leveraging the UpdateAsset service API.
    * Added cmdlet Update-DOPSAssetFile leveraging the UpdateAssetFile service API.
    * Modified cmdlet New-DOPSPrivateConnection: added parameter Mode_ServiceManaged_DnsResolution.
    * Modified cmdlet Register-DOPSService: added parameters ExchangeUrlPrivateConnectionName, ServiceDetails_Mcpserversigv4_AuthorizationConfig_McpRoleArn and TargetUrlPrivateConnectionName.
    * Modified cmdlet Send-DOPSMessage: added parameter AssetId.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRunBatch: added parameter DefaultRunSetting_EngineSetting.
  * Amazon Tax Settings
    * Modified cmdlet Write-TSATaxRegistration: added parameters TaxRegistrationEntry_AdditionalTaxInformation_BelgiumAdditionalInfo_IsMercuriusBoxEnabled, TaxRegistrationEntry_AdditionalTaxInformation_BelgiumAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_ChileAdditionalInfo_BusinessActivity, TaxRegistrationEntry_AdditionalTaxInformation_ChileAdditionalInfo_DocumentType, TaxRegistrationEntry_AdditionalTaxInformation_FranceAdditionalInfo_SirenNumber, TaxRegistrationEntry_AdditionalTaxInformation_ItalyAdditionalInfo_CustomerType, TaxRegistrationEntry_AdditionalTaxInformation_PhilippinesAdditionalInfo_IsVatRegistered and TaxRegistrationEntry_AdditionalTaxInformation_PolandAdditionalInfo_TaxRegistrationNumberType.
    * Modified cmdlet Write-TSATaxRegistrationBatch: added parameters TaxRegistrationEntry_AdditionalTaxInformation_BelgiumAdditionalInfo_IsMercuriusBoxEnabled, TaxRegistrationEntry_AdditionalTaxInformation_BelgiumAdditionalInfo_PeppolId, TaxRegistrationEntry_AdditionalTaxInformation_ChileAdditionalInfo_BusinessActivity, TaxRegistrationEntry_AdditionalTaxInformation_ChileAdditionalInfo_DocumentType, TaxRegistrationEntry_AdditionalTaxInformation_FranceAdditionalInfo_SirenNumber, TaxRegistrationEntry_AdditionalTaxInformation_ItalyAdditionalInfo_CustomerType, TaxRegistrationEntry_AdditionalTaxInformation_PhilippinesAdditionalInfo_IsVatRegistered and TaxRegistrationEntry_AdditionalTaxInformation_PolandAdditionalInfo_TaxRegistrationNumberType.

### 5.0.228 (2026-06-05 20:23Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.264.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon EMR Serverless
    * Modified cmdlet New-EMRServerlessApplication: added parameter ImageConfiguration_ApplicationLevelDigestResolution.
    * Modified cmdlet Update-EMRServerlessApplication: added parameter ImageConfiguration_ApplicationLevelDigestResolution.
  * Amazon QuickSight
    * Added cmdlet Get-QSKnowledgeBaseDetail leveraging the DescribeKnowledgeBase service API.
    * Added cmdlet Get-QSKnowledgeBasePermissionDetail leveraging the DescribeKnowledgeBasePermissions service API.
    * Added cmdlet Get-QSKnowledgeBasisList leveraging the ListKnowledgeBases service API.
    * Added cmdlet Get-QSUsersIndexCapacityList leveraging the ListUsersIndexCapacity service API.
    * Added cmdlet Remove-QSKnowledgeBase leveraging the DeleteKnowledgeBase service API.
    * Added cmdlet Remove-QSKnowledgeBaseBatch leveraging the BatchDeleteKnowledgeBase service API.
    * Added cmdlet Search-QSKnowledgeBasis leveraging the SearchKnowledgeBases service API.
    * Added cmdlet Update-QSKnowledgeBasePermission leveraging the UpdateKnowledgeBasePermissions service API.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMAIBenchmarkJob: added parameters OutputConfig_MlflowConfig_MlflowExperimentName, OutputConfig_MlflowConfig_MlflowResourceArn and OutputConfig_MlflowConfig_MlflowRunName.
    * Modified cmdlet New-SMAIRecommendationJob: added parameters OutputConfig_MlflowConfig_MlflowExperimentName, OutputConfig_MlflowConfig_MlflowResourceArn and OutputConfig_MlflowConfig_MlflowRunName.

### 5.0.227 (2026-06-04 20:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.263.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Config
    * Modified cmdlet Get-CFGConfigRule: added parameter Filters_RuleEvaluationVisibility.
    * Modified cmdlet Write-CFGConfigRule: added parameters ConfigRule_RuleEvaluationVisibility and ConfigRule_Scope_ServicePrincipal.
  * Amazon Elastic MapReduce
    * Added cmdlet Get-EMRSession leveraging the GetSession service API.
    * Added cmdlet Get-EMRSessionEndpoint leveraging the GetSessionEndpoint service API.
    * Added cmdlet Get-EMRSessionList leveraging the ListSessions service API.
    * Added cmdlet Start-EMRSession leveraging the StartSession service API.
    * Added cmdlet Stop-EMRSession leveraging the TerminateSession service API.
    * Modified cmdlet Add-EMRResourceTag: added parameter ClusterId.
    * Modified cmdlet Remove-EMRResourceTag: added parameter ClusterId.
    * Modified cmdlet Start-EMRJobFlow: added parameter SessionEnabled.
  * Amazon Glue
    * Added cmdlet Get-GLUEDashboardUrl leveraging the GetDashboardUrl service API.
    * Added cmdlet Get-GLUESessionEndpoint leveraging the GetSessionEndpoint service API.
    * Modified cmdlet New-GLUESession: added parameter SessionType.
  * Amazon Interactive Video Service
    * Added cmdlet Update-IVSAdConfiguration leveraging the UpdateAdConfiguration service API.
  * Amazon SageMaker Service
    * Modified cmdlet Get-SMModelCard: added parameter IncludedData.
    * Modified cmdlet Get-SMModelPackage: added parameter IncludedData.
  * Amazon Wickr Admin API
    * Modified cmdlet Update-WICNetworkSetting: added parameters Settings_ConsentPopup_CloseButtonLabel, Settings_ConsentPopup_Content, Settings_ConsentPopup_Enabled and Settings_ConsentPopup_Header.
    * Modified cmdlet Update-WICSecurityGroup: added parameter SecurityGroupSettings_MaxNonSsoSessionMinute.

### 5.0.226 (2026-06-03 20:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.262.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Modified cmdlet Search-CONNContact: added parameter SearchCriteria_AiAgents_Criterion.
  * Amazon Cost Explorer
    * Modified cmdlet Start-CECommitmentPurchaseAnalysis: added parameter CommitmentPurchaseAnalysisConfiguration_SavingsPlansPurchaseAnalysisConfiguration_SavingsPlansTargetCoverage.
  * Amazon End User Messaging Social
    * Added cmdlet Disable-SOCIALWhatsAppFlow leveraging the DeprecateWhatsAppFlow service API.
    * Added cmdlet Get-SOCIALWhatsAppFlow leveraging the GetWhatsAppFlow service API.
    * Added cmdlet Get-SOCIALWhatsAppFlowAssetList leveraging the ListWhatsAppFlowAssets service API.
    * Added cmdlet Get-SOCIALWhatsAppFlowList leveraging the ListWhatsAppFlows service API.
    * Added cmdlet Get-SOCIALWhatsAppFlowPreview leveraging the GetWhatsAppFlowPreview service API.
    * Added cmdlet New-SOCIALWhatsAppFlow leveraging the CreateWhatsAppFlow service API.
    * Added cmdlet Publish-SOCIALWhatsAppFlow leveraging the PublishWhatsAppFlow service API.
    * Added cmdlet Remove-SOCIALWhatsAppFlow leveraging the DeleteWhatsAppFlow service API.
    * Added cmdlet Update-SOCIALWhatsAppFlow leveraging the UpdateWhatsAppFlow service API.
    * Added cmdlet Update-SOCIALWhatsAppFlowAsset leveraging the UpdateWhatsAppFlowAssets service API.
  * Amazon Inspector2
    * Modified cmdlet Update-INS2Configuration: added parameter Ec2Configuration_ActivateVMScanner.

### 5.0.225 (2026-06-03 07:36Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.261.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.224 (2026-06-02 20:29Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.260.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Get-EC2CapacityReservationCancellationQuoteDetail leveraging the DescribeCapacityReservationCancellationQuotes service API.
    * Added cmdlet New-EC2CapacityReservationCancellationQuote leveraging the CreateCapacityReservationCancellationQuote service API.
    * Modified cmdlet Remove-EC2CapacityReservation: added parameters ApplyCancellationCharge and QuoteId.
  * Amazon ElastiCache
    * Modified cmdlet Edit-ECReplicationGroup: added parameter Durability.
    * Modified cmdlet New-ECReplicationGroup: added parameter Durability.
  * Amazon Lambda
    * Modified cmdlet New-LMCapacityProvider: added parameters PropagateTags_ExplicitTag and PropagateTags_Mode.
    * Modified cmdlet Update-LMCapacityProvider: added parameters PropagateTags_ExplicitTag and PropagateTags_Mode.
  * Amazon Location Service Routes V2
    * Modified cmdlet Get-GEORRoute: added parameters TravelModeOptions_Intermodal_AccessibilityAttribute, TravelModeOptions_Intermodal_MaxTransfer, TravelModeOptions_Intermodal_Pedestrian_MaxDistance, TravelModeOptions_Intermodal_Pedestrian_Speed, TravelModeOptions_Intermodal_Rental_AllowedMode, TravelModeOptions_Intermodal_Rental_EnabledFor, TravelModeOptions_Intermodal_Rental_ExcludedMode, TravelModeOptions_Intermodal_Taxi_AllowedMode, TravelModeOptions_Intermodal_Taxi_EnabledFor, TravelModeOptions_Intermodal_Taxi_ExcludedMode, TravelModeOptions_Intermodal_Transit_AllowedMode, TravelModeOptions_Intermodal_Transit_EnabledFor, TravelModeOptions_Intermodal_Transit_ExcludedMode, TravelModeOptions_Intermodal_Vehicle_AllowedMode, TravelModeOptions_Intermodal_Vehicle_EnabledFor, TravelModeOptions_Intermodal_Vehicle_ExcludedMode, TravelModeOptions_Transit_AccessibilityAttribute, TravelModeOptions_Transit_AllowedMode, TravelModeOptions_Transit_ExcludedMode, TravelModeOptions_Transit_MaxTransfer, TravelModeOptions_Transit_Pedestrian_MaxDistance and TravelModeOptions_Transit_Pedestrian_Speed.
  * Amazon Sagemaker Job Runtime Service. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SMJR and can be listed using the command 'Get-AWSCmdletName -Service SMJR'.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMJobDetail leveraging the DescribeJob service API.
    * Added cmdlet Get-SMJobList leveraging the ListJobs service API.
    * Added cmdlet Get-SMJobSchemaVersionDetail leveraging the DescribeJobSchemaVersion service API.
    * Added cmdlet Get-SMJobSchemaVersionList leveraging the ListJobSchemaVersions service API.
    * Added cmdlet New-SMJob leveraging the CreateJob service API.
    * Added cmdlet Remove-SMJob leveraging the DeleteJob service API.
    * Added cmdlet Stop-SMJob leveraging the StopJob service API.

### 5.0.223 (2026-06-01 20:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.259.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Cognito Identity Provider
    * Added cmdlet Get-CGIPUserPoolReplicaList leveraging the ListUserPoolReplicas service API.
    * Added cmdlet New-CGIPUserPoolReplica leveraging the CreateUserPoolReplica service API.
    * Added cmdlet Remove-CGIPUserPoolReplica leveraging the DeleteUserPoolReplica service API.
    * Added cmdlet Update-CGIPUserPoolReplica leveraging the UpdateUserPoolReplica service API.
    * Modified cmdlet New-CGIPUserPool: added parameters IssuerConfiguration_Type, KeyConfiguration_KeyType and KeyConfiguration_KmsKeyArn.
    * Modified cmdlet New-CGIPUserPoolDomain: added parameters Routing_Failover_PrimaryRoute53HealthCheckId and Routing_Failover_SecondaryRegion.
    * Modified cmdlet Update-CGIPUserPool: added parameters IssuerConfiguration_Type, KeyConfiguration_KeyType and KeyConfiguration_KmsKeyArn.
    * Modified cmdlet Update-CGIPUserPoolDomain: added parameters Routing_Failover_PrimaryRoute53HealthCheckId and Routing_Failover_SecondaryRegion.
  * Amazon QuickSight
    * Added cmdlet Get-QSAgentDetail leveraging the DescribeAgent service API.
    * Added cmdlet Get-QSAgentList leveraging the ListAgents service API.
    * Added cmdlet Get-QSAgentPermissionDetail leveraging the DescribeAgentPermissions service API.
    * Added cmdlet Get-QSFlowDetail leveraging the DescribeFlow service API.
    * Added cmdlet Get-QSSpaceDetail leveraging the DescribeSpace service API.
    * Added cmdlet Get-QSSpaceList leveraging the ListSpaces service API.
    * Added cmdlet Get-QSSpacePermissionDetail leveraging the DescribeSpacePermissions service API.
    * Added cmdlet Get-QSSpaceResourceList leveraging the ListSpaceResources service API.
    * Added cmdlet New-QSAgent leveraging the CreateAgent service API.
    * Added cmdlet New-QSFlow leveraging the CreateFlow service API.
    * Added cmdlet New-QSSpace leveraging the CreateSpace service API.
    * Added cmdlet Remove-QSAgent leveraging the DeleteAgent service API.
    * Added cmdlet Remove-QSFlow leveraging the DeleteFlow service API.
    * Added cmdlet Remove-QSSpace leveraging the DeleteSpace service API.
    * Added cmdlet Search-QSAgent leveraging the SearchAgents service API.
    * Added cmdlet Search-QSSpace leveraging the SearchSpaces service API.
    * Added cmdlet Update-QSAgent leveraging the UpdateAgent service API.
    * Added cmdlet Update-QSAgentPermission leveraging the UpdateAgentPermissions service API.
    * Added cmdlet Update-QSFlow leveraging the UpdateFlow service API.
    * Added cmdlet Update-QSSpace leveraging the UpdateSpace service API.
    * Added cmdlet Update-QSSpacePermission leveraging the UpdateSpacePermissions service API.
    * Added cmdlet Update-QSSpaceResource leveraging the UpdateSpaceResources service API.

### 5.0.222 (2026-05-29 20:20Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.258.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock
    * Modified cmdlet Start-BDRAutomatedReasoningPolicyBuildWorkflow: added parameters SourceContent_WorkflowContent_IterativeRefinementContent_Document and SourceContent_WorkflowContent_IterativeRefinementContent_Feedback.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCApiKeyCredentialProvider: added parameters ApiKeySecretConfig_JsonKey, ApiKeySecretConfig_SecretId and ApiKeySecretSource.
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_AtlassianOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_AtlassianOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_AtlassianOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_GithubOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_GithubOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_GithubOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_GoogleOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_GoogleOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_GoogleOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_IncludedOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_IncludedOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_IncludedOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_LinkedinOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_LinkedinOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_LinkedinOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_MicrosoftOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_MicrosoftOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_MicrosoftOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_SalesforceOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_SalesforceOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_SalesforceOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_SlackOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_SlackOauth2ProviderConfig_ClientSecretConfig_SecretId and Oauth2ProviderConfigInput_SlackOauth2ProviderConfig_ClientSecretSource.
    * Modified cmdlet New-BACCPaymentCredentialProvider: added parameters ProviderConfigurationInput_CoinbaseCdpConfiguration_ApiKeySecretConfig_JsonKey, ProviderConfigurationInput_CoinbaseCdpConfiguration_ApiKeySecretConfig_SecretId, ProviderConfigurationInput_CoinbaseCdpConfiguration_ApiKeySecretSource, ProviderConfigurationInput_CoinbaseCdpConfiguration_WalletSecretConfig_JsonKey, ProviderConfigurationInput_CoinbaseCdpConfiguration_WalletSecretConfig_SecretId, ProviderConfigurationInput_CoinbaseCdpConfiguration_WalletSecretSource, ProviderConfigurationInput_StripePrivyConfiguration_AppSecretConfig_JsonKey, ProviderConfigurationInput_StripePrivyConfiguration_AppSecretConfig_SecretId, ProviderConfigurationInput_StripePrivyConfiguration_AppSecretSource, ProviderConfigurationInput_StripePrivyConfiguration_AuthorizationPrivateKeyConfig_JsonKey, ProviderConfigurationInput_StripePrivyConfiguration_AuthorizationPrivateKeyConfig_SecretId and ProviderConfigurationInput_StripePrivyConfiguration_AuthorizationPrivateKeySource.
    * Modified cmdlet Update-BACCApiKeyCredentialProvider: added parameters ApiKeySecretConfig_JsonKey, ApiKeySecretConfig_SecretId and ApiKeySecretSource.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_AtlassianOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_AtlassianOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_AtlassianOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_GithubOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_GithubOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_GithubOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_GoogleOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_GoogleOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_GoogleOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_IncludedOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_IncludedOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_IncludedOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_LinkedinOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_LinkedinOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_LinkedinOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_MicrosoftOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_MicrosoftOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_MicrosoftOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_SalesforceOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_SalesforceOauth2ProviderConfig_ClientSecretConfig_SecretId, Oauth2ProviderConfigInput_SalesforceOauth2ProviderConfig_ClientSecretSource, Oauth2ProviderConfigInput_SlackOauth2ProviderConfig_ClientSecretConfig_JsonKey, Oauth2ProviderConfigInput_SlackOauth2ProviderConfig_ClientSecretConfig_SecretId and Oauth2ProviderConfigInput_SlackOauth2ProviderConfig_ClientSecretSource.
    * Modified cmdlet Update-BACCPaymentCredentialProvider: added parameters ProviderConfigurationInput_CoinbaseCdpConfiguration_ApiKeySecretConfig_JsonKey, ProviderConfigurationInput_CoinbaseCdpConfiguration_ApiKeySecretConfig_SecretId, ProviderConfigurationInput_CoinbaseCdpConfiguration_ApiKeySecretSource, ProviderConfigurationInput_CoinbaseCdpConfiguration_WalletSecretConfig_JsonKey, ProviderConfigurationInput_CoinbaseCdpConfiguration_WalletSecretConfig_SecretId, ProviderConfigurationInput_CoinbaseCdpConfiguration_WalletSecretSource, ProviderConfigurationInput_StripePrivyConfiguration_AppSecretConfig_JsonKey, ProviderConfigurationInput_StripePrivyConfiguration_AppSecretConfig_SecretId, ProviderConfigurationInput_StripePrivyConfiguration_AppSecretSource, ProviderConfigurationInput_StripePrivyConfiguration_AuthorizationPrivateKeyConfig_JsonKey, ProviderConfigurationInput_StripePrivyConfiguration_AuthorizationPrivateKeyConfig_SecretId and ProviderConfigurationInput_StripePrivyConfiguration_AuthorizationPrivateKeySource.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRun: added parameter EngineSetting.
  * Amazon QuickSight
    * Added cmdlet Get-QSOAuthClientApplicationDetail leveraging the DescribeOAuthClientApplication service API.
    * Added cmdlet Get-QSOAuthClientApplicationList leveraging the ListOAuthClientApplications service API.
    * Added cmdlet New-QSOAuthClientApplication leveraging the CreateOAuthClientApplication service API.
    * Added cmdlet Remove-QSOAuthClientApplication leveraging the DeleteOAuthClientApplication service API.
    * Added cmdlet Update-QSOAuthClientApplication leveraging the UpdateOAuthClientApplication service API.
  * Amazon Route 53 Resolver
    * Added cmdlet Get-R53RFirewallRuleTypeList leveraging the ListFirewallRuleTypes service API.
    * Added cmdlet New-R53RFirewallRuleBatch leveraging the BatchCreateFirewallRule service API.
    * Added cmdlet Remove-R53RFirewallRuleBatch leveraging the BatchDeleteFirewallRule service API.
    * Added cmdlet Update-R53RFirewallRuleBatch leveraging the BatchUpdateFirewallRule service API.
    * Modified cmdlet Edit-R53RFirewallRule: added parameters FirewallRuleType_DnsThreatProtection_ConfidenceThreshold, FirewallRuleType_DnsThreatProtection_Value, FirewallRuleType_FirewallAdvancedContentCategory_Category and FirewallRuleType_FirewallAdvancedThreatCategory_Category.
    * Modified cmdlet New-R53RFirewallRule: added parameters FirewallRuleType_DnsThreatProtection_ConfidenceThreshold, FirewallRuleType_DnsThreatProtection_Value, FirewallRuleType_FirewallAdvancedContentCategory_Category and FirewallRuleType_FirewallAdvancedThreatCategory_Category.
  * Amazon Simple Email Service V2 (SES V2)
    * Added cmdlet Write-SES2TenantSuppressionAttribute leveraging the PutTenantSuppressionAttributes service API.
    * Modified cmdlet Get-SES2SuppressedDestination: added parameter TenantName.
    * Modified cmdlet Get-SES2SuppressedDestinationList: added parameter TenantName.
    * Modified cmdlet New-SES2ConfigurationSet: added parameter SuppressionOptions_SuppressionScope.
    * Modified cmdlet New-SES2Tenant: added parameters SuppressionAttributes_SuppressedReason and SuppressionAttributes_SuppressionScope.
    * Modified cmdlet Remove-SES2SuppressedDestination: added parameter TenantName.
    * Modified cmdlet Write-SES2ConfigurationSetSuppressionOption: added parameter SuppressionScope.
    * Modified cmdlet Write-SES2SuppressedDestination: added parameter TenantName.
  * Amazon RDS DataService: `ArrayValue` members `LongValues`, `DoubleValues`, and `BooleanValues` are now `List<long?>`, `List<double?>`, and `List<bool?>`, and preserve null elements returned in SQL arrays. Previously, null elements were coerced to `0`, `0.0`, and `false` (for example, `SELECT ARRAY[1, NULL, 3]::bigint[]` returned `[1, 0, 3]` and now returns `[1, null, 3]`). `StringValues` and nested `ArrayValues` are unchanged -- reference types already preserved null. Existing code that assigns value-type elements to non-nullable variables won't compile; migrate by unwrapping with `.GetValueOrDefault()`, changing the target type to nullable, or using `??` to supply a default.

### 5.0.221 (2026-05-28 20:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.257.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Modified cmdlet New-APSImportedImage: added parameter WorkspaceImageId.
  * Amazon AWSDeadlineCloud
    * Added cmdlet Get-ADCVolume leveraging the GetVolume service API.
    * Added cmdlet Get-ADCVolumeList leveraging the ListVolumes service API.
    * Added cmdlet Remove-ADCVolume leveraging the DeleteVolume service API.
    * Modified cmdlet New-ADCFleet: added parameters Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_Iops, Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_LastUsedTtlHour, Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_MountPath, Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_SizeGiB and Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_ThroughputMiB.
    * Modified cmdlet Update-ADCFleet: added parameters Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_Iops, Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_LastUsedTtlHour, Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_MountPath, Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_SizeGiB and Configuration_ServiceManagedEc2_PersistentVolumeConfiguration_ThroughputMiB.
  * Amazon Bedrock
    * Modified cmdlet New-BDRCustomModel: added parameter CustomModelDataSource_ModelPackageArnDataSource_ModelPackageArn.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCHarness: added parameters Model_BedrockModelConfig_AdditionalParam, Model_BedrockModelConfig_ApiFormat, Model_LiteLlmModelConfig_AdditionalParam, Model_LiteLlmModelConfig_ApiBase, Model_LiteLlmModelConfig_ApiKeyArn, Model_LiteLlmModelConfig_MaxToken, Model_LiteLlmModelConfig_ModelId, Model_LiteLlmModelConfig_Temperature, Model_LiteLlmModelConfig_TopP, Model_OpenAiModelConfig_AdditionalParam and Model_OpenAiModelConfig_ApiFormat.
    * Modified cmdlet Update-BACCHarness: added parameters Model_BedrockModelConfig_AdditionalParam, Model_BedrockModelConfig_ApiFormat, Model_LiteLlmModelConfig_AdditionalParam, Model_LiteLlmModelConfig_ApiBase, Model_LiteLlmModelConfig_ApiKeyArn, Model_LiteLlmModelConfig_MaxToken, Model_LiteLlmModelConfig_ModelId, Model_LiteLlmModelConfig_Temperature, Model_LiteLlmModelConfig_TopP, Model_OpenAiModelConfig_AdditionalParam and Model_OpenAiModelConfig_ApiFormat.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACHarness: added parameters Model_BedrockModelConfig_AdditionalParam, Model_BedrockModelConfig_ApiFormat, Model_LiteLlmModelConfig_AdditionalParam, Model_LiteLlmModelConfig_ApiBase, Model_LiteLlmModelConfig_ApiKeyArn, Model_LiteLlmModelConfig_MaxToken, Model_LiteLlmModelConfig_ModelId, Model_LiteLlmModelConfig_Temperature, Model_LiteLlmModelConfig_TopP, Model_OpenAiModelConfig_AdditionalParam, Model_OpenAiModelConfig_ApiFormat and RuntimeUserId.
  * Amazon Connect Customer Profiles
    * Added cmdlet Write-CPFProfileObjectBatch leveraging the BatchPutProfileObject service API.
  * Amazon Control Catalog
    * Modified cmdlet Get-CLCATControlList: added parameter Filter_GovernedProvider.
  * Amazon IoT
    * Modified cmdlet Get-IOTThingConnectivityData: added parameter IncludeSocketInformation.
    * Modified cmdlet Update-IOTIndexingConfiguration: added parameter ThingIndexingConfiguration_Filter_Connectivity_IncludeSocketInformation.
  * Amazon OpenSearch Serverless
    * Modified cmdlet New-OSSCollection: added parameter DeletionProtection.
    * Modified cmdlet New-OSSCollectionGroup: added parameter Generation.
    * Modified cmdlet Update-OSSCollection: added parameter DeletionProtection.
  * Amazon Parallel Computing Service
    * Modified cmdlet New-PCSComputeNodeGroup: added parameter SlurmConfiguration_ScaleDownIdleTimeInSecond.
    * Modified cmdlet Update-PCSComputeNodeGroup: added parameter SlurmConfiguration_ScaleDownIdleTimeInSecond.
  * Amazon Resilience Hub V2. Added cmdlets to support the service. Cmdlets for the service have the noun prefix RH2 and can be listed using the command 'Get-AWSCmdletName -Service RH2'.

### 5.0.220 (2026-05-27 19:57Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.256.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Data Automation for Amazon Bedrock
    * Modified cmdlet New-BDADataAutomationProject: added parameter CustomOutputConfiguration_Document_FallbackBlueprint.
    * Modified cmdlet Update-BDADataAutomationProject: added parameter CustomOutputConfiguration_Document_FallbackBlueprint.
  * Amazon Elemental Inference
    * Added cmdlet Export-EMIDictionaryEntry leveraging the ExportDictionaryEntries service API.
    * Added cmdlet Get-EMIDictionary leveraging the GetDictionary service API.
    * Added cmdlet Get-EMIDictionaryList leveraging the ListDictionaries service API.
    * Added cmdlet New-EMIDictionary leveraging the CreateDictionary service API.
    * Added cmdlet Remove-EMIDictionary leveraging the DeleteDictionary service API.
    * Added cmdlet Update-EMIDictionary leveraging the UpdateDictionary service API.
  * Amazon Elemental MediaLive
    * Modified cmdlet New-EMLChannel: added parameter InferenceSettings_AudioFeedInput.
    * Modified cmdlet Update-EMLChannel: added parameter InferenceSettings_AudioFeedInput.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMCluster: added parameters RestrictedInstanceGroupsConfig_SharedEnvironmentConfig_FSxLustreConfig_PerUnitStorageThroughput, RestrictedInstanceGroupsConfig_SharedEnvironmentConfig_FSxLustreConfig_SizeInGiB and RestrictedInstanceGroupsConfig_SharedEnvironmentConfig_FSxLustreDeletionPolicy.
    * Modified cmdlet Update-SMCluster: added parameters RestrictedInstanceGroupsConfig_SharedEnvironmentConfig_FSxLustreConfig_PerUnitStorageThroughput, RestrictedInstanceGroupsConfig_SharedEnvironmentConfig_FSxLustreConfig_SizeInGiB and RestrictedInstanceGroupsConfig_SharedEnvironmentConfig_FSxLustreDeletionPolicy.

### 5.0.219 (2026-05-26 20:23Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.255.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Backup
    * Added cmdlet Get-BAKPITRMalwareScanResult leveraging the GetPITRMalwareScanResults service API.
    * Modified cmdlet Start-BAKScanJob: added parameter ContinuousScanEndTime.
  * Amazon DataZone
    * Modified cmdlet Write-DZEnvironmentBlueprintConfiguration: added parameters AllowUserProvidedConfiguration and ResourceConfiguration.
  * Amazon GuardDuty
    * Modified cmdlet Start-GDMalwareScan: added parameters ScanConfiguration_RecoveryPoint_ContinuousScanDetails_EndTime and ScanConfiguration_RecoveryPoint_ContinuousScanDetails_StartTime.

### 5.0.218 (2026-05-22 20:21Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.254.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameters Props_VpcProperties_SecurityGroupId, Props_VpcProperties_SubnetId and Props_VpcProperties_VpcId.
    * Modified cmdlet Update-DZConnection: added parameters Props_VpcProperties_SecurityGroupId, Props_VpcProperties_SubnetId and Props_VpcProperties_VpcId.
  * Amazon Elastic Compute Cloud
    * [Breaking Change] Modified cmdlet Edit-EC2InstanceAttribute: removed parameter UserData; added parameters EnclaveOptions_Enabled and UserData_Value.
    * [Breaking Change] Modified cmdlet New-EC2InstanceBundle: the type of parameter S3_UploadPolicy changed from System.String to System.Byte[].
  * Amazon Invoicing
    * Modified cmdlet New-INVInvoiceUnit: added parameter ClientToken.
    * Modified cmdlet Remove-INVInvoiceUnit: added parameter ClientToken.
    * Modified cmdlet Remove-INVProcurementPortalPreference: added parameter ClientToken.
    * Modified cmdlet Update-INVInvoiceUnit: added parameter ClientToken.
    * Modified cmdlet Update-INVProcurementPortalPreferenceStatus: added parameter ClientToken.
    * Modified cmdlet Write-INVProcurementPortalPreference: added parameter ClientToken.
  * Amazon Performance Insights
    * Added cmdlet Get-PIPerformanceAnalysisReportRecommendationList leveraging the ListPerformanceAnalysisReportRecommendations service API.

### 5.0.217 (2026-05-21 22:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.253.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Add-BACCDatasetExample leveraging the AddDatasetExamples service API.
    * Added cmdlet Get-BACCDataset leveraging the GetDataset service API.
    * Added cmdlet Get-BACCDatasetExampleList leveraging the ListDatasetExamples service API.
    * Added cmdlet Get-BACCDatasetList leveraging the ListDatasets service API.
    * Added cmdlet Get-BACCDatasetVersionList leveraging the ListDatasetVersions service API.
    * Added cmdlet New-BACCDataset leveraging the CreateDataset service API.
    * Added cmdlet New-BACCDatasetVersion leveraging the CreateDatasetVersion service API.
    * Added cmdlet Remove-BACCDataset leveraging the DeleteDataset service API.
    * Added cmdlet Remove-BACCDatasetExample leveraging the DeleteDatasetExamples service API.
    * Added cmdlet Update-BACCDataset leveraging the UpdateDataset service API.
    * Added cmdlet Update-BACCDatasetExample leveraging the UpdateDatasetExamples service API.
  * Amazon Clean Rooms Service
    * Modified cmdlet Start-CRSProtectedJob: added parameter JobComputePayerAccountId.
    * Modified cmdlet Start-CRSProtectedQuery: added parameter QueryComputePayerAccountId.
    * Modified cmdlet Update-CRSMembership: added parameters MembershipPaymentConfiguration_JobCompute_IsResponsible, MembershipPaymentConfiguration_MachineLearning_ModelInference_IsResponsible, MembershipPaymentConfiguration_MachineLearning_ModelTraining_IsResponsible, MembershipPaymentConfiguration_MachineLearning_SyntheticDataGeneration_IsResponsible and MembershipPaymentConfiguration_QueryCompute_IsResponsible.
  * Amazon CleanRoomsML
    * Modified cmdlet New-CRMLMLInputChannel: added parameters PayerConfiguration_ComputePayerAccountId and PayerConfiguration_SyntheticDataPayerAccountId.
    * Modified cmdlet New-CRMLTrainedModel: added parameter MlModelTrainingPayerAccountId.
    * Modified cmdlet Start-CRMLTrainedModelInferenceJob: added parameter MlModelInferencePayerAccountId.
  * Amazon Elastic VMware Service
    * Added cmdlet Get-EVSDepotUrl leveraging the GetDepotUrl service API.
  * Amazon Elemental MediaConnect
    * Modified cmdlet Update-EMCNFlowOutput: added parameter NdiOutputTimecodeSource.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMDomain: added parameter HomeEfsFileSystemCreation.
    * Modified cmdlet Update-SMDomain: added parameter HomeEfsFileSystemCreation.
  * Amazon Verified Permissions
    * Modified cmdlet Remove-AVPPolicyStoreAlias: added parameter DeletionMode.

### 5.0.216 (2026-05-20 20:26Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.252.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Runtime
    * Modified cmdlet Invoke-BDRRModel: added parameter RequestMetadata.
    * Modified cmdlet Invoke-BDRRModelWithResponseStream: added parameter RequestMetadata.
  * Amazon Connect Customer Profiles
    * Modified cmdlet New-CPFRecommender: added parameter RecommenderConfig_ExcludedColumn.
    * Modified cmdlet Update-CPFRecommender: added parameter RecommenderConfig_ExcludedColumn.
  * Amazon Key Management Service
    * Modified cmdlet Get-KMSGrantList: added parameter GranteeServicePrincipal.
    * Modified cmdlet Get-KMSRetirableGrant: added parameter RetiringServicePrincipal.
    * Modified cmdlet New-KMSGrant: added parameters Constraints_SourceArn, GranteeServicePrincipal and RetiringServicePrincipal.
  * Amazon Payment Cryptography Data
    * Added cmdlet New-PAYCDAuthRequestCryptogram leveraging the GenerateAuthRequestCryptogram service API.
    * Modified cmdlet New-PAYCDAs2805KekValidation: added parameter KekValidationType_KekValidationRequest_RandomKeyMaxLength.
  * Removed bundled log4net.dll from the AWSPowerShell module. This library is no longer used by AWSSDK.Core v4, which removed its internal log4net integration.

### 5.0.215 (2026-05-19 20:10Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.251.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameter Configuration_Mcpserversigv4_Tool.
    * Modified cmdlet Register-DOPSService: added parameters ServiceDetails_Mcpserversigv4_AuthorizationConfig_CustomHeader, ServiceDetails_Mcpserversigv4_AuthorizationConfig_Region, ServiceDetails_Mcpserversigv4_AuthorizationConfig_RoleArn, ServiceDetails_Mcpserversigv4_AuthorizationConfig_Service, ServiceDetails_Mcpserversigv4_Description, ServiceDetails_Mcpserversigv4_Endpoint and ServiceDetails_Mcpserversigv4_Name.
    * Modified cmdlet Update-DOPSAssociation: added parameter Configuration_Mcpserversigv4_Tool.

### 5.0.214 (2026-05-18 20:25Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.250.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon EC2 Container Service
    * Added cmdlet Resume-ECSServiceDeployment leveraging the ContinueServiceDeployment service API.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2IpamPoolAllocation leveraging the ModifyIpamPoolAllocation service API.
    * Added cmdlet Get-EC2IpamPoolAllocationDetail leveraging the DescribeIpamPoolAllocations service API.
    * Modified cmdlet New-EC2IpamPoolCidr: added parameter TagSpecification.
  * Amazon IAM Access Analyzer
    * Added cmdlet New-IAMAAServiceLinkedAnalyzer leveraging the CreateServiceLinkedAnalyzer service API.
    * Added cmdlet Remove-IAMAAServiceLinkedAnalyzer leveraging the DeleteServiceLinkedAnalyzer service API.
  * Amazon QuickSight
    * Modified cmdlet New-QSDataSet: added parameter SemanticModelConfiguration_SemanticMetadata.
    * Modified cmdlet Update-QSDataSet: added parameter SemanticModelConfiguration_SemanticMetadata.

### 5.0.213 (2026-05-15 21:25Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.249.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Partner Central Selling API
    * Modified cmdlet Invoke-PCCreateOpportunity: added parameters Project_ExpectedContractDuration_Term and Project_ExpectedContractDuration_Value.
    * Modified cmdlet Update-PCOpportunity: added parameters Project_ExpectedContractDuration_Term and Project_ExpectedContractDuration_Value.
  * **BREAKING CHANGE**: Region resolution now honors `-ProfileName`. Previously, the `region` key from the named profile was ignored and `[default]`'s region was used instead. Cmdlets now resolve region from the named profile first, falling back to `default` as before. Customers whose named profile and `default` specified different regions will see calls now route to the named profile's region.

### 5.0.212 (2026-05-14 20:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.248.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock
    * Added cmdlet Get-BDRAdvancedPromptOptimizationJob leveraging the GetAdvancedPromptOptimizationJob service API.
    * Added cmdlet Get-BDRAdvancedPromptOptimizationJobList leveraging the ListAdvancedPromptOptimizationJobs service API.
    * Added cmdlet New-BDRAdvancedPromptOptimizationJob leveraging the CreateAdvancedPromptOptimizationJob service API.
    * Added cmdlet Remove-BDRAdvancedPromptOptimizationJobBatch leveraging the BatchDeleteAdvancedPromptOptimizationJob service API.
    * Added cmdlet Stop-BDRAdvancedPromptOptimizationJob leveraging the StopAdvancedPromptOptimizationJob service API.
  * Amazon CloudFront
    * Modified cmdlet New-CFTrustStore: added parameter UseClientCertificateOCSPEndpoint.
    * Modified cmdlet Update-CFTrustStore: added parameter UseClientCertificateOCSPEndpoint.
  * Amazon DataZone
    * Added cmdlet Get-DZNotebook leveraging the GetNotebook service API.
    * Added cmdlet Get-DZNotebookExport leveraging the GetNotebookExport service API.
    * Added cmdlet Get-DZNotebookList leveraging the ListNotebooks service API.
    * Added cmdlet New-DZNotebook leveraging the CreateNotebook service API.
    * Added cmdlet Remove-DZNotebook leveraging the DeleteNotebook service API.
    * Added cmdlet Start-DZNotebookExport leveraging the StartNotebookExport service API.
    * Added cmdlet Start-DZNotebookImport leveraging the StartNotebookImport service API.
    * Added cmdlet Update-DZNotebook leveraging the UpdateNotebook service API.
  * Amazon Glue
    * Modified cmdlet Get-GLUECatalogList: added parameter HasDatabases.
  * Amazon Managed Grafana
    * Modified cmdlet New-MGRFWorkspace: added parameter IpAddressType.
    * Modified cmdlet Update-MGRFWorkspace: added parameter IpAddressType.
  * Amazon Q Connect
    * Added cmdlet Get-QCModelList leveraging the ListModels service API.

### 5.0.211 (2026-05-13 20:33Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.247.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AmazonConnectCampaignServiceV2
    * Modified cmdlet New-CCS2Campaign: added parameter CommunicationTimeConfig_LocalTimeZoneConfig_LocalTimeZoneDetectionScope.
    * Modified cmdlet Update-CCS2CampaignCommunicationTime: added parameter CommunicationTimeConfig_LocalTimeZoneConfig_LocalTimeZoneDetectionScope.
  * Amazon Aurora DSQL
    * Added cmdlet Get-DSQLStream leveraging the GetStream service API.
    * Added cmdlet Get-DSQLStreamList leveraging the ListStreams service API.
    * Added cmdlet New-DSQLStream leveraging the CreateStream service API.
    * Added cmdlet Remove-DSQLStream leveraging the DeleteStream service API.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCPolicyEngineSummary leveraging the GetPolicyEngineSummary service API.
    * Added cmdlet Get-BACCPolicyEngineSummaryList leveraging the ListPolicyEngineSummaries service API.
    * Added cmdlet Get-BACCPolicyGenerationSummary leveraging the GetPolicyGenerationSummary service API.
    * Added cmdlet Get-BACCPolicyGenerationSummaryList leveraging the ListPolicyGenerationSummaries service API.
    * Added cmdlet Get-BACCPolicySummary leveraging the GetPolicySummary service API.
    * Added cmdlet Get-BACCPolicySummaryList leveraging the ListPolicySummaries service API.
    * Modified cmdlet Get-BACCRegistryList: added parameter AuthorizerType.
    * Modified cmdlet New-BACCAgentRuntime: added parameter NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint.
    * Modified cmdlet New-BACCBrowser: added parameter NetworkConfiguration_VpcConfig_RequireServiceS3Endpoint.
    * Modified cmdlet New-BACCCodeInterpreter: added parameter NetworkConfiguration_VpcConfig_RequireServiceS3Endpoint.
    * Modified cmdlet New-BACCHarness: added parameter Environment_AgentCoreRuntimeEnvironment_NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint.
    * Modified cmdlet Update-BACCHarness: added parameter Environment_AgentCoreRuntimeEnvironment_NetworkConfiguration_NetworkModeConfig_RequireServiceS3Endpoint.
  * Amazon Elasticsearch
    * Modified cmdlet New-ESDomain: added parameters AutomatedSnapshotPauseOptions_Enabled, AutomatedSnapshotPauseOptions_EndTime and AutomatedSnapshotPauseOptions_StartTime.
    * Modified cmdlet Update-ESDomainConfig: added parameters AutomatedSnapshotPauseOptions_Enabled, AutomatedSnapshotPauseOptions_EndTime and AutomatedSnapshotPauseOptions_StartTime.
  * Amazon End User Messaging Social
    * Modified cmdlet Get-SOCIALWhatsAppMessageTemplate: added parameters TemplateLanguageCode and TemplateName.
    * Modified cmdlet Update-SOCIALWhatsAppMessageTemplate: added parameters TemplateLanguageCode and TemplateName.
  * Amazon Lightsail
    * Modified cmdlet New-LSDistribution: added parameter Origin_IpAddressType.
    * Modified cmdlet Update-LSDistribution: added parameter Origin_IpAddressType.
  * Amazon OpenSearch Service
    * Modified cmdlet New-OSDomain: added parameters AutomatedSnapshotPauseOptions_Enabled, AutomatedSnapshotPauseOptions_EndTime and AutomatedSnapshotPauseOptions_StartTime.
    * Modified cmdlet Update-OSDomainConfig: added parameters AutomatedSnapshotPauseOptions_Enabled, AutomatedSnapshotPauseOptions_EndTime and AutomatedSnapshotPauseOptions_StartTime.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_AccessAppsNativeDataStore, Capabilities_App, Capabilities_CreateAndUpdateApp, Capabilities_InvokeAppsAIInference and Capabilities_ShareApp.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_AccessAppsNativeDataStore, Capabilities_App, Capabilities_CreateAndUpdateApp, Capabilities_InvokeAppsAIInference and Capabilities_ShareApp.
  * Amazon RTBFabric
    * Added cmdlet Add-RTBCertificate leveraging the AssociateCertificate service API.
    * Added cmdlet Get-RTBCertificateAssociation leveraging the GetCertificateAssociation service API.
    * Added cmdlet Get-RTBCertificateAssociationList leveraging the ListCertificateAssociations service API.
    * Added cmdlet Get-RTBLinkRoutingRule leveraging the GetLinkRoutingRule service API.
    * Added cmdlet Get-RTBLinkRoutingRuleList leveraging the ListLinkRoutingRules service API.
    * Added cmdlet New-RTBLinkRoutingRule leveraging the CreateLinkRoutingRule service API.
    * Added cmdlet Remove-RTBCertificate leveraging the DisassociateCertificate service API.
    * Added cmdlet Remove-RTBLinkRoutingRule leveraging the DeleteLinkRoutingRule service API.
    * Added cmdlet Update-RTBLinkRoutingRule leveraging the UpdateLinkRoutingRule service API.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMApp: added parameter ResourceSpec_TrainingPlanArn.
    * Modified cmdlet New-SMDomain: added parameters DefaultSpaceSettings_JupyterLabAppSettings_DefaultResourceSpec_TrainingPlanArn, DefaultSpaceSettings_JupyterServerAppSettings_DefaultResourceSpec_TrainingPlanArn, DefaultSpaceSettings_KernelGatewayAppSettings_DefaultResourceSpec_TrainingPlanArn and DomainSettings_RStudioServerProDomainSettings_DefaultResourceSpec_TrainingPlanArn.
    * Modified cmdlet New-SMModelPackage: added parameter ManagedStorageType.
    * Modified cmdlet New-SMModelPackageGroup: added parameter ManagedConfiguration_ManagedStorageType.
    * Modified cmdlet New-SMSpace: added parameters SpaceSettings_CodeEditorAppSettings_DefaultResourceSpec_TrainingPlanArn, SpaceSettings_JupyterLabAppSettings_DefaultResourceSpec_TrainingPlanArn, SpaceSettings_JupyterServerAppSettings_DefaultResourceSpec_TrainingPlanArn and SpaceSettings_KernelGatewayAppSettings_DefaultResourceSpec_TrainingPlanArn.
    * Modified cmdlet Update-SMDomain: added parameters DefaultSpaceSettings_JupyterLabAppSettings_DefaultResourceSpec_TrainingPlanArn, DefaultSpaceSettings_JupyterServerAppSettings_DefaultResourceSpec_TrainingPlanArn, DefaultSpaceSettings_KernelGatewayAppSettings_DefaultResourceSpec_TrainingPlanArn and DomainSettingsForUpdate_RStudioServerProDomainSettingsForUpdate_DefaultResourceSpec_TrainingPlanArn.
    * Modified cmdlet Update-SMSpace: added parameters SpaceSettings_CodeEditorAppSettings_DefaultResourceSpec_TrainingPlanArn, SpaceSettings_JupyterLabAppSettings_DefaultResourceSpec_TrainingPlanArn, SpaceSettings_JupyterServerAppSettings_DefaultResourceSpec_TrainingPlanArn and SpaceSettings_KernelGatewayAppSettings_DefaultResourceSpec_TrainingPlanArn.
  * Amazon Security Agent
    * Added cmdlet Get-SECAGCodeReviewBatch leveraging the BatchGetCodeReviews service API.
    * Added cmdlet Get-SECAGCodeReviewJobBatch leveraging the BatchGetCodeReviewJobs service API.
    * Added cmdlet Get-SECAGCodeReviewJobsForCodeReviewList leveraging the ListCodeReviewJobsForCodeReview service API.
    * Added cmdlet Get-SECAGCodeReviewJobTaskBatch leveraging the BatchGetCodeReviewJobTasks service API.
    * Added cmdlet Get-SECAGCodeReviewJobTaskList leveraging the ListCodeReviewJobTasks service API.
    * Added cmdlet Get-SECAGCodeReviewList leveraging the ListCodeReviews service API.
    * Added cmdlet New-SECAGCodeReview leveraging the CreateCodeReview service API.
    * Added cmdlet Remove-SECAGCodeReviewBatch leveraging the BatchDeleteCodeReviews service API.
    * Added cmdlet Start-SECAGCodeReviewJob leveraging the StartCodeReviewJob service API.
    * Added cmdlet Stop-SECAGCodeReviewJob leveraging the StopCodeReviewJob service API.
    * Added cmdlet Update-SECAGCodeReview leveraging the UpdateCodeReview service API.
    * Modified cmdlet Get-SECAGFindingList: added parameter CodeReviewJobId.
    * Modified cmdlet Start-SECAGCodeRemediation: added parameter CodeReviewJobId.

### 5.0.210 (2026-05-07 20:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.246.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCPaymentConnector leveraging the GetPaymentConnector service API.
    * Added cmdlet Get-BACCPaymentConnectorList leveraging the ListPaymentConnectors service API.
    * Added cmdlet Get-BACCPaymentCredentialProvider leveraging the GetPaymentCredentialProvider service API.
    * Added cmdlet Get-BACCPaymentCredentialProviderList leveraging the ListPaymentCredentialProviders service API.
    * Added cmdlet Get-BACCPaymentManager leveraging the GetPaymentManager service API.
    * Added cmdlet Get-BACCPaymentManagerList leveraging the ListPaymentManagers service API.
    * Added cmdlet New-BACCPaymentConnector leveraging the CreatePaymentConnector service API.
    * Added cmdlet New-BACCPaymentCredentialProvider leveraging the CreatePaymentCredentialProvider service API.
    * Added cmdlet New-BACCPaymentManager leveraging the CreatePaymentManager service API.
    * Added cmdlet Remove-BACCPaymentConnector leveraging the DeletePaymentConnector service API.
    * Added cmdlet Remove-BACCPaymentCredentialProvider leveraging the DeletePaymentCredentialProvider service API.
    * Added cmdlet Remove-BACCPaymentManager leveraging the DeletePaymentManager service API.
    * Added cmdlet Update-BACCPaymentConnector leveraging the UpdatePaymentConnector service API.
    * Added cmdlet Update-BACCPaymentCredentialProvider leveraging the UpdatePaymentCredentialProvider service API.
    * Added cmdlet Update-BACCPaymentManager leveraging the UpdatePaymentManager service API.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Get-BACPaymentInstrument leveraging the GetPaymentInstrument service API.
    * Added cmdlet Get-BACPaymentInstrumentBalance leveraging the GetPaymentInstrumentBalance service API.
    * Added cmdlet Get-BACPaymentInstrumentList leveraging the ListPaymentInstruments service API.
    * Added cmdlet Get-BACPaymentSession leveraging the GetPaymentSession service API.
    * Added cmdlet Get-BACPaymentSessionList leveraging the ListPaymentSessions service API.
    * Added cmdlet Get-BACResourcePaymentToken leveraging the GetResourcePaymentToken service API.
    * Added cmdlet Invoke-BACPayment leveraging the ProcessPayment service API.
    * Added cmdlet New-BACPaymentInstrument leveraging the CreatePaymentInstrument service API.
    * Added cmdlet New-BACPaymentSession leveraging the CreatePaymentSession service API.
    * Added cmdlet Remove-BACPaymentInstrument leveraging the DeletePaymentInstrument service API.
    * Added cmdlet Remove-BACPaymentSession leveraging the DeletePaymentSession service API.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Get-EC2InstanceType: added parameter IncludeUnsupportedInRegion.
  * Amazon Invoicing
    * Modified cmdlet Get-INVInvoiceSummaryList: added parameter Filter_ReceiverRole.
  * Amazon Route 53 Resolver
    * Modified cmdlet New-R53RResolverEndpoint: added parameters Dns64Enabled and Ipv6InternetAccessEnabled.
    * Modified cmdlet Update-R53RResolverEndpoint: added parameters Dns64Enabled and Ipv6InternetAccessEnabled.

### 5.0.209 (2026-05-06 20:48Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.245.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Glue
    * Modified cmdlet Get-GLUEDataQualityRulesetEvaluationRunList: added parameter Filter_RulesetName.
    * Modified cmdlet Start-GLUEDataQualityRulesetEvaluationRun: added parameter AdditionalRunOptions_CustomLogGroupPrefix.
  * Amazon Lex Model Building V2
    * Modified cmdlet New-LMBV2BotLocale: added parameters AudioFillerSettings_AudioType, AudioFillerSettings_Enabled, AudioFillerSettings_MinimumPlayDurationInMillisecond, AudioFillerSettings_ResponseDeliveryDelayInMillisecond and AudioFillerSettings_StartDelayInMillisecond.
    * Modified cmdlet Start-LMBV2Import: added parameters ResourceSpecification_BotLocaleImportSpecification_AudioFillerSettings_AudioType, ResourceSpecification_BotLocaleImportSpecification_AudioFillerSettings_Enabled, ResourceSpecification_BotLocaleImportSpecification_AudioFillerSettings_MinimumPlayDurationInMillisecond, ResourceSpecification_BotLocaleImportSpecification_AudioFillerSettings_ResponseDeliveryDelayInMillisecond and ResourceSpecification_BotLocaleImportSpecification_AudioFillerSettings_StartDelayInMillisecond.
    * Modified cmdlet Update-LMBV2BotLocale: added parameters AudioFillerSettings_AudioType, AudioFillerSettings_Enabled, AudioFillerSettings_MinimumPlayDurationInMillisecond, AudioFillerSettings_ResponseDeliveryDelayInMillisecond and AudioFillerSettings_StartDelayInMillisecond.
  * Amazon Security Hub
    * Added cmdlet Get-SHUBRecommendedPolicyV2 leveraging the GetRecommendedPolicyV2 service API.
    * Added cmdlet New-SHUBRecommendedPolicyV2 leveraging the GenerateRecommendedPolicyV2 service API.

### 5.0.208 (2026-05-05 20:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.244.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudFront
    * Modified cmdlet New-CFFunction: added parameter Tags_Item.
    * Modified cmdlet New-CFKeyValueStore: added parameter Tags_Item.
  * Amazon Elemental MediaTailor
    * Added cmdlet Get-EMTFunction leveraging the GetFunction service API.
    * Added cmdlet Get-EMTFunctionList leveraging the ListFunctions service API.
    * Added cmdlet Remove-EMTFunction leveraging the DeleteFunction service API.
    * Added cmdlet Write-EMTFunction leveraging the PutFunction service API.
    * Modified cmdlet Add-EMTLogsForPlaybackConfiguration: added parameter ManifestServiceInteractionLog_PublishOptInEventType.
    * Modified cmdlet Set-EMTPlaybackConfiguration: added parameter FunctionMapping.
  * Amazon Marketplace Agreement Service
    * Added cmdlet Approve-MASAgreementCancellationRequest leveraging the AcceptAgreementCancellationRequest service API.
    * Added cmdlet Approve-MASAgreementPaymentRequest leveraging the AcceptAgreementPaymentRequest service API.
    * Added cmdlet Approve-MASAgreementRequest leveraging the AcceptAgreementRequest service API.
    * Added cmdlet Deny-MASAgreementCancellationRequest leveraging the RejectAgreementCancellationRequest service API.
    * Added cmdlet Deny-MASAgreementPaymentRequest leveraging the RejectAgreementPaymentRequest service API.
    * Added cmdlet Get-MASAgreementChargeList leveraging the ListAgreementCharges service API.
    * Added cmdlet Get-MASAgreementEntitlement leveraging the GetAgreementEntitlements service API.
    * Added cmdlet New-MASAgreementRequest leveraging the CreateAgreementRequest service API.
    * Added cmdlet Stop-MASAgreement leveraging the CancelAgreement service API.
    * Added cmdlet Update-MASPurchaseOrder leveraging the UpdatePurchaseOrders service API.
  * Amazon Medical Imaging Service
    * Modified cmdlet Start-MISDICOMImportJob: added parameter ImportConfiguration_DicomJsonMetadataImportConfiguration_DicomMetadataMapping.
  * Amazon OpenSearch Service
    * Modified cmdlet New-OSDomain: added parameter VPCOptions_EgressEnabled.
    * Modified cmdlet New-OSVpcEndpoint: added parameter VpcOptions_EgressEnabled.
    * Modified cmdlet Update-OSDomainConfig: added parameter VPCOptions_EgressEnabled.
    * Modified cmdlet Update-OSVpcEndpoint: added parameter VpcOptions_EgressEnabled.
  * Amazon Simple Storage Service (S3)
    * [Breaking Change] Modified cmdlet Copy-S3Object: output changed from Amazon.S3.Model.S3Object, System.IO.FileInfo and System.IO.DirectoryInfo to Amazon.S3.Model.S3Object, System.IO.FileInfo, System.IO.DirectoryInfo, Amazon.S3.Transfer.TransferUtilityDownloadResponse and Amazon.S3.Transfer.TransferUtilityDownloadDirectoryResponse; added parameters ConcurrentServiceRequest, DownloadFilesConcurrently, FailurePolicy, MultipartDownloadType, PartSize and UseMultipartDownload.
    * [Breaking Change] Modified cmdlet Read-S3Object: output changed from System.IO.FileInfo and System.IO.DirectoryInfo to System.IO.FileInfo, System.IO.DirectoryInfo, Amazon.S3.Transfer.TransferUtilityDownloadResponse and Amazon.S3.Transfer.TransferUtilityDownloadDirectoryResponse; added parameters ConcurrentServiceRequest, DownloadFilesConcurrently, FailurePolicy, MultipartDownloadType, PartSize and UseMultipartDownload.

### 5.0.207 (2026-05-04 20:31Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.243.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGateway: added parameters ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond and ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming.
    * Modified cmdlet Update-BACCGateway: added parameters ProtocolConfiguration_Mcp_SessionConfiguration_SessionTimeoutInSecond and ProtocolConfiguration_Mcp_StreamingConfiguration_EnableResponseStreaming.
  * Amazon CloudWatch Logs
    * Modified cmdlet Write-CWLDeliverySource: added parameter DeliverySourceConfiguration.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Edit-EC2VpnConnectionOption: added parameter TunnelBandwidth.
  * Amazon VPC Lattice
    * Modified cmdlet New-VPCLResourceGateway: added parameter ResourceConfigDnsResolution.

### 5.0.206 (2026-05-01 20:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.242.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Modified cmdlet New-APSStack: added parameters AgentAccessConfig_S3BucketArn, AgentAccessConfig_ScreenImageFormat, AgentAccessConfig_ScreenResolution, AgentAccessConfig_ScreenshotsUploadEnabled and AgentAccessConfig_Setting.
    * Modified cmdlet Update-APSStack: added parameters AgentAccessConfig_S3BucketArn, AgentAccessConfig_ScreenImageFormat, AgentAccessConfig_ScreenResolution, AgentAccessConfig_ScreenshotsUploadEnabled and AgentAccessConfig_Setting.
  * Amazon CloudWatch
    * Modified cmdlet Write-CWDashboard: added parameter Tag.
  * Amazon CloudWatch Logs
    * Modified cmdlet Get-CWLLogGroupList: added parameter LogGroupTag.
  * Amazon EntityResolution
    * Modified cmdlet New-ERESMatchingWorkflow: added parameter ResolutionTechniques_RuleConditionProperties_MatchingConfig_EnableTransitiveMatching.
    * Modified cmdlet Update-ERESMatchingWorkflow: added parameter ResolutionTechniques_RuleConditionProperties_MatchingConfig_EnableTransitiveMatching.
  * Amazon IoT
    * Modified cmdlet New-IOTTopicRule: added parameter TopicRulePayload_ErrorAction_Http_BatchConfig_BatchAcrossTopic.
    * Modified cmdlet Set-IOTTopicRule: added parameter TopicRulePayload_ErrorAction_Http_BatchConfig_BatchAcrossTopic.
  * Amazon QuickSight
    * Modified cmdlet Get-QSIdentityContext: added parameter ContextRegion.
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_Scenario and Capabilities_Story.
    * Modified cmdlet New-QSDataSource: added parameters DataSourceParameters_SnowflakeParameters_OAuthParameters_IdentityProviderCACertificatesBundleS3Uri and DataSourceParameters_StarburstParameters_OAuthParameters_IdentityProviderCACertificatesBundleS3Uri.
    * Modified cmdlet New-QSTheme: added parameters Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontColor, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontDecoration, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontFamily, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Absolute, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Relative, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontStyle, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontWeight_Name and Configuration_Typography_ControlTitleFontConfiguration_TextAlignment.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_Scenario and Capabilities_Story.
    * Modified cmdlet Update-QSDataSource: added parameters DataSourceParameters_SnowflakeParameters_OAuthParameters_IdentityProviderCACertificatesBundleS3Uri and DataSourceParameters_StarburstParameters_OAuthParameters_IdentityProviderCACertificatesBundleS3Uri.
    * Modified cmdlet Update-QSTheme: added parameters Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontColor, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontDecoration, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontFamily, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Absolute, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Relative, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontStyle, Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontWeight_Name and Configuration_Typography_ControlTitleFontConfiguration_TextAlignment.

### 5.0.205 (2026-04-30 20:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.241.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCMemory: added parameter IndexedKey.
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientAuthenticationMethod, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_GrantType, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_TokenExchangeGrantTypeConfig_ActorTokenContent and Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_TokenExchangeGrantTypeConfig_ActorTokenScope.
    * Modified cmdlet Update-BACCMemory: added parameter AddIndexedKey.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_ClientAuthenticationMethod, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_GrantType, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_TokenExchangeGrantTypeConfig_ActorTokenContent and Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_OnBehalfOfTokenExchangeConfig_TokenExchangeGrantTypeConfig_ActorTokenScope.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Get-BACMemoryRecordList: added parameter MetadataFilter.
    * Modified cmdlet Get-BACResourceOauth2Token: added parameters Audience and Resource.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNTelemetryRule: added parameter Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring.
    * Modified cmdlet New-CWOADMNTelemetryRuleForOrganization: added parameter Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring.
    * Modified cmdlet Update-CWOADMNTelemetryRule: added parameter Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring.
    * Modified cmdlet Update-CWOADMNTelemetryRuleForOrganization: added parameter Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring.
  * Amazon DataZone
    * Added cmdlet Get-DZNotebookRun leveraging the GetNotebookRun service API.
    * Added cmdlet Get-DZNotebookRunList leveraging the ListNotebookRuns service API.
    * Added cmdlet Start-DZNotebookRun leveraging the StartNotebookRun service API.
    * Added cmdlet Stop-DZNotebookRun leveraging the StopNotebookRun service API.
  * Amazon Managed Streaming for Apache Kafka (MSK)
    * Modified cmdlet Update-MSKConnectivity: added parameter ZookeeperAccess_Enabled.
  * Amazon Payment Cryptography Control Plane
    * Added cmdlet Add-PAYCCMpaTeam leveraging the AssociateMpaTeam service API.
    * Added cmdlet Get-PAYCCMpaTeamAssociation leveraging the GetMpaTeamAssociation service API.
    * Added cmdlet Get-PAYCCResourcePolicy leveraging the GetResourcePolicy service API.
    * Added cmdlet Remove-PAYCCMpaTeam leveraging the DisassociateMpaTeam service API.
    * Added cmdlet Remove-PAYCCResourcePolicy leveraging the DeleteResourcePolicy service API.
    * Added cmdlet Write-PAYCCResourcePolicy leveraging the PutResourcePolicy service API.
    * Modified cmdlet Import-PAYCCKey: added parameter RequesterComment.
  * Amazon Route 53 Global Resolver
    * Modified cmdlet Update-R53GRGlobalResolver: added parameter Regions.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMInferenceComponent: added parameters Specification and Specification_InstanceType.
    * Modified cmdlet Update-SMInferenceComponent: added parameters Specification and Specification_InstanceType.

### 5.0.204 (2026-04-29 19:46Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.240.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCConfigurationBundle leveraging the GetConfigurationBundle service API.
    * Added cmdlet Get-BACCConfigurationBundleList leveraging the ListConfigurationBundles service API.
    * Added cmdlet Get-BACCConfigurationBundleVersion leveraging the GetConfigurationBundleVersion service API.
    * Added cmdlet Get-BACCConfigurationBundleVersionList leveraging the ListConfigurationBundleVersions service API.
    * Added cmdlet Get-BACCGatewayRule leveraging the GetGatewayRule service API.
    * Added cmdlet Get-BACCGatewayRuleList leveraging the ListGatewayRules service API.
    * Added cmdlet New-BACCConfigurationBundle leveraging the CreateConfigurationBundle service API.
    * Added cmdlet New-BACCGatewayRule leveraging the CreateGatewayRule service API.
    * Added cmdlet Remove-BACCConfigurationBundle leveraging the DeleteConfigurationBundle service API.
    * Added cmdlet Remove-BACCGatewayRule leveraging the DeleteGatewayRule service API.
    * Added cmdlet Update-BACCConfigurationBundle leveraging the UpdateConfigurationBundle service API.
    * Added cmdlet Update-BACCGatewayRule leveraging the UpdateGatewayRule service API.
    * Modified cmdlet Get-BACCEvaluator: added parameter IncludedData.
    * Modified cmdlet New-BACCEvaluator: added parameter KmsKeyArn.
    * Modified cmdlet New-BACCGatewayTarget: added parameters TargetConfiguration_Http_AgentcoreRuntime_Arn and TargetConfiguration_Http_AgentcoreRuntime_Qualifier.
    * Modified cmdlet Update-BACCEvaluator: added parameter KmsKeyArn.
    * Modified cmdlet Update-BACCGatewayTarget: added parameters TargetConfiguration_Http_AgentcoreRuntime_Arn and TargetConfiguration_Http_AgentcoreRuntime_Qualifier.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Get-BACABTest leveraging the GetABTest service API.
    * Added cmdlet Get-BACABTestList leveraging the ListABTests service API.
    * Added cmdlet Get-BACBatchEvaluation leveraging the GetBatchEvaluation service API.
    * Added cmdlet Get-BACBatchEvaluationList leveraging the ListBatchEvaluations service API.
    * Added cmdlet Get-BACRecommendation leveraging the GetRecommendation service API.
    * Added cmdlet Get-BACRecommendationList leveraging the ListRecommendations service API.
    * Added cmdlet New-BACABTest leveraging the CreateABTest service API.
    * Added cmdlet Remove-BACABTest leveraging the DeleteABTest service API.
    * Added cmdlet Remove-BACBatchEvaluation leveraging the DeleteBatchEvaluation service API.
    * Added cmdlet Remove-BACRecommendation leveraging the DeleteRecommendation service API.
    * Added cmdlet Start-BACBatchEvaluation leveraging the StartBatchEvaluation service API.
    * Added cmdlet Start-BACRecommendation leveraging the StartRecommendation service API.
    * Added cmdlet Stop-BACBatchEvaluation leveraging the StopBatchEvaluation service API.
    * Added cmdlet Update-BACABTest leveraging the UpdateABTest service API.
  * Amazon CloudFront
    * Modified cmdlet New-CFDistribution: added parameter DistributionConfig_CacheTagConfig_HeaderName.
    * Modified cmdlet New-CFDistributionWithTag: added parameter DistributionConfigWithTags_DistributionConfig_CacheTagConfig_HeaderName.
    * Modified cmdlet Update-CFDistribution: added parameter DistributionConfig_CacheTagConfig_HeaderName.
  * Amazon Elemental MediaPackage v2
    * Modified cmdlet New-MPV2OriginEndpoint: added parameters Segment_Scte_CustomAdType and UriSeparator.
    * Modified cmdlet Update-MPV2OriginEndpoint: added parameters Segment_Scte_CustomAdType and UriSeparator.
  * Amazon GameLift Service
    * Added cmdlet Get-GMLContainerGroupPortMappingDetail leveraging the DescribeContainerGroupPortMappings service API.

### 5.0.203 (2026-04-27 21:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.239.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Application Signals
    * Modified cmdlet New-CWASServiceLevelObjective: added parameters AutoInvestigationEnabled, RequestBasedSliConfig_RequestBasedSliMetricConfig_CompositeSliConfig_Component, RequestBasedSliConfig_RequestBasedSliMetricConfig_CompositeSliConfig_SelectionConfig_Pattern, RequestBasedSliConfig_RequestBasedSliMetricConfig_CompositeSliConfig_SelectionConfig_Type, SliConfig_SliMetricConfig_CompositeSliConfig_Component, SliConfig_SliMetricConfig_CompositeSliConfig_SelectionConfig_Pattern and SliConfig_SliMetricConfig_CompositeSliConfig_SelectionConfig_Type.
    * Modified cmdlet Update-CWASServiceLevelObjective: added parameters AutoInvestigationEnabled, RequestBasedSliConfig_RequestBasedSliMetricConfig_CompositeSliConfig_Component, RequestBasedSliConfig_RequestBasedSliMetricConfig_CompositeSliConfig_SelectionConfig_Pattern, RequestBasedSliConfig_RequestBasedSliMetricConfig_CompositeSliConfig_SelectionConfig_Type, SliConfig_SliMetricConfig_CompositeSliConfig_Component, SliConfig_SliMetricConfig_CompositeSliConfig_SelectionConfig_Pattern and SliConfig_SliMetricConfig_CompositeSliConfig_SelectionConfig_Type.
  * Amazon Glue
    * Modified cmdlet Get-GLUEPartition: added parameters AuditContext_AdditionalAuditContext, AuditContext_AllColumnsRequested and AuditContext_RequestedColumn.
    * Modified cmdlet Get-GLUEPartitionList: added parameters AuditContext_AdditionalAuditContext, AuditContext_AllColumnsRequested and AuditContext_RequestedColumn.
    * Modified cmdlet Get-GLUETableVersion: added parameters AuditContext_AdditionalAuditContext, AuditContext_AllColumnsRequested and AuditContext_RequestedColumn.
    * Modified cmdlet Get-GLUETableVersionList: added parameters AuditContext_AdditionalAuditContext, AuditContext_AllColumnsRequested and AuditContext_RequestedColumn.
  * Amazon Interactive Video Service
    * Modified cmdlet New-IVSAdConfiguration: added parameter Tag.
  * Amazon Key Management Service
    * Added cmdlet Get-KMSKeyLastUsage leveraging the GetKeyLastUsage service API.
  * Amazon Omics
    * Modified cmdlet Start-OMICSRunBatch: added parameters DefaultRunSetting_ConfigurationName and DefaultRunSetting_NetworkingMode.
  * Amazon OpenSearch Service
    * Modified cmdlet New-OSDomain: added parameter AdvancedSecurityOptions_JWTOptions_JwksUrl.
    * Modified cmdlet Update-OSDomainConfig: added parameter AdvancedSecurityOptions_JWTOptions_JwksUrl.

### 5.0.202 (2026-04-24 20:10Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.238.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCAgentRuntime: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride.
    * Modified cmdlet New-BACCGateway: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride.
    * [Breaking Change] Modified cmdlet New-BACCGatewayTarget: removed parameters PrivateEndpoint_ManagedLatticeResource_EndpointIpAddressType, PrivateEndpoint_ManagedLatticeResource_RoutingDomain, PrivateEndpoint_ManagedLatticeResource_SecurityGroupId, PrivateEndpoint_ManagedLatticeResource_SubnetId, PrivateEndpoint_ManagedLatticeResource_Tag and PrivateEndpoint_ManagedLatticeResource_VpcIdentifier; added parameters PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, PrivateEndpoint_ManagedVpcResource_RoutingDomain, PrivateEndpoint_ManagedVpcResource_SecurityGroupId, PrivateEndpoint_ManagedVpcResource_SubnetId, PrivateEndpoint_ManagedVpcResource_Tag and PrivateEndpoint_ManagedVpcResource_VpcIdentifier.
    * Modified cmdlet New-BACCHarness: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride.
    * Modified cmdlet New-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_RoutingDomain, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_SubnetId, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_Tag, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpointOverride.
    * Modified cmdlet New-BACCRegistry: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride.
    * Modified cmdlet Update-BACCAgentRuntime: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride.
    * Modified cmdlet Update-BACCGateway: added parameters AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_CustomJWTAuthorizer_PrivateEndpointOverride.
    * [Breaking Change] Modified cmdlet Update-BACCGatewayTarget: removed parameters PrivateEndpoint_ManagedLatticeResource_EndpointIpAddressType, PrivateEndpoint_ManagedLatticeResource_RoutingDomain, PrivateEndpoint_ManagedLatticeResource_SecurityGroupId, PrivateEndpoint_ManagedLatticeResource_SubnetId, PrivateEndpoint_ManagedLatticeResource_Tag and PrivateEndpoint_ManagedLatticeResource_VpcIdentifier; added parameters PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, PrivateEndpoint_ManagedVpcResource_RoutingDomain, PrivateEndpoint_ManagedVpcResource_SecurityGroupId, PrivateEndpoint_ManagedVpcResource_SubnetId, PrivateEndpoint_ManagedVpcResource_Tag and PrivateEndpoint_ManagedVpcResource_VpcIdentifier.
    * Modified cmdlet Update-BACCHarness: added parameters AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpointOverride.
    * Modified cmdlet Update-BACCOauth2CredentialProvider: added parameters Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_RoutingDomain, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_SubnetId, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_Tag, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and Oauth2ProviderConfigInput_CustomOauth2ProviderConfig_PrivateEndpointOverride.
    * Modified cmdlet Update-BACCRegistry: added parameters AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_EndpointIpAddressType, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_RoutingDomain, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SecurityGroupId, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_SubnetId, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_Tag, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_ManagedVpcResource_VpcIdentifier, AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier and AuthorizerConfiguration_OptionalValue_CustomJWTAuthorizer_PrivateEndpointOverride.
  * Amazon CloudWatch Logs
    * Modified cmdlet Get-CWLQueryResult: added parameters MaxItem, NextToken and NoAutoIteration.
  * Amazon Connect Service
    * Added cmdlet Get-CONNAttachedFilesConfigurationDetail leveraging the DescribeAttachedFilesConfiguration service API.
    * Added cmdlet Get-CONNAttachedFilesConfigurationList leveraging the ListAttachedFilesConfigurations service API.
    * Added cmdlet Update-CONNAttachedFilesConfiguration leveraging the UpdateAttachedFilesConfiguration service API.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRWebApp: added parameter EndpointDetails_Vpc_IpAddressType.
    * Modified cmdlet Update-TFRWebApp: added parameter EndpointDetails_Vpc_IpAddressType.

### 5.0.201 (2026-04-23 20:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.237.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameter Props_LakehouseProperties_GlueLineageSyncEnabled.
    * Modified cmdlet Update-DZConnection: added parameter Props_LakehouseProperties_GlueLineageSyncEnabled.
  * Amazon OpenSearch Service
    * Modified cmdlet Approve-OSVpcEndpointAccess: added parameter ServiceOptions_SupportedRegion.
    * Modified cmdlet New-OSDomain: added parameter IdentityCenterOptions_IdentityCenterInstanceRegion.
    * Modified cmdlet Revoke-OSVpcEndpointAccess: added parameter ServiceOptions_SupportedRegion.
    * Modified cmdlet Update-OSDomainConfig: added parameter IdentityCenterOptions_IdentityCenterInstanceRegion.

### 5.0.200 (2026-04-22 20:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.236.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCHarness leveraging the GetHarness service API.
    * Added cmdlet Get-BACCHarnessList leveraging the ListHarnesses service API.
    * Added cmdlet New-BACCHarness leveraging the CreateHarness service API.
    * Added cmdlet Remove-BACCHarness leveraging the DeleteHarness service API.
    * Added cmdlet Update-BACCHarness leveraging the UpdateHarness service API.
    * Modified cmdlet New-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_McpServer_ResourcePriority.
    * Modified cmdlet Update-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_McpServer_ResourcePriority.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Invoke-BACHarness leveraging the InvokeHarness service API.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameter ManagedInstancesProvider_AutoRepairConfiguration_ActionsStatus.
    * Modified cmdlet Update-ECSCapacityProvider: added parameter ManagedInstancesProvider_AutoRepairConfiguration_ActionsStatus.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Edit-EC2ManagedResourceVisibility leveraging the ModifyManagedResourceVisibility service API.
    * Added cmdlet Get-EC2ManagedResourceVisibility leveraging the GetManagedResourceVisibility service API.
    * Modified cmdlet Get-EC2Instance: added parameter IncludeManagedResource.
    * Modified cmdlet Get-EC2InstanceStatus: added parameter IncludeManagedResource.
    * Modified cmdlet Get-EC2NetworkInterface: added parameter IncludeManagedResource.
    * Modified cmdlet Get-EC2Template: added parameter IncludeManagedResource.
    * Modified cmdlet Get-EC2TemplateVersion: added parameter IncludeManagedResource.
    * Modified cmdlet Get-EC2Volume: added parameter IncludeManagedResource.
    * Modified cmdlet Get-EC2VolumeStatus: added parameter IncludeManagedResource.
  * Amazon EMR Serverless
    * Added cmdlet Get-EMRServerlessResourceDashboard leveraging the GetResourceDashboard service API.
    * Added cmdlet Get-EMRServerlessSession leveraging the GetSession service API.
    * Added cmdlet Get-EMRServerlessSessionEndpoint leveraging the GetSessionEndpoint service API.
    * Added cmdlet Get-EMRServerlessSessionList leveraging the ListSessions service API.
    * Added cmdlet Start-EMRServerlessSession leveraging the StartSession service API.
    * Added cmdlet Stop-EMRServerlessSession leveraging the TerminateSession service API.
    * Modified cmdlet New-EMRServerlessApplication: added parameter InteractiveConfiguration_SessionEnabled.
    * Modified cmdlet Update-EMRServerlessApplication: added parameter InteractiveConfiguration_SessionEnabled.
  * Amazon Interactive Video Service
    * Added cmdlet Add-IVSAdBreak leveraging the InsertAdBreak service API.
    * Added cmdlet Get-IVSAdConfiguration leveraging the GetAdConfiguration service API.
    * Added cmdlet Get-IVSAdConfigurationList leveraging the ListAdConfigurations service API.
    * Added cmdlet New-IVSAdConfiguration leveraging the CreateAdConfiguration service API.
    * Added cmdlet Remove-IVSAdConfiguration leveraging the DeleteAdConfiguration service API.
    * Modified cmdlet Get-IVSChannelList: added parameter FilterByAdConfigurationArn.
    * Modified cmdlet New-IVSChannel: added parameter AdConfigurationArn.
    * Modified cmdlet Update-IVSChannel: added parameter AdConfigurationArn.
  * Amazon IoT Wireless
    * Modified cmdlet Get-IOTWPositionEstimate: added parameter AdvancedConfiguration_WiFiCellular_ConfidencePercent.
  * Amazon OpenSearch Service
    * Added cmdlet Undo-OSServiceSoftwareUpdate leveraging the RollbackServiceSoftwareUpdate service API.
    * Modified cmdlet New-OSDomain: added parameter SoftwareUpdateOptions_UseLatestServiceSoftwareForBlueGreen.
    * Modified cmdlet Update-OSDomainConfig: added parameter SoftwareUpdateOptions_UseLatestServiceSoftwareForBlueGreen.
  * Amazon Simple Storage Service (S3)
    * Modified cmdlet Write-S3GetObjectResponse: added parameters ChecksumMD5, ChecksumSHA512, ChecksumXXHASH128, ChecksumXXHASH3 and ChecksumXXHASH64.

### 5.0.199 (2026-04-21 21:48Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.235.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMAIBenchmarkJobDetail leveraging the DescribeAIBenchmarkJob service API.
    * Added cmdlet Get-SMAIBenchmarkJobList leveraging the ListAIBenchmarkJobs service API.
    * Added cmdlet Get-SMAIRecommendationJobDetail leveraging the DescribeAIRecommendationJob service API.
    * Added cmdlet Get-SMAIRecommendationJobList leveraging the ListAIRecommendationJobs service API.
    * Added cmdlet Get-SMAIWorkloadConfigDetail leveraging the DescribeAIWorkloadConfig service API.
    * Added cmdlet Get-SMAIWorkloadConfigList leveraging the ListAIWorkloadConfigs service API.
    * Added cmdlet New-SMAIBenchmarkJob leveraging the CreateAIBenchmarkJob service API.
    * Added cmdlet New-SMAIRecommendationJob leveraging the CreateAIRecommendationJob service API.
    * Added cmdlet New-SMAIWorkloadConfig leveraging the CreateAIWorkloadConfig service API.
    * Added cmdlet Remove-SMAIBenchmarkJob leveraging the DeleteAIBenchmarkJob service API.
    * Added cmdlet Remove-SMAIRecommendationJob leveraging the DeleteAIRecommendationJob service API.
    * Added cmdlet Remove-SMAIWorkloadConfig leveraging the DeleteAIWorkloadConfig service API.
    * Added cmdlet Stop-SMAIBenchmarkJob leveraging the StopAIBenchmarkJob service API.
    * Added cmdlet Stop-SMAIRecommendationJob leveraging the StopAIRecommendationJob service API.

### 5.0.198 (2026-04-20 19:54Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.234.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_McpServer_ListingMode.
    * Modified cmdlet Update-BACCGatewayTarget: added parameter TargetConfiguration_Mcp_McpServer_ListingMode.
  * Amazon CloudWatch Application Signals
    * Modified cmdlet New-CWASServiceLevelObjective: added parameter CreateRecommendedSlo.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNTelemetryRule: added parameter Rule_AllowFieldUpdate.
    * Modified cmdlet New-CWOADMNTelemetryRuleForOrganization: added parameter Rule_AllowFieldUpdate.
    * Modified cmdlet Update-CWOADMNTelemetryRule: added parameter Rule_AllowFieldUpdate.
    * Modified cmdlet Update-CWOADMNTelemetryRuleForOrganization: added parameter Rule_AllowFieldUpdate.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Approve-EC2TransitGatewayClientVpnAttachment leveraging the AcceptTransitGatewayClientVpnAttachment service API.
    * Added cmdlet Deny-EC2TransitGatewayClientVpnAttachment leveraging the RejectTransitGatewayClientVpnAttachment service API.
    * Added cmdlet Remove-EC2TransitGatewayClientVpnAttachment leveraging the DeleteTransitGatewayClientVpnAttachment service API.
    * Modified cmdlet Edit-EC2ClientVpnEndpoint: added parameters TransitGatewayConfiguration_AvailabilityZone, TransitGatewayConfiguration_AvailabilityZoneId and TransitGatewayConfiguration_TransitGatewayId.
    * Modified cmdlet New-EC2ClientVpnEndpoint: added parameters TransitGatewayConfiguration_AvailabilityZone, TransitGatewayConfiguration_AvailabilityZoneId and TransitGatewayConfiguration_TransitGatewayId.
    * Modified cmdlet Register-EC2ClientVpnTargetNetwork: added parameters AvailabilityZone and AvailabilityZoneId.
  * Amazon Elastic VMware Service
    * Added cmdlet Get-EVSEnvironmentConnectorList leveraging the ListEnvironmentConnectors service API.
    * Added cmdlet Get-EVSVmEntitlementList leveraging the ListVmEntitlements service API.
    * Added cmdlet New-EVSEntitlement leveraging the CreateEntitlement service API.
    * Added cmdlet New-EVSEnvironmentConnector leveraging the CreateEnvironmentConnector service API.
    * Added cmdlet Remove-EVSEntitlement leveraging the DeleteEntitlement service API.
    * Added cmdlet Remove-EVSEnvironmentConnector leveraging the DeleteEnvironmentConnector service API.
    * Added cmdlet Update-EVSEnvironmentConnector leveraging the UpdateEnvironmentConnector service API.
  * Amazon Location Service
    * Added cmdlet Get-LOCJob leveraging the GetJob service API.
    * Added cmdlet Get-LOCJobList leveraging the ListJobs service API.
    * Added cmdlet Start-LOCJob leveraging the StartJob service API.
    * Added cmdlet Stop-LOCJob leveraging the CancelJob service API.
  * Amazon Managed Streaming for Apache Kafka (MSK)
    * Modified cmdlet New-MSKReplicator: added parameters LogDelivery_ReplicatorLogDelivery_CloudWatchLogs_Enabled, LogDelivery_ReplicatorLogDelivery_CloudWatchLogs_LogGroup, LogDelivery_ReplicatorLogDelivery_Firehose_DeliveryStream, LogDelivery_ReplicatorLogDelivery_Firehose_Enabled, LogDelivery_ReplicatorLogDelivery_S3_Bucket, LogDelivery_ReplicatorLogDelivery_S3_Enabled and LogDelivery_ReplicatorLogDelivery_S3_Prefix.
    * Modified cmdlet Update-MSKReplicationInfo: added parameters LogDelivery_ReplicatorLogDelivery_CloudWatchLogs_Enabled, LogDelivery_ReplicatorLogDelivery_CloudWatchLogs_LogGroup, LogDelivery_ReplicatorLogDelivery_Firehose_DeliveryStream, LogDelivery_ReplicatorLogDelivery_Firehose_Enabled, LogDelivery_ReplicatorLogDelivery_S3_Bucket, LogDelivery_ReplicatorLogDelivery_S3_Enabled, LogDelivery_ReplicatorLogDelivery_S3_Prefix, SourceKafkaClusterId and TargetKafkaClusterId.

### 5.0.197 (2026-04-17 19:54Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.233.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AmazonConnectCampaignServiceV2
    * Added cmdlet Remove-CCS2CampaignEntryLimit leveraging the DeleteCampaignEntryLimits service API.
    * Added cmdlet Update-CCS2CampaignEntryLimit leveraging the UpdateCampaignEntryLimits service API.
    * Modified cmdlet New-CCS2Campaign: added parameters EntryLimitsConfig_MaxEntryCount and EntryLimitsConfig_MinEntryInterval.
  * Amazon Clean Rooms Service
    * Modified cmdlet Start-CRSProtectedJob: added parameter ComputeConfiguration_Worker_Properties_Spark.
  * Amazon Connect Service
    * [Breaking Change] Modified cmdlet Get-CONNTestCaseExecutionList: the type of parameter EndTime changed from System.DateTime to System.Int64; the type of parameter StartTime changed from System.DateTime to System.Int64.
  * Amazon EC2 Image Builder
    * Modified cmdlet Import-EC2IBDiskImage: added parameters RegisterImageOptions_SecureBootEnabled, RegisterImageOptions_UefiData and WindowsConfiguration_ImageIndex.
  * Amazon Ground Station
    * Added cmdlet Get-GSAntennaList leveraging the ListAntennas service API.
    * Added cmdlet Get-GSContactVersionDetail leveraging the DescribeContactVersion service API.
    * Added cmdlet Get-GSContactVersionList leveraging the ListContactVersions service API.
    * Added cmdlet Get-GSGroundStationReservationList leveraging the ListGroundStationReservations service API.
    * Added cmdlet Update-GSContact leveraging the UpdateContact service API.
    * Modified cmdlet Add-GSReservedContact: added parameters TrackingOverrides_ProgramTrackSettings_Oem_EphemerisId and TrackingOverrides_ProgramTrackSettings_Tle_EphemerisId.
  * Amazon QuickSight
    * Modified cmdlet Initialize-QSEmbedUrlForRegisteredUserWithIdentity: added parameters ExperienceConfiguration_Dashboard_FeatureConfigurations_DashboardCustomizationSummary_Enabled and ExperienceConfiguration_QuickSightConsole_FeatureConfigurations_DashboardCustomizationSummary_Enabled.
    * Modified cmdlet New-QSCustomPermission: added parameter Capabilities_GenerateAnalyses.
    * Modified cmdlet New-QSDataSource: added parameters DataSourceParameters_AthenaParameters_ConsumerAccountRoleArn and DataSourceParameters_S3TablesParameters_TableBucketArn.
    * Modified cmdlet New-QSEmbedUrlForRegisteredUser: added parameters ExperienceConfiguration_Dashboard_FeatureConfigurations_DashboardCustomizationSummary_Enabled and ExperienceConfiguration_QuickSightConsole_FeatureConfigurations_DashboardCustomizationSummary_Enabled.
    * Modified cmdlet Update-QSCustomPermission: added parameter Capabilities_GenerateAnalyses.
    * Modified cmdlet Update-QSDataSource: added parameters DataSourceParameters_AthenaParameters_ConsumerAccountRoleArn and DataSourceParameters_S3TablesParameters_TableBucketArn.

### 5.0.196 (2026-04-16 20:00Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.232.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Modified cmdlet Update-APSStack: added parameters ContentRedirection_HostToClient_AllowedUrl, ContentRedirection_HostToClient_DeniedUrl and ContentRedirection_HostToClient_Enabled.
  * Amazon Auto Scaling
    * Modified cmdlet New-ASAutoScalingGroup: added parameter AvailabilityZoneId.
    * Modified cmdlet Update-ASAutoScalingGroup: added parameter AvailabilityZoneId.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Get-BACMemoryRecordList: added parameter NamespacePath.
    * Modified cmdlet Invoke-BACMemoryRecord: added parameter NamespacePath.
  * Amazon Cognito Identity Provider
    * Modified cmdlet Set-CGIPUserMFAPreference: added parameter WebAuthnMfaSettings_Enabled.
    * Modified cmdlet Set-CGIPUserMFAPreferenceAdmin: added parameter WebAuthnMfaSettings_Enabled.
    * Modified cmdlet Set-CGIPUserPoolMfaConfig: added parameter WebAuthnConfiguration_FactorConfiguration.
  * Amazon Connect Customer Profiles
    * Added cmdlet Get-CPFRecommenderSchema leveraging the GetRecommenderSchema service API.
    * Added cmdlet Get-CPFRecommenderSchemaList leveraging the ListRecommenderSchemas service API.
    * Added cmdlet New-CPFRecommenderSchema leveraging the CreateRecommenderSchema service API.
    * Added cmdlet Remove-CPFRecommenderSchema leveraging the DeleteRecommenderSchema service API.
    * Modified cmdlet New-CPFRecommender: added parameters RecommenderConfig_IncludedColumn and RecommenderSchemaName.
    * Modified cmdlet New-CPFRecommenderFilter: added parameter RecommenderSchemaName.
    * Modified cmdlet Update-CPFRecommender: added parameter RecommenderConfig_IncludedColumn.
  * Amazon DataZone
    * Modified cmdlet Get-DZProjectList: added parameter ProjectCategory.
    * Modified cmdlet Get-DZUserProfile: added parameter SessionName.
    * Modified cmdlet New-DZGroupProfile: added parameter RolePrincipalArn.
    * Modified cmdlet New-DZProject: added parameters MembershipAssignment, ProjectCategory and ProjectExecutionRole.
    * Modified cmdlet New-DZUserProfile: added parameter SessionName.
    * Modified cmdlet Update-DZUserProfile: added parameter SessionName.
  * DOPS
    * [Breaking Change] Removed cmdlet Enable-DOPSVendedLogDeliveryForResource.
  * Amazon Elemental MediaConvert
    * Modified cmdlet New-EMCQueue: added parameter MaximumConcurrentFeed.
    * Modified cmdlet Update-EMCQueue: added parameter MaximumConcurrentFeed.
  * Amazon Relational Database Service
    * Added cmdlet Get-RDSServerlessV2PlatformVersion leveraging the DescribeServerlessV2PlatformVersions service API.

### 5.0.195 (2026-04-13 19:53Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.231.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Added cmdlet Get-ADCMonitorSetting leveraging the GetMonitorSettings service API.
    * Added cmdlet Update-ADCMonitorSetting leveraging the UpdateMonitorSettings service API.
  * Amazon Connect Customer Profiles
    * Modified cmdlet New-CPFSegmentDefinition: added parameter SegmentSort_Attribute.
  * Amazon Interconnect. Added cmdlets to support the service. Cmdlets for the service have the noun prefix INTC and can be listed using the command 'Get-AWSCmdletName -Service INTC'.
  * Amazon Macie 2
    * Modified cmdlet Write-MAC2ClassificationExportConfiguration: added parameter Configuration_S3Destination_ExpectedBucketOwner.
  * Amazon Security Hub
    * Modified cmdlet Get-SHUBFindingStatisticsV2: added parameter Scopes_AwsOrganization.
    * Modified cmdlet Get-SHUBFindingsV2: added parameter Scopes_AwsOrganization.
    * Modified cmdlet Get-SHUBResourcesStatisticsV2: added parameter Scopes_AwsOrganization.
    * Modified cmdlet Get-SHUBResourcesV2: added parameter Scopes_AwsOrganization.

### 5.0.194 (2026-04-10 20:26Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.230.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNTelemetryRule: added parameters Rule_AllRegion and Rule_Region.
    * Modified cmdlet New-CWOADMNTelemetryRuleForOrganization: added parameters Rule_AllRegion and Rule_Region.
    * Modified cmdlet Start-CWOADMNTelemetryEvaluation: added parameters AllRegion and Regions.
    * Modified cmdlet Start-CWOADMNTelemetryEvaluationForOrganization: added parameters AllRegion and Regions.
    * Modified cmdlet Update-CWOADMNTelemetryRule: added parameters Rule_AllRegion and Rule_Region.
    * Modified cmdlet Update-CWOADMNTelemetryRuleForOrganization: added parameters Rule_AllRegion and Rule_Region.
  * Amazon DevOps Agent Service
    * Modified cmdlet Add-DOPSService: added parameters Configuration_Mcpserver_Tool, Configuration_Mcpserverdatadog and Configuration_Mcpserversplunk.
    * Modified cmdlet Update-DOPSAssociation: added parameters Configuration_Mcpserver_Tool, Configuration_Mcpserverdatadog and Configuration_Mcpserversplunk.
  * Amazon EC2 Image Builder
    * Modified cmdlet New-EC2IBImagePipeline: added parameter ImageTag.
    * Modified cmdlet Update-EC2IBImagePipeline: added parameter ImageTag.
  * Amazon RTBFabric
    * Modified cmdlet New-RTBResponderGateway: added parameters ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_HealthyThresholdCount, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_IntervalSecond, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_Path, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_Port, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_Protocol, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_StatusCodeMatcher, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_TimeoutMs and ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_UnhealthyThresholdCount.
    * Modified cmdlet Update-RTBResponderGateway: added parameters ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_HealthyThresholdCount, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_IntervalSecond, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_Path, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_Port, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_Protocol, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_StatusCodeMatcher, ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_TimeoutMs and ManagedEndpointConfiguration_AutoScalingGroups_HealthCheckConfig_UnhealthyThresholdCount.
  * Amazon SageMaker Service
    * Added cmdlet Start-SMClusterHealthCheck leveraging the StartClusterHealthCheck service API.

### 5.0.193 (2026-04-09 20:11Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.229.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCRegistry leveraging the GetRegistry service API.
    * Added cmdlet Get-BACCRegistryList leveraging the ListRegistries service API.
    * Added cmdlet Get-BACCRegistryRecord leveraging the GetRegistryRecord service API.
    * Added cmdlet Get-BACCRegistryRecordList leveraging the ListRegistryRecords service API.
    * Added cmdlet New-BACCRegistry leveraging the CreateRegistry service API.
    * Added cmdlet New-BACCRegistryRecord leveraging the CreateRegistryRecord service API.
    * Added cmdlet Remove-BACCRegistry leveraging the DeleteRegistry service API.
    * Added cmdlet Remove-BACCRegistryRecord leveraging the DeleteRegistryRecord service API.
    * Added cmdlet Submit-BACCRegistryRecordForApproval leveraging the SubmitRegistryRecordForApproval service API.
    * Added cmdlet Update-BACCRegistry leveraging the UpdateRegistry service API.
    * Added cmdlet Update-BACCRegistryRecord leveraging the UpdateRegistryRecord service API.
    * Added cmdlet Update-BACCRegistryRecordStatus leveraging the UpdateRegistryRecordStatus service API.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Search-BACRegistryRecord leveraging the SearchRegistryRecords service API.
  * Amazon Billing and Cost Management Dashboards
    * Added cmdlet Get-BCMDScheduledReport leveraging the GetScheduledReport service API.
    * Added cmdlet Get-BCMDScheduledReportList leveraging the ListScheduledReports service API.
    * Added cmdlet Invoke-BCMDScheduledReport leveraging the ExecuteScheduledReport service API.
    * Added cmdlet New-BCMDScheduledReport leveraging the CreateScheduledReport service API.
    * Added cmdlet Remove-BCMDScheduledReport leveraging the DeleteScheduledReport service API.
    * Added cmdlet Update-BCMDScheduledReport leveraging the UpdateScheduledReport service API.
  * Amazon Elemental MediaConnect
    * Modified cmdlet New-EMCNRouterInput: added parameters Configuration_MediaLiveChannel_MediaLiveChannelArn, Configuration_MediaLiveChannel_MediaLiveChannelOutputName, Configuration_MediaLiveChannel_MediaLivePipelineId, Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyConfiguration_Automatic, Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyConfiguration_SecretsManager_RoleArn, Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyConfiguration_SecretsManager_SecretArn and Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyType.
    * Modified cmdlet Update-EMCNRouterInput: added parameters Configuration_MediaLiveChannel_MediaLiveChannelArn, Configuration_MediaLiveChannel_MediaLiveChannelOutputName, Configuration_MediaLiveChannel_MediaLivePipelineId, Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyConfiguration_Automatic, Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyConfiguration_SecretsManager_RoleArn, Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyConfiguration_SecretsManager_SecretArn and Configuration_MediaLiveChannel_SourceTransitDecryption_EncryptionKeyType.
  * Amazon Redshift Data API Service
    * Modified cmdlet Push-RSDBatchStatement: added parameter Parameter.

### 5.0.192 (2026-04-08 22:10Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.228.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Disaster Recovery Service
    * Modified cmdlet New-EDRSReplicationConfigurationTemplate: added parameter InternetProtocol.
    * Modified cmdlet Update-EDRSFailbackReplicationConfiguration: added parameter InternetProtocol.
    * Modified cmdlet Update-EDRSReplicationConfiguration: added parameter InternetProtocol.
    * Modified cmdlet Update-EDRSReplicationConfigurationTemplate: added parameter InternetProtocol.
  * Amazon Elemental MediaLive
    * Modified cmdlet Update-EMLChannel: added parameter SpecialRouterSettings_RouterArn.
  * Amazon Interactive Video Service RealTime
    * Modified cmdlet New-IVSRTIngestConfiguration: added parameter RedundantIngest.
    * Modified cmdlet Update-IVSRTIngestConfiguration: added parameter RedundantIngest.
  * Amazon Marketplace Discovery. Added cmdlets to support the service. Cmdlets for the service have the noun prefix MKTD and can be listed using the command 'Get-AWSCmdletName -Service MKTD'.
  * Amazon Outposts
    * Added cmdlet Get-OUTPRenewalPricing leveraging the GetRenewalPricing service API.
    * Added cmdlet New-OUTPRenewal leveraging the CreateRenewal service API.

### 5.0.191 (2026-04-07 21:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.227.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Invoke-BACBrowser leveraging the InvokeBrowser service API.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameters Configuration, Props_S3Properties_RegisterS3AccessGrantLocation and SparkGlueProperties_GlueConnectionNames.
    * Modified cmdlet Update-DZConnection: added parameters Configuration and Props_S3Properties_RegisterS3AccessGrantLocation.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Get-EC2CapacityManagerMonitoredTagKey leveraging the GetCapacityManagerMonitoredTagKeys service API.
    * Added cmdlet Update-EC2CapacityManagerMonitoredTagKey leveraging the UpdateCapacityManagerMonitoredTagKeys service API.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSNodegroup: added parameters WarmPoolConfig_Enabled, WarmPoolConfig_MaxGroupPreparedCapacity, WarmPoolConfig_MinSize, WarmPoolConfig_PoolState and WarmPoolConfig_ReuseOnScaleIn.
    * Modified cmdlet Update-EKSNodegroupConfig: added parameters WarmPoolConfig_Enabled, WarmPoolConfig_MaxGroupPreparedCapacity, WarmPoolConfig_MinSize, WarmPoolConfig_PoolState and WarmPoolConfig_ReuseOnScaleIn.
  * IAMAA
    * [Breaking Change] Removed cmdlets Get-IAMAAPolicyPreviewConfiguration, Get-IAMAAPolicyPreviewJob, Get-IAMAAPolicyPreviewJobList, New-IAMAAPolicyPreviewConfiguration, Remove-IAMAAPolicyPreviewConfiguration, Start-IAMAAPolicyPreviewJob and Stop-IAMAAPolicyPreviewJob.
  * Amazon Outposts
    * Modified cmdlet Get-OUTPAssetList: added parameter AssetTypeFilter.
  * Amazon RTBFabric
    * Modified cmdlet Approve-RTBLink: added parameter TimeoutInMilli.
    * Modified cmdlet New-RTBLink: added parameter TimeoutInMilli.
    * Modified cmdlet New-RTBResponderGateway: added parameters GatewayType and ListenerConfig_Protocol.
    * Modified cmdlet Update-RTBLink: added parameter TimeoutInMilli.
    * Modified cmdlet Update-RTBResponderGateway: added parameter ListenerConfig_Protocol.
  * Amazon S3 Files. Added cmdlets to support the service. Cmdlets for the service have the noun prefix S3F and can be listed using the command 'Get-AWSCmdletName -Service S3F'.

### 5.0.190 (2026-04-06 20:22Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.226.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Added cmdlet Get-ADCJobBatch leveraging the BatchGetJob service API.
    * Added cmdlet Get-ADCSessionActionBatch leveraging the BatchGetSessionAction service API.
    * Added cmdlet Get-ADCSessionBatch leveraging the BatchGetSession service API.
    * Added cmdlet Get-ADCStepBatch leveraging the BatchGetStep service API.
    * Added cmdlet Get-ADCTaskBatch leveraging the BatchGetTask service API.
    * Added cmdlet Get-ADCWorkerBatch leveraging the BatchGetWorker service API.
    * Added cmdlet Update-ADCJobBatch leveraging the BatchUpdateJob service API.
    * Added cmdlet Update-ADCTaskBatch leveraging the BatchUpdateTask service API.
    * Modified cmdlet New-ADCMonitor: added parameter IdentityCenterRegion.
  * Amazon Elemental MediaTailor
    * Modified cmdlet New-EMTPrefetchSchedule: added parameter Tag.
    * Modified cmdlet New-EMTProgram: added parameter Tag.
  * Amazon IAM Access Analyzer
    * Added cmdlet Get-IAMAAPolicyPreviewConfiguration leveraging the GetPolicyPreviewConfiguration service API.
    * Added cmdlet Get-IAMAAPolicyPreviewJob leveraging the GetPolicyPreviewJob service API.
    * Added cmdlet Get-IAMAAPolicyPreviewJobList leveraging the ListPolicyPreviewJobs service API.
    * Added cmdlet New-IAMAAPolicyPreviewConfiguration leveraging the CreatePolicyPreviewConfiguration service API.
    * Added cmdlet Remove-IAMAAPolicyPreviewConfiguration leveraging the DeletePolicyPreviewConfiguration service API.
    * Added cmdlet Start-IAMAAPolicyPreviewJob leveraging the StartPolicyPreviewJob service API.
    * Added cmdlet Stop-IAMAAPolicyPreviewJob leveraging the CancelPolicyPreviewJob service API.
  * Amazon Q Connect
    * Modified cmdlet Send-QCMessage: added parameter OriginRequestId.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRConnector: added parameter IpAddressType.
    * Modified cmdlet Update-TFRConnector: added parameter IpAddressType.

### 5.0.189 (2026-04-03 20:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.225.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock
    * Added cmdlet Get-BDRResourcePolicy leveraging the GetResourcePolicy service API.
    * Added cmdlet Remove-BDRResourcePolicy leveraging the DeleteResourcePolicy service API.
    * Added cmdlet Write-BDRResourcePolicy leveraging the PutResourcePolicy service API.
    * [Breaking Change] Modified cmdlet Write-BDREnforcedGuardrailConfiguration: removed parameter GuardrailInferenceConfig_InputTag; added parameters GuardrailInferenceConfig_SelectiveContentGuarding_Message and GuardrailInferenceConfig_SelectiveContentGuarding_System.
  * Amazon Lightsail
    * Modified cmdlet Add-LSAlarm: added parameter Tag.
  * Amazon Payment Cryptography Control Plane
    * Modified cmdlet Get-PAYCCParametersForExport: added parameter ReuseLastGeneratedToken.
    * Modified cmdlet Get-PAYCCParametersForImport: added parameter ReuseLastGeneratedToken.

### 5.0.188 (2026-04-02 20:06Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.224.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Added cmdlet Disable-APSSessionInstance leveraging the DrainSessionInstance service API.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCQueue: added parameters SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer, SchedulingConfiguration_PriorityFifo, SchedulingConfiguration_WeightedBalanced_ErrorWeight, SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst, SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast, SchedulingConfiguration_WeightedBalanced_PriorityWeight, SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer, SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight and SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight.
    * Modified cmdlet Update-ADCQueue: added parameters SchedulingConfiguration_PriorityBalanced_RenderingTaskBuffer, SchedulingConfiguration_PriorityFifo, SchedulingConfiguration_WeightedBalanced_ErrorWeight, SchedulingConfiguration_WeightedBalanced_MaxPriorityOverride_AlwaysScheduleFirst, SchedulingConfiguration_WeightedBalanced_MinPriorityOverride_AlwaysScheduleLast, SchedulingConfiguration_WeightedBalanced_PriorityWeight, SchedulingConfiguration_WeightedBalanced_RenderingTaskBuffer, SchedulingConfiguration_WeightedBalanced_RenderingTaskWeight and SchedulingConfiguration_WeightedBalanced_SubmissionTimeWeight.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameters TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload, TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId and TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri.
    * Modified cmdlet Update-BACCGatewayTarget: added parameters TargetConfiguration_Mcp_McpServer_McpToolSchema_InlinePayload, TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_BucketOwnerAccountId and TargetConfiguration_Mcp_McpServer_McpToolSchema_S3_Uri.
  * Amazon CloudWatch
    * Added cmdlet Get-CWOTelEnrichment leveraging the GetOTelEnrichment service API.
    * Added cmdlet Start-CWOTelEnrichment leveraging the StartOTelEnrichment service API.
    * Added cmdlet Stop-CWOTelEnrichment leveraging the StopOTelEnrichment service API.
    * Modified cmdlet Write-CWMetricAlarm: added parameters EvaluationCriteria_PromQLCriteria_PendingPeriod, EvaluationCriteria_PromQLCriteria_Query, EvaluationCriteria_PromQLCriteria_RecoveryPeriod and EvaluationInterval.
  * Amazon Data Automation for Amazon Bedrock
    * Added cmdlet Get-BDADataAutomationLibrary leveraging the GetDataAutomationLibrary service API.
    * Added cmdlet Get-BDADataAutomationLibraryEntity leveraging the GetDataAutomationLibraryEntity service API.
    * Added cmdlet Get-BDADataAutomationLibraryEntityList leveraging the ListDataAutomationLibraryEntities service API.
    * Added cmdlet Get-BDADataAutomationLibraryIngestionJob leveraging the GetDataAutomationLibraryIngestionJob service API.
    * Added cmdlet Get-BDADataAutomationLibraryIngestionJobList leveraging the ListDataAutomationLibraryIngestionJobs service API.
    * Added cmdlet Get-BDADataAutomationLibraryList leveraging the ListDataAutomationLibraries service API.
    * Added cmdlet Invoke-BDADataAutomationLibraryIngestionJob leveraging the InvokeDataAutomationLibraryIngestionJob service API.
    * Added cmdlet New-BDADataAutomationLibrary leveraging the CreateDataAutomationLibrary service API.
    * Added cmdlet Remove-BDADataAutomationLibrary leveraging the DeleteDataAutomationLibrary service API.
    * Added cmdlet Update-BDADataAutomationLibrary leveraging the UpdateDataAutomationLibrary service API.
    * Modified cmdlet Get-BDADataAutomationProjectList: added parameter LibraryFilter_LibraryArn.
    * Modified cmdlet New-BDADataAutomationProject: added parameter DataAutomationLibraryConfiguration_Library.
    * Modified cmdlet Update-BDADataAutomationProject: added parameter DataAutomationLibraryConfiguration_Library.

### 5.0.187 (2026-04-01 20:15Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.223.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCGatewayTarget: added parameters PrivateEndpoint_ManagedLatticeResource_EndpointIpAddressType, PrivateEndpoint_ManagedLatticeResource_RoutingDomain, PrivateEndpoint_ManagedLatticeResource_SecurityGroupId, PrivateEndpoint_ManagedLatticeResource_SubnetId, PrivateEndpoint_ManagedLatticeResource_Tag, PrivateEndpoint_ManagedLatticeResource_VpcIdentifier and PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier.
    * Modified cmdlet Update-BACCGatewayTarget: added parameters PrivateEndpoint_ManagedLatticeResource_EndpointIpAddressType, PrivateEndpoint_ManagedLatticeResource_RoutingDomain, PrivateEndpoint_ManagedLatticeResource_SecurityGroupId, PrivateEndpoint_ManagedLatticeResource_SubnetId, PrivateEndpoint_ManagedLatticeResource_Tag, PrivateEndpoint_ManagedLatticeResource_VpcIdentifier and PrivateEndpoint_SelfManagedLatticeResource_ResourceConfigurationIdentifier.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Get-BACSessionList: added parameter Filter_EventFilter.
  * Amazon EC2 Container Service
    * Added cmdlet Get-ECSDaemonDeploymentDetail leveraging the DescribeDaemonDeployments service API.
    * Added cmdlet Get-ECSDaemonDeploymentList leveraging the ListDaemonDeployments service API.
    * Added cmdlet Get-ECSDaemonDetail leveraging the DescribeDaemon service API.
    * Added cmdlet Get-ECSDaemonList leveraging the ListDaemons service API.
    * Added cmdlet Get-ECSDaemonRevisionDetail leveraging the DescribeDaemonRevisions service API.
    * Added cmdlet Get-ECSDaemonTaskDefinitionDetail leveraging the DescribeDaemonTaskDefinition service API.
    * Added cmdlet Get-ECSDaemonTaskDefinitionList leveraging the ListDaemonTaskDefinitions service API.
    * Added cmdlet New-ECSDaemon leveraging the CreateDaemon service API.
    * Added cmdlet Register-ECSDaemonTaskDefinition leveraging the RegisterDaemonTaskDefinition service API.
    * Added cmdlet Remove-ECSDaemon leveraging the DeleteDaemon service API.
    * Added cmdlet Remove-ECSDaemonTaskDefinition leveraging the DeleteDaemonTaskDefinition service API.
    * Added cmdlet Update-ECSDaemon leveraging the UpdateDaemon service API.
    * Modified cmdlet Get-ECSTaskList: added parameter DaemonName.
  * Amazon ElastiCache
    * Modified cmdlet New-ECServerlessCache: added parameter NetworkType.
  * Amazon Medical Imaging Service
    * Modified cmdlet Update-MISImageSetMetadata: added parameter IncludeStudyImageSet.

### 5.0.186 (2026-03-31 20:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.222.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Certificate Manager
    * Added cmdlet Search-ACMCertificate leveraging the SearchCertificates service API.
  * Amazon CloudFront
    * Modified cmdlet Update-CFAnycastIpList: added parameter IpamCidrConfig.
  * Amazon Data Exchange
    * Modified cmdlet New-DTEXJob: added parameter AssetConfiguration_Tag.
  * Amazon Database Migration Service
    * Modified cmdlet Edit-DMSDataProvider: added parameters Settings_IbmDb2LuwSettings_EncryptionAlgorithm and Settings_IbmDb2LuwSettings_SecurityMechanism.
    * Modified cmdlet New-DMSDataProvider: added parameters Settings_IbmDb2LuwSettings_EncryptionAlgorithm and Settings_IbmDb2LuwSettings_SecurityMechanism.
  * Amazon DataZone
    * Modified cmdlet New-DZEnvironment: added parameter EnvironmentConfigurationName.
    * Modified cmdlet Update-DZEnvironment: added parameter EnvironmentConfigurationName.
  * DOPS
    * [Breaking Change] Removed cmdlets Close-DOPSChatForCase, Get-DOPSSupportLevelDetail and Start-DOPSChatForCase.
    * [Breaking Change] Modified cmdlet Add-DOPSService: removed parameters Configuration_Msteams_TeamId, Configuration_Msteams_TeamName, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName, Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId and Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName.
    * [Breaking Change] Modified cmdlet Register-DOPSService: removed parameters ServiceDetails_Mcpserversigv4_AuthorizationConfig_Region, ServiceDetails_Mcpserversigv4_AuthorizationConfig_RoleArn, ServiceDetails_Mcpserversigv4_AuthorizationConfig_Service, ServiceDetails_Mcpserversigv4_Description, ServiceDetails_Mcpserversigv4_Endpoint and ServiceDetails_Mcpserversigv4_Name.
    * [Breaking Change] Modified cmdlet Update-DOPSAssociation: removed parameters Configuration_Msteams_TeamId, Configuration_Msteams_TeamName, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelId, Configuration_Msteams_TransmissionTarget_OpsOncallTarget_ChannelName, Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelId and Configuration_Msteams_TransmissionTarget_OpsSRETarget_ChannelName.
  * Amazon Marketplace Agreement Service
    * Added cmdlet Get-MASAgreementCancellationRequest leveraging the GetAgreementCancellationRequest service API.
    * Added cmdlet Get-MASAgreementCancellationRequestList leveraging the ListAgreementCancellationRequests service API.
    * Added cmdlet Get-MASAgreementInvoiceLineItemList leveraging the ListAgreementInvoiceLineItems service API.
    * Added cmdlet Get-MASBillingAdjustmentRequest leveraging the GetBillingAdjustmentRequest service API.
    * Added cmdlet Get-MASBillingAdjustmentRequestList leveraging the ListBillingAdjustmentRequests service API.
    * Added cmdlet New-MASBillingAdjustmentRequestBatch leveraging the BatchCreateBillingAdjustmentRequest service API.
    * Added cmdlet Send-MASAgreementCancellationRequest leveraging the SendAgreementCancellationRequest service API.
    * Added cmdlet Stop-MASAgreementCancellationRequest leveraging the CancelAgreementCancellationRequest service API.
  * Amazon OpenSearch Service
    * Added cmdlet Get-OSCapability leveraging the GetCapability service API.
    * Added cmdlet Register-OSCapability leveraging the RegisterCapability service API.
    * Added cmdlet Unregister-OSCapability leveraging the DeregisterCapability service API.
  * Amazon Pinpoint SMS Voice V2
    * Added cmdlet Get-SMSVNotifyConfiguration leveraging the DescribeNotifyConfigurations service API.
    * Added cmdlet Get-SMSVNotifyCountryList leveraging the ListNotifyCountries service API.
    * Added cmdlet Get-SMSVNotifyTemplate leveraging the DescribeNotifyTemplates service API.
    * Added cmdlet Get-SMSVRcsAgent leveraging the DescribeRcsAgents service API.
    * Added cmdlet Get-SMSVRcsAgentCountryLaunchStatus leveraging the DescribeRcsAgentCountryLaunchStatus service API.
    * Added cmdlet New-SMSVNotifyConfiguration leveraging the CreateNotifyConfiguration service API.
    * Added cmdlet New-SMSVRcsAgent leveraging the CreateRcsAgent service API.
    * Added cmdlet Remove-SMSVNotifyConfiguration leveraging the DeleteNotifyConfiguration service API.
    * Added cmdlet Remove-SMSVNotifyMessageSpendLimitOverride leveraging the DeleteNotifyMessageSpendLimitOverride service API.
    * Added cmdlet Remove-SMSVRcsAgent leveraging the DeleteRcsAgent service API.
    * Added cmdlet Send-SMSVNotifyTextMessage leveraging the SendNotifyTextMessage service API.
    * Added cmdlet Send-SMSVNotifyVoiceMessage leveraging the SendNotifyVoiceMessage service API.
    * Added cmdlet Set-SMSVNotifyMessageSpendLimitOverride leveraging the SetNotifyMessageSpendLimitOverride service API.
    * Added cmdlet Update-SMSVNotifyConfiguration leveraging the UpdateNotifyConfiguration service API.
    * Added cmdlet Update-SMSVRcsAgent leveraging the UpdateRcsAgent service API.
    * Modified cmdlet New-SMSVVerifiedDestinationNumber: added parameter RcsAgentId.
  * Amazon QuickSight
    * Added cmdlet Get-QSAutomationJobDetail leveraging the DescribeAutomationJob service API.
    * Added cmdlet Start-QSAutomationJob leveraging the StartAutomationJob service API.
    * Modified cmdlet New-QSAnalysis: added parameter Definition_TooltipSheet.
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_CreateSpace, Capabilities_ShareChatAgent and Capabilities_ShareSpace.
    * Modified cmdlet New-QSDashboard: added parameter Definition_TooltipSheet.
    * Modified cmdlet New-QSDataSource: added parameters Credentials_OAuthClientCredentials_ClientId, Credentials_OAuthClientCredentials_ClientSecret and Credentials_OAuthClientCredentials_Username.
    * Modified cmdlet New-QSTemplate: added parameter Definition_TooltipSheet.
    * Modified cmdlet Update-QSAnalysis: added parameter Definition_TooltipSheet.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_CreateSpace, Capabilities_ShareChatAgent and Capabilities_ShareSpace.
    * Modified cmdlet Update-QSDashboard: added parameter Definition_TooltipSheet.
    * Modified cmdlet Update-QSDataSource: added parameters Credentials_OAuthClientCredentials_ClientId, Credentials_OAuthClientCredentials_ClientSecret and Credentials_OAuthClientCredentials_Username.
    * Modified cmdlet Update-QSTemplate: added parameter Definition_TooltipSheet.
  * Amazon S3 Control
    * Modified cmdlet Get-S3CDataAccess: added parameter AuditContext.
  * Amazon S3 Tables
    * Modified cmdlet New-S3TTable: added parameters Metadata_Iceberg_SchemaV2_Field, Metadata_Iceberg_SchemaV2_IdentifierFieldId, Metadata_Iceberg_SchemaV2_SchemaId and Metadata_Iceberg_SchemaV2_Type.
  * Amazon Security Agent. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SECAG and can be listed using the command 'Get-AWSCmdletName -Service SECAG'.
  * Amazon SES Mail Manager
    * Modified cmdlet Get-MMGRIngressPoint: added parameter IncludeTrustStoreContent.
    * Modified cmdlet New-MMGRIngressPoint: added parameters IngressPointConfiguration_TlsAuthConfiguration_TrustStore_CAContent, IngressPointConfiguration_TlsAuthConfiguration_TrustStore_CrlContent, IngressPointConfiguration_TlsAuthConfiguration_TrustStore_KmsKeyArn and TlsPolicy.
    * Modified cmdlet Update-MMGRIngressPoint: added parameters IngressPointConfiguration_TlsAuthConfiguration_TrustStore_CAContent, IngressPointConfiguration_TlsAuthConfiguration_TrustStore_CrlContent, IngressPointConfiguration_TlsAuthConfiguration_TrustStore_KmsKeyArn and TlsPolicy.
  * Amazon Sustainability. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SUST and can be listed using the command 'Get-AWSCmdletName -Service SUST'.

### 5.0.185 (2026-03-30 20:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.221.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Modified cmdlet New-APSStack: added parameters ContentRedirection_HostToClient_AllowedUrl, ContentRedirection_HostToClient_DeniedUrl and ContentRedirection_HostToClient_Enabled.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCFleet: added parameters Configuration_CustomerManaged_AutoScalingConfiguration_ScaleOutWorkersPerMinute, Configuration_CustomerManaged_AutoScalingConfiguration_StandbyWorkerCount, Configuration_CustomerManaged_AutoScalingConfiguration_WorkerIdleDurationSecond, Configuration_ServiceManagedEc2_AutoScalingConfiguration_ScaleOutWorkersPerMinute, Configuration_ServiceManagedEc2_AutoScalingConfiguration_StandbyWorkerCount and Configuration_ServiceManagedEc2_AutoScalingConfiguration_WorkerIdleDurationSecond.
    * Modified cmdlet Update-ADCFleet: added parameters Configuration_CustomerManaged_AutoScalingConfiguration_ScaleOutWorkersPerMinute, Configuration_CustomerManaged_AutoScalingConfiguration_StandbyWorkerCount, Configuration_CustomerManaged_AutoScalingConfiguration_WorkerIdleDurationSecond, Configuration_ServiceManagedEc2_AutoScalingConfiguration_ScaleOutWorkersPerMinute, Configuration_ServiceManagedEc2_AutoScalingConfiguration_StandbyWorkerCount and Configuration_ServiceManagedEc2_AutoScalingConfiguration_WorkerIdleDurationSecond.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACEvaluate: added parameter EvaluationReferenceInput.
  * Amazon CloudWatch Logs
    * Added cmdlet Get-CWLLookupTable leveraging the GetLookupTable service API.
    * Added cmdlet Get-CWLLookupTableDetail leveraging the DescribeLookupTables service API.
    * Added cmdlet New-CWLLookupTable leveraging the CreateLookupTable service API.
    * Added cmdlet Remove-CWLLookupTable leveraging the DeleteLookupTable service API.
    * Added cmdlet Update-CWLLookupTable leveraging the UpdateLookupTable service API.
  * Amazon DevOps Agent Service. Added cmdlets to support the service. Cmdlets for the service have the noun prefix DOPS and can be listed using the command 'Get-AWSCmdletName -Service DOPS'.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameter ManagedInstancesProvider_InstanceLaunchTemplate_LocalStorageConfiguration_UseLocalStorage.
    * Modified cmdlet Update-ECSCapacityProvider: added parameter ManagedInstancesProvider_InstanceLaunchTemplate_LocalStorageConfiguration_UseLocalStorage.
  * Amazon OpenSearch Service
    * Added cmdlet Get-OSInsightDetailDetail leveraging the DescribeInsightDetails service API.
    * Added cmdlet Get-OSInsightList leveraging the ListInsights service API.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMInferenceComponent: added parameters Specification_SchedulingConfig_AvailabilityZoneBalance_EnforcementMode, Specification_SchedulingConfig_AvailabilityZoneBalance_MaxImbalance and Specification_SchedulingConfig_PlacementStrategy.
    * Modified cmdlet Update-SMInferenceComponent: added parameters Specification_SchedulingConfig_AvailabilityZoneBalance_EnforcementMode, Specification_SchedulingConfig_AvailabilityZoneBalance_MaxImbalance and Specification_SchedulingConfig_PlacementStrategy.

### 5.0.184 (2026-03-27 21:36Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.220.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCEvaluator: added parameters EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn and EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond.
    * Modified cmdlet Update-BACCEvaluator: added parameters EvaluatorConfig_CodeBased_LambdaConfig_LambdaArn and EvaluatorConfig_CodeBased_LambdaConfig_LambdaTimeoutInSecond.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Invoke-BACCodeInterpreter: added parameter Arguments_Runtime.
  * Amazon Omics
    * Added cmdlet Get-OMICSConfiguration leveraging the GetConfiguration service API.
    * Added cmdlet Get-OMICSConfigurationList leveraging the ListConfigurations service API.
    * Added cmdlet New-OMICSConfiguration leveraging the CreateConfiguration service API.
    * Added cmdlet Remove-OMICSConfiguration leveraging the DeleteConfiguration service API.
    * Modified cmdlet Start-OMICSRun: added parameters ConfigurationName and NetworkingMode.

### 5.0.183 (2026-03-26 20:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.219.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSBillingAndCostManagementDataExports
    * Modified cmdlet New-BCMDEExport: added parameter Export_DestinationConfigurations_S3Destination_S3BucketOwner.
    * Modified cmdlet Update-BCMDEExport: added parameter Export_DestinationConfigurations_S3Destination_S3BucketOwner.
  * Amazon CloudWatch Logs
    * Modified cmdlet New-CWLScheduledQuery: added parameters DestinationConfiguration_S3Configuration_KmsKeyId and DestinationConfiguration_S3Configuration_OwnerAccountId.
    * Modified cmdlet Update-CWLScheduledQuery: added parameters DestinationConfiguration_S3Configuration_KmsKeyId and DestinationConfiguration_S3Configuration_OwnerAccountId.
    * Modified cmdlet Write-CWLQueryDefinition: added parameter Parameter.
  * Amazon Elastic MapReduce
    * Modified cmdlet Start-EMRJobFlow: added parameter StepExecutionRoleArn.
  * Amazon Timestream InfluxDB
    * Modified cmdlet New-TIDBDbCluster: added parameters MaintenanceSchedule_PreferredMaintenanceWindow and MaintenanceSchedule_Timezone.
    * Modified cmdlet New-TIDBDbInstance: added parameters MaintenanceSchedule_PreferredMaintenanceWindow and MaintenanceSchedule_Timezone.
    * Modified cmdlet Update-TIDBDbCluster: added parameters MaintenanceSchedule_PreferredMaintenanceWindow and MaintenanceSchedule_Timezone.
    * Modified cmdlet Update-TIDBDbInstance: added parameters MaintenanceSchedule_PreferredMaintenanceWindow and MaintenanceSchedule_Timezone.

### 5.0.182 (2026-03-25 20:37Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.218.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSAccountUXSetting. Added cmdlets to support the service. Cmdlets for the service have the noun prefix UXC and can be listed using the command 'Get-AWSCmdletName -Service UXC'.
  * Amazon CloudWatch Application Signals
    * Modified cmdlet Get-CWASServiceLevelObjectiveList: added parameters MetricSource_MetricSourceAttribute and MetricSource_MetricSourceKeyAttribute.
    * Modified cmdlet New-CWASServiceLevelObjective: added parameters RequestBasedSliConfig_RequestBasedSliMetricConfig_MetricName, RequestBasedSliConfig_RequestBasedSliMetricConfig_MetricSource_MetricSourceAttribute, RequestBasedSliConfig_RequestBasedSliMetricConfig_MetricSource_MetricSourceKeyAttribute, SliConfig_SliMetricConfig_MetricSource_MetricSourceAttribute and SliConfig_SliMetricConfig_MetricSource_MetricSourceKeyAttribute.
    * Modified cmdlet Update-CWASServiceLevelObjective: added parameters RequestBasedSliConfig_RequestBasedSliMetricConfig_MetricName, RequestBasedSliConfig_RequestBasedSliMetricConfig_MetricSource_MetricSourceAttribute, RequestBasedSliConfig_RequestBasedSliMetricConfig_MetricSource_MetricSourceKeyAttribute, SliConfig_SliMetricConfig_MetricSource_MetricSourceAttribute and SliConfig_SliMetricConfig_MetricSource_MetricSourceKeyAttribute.
  * Amazon Marketplace Agreement Service
    * Added cmdlet Get-MASAgreementPaymentRequest leveraging the GetAgreementPaymentRequest service API.
    * Added cmdlet Get-MASAgreementPaymentRequestList leveraging the ListAgreementPaymentRequests service API.
    * Added cmdlet Send-MASAgreementPaymentRequest leveraging the SendAgreementPaymentRequest service API.
    * Added cmdlet Stop-MASAgreementPaymentRequest leveraging the CancelAgreementPaymentRequest service API.

### 5.0.181 (2026-03-24 19:52Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.217.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet Get-BACCBrowserProfileList: added parameter Name.
    * Modified cmdlet New-BACCAgentRuntime: added parameter FilesystemConfiguration.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter FilesystemConfiguration.
  * Amazon OpenSearch Serverless
    * Modified cmdlet Update-OSSCollection: added parameter VectorOptions_ServerlessVectorAcceleration.
  * Amazon Parallel Computing Service
    * Modified cmdlet New-PCSCluster: added parameters SlurmConfiguration_CgroupCustomSetting and SlurmConfiguration_SlurmdbdCustomSetting.
    * Modified cmdlet Update-PCSCluster: added parameters SlurmConfiguration_CgroupCustomSetting and SlurmConfiguration_SlurmdbdCustomSetting.
  * Amazon Relational Database Service
    * Modified cmdlet New-RDSDBCluster: added parameter WithExpressConfiguration.
    * Modified cmdlet Restore-RDSDBClusterFromSnapshot: added parameters EnableInternetAccessGateway and EnableVPCNetworking.
    * Modified cmdlet Restore-RDSDBClusterToPointInTime: added parameters EnableInternetAccessGateway and EnableVPCNetworking.

### 5.0.180 (2026-03-23 20:27Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.216.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Cases
    * Added cmdlet Update-CCASRelatedItem leveraging the UpdateRelatedItem service API.
  * Amazon Lightsail
    * Modified cmdlet New-LSContactMethod: added parameter Tag.
  * Amazon Omics
    * Added cmdlet Get-OMICSBatch leveraging the GetBatch service API.
    * Added cmdlet Get-OMICSBatchList leveraging the ListBatch service API.
    * Added cmdlet Get-OMICSRunsInBatchList leveraging the ListRunsInBatch service API.
    * Added cmdlet Remove-OMICSBatch leveraging the DeleteBatch service API.
    * Added cmdlet Remove-OMICSRunBatch leveraging the DeleteRunBatch service API.
    * Added cmdlet Start-OMICSRunBatch leveraging the StartRunBatch service API.
    * Added cmdlet Stop-OMICSRunBatch leveraging the CancelRunBatch service API.
    * Modified cmdlet Get-OMICSRunList: added parameter BatchId.

### 5.0.179 (2026-03-20 20:46Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.215.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon OpenSearch Service
    * Modified cmdlet Add-OSDirectQueryDataSource: added parameters DataSourceType_Prometheus_RoleArn and DataSourceType_Prometheus_WorkspaceArn.
    * Modified cmdlet Update-OSDirectQueryDataSource: added parameters DataSourceType_Prometheus_RoleArn and DataSourceType_Prometheus_WorkspaceArn.
  * Amazon Verified Permissions
    * Added cmdlet Get-AVPPolicyStoreAlias leveraging the GetPolicyStoreAlias service API.
    * Added cmdlet Get-AVPPolicyStoreAliasList leveraging the ListPolicyStoreAliases service API.
    * Added cmdlet New-AVPPolicyStoreAlias leveraging the CreatePolicyStoreAlias service API.
    * Added cmdlet Remove-AVPPolicyStoreAlias leveraging the DeletePolicyStoreAlias service API.
    * Modified cmdlet New-AVPPolicy: added parameter Name.
    * Modified cmdlet New-AVPPolicyTemplate: added parameter Name.
    * Modified cmdlet Update-AVPPolicy: added parameter Name.
    * Modified cmdlet Update-AVPPolicyTemplate: added parameter Name.

### 5.0.178 (2026-03-19 22:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.214.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Batch
    * Added cmdlet Get-BATQuotaShareDetail leveraging the DescribeQuotaShare service API.
    * Added cmdlet Get-BATQuotaShareList leveraging the ListQuotaShares service API.
    * Added cmdlet New-BATQuotaShare leveraging the CreateQuotaShare service API.
    * Added cmdlet Remove-BATQuotaShare leveraging the DeleteQuotaShare service API.
    * Added cmdlet Update-BATQuotaShare leveraging the UpdateQuotaShare service API.
    * Added cmdlet Update-BATServiceJob leveraging the UpdateServiceJob service API.
    * Modified cmdlet New-BATSchedulingPolicy: added parameter QuotaSharePolicy_IdleResourceAssignmentStrategy.
    * Modified cmdlet Submit-BATServiceJob: added parameters PreemptionConfiguration_PreemptionRetriesBeforeTermination and QuotaShareName.
    * Modified cmdlet Update-BATSchedulingPolicy: added parameter QuotaSharePolicy_IdleResourceAssignmentStrategy.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCBrowser: added parameters Certificate and EnterprisePolicy.
    * Modified cmdlet New-BACCCodeInterpreter: added parameter Certificate.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACBrowserSession: added parameters Certificate and EnterprisePolicy.
    * Modified cmdlet Start-BACCodeInterpreterSession: added parameter Certificate.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Source_SourceLogsConfiguration_DataSourceSelectionCriterion.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Source_SourceLogsConfiguration_DataSourceSelectionCriterion.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2Fleet: added parameter ReservedCapacityOptions_ReservationType.

### 5.0.177 (2026-03-18 23:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.213.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.176 (2026-03-17 20:05Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.212.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic MapReduce
    * Modified cmdlet Start-EMRJobFlow: added parameter MonitoringConfiguration_S3LoggingConfiguration_LogTypeUploadPolicy.
  * Amazon Glue
    * Modified cmdlet New-GLUECatalog: added parameter CatalogInput_OverwriteChildResourcePermissionsWithDefault.
    * Modified cmdlet Update-GLUECatalog: added parameter CatalogInput_OverwriteChildResourcePermissionsWithDefault.

### 5.0.175 (2026-03-16 23:28Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.211.1 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Invoke-BACAgentRuntimeCommand leveraging the InvokeAgentRuntimeCommand service API.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameter ManagedInstancesProvider_InstanceLaunchTemplate_InstanceMetadataTagsPropagation.
    * Modified cmdlet Update-ECSCapacityProvider: added parameter ManagedInstancesProvider_InstanceLaunchTemplate_InstanceMetadataTagsPropagation.

### 5.0.174 (2026-03-13 20:24Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.210.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Application Migration Service
    * Added cmdlet Get-MGNImportFileEnrichmentList leveraging the ListImportFileEnrichments service API.
    * Added cmdlet Get-MGNNetworkMigrationAnalysisList leveraging the ListNetworkMigrationAnalyses service API.
    * Added cmdlet Get-MGNNetworkMigrationAnalysisResultList leveraging the ListNetworkMigrationAnalysisResults service API.
    * Added cmdlet Get-MGNNetworkMigrationCodeGenerationList leveraging the ListNetworkMigrationCodeGenerations service API.
    * Added cmdlet Get-MGNNetworkMigrationCodeGenerationSegmentList leveraging the ListNetworkMigrationCodeGenerationSegments service API.
    * Added cmdlet Get-MGNNetworkMigrationDefinition leveraging the GetNetworkMigrationDefinition service API.
    * Added cmdlet Get-MGNNetworkMigrationDefinitionList leveraging the ListNetworkMigrationDefinitions service API.
    * Added cmdlet Get-MGNNetworkMigrationDeployedStackList leveraging the ListNetworkMigrationDeployedStacks service API.
    * Added cmdlet Get-MGNNetworkMigrationDeploymentList leveraging the ListNetworkMigrationDeployments service API.
    * Added cmdlet Get-MGNNetworkMigrationExecutionList leveraging the ListNetworkMigrationExecutions service API.
    * Added cmdlet Get-MGNNetworkMigrationMapperSegmentConstruct leveraging the GetNetworkMigrationMapperSegmentConstruct service API.
    * Added cmdlet Get-MGNNetworkMigrationMapperSegmentConstructList leveraging the ListNetworkMigrationMapperSegmentConstructs service API.
    * Added cmdlet Get-MGNNetworkMigrationMapperSegmentList leveraging the ListNetworkMigrationMapperSegments service API.
    * Added cmdlet Get-MGNNetworkMigrationMappingList leveraging the ListNetworkMigrationMappings service API.
    * Added cmdlet Get-MGNNetworkMigrationMappingUpdateList leveraging the ListNetworkMigrationMappingUpdates service API.
    * Added cmdlet New-MGNNetworkMigrationDefinition leveraging the CreateNetworkMigrationDefinition service API.
    * Added cmdlet Remove-MGNNetworkMigrationDefinition leveraging the DeleteNetworkMigrationDefinition service API.
    * Added cmdlet Start-MGNImportFileEnrichment leveraging the StartImportFileEnrichment service API.
    * Added cmdlet Start-MGNNetworkMigrationAnalysis leveraging the StartNetworkMigrationAnalysis service API.
    * Added cmdlet Start-MGNNetworkMigrationCodeGeneration leveraging the StartNetworkMigrationCodeGeneration service API.
    * Added cmdlet Start-MGNNetworkMigrationDeployment leveraging the StartNetworkMigrationDeployment service API.
    * Added cmdlet Start-MGNNetworkMigrationMapping leveraging the StartNetworkMigrationMapping service API.
    * Added cmdlet Start-MGNNetworkMigrationMappingUpdate leveraging the StartNetworkMigrationMappingUpdate service API.
    * Added cmdlet Update-MGNNetworkMigrationDefinition leveraging the UpdateNetworkMigrationDefinition service API.
    * Added cmdlet Update-MGNNetworkMigrationMapperSegment leveraging the UpdateNetworkMigrationMapperSegment service API.
  * Amazon Glue
    * Modified cmdlet Get-GLUEPartitionBatch: added parameters AuditContext_AdditionalAuditContext, AuditContext_AllColumnsRequested, AuditContext_RequestedColumn, QuerySessionContext_AdditionalContext, QuerySessionContext_ClusterId, QuerySessionContext_QueryAuthorizationId, QuerySessionContext_QueryId and QuerySessionContext_QueryStartTime.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameter Capabilities_ManageSharedFolder.
    * Modified cmdlet Update-QSCustomPermission: added parameter Capabilities_ManageSharedFolder.

### 5.0.173 (2026-03-12 20:36Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.209.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DataSync
    * Modified cmdlet New-DSYNLocationFsxOntap: added parameters Protocol_SMB_CmkSecretConfig_KmsKeyArn, Protocol_SMB_CmkSecretConfig_SecretArn, Protocol_SMB_CustomSecretConfig_SecretAccessRoleArn, Protocol_SMB_CustomSecretConfig_SecretArn and Protocol_SMB_ManagedSecretConfig_SecretArn.
    * Modified cmdlet New-DSYNLocationFsxOpenZf: added parameters Protocol_SMB_CmkSecretConfig_KmsKeyArn, Protocol_SMB_CmkSecretConfig_SecretArn, Protocol_SMB_CustomSecretConfig_SecretAccessRoleArn, Protocol_SMB_CustomSecretConfig_SecretArn and Protocol_SMB_ManagedSecretConfig_SecretArn.
    * Modified cmdlet New-DSYNLocationFsxWindow: added parameters CmkSecretConfig_KmsKeyArn, CmkSecretConfig_SecretArn, CustomSecretConfig_SecretAccessRoleArn and CustomSecretConfig_SecretArn.
    * Modified cmdlet New-DSYNLocationHdf: added parameters CmkSecretConfig_KmsKeyArn, CmkSecretConfig_SecretArn, CustomSecretConfig_SecretAccessRoleArn and CustomSecretConfig_SecretArn.
    * Modified cmdlet Update-DSYNLocationFsxOntap: added parameters Protocol_SMB_CmkSecretConfig_KmsKeyArn, Protocol_SMB_CmkSecretConfig_SecretArn, Protocol_SMB_CustomSecretConfig_SecretAccessRoleArn and Protocol_SMB_CustomSecretConfig_SecretArn.
    * Modified cmdlet Update-DSYNLocationFsxOpenZf: added parameters Protocol_SMB_CmkSecretConfig_KmsKeyArn, Protocol_SMB_CmkSecretConfig_SecretArn, Protocol_SMB_CustomSecretConfig_SecretAccessRoleArn, Protocol_SMB_CustomSecretConfig_SecretArn and Protocol_SMB_ManagedSecretConfig_SecretArn.
    * Modified cmdlet Update-DSYNLocationFsxWindow: added parameters CmkSecretConfig_KmsKeyArn, CmkSecretConfig_SecretArn, CustomSecretConfig_SecretAccessRoleArn and CustomSecretConfig_SecretArn.
    * Modified cmdlet Update-DSYNLocationHdf: added parameters CmkSecretConfig_KmsKeyArn, CmkSecretConfig_SecretArn, CustomSecretConfig_SecretAccessRoleArn and CustomSecretConfig_SecretArn.

### 5.0.172 (2026-03-11 21:24Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.208.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Customer Profiles
    * Added cmdlet Get-CPFRecommenderFilter leveraging the GetRecommenderFilter service API.
    * Added cmdlet Get-CPFRecommenderFilterList leveraging the ListRecommenderFilters service API.
    * Added cmdlet New-CPFRecommenderFilter leveraging the CreateRecommenderFilter service API.
    * Added cmdlet Remove-CPFRecommenderFilter leveraging the DeleteRecommenderFilter service API.
    * Modified cmdlet Get-CPFProfileRecommendation: added parameters CandidateId, MetadataConfig_MetadataColumn, RecommenderFilter and RecommenderPromotionalFilter.
    * Modified cmdlet New-CPFRecommender: added parameter RecommenderConfig_InferenceConfig_MinProvisionedTPS.
    * Modified cmdlet Update-CPFRecommender: added parameter RecommenderConfig_InferenceConfig_MinProvisionedTPS.
  * Amazon SageMaker Service
    * Added cmdlet Get-SMTrainingPlanExtensionHistoryDetail leveraging the DescribeTrainingPlanExtensionHistory service API.
    * Added cmdlet Set-SMTrainingPlanExtension leveraging the ExtendTrainingPlan service API.
    * Modified cmdlet Search-SMTrainingPlanOffering: added parameter TrainingPlanArn.
  * Amazon SimpleDB v2. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SDBV2 and can be listed using the command 'Get-AWSCmdletName -Service SDBV2'.

### 5.0.171 (2026-03-10 19:50Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.207.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Lex Model Building V2
    * Added cmdlet Get-LMBV2BotAnalyzerHistoryList leveraging the ListBotAnalyzerHistory service API.
    * Added cmdlet Get-LMBV2BotAnalyzerRecommendationDetail leveraging the DescribeBotAnalyzerRecommendation service API.
    * Added cmdlet Remove-LMBV2BotAnalyzerRecommendation leveraging the DeleteBotAnalyzerRecommendation service API.
    * Added cmdlet Start-LMBV2BotAnalyzer leveraging the StartBotAnalyzer service API.
    * Added cmdlet Stop-LMBV2BotAnalyzer leveraging the StopBotAnalyzer service API.

### 5.0.170 (2026-03-09 20:37Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.206.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Application Migration Service
    * Modified cmdlet New-MGNReplicationConfigurationTemplate: added parameter StoreSnapshotOnLocalZone.
    * Modified cmdlet Update-MGNReplicationConfiguration: added parameter StoreSnapshotOnLocalZone.
    * Modified cmdlet Update-MGNReplicationConfigurationTemplate: added parameter StoreSnapshotOnLocalZone.
  * Amazon OpenSearch Service
    * Modified cmdlet Add-OSDirectQueryDataSource: added parameter DataSourceAccessPolicy.
    * Modified cmdlet Update-OSDirectQueryDataSource: added parameter DataSourceAccessPolicy.
  * Amazon Route 53 Global Resolver
    * Modified cmdlet New-R53GRGlobalResolver: added parameter IpAddressType.
    * Modified cmdlet Update-R53GRGlobalResolver: added parameter IpAddressType.

### 5.0.169 (2026-03-07 00:33Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.205.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCFarm: added parameter CostScaleFactor.
    * Modified cmdlet Update-ADCFarm: added parameter CostScaleFactor.
  * Amazon Bedrock
    * Modified cmdlet Write-BDREnforcedGuardrailConfiguration: added parameters GuardrailInferenceConfig_ModelEnforcement_ExcludedModel and GuardrailInferenceConfig_ModelEnforcement_IncludedModel.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCMemory: added parameter StreamDeliveryResources_Resource.
    * Modified cmdlet Update-BACCMemory: added parameter StreamDeliveryResources_Resource.
  * Amazon Connect Service
    * Modified cmdlet New-CONNTestCase: added parameter EntryPoint_ChatEntryPointParameters_FlowId.
    * Modified cmdlet Update-CONNTestCase: added parameter EntryPoint_ChatEntryPointParameters_FlowId.

### 5.0.168 (2026-03-06 00:15Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.204.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Health. Added cmdlets to support the service. Cmdlets for the service have the noun prefix CNH and can be listed using the command 'Get-AWSCmdletName -Service CNH'.
  * Amazon Multi-party Approval
    * Added cmdlet Start-MPAApprovalTeamBaseline leveraging the StartApprovalTeamBaseline service API.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMMlflowTrackingServer: added parameters S3BucketOwnerAccountId and S3BucketOwnerVerification.
    * Modified cmdlet Update-SMMlflowTrackingServer: added parameters S3BucketOwnerAccountId and S3BucketOwnerVerification.

### 5.0.167 (2026-03-04 21:33Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.203.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Add-CONNQueueEmailAddress leveraging the AssociateQueueEmailAddresses service API.
    * Added cmdlet Get-CONNQueueEmailAddressList leveraging the ListQueueEmailAddresses service API.
    * Added cmdlet Remove-CONNQueueEmailAddress leveraging the DisassociateQueueEmailAddresses service API.
    * Modified cmdlet New-CONNQueue: added parameter EmailAddressesConfig.
  * Amazon Elasticsearch
    * Modified cmdlet New-ESDomain: added parameter DeploymentStrategyOptions_DeploymentStrategy.
    * Modified cmdlet Update-ESDomainConfig: added parameter DeploymentStrategyOptions_DeploymentStrategy.
  * Amazon GameLift Service
    * Added cmdlet Get-GMLPlayerConnectionDetail leveraging the GetPlayerConnectionDetails service API.
    * Modified cmdlet New-GMLContainerFleet: added parameter PlayerGatewayMode.
    * Modified cmdlet New-GMLFleet: added parameters PlayerGatewayConfiguration_GameServerIpProtocolSupported and PlayerGatewayMode.
  * Amazon OpenSearch Service
    * Modified cmdlet New-OSDomain: added parameter DeploymentStrategyOptions_DeploymentStrategy.
    * Modified cmdlet Update-OSDomainConfig: added parameter DeploymentStrategyOptions_DeploymentStrategy.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_ApproveFlowShareRequest, Capabilities_BuildCalculatedFieldWithQ, Capabilities_CreateDashboardExecutiveSummaryWithQ, Capabilities_EditVisualWithQ, Capabilities_Extension and Capabilities_Topic.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_ApproveFlowShareRequest, Capabilities_BuildCalculatedFieldWithQ, Capabilities_CreateDashboardExecutiveSummaryWithQ, Capabilities_EditVisualWithQ, Capabilities_Extension and Capabilities_Topic.

### 5.0.166 (2026-03-03 23:50Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.202.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCPolicy: added parameters Definition_PolicyGeneration_PolicyGenerationAssetId and Definition_PolicyGeneration_PolicyGenerationId.
    * Modified cmdlet New-BACCPolicyEngine: added parameters EncryptionKeyArn and Tag.
    * Modified cmdlet Update-BACCAgentRuntime: added parameter MetadataConfiguration_RequireMMDSV2.
    * [Breaking Change] Modified cmdlet Update-BACCPolicy: removed parameter Description; added parameters Definition_PolicyGeneration_PolicyGenerationAssetId, Definition_PolicyGeneration_PolicyGenerationId and Description_OptionalValue.
    * [Breaking Change] Modified cmdlet Update-BACCPolicyEngine: removed parameter Description; added parameter Description_OptionalValue.
  * Amazon CloudWatch Logs
    * Added cmdlet Write-CWLBearerTokenAuthentication leveraging the PutBearerTokenAuthentication service API.
  * Amazon DataZone
    * Added cmdlet Find-DZGraph leveraging the QueryGraph service API.
  * Amazon Partner Central Channel API
    * [Breaking Change] Modified cmdlet New-PCCRelationship: removed parameter ResoldBusiness_Coverage; added parameters RequestedSupportPlan_ResoldUnifiedOperations_ChargeAccountId, RequestedSupportPlan_ResoldUnifiedOperations_Coverage and RequestedSupportPlan_ResoldUnifiedOperations_TamLocation.
    * [Breaking Change] Modified cmdlet Update-PCCRelationship: removed parameter ResoldBusiness_Coverage; added parameters RequestedSupportPlan_ResoldUnifiedOperations_ChargeAccountId, RequestedSupportPlan_ResoldUnifiedOperations_Coverage and RequestedSupportPlan_ResoldUnifiedOperations_TamLocation.

### 5.0.165 (2026-02-27 21:47Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.201.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon ARC - Region switch
    * Modified cmdlet Start-ARCPlanExecution: added parameter RecoveryExecutionId.
  * Amazon Batch
    * Modified cmdlet New-BATComputeEnvironment: added parameter ComputeResources_ScalingPolicy_MinScaleDownDelayMinute.
    * Modified cmdlet Update-BATComputeEnvironment: added parameter ComputeResources_ScalingPolicy_MinScaleDownDelayMinute.
  * Amazon Bedrock
    * Modified cmdlet New-BDRModelInvocationJob: added parameter ModelInvocationType.
  * Amazon Cognito Identity Provider
    * Added cmdlet Add-CGIPUserPoolClientSecret leveraging the AddUserPoolClientSecret service API.
    * Added cmdlet Get-CGIPUserPoolClientSecretList leveraging the ListUserPoolClientSecrets service API.
    * Added cmdlet Remove-CGIPUserPoolClientSecret leveraging the DeleteUserPoolClientSecret service API.
    * Modified cmdlet New-CGIPUserPoolClient: added parameter ClientSecret.
  * Amazon Connect Customer Profiles
    * Modified cmdlet Write-CPFProfileObjectType: added parameter SourcePriority.
  * Amazon Oracle Database@Amazon Web Services
    * Modified cmdlet New-ODBOdbPeeringConnection: added parameter PeerNetworkRouteTableId.
  * Amazon Resource Access Manager (RAM)
    * Modified cmdlet New-RAMResourceShare: added parameter ResourceShareConfiguration_RetainSharingOnAccountLeaveOrganization.

### 5.0.164 (2026-02-26 21:30Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.200.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameters ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationGroupArn and ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationPreference.
    * Modified cmdlet Update-ECSCapacityProvider: added parameters ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationGroupArn and ManagedInstancesProvider_InstanceLaunchTemplate_CapacityReservations_ReservationPreference.

### 5.0.163 (2026-02-25 22:38Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.199.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Get-EC2CapacityBlockOffering: added parameter AllAvailabilityZone.
  * Amazon Neptune
    * Modified cmdlet New-NPTGlobalCluster: added parameters DatabaseName and Tag.
  * Amazon WAF V2
    * Added cmdlet Get-WAF2TopPathStatisticsByTraffic leveraging the GetTopPathStatisticsByTraffic service API.

### 5.0.162 (2026-02-24 21:36Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.198.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CloudWatch
    * Added cmdlet Get-CWAlarmMuteRule leveraging the GetAlarmMuteRule service API.
    * Added cmdlet Get-CWAlarmMuteRuleList leveraging the ListAlarmMuteRules service API.
    * Added cmdlet Remove-CWAlarmMuteRule leveraging the DeleteAlarmMuteRule service API.
    * Added cmdlet Write-CWAlarmMuteRule leveraging the PutAlarmMuteRule service API.
  * Amazon CloudWatch Observability Admin Service
    * Modified cmdlet New-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Destination_DestinationLogsConfiguration_LogGroupNameConfiguration_LogGroupNamePattern.
    * Modified cmdlet Update-CWOADMNCentralizationRuleForOrganization: added parameter Rule_Destination_DestinationLogsConfiguration_LogGroupNameConfiguration_LogGroupNamePattern.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Edit-EC2InstanceMetadataDefault: added parameter HttpTokensEnforced.
  * Amazon Elemental Inference. Added cmdlets to support the service. Cmdlets for the service have the noun prefix EMI and can be listed using the command 'Get-AWSCmdletName -Service EMI'.
  * Amazon Elemental MediaLive
    * Modified cmdlet New-EMLChannel: added parameter InferenceSettings_FeedArn.
    * Modified cmdlet Update-EMLChannel: added parameter InferenceSettings_FeedArn.
  * Amazon Partner Central Selling API
    * Modified cmdlet Get-PCOpportunityList: added parameters TargetCloseDate_AfterTargetCloseDate and TargetCloseDate_BeforeTargetCloseDate.

### 5.0.161 (2026-02-23 21:19Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.197.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock
    * Modified cmdlet Get-BDRAutomatedReasoningPolicyBuildWorkflowResultAsset: added parameter AssetId.
    * Modified cmdlet Start-BDRAutomatedReasoningPolicyBuildWorkflow: added parameter SourceContent_WorkflowContent_GenerateFidelityReportContent_Document.
  * Amazon DataZone
    * Modified cmdlet New-DZConnection: added parameters Props_WorkflowsMwaaProperties_MwaaEnvironmentName and Props_WorkflowsServerlessProperty.
  * Amazon DynamoDB
    * Modified cmdlet Update-DDBTable: added parameter GlobalTableSettingsReplicationMode.
  * Amazon Wickr Admin API
    * Added cmdlet Get-WICOpentdfConfig leveraging the GetOpentdfConfig service API.
    * Added cmdlet Register-WICOpentdfConfig leveraging the RegisterOpentdfConfig service API.
    * Modified cmdlet Update-WICNetworkSetting: added parameter Settings_EnableTrustedDataFormat.

### 5.0.160 (2026-02-20 22:34Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.196.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AppStream
    * Modified cmdlet New-APSAppBlockBuilder: added parameter DisableIMDSV1.
    * Modified cmdlet New-APSFleet: added parameter DisableIMDSV1.
    * Modified cmdlet New-APSImageBuilder: added parameter DisableIMDSV1.
    * Modified cmdlet Update-APSAppBlockBuilder: added parameter DisableIMDSV1.
    * Modified cmdlet Update-APSFleet: added parameter DisableIMDSV1.
  * Amazon SageMaker Runtime
    * Modified cmdlet Invoke-SMREndpointAsync: added parameters Filename and S3OutputPathExtension.
  * Amazon Signer Data Plane. Added cmdlets to support the service. Cmdlets for the service have the noun prefix SGND and can be listed using the command 'Get-AWSCmdletName -Service SGND'.
  * Amazon Systems Manager
    * Modified cmdlet New-SSMAssociation: added parameter AssociationDispatchAssumeRole.
    * Modified cmdlet New-SSMAssociationFromBatch: added parameter AssociationDispatchAssumeRole.
    * Modified cmdlet Update-SSMAssociation: added parameter AssociationDispatchAssumeRole.
  * Amazon Trusted Advisor
    * Modified cmdlet Get-TARecommendation: added parameter Language.
    * Modified cmdlet Get-TARecommendationList: added parameter Language.
    * Modified cmdlet Get-TARecommendationResourceList: added parameter Language.

### 5.0.159 (2026-02-19 21:37Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.195.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Private CA Connector for SCEP
    * Modified cmdlet New-PCASCEPConnector: added parameter VpcEndpointId.

### 5.0.158 (2026-02-18 21:32Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.194.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * [Breaking Change] Removed support for Amazon CloudWatch Evidently
  * Amazon Clean Rooms Service
    * Modified cmdlet New-CRSConfiguredTable: added parameter TableReference_Athena_CatalogName.
    * Modified cmdlet Update-CRSConfiguredTable: added parameter TableReference_Athena_CatalogName.

### 5.0.157 (2026-02-17 22:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.193.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet New-EC2PlacementGroup: added parameter Operator_Principal.
  * Amazon Managed Grafana
    * Modified cmdlet New-MGRFWorkspace: added parameter KmsKeyId.

### 5.0.156 (2026-02-16 21:27Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.192.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Key Management Service
    * Modified cmdlet Invoke-KMSDecrypt: added parameter DryRunModifier.
    * Modified cmdlet Invoke-KMSReEncrypt: added parameter DryRunModifier.
  * Amazon Managed Streaming for Apache Kafka (MSK)
    * Modified cmdlet Update-MSKConnectivity: added parameter ConnectivityInfo_NetworkType.

### 5.0.155 (2026-02-13 21:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.191.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Get-CONNNotification leveraging the DescribeNotification service API.
    * Added cmdlet Get-CONNNotificationList leveraging the ListNotifications service API.
    * Added cmdlet Get-CONNUserNotificationList leveraging the ListUserNotifications service API.
    * Added cmdlet New-CONNNotification leveraging the CreateNotification service API.
    * Added cmdlet Remove-CONNNotification leveraging the DeleteNotification service API.
    * Added cmdlet Search-CONNNotification leveraging the SearchNotifications service API.
    * Added cmdlet Update-CONNNotificationContent leveraging the UpdateNotificationContent service API.
    * Added cmdlet Update-CONNUserNotificationStatus leveraging the UpdateUserNotificationStatus service API.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMCluster: added parameter Orchestrator_Slurm_SlurmConfigStrategy.
    * Modified cmdlet Update-SMCluster: added parameters Orchestrator_Eks_ClusterArn and Orchestrator_Slurm_SlurmConfigStrategy.

### 5.0.154 (2026-02-12 21:34Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.190.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Edit-EC2InstanceCpuOption: added parameter NestedVirtualization.


### AWS.Tools.Installer 2.0.1-preview001 (2026-02-11 21:35Z)
  * **[PREVIEW RELEASE]** AWS.Tools.Installer V2 introduces a major architectural redesign to installation performance and reliability. This preview release is available for testing and feedback before general availability.
  
  * **New Cmdlets**
    * Added cmdlet Install-AWSToolsInstaller for installing/updating the installer module itself
    * Added cmdlet Uninstall-AWSToolsInstaller for removing the installer module
  
  * **Enhanced Security**
    * Implemented SHA512 hash validation for all downloads by default
    * Added -SkipIntegrityCheck parameter to bypass validation when needed
    * Added -SourceHashPath parameter for local hash file validation in offline scenarios
  
  * **Improved Version Management**
    * Added support for installing prerelease versions of AWS Tools for PowerShell and AWS Tools Installer
    * Added support for installing latest major versions using wildcard patterns (e.g., "4.*" installs latest 4.x version)
    * Restored -MinimumVersion and -MaximumVersion parameters for backward compatibility (marked as deprecated)
    * Enhanced version resolution with better error messages and validation
  
  * **Offline Installation Support**
    * Enhanced -SourceZipPath parameter to support local AWS.Tools.zip files for air-gapped environments
    * Added local hash file validation via -SourceHashPath parameter
  
  * **Alternative V1 Cmdlets**
    * Added V1 compatibility cmdlets (Install-AWSToolsModuleV1, Update-AWSToolsModuleV1, Uninstall-AWSToolsModuleV1) that maintain PowerShellGallery-based behavior for scripts that require it
    * V1 cmdlets display deprecation warnings and will be removed in next major version
  
  * **Breaking Changes**
    * Install-AWSToolsModule now installs all modules by default when -Name parameter is not specified
    * Removed proxy support (-Proxy and -ProxyCredential parameters); workloads behind proxies should configure session proxy settings
    * Deprecated parameters: -SkipUpdate, -SkipPublisherCheck, -AllowClobber (ignored in V2, will be removed in V3)
  
  * **Module Source**
    * Changed module source from PowerShellGallery to CloudFront-hosted AWS.Tools.zip
  
  * **PowerShellGet Compatibility**
    * Modules installed by AWS.Tools.Installer can now be removed with Uninstall-Module and Uninstall-PSResource
  
  * **Additional Improvements**
    * Added automatic version check that warns when newer versions of AWS.Tools.Installer are available
    * Added support for cleaning up legacy AWSPowerShell and AWSPowerShell.NetCore modules via -CleanUpLegacyModuleScope parameter
    * Refactored codebase into modular function files for better maintainability
    * Enhanced progress reporting with detailed status updates
    * Improved error handling with retry logic and exponential backoff
    * Added comprehensive unit test coverage
    * Cross-platform compatibility improvements for Windows, Linux, and macOS
  
  * **Documentation**
    * For detailed information about V2 changes, see: https://aws.amazon.com/blogs/developer/aws-tools-installer-v2-preview/
    * For migration guidance and feedback, see: https://github.com/aws/aws-tools-for-powershell/issues/411

### 5.0.153 (2026-02-11 21:35Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.189.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Managed Streaming for Kafka Connect
    * Modified cmdlet New-MSKCConnector: added parameter Capacity_AutoScaling_MaxAutoscalingTaskCount.
    * Modified cmdlet Update-MSKCConnector: added parameter Capacity_AutoScaling_MaxAutoscalingTaskCount.
  * Amazon S3 Tables
    * Modified cmdlet New-S3TTable: added parameters Metadata_Iceberg_PartitionSpec_Field, Metadata_Iceberg_PartitionSpec_SpecId, Metadata_Iceberg_WriteOrder_Field and Metadata_Iceberg_WriteOrder_OrderId.

### 5.0.152 (2026-02-10 22:17Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.188.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACBrowserSession: added parameters ProxyConfiguration_Bypass_DomainPattern and ProxyConfiguration_Proxy.
  * Amazon Connect Service
    * Added cmdlet Update-CONNUserConfig leveraging the UpdateUserConfig service API.
    * Modified cmdlet New-CONNUser: added parameters AfterContactWorkConfig, AutoAcceptConfig, PersistentConnectionConfig, PhoneNumberConfig and VoiceEnhancementConfig.
  * Amazon Elastic Container Service for Kubernetes
    * Modified cmdlet New-EKSPodIdentityAssociation: added parameter Policy.
    * Modified cmdlet Update-EKSPodIdentityAssociation: added parameter Policy.
  * Amazon Managed Streaming for Apache Kafka (MSK)
    * Added cmdlet New-MSKTopic leveraging the CreateTopic service API.
    * Added cmdlet Remove-MSKTopic leveraging the DeleteTopic service API.
    * Added cmdlet Update-MSKTopic leveraging the UpdateTopic service API.
  * Amazon Relational Database Service
    * Modified cmdlet Restore-RDSDBClusterFromSnapshot: added parameters BackupRetentionPeriod and PreferredBackupWindow.
    * Modified cmdlet Restore-RDSDBClusterToPointInTime: added parameters BackupRetentionPeriod and PreferredBackupWindow.
    * Modified cmdlet Restore-RDSDBInstanceFromDBSnapshot: added parameters BackupRetentionPeriod and PreferredBackupWindow.
    * Modified cmdlet Restore-RDSDBInstanceToPointInTime: added parameters BackupRetentionPeriod and PreferredBackupWindow.

### 5.0.151 (2026-02-09 22:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.187.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Elastic Compute Cloud
    * Added cmdlet Get-EC2SecondaryInterfaceDetail leveraging the DescribeSecondaryInterfaces service API.
    * Added cmdlet Get-EC2SecondaryNetworkDetail leveraging the DescribeSecondaryNetworks service API.
    * Added cmdlet Get-EC2SecondarySubnetDetail leveraging the DescribeSecondarySubnets service API.
    * Added cmdlet New-EC2SecondaryNetwork leveraging the CreateSecondaryNetwork service API.
    * Added cmdlet New-EC2SecondarySubnet leveraging the CreateSecondarySubnet service API.
    * Added cmdlet Remove-EC2SecondaryNetwork leveraging the DeleteSecondaryNetwork service API.
    * Added cmdlet Remove-EC2SecondarySubnet leveraging the DeleteSecondarySubnet service API.
    * Modified cmdlet New-EC2Instance: added parameter SecondaryInterface.
  * Amazon NeptuneData
    * Modified cmdlet Start-NEPTLoaderJob: added parameter EdgeOnlyLoad.

### 5.0.150 (2026-02-06 21:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.186.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCJob: added parameter Tag.
  * Amazon Managed integrations for AWS IoT Device Management
    * Modified cmdlet New-IOTMIAccountAssociation: added parameter GeneralAuthorization_AuthMaterialName.
    * Modified cmdlet New-IOTMIConnectorDestination: added parameter AuthConfig_GeneralAuthorization.
    * Modified cmdlet New-IOTMIProvisioningProfile: added parameter ClaimCertificate.
    * Modified cmdlet Start-IOTMIDeviceDiscovery: added parameter ConnectorDeviceIdList.
    * Modified cmdlet Update-IOTMIConnectorDestination: added parameters AuthConfig_GeneralAuthorizationUpdate_AuthMaterialsToAdd and AuthConfig_GeneralAuthorizationUpdate_AuthMaterialsToUpdate.
  * Amazon Partner Central Selling API
    * Modified cmdlet Get-PCOpportunityList: added parameters CreatedDate_AfterCreatedDate and CreatedDate_BeforeCreatedDate.
  * Amazon Runtime for Amazon Bedrock Data Automation
    * Modified cmdlet Invoke-BDARDataAutomation: added parameter OutputConfiguration_S3Uri.

### 5.0.149 (2026-02-05 21:08Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.185.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Added cmdlet Get-BACCBrowserProfile leveraging the GetBrowserProfile service API.
    * Added cmdlet Get-BACCBrowserProfileList leveraging the ListBrowserProfiles service API.
    * Added cmdlet New-BACCBrowserProfile leveraging the CreateBrowserProfile service API.
    * Added cmdlet Remove-BACCBrowserProfile leveraging the DeleteBrowserProfile service API.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Added cmdlet Save-BACBrowserSessionProfile leveraging the SaveBrowserSessionProfile service API.
    * Modified cmdlet Start-BACBrowserSession: added parameter ProfileConfiguration_ProfileIdentifier.
  * Amazon Glue
    * Added cmdlet Register-GLUEConnectionType leveraging the RegisterConnectionType service API.
    * Added cmdlet Remove-GLUEConnectionType leveraging the DeleteConnectionType service API.
  * Amazon Resource Access Manager (RAM)
    * Added cmdlet Get-RAMSourceAssociationList leveraging the ListSourceAssociations service API.
  * Amazon Transfer for SFTP
    * Modified cmdlet New-TFRConnector: added parameters As2Config_AsyncMdnConfig_ServerId and As2Config_AsyncMdnConfig_Url.
    * Modified cmdlet Start-TFRFileTransfer: added parameter CustomHttpHeader.
    * Modified cmdlet Update-TFRConnector: added parameters As2Config_AsyncMdnConfig_ServerId and As2Config_AsyncMdnConfig_Url.

### 5.0.148 (2026-02-04 21:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.184.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Runtime
    * Modified cmdlet Invoke-BDRRConverse: added parameters OutputConfig_TextFormat_Structure_JsonSchema_Description, OutputConfig_TextFormat_Structure_JsonSchema_Name, OutputConfig_TextFormat_Structure_JsonSchema_Schema and OutputConfig_TextFormat_Type.
    * Modified cmdlet Invoke-BDRRConverseStream: added parameters OutputConfig_TextFormat_Structure_JsonSchema_Description, OutputConfig_TextFormat_Structure_JsonSchema_Name, OutputConfig_TextFormat_Structure_JsonSchema_Schema and OutputConfig_TextFormat_Type.
  * Amazon Connect Cases
    * Modified cmdlet New-CCASField: added parameter Attributes_Text_IsMultiline.
    * Modified cmdlet Update-CCASField: added parameter Attributes_Text_IsMultiline.
  * Amazon Elemental MediaLive
    * Modified cmdlet New-EMLChannel: added parameter ChannelSecurityGroup.
    * Modified cmdlet New-EMLInput: added parameters SrtSettings_SrtListenerSettings_Decryption_Algorithm, SrtSettings_SrtListenerSettings_Decryption_PassphraseSecretArn, SrtSettings_SrtListenerSettings_MinimumLatency and SrtSettings_SrtListenerSettings_StreamId.
    * Modified cmdlet Update-EMLChannel: added parameter ChannelSecurityGroup.
    * Modified cmdlet Update-EMLInput: added parameters SrtSettings_SrtListenerSettings_Decryption_Algorithm, SrtSettings_SrtListenerSettings_Decryption_PassphraseSecretArn, SrtSettings_SrtListenerSettings_MinimumLatency and SrtSettings_SrtListenerSettings_StreamId.
  * Amazon WorkSpaces Web
    * Modified cmdlet New-WSWPortal: added parameter PortalCustomDomain.
    * Modified cmdlet Update-WSWPortal: added parameter PortalCustomDomain.

### 5.0.147 (2026-02-03 21:09Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.183.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Kinesis
    * Modified cmdlet Write-KINRecord: added parameter StreamId.
    * Modified cmdlet Add-KINResourceTag: added parameter StreamId.
    * Modified cmdlet Add-KINTagsToStream: added parameter StreamId.
    * Modified cmdlet Disable-KINEnhancedMonitoring: added parameter StreamId.
    * Modified cmdlet Enable-KINEnhancedMonitoring: added parameter StreamId.
    * Modified cmdlet Get-KINRecord: added parameter StreamId.
    * Modified cmdlet Get-KINResourcePolicy: added parameter StreamId.
    * Modified cmdlet Get-KINResourceTag: added parameter StreamId.
    * Modified cmdlet Get-KINShardIterator: added parameter StreamId.
    * Modified cmdlet Get-KINShardList: added parameter StreamId.
    * Modified cmdlet Get-KINStream: added parameter StreamId.
    * Modified cmdlet Get-KINStreamConsumer: added parameter StreamId.
    * Modified cmdlet Get-KINStreamConsumerList: added parameter StreamId.
    * Modified cmdlet Get-KINStreamSummary: added parameter StreamId.
    * Modified cmdlet Get-KINTagsForStream: added parameter StreamId.
    * Modified cmdlet Merge-KINShard: added parameter StreamId.
    * Modified cmdlet Register-KINStreamConsumer: added parameter StreamId.
    * Modified cmdlet Remove-KINResourcePolicy: added parameter StreamId.
    * Modified cmdlet Remove-KINResourceTag: added parameter StreamId.
    * Modified cmdlet Remove-KINStream: added parameter StreamId.
    * Modified cmdlet Remove-KINTagsFromStream: added parameter StreamId.
    * Modified cmdlet Request-KINStreamRetentionPeriodDecrease: added parameter StreamId.
    * Modified cmdlet Request-KINStreamRetentionPeriodIncrease: added parameter StreamId.
    * Modified cmdlet Split-KINShard: added parameter StreamId.
    * Modified cmdlet Start-KINStreamEncryption: added parameter StreamId.
    * Modified cmdlet Stop-KINStreamEncryption: added parameter StreamId.
    * Modified cmdlet Unregister-KINStreamConsumer: added parameter StreamId.
    * Modified cmdlet Update-KINMaxRecordSize: added parameter StreamId.
    * Modified cmdlet Update-KINShardCount: added parameter StreamId.
    * Modified cmdlet Update-KINStreamMode: added parameter StreamId.
    * Modified cmdlet Update-KINStreamWarmThroughput: added parameter StreamId.
    * Modified cmdlet Write-KINMultipleRecord: added parameter StreamId.
    * Modified cmdlet Write-KINResourcePolicy: added parameter StreamId.
  * Amazon Location Service Maps V2
    * Modified cmdlet Get-GEOMStyleDescriptor: added parameter Building.
  * Amazon Single Sign-On Admin
    * Added cmdlet Add-SSOADMNRegion leveraging the AddRegion service API.
    * Added cmdlet Get-SSOADMNRegion leveraging the DescribeRegion service API.
    * Added cmdlet Get-SSOADMNRegionList leveraging the ListRegions service API.
    * Added cmdlet Remove-SSOADMNRegion leveraging the RemoveRegion service API.

### 5.0.146 (2026-02-02 20:56Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.182.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet New-BACCEvaluator: added parameter Tag.
    * Modified cmdlet New-BACCOnlineEvaluationConfig: added parameter Tag.
  * Amazon Multi-party Approval
    * Modified cmdlet Update-MPAApprovalTeam: added parameter UpdateAction.

### 5.0.145 (2026-01-30 21:11Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.181.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.144 (2026-01-29 21:41Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.180.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon GameLift Service
    * Modified cmdlet Update-GMLFleetCapacity: added parameters ManagedCapacityConfiguration_ScaleInAfterInactivityMinute and ManagedCapacityConfiguration_ZeroCapacityStrategy.

### 5.0.143 (2026-01-28 21:25Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.179.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Cognito Identity Provider
    * Modified cmdlet New-CGIPUserPool: added parameters LambdaConfig_InboundFederation_LambdaArn and LambdaConfig_InboundFederation_LambdaVersion.
    * Modified cmdlet Update-CGIPUserPool: added parameters LambdaConfig_InboundFederation_LambdaArn and LambdaConfig_InboundFederation_LambdaVersion.
  * Amazon Connect Service
    * Modified cmdlet Search-CONNContact: added parameters SearchCriteria_ContactTags_AndCondition, SearchCriteria_ContactTags_OrCondition, SearchCriteria_ContactTags_TagCondition_TagKey and SearchCriteria_ContactTags_TagCondition_TagValue.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Search-EC2TransitGatewayRoute: added parameters NextToken and NoAutoIteration.
  * Amazon Elemental MediaConnect
    * Modified cmdlet New-EMCNFlow: added parameters EncodingConfig_EncodingProfile and EncodingConfig_VideoMaxBitrate.
    * Modified cmdlet Update-EMCNFlow: added parameters EncodingConfig_EncodingProfile and EncodingConfig_VideoMaxBitrate.
    * Modified cmdlet Update-EMCNFlowSource: added parameter NdiSourceSettings_SourceName.
  * Amazon Lambda
    * Modified cmdlet New-LMEventSourceMapping: added parameter LoggingConfig_SystemLogLevel.
    * Modified cmdlet Update-LMEventSourceMapping: added parameter LoggingConfig_SystemLogLevel.
  * Amazon S3 Control
    * Modified cmdlet New-S3CJob: added parameters Operation_S3UpdateObjectEncryption_ObjectEncryption_SSEKMS_BucketKeyEnabled and Operation_S3UpdateObjectEncryption_ObjectEncryption_SSEKMS_KMSKeyArn.
  * Amazon Simple Storage Service (S3)
    * Added cmdlet Update-S3ObjectEncryption leveraging the UpdateObjectEncryption service API.

### 5.0.142 (2026-01-27 21:01Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.178.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCJob: added parameters DescriptionOverride and NameOverride.
    * Modified cmdlet Update-ADCJob: added parameters Description and Name.
  * Amazon Connect Service
    * Modified cmdlet Start-CONNTaskContact: added parameter Attachment.
  * Amazon SageMaker Service
    * Modified cmdlet New-SMClusterSchedulerConfig: added parameter SchedulerConfig_IdleResourceSharing.
    * Modified cmdlet New-SMComputeQuota: added parameter ComputeQuotaConfig_ResourceSharingConfig_AbsoluteBorrowLimit.
    * Modified cmdlet Update-SMClusterSchedulerConfig: added parameter SchedulerConfig_IdleResourceSharing.
    * Modified cmdlet Update-SMComputeQuota: added parameter ComputeQuotaConfig_ResourceSharingConfig_AbsoluteBorrowLimit.

### 5.0.141 (2026-01-26 21:32Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.177.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Cases
    * Modified cmdlet New-CCASCase: added parameter Tag.
    * Modified cmdlet New-CCASTemplate: added parameter TagPropagationConfiguration.
    * Modified cmdlet Update-CCASTemplate: added parameter TagPropagationConfiguration.
  * Amazon Ground Station
    * Modified cmdlet New-GSConfig: added parameters ConfigData_TelemetrySinkConfig_TelemetrySinkData_KinesisDataStreamData_KinesisDataStreamArn, ConfigData_TelemetrySinkConfig_TelemetrySinkData_KinesisDataStreamData_KinesisRoleArn and ConfigData_TelemetrySinkConfig_TelemetrySinkType.
    * Modified cmdlet New-GSMissionProfile: added parameter TelemetrySinkConfigArn.
    * Modified cmdlet Update-GSConfig: added parameters ConfigData_TelemetrySinkConfig_TelemetrySinkData_KinesisDataStreamData_KinesisDataStreamArn, ConfigData_TelemetrySinkConfig_TelemetrySinkData_KinesisDataStreamData_KinesisRoleArn and ConfigData_TelemetrySinkConfig_TelemetrySinkType.
    * Modified cmdlet Update-GSMissionProfile: added parameter TelemetrySinkConfigArn.

### 5.0.140 (2026-01-23 21:00Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.176.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Get-CONNTestCaseDetail leveraging the DescribeTestCase service API.
    * Added cmdlet Get-CONNTestCaseExecutionList leveraging the ListTestCaseExecutions service API.
    * Added cmdlet Get-CONNTestCaseExecutionRecordList leveraging the ListTestCaseExecutionRecords service API.
    * Added cmdlet Get-CONNTestCaseExecutionSummary leveraging the GetTestCaseExecutionSummary service API.
    * Added cmdlet Get-CONNTestCaseList leveraging the ListTestCases service API.
    * Added cmdlet New-CONNTestCase leveraging the CreateTestCase service API.
    * Added cmdlet Remove-CONNTestCase leveraging the DeleteTestCase service API.
    * Added cmdlet Search-CONNTestCase leveraging the SearchTestCases service API.
    * Added cmdlet Start-CONNTestCaseExecution leveraging the StartTestCaseExecution service API.
    * Added cmdlet Stop-CONNTestCaseExecution leveraging the StopTestCaseExecution service API.
    * Added cmdlet Update-CONNTestCase leveraging the UpdateTestCase service API.
  * Amazon DataZone
    * Added cmdlet Remove-DZDataExportConfiguration leveraging the DeleteDataExportConfiguration service API.
  * Amazon Q Connect
    * [Breaking Change] Modified cmdlet Update-QCAssistantAIAgent: removed parameter OrchestratorConfigurationList; added parameter OrchestratorUseCase.

### 5.0.139 (2026-01-22 21:00Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.175.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Auto Scaling
    * Modified cmdlet New-ASAutoScalingGroup: added parameter DeletionProtection.
    * Modified cmdlet Update-ASAutoScalingGroup: added parameter DeletionProtection.
  * Amazon GameLift Service
    * Modified cmdlet New-GMLScript: added parameter NodeJsVersion.

### 5.0.138 (2026-01-21 21:12Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.174.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock AgentCore Data Plane Fronting Layer
    * Modified cmdlet Start-BACBrowserSession: added parameter Extension.
  * Amazon Config
    * Modified cmdlet Write-CFGConformancePack: added parameter Tag.
  * Amazon Elastic Compute Cloud
    * Modified cmdlet Add-EC2Volume: added parameter EbsCardIndex.
  * Amazon QuickSight
    * Modified cmdlet New-QSCustomPermission: added parameters Capabilities_AmazonBedrockARSAction, Capabilities_AmazonBedrockFSAction, Capabilities_AmazonBedrockKRSAction, Capabilities_AmazonSThreeAction, Capabilities_AsanaAction, Capabilities_BambooHRAction, Capabilities_BoxAgentAction, Capabilities_CanvaAgentAction, Capabilities_ComprehendAction, Capabilities_ComprehendMedicalAction, Capabilities_ConfluenceAction, Capabilities_CreateAndUpdateAmazonBedrockARSAction, Capabilities_CreateAndUpdateAmazonBedrockFSAction, Capabilities_CreateAndUpdateAmazonBedrockKRSAction, Capabilities_CreateAndUpdateAmazonSThreeAction, Capabilities_CreateAndUpdateAsanaAction, Capabilities_CreateAndUpdateBambooHRAction, Capabilities_CreateAndUpdateBoxAgentAction, Capabilities_CreateAndUpdateCanvaAgentAction, Capabilities_CreateAndUpdateComprehendAction, Capabilities_CreateAndUpdateComprehendMedicalAction, Capabilities_CreateAndUpdateConfluenceAction, Capabilities_CreateAndUpdateFactSetAction, Capabilities_CreateAndUpdateGenericHTTPAction, Capabilities_CreateAndUpdateGithubAction, Capabilities_CreateAndUpdateGoogleCalendarAction, Capabilities_CreateAndUpdateHubspotAction, Capabilities_CreateAndUpdateHuggingFaceAction, Capabilities_CreateAndUpdateIntercomAction, Capabilities_CreateAndUpdateJiraAction, Capabilities_CreateAndUpdateLinearAction, Capabilities_CreateAndUpdateMCPAction, Capabilities_CreateAndUpdateMondayAction, Capabilities_CreateAndUpdateMSExchangeAction, Capabilities_CreateAndUpdateMSTeamsAction, Capabilities_CreateAndUpdateNewRelicAction, Capabilities_CreateAndUpdateNotionAction, Capabilities_CreateAndUpdateOneDriveAction, Capabilities_CreateAndUpdateOpenAPIAction, Capabilities_CreateAndUpdatePagerDutyAction, Capabilities_CreateAndUpdateSalesforceAction, Capabilities_CreateAndUpdateSandPGlobalEnergyAction, Capabilities_CreateAndUpdateSandPGMIAction, Capabilities_CreateAndUpdateSAPBillOfMaterialAction, Capabilities_CreateAndUpdateSAPBusinessPartnerAction, Capabilities_CreateAndUpdateSAPMaterialStockAction, Capabilities_CreateAndUpdateSAPPhysicalInventoryAction, Capabilities_CreateAndUpdateSAPProductMasterDataAction, Capabilities_CreateAndUpdateServiceNowAction, Capabilities_CreateAndUpdateSharePointAction, Capabilities_CreateAndUpdateSlackAction, Capabilities_CreateAndUpdateSmartsheetAction, Capabilities_CreateAndUpdateTextractAction, Capabilities_CreateAndUpdateZendeskAction, Capabilities_FactSetAction, Capabilities_GenericHTTPAction, Capabilities_GithubAction, Capabilities_GoogleCalendarAction, Capabilities_HubspotAction, Capabilities_HuggingFaceAction, Capabilities_IntercomAction, Capabilities_JiraAction, Capabilities_LinearAction, Capabilities_MCPAction, Capabilities_MondayAction, Capabilities_MSExchangeAction, Capabilities_MSTeamsAction, Capabilities_NewRelicAction, Capabilities_NotionAction, Capabilities_OneDriveAction, Capabilities_OpenAPIAction, Capabilities_PagerDutyAction, Capabilities_SalesforceAction, Capabilities_SandPGlobalEnergyAction, Capabilities_SandPGMIAction, Capabilities_SAPBillOfMaterialAction, Capabilities_SAPBusinessPartnerAction, Capabilities_SAPMaterialStockAction, Capabilities_SAPPhysicalInventoryAction, Capabilities_SAPProductMasterDataAction, Capabilities_ServiceNowAction, Capabilities_ShareAmazonBedrockARSAction, Capabilities_ShareAmazonBedrockFSAction, Capabilities_ShareAmazonBedrockKRSAction, Capabilities_ShareAmazonSThreeAction, Capabilities_ShareAsanaAction, Capabilities_ShareBambooHRAction, Capabilities_ShareBoxAgentAction, Capabilities_ShareCanvaAgentAction, Capabilities_ShareComprehendAction, Capabilities_ShareComprehendMedicalAction, Capabilities_ShareConfluenceAction, Capabilities_ShareFactSetAction, Capabilities_ShareGenericHTTPAction, Capabilities_ShareGithubAction, Capabilities_ShareGoogleCalendarAction, Capabilities_ShareHubspotAction, Capabilities_ShareHuggingFaceAction, Capabilities_ShareIntercomAction, Capabilities_ShareJiraAction, Capabilities_ShareLinearAction, Capabilities_ShareMCPAction, Capabilities_ShareMondayAction, Capabilities_ShareMSExchangeAction, Capabilities_ShareMSTeamsAction, Capabilities_ShareNewRelicAction, Capabilities_ShareNotionAction, Capabilities_ShareOneDriveAction, Capabilities_ShareOpenAPIAction, Capabilities_SharePagerDutyAction, Capabilities_SharePointAction, Capabilities_ShareSalesforceAction, Capabilities_ShareSandPGlobalEnergyAction, Capabilities_ShareSandPGMIAction, Capabilities_ShareSAPBillOfMaterialAction, Capabilities_ShareSAPBusinessPartnerAction, Capabilities_ShareSAPMaterialStockAction, Capabilities_ShareSAPPhysicalInventoryAction, Capabilities_ShareSAPProductMasterDataAction, Capabilities_ShareServiceNowAction, Capabilities_ShareSharePointAction, Capabilities_ShareSlackAction, Capabilities_ShareSmartsheetAction, Capabilities_ShareTextractAction, Capabilities_ShareZendeskAction, Capabilities_SlackAction, Capabilities_SmartsheetAction, Capabilities_TextractAction, Capabilities_UseAmazonBedrockARSAction, Capabilities_UseAmazonBedrockFSAction, Capabilities_UseAmazonBedrockKRSAction, Capabilities_UseAmazonSThreeAction, Capabilities_UseAsanaAction, Capabilities_UseBambooHRAction, Capabilities_UseBoxAgentAction, Capabilities_UseCanvaAgentAction, Capabilities_UseComprehendAction, Capabilities_UseComprehendMedicalAction, Capabilities_UseConfluenceAction, Capabilities_UseFactSetAction, Capabilities_UseGenericHTTPAction, Capabilities_UseGithubAction, Capabilities_UseGoogleCalendarAction, Capabilities_UseHubspotAction, Capabilities_UseHuggingFaceAction, Capabilities_UseIntercomAction, Capabilities_UseJiraAction, Capabilities_UseLinearAction, Capabilities_UseMCPAction, Capabilities_UseMondayAction, Capabilities_UseMSExchangeAction, Capabilities_UseMSTeamsAction, Capabilities_UseNewRelicAction, Capabilities_UseNotionAction, Capabilities_UseOneDriveAction, Capabilities_UseOpenAPIAction, Capabilities_UsePagerDutyAction, Capabilities_UseSalesforceAction, Capabilities_UseSandPGlobalEnergyAction, Capabilities_UseSandPGMIAction, Capabilities_UseSAPBillOfMaterialAction, Capabilities_UseSAPBusinessPartnerAction, Capabilities_UseSAPMaterialStockAction, Capabilities_UseSAPPhysicalInventoryAction, Capabilities_UseSAPProductMasterDataAction, Capabilities_UseServiceNowAction, Capabilities_UseSharePointAction, Capabilities_UseSlackAction, Capabilities_UseSmartsheetAction, Capabilities_UseTextractAction, Capabilities_UseZendeskAction and Capabilities_ZendeskAction.
    * Modified cmdlet Update-QSCustomPermission: added parameters Capabilities_AmazonBedrockARSAction, Capabilities_AmazonBedrockFSAction, Capabilities_AmazonBedrockKRSAction, Capabilities_AmazonSThreeAction, Capabilities_AsanaAction, Capabilities_BambooHRAction, Capabilities_BoxAgentAction, Capabilities_CanvaAgentAction, Capabilities_ComprehendAction, Capabilities_ComprehendMedicalAction, Capabilities_ConfluenceAction, Capabilities_CreateAndUpdateAmazonBedrockARSAction, Capabilities_CreateAndUpdateAmazonBedrockFSAction, Capabilities_CreateAndUpdateAmazonBedrockKRSAction, Capabilities_CreateAndUpdateAmazonSThreeAction, Capabilities_CreateAndUpdateAsanaAction, Capabilities_CreateAndUpdateBambooHRAction, Capabilities_CreateAndUpdateBoxAgentAction, Capabilities_CreateAndUpdateCanvaAgentAction, Capabilities_CreateAndUpdateComprehendAction, Capabilities_CreateAndUpdateComprehendMedicalAction, Capabilities_CreateAndUpdateConfluenceAction, Capabilities_CreateAndUpdateFactSetAction, Capabilities_CreateAndUpdateGenericHTTPAction, Capabilities_CreateAndUpdateGithubAction, Capabilities_CreateAndUpdateGoogleCalendarAction, Capabilities_CreateAndUpdateHubspotAction, Capabilities_CreateAndUpdateHuggingFaceAction, Capabilities_CreateAndUpdateIntercomAction, Capabilities_CreateAndUpdateJiraAction, Capabilities_CreateAndUpdateLinearAction, Capabilities_CreateAndUpdateMCPAction, Capabilities_CreateAndUpdateMondayAction, Capabilities_CreateAndUpdateMSExchangeAction, Capabilities_CreateAndUpdateMSTeamsAction, Capabilities_CreateAndUpdateNewRelicAction, Capabilities_CreateAndUpdateNotionAction, Capabilities_CreateAndUpdateOneDriveAction, Capabilities_CreateAndUpdateOpenAPIAction, Capabilities_CreateAndUpdatePagerDutyAction, Capabilities_CreateAndUpdateSalesforceAction, Capabilities_CreateAndUpdateSandPGlobalEnergyAction, Capabilities_CreateAndUpdateSandPGMIAction, Capabilities_CreateAndUpdateSAPBillOfMaterialAction, Capabilities_CreateAndUpdateSAPBusinessPartnerAction, Capabilities_CreateAndUpdateSAPMaterialStockAction, Capabilities_CreateAndUpdateSAPPhysicalInventoryAction, Capabilities_CreateAndUpdateSAPProductMasterDataAction, Capabilities_CreateAndUpdateServiceNowAction, Capabilities_CreateAndUpdateSharePointAction, Capabilities_CreateAndUpdateSlackAction, Capabilities_CreateAndUpdateSmartsheetAction, Capabilities_CreateAndUpdateTextractAction, Capabilities_CreateAndUpdateZendeskAction, Capabilities_FactSetAction, Capabilities_GenericHTTPAction, Capabilities_GithubAction, Capabilities_GoogleCalendarAction, Capabilities_HubspotAction, Capabilities_HuggingFaceAction, Capabilities_IntercomAction, Capabilities_JiraAction, Capabilities_LinearAction, Capabilities_MCPAction, Capabilities_MondayAction, Capabilities_MSExchangeAction, Capabilities_MSTeamsAction, Capabilities_NewRelicAction, Capabilities_NotionAction, Capabilities_OneDriveAction, Capabilities_OpenAPIAction, Capabilities_PagerDutyAction, Capabilities_SalesforceAction, Capabilities_SandPGlobalEnergyAction, Capabilities_SandPGMIAction, Capabilities_SAPBillOfMaterialAction, Capabilities_SAPBusinessPartnerAction, Capabilities_SAPMaterialStockAction, Capabilities_SAPPhysicalInventoryAction, Capabilities_SAPProductMasterDataAction, Capabilities_ServiceNowAction, Capabilities_ShareAmazonBedrockARSAction, Capabilities_ShareAmazonBedrockFSAction, Capabilities_ShareAmazonBedrockKRSAction, Capabilities_ShareAmazonSThreeAction, Capabilities_ShareAsanaAction, Capabilities_ShareBambooHRAction, Capabilities_ShareBoxAgentAction, Capabilities_ShareCanvaAgentAction, Capabilities_ShareComprehendAction, Capabilities_ShareComprehendMedicalAction, Capabilities_ShareConfluenceAction, Capabilities_ShareFactSetAction, Capabilities_ShareGenericHTTPAction, Capabilities_ShareGithubAction, Capabilities_ShareGoogleCalendarAction, Capabilities_ShareHubspotAction, Capabilities_ShareHuggingFaceAction, Capabilities_ShareIntercomAction, Capabilities_ShareJiraAction, Capabilities_ShareLinearAction, Capabilities_ShareMCPAction, Capabilities_ShareMondayAction, Capabilities_ShareMSExchangeAction, Capabilities_ShareMSTeamsAction, Capabilities_ShareNewRelicAction, Capabilities_ShareNotionAction, Capabilities_ShareOneDriveAction, Capabilities_ShareOpenAPIAction, Capabilities_SharePagerDutyAction, Capabilities_SharePointAction, Capabilities_ShareSalesforceAction, Capabilities_ShareSandPGlobalEnergyAction, Capabilities_ShareSandPGMIAction, Capabilities_ShareSAPBillOfMaterialAction, Capabilities_ShareSAPBusinessPartnerAction, Capabilities_ShareSAPMaterialStockAction, Capabilities_ShareSAPPhysicalInventoryAction, Capabilities_ShareSAPProductMasterDataAction, Capabilities_ShareServiceNowAction, Capabilities_ShareSharePointAction, Capabilities_ShareSlackAction, Capabilities_ShareSmartsheetAction, Capabilities_ShareTextractAction, Capabilities_ShareZendeskAction, Capabilities_SlackAction, Capabilities_SmartsheetAction, Capabilities_TextractAction, Capabilities_UseAmazonBedrockARSAction, Capabilities_UseAmazonBedrockFSAction, Capabilities_UseAmazonBedrockKRSAction, Capabilities_UseAmazonSThreeAction, Capabilities_UseAsanaAction, Capabilities_UseBambooHRAction, Capabilities_UseBoxAgentAction, Capabilities_UseCanvaAgentAction, Capabilities_UseComprehendAction, Capabilities_UseComprehendMedicalAction, Capabilities_UseConfluenceAction, Capabilities_UseFactSetAction, Capabilities_UseGenericHTTPAction, Capabilities_UseGithubAction, Capabilities_UseGoogleCalendarAction, Capabilities_UseHubspotAction, Capabilities_UseHuggingFaceAction, Capabilities_UseIntercomAction, Capabilities_UseJiraAction, Capabilities_UseLinearAction, Capabilities_UseMCPAction, Capabilities_UseMondayAction, Capabilities_UseMSExchangeAction, Capabilities_UseMSTeamsAction, Capabilities_UseNewRelicAction, Capabilities_UseNotionAction, Capabilities_UseOneDriveAction, Capabilities_UseOpenAPIAction, Capabilities_UsePagerDutyAction, Capabilities_UseSalesforceAction, Capabilities_UseSandPGlobalEnergyAction, Capabilities_UseSandPGMIAction, Capabilities_UseSAPBillOfMaterialAction, Capabilities_UseSAPBusinessPartnerAction, Capabilities_UseSAPMaterialStockAction, Capabilities_UseSAPPhysicalInventoryAction, Capabilities_UseSAPProductMasterDataAction, Capabilities_UseServiceNowAction, Capabilities_UseSharePointAction, Capabilities_UseSlackAction, Capabilities_UseSmartsheetAction, Capabilities_UseTextractAction, Capabilities_UseZendeskAction and Capabilities_ZendeskAction.

### 5.0.137 (2026-01-20 21:40Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.173.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Auto Scaling
    * Modified cmdlet Get-ASScalingActivity: added parameter Filter.
  * Amazon Keyspaces
    * Modified cmdlet New-KSTable: added parameters WarmThroughputSpecification_ReadUnitsPerSecond and WarmThroughputSpecification_WriteUnitsPerSecond.
    * Modified cmdlet Update-KSTable: added parameters WarmThroughputSpecification_ReadUnitsPerSecond and WarmThroughputSpecification_WriteUnitsPerSecond.
  * Amazon Verified Permissions
    * Modified cmdlet New-AVPPolicyStore: added parameters EncryptionSettings_Default, EncryptionSettings_KmsEncryptionSettings_EncryptionContext and EncryptionSettings_KmsEncryptionSettings_Key.
  * Amazon Workspaces Instances
    * Modified cmdlet Get-WKSIInstanceTypeList: added parameters InstanceConfigurationFilter_BillingMode, InstanceConfigurationFilter_PlatformType and InstanceConfigurationFilter_Tenancy.
    * Modified cmdlet New-WKSIWorkspaceInstance: added parameter BillingConfiguration_BillingMode.

### 5.0.136 (2026-01-16 21:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.172.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Modified cmdlet New-CONNEvaluationForm: added parameters ReviewConfiguration_EligibilityDay and ReviewConfiguration_ReviewNotificationRecipient.
    * Modified cmdlet Update-CONNEvaluationForm: added parameters ReviewConfiguration_EligibilityDay and ReviewConfiguration_ReviewNotificationRecipient.
  * Amazon DataZone
    * Modified cmdlet Search-DZListing: added parameters Filters_Filter_IntValue and Filters_Filter_Operator.
    * Modified cmdlet Search-DZResource: added parameters Filters_Filter_IntValue and Filters_Filter_Operator.
    * Modified cmdlet Search-DZType: added parameters Filters_Filter_IntValue and Filters_Filter_Operator.
  * Amazon Launch Wizard
    * Added cmdlet Get-LWIZDeploymentPatternVersion leveraging the GetDeploymentPatternVersion service API.
    * Added cmdlet Get-LWIZDeploymentPatternVersionList leveraging the ListDeploymentPatternVersions service API.
    * Added cmdlet Update-LWIZDeployment leveraging the UpdateDeployment service API.

### 5.0.135 (2026-01-15 21:16Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.171.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon AWSDeadlineCloud
    * Modified cmdlet New-ADCBudget: added parameter Tag.
  * Amazon Clean Rooms Service
    * Modified cmdlet Start-CRSProtectedJob: added parameter JobParameters_Parameter.
  * Amazon EC2 Container Service
    * Modified cmdlet New-ECSCapacityProvider: added parameter ManagedInstancesProvider_InstanceLaunchTemplate_FipsEnabled.
  * Amazon Elastic VMware Service
    * Added cmdlet Get-EVSVersion leveraging the GetVersions service API.
    * Modified cmdlet New-EVSEnvironmentHost: added parameter EsxVersion.
  * Amazon Lake Formation
    * Added cmdlet Get-LKFTemporaryDataLocationCredential leveraging the GetTemporaryDataLocationCredentials service API.
    * Modified cmdlet Register-LKFResource: added parameter ExpectedResourceOwnerAccount.
    * Modified cmdlet Update-LKFResource: added parameter ExpectedResourceOwnerAccount.
  * Amazon OpenSearch Serverless
    * Added cmdlet Get-OSSCollectionGroup leveraging the BatchGetCollectionGroup service API.
    * Added cmdlet Get-OSSCollectionGroupList leveraging the ListCollectionGroups service API.
    * Added cmdlet New-OSSCollectionGroup leveraging the CreateCollectionGroup service API.
    * Added cmdlet Remove-OSSCollectionGroup leveraging the DeleteCollectionGroup service API.
    * Added cmdlet Update-OSSCollectionGroup leveraging the UpdateCollectionGroup service API.
    * Modified cmdlet Get-OSSCollectionList: added parameter CollectionFilters_CollectionGroupName.
    * Modified cmdlet New-OSSCollection: added parameters CollectionGroupName, EncryptionConfig_AWSOwnedKey and EncryptionConfig_KmsKeyArn.
  * Amazon Q Connect
    * [Breaking Change] Modified cmdlet New-QCAIPrompt: removed parameters TextAIPromptInferenceConfiguration_MaxTokensToSample, TextAIPromptInferenceConfiguration_Temperature, TextAIPromptInferenceConfiguration_TopK and TextAIPromptInferenceConfiguration_TopP; added parameters InferenceConfiguration_MaxTokensToSample, InferenceConfiguration_Temperature, InferenceConfiguration_TopK and InferenceConfiguration_TopP.
    * [Breaking Change] Modified cmdlet Update-QCAIPrompt: removed parameters TextAIPromptInferenceConfiguration_MaxTokensToSample, TextAIPromptInferenceConfiguration_Temperature, TextAIPromptInferenceConfiguration_TopK and TextAIPromptInferenceConfiguration_TopP; added parameters InferenceConfiguration_MaxTokensToSample, InferenceConfiguration_Temperature, InferenceConfiguration_TopK and InferenceConfiguration_TopP.
  * Amazon Simple Storage Service (S3)
    * Modified cmdlet Get-S3Bucket: added parameter NoAutoIteration.
    * Modified cmdlet Get-S3DirectoryBucket: added parameter NoAutoIteration.
    * Modified cmdlet Get-S3Version: added parameter NoAutoIteration.

### 5.0.134 (2026-01-14 21:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.170.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Connect Service
    * Added cmdlet Add-CONNHoursOfOperation leveraging the AssociateHoursOfOperations service API.
    * Added cmdlet Get-CONNChildHoursOfOperationList leveraging the ListChildHoursOfOperations service API.
    * Added cmdlet Unregister-CONNHoursOfOperation leveraging the DisassociateHoursOfOperations service API.
    * Modified cmdlet New-CONNHoursOfOperation: added parameter ParentHoursOfOperationConfig.
    * Modified cmdlet New-CONNHoursOfOperationOverride: added parameters OverrideType, RecurrenceConfig_RecurrencePattern_ByMonth, RecurrenceConfig_RecurrencePattern_ByMonthDay, RecurrenceConfig_RecurrencePattern_ByWeekdayOccurrence, RecurrenceConfig_RecurrencePattern_Frequency and RecurrenceConfig_RecurrencePattern_Interval.
    * Modified cmdlet Update-CONNHoursOfOperationOverride: added parameters OverrideType, RecurrenceConfig_RecurrencePattern_ByMonth, RecurrenceConfig_RecurrencePattern_ByMonthDay, RecurrenceConfig_RecurrencePattern_ByWeekdayOccurrence, RecurrenceConfig_RecurrencePattern_Frequency and RecurrenceConfig_RecurrencePattern_Interval.
  * Amazon End User Messaging Social
    * Modified cmdlet Update-SOCIALWhatsAppMessageTemplate: added parameters CtaUrlLinkTrackingOptedOut and ParameterFormat.
  * Amazon Redshift
    * Modified cmdlet Edit-RSCluster: added parameter ExtraComputeForAutomaticOptimization.
    * Modified cmdlet New-RSCluster: added parameter ExtraComputeForAutomaticOptimization.
  * Amazon Redshift Serverless
    * Modified cmdlet New-RSSWorkgroup: added parameter ExtraComputeForAutomaticOptimization.
    * Modified cmdlet Update-RSSWorkgroup: added parameter ExtraComputeForAutomaticOptimization.

### 5.0.133 (2026-01-13 21:13Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.169.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon DataZone
    * Modified cmdlet Get-DZSubscriptionGrantList: added parameter OwningIamPrincipalArn.
    * Modified cmdlet Get-DZSubscriptionList: added parameter OwningIamPrincipalArn.
    * Modified cmdlet Get-DZSubscriptionRequestList: added parameter OwningIamPrincipalArn.
    * Modified cmdlet New-DZSubscriptionTarget: added parameter SubscriptionGrantCreationMode.
    * Modified cmdlet Update-DZSubscriptionTarget: added parameter SubscriptionGrantCreationMode.

### 5.0.132 (2026-01-12 21:07Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.168.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Billing
    * Modified cmdlet New-AWSBBillingView: added parameters DataFilterExpression_CostCategories_Key and DataFilterExpression_CostCategories_Value.
    * Modified cmdlet Update-AWSBBillingView: added parameters DataFilterExpression_CostCategories_Key and DataFilterExpression_CostCategories_Value.
  * Amazon Managed integrations for AWS IoT Device Management
    * Modified cmdlet New-IOTMIManagedThing: added parameters WiFiSimpleSetupConfiguration_EnableAsProvisionee, WiFiSimpleSetupConfiguration_EnableAsProvisioner and WiFiSimpleSetupConfiguration_TimeoutInMinute.
    * Modified cmdlet Start-IOTMIDeviceDiscovery: added parameters EndDeviceIdentifier and Protocol.
    * Modified cmdlet Update-IOTMIManagedThing: added parameters WiFiSimpleSetupConfiguration_EnableAsProvisionee, WiFiSimpleSetupConfiguration_EnableAsProvisioner and WiFiSimpleSetupConfiguration_TimeoutInMinute.
  * Amazon Simple Storage Service (S3)
    * Modified cmdlet Write-S3BucketWebsite: added parameter ContentMD5.

### 5.0.131 (2026-01-09 21:06Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.167.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Bedrock Agent Core Control Plane Fronting Layer
    * Modified cmdlet Get-BACCMemory: added parameter View.
  * Amazon Glue
    * Added cmdlet Get-GLUEMaterializedViewRefreshTaskRun leveraging the GetMaterializedViewRefreshTaskRun service API.
    * Added cmdlet Get-GLUEMaterializedViewRefreshTaskRunList leveraging the ListMaterializedViewRefreshTaskRuns service API.
    * Added cmdlet Start-GLUEMaterializedViewRefreshTaskRun leveraging the StartMaterializedViewRefreshTaskRun service API.
    * Added cmdlet Stop-GLUEMaterializedViewRefreshTaskRun leveraging the StopMaterializedViewRefreshTaskRun service API.
  * Amazon Simple Storage Service (S3)
    * Modified cmdlet Write-S3BucketLogging: added parameter ContentMD5.

### 5.0.130 (2026-01-07 21:04Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.166.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.

### 5.0.129 (2026-01-06 21:03Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.165.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon EMR Serverless
    * Modified cmdlet New-EMRServerlessApplication: added parameters DiskEncryptionConfiguration_EncryptionContext and DiskEncryptionConfiguration_EncryptionKeyArn.
    * Modified cmdlet Start-EMRServerlessJobRun: added parameters ConfigurationOverrides_DiskEncryptionConfiguration_EncryptionContext and ConfigurationOverrides_DiskEncryptionConfiguration_EncryptionKeyArn.
    * Modified cmdlet Update-EMRServerlessApplication: added parameters DiskEncryptionConfiguration_EncryptionContext and DiskEncryptionConfiguration_EncryptionKeyArn.

### 5.0.128 (2026-01-05 21:14Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.164.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon CleanRoomsML
    * Modified cmdlet New-CRMLMLInputChannel: added parameter InputChannel_DataSource_ProtectedQueryInputParameters_ComputeConfiguration_Worker_Properties_Spark.
    * Modified cmdlet Start-CRMLAudienceGenerationJob: added parameter SeedAudience_SqlComputeConfiguration_Worker_Properties_Spark.

### 5.0.127 (2026-01-02 21:15Z)
  * AWS Tools for PowerShell now use AWS .NET SDK 4.0.163.0 and leverage its new features and improvements. Please find a description of the changes at https://github.com/aws/aws-sdk-net/blob/main/changelogs/SDK.CHANGELOG.ALL.md.
  * Amazon Clean Rooms Service
    * Modified cmdlet New-CRSCollaboration: added parameter IsMetricsEnabled.
    * Modified cmdlet New-CRSMembership: added parameter IsMetricsEnabled.
  * Amazon Identity Store
    * Modified cmdlet New-IDSUser: added parameter Role.

