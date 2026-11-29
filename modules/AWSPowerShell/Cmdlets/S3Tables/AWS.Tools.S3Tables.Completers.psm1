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

# Argument completions for service Amazon S3 Tables


$S3T_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.S3Tables.ChecksumAlgorithm
        "Write-S3TRow/ChecksumAlgorithm"
        {
            $v = "CRC32","CRC32C","CRC64NVME","SHA1","SHA256"
            break
        }

        # Amazon.S3Tables.CompressionCodec
        "Start-S3TTableMigration/DestinationTable_Properties_CompressionCodec"
        {
            $v = "gzip","snappy","uncompressed","zstd"
            break
        }

        # Amazon.S3Tables.DataFileFormat
        "Start-S3TTableMigration/DestinationTable_Properties_WriteFormat"
        {
            $v = "parquet"
            break
        }

        # Amazon.S3Tables.IcebergCompactionStrategy
        {
            ($_ -eq "Start-S3TTableMigration/DataMigration_MaintenanceSettings_IcebergCompaction_Strategy") -Or
            ($_ -eq "Write-S3TTableMaintenanceConfiguration/IcebergCompaction_Strategy")
        }
        {
            $v = "auto","binpack","sort","z-order"
            break
        }

        # Amazon.S3Tables.IncompatibleValuesPolicy
        "Start-S3TTableMigration/DataMigration_MigrationPolicies_IncompatibleValuesPolicy"
        {
            $v = "fail","setNull"
            break
        }

        # Amazon.S3Tables.MaintenanceStatus
        {
            ($_ -eq "Write-S3TTableBucketMaintenanceConfiguration/Value_Status") -Or
            ($_ -eq "Write-S3TTableMaintenanceConfiguration/Value_Status")
        }
        {
            $v = "disabled","enabled"
            break
        }

        # Amazon.S3Tables.MigrationRequestedState
        "Update-S3TTableMigration/RequestedState"
        {
            $v = "cancelled","queued"
            break
        }

        # Amazon.S3Tables.MigrationSourceType
        "Start-S3TTableMigration/SourceType"
        {
            $v = "glueTable"
            break
        }

        # Amazon.S3Tables.MigrationState
        "Get-S3TTableMigrationList/State"
        {
            $v = "cancelled","cancelling","failed","migrating","new","pendingReview","planning","queued","succeeded"
            break
        }

        # Amazon.S3Tables.OpenTableFormat
        "New-S3TTable/Format"
        {
            $v = "ICEBERG"
            break
        }

        # Amazon.S3Tables.PartitionDateSource
        "Write-S3TTableBucketLogging/TableBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource"
        {
            $v = "DeliveryTime","EventTime"
            break
        }

        # Amazon.S3Tables.PayloadFormat
        "Write-S3TRow/PayloadFormat"
        {
            $v = "AVRO","JSON"
            break
        }

        # Amazon.S3Tables.SchemaV2FieldType
        {
            ($_ -eq "Start-S3TTableMigration/DestinationTable_Schema_Type") -Or
            ($_ -eq "New-S3TTable/Metadata_Iceberg_SchemaV2_Type")
        }
        {
            $v = "struct"
            break
        }

        # Amazon.S3Tables.SSEAlgorithm
        {
            ($_ -eq "Start-S3TTableMigration/DestinationTable_EncryptionConfiguration_SseAlgorithm") -Or
            ($_ -eq "New-S3TTable/EncryptionConfiguration_SseAlgorithm") -Or
            ($_ -eq "New-S3TTableBucket/EncryptionConfiguration_SseAlgorithm") -Or
            ($_ -eq "Write-S3TTableBucketEncryption/EncryptionConfiguration_SseAlgorithm") -Or
            ($_ -eq "Write-S3TStorageLensConfiguration/StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm") -Or
            ($_ -eq "Write-S3TStorageLensConfiguration/StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm")
        }
        {
            $v = "AES256","aws:kms"
            break
        }

        # Amazon.S3Tables.StorageClass
        {
            ($_ -eq "Start-S3TTableMigration/DestinationTable_StorageClassConfiguration_StorageClass") -Or
            ($_ -eq "New-S3TTable/StorageClassConfiguration_StorageClass") -Or
            ($_ -eq "New-S3TTableBucket/StorageClassConfiguration_StorageClass") -Or
            ($_ -eq "Write-S3TTableBucketStorageClass/StorageClassConfiguration_StorageClass")
        }
        {
            $v = "INTELLIGENT_TIERING","STANDARD"
            break
        }

        # Amazon.S3Tables.StorageLensOutputFormat
        "Write-S3TStorageLensConfiguration/StorageLensConfiguration_DataExport_S3BucketDestination_Format"
        {
            $v = "CSV","Parquet"
            break
        }

        # Amazon.S3Tables.StorageLensOutputSchemaVersion
        "Write-S3TStorageLensConfiguration/StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion"
        {
            $v = "V_1"
            break
        }

        # Amazon.S3Tables.TableBucketMaintenanceType
        "Write-S3TTableBucketMaintenanceConfiguration/Type"
        {
            $v = "icebergUnreferencedFileRemoval"
            break
        }

        # Amazon.S3Tables.TableBucketType
        "Get-S3TTableBucketList/Type"
        {
            $v = "aws","customer"
            break
        }

        # Amazon.S3Tables.TableMaintenanceType
        "Write-S3TTableMaintenanceConfiguration/Type"
        {
            $v = "icebergCompaction","icebergSnapshotManagement"
            break
        }

        # Amazon.S3Tables.TableRecordExpirationStatus
        "Write-S3TTableRecordExpirationConfiguration/Value_Status"
        {
            $v = "disabled","enabled"
            break
        }

        # Amazon.S3Tables.UnmatchedSourceFieldsPolicy
        "Start-S3TTableMigration/DataMigration_MigrationPolicies_UnmatchedSourceFieldsPolicy"
        {
            $v = "drop","fail"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$S3T_map = @{
    "ChecksumAlgorithm"=@("Write-S3TRow")
    "DataMigration_MaintenanceSettings_IcebergCompaction_Strategy"=@("Start-S3TTableMigration")
    "DataMigration_MigrationPolicies_IncompatibleValuesPolicy"=@("Start-S3TTableMigration")
    "DataMigration_MigrationPolicies_UnmatchedSourceFieldsPolicy"=@("Start-S3TTableMigration")
    "DestinationTable_EncryptionConfiguration_SseAlgorithm"=@("Start-S3TTableMigration")
    "DestinationTable_Properties_CompressionCodec"=@("Start-S3TTableMigration")
    "DestinationTable_Properties_WriteFormat"=@("Start-S3TTableMigration")
    "DestinationTable_Schema_Type"=@("Start-S3TTableMigration")
    "DestinationTable_StorageClassConfiguration_StorageClass"=@("Start-S3TTableMigration")
    "EncryptionConfiguration_SseAlgorithm"=@("New-S3TTable","New-S3TTableBucket","Write-S3TTableBucketEncryption")
    "Format"=@("New-S3TTable")
    "IcebergCompaction_Strategy"=@("Write-S3TTableMaintenanceConfiguration")
    "Metadata_Iceberg_SchemaV2_Type"=@("New-S3TTable")
    "PayloadFormat"=@("Write-S3TRow")
    "RequestedState"=@("Update-S3TTableMigration")
    "SourceType"=@("Start-S3TTableMigration")
    "State"=@("Get-S3TTableMigrationList")
    "StorageClassConfiguration_StorageClass"=@("New-S3TTable","New-S3TTableBucket","Write-S3TTableBucketStorageClass")
    "StorageLensConfiguration_DataExport_S3BucketDestination_Encryption_SseAlgorithm"=@("Write-S3TStorageLensConfiguration")
    "StorageLensConfiguration_DataExport_S3BucketDestination_Format"=@("Write-S3TStorageLensConfiguration")
    "StorageLensConfiguration_DataExport_S3BucketDestination_OutputSchemaVersion"=@("Write-S3TStorageLensConfiguration")
    "StorageLensConfiguration_DataExport_StorageLensTableDestination_Encryption_SseAlgorithm"=@("Write-S3TStorageLensConfiguration")
    "TableBucketLoggingStatus_LoggingEnabled_TargetObjectKeyFormat_PartitionedPrefix_PartitionDateSource"=@("Write-S3TTableBucketLogging")
    "Type"=@("Get-S3TTableBucketList","Write-S3TTableBucketMaintenanceConfiguration","Write-S3TTableMaintenanceConfiguration")
    "Value_Status"=@("Write-S3TTableBucketMaintenanceConfiguration","Write-S3TTableMaintenanceConfiguration","Write-S3TTableRecordExpirationConfiguration")
}

_awsArgumentCompleterRegistration $S3T_Completers $S3T_map

$S3T_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.S3T.$($commandName.Replace('-', ''))Cmdlet]"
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

