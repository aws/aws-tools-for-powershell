BeforeAll {
    . (Join-Path (Join-Path (Get-Location) "Include") "TestIncludes.ps1")

    # A local STS endpoint that answers AssumeRole and GetCallerIdentity and counts the calls, so the tests
    # never call AWS.
    if (-not ('ProfileCredentialsCacheTests.StsStub' -as [type])) {
        Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace ProfileCredentialsCacheTests
{
    public class StsStub : IDisposable
    {
        private readonly HttpListener _listener = new HttpListener();
        private int _assumeRoleCalls;
        private int _getCallerIdentityCalls;

        public string Url { get; private set; }
        public int AssumeRoleCalls { get { return _assumeRoleCalls; } }
        public int GetCallerIdentityCalls { get { return _getCallerIdentityCalls; } }

        public StsStub()
        {
            var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();

            Url = "http://localhost:" + port + "/";
            _listener.Prefixes.Add(Url);
            _listener.Start();
            new Thread(Serve) { IsBackground = true }.Start();
        }

        public void Reset()
        {
            Interlocked.Exchange(ref _assumeRoleCalls, 0);
            Interlocked.Exchange(ref _getCallerIdentityCalls, 0);
        }

        private void Serve()
        {
            while (_listener.IsListening)
            {
                HttpListenerContext context;
                try { context = _listener.GetContext(); }
                catch { return; }

                string body;
                using (var reader = new StreamReader(context.Request.InputStream))
                    body = reader.ReadToEnd();

                string xml;
                var authorization = context.Request.Headers["Authorization"] ?? string.Empty;
                if (authorization.Contains("Credential=AKIDREJECTED/"))
                {
                    xml = "<ErrorResponse xmlns=\"https://sts.amazonaws.com/doc/2011-06-15/\"><Error><Type>Sender</Type>"
                        + "<Code>InvalidClientTokenId</Code><Message>The security token included in the request is invalid.</Message>"
                        + "</Error><RequestId>3</RequestId></ErrorResponse>";
                    context.Response.StatusCode = 403;
                }
                else if (body.Contains("Action=AssumeRole&") || body.EndsWith("Action=AssumeRole"))
                {
                    Interlocked.Increment(ref _assumeRoleCalls);
                    xml = "<AssumeRoleResponse xmlns=\"https://sts.amazonaws.com/doc/2011-06-15/\"><AssumeRoleResult>"
                        + "<Credentials><AccessKeyId>ASIAEXAMPLE</AccessKeyId><SecretAccessKey>secret</SecretAccessKey>"
                        + "<SessionToken>token</SessionToken><Expiration>" + DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-ddTHH:mm:ssZ") + "</Expiration></Credentials>"
                        + "<AssumedRoleUser><Arn>arn:aws:sts::123456789012:assumed-role/Example/session</Arn><AssumedRoleId>AROAEXAMPLE:session</AssumedRoleId></AssumedRoleUser>"
                        + "</AssumeRoleResult><ResponseMetadata><RequestId>1</RequestId></ResponseMetadata></AssumeRoleResponse>";
                }
                else
                {
                    Interlocked.Increment(ref _getCallerIdentityCalls);
                    xml = "<GetCallerIdentityResponse xmlns=\"https://sts.amazonaws.com/doc/2011-06-15/\"><GetCallerIdentityResult>"
                        + "<Arn>arn:aws:sts::123456789012:assumed-role/Example/session</Arn><UserId>AROAEXAMPLE:session</UserId><Account>123456789012</Account>"
                        + "</GetCallerIdentityResult><ResponseMetadata><RequestId>2</RequestId></ResponseMetadata></GetCallerIdentityResponse>";
                }

                var bytes = Encoding.UTF8.GetBytes(xml);
                context.Response.ContentType = "text/xml";
                context.Response.ContentLength64 = bytes.Length;
                context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                context.Response.Close();
            }
        }

        public void Dispose()
        {
            _listener.Close();
        }
    }
}
'@
    }

    $stub = New-Object ProfileCredentialsCacheTests.StsStub
    $originalStsEndpoint = $env:AWS_ENDPOINT_URL_STS
    $env:AWS_ENDPOINT_URL_STS = $stub.Url

    $tempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("pcc-" + [guid]::NewGuid().ToString("N"))
    New-Item -ItemType Directory -Path $tempDir | Out-Null
    $profileLocation = Join-Path $tempDir "credentials"

    function Write-ProfileFile {
        Set-Content -Path $profileLocation -Value @"
[base]
aws_access_key_id = AKIDEXAMPLE
aws_secret_access_key = secret

[rejected]
aws_access_key_id = AKIDREJECTED
aws_secret_access_key = secret

[role]
role_arn = arn:aws:iam::123456789012:role/Example
source_profile = base

[login]
login_session = arn:aws:iam::123456789012:user/pcc-$([guid]::NewGuid().ToString("N"))

[sso]
sso_start_url = https://pcc-$([guid]::NewGuid().ToString("N")).awsapps.com/start
sso_region = us-east-1
sso_account_id = 123456789012
sso_role_name = ReadOnly
"@
    }

    function Invoke-RoleCall {
        Get-STSCallerIdentity -ProfileName role -ProfileLocation $profileLocation -Region us-east-1 | Out-Null
    }
}

AfterAll {
    $env:AWS_ENDPOINT_URL_STS = $originalStsEndpoint
    $stub.Dispose()
    Clear-AWSCredential
    Remove-Item -Path $tempDir -Recurse -Force -ErrorAction SilentlyContinue
}

