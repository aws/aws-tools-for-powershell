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

# Argument completions for service AWS Certificate Manager


$ACM_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.CertificateManager.AccountScopeMode
        "Write-ACMInventoryConfiguration/AccountScope_Mode"
        {
            $v = "ALL_ACCOUNTS","EXCLUDE","INCLUDE"
            break
        }

        # Amazon.CertificateManager.AcmCertificateExport
        "Update-ACMMemberCertificateOption/Options_Export"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.CertificateManager.AcmeAuthorizationBehavior
        {
            ($_ -eq "New-ACMAcmeEndpoint/AuthorizationBehavior") -Or
            ($_ -eq "Update-ACMAcmeEndpoint/AuthorizationBehavior")
        }
        {
            $v = "PRE_APPROVED"
            break
        }

        # Amazon.CertificateManager.AcmeContact
        {
            ($_ -eq "New-ACMAcmeEndpoint/Contact") -Or
            ($_ -eq "Update-ACMAcmeEndpoint/Contact")
        }
        {
            $v = "NOT_REQUIRED","REQUIRED"
            break
        }

        # Amazon.CertificateManager.AcmRevocationReason
        "Revoke-ACMMemberCertificate/RevocationReason"
        {
            $v = "AFFILIATION_CHANGED","A_A_COMPROMISE","CA_COMPROMISE","CERTIFICATE_HOLD","CESSATION_OF_OPERATION","KEY_COMPROMISE","PRIVILEGE_WITHDRAWN","REMOVE_FROM_CRL","SUPERCEDED","SUPERSEDED","UNSPECIFIED"
            break
        }

        # Amazon.CertificateManager.AcmValidationMethod
        "Update-ACMMemberCertificateOption/Options_ValidationMethod"
        {
            $v = "DNS","EMAIL","HTTP"
            break
        }

        # Amazon.CertificateManager.CertificateExport
        {
            ($_ -eq "Get-ACMCertificateList/Includes_ExportOption") -Or
            ($_ -eq "New-ACMCertificate/Options_Export") -Or
            ($_ -eq "Update-ACMCertificateOption/Options_Export")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.CertificateManager.CertificateManagedBy
        {
            ($_ -eq "Get-ACMCertificateList/Includes_ManagedBy") -Or
            ($_ -eq "New-ACMCertificate/ManagedBy")
        }
        {
            $v = "CLOUDFRONT"
            break
        }

        # Amazon.CertificateManager.CertificateTransparencyLoggingPreference
        {
            ($_ -eq "New-ACMCertificate/Options_CertificateTransparencyLoggingPreference") -Or
            ($_ -eq "Update-ACMCertificateOption/Options_CertificateTransparencyLoggingPreference")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.CertificateManager.CertificateUsage
        "New-ACMCertificate/CertificateUsage"
        {
            $v = "CLIENT_AND_SERVER_AUTH","CLIENT_AUTH_ONLY"
            break
        }

        # Amazon.CertificateManager.DomainScopeOption
        {
            ($_ -eq "New-ACMAcmeDomainValidation/PrevalidationOptions_DnsPrevalidation_DomainScope_ExactDomain") -Or
            ($_ -eq "Update-ACMAcmeDomainValidation/PrevalidationOptions_DnsPrevalidation_DomainScope_ExactDomain") -Or
            ($_ -eq "New-ACMAcmeDomainValidation/PrevalidationOptions_DnsPrevalidation_DomainScope_Subdomain") -Or
            ($_ -eq "Update-ACMAcmeDomainValidation/PrevalidationOptions_DnsPrevalidation_DomainScope_Subdomain") -Or
            ($_ -eq "New-ACMAcmeDomainValidation/PrevalidationOptions_DnsPrevalidation_DomainScope_Wildcard") -Or
            ($_ -eq "Update-ACMAcmeDomainValidation/PrevalidationOptions_DnsPrevalidation_DomainScope_Wildcard")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.CertificateManager.FindingSeverity
        "Get-ACMInventoryFindingList/Severity"
        {
            $v = "CRITICAL","HIGH","INFORMATIONAL","LOW","MEDIUM"
            break
        }

        # Amazon.CertificateManager.InventoryNotificationChannel
        "Write-ACMInventoryConfiguration/ExpiryNotification_Channel"
        {
            $v = "SNS"
            break
        }

        # Amazon.CertificateManager.InventoryNotificationFrequency
        "Write-ACMInventoryConfiguration/ExpiryNotification_Frequency"
        {
            $v = "DAILY","ONCE","WEEKLY"
            break
        }

        # Amazon.CertificateManager.InventorySortOrder
        "Search-ACMInventory/SortOrder"
        {
            $v = "ASCENDING","DESCENDING"
            break
        }

        # Amazon.CertificateManager.InventoryStatus
        "Write-ACMInventoryConfiguration/Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.CertificateManager.InventoryTier
        "Write-ACMInventoryConfiguration/InventoryTier"
        {
            $v = "ESSENTIALS","PRO"
            break
        }

        # Amazon.CertificateManager.KeyAlgorithm
        "New-ACMCertificate/KeyAlgorithm"
        {
            $v = "EC_prime256v1","EC_secp384r1","EC_secp521r1","RSA_1024","RSA_2048","RSA_3072","RSA_4096"
            break
        }

        # Amazon.CertificateManager.LifecycleManagementStatus
        "Write-ACMInventoryConfiguration/LifecycleManagement_Status"
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.CertificateManager.PrivateCaCertificateAuthorityStatus
        "Update-ACMMemberCertificateAuthority/Status"
        {
            $v = "ACTIVE","CREATING","DELETED","DISABLED","EXPIRED","FAILED","PENDING_CERTIFICATE"
            break
        }

        # Amazon.CertificateManager.PrivateCaCrlType
        "Update-ACMMemberCertificateAuthority/RevocationConfiguration_CrlConfiguration_CrlType"
        {
            $v = "COMPLETE","PARTITIONED"
            break
        }

        # Amazon.CertificateManager.PrivateCaRevocationReason
        "Revoke-ACMMemberIssuedCertificate/RevocationReason"
        {
            $v = "AFFILIATION_CHANGED","A_A_COMPROMISE","CERTIFICATE_AUTHORITY_COMPROMISE","CESSATION_OF_OPERATION","KEY_COMPROMISE","PRIVILEGE_WITHDRAWN","SUPERSEDED","UNSPECIFIED"
            break
        }

        # Amazon.CertificateManager.PrivateCaS3ObjectAcl
        "Update-ACMMemberCertificateAuthority/RevocationConfiguration_CrlConfiguration_S3ObjectAcl"
        {
            $v = "BUCKET_OWNER_FULL_CONTROL","PUBLIC_READ"
            break
        }

        # Amazon.CertificateManager.RegionalScopeMode
        "Write-ACMInventoryConfiguration/RegionalScope_Mode"
        {
            $v = "ALL_REGIONS","EXCLUDE","INCLUDE"
            break
        }

        # Amazon.CertificateManager.RevocationReason
        "Revoke-ACMCertificate/RevocationReason"
        {
            $v = "AFFILIATION_CHANGED","A_A_COMPROMISE","CA_COMPROMISE","CERTIFICATE_HOLD","CESSATION_OF_OPERATION","KEY_COMPROMISE","PRIVILEGE_WITHDRAWN","REMOVE_FROM_CRL","SUPERCEDED","SUPERSEDED","UNSPECIFIED"
            break
        }

        # Amazon.CertificateManager.RootHierarchyType
        "New-ACMCertificate/RootHierarchyType"
        {
            $v = "N2_AMAZON_MANAGED","N2_SFG2_AMAZON_MANAGED"
            break
        }

        # Amazon.CertificateManager.SearchCertificatesSortBy
        "Search-ACMCertificate/SortBy"
        {
            $v = "ACME_ACCOUNT_ID","ACME_ENDPOINT_ARN","CERTIFICATE_ARN","CERTIFICATE_KEY_PAIR_ORIGIN","COMMON_NAME","CREATED_AT","EXPORTED","EXPORT_OPTION","IMPORTED_AT","IN_USE","ISSUED_AT","KEY_ALGORITHM","MANAGED_BY","NOT_AFTER","NOT_BEFORE","RENEWAL_ELIGIBILITY","RENEWAL_STATUS","REVOKED_AT","STATUS","TYPE","VALIDATION_METHOD"
            break
        }

        # Amazon.CertificateManager.SearchCertificatesSortOrder
        "Search-ACMCertificate/SortOrder"
        {
            $v = "ASCENDING","DESCENDING"
            break
        }

        # Amazon.CertificateManager.SortBy
        "Get-ACMCertificateList/SortBy"
        {
            $v = "CREATED_AT"
            break
        }

        # Amazon.CertificateManager.SortField
        "Search-ACMInventory/SortBy"
        {
            $v = "HIGHEST_FINDING_SEVERITY","NOT_AFTER","NOT_BEFORE","SUBJECT","USAGE_COUNT"
            break
        }

        # Amazon.CertificateManager.SortOrder
        "Get-ACMCertificateList/SortOrder"
        {
            $v = "ASCENDING","DESCENDING"
            break
        }

        # Amazon.CertificateManager.TimeType
        "New-ACMAcmeExternalAccountBinding/Expiration_Type"
        {
            $v = "DAYS","HOURS","MINUTES"
            break
        }

        # Amazon.CertificateManager.ValidationMethod
        {
            ($_ -eq "New-ACMCertificate/Options_ValidationMethod") -Or
            ($_ -eq "Update-ACMCertificateOption/Options_ValidationMethod") -Or
            ($_ -eq "New-ACMCertificate/ValidationMethod")
        }
        {
            $v = "DNS","EMAIL","HTTP"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$ACM_map = @{
    "AccountScope_Mode"=@("Write-ACMInventoryConfiguration")
    "AuthorizationBehavior"=@("New-ACMAcmeEndpoint","Update-ACMAcmeEndpoint")
    "CertificateUsage"=@("New-ACMCertificate")
    "Contact"=@("New-ACMAcmeEndpoint","Update-ACMAcmeEndpoint")
    "Expiration_Type"=@("New-ACMAcmeExternalAccountBinding")
    "ExpiryNotification_Channel"=@("Write-ACMInventoryConfiguration")
    "ExpiryNotification_Frequency"=@("Write-ACMInventoryConfiguration")
    "Includes_ExportOption"=@("Get-ACMCertificateList")
    "Includes_ManagedBy"=@("Get-ACMCertificateList")
    "InventoryTier"=@("Write-ACMInventoryConfiguration")
    "KeyAlgorithm"=@("New-ACMCertificate")
    "LifecycleManagement_Status"=@("Write-ACMInventoryConfiguration")
    "ManagedBy"=@("New-ACMCertificate")
    "Options_CertificateTransparencyLoggingPreference"=@("New-ACMCertificate","Update-ACMCertificateOption")
    "Options_Export"=@("New-ACMCertificate","Update-ACMCertificateOption","Update-ACMMemberCertificateOption")
    "Options_ValidationMethod"=@("New-ACMCertificate","Update-ACMCertificateOption","Update-ACMMemberCertificateOption")
    "PrevalidationOptions_DnsPrevalidation_DomainScope_ExactDomain"=@("New-ACMAcmeDomainValidation","Update-ACMAcmeDomainValidation")
    "PrevalidationOptions_DnsPrevalidation_DomainScope_Subdomain"=@("New-ACMAcmeDomainValidation","Update-ACMAcmeDomainValidation")
    "PrevalidationOptions_DnsPrevalidation_DomainScope_Wildcard"=@("New-ACMAcmeDomainValidation","Update-ACMAcmeDomainValidation")
    "RegionalScope_Mode"=@("Write-ACMInventoryConfiguration")
    "RevocationConfiguration_CrlConfiguration_CrlType"=@("Update-ACMMemberCertificateAuthority")
    "RevocationConfiguration_CrlConfiguration_S3ObjectAcl"=@("Update-ACMMemberCertificateAuthority")
    "RevocationReason"=@("Revoke-ACMCertificate","Revoke-ACMMemberCertificate","Revoke-ACMMemberIssuedCertificate")
    "RootHierarchyType"=@("New-ACMCertificate")
    "Severity"=@("Get-ACMInventoryFindingList")
    "SortBy"=@("Get-ACMCertificateList","Search-ACMCertificate","Search-ACMInventory")
    "SortOrder"=@("Get-ACMCertificateList","Search-ACMCertificate","Search-ACMInventory")
    "Status"=@("Update-ACMMemberCertificateAuthority","Write-ACMInventoryConfiguration")
    "ValidationMethod"=@("New-ACMCertificate")
}

_awsArgumentCompleterRegistration $ACM_Completers $ACM_map

$ACM_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.ACM.$($commandName.Replace('-', ''))Cmdlet]"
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

$ACM_SelectMap = @{
    "Select"=@("Add-ACMCertificateTag",
               "New-ACMAcmeDomainValidation",
               "New-ACMAcmeEndpoint",
               "New-ACMAcmeExternalAccountBinding",
               "Remove-ACMAcmeDomainValidation",
               "Remove-ACMAcmeEndpoint",
               "Remove-ACMAcmeExternalAccountBinding",
               "Remove-ACMCertificate",
               "Remove-ACMMemberCertificate",
               "Remove-ACMMemberCertificateAuthority",
               "Get-ACMAcmeAccountDetail",
               "Get-ACMAcmeDomainValidationDetail",
               "Get-ACMAcmeEndpointDetail",
               "Get-ACMAcmeExternalAccountBindingDetail",
               "Get-ACMCertificateDetail",
               "Export-ACMCertificate",
               "Get-ACMAccountConfiguration",
               "Get-ACMAcmeExternalAccountBindingCredential",
               "Get-ACMCertificate",
               "Get-ACMInventoryConfiguration",
               "Get-ACMInventoryInsight",
               "Import-ACMCertificate",
               "Get-ACMAcmeAccountList",
               "Get-ACMAcmeDomainValidationList",
               "Get-ACMAcmeEndpointList",
               "Get-ACMAcmeExternalAccountBindingList",
               "Get-ACMCertificateDomainValidationList",
               "Get-ACMCertificateList",
               "Get-ACMInventoryFindingList",
               "Get-ACMInventoryRelatedResourceList",
               "Get-ACMInventoryUsageList",
               "Get-ACMCertificateTagList",
               "Get-ACMResourceTag",
               "Write-ACMAccountConfiguration",
               "Write-ACMInventoryConfiguration",
               "Remove-ACMCertificateTag",
               "Invoke-ACMCertificateRenewal",
               "Invoke-ACMMemberCertificateRenewal",
               "New-ACMCertificate",
               "Send-ACMValidationEmail",
               "Restore-ACMMemberCertificateAuthority",
               "Revoke-ACMAcmeAccount",
               "Revoke-ACMAcmeExternalAccountBinding",
               "Revoke-ACMCertificate",
               "Revoke-ACMMemberCertificate",
               "Revoke-ACMMemberIssuedCertificate",
               "Search-ACMCertificate",
               "Search-ACMInventory",
               "Add-ACMResourceTag",
               "Remove-ACMResourceTag",
               "Update-ACMAcmeDomainValidation",
               "Update-ACMAcmeEndpoint",
               "Update-ACMCertificateOption",
               "Update-ACMMemberCertificateAuthority",
               "Update-ACMMemberCertificateOption")
}

_awsArgumentCompleterRegistration $ACM_SelectCompleters $ACM_SelectMap

