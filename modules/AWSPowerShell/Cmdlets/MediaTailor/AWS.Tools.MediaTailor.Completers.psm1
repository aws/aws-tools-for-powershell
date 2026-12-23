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

# Argument completions for service AWS MediaTailor


$EMT_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.MediaTailor.AccessType
        {
            ($_ -eq "New-EMTSourceLocation/AccessConfiguration_AccessType") -Or
            ($_ -eq "Update-EMTSourceLocation/AccessConfiguration_AccessType")
        }
        {
            $v = "AUTODETECT_SIGV4","S3_SIGV4","SECRETS_MANAGER_ACCESS_TOKEN"
            break
        }

        # Amazon.MediaTailor.AdSequencingMode
        "Set-EMTPlaybackConfiguration/AdDecisionServerConfiguration_VastResponse_AdSequencingMode"
        {
            $v = "FOLLOW_AD_SEQUENCE","FOLLOW_AD_SEQUENCE_ONLY_LIVE","FOLLOW_AD_SEQUENCE_ONLY_VOD","IGNORE_AD_SEQUENCE"
            break
        }

        # Amazon.MediaTailor.ApsRegion
        "Set-EMTPlaybackConfiguration/YieldOptimizationConfiguration_Region"
        {
            $v = "AMERICAS","ASIA_PACIFIC","EUROPE"
            break
        }

        # Amazon.MediaTailor.ClientSideBeaconingMode
        "Set-EMTPlaybackConfiguration/BeaconingConfiguration_ClientSide_ReportingMode"
        {
            $v = "DISABLED","INSIGHTS"
            break
        }

        # Amazon.MediaTailor.CompressionMethod
        "Set-EMTPlaybackConfiguration/HttpRequest_CompressRequest"
        {
            $v = "GZIP","NONE"
            break
        }

        # Amazon.MediaTailor.FillPolicy
        "Set-EMTPlaybackConfiguration/AvailSuppression_FillPolicy"
        {
            $v = "FULL_AVAIL_ONLY","PARTIAL_AVAIL"
            break
        }

        # Amazon.MediaTailor.FunctionType
        "Write-EMTFunction/FunctionType"
        {
            $v = "AWS_SERVICE_REQUEST","CONCURRENT_EXECUTOR","CUSTOM_OUTPUT","DASH_NODE_PROCESSOR","HLS_TAG_PROCESSOR","HTTP_REQUEST","SEQUENTIAL_EXECUTOR","VAST_REQUEST"
            break
        }

        # Amazon.MediaTailor.InsertionMode
        "Set-EMTPlaybackConfiguration/InsertionMode"
        {
            $v = "PLAYER_SELECT","STITCHED_ONLY"
            break
        }

        # Amazon.MediaTailor.ListPrefetchScheduleType
        "Get-EMTPrefetchScheduleList/ScheduleType"
        {
            $v = "ALL","RECURRING","SINGLE"
            break
        }

        # Amazon.MediaTailor.Method
        "Set-EMTPlaybackConfiguration/HttpRequest_Method"
        {
            $v = "GET","POST"
            break
        }

        # Amazon.MediaTailor.MethodType
        {
            ($_ -eq "Write-EMTFunction/AwsServiceRequestConfiguration_MethodType") -Or
            ($_ -eq "Write-EMTFunction/HttpRequestConfiguration_MethodType") -Or
            ($_ -eq "Write-EMTFunction/VastRequestConfiguration_MethodType")
        }
        {
            $v = "GET","POST"
            break
        }

        # Amazon.MediaTailor.Mode
        "Set-EMTPlaybackConfiguration/AvailSuppression_Mode"
        {
            $v = "AFTER_LIVE_EDGE","BEHIND_LIVE_EDGE","OFF"
            break
        }

        # Amazon.MediaTailor.PlaybackMode
        "New-EMTChannel/PlaybackMode"
        {
            $v = "LINEAR","LOOP"
            break
        }

        # Amazon.MediaTailor.PrefetchScheduleType
        "New-EMTPrefetchSchedule/ScheduleType"
        {
            $v = "RECURRING","SINGLE"
            break
        }

        # Amazon.MediaTailor.PreRollAdSequencingMode
        "Set-EMTPlaybackConfiguration/LivePreRollConfiguration_AdDecisionServerConfiguration_VastResponse_AdSequencingMode"
        {
            $v = "FOLLOW_AD_SEQUENCE","IGNORE_AD_SEQUENCE"
            break
        }

        # Amazon.MediaTailor.RelativePosition
        "New-EMTProgram/Transition_RelativePosition"
        {
            $v = "AFTER_PROGRAM","BEFORE_PROGRAM"
            break
        }

        # Amazon.MediaTailor.RuntimeType
        {
            ($_ -eq "Write-EMTFunction/AwsServiceRequestConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/ConcurrentExecutorConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/CustomOutputConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/DashNodeProcessorConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/HlsTagProcessorConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/HttpRequestConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/SequentialExecutorConfiguration_Runtime") -Or
            ($_ -eq "Write-EMTFunction/VastRequestConfiguration_Runtime")
        }
        {
            $v = "JSONATA"
            break
        }

        # Amazon.MediaTailor.StreamingMediaFileConditioning
        "Set-EMTPlaybackConfiguration/AdConditioningConfiguration_StreamingMediaFileConditioning"
        {
            $v = "NONE","TRANSCODE"
            break
        }

        # Amazon.MediaTailor.Tier
        "New-EMTChannel/Tier"
        {
            $v = "BASIC","STANDARD"
            break
        }

        # Amazon.MediaTailor.TrafficShapingType
        {
            ($_ -eq "New-EMTPrefetchSchedule/RecurringRetrieval_TrafficShapingType") -Or
            ($_ -eq "New-EMTPrefetchSchedule/Retrieval_TrafficShapingType")
        }
        {
            $v = "RETRIEVAL_WINDOW","TPS"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$EMT_map = @{
    "AccessConfiguration_AccessType"=@("New-EMTSourceLocation","Update-EMTSourceLocation")
    "AdConditioningConfiguration_StreamingMediaFileConditioning"=@("Set-EMTPlaybackConfiguration")
    "AdDecisionServerConfiguration_VastResponse_AdSequencingMode"=@("Set-EMTPlaybackConfiguration")
    "AvailSuppression_FillPolicy"=@("Set-EMTPlaybackConfiguration")
    "AvailSuppression_Mode"=@("Set-EMTPlaybackConfiguration")
    "AwsServiceRequestConfiguration_MethodType"=@("Write-EMTFunction")
    "AwsServiceRequestConfiguration_Runtime"=@("Write-EMTFunction")
    "BeaconingConfiguration_ClientSide_ReportingMode"=@("Set-EMTPlaybackConfiguration")
    "ConcurrentExecutorConfiguration_Runtime"=@("Write-EMTFunction")
    "CustomOutputConfiguration_Runtime"=@("Write-EMTFunction")
    "DashNodeProcessorConfiguration_Runtime"=@("Write-EMTFunction")
    "FunctionType"=@("Write-EMTFunction")
    "HlsTagProcessorConfiguration_Runtime"=@("Write-EMTFunction")
    "HttpRequest_CompressRequest"=@("Set-EMTPlaybackConfiguration")
    "HttpRequest_Method"=@("Set-EMTPlaybackConfiguration")
    "HttpRequestConfiguration_MethodType"=@("Write-EMTFunction")
    "HttpRequestConfiguration_Runtime"=@("Write-EMTFunction")
    "InsertionMode"=@("Set-EMTPlaybackConfiguration")
    "LivePreRollConfiguration_AdDecisionServerConfiguration_VastResponse_AdSequencingMode"=@("Set-EMTPlaybackConfiguration")
    "PlaybackMode"=@("New-EMTChannel")
    "RecurringRetrieval_TrafficShapingType"=@("New-EMTPrefetchSchedule")
    "Retrieval_TrafficShapingType"=@("New-EMTPrefetchSchedule")
    "ScheduleType"=@("Get-EMTPrefetchScheduleList","New-EMTPrefetchSchedule")
    "SequentialExecutorConfiguration_Runtime"=@("Write-EMTFunction")
    "Tier"=@("New-EMTChannel")
    "Transition_RelativePosition"=@("New-EMTProgram")
    "VastRequestConfiguration_MethodType"=@("Write-EMTFunction")
    "VastRequestConfiguration_Runtime"=@("Write-EMTFunction")
    "YieldOptimizationConfiguration_Region"=@("Set-EMTPlaybackConfiguration")
}

_awsArgumentCompleterRegistration $EMT_Completers $EMT_map

$EMT_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.EMT.$($commandName.Replace('-', ''))Cmdlet]"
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

