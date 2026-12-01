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

# Argument completions for service AWS Amplify Gen 3


$AMPG3_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.AmplifyGen3.AccessControlGrantType
        "Write-AMPG3IdentityProviderConfig/IdentityProviderConfig_Oidc_GrantType"
        {
            $v = "CODE","CODE_WITH_PKCE"
            break
        }

        # Amazon.AmplifyGen3.AccessControlScope
        {
            ($_ -eq "Enable-AMPG3AccessControl/Scope") -Or
            ($_ -eq "Update-AMPG3AccessControl/Scope")
        }
        {
            $v = "ALL_DEPLOYMENTS","NON_ACTIVE_DEPLOYMENTS"
            break
        }

        # Amazon.AmplifyGen3.AccessControlTokenType
        "Write-AMPG3IdentityProviderConfig/IdentityProviderConfig_Oidc_TokenType"
        {
            $v = "ACCESS","ID"
            break
        }

        # Amazon.AmplifyGen3.ApiKeyStatus
        "Get-AMPG3ApiKeyList/Status"
        {
            $v = "ACTIVE","INACTIVE"
            break
        }

        # Amazon.AmplifyGen3.CloudWatchLogsDeliveryStatus
        "Update-AMPG3Environment/Web_AccessLogConfig_CloudWatchLogsConfig_Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.AmplifyGen3.DatabaseCloudWatchLogsDeliveryStatus
        "Update-AMPG3Environment/Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.AmplifyGen3.DatabaseS3DeliveryStatus
        "Update-AMPG3Environment/Backend_DatabaseLogConfig_S3Config_Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.AmplifyGen3.DnsManagementType
        "New-AMPG3DomainAssociation/DnsManagementType"
        {
            $v = "MANUAL","NS_DELEGATION","ROUTE_53"
            break
        }

        # Amazon.AmplifyGen3.EnvironmentAliasRoutingMode
        {
            ($_ -eq "New-AMPG3Environment/Web_EnvironmentAliasConfig_RoutingMode") -Or
            ($_ -eq "Update-AMPG3Environment/Web_EnvironmentAliasConfig_RoutingMode")
        }
        {
            $v = "AUTO_ROUTE_TO_LATEST","MANUAL"
            break
        }

        # Amazon.AmplifyGen3.EnvironmentRolePermissionMode
        {
            ($_ -eq "New-AMPG3Environment/EnvironmentRolePermissionMode") -Or
            ($_ -eq "Update-AMPG3Environment/EnvironmentRolePermissionMode")
        }
        {
            $v = "FULL","SCOPED"
            break
        }

        # Amazon.AmplifyGen3.GitProvider
        {
            ($_ -eq "Get-AMPG3File/Provider") -Or
            ($_ -eq "Get-AMPG3Folder/Provider") -Or
            ($_ -eq "Get-AMPG3GitBranchList/Provider") -Or
            ($_ -eq "Get-AMPG3RepositoryList/Provider") -Or
            ($_ -eq "Remove-AMPG3GitConnection/Provider") -Or
            ($_ -eq "Start-AMPG3AuthorizationFlow/Provider")
        }
        {
            $v = "GITHUB","GITLAB"
            break
        }

        # Amazon.AmplifyGen3.NetworkConnectorStatus
        "Get-AMPG3NetworkConnectorList/StatusFilter"
        {
            $v = "ACTIVE","CREATE_FAILED","CREATING","DELETE_FAILED","DELETING","UPDATE_FAILED","UPDATING"
            break
        }

        # Amazon.AmplifyGen3.PlanTier
        "Get-AMPG3PlanViolationList/TargetPlan"
        {
            $v = "BASIC","PRO"
            break
        }

        # Amazon.AmplifyGen3.PublishableKeyAction
        "New-AMPG3Deployment/PublishableKeyAction"
        {
            $v = "CREATE_NEW","REUSE"
            break
        }

        # Amazon.AmplifyGen3.RedirectStatusCode
        {
            ($_ -eq "New-AMPG3DomainAssociation/Routing_Redirect_StatusCode") -Or
            ($_ -eq "Update-AMPG3DomainAssociation/Routing_Redirect_StatusCode")
        }
        {
            $v = "HTTP_301","HTTP_302","HTTP_307","HTTP_308"
            break
        }

        # Amazon.AmplifyGen3.RefreshTokenStrategy
        "Write-AMPG3IdentityProviderConfig/IdentityProviderConfig_Oidc_RefreshTokenStrategy"
        {
            $v = "NO_SCOPE","OFFLINE_ACCESS_SCOPE"
            break
        }

        # Amazon.AmplifyGen3.RolloutPreset
        {
            ($_ -eq "New-AMPG3Environment/GradualRolloutConfig_PresetConfig_Preset") -Or
            ($_ -eq "Update-AMPG3AliasRouting/GradualRolloutConfig_PresetConfig_Preset") -Or
            ($_ -eq "Update-AMPG3Environment/GradualRolloutConfig_PresetConfig_Preset")
        }
        {
            $v = "ALL_AT_ONCE","CANARY_10_PERCENT_15_MINUTES","CANARY_10_PERCENT_30_MINUTES","CANARY_10_PERCENT_5_MINUTES","LINEAR_10_PERCENT_EVERY_10_MINUTES","LINEAR_10_PERCENT_EVERY_1_MINUTE","LINEAR_10_PERCENT_EVERY_3_MINUTES"
            break
        }

        # Amazon.AmplifyGen3.S3DeliveryStatus
        "Update-AMPG3Environment/Web_AccessLogConfig_S3Config_Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.AmplifyGen3.SkewProtectionStatus
        {
            ($_ -eq "New-AMPG3Environment/Web_SkewProtectionConfig_Status") -Or
            ($_ -eq "Update-AMPG3Environment/Web_SkewProtectionConfig_Status")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.AmplifyGen3.SourceType
        "New-AMPG3Deployment/SourceConfig_ManualUploadSource_SourceType"
        {
            $v = "PREBUILT_ARTIFACT","SOURCE_CODE"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$AMPG3_map = @{
    "Backend_DatabaseLogConfig_CloudWatchLogsConfig_Status"=@("Update-AMPG3Environment")
    "Backend_DatabaseLogConfig_S3Config_Status"=@("Update-AMPG3Environment")
    "DnsManagementType"=@("New-AMPG3DomainAssociation")
    "EnvironmentRolePermissionMode"=@("New-AMPG3Environment","Update-AMPG3Environment")
    "GradualRolloutConfig_PresetConfig_Preset"=@("New-AMPG3Environment","Update-AMPG3AliasRouting","Update-AMPG3Environment")
    "IdentityProviderConfig_Oidc_GrantType"=@("Write-AMPG3IdentityProviderConfig")
    "IdentityProviderConfig_Oidc_RefreshTokenStrategy"=@("Write-AMPG3IdentityProviderConfig")
    "IdentityProviderConfig_Oidc_TokenType"=@("Write-AMPG3IdentityProviderConfig")
    "Provider"=@("Get-AMPG3File","Get-AMPG3Folder","Get-AMPG3GitBranchList","Get-AMPG3RepositoryList","Remove-AMPG3GitConnection","Start-AMPG3AuthorizationFlow")
    "PublishableKeyAction"=@("New-AMPG3Deployment")
    "Routing_Redirect_StatusCode"=@("New-AMPG3DomainAssociation","Update-AMPG3DomainAssociation")
    "Scope"=@("Enable-AMPG3AccessControl","Update-AMPG3AccessControl")
    "SourceConfig_ManualUploadSource_SourceType"=@("New-AMPG3Deployment")
    "Status"=@("Get-AMPG3ApiKeyList")
    "StatusFilter"=@("Get-AMPG3NetworkConnectorList")
    "TargetPlan"=@("Get-AMPG3PlanViolationList")
    "Web_AccessLogConfig_CloudWatchLogsConfig_Status"=@("Update-AMPG3Environment")
    "Web_AccessLogConfig_S3Config_Status"=@("Update-AMPG3Environment")
    "Web_EnvironmentAliasConfig_RoutingMode"=@("New-AMPG3Environment","Update-AMPG3Environment")
    "Web_SkewProtectionConfig_Status"=@("New-AMPG3Environment","Update-AMPG3Environment")
}

_awsArgumentCompleterRegistration $AMPG3_Completers $AMPG3_map

$AMPG3_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.AMPG3.$($commandName.Replace('-', ''))Cmdlet]"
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

$AMPG3_SelectMap = @{
    "Select"=@("Approve-AMPG3ForkPullRequestDeployment",
               "Stop-AMPG3GradualRollout",
               "New-AMPG3App",
               "New-AMPG3Deployment",
               "New-AMPG3DomainAssociation",
               "New-AMPG3Environment",
               "New-AMPG3IntegrationConfiguration",
               "New-AMPG3IntegrationConnection",
               "New-AMPG3NetworkConnector",
               "New-AMPG3SourceUpload",
               "Remove-AMPG3Alias",
               "Remove-AMPG3App",
               "Remove-AMPG3BackendFromApp",
               "Remove-AMPG3Branch",
               "Remove-AMPG3Deployment",
               "Remove-AMPG3DomainAssociation",
               "Remove-AMPG3Environment",
               "Remove-AMPG3EnvironmentVariable",
               "Remove-AMPG3GitConnection",
               "Remove-AMPG3IdentityProviderConfig",
               "Remove-AMPG3IntegrationConfiguration",
               "Remove-AMPG3IntegrationConnection",
               "Remove-AMPG3NetworkConnector",
               "Remove-AMPG3SourceUpload",
               "Disable-AMPG3AccessControl",
               "Enable-AMPG3AccessControl",
               "Get-AMPG3AccessControl",
               "Get-AMPG3Alias",
               "Get-AMPG3ApiKey",
               "Get-AMPG3App",
               "Get-AMPG3Branch",
               "Get-AMPG3Deployment",
               "Get-AMPG3DomainAssociation",
               "Get-AMPG3DomainConnectUrl",
               "Get-AMPG3Environment",
               "Get-AMPG3EnvironmentsForNetworkConnector",
               "Get-AMPG3File",
               "Get-AMPG3Folder",
               "Get-AMPG3IdentityProviderConfig",
               "Get-AMPG3IntegrationConfiguration",
               "Get-AMPG3IntegrationConnection",
               "Get-AMPG3NetworkConnector",
               "Get-AMPG3RestoreWindow",
               "Get-AMPG3SourceUpload",
               "Get-AMPG3AccessControlList",
               "Get-AMPG3AliasList",
               "Get-AMPG3ApiKeyList",
               "Get-AMPG3AppList",
               "Get-AMPG3BranchList",
               "Get-AMPG3DeploymentsForAppList",
               "Get-AMPG3DeploymentsForEnvironmentList",
               "Get-AMPG3DomainAssociationsForAccountList",
               "Get-AMPG3DomainAssociationsForAppList",
               "Get-AMPG3EnvironmentList",
               "Get-AMPG3EnvironmentVariableList",
               "Get-AMPG3GitBranchList",
               "Get-AMPG3GitConnectionList",
               "Get-AMPG3IntegrationConfigurationList",
               "Get-AMPG3IntegrationConnectionList",
               "Get-AMPG3IntegrationTypeList",
               "Get-AMPG3NetworkConnectorList",
               "Get-AMPG3PlanViolationList",
               "Get-AMPG3RepositoryList",
               "Get-AMPG3SourceUploadList",
               "Get-AMPG3ResourceTag",
               "Write-AMPG3EnvironmentVariable",
               "Write-AMPG3IdentityProviderConfig",
               "Reset-AMPG3Cache",
               "Restore-AMPG3Branch",
               "Resume-AMPG3Backend",
               "Revoke-AMPG3ApiKey",
               "Invoke-AMPG3IdentityProviderSecretRotation",
               "Start-AMPG3AuthorizationFlow",
               "Start-AMPG3CacheRevalidation",
               "Add-AMPG3ResourceTag",
               "Remove-AMPG3ResourceTag",
               "Update-AMPG3AccessControl",
               "Update-AMPG3AliasRouting",
               "Update-AMPG3App",
               "Update-AMPG3DomainAssociation",
               "Update-AMPG3Environment",
               "Update-AMPG3IntegrationConfiguration",
               "Update-AMPG3NetworkConnector")
}

_awsArgumentCompleterRegistration $AMPG3_SelectCompleters $AMPG3_SelectMap

