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

# Argument completions for service AWS Assurance


$ASUR_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.Assurance.AggregationLevel
        "Get-ASURAssessmentOutcomeList/AggregationLevel"
        {
            $v = "CONTROL","FRAMEWORK"
            break
        }

        # Amazon.Assurance.AssessmentMode
        "Enable-ASURFramework/AssessmentMode"
        {
            $v = "CONTINUOUS","SCHEDULED"
            break
        }

        # Amazon.Assurance.AssessmentOutcomePeriod
        "Get-ASURAssessmentOutcomeList/Period"
        {
            $v = "ONE_DAY","ONE_HOUR"
            break
        }

        # Amazon.Assurance.AssessmentOutcomeStat
        "Get-ASURAssessmentOutcomeList/Statistic"
        {
            $v = "AVG","LAST","MAX","MIN"
            break
        }

        # Amazon.Assurance.EnvironmentScope
        {
            ($_ -eq "New-ASUREnvironment/EnvironmentScope") -Or
            ($_ -eq "Update-ASUREnvironment/EnvironmentScope")
        }
        {
            $v = "ORGANIZATION","SINGLE_ACCOUNT"
            break
        }

        # Amazon.Assurance.EvidencePurpose
        "Write-ASUREvidence/Purpose"
        {
            $v = "CONTROL_EVIDENCE","FRAMEWORK_SOURCE","SCAN_EVIDENCE"
            break
        }

        # Amazon.Assurance.FrameworkType
        "Get-ASURFrameworkList/Type"
        {
            $v = "CUSTOM","MANAGED"
            break
        }

        # Amazon.Assurance.InvitationStatus
        {
            ($_ -eq "Get-ASURInboundInvitationList/Status") -Or
            ($_ -eq "Get-ASUROutboundInvitationList/Status")
        }
        {
            $v = "ACTIVE","EXPIRED","PENDING","REJECTED","REVOKED"
            break
        }

        # Amazon.Assurance.LinkMode
        {
            ($_ -eq "Update-ASUREvidence/LinkMode") -Or
            ($_ -eq "Write-ASUREvidence/LinkMode")
        }
        {
            $v = "AUTO","DISABLED","MANUAL"
            break
        }

        # Amazon.Assurance.PrincipalType
        "Register-ASURPermissionSet/PrincipalType"
        {
            $v = "GROUP","USER"
            break
        }

        # Amazon.Assurance.StatusOverrideType
        "Write-ASURControlStatusOverride/Type"
        {
            $v = "NONE","NOT_APPLICABLE"
            break
        }

        # Amazon.Assurance.TaskPriority
        "Update-ASURTask/Priority"
        {
            $v = "HIGH","LOW","MEDIUM"
            break
        }

        # Amazon.Assurance.TaskStatus
        "Update-ASURTask/Status"
        {
            $v = "CANCELLED","COMPLETED","OPEN","PENDING"
            break
        }

        # Amazon.Assurance.WorkflowType
        {
            ($_ -eq "New-ASURControl/WorkflowType") -Or
            ($_ -eq "Update-ASURControl/WorkflowType")
        }
        {
            $v = "automated-scan","document","hybrid"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$ASUR_map = @{
    "AggregationLevel"=@("Get-ASURAssessmentOutcomeList")
    "AssessmentMode"=@("Enable-ASURFramework")
    "EnvironmentScope"=@("New-ASUREnvironment","Update-ASUREnvironment")
    "LinkMode"=@("Update-ASUREvidence","Write-ASUREvidence")
    "Period"=@("Get-ASURAssessmentOutcomeList")
    "PrincipalType"=@("Register-ASURPermissionSet")
    "Priority"=@("Update-ASURTask")
    "Purpose"=@("Write-ASUREvidence")
    "Statistic"=@("Get-ASURAssessmentOutcomeList")
    "Status"=@("Get-ASURInboundInvitationList","Get-ASUROutboundInvitationList","Update-ASURTask")
    "Type"=@("Get-ASURFrameworkList","Write-ASURControlStatusOverride")
    "WorkflowType"=@("New-ASURControl","Update-ASURControl")
}

_awsArgumentCompleterRegistration $ASUR_Completers $ASUR_map

$ASUR_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.ASUR.$($commandName.Replace('-', ''))Cmdlet]"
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

