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

# Argument completions for service AWS Glue


$GLUE_Completers = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    switch ($("$commandName/$parameterName"))
    {
        # Amazon.Glue.AllowFullTableExternalDataAccessEnum
        {
            ($_ -eq "New-GLUECatalog/CatalogInput_AllowFullTableExternalDataAccess") -Or
            ($_ -eq "Update-GLUECatalog/CatalogInput_AllowFullTableExternalDataAccess")
        }
        {
            $v = "False","True"
            break
        }

        # Amazon.Glue.AuthenticationType
        "Test-GLUEConnection/AuthenticationConfiguration_AuthenticationType"
        {
            $v = "BASIC","CUSTOM","IAM","OAUTH2"
            break
        }

        # Amazon.Glue.CatalogDiscoveryMode
        "Write-GLUECatalogDiscovery/Mode"
        {
            $v = "OPTED_IN","OPTED_OUT"
            break
        }

        # Amazon.Glue.CatalogEncryptionMode
        "Set-GLUEDataCatalogEncryptionSetting/EncryptionAtRest_CatalogEncryptionMode"
        {
            $v = "DISABLED","SSE-KMS","SSE-KMS-WITH-SERVICE-ROLE"
            break
        }

        # Amazon.Glue.CloudWatchEncryptionMode
        "New-GLUESecurityConfiguration/CloudWatchEncryption_CloudWatchEncryptionMode"
        {
            $v = "DISABLED","SSE-KMS"
            break
        }

        # Amazon.Glue.CompactionStrategy
        {
            ($_ -eq "New-GLUETableOptimizer/IcebergConfiguration_Strategy") -Or
            ($_ -eq "Update-GLUETableOptimizer/IcebergConfiguration_Strategy")
        }
        {
            $v = "binpack","sort","z-order"
            break
        }

        # Amazon.Glue.Compatibility
        {
            ($_ -eq "New-GLUESchema/Compatibility") -Or
            ($_ -eq "Update-GLUESchema/Compatibility")
        }
        {
            $v = "BACKWARD","BACKWARD_ALL","DISABLED","FORWARD","FORWARD_ALL","FULL","FULL_ALL","NONE"
            break
        }

        # Amazon.Glue.ComputeEnvironment
        "Get-GLUEConnection/ApplyOverrideForComputeEnvironment"
        {
            $v = "ATHENA","PYTHON","SPARK"
            break
        }

        # Amazon.Glue.ConnectionType
        "Test-GLUEConnection/TestConnectionInput_ConnectionType"
        {
            $v = "ADOBEANALYTICS","ASANA","AZURECOSMOS","AZURESQL","BIGQUERY","BLACKBAUD","BLACKBAUDRAISEREDGENXT","CIRCLECI","CLOUDERAHIVE","CLOUDERAIMPALA","CLOUDWATCH","CLOUDWATCHMETRICS","CMDB","CUSTOM","DATADOG","DATALAKEGEN2","DB2","DB2AS400","DOCUMENTDB","DOCUSIGNMONITOR","DOMO","DYNAMODB","DYNATRACE","FACEBOOKADS","FACEBOOKPAGEINSIGHTS","FRESHDESK","FRESHSALES","GITLAB","GOOGLEADS","GOOGLEANALYTICS4","GOOGLECLOUDSTORAGE","GOOGLESEARCHCONSOLE","GOOGLESHEETS","HBASE","HUBSPOT","INSTAGRAMADS","INTERCOM","JDBC","JIRACLOUD","KAFKA","KUSTOMER","LINKEDIN","MAILCHIMP","MARKETO","MARKETPLACE","MICROSOFTDYNAMIC365FINANCEANDOPS","MICROSOFTDYNAMICS365CRM","MICROSOFTTEAMS","MIXPANEL","MONDAY","MONGODB","MYSQL","NETSUITEERP","NETWORK","OKTA","OPENSEARCH","ORACLE","PAYPAL","PENDO","PIPEDIVE","PIPEDRIVE","POSTGRESQL","PRODUCTBOARD","QUICKBOOKS","SALESFORCE","SALESFORCECOMMERCECLOUD","SALESFORCEMARKETINGCLOUD","SALESFORCEPARDOT","SAPCONCUR","SAPHANA","SAPODATA","SENDGRID","SERVICENOW","SFTP","SLACK","SMARTSHEET","SNAPCHATADS","SQLSERVER","STRIPE","SYNAPSE","TERADATA","TERADATANOS","TIMESTREAM","TPCDS","TWILIO","VERTICA","VIEW_VALIDATION_ATHENA","VIEW_VALIDATION_REDSHIFT","WOOCOMMERCE","ZENDESK","ZOHOCRM","ZOOM"
            break
        }

        # Amazon.Glue.ConnectorOAuth2GrantType
        "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_OAuth2GrantType"
        {
            $v = "AUTHORIZATION_CODE","CLIENT_CREDENTIALS","JWT_BEARER"
            break
        }

        # Amazon.Glue.ContentType
        {
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ContentType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ContentType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_ContentType")
        }
        {
            $v = "APPLICATION_JSON","URL_ENCODED"
            break
        }

        # Amazon.Glue.CrawlerLineageSettings
        {
            ($_ -eq "New-GLUECrawler/LineageConfiguration_CrawlerLineageSetting") -Or
            ($_ -eq "Update-GLUECrawler/LineageConfiguration_CrawlerLineageSetting")
        }
        {
            $v = "DISABLE","ENABLE"
            break
        }

        # Amazon.Glue.CrawlerProvisioningStatus
        {
            ($_ -eq "New-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Status") -Or
            ($_ -eq "Update-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Status") -Or
            ($_ -eq "New-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Status") -Or
            ($_ -eq "Update-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Status")
        }
        {
            $v = "FAILED","PROVISIONED","PROVISIONING"
            break
        }

        # Amazon.Glue.CsvHeaderOption
        {
            ($_ -eq "New-GLUEClassifier/CsvClassifier_ContainsHeader") -Or
            ($_ -eq "Update-GLUEClassifier/CsvClassifier_ContainsHeader")
        }
        {
            $v = "ABSENT","PRESENT","UNKNOWN"
            break
        }

        # Amazon.Glue.CsvSerdeOption
        {
            ($_ -eq "New-GLUEClassifier/CsvClassifier_Serde") -Or
            ($_ -eq "Update-GLUEClassifier/CsvClassifier_Serde")
        }
        {
            $v = "LazySimpleSerDe","None","OpenCSVSerDe"
            break
        }

        # Amazon.Glue.DataFormat
        {
            ($_ -eq "Get-GLUESchemaVersionValidity/DataFormat") -Or
            ($_ -eq "New-GLUESchema/DataFormat")
        }
        {
            $v = "AVRO","JSON","PROTOBUF"
            break
        }

        # Amazon.Glue.DataQualityEncryptionMode
        "New-GLUESecurityConfiguration/DataQualityEncryption_DataQualityEncryptionMode"
        {
            $v = "DISABLED","SSE-KMS"
            break
        }

        # Amazon.Glue.DataQualityEngine
        "Publish-GLUEDataQualityResultV2/Telemetry_Engine"
        {
            $v = "PYTHON","SPARK"
            break
        }

        # Amazon.Glue.DataQualityEvaluationConfigLevel
        {
            ($_ -eq "Get-GLUEDataQualityEvaluationConfigList/Level") -Or
            ($_ -eq "New-GLUEDataQualityEvaluationConfig/Level")
        }
        {
            $v = "CATALOG","DATABASE","TABLE"
            break
        }

        # Amazon.Glue.DataQualityEvaluationConfigManagedRuleset
        {
            ($_ -eq "New-GLUEDataQualityEvaluationConfig/ManagedRulesetName") -Or
            ($_ -eq "Update-GLUEDataQualityEvaluationConfig/ManagedRulesetName")
        }
        {
            $v = "ADVANCED","SIMPLE"
            break
        }

        # Amazon.Glue.DataQualityEvaluationRunMode
        {
            ($_ -eq "Get-GLUEDataQualityResultList/Filter_EvaluationRunMode") -Or
            ($_ -eq "Get-GLUEDataQualityResultsV2List/Filter_EvaluationRunMode")
        }
        {
            $v = "EVALUATION_CONFIG","ON_DEMAND"
            break
        }

        # Amazon.Glue.DQCompositeRuleEvaluationMethod
        {
            ($_ -eq "New-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_CompositeRuleEvaluationMethod") -Or
            ($_ -eq "Start-GLUEDataQualityRulesetEvaluationRun/AdditionalRunOptions_CompositeRuleEvaluationMethod") -Or
            ($_ -eq "Update-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_CompositeRuleEvaluationMethod")
        }
        {
            $v = "COLUMN","ROW"
            break
        }

        # Amazon.Glue.EnableHybridValues
        "Set-GLUEResourcePolicy/EnableHybrid"
        {
            $v = "FALSE","TRUE"
            break
        }

        # Amazon.Glue.ExecutionClass
        {
            ($_ -eq "New-GLUEJob/ExecutionClass") -Or
            ($_ -eq "Start-GLUEJobRun/ExecutionClass")
        }
        {
            $v = "FLEX","STANDARD"
            break
        }

        # Amazon.Glue.ExistCondition
        "Set-GLUEResourcePolicy/PolicyExistsCondition"
        {
            $v = "MUST_EXIST","NONE","NOT_EXIST"
            break
        }

        # Amazon.Glue.ExportSetting
        {
            ($_ -eq "Write-GLUEDataCatalogExportConfiguration/DataQuality_S3TablesExport") -Or
            ($_ -eq "Write-GLUEDataCatalogExportConfiguration/ExportSetting") -Or
            ($_ -eq "Write-GLUEDataCatalogExportConfiguration/Lineage_S3TablesExport")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Glue.FilterMode
        {
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_FilterMode") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_FilterMode")
        }
        {
            $v = "FILTER_STRING","QUERY_PARAMS"
            break
        }

        # Amazon.Glue.FunctionType
        "Get-GLUEUserDefinedFunctionList/FunctionType"
        {
            $v = "AGGREGATE_FUNCTION","REGULAR_FUNCTION","STORED_PROCEDURE"
            break
        }

        # Amazon.Glue.GlueResourceType
        "Get-GLUEDashboardUrl/ResourceType"
        {
            $v = "JOB","SESSION"
            break
        }

        # Amazon.Glue.HTTPMethod
        {
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RequestMethod") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_RequestMethod") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_RequestMethod") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_GlobalSourceConfiguration_RequestMethod") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_ValidationEndpointConfiguration_RequestMethod")
        }
        {
            $v = "GET","POST"
            break
        }

        # Amazon.Glue.IcebergStructTypeEnum
        "New-GLUETable/Schema_Type"
        {
            $v = "struct"
            break
        }

        # Amazon.Glue.InclusionAnnotationValue
        "Write-GLUEDataQualityProfileAnnotation/InclusionAnnotation"
        {
            $v = "EXCLUDE","INCLUDE"
            break
        }

        # Amazon.Glue.IntegrationType
        "Register-GLUEConnectionType/IntegrationType"
        {
            $v = "REST"
            break
        }

        # Amazon.Glue.JobBookmarksEncryptionMode
        "New-GLUESecurityConfiguration/JobBookmarksEncryption_JobBookmarksEncryptionMode"
        {
            $v = "CSE-KMS","DISABLED"
            break
        }

        # Amazon.Glue.JobMode
        "New-GLUEJob/JobMode"
        {
            $v = "NOTEBOOK","SCRIPT","VISUAL"
            break
        }

        # Amazon.Glue.Language
        {
            ($_ -eq "Get-GLUEPlan/Language") -Or
            ($_ -eq "New-GLUEScript/Language")
        }
        {
            $v = "PYTHON","SCALA"
            break
        }

        # Amazon.Glue.MetadataOperation
        "New-GLUETable/IcebergInput_MetadataOperation"
        {
            $v = "CREATE"
            break
        }

        # Amazon.Glue.MLUserDataEncryptionModeString
        "New-GLUEMLTransform/MlUserDataEncryption_MlUserDataEncryptionMode"
        {
            $v = "DISABLED","SSE-KMS"
            break
        }

        # Amazon.Glue.OAuth2GrantType
        {
            ($_ -eq "Test-GLUEConnection/OAuth2Properties_OAuth2GrantType") -Or
            ($_ -eq "Test-GLUEConnection/TestConnectionInput_AuthenticationConfiguration_CredentialBrokerProperties_OAuth2GrantType")
        }
        {
            $v = "AUTHORIZATION_CODE","CLIENT_CREDENTIALS","JWT_BEARER","REFRESH_TOKEN","TOKEN_EXCHANGE"
            break
        }

        # Amazon.Glue.ObservationConfiguration
        {
            ($_ -eq "New-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_ObservationScope") -Or
            ($_ -eq "Start-GLUEDataQualityRulesetEvaluationRun/AdditionalRunOptions_ObservationScope") -Or
            ($_ -eq "Update-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_ObservationScope") -Or
            ($_ -eq "Publish-GLUEDataQualityResultV2/RunConfiguration_ObservationsEnabled")
        }
        {
            $v = "ALL","NONE"
            break
        }

        # Amazon.Glue.ObservationMode
        {
            ($_ -eq "New-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_ObservationMode") -Or
            ($_ -eq "Start-GLUEDataQualityRulesetEvaluationRun/AdditionalRunOptions_ObservationMode") -Or
            ($_ -eq "Update-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_ObservationMode") -Or
            ($_ -eq "Publish-GLUEDataQualityResultV2/RunConfiguration_ObservationMode")
        }
        {
            $v = "FIXED","SCHEDULED"
            break
        }

        # Amazon.Glue.OverwriteChildResourcePermissionsWithDefaultEnum
        {
            ($_ -eq "New-GLUECatalog/CatalogInput_OverwriteChildResourcePermissionsWithDefault") -Or
            ($_ -eq "Update-GLUECatalog/CatalogInput_OverwriteChildResourcePermissionsWithDefault")
        }
        {
            $v = "Accept","Deny"
            break
        }

        # Amazon.Glue.PropertyLocation
        {
            ($_ -eq "Register-GLUEConnectionType/ConnectionProperties_Url_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Password_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Username_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCode_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCodeUrl_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientId_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientSecret_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Prompt_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RedirectUri_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Scope_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_TokenUrl_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientId_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientSecret_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_Scope_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_TokenUrl_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_JwtToken_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_TokenUrl_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_CursorConfiguration_LimitParameter_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_CursorConfiguration_NextPage_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_OffsetConfiguration_LimitParameter_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_OffsetConfiguration_OffsetParameter_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_CursorConfiguration_LimitParameter_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_CursorConfiguration_NextPage_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_OffsetConfiguration_LimitParameter_PropertyLocation") -Or
            ($_ -eq "Register-GLUEConnectionType/RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_OffsetConfiguration_OffsetParameter_PropertyLocation")
        }
        {
            $v = "BODY","HEADER","PATH","QUERY_PARAM"
            break
        }

        # Amazon.Glue.PropertyType
        {
            ($_ -eq "Register-GLUEConnectionType/ConnectionProperties_Url_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Password_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Username_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCode_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCodeUrl_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientId_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientSecret_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Prompt_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RedirectUri_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Scope_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_TokenUrl_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientId_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientSecret_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_Scope_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_TokenUrl_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_JwtToken_PropertyType") -Or
            ($_ -eq "Register-GLUEConnectionType/ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_TokenUrl_PropertyType")
        }
        {
            $v = "READ_ONLY","SECRET","SECRET_OR_USER_INPUT","UNUSED","USER_INPUT"
            break
        }

        # Amazon.Glue.RecommendationMode
        "Start-GLUEDataQualityRuleRecommendationRun/RecommendationMode"
        {
            $v = "ADVANCED","BASIC"
            break
        }

        # Amazon.Glue.RecrawlBehavior
        {
            ($_ -eq "New-GLUECrawler/RecrawlPolicy_RecrawlBehavior") -Or
            ($_ -eq "Update-GLUECrawler/RecrawlPolicy_RecrawlBehavior")
        }
        {
            $v = "CRAWL_EVENT_MODE","CRAWL_EVERYTHING","CRAWL_NEW_FOLDERS_ONLY"
            break
        }

        # Amazon.Glue.ResourceShareType
        {
            ($_ -eq "Find-GLUETable/ResourceShareType") -Or
            ($_ -eq "Get-GLUEDatabaseList/ResourceShareType")
        }
        {
            $v = "ALL","FEDERATED","FOREIGN"
            break
        }

        # Amazon.Glue.ResultTypeEnum
        {
            ($_ -eq "New-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_RowLevelResults_ResultType") -Or
            ($_ -eq "Start-GLUEDataQualityRulesetEvaluationRun/AdditionalRunOptions_RowLevelResults_ResultType") -Or
            ($_ -eq "Update-GLUEDataQualityEvaluationConfig/AdditionalRunOptions_RowLevelResults_ResultType")
        }
        {
            $v = "ALL","FAILED_ONLY","PASSED_ONLY"
            break
        }

        # Amazon.Glue.SchemaDiffType
        "Get-GLUESchemaVersionsDiff/SchemaDiffType"
        {
            $v = "SYNTAX_DIFF"
            break
        }

        # Amazon.Glue.SearchFilterComparator
        "Search-GLUEAsset/FilterClause_AttributeFilter_Comparator"
        {
            $v = "EQUALS","GREATER_THAN","GREATER_THAN_OR_EQUALS","LESS_THAN","LESS_THAN_OR_EQUALS","NOT_EXISTS"
            break
        }

        # Amazon.Glue.SearchSortOrder
        "Search-GLUEAsset/Sort_Order"
        {
            $v = "ASCENDING","DESCENDING"
            break
        }

        # Amazon.Glue.SessionType
        "New-GLUESession/SessionType"
        {
            $v = "LIVY","SPARK_CONNECT"
            break
        }

        # Amazon.Glue.SortDirectionType
        {
            ($_ -eq "Get-GLUEMLTaskRunList/Sort_SortDirection") -Or
            ($_ -eq "Get-GLUEMLTransformIdentifier/Sort_SortDirection") -Or
            ($_ -eq "Get-GLUEMLTransformList/Sort_SortDirection")
        }
        {
            $v = "ASCENDING","DESCENDING"
            break
        }

        # Amazon.Glue.SourceControlAuthStrategy
        {
            ($_ -eq "Update-GLUEJobFromSourceControl/AuthStrategy") -Or
            ($_ -eq "Update-GLUESourceControlFromJob/AuthStrategy") -Or
            ($_ -eq "New-GLUEJob/SourceControlDetails_AuthStrategy")
        }
        {
            $v = "AWS_SECRETS_MANAGER","PERSONAL_ACCESS_TOKEN"
            break
        }

        # Amazon.Glue.SourceControlProvider
        {
            ($_ -eq "Update-GLUEJobFromSourceControl/Provider") -Or
            ($_ -eq "Update-GLUESourceControlFromJob/Provider") -Or
            ($_ -eq "New-GLUEJob/SourceControlDetails_Provider")
        }
        {
            $v = "AWS_CODE_COMMIT","BITBUCKET","GITHUB","GITLAB"
            break
        }

        # Amazon.Glue.SyncStatus
        {
            ($_ -eq "New-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_Status") -Or
            ($_ -eq "Update-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_Status") -Or
            ($_ -eq "New-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_Status") -Or
            ($_ -eq "Update-GLUECatalog/CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_Status")
        }
        {
            $v = "DISABLED","ENABLED"
            break
        }

        # Amazon.Glue.TableOptimizerType
        {
            ($_ -eq "Get-GLUETableOptimizer/Type") -Or
            ($_ -eq "Get-GLUETableOptimizerRunList/Type") -Or
            ($_ -eq "New-GLUETableOptimizer/Type") -Or
            ($_ -eq "Remove-GLUETableOptimizer/Type") -Or
            ($_ -eq "Update-GLUETableOptimizer/Type")
        }
        {
            $v = "compaction","orphan_file_deletion","retention"
            break
        }

        # Amazon.Glue.TableResourceShareType
        "Get-GLUETableList/ResourceShareType"
        {
            $v = "ALL","FEDERATED"
            break
        }

        # Amazon.Glue.TaskRunSortColumnType
        "Get-GLUEMLTaskRunList/Sort_Column"
        {
            $v = "STARTED","STATUS","TASK_RUN_TYPE"
            break
        }

        # Amazon.Glue.TaskStatusType
        "Get-GLUEMLTaskRunList/Filter_Status"
        {
            $v = "FAILED","RUNNING","STARTING","STOPPED","STOPPING","SUCCEEDED","TIMEOUT"
            break
        }

        # Amazon.Glue.TaskType
        "Get-GLUEMLTaskRunList/Filter_TaskRunType"
        {
            $v = "EVALUATION","EXPORT_LABELS","FIND_MATCHES","IMPORT_LABELS","LABELING_SET_GENERATION"
            break
        }

        # Amazon.Glue.TransformSortColumnType
        {
            ($_ -eq "Get-GLUEMLTransformIdentifier/Sort_Column") -Or
            ($_ -eq "Get-GLUEMLTransformList/Sort_Column")
        }
        {
            $v = "CREATED","LAST_MODIFIED","NAME","STATUS","TRANSFORM_TYPE"
            break
        }

        # Amazon.Glue.TransformStatusType
        {
            ($_ -eq "Get-GLUEMLTransformIdentifier/Filter_Status") -Or
            ($_ -eq "Get-GLUEMLTransformList/Filter_Status")
        }
        {
            $v = "DELETING","NOT_READY","READY"
            break
        }

        # Amazon.Glue.TransformType
        {
            ($_ -eq "Get-GLUEMLTransformIdentifier/Filter_TransformType") -Or
            ($_ -eq "Get-GLUEMLTransformList/Filter_TransformType") -Or
            ($_ -eq "New-GLUEMLTransform/Parameters_TransformType") -Or
            ($_ -eq "Update-GLUEMLTransform/Parameters_TransformType")
        }
        {
            $v = "FIND_MATCHES"
            break
        }

        # Amazon.Glue.TriggerType
        "New-GLUETrigger/Type"
        {
            $v = "CONDITIONAL","EVENT","ON_DEMAND","SCHEDULED"
            break
        }

        # Amazon.Glue.UnnestSpec
        {
            ($_ -eq "New-GLUEIntegrationTableProperty/TargetTableConfig_UnnestSpec") -Or
            ($_ -eq "Update-GLUEIntegrationTableProperty/TargetTableConfig_UnnestSpec")
        }
        {
            $v = "FULL","NOUNNEST","TOPLEVEL"
            break
        }

        # Amazon.Glue.UpgradeConsent
        "Start-GLUEJobUpgradeAnalysis/UpgradeConsent"
        {
            $v = "APPROVE","DECLINE"
            break
        }

        # Amazon.Glue.ViewDialect
        "Get-GLUEUnfilteredTableMetadata/SupportedDialect_Dialect"
        {
            $v = "ATHENA","REDSHIFT","SPARK"
            break
        }

        # Amazon.Glue.ViewUpdateAction
        "Update-GLUETable/ViewUpdateAction"
        {
            $v = "ADD","ADD_OR_REPLACE","DROP","REPLACE"
            break
        }

        # Amazon.Glue.WorkerType
        {
            ($_ -eq "New-GLUEDevEndpoint/WorkerType") -Or
            ($_ -eq "New-GLUEJob/WorkerType") -Or
            ($_ -eq "New-GLUEMLTransform/WorkerType") -Or
            ($_ -eq "New-GLUESession/WorkerType") -Or
            ($_ -eq "Start-GLUEJobRun/WorkerType") -Or
            ($_ -eq "Update-GLUEMLTransform/WorkerType")
        }
        {
            $v = "G.025X","G.12X","G.12X.GRAVITON","G.16X","G.16X.GRAVITON","G.1X","G.1X.GRAVITON","G.2X","G.2X.GRAVITON","G.4X","G.4X.GRAVITON","G.8X","G.8X.GRAVITON","R.1X","R.1X.GRAVITON","R.2X","R.2X.GRAVITON","R.4X","R.4X.GRAVITON","R.8X","R.8X.GRAVITON","Standard","Z.2X"
            break
        }


    }

    $v |
        Where-Object { $_ -like "$wordToComplete*" } |
        ForEach-Object { New-Object System.Management.Automation.CompletionResult $_, $_, 'ParameterValue', $_ }
}