$EMT_SelectMap = @{
    "Select"=@("Add-EMTLogsForChannel",
               "Add-EMTLogsForPlaybackConfiguration",
               "New-EMTChannel",
               "New-EMTLiveSource",
               "New-EMTPrefetchSchedule",
               "New-EMTProgram",
               "New-EMTSourceLocation",
               "New-EMTVodSource",
               "Remove-EMTChannel",
               "Remove-EMTChannelPolicy",
               "Remove-EMTFunction",
               "Remove-EMTLiveSource",
               "Remove-EMTPlaybackConfiguration",
               "Remove-EMTPrefetchSchedule",
               "Remove-EMTProgram",
               "Remove-EMTSourceLocation",
               "Remove-EMTVodSource",
               "Get-EMTChannel",
               "Get-EMTLiveSource",
               "Get-EMTProgram",
               "Get-EMTSourceLocation",
               "Get-EMTVodSource",
               "Get-EMTChannelPolicy",
               "Get-EMTChannelSchedule",
               "Get-EMTFunction",
               "Get-EMTPlaybackConfiguration",
               "Get-EMTPrefetchSchedule",
               "Get-EMTAlertList",
               "Get-EMTChannelList",
               "Get-EMTFunctionList",
               "Get-EMTLiveSourceList",
               "Get-EMTPlaybackConfigurationList",
               "Get-EMTPrefetchScheduleList",
               "Get-EMTSourceLocationList",
               "Get-EMTResourceTag",
               "Get-EMTVodSourceList",
               "Write-EMTChannelPolicy",
               "Write-EMTFunction",
               "Set-EMTPlaybackConfiguration",
               "Start-EMTChannel",
               "Stop-EMTChannel",
               "Add-EMTResourceTag",
               "Remove-EMTResourceTag",
               "Update-EMTChannel",
               "Update-EMTLiveSource",
               "Update-EMTProgram",
               "Update-EMTSourceLocation",
               "Update-EMTVodSource")
}

_awsArgumentCompleterRegistration $EMT_SelectCompleters $EMT_SelectMap

