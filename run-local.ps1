$ErrorActionPreference = 'Stop'

$dotnetCommand = Get-Command dotnet -ErrorAction SilentlyContinue
$dotnet = if ($dotnetCommand) { $dotnetCommand.Source } else { $null }
if (-not $dotnet) {
    $dotnet = Join-Path $env:LOCALAPPDATA 'Programs\dotnet\dotnet.exe'
    if (-not (Test-Path -LiteralPath $dotnet)) {
        throw 'Install the .NET 10 SDK before running this project.'
    }
}

$env:DOTNET_ROOT = Split-Path -Parent $dotnet
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:DOTNET_WATCH_SUPPRESS_LAUNCH_BROWSER = '1'

Push-Location $PSScriptRoot
try {
    & $dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Tool restore failed.' }

    & $dotnet ef database update --project Pierres/Pierres.csproj --startup-project Pierres/Pierres.csproj
    if ($LASTEXITCODE -ne 0) { throw 'Database migration failed.' }

    & $dotnet watch --project Pierres/Pierres.csproj run --no-launch-profile --urls http://localhost:5090
    if ($LASTEXITCODE -ne 0) { throw 'The app stopped with an error.' }
}
finally {
    Pop-Location
}