$GLUE_map = @{
    "AdditionalRunOptions_CompositeRuleEvaluationMethod"=@("New-GLUEDataQualityEvaluationConfig","Start-GLUEDataQualityRulesetEvaluationRun","Update-GLUEDataQualityEvaluationConfig")
    "AdditionalRunOptions_ObservationMode"=@("New-GLUEDataQualityEvaluationConfig","Start-GLUEDataQualityRulesetEvaluationRun","Update-GLUEDataQualityEvaluationConfig")
    "AdditionalRunOptions_ObservationScope"=@("New-GLUEDataQualityEvaluationConfig","Start-GLUEDataQualityRulesetEvaluationRun","Update-GLUEDataQualityEvaluationConfig")
    "AdditionalRunOptions_RowLevelResults_ResultType"=@("New-GLUEDataQualityEvaluationConfig","Start-GLUEDataQualityRulesetEvaluationRun","Update-GLUEDataQualityEvaluationConfig")
    "ApplyOverrideForComputeEnvironment"=@("Get-GLUEConnection")
    "AuthenticationConfiguration_AuthenticationType"=@("Test-GLUEConnection")
    "AuthStrategy"=@("Update-GLUEJobFromSourceControl","Update-GLUESourceControlFromJob")
    "CatalogInput_AllowFullTableExternalDataAccess"=@("New-GLUECatalog","Update-GLUECatalog")
    "CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_ManagedCrawlerDetails_Status"=@("New-GLUECatalog","Update-GLUECatalog")
    "CatalogInput_FederatedCatalog_SyncConfiguration_AssetsSyncConfiguration_Status"=@("New-GLUECatalog","Update-GLUECatalog")
    "CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_ManagedCrawlerDetails_Status"=@("New-GLUECatalog","Update-GLUECatalog")
    "CatalogInput_FederatedCatalog_SyncConfiguration_LineageSyncConfiguration_Status"=@("New-GLUECatalog","Update-GLUECatalog")
    "CatalogInput_OverwriteChildResourcePermissionsWithDefault"=@("New-GLUECatalog","Update-GLUECatalog")
    "CloudWatchEncryption_CloudWatchEncryptionMode"=@("New-GLUESecurityConfiguration")
    "Compatibility"=@("New-GLUESchema","Update-GLUESchema")
    "ConnectionProperties_Url_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectionProperties_Url_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Password_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Password_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Username_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_BasicAuthenticationProperties_Username_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCode_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCode_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCodeUrl_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_AuthorizationCodeUrl_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientId_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientId_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientSecret_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ClientSecret_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_ContentType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Prompt_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Prompt_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RedirectUri_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RedirectUri_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_RequestMethod"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Scope_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_Scope_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_TokenUrl_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_AuthorizationCodeProperties_TokenUrl_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientId_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientId_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientSecret_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ClientSecret_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_ContentType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_RequestMethod"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_Scope_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_Scope_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_TokenUrl_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_ClientCredentialsProperties_TokenUrl_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_ContentType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_JwtToken_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_JwtToken_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_RequestMethod"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_TokenUrl_PropertyLocation"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_JWTBearerProperties_TokenUrl_PropertyType"=@("Register-GLUEConnectionType")
    "ConnectorAuthenticationConfiguration_OAuth2Properties_OAuth2GrantType"=@("Register-GLUEConnectionType")
    "CsvClassifier_ContainsHeader"=@("New-GLUEClassifier","Update-GLUEClassifier")
    "CsvClassifier_Serde"=@("New-GLUEClassifier","Update-GLUEClassifier")
    "DataFormat"=@("Get-GLUESchemaVersionValidity","New-GLUESchema")
    "DataQuality_S3TablesExport"=@("Write-GLUEDataCatalogExportConfiguration")
    "DataQualityEncryption_DataQualityEncryptionMode"=@("New-GLUESecurityConfiguration")
    "EnableHybrid"=@("Set-GLUEResourcePolicy")
    "EncryptionAtRest_CatalogEncryptionMode"=@("Set-GLUEDataCatalogEncryptionSetting")
    "ExecutionClass"=@("New-GLUEJob","Start-GLUEJobRun")
    "ExportSetting"=@("Write-GLUEDataCatalogExportConfiguration")
    "Filter_EvaluationRunMode"=@("Get-GLUEDataQualityResultList","Get-GLUEDataQualityResultsV2List")
    "Filter_Status"=@("Get-GLUEMLTaskRunList","Get-GLUEMLTransformIdentifier","Get-GLUEMLTransformList")
    "Filter_TaskRunType"=@("Get-GLUEMLTaskRunList")
    "Filter_TransformType"=@("Get-GLUEMLTransformIdentifier","Get-GLUEMLTransformList")
    "FilterClause_AttributeFilter_Comparator"=@("Search-GLUEAsset")
    "FunctionType"=@("Get-GLUEUserDefinedFunctionList")
    "IcebergConfiguration_Strategy"=@("New-GLUETableOptimizer","Update-GLUETableOptimizer")
    "IcebergInput_MetadataOperation"=@("New-GLUETable")
    "InclusionAnnotation"=@("Write-GLUEDataQualityProfileAnnotation")
    "IntegrationType"=@("Register-GLUEConnectionType")
    "JobBookmarksEncryption_JobBookmarksEncryptionMode"=@("New-GLUESecurityConfiguration")
    "JobMode"=@("New-GLUEJob")
    "Language"=@("Get-GLUEPlan","New-GLUEScript")
    "Level"=@("Get-GLUEDataQualityEvaluationConfigList","New-GLUEDataQualityEvaluationConfig")
    "Lineage_S3TablesExport"=@("Write-GLUEDataCatalogExportConfiguration")
    "LineageConfiguration_CrawlerLineageSetting"=@("New-GLUECrawler","Update-GLUECrawler")
    "ManagedRulesetName"=@("New-GLUEDataQualityEvaluationConfig","Update-GLUEDataQualityEvaluationConfig")
    "MlUserDataEncryption_MlUserDataEncryptionMode"=@("New-GLUEMLTransform")
    "Mode"=@("Write-GLUECatalogDiscovery")
    "OAuth2Properties_OAuth2GrantType"=@("Test-GLUEConnection")
    "Parameters_TransformType"=@("New-GLUEMLTransform","Update-GLUEMLTransform")
    "PolicyExistsCondition"=@("Set-GLUEResourcePolicy")
    "Provider"=@("Update-GLUEJobFromSourceControl","Update-GLUESourceControlFromJob")
    "RecommendationMode"=@("Start-GLUEDataQualityRuleRecommendationRun")
    "RecrawlPolicy_RecrawlBehavior"=@("New-GLUECrawler","Update-GLUECrawler")
    "ResourceShareType"=@("Find-GLUETable","Get-GLUEDatabaseList","Get-GLUETableList")
    "ResourceType"=@("Get-GLUEDashboardUrl")
    "RestConfiguration_GlobalSourceConfiguration_FilterConfiguration_FilterMode"=@("Register-GLUEConnectionType")
    "RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_CursorConfiguration_LimitParameter_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_CursorConfiguration_NextPage_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_OffsetConfiguration_LimitParameter_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_GlobalSourceConfiguration_PaginationConfiguration_OffsetConfiguration_OffsetParameter_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_GlobalSourceConfiguration_RequestMethod"=@("Register-GLUEConnectionType")
    "RestConfiguration_ValidationEndpointConfiguration_FilterConfiguration_FilterMode"=@("Register-GLUEConnectionType")
    "RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_CursorConfiguration_LimitParameter_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_CursorConfiguration_NextPage_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_OffsetConfiguration_LimitParameter_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_ValidationEndpointConfiguration_PaginationConfiguration_OffsetConfiguration_OffsetParameter_PropertyLocation"=@("Register-GLUEConnectionType")
    "RestConfiguration_ValidationEndpointConfiguration_RequestMethod"=@("Register-GLUEConnectionType")
    "RunConfiguration_ObservationMode"=@("Publish-GLUEDataQualityResultV2")
    "RunConfiguration_ObservationsEnabled"=@("Publish-GLUEDataQualityResultV2")
    "Schema_Type"=@("New-GLUETable")
    "SchemaDiffType"=@("Get-GLUESchemaVersionsDiff")
    "SessionType"=@("New-GLUESession")
    "Sort_Column"=@("Get-GLUEMLTaskRunList","Get-GLUEMLTransformIdentifier","Get-GLUEMLTransformList")
    "Sort_Order"=@("Search-GLUEAsset")
    "Sort_SortDirection"=@("Get-GLUEMLTaskRunList","Get-GLUEMLTransformIdentifier","Get-GLUEMLTransformList")
    "SourceControlDetails_AuthStrategy"=@("New-GLUEJob")
    "SourceControlDetails_Provider"=@("New-GLUEJob")
    "SupportedDialect_Dialect"=@("Get-GLUEUnfilteredTableMetadata")
    "TargetTableConfig_UnnestSpec"=@("New-GLUEIntegrationTableProperty","Update-GLUEIntegrationTableProperty")
    "Telemetry_Engine"=@("Publish-GLUEDataQualityResultV2")
    "TestConnectionInput_AuthenticationConfiguration_CredentialBrokerProperties_OAuth2GrantType"=@("Test-GLUEConnection")
    "TestConnectionInput_ConnectionType"=@("Test-GLUEConnection")
    "Type"=@("Get-GLUETableOptimizer","Get-GLUETableOptimizerRunList","New-GLUETableOptimizer","New-GLUETrigger","Remove-GLUETableOptimizer","Update-GLUETableOptimizer")
    "UpgradeConsent"=@("Start-GLUEJobUpgradeAnalysis")
    "ViewUpdateAction"=@("Update-GLUETable")
    "WorkerType"=@("New-GLUEDevEndpoint","New-GLUEJob","New-GLUEMLTransform","New-GLUESession","Start-GLUEJobRun","Update-GLUEMLTransform")
}

