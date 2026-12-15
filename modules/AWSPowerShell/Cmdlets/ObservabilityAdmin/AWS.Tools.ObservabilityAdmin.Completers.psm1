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

# Argument completions for service CloudWatch Observability Admin Service


$CWOADMN_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.ObservabilityAdmin.CentralizeWithDataProtection
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/Rule_Source_SourceLogsConfiguration_CentralizeWithDataProtection") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/Rule_Source_SourceLogsConfiguration_CentralizeWithDataProtection")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.ObservabilityAdmin.DeletionProtection
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/Rule_Destination_DestinationLogsConfiguration_LogGroupDeletionProtection") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/Rule_Destination_DestinationLogsConfiguration_LogGroupDeletionProtection")
        }
        {
            $v = "ENABLED"
            break
        }

        # Amazon.ObservabilityAdmin.DestinationType
        {
            ($_ -eq "New-CWOADMNTelemetryRule/DestinationConfiguration_DestinationType") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/DestinationConfiguration_DestinationType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/DestinationConfiguration_DestinationType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/DestinationConfiguration_DestinationType")
        }
        {
            $v = "cloud-watch-logs"
            break
        }

        # Amazon.ObservabilityAdmin.EncryptedLogGroupStrategy
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/SourceLogsConfiguration_EncryptedLogGroupStrategy") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/SourceLogsConfiguration_EncryptedLogGroupStrategy")
        }
        {
            $v = "ALLOW","SKIP"
            break
        }

        # Amazon.ObservabilityAdmin.EncryptionConflictResolutionStrategy
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/LogsEncryptionConfiguration_EncryptionConflictResolutionStrategy") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/LogsEncryptionConfiguration_EncryptionConflictResolutionStrategy")
        }
        {
            $v = "ALLOW","SKIP"
            break
        }

        # Amazon.ObservabilityAdmin.EncryptionScope
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/Rule_Destination_DestinationLogsConfiguration_LogsEncryptionConfiguration_EncryptionScope") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/Rule_Destination_DestinationLogsConfiguration_LogsEncryptionConfiguration_EncryptionScope")
        }
        {
            $v = "ENCRYPTED_SOURCE_ONLY","NEW_DESTINATION_LOG_GROUPS"
            break
        }

        # Amazon.ObservabilityAdmin.EncryptionStrategy
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/LogsEncryptionConfiguration_EncryptionStrategy") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/LogsEncryptionConfiguration_EncryptionStrategy")
        }
        {
            $v = "AWS_OWNED","CUSTOMER_MANAGED"
            break
        }

        # Amazon.ObservabilityAdmin.FilterBehavior
        {
            ($_ -eq "New-CWOADMNTelemetryRule/LoggingFilter_DefaultBehavior") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/LoggingFilter_DefaultBehavior") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/LoggingFilter_DefaultBehavior") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/LoggingFilter_DefaultBehavior")
        }
        {
            $v = "DROP","KEEP"
            break
        }

        # Amazon.ObservabilityAdmin.MskEnhancedMonitoringLevel
        {
            ($_ -eq "New-CWOADMNTelemetryRule/Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring")
        }
        {
            $v = "DEFAULT","PER_BROKER","PER_TOPIC_PER_BROKER","PER_TOPIC_PER_PARTITION"
            break
        }

        # Amazon.ObservabilityAdmin.OutputFormat
        {
            ($_ -eq "New-CWOADMNTelemetryRule/ELBLoadBalancerLoggingParameters_OutputFormat") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/ELBLoadBalancerLoggingParameters_OutputFormat") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/ELBLoadBalancerLoggingParameters_OutputFormat") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/ELBLoadBalancerLoggingParameters_OutputFormat")
        }
        {
            $v = "json","plain"
            break
        }

        # Amazon.ObservabilityAdmin.ResourceType
        {
            ($_ -eq "New-CWOADMNTelemetryRule/Rule_ResourceType") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/Rule_ResourceType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/Rule_ResourceType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/Rule_ResourceType")
        }
        {
            $v = "AWS::Bedrock::KnowledgeBase","AWS::BedrockAgentCore::Browser","AWS::BedrockAgentCore::CodeInterpreter","AWS::BedrockAgentCore::Gateway","AWS::BedrockAgentCore::Memory","AWS::BedrockAgentCore::PaymentManager","AWS::BedrockAgentCore::Runtime","AWS::BedrockAgentCore::WorkloadIdentity","AWS::CloudFront::Distribution","AWS::CloudTrail","AWS::CloudWatch::OTelEnrichment","AWS::CloudWatchOmni","AWS::Config::ConfigurationRecorder","AWS::EC2::Instance","AWS::EC2::VPC","AWS::EKS::Cluster","AWS::ElasticLoadBalancingV2::LoadBalancer","AWS::Lambda::Function","AWS::MSK::Cluster","AWS::NetworkFirewall::Firewall","AWS::Route53Resolver::ResolverEndpoint","AWS::S3::Bucket","AWS::SecurityHub::Hub","AWS::SecurityHub::HubV2","AWS::WAFv2::WebACL","AWS::XRay::TransactionSearchConfig"
            break
        }

        # Amazon.ObservabilityAdmin.SetupFormat
        "Get-CWOADMNConnectorTelemetrySetup/Format"
        {
            $v = "BICEP"
            break
        }

        # Amazon.ObservabilityAdmin.SignalType
        "Test-CWOADMNTelemetryPipeline/SignalType"
        {
            $v = "LOG","METRIC"
            break
        }

        # Amazon.ObservabilityAdmin.SSEAlgorithm
        "New-CWOADMNS3TableIntegration/Encryption_SseAlgorithm"
        {
            $v = "AES256","aws:kms"
            break
        }

        # Amazon.ObservabilityAdmin.TagConflictResolutionStrategy
        {
            ($_ -eq "New-CWOADMNCentralizationRuleForOrganization/Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_TagConflictResolutionStrategy") -Or
            ($_ -eq "Update-CWOADMNCentralizationRuleForOrganization/Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_TagConflictResolutionStrategy")
        }
        {
            $v = "ADD_ONLY","IN_SYNC","UPDATE_SYNC"
            break
        }

        # Amazon.ObservabilityAdmin.TelemetryType
        {
            ($_ -eq "New-CWOADMNTelemetryRule/Rule_TelemetryType") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/Rule_TelemetryType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/Rule_TelemetryType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/Rule_TelemetryType")
        }
        {
            $v = "Insights","Logs","Metrics","Traces"
            break
        }

        # Amazon.ObservabilityAdmin.ThirdPartyTelemetryEnrichmentStatus
        "Get-CWOADMNThirdPartyTelemetryEnrichmentList/Status"
        {
            $v = "Impaired","Initializing","Running","Stopped"
            break
        }

        # Amazon.ObservabilityAdmin.ThirdPartyTelemetrySource
        "Get-CWOADMNThirdPartyTelemetryEnrichmentList/TelemetrySource"
        {
            $v = "Azure"
            break
        }

        # Amazon.ObservabilityAdmin.WAFLogType
        {
            ($_ -eq "New-CWOADMNTelemetryRule/WAFLoggingParameters_LogType") -Or
            ($_ -eq "New-CWOADMNTelemetryRuleForOrganization/WAFLoggingParameters_LogType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRule/WAFLoggingParameters_LogType") -Or
            ($_ -eq "Update-CWOADMNTelemetryRuleForOrganization/WAFLoggingParameters_LogType")
        }
        {
            $v = "WAF_LOGS"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$CWOADMN_map = @{
    "DestinationConfiguration_DestinationType"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
    "ELBLoadBalancerLoggingParameters_OutputFormat"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
    "Encryption_SseAlgorithm"=@("New-CWOADMNS3TableIntegration")
    "Format"=@("Get-CWOADMNConnectorTelemetrySetup")
    "LoggingFilter_DefaultBehavior"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
    "LogsEncryptionConfiguration_EncryptionConflictResolutionStrategy"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "LogsEncryptionConfiguration_EncryptionStrategy"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "Rule_Destination_DestinationLogsConfiguration_LogGroupDeletionProtection"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "Rule_Destination_DestinationLogsConfiguration_LogsEncryptionConfiguration_EncryptionScope"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "Rule_Destination_DestinationLogsConfiguration_TagPropagationConfiguration_TagConflictResolutionStrategy"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "Rule_DestinationConfiguration_MskMonitoringParameters_EnhancedMonitoring"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
    "Rule_ResourceType"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
    "Rule_Source_SourceLogsConfiguration_CentralizeWithDataProtection"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "Rule_TelemetryType"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
    "SignalType"=@("Test-CWOADMNTelemetryPipeline")
    "SourceLogsConfiguration_EncryptedLogGroupStrategy"=@("New-CWOADMNCentralizationRuleForOrganization","Update-CWOADMNCentralizationRuleForOrganization")
    "Status"=@("Get-CWOADMNThirdPartyTelemetryEnrichmentList")
    "TelemetrySource"=@("Get-CWOADMNThirdPartyTelemetryEnrichmentList")
    "WAFLoggingParameters_LogType"=@("New-CWOADMNTelemetryRule","New-CWOADMNTelemetryRuleForOrganization","Update-CWOADMNTelemetryRule","Update-CWOADMNTelemetryRuleForOrganization")
}

_awsArgumentCompleterRegistration $CWOADMN_Completers $CWOADMN_map

$CWOADMN_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.CWOADMN.$($commandName.Replace('-', ''))Cmdlet]"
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

