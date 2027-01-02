# Packs every package whose version is not on nuget.org yet
param(
    [string] $Output = "artifacts/publish",
    # How long to wait for packages of the DvlSql2 repository that were published just now
    [int] $WaitMinutes = 20
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot
$Output = Join-Path $root $Output
if (Test-Path "$Output/*.nupkg") { Remove-Item "$Output/*.nupkg" }
New-Item -ItemType Directory -Force $Output | Out-Null

# The projects reference each other as packages. This lets them find versions that were packed just now.
$env:RestoreAdditionalProjectSources = $Output

function Test-Published([string] $name, [string] $version) {
    try {
        $index = Invoke-RestMethod "https://api.nuget.org/v3-flatcontainer/$($name.ToLower())/index.json"
        return $index.versions -contains $version.ToLower()
    }
    catch {
        # 404 means that the package was never published
        if ([int]$_.Exception.Response.StatusCode -ne 404) { throw }
        return $false
    }
}

function Wait-Dependencies([string] $project) {
    $pattern = 'PackageReference Include="((?:DvlSql|Dvali)[^"]*)" Version="([^"]+)"'
    foreach ($match in [regex]::Matches((Get-Content $project -Raw), $pattern)) {
        $name = $match.Groups[1].Value
        $version = $match.Groups[2].Value
        if (Test-Path "$Output/$name.$version.nupkg") { continue }

        $deadline = (Get-Date).AddMinutes($WaitMinutes)
        while (-not (Test-Published $name $version)) {
            if ((Get-Date) -ge $deadline) { throw "$project needs $name $version, which is not on nuget.org" }
            Write-Host "Waiting for $name $version on nuget.org"
            Start-Sleep -Seconds 30
        }
    }
}

# A package must come after the ones it depends on.
# DvlSql.Orm.Tools.SqlServer is missing on purpose: the tools are published from their own repositories.
$names = "DvlSql.Domain", "Dvali.Orm", "Dvali.Orm.SqlServer", "Dvali.Orm.PostgreSql",
    "Dvali.Orm.SqlServer.Api", "Dvali.Orm.PostgreSql.Api", "Dvali.Orm.Authorization"

foreach ($name in $names) {
    $project = Join-Path $root "$name/$name.csproj"
    $version = "$(dotnet msbuild $project -getProperty:PackageVersion)".Trim()
    if ($LASTEXITCODE -ne 0 -or -not $version) { throw "Could not read the version of $name" }

    if (Test-Published $name $version) {
        Write-Host "$name $version is already published"
        continue
    }

    Wait-Dependencies $project
    Write-Host "Packing $name $version"
    # With GeneratePackageOnBuild, which some projects set, "dotnet pack" does not build
    dotnet pack $project --configuration Release --output $Output -p:GeneratePackageOnBuild=false --nologo --verbosity quiet "-clp:ErrorsOnly"
    if ($LASTEXITCODE -ne 0) { throw "Packing $name failed" }
}
