#
# Module manifest for module 'AWS.Tools.Connect'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.Connect.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = 'e8d44f59-ca47-4a78-a33e-3f2a1313bb1f'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The Connect module of AWS Tools for PowerShell lets developers and administrators manage Amazon Connect Service from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
The module AWS.Tools.Installer (https://www.powershellgallery.com/packages/AWS.Tools.Installer/) makes it easier to install, update and uninstall the AWS.Tools modules.
This version of AWS Tools for PowerShell is compatible with Windows PowerShell 5.1+ and PowerShell Core 6+ on Windows, Linux and macOS. When running on Windows PowerShell, .NET Framework 4.7.2 or newer is required. Alternative modules AWSPowerShell.NetCore and AWSPowerShell, provide support for all AWS services from a single module and also support older versions of Windows PowerShell and .NET Framework.'

    # Minimum version of the PowerShell engine required by this module
    PowerShellVersion = '5.1'

    # Name of the PowerShell host required by this module
    PowerShellHostName = ''



    # Minimum version of the PowerShell host required by this module
    PowerShellHostVersion = ''

    # Minimum version of the .NET Framework required by this module
    DotNetFrameworkVersion = '4.7.2'

    # Minimum version of the common language runtime (CLR) required by this module
    CLRVersion = ''

    # Processor architecture (None, X86, Amd64, IA64) required by this module
    ProcessorArchitecture = ''

    # Modules that must be imported into the global environment prior to importing this module
    RequiredModules = @(
        @{
            ModuleName = 'AWS.Tools.Common';
            RequiredVersion = '0.0.0.0';
            Guid = 'e5b05bf3-9eee-47b2-81f2-41ddc0501b86' }    )

# Assemblies that must be loaded prior to importing this module.
    RequiredAssemblies = @(
        'AWSSDK.Connect.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.Connect.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.Connect.Completers.psm1',
        'AWS.Tools.Connect.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-CONNApprovedOrigin', 
        'Add-CONNBot', 
        'Add-CONNContactTag', 
        'Add-CONNDefaultVocabulary', 
        'Add-CONNEmailAddressAlias', 
        'Add-CONNFlow', 
        'Add-CONNHoursOfOperation', 
        'Add-CONNInstanceStorageConfig', 
        'Add-CONNLambdaFunction', 
        'Add-CONNLexBot', 
        'Add-CONNPhoneNumberContactFlow', 
        'Add-CONNQueueEmailAddress', 
        'Add-CONNQueueQuickConnect', 
        'Add-CONNResourceTag', 
        'Add-CONNSecurityKey', 
        'Add-CONNSecurityProfile', 
        'Add-CONNTrafficDistributionGroupUser', 
        'Add-CONNUserProficiency', 
        'Add-CONNWorkspace', 
        'Complete-CONNAttachedFileUpload', 
        'Copy-CONNInstance', 
        'Disable-CONNEvaluationForm', 
        'Disconnect-CONNRoutingProfileQueue', 
        'Enable-CONNEvaluationForm', 
        'Get-CONNAgentStatus', 
        'Get-CONNAgentStatusList', 
        'Get-CONNAnalyticsDashboardDetail', 
        'Get-CONNAnalyticsDashboardList', 
        'Get-CONNAnalyticsDataAssociationList', 
        'Get-CONNAnalyticsDataLakeDataSetList', 
        'Get-CONNAnalyticsWidgetDetail', 
        'Get-CONNAnalyticsWidgetList', 
        'Get-CONNApprovedOriginList', 
        'Get-CONNAssociatedContactList', 
        'Get-CONNAttachedFile', 
        'Get-CONNAttachedFilesConfigurationDetail', 
        'Get-CONNAttachedFilesConfigurationList', 
        'Get-CONNAuthenticationProfile', 
        'Get-CONNAuthenticationProfileList', 
        'Get-CONNBatchAttachedFileMetadata', 
        'Get-CONNBotList', 
        'Get-CONNChildHoursOfOperationList', 
        'Get-CONNContact', 
        'Get-CONNContactAttribute', 
        'Get-CONNContactEvaluation', 
        'Get-CONNContactEvaluationList', 
        'Get-CONNContactFlow', 
        'Get-CONNContactFlowAliasDetail', 
        'Get-CONNContactFlowAliasList', 
        'Get-CONNContactFlowList', 
        'Get-CONNContactFlowModule', 
        'Get-CONNContactFlowModuleAliasDetail', 
        'Get-CONNContactFlowModuleAliasList', 
        'Get-CONNContactFlowModuleList', 
        'Get-CONNContactFlowModuleVersionList', 
        'Get-CONNContactFlowVersionList', 
        'Get-CONNContactMetric', 
        'Get-CONNContactReferenceList', 
        'Get-CONNCrossRegionRouting', 
        'Get-CONNCurrentMetricData', 
        'Get-CONNCurrentUserData', 
        'Get-CONNDataTableAttributeDetail', 
        'Get-CONNDataTableAttributeList', 
        'Get-CONNDataTableDetail', 
        'Get-CONNDataTableList', 
        'Get-CONNDataTablePrimaryValueList', 
        'Get-CONNDataTableValueDetailBatch', 
        'Get-CONNDataTableValueEvaluation', 
        'Get-CONNDataTableValueList', 
        'Get-CONNDefaultVocabularyList', 
        'Get-CONNEffectiveHoursOfOperation', 
        'Get-CONNEmailAddress', 
        'Get-CONNEntitySecurityProfileList', 
        'Get-CONNEvaluationForm', 
        'Get-CONNEvaluationFormAIVersionList', 
        'Get-CONNEvaluationFormList', 
        'Get-CONNEvaluationFormValidation', 
        'Get-CONNEvaluationFormVersionList', 
        'Get-CONNExtractionDefinitionDetail', 
        'Get-CONNExtractionDefinitionList', 
        'Get-CONNFederationToken', 
        'Get-CONNFlowAssociation', 
        'Get-CONNFlowAssociationBatch', 
        'Get-CONNFlowAssociationList', 
        'Get-CONNHoursOfOperation', 
        'Get-CONNHoursOfOperationList', 
        'Get-CONNHoursOfOperationOverride', 
        'Get-CONNHoursOfOperationOverrideList', 
        'Get-CONNInstance', 
        'Get-CONNInstanceAttribute', 
        'Get-CONNInstanceAttributeList', 
        'Get-CONNInstanceList', 
        'Get-CONNInstanceStorageConfig', 
        'Get-CONNInstanceStorageConfigList', 
        'Get-CONNIntegrationAssociationList', 
        'Get-CONNLambdaFunctionList', 
        'Get-CONNLexBotList', 
        'Get-CONNMetricData', 
        'Get-CONNMetricDataV2', 
        'Get-CONNMetricDetail', 
        'Get-CONNMetricList', 
        'Get-CONNNotification', 
        'Get-CONNNotificationList', 
        'Get-CONNPhoneNumber', 
        'Get-CONNPhoneNumberList', 
        'Get-CONNPhoneNumbersV2List', 
        'Get-CONNPredefinedAttribute', 
        'Get-CONNPredefinedAttributeList', 
        'Get-CONNPrompt', 
        'Get-CONNPromptFile', 
        'Get-CONNPromptList', 
        'Get-CONNQueue', 
        'Get-CONNQueueEmailAddressList', 
        'Get-CONNQueueList', 
        'Get-CONNQueueQuickConnectList', 
        'Get-CONNQuickConnect', 
        'Get-CONNQuickConnectList', 
        'Get-CONNRealtimeContactAnalysisSegmentsV2List', 
        'Get-CONNReplicationFindingList', 
        'Get-CONNResourceTag', 
        'Get-CONNRoutingProfile', 
        'Get-CONNRoutingProfileList', 
        'Get-CONNRoutingProfileManualAssignmentQueueList', 
        'Get-CONNRoutingProfileQueueList', 
        'Get-CONNRule', 
        'Get-CONNRuleList', 
        'Get-CONNSecurityKeyList', 
        'Get-CONNSecurityProfile', 
        'Get-CONNSecurityProfileAIAgentList', 
        'Get-CONNSecurityProfileApplicationList', 
        'Get-CONNSecurityProfileFlowModuleList', 
        'Get-CONNSecurityProfileList', 
        'Get-CONNSecurityProfilePermissionList', 
        'Get-CONNTaskTemplate', 
        'Get-CONNTaskTemplateList', 
        'Get-CONNTestCaseDetail', 
        'Get-CONNTestCaseExecutionList', 
        'Get-CONNTestCaseExecutionRecordList', 
        'Get-CONNTestCaseExecutionSummary', 
        'Get-CONNTestCaseList', 
        'Get-CONNTrafficDistribution', 
        'Get-CONNTrafficDistributionGroup', 
        'Get-CONNTrafficDistributionGroupList', 
        'Get-CONNTrafficDistributionGroupUserList', 
        'Get-CONNUseCaseList', 
        'Get-CONNUser', 
        'Get-CONNUserHierarchyGroup', 
        'Get-CONNUserHierarchyGroupList', 
        'Get-CONNUserHierarchyStructure', 
        'Get-CONNUserList', 
        'Get-CONNUserNotificationList', 
        'Get-CONNUserProficiencyList', 
        'Get-CONNView', 
        'Get-CONNViewList', 
        'Get-CONNViewVersionList', 
        'Get-CONNVocabulary', 
        'Get-CONNWorkspaceDetail', 
        'Get-CONNWorkspaceList', 
        'Get-CONNWorkspaceMediaList', 
        'Get-CONNWorkspacePageList', 
        'Import-CONNPhoneNumber', 
        'Import-CONNWorkspaceMedia', 
        'Invoke-CONNPauseContact', 
        'Invoke-CONNResumeContact', 
        'Join-CONNContactWithUser', 
        'Join-CONNRoutingProfileQueue', 
        'Move-CONNContact', 
        'New-CONNAgentStatus', 
        'New-CONNAnalyticsDashboard', 
        'New-CONNAnalyticsWidget', 
        'New-CONNAttachedFile', 
        'New-CONNAuthCode', 
        'New-CONNContact', 
        'New-CONNContactFlow', 
        'New-CONNContactFlowAlias', 
        'New-CONNContactFlowModule', 
        'New-CONNContactFlowModuleAlias', 
        'New-CONNContactFlowModuleVersion', 
        'New-CONNContactFlowVersion', 
        'New-CONNDataTable', 
        'New-CONNDataTableAttribute', 
        'New-CONNDataTableValueBatch', 
        'New-CONNEmailAddress', 
        'New-CONNEvaluationForm', 
        'New-CONNExtractionDefinition', 
        'New-CONNHoursOfOperation', 
        'New-CONNHoursOfOperationOverride', 
        'New-CONNInstance', 
        'New-CONNIntegrationAssociation', 
        'New-CONNMetric', 
        'New-CONNNotification', 
        'New-CONNParticipant', 
        'New-CONNPersistentContactAssociation', 
        'New-CONNPredefinedAttribute', 
        'New-CONNPrompt', 
        'New-CONNPushNotificationRegistration', 
        'New-CONNQueue', 
        'New-CONNQuickConnect', 
        'New-CONNRoutingProfile', 
        'New-CONNRule', 
        'New-CONNSecurityProfile', 
        'New-CONNTaskTemplate', 
        'New-CONNTestCase', 
        'New-CONNTrafficDistributionGroup', 
        'New-CONNUseCase', 
        'New-CONNUser', 
        'New-CONNUserHierarchyGroup', 
        'New-CONNView', 
        'New-CONNViewVersion', 
        'New-CONNVocabulary', 
        'New-CONNWorkspace', 
        'New-CONNWorkspacePage', 
        'Register-CONNAnalyticsDataSet', 
        'Register-CONNBatchAnalyticsDataSet', 
        'Remove-CONNAllEntitySession', 
        'Remove-CONNAnalyticsDashboard', 
        'Remove-CONNAnalyticsWidget', 
        'Remove-CONNApprovedOrigin', 
        'Remove-CONNAttachedFile', 
        'Remove-CONNBot', 
        'Remove-CONNContactData', 
        'Remove-CONNContactEvaluation', 
        'Remove-CONNContactFlow', 
        'Remove-CONNContactFlowAlias', 
        'Remove-CONNContactFlowModule', 
        'Remove-CONNContactFlowModuleAlias', 
        'Remove-CONNContactFlowModuleVersion', 
        'Remove-CONNContactFlowVersion', 
        'Remove-CONNContactTag', 
        'Remove-CONNDataTable', 
        'Remove-CONNDataTableAttribute', 
        'Remove-CONNDataTableValueBatch', 
        'Remove-CONNEmailAddress', 
        'Remove-CONNEmailAddressAlias', 
        'Remove-CONNEvaluationForm', 
        'Remove-CONNExtractionDefinition', 
        'Remove-CONNFlow', 
        'Remove-CONNHoursOfOperation', 
        'Remove-CONNHoursOfOperationOverride', 
        'Remove-CONNInstance', 
        'Remove-CONNInstanceStorageConfig', 
        'Remove-CONNIntegrationAssociation', 
        'Remove-CONNLambdaFunction', 
        'Remove-CONNLexBot', 
        'Remove-CONNMetric', 
        'Remove-CONNNotification', 
        'Remove-CONNPhoneNumber', 
        'Remove-CONNPhoneNumberContactFlow', 
        'Remove-CONNPredefinedAttribute', 
        'Remove-CONNPrompt', 
        'Remove-CONNPushNotificationRegistration', 
        'Remove-CONNQueue', 
        'Remove-CONNQueueEmailAddress', 
        'Remove-CONNQueueQuickConnect', 
        'Remove-CONNQuickConnect', 
        'Remove-CONNResourceTag', 
        'Remove-CONNRoutingProfile', 
        'Remove-CONNRule', 
        'Remove-CONNSecurityKey', 
        'Remove-CONNSecurityProfile', 
        'Remove-CONNSession', 
        'Remove-CONNTaskTemplate', 
        'Remove-CONNTestCase', 
        'Remove-CONNTrafficDistributionGroup', 
        'Remove-CONNTrafficDistributionGroupUser', 
        'Remove-CONNUseCase', 
        'Remove-CONNUser', 
        'Remove-CONNUserHierarchyGroup', 
        'Remove-CONNUserProficiency', 
        'Remove-CONNView', 
        'Remove-CONNViewVersion', 
        'Remove-CONNVocabulary', 
        'Remove-CONNWorkspace', 
        'Remove-CONNWorkspaceMedia', 
        'Remove-CONNWorkspacePage', 
        'Request-CONNPhoneNumber', 
        'Resume-CONNContactRecording', 
        'Search-CONNAgentStatus', 
        'Search-CONNAnalyticsDashboard', 
        'Search-CONNAnalyticsWidget', 
        'Search-CONNAvailablePhoneNumber', 
        'Search-CONNContact', 
        'Search-CONNContactEvaluation', 
        'Search-CONNContactFlow', 
        'Search-CONNContactFlowModule', 
        'Search-CONNDataTable', 
        'Search-CONNEmailAddress', 
        'Search-CONNEvaluationForm', 
        'Search-CONNHoursOfOperation', 
        'Search-CONNHoursOfOperationOverride', 
        'Search-CONNMetric', 
        'Search-CONNNotification', 
        'Search-CONNPredefinedAttribute', 
        'Search-CONNPrompt', 
        'Search-CONNQueue', 
        'Search-CONNQuickConnect', 
        'Search-CONNResourceTag', 
        'Search-CONNRoutingProfile', 
        'Search-CONNRule', 
        'Search-CONNSecurityProfile', 
        'Search-CONNTaskTemplate', 
        'Search-CONNTestCase', 
        'Search-CONNUser', 
        'Search-CONNUserHierarchyGroup', 
        'Search-CONNView', 
        'Search-CONNVocabulary', 
        'Search-CONNWorkspace', 
        'Search-CONNWorkspaceAssociation', 
        'Send-CONNChatIntegrationEvent', 
        'Send-CONNOutboundEmail', 
        'Send-CONNOutboundWebNotification', 
        'Set-CONNBatchPutContact', 
        'Start-CONNAssistantContact', 
        'Start-CONNAttachedFileUpload', 
        'Start-CONNChatContact', 
        'Start-CONNContactConversationalAnalyticsJob', 
        'Start-CONNContactEvaluation', 
        'Start-CONNContactMediaProcessing', 
        'Start-CONNContactMonitoring', 
        'Start-CONNContactRecording', 
        'Start-CONNContactStreaming', 
        'Start-CONNEmailContact', 
        'Start-CONNEvaluationFormValidation', 
        'Start-CONNOutboundChatContact', 
        'Start-CONNOutboundEmailContact', 
        'Start-CONNOutboundVoiceContact', 
        'Start-CONNScreenSharing', 
        'Start-CONNTaskContact', 
        'Start-CONNTestCaseExecution', 
        'Start-CONNWebRTCContact', 
        'Stop-CONNContact', 
        'Stop-CONNContactMediaProcessing', 
        'Stop-CONNContactRecording', 
        'Stop-CONNContactStreaming', 
        'Stop-CONNTestCaseExecution', 
        'Submit-CONNContactEvaluation', 
        'Suspend-CONNContactRecording', 
        'Unregister-CONNAnalyticsDataSet', 
        'Unregister-CONNBatchAnalyticsDataSet', 
        'Unregister-CONNHoursOfOperation', 
        'Unregister-CONNSecurityProfile', 
        'Unregister-CONNWorkspace', 
        'Update-CONNAgentStatus', 
        'Update-CONNAnalyticsDashboardContent', 
        'Update-CONNAnalyticsDashboardMetadata', 
        'Update-CONNAnalyticsWidgetContent', 
        'Update-CONNAnalyticsWidgetMetadata', 
        'Update-CONNAttachedFilesConfiguration', 
        'Update-CONNAuthenticationProfile', 
        'Update-CONNContact', 
        'Update-CONNContactAttribute', 
        'Update-CONNContactEvaluation', 
        'Update-CONNContactFlowAlias', 
        'Update-CONNContactFlowContent', 
        'Update-CONNContactFlowMetadata', 
        'Update-CONNContactFlowModuleAlias', 
        'Update-CONNContactFlowModuleContent', 
        'Update-CONNContactFlowModuleMetadata', 
        'Update-CONNContactFlowName', 
        'Update-CONNContactRoutingData', 
        'Update-CONNContactSchedule', 
        'Update-CONNContactTaskTemplate', 
        'Update-CONNCrossRegionRouting', 
        'Update-CONNDataTableAttribute', 
        'Update-CONNDataTableMetadata', 
        'Update-CONNDataTablePrimaryValue', 
        'Update-CONNDataTableValueBatch', 
        'Update-CONNEmailAddressMetadata', 
        'Update-CONNEvaluationForm', 
        'Update-CONNExtractionDefinition', 
        'Update-CONNHoursOfOperation', 
        'Update-CONNHoursOfOperationOverride', 
        'Update-CONNInstanceAttribute', 
        'Update-CONNInstanceStorageConfig', 
        'Update-CONNMetricContent', 
        'Update-CONNMetricMetadata', 
        'Update-CONNNotificationContent', 
        'Update-CONNOutboundEmailContactMessage', 
        'Update-CONNParticipantAuthentication', 
        'Update-CONNParticipantRoleConfig', 
        'Update-CONNPhoneNumber', 
        'Update-CONNPhoneNumberMetadata', 
        'Update-CONNPredefinedAttribute', 
        'Update-CONNPrompt', 
        'Update-CONNQueueHoursOfOperation', 
        'Update-CONNQueueMaxContact', 
        'Update-CONNQueueName', 
        'Update-CONNQueueOutboundCallerConfig', 
        'Update-CONNQueueOutboundEmailConfig', 
        'Update-CONNQueueStatus', 
        'Update-CONNQuickConnectConfig', 
        'Update-CONNQuickConnectName', 
        'Update-CONNRoutingProfileAgentAvailabilityTimer', 
        'Update-CONNRoutingProfileConcurrency', 
        'Update-CONNRoutingProfileDefaultOutboundQueue', 
        'Update-CONNRoutingProfileName', 
        'Update-CONNRoutingProfileQueue', 
        'Update-CONNRule', 
        'Update-CONNSecurityProfile', 
        'Update-CONNTaskTemplate', 
        'Update-CONNTestCase', 
        'Update-CONNTrafficDistribution', 
        'Update-CONNUserConfig', 
        'Update-CONNUserHierarchy', 
        'Update-CONNUserHierarchyGroupName', 
        'Update-CONNUserHierarchyStructure', 
        'Update-CONNUserIdentityInfo', 
        'Update-CONNUserNotificationStatus', 
        'Update-CONNUserPhoneConfig', 
        'Update-CONNUserProficiency', 
        'Update-CONNUserRoutingProfile', 
        'Update-CONNUserSecurityProfile', 
        'Update-CONNViewContent', 
        'Update-CONNViewMetadata', 
        'Update-CONNWorkspaceMetadata', 
        'Update-CONNWorkspacePage', 
        'Update-CONNWorkspaceTheme', 
        'Update-CONNWorkspaceVisibility', 
        'Write-CONNUserContact', 
        'Write-CONNUserStatus')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.Connect.dll-Help.xml'
    )

    # Private data to pass to the module specified in ModuleToProcess
    PrivateData = @{

        PSData = @{
            Tags = @('AWS', 'cloud', 'Windows', 'PSEdition_Desktop', 'PSEdition_Core', 'Linux', 'MacOS', 'Mac')
            LicenseUri = 'https://aws.amazon.com/apache-2-0/'
            ProjectUri = 'https://github.com/aws/aws-tools-for-powershell'
            IconUri = 'https://sdk-for-net.amazonwebservices.com/images/AWSLogo128x128.png'
            ReleaseNotes = 'https://github.com/aws/aws-tools-for-powershell/blob/main/CHANGELOG.md'
        }
    }
}
