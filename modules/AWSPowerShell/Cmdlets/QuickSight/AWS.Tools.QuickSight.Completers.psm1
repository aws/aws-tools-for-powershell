# Auto-generated argument completers for parameters of SDK ConstantClass-derived type used in cmdlets.
# Do not modify this file; it may be overwritten during version upgrades.

$psMajorVersion = $PSVersionTable.PSVersion.Major
if ($psMajorVersion -eq 2) 
{ 
	Write-Verbose "Dynamic argument completion not supported in PowerShell version 2; skipping load."
	return 
}

# PowerShell's native Register-ArgumentCompleter cmdlet is available on v5.0 or higher. For lower
# version, we can use the version in the TabExpansion++ module if installed.
$registrationCmdletAvailable = ($psMajorVersion -ge 5) -Or !((Get-Command Register-ArgumentCompleter -ea Ignore) -eq $null)

# internal function to perform the registration using either cmdlet or manipulation
# of the options table
function _awsArgumentCompleterRegistration()
{
    param
    (
        [scriptblock]$scriptBlock,
        [hashtable]$param2CmdletsMap
    )

    if ($registrationCmdletAvailable)
    {
        foreach ($paramName in $param2CmdletsMap.Keys)
        {
             $args = @{
                "ScriptBlock" = $scriptBlock
                "Parameter" = $paramName
            }

            $cmdletNames = $param2CmdletsMap[$paramName]
            if ($cmdletNames -And $cmdletNames.Length -gt 0)
            {
                $args["Command"] = $cmdletNames
            }

            Register-ArgumentCompleter @args
        }
    }
    else
    {
        if (-not $global:options) { $global:options = @{ CustomArgumentCompleters = @{ }; NativeArgumentCompleters = @{ } } }

        foreach ($paramName in $param2CmdletsMap.Keys)
        {
            $cmdletNames = $param2CmdletsMap[$paramName]

            if ($cmdletNames -And $cmdletNames.Length -gt 0)
            {
                foreach ($cn in $cmdletNames)
                {
                    $fqn =  [string]::Concat($cn, ":", $paramName)
                    $global:options['CustomArgumentCompleters'][$fqn] = $scriptBlock
                }
            }
            else
            {
                $global:options['CustomArgumentCompleters'][$paramName] = $scriptBlock
            }
        }

        $function:tabexpansion2 = $function:tabexpansion2 -replace 'End\r\n{', 'End { if ($null -ne $options) { $options += $global:options} else {$options = $global:options}'
    }
}

# To allow for same-name parameters of different ConstantClass-derived types 
# each completer function checks on command name concatenated with parameter name.
# Additionally, the standard code pattern for completers is to pipe through 
# sort-object after filtering against $wordToComplete but we omit this as our members 
# are already sorted.

# Argument completions for service Amazon QuickSight


