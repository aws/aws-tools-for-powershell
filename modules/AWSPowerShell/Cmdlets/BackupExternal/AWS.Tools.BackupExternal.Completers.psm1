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

# Argument completions for service AWS Backup External


$BAKX_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.BackupExternal.AgentPlatform
        "Get-BAKXAgentDownload/Platform"
        {
            $v = "LINUX_DEB","LINUX_RPM","LINUX_SCRIPT","LINUX_SUSE_RPM","WINDOWS"
            break
        }

        # Amazon.BackupExternal.ApplianceEnvironmentType
        "New-BAKXAppliance/EnvironmentType"
        {
            $v = "EC2","VMWARE"
            break
        }

        # Amazon.BackupExternal.ApplianceOperationModeForUpdate
        "Update-BAKXAppliance/ApplianceOperationMode"
        {
            $v = "PAUSED","RUNNING"
            break
        }

        # Amazon.BackupExternal.DiskType
        "Add-BAKXDisk/DiskType"
        {
            $v = "DATA","METADATA"
            break
        }

        # Amazon.BackupExternal.NasProtocol
        {
            ($_ -eq "New-BAKXResourceProvider/ProviderConfiguration_NasShare_Protocol") -Or
            ($_ -eq "Update-BAKXResourceProvider/ProviderConfiguration_NasShare_Protocol")
        }
        {
            $v = "NFS_3","NFS_4_1","SMB"
            break
        }

        # Amazon.BackupExternal.ResourceProviderType
        {
            ($_ -eq "New-BAKXResourceProvider/ProviderType") -Or
            ($_ -eq "Get-BAKXResourceProviderList/ResourceProviderType")
        }
        {
            $v = "MSSQL_SERVER","NAS_SHARE","ORACLEDB_CLUSTER","ORACLEDB_SERVER","SERVER_HOST","VMWARE_ESXI","VMWARE_VCENTER"
            break
        }

        # Amazon.BackupExternal.ResourceTargetConfigurationSource
        "Update-BAKXResourceTarget/TargetConfigurationSource"
        {
            $v = "PROVIDER","TARGET"
            break
        }

        # Amazon.BackupExternal.ResourceTargetType
        "Get-BAKXResourceTargetList/ResourceTargetType"
        {
            $v = "MSSQL_DATABASE","NAS_FILESYSTEM","ORACLEDB_DATABASE","SERVER_FILESYSTEM","VMWARE_VM"
            break
        }

        # Amazon.BackupExternal.ServerFilesystemBackupConsistency
        {
            ($_ -eq "New-BAKXResourceProvider/TargetConfiguration_ServerFilesystem_BackupConsistency") -Or
            ($_ -eq "Update-BAKXResourceProvider/TargetConfiguration_ServerFilesystem_BackupConsistency") -Or
            ($_ -eq "Update-BAKXResourceTarget/TargetConfiguration_ServerFilesystem_BackupConsistency")
        }
        {
            $v = "CRASH_CONSISTENT","CRASH_CONSISTENT_FALLBACK_TO_NON_CONSISTENT","NON_CONSISTENT"
            break
        }

        # Amazon.BackupExternal.SizingNodeType
        "Get-BAKXApplianceSizingRecommendation/NodeType"
        {
            $v = "EC2","VMWARE"
            break
        }

        # Amazon.BackupExternal.VmwareVmBackupConsistency
        {
            ($_ -eq "New-BAKXResourceProvider/TargetConfiguration_VmwareVm_BackupConsistency") -Or
            ($_ -eq "Update-BAKXResourceProvider/TargetConfiguration_VmwareVm_BackupConsistency") -Or
            ($_ -eq "Update-BAKXResourceTarget/TargetConfiguration_VmwareVm_BackupConsistency")
        }
        {
            $v = "APP_CONSISTENT","APP_CONSISTENT_FALLBACK_TO_CRASH_CONSISTENT","CRASH_CONSISTENT"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$BAKX_map = @{
    "ApplianceOperationMode"=@("Update-BAKXAppliance")
    "DiskType"=@("Add-BAKXDisk")
    "EnvironmentType"=@("New-BAKXAppliance")
    "NodeType"=@("Get-BAKXApplianceSizingRecommendation")
    "Platform"=@("Get-BAKXAgentDownload")
    "ProviderConfiguration_NasShare_Protocol"=@("New-BAKXResourceProvider","Update-BAKXResourceProvider")
    "ProviderType"=@("New-BAKXResourceProvider")
    "ResourceProviderType"=@("Get-BAKXResourceProviderList")
    "ResourceTargetType"=@("Get-BAKXResourceTargetList")
    "TargetConfiguration_ServerFilesystem_BackupConsistency"=@("New-BAKXResourceProvider","Update-BAKXResourceProvider","Update-BAKXResourceTarget")
    "TargetConfiguration_VmwareVm_BackupConsistency"=@("New-BAKXResourceProvider","Update-BAKXResourceProvider","Update-BAKXResourceTarget")
    "TargetConfigurationSource"=@("Update-BAKXResourceTarget")
}

_awsArgumentCompleterRegistration $BAKX_Completers $BAKX_map

$BAKX_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.BAKX.$($commandName.Replace('-', ''))Cmdlet]"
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

$BAKX_SelectMap = @{
    "Select"=@("Add-BAKXDisk",
               "New-BAKXAppliance",
               "New-BAKXResourceProvider",
               "Remove-BAKXAppliance",
               "Remove-BAKXNode",
               "Remove-BAKXResourceProvider",
               "Remove-BAKXResourceTarget",
               "Get-BAKXActivationCredential",
               "Get-BAKXAgentDownload",
               "Get-BAKXAgentUpgradeSetting",
               "Get-BAKXAppliance",
               "Get-BAKXApplianceSizingRecommendation",
               "Get-BAKXNode",
               "Get-BAKXResourceProvider",
               "Get-BAKXResourceTarget",
               "Get-BAKXApplianceList",
               "Get-BAKXDiskList",
               "Get-BAKXNodeList",
               "Get-BAKXResourceProviderList",
               "Get-BAKXResourceTargetList",
               "Get-BAKXResourceTag",
               "Write-BAKXAgentUpgradeSetting",
               "Start-BAKXResourceProviderAgentUpgrade",
               "Start-BAKXResourceProviderMigration",
               "Start-BAKXResourceProviderSync",
               "Add-BAKXResourceTag",
               "Remove-BAKXResourceTag",
               "Update-BAKXAppliance",
               "Update-BAKXResourceProvider",
               "Update-BAKXResourceTarget",
               "Confirm-BAKXNode")
}

_awsArgumentCompleterRegistration $BAKX_SelectCompleters $BAKX_SelectMap

