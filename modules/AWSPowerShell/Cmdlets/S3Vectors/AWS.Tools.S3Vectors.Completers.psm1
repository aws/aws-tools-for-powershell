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

# Argument completions for service Amazon S3 Vectors


$S3V_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.S3Vectors.DataType
        "New-S3VIndex/DataType"
        {
            $v = "float32"
            break
        }

        # Amazon.S3Vectors.DistanceMetric
        "New-S3VIndex/DistanceMetric"
        {
            $v = "cosine","euclidean"
            break
        }

        # Amazon.S3Vectors.IndexMode
        {
            ($_ -eq "Write-S3VVectorBucketDefaultIndexMode/DefaultIndexMode") -Or
            ($_ -eq "Update-S3VIndexMode/IndexMode") -Or
            ($_ -eq "Search-S3VVector/QueryMode")
        }
        {
            $v = "CLASSIC","ENHANCED"
            break
        }

        # Amazon.S3Vectors.PartitionDateSource
        "Write-S3VVectorBucketLogging/VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource"
        {
            $v = "DeliveryTime","EventTime"
            break
        }

        # Amazon.S3Vectors.SseType
        {
            ($_ -eq "New-S3VIndex/EncryptionConfiguration_SseType") -Or
            ($_ -eq "New-S3VVectorBucket/EncryptionConfiguration_SseType")
        }
        {
            $v = "AES256","aws:kms"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$S3V_map = @{
    "DataType"=@("New-S3VIndex")
    "DefaultIndexMode"=@("Write-S3VVectorBucketDefaultIndexMode")
    "DistanceMetric"=@("New-S3VIndex")
    "EncryptionConfiguration_SseType"=@("New-S3VIndex","New-S3VVectorBucket")
    "IndexMode"=@("Update-S3VIndexMode")
    "QueryMode"=@("Search-S3VVector")
    "VectorBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource"=@("Write-S3VVectorBucketLogging")
}

_awsArgumentCompleterRegistration $S3V_Completers $S3V_map

$S3V_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.S3V.$($commandName.Replace('-', ''))Cmdlet]"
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

$S3V_SelectMap = @{
    "Select"=@("New-S3VIndex",
               "New-S3VVectorBucket",
               "Remove-S3VIndex",
               "Remove-S3VVectorBucket",
               "Remove-S3VVectorBucketPolicy",
               "Remove-S3VVector",
               "Get-S3VIndex",
               "Get-S3VVectorBucket",
               "Get-S3VVectorBucketLogging",
               "Get-S3VVectorBucketPolicy",
               "Get-S3VVector",
               "Get-S3VIndexList",
               "Get-S3VResourceTag",
               "Get-S3VVectorBucketList",
               "Get-S3VVectorList",
               "Write-S3VVectorBucketDefaultIndexMode",
               "Write-S3VVectorBucketLogging",
               "Write-S3VVectorBucketPolicy",
               "Write-S3VVector",
               "Search-S3VVector",
               "Add-S3VResourceTag",
               "Remove-S3VResourceTag",
               "Update-S3VIndexMode",
               "Update-S3VMetadataConfiguration")
}

_awsArgumentCompleterRegistration $S3V_SelectCompleters $S3V_SelectMap

