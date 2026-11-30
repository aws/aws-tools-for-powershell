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

# Argument completions for service Amazon Bedrock AgentCore


$BAC_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.BedrockAgentCore.ABTestExecutionStatus
        "Update-BACABTest/ExecutionStatus"
        {
            $v = "NOT_STARTED","PAUSED","RUNNING","STOPPED"
            break
        }

        # Amazon.BedrockAgentCore.AgentInsightArchiveStatus
        {
            ($_ -eq "Get-BACAgentInsightList/ArchiveStatus") -Or
            ($_ -eq "Update-BACAgentInsight/ArchiveStatus")
        }
        {
            $v = "ACTIVE","ARCHIVED"
            break
        }

        # Amazon.BedrockAgentCore.AmountMode
        "New-BACPaymentIntent/CheckoutDetails_AmountMode"
        {
            $v = "EXACT","UPTO"
            break
        }

        # Amazon.BedrockAgentCore.AutomationStreamStatus
        "Update-BACBrowserStream/AutomationStreamUpdate_StreamStatus"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.BedrockAgentCore.BlockchainChainId
        "Get-BACPaymentInstrumentBalance/Chain"
        {
            $v = "BASE","BASE_SEPOLIA","ETHEREUM","SOLANA","SOLANA_DEVNET"
            break
        }

        # Amazon.BedrockAgentCore.BrowserSessionStatus
        "Get-BACBrowserSessionList/Status"
        {
            $v = "READY","TERMINATED"
            break
        }

        # Amazon.BedrockAgentCore.CaptureStrategy
        "New-BACPaymentIntent/CaptureStrategy"
        {
            $v = "FUTURE","INSTANT","SETUP"
            break
        }

        # Amazon.BedrockAgentCore.CodeInterpreterSessionStatus
        "Get-BACCodeInterpreterSessionList/Status"
        {
            $v = "READY","TERMINATED"
            break
        }

        # Amazon.BedrockAgentCore.CryptoWalletNetwork
        "New-BACPaymentInstrument/PaymentInstrumentDetails_EmbeddedCryptoWallet_Network"
        {
            $v = "ETHEREUM","SOLANA"
            break
        }

        # Amazon.BedrockAgentCore.Currency
        "New-BACPaymentSession/Limits_MaxSpendAmount_Currency"
        {
            $v = "USD"
            break
        }

        # Amazon.BedrockAgentCore.EventFilterCondition
        "Get-BACSessionList/Filter_EventFilter"
        {
            $v = "HAS_EVENTS"
            break
        }

        # Amazon.BedrockAgentCore.ExtractionJobStatus
        "Get-BACMemoryExtractionJobList/Filter_Status"
        {
            $v = "FAILED"
            break
        }

        # Amazon.BedrockAgentCore.ExtractionMode
        "New-BACEvent/ExtractionMode"
        {
            $v = "SKIP"
            break
        }

        # Amazon.BedrockAgentCore.HarnessBedrockApiFormat
        "Invoke-BACHarness/Model_BedrockModelConfig_ApiFormat"
        {
            $v = "chat_completions","converse_stream","responses"
            break
        }

        # Amazon.BedrockAgentCore.HarnessOpenAiApiFormat
        "Invoke-BACHarness/Model_OpenAiModelConfig_ApiFormat"
        {
            $v = "chat_completions","responses"
            break
        }

        # Amazon.BedrockAgentCore.InstrumentBalanceToken
        "Get-BACPaymentInstrumentBalance/Token"
        {
            $v = "USDC"
            break
        }

        # Amazon.BedrockAgentCore.JwkEllipticCurve
        "Invoke-BACPayment/PaymentInput_AwsBillingX402_Options_DpopJwk_Crv"
        {
            $v = "P-256","P-384","P-521"
            break
        }

        # Amazon.BedrockAgentCore.JwkKeyType
        "Invoke-BACPayment/PaymentInput_AwsBillingX402_Options_DpopJwk_Kty"
        {
            $v = "EC"
            break
        }

        # Amazon.BedrockAgentCore.LanguageRuntime
        "Invoke-BACCodeInterpreter/Arguments_Runtime"
        {
            $v = "deno","nodejs","python"
            break
        }

        # Amazon.BedrockAgentCore.MouseButton
        {
            ($_ -eq "Invoke-BACBrowser/Action_MouseClick_Button") -Or
            ($_ -eq "Invoke-BACBrowser/Action_MouseDrag_Button")
        }
        {
            $v = "LEFT","MIDDLE","RIGHT"
            break
        }

        # Amazon.BedrockAgentCore.Oauth2FlowType
        "Get-BACResourceOauth2Token/Oauth2Flow"
        {
            $v = "M2M","ON_BEHALF_OF_TOKEN_EXCHANGE","USER_FEDERATION"
            break
        }

        # Amazon.BedrockAgentCore.PaymentHttpMethodType
        "Get-BACResourcePaymentToken/PaymentTokenRequest_CoinbaseCdpTokenRequest_RequestMethod"
        {
            $v = "DELETE","GET","PATCH","POST","PUT"
            break
        }

        # Amazon.BedrockAgentCore.PaymentInstrumentType
        "New-BACPaymentInstrument/PaymentInstrumentType"
        {
            $v = "EMBEDDED_CRYPTO_WALLET"
            break
        }

        # Amazon.BedrockAgentCore.PaymentIntentCurrency
        {
            ($_ -eq "Invoke-BACCapturePaymentIntent/CaptureAmount_Currency") -Or
            ($_ -eq "New-BACPaymentIntent/CheckoutDetails_AmountBreakdown_Discount_Currency") -Or
            ($_ -eq "New-BACPaymentIntent/CheckoutDetails_AmountBreakdown_Shipping_Currency") -Or
            ($_ -eq "New-BACPaymentIntent/CheckoutDetails_AmountBreakdown_Tax_Currency") -Or
            ($_ -eq "New-BACPaymentIntent/CheckoutDetails_TotalAmount_Currency")
        }
        {
            $v = "EUR","USD"
            break
        }

        # Amazon.BedrockAgentCore.PaymentType
        "Invoke-BACPayment/PaymentType"
        {
            $v = "AWS_BILLING_X402","CRYPTO_X402","MPP"
            break
        }

        # Amazon.BedrockAgentCore.ProgrammingLanguage
        "Invoke-BACCodeInterpreter/Arguments_Language"
        {
            $v = "javascript","python","typescript"
            break
        }

        # Amazon.BedrockAgentCore.RecommendationStatus
        "Get-BACRecommendationList/StatusFilter"
        {
            $v = "COMPLETED","DELETING","FAILED","IN_PROGRESS","PENDING"
            break
        }

        # Amazon.BedrockAgentCore.RecommendationType
        "Start-BACRecommendation/Type"
        {
            $v = "SYSTEM_PROMPT_RECOMMENDATION","TOOL_DESCRIPTION_RECOMMENDATION"
            break
        }

        # Amazon.BedrockAgentCore.RecordExpiryAction
        {
            ($_ -eq "New-BACBatchMemoryRecord/RecordExpirySpecification_Action") -Or
            ($_ -eq "Update-BACBatchMemoryRecord/RecordExpirySpecification_Action")
        }
        {
            $v = "REMOVE"
            break
        }

        # Amazon.BedrockAgentCore.ResultDestination
        "Start-BACBatchEvaluation/OutputConfig_CloudWatchConfig_ResultDestination"
        {
            $v = "DEDICATED_LOG_GROUP","SOURCE_LOG_GROUP"
            break
        }

        # Amazon.BedrockAgentCore.ScenarioType
        "Start-BACDatasetGeneration/ScenarioType"
        {
            $v = "DYNAMIC","FIXED"
            break
        }

        # Amazon.BedrockAgentCore.ScreenshotFormat
        "Invoke-BACBrowser/Action_Screenshot_Format"
        {
            $v = "PNG"
            break
        }

        # Amazon.BedrockAgentCore.ToolName
        "Invoke-BACCodeInterpreter/Name"
        {
            $v = "executeCode","executeCommand","getTask","listFiles","readFiles","removeFiles","startCommandExecution","stopTask","writeFiles"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$BAC_map = @{
    "Action_MouseClick_Button"=@("Invoke-BACBrowser")
    "Action_MouseDrag_Button"=@("Invoke-BACBrowser")
    "Action_Screenshot_Format"=@("Invoke-BACBrowser")
    "ArchiveStatus"=@("Get-BACAgentInsightList","Update-BACAgentInsight")
    "Arguments_Language"=@("Invoke-BACCodeInterpreter")
    "Arguments_Runtime"=@("Invoke-BACCodeInterpreter")
    "AutomationStreamUpdate_StreamStatus"=@("Update-BACBrowserStream")
    "CaptureAmount_Currency"=@("Invoke-BACCapturePaymentIntent")
    "CaptureStrategy"=@("New-BACPaymentIntent")
    "Chain"=@("Get-BACPaymentInstrumentBalance")
    "CheckoutDetails_AmountBreakdown_Discount_Currency"=@("New-BACPaymentIntent")
    "CheckoutDetails_AmountBreakdown_Shipping_Currency"=@("New-BACPaymentIntent")
    "CheckoutDetails_AmountBreakdown_Tax_Currency"=@("New-BACPaymentIntent")
    "CheckoutDetails_AmountMode"=@("New-BACPaymentIntent")
    "CheckoutDetails_TotalAmount_Currency"=@("New-BACPaymentIntent")
    "ExecutionStatus"=@("Update-BACABTest")
    "ExtractionMode"=@("New-BACEvent")
    "Filter_EventFilter"=@("Get-BACSessionList")
    "Filter_Status"=@("Get-BACMemoryExtractionJobList")
    "Limits_MaxSpendAmount_Currency"=@("New-BACPaymentSession")
    "Model_BedrockModelConfig_ApiFormat"=@("Invoke-BACHarness")
    "Model_OpenAiModelConfig_ApiFormat"=@("Invoke-BACHarness")
    "Name"=@("Invoke-BACCodeInterpreter")
    "Oauth2Flow"=@("Get-BACResourceOauth2Token")
    "OutputConfig_CloudWatchConfig_ResultDestination"=@("Start-BACBatchEvaluation")
    "PaymentInput_AwsBillingX402_Options_DpopJwk_Crv"=@("Invoke-BACPayment")
    "PaymentInput_AwsBillingX402_Options_DpopJwk_Kty"=@("Invoke-BACPayment")
    "PaymentInstrumentDetails_EmbeddedCryptoWallet_Network"=@("New-BACPaymentInstrument")
    "PaymentInstrumentType"=@("New-BACPaymentInstrument")
    "PaymentTokenRequest_CoinbaseCdpTokenRequest_RequestMethod"=@("Get-BACResourcePaymentToken")
    "PaymentType"=@("Invoke-BACPayment")
    "RecordExpirySpecification_Action"=@("New-BACBatchMemoryRecord","Update-BACBatchMemoryRecord")
    "ScenarioType"=@("Start-BACDatasetGeneration")
    "Status"=@("Get-BACBrowserSessionList","Get-BACCodeInterpreterSessionList")
    "StatusFilter"=@("Get-BACRecommendationList")
    "Token"=@("Get-BACPaymentInstrumentBalance")
    "Type"=@("Start-BACRecommendation")
}

_awsArgumentCompleterRegistration $BAC_Completers $BAC_map

$BAC_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.BAC.$($commandName.Replace('-', ''))Cmdlet]"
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

