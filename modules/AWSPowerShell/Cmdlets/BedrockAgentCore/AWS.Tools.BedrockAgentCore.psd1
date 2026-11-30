#
# Module manifest for module 'AWS.Tools.BedrockAgentCore'
#

@{
    # Script module or binary module file associated with this manifest
    RootModule = 'AWS.Tools.BedrockAgentCore.dll'

    # Supported PSEditions
    CompatiblePSEditions = @('Core', 'Desktop')

    # Version number of this module.
    ModuleVersion = '0.0.0.0'

    # ID used to uniquely identify this module
    GUID = '071d6e44-6022-4867-92ca-271f6abca217'

    # Author of this module
    Author = 'Amazon.com, Inc'

    # Company or vendor of this module
    CompanyName = 'Amazon.com, Inc'

    # Copyright statement for this module
    Copyright = 'Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.'

    # Description of the functionality provided by this module
    Description = 'The BedrockAgentCore module of AWS Tools for PowerShell lets developers and administrators manage Amazon Bedrock AgentCore from the PowerShell scripting environment. In order to manage each AWS service, install the corresponding module (e.g. AWS.Tools.EC2, AWS.Tools.S3...).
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
        'AWSSDK.BedrockAgentCore.dll'
    )

    # Script files (.ps1) that are run in the caller's environment prior to importing this module
    ScriptsToProcess = @(

    )

    # Type files (.ps1xml) to be loaded when importing this module
    TypesToProcess = @(

    )

    # Format files (.ps1xml) to be loaded when importing this module
    FormatsToProcess = @(
        'AWS.Tools.BedrockAgentCore.Format.ps1xml'
    )

    # Modules to import as nested modules of the module specified in ModuleToProcess
    NestedModules = @(
        'AWS.Tools.BedrockAgentCore.Completers.psm1',
        'AWS.Tools.BedrockAgentCore.Aliases.psm1'
    )

    # Functions to export from this module
    FunctionsToExport = ''

    # Cmdlets to export from this module
    CmdletsToExport = @(
        'Approve-BACPaymentIntent', 
        'Complete-BACResourceTokenAuth', 
        'Get-BACABTest', 
        'Get-BACABTestList', 
        'Get-BACActorList', 
        'Get-BACAgentCard', 
        'Get-BACAgentInsight', 
        'Get-BACAgentInsightList', 
        'Get-BACBatchEvaluation', 
        'Get-BACBatchEvaluationList', 
        'Get-BACBrowserSession', 
        'Get-BACBrowserSessionList', 
        'Get-BACCodeInterpreterSession', 
        'Get-BACCodeInterpreterSessionList', 
        'Get-BACDatasetGeneration', 
        'Get-BACDatasetGenerationList', 
        'Get-BACEvent', 
        'Get-BACEventList', 
        'Get-BACMemoryExtractionJobList', 
        'Get-BACMemoryRecord', 
        'Get-BACMemoryRecordList', 
        'Get-BACPaymentInstrument', 
        'Get-BACPaymentInstrumentBalance', 
        'Get-BACPaymentInstrumentList', 
        'Get-BACPaymentIntent', 
        'Get-BACPaymentSession', 
        'Get-BACPaymentSessionList', 
        'Get-BACRecommendation', 
        'Get-BACRecommendationList', 
        'Get-BACResourceApiKey', 
        'Get-BACResourceOauth2Token', 
        'Get-BACResourcePaymentToken', 
        'Get-BACSessionList', 
        'Get-BACWorkloadAccessToken', 
        'Get-BACWorkloadAccessTokenForJWT', 
        'Get-BACWorkloadAccessTokenForUserId', 
        'Invoke-BACAgentRuntime', 
        'Invoke-BACAgentRuntimeCommand', 
        'Invoke-BACBrowser', 
        'Invoke-BACCapturePaymentIntent', 
        'Invoke-BACCodeInterpreter', 
        'Invoke-BACEvaluate', 
        'Invoke-BACHarness', 
        'Invoke-BACMemoryRecord', 
        'Invoke-BACPayment', 
        'Invoke-BACWebSearch', 
        'New-BACABTest', 
        'New-BACBatchMemoryRecord', 
        'New-BACBuyerApprovalUrl', 
        'New-BACEvent', 
        'New-BACPaymentInstrument', 
        'New-BACPaymentIntent', 
        'New-BACPaymentSession', 
        'Remove-BACABTest', 
        'Remove-BACBatchEvaluation', 
        'Remove-BACBatchMemoryRecord', 
        'Remove-BACCapacityProviderSession', 
        'Remove-BACDatasetGeneration', 
        'Remove-BACEvent', 
        'Remove-BACMemoryRecord', 
        'Remove-BACPaymentInstrument', 
        'Remove-BACPaymentSession', 
        'Remove-BACRecommendation', 
        'Save-BACBrowserSessionProfile', 
        'Search-BACRegistryRecord', 
        'Start-BACBatchEvaluation', 
        'Start-BACBrowserSession', 
        'Start-BACCodeInterpreterSession', 
        'Start-BACDatasetGeneration', 
        'Start-BACIngestion', 
        'Start-BACMemoryExtractionJob', 
        'Start-BACPaymentIntent', 
        'Start-BACRecommendation', 
        'Stop-BACBatchEvaluation', 
        'Stop-BACBrowserSession', 
        'Stop-BACCodeInterpreterSession', 
        'Stop-BACPaymentIntent', 
        'Stop-BACRuntimeSession', 
        'Update-BACABTest', 
        'Update-BACAgentInsight', 
        'Update-BACBatchMemoryRecord', 
        'Update-BACBrowserStream')

    # Variables to export from this module
    VariablesToExport = '*'

    # Aliases to export from this module
    AliasesToExport = @()

    # List of all modules packaged with this module
    ModuleList = @()

    # List of all files packaged with this module
    FileList = @(
        'AWS.Tools.BedrockAgentCore.dll-Help.xml'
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
