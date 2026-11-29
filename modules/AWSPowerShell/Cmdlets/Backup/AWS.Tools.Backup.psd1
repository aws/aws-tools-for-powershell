#
# Module manifest for module 'AWS.Tools.Backup'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.Backup.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = 'a284f370-06f4-4612-9e10-f3d5071c8b14'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The Backup module of AWS Tools for PowerShell lets developers and administrators manage AWS Backup from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
The module AWS.Tools.Installer (https://www.powershellgallery.com/packages/AWS.Tools.Installer/) makes it easier to install, update and uninstall the AWS.Tools modules.
This version of AWS Tools for PowerShell is compatible with Windows PowerShell 5.1+ and PowerShell Core 6+ on Windows, Linux and macOS. When running on Windows PowerShell, .NET Framework 4.7.2 or newer is required. Alternative modules AWSPowerShell.NetCore and AWSPowerShell, provide support for all AWS services from a single module and also support older versions of Windows PowerShell and .NET Framework.'

    # Minimum version of the PowerShell engine required by this module
    PowerShellVersion = '5.1'

    # Name of the PowerShell host required by this module
    PowerShellHostName = ''



    # Minimum version of the PowerShell host required by this module
    PowerShellHostVersion = ''

    # Minimum version of the .NET Framework required by this module
    DotNetFrameworkVersion = '4.7.2'

    # Minimum version of the common language runtime (CLR) required by this module
    CLRVersion = ''

    # Processor architecture (None, X86, Amd64, IA64) required by this module
    ProcessorArchitecture = ''

    # Modules that must be imported into the global environment prior to importing this module
    RequiredModules = @(
        @{
            ModuleName = 'AWS.Tools.Common';
            RequiredVersion = '0.0.0.0';
            Guid = 'e5b05bf3-9eee-47b2-81f2-41ddc0501b86' }    )

# Assemblies that must be loaded prior to importing this module.
    RequiredAssemblies = @(
        'AWSSDK.Backup.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.Backup.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.Backup.Completers.psm1',
        'AWS.Tools.Backup.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-BAKBackupVaultMpaApprovalTeam', 
        'Add-BAKResourceTag', 
        'Export-BAKBackupPlanTemplate', 
        'Get-BAKBackupAccessPointDetail', 
        'Get-BAKBackupAccessPointList', 
        'Get-BAKBackupAccessPointsByRecoveryPointList', 
        'Get-BAKBackupAccessPointsByResourceList', 
        'Get-BAKBackupJob', 
        'Get-BAKBackupJobList', 
        'Get-BAKBackupJobSummaryList', 
        'Get-BAKBackupPlan', 
        'Get-BAKBackupPlanFromJSON', 
        'Get-BAKBackupPlanFromTemplate', 
        'Get-BAKBackupPlanList', 
        'Get-BAKBackupPlanTemplateList', 
        'Get-BAKBackupPlanVersionList', 
        'Get-BAKBackupSelection', 
        'Get-BAKBackupSelectionList', 
        'Get-BAKBackupVault', 
        'Get-BAKBackupVaultAccessPolicy', 
        'Get-BAKBackupVaultList', 
        'Get-BAKBackupVaultNotification', 
        'Get-BAKCopyJob', 
        'Get-BAKCopyJobList', 
        'Get-BAKCopyJobSummaryList', 
        'Get-BAKFramework', 
        'Get-BAKFrameworkList', 
        'Get-BAKGlobalSetting', 
        'Get-BAKIndexedRecoveryPointList', 
        'Get-BAKLegalHold', 
        'Get-BAKLegalHoldList', 
        'Get-BAKPITRMalwareScanResult', 
        'Get-BAKProtectedResource', 
        'Get-BAKProtectedResourceList', 
        'Get-BAKProtectedResourcesByBackupVaultList', 
        'Get-BAKRecoveryPoint', 
        'Get-BAKRecoveryPointIndexDetail', 
        'Get-BAKRecoveryPointRestoreMetadata', 
        'Get-BAKRecoveryPointsByBackupVaultList', 
        'Get-BAKRecoveryPointsByLegalHoldList', 
        'Get-BAKRecoveryPointsByResourceList', 
        'Get-BAKRegionSetting', 
        'Get-BAKReportJob', 
        'Get-BAKReportJobList', 
        'Get-BAKReportPlan', 
        'Get-BAKReportPlanList', 
        'Get-BAKResourceTag', 
        'Get-BAKRestoreAccessBackupVaultList', 
        'Get-BAKRestoreJob', 
        'Get-BAKRestoreJobList', 
        'Get-BAKRestoreJobMetadata', 
        'Get-BAKRestoreJobsByProtectedResourceList', 
        'Get-BAKRestoreJobSummaryList', 
        'Get-BAKRestoreTestingInferredMetadata', 
        'Get-BAKRestoreTestingPlan', 
        'Get-BAKRestoreTestingPlanList', 
        'Get-BAKRestoreTestingSelection', 
        'Get-BAKRestoreTestingSelectionList', 
        'Get-BAKScanJob', 
        'Get-BAKScanJobList', 
        'Get-BAKScanJobSummaryList', 
        'Get-BAKSupportedResourceType', 
        'Get-BAKTieringConfiguration', 
        'Get-BAKTieringConfigurationList', 
        'Move-BAKRecoveryPoint', 
        'New-BAKBackupAccessPoint', 
        'New-BAKBackupPlan', 
        'New-BAKBackupSelection', 
        'New-BAKBackupVault', 
        'New-BAKFramework', 
        'New-BAKLegalHold', 
        'New-BAKLocalBackupVault', 
        'New-BAKLogicallyAirGappedBackupVault', 
        'New-BAKReportPlan', 
        'New-BAKRestoreAccessBackupVault', 
        'New-BAKRestoreTestingPlan', 
        'New-BAKRestoreTestingSelection', 
        'New-BAKTieringConfiguration', 
        'Remove-BAKBackupAccessPoint', 
        'Remove-BAKBackupPlan', 
        'Remove-BAKBackupSelection', 
        'Remove-BAKBackupVault', 
        'Remove-BAKBackupVaultAccessPolicy', 
        'Remove-BAKBackupVaultLockConfiguration', 
        'Remove-BAKBackupVaultMpaApprovalTeam', 
        'Remove-BAKBackupVaultNotification', 
        'Remove-BAKFramework', 
        'Remove-BAKRecoveryPoint', 
        'Remove-BAKReportPlan', 
        'Remove-BAKResourceTag', 
        'Remove-BAKRestoreTestingPlan', 
        'Remove-BAKRestoreTestingSelection', 
        'Remove-BAKTieringConfiguration', 
        'Revoke-BAKRestoreAccessBackupVault', 
        'Start-BAKBackupJob', 
        'Start-BAKCopyJob', 
        'Start-BAKReportJob', 
        'Start-BAKRestoreJob', 
        'Start-BAKScanJob', 
        'Stop-BAKBackupJob', 
        'Stop-BAKLegalHold', 
        'Unlock-BAKRecoveryPoint', 
        'Update-BAKBackupPlan', 
        'Update-BAKFramework', 
        'Update-BAKGlobalSetting', 
        'Update-BAKRecoveryPointIndexSetting', 
        'Update-BAKRecoveryPointLifecycle', 
        'Update-BAKRegionSetting', 
        'Update-BAKReportPlan', 
        'Update-BAKRestoreTestingPlan', 
        'Update-BAKRestoreTestingSelection', 
        'Update-BAKTieringConfiguration', 
        'Write-BAKBackupVaultAccessPolicy', 
        'Write-BAKBackupVaultLockConfiguration', 
        'Write-BAKBackupVaultNotification', 
        'Write-BAKRestoreValidationResult')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @(
        'Remove-BAKBackupVaultNotifications')

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.Backup.dll-Help.xml'
    )

    # Private data to pass to the module specified in ModuleToProcess
    PrivateData = @{

        PSData = @{
            Tags = @('AWS', 'cloud', 'Windows', 'PSEdition_Desktop', 'PSEdition_Core', 'Linux', 'MacOS', 'Mac')
            LicenseUri = 'https://aws.amazon.com/apache-2-0/'
            ProjectUri = 'https://github.com/aws/aws-tools-for-powershell'
            IconUri = 'https://sdk-for-net.amazonwebservices.com/images/AWSLogo128x128.png'
            ReleaseNotes = 'https://github.com/aws/aws-tools-for-powershell/blob/main/CHANGELOG.md'
        }
    }
}
