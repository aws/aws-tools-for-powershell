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

# Argument completions for service AWS WAFV2


$WAF2_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.WAFV2.AnalyticsMode
        {
            ($_ -eq "New-WAF2WebACL/AnalyticsConfig_Mode") -Or
            ($_ -eq "Update-WAF2WebACL/AnalyticsConfig_Mode")
        }
        {
            $v = "CROSS_REGION","DISABLED"
            break
        }

        # Amazon.WAFV2.Currency
        {
            ($_ -eq "Get-WAF2RevenueStatistic/Currency") -Or
            ($_ -eq "Get-WAF2RevenueStatisticsSummary/Currency") -Or
            ($_ -eq "Get-WAF2RevenueStatisticsTimeSeries/Currency") -Or
            ($_ -eq "Get-WAF2SettlementRecordList/Currency")
        }
        {
            $v = "USDC"
            break
        }

        # Amazon.WAFV2.CurrencyMode
        {
            ($_ -eq "New-WAF2RuleGroup/MonetizationConfig_CurrencyMode") -Or
            ($_ -eq "New-WAF2WebACL/MonetizationConfig_CurrencyMode") -Or
            ($_ -eq "Update-WAF2RuleGroup/MonetizationConfig_CurrencyMode") -Or
            ($_ -eq "Update-WAF2WebACL/MonetizationConfig_CurrencyMode")
        }
        {
            $v = "REAL","TEST"
            break
        }

        # Amazon.WAFV2.EventActorSortBy
        "Get-WAF2EventActorList/SortBy"
        {
            $v = "EVENT_COUNT"
            break
        }

        # Amazon.WAFV2.EventSortBy
        {
            ($_ -eq "Get-WAF2EventList/SortBy") -Or
            ($_ -eq "Get-WAF2EventsByWebACLList/SortBy")
        }
        {
            $v = "CONFIDENCE","END_TIME","START_TIME"
            break
        }

        # Amazon.WAFV2.FilterBehavior
        "Write-WAF2LoggingConfiguration/LoggingFilter_DefaultBehavior"
        {
            $v = "DROP","KEEP"
            break
        }

        # Amazon.WAFV2.GroupByType
        {
            ($_ -eq "Get-WAF2RevenueStatistic/GroupBy") -Or
            ($_ -eq "Get-WAF2RevenueStatisticsTimeSeries/GroupBy")
        }
        {
            $v = "CATEGORY","INTENT","NAME","ORGANIZATION","WEBACL"
            break
        }

        # Amazon.WAFV2.IntervalType
        "Get-WAF2RevenueStatisticsTimeSeries/Interval"
        {
            $v = "DAILY","FIVE_MINUTELY","HOURLY","MINUTELY"
            break
        }

        # Amazon.WAFV2.IPAddressVersion
        "New-WAF2IPSet/IPAddressVersion"
        {
            $v = "IPV4","IPV6"
            break
        }

        # Amazon.WAFV2.LogScope
        {
            ($_ -eq "Write-WAF2LoggingConfiguration/LoggingConfiguration_LogScope") -Or
            ($_ -eq "Get-WAF2LoggingConfiguration/LogScope") -Or
            ($_ -eq "Get-WAF2LoggingConfigurationList/LogScope") -Or
            ($_ -eq "Remove-WAF2LoggingConfiguration/LogScope")
        }
        {
            $v = "CLOUDWATCH_TELEMETRY_RULE_MANAGED","CUSTOMER","SECURITY_LAKE"
            break
        }

        # Amazon.WAFV2.LogType
        {
            ($_ -eq "Write-WAF2LoggingConfiguration/LoggingConfiguration_LogType") -Or
            ($_ -eq "Get-WAF2LoggingConfiguration/LogType") -Or
            ($_ -eq "Remove-WAF2LoggingConfiguration/LogType")
        }
        {
            $v = "WAF_LOGS"
            break
        }

        # Amazon.WAFV2.LowReputationMode
        {
            ($_ -eq "New-WAF2WebACL/OnSourceDDoSProtectionConfig_ALBLowReputationMode") -Or
            ($_ -eq "Update-WAF2WebACL/OnSourceDDoSProtectionConfig_ALBLowReputationMode")
        }
        {
            $v = "ACTIVE_UNDER_DDOS","ALWAYS_ON"
            break
        }

        # Amazon.WAFV2.Platform
        {
            ($_ -eq "Get-WAF2MobileSdkRelease/Platform") -Or
            ($_ -eq "Get-WAF2MobileSdkReleaseList/Platform") -Or
            ($_ -eq "New-WAF2MobileSdkReleaseUrl/Platform")
        }
        {
            $v = "ANDROID","IOS"
            break
        }

        # Amazon.WAFV2.RankingSortBy
        "Get-WAF2RevenueStatistic/SortBy"
        {
            $v = "NAME","PERCENTAGE","REVENUE"
            break
        }

        # Amazon.WAFV2.RankingStatisticType
        "Get-WAF2RevenueStatistic/StatisticType"
        {
            $v = "TOP_PATHS_BY_REVENUE","TOP_SOURCES_BY_REVENUE"
            break
        }

        # Amazon.WAFV2.ResourceType
        "Get-WAF2ResourcesForWebACLList/ResourceType"
        {
            $v = "AGENTCORE_GATEWAY","AMPLIFY","AMPLIFY_GEN_3","API_GATEWAY","APPLICATION_LOAD_BALANCER","APPSYNC","APP_RUNNER_SERVICE","COGNITO_USER_POOL","ELB_PROXY","VERIFIED_ACCESS_INSTANCE"
            break
        }

        # Amazon.WAFV2.Scope
        {
            ($_ -eq "Get-WAF2AllManagedProduct/Scope") -Or
            ($_ -eq "Get-WAF2APIKeyList/Scope") -Or
            ($_ -eq "Get-WAF2AvailableManagedRuleGroupList/Scope") -Or
            ($_ -eq "Get-WAF2AvailableManagedRuleGroupVersionList/Scope") -Or
            ($_ -eq "Get-WAF2DecryptedAPIKey/Scope") -Or
            ($_ -eq "Get-WAF2Event/Scope") -Or
            ($_ -eq "Get-WAF2EventActor/Scope") -Or
            ($_ -eq "Get-WAF2EventActorList/Scope") -Or
            ($_ -eq "Get-WAF2EventList/Scope") -Or
            ($_ -eq "Get-WAF2EventsByWebACLList/Scope") -Or
            ($_ -eq "Get-WAF2IPSet/Scope") -Or
            ($_ -eq "Get-WAF2IPSetList/Scope") -Or
            ($_ -eq "Get-WAF2LoggingConfigurationList/Scope") -Or
            ($_ -eq "Get-WAF2ManagedProductsByVendor/Scope") -Or
            ($_ -eq "Get-WAF2ManagedRuleGroup/Scope") -Or
            ($_ -eq "Get-WAF2ManagedRuleSet/Scope") -Or
            ($_ -eq "Get-WAF2ManagedRuleSetList/Scope") -Or
            ($_ -eq "Get-WAF2RateBasedStatementManagedKey/Scope") -Or
            ($_ -eq "Get-WAF2RegexPatternSet/Scope") -Or
            ($_ -eq "Get-WAF2RegexPatternSetList/Scope") -Or
            ($_ -eq "Get-WAF2RevenueStatistic/Scope") -Or
            ($_ -eq "Get-WAF2RevenueStatisticsSummary/Scope") -Or
            ($_ -eq "Get-WAF2RevenueStatisticsTimeSeries/Scope") -Or
            ($_ -eq "Get-WAF2RuleGroup/Scope") -Or
            ($_ -eq "Get-WAF2RuleGroupList/Scope") -Or
            ($_ -eq "Get-WAF2SampledRequest/Scope") -Or
            ($_ -eq "Get-WAF2SettlementRecordList/Scope") -Or
            ($_ -eq "Get-WAF2TopPathStatisticsByTraffic/Scope") -Or
            ($_ -eq "Get-WAF2WebACL/Scope") -Or
            ($_ -eq "Get-WAF2WebACLsList/Scope") -Or
            ($_ -eq "New-WAF2APIKey/Scope") -Or
            ($_ -eq "New-WAF2IPSet/Scope") -Or
            ($_ -eq "New-WAF2RegexPatternSet/Scope") -Or
            ($_ -eq "New-WAF2RuleGroup/Scope") -Or
            ($_ -eq "New-WAF2WebACL/Scope") -Or
            ($_ -eq "Remove-WAF2APIKey/Scope") -Or
            ($_ -eq "Remove-WAF2IPSet/Scope") -Or
            ($_ -eq "Remove-WAF2RegexPatternSet/Scope") -Or
            ($_ -eq "Remove-WAF2RuleGroup/Scope") -Or
            ($_ -eq "Remove-WAF2WebACL/Scope") -Or
            ($_ -eq "Test-WAF2Capacity/Scope") -Or
            ($_ -eq "Update-WAF2IPSet/Scope") -Or
            ($_ -eq "Update-WAF2ManagedRuleSetVersionExpiryDate/Scope") -Or
            ($_ -eq "Update-WAF2RegexPatternSet/Scope") -Or
            ($_ -eq "Update-WAF2RuleGroup/Scope") -Or
            ($_ -eq "Update-WAF2WebACL/Scope") -Or
            ($_ -eq "Write-WAF2ManagedRuleSetVersion/Scope")
        }
        {
            $v = "CLOUDFRONT","REGIONAL"
            break
        }

        # Amazon.WAFV2.SettlementSortBy
        "Get-WAF2SettlementRecordList/SortBy"
        {
            $v = "AMOUNT","NAME","STATUS","TIMESTAMP"
            break
        }

        # Amazon.WAFV2.SortOrder
        {
            ($_ -eq "Get-WAF2EventList/SortOrder") -Or
            ($_ -eq "Get-WAF2EventsByWebACLList/SortOrder") -Or
            ($_ -eq "Get-WAF2RevenueStatistic/SortOrder") -Or
            ($_ -eq "Get-WAF2SettlementRecordList/SortOrder")
        }
        {
            $v = "ASC","DESC"
            break
        }

        # Amazon.WAFV2.TimeSeriesStatisticType
        "Get-WAF2RevenueStatisticsTimeSeries/StatisticType"
        {
            $v = "DATE_HISTOGRAM","PAYMENT_TRAFFIC"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$WAF2_map = @{
    "AnalyticsConfig_Mode"=@("New-WAF2WebACL","Update-WAF2WebACL")
    "Currency"=@("Get-WAF2RevenueStatistic","Get-WAF2RevenueStatisticsSummary","Get-WAF2RevenueStatisticsTimeSeries","Get-WAF2SettlementRecordList")
    "GroupBy"=@("Get-WAF2RevenueStatistic","Get-WAF2RevenueStatisticsTimeSeries")
    "Interval"=@("Get-WAF2RevenueStatisticsTimeSeries")
    "IPAddressVersion"=@("New-WAF2IPSet")
    "LoggingConfiguration_LogScope"=@("Write-WAF2LoggingConfiguration")
    "LoggingConfiguration_LogType"=@("Write-WAF2LoggingConfiguration")
    "LoggingFilter_DefaultBehavior"=@("Write-WAF2LoggingConfiguration")
    "LogScope"=@("Get-WAF2LoggingConfiguration","Get-WAF2LoggingConfigurationList","Remove-WAF2LoggingConfiguration")
    "LogType"=@("Get-WAF2LoggingConfiguration","Remove-WAF2LoggingConfiguration")
    "MonetizationConfig_CurrencyMode"=@("New-WAF2RuleGroup","New-WAF2WebACL","Update-WAF2RuleGroup","Update-WAF2WebACL")
    "OnSourceDDoSProtectionConfig_ALBLowReputationMode"=@("New-WAF2WebACL","Update-WAF2WebACL")
    "Platform"=@("Get-WAF2MobileSdkRelease","Get-WAF2MobileSdkReleaseList","New-WAF2MobileSdkReleaseUrl")
    "ResourceType"=@("Get-WAF2ResourcesForWebACLList")
    "Scope"=@("Get-WAF2AllManagedProduct","Get-WAF2APIKeyList","Get-WAF2AvailableManagedRuleGroupList","Get-WAF2AvailableManagedRuleGroupVersionList","Get-WAF2DecryptedAPIKey","Get-WAF2Event","Get-WAF2EventActor","Get-WAF2EventActorList","Get-WAF2EventList","Get-WAF2EventsByWebACLList","Get-WAF2IPSet","Get-WAF2IPSetList","Get-WAF2LoggingConfigurationList","Get-WAF2ManagedProductsByVendor","Get-WAF2ManagedRuleGroup","Get-WAF2ManagedRuleSet","Get-WAF2ManagedRuleSetList","Get-WAF2RateBasedStatementManagedKey","Get-WAF2RegexPatternSet","Get-WAF2RegexPatternSetList","Get-WAF2RevenueStatistic","Get-WAF2RevenueStatisticsSummary","Get-WAF2RevenueStatisticsTimeSeries","Get-WAF2RuleGroup","Get-WAF2RuleGroupList","Get-WAF2SampledRequest","Get-WAF2SettlementRecordList","Get-WAF2TopPathStatisticsByTraffic","Get-WAF2WebACL","Get-WAF2WebACLsList","New-WAF2APIKey","New-WAF2IPSet","New-WAF2RegexPatternSet","New-WAF2RuleGroup","New-WAF2WebACL","Remove-WAF2APIKey","Remove-WAF2IPSet","Remove-WAF2RegexPatternSet","Remove-WAF2RuleGroup","Remove-WAF2WebACL","Test-WAF2Capacity","Update-WAF2IPSet","Update-WAF2ManagedRuleSetVersionExpiryDate","Update-WAF2RegexPatternSet","Update-WAF2RuleGroup","Update-WAF2WebACL","Write-WAF2ManagedRuleSetVersion")
    "SortBy"=@("Get-WAF2EventActorList","Get-WAF2EventList","Get-WAF2EventsByWebACLList","Get-WAF2RevenueStatistic","Get-WAF2SettlementRecordList")
    "SortOrder"=@("Get-WAF2EventList","Get-WAF2EventsByWebACLList","Get-WAF2RevenueStatistic","Get-WAF2SettlementRecordList")
    "StatisticType"=@("Get-WAF2RevenueStatistic","Get-WAF2RevenueStatisticsTimeSeries")
}

_awsArgumentCompleterRegistration $WAF2_Completers $WAF2_map

$WAF2_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.WAF2.$($commandName.Replace('-', ''))Cmdlet]"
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