$CWOADMN_SelectMap = @{
    "Select"=@("New-CWOADMNCentralizationRuleForOrganization",
               "New-CWOADMNConnector",
               "New-CWOADMNDatasetIntegration",
               "New-CWOADMNS3TableIntegration",
               "New-CWOADMNTelemetryPipeline",
               "New-CWOADMNTelemetryRule",
               "New-CWOADMNTelemetryRuleForOrganization",
               "Remove-CWOADMNCentralizationRuleForOrganization",
               "Remove-CWOADMNConnector",
               "Remove-CWOADMNDatasetIntegration",
               "Remove-CWOADMNS3TableIntegration",
               "Remove-CWOADMNTelemetryPipeline",
               "Remove-CWOADMNTelemetryRule",
               "Remove-CWOADMNTelemetryRuleForOrganization",
               "Get-CWOADMNCentralizationRuleForOrganization",
               "Get-CWOADMNConnector",
               "Get-CWOADMNConnectorTelemetryManifest",
               "Get-CWOADMNConnectorTelemetrySetup",
               "Get-CWOADMNDatasetIntegration",
               "Get-CWOADMNS3TableIntegration",
               "Get-CWOADMNTelemetryEnrichmentStatus",
               "Get-CWOADMNTelemetryEvaluationStatus",
               "Get-CWOADMNTelemetryEvaluationStatusForOrganization",
               "Get-CWOADMNTelemetryPipeline",
               "Get-CWOADMNTelemetryRule",
               "Get-CWOADMNTelemetryRuleForOrganization",
               "Get-CWOADMNThirdPartyTelemetryEnrichment",
               "Get-CWOADMNCentralizationRulesForOrganizationList",
               "Get-CWOADMNConnectorList",
               "Get-CWOADMNDatasetIntegrationList",
               "Get-CWOADMNResourcesByConnectorList",
               "Get-CWOADMNResourceTelemetryList",
               "Get-CWOADMNResourceTelemetryForOrganizationList",
               "Get-CWOADMNS3TableIntegrationList",
               "Get-CWOADMNResourceTag",
               "Get-CWOADMNTelemetryPipelineList",
               "Get-CWOADMNTelemetryRuleList",
               "Get-CWOADMNTelemetryRulesForOrganizationList",
               "Get-CWOADMNThirdPartyTelemetryEnrichmentList",
               "Write-CWOADMNConnectorTelemetryManifest",
               "Start-CWOADMNTelemetryEnrichment",
               "Start-CWOADMNTelemetryEvaluation",
               "Start-CWOADMNTelemetryEvaluationForOrganization",
               "Start-CWOADMNTelemetryPipelineRefresh",
               "Start-CWOADMNThirdPartyTelemetryEnrichment",
               "Stop-CWOADMNTelemetryEnrichment",
               "Stop-CWOADMNTelemetryEvaluation",
               "Stop-CWOADMNTelemetryEvaluationForOrganization",
               "Stop-CWOADMNThirdPartyTelemetryEnrichment",
               "Add-CWOADMNResourceTag",
               "Test-CWOADMNTelemetryPipeline",
               "Remove-CWOADMNResourceTag",
               "Update-CWOADMNCentralizationRuleForOrganization",
               "Update-CWOADMNDatasetIntegration",
               "Update-CWOADMNTelemetryPipeline",
               "Update-CWOADMNTelemetryRule",
               "Update-CWOADMNTelemetryRuleForOrganization",
               "Test-CWOADMNTelemetryPipelineConfiguration")
}

_awsArgumentCompleterRegistration $CWOADMN_SelectCompleters $CWOADMN_SelectMap

