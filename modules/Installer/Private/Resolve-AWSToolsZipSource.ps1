<#
.Synopsis
    Resolves the source for CloudFront-hosted zip files.

.Description
    Either uses a local zip file path or downloads the zip file from CloudFront
    to a temporary location. Supports both AWS.Tools and AWS.Tools.Installer.
    A local zip file is copied into TempDir and the copy is validated and returned,
    so later changes to the source file do not affect what is installed.

.Parameter Name
    Specifies which zip file to resolve. Valid values are 'AWS.Tools' or 'AWS.Tools.Installer'.
    Defaults to 'AWS.Tools' for backward compatibility.

.Parameter Version
    Specific version to download. If not specified, downloads latest.

.Parameter SourceZipPath
    Path to local zip file. If specified, the file is copied into TempDir, the copy is
    validated, and the path of the copy is returned.

.Parameter TempDir
    Temporary directory for downloading zip file, or for the copy of the local zip file.

.Parameter Timeout
    Network operation timeout in seconds.

.Parameter SkipIntegrityCheck
    Switch that bypasses SHA512 validation when specified. By default, SHA512 validation is performed
    to ensure the integrity of downloaded files.

.Parameter SourceHashPath
    Local path to SHA512 hash file. When provided, uses this file for validation instead of downloading
    the hash file from the remote server.
