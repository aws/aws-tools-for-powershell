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

# Argument completions for service Partner Central Account API


$PCAA_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.PartnerCentralAccount.AccessType
        "Update-PCAAConnectionPreference/AccessType"
        {
            $v = "ALLOW_ALL","ALLOW_BY_DEFAULT_DENY_SOME","DENY_ALL"
            break
        }

        # Amazon.PartnerCentralAccount.AwsEngagement
        "Write-PCAABusinessPlanSetting/AllowAwsEngagement"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.PartnerCentralAccount.BusinessPlanHistoryScope
        "Get-PCAABusinessPlanHistoryList/Scope"
        {
            $v = "ITEM","PLAN"
            break
        }

        # Amazon.PartnerCentralAccount.BusinessPlanItemStage
        {
            ($_ -eq "New-PCAABusinessPlanItem/Stage") -Or
            ($_ -eq "Update-PCAABusinessPlanItem/Stage")
        }
        {
            $v = "BUILD","MARKET","ONBOARD","SELL"
            break
        }

        # Amazon.PartnerCentralAccount.BusinessPlanItemStatus
        {
            ($_ -eq "Get-PCAABusinessPlanItemList/Status") -Or
            ($_ -eq "New-PCAABusinessPlanItem/Status") -Or
            ($_ -eq "Update-PCAABusinessPlanItem/Status")
        }
        {
            $v = "AT_RISK","COMPLETED","DROPPED","MISSED","NOT_COMPLETE","NOT_STARTED","ON_TRACK"
            break
        }

        # Amazon.PartnerCentralAccount.BusinessPlanItemType
        {
            ($_ -eq "Get-PCAABusinessPlanHistoryList/Type") -Or
            ($_ -eq "Get-PCAABusinessPlanItemList/Type") -Or
            ($_ -eq "New-PCAABusinessPlanItem/Type") -Or
            ($_ -eq "Update-PCAABusinessPlanItem/Type")
        }
        {
            $v = "ACTIVITY","GOAL","INITIATIVE","KPI","PARTNERSHIP_GOAL","STRATEGIC_GOAL"
            break
        }

        # Amazon.PartnerCentralAccount.BusinessPlanLocation
        {
            ($_ -eq "Get-PCAABusinessPlanItemList/Location") -Or
            ($_ -eq "Get-PCAABusinessPlanList/Location") -Or
            ($_ -eq "New-PCAABusinessPlan/Location") -Or
            ($_ -eq "New-PCAABusinessPlanItem/Location") -Or
            ($_ -eq "Update-PCAABusinessPlan/Location") -Or
            ($_ -eq "Update-PCAABusinessPlanItem/Location")
        }
        {
            $v = "AD","AE","AF","AG","AI","AL","AM","AO","AQ","AR","AS","ASIA_PACIFIC_AND_JAPAN","AT","AU","AUSTRALIA_AND_NEW_ZEALAND","AW","AX","AZ","BA","BB","BD","BE","BF","BG","BH","BI","BJ","BL","BM","BN","BO","BQ","BR","BRAZIL_SUB_REGION","BS","BT","BV","BW","BY","BZ","CA","CANADA_SUB_REGION","CD","CF","CG","CH","CHINA_MAINLAND_AND_HONG_KONG","CI","CL","CM","CN","CO","CR","CU","CV","CW","CY","CZ","DE","DJ","DK","DM","DO","DZ","EC","EE","EG","EH","ER","ES","ET","EUROPE_CENTRAL","EUROPE_MIDDLE_EAST_AND_AFRICA","EUROPE_NORTH","EUROPE_SOUTH","FI","FJ","FK","FM","FO","FR","FRANCE_SUB_REGION","GA","GB","GD","GE","GERMANY_SUB_REGION","GF","GG","GH","GI","GL","GLOBAL","GM","GN","GP","GQ","GR","GREATER_CHINA","GS","GT","GU","GW","GY","HK","HN","HR","HT","HU","ID","IE","IL","IM","IN","INDIA_SUB_REGION","IO","IQ","IR","IS","ISRAEL_SUB_REGION","IT","JAPAN_SUB_REGION","JE","JM","JO","JP","KE","KG","KH","KI","KM","KN","KOREA_SUB_REGION","KR","KW","KY","KZ","LA","LATIN_AMERICA","LB","LC","LI","LK","LR","LS","LT","LU","LV","LY","MA","MC","MD","ME","MEXICO_SUB_REGION","MF","MG","MH","MIDDLE_EAST_NORTH_AFRICA_AND_TURKEY","MK","ML","MM","MN","MO","MP","MQ","MR","MS","MT","MU","MV","MW","MX","MY","MZ","NA","NC","NE","NF","NG","NI","NL","NO","NORTHERN_LATIN_AMERICA","NORTH_AMERICA","NP","NR","NU","NZ","OM","PA","PE","PF","PG","PH","PK","PL","PM","PN","PR","PS","PT","PW","PY","QA","RE","RO","RS","RU","RW","SA","SB","SC","SD","SE","SG","SH","SI","SK","SL","SM","SN","SO","SOUTHEAST_ASIA","SOUTHERN_LATIN_AMERICA","SR","SS","ST","SUB_SAHARAN_AFRICA","SV","SX","SY","SZ","TAIWAN_SUB_REGION","TC","TD","TF","TG","TH","TJ","TK","TL","TM","TN","TO","TR","TT","TV","TW","TZ","UA","UG","UM","UNITED_KINGDOM_AND_IRELAND","UNITED_STATES_SUB_REGION","US","UY","UZ","VA","VC","VE","VG","VI","VN","VU","WF","XK","YE","YT","ZA","ZM","ZW"
            break
        }

        # Amazon.PartnerCentralAccount.BusinessPlanStatus
        "Get-PCAABusinessPlanList/Status"
        {
            $v = "ACTIVE","CANCELED","COMPLETED","DRAFT","IN_REVIEW"
            break
        }

        # Amazon.PartnerCentralAccount.ConnectionType
        {
            ($_ -eq "Get-PCAAConnectionInvitationList/ConnectionType") -Or
            ($_ -eq "New-PCAAConnectionInvitation/ConnectionType") -Or
            ($_ -eq "Stop-PCAAConnection/ConnectionType")
        }
        {
            $v = "OPPORTUNITY_COLLABORATION","SUBSIDIARY"
            break
        }

        # Amazon.PartnerCentralAccount.InvitationStatus
        "Get-PCAAConnectionInvitationList/Status"
        {
            $v = "ACCEPTED","CANCELED","EXPIRED","PENDING","REJECTED"
            break
        }

        # Amazon.PartnerCentralAccount.ParticipantType
        "Get-PCAAConnectionInvitationList/ParticipantType"
        {
            $v = "RECEIVER","SENDER"
            break
        }

        # Amazon.PartnerCentralAccount.PrimarySolutionType
        {
            ($_ -eq "New-PCAAPartner/PrimarySolutionType") -Or
            ($_ -eq "Start-PCAAProfileUpdateTask/TaskDetails_PrimarySolutionType")
        }
        {
            $v = "COMMUNICATION_SERVICES","CONSULTING_SERVICES","HARDWARE_PRODUCTS","MANAGED_SERVICES","PROFESSIONAL_SERVICES","SOFTWARE_PRODUCTS","TRAINING_SERVICES","VALUE_ADDED_RESALE_AWS_SERVICES"
            break
        }

        # Amazon.PartnerCentralAccount.ProfileVisibility
        "Write-PCAAProfileVisibility/Visibility"
        {
            $v = "PRIVATE","PUBLIC"
            break
        }

        # Amazon.PartnerCentralAccount.VerificationType
        "Get-PCAAVerification/VerificationType"
        {
            $v = "BUSINESS_VERIFICATION","REGISTRANT_VERIFICATION"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$PCAA_map = @{
    "AccessType"=@("Update-PCAAConnectionPreference")
    "AllowAwsEngagement"=@("Write-PCAABusinessPlanSetting")
    "ConnectionType"=@("Get-PCAAConnectionInvitationList","New-PCAAConnectionInvitation","Stop-PCAAConnection")
    "Location"=@("Get-PCAABusinessPlanItemList","Get-PCAABusinessPlanList","New-PCAABusinessPlan","New-PCAABusinessPlanItem","Update-PCAABusinessPlan","Update-PCAABusinessPlanItem")
    "ParticipantType"=@("Get-PCAAConnectionInvitationList")
    "PrimarySolutionType"=@("New-PCAAPartner")
    "Scope"=@("Get-PCAABusinessPlanHistoryList")
    "Stage"=@("New-PCAABusinessPlanItem","Update-PCAABusinessPlanItem")
    "Status"=@("Get-PCAABusinessPlanItemList","Get-PCAABusinessPlanList","Get-PCAAConnectionInvitationList","New-PCAABusinessPlanItem","Update-PCAABusinessPlanItem")
    "TaskDetails_PrimarySolutionType"=@("Start-PCAAProfileUpdateTask")
    "Type"=@("Get-PCAABusinessPlanHistoryList","Get-PCAABusinessPlanItemList","New-PCAABusinessPlanItem","Update-PCAABusinessPlanItem")
    "VerificationType"=@("Get-PCAAVerification")
    "Visibility"=@("Write-PCAAProfileVisibility")
}

_awsArgumentCompleterRegistration $PCAA_Completers $PCAA_map

$PCAA_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.PCAA.$($commandName.Replace('-', ''))Cmdlet]"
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

