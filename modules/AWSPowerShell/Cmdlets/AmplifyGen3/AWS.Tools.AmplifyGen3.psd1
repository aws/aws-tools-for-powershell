#
# Module manifest for module 'AWS.Tools.AmplifyGen3'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.AmplifyGen3.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = 'cbc1275b-ef6d-4d5f-a663-83f21de9a63c'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The AmplifyGen3 module of AWS Tools for PowerShell lets developers and administrators manage AWS Amplify Gen 3 from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.AmplifyGen3.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.AmplifyGen3.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.AmplifyGen3.Completers.psm1',
        'AWS.Tools.AmplifyGen3.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-AMPG3ResourceTag', 
        'Approve-AMPG3ForkPullRequestDeployment', 
        'Disable-AMPG3AccessControl', 
        'Enable-AMPG3AccessControl', 
        'Get-AMPG3AccessControl', 
        'Get-AMPG3AccessControlList', 
        'Get-AMPG3Alias', 
        'Get-AMPG3AliasList', 
        'Get-AMPG3ApiKey', 
        'Get-AMPG3ApiKeyList', 
        'Get-AMPG3App', 
        'Get-AMPG3AppList', 
        'Get-AMPG3Branch', 
        'Get-AMPG3BranchList', 
        'Get-AMPG3Deployment', 
        'Get-AMPG3DeploymentsForAppList', 
        'Get-AMPG3DeploymentsForEnvironmentList', 
        'Get-AMPG3DomainAssociation', 
        'Get-AMPG3DomainAssociationsForAccountList', 
        'Get-AMPG3DomainAssociationsForAppList', 
        'Get-AMPG3DomainConnectUrl', 
        'Get-AMPG3Environment', 
        'Get-AMPG3EnvironmentList', 
        'Get-AMPG3EnvironmentsForNetworkConnector', 
        'Get-AMPG3EnvironmentVariableList', 
        'Get-AMPG3File', 
        'Get-AMPG3Folder', 
        'Get-AMPG3GitBranchList', 
        'Get-AMPG3GitConnectionList', 
        'Get-AMPG3IdentityProviderConfig', 
        'Get-AMPG3IntegrationConfiguration', 
        'Get-AMPG3IntegrationConfigurationList', 
        'Get-AMPG3IntegrationConnection', 
        'Get-AMPG3IntegrationConnectionList', 
        'Get-AMPG3IntegrationTypeList', 
        'Get-AMPG3NetworkConnector', 
        'Get-AMPG3NetworkConnectorList', 
        'Get-AMPG3PlanViolationList', 
        'Get-AMPG3RepositoryList', 
        'Get-AMPG3ResourceTag', 
        'Get-AMPG3RestoreWindow', 
        'Get-AMPG3SourceUpload', 
        'Get-AMPG3SourceUploadList', 
        'Invoke-AMPG3IdentityProviderSecretRotation', 
        'New-AMPG3App', 
        'New-AMPG3Deployment', 
        'New-AMPG3DomainAssociation', 
        'New-AMPG3Environment', 
        'New-AMPG3IntegrationConfiguration', 
        'New-AMPG3IntegrationConnection', 
        'New-AMPG3NetworkConnector', 
        'New-AMPG3SourceUpload', 
        'Remove-AMPG3Alias', 
        'Remove-AMPG3App', 
        'Remove-AMPG3BackendFromApp', 
        'Remove-AMPG3Branch', 
        'Remove-AMPG3Deployment', 
        'Remove-AMPG3DomainAssociation', 
        'Remove-AMPG3Environment', 
        'Remove-AMPG3EnvironmentVariable', 
        'Remove-AMPG3GitConnection', 
        'Remove-AMPG3IdentityProviderConfig', 
        'Remove-AMPG3IntegrationConfiguration', 
        'Remove-AMPG3IntegrationConnection', 
        'Remove-AMPG3NetworkConnector', 
        'Remove-AMPG3ResourceTag', 
        'Remove-AMPG3SourceUpload', 
        'Reset-AMPG3Cache', 
        'Restore-AMPG3Branch', 
        'Resume-AMPG3Backend', 
        'Revoke-AMPG3ApiKey', 
        'Start-AMPG3AuthorizationFlow', 
        'Start-AMPG3CacheRevalidation', 
        'Stop-AMPG3GradualRollout', 
        'Update-AMPG3AccessControl', 
        'Update-AMPG3AliasRouting', 
        'Update-AMPG3App', 
        'Update-AMPG3DomainAssociation', 
        'Update-AMPG3Environment', 
        'Update-AMPG3IntegrationConfiguration', 
        'Update-AMPG3NetworkConnector', 
        'Write-AMPG3EnvironmentVariable', 
        'Write-AMPG3IdentityProviderConfig')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.AmplifyGen3.dll-Help.xml'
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
