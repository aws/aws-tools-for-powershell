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

# Argument completions for service AWS SecurityHub


$SHUB_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.SecurityHub.AllowedOperators
        {
            ($_ -eq "New-SHUBAutomationRuleV2/Criteria_ResourceCriteria_CompositeOperator") -Or
            ($_ -eq "Update-SHUBAutomationRuleV2/Criteria_ResourceCriteria_CompositeOperator") -Or
            ($_ -eq "Get-SHUBFindingsTrendsV2/Filters_CompositeOperator") -Or
            ($_ -eq "Get-SHUBFindingsV2/Filters_CompositeOperator") -Or
            ($_ -eq "Get-SHUBResourcesTrendsV2/Filters_CompositeOperator") -Or
            ($_ -eq "Get-SHUBResourcesV2/Filters_CompositeOperator") -Or
            ($_ -eq "Get-SHUBSoftwareResourcesV2/Filters_CompositeOperator") -Or
            ($_ -eq "Get-SHUBSoftwareV2/Filters_CompositeOperator") -Or
            ($_ -eq "New-SHUBAutomationRuleV2/OcsfFindingCriteria_CompositeOperator") -Or
            ($_ -eq "Update-SHUBAutomationRuleV2/OcsfFindingCriteria_CompositeOperator") -Or
            ($_ -eq "Start-SHUBExportJobV2/OutputConfiguration_Findings_Filters_CompositeOperator")
        }
        {
            $v = "AND","OR"
            break
        }

        # Amazon.SecurityHub.AssociationType
        "Get-SHUBConfigurationPolicyAssociationList/Filters_AssociationType"
        {
            $v = "APPLIED","INHERITED"
            break
        }

        # Amazon.SecurityHub.AutoDeploymentMode
        {
            ($_ -eq "New-SHUBProviderDeployment/AutoDeploymentMode") -Or
            ($_ -eq "Update-SHUBProviderDeployment/AutoDeploymentMode")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.SecurityHub.AutoEnableStandards
        "Update-SHUBOrganizationConfiguration/AutoEnableStandard"
        {
            $v = "DEFAULT","NONE"
            break
        }

        # Amazon.SecurityHub.ConfigurationPolicyAssociationStatus
        "Get-SHUBConfigurationPolicyAssociationList/Filters_AssociationStatus"
        {
            $v = "DISABLED","FAILED","PENDING","SUCCESS"
            break
        }

        # Amazon.SecurityHub.ConnectorProviderName
        "Get-SHUBConnectorsV2List/ProviderName"
        {
            $v = "AZURE","GCP","JIRA_CLOUD","SERVICENOW"
            break
        }

        # Amazon.SecurityHub.ConnectorStatus
        "Get-SHUBConnectorsV2List/ConnectorStatus"
        {
            $v = "CONNECTED","DEGRADED","FAILED_TO_CONNECT","PENDING_AUTHORIZATION","PENDING_CONFIGURATION","UNKNOWN"
            break
        }

        # Amazon.SecurityHub.ControlFindingGenerator
        {
            ($_ -eq "Enable-SHUBSecurityHub/ControlFindingGenerator") -Or
            ($_ -eq "Update-SHUBSecurityHubConfiguration/ControlFindingGenerator")
        }
        {
            $v = "SECURITY_CONTROL","STANDARD_CONTROL"
            break
        }

        # Amazon.SecurityHub.ControlStatus
        "Update-SHUBStandardsControl/ControlStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.SecurityHub.CspmConnectorProviderName
        "Get-SHUBConnectorList/ProviderName"
        {
            $v = "AZURE","GCP"
            break
        }

        # Amazon.SecurityHub.CspmConnectorStatus
        "Get-SHUBConnectorList/ConnectorStatus"
        {
            $v = "CONNECTED","DEGRADED","FAILED_TO_CONNECT","UNKNOWN"
            break
        }

        # Amazon.SecurityHub.CspmEnablementStatus
        "Get-SHUBConnectorList/EnablementStatus"
        {
            $v = "ENABLED","PENDING_DELETION","PENDING_ENABLEMENT","PENDING_UPDATE"
            break
        }

        # Amazon.SecurityHub.DeploymentTargetType
        {
            ($_ -eq "New-SHUBProviderDeployment/DeploymentTargets_TargetType") -Or
            ($_ -eq "Update-SHUBProviderDeployment/DeploymentTargets_TargetType")
        }
        {
            $v = "ALL_ACCOUNTS","ORGANIZATIONAL_UNITS"
            break
        }

        # Amazon.SecurityHub.EnablementStatus
        "Get-SHUBConnectorsV2List/EnablementStatus"
        {
            $v = "ENABLED","FAILED_TO_DELETE","FAILED_TO_ENABLE","FAILED_TO_UPDATE","PENDING_DELETION","PENDING_ENABLEMENT","PENDING_UPDATE"
            break
        }

        # Amazon.SecurityHub.EncryptionKeyType
        {
            ($_ -eq "New-SHUBProviderTenant/EncryptionKeyType") -Or
            ($_ -eq "Update-SHUBProviderTenant/EncryptionKeyType")
        }
        {
            $v = "AWS_OWNED_KEY","CUSTOMER_MANAGED_KEY"
            break
        }

        # Amazon.SecurityHub.ExportDataType
        "Get-SHUBExportJobsV2List/DataType"
        {
            $v = "FINDINGS"
            break
        }

        # Amazon.SecurityHub.ExportStatus
        "Get-SHUBExportJobsV2List/Status"
        {
            $v = "CANCELLED","FAILED","RUNNING","SUCCEEDED"
            break
        }

        # Amazon.SecurityHub.FeatureName
        {
            ($_ -eq "Disable-SHUBSecurityHubFeatureV2/FeatureName") -Or
            ($_ -eq "Enable-SHUBSecurityHubFeatureV2/FeatureName")
        }
        {
            $v = "NETWORK_SCANNING"
            break
        }

        # Amazon.SecurityHub.FindingsExportFormat
        "Start-SHUBExportJobV2/OutputConfiguration_Findings_Format"
        {
            $v = "CSV","OCSF_JSON"
            break
        }

        # Amazon.SecurityHub.GcpScopeType
        {
            ($_ -eq "New-SHUBConnector/Provider_GCP_ScopeConfiguration_ScopeType") -Or
            ($_ -eq "New-SHUBConnectorV2/Provider_GCP_ScopeConfiguration_ScopeType") -Or
            ($_ -eq "Update-SHUBConnector/Provider_GCP_ScopeConfiguration_ScopeType") -Or
            ($_ -eq "Update-SHUBConnectorV2/Provider_GCP_ScopeConfiguration_ScopeType")
        }
        {
            $v = "ORGANIZATION","PROJECT"
            break
        }

        # Amazon.SecurityHub.GuidanceFormat
        "Get-SHUBRemediationsV2/GuidanceFormat"
        {
            $v = "All","AwsCli","Cdk","Cli","CloudFormation","IaC","Python","Template","Terraform"
            break
        }

        # Amazon.SecurityHub.OrganizationConfigurationConfigurationType
        "Update-SHUBOrganizationConfiguration/OrganizationConfiguration_ConfigurationType"
        {
            $v = "CENTRAL","LOCAL"
            break
        }

        # Amazon.SecurityHub.OrganizationConfigurationStatus
        "Update-SHUBOrganizationConfiguration/OrganizationConfiguration_Status"
        {
            $v = "DISABLED","ENABLED","FAILED","PENDING"
            break
        }

        # Amazon.SecurityHub.ProvisioningStatus
        "Write-SHUBProviderParameter/ProvisioningStatus"
        {
            $v = "ACKNOWLEDGED","COMPLETED","FAILED","IN_PROGRESS"
            break
        }

        # Amazon.SecurityHub.RecordState
        "Update-SHUBFinding/RecordState"
        {
            $v = "ACTIVE","ARCHIVED"
            break
        }

        # Amazon.SecurityHub.RuleStatus
        "New-SHUBAutomationRule/RuleStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.SecurityHub.RuleStatusV2
        {
            ($_ -eq "New-SHUBAutomationRuleV2/RuleStatus") -Or
            ($_ -eq "Update-SHUBAutomationRuleV2/RuleStatus")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.SecurityHub.ScopeType
        {
            ($_ -eq "New-SHUBConnector/Provider_Azure_ScopeConfiguration_ScopeType") -Or
            ($_ -eq "New-SHUBConnectorV2/Provider_Azure_ScopeConfiguration_ScopeType") -Or
            ($_ -eq "Update-SHUBConnector/Provider_Azure_ScopeConfiguration_ScopeType") -Or
            ($_ -eq "Update-SHUBConnectorV2/Provider_Azure_ScopeConfiguration_ScopeType")
        }
        {
            $v = "SUBSCRIPTION","TENANT"
            break
        }

        # Amazon.SecurityHub.SecurityHubFeature
        {
            ($_ -eq "Disable-SHUBOrganizationAdminAccount/Feature") -Or
            ($_ -eq "Enable-SHUBOrganizationAdminAccount/Feature") -Or
            ($_ -eq "Get-SHUBOrganizationAdminAccountList/Feature")
        }
        {
            $v = "SecurityHub","SecurityHubV2"
            break
        }

        # Amazon.SecurityHub.SecurityHubPlan
        {
            ($_ -eq "Enable-SHUBSecurityHubV2/SecurityHubPlan") -Or
            ($_ -eq "Update-SHUBSecurityHubV2/SecurityHubPlan")
        }
        {
            $v = "SECURITYHUB","SECURITYHUB_ESSENTIALS"
            break
        }

        # Amazon.SecurityHub.SeverityLabel
        "Update-SHUBFindingsBatch/Severity_Label"
        {
            $v = "CRITICAL","HIGH","INFORMATIONAL","LOW","MEDIUM"
            break
        }

        # Amazon.SecurityHub.SortOrder
        {
            ($_ -eq "Get-SHUBFindingStatisticsV2/SortOrder") -Or
            ($_ -eq "Get-SHUBResourcesStatisticsV2/SortOrder") -Or
            ($_ -eq "Get-SHUBSoftwareStatisticsV2/SortOrder")
        }
        {
            $v = "asc","desc"
            break
        }

        # Amazon.SecurityHub.TicketCreationMode
        "New-SHUBTicketV2/Mode"
        {
            $v = "DRYRUN"
            break
        }

        # Amazon.SecurityHub.VerificationState
        "Update-SHUBFindingsBatch/VerificationState"
        {
            $v = "BENIGN_POSITIVE","FALSE_POSITIVE","TRUE_POSITIVE","UNKNOWN"
            break
        }

        # Amazon.SecurityHub.WorkflowStatus
        "Update-SHUBFindingsBatch/Workflow_Status"
        {
            $v = "NEW","NOTIFIED","RESOLVED","SUPPRESSED"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$SHUB_map = @{
    "AutoDeploymentMode"=@("New-SHUBProviderDeployment","Update-SHUBProviderDeployment")
    "AutoEnableStandard"=@("Update-SHUBOrganizationConfiguration")
    "ConnectorStatus"=@("Get-SHUBConnectorList","Get-SHUBConnectorsV2List")
    "ControlFindingGenerator"=@("Enable-SHUBSecurityHub","Update-SHUBSecurityHubConfiguration")
    "ControlStatus"=@("Update-SHUBStandardsControl")
    "Criteria_ResourceCriteria_CompositeOperator"=@("New-SHUBAutomationRuleV2","Update-SHUBAutomationRuleV2")
    "DataType"=@("Get-SHUBExportJobsV2List")
    "DeploymentTargets_TargetType"=@("New-SHUBProviderDeployment","Update-SHUBProviderDeployment")
    "EnablementStatus"=@("Get-SHUBConnectorList","Get-SHUBConnectorsV2List")
    "EncryptionKeyType"=@("New-SHUBProviderTenant","Update-SHUBProviderTenant")
    "Feature"=@("Disable-SHUBOrganizationAdminAccount","Enable-SHUBOrganizationAdminAccount","Get-SHUBOrganizationAdminAccountList")
    "FeatureName"=@("Disable-SHUBSecurityHubFeatureV2","Enable-SHUBSecurityHubFeatureV2")
    "Filters_AssociationStatus"=@("Get-SHUBConfigurationPolicyAssociationList")
    "Filters_AssociationType"=@("Get-SHUBConfigurationPolicyAssociationList")
    "Filters_CompositeOperator"=@("Get-SHUBFindingsTrendsV2","Get-SHUBFindingsV2","Get-SHUBResourcesTrendsV2","Get-SHUBResourcesV2","Get-SHUBSoftwareResourcesV2","Get-SHUBSoftwareV2")
    "GuidanceFormat"=@("Get-SHUBRemediationsV2")
    "Mode"=@("New-SHUBTicketV2")
    "OcsfFindingCriteria_CompositeOperator"=@("New-SHUBAutomationRuleV2","Update-SHUBAutomationRuleV2")
    "OrganizationConfiguration_ConfigurationType"=@("Update-SHUBOrganizationConfiguration")
    "OrganizationConfiguration_Status"=@("Update-SHUBOrganizationConfiguration")
    "OutputConfiguration_Findings_Filters_CompositeOperator"=@("Start-SHUBExportJobV2")
    "OutputConfiguration_Findings_Format"=@("Start-SHUBExportJobV2")
    "Provider_Azure_ScopeConfiguration_ScopeType"=@("New-SHUBConnector","New-SHUBConnectorV2","Update-SHUBConnector","Update-SHUBConnectorV2")
    "Provider_GCP_ScopeConfiguration_ScopeType"=@("New-SHUBConnector","New-SHUBConnectorV2","Update-SHUBConnector","Update-SHUBConnectorV2")
    "ProviderName"=@("Get-SHUBConnectorList","Get-SHUBConnectorsV2List")
    "ProvisioningStatus"=@("Write-SHUBProviderParameter")
    "RecordState"=@("Update-SHUBFinding")
    "RuleStatus"=@("New-SHUBAutomationRule","New-SHUBAutomationRuleV2","Update-SHUBAutomationRuleV2")
    "SecurityHubPlan"=@("Enable-SHUBSecurityHubV2","Update-SHUBSecurityHubV2")
    "Severity_Label"=@("Update-SHUBFindingsBatch")
    "SortOrder"=@("Get-SHUBFindingStatisticsV2","Get-SHUBResourcesStatisticsV2","Get-SHUBSoftwareStatisticsV2")
    "Status"=@("Get-SHUBExportJobsV2List")
    "VerificationState"=@("Update-SHUBFindingsBatch")
    "Workflow_Status"=@("Update-SHUBFindingsBatch")
}

_awsArgumentCompleterRegistration $SHUB_Completers $SHUB_map

$SHUB_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.SHUB.$($commandName.Replace('-', ''))Cmdlet]"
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

$SHUB_SelectMap = @{
    "Select"=@("Confirm-SHUBAdministratorInvitation",
               "Confirm-SHUBInvitation",
               "Remove-SHUBDeleteAutomationRule",
               "Disable-SHUBStandardsBatch",
               "Enable-SHUBStandardsBatch",
               "Get-SHUBGetAutomationRule",
               "Get-SHUBGetConfigurationPolicyAssociation",
               "Get-SHUBGetSecurityControl",
               "Get-SHUBGetStandardsControlAssociation",
               "Import-SHUBFindingsBatch",
               "Edit-SHUBUpdateAutomationRule",
               "Update-SHUBFindingsBatch",
               "Set-SHUBBatchFindingsV2",
               "Edit-SHUBUpdateStandardsControlAssociation",
               "Stop-SHUBExportJobV2",
               "New-SHUBActionTarget",
               "New-SHUBAggregatorV2",
               "New-SHUBAutomationRule",
               "New-SHUBAutomationRuleV2",
               "New-SHUBConfigurationPolicy",
               "New-SHUBConnector",
               "New-SHUBConnectorV2",
               "New-SHUBFindingAggregator",
               "New-SHUBInsight",
               "New-SHUBMember",
               "New-SHUBProviderDeployment",
               "New-SHUBProviderTenant",
               "New-SHUBTicketV2",
               "Deny-SHUBInvitation",
               "Remove-SHUBActionTarget",
               "Remove-SHUBAggregatorV2",
               "Remove-SHUBAutomationRuleV2",
               "Remove-SHUBConfigurationPolicy",
               "Remove-SHUBConnector",
               "Remove-SHUBConnectorV2",
               "Remove-SHUBFindingAggregator",
               "Remove-SHUBInsight",
               "Remove-SHUBInvitation",
               "Remove-SHUBMember",
               "Remove-SHUBProviderDeployment",
               "Remove-SHUBProviderTenant",
               "Get-SHUBActionTarget",
               "Get-SHUBHub",
               "Get-SHUBOrganizationConfiguration",
               "Get-SHUBProduct",
               "Get-SHUBProductsV2",
               "Get-SHUBSecurityHubV2",
               "Get-SHUBStandard",
               "Get-SHUBStandardsControl",
               "Disable-SHUBImportFindingsForProduct",
               "Disable-SHUBOrganizationAdminAccount",
               "Disable-SHUBSecurityHub",
               "Disable-SHUBSecurityHubFeatureV2",
               "Disable-SHUBSecurityHubV2",
               "Remove-SHUBFromAdministratorAccount",
               "Remove-SHUBMasterAccountAssociation",
               "Remove-SHUBMemberAssociation",
               "Enable-SHUBImportFindingsForProduct",
               "Enable-SHUBOrganizationAdminAccount",
               "Enable-SHUBSecurityHub",
               "Enable-SHUBSecurityHubFeatureV2",
               "Enable-SHUBSecurityHubV2",
               "New-SHUBRecommendedPolicyV2",
               "Get-SHUBAdministratorAccount",
               "Get-SHUBAggregatorV2",
               "Get-SHUBAutomationRuleV2",
               "Get-SHUBConfigurationPolicy",
               "Get-SHUBConfigurationPolicyAssociation",
               "Get-SHUBConnector",
               "Get-SHUBConnectorV2",
               "Get-SHUBEnabledStandard",
               "Get-SHUBExportJobV2",
               "Get-SHUBFindingAggregator",
               "Get-SHUBFindingHistory",
               "Get-SHUBFinding",
               "Get-SHUBFindingStatisticsV2",
               "Get-SHUBFindingsTrendsV2",
               "Get-SHUBFindingsV2",
               "Get-SHUBInsightResult",
               "Get-SHUBInsight",
               "Get-SHUBInvitationsCount",
               "Get-SHUBMasterAccount",
               "Get-SHUBMember",
               "Get-SHUBProviderDeployment",
               "Get-SHUBProviderTenant",
               "Get-SHUBRecommendedPolicyV2",
               "Get-SHUBRemediationsV2",
               "Get-SHUBResourcesStatisticsV2",
               "Get-SHUBResourcesTrendsV2",
               "Get-SHUBResourcesV2",
               "Get-SHUBSecurityControlDefinition",
               "Get-SHUBSoftwareResourcesV2",
               "Get-SHUBSoftwareStatisticsV2",
               "Get-SHUBSoftwareV2",
               "Send-SHUBMemberInvitation",
               "Get-SHUBAggregatorsV2List",
               "Get-SHUBAutomationRuleList",
               "Get-SHUBAutomationRulesV2List",
               "Get-SHUBConfigurationPolicyList",
               "Get-SHUBConfigurationPolicyAssociationList",
               "Get-SHUBConnectorList",
               "Get-SHUBConnectorsV2List",
               "Get-SHUBEnabledProductsForImportList",
               "Get-SHUBExportJobsV2List",
               "Get-SHUBExposuresByRemediationV2List",
               "Get-SHUBFindingAggregatorList",
               "Get-SHUBFreeTrialStatusesV2List",
               "Get-SHUBInvitationList",
               "Get-SHUBMemberList",
               "Get-SHUBOrganizationAdminAccountList",
               "Get-SHUBProviderDeploymentList",
               "Get-SHUBProviderTenantList",
               "Get-SHUBSecurityControlDefinitionList",
               "Get-SHUBStandardsControlAssociationList",
               "Get-SHUBResourceTag",
               "Write-SHUBProviderParameter",
               "Register-SHUBConnectorV2",
               "Start-SHUBConfigurationPolicyAssociation",
               "Start-SHUBConfigurationPolicyDisassociation",
               "Start-SHUBExportJobV2",
               "Start-SHUBProviderDeployment",
               "Add-SHUBResourceTag",
               "Remove-SHUBResourceTag",
               "Update-SHUBActionTarget",
               "Update-SHUBAggregatorV2",
               "Update-SHUBAutomationRuleV2",
               "Update-SHUBConfigurationPolicy",
               "Update-SHUBConnector",
               "Update-SHUBConnectorV2",
               "Update-SHUBFindingAggregator",
               "Update-SHUBFinding",
               "Update-SHUBInsight",
               "Update-SHUBOrganizationConfiguration",
               "Update-SHUBProviderDeployment",
               "Update-SHUBProviderTenant",
               "Update-SHUBSecurityControl",
               "Update-SHUBSecurityHubConfiguration",
               "Update-SHUBSecurityHubV2",
               "Update-SHUBStandardsControl")
}

_awsArgumentCompleterRegistration $SHUB_SelectCompleters $SHUB_SelectMap