$PCAA_SelectMap = @{
    "Select"=@("Approve-PCAAConnectionInvitation",
               "Add-PCAAAwsTrainingCertificationEmailDomain",
               "Add-PCAABusinessPlan",
               "Stop-PCAABusinessPlan",
               "Stop-PCAABusinessPlanSubmissionTask",
               "Stop-PCAAConnection",
               "Stop-PCAAConnectionInvitation",
               "Stop-PCAAProfileUpdateTask",
               "New-PCAABusinessPlan",
               "New-PCAABusinessPlanItem",
               "New-PCAAConnectionInvitation",
               "New-PCAAPartner",
               "Remove-PCAABusinessPlanAttachment",
               "Remove-PCAABusinessPlanItem",
               "Remove-PCAAAwsTrainingCertificationEmailDomain",
               "Remove-PCAABusinessPlan",
               "Get-PCAAAllianceLeadContact",
               "Get-PCAABusinessPlan",
               "Get-PCAABusinessPlanAttachment",
               "Get-PCAABusinessPlanAttachmentImportTask",
               "Get-PCAABusinessPlanItem",
               "Get-PCAABusinessPlanItemSchema",
               "Get-PCAABusinessPlanSetting",
               "Get-PCAABusinessPlanSubmissionTask",
               "Get-PCAAConnection",
               "Get-PCAAConnectionInvitation",
               "Get-PCAAConnectionPreference",
               "Get-PCAAPartner",
               "Get-PCAAProfileUpdateTask",
               "Get-PCAAProfileVisibility",
               "Get-PCAAQualificationsAssociationDetail",
               "Get-PCAAQualificationsAssociationTask",
               "Get-PCAAQualificationsDisassociationTask",
               "Get-PCAAVerification",
               "Get-PCAABusinessPlanAssociationList",
               "Get-PCAABusinessPlanAttachmentImportTaskList",
               "Get-PCAABusinessPlanAttachmentList",
               "Get-PCAABusinessPlanHistoryList",
               "Get-PCAABusinessPlanItemList",
               "Get-PCAABusinessPlanList",
               "Get-PCAABusinessPlanSubmissionTaskList",
               "Get-PCAAConnectionInvitationList",
               "Get-PCAAConnectionList",
               "Get-PCAAPartnerList",
               "Get-PCAAResourceTag",
               "Write-PCAAAllianceLeadContact",
               "Write-PCAABusinessPlanSetting",
               "Write-PCAAProfileVisibility",
               "Deny-PCAAConnectionInvitation",
               "Send-PCAAEmailVerificationCode",
               "Start-PCAABusinessPlanAttachmentImportTask",
               "Start-PCAABusinessPlanSubmissionTask",
               "Start-PCAAProfileUpdateTask",
               "Start-PCAAQualificationsAssociationTask",
               "Start-PCAAQualificationsDisassociationTask",
               "Start-PCAAVerification",
               "Add-PCAAResourceTag",
               "Remove-PCAAResourceTag",
               "Update-PCAABusinessPlan",
               "Update-PCAABusinessPlanItem",
               "Update-PCAAConnectionPreference")
}

_awsArgumentCompleterRegistration $PCAA_SelectCompleters $PCAA_SelectMap

