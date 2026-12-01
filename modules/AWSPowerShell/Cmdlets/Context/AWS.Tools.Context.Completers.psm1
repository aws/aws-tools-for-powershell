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

# Argument completions for service AWS Context


$CTX_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.Context.AccessControl
        {
            ($_ -eq "Get-CTXChangeSetList/AccessControl") -Or
            ($_ -eq "Get-CTXCurationProposalList/AccessControl")
        }
        {
            $v = "ACL_RESTRICTED","NO_ACL"
            break
        }

        # Amazon.Context.Activity
        "Get-CTXChangeSetList/GeneratedBy"
        {
            $v = "DATA_SOURCE_EXTRACTION","DATA_SOURCE_INGESTION","DIRECT_MODIFICATION","ENTITY_RESOLUTION","IMPORT_DATA_DICTIONARY_TASK","IMPORT_ONTOLOGY_TASK","IMPORT_VERIFIED_QUERIES_TASK","ONTOLOGY_GROUNDING","TRACE_ANALYSIS"
            break
        }

        # Amazon.Context.ChangeSetStatus
        "Get-CTXChangeSetList/Status"
        {
            $v = "AUTHORIZED","DRAFT","FAILED","PENDING","PUBLISHED","SUPPRESSED"
            break
        }

        # Amazon.Context.ConnectionType
        "New-CTXConnection/DataSource_Type"
        {
            $v = "BEDROCK_KNOWLEDGE_BASE","DATABRICKS","GLUE_DATA_CATALOG","SNOWFLAKE"
            break
        }

        # Amazon.Context.ContextAgentTracesStatus
        {
            ($_ -eq "New-CTXAgentContext/TraceAnalysisConfig_IncludeContextAgentTrace") -Or
            ($_ -eq "Update-CTXAgentContext/TraceAnalysisConfig_IncludeContextAgentTrace")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Context.CurationPolicyStatusFilter
        "Get-CTXCurationPolicyList/Status"
        {
            $v = "ACTIVE","DRAFT"
            break
        }

        # Amazon.Context.CurationProposalStatus
        "Get-CTXCurationProposalList/Status"
        {
            $v = "APPROVED","ARCHIVED","FAILED","PENDING_REVIEW","PUBLISHING","REJECTED","SUPERSEDED"
            break
        }

        # Amazon.Context.DeletionMode
        "Remove-CTXConnection/DeletionMode"
        {
            $v = "DELETE","RETAIN"
            break
        }

        # Amazon.Context.EmitTrace
        {
            ($_ -eq "Get-CTXAgenticStream/AnalysisConfiguration_EmitTrace") -Or
            ($_ -eq "Invoke-CTXAgenticRetrieve/AnalysisConfiguration_EmitTrace")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Context.EntityResolutionStatus
        {
            ($_ -eq "New-CTXAgentContext/EntityResolutionConfig_Status") -Or
            ($_ -eq "Update-CTXAgentContext/EntityResolutionConfig_Status")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Context.OntologySourceFormat
        {
            ($_ -eq "Get-CTXOntology/SourceFormat") -Or
            ($_ -eq "New-CTXOntology/SourceFormat")
        }
        {
            $v = "TURTLE"
            break
        }

        # Amazon.Context.SearchAgentContextType
        "Search-CTXAgentContext/SearchType"
        {
            $v = "AUTO","KEYWORD","SEMANTIC"
            break
        }

        # Amazon.Context.SyncFrequency
        {
            ($_ -eq "New-CTXConnection/SyncSchedule_Frequency") -Or
            ($_ -eq "Update-CTXConnection/SyncSchedule_Frequency")
        }
        {
            $v = "DAILY","HOURLY","MONTHLY","WEEKLY"
            break
        }

        # Amazon.Context.TaskStatus
        "Get-CTXTaskList/Status"
        {
            $v = "CANCELLED","CANCELLING","COMPLETED","FAILED","IN_PROGRESS","PENDING"
            break
        }

        # Amazon.Context.TaskType
        "Get-CTXTaskList/Type"
        {
            $v = "IMPORT_DATA_DICTIONARY","IMPORT_ONTOLOGY","IMPORT_VERIFIED_QUERIES"
            break
        }

        # Amazon.Context.TraceAnalysisStatus
        {
            ($_ -eq "New-CTXAgentContext/TraceAnalysisConfig_Status") -Or
            ($_ -eq "Update-CTXAgentContext/TraceAnalysisConfig_Status")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Context.TraceFormat
        "Write-CTXTrace/Format"
        {
            $v = "ANTHROPIC","BEDROCK_CONVERSE","KIRO","OTEL"
            break
        }

        # Amazon.Context.TraversalDirection
        "Invoke-CTXAgentContextTraversal/TraversalStrategy_Direction"
        {
            $v = "BOTH","INCOMING","OUTGOING"
            break
        }

        # Amazon.Context.WorkforceSignInStatus
        {
            ($_ -eq "New-CTXAgentContext/WorkforceSignInConfig_Status") -Or
            ($_ -eq "Update-CTXAgentContext/WorkforceSignInConfig_Status")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$CTX_map = @{
    "AccessControl"=@("Get-CTXChangeSetList","Get-CTXCurationProposalList")
    "AnalysisConfiguration_EmitTrace"=@("Get-CTXAgenticStream","Invoke-CTXAgenticRetrieve")
    "DataSource_Type"=@("New-CTXConnection")
    "DeletionMode"=@("Remove-CTXConnection")
    "EntityResolutionConfig_Status"=@("New-CTXAgentContext","Update-CTXAgentContext")
    "Format"=@("Write-CTXTrace")
    "GeneratedBy"=@("Get-CTXChangeSetList")
    "SearchType"=@("Search-CTXAgentContext")
    "SourceFormat"=@("Get-CTXOntology","New-CTXOntology")
    "Status"=@("Get-CTXChangeSetList","Get-CTXCurationPolicyList","Get-CTXCurationProposalList","Get-CTXTaskList")
    "SyncSchedule_Frequency"=@("New-CTXConnection","Update-CTXConnection")
    "TraceAnalysisConfig_IncludeContextAgentTrace"=@("New-CTXAgentContext","Update-CTXAgentContext")
    "TraceAnalysisConfig_Status"=@("New-CTXAgentContext","Update-CTXAgentContext")
    "TraversalStrategy_Direction"=@("Invoke-CTXAgentContextTraversal")
    "Type"=@("Get-CTXTaskList")
    "WorkforceSignInConfig_Status"=@("New-CTXAgentContext","Update-CTXAgentContext")
}

_awsArgumentCompleterRegistration $CTX_Completers $CTX_map

$CTX_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.CTX.$($commandName.Replace('-', ''))Cmdlet]"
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

$CTX_SelectMap = @{
    "Select"=@("Approve-CTXCurationProposal",
               "Invoke-CTXAgenticRetrieve",
               "Get-CTXAgenticStream",
               "Add-CTXCurationPolicy",
               "Stop-CTXOntologyInduction",
               "Stop-CTXTask",
               "New-CTXAgentContext",
               "New-CTXChangeSet",
               "New-CTXConnection",
               "New-CTXCurationPolicy",
               "New-CTXCurationPolicyVersion",
               "New-CTXOntology",
               "Remove-CTXAgentContext",
               "Remove-CTXConnection",
               "Remove-CTXCurationPolicy",
               "Remove-CTXOntology",
               "Remove-CTXOntologyInduction",
               "Remove-CTXResourcePolicy",
               "Unregister-CTXCurationPolicy",
               "Invoke-CTXSql",
               "Get-CTXAgentContext",
               "Get-CTXChangeSet",
               "Get-CTXConnection",
               "Get-CTXCurationPolicy",
               "Get-CTXCurationProposal",
               "Get-CTXOntology",
               "Get-CTXOntologyInduction",
               "Get-CTXResourcePolicy",
               "Get-CTXTask",
               "Get-CTXAgentContextList",
               "Get-CTXChangeSetOperationList",
               "Get-CTXChangeSetList",
               "Get-CTXConnectionList",
               "Get-CTXCurationPolicyList",
               "Get-CTXCurationProposalList",
               "Get-CTXOntologyList",
               "Get-CTXOntologyInductionList",
               "Get-CTXResourceTag",
               "Get-CTXTaskList",
               "Write-CTXResourcePolicy",
               "Write-CTXTrace",
               "Deny-CTXCurationProposal",
               "Search-CTXAgentContext",
               "Start-CTXOntologyInduction",
               "Start-CTXTask",
               "Add-CTXResourceTag",
               "Invoke-CTXAgentContextTraversal",
               "Remove-CTXResourceTag",
               "Update-CTXAgentContext",
               "Update-CTXChangeSet",
               "Update-CTXConnection",
               "Update-CTXCurationPolicy")
}

_awsArgumentCompleterRegistration $CTX_SelectCompleters $CTX_SelectMap