$ASUR_SelectMap = @{
    "Select"=@("Approve-ASURInvitation",
               "Register-ASURPermissionSet",
               "Get-ASURCommentBatch",
               "Get-ASURControlBatch",
               "Get-ASURTaskBatch",
               "Invoke-ASURChat",
               "New-ASURComment",
               "New-ASURControl",
               "New-ASURControlGroup",
               "New-ASUREnvironment",
               "New-ASUREnvironmentConnection",
               "New-ASURFramework",
               "New-ASURInvitation",
               "New-ASURPermissionSet",
               "New-ASURProject",
               "Remove-ASURComment",
               "Remove-ASURControl",
               "Remove-ASURControlGroup",
               "Remove-ASUREnvironment",
               "Remove-ASUREnvironmentConnection",
               "Remove-ASUREvidence",
               "Remove-ASURFramework",
               "Remove-ASURInvitation",
               "Remove-ASURPermissionSet",
               "Remove-ASURProject",
               "Unregister-ASUROrganizationDelegatedAdmin",
               "Disable-ASURFramework",
               "Enable-ASURFramework",
               "Get-ASURAnnotation",
               "Get-ASURAssessment",
               "Get-ASURAssessmentReportContent",
               "Get-ASURAssessmentReportExport",
               "Get-ASURChatMessage",
               "Get-ASURComment",
               "Get-ASURControl",
               "Get-ASURControlGroup",
               "Get-ASURControlStatus",
               "Get-ASUREnvironment",
               "Get-ASUREvidence",
               "Get-ASUREvidenceContent",
               "Get-ASURFramework",
               "Get-ASURInvitation",
               "Get-ASURPermissionSet",
               "Get-ASURProject",
               "Get-ASURResourceActivitiesQueryResult",
               "Get-ASURTask",
               "Get-ASURAssessmentAnnotationList",
               "Get-ASURAssessmentJournalRecordList",
               "Get-ASURAssessmentOutcomeList",
               "Get-ASURAssessmentList",
               "Get-ASURChatSessionList",
               "Get-ASURCommentList",
               "Get-ASURConnectionItemList",
               "Get-ASURControlGroupList",
               "Get-ASURControlResourceList",
               "Get-ASURControlList",
               "Get-ASURDiscoveredResourceList",
               "Get-ASUREnabledFrameworkList",
               "Get-ASUREnvironmentConnectionList",
               "Get-ASUREnvironmentList",
               "Get-ASUREvidenceList",
               "Get-ASUREvidenceAnnotationList",
               "Get-ASURFrameworkList",
               "Get-ASURInboundInvitationList",
               "Get-ASUROutboundInvitationList",
               "Get-ASURPermissionSetAssignmentList",
               "Get-ASURPermissionSetList",
               "Get-ASURProjectList",
               "Get-ASURResourceTag",
               "Get-ASURTaskHistoryList",
               "Get-ASURTaskList",
               "Publish-ASURFramework",
               "Write-ASURControlStatusOverride",
               "Write-ASUREvidence",
               "Register-ASUROrganizationDelegatedAdmin",
               "Deny-ASURInvitation",
               "Revoke-ASURPermissionSet",
               "Start-ASURAssessment",
               "Start-ASURAssessmentReportExport",
               "Start-ASURResourceActivitiesQuery",
               "Add-ASURResourceTag",
               "Remove-ASURResourceTag",
               "Update-ASURComment",
               "Update-ASURControl",
               "Update-ASURControlGroup",
               "Update-ASUREnvironment",
               "Update-ASUREvidence",
               "Update-ASURFramework",
               "Update-ASURPermissionSet",
               "Update-ASURProject",
               "Update-ASURTask")
}

_awsArgumentCompleterRegistration $ASUR_SelectCompleters $ASUR_SelectMap

