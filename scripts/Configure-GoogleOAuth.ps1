$ErrorActionPreference = 'Stop'

$projectPath = Resolve-Path (Join-Path $PSScriptRoot '..')
[xml]$project = Get-Content -Raw (Join-Path $projectPath 'Paintball.csproj')
$secretsId = $project.Project.PropertyGroup.UserSecretsId
if ([string]::IsNullOrWhiteSpace($secretsId)) { throw 'Paintball.csproj is missing UserSecretsId.' }

$clientId = (Read-Host 'Google OAuth Client ID').Trim()
if ($clientId -notmatch '\.apps\.googleusercontent\.com$') { throw 'That does not look like a Google OAuth Client ID.' }
Write-Host 'Enter the OAuth Client Secret from Google Cloud. It will not be printed.'
$secureSecret = Read-Host 'Google OAuth Client Secret' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureSecret)
try {
    $clientSecret = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr).Trim()
    if ([string]::IsNullOrWhiteSpace($clientSecret)) { throw 'Client Secret is empty. No settings were saved.' }

    $secretsDirectory = Join-Path $env:APPDATA "Microsoft\UserSecrets\$secretsId"
    $secretsFile = Join-Path $secretsDirectory 'secrets.json'
    New-Item -ItemType Directory -Force $secretsDirectory | Out-Null
    $settings = [ordered]@{}
    if (Test-Path -LiteralPath $secretsFile) {
        $existing = Get-Content -Raw -LiteralPath $secretsFile | ConvertFrom-Json
        foreach ($property in $existing.PSObject.Properties) { $settings[$property.Name] = $property.Value }
    }
    $settings['GoogleOAuth:ClientId'] = $clientId
    $settings['GoogleOAuth:ClientSecret'] = $clientSecret
    $settings['GoogleOAuth:RedirectUri'] = 'http://localhost:5171/GmailOAuth/Callback'
    [IO.File]::WriteAllText($secretsFile, (ConvertTo-Json -InputObject $settings -Depth 10), [Text.UTF8Encoding]::new($false))
    Write-Host 'OAuth settings saved to this Windows user profile. No secret was printed.'
}
finally {
    if ($ptr -ne [IntPtr]::Zero) { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
    $clientSecret = $null
}