$S3T_SelectMap = @{
    "Select"=@("Complete-S3TTableMigration",
               "New-S3TNamespace",
               "New-S3TTable",
               "New-S3TTableBucket",
               "Remove-S3TNamespace",
               "Remove-S3TStorageLensConfiguration",
               "Remove-S3TTable",
               "Remove-S3TTableBucket",
               "Remove-S3TTableBucketEncryption",
               "Remove-S3TTableBucketMetricsConfiguration",
               "Remove-S3TTableBucketPolicy",
               "Remove-S3TTableBucketReplication",
               "Remove-S3TTablePolicy",
               "Remove-S3TTableReplication",
               "Unregister-S3TTableReplication",
               "Get-S3TChannel",
               "Get-S3TNamespace",
               "Get-S3TStorageLensConfiguration",
               "Get-S3TTable",
               "Get-S3TTableBucket",
               "Get-S3TTableBucketEncryption",
               "Get-S3TTableBucketLogging",
               "Get-S3TTableBucketMaintenanceConfiguration",
               "Get-S3TTableBucketMetricsConfiguration",
               "Get-S3TTableBucketPolicy",
               "Get-S3TTableBucketReplication",
               "Get-S3TTableBucketStorageClass",
               "Get-S3TTableEncryption",
               "Get-S3TTableMaintenanceConfiguration",
               "Get-S3TTableMaintenanceJobStatus",
               "Get-S3TTableMetadataLocation",
               "Get-S3TTableMigration",
               "Get-S3TTablePolicy",
               "Get-S3TTableRecordExpirationConfiguration",
               "Get-S3TTableRecordExpirationJobStatus",
               "Get-S3TTableReplication",
               "Get-S3TTableReplicationStatus",
               "Get-S3TTableStorageClass",
               "Get-S3TNamespaceList",
               "Get-S3TStorageLensConfigurationList",
               "Get-S3TTableBucketList",
               "Get-S3TTableMigrationList",
               "Get-S3TTableList",
               "Get-S3TResourceTag",
               "Write-S3TRow",
               "Write-S3TStorageLensConfiguration",
               "Write-S3TTableBucketEncryption",
               "Write-S3TTableBucketLogging",
               "Write-S3TTableBucketMaintenanceConfiguration",
               "Write-S3TTableBucketMetricsConfiguration",
               "Write-S3TTableBucketPolicy",
               "Write-S3TTableBucketReplication",
               "Write-S3TTableBucketStorageClass",
               "Write-S3TTableMaintenanceConfiguration",
               "Write-S3TTablePolicy",
               "Write-S3TTableRecordExpirationConfiguration",
               "Write-S3TTableReplication",
               "Rename-S3TTable",
               "Start-S3TTableMigration",
               "Sync-S3TTableMigration",
               "Add-S3TResourceTag",
               "Remove-S3TResourceTag",
               "Update-S3TTableMetadataLocation",
               "Update-S3TTableMigration")
}

_awsArgumentCompleterRegistration $S3T_SelectCompleters $S3T_SelectMap