#>
function Resolve-AWSToolsZipSource {
    [CmdletBinding()]
    param(
        [Parameter()]
        [ValidateSet('AWS.Tools', 'AWS.Tools.Installer')]
        [string]
        $Name = 'AWS.Tools',
        
        [Parameter()]
        [object]$Version,
        
        [Parameter()]
        [string]$SourceZipPath,
        
        [Parameter(Mandatory)]
        [string]$TempDir,
        
        [Parameter()]
        [int]$Timeout = $script:Config.network.DefaultTimeout,
        
        [Parameter()]
        [switch]
        $SkipIntegrityCheck,
        
        [Parameter()]
        [string]
        $SourceHashPath
    )
    
    Begin {
        Write-Debug ("[$($MyInvocation.MyCommand)] Begin - Name=$Name Version=$Version " +
            "SourceZipPath=$SourceZipPath TempDir=$TempDir Timeout=$Timeout")
    }

    Process {
        # Get module configuration from general.psd1
        $moduleConfig = $script:Config.general.Modules[$Name]
        if (-not $moduleConfig) {
            $PSCmdlet.ThrowTerminatingError(
                [System.Management.Automation.ErrorRecord]::new(
                    ([System.InvalidOperationException]"Configuration not found for module type: $Name"),
                    'ModuleConfigNotFound',
                    [System.Management.Automation.ErrorCategory]::InvalidOperation,
                    $Name
                )
            )
        }
        
        if ($SourceZipPath) {
            Test-ParameterValidation -Path $SourceZipPath -PathMustExist -Timeout $Timeout
            
            if ([System.IO.Path]::GetExtension($SourceZipPath) -ne '.zip') {
                $PSCmdlet.ThrowTerminatingError(
                    [System.Management.Automation.ErrorRecord]::new(
                        ([System.ArgumentException]"SourceZipPath must be a .zip file: $SourceZipPath"),
                        'InvalidZipExtension',
                        [System.Management.Automation.ErrorCategory]::InvalidArgument,
                        $SourceZipPath
                    )
                )
            }
            
            # Validate that the zip file name matches expected pattern for the module type
            $expectedFileName = $moduleConfig.ZipFileName
            $actualFileName = [System.IO.Path]::GetFileName($SourceZipPath)
            if ($actualFileName -ne $expectedFileName) {
                Write-Warning "Local zip file name '$actualFileName' does not match expected '$expectedFileName' for module type '$Name'"
            }
            
            # SourceHashPath is required for local file validation unless SkipIntegrityCheck is specified
            if (-not $SkipIntegrityCheck -and -not $SourceHashPath) {
                $PSCmdlet.ThrowTerminatingError(
                    [System.Management.Automation.ErrorRecord]::new(
                        ([System.ArgumentException]"SHA512 validation requires -SourceHashPath parameter when using -SourceZipPath. To skip validation, use -SkipIntegrityCheck switch."),
                        'SourceHashPathRequired',
                        [System.Management.Automation.ErrorCategory]::InvalidArgument,
                        $SourceZipPath
                    )
                )
            }
            
            # Copy the source into the private temp directory so that the file that is validated
            # and extracted cannot be changed through the source location afterwards.
            $localZipPath = Join-Path $TempDir ('local-' + $moduleConfig.ZipFileName)
            Write-Verbose "[$($MyInvocation.MyCommand)] Copying local zip file to temporary location: $localZipPath"
            
            $copyError = $null
            try {
                Copy-Item -LiteralPath $SourceZipPath -Destination $localZipPath -Force -ErrorAction Stop
                
                if (-not (Test-Path -LiteralPath $localZipPath -PathType Leaf)) {
                    $copyError = "Copied item is not a file: $localZipPath"
                }
            }
            catch {
                $copyError = $_.Exception.Message
            }
            
            if ($copyError) {
                $PSCmdlet.ThrowTerminatingError(
                    [System.Management.Automation.ErrorRecord]::new(
                        ([System.IO.IOException]"Failed to copy SourceZipPath '$SourceZipPath' to temporary directory: $copyError"),
                        'SourceZipCopyFailed',
                        [System.Management.Automation.ErrorCategory]::ReadError,
                        $SourceZipPath
                    )
                )
            }
            
            # Perform SHA512 integrity validation if not skipped
            if (-not $SkipIntegrityCheck) {
                Write-Verbose "[$($MyInvocation.MyCommand)] Performing SHA512 integrity validation for local zip file"
                
                try {
                    $testIntegrityParams = @{
                        FilePath = $localZipPath
                        SourceHashPath = $SourceHashPath
                    }

                    # Validate file integrity (suppress return value).
                    $null = Test-FileIntegrity @testIntegrityParams

                    Write-Verbose "[$($MyInvocation.MyCommand)] SHA512 integrity validation successful for local zip file"
                }
                catch {
                    # Remove the copy that failed validation
                    Remove-Item -LiteralPath $localZipPath -Force -ErrorAction SilentlyContinue
                    
                    # Rethrow with context
                    $PSCmdlet.ThrowTerminatingError(
                        [System.Management.Automation.ErrorRecord]::new(
                            ([System.Security.SecurityException]"SHA512 integrity validation failed for local zip file: $($_.Exception.Message)"),
                            'IntegrityValidationFailed',
                            [System.Management.Automation.ErrorCategory]::SecurityError,
                            $SourceZipPath
                        )
                    )
                }
            }
            else {
                Write-Verbose "[$($MyInvocation.MyCommand)] Skipping SHA512 integrity validation for local zip file as requested"
            }
            
            return $localZipPath
        }
        
        $zipPath = Join-Path $TempDir $moduleConfig.ZipFileName
        
        $getZipParams = @{
            Name = $Name
            Path = $zipPath
            Timeout = $Timeout
        }
        
        if ($Version) {
            $getZipParams.Version = $Version
        }
        
        if ($PSBoundParameters.ContainsKey('SkipIntegrityCheck')) {
            $getZipParams.SkipIntegrityCheck = $SkipIntegrityCheck
        }
        
        if ($SourceHashPath) {
            $getZipParams.SourceHashPath = $SourceHashPath
        }
        
        # Call Get-AWSToolsZip and ensure it completes successfully (downloads from CloudFront).
        $null = Get-AWSToolsZip @getZipParams
        
        # Verify the zip file exists before returning
        # Use LiteralPath to handle special characters in paths
        if (-not (Test-Path -LiteralPath $zipPath)) {
            $PSCmdlet.ThrowTerminatingError(
                [System.Management.Automation.ErrorRecord]::new(
                    ([System.IO.FileNotFoundException]"Zip file not found at path: $zipPath. Download may have failed."),
                    'ZipFileNotFound',
                    [System.Management.Automation.ErrorCategory]::ObjectNotFound,
                    $zipPath
                )
            )
        }
        
        Write-Verbose "[$($MyInvocation.MyCommand)] Resolved ZIP path: $zipPath"
        return $zipPath
    }

    End {
        Write-Debug "[$($MyInvocation.MyCommand)] End"
    }
}
