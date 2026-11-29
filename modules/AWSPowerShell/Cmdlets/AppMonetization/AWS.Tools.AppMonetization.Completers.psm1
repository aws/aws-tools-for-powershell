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

# Argument completions for service AWS App Monetization


$APPM_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.AppMonetization.AggregationFunction
        {
            ($_ -eq "New-APPMMetric/Definition_Function") -Or
            ($_ -eq "Update-APPMMetric/Definition_Function")
        }
        {
            $v = "COUNT","MAX","SUM"
            break
        }

        # Amazon.AppMonetization.BillingCycle
        {
            ($_ -eq "New-APPMPlan/Definition_BillingCycle") -Or
            ($_ -eq "Update-APPMPlan/Definition_BillingCycle")
        }
        {
            $v = "ANNUAL","MONTHLY","ONE_TIME"
            break
        }

        # Amazon.AppMonetization.BusinessType
        "New-APPMAppPaymentRegistration/BusinessType"
        {
            $v = "INDIVIDUAL","REGISTERED_BUSINESS"
            break
        }

        # Amazon.AppMonetization.ComparablesOptIn
        "Get-APPMPlanRecommendation/Alternatives_ComparablesOptIn"
        {
            $v = "OPTED_IN","OPTED_OUT"
            break
        }

        # Amazon.AppMonetization.CostSource
        "Get-APPMPlanRecommendation/Costs_Source"
        {
            $v = "ACTUALS","ESTIMATE","LIVE","NONE"
            break
        }

        # Amazon.AppMonetization.CostType
        "Get-APPMAppInfraCostSummary/CostType"
        {
            $v = "ACTUAL","ESTIMATE"
            break
        }

        # Amazon.AppMonetization.Currency
        "Write-APPMThirdPartyCost/Currency"
        {
            $v = "USD"
            break
        }

        # Amazon.AppMonetization.CustomerSegment
        "Get-APPMPlanRecommendation/Segment"
        {
            $v = "CONSUMER","ENTERPRISE","PROSUMER"
            break
        }

        # Amazon.AppMonetization.InfraCostSummaryDimension
        "Get-APPMAppInfraCostSummary/GroupBy"
        {
            $v = "SERVICE","TIME","USER"
            break
        }

        # Amazon.AppMonetization.PeriodType
        {
            ($_ -eq "New-APPMMetric/Definition_Period") -Or
            ($_ -eq "Update-APPMMetric/Definition_Period")
        }
        {
            $v = "MONTHLY"
            break
        }

        # Amazon.AppMonetization.PlanInclusion
        {
            ($_ -eq "Get-APPMPlanRecommendation/PlanOptions_AnnualPlanInclusion") -Or
            ($_ -eq "Get-APPMPlanRecommendation/PlanOptions_CreditPackInclusion") -Or
            ($_ -eq "Get-APPMPlanRecommendation/PlanOptions_FreeTierInclusion") -Or
            ($_ -eq "Get-APPMPlanRecommendation/PlanOptions_MaxTierInclusion")
        }
        {
            $v = "EXCLUDE","INCLUDE"
            break
        }

        # Amazon.AppMonetization.PlanRecommendationAppType
        "Get-APPMPlanRecommendation/AppType"
        {
            $v = "API_WRAPPER","CREATIVE","DAILY_WORKFLOW","INFRASTRUCTURE","PERIODIC_WORKFLOW","POINT_UTILITY"
            break
        }

        # Amazon.AppMonetization.PlanStage
        {
            ($_ -eq "Get-APPMMetric/Stage") -Or
            ($_ -eq "Get-APPMMetricList/Stage") -Or
            ($_ -eq "Get-APPMOneTimePriceList/Stage") -Or
            ($_ -eq "Get-APPMPlan/Stage") -Or
            ($_ -eq "Get-APPMPlanList/Stage")
        }
        {
            $v = "DRAFT","PUBLISHED"
            break
        }

        # Amazon.AppMonetization.PricingModel
        "Get-APPMPlanRecommendation/PlanOptions_PricingModelPreference"
        {
            $v = "FLAT","PER_USE","PER_USE_SPLIT","TIERED"
            break
        }

        # Amazon.AppMonetization.RequestScope
        {
            ($_ -eq "Get-APPMApp/Scope") -Or
            ($_ -eq "Get-APPMAppInfraCostSummary/Scope") -Or
            ($_ -eq "Get-APPMAppPaymentRegistration/Scope") -Or
            ($_ -eq "Get-APPMAppRevenueSummary/Scope") -Or
            ($_ -eq "Get-APPMAppSubscriptionSummary/Scope") -Or
            ($_ -eq "Get-APPMAppUsageSummary/Scope") -Or
            ($_ -eq "Get-APPMEntitlementDecision/Scope") -Or
            ($_ -eq "Get-APPMMetric/Scope") -Or
            ($_ -eq "Get-APPMMetricList/Scope") -Or
            ($_ -eq "Get-APPMMetricUsage/Scope") -Or
            ($_ -eq "Get-APPMOneTimePrice/Scope") -Or
            ($_ -eq "Get-APPMOneTimePriceList/Scope") -Or
            ($_ -eq "Get-APPMPlan/Scope") -Or
            ($_ -eq "Get-APPMPlanList/Scope") -Or
            ($_ -eq "Get-APPMSubscription/Scope") -Or
            ($_ -eq "Get-APPMSubscriptionHistory/Scope") -Or
            ($_ -eq "Get-APPMSubscriptionList/Scope") -Or
            ($_ -eq "New-APPMAppPaymentRegistration/Scope") -Or
            ($_ -eq "New-APPMBillingPortalSession/Scope") -Or
            ($_ -eq "New-APPMOneTimeCheckoutSession/Scope") -Or
            ($_ -eq "New-APPMSubscriptionCheckoutSession/Scope") -Or
            ($_ -eq "Remove-APPMApp/Scope") -Or
            ($_ -eq "Stop-APPMSubscription/Scope") -Or
            ($_ -eq "Update-APPMApp/Scope") -Or
            ($_ -eq "Update-APPMAppPaymentRegistration/Scope") -Or
            ($_ -eq "Write-APPMAwsServiceEvent/Scope") -Or
            ($_ -eq "Write-APPMCustomCharge/Scope") -Or
            ($_ -eq "Write-APPMEvent/Scope")
        }
        {
            $v = "live","sandbox"
            break
        }

        # Amazon.AppMonetization.RevenueSummaryDimension
        "Get-APPMAppRevenueSummary/GroupBy"
        {
            $v = "PLAN"
            break
        }

        # Amazon.AppMonetization.SubscriptionSummaryDimension
        "Get-APPMAppSubscriptionSummary/GroupBy"
        {
            $v = "PLAN","STATUS"
            break
        }

        # Amazon.AppMonetization.ThirdPartyCostFrequency
        "Write-APPMThirdPartyCost/Frequency"
        {
            $v = "MONTHLY"
            break
        }

        # Amazon.AppMonetization.UsageSummaryDimension
        "Get-APPMAppUsageSummary/GroupBy"
        {
            $v = "METRIC","TIME","USER"
            break
        }

        # Amazon.AppMonetization.ValueKind
        "Get-APPMPlanRecommendation/ValueKind"
        {
            $v = "EXPERIENTIAL","PRODUCTIVITY"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$APPM_map = @{
    "Alternatives_ComparablesOptIn"=@("Get-APPMPlanRecommendation")
    "AppType"=@("Get-APPMPlanRecommendation")
    "BusinessType"=@("New-APPMAppPaymentRegistration")
    "Costs_Source"=@("Get-APPMPlanRecommendation")
    "CostType"=@("Get-APPMAppInfraCostSummary")
    "Currency"=@("Write-APPMThirdPartyCost")
    "Definition_BillingCycle"=@("New-APPMPlan","Update-APPMPlan")
    "Definition_Function"=@("New-APPMMetric","Update-APPMMetric")
    "Definition_Period"=@("New-APPMMetric","Update-APPMMetric")
    "Frequency"=@("Write-APPMThirdPartyCost")
    "GroupBy"=@("Get-APPMAppInfraCostSummary","Get-APPMAppRevenueSummary","Get-APPMAppSubscriptionSummary","Get-APPMAppUsageSummary")
    "PlanOptions_AnnualPlanInclusion"=@("Get-APPMPlanRecommendation")
    "PlanOptions_CreditPackInclusion"=@("Get-APPMPlanRecommendation")
    "PlanOptions_FreeTierInclusion"=@("Get-APPMPlanRecommendation")
    "PlanOptions_MaxTierInclusion"=@("Get-APPMPlanRecommendation")
    "PlanOptions_PricingModelPreference"=@("Get-APPMPlanRecommendation")
    "Scope"=@("Get-APPMApp","Get-APPMAppInfraCostSummary","Get-APPMAppPaymentRegistration","Get-APPMAppRevenueSummary","Get-APPMAppSubscriptionSummary","Get-APPMAppUsageSummary","Get-APPMEntitlementDecision","Get-APPMMetric","Get-APPMMetricList","Get-APPMMetricUsage","Get-APPMOneTimePrice","Get-APPMOneTimePriceList","Get-APPMPlan","Get-APPMPlanList","Get-APPMSubscription","Get-APPMSubscriptionHistory","Get-APPMSubscriptionList","New-APPMAppPaymentRegistration","New-APPMBillingPortalSession","New-APPMOneTimeCheckoutSession","New-APPMSubscriptionCheckoutSession","Remove-APPMApp","Stop-APPMSubscription","Update-APPMApp","Update-APPMAppPaymentRegistration","Write-APPMAwsServiceEvent","Write-APPMCustomCharge","Write-APPMEvent")
    "Segment"=@("Get-APPMPlanRecommendation")
    "Stage"=@("Get-APPMMetric","Get-APPMMetricList","Get-APPMOneTimePriceList","Get-APPMPlan","Get-APPMPlanList")
    "ValueKind"=@("Get-APPMPlanRecommendation")
}

_awsArgumentCompleterRegistration $APPM_Completers $APPM_map

$APPM_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.APPM.$($commandName.Replace('-', ''))Cmdlet]"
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