_awsArgumentCompleterRegistration $GLUE_Completers $GLUE_map

$GLUE_SelectCompleters = {
    param($commandName, $parameterName, $wordToComplete, $commandAst, $fakeBoundParameter)

    $cmdletType = Invoke-Expression "[Amazon.PowerShell.Cmdlets.GLUE.$($commandName.Replace('-', ''))Cmdlet]"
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

$GLUE_SelectMap = @{
    "Select"=@("Add-GLUEGlossaryTerm",
               "New-GLUEPartitionBatch",
               "Remove-GLUEConnectionBatch",
               "Remove-GLUEPartitionBatch",
               "Remove-GLUETableBatch",
               "Remove-GLUETableVersionBatch",
               "Get-GLUEBlueprintBatch",
               "Get-GLUECrawlerBatch",
               "Get-GLUEGetCustomEntityType",
               "Get-GLUEDataQualityResultBatch",
               "Get-GLUEDataQualityResultV2Batch",
               "Get-GLUEDataQualityRulesetEvaluationRunBatch",
               "Get-GLUEDevEndpointBatch",
               "Get-GLUEIterableFormBatch",
               "Get-GLUEJobBatch",
               "Get-GLUEPartitionBatch",
               "Get-GLUETableOptimizerBatch",
               "Get-GLUETriggerBatch",
               "Get-GLUEWorkflowBatch",
               "Set-GLUEBatchDataQualityStatisticAnnotation",
               "Stop-GLUEJobRunBatch",
               "Update-GLUEPartitionBatch",
               "Stop-GLUEDataQualityRuleRecommendationRun",
               "Stop-GLUEDataQualityRulesetEvaluationRun",
               "Stop-GLUEMLTaskRun",
               "Stop-GLUEStatement",
               "Get-GLUESchemaVersionValidity",
               "New-GLUEBlueprint",
               "New-GLUECatalog",
               "New-GLUEClassifier",
               "New-GLUEColumnStatisticsTaskSetting",
               "New-GLUEConnection",
               "New-GLUECrawler",
               "New-GLUECustomEntityType",
               "New-GLUEDatabase",
               "New-GLUEDataQualityEvaluationConfig",
               "New-GLUEDataQualityRuleset",
               "New-GLUEDevEndpoint",
               "New-GLUEGlossary",
               "New-GLUEGlossaryTerm",
               "New-GLUEGlueIdentityCenterConfiguration",
               "New-GLUEIntegration",
               "New-GLUEIntegrationResourceProperty",
               "New-GLUEIntegrationTableProperty",
               "New-GLUEJob",
               "New-GLUEMLTransform",
               "New-GLUEPartition",
               "New-GLUEPartitionIndex",
               "New-GLUERegistry",
               "New-GLUESchema",
               "New-GLUEScript",
               "New-GLUESecurityConfiguration",
               "New-GLUESession",
               "New-GLUETable",
               "New-GLUETableOptimizer",
               "New-GLUETrigger",
               "New-GLUEUsageProfile",
               "New-GLUEUserDefinedFunction",
               "New-GLUEWorkflow",
               "Remove-GLUEAsset",
               "Remove-GLUEAttachment",
               "Remove-GLUEBlueprint",
               "Remove-GLUECatalog",
               "Remove-GLUEClassifier",
               "Remove-GLUEColumnStatisticsForPartition",
               "Remove-GLUEColumnStatisticsForTable",
               "Remove-GLUEColumnStatisticsTaskSetting",
               "Remove-GLUEConnection",
               "Remove-GLUEConnectionType",
               "Remove-GLUECrawler",
               "Remove-GLUECustomEntityType",
               "Remove-GLUEDatabase",
               "Remove-GLUEDataQualityEvaluationConfig",
               "Remove-GLUEDataQualityRuleset",
               "Remove-GLUEDevEndpoint",
               "Remove-GLUEFormType",
               "Remove-GLUEGlossary",
               "Remove-GLUEGlossaryTerm",
               "Remove-GLUEGlueIdentityCenterConfiguration",
               "Remove-GLUEIntegration",
               "Remove-GLUEIntegrationResourceProperty",
               "Remove-GLUEIntegrationTableProperty",
               "Remove-GLUEJob",
               "Remove-GLUEMLTransform",
               "Remove-GLUEPartition",
               "Remove-GLUEPartitionIndex",
               "Remove-GLUERegistry",
               "Remove-GLUEResourcePolicy",
               "Remove-GLUESchema",
               "Remove-GLUESchemaVersion",
               "Remove-GLUESecurityConfiguration",
               "Remove-GLUESession",
               "Remove-GLUETable",
               "Remove-GLUETableOptimizer",
               "Remove-GLUETableVersion",
               "Remove-GLUETrigger",
               "Remove-GLUEUsageProfile",
               "Remove-GLUEUserDefinedFunction",
               "Remove-GLUEWorkflow",
               "Get-GLUEConnectionType",
               "Get-GLUEEntity",
               "Get-GLUEInboundIntegration",
               "Get-GLUEIntegration",
               "Unregister-GLUEGlossaryTerm",
               "Get-GLUEAsset",
               "Get-GLUEAssetType",
               "Get-GLUEBlueprint",
               "Get-GLUEBlueprintRun",
               "Get-GLUEBlueprintRunList",
               "Get-GLUECatalog",
               "Get-GLUECatalogDiscovery",
               "Get-GLUECatalogImportStatus",
               "Get-GLUECatalogList",
               "Get-GLUEClassifier",
               "Get-GLUEClassifierList",
               "Get-GLUEColumnStatisticsForPartition",
               "Get-GLUEColumnStatisticsForTable",
               "Get-GLUEColumnStatisticsTaskRun",
               "Get-GLUEColumnStatisticsTaskList",
               "Get-GLUEColumnStatisticsTaskSetting",
               "Get-GLUEConnection",
               "Get-GLUEConnectionList",
               "Get-GLUECrawler",
               "Get-GLUECrawlerMetricList",
               "Get-GLUECrawlerList",
               "Get-GLUECustomEntityType",
               "Get-GLUEDashboardUrl",
               "Get-GLUEDatabase",
               "Get-GLUEDatabaseList",
               "Get-GLUEDataCatalogEncryptionSetting",
               "Get-GLUEDataCatalogExportConfiguration",
               "Get-GLUEDataflowGraph",
               "Get-GLUEDataQualityEvaluationConfig",
               "Get-GLUEDataQualityModel",
               "Get-GLUEDataQualityModelResult",
               "Get-GLUEDataQualityResult",
               "Get-GLUEDataQualityResultV2",
               "Get-GLUEDataQualityRuleRecommendationRun",
               "Get-GLUEDataQualityRuleset",
               "Get-GLUEDataQualityRulesetEvaluationRun",
               "Get-GLUEDevEndpoint",
               "Get-GLUEDevEndpointList",
               "Get-GLUEEntityRecord",
               "Get-GLUEFormType",
               "Get-GLUEGlossary",
               "Get-GLUEGlossaryTerm",
               "Get-GLUEGlueIdentityCenterConfiguration",
               "Get-GLUEIntegrationResourceProperty",
               "Get-GLUEIntegrationTableProperty",
               "Get-GLUEJob",
               "Get-GLUEJobBookmark",
               "Get-GLUEJobRun",
               "Get-GLUEJobRunList",
               "Get-GLUEJobList",
               "Get-GLUEJobUpgradeAnalysis",
               "Get-GLUELineageNode",
               "Get-GLUEMapping",
               "Get-GLUEMaterializedViewRefreshTaskRun",
               "Get-GLUEMLTaskRun",
               "Get-GLUEMLTaskRunList",
               "Get-GLUEMLTransform",
               "Get-GLUEMLTransformList",
               "Get-GLUEPartition",
               "Get-GLUEPartitionIndex",
               "Get-GLUEPartitionList",
               "Get-GLUEPlan",
               "Get-GLUERegistry",
               "Get-GLUEGluePolicyList",
               "Get-GLUEResourcePolicy",
               "Get-GLUESchema",
               "Get-GLUESchemaByDefinition",
               "Get-GLUESchemaVersion",
               "Get-GLUESchemaVersionsDiff",
               "Get-GLUESecurityConfiguration",
               "Get-GLUESecurityConfigurationList",
               "Get-GLUESession",
               "Get-GLUESessionEndpoint",
               "Get-GLUEStatement",
               "Get-GLUESystemLogsForJobRun",
               "Get-GLUESystemLogsForSession",
               "Get-GLUESystemTable",
               "Get-GLUETable",
               "Get-GLUETableOptimizer",
               "Get-GLUETableList",
               "Get-GLUETableVersion",
               "Get-GLUETableVersionList",
               "Get-GLUETag",
               "Get-GLUETrigger",
               "Get-GLUETriggerList",
               "Get-GLUEUnfilteredPartitionMetadata",
               "Get-GLUEUnfilteredPartitionsMetadata",
               "Get-GLUEUnfilteredTableMetadata",
               "Get-GLUEUsageProfile",
               "Get-GLUEUserDefinedFunction",
               "Get-GLUEUserDefinedFunctionList",
               "Get-GLUEWorkflow",
               "Get-GLUEWorkflowRun",
               "Get-GLUEWorkflowRunProperty",
               "Get-GLUEWorkflowRunList",
               "Import-GLUECatalog",
               "Get-GLUEAssetTypeList",
               "Get-GLUEBlueprintList",
               "Get-GLUEColumnStatisticsTaskRunList",
               "Get-GLUEConnectionTypeList",
               "Get-GLUECrawlerNameList",
               "Get-GLUECrawlList",
               "Get-GLUECustomEntityTypeList",
               "Get-GLUEDataQualityEvaluationConfigList",
               "Get-GLUEDataQualityResultList",
               "Get-GLUEDataQualityResultsV2List",
               "Get-GLUEDataQualityRuleRecommendationRunList",
               "Get-GLUEDataQualityRulesetEvaluationRunList",
               "Get-GLUEDataQualityRulesetList",
               "Get-GLUEDataQualityStatisticAnnotationList",
               "Get-GLUEDataQualityStatisticList",
               "Get-GLUEDevEndpointNameList",
               "Get-GLUEEntityList",
               "Get-GLUEFormTypeList",
               "Get-GLUEGlossaryList",
               "Get-GLUEGlossaryTermList",
               "Get-GLUEIntegrationResourcePropertyList",
               "Get-GLUEIntegrationTablePropertyList",
               "Get-GLUEIterableFormList",
               "Get-GLUEJobNameList",
               "Get-GLUEMaterializedViewRefreshTaskRunList",
               "Get-GLUEMLTransformIdentifier",
               "Get-GLUERegistryList",
               "Get-GLUESchemaList",
               "Get-GLUESchemaVersionList",
               "Get-GLUESessionList",
               "Get-GLUEStatementList",
               "Get-GLUETableOptimizerRunList",
               "Get-GLUETriggerNameList",
               "Get-GLUEUsageProfileList",
               "Get-GLUEWorkflowList",
               "Edit-GLUEIntegration",
               "Send-GLUELineageEvent",
               "Publish-GLUEDataQualityResultV2",
               "Write-GLUEAsset",
               "Write-GLUEAttachment",
               "Write-GLUECatalogDiscovery",
               "Set-GLUEDataCatalogEncryptionSetting",
               "Write-GLUEDataCatalogExportConfiguration",
               "Write-GLUEDataQualityProfileAnnotation",
               "Write-GLUEFormType",
               "Set-GLUEResourcePolicy",
               "Write-GLUESchemaVersionMetadata",
               "Write-GLUEWorkflowRunProperty",
               "Find-GLUESchemaVersionMetadata",
               "Register-GLUEConnectionType",
               "Register-GLUESchemaVersion",
               "Remove-GLUESchemaVersionMetadata",
               "Reset-GLUEJobBookmark",
               "Resume-GLUEWorkflowRun",
               "Invoke-GLUEStatement",
               "Search-GLUEAsset",
               "Find-GLUETable",
               "Start-GLUEBlueprintRun",
               "Start-GLUEColumnStatisticsTaskRun",
               "Start-GLUEColumnStatisticsTaskRunSchedule",
               "Start-GLUECrawler",
               "Start-GLUECrawlerSchedule",
               "Start-GLUEDataQualityRuleRecommendationRun",
               "Start-GLUEDataQualityRulesetEvaluationRun",
               "Start-GLUEExportLabelsTaskRun",
               "Start-GLUEImportLabelsTaskRun",
               "Start-GLUEJobRun",
               "Start-GLUEJobUpgradeAnalysis",
               "Start-GLUEMaterializedViewRefreshTaskRun",
               "Start-GLUEMLEvaluationTaskRun",
               "Start-GLUEMLLabelingSetGenerationTaskRun",
               "Start-GLUETrigger",
               "Start-GLUEWorkflowRun",
               "Stop-GLUEColumnStatisticsTaskRun",
               "Stop-GLUEColumnStatisticsTaskRunSchedule",
               "Stop-GLUECrawler",
               "Stop-GLUECrawlerSchedule",
               "Stop-GLUEJobUpgradeAnalysis",
               "Stop-GLUEMaterializedViewRefreshTaskRun",
               "Stop-GLUESession",
               "Stop-GLUETrigger",
               "Stop-GLUEWorkflowRun",
               "Add-GLUEResourceTag",
               "Test-GLUEConnection",
               "Remove-GLUEResourceTag",
               "Update-GLUEAsset",
               "Update-GLUEBlueprint",
               "Update-GLUECatalog",
               "Update-GLUEClassifier",
               "Update-GLUEColumnStatisticsForPartition",
               "Update-GLUEColumnStatisticsForTable",
               "Update-GLUEColumnStatisticsTaskSetting",
               "Update-GLUEConnection",
               "Update-GLUECrawler",
               "Update-GLUECrawlerSchedule",
               "Update-GLUEDatabase",
               "Update-GLUEDataQualityEvaluationConfig",
               "Update-GLUEDataQualityRuleset",
               "Update-GLUEDevEndpoint",
               "Update-GLUEGlossary",
               "Update-GLUEGlossaryTerm",
               "Update-GLUEGlueIdentityCenterConfiguration",
               "Update-GLUEIntegrationResourceProperty",
               "Update-GLUEIntegrationTableProperty",
               "Update-GLUEJob",
               "Update-GLUEJobFromSourceControl",
               "Update-GLUEMLTransform",
               "Update-GLUEPartition",
               "Update-GLUERegistry",
               "Update-GLUESchema",
               "Update-GLUESourceControlFromJob",
               "Update-GLUESystemTable",
               "Update-GLUETable",
               "Update-GLUETableOptimizer",
               "Update-GLUETrigger",
               "Update-GLUEUsageProfile",
               "Update-GLUEUserDefinedFunction",
               "Update-GLUEWorkflow")
}

_awsArgumentCompleterRegistration $GLUE_SelectCompleters $GLUE_SelectMap

