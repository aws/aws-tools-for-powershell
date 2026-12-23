#
# Module manifest for module 'AWS.Tools.CognitoIdentityProvider'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.CognitoIdentityProvider.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = '33933d0d-16f2-4659-8dae-d93fc7aa6b6a'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The CognitoIdentityProvider module of AWS Tools for PowerShell lets developers and administrators manage Amazon Cognito Identity Provider from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.CognitoIdentityProvider.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.CognitoIdentityProvider.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.CognitoIdentityProvider.Completers.psm1',
        'AWS.Tools.CognitoIdentityProvider.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-CGIPCustomAttribute', 
        'Add-CGIPManagedLoginBranding', 
        'Add-CGIPResourceTag', 
        'Add-CGIPSoftwareToken', 
        'Add-CGIPTerm', 
        'Add-CGIPUserPoolClientSecret', 
        'Add-CGIPUserToGroupAdmin', 
        'Approve-CGIPDevice', 
        'Complete-CGIPWebAuthnRegistration', 
        'Confirm-CGIPForgotPassword', 
        'Confirm-CGIPUserRegistration', 
        'Confirm-CGIPUserRegistrationAdmin', 
        'Connect-CGIPProviderForUserAdmin', 
        'Disable-CGIPProviderForUserAdmin', 
        'Disable-CGIPUserAdmin', 
        'Disconnect-CGIPDeviceGlobal', 
        'Disconnect-CGIPUserGlobalAdmin', 
        'Edit-CGIPDeviceStatus', 
        'Edit-CGIPDeviceStatusAdmin', 
        'Enable-CGIPUserAdmin', 
        'Get-CGIPAdminUserAuthFactor', 
        'Get-CGIPCIMDPolicyDetail', 
        'Get-CGIPCIMDPolicyList', 
        'Get-CGIPClientMetadataURLsList', 
        'Get-CGIPClientToken', 
        'Get-CGIPCSVHeader', 
        'Get-CGIPDerivedToken', 
        'Get-CGIPDevice', 
        'Get-CGIPDeviceAdmin', 
        'Get-CGIPDeviceList', 
        'Get-CGIPDeviceListAdmin', 
        'Get-CGIPGroup', 
        'Get-CGIPGroupList', 
        'Get-CGIPGroupsForUserAdmin', 
        'Get-CGIPIdentityProvider', 
        'Get-CGIPIdentityProviderByIdentifier', 
        'Get-CGIPIdentityProviderList', 
        'Get-CGIPLogDeliveryConfiguration', 
        'Get-CGIPManagedLoginBranding', 
        'Get-CGIPManagedLoginBrandingAssociationList', 
        'Get-CGIPManagedLoginBrandingByClient', 
        'Get-CGIPManagedLoginBrandingList', 
        'Get-CGIPPointInTimeRecoveryDetail', 
        'Get-CGIPPointInTimeRecoveryList', 
        'Get-CGIPProvisionedLimit', 
        'Get-CGIPResourceServer', 
        'Get-CGIPResourceServerList', 
        'Get-CGIPResourceTag', 
        'Get-CGIPRiskConfiguration', 
        'Get-CGIPSigningCertificate', 
        'Get-CGIPTerm', 
        'Get-CGIPTermList', 
        'Get-CGIPTermsAssociationList', 
        'Get-CGIPTermsByClientDetail', 
        'Get-CGIPTokensFromRefreshToken', 
        'Get-CGIPUICustomization', 
        'Get-CGIPUser', 
        'Get-CGIPUserAdmin', 
        'Get-CGIPUserAttributeVerificationCode', 
        'Get-CGIPUserAuthEventListAdmin', 
        'Get-CGIPUserAuthFactor', 
        'Get-CGIPUserImportJob', 
        'Get-CGIPUserImportJobList', 
        'Get-CGIPUserList', 
        'Get-CGIPUserPool', 
        'Get-CGIPUserPoolClient', 
        'Get-CGIPUserPoolClientList', 
        'Get-CGIPUserPoolClientSecretList', 
        'Get-CGIPUserPoolClientSessionConfiguration', 
        'Get-CGIPUserPoolDomain', 
        'Get-CGIPUserPoolList', 
        'Get-CGIPUserPoolMfaConfig', 
        'Get-CGIPUserPoolReplicaList', 
        'Get-CGIPUserPoolSessionConfiguration', 
        'Get-CGIPUserSessionList', 
        'Get-CGIPUserSessionListAdmin', 
        'Get-CGIPUsersInGroup', 
        'Get-CGIPWebAuthnCredentialList', 
        'Initialize-CGIPPointInTimeRecovery', 
        'New-CGIPCIMDPolicy', 
        'New-CGIPGroup', 
        'New-CGIPIdentityProvider', 
        'New-CGIPManagedLoginBranding', 
        'New-CGIPResourceServer', 
        'New-CGIPTerm', 
        'New-CGIPUserAdmin', 
        'New-CGIPUserImportJob', 
        'New-CGIPUserPool', 
        'New-CGIPUserPoolClient', 
        'New-CGIPUserPoolDomain', 
        'New-CGIPUserPoolReplica', 
        'Register-CGIPUserInPool', 
        'Remove-CGIPAdminSoftwareToken', 
        'Remove-CGIPCIMDPolicy', 
        'Remove-CGIPGroup', 
        'Remove-CGIPIdentityProvider', 
        'Remove-CGIPManagedLoginBranding', 
        'Remove-CGIPResourceServer', 
        'Remove-CGIPResourceTag', 
        'Remove-CGIPTerm', 
        'Remove-CGIPUser', 
        'Remove-CGIPUserAdmin', 
        'Remove-CGIPUserAttribute', 
        'Remove-CGIPUserAttributeAdmin', 
        'Remove-CGIPUserFromGroupAdmin', 
        'Remove-CGIPUserPool', 
        'Remove-CGIPUserPoolClient', 
        'Remove-CGIPUserPoolClientSecret', 
        'Remove-CGIPUserPoolDomain', 
        'Remove-CGIPUserPoolReplica', 
        'Remove-CGIPWebAuthnCredential', 
        'Reset-CGIPForgottenPassword', 
        'Reset-CGIPUserPasswordAdmin', 
        'Revoke-CGIPToken', 
        'Revoke-CGIPUserSession', 
        'Revoke-CGIPUserSessionAdmin', 
        'Send-CGIPAuthChallengeResponse', 
        'Send-CGIPAuthChallengeResponseAdmin', 
        'Send-CGIPConfirmationCode', 
        'Set-CGIPLogDeliveryConfiguration', 
        'Set-CGIPRiskConfiguration', 
        'Set-CGIPUICustomization', 
        'Set-CGIPUserMFAPreference', 
        'Set-CGIPUserMFAPreferenceAdmin', 
        'Set-CGIPUserPasswordAdmin', 
        'Set-CGIPUserPoolClientSessionConfiguration', 
        'Set-CGIPUserPoolMfaConfig', 
        'Set-CGIPUserPoolSessionConfiguration', 
        'Set-CGIPUserSetting', 
        'Set-CGIPUserSettingAdmin', 
        'Start-CGIPAuth', 
        'Start-CGIPAuthAdmin', 
        'Start-CGIPPointInTimeRecovery', 
        'Start-CGIPUserImportJob', 
        'Start-CGIPWebAuthnRegistration', 
        'Stop-CGIPDeviceTracking', 
        'Stop-CGIPDeviceTrackingAdmin', 
        'Stop-CGIPPointInTimeRecovery', 
        'Stop-CGIPUserImportJob', 
        'Test-CGIPSoftwareToken', 
        'Test-CGIPUserAttribute', 
        'Unregister-CGIPManagedLoginBranding', 
        'Unregister-CGIPTerm', 
        'Update-CGIPAuthEventFeedback', 
        'Update-CGIPAuthEventFeedbackAdmin', 
        'Update-CGIPCIMDPolicy', 
        'Update-CGIPClientMetadataURLState', 
        'Update-CGIPGroup', 
        'Update-CGIPIdentityProvider', 
        'Update-CGIPManagedLoginBranding', 
        'Update-CGIPPassword', 
        'Update-CGIPProvisionedLimit', 
        'Update-CGIPResourceServer', 
        'Update-CGIPTerm', 
        'Update-CGIPUserAttribute', 
        'Update-CGIPUserAttributeAdmin', 
        'Update-CGIPUserPool', 
        'Update-CGIPUserPoolClient', 
        'Update-CGIPUserPoolDomain', 
        'Update-CGIPUserPoolReplica')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.CognitoIdentityProvider.dll-Help.xml'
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
