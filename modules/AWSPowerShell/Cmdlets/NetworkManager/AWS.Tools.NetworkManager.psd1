#
# Module manifest for module 'AWS.Tools.NetworkManager'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.NetworkManager.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = 'd36dcf68-2021-4d6d-adc2-d399833465f6'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The NetworkManager module of AWS Tools for PowerShell lets developers and administrators manage AWS Network Manager from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.NetworkManager.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.NetworkManager.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.NetworkManager.Completers.psm1',
        'AWS.Tools.NetworkManager.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-NMGRConnectPeerAssociation', 
        'Add-NMGRContextStore', 
        'Add-NMGRNetworkScopePrincipal', 
        'Add-NMGRResourceTag', 
        'Confirm-NMGRAttachment', 
        'Deny-NMGRAttachment', 
        'Enable-NMGRCoreNetworkChangeSet', 
        'Get-NMGRAttachmentList', 
        'Get-NMGRAttachmentNatConfigurationList', 
        'Get-NMGRAttachmentRoutingPolicyAssociationList', 
        'Get-NMGRConnectAttachment', 
        'Get-NMGRConnection', 
        'Get-NMGRConnectPeer', 
        'Get-NMGRConnectPeerAssociation', 
        'Get-NMGRConnectPeerList', 
        'Get-NMGRContextChangeList', 
        'Get-NMGRContextList', 
        'Get-NMGRContextStore', 
        'Get-NMGRContextStoreAssociation', 
        'Get-NMGRContextStoreAssociationList', 
        'Get-NMGRContextStoreList', 
        'Get-NMGRContextVersion', 
        'Get-NMGRCoreNetwork', 
        'Get-NMGRCoreNetworkChangeEvent', 
        'Get-NMGRCoreNetworkChangeSet', 
        'Get-NMGRCoreNetworkDryRunRouteList', 
        'Get-NMGRCoreNetworkList', 
        'Get-NMGRCoreNetworkPolicy', 
        'Get-NMGRCoreNetworkPolicyVersionList', 
        'Get-NMGRCoreNetworkPrefixListAssociationList', 
        'Get-NMGRCoreNetworkRoutingInformationList', 
        'Get-NMGRCustomerGatewayAssociation', 
        'Get-NMGRDevice', 
        'Get-NMGRDirectConnectGatewayAttachment', 
        'Get-NMGRGlobalNetwork', 
        'Get-NMGRLink', 
        'Get-NMGRLinkAssociation', 
        'Get-NMGRNetworkResource', 
        'Get-NMGRNetworkResourceCount', 
        'Get-NMGRNetworkResourceRelationship', 
        'Get-NMGRNetworkRoute', 
        'Get-NMGRNetworkScope', 
        'Get-NMGRNetworkScopeList', 
        'Get-NMGRNetworkScopePrincipalList', 
        'Get-NMGRNetworkTelemetry', 
        'Get-NMGROrganizationServiceAccessStatusList', 
        'Get-NMGRPeeringList', 
        'Get-NMGRResourcePolicy', 
        'Get-NMGRResourceTag', 
        'Get-NMGRRouteAnalysis', 
        'Get-NMGRSite', 
        'Get-NMGRSiteToSiteVpnAttachment', 
        'Get-NMGRSseConnect', 
        'Get-NMGRSseConnectAttachment', 
        'Get-NMGRSseConnectList', 
        'Get-NMGRSseConnectRoute', 
        'Get-NMGRSseConnectTransitGatewayAttachment', 
        'Get-NMGRSseConnectTransitGatewayAttachmentList', 
        'Get-NMGRSSERegionList', 
        'Get-NMGRTransitGatewayConnectPeerAssociation', 
        'Get-NMGRTransitGatewayPeering', 
        'Get-NMGRTransitGatewayRegistration', 
        'Get-NMGRTransitGatewayRouteTableAttachment', 
        'Get-NMGRVpcAttachment', 
        'New-NMGRConnectAttachment', 
        'New-NMGRConnection', 
        'New-NMGRConnectPeer', 
        'New-NMGRContextStore', 
        'New-NMGRCoreNetwork', 
        'New-NMGRCoreNetworkPrefixListAssociation', 
        'New-NMGRDevice', 
        'New-NMGRDirectConnectGatewayAttachment', 
        'New-NMGRGlobalNetwork', 
        'New-NMGRLink', 
        'New-NMGRNetworkScope', 
        'New-NMGRSite', 
        'New-NMGRSiteToSiteVpnAttachment', 
        'New-NMGRSseConnect', 
        'New-NMGRSseConnectAttachment', 
        'New-NMGRSseConnectTransitGatewayAttachment', 
        'New-NMGRTransitGatewayPeering', 
        'New-NMGRTransitGatewayRouteTableAttachment', 
        'New-NMGRVpcAttachment', 
        'Register-NMGRCustomerGateway', 
        'Register-NMGRLink', 
        'Register-NMGRTransitGateway', 
        'Register-NMGRTransitGatewayConnectPeer', 
        'Remove-NMGRAttachment', 
        'Remove-NMGRAttachmentRoutingPolicyLabel', 
        'Remove-NMGRConnection', 
        'Remove-NMGRConnectPeer', 
        'Remove-NMGRConnectPeerAssociation', 
        'Remove-NMGRContextStore', 
        'Remove-NMGRCoreNetwork', 
        'Remove-NMGRCoreNetworkPolicyVersion', 
        'Remove-NMGRCoreNetworkPrefixListAssociation', 
        'Remove-NMGRDevice', 
        'Remove-NMGRGlobalNetwork', 
        'Remove-NMGRLink', 
        'Remove-NMGRNetworkScope', 
        'Remove-NMGRNetworkScopePrincipal', 
        'Remove-NMGRPeering', 
        'Remove-NMGRResourcePolicy', 
        'Remove-NMGRResourceTag', 
        'Remove-NMGRSite', 
        'Remove-NMGRSseConnect', 
        'Remove-NMGRSseConnectTransitGatewayAttachment', 
        'Restore-NMGRCoreNetworkPolicyVersion', 
        'Start-NMGRCoreNetworkPolicyDryRun', 
        'Start-NMGROrganizationServiceAccessUpdate', 
        'Start-NMGRRouteAnalysis', 
        'Unregister-NMGRContextStore', 
        'Unregister-NMGRCustomerGateway', 
        'Unregister-NMGRLink', 
        'Unregister-NMGRTransitGateway', 
        'Unregister-NMGRTransitGatewayConnectPeer', 
        'Update-NMGRAttachmentNatConfiguration', 
        'Update-NMGRConnection', 
        'Update-NMGRContextStore', 
        'Update-NMGRCoreNetwork', 
        'Update-NMGRDevice', 
        'Update-NMGRDirectConnectGatewayAttachment', 
        'Update-NMGRGlobalNetwork', 
        'Update-NMGRLink', 
        'Update-NMGRNetworkResourceMetadata', 
        'Update-NMGRNetworkScope', 
        'Update-NMGRSite', 
        'Update-NMGRSseConnect', 
        'Update-NMGRVpcAttachment', 
        'Write-NMGRAttachmentRoutingPolicyLabel', 
        'Write-NMGRCoreNetworkPolicy', 
        'Write-NMGRResourcePolicy')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.NetworkManager.dll-Help.xml'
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
