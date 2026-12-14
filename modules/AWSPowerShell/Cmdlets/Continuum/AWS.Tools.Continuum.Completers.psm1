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

# Argument completions for service AWS Continuum


$CONT_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.Continuum.CollectorType
        "New-CONTCollector/Type"
        {
            $v = "AWS_COLLECTOR"
            break
        }

        # Amazon.Continuum.DomainVerificationMethod
        {
            ($_ -eq "New-CONTTargetDomain/VerificationMethod") -Or
            ($_ -eq "Update-CONTTargetDomain/VerificationMethod")
        }
        {
            $v = "DNS_TXT","HTTP_ROUTE","PRIVATE_VPC"
            break
        }

        # Amazon.Continuum.FocusMode
        {
            ($_ -eq "New-CONTEnvironment/Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode") -Or
            ($_ -eq "Update-CONTEnvironment/Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode")
        }
        {
            $v = "COMPREHENSIVE","FOCUSED"
            break
        }

        # Amazon.Continuum.GitLabTargetType
        "New-CONTIntegration/ProviderConfiguration_Gitlab_TargetType"
        {
            $v = "GROUP","PROJECT"
            break
        }

        # Amazon.Continuum.IntegrationAuthorizationProviderType
        "Start-CONTIntegrationAuthorization/ProviderType"
        {
            $v = "GITHUB"
            break
        }

        # Amazon.Continuum.IssueArtifactType
        "Get-CONTCodeIssueArtifactList/ArtifactType"
        {
            $v = "AGENT_COMMUNICATION","DECISION","EVIDENCE","PATCH","REMEDIATION_PROPOSAL","VALIDATION_EVIDENCE"
            break
        }

        # Amazon.Continuum.PatchCreationPolicy
        {
            ($_ -eq "New-CONTEnvironment/Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy") -Or
            ($_ -eq "Update-CONTEnvironment/Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Continuum.PentestCleanUpStrategy
        {
            ($_ -eq "New-CONTPentest/CleanUpStrategy") -Or
            ($_ -eq "Update-CONTPentest/CleanUpStrategy")
        }
        {
            $v = "BEST_EFFORT_DELETE","RETAIN_ALL"
            break
        }

        # Amazon.Continuum.PentestCodeRemediationStrategy
        {
            ($_ -eq "New-CONTPentest/CodeRemediationStrategy") -Or
            ($_ -eq "Update-CONTPentest/CodeRemediationStrategy")
        }
        {
            $v = "AUTOMATIC","DISABLED"
            break
        }

        # Amazon.Continuum.PentestConfidenceLevel
        "Get-CONTPentestFindingList/Confidence"
        {
            $v = "FALSE_POSITIVE","HIGH","LOW","MEDIUM","UNCONFIRMED"
            break
        }

        # Amazon.Continuum.PentestFindingStatus
        {
            ($_ -eq "Get-CONTPentestFindingList/Status") -Or
            ($_ -eq "Update-CONTPentestFinding/Status")
        }
        {
            $v = "ACCEPTED","ACTIVE","FALSE_POSITIVE","RESOLVED"
            break
        }

        # Amazon.Continuum.PentestJobType
        {
            ($_ -eq "Get-CONTPentestJobList/JobType") -Or
            ($_ -eq "Start-CONTPentestJob/JobType")
        }
        {
            $v = "FULL","REVALIDATION"
            break
        }

        # Amazon.Continuum.PentestResourceType
        "Get-CONTPentestIntegratedResourceList/ResourceType"
        {
            $v = "CODE_REPOSITORY"
            break
        }

        # Amazon.Continuum.PentestRiskLevel
        {
            ($_ -eq "Get-CONTPentestFindingList/RiskLevel") -Or
            ($_ -eq "Update-CONTPentestFinding/RiskLevel")
        }
        {
            $v = "CRITICAL","HIGH","INFORMATIONAL","LOW","MEDIUM","UNKNOWN"
            break
        }

        # Amazon.Continuum.PentestStepName
        "Get-CONTPentestJobTaskList/StepName"
        {
            $v = "FINALIZING","PENTEST","PREFLIGHT","STATIC_ANALYSIS"
            break
        }

        # Amazon.Continuum.PentestThreatModelingStrategy
        {
            ($_ -eq "New-CONTPentest/ThreatModelingStrategy") -Or
            ($_ -eq "Update-CONTPentest/ThreatModelingStrategy")
        }
        {
            $v = "DISABLED","EVERY_RUN","ONCE"
            break
        }

        # Amazon.Continuum.SupplyChainPolicyType
        "Get-CONTSupplyChainPolicyList/PolicyType"
        {
            $v = "CUSTOMER_MANAGED","SERVICE_MANAGED"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$CONT_map = @{
    "ArtifactType"=@("Get-CONTCodeIssueArtifactList")
    "CleanUpStrategy"=@("New-CONTPentest","Update-CONTPentest")
    "CodeRemediationStrategy"=@("New-CONTPentest","Update-CONTPentest")
    "Confidence"=@("Get-CONTPentestFindingList")
    "Configuration_CodeConfiguration_EnvironmentConfiguration_FocusMode"=@("New-CONTEnvironment","Update-CONTEnvironment")
    "Configuration_CodeConfiguration_EnvironmentConfiguration_PatchCreationPolicy"=@("New-CONTEnvironment","Update-CONTEnvironment")
    "JobType"=@("Get-CONTPentestJobList","Start-CONTPentestJob")
    "PolicyType"=@("Get-CONTSupplyChainPolicyList")
    "ProviderConfiguration_Gitlab_TargetType"=@("New-CONTIntegration")
    "ProviderType"=@("Start-CONTIntegrationAuthorization")
    "ResourceType"=@("Get-CONTPentestIntegratedResourceList")
    "RiskLevel"=@("Get-CONTPentestFindingList","Update-CONTPentestFinding")
    "Status"=@("Get-CONTPentestFindingList","Update-CONTPentestFinding")
    "StepName"=@("Get-CONTPentestJobTaskList")
    "ThreatModelingStrategy"=@("New-CONTPentest","Update-CONTPentest")
    "Type"=@("New-CONTCollector")
    "VerificationMethod"=@("New-CONTTargetDomain","Update-CONTTargetDomain")
}

_awsArgumentCompleterRegistration $CONT_Completers $CONT_map

$CONT_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.CONT.$($commandName.Replace('-', ''))Cmdlet]"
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

$CONT_SelectMap = @{
    "Select"=@("Register-CONTCollector",
               "Remove-CONTPentestBatch",
               "Get-CONTPentestFindingBatch",
               "Get-CONTPentestJobBatch",
               "Get-CONTPentestJobTaskBatch",
               "Get-CONTPentestBatch",
               "Get-CONTPentestThreatModelRunBatch",
               "Get-CONTPentestThreatBatch",
               "Get-CONTTargetDomainBatch",
               "New-CONTCodeFinding",
               "New-CONTCodeScan",
               "New-CONTCollector",
               "New-CONTEnvironment",
               "New-CONTIntegration",
               "New-CONTPackageDecision",
               "New-CONTPentest",
               "New-CONTSupplyChainPolicy",
               "New-CONTSupplyChainPolicyException",
               "New-CONTTargetDomain",
               "Remove-CONTCollector",
               "Remove-CONTEnvironment",
               "Remove-CONTIntegration",
               "Remove-CONTSupplyChainPolicy",
               "Remove-CONTSupplyChainPolicyException",
               "Remove-CONTTargetDomain",
               "Unregister-CONTCollector",
               "Get-CONTCodeFinding",
               "Get-CONTCodeIssue",
               "Get-CONTCodeIssueArtifact",
               "Get-CONTCodeScan",
               "Get-CONTCollector",
               "Get-CONTCollectorDataAccessAuthorization",
               "Get-CONTEnvironment",
               "Get-CONTIntegration",
               "Get-CONTPackageDecision",
               "Get-CONTResourcePolicy",
               "Get-CONTSupplyChainManagedPolicy",
               "Get-CONTSupplyChainPolicy",
               "Get-CONTSupplyChainPolicyException",
               "Get-CONTVulnerability",
               "Get-CONTAssociatedCollectorList",
               "Get-CONTAssociatedEnvironmentList",
               "Get-CONTCodeFindingList",
               "Get-CONTCodeIssueArtifactList",
               "Get-CONTCodeIssueList",
               "Get-CONTCodeScanList",
               "Get-CONTCollectorList",
               "Get-CONTDecisionEvidenceList",
               "Get-CONTEnvironmentList",
               "Get-CONTIntegrationList",
               "Get-CONTPackageDecisionList",
               "Get-CONTPentestActorMessageList",
               "Get-CONTPentestDiscoveredEndpointList",
               "Get-CONTPentestFindingList",
               "Get-CONTPentestIntegratedResourceList",
               "Get-CONTPentestJobList",
               "Get-CONTPentestJobTaskList",
               "Get-CONTPentestList",
               "Get-CONTPentestThreatModelRunList",
               "Get-CONTPentestThreatList",
               "Get-CONTSupplyChainPolicyList",
               "Get-CONTSupplyChainPolicyExceptionList",
               "Get-CONTResourceTag",
               "Get-CONTTargetDomainList",
               "Write-CONTResourcePolicy",
               "Start-CONTIntegrationAuthorization",
               "Start-CONTPentestCodeRemediation",
               "Start-CONTPentestJob",
               "Start-CONTPentestThreatModelRun",
               "Stop-CONTPentestJob",
               "Stop-CONTPentestThreatModelRun",
               "Add-CONTResourceTag",
               "Remove-CONTResourceTag",
               "Update-CONTCollector",
               "Update-CONTEnvironment",
               "Update-CONTIntegration",
               "Update-CONTPentest",
               "Update-CONTPentestFinding",
               "Update-CONTPentestIntegratedResource",
               "Update-CONTSupplyChainPolicy",
               "Update-CONTSupplyChainPolicyException",
               "Update-CONTTargetDomain",
               "Confirm-CONTTargetDomain")
}

_awsArgumentCompleterRegistration $CONT_SelectCompleters $CONT_SelectMap

