#
# Module manifest for module 'AWS.Tools.Assurance'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.Assurance.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = '4368c4cd-f27d-4fe0-a406-a765dba7c5d9'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The Assurance module of AWS Tools for PowerShell lets developers and administrators manage AWS Assurance from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.Assurance.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.Assurance.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.Assurance.Completers.psm1',
        'AWS.Tools.Assurance.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-ASURResourceTag', 
        'Approve-ASURInvitation', 
        'Deny-ASURInvitation', 
        'Disable-ASURFramework', 
        'Enable-ASURFramework', 
        'Get-ASURAnnotation', 
        'Get-ASURAssessment', 
        'Get-ASURAssessmentAnnotationList', 
        'Get-ASURAssessmentJournalRecordList', 
        'Get-ASURAssessmentList', 
        'Get-ASURAssessmentOutcomeList', 
        'Get-ASURAssessmentReportContent', 
        'Get-ASURAssessmentReportExport', 
        'Get-ASURChatMessage', 
        'Get-ASURChatSessionList', 
        'Get-ASURComment', 
        'Get-ASURCommentBatch', 
        'Get-ASURCommentList', 
        'Get-ASURConnectionItemList', 
        'Get-ASURControl', 
        'Get-ASURControlBatch', 
        'Get-ASURControlGroup', 
        'Get-ASURControlGroupList', 
        'Get-ASURControlList', 
        'Get-ASURControlResourceList', 
        'Get-ASURControlStatus', 
        'Get-ASURDiscoveredResourceList', 
        'Get-ASUREnabledFrameworkList', 
        'Get-ASUREnvironment', 
        'Get-ASUREnvironmentConnectionList', 
        'Get-ASUREnvironmentList', 
        'Get-ASUREvidence', 
        'Get-ASUREvidenceAnnotationList', 
        'Get-ASUREvidenceContent', 
        'Get-ASUREvidenceList', 
        'Get-ASURFramework', 
        'Get-ASURFrameworkList', 
        'Get-ASURInboundInvitationList', 
        'Get-ASURInvitation', 
        'Get-ASUROutboundInvitationList', 
        'Get-ASURPermissionSet', 
        'Get-ASURPermissionSetAssignmentList', 
        'Get-ASURPermissionSetList', 
        'Get-ASURProject', 
        'Get-ASURProjectList', 
        'Get-ASURResourceActivitiesQueryResult', 
        'Get-ASURResourceTag', 
        'Get-ASURTask', 
        'Get-ASURTaskBatch', 
        'Get-ASURTaskHistoryList', 
        'Get-ASURTaskList', 
        'Invoke-ASURChat', 
        'New-ASURComment', 
        'New-ASURControl', 
        'New-ASURControlGroup', 
        'New-ASUREnvironment', 
        'New-ASUREnvironmentConnection', 
        'New-ASURFramework', 
        'New-ASURInvitation', 
        'New-ASURPermissionSet', 
        'New-ASURProject', 
        'Publish-ASURFramework', 
        'Register-ASUROrganizationDelegatedAdmin', 
        'Register-ASURPermissionSet', 
        'Remove-ASURComment', 
        'Remove-ASURControl', 
        'Remove-ASURControlGroup', 
        'Remove-ASUREnvironment', 
        'Remove-ASUREnvironmentConnection', 
        'Remove-ASUREvidence', 
        'Remove-ASURFramework', 
        'Remove-ASURInvitation', 
        'Remove-ASURPermissionSet', 
        'Remove-ASURProject', 
        'Remove-ASURResourceTag', 
        'Revoke-ASURPermissionSet', 
        'Start-ASURAssessment', 
        'Start-ASURAssessmentReportExport', 
        'Start-ASURResourceActivitiesQuery', 
        'Unregister-ASUROrganizationDelegatedAdmin', 
        'Update-ASURComment', 
        'Update-ASURControl', 
        'Update-ASURControlGroup', 
        'Update-ASUREnvironment', 
        'Update-ASUREvidence', 
        'Update-ASURFramework', 
        'Update-ASURPermissionSet', 
        'Update-ASURProject', 
        'Update-ASURTask', 
        'Write-ASURControlStatusOverride', 
        'Write-ASUREvidence')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.Assurance.dll-Help.xml'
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