$APPM_SelectMap = @{
    "Select"=@("Set-APPMMetricAsArchived",
               "Set-APPMPlanAsArchived",
               "Stop-APPMSubscription",
               "New-APPMApp",
               "New-APPMAppPaymentRegistration",
               "New-APPMBillingPortalSession",
               "New-APPMMetric",
               "New-APPMOneTimeCheckoutSession",
               "New-APPMOneTimePrice",
               "New-APPMPlan",
               "New-APPMSubscriptionCheckoutSession",
               "Remove-APPMApp",
               "Remove-APPMOneTimePrice",
               "Remove-APPMThirdPartyCost",
               "Get-APPMApp",
               "Get-APPMAppInfraCostSummary",
               "Get-APPMAppPaymentRegistration",
               "Get-APPMAppRevenueSummary",
               "Get-APPMAppSubscriptionSummary",
               "Get-APPMAppUsageSummary",
               "Get-APPMEntitlementDecision",
               "Get-APPMMetric",
               "Get-APPMMetricUsage",
               "Get-APPMOneTimePrice",
               "Get-APPMPlan",
               "Get-APPMPlanRecommendation",
               "Get-APPMSubscription",
               "Get-APPMSubscriptionHistory",
               "Get-APPMThirdPartyCost",
               "Get-APPMAppList",
               "Get-APPMMetricList",
               "Get-APPMOneTimePriceList",
               "Get-APPMPlanList",
               "Get-APPMSubscriptionList",
               "Get-APPMResourceTag",
               "Get-APPMThirdPartyCostList",
               "Publish-APPMDraft",
               "Write-APPMAwsServiceEvent",
               "Write-APPMCustomCharge",
               "Write-APPMEvent",
               "Write-APPMThirdPartyCost",
               "Add-APPMResourceTag",
               "Remove-APPMResourceTag",
               "Update-APPMApp",
               "Update-APPMAppPaymentRegistration",
               "Update-APPMMetric",
               "Update-APPMOneTimePrice",
               "Update-APPMPlan")
}

_awsArgumentCompleterRegistration $APPM_SelectCompleters $APPM_SelectMap