$WAF2_SelectMap = @{
    "Select"=@("Add-WAF2WebACLToResource",
               "Test-WAF2Capacity",
               "New-WAF2APIKey",
               "New-WAF2IPSet",
               "New-WAF2RegexPatternSet",
               "New-WAF2RuleGroup",
               "New-WAF2WebACL",
               "Remove-WAF2APIKey",
               "Remove-WAF2FirewallManagerRuleGroup",
               "Remove-WAF2IPSet",
               "Remove-WAF2LoggingConfiguration",
               "Remove-WAF2PermissionPolicy",
               "Remove-WAF2RegexPatternSet",
               "Remove-WAF2RuleGroup",
               "Remove-WAF2WebACL",
               "Get-WAF2AllManagedProduct",
               "Get-WAF2ManagedProductsByVendor",
               "Get-WAF2ManagedRuleGroup",
               "Remove-WAF2WebACLFromResource",
               "New-WAF2MobileSdkReleaseUrl",
               "Get-WAF2DecryptedAPIKey",
               "Get-WAF2Event",
               "Get-WAF2EventActor",
               "Get-WAF2IPSet",
               "Get-WAF2LoggingConfiguration",
               "Get-WAF2ManagedRuleSet",
               "Get-WAF2MobileSdkRelease",
               "Get-WAF2PermissionPolicy",
               "Get-WAF2RateBasedStatementManagedKey",
               "Get-WAF2RegexPatternSet",
               "Get-WAF2RevenueStatistic",
               "Get-WAF2RevenueStatisticsSummary",
               "Get-WAF2RevenueStatisticsTimeSeries",
               "Get-WAF2RuleGroup",
               "Get-WAF2SampledRequest",
               "Get-WAF2TopPathStatisticsByTraffic",
               "Get-WAF2WebACL",
               "Get-WAF2WebACLForResource",
               "Get-WAF2APIKeyList",
               "Get-WAF2AvailableManagedRuleGroupList",
               "Get-WAF2AvailableManagedRuleGroupVersionList",
               "Get-WAF2EventActorList",
               "Get-WAF2EventList",
               "Get-WAF2EventsByWebACLList",
               "Get-WAF2IPSetList",
               "Get-WAF2LoggingConfigurationList",
               "Get-WAF2ManagedRuleSetList",
               "Get-WAF2MobileSdkReleaseList",
               "Get-WAF2RegexPatternSetList",
               "Get-WAF2ResourcesForWebACLList",
               "Get-WAF2RuleGroupList",
               "Get-WAF2SettlementRecordList",
               "Get-WAF2ResourceTag",
               "Get-WAF2WebACLsList",
               "Write-WAF2LoggingConfiguration",
               "Write-WAF2ManagedRuleSetVersion",
               "Write-WAF2PermissionPolicy",
               "Add-WAF2ResourceTag",
               "Remove-WAF2ResourceTag",
               "Update-WAF2IPSet",
               "Update-WAF2ManagedRuleSetVersionExpiryDate",
               "Update-WAF2RegexPatternSet",
               "Update-WAF2RuleGroup",
               "Update-WAF2WebACL")
}

_awsArgumentCompleterRegistration $WAF2_SelectCompleters $WAF2_SelectMap

