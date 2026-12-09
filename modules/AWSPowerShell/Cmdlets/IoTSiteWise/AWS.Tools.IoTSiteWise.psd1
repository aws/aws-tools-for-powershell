#
# Module manifest for module 'AWS.Tools.IoTSiteWise'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.IoTSiteWise.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = 'e9f30fbd-8738-443a-912e-30782bb9343a'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The IoTSiteWise module of AWS Tools for PowerShell lets developers and administrators manage AWS IoT SiteWise from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.IoTSiteWise.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.IoTSiteWise.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.IoTSiteWise.Completers.psm1',
        'AWS.Tools.IoTSiteWise.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Add-IOTSWDataSegmentsToDatasetBatch', 
        'Add-IOTSWResourceTag', 
        'Add-IOTSWTimeSeriesToAssetProperty', 
        'Connect-IOTSWAsset', 
        'Connect-IOTSWAssociateProjectAsset', 
        'Disconnect-IOTSWAsset', 
        'Disconnect-IOTSWDisassociateProjectAsset', 
        'Get-IOTSWAccessPolicy', 
        'Get-IOTSWAccessPolicyList', 
        'Get-IOTSWAction', 
        'Get-IOTSWActionList', 
        'Get-IOTSWApplication', 
        'Get-IOTSWApplicationList', 
        'Get-IOTSWAsset', 
        'Get-IOTSWAssetCompositeModel', 
        'Get-IOTSWAssetList', 
        'Get-IOTSWAssetModel', 
        'Get-IOTSWAssetModelCompositeModel', 
        'Get-IOTSWAssetModelCompositeModelList', 
        'Get-IOTSWAssetModelInterfaceRelationship', 
        'Get-IOTSWAssetModelList', 
        'Get-IOTSWAssetModelPropertyList', 
        'Get-IOTSWAssetProperty', 
        'Get-IOTSWAssetPropertyAggregate', 
        'Get-IOTSWAssetPropertyList', 
        'Get-IOTSWAssetPropertyValue', 
        'Get-IOTSWAssetPropertyValueHistory', 
        'Get-IOTSWAssetRelationshipList', 
        'Get-IOTSWAssociatedAssetList', 
        'Get-IOTSWBatchAssetPropertyAggregate', 
        'Get-IOTSWBatchAssetPropertyValue', 
        'Get-IOTSWBatchAssetPropertyValueHistory', 
        'Get-IOTSWBulkImportJob', 
        'Get-IOTSWBulkImportJobList', 
        'Get-IOTSWCaptureData', 
        'Get-IOTSWCompositionRelationshipList', 
        'Get-IOTSWComputationModel', 
        'Get-IOTSWComputationModelDataBindingUsageList', 
        'Get-IOTSWComputationModelExecutionSummary', 
        'Get-IOTSWComputationModelList', 
        'Get-IOTSWComputationModelResolveToResourceList', 
        'Get-IOTSWDashboard', 
        'Get-IOTSWDashboardList', 
        'Get-IOTSWDataset', 
        'Get-IOTSWDatasetDataSegmentList', 
        'Get-IOTSWDatasetDataSegmentRelationshipList', 
        'Get-IOTSWDatasetExportJob', 
        'Get-IOTSWDatasetExportJobList', 
        'Get-IOTSWDatasetList', 
        'Get-IOTSWDefaultEncryptionConfiguration', 
        'Get-IOTSWEnrichmentJob', 
        'Get-IOTSWEnrichmentJobList', 
        'Get-IOTSWExecution', 
        'Get-IOTSWExecutionList', 
        'Get-IOTSWGateway', 
        'Get-IOTSWGatewayCapabilityConfiguration', 
        'Get-IOTSWGatewayList', 
        'Get-IOTSWInterfaceRelationshipList', 
        'Get-IOTSWInterpolatedAssetPropertyValue', 
        'Get-IOTSWLoggingOption', 
        'Get-IOTSWPipeline', 
        'Get-IOTSWPipelineExecution', 
        'Get-IOTSWPipelineExecutionList', 
        'Get-IOTSWPipelineList', 
        'Get-IOTSWPortal', 
        'Get-IOTSWPortalList', 
        'Get-IOTSWProject', 
        'Get-IOTSWProjectAssetList', 
        'Get-IOTSWProjectList', 
        'Get-IOTSWQueryExecution', 
        'Get-IOTSWQueryExecutionList', 
        'Get-IOTSWQueryExecutionResult', 
        'Get-IOTSWResourceTag', 
        'Get-IOTSWSearch', 
        'Get-IOTSWSearchList', 
        'Get-IOTSWSearchResult', 
        'Get-IOTSWStorageConfiguration', 
        'Get-IOTSWTask', 
        'Get-IOTSWTaskList', 
        'Get-IOTSWTimeSeries', 
        'Get-IOTSWTimeSeriesList', 
        'Get-IOTSWWorkspace', 
        'Get-IOTSWWorkspaceList', 
        'Import-IOTSWPutAssetPropertyValue', 
        'Invoke-IOTSWAssistant', 
        'New-IOTSWAccessPolicy', 
        'New-IOTSWApplication', 
        'New-IOTSWAsset', 
        'New-IOTSWAssetModel', 
        'New-IOTSWAssetModelCompositeModel', 
        'New-IOTSWBulkImportJob', 
        'New-IOTSWComputationModel', 
        'New-IOTSWDashboard', 
        'New-IOTSWDataset', 
        'New-IOTSWDatasetExportJob', 
        'New-IOTSWEnrichmentJob', 
        'New-IOTSWGateway', 
        'New-IOTSWPipeline', 
        'New-IOTSWPortal', 
        'New-IOTSWProject', 
        'New-IOTSWTask', 
        'New-IOTSWWorkspace', 
        'Remove-IOTSWAccessPolicy', 
        'Remove-IOTSWApplication', 
        'Remove-IOTSWAsset', 
        'Remove-IOTSWAssetModel', 
        'Remove-IOTSWAssetModelCompositeModel', 
        'Remove-IOTSWAssetModelInterfaceRelationship', 
        'Remove-IOTSWComputationModel', 
        'Remove-IOTSWDashboard', 
        'Remove-IOTSWDataSegmentsFromDatasetBatch', 
        'Remove-IOTSWDataset', 
        'Remove-IOTSWDatasetDataSegmentBatch', 
        'Remove-IOTSWGateway', 
        'Remove-IOTSWPipeline', 
        'Remove-IOTSWPipelineExecutionArtifact', 
        'Remove-IOTSWPortal', 
        'Remove-IOTSWProject', 
        'Remove-IOTSWResourceTag', 
        'Remove-IOTSWTask', 
        'Remove-IOTSWTimeSeries', 
        'Remove-IOTSWTimeSeriesFromAssetProperty', 
        'Remove-IOTSWWorkspace', 
        'Restart-IOTSWPipelineExecution', 
        'Start-IOTSWAction', 
        'Start-IOTSWPipelineExecution', 
        'Start-IOTSWQuery', 
        'Start-IOTSWQueryExecution', 
        'Start-IOTSWSearch', 
        'Stop-IOTSWEnrichmentJob', 
        'Stop-IOTSWPipelineExecution', 
        'Stop-IOTSWQueryExecution', 
        'Update-IOTSWAccessPolicy', 
        'Update-IOTSWAsset', 
        'Update-IOTSWAssetModel', 
        'Update-IOTSWAssetModelCompositeModel', 
        'Update-IOTSWAssetProperty', 
        'Update-IOTSWComputationModel', 
        'Update-IOTSWDashboard', 
        'Update-IOTSWDataset', 
        'Update-IOTSWGateway', 
        'Update-IOTSWGatewayCapabilityConfiguration', 
        'Update-IOTSWPipeline', 
        'Update-IOTSWPortal', 
        'Update-IOTSWProject', 
        'Update-IOTSWTask', 
        'Update-IOTSWWorkspace', 
        'Write-IOTSWAssetModelInterfaceRelationship', 
        'Write-IOTSWDefaultEncryptionConfiguration', 
        'Write-IOTSWLoggingOption', 
        'Write-IOTSWStorageConfiguration')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.IoTSiteWise.dll-Help.xml'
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