$QS_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.QuickSight.AccessControlApplicationAuthenticationType
        "New-QSAccessControlApplication/AuthenticationType"
        {
            $v = "OIDC"
            break
        }

        # Amazon.QuickSight.AccessControlApplicationStatus
        "Update-QSAccessControlApplication/Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.ActionConnectorType
        "New-QSActionConnector/Type"
        {
            $v = "AMAZON_BEDROCK_AGENT_RUNTIME","AMAZON_BEDROCK_DATA_AUTOMATION_RUNTIME","AMAZON_BEDROCK_RUNTIME","AMAZON_COMPREHEND","AMAZON_COMPREHEND_MEDICAL","AMAZON_S3","AMAZON_TEXTRACT","ASANA","ATLASSIAN_CONFLUENCE","BAMBOO_HR","GENERIC_HTTP","JIRA_CLOUD","MICROSOFT_ONEDRIVE","MICROSOFT_OUTLOOK","MICROSOFT_SHAREPOINT","MICROSOFT_TEAMS","PAGERDUTY_ADVANCE","SALESFORCE_CRM","SAP_BILLOFMATERIALS","SAP_BUSINESSPARTNER","SAP_MATERIALSTOCK","SAP_PHYSICALINVENTORY","SAP_PRODUCTMASTERDATA","SERVICENOW_NOW_PLATFORM","SLACK","SMARTSHEET","ZENDESK_SUITE"
            break
        }

        # Amazon.QuickSight.AgentLifecycle
        "New-QSAgent/AgentLifecycle"
        {
            $v = "PREVIEW","PUBLISHED"
            break
        }

        # Amazon.QuickSight.ApplicableToType
        {
            ($_ -eq "New-QSApprovalPolicy/ApplicableTo_Type") -Or
            ($_ -eq "Update-QSApprovalPolicy/ApplicableTo_Type")
        }
        {
            $v = "GROUP"
            break
        }

        # Amazon.QuickSight.AppVisibility
        "Update-QSAppPermission/Visibility"
        {
            $v = "PRIVATE","PUBLIC"
            break
        }

        # Amazon.QuickSight.AssetBundleExportFormat
        "Start-QSAssetBundleExportJob/ExportFormat"
        {
            $v = "CLOUDFORMATION_JSON","QUICKSIGHT_JSON"
            break
        }

        # Amazon.QuickSight.AssetBundleImportFailureAction
        "Start-QSAssetBundleImportJob/FailureAction"
        {
            $v = "DO_NOTHING","ROLLBACK"
            break
        }

        # Amazon.QuickSight.AssignmentStatus
        {
            ($_ -eq "Get-QSIAMPolicyAssignmentList/AssignmentStatus") -Or
            ($_ -eq "New-QSIAMPolicyAssignment/AssignmentStatus") -Or
            ($_ -eq "Update-QSIAMPolicyAssignment/AssignmentStatus")
        }
        {
            $v = "DISABLED","DRAFT","ENABLED"
            break
        }

        # Amazon.QuickSight.AudioExtractionStatus
        {
            ($_ -eq "New-QSKnowledgeBase/MediaExtractionConfiguration_AudioExtractionConfiguration_AudioExtractionStatus") -Or
            ($_ -eq "Update-QSKnowledgeBase/MediaExtractionConfiguration_AudioExtractionConfiguration_AudioExtractionStatus")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.AuthenticationMethodOption
        "New-QSAccountSubscription/AuthenticationMethod"
        {
            $v = "ACTIVE_DIRECTORY","IAM_AND_QUICKSIGHT","IAM_IDENTITY_CENTER","IAM_ONLY"
            break
        }

        # Amazon.QuickSight.AuthenticationType
        {
            ($_ -eq "New-QSDataSource/DataSourceParameters_DatabricksParameters_AuthenticationType") -Or
            ($_ -eq "Update-QSDataSource/DataSourceParameters_DatabricksParameters_AuthenticationType") -Or
            ($_ -eq "New-QSDataSource/SnowflakeParameters_AuthenticationType") -Or
            ($_ -eq "Update-QSDataSource/SnowflakeParameters_AuthenticationType") -Or
            ($_ -eq "New-QSDataSource/StarburstParameters_AuthenticationType") -Or
            ($_ -eq "Update-QSDataSource/StarburstParameters_AuthenticationType")
        }
        {
            $v = "KEYPAIR","PASSWORD","TOKEN","X509"
            break
        }

        # Amazon.QuickSight.AuthorizationCodeGrantCredentialsSource
        {
            ($_ -eq "New-QSActionConnector/AuthorizationCodeGrantMetadata_AuthorizationCodeGrantCredentialsSource") -Or
            ($_ -eq "Update-QSActionConnector/AuthorizationCodeGrantMetadata_AuthorizationCodeGrantCredentialsSource")
        }
        {
            $v = "PLAIN_CREDENTIALS"
            break
        }

        # Amazon.QuickSight.AuthType
        {
            ($_ -eq "New-QSDataSource/DataSourceParameters_GoogleDriveParameters_AuthType") -Or
            ($_ -eq "Update-QSDataSource/DataSourceParameters_GoogleDriveParameters_AuthType") -Or
            ($_ -eq "New-QSDataSource/DataSourceParameters_OneDriveParameters_AuthType") -Or
            ($_ -eq "Update-QSDataSource/DataSourceParameters_OneDriveParameters_AuthType") -Or
            ($_ -eq "New-QSDataSource/DataSourceParameters_SharePointParameters_AuthType") -Or
            ($_ -eq "Update-QSDataSource/DataSourceParameters_SharePointParameters_AuthType")
        }
        {
            $v = "SERVICE_ACCOUNT","THREE_LEGGED_OAUTH","TWO_LEGGED_OAUTH"
            break
        }

        # Amazon.QuickSight.CapabilityState
        {
            ($_ -eq "New-QSCustomPermission/Capabilities_AccessAppsNativeDataStore") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AccessAppsNativeDataStore") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ACPAgent") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ACPAgent") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Action") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Action") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AddOrRunAnomalyDetectionForAnalyses") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AddOrRunAnomalyDetectionForAnalyses") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AdobeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AdobeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AdobeAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AdobeAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AirtableAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AirtableAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AmazonBedrockARSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AmazonBedrockARSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AmazonBedrockFSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AmazonBedrockFSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AmazonBedrockKRSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AmazonBedrockKRSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AmazonSellingPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AmazonSellingPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AmazonSThreeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AmazonSThreeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AmplitudeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AmplitudeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Analysis") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Analysis") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_App") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_App") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ApproveFlowShareRequest") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ApproveFlowShareRequest") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AsanaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AsanaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AthenaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AthenaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AuroraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AuroraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Automate") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Automate") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_AWSEventsCentralAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_AWSEventsCentralAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BambooHRAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BambooHRAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BedrockManagedKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BedrockManagedKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BeeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BeeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BoxAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BoxAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BoxKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BoxKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Briefing") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Briefing") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BrowserAutomation") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BrowserAutomation") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_BuildCalculatedFieldWithQ") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_BuildCalculatedFieldWithQ") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CanvaAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CanvaAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ChatAgent") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ChatAgent") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ChatNotification") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ChatNotification") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CiscoWebexMeetingsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CiscoWebexMeetingsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CiscoWebexVidcastAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CiscoWebexVidcastAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ClioAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ClioAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CodeExecution") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CodeExecution") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ComprehendAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ComprehendAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ComprehendMedicalAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ComprehendMedicalAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ConfluenceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ConfluenceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ConfluenceKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ConfluenceKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAdobeAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAdobeAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAdobeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAdobeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAirtableAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAirtableAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAmazonBedrockARSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAmazonBedrockARSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAmazonBedrockFSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAmazonBedrockFSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAmazonBedrockKRSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAmazonBedrockKRSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAmazonSellingPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAmazonSellingPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAmazonSThreeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAmazonSThreeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAmplitudeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAmplitudeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateApp") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateApp") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAsanaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAsanaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateAWSEventsCentralAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateAWSEventsCentralAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateBambooHRAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateBambooHRAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateBeeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateBeeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateBoxAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateBoxAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateBoxKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateBoxKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateBrandKit") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateBrandKit") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateCanvaAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateCanvaAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateCiscoWebexMeetingsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateCiscoWebexMeetingsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateCiscoWebexVidcastAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateCiscoWebexVidcastAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateClioAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateClioAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateComprehendAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateComprehendAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateComprehendMedicalAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateComprehendMedicalAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateConfluenceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateConfluenceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateConfluenceKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateConfluenceKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateDashboardEmailReport") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateDashboardEmailReport") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateDataset") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateDataset") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateDocusignAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateDocusignAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateDropboxAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateDropboxAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateDunAndBradstreetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateDunAndBradstreetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateEpiqAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateEpiqAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateFactSetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateFactSetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateFigmaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateFigmaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGenericHTTPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGenericHTTPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGithubAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGithubAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGmailAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGmailAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGongAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGongAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleAnalyticsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleAnalyticsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleCalendarAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleCalendarAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleChatAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleChatAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleDocsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleDocsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleMeetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleMeetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleSheetsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleSheetsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateGoogleSlidesAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateGoogleSlidesAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateHarveyLegalAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateHarveyLegalAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateHGInsightsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateHGInsightsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateHubspotAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateHubspotAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateHuggingFaceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateHuggingFaceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateIDCKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateIDCKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateInformaticaDataExplorerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateInformaticaDataExplorerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateIntercomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateIntercomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateJiraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateJiraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateKnowledgeBases") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateKnowledgeBases") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateLegoraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateLegoraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateLinearAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateLinearAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateLocalMCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateLocalMCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateMCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateMCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateMetaAdsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateMetaAdsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateMondayAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateMondayAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateMoodysAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateMoodysAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateMSExchangeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateMSExchangeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateMSTeamsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateMSTeamsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateNetDocumentsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateNetDocumentsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateNewRelicAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateNewRelicAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateNotionAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateNotionAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateOneDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateOneDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateOneDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateOneDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateOneNoteAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateOneNoteAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateOpenAPIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateOpenAPIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdatePagerDutyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdatePagerDutyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdatePagerDutyAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdatePagerDutyAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateQBusinessKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateQBusinessKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateQuickBooksAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateQuickBooksAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateS3KnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateS3KnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSalesforceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSalesforceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSandPGlobalEnergyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSandPGlobalEnergyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSandPGMIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSandPGMIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSAPBillOfMaterialAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSAPBillOfMaterialAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSAPBusinessPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSAPBusinessPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSAPMaterialStockAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSAPMaterialStockAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSAPPhysicalInventoryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSAPPhysicalInventoryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSAPProductMasterDataAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSAPProductMasterDataAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateServiceNowAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateServiceNowAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSharePointAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSharePointAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSharePointKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSharePointKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateShopifyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateShopifyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSlackAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSlackAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSmartsheetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSmartsheetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateSnowFlakeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateSnowFlakeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateTableauAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateTableauAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateTextractAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateTextractAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateTheme") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateTheme") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateThresholdAlert") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateThresholdAlert") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateVeriskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateVeriskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateVisierAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateVisierAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateWhatsAppAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateWhatsAppAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateZapierAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateZapierAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateZendeskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateZendeskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateZoomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateZoomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAndUpdateZoomInfoAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAndUpdateZoomInfoAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAthenaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAthenaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateAuroraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateAuroraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateChatAgent") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateChatAgent") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDashboardExecutiveSummaryWithQ") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDashboardExecutiveSummaryWithQ") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDatabricksDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDatabricksDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDb2DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDb2DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDenodoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDenodoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDocumentDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDocumentDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDremioDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDremioDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateDynamoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateDynamoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateExasolDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateExasolDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateFileDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateFileDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateGitHubDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateGitHubDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateGoogleAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateGoogleAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateGoogleBigQueryDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateGoogleBigQueryDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateGoogleSheetsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateGoogleSheetsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateImpalaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateImpalaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateJiraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateJiraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateMariaDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateMariaDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateMongoAtlasDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateMongoAtlasDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateMongoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateMongoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateMySqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateMySqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateOpenSearchDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateOpenSearchDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateOracleDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateOracleDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreatePayPalDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreatePayPalDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreatePostgreSqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreatePostgreSqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreatePrestoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreatePrestoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateRadiantDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateRadiantDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateRdsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateRdsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateRedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateRedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateRedshiftManualDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateRedshiftManualDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateS3AnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateS3AnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateS3DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateS3DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateS3TablesDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateS3TablesDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSalesforceDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSalesforceDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSapHanaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSapHanaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateServiceNowDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateServiceNowDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSharedFolder") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSharedFolder") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSnowflakeDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSnowflakeDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSpace") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSpace") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSparkDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSparkDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSPICEDataset") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSPICEDataset") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSqlServerDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSqlServerDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateSquareDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateSquareDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateStarburstDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateStarburstDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateTeradataDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateTeradataDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateTimestreamDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateTimestreamDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateTrinoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateTrinoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_CreateTwitterDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_CreateTwitterDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Dashboard") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Dashboard") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DatabricksDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DatabricksDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Db2DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Db2DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DenodoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DenodoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DocumentDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DocumentDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DocusignAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DocusignAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DremioDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DremioDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DropboxAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DropboxAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DunAndBradstreetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DunAndBradstreetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_DynamoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_DynamoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_EditVisualWithQ") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_EditVisualWithQ") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_EngramBuilder") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_EngramBuilder") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_EpiqAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_EpiqAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExasolDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExasolDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExportToCsv") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExportToCsv") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExportToCsvInScheduledReport") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExportToCsvInScheduledReport") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExportToExcel") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExportToExcel") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExportToExcelInScheduledReport") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExportToExcelInScheduledReport") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExportToPdf") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExportToPdf") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ExportToPdfInScheduledReport") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ExportToPdfInScheduledReport") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Extension") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Extension") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_FactSetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_FactSetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_FigmaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_FigmaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_FileDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_FileDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Flow") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Flow") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GenerateAnalyses") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GenerateAnalyses") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GenericHTTPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GenericHTTPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GithubAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GithubAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GitHubDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GitHubDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GmailAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GmailAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GongAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GongAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleAnalyticsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleAnalyticsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleBigQueryDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleBigQueryDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleCalendarAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleCalendarAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleChatAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleChatAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleDocsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleDocsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleMeetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleMeetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleSheetsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleSheetsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleSheetsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleSheetsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_GoogleSlidesAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_GoogleSlidesAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_HarveyLegalAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_HarveyLegalAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_HGInsightsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_HGInsightsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_HubspotAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_HubspotAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_HuggingFaceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_HuggingFaceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_IDCKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_IDCKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ImageGeneration") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ImageGeneration") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ImpalaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ImpalaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_InboundEmailTrigger") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_InboundEmailTrigger") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_IncludeContentInScheduledReportsEmail") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_IncludeContentInScheduledReportsEmail") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_InformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_InformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_InformaticaDataExplorerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_InformaticaDataExplorerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_IntercomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_IntercomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_InvokeAppsAIInference") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_InvokeAppsAIInference") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_JiraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_JiraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_JiraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_JiraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_KnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_KnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_KnowledgeMemory") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_KnowledgeMemory") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_LegoraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_LegoraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_LinearAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_LinearAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_LocalMCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_LocalMCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ManageSharedFolder") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ManageSharedFolder") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ManageTrigger") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ManageTrigger") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MariaDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MariaDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MetaAdsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MetaAdsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MondayAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MondayAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MongoAtlasDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MongoAtlasDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MongoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MongoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MoodysAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MoodysAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MSExchangeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MSExchangeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MSTeamsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MSTeamsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_MySqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_MySqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_NetDocumentsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_NetDocumentsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_NewRelicAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_NewRelicAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_NotionAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_NotionAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_OneDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_OneDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_OneDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_OneDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_OneNoteAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_OneNoteAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_OpenAPIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_OpenAPIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_OpenSearchDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_OpenSearchDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_OracleDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_OracleDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PagerDutyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PagerDutyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PagerDutyAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PagerDutyAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PayPalDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PayPalDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PerformFlowUiTask") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PerformFlowUiTask") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Plugin") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Plugin") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PostgreSqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PostgreSqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PrestoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PrestoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PrintReport") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PrintReport") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_PublishWithoutApproval") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_PublishWithoutApproval") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_QBusinessKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_QBusinessKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_QuickBooksAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_QuickBooksAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_QuickDesktop") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_QuickDesktop") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_QuickEventTrigger") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_QuickEventTrigger") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_RadiantDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_RadiantDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_RdsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_RdsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_RedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_RedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_RedshiftManualDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_RedshiftManualDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_RemoteManagedBrowserAutomation") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_RemoteManagedBrowserAutomation") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_RenameSharedFolder") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_RenameSharedFolder") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Research") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Research") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_S3AnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_S3AnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_S3DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_S3DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_S3KnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_S3KnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_S3TablesDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_S3TablesDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SalesforceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SalesforceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SalesforceDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SalesforceDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SandPGlobalEnergyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SandPGlobalEnergyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SandPGMIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SandPGMIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SAPBillOfMaterialAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SAPBillOfMaterialAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SAPBusinessPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SAPBusinessPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SapHanaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SapHanaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SAPMaterialStockAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SAPMaterialStockAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SAPPhysicalInventoryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SAPPhysicalInventoryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SAPProductMasterDataAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SAPProductMasterDataAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Scenario") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Scenario") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ScheduleTrigger") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ScheduleTrigger") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SelfUpgradeUserRole") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SelfUpgradeUserRole") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ServiceNowAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ServiceNowAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ServiceNowDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ServiceNowDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SetChatAgentDefaultInstall") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SetChatAgentDefaultInstall") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SetSkillDefaultInstall") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SetSkillDefaultInstall") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SetSkillDefaultInstallForNamespace") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SetSkillDefaultInstallForNamespace") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAdobeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAdobeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAdobeAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAdobeAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAirtableAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAirtableAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAmazonBedrockARSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAmazonBedrockARSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAmazonBedrockFSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAmazonBedrockFSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAmazonBedrockKRSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAmazonBedrockKRSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAmazonSellingPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAmazonSellingPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAmazonSThreeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAmazonSThreeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAmplitudeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAmplitudeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAnalyses") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAnalyses") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareApp") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareApp") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAsanaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAsanaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAthenaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAthenaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAuroraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAuroraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareAWSEventsCentralAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareAWSEventsCentralAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareBambooHRAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareBambooHRAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareBedrockManagedKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareBedrockManagedKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareBeeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareBeeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareBoxAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareBoxAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareBoxKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareBoxKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareCanvaAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareCanvaAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareChatAgent") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareChatAgent") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareCiscoWebexMeetingsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareCiscoWebexMeetingsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareCiscoWebexVidcastAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareCiscoWebexVidcastAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareClioAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareClioAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareComprehendAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareComprehendAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareComprehendMedicalAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareComprehendMedicalAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareConfluenceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareConfluenceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareConfluenceKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareConfluenceKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDashboard") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDashboard") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDatabricksDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDatabricksDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDataset") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDataset") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDb2DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDb2DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDenodoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDenodoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDocumentDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDocumentDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDocusignAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDocusignAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDremioDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDremioDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDropboxAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDropboxAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDunAndBradstreetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDunAndBradstreetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareDynamoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareDynamoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareEpiqAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareEpiqAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareExasolDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareExasolDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareFactSetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareFactSetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareFigmaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareFigmaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareFileDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareFileDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareFlow") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareFlow") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareFlowsWithNamespace") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareFlowsWithNamespace") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGenericHTTPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGenericHTTPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGithubAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGithubAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGitHubDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGitHubDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGmailAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGmailAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGongAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGongAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleAnalyticsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleAnalyticsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleBigQueryDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleBigQueryDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleCalendarAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleCalendarAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleChatAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleChatAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleDocsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleDocsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleMeetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleMeetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleSheetsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleSheetsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleSheetsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleSheetsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareGoogleSlidesAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareGoogleSlidesAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareHarveyLegalAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareHarveyLegalAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareHGInsightsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareHGInsightsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareHubspotAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareHubspotAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareHuggingFaceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareHuggingFaceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareIDCKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareIDCKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareImpalaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareImpalaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareInformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareInformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareInformaticaDataExplorerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareInformaticaDataExplorerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareIntercomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareIntercomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareJiraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareJiraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareJiraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareJiraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareKnowledgeBases") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareKnowledgeBases") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareLegoraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareLegoraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareLinearAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareLinearAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMariaDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMariaDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMetaAdsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMetaAdsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMondayAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMondayAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMongoAtlasDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMongoAtlasDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMongoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMongoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMoodysAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMoodysAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMSExchangeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMSExchangeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMSTeamsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMSTeamsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareMySqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareMySqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareNetDocumentsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareNetDocumentsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareNewRelicAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareNewRelicAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareNotionAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareNotionAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareOneDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareOneDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareOneDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareOneDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareOneNoteAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareOneNoteAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareOpenAPIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareOpenAPIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareOpenSearchDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareOpenSearchDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareOracleDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareOracleDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePagerDutyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePagerDutyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePagerDutyAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePagerDutyAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePayPalDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePayPalDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePlugin") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePlugin") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePointAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePointAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePointKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePointKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePostgreSqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePostgreSqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SharePrestoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SharePrestoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareQBusinessKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareQBusinessKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareQuickBooksAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareQuickBooksAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareRadiantDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareRadiantDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareRdsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareRdsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareRedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareRedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareRedshiftManualDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareRedshiftManualDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareS3AnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareS3AnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareS3DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareS3DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareS3KnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareS3KnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareS3TablesDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareS3TablesDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSalesforceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSalesforceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSalesforceDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSalesforceDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSandPGlobalEnergyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSandPGlobalEnergyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSandPGMIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSandPGMIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSAPBillOfMaterialAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSAPBillOfMaterialAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSAPBusinessPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSAPBusinessPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSapHanaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSapHanaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSAPMaterialStockAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSAPMaterialStockAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSAPPhysicalInventoryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSAPPhysicalInventoryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSAPProductMasterDataAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSAPProductMasterDataAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareServiceNowAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareServiceNowAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareServiceNowDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareServiceNowDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSharePointAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSharePointAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSharePointKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSharePointKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareShopifyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareShopifyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSkill") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSkill") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSkillWithNamespace") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSkillWithNamespace") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSlackAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSlackAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSmartsheetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSmartsheetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSnowFlakeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSnowFlakeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSnowflakeDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSnowflakeDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSpace") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSpace") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSparkDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSparkDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSqlServerDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSqlServerDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareSquareDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareSquareDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareStarburstDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareStarburstDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareTableauAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareTableauAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareTeradataDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareTeradataDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareTextractAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareTextractAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareTimestreamDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareTimestreamDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareTrinoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareTrinoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareTwitterDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareTwitterDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareVeriskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareVeriskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareVisierAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareVisierAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareWebCrawlerKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareWebCrawlerKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareWhatsAppAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareWhatsAppAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareZapierAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareZapierAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareZendeskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareZendeskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareZoomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareZoomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShareZoomInfoAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShareZoomInfoAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ShopifyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ShopifyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Skill") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Skill") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SlackAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SlackAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SmartsheetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SmartsheetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SnowFlakeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SnowFlakeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SnowflakeDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SnowflakeDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Space") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Space") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SparkDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SparkDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SqlServerDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SqlServerDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SquareDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SquareDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_StarburstDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_StarburstDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Story") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Story") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_SubscribeDashboardEmailReport") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_SubscribeDashboardEmailReport") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TableauAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TableauAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TaskManagement") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TaskManagement") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TeradataDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TeradataDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TextractAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TextractAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TimestreamDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TimestreamDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Topic") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Topic") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_Trigger") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_Trigger") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TrinoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TrinoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_TwitterDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_TwitterDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateAdobeAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateAdobeAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateAthenaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateAthenaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateAuroraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateAuroraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateDatabricksDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateDatabricksDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateDb2DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateDb2DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateDenodoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateDenodoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateDocumentDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateDocumentDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateDremioDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateDremioDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateDynamoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateDynamoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateExasolDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateExasolDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateFileDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateFileDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateGitHubDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateGitHubDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateGoogleAnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateGoogleAnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateGoogleBigQueryDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateGoogleBigQueryDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateGoogleSheetsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateGoogleSheetsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateImpalaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateImpalaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateJiraDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateJiraDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateMariaDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateMariaDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateMongoAtlasDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateMongoAtlasDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateMongoDbDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateMongoDbDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateMySqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateMySqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateOpenSearchDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateOpenSearchDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateOracleDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateOracleDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdatePayPalDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdatePayPalDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdatePostgreSqlDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdatePostgreSqlDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdatePrestoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdatePrestoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateRadiantDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateRadiantDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateRdsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateRdsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateRedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateRedshiftAutoDiscoveredDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateRedshiftManualDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateRedshiftManualDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateS3AnalyticsDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateS3AnalyticsDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateS3DataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateS3DataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateS3TablesDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateS3TablesDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateSalesforceDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateSalesforceDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateSapHanaDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateSapHanaDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateServiceNowDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateServiceNowDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateSnowflakeDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateSnowflakeDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateSparkDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateSparkDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateSqlServerDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateSqlServerDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateSquareDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateSquareDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateStarburstDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateStarburstDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateTeradataDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateTeradataDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateTimestreamDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateTimestreamDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateTrinoDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateTrinoDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UpdateTwitterDataSource") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UpdateTwitterDataSource") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAdobeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAdobeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAgentWebSearch") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAgentWebSearch") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAirtableAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAirtableAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAmazonBedrockARSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAmazonBedrockARSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAmazonBedrockFSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAmazonBedrockFSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAmazonBedrockKRSAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAmazonBedrockKRSAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAmazonSellingPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAmazonSellingPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAmazonSThreeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAmazonSThreeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAmplitudeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAmplitudeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAsanaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAsanaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseAWSEventsCentralAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseAWSEventsCentralAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBambooHRAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBambooHRAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBedrockManagedKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBedrockManagedKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBedrockModel") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBedrockModel") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBeeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBeeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBoxAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBoxAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBoxKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBoxKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseBrowserExtension") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseBrowserExtension") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseCanvaAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseCanvaAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseCiscoWebexMeetingsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseCiscoWebexMeetingsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseCiscoWebexVidcastAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseCiscoWebexVidcastAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseClioAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseClioAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseComprehendAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseComprehendAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseComprehendMedicalAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseComprehendMedicalAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseConfluenceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseConfluenceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseConfluenceKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseConfluenceKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseDocusignAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseDocusignAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseDropboxAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseDropboxAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseDunAndBradstreetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseDunAndBradstreetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseEpiqAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseEpiqAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseExcelAddInExtension") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseExcelAddInExtension") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseFactSetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseFactSetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseFigmaAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseFigmaAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGenericHTTPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGenericHTTPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGithubAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGithubAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGmailAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGmailAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGongAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGongAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleAnalyticsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleAnalyticsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleCalendarAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleCalendarAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleChatAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleChatAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleDocsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleDocsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleMeetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleMeetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleSheetsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleSheetsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseGoogleSlidesAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseGoogleSlidesAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseHarveyLegalAIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseHarveyLegalAIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseHGInsightsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseHGInsightsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseHubspotAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseHubspotAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseHuggingFaceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseHuggingFaceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseIDCKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseIDCKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseInformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseInformaticaCatalogDiscoveryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseInformaticaDataExplorerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseInformaticaDataExplorerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseIntercomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseIntercomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseJiraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseJiraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseLegoraAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseLegoraAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseLinearAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseLinearAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseLocalMCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseLocalMCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseMCPAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseMCPAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseMetaAdsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseMetaAdsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseMondayAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseMondayAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseMoodysAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseMoodysAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseMSExchangeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseMSExchangeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseMSTeamsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseMSTeamsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseNetDocumentsAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseNetDocumentsAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseNewRelicAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseNewRelicAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseNotionAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseNotionAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseOneDriveAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseOneDriveAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseOneDriveKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseOneDriveKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseOneNoteAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseOneNoteAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseOpenAPIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseOpenAPIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseOutlookAddInExtension") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseOutlookAddInExtension") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UsePagerDutyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UsePagerDutyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UsePagerDutyAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UsePagerDutyAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UsePowerpointAddInExtension") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UsePowerpointAddInExtension") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseQBusinessKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseQBusinessKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseQuickBooksAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseQuickBooksAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseS3KnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseS3KnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSalesforceAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSalesforceAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSandPGlobalEnergyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSandPGlobalEnergyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSandPGMIAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSandPGMIAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSAPBillOfMaterialAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSAPBillOfMaterialAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSAPBusinessPartnerAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSAPBusinessPartnerAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSAPMaterialStockAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSAPMaterialStockAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSAPPhysicalInventoryAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSAPPhysicalInventoryAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSAPProductMasterDataAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSAPProductMasterDataAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseServiceNowAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseServiceNowAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSharePointAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSharePointAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSharePointKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSharePointKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseShopifyAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseShopifyAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSlackAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSlackAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSmartApproval") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSmartApproval") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSmartsheetAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSmartsheetAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseSnowFlakeAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseSnowFlakeAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseTableauAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseTableauAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseTextractAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseTextractAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseVeriskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseVeriskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseVisierAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseVisierAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseVoiceMode") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseVoiceMode") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseWebCrawlerKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseWebCrawlerKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseWhatsAppAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseWhatsAppAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseWordAddInExtension") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseWordAddInExtension") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseZapierAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseZapierAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseZendeskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseZendeskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseZoomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseZoomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_UseZoomInfoAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_UseZoomInfoAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_VeriskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_VeriskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ViewAccountSPICECapacity") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ViewAccountSPICECapacity") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_VisierAgentAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_VisierAgentAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_WebCrawlerKnowledgeBase") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_WebCrawlerKnowledgeBase") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_WhatsAppAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_WhatsAppAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ZapierAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ZapierAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ZendeskAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ZendeskAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ZoomAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ZoomAction") -Or
            ($_ -eq "New-QSCustomPermission/Capabilities_ZoomInfoAction") -Or
            ($_ -eq "Update-QSCustomPermission/Capabilities_ZoomInfoAction")
        }
        {
            $v = "ALLOW","DENY"
            break
        }

        # Amazon.QuickSight.ClientCredentialsSource
        {
            ($_ -eq "New-QSActionConnector/ClientCredentialsGrantMetadata_ClientCredentialsSource") -Or
            ($_ -eq "Update-QSActionConnector/ClientCredentialsGrantMetadata_ClientCredentialsSource")
        }
        {
            $v = "PLAIN_CREDENTIALS"
            break
        }

        # Amazon.QuickSight.ClientSecretSourceType
        "New-QSAccessControlApplicationSecret/ClientSecretConfiguration_ClientSecretSourceType"
        {
            $v = "IDP_PROVIDED"
            break
        }

        # Amazon.QuickSight.ConnectionAuthType
        {
            ($_ -eq "New-QSActionConnector/AuthenticationConfig_AuthenticationType") -Or
            ($_ -eq "Update-QSActionConnector/AuthenticationConfig_AuthenticationType")
        }
        {
            $v = "API_KEY","BASIC","IAM","NONE","OAUTH2_AUTHORIZATION_CODE","OAUTH2_CLIENT_CREDENTIALS"
            break
        }

        # Amazon.QuickSight.DashboardBehavior
        {
            ($_ -eq "New-QSDashboard/AdHocFilteringOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/AdHocFilteringOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/DataPointDrillUpDownOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/DataPointDrillUpDownOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/DataPointMenuLabelOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/DataPointMenuLabelOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/DataPointTooltipOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/DataPointTooltipOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/DataQAEnabledOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/DataQAEnabledOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/DataStoriesSharingOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/DataStoriesSharingOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/ExecutiveSummaryOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/ExecutiveSummaryOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/ExportHiddenFieldsOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/ExportHiddenFieldsOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/ExportToCSVOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/ExportToCSVOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/ExportWithHiddenFieldsOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/ExportWithHiddenFieldsOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/QuickSuiteActionsOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/QuickSuiteActionsOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/SheetLayoutElementMaximizationOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/SheetLayoutElementMaximizationOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/VisualAxisSortOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/VisualAxisSortOption_AvailabilityStatus") -Or
            ($_ -eq "New-QSDashboard/VisualMenuOption_AvailabilityStatus") -Or
            ($_ -eq "Update-QSDashboard/VisualMenuOption_AvailabilityStatus")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.DashboardsQAStatus
        "Update-QSDashboardsQAConfiguration/DashboardsQAStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.DashboardUIState
        {
            ($_ -eq "New-QSDashboard/SheetControlsOption_VisibilityState") -Or
            ($_ -eq "Update-QSDashboard/SheetControlsOption_VisibilityState")
        }
        {
            $v = "COLLAPSED","EXPANDED"
            break
        }

        # Amazon.QuickSight.DataSetImportMode
        {
            ($_ -eq "New-QSDataSet/ImportMode") -Or
            ($_ -eq "Update-QSDataSet/ImportMode")
        }
        {
            $v = "DIRECT_QUERY","SPICE"
            break
        }

        # Amazon.QuickSight.DataSetUseAs
        "New-QSDataSet/UseAs"
        {
            $v = "RLS_RULES"
            break
        }

        # Amazon.QuickSight.DataSourceType
        {
            ($_ -eq "New-QSOAuthClientApplication/DataSourceType") -Or
            ($_ -eq "Update-QSOAuthClientApplication/DataSourceType") -Or
            ($_ -eq "New-QSDataSource/Type")
        }
        {
            $v = "ADOBE_ANALYTICS","AMAZON_ELASTICSEARCH","AMAZON_OPENSEARCH","ATHENA","AURORA","AURORA_POSTGRESQL","AWS_IOT_ANALYTICS","BIGQUERY","CONFLUENCE","DATABRICKS","EXASOL","GITHUB","GOOGLESHEETS","GOOGLE_DRIVE","JIRA","MARIADB","MYSQL","ONE_DRIVE","ORACLE","POSTGRESQL","PRESTO","QBUSINESS","REDSHIFT","S3","S3_KNOWLEDGE_BASE","S3_TABLES","SALESFORCE","SERVICENOW","SHAREPOINT","SNOWFLAKE","SPARK","SQLSERVER","STARBURST","TERADATA","TIMESTREAM","TRINO","TWITTER","WEB_CRAWLER"
            break
        }

        # Amazon.QuickSight.DayOfTheWeek
        {
            ($_ -eq "New-QSAnalysis/Options_WeekStart") -Or
            ($_ -eq "New-QSDashboard/Options_WeekStart") -Or
            ($_ -eq "New-QSTemplate/Options_WeekStart") -Or
            ($_ -eq "Update-QSAnalysis/Options_WeekStart") -Or
            ($_ -eq "Update-QSDashboard/Options_WeekStart") -Or
            ($_ -eq "Update-QSTemplate/Options_WeekStart")
        }
        {
            $v = "FRIDAY","MONDAY","SATURDAY","SUNDAY","THURSDAY","TUESDAY","WEDNESDAY"
            break
        }

        # Amazon.QuickSight.DayOfWeek
        {
            ($_ -eq "New-QSRefreshSchedule/RefreshOnDay_DayOfWeek") -Or
            ($_ -eq "Update-QSRefreshSchedule/RefreshOnDay_DayOfWeek")
        }
        {
            $v = "FRIDAY","MONDAY","SATURDAY","SUNDAY","THURSDAY","TUESDAY","WEDNESDAY"
            break
        }

        # Amazon.QuickSight.DlpAction
        {
            ($_ -eq "New-QSDlpSetting/ProviderConfig_MicrosoftPurview_UnmappedAction") -Or
            ($_ -eq "Update-QSDlpSetting/ProviderConfig_MicrosoftPurview_UnmappedAction") -Or
            ($_ -eq "New-QSDlpSetting/ProviderOutageAction") -Or
            ($_ -eq "Update-QSDlpSetting/ProviderOutageAction")
        }
        {
            $v = "ALLOW","BLOCK","WARN"
            break
        }

        # Amazon.QuickSight.DlpProviderType
        {
            ($_ -eq "New-QSDlpSetting/ProviderType") -Or
            ($_ -eq "Update-QSDlpSetting/ProviderType")
        }
        {
            $v = "MICROSOFT_PURVIEW"
            break
        }

        # Amazon.QuickSight.Edition
        "New-QSAccountSubscription/Edition"
        {
            $v = "ENTERPRISE","ENTERPRISE_AND_Q","STANDARD"
            break
        }

        # Amazon.QuickSight.EmbeddingIdentityType
        "Get-QSDashboardEmbedUrl/IdentityType"
        {
            $v = "ANONYMOUS","IAM","QUICKSIGHT"
            break
        }

        # Amazon.QuickSight.FlowPublishState
        "Get-QSFlowDetail/PublishState"
        {
            $v = "DRAFT","PENDING_APPROVAL","PUBLISHED"
            break
        }

        # Amazon.QuickSight.FolderType
        "New-QSFolder/FolderType"
        {
            $v = "RESTRICTED","SHARED"
            break
        }

        # Amazon.QuickSight.FontDecoration
        {
            ($_ -eq "New-QSTheme/AxisLabelFontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/AxisLabelFontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/AxisTitleFontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/AxisTitleFontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/DataLabelFontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/DataLabelFontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/LegendTitleFontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/LegendTitleFontConfiguration_FontDecoration") -Or
            ($_ -eq "New-QSTheme/LegendValueFontConfiguration_FontDecoration") -Or
            ($_ -eq "Update-QSTheme/LegendValueFontConfiguration_FontDecoration")
        }
        {
            $v = "NONE","UNDERLINE"
            break
        }

        # Amazon.QuickSight.FontStyle
        {
            ($_ -eq "New-QSTheme/AxisLabelFontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/AxisLabelFontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/AxisTitleFontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/AxisTitleFontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/DataLabelFontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/DataLabelFontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/LegendTitleFontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/LegendTitleFontConfiguration_FontStyle") -Or
            ($_ -eq "New-QSTheme/LegendValueFontConfiguration_FontStyle") -Or
            ($_ -eq "Update-QSTheme/LegendValueFontConfiguration_FontStyle")
        }
        {
            $v = "ITALIC","NORMAL"
            break
        }

        # Amazon.QuickSight.FontWeightName
        {
            ($_ -eq "New-QSTheme/Configuration_Typography_AxisLabelFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_AxisLabelFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_AxisTitleFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_AxisTitleFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_DataLabelFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_DataLabelFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_LegendTitleFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_LegendTitleFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_LegendValueFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_LegendValueFontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontWeight_Name") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontWeight_Name") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontWeight_Name")
        }
        {
            $v = "BOLD","NORMAL"
            break
        }

        # Amazon.QuickSight.HorizontalTextAlignment
        {
            ($_ -eq "New-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_TextAlignment") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_TextAlignment") -Or
            ($_ -eq "New-QSTheme/VisualSubtitleFontConfiguration_TextAlignment") -Or
            ($_ -eq "Update-QSTheme/VisualSubtitleFontConfiguration_TextAlignment") -Or
            ($_ -eq "New-QSTheme/VisualTitleFontConfiguration_TextAlignment") -Or
            ($_ -eq "Update-QSTheme/VisualTitleFontConfiguration_TextAlignment")
        }
        {
            $v = "AUTO","CENTER","LEFT","RIGHT"
            break
        }

        # Amazon.QuickSight.IdentityStore
        "New-QSNamespace/IdentityStore"
        {
            $v = "QUICKSIGHT"
            break
        }

        # Amazon.QuickSight.IdentityType
        "Register-QSUser/IdentityType"
        {
            $v = "IAM","IAM_IDENTITY_CENTER","QUICKSIGHT"
            break
        }

        # Amazon.QuickSight.IdpAuthorizingType
        {
            ($_ -eq "New-QSAccessControlApplication/IdpAuthorizingConfiguration_IdpAuthorizingType") -Or
            ($_ -eq "Update-QSAccessControlApplication/IdpAuthorizingConfiguration_IdpAuthorizingType")
        }
        {
            $v = "EXTERNAL_IDP_CONFIDENTIAL_AUTH_CODE","EXTERNAL_IDP_PUBLIC_AUTH_CODE","IDC_AUTH_CODE","QUICK_MANAGED_AUTH_CODE"
            break
        }

        # Amazon.QuickSight.ImageExtractionStatus
        {
            ($_ -eq "New-QSKnowledgeBase/MediaExtractionConfiguration_ImageExtractionConfiguration_ImageExtractionStatus") -Or
            ($_ -eq "Update-QSKnowledgeBase/MediaExtractionConfiguration_ImageExtractionConfiguration_ImageExtractionStatus")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.InboundConnectorStatus
        "Update-QSInboundConnector/InboundConnectorStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.InboundConnectorType
        {
            ($_ -eq "New-QSInboundConnector/InboundConnectorConfiguration_InboundConnectorType") -Or
            ($_ -eq "Update-QSInboundConnector/InboundConnectorConfiguration_InboundConnectorType")
        }
        {
            $v = "QUICK_DESKTOP"
            break
        }

        # Amazon.QuickSight.IncludeFolderMembers
        "Start-QSAssetBundleExportJob/IncludeFolderMember"
        {
            $v = "NONE","ONE_LEVEL","RECURSE"
            break
        }

        # Amazon.QuickSight.IncludeGeneratedAnswer
        "Search-QSQAResult/IncludeGeneratedAnswer"
        {
            $v = "EXCLUDE","INCLUDE"
            break
        }

        # Amazon.QuickSight.IncludeQuickSightQIndex
        "Search-QSQAResult/IncludeQuickSightQIndex"
        {
            $v = "EXCLUDE","INCLUDE"
            break
        }

        # Amazon.QuickSight.IngestionType
        {
            ($_ -eq "New-QSIngestion/IngestionType") -Or
            ($_ -eq "New-QSRefreshSchedule/Schedule_RefreshType") -Or
            ($_ -eq "Update-QSRefreshSchedule/Schedule_RefreshType")
        }
        {
            $v = "FULL_REFRESH","INCREMENTAL_REFRESH"
            break
        }

        # Amazon.QuickSight.KbDayOfWeek
        {
            ($_ -eq "New-QSKnowledgeBaseRefreshSchedule/ScheduleFrequency_RefreshOnDay_DayOfWeek") -Or
            ($_ -eq "Update-QSKnowledgeBaseRefreshSchedule/ScheduleFrequency_RefreshOnDay_DayOfWeek")
        }
        {
            $v = "FRIDAY","MONDAY","SATURDAY","SUNDAY","THURSDAY","TUESDAY","WEDNESDAY"
            break
        }

        # Amazon.QuickSight.KbRefreshInterval
        {
            ($_ -eq "New-QSKnowledgeBaseRefreshSchedule/ScheduleFrequency_Interval") -Or
            ($_ -eq "Update-QSKnowledgeBaseRefreshSchedule/ScheduleFrequency_Interval")
        }
        {
            $v = "DAILY","HOURLY","MONTHLY","WEEKLY"
            break
        }

        # Amazon.QuickSight.KnowledgeBaseSortByField
        "Search-QSKnowledgeBasis/SortBy_SortByField"
        {
            $v = "CREATED_AT","KNOWLEDGE_BASE_SIZE_BYTES"
            break
        }

        # Amazon.QuickSight.LookbackWindowSizeUnit
        "Write-QSDataSetRefreshProperty/LookbackWindow_SizeUnit"
        {
            $v = "DAY","HOUR","WEEK"
            break
        }

        # Amazon.QuickSight.MemberType
        {
            ($_ -eq "New-QSFolderMembership/MemberType") -Or
            ($_ -eq "Remove-QSFolderMembership/MemberType")
        }
        {
            $v = "ANALYSIS","DASHBOARD","DATASET","DATASOURCE","TOPIC"
            break
        }

        # Amazon.QuickSight.OAuthClientAuthenticationType
        "New-QSOAuthClientApplication/OAuthClientAuthenticationType"
        {
            $v = "TOKEN"
            break
        }

        # Amazon.QuickSight.PaperOrientation
        {
            ($_ -eq "New-QSAnalysis/PaperCanvasSizeOptions_PaperOrientation") -Or
            ($_ -eq "New-QSDashboard/PaperCanvasSizeOptions_PaperOrientation") -Or
            ($_ -eq "New-QSTemplate/PaperCanvasSizeOptions_PaperOrientation") -Or
            ($_ -eq "Update-QSAnalysis/PaperCanvasSizeOptions_PaperOrientation") -Or
            ($_ -eq "Update-QSDashboard/PaperCanvasSizeOptions_PaperOrientation") -Or
            ($_ -eq "Update-QSTemplate/PaperCanvasSizeOptions_PaperOrientation")
        }
        {
            $v = "LANDSCAPE","PORTRAIT"
            break
        }

        # Amazon.QuickSight.PaperSize
        {
            ($_ -eq "New-QSAnalysis/PaperCanvasSizeOptions_PaperSize") -Or
            ($_ -eq "New-QSDashboard/PaperCanvasSizeOptions_PaperSize") -Or
            ($_ -eq "New-QSTemplate/PaperCanvasSizeOptions_PaperSize") -Or
            ($_ -eq "Update-QSAnalysis/PaperCanvasSizeOptions_PaperSize") -Or
            ($_ -eq "Update-QSDashboard/PaperCanvasSizeOptions_PaperSize") -Or
            ($_ -eq "Update-QSTemplate/PaperCanvasSizeOptions_PaperSize")
        }
        {
            $v = "A0","A1","A2","A3","A4","A5","JIS_B4","JIS_B5","US_LEGAL","US_LETTER","US_TABLOID_LEDGER"
            break
        }

        # Amazon.QuickSight.PersonalizationMode
        "Update-QSQPersonalizationConfiguration/PersonalizationMode"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.PolicyType
        "Get-QSPolicyAssignment/PolicyType"
        {
            $v = "CUSTOM_PERMISSIONS","LIMITS_PROFILE"
            break
        }

        # Amazon.QuickSight.PrincipalType
        "Get-QSPrincipalsForPolicyList/PrincipalType"
        {
            $v = "ACCOUNT","GROUP","USER"
            break
        }

        # Amazon.QuickSight.PurchaseMode
        "Update-QSSPICECapacityConfiguration/PurchaseMode"
        {
            $v = "AUTO_PURCHASE","MANUAL"
            break
        }

        # Amazon.QuickSight.QBusinessInsightsStatus
        {
            ($_ -eq "New-QSAnalysis/Options_QBusinessInsightsStatus") -Or
            ($_ -eq "New-QSDashboard/Options_QBusinessInsightsStatus") -Or
            ($_ -eq "New-QSTemplate/Options_QBusinessInsightsStatus") -Or
            ($_ -eq "Update-QSAnalysis/Options_QBusinessInsightsStatus") -Or
            ($_ -eq "Update-QSDashboard/Options_QBusinessInsightsStatus") -Or
            ($_ -eq "Update-QSTemplate/Options_QBusinessInsightsStatus")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.QSearchStatus
        "Update-QSQuickSightQSearchConfiguration/QSearchStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.QueryExecutionMode
        {
            ($_ -eq "New-QSAnalysis/QueryExecutionOptions_QueryExecutionMode") -Or
            ($_ -eq "New-QSTemplate/QueryExecutionOptions_QueryExecutionMode") -Or
            ($_ -eq "Update-QSAnalysis/QueryExecutionOptions_QueryExecutionMode") -Or
            ($_ -eq "Update-QSTemplate/QueryExecutionOptions_QueryExecutionMode")
        }
        {
            $v = "AUTO","MANUAL"
            break
        }

        # Amazon.QuickSight.QuickAuthenticationType
        {
            ($_ -eq "New-QSAccessControlApplication/QuickAuthenticationConfiguration_QuickAuthenticationType") -Or
            ($_ -eq "Update-QSAccessControlApplication/QuickAuthenticationConfiguration_QuickAuthenticationType")
        }
        {
            $v = "QUICK_MANAGED_PUBLIC_AUTH_CODE"
            break
        }

        # Amazon.QuickSight.RefreshFailureAlertStatus
        "Write-QSDataSetRefreshProperty/EmailAlert_AlertStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.RefreshInterval
        {
            ($_ -eq "New-QSRefreshSchedule/ScheduleFrequency_Interval") -Or
            ($_ -eq "Update-QSRefreshSchedule/ScheduleFrequency_Interval")
        }
        {
            $v = "DAILY","HOURLY","MINUTE15","MINUTE30","MONTHLY","WEEKLY"
            break
        }

        # Amazon.QuickSight.RelativeFontSize
        {
            ($_ -eq "New-QSTheme/Configuration_Typography_AxisLabelFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_AxisLabelFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_AxisTitleFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_AxisTitleFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_DataLabelFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_DataLabelFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_LegendTitleFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_LegendTitleFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_LegendValueFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_LegendValueFontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontSize_Relative") -Or
            ($_ -eq "New-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontSize_Relative") -Or
            ($_ -eq "Update-QSTheme/Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontSize_Relative")
        }
        {
            $v = "EXTRA_LARGE","EXTRA_SMALL","LARGE","MEDIUM","SMALL"
            break
        }

        # Amazon.QuickSight.ResizeOption
        {
            ($_ -eq "New-QSAnalysis/ScreenCanvasSizeOptions_ResizeOption") -Or
            ($_ -eq "New-QSDashboard/ScreenCanvasSizeOptions_ResizeOption") -Or
            ($_ -eq "New-QSTemplate/ScreenCanvasSizeOptions_ResizeOption") -Or
            ($_ -eq "Update-QSAnalysis/ScreenCanvasSizeOptions_ResizeOption") -Or
            ($_ -eq "Update-QSDashboard/ScreenCanvasSizeOptions_ResizeOption") -Or
            ($_ -eq "Update-QSTemplate/ScreenCanvasSizeOptions_ResizeOption")
        }
        {
            $v = "FIXED","RESPONSIVE"
            break
        }

        # Amazon.QuickSight.ResourceType
        "Get-QSLimitsProfileList/ResourceType"
        {
            $v = "AGENT_HOURS","INDEX_STORAGE"
            break
        }

        # Amazon.QuickSight.Role
        {
            ($_ -eq "Get-QSRoleCustomPermission/Role") -Or
            ($_ -eq "Get-QSRoleMembershipList/Role") -Or
            ($_ -eq "New-QSRoleMembership/Role") -Or
            ($_ -eq "Remove-QSRoleCustomPermission/Role") -Or
            ($_ -eq "Remove-QSRoleMembership/Role") -Or
            ($_ -eq "Update-QSRoleCustomPermission/Role")
        }
        {
            $v = "ADMIN","ADMIN_PRO","AUTHOR","AUTHOR_PRO","READER","READER_PRO"
            break
        }

        # Amazon.QuickSight.RowLevelPermissionFormatVersion
        {
            ($_ -eq "New-QSDataSet/RowLevelPermissionDataSet_FormatVersion") -Or
            ($_ -eq "Update-QSDataSet/RowLevelPermissionDataSet_FormatVersion")
        }
        {
            $v = "VERSION_1","VERSION_2"
            break
        }

        # Amazon.QuickSight.RowLevelPermissionPolicy
        {
            ($_ -eq "New-QSDataSet/RowLevelPermissionDataSet_PermissionPolicy") -Or
            ($_ -eq "Update-QSDataSet/RowLevelPermissionDataSet_PermissionPolicy")
        }
        {
            $v = "DENY_ACCESS","GRANT_ACCESS"
            break
        }

        # Amazon.QuickSight.ScheduleState
        {
            ($_ -eq "New-QSKnowledgeBaseRefreshSchedule/State") -Or
            ($_ -eq "Update-QSKnowledgeBaseRefreshSchedule/State")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.SelfUpgradeAdminAction
        "Update-QSSelfUpgrade/Action"
        {
            $v = "APPROVE","DENY","VERIFY"
            break
        }

        # Amazon.QuickSight.SelfUpgradeStatus
        "Update-QSSelfUpgradeConfiguration/SelfUpgradeStatus"
        {
            $v = "ADMIN_APPROVAL","AUTO_APPROVAL"
            break
        }

        # Amazon.QuickSight.ServiceRoleType
        "Update-QSResourcePermission/RoleType"
        {
            $v = "CUSTOMER_MANAGED","QUICKSIGHT_MANAGED"
            break
        }

        # Amazon.QuickSight.ServiceType
        {
            ($_ -eq "Remove-QSIdentityPropagationConfig/Service") -Or
            ($_ -eq "Update-QSIdentityPropagationConfig/Service")
        }
        {
            $v = "ATHENA","GLUE_DATA_CATALOG","KIRO","QBUSINESS","REDSHIFT"
            break
        }

        # Amazon.QuickSight.SharingModel
        "New-QSFolder/SharingModel"
        {
            $v = "ACCOUNT","NAMESPACE"
            break
        }

        # Amazon.QuickSight.SheetContentType
        {
            ($_ -eq "New-QSAnalysis/DefaultNewSheetConfiguration_SheetContentType") -Or
            ($_ -eq "New-QSDashboard/DefaultNewSheetConfiguration_SheetContentType") -Or
            ($_ -eq "New-QSTemplate/DefaultNewSheetConfiguration_SheetContentType") -Or
            ($_ -eq "Update-QSAnalysis/DefaultNewSheetConfiguration_SheetContentType") -Or
            ($_ -eq "Update-QSDashboard/DefaultNewSheetConfiguration_SheetContentType") -Or
            ($_ -eq "Update-QSTemplate/DefaultNewSheetConfiguration_SheetContentType")
        }
        {
            $v = "INTERACTIVE","PAGINATED"
            break
        }

        # Amazon.QuickSight.SortOrder
        "Search-QSKnowledgeBasis/SortBy_SortOrder"
        {
            $v = "ASC","DESC"
            break
        }

        # Amazon.QuickSight.StarburstProductType
        {
            ($_ -eq "New-QSDataSource/StarburstParameters_ProductType") -Or
            ($_ -eq "Update-QSDataSource/StarburstParameters_ProductType")
        }
        {
            $v = "ENTERPRISE","GALAXY"
            break
        }

        # Amazon.QuickSight.Status
        {
            ($_ -eq "New-QSDataSet/RowLevelPermissionDataSet_Status") -Or
            ($_ -eq "Update-QSDataSet/RowLevelPermissionDataSet_Status") -Or
            ($_ -eq "New-QSDataSet/RowLevelPermissionTagConfiguration_Status") -Or
            ($_ -eq "Update-QSDataSet/RowLevelPermissionTagConfiguration_Status")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.TextTransform
        {
            ($_ -eq "New-QSTheme/VisualSubtitleFontConfiguration_TextTransform") -Or
            ($_ -eq "Update-QSTheme/VisualSubtitleFontConfiguration_TextTransform") -Or
            ($_ -eq "New-QSTheme/VisualTitleFontConfiguration_TextTransform") -Or
            ($_ -eq "Update-QSTheme/VisualTitleFontConfiguration_TextTransform")
        }
        {
            $v = "CAPITALIZE"
            break
        }

        # Amazon.QuickSight.ThemeType
        "Get-QSThemeList/Type"
        {
            $v = "ALL","CUSTOM","QUICKSIGHT"
            break
        }

        # Amazon.QuickSight.TopicScheduleType
        {
            ($_ -eq "New-QSTopicRefreshSchedule/RefreshSchedule_TopicScheduleType") -Or
            ($_ -eq "Update-QSTopicRefreshSchedule/RefreshSchedule_TopicScheduleType")
        }
        {
            $v = "DAILY","HOURLY","MONTHLY","WEEKLY"
            break
        }

        # Amazon.QuickSight.TopicUserExperienceVersion
        {
            ($_ -eq "New-QSTopic/Topic_UserExperienceVersion") -Or
            ($_ -eq "Update-QSTopic/Topic_UserExperienceVersion")
        }
        {
            $v = "LEGACY","NEW_READER_EXPERIENCE"
            break
        }

        # Amazon.QuickSight.TopicV2PublishOption
        "Update-QSTopicV2/PublishOption"
        {
            $v = "DRAFT","PUBLISH"
            break
        }

        # Amazon.QuickSight.UserIndexCapacitySortBy
        "Get-QSUsersIndexCapacityList/SortBy"
        {
            $v = "TOTAL_CAPACITY_BYTES"
            break
        }

        # Amazon.QuickSight.UserIndexCapacitySortOrder
        "Get-QSUsersIndexCapacityList/SortOrder"
        {
            $v = "ASC","DESC"
            break
        }

        # Amazon.QuickSight.UserRole
        {
            ($_ -eq "Update-QSUser/Role") -Or
            ($_ -eq "Register-QSUser/UserRole")
        }
        {
            $v = "ADMIN","ADMIN_PRO","AUTHOR","AUTHOR_PRO","READER","READER_PRO","RESTRICTED_AUTHOR","RESTRICTED_READER"
            break
        }

        # Amazon.QuickSight.ValidationStrategyMode
        {
            ($_ -eq "New-QSAnalysis/ValidationStrategy_Mode") -Or
            ($_ -eq "New-QSDashboard/ValidationStrategy_Mode") -Or
            ($_ -eq "New-QSTemplate/ValidationStrategy_Mode") -Or
            ($_ -eq "Update-QSAnalysis/ValidationStrategy_Mode") -Or
            ($_ -eq "Update-QSDashboard/ValidationStrategy_Mode") -Or
            ($_ -eq "Update-QSTemplate/ValidationStrategy_Mode")
        }
        {
            $v = "LENIENT","STRICT"
            break
        }

        # Amazon.QuickSight.VideoExtractionStatus
        {
            ($_ -eq "New-QSKnowledgeBase/MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionStatus") -Or
            ($_ -eq "Update-QSKnowledgeBase/MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionStatus")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.QuickSight.VideoExtractionType
        {
            ($_ -eq "New-QSKnowledgeBase/MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionType") -Or
            ($_ -eq "Update-QSKnowledgeBase/MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionType")
        }
        {
            $v = "AUDIO_TRANSCRIPTION_ONLY","VISUAL_CONTENT_AND_AUDIO_TRANSCRIPTION"
            break
        }

        # Amazon.QuickSight.Visibility
        {
            ($_ -eq "New-QSAnalysis/Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility") -Or
            ($_ -eq "New-QSDashboard/Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility") -Or
            ($_ -eq "New-QSTemplate/Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility") -Or
            ($_ -eq "Update-QSAnalysis/Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility") -Or
            ($_ -eq "Update-QSDashboard/Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility") -Or
            ($_ -eq "Update-QSTemplate/Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility") -Or
            ($_ -eq "New-QSAnalysis/Definition_Options_VisualMessages_NoDataMessage_LinkVisibility") -Or
            ($_ -eq "New-QSDashboard/Definition_Options_VisualMessages_NoDataMessage_LinkVisibility") -Or
            ($_ -eq "New-QSTemplate/Definition_Options_VisualMessages_NoDataMessage_LinkVisibility") -Or
            ($_ -eq "Update-QSAnalysis/Definition_Options_VisualMessages_NoDataMessage_LinkVisibility") -Or
            ($_ -eq "Update-QSDashboard/Definition_Options_VisualMessages_NoDataMessage_LinkVisibility") -Or
            ($_ -eq "Update-QSTemplate/Definition_Options_VisualMessages_NoDataMessage_LinkVisibility") -Or
            ($_ -eq "New-QSAnalysis/Definition_Options_VisualMessages_NoDataMessage_TitleVisibility") -Or
            ($_ -eq "New-QSDashboard/Definition_Options_VisualMessages_NoDataMessage_TitleVisibility") -Or
            ($_ -eq "New-QSTemplate/Definition_Options_VisualMessages_NoDataMessage_TitleVisibility") -Or
            ($_ -eq "Update-QSAnalysis/Definition_Options_VisualMessages_NoDataMessage_TitleVisibility") -Or
            ($_ -eq "Update-QSDashboard/Definition_Options_VisualMessages_NoDataMessage_TitleVisibility") -Or
            ($_ -eq "Update-QSTemplate/Definition_Options_VisualMessages_NoDataMessage_TitleVisibility")
        }
        {
            $v = "HIDDEN","VISIBLE"
            break
        }

        # Amazon.QuickSight.VisualHighlightTrigger
        {
            ($_ -eq "New-QSAnalysis/HighlightOperation_Trigger") -Or
            ($_ -eq "New-QSDashboard/HighlightOperation_Trigger") -Or
            ($_ -eq "New-QSTemplate/HighlightOperation_Trigger") -Or
            ($_ -eq "Update-QSAnalysis/HighlightOperation_Trigger") -Or
            ($_ -eq "Update-QSDashboard/HighlightOperation_Trigger") -Or
            ($_ -eq "Update-QSTemplate/HighlightOperation_Trigger")
        }
        {
            $v = "DATA_POINT_CLICK","DATA_POINT_HOVER","NONE"
            break
        }

        # Amazon.QuickSight.WebCrawlerAuthType
        {
            ($_ -eq "New-QSDataSource/WebCrawlerParameters_WebCrawlerAuthType") -Or
            ($_ -eq "Update-QSDataSource/WebCrawlerParameters_WebCrawlerAuthType")
        }
        {
            $v = "BASIC_AUTH","FORM","NO_AUTH","SAML"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$QS_map = @{
    "Action"=@("Update-QSSelfUpgrade")
    "AdHocFilteringOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "AgentLifecycle"=@("New-QSAgent")
    "ApplicableTo_Type"=@("New-QSApprovalPolicy","Update-QSApprovalPolicy")
    "AssignmentStatus"=@("Get-QSIAMPolicyAssignmentList","New-QSIAMPolicyAssignment","Update-QSIAMPolicyAssignment")
    "AuthenticationConfig_AuthenticationType"=@("New-QSActionConnector","Update-QSActionConnector")
    "AuthenticationMethod"=@("New-QSAccountSubscription")
    "AuthenticationType"=@("New-QSAccessControlApplication")
    "AuthorizationCodeGrantMetadata_AuthorizationCodeGrantCredentialsSource"=@("New-QSActionConnector","Update-QSActionConnector")
    "AxisLabelFontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "AxisLabelFontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "AxisTitleFontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "AxisTitleFontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "Capabilities_AccessAppsNativeDataStore"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ACPAgent"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Action"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AddOrRunAnomalyDetectionForAnalyses"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AdobeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AdobeAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AirtableAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AmazonBedrockARSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AmazonBedrockFSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AmazonBedrockKRSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AmazonSellingPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AmazonSThreeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AmplitudeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Analysis"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_App"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ApproveFlowShareRequest"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AsanaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AthenaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AuroraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Automate"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_AWSEventsCentralAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BambooHRAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BedrockManagedKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BeeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BoxAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BoxKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Briefing"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BrowserAutomation"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_BuildCalculatedFieldWithQ"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CanvaAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ChatAgent"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ChatNotification"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CiscoWebexMeetingsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CiscoWebexVidcastAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ClioAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CodeExecution"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ComprehendAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ComprehendMedicalAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ConfluenceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ConfluenceKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAdobeAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAdobeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAirtableAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAmazonBedrockARSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAmazonBedrockFSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAmazonBedrockKRSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAmazonSellingPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAmazonSThreeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAmplitudeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateApp"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAsanaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateAWSEventsCentralAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateBambooHRAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateBedrockManagedKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateBeeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateBoxAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateBoxKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateBrandKit"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateCanvaAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateCiscoWebexMeetingsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateCiscoWebexVidcastAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateClioAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateComprehendAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateComprehendMedicalAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateConfluenceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateConfluenceKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateDashboardEmailReport"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateDataset"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateDocusignAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateDropboxAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateDunAndBradstreetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateEpiqAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateFactSetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateFigmaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGenericHTTPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGithubAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGmailAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGongAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleAnalyticsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleCalendarAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleChatAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleDocsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleMeetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleSheetsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateGoogleSlidesAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateHarveyLegalAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateHGInsightsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateHubspotAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateHuggingFaceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateIDCKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateInformaticaCatalogDiscoveryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateInformaticaDataExplorerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateIntercomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateJiraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateKnowledgeBases"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateLegoraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateLinearAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateLocalMCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateMCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateMetaAdsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateMondayAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateMoodysAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateMSExchangeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateMSTeamsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateNetDocumentsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateNewRelicAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateNotionAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateOneDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateOneDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateOneNoteAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateOpenAPIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdatePagerDutyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdatePagerDutyAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateQBusinessKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateQuickBooksAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateS3KnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSalesforceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSandPGlobalEnergyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSandPGMIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSAPBillOfMaterialAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSAPBusinessPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSAPMaterialStockAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSAPPhysicalInventoryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSAPProductMasterDataAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateServiceNowAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSharePointAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSharePointKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateShopifyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSlackAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSmartsheetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateSnowFlakeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateTableauAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateTextractAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateTheme"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateThresholdAlert"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateVeriskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateVisierAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateWebCrawlerKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateWhatsAppAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateZapierAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateZendeskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateZoomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAndUpdateZoomInfoAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAthenaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateAuroraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateChatAgent"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDashboardExecutiveSummaryWithQ"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDatabricksDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDb2DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDenodoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDocumentDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDremioDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateDynamoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateExasolDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateFileDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateGitHubDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateGoogleAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateGoogleBigQueryDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateGoogleSheetsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateImpalaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateJiraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateMariaDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateMongoAtlasDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateMongoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateMySqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateOpenSearchDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateOracleDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreatePayPalDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreatePostgreSqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreatePrestoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateRadiantDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateRdsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateRedshiftAutoDiscoveredDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateRedshiftManualDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateS3AnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateS3DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateS3TablesDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSalesforceDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSapHanaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateServiceNowDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSharedFolder"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSnowflakeDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSpace"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSparkDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSPICEDataset"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSqlServerDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateSquareDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateStarburstDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateTeradataDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateTimestreamDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateTrinoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_CreateTwitterDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Dashboard"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DatabricksDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Db2DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DenodoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DocumentDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DocusignAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DremioDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DropboxAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DunAndBradstreetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_DynamoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_EditVisualWithQ"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_EngramBuilder"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_EpiqAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExasolDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExportToCsv"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExportToCsvInScheduledReport"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExportToExcel"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExportToExcelInScheduledReport"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExportToPdf"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ExportToPdfInScheduledReport"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Extension"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_FactSetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_FigmaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_FileDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Flow"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GenerateAnalyses"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GenericHTTPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GithubAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GitHubDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GmailAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GongAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleAnalyticsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleBigQueryDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleCalendarAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleChatAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleDocsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleMeetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleSheetsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleSheetsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_GoogleSlidesAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_HarveyLegalAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_HGInsightsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_HubspotAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_HuggingFaceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_IDCKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ImageGeneration"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ImpalaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_InboundEmailTrigger"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_IncludeContentInScheduledReportsEmail"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_InformaticaCatalogDiscoveryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_InformaticaDataExplorerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_IntercomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_InvokeAppsAIInference"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_JiraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_JiraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_KnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_KnowledgeMemory"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_LegoraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_LinearAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_LocalMCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ManageSharedFolder"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ManageTrigger"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MariaDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MetaAdsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MondayAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MongoAtlasDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MongoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MoodysAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MSExchangeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MSTeamsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_MySqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_NetDocumentsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_NewRelicAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_NotionAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_OneDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_OneDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_OneNoteAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_OpenAPIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_OpenSearchDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_OracleDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PagerDutyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PagerDutyAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PayPalDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PerformFlowUiTask"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Plugin"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PostgreSqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PrestoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PrintReport"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_PublishWithoutApproval"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_QBusinessKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_QuickBooksAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_QuickDesktop"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_QuickEventTrigger"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_RadiantDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_RdsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_RedshiftAutoDiscoveredDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_RedshiftManualDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_RemoteManagedBrowserAutomation"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_RenameSharedFolder"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Research"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_S3AnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_S3DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_S3KnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_S3TablesDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SalesforceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SalesforceDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SandPGlobalEnergyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SandPGMIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SAPBillOfMaterialAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SAPBusinessPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SapHanaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SAPMaterialStockAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SAPPhysicalInventoryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SAPProductMasterDataAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Scenario"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ScheduleTrigger"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SelfUpgradeUserRole"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ServiceNowAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ServiceNowDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SetChatAgentDefaultInstall"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SetSkillDefaultInstall"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SetSkillDefaultInstallForNamespace"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAdobeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAdobeAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAirtableAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAmazonBedrockARSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAmazonBedrockFSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAmazonBedrockKRSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAmazonSellingPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAmazonSThreeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAmplitudeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAnalyses"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareApp"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAsanaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAthenaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAuroraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareAWSEventsCentralAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareBambooHRAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareBedrockManagedKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareBeeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareBoxAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareBoxKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareCanvaAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareChatAgent"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareCiscoWebexMeetingsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareCiscoWebexVidcastAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareClioAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareComprehendAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareComprehendMedicalAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareConfluenceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareConfluenceKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDashboard"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDatabricksDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDataset"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDb2DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDenodoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDocumentDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDocusignAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDremioDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDropboxAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDunAndBradstreetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareDynamoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareEpiqAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareExasolDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareFactSetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareFigmaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareFileDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareFlow"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareFlowsWithNamespace"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGenericHTTPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGithubAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGitHubDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGmailAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGongAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleAnalyticsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleBigQueryDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleCalendarAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleChatAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleDocsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleMeetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleSheetsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleSheetsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareGoogleSlidesAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareHarveyLegalAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareHGInsightsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareHubspotAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareHuggingFaceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareIDCKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareImpalaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareInformaticaCatalogDiscoveryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareInformaticaDataExplorerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareIntercomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareJiraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareJiraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareKnowledgeBases"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareLegoraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareLinearAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMariaDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMetaAdsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMondayAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMongoAtlasDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMongoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMoodysAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMSExchangeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMSTeamsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareMySqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareNetDocumentsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareNewRelicAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareNotionAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareOneDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareOneDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareOneNoteAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareOpenAPIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareOpenSearchDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareOracleDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePagerDutyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePagerDutyAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePayPalDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePlugin"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePointAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePointKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePostgreSqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SharePrestoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareQBusinessKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareQuickBooksAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareRadiantDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareRdsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareRedshiftAutoDiscoveredDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareRedshiftManualDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareS3AnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareS3DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareS3KnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareS3TablesDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSalesforceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSalesforceDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSandPGlobalEnergyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSandPGMIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSAPBillOfMaterialAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSAPBusinessPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSapHanaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSAPMaterialStockAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSAPPhysicalInventoryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSAPProductMasterDataAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareServiceNowAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareServiceNowDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSharePointAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSharePointKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareShopifyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSkill"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSkillWithNamespace"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSlackAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSmartsheetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSnowFlakeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSnowflakeDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSpace"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSparkDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSqlServerDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareSquareDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareStarburstDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareTableauAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareTeradataDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareTextractAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareTimestreamDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareTrinoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareTwitterDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareVeriskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareVisierAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareWebCrawlerKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareWhatsAppAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareZapierAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareZendeskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareZoomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShareZoomInfoAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ShopifyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Skill"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SlackAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SmartsheetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SnowFlakeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SnowflakeDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Space"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SparkDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SqlServerDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SquareDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_StarburstDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Story"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_SubscribeDashboardEmailReport"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TableauAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TaskManagement"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TeradataDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TextractAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TimestreamDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Topic"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_Trigger"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TrinoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_TwitterDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateAdobeAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateAthenaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateAuroraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateDatabricksDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateDb2DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateDenodoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateDocumentDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateDremioDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateDynamoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateExasolDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateFileDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateGitHubDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateGoogleAnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateGoogleBigQueryDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateGoogleSheetsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateImpalaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateJiraDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateMariaDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateMongoAtlasDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateMongoDbDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateMySqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateOpenSearchDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateOracleDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdatePayPalDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdatePostgreSqlDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdatePrestoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateRadiantDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateRdsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateRedshiftAutoDiscoveredDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateRedshiftManualDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateS3AnalyticsDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateS3DataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateS3TablesDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateSalesforceDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateSapHanaDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateServiceNowDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateSnowflakeDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateSparkDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateSqlServerDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateSquareDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateStarburstDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateTeradataDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateTimestreamDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateTrinoDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UpdateTwitterDataSource"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAdobeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAgentWebSearch"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAirtableAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAmazonBedrockARSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAmazonBedrockFSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAmazonBedrockKRSAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAmazonSellingPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAmazonSThreeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAmplitudeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAsanaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseAWSEventsCentralAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBambooHRAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBedrockManagedKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBedrockModel"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBeeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBoxAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBoxKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseBrowserExtension"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseCanvaAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseCiscoWebexMeetingsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseCiscoWebexVidcastAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseClioAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseComprehendAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseComprehendMedicalAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseConfluenceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseConfluenceKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseDocusignAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseDropboxAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseDunAndBradstreetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseEpiqAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseExcelAddInExtension"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseFactSetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseFigmaAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGenericHTTPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGithubAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGmailAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGongAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleAnalyticsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleCalendarAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleChatAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleDocsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleMeetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleSheetsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseGoogleSlidesAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseHarveyLegalAIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseHGInsightsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseHubspotAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseHuggingFaceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseIDCKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseInformaticaCatalogDiscoveryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseInformaticaDataExplorerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseIntercomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseJiraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseLegoraAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseLinearAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseLocalMCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseMCPAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseMetaAdsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseMondayAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseMoodysAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseMSExchangeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseMSTeamsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseNetDocumentsAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseNewRelicAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseNotionAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseOneDriveAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseOneDriveKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseOneNoteAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseOpenAPIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseOutlookAddInExtension"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UsePagerDutyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UsePagerDutyAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UsePowerpointAddInExtension"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseQBusinessKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseQuickBooksAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseS3KnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSalesforceAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSandPGlobalEnergyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSandPGMIAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSAPBillOfMaterialAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSAPBusinessPartnerAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSAPMaterialStockAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSAPPhysicalInventoryAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSAPProductMasterDataAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseServiceNowAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSharePointAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSharePointKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseShopifyAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSlackAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSmartApproval"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSmartsheetAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseSnowFlakeAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseTableauAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseTextractAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseVeriskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseVisierAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseVoiceMode"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseWebCrawlerKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseWhatsAppAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseWordAddInExtension"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseZapierAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseZendeskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseZoomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_UseZoomInfoAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_VeriskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ViewAccountSPICECapacity"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_VisierAgentAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_WebCrawlerKnowledgeBase"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_WhatsAppAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ZapierAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ZendeskAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ZoomAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "Capabilities_ZoomInfoAction"=@("New-QSCustomPermission","Update-QSCustomPermission")
    "ClientCredentialsGrantMetadata_ClientCredentialsSource"=@("New-QSActionConnector","Update-QSActionConnector")
    "ClientSecretConfiguration_ClientSecretSourceType"=@("New-QSAccessControlApplicationSecret")
    "Configuration_Typography_AxisLabelFontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_AxisLabelFontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_AxisTitleFontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_AxisTitleFontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_ControlTitleFontConfiguration_FontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_ControlTitleFontConfiguration_TextAlignment"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_DataLabelFontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_DataLabelFontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_LegendTitleFontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_LegendTitleFontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_LegendValueFontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_LegendValueFontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualSubtitleFontConfiguration_FontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontSize_Relative"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "Configuration_Typography_VisualTitleFontConfiguration_FontConfiguration_FontWeight_Name"=@("New-QSTheme","Update-QSTheme")
    "DashboardsQAStatus"=@("Update-QSDashboardsQAConfiguration")
    "DataLabelFontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "DataLabelFontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "DataPointDrillUpDownOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "DataPointMenuLabelOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "DataPointTooltipOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "DataQAEnabledOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "DataSourceParameters_DatabricksParameters_AuthenticationType"=@("New-QSDataSource","Update-QSDataSource")
    "DataSourceParameters_GoogleDriveParameters_AuthType"=@("New-QSDataSource","Update-QSDataSource")
    "DataSourceParameters_OneDriveParameters_AuthType"=@("New-QSDataSource","Update-QSDataSource")
    "DataSourceParameters_SharePointParameters_AuthType"=@("New-QSDataSource","Update-QSDataSource")
    "DataSourceType"=@("New-QSOAuthClientApplication","Update-QSOAuthClientApplication")
    "DataStoriesSharingOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "DefaultNewSheetConfiguration_SheetContentType"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "Definition_Options_VisualMessages_NoDataMessage_DescriptionVisibility"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "Definition_Options_VisualMessages_NoDataMessage_LinkVisibility"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "Definition_Options_VisualMessages_NoDataMessage_TitleVisibility"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "Edition"=@("New-QSAccountSubscription")
    "EmailAlert_AlertStatus"=@("Write-QSDataSetRefreshProperty")
    "ExecutiveSummaryOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "ExportFormat"=@("Start-QSAssetBundleExportJob")
    "ExportHiddenFieldsOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "ExportToCSVOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "ExportWithHiddenFieldsOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "FailureAction"=@("Start-QSAssetBundleImportJob")
    "FolderType"=@("New-QSFolder")
    "HighlightOperation_Trigger"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "IdentityStore"=@("New-QSNamespace")
    "IdentityType"=@("Get-QSDashboardEmbedUrl","Register-QSUser")
    "IdpAuthorizingConfiguration_IdpAuthorizingType"=@("New-QSAccessControlApplication","Update-QSAccessControlApplication")
    "ImportMode"=@("New-QSDataSet","Update-QSDataSet")
    "InboundConnectorConfiguration_InboundConnectorType"=@("New-QSInboundConnector","Update-QSInboundConnector")
    "InboundConnectorStatus"=@("Update-QSInboundConnector")
    "IncludeFolderMember"=@("Start-QSAssetBundleExportJob")
    "IncludeGeneratedAnswer"=@("Search-QSQAResult")
    "IncludeQuickSightQIndex"=@("Search-QSQAResult")
    "IngestionType"=@("New-QSIngestion")
    "LegendTitleFontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "LegendTitleFontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "LegendValueFontConfiguration_FontDecoration"=@("New-QSTheme","Update-QSTheme")
    "LegendValueFontConfiguration_FontStyle"=@("New-QSTheme","Update-QSTheme")
    "LookbackWindow_SizeUnit"=@("Write-QSDataSetRefreshProperty")
    "MediaExtractionConfiguration_AudioExtractionConfiguration_AudioExtractionStatus"=@("New-QSKnowledgeBase","Update-QSKnowledgeBase")
    "MediaExtractionConfiguration_ImageExtractionConfiguration_ImageExtractionStatus"=@("New-QSKnowledgeBase","Update-QSKnowledgeBase")
    "MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionStatus"=@("New-QSKnowledgeBase","Update-QSKnowledgeBase")
    "MediaExtractionConfiguration_VideoExtractionConfiguration_VideoExtractionType"=@("New-QSKnowledgeBase","Update-QSKnowledgeBase")
    "MemberType"=@("New-QSFolderMembership","Remove-QSFolderMembership")
    "OAuthClientAuthenticationType"=@("New-QSOAuthClientApplication")
    "Options_QBusinessInsightsStatus"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "Options_WeekStart"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "PaperCanvasSizeOptions_PaperOrientation"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "PaperCanvasSizeOptions_PaperSize"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "PersonalizationMode"=@("Update-QSQPersonalizationConfiguration")
    "PolicyType"=@("Get-QSPolicyAssignment")
    "PrincipalType"=@("Get-QSPrincipalsForPolicyList")
    "ProviderConfig_MicrosoftPurview_UnmappedAction"=@("New-QSDlpSetting","Update-QSDlpSetting")
    "ProviderOutageAction"=@("New-QSDlpSetting","Update-QSDlpSetting")
    "ProviderType"=@("New-QSDlpSetting","Update-QSDlpSetting")
    "PublishOption"=@("Update-QSTopicV2")
    "PublishState"=@("Get-QSFlowDetail")
    "PurchaseMode"=@("Update-QSSPICECapacityConfiguration")
    "QSearchStatus"=@("Update-QSQuickSightQSearchConfiguration")
    "QueryExecutionOptions_QueryExecutionMode"=@("New-QSAnalysis","New-QSTemplate","Update-QSAnalysis","Update-QSTemplate")
    "QuickAuthenticationConfiguration_QuickAuthenticationType"=@("New-QSAccessControlApplication","Update-QSAccessControlApplication")
    "QuickSuiteActionsOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "RefreshOnDay_DayOfWeek"=@("New-QSRefreshSchedule","Update-QSRefreshSchedule")
    "RefreshSchedule_TopicScheduleType"=@("New-QSTopicRefreshSchedule","Update-QSTopicRefreshSchedule")
    "ResourceType"=@("Get-QSLimitsProfileList")
    "Role"=@("Get-QSRoleCustomPermission","Get-QSRoleMembershipList","New-QSRoleMembership","Remove-QSRoleCustomPermission","Remove-QSRoleMembership","Update-QSRoleCustomPermission","Update-QSUser")
    "RoleType"=@("Update-QSResourcePermission")
    "RowLevelPermissionDataSet_FormatVersion"=@("New-QSDataSet","Update-QSDataSet")
    "RowLevelPermissionDataSet_PermissionPolicy"=@("New-QSDataSet","Update-QSDataSet")
    "RowLevelPermissionDataSet_Status"=@("New-QSDataSet","Update-QSDataSet")
    "RowLevelPermissionTagConfiguration_Status"=@("New-QSDataSet","Update-QSDataSet")
    "Schedule_RefreshType"=@("New-QSRefreshSchedule","Update-QSRefreshSchedule")
    "ScheduleFrequency_Interval"=@("New-QSKnowledgeBaseRefreshSchedule","New-QSRefreshSchedule","Update-QSKnowledgeBaseRefreshSchedule","Update-QSRefreshSchedule")
    "ScheduleFrequency_RefreshOnDay_DayOfWeek"=@("New-QSKnowledgeBaseRefreshSchedule","Update-QSKnowledgeBaseRefreshSchedule")
    "ScreenCanvasSizeOptions_ResizeOption"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "SelfUpgradeStatus"=@("Update-QSSelfUpgradeConfiguration")
    "Service"=@("Remove-QSIdentityPropagationConfig","Update-QSIdentityPropagationConfig")
    "SharingModel"=@("New-QSFolder")
    "SheetControlsOption_VisibilityState"=@("New-QSDashboard","Update-QSDashboard")
    "SheetLayoutElementMaximizationOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "SnowflakeParameters_AuthenticationType"=@("New-QSDataSource","Update-QSDataSource")
    "SortBy"=@("Get-QSUsersIndexCapacityList")
    "SortBy_SortByField"=@("Search-QSKnowledgeBasis")
    "SortBy_SortOrder"=@("Search-QSKnowledgeBasis")
    "SortOrder"=@("Get-QSUsersIndexCapacityList")
    "StarburstParameters_AuthenticationType"=@("New-QSDataSource","Update-QSDataSource")
    "StarburstParameters_ProductType"=@("New-QSDataSource","Update-QSDataSource")
    "State"=@("New-QSKnowledgeBaseRefreshSchedule","Update-QSKnowledgeBaseRefreshSchedule")
    "Status"=@("Update-QSAccessControlApplication")
    "Topic_UserExperienceVersion"=@("New-QSTopic","Update-QSTopic")
    "Type"=@("Get-QSThemeList","New-QSActionConnector","New-QSDataSource")
    "UseAs"=@("New-QSDataSet")
    "UserRole"=@("Register-QSUser")
    "ValidationStrategy_Mode"=@("New-QSAnalysis","New-QSDashboard","New-QSTemplate","Update-QSAnalysis","Update-QSDashboard","Update-QSTemplate")
    "Visibility"=@("Update-QSAppPermission")
    "VisualAxisSortOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "VisualMenuOption_AvailabilityStatus"=@("New-QSDashboard","Update-QSDashboard")
    "VisualSubtitleFontConfiguration_TextAlignment"=@("New-QSTheme","Update-QSTheme")
    "VisualSubtitleFontConfiguration_TextTransform"=@("New-QSTheme","Update-QSTheme")
    "VisualTitleFontConfiguration_TextAlignment"=@("New-QSTheme","Update-QSTheme")
    "VisualTitleFontConfiguration_TextTransform"=@("New-QSTheme","Update-QSTheme")
    "WebCrawlerParameters_WebCrawlerAuthType"=@("New-QSDataSource","Update-QSDataSource")
}

_awsArgumentCompleterRegistration $QS_Completers $QS_map

$QS_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.QS.$($commandName.Replace('-', ''))Cmdlet]"
    if (-not $cmdletType) {
        return
    }
    $awsCmdletAttribute = $cmdletType.GetCustomAttributes([Amazon.PowerShell.Common.AWSCmdletAttribute], $false)
    if (-not $awsCmdletAttribute) {
        return
    }
    $type = $awsCmdletAttribute.SelectReturnType
    if (-not $type) {
        return
    }

    $splitSelect = $wordToComplete -Split '\.'
    $splitSelect | Select-Object -First ($splitSelect.Length - 1) | ForEach-Object {
        $propertyName = $_
        $properties = $type.GetProperties(('Instance', 'Public', 'DeclaredOnly')) | Where-Object { $_.Name -ieq $propertyName }
        if ($properties.Length -ne 1) {
            break
        }
        $type = $properties.PropertyType
        $prefix += "$($properties.Name)."

        $asEnumerableType = $type.GetInterface('System.Collections.Generic.IEnumerable`1')
        if ($asEnumerableType -and $type -ne [System.String]) {
            $type =  $asEnumerableType.GetGenericArguments()[0]
        }
    }

    $v = @( '*' )
    $properties = $type.GetProperties(('Instance', 'Public', 'DeclaredOnly')).Name | Sort-Object
    if ($properties) {
        $v += ($properties | ForEach-Object { $prefix + $_ })
    }
    $parameters = $cmdletType.GetProperties(('Instance', 'Public')) | Where-Object { $_.GetCustomAttributes([System.Management.Automation.ParameterAttribute], $true) } | Select-Object -ExpandProperty Name | Sort-Object
    if ($parameters) {
        $v += ($parameters | ForEach-Object { "^$_" })
    }

    $v |
        Where-Object { $_ -match "^$([System.Text.RegularExpressions.Regex]::Escape($wordToComplete)).*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$QS_SelectMap = @{
    "Select"=@("Set-QSBatchCreateTopicReviewedAnswer",
               "Remove-QSKnowledgeBaseBatch",
               "Remove-QSPolicyAssignmentByPolicyBatch",
               "Set-QSBatchDeleteTopicReviewedAnswer",
               "Get-QSUserLimitDetailBatch",
               "Write-QSPolicyAssignmentByPolicyBatch",
               "Stop-QSIngestion",
               "New-QSAccessControlApplication",
               "New-QSAccessControlApplicationSecret",
               "New-QSAccountCustomization",
               "New-QSAccountSubscription",
               "New-QSActionConnector",
               "New-QSAgent",
               "New-QSAnalysis",
               "New-QSApprovalPolicy",
               "New-QSBrand",
               "New-QSCustomPermission",
               "New-QSDashboard",
               "New-QSDataSet",
               "New-QSDataSource",
               "New-QSDlpSetting",
               "New-QSFlow",
               "New-QSFolder",
               "New-QSFolderMembership",
               "New-QSGroup",
               "New-QSGroupMembership",
               "New-QSIAMPolicyAssignment",
               "New-QSInboundConnector",
               "New-QSIngestion",
               "New-QSKnowledgeBase",
               "New-QSKnowledgeBaseRefreshSchedule",
               "New-QSLimitsProfile",
               "New-QSNamespace",
               "New-QSOAuthClientApplication",
               "New-QSRefreshSchedule",
               "New-QSRoleMembership",
               "New-QSSpace",
               "New-QSTemplate",
               "New-QSTemplateAlias",
               "New-QSTheme",
               "New-QSThemeAlias",
               "New-QSTopic",
               "New-QSTopicRefreshSchedule",
               "New-QSTopicV2",
               "New-QSVPCConnection",
               "Remove-QSAccessControlApplication",
               "Remove-QSAccessControlApplicationSecret",
               "Remove-QSAccountCustomization",
               "Remove-QSAccountCustomPermission",
               "Remove-QSAccountSubscription",
               "Remove-QSActionConnector",
               "Remove-QSAgent",
               "Remove-QSAnalysis",
               "Remove-QSApp",
               "Remove-QSApprovalPolicy",
               "Remove-QSBrand",
               "Remove-QSBrandAssignment",
               "Remove-QSCustomPermission",
               "Remove-QSDashboard",
               "Remove-QSDataSet",
               "Remove-QSDataSetRefreshProperty",
               "Remove-QSDataSource",
               "Remove-QSDefaultQBusinessApplication",
               "Remove-QSDlpSetting",
               "Remove-QSFlow",
               "Remove-QSFolder",
               "Remove-QSFolderMembership",
               "Remove-QSGroup",
               "Remove-QSGroupMembership",
               "Remove-QSIAMPolicyAssignment",
               "Remove-QSIdentityPropagationConfig",
               "Remove-QSInboundConnector",
               "Remove-QSKnowledgeBase",
               "Remove-QSKnowledgeBaseRefreshSchedule",
               "Remove-QSLimitsProfile",
               "Remove-QSNamespace",
               "Remove-QSOAuthClientApplication",
               "Remove-QSPolicyAssignment",
               "Remove-QSRefreshSchedule",
               "Remove-QSRoleCustomPermission",
               "Remove-QSRoleMembership",
               "Remove-QSSpace",
               "Remove-QSTemplate",
               "Remove-QSTemplateAlias",
               "Remove-QSTheme",
               "Remove-QSThemeAlias",
               "Remove-QSTopic",
               "Remove-QSTopicRefreshSchedule",
               "Remove-QSTopicV2",
               "Remove-QSUser",
               "Remove-QSUserByPrincipalId",
               "Remove-QSUserCustomPermission",
               "Remove-QSVPCConnection",
               "Get-QSAccessControlApplicationDetail",
               "Get-QSAccountCustomization",
               "Get-QSAccountCustomPermission",
               "Get-QSAccountSetting",
               "Get-QSAccountSubscription",
               "Get-QSActionConnector",
               "Get-QSActionConnectorPermission",
               "Get-QSAgentDetail",
               "Get-QSAgentPermissionDetail",
               "Get-QSAnalysis",
               "Get-QSAnalysisDefinition",
               "Get-QSAnalysisPermission",
               "Get-QSAppDetail",
               "Get-QSAppPermissionDetail",
               "Get-QSApprovalPolicyDetail",
               "Get-QSAssetBundleExportJob",
               "Get-QSAssetBundleImportJob",
               "Get-QSAutomationJobDetail",
               "Get-QSBrand",
               "Get-QSBrandAssignment",
               "Get-QSBrandPublishedVersion",
               "Get-QSCustomPermission",
               "Get-QSDashboard",
               "Get-QSDashboardDefinition",
               "Get-QSDashboardPermission",
               "Get-QSDashboardSnapshotJob",
               "Get-QSDashboardSnapshotJobResult",
               "Get-QSDashboardsQAConfiguration",
               "Get-QSDataSet",
               "Get-QSDataSetPermission",
               "Get-QSDataSetRefreshProperty",
               "Get-QSDataSource",
               "Get-QSDataSourcePermission",
               "Get-QSDefaultQBusinessApplication",
               "Get-QSDlpSettingDetail",
               "Get-QSFlowDetail",
               "Get-QSFolder",
               "Get-QSFolderPermission",
               "Get-QSFolderResolvedPermission",
               "Get-QSGroup",
               "Get-QSGroupMembership",
               "Get-QSIAMPolicyAssignment",
               "Get-QSInboundConnectorDetail",
               "Get-QSIngestion",
               "Get-QSIpRestriction",
               "Get-QSKeyRegistration",
               "Get-QSKnowledgeBaseDetail",
               "Get-QSKnowledgeBasePermissionDetail",
               "Get-QSKnowledgeBaseRefreshScheduleDetail",
               "Get-QSLimitsProfileDetail",
               "Get-QSNamespace",
               "Get-QSOAuthClientApplicationDetail",
               "Get-QSQPersonalizationConfiguration",
               "Get-QSQuickSightQSearchConfiguration",
               "Get-QSRefreshSchedule",
               "Get-QSResourcePermissionDetail",
               "Get-QSRoleCustomPermission",
               "Get-QSSelfUpgradeConfigurationDetail",
               "Get-QSSpaceDetail",
               "Get-QSSpacePermissionDetail",
               "Get-QSTemplate",
               "Get-QSTemplateAlias",
               "Get-QSTemplateDefinition",
               "Get-QSTemplatePermission",
               "Get-QSTheme",
               "Get-QSThemeAlias",
               "Get-QSThemePermission",
               "Get-QSTopic",
               "Get-QSTopicPermission",
               "Get-QSTopicPermissionsV2Detail",
               "Get-QSTopicRefresh",
               "Get-QSTopicRefreshSchedule",
               "Get-QSTopicV2Detail",
               "Get-QSUser",
               "Get-QSVPCConnection",
               "New-QSEmbedUrlForAnonymousUser",
               "New-QSEmbedUrlForRegisteredUser",
               "Initialize-QSEmbedUrlForRegisteredUserWithIdentity",
               "Get-QSDashboardEmbedUrl",
               "Get-QSFlowMetadata",
               "Get-QSFlowPermission",
               "Get-QSIdentityContext",
               "Get-QSPolicyAssignment",
               "Get-QSSessionEmbedUrl",
               "Get-QSAccessControlApplicationList",
               "Get-QSActionConnectorList",
               "Get-QSAgentList",
               "Get-QSAnalysisList",
               "Get-QSApprovalPolicyList",
               "Get-QSAppList",
               "Get-QSAssetBundleExportJobList",
               "Get-QSAssetBundleImportJobList",
               "Get-QSBrandList",
               "Get-QSCustomPermissionList",
               "Get-QSDashboardList",
               "Get-QSDashboardVersionList",
               "Get-QSDataSetList",
               "Get-QSDataSourceList",
               "Get-QSDlpSettingList",
               "Get-QSFlowList",
               "Get-QSFolderMemberList",
               "Get-QSFolderList",
               "Get-QSFoldersForResourceList",
               "Get-QSGroupMembershipList",
               "Get-QSGroupList",
               "Get-QSIAMPolicyAssignmentList",
               "Get-QSIAMPolicyAssignmentsForUserList",
               "Get-QSIdentityPropagationConfigList",
               "Get-QSInboundConnectorApplicationAssociationList",
               "Get-QSInboundConnectorList",
               "Get-QSIngestionList",
               "Get-QSKnowledgeBaseRefreshScheduleList",
               "Get-QSKnowledgeBasisList",
               "Get-QSLimitsProfileList",
               "Get-QSNamespaceList",
               "Get-QSOAuthClientApplicationList",
               "Get-QSPrincipalsForPolicyList",
               "Get-QSRefreshScheduleList",
               "Get-QSRoleMembershipList",
               "Get-QSSelfUpgradeList",
               "Get-QSSpaceResourceList",
               "Get-QSSpaceList",
               "Get-QSResourceTag",
               "Get-QSTemplateAliasList",
               "Get-QSTemplateList",
               "Get-QSTemplateVersionList",
               "Get-QSThemeAliasList",
               "Get-QSThemeList",
               "Get-QSThemeVersionList",
               "Get-QSTopicRefreshScheduleList",
               "Get-QSTopicReviewedAnswerList",
               "Get-QSTopicList",
               "Get-QSTopicsV2List",
               "Get-QSUserGroupList",
               "Get-QSUserList",
               "Get-QSUsersIndexCapacityList",
               "Get-QSVPCConnectionList",
               "Search-QSQAResult",
               "Write-QSDataSetRefreshProperty",
               "Write-QSPolicyAssignment",
               "Register-QSUser",
               "Restore-QSAnalysis",
               "Search-QSActionConnector",
               "Search-QSAgent",
               "Search-QSAnalysis",
               "Search-QSApp",
               "Search-QSDashboard",
               "Search-QSDataSet",
               "Search-QSDataSource",
               "Search-QSFlow",
               "Search-QSFolder",
               "Find-QSGroup",
               "Search-QSKnowledgeBasis",
               "Search-QSSpace",
               "Search-QSTopic",
               "Search-QSTopicsV2",
               "Start-QSAssetBundleExportJob",
               "Start-QSAssetBundleImportJob",
               "Start-QSAutomationJob",
               "Start-QSDashboardSnapshotJob",
               "Start-QSDashboardSnapshotJobSchedule",
               "Add-QSResourceTag",
               "Remove-QSResourceTag",
               "Update-QSAccessControlApplication",
               "Update-QSAccessControlApplicationSecret",
               "Update-QSAccountCustomization",
               "Update-QSAccountCustomPermission",
               "Update-QSAccountSetting",
               "Update-QSActionConnector",
               "Update-QSActionConnectorPermission",
               "Update-QSAgent",
               "Update-QSAgentPermission",
               "Update-QSAnalysis",
               "Update-QSAnalysisPermission",
               "Update-QSApplicationWithTokenExchangeGrant",
               "Update-QSAppPermission",
               "Update-QSApprovalPolicy",
               "Update-QSBrand",
               "Update-QSBrandAssignment",
               "Update-QSBrandPublishedVersion",
               "Update-QSCustomPermission",
               "Update-QSDashboard",
               "Update-QSDashboardLink",
               "Update-QSDashboardPermission",
               "Update-QSDashboardPublishedVersion",
               "Update-QSDashboardsQAConfiguration",
               "Update-QSDataSet",
               "Update-QSDataSetPermission",
               "Update-QSDataSource",
               "Update-QSDataSourcePermission",
               "Update-QSDefaultQBusinessApplication",
               "Update-QSDlpSetting",
               "Update-QSFlow",
               "Update-QSFlowPermission",
               "Update-QSFolder",
               "Update-QSFolderPermission",
               "Update-QSGroup",
               "Update-QSIAMPolicyAssignment",
               "Update-QSIdentityPropagationConfig",
               "Update-QSInboundConnector",
               "Update-QSInboundConnectorApplicationAssociation",
               "Update-QSIpRestriction",
               "Update-QSKeyRegistration",
               "Update-QSKnowledgeBase",
               "Update-QSKnowledgeBasePermission",
               "Update-QSKnowledgeBaseRefreshSchedule",
               "Update-QSLimitsProfile",
               "Update-QSOAuthClientApplication",
               "Update-QSPublicSharingSetting",
               "Update-QSQPersonalizationConfiguration",
               "Update-QSQuickSightQSearchConfiguration",
               "Update-QSRefreshSchedule",
               "Update-QSResourcePermission",
               "Update-QSRoleCustomPermission",
               "Update-QSSelfUpgrade",
               "Update-QSSelfUpgradeConfiguration",
               "Update-QSSpace",
               "Update-QSSpacePermission",
               "Update-QSSpaceResource",
               "Update-QSSPICECapacityConfiguration",
               "Update-QSTemplate",
               "Update-QSTemplateAlias",
               "Update-QSTemplatePermission",
               "Update-QSTheme",
               "Update-QSThemeAlias",
               "Update-QSThemePermission",
               "Update-QSTopic",
               "Update-QSTopicPermission",
               "Update-QSTopicPermissionsV2",
               "Update-QSTopicRefreshSchedule",
               "Update-QSTopicV2",
               "Update-QSUser",
               "Update-QSUserCustomPermission",
               "Update-QSVPCConnection")
}

_awsArgumentCompleterRegistration $QS_SelectCompleters $QS_SelectMap