Describe -Tag "Smoke" "ProfileCredentialsCache" {

    BeforeEach {
        Write-ProfileFile
        Clear-AWSCredential
        $stub.Reset()
    }

    It "reuses the assumed role credentials across cmdlets that use the same -ProfileName" {
        Invoke-RoleCall
        Invoke-RoleCall
        Invoke-RoleCall

        $stub.GetCallerIdentityCalls | Should -Be 3
        $stub.AssumeRoleCalls | Should -Be 1
    }

    It "finds the cached credentials when cmdlets run in a child scope" {
        & { Invoke-RoleCall }
        & { & { Invoke-RoleCall } }

        $stub.AssumeRoleCalls | Should -Be 1
    }

    It "resolves the profile again after the profile file changes" {
        Invoke-RoleCall
        Add-Content -Path $profileLocation -Value "# edited"
        (Get-Item $profileLocation).LastWriteTimeUtc = [DateTime]::UtcNow.AddMinutes(1)
        Invoke-RoleCall

        $stub.AssumeRoleCalls | Should -Be 2
    }

    It "resolves the profile again after Clear-AWSCredential" {
        Invoke-RoleCall
        Clear-AWSCredential
        Invoke-RoleCall

        $stub.AssumeRoleCalls | Should -Be 2
    }

    It "doesn't share the cache with another runspace" {
        Invoke-RoleCall

        $module = Get-Module AWSPowerShell.NetCore
        $modulePath = Join-Path $module.ModuleBase ($module.Name + ".psd1")
        $ps = [powershell]::Create()
        try {
            $ps.AddScript({
                param($modulePath, $profileLocation)
                Import-Module $modulePath
                Get-STSCallerIdentity -ProfileName role -ProfileLocation $profileLocation -Region us-east-1 | Out-Null
                Get-STSCallerIdentity -ProfileName role -ProfileLocation $profileLocation -Region us-east-1 | Out-Null
            }).AddArgument($modulePath).AddArgument($profileLocation) | Out-Null
            $ps.Invoke() | Out-Null
            $ps.Streams.Error | Should -BeNullOrEmpty
        }
        finally {
            $ps.Dispose()
        }

        $stub.AssumeRoleCalls | Should -Be 2
    }

    It "doesn't cache credentials returned by Get-AWSCredential" {
        $first = Get-AWSCredential -ProfileName role -ProfileLocation $profileLocation
        $second = Get-AWSCredential -ProfileName role -ProfileLocation $profileLocation

        [object]::ReferenceEquals($first, $second) | Should -BeFalse
    }
}

Describe -Tag "Smoke" "CredentialRemediationHint" {

    BeforeEach {
        Write-ProfileFile
    }

    It "tells the user to run Invoke-AWSLogin when a Login profile has no sign-in" {
        { Get-STSCallerIdentity -ProfileName login -ProfileLocation $profileLocation -Region us-east-1 } |
            Should -Throw "*Run Invoke-AWSLogin -ProfileName login to sign in again.*"
    }

    It "keeps the SDK exception as the error's inner exception" {
        $errorRecord = $null
        try {
            Get-STSCallerIdentity -ProfileName login -ProfileLocation $profileLocation -Region us-east-1
        }
        catch {
            $errorRecord = $_
        }

        $errorRecord | Should -Not -BeNullOrEmpty
        $errorRecord.Exception.InnerException | Should -BeOfType ([Amazon.Runtime.AmazonNonRecoverableCredentialsException])
        $errorRecord.FullyQualifiedErrorId | Should -BeLike "Amazon.Runtime.AmazonNonRecoverableCredentialsException*"
    }

    It "keeps the guided IAM Identity Center error for a profile with no cached sign-in" {
        # The cmdlet no longer reads the token cache itself, but the error it raises is the one it raised
        # before: same exception type, message and error id, so scripts that match on it still work.
        $errorRecord = $null
        try {
            Get-STSCallerIdentity -ProfileName sso -ProfileLocation $profileLocation -Region us-east-1
        }
        catch {
            $errorRecord = $_
        }

        $errorRecord | Should -Not -BeNullOrEmpty
        $errorRecord.Exception | Should -BeOfType ([System.UnauthorizedAccessException])
        $errorRecord.Exception.Message | Should -Be "SSO Token has expired. Please login by running Invoke-AWSSSOLogin."
        $errorRecord.FullyQualifiedErrorId | Should -BeLike "UnauthorizedAccessException*"
    }

    It "keeps the SDK's sign-in error as the inner exception of the IAM Identity Center error" {
        # The detail the SDK reports isn't lost: it's the inner exception of the guided error.
        $errorRecord = $null
        try {
            Get-STSCallerIdentity -ProfileName sso -ProfileLocation $profileLocation -Region us-east-1
        }
        catch {
            $errorRecord = $_
        }

        $errorRecord | Should -Not -BeNullOrEmpty
        $inner = $errorRecord.Exception.InnerException
        while ($inner -and -not ($inner -is [Amazon.Runtime.AmazonNonRecoverableCredentialsException])) {
            $inner = $inner.InnerException
        }
        $inner | Should -Not -BeNullOrEmpty
    }

    It "adds no hint to errors from static keys" {
        $errorRecord = $null
        try {
            Get-STSCallerIdentity -ProfileName rejected -ProfileLocation $profileLocation -Region us-east-1
        }
        catch {
            $errorRecord = $_
        }

        $errorRecord | Should -Not -BeNullOrEmpty
        $errorRecord.Exception.Message | Should -Be "The security token included in the request is invalid."
    }
}
