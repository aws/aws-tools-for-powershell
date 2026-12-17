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

# Argument completions for service Amazon Connect Cases


$CCAS_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.ConnectCases.AutoIncludeFields
        "Write-CCASCaseEventConfiguration/EventBridge_IncludedData_CaseData_AutoIncludeField"
        {
            $v = "All","Custom","System"
            break
        }

        # Amazon.ConnectCases.CommentBodyTextType
        {
            ($_ -eq "New-CCASRelatedItem/Comment_ContentType") -Or
            ($_ -eq "New-CCASRelatedItemBatch/Content_Comment_ContentType") -Or
            ($_ -eq "Update-CCASRelatedItem/Content_Comment_ContentType")
        }
        {
            $v = "Text/Plain"
            break
        }

        # Amazon.ConnectCases.FieldType
        "New-CCASField/Type"
        {
            $v = "Boolean","DateTime","Number","SingleSelect","Text","Url","User"
            break
        }

        # Amazon.ConnectCases.IdentifierType
        {
            ($_ -eq "Get-CCASCase/IdentifierType") -Or
            ($_ -eq "Get-CCASLayout/IdentifierType") -Or
            ($_ -eq "Get-CCASTemplate/IdentifierType") -Or
            ($_ -eq "New-CCASRelatedItem/IdentifierType") -Or
            ($_ -eq "Remove-CCASCase/IdentifierType") -Or
            ($_ -eq "Remove-CCASCaseRule/IdentifierType") -Or
            ($_ -eq "Remove-CCASField/IdentifierType") -Or
            ($_ -eq "Remove-CCASLayout/IdentifierType") -Or
            ($_ -eq "Remove-CCASRelatedItem/IdentifierType") -Or
            ($_ -eq "Remove-CCASTemplate/IdentifierType") -Or
            ($_ -eq "Search-CCASRelatedItem/IdentifierType") -Or
            ($_ -eq "Update-CCASCase/IdentifierType") -Or
            ($_ -eq "Update-CCASCaseRule/IdentifierType") -Or
            ($_ -eq "Update-CCASField/IdentifierType") -Or
            ($_ -eq "Update-CCASLayout/IdentifierType") -Or
            ($_ -eq "Update-CCASRelatedItem/IdentifierType") -Or
            ($_ -eq "Update-CCASTemplate/IdentifierType")
        }
        {
            $v = "ID","NAME"
            break
        }

        # Amazon.ConnectCases.RelatedItemType
        "New-CCASRelatedItem/Type"
        {
            $v = "Comment","ConnectCase","Contact","Custom","File","Sla"
            break
        }

        # Amazon.ConnectCases.SlaType
        {
            ($_ -eq "New-CCASRelatedItemBatch/Content_Sla_SlaInputConfiguration_Type") -Or
            ($_ -eq "New-CCASRelatedItem/SlaInputConfiguration_Type")
        }
        {
            $v = "CaseField"
            break
        }

        # Amazon.ConnectCases.TemplateStatus
        {
            ($_ -eq "New-CCASTemplate/Status") -Or
            ($_ -eq "Update-CCASTemplate/Status")
        }
        {
            $v = "Active","Inactive"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$CCAS_map = @{
    "Comment_ContentType"=@("New-CCASRelatedItem")
    "Content_Comment_ContentType"=@("New-CCASRelatedItemBatch","Update-CCASRelatedItem")
    "Content_Sla_SlaInputConfiguration_Type"=@("New-CCASRelatedItemBatch")
    "EventBridge_IncludedData_CaseData_AutoIncludeField"=@("Write-CCASCaseEventConfiguration")
    "IdentifierType"=@("Get-CCASCase","Get-CCASLayout","Get-CCASTemplate","New-CCASRelatedItem","Remove-CCASCase","Remove-CCASCaseRule","Remove-CCASField","Remove-CCASLayout","Remove-CCASRelatedItem","Remove-CCASTemplate","Search-CCASRelatedItem","Update-CCASCase","Update-CCASCaseRule","Update-CCASField","Update-CCASLayout","Update-CCASRelatedItem","Update-CCASTemplate")
    "SlaInputConfiguration_Type"=@("New-CCASRelatedItem")
    "Status"=@("New-CCASTemplate","Update-CCASTemplate")
    "Type"=@("New-CCASField","New-CCASRelatedItem")
}

_awsArgumentCompleterRegistration $CCAS_Completers $CCAS_map

$CCAS_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.CCAS.$($commandName.Replace('-', ''))Cmdlet]"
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

$CCAS_SelectMap = @{
    "Select"=@("New-CCASRelatedItemBatch",
               "Group-CCASGetCaseRule",
               "Group-CCASGetField",
               "Group-CCASPutFieldOption",
               "Update-CCASCaseBatch",
               "New-CCASCase",
               "New-CCASCaseRule",
               "New-CCASDomain",
               "New-CCASField",
               "New-CCASLayout",
               "New-CCASRelatedItem",
               "New-CCASTemplate",
               "Remove-CCASCase",
               "Remove-CCASCaseRule",
               "Remove-CCASDomain",
               "Remove-CCASField",
               "Remove-CCASLayout",
               "Remove-CCASRelatedItem",
               "Remove-CCASTemplate",
               "Get-CCASCase",
               "Get-CCASCaseAuditEvent",
               "Get-CCASCaseEventConfiguration",
               "Get-CCASDomain",
               "Get-CCASLayout",
               "Get-CCASMergeCasesStatus",
               "Get-CCASTemplate",
               "Get-CCASCaseRuleList",
               "Get-CCASCasesForContactList",
               "Get-CCASDomainList",
               "Get-CCASFieldOptionList",
               "Get-CCASFieldList",
               "Get-CCASLayoutList",
               "Get-CCASResourceTag",
               "Get-CCASTemplateList",
               "Write-CCASCaseEventConfiguration",
               "Search-CCASAllRelatedItem",
               "Search-CCASCase",
               "Search-CCASRelatedItem",
               "Start-CCASMergeCase",
               "Add-CCASResourceTag",
               "Remove-CCASResourceTag",
               "Update-CCASCase",
               "Update-CCASCaseRule",
               "Update-CCASField",
               "Update-CCASLayout",
               "Update-CCASRelatedItem",
               "Update-CCASTemplate")
}

_awsArgumentCompleterRegistration $CCAS_SelectCompleters $CCAS_SelectMap

