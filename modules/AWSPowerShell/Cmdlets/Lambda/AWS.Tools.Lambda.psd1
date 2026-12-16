#
# Module manifest for module 'AWS.Tools.Lambda'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.Lambda.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = '240bbccc-f270-44af-8e80-bb4ebe8614ab'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The Lambda module of AWS Tools for PowerShell lets developers and administrators manage AWS Lambda from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.Lambda.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.Lambda.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.Lambda.Completers.psm1',
        'AWS.Tools.Lambda.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-LMLayerVersionPermission', 
        'Add-LMPermission', 
        'Add-LMResourceTag', 
        'Checkpoint-LMDurableExecution', 
        'Get-LMAccountSetting', 
        'Get-LMAlias', 
        'Get-LMAliasList', 
        'Get-LMCapacityProvider', 
        'Get-LMCapacityProviderList', 
        'Get-LMCodeSigningConfig', 
        'Get-LMCodeSigningConfigList', 
        'Get-LMDurableExecution', 
        'Get-LMDurableExecutionHistory', 
        'Get-LMDurableExecutionJob', 
        'Get-LMDurableExecutionJobList', 
        'Get-LMDurableExecutionsByFunctionList', 
        'Get-LMDurableExecutionState', 
        'Get-LMEventSourceMapping', 
        'Get-LMEventSourceMappingList', 
        'Get-LMFunction', 
        'Get-LMFunctionCodeSigningConfig', 
        'Get-LMFunctionConcurrency', 
        'Get-LMFunctionConfiguration', 
        'Get-LMFunctionEventInvokeConfig', 
        'Get-LMFunctionEventInvokeConfigList', 
        'Get-LMFunctionList', 
        'Get-LMFunctionRecursionConfig', 
        'Get-LMFunctionsByCodeSigningConfigList', 
        'Get-LMFunctionScalingConfig', 
        'Get-LMFunctionUrlConfig', 
        'Get-LMFunctionUrlConfigList', 
        'Get-LMFunctionVersionsByCapacityProviderList', 
        'Get-LMLayer', 
        'Get-LMLayerList', 
        'Get-LMLayerVersion', 
        'Get-LMLayerVersionByArn', 
        'Get-LMLayerVersionList', 
        'Get-LMLayerVersionPolicy', 
        'Get-LMPolicy', 
        'Get-LMProvisionedConcurrencyConfig', 
        'Get-LMProvisionedConcurrencyConfigList', 
        'Get-LMResourcePolicy', 
        'Get-LMResourceTag', 
        'Get-LMRuntimeManagementConfig', 
        'Get-LMVersionsByFunction', 
        'Invoke-LMFunction', 
        'Invoke-LMWithResponseStream', 
        'New-LMAlias', 
        'New-LMCapacityProvider', 
        'New-LMCodeSigningConfig', 
        'New-LMEventSourceMapping', 
        'New-LMFunctionUrlConfig', 
        'New-LMLayer', 
        'Publish-LMFunction', 
        'Publish-LMLayerVersion', 
        'Publish-LMVersion', 
        'Remove-LMAlias', 
        'Remove-LMCapacityProvider', 
        'Remove-LMCodeSigningConfig', 
        'Remove-LMDurableExecution', 
        'Remove-LMEventSourceMapping', 
        'Remove-LMFunction', 
        'Remove-LMFunctionCodeSigningConfig', 
        'Remove-LMFunctionConcurrency', 
        'Remove-LMFunctionEventInvokeConfig', 
        'Remove-LMFunctionUrlConfig', 
        'Remove-LMLayer', 
        'Remove-LMLayerVersion', 
        'Remove-LMLayerVersionPermission', 
        'Remove-LMPermission', 
        'Remove-LMProvisionedConcurrencyConfig', 
        'Remove-LMResourcePolicy', 
        'Remove-LMResourceTag', 
        'Resume-LMDurableExecution', 
        'Send-LMDurableExecutionCallbackFailure', 
        'Send-LMDurableExecutionCallbackHeartbeat', 
        'Send-LMDurableExecutionCallbackSuccess', 
        'Stop-LMDurableExecution', 
        'Stop-LMDurableExecutionJob', 
        'Stop-LMDurableExecutionsByFunction', 
        'Suspend-LMDurableExecution', 
        'Update-LMAlias', 
        'Update-LMCapacityProvider', 
        'Update-LMCodeSigningConfig', 
        'Update-LMEventSourceMapping', 
        'Update-LMFunctionCode', 
        'Update-LMFunctionConfiguration', 
        'Update-LMFunctionEventInvokeConfig', 
        'Update-LMFunctionUrlConfig', 
        'Update-LMLayer', 
        'Write-LMFunctionCodeSigningConfig', 
        'Write-LMFunctionConcurrency', 
        'Write-LMFunctionEventInvokeConfig', 
        'Write-LMFunctionRecursionConfig', 
        'Write-LMFunctionScalingConfig', 
        'Write-LMProvisionedConcurrencyConfig', 
        'Write-LMResourcePolicy', 
        'Write-LMRuntimeManagementConfig')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @(
        'Get-LMEventSourceMappings', 
        'Get-LMFunctions')

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.Lambda.dll-Help.xml'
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
