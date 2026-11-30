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

# Argument completions for service Amazon Elastic Container Registry Public


$ECRP_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.ECRPublic.ImageStatus
        "Set-ECRPImageStatus/Status"
        {
            $v = "ACTIVE","DEPRECATED"
            break
        }

        # Amazon.ECRPublic.PublisherReportGranularity
        "Get-ECRPPublisherReportList/Granularity"
        {
            $v = "MONTHLY","WEEKLY"
            break
        }

        # Amazon.ECRPublic.PublisherReportType
        "Get-ECRPPublisherReportList/ReportType"
        {
            $v = "SUMMARY","TRENDS"
            break
        }

        # Amazon.ECRPublic.RepositoryState
        "Set-ECRPRepositoryState/State"
        {
            $v = "AVAILABLE","DRAFT","HIDDEN"
            break
        }

        # Amazon.ECRPublic.RepositoryType
        {
            ($_ -eq "Add-ECRPRepository/AssociatedRepositoryType") -Or
            ($_ -eq "Unregister-ECRPRepository/AssociatedRepositoryType") -Or
            ($_ -eq "Add-ECRPRepository/RepositoryType") -Or
            ($_ -eq "Complete-ECRPLayerUpload/RepositoryType") -Or
            ($_ -eq "Get-ECRPImage/RepositoryType") -Or
            ($_ -eq "Get-ECRPImageScanFindingDetail/RepositoryType") -Or
            ($_ -eq "Get-ECRPImageTag/RepositoryType") -Or
            ($_ -eq "Get-ECRPLayerAvailabilityBatch/RepositoryType") -Or
            ($_ -eq "Remove-ECRPImageBatch/RepositoryType") -Or
            ($_ -eq "Send-ECRPLayerPart/RepositoryType") -Or
            ($_ -eq "Set-ECRPImageStatus/RepositoryType") -Or
            ($_ -eq "Set-ECRPRepositoryState/RepositoryType") -Or
            ($_ -eq "Start-ECRPLayerUpload/RepositoryType") -Or
            ($_ -eq "Unregister-ECRPRepository/RepositoryType") -Or
            ($_ -eq "Write-ECRPImage/RepositoryType")
        }
        {
            $v = "FREE","PREMIUM"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$ECRP_map = @{
    "AssociatedRepositoryType"=@("Add-ECRPRepository","Unregister-ECRPRepository")
    "Granularity"=@("Get-ECRPPublisherReportList")
    "ReportType"=@("Get-ECRPPublisherReportList")
    "RepositoryType"=@("Add-ECRPRepository","Complete-ECRPLayerUpload","Get-ECRPImage","Get-ECRPImageScanFindingDetail","Get-ECRPImageTag","Get-ECRPLayerAvailabilityBatch","Remove-ECRPImageBatch","Send-ECRPLayerPart","Set-ECRPImageStatus","Set-ECRPRepositoryState","Start-ECRPLayerUpload","Unregister-ECRPRepository","Write-ECRPImage")
    "State"=@("Set-ECRPRepositoryState")
    "Status"=@("Set-ECRPImageStatus")
}

_awsArgumentCompleterRegistration $ECRP_Completers $ECRP_map

$ECRP_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.ECRP.$($commandName.Replace('-', ''))Cmdlet]"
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

$ECRP_SelectMap = @{
    "Select"=@("Add-ECRPRepository",
               "Get-ECRPLayerAvailabilityBatch",
               "Remove-ECRPImageBatch",
               "Complete-ECRPLayerUpload",
               "New-ECRPPremiumRepository",
               "New-ECRPRepository",
               "Remove-ECRPPremiumRepository",
               "Remove-ECRPPremiumRepositoryPolicy",
               "Remove-ECRPRepository",
               "Remove-ECRPRepositoryPolicy",
               "Get-ECRPEntitledImageDetail",
               "Get-ECRPEntitledImageTagDetail",
               "Get-ECRPEntitledRepositoryDetail",
               "Get-ECRPImage",
               "Get-ECRPImageScanFindingDetail",
               "Get-ECRPImageTag",
               "Get-ECRPPremiumRepositoryDetail",
               "Get-ECRPRegistry",
               "Get-ECRPRepository",
               "Unregister-ECRPRepository",
               "Get-ECRPAuthorizationToken",
               "Get-ECRPDownloadUrlForPublisherReport",
               "Get-ECRPPremiumRepositoryCatalogData",
               "Get-ECRPPremiumRepositoryPolicy",
               "Get-ECRPRegistryCatalogData",
               "Get-ECRPRepositoryCatalogData",
               "Get-ECRPRepositoryPolicy",
               "Start-ECRPLayerUpload",
               "Get-ECRPPublisherReportList",
               "Get-ECRPResourceTag",
               "Write-ECRPImage",
               "Write-ECRPPremiumRepositoryCatalogData",
               "Write-ECRPPremiumRepositoryProduct",
               "Write-ECRPRegistryCatalogData",
               "Write-ECRPRepositoryCatalogData",
               "Set-ECRPImageStatus",
               "Set-ECRPPremiumRepositoryPolicy",
               "Set-ECRPRepositoryPolicy",
               "Set-ECRPRepositoryState",
               "Add-ECRPResourceTag",
               "Remove-ECRPResourceTag",
               "Send-ECRPLayerPart")
}

_awsArgumentCompleterRegistration $ECRP_SelectCompleters $ECRP_SelectMap