$BAC_SelectMap = @{
    "Select"=@("Approve-BACPaymentIntent",
               "New-BACBatchMemoryRecord",
               "Remove-BACBatchMemoryRecord",
               "Update-BACBatchMemoryRecord",
               "Stop-BACPaymentIntent",
               "Invoke-BACCapturePaymentIntent",
               "Complete-BACResourceTokenAuth",
               "New-BACABTest",
               "New-BACBuyerApprovalUrl",
               "New-BACEvent",
               "New-BACPaymentInstrument",
               "New-BACPaymentIntent",
               "New-BACPaymentSession",
               "Remove-BACABTest",
               "Remove-BACBatchEvaluation",
               "Remove-BACCapacityProviderSession",
               "Remove-BACDatasetGeneration",
               "Remove-BACEvent",
               "Remove-BACMemoryRecord",
               "Remove-BACPaymentInstrument",
               "Remove-BACPaymentSession",
               "Remove-BACRecommendation",
               "Invoke-BACEvaluate",
               "Get-BACABTest",
               "Get-BACAgentCard",
               "Get-BACAgentInsight",
               "Get-BACBatchEvaluation",
               "Get-BACBrowserSession",
               "Get-BACCodeInterpreterSession",
               "Get-BACDatasetGeneration",
               "Get-BACEvent",
               "Get-BACMemoryRecord",
               "Get-BACPaymentInstrument",
               "Get-BACPaymentInstrumentBalance",
               "Get-BACPaymentIntent",
               "Get-BACPaymentSession",
               "Get-BACRecommendation",
               "Get-BACResourceApiKey",
               "Get-BACResourceOauth2Token",
               "Get-BACResourcePaymentToken",
               "Get-BACWorkloadAccessToken",
               "Get-BACWorkloadAccessTokenForJWT",
               "Get-BACWorkloadAccessTokenForUserId",
               "Start-BACIngestion",
               "Start-BACPaymentIntent",
               "Invoke-BACAgentRuntime",
               "Invoke-BACAgentRuntimeCommand",
               "Invoke-BACBrowser",
               "Invoke-BACCodeInterpreter",
               "Invoke-BACHarness",
               "Invoke-BACWebSearch",
               "Get-BACABTestList",
               "Get-BACActorList",
               "Get-BACAgentInsightList",
               "Get-BACBatchEvaluationList",
               "Get-BACBrowserSessionList",
               "Get-BACCodeInterpreterSessionList",
               "Get-BACDatasetGenerationList",
               "Get-BACEventList",
               "Get-BACMemoryExtractionJobList",
               "Get-BACMemoryRecordList",
               "Get-BACPaymentInstrumentList",
               "Get-BACPaymentSessionList",
               "Get-BACRecommendationList",
               "Get-BACSessionList",
               "Invoke-BACPayment",
               "Invoke-BACMemoryRecord",
               "Save-BACBrowserSessionProfile",
               "Search-BACRegistryRecord",
               "Start-BACBatchEvaluation",
               "Start-BACBrowserSession",
               "Start-BACCodeInterpreterSession",
               "Start-BACDatasetGeneration",
               "Start-BACMemoryExtractionJob",
               "Start-BACRecommendation",
               "Stop-BACBatchEvaluation",
               "Stop-BACBrowserSession",
               "Stop-BACCodeInterpreterSession",
               "Stop-BACRuntimeSession",
               "Update-BACABTest",
               "Update-BACAgentInsight",
               "Update-BACBrowserStream")
}

_awsArgumentCompleterRegistration $BAC_SelectCompleters $BAC_SelectMap

