$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$editorData = 'C:\Program Files\Unity\Hub\Editor\6000.4.4f1\Editor\Data'
$logRoot = Join-Path $projectRoot 'Logs'
New-Item -ItemType Directory -Path $logRoot -Force | Out-Null
$compiler = Join-Path $editorData 'DotNetSdkRoslyn\csc.dll'
$runtime = Join-Path $editorData 'NetCoreRuntime\dotnet.exe'
$compilerArgs = @('/nologo', '/target:library', '/nostdlib+', '/langversion:latest', ('/out:"' + (Join-Path $logRoot 'Harbour.SourceCheck.dll') + '"'))
$references = @()
$references += Get-ChildItem (Join-Path $editorData 'NetStandard\ref\2.1.0') -Filter '*.dll'
$references += Get-ChildItem (Join-Path $editorData 'Managed\UnityEngine') -Filter '*.dll'
foreach ($reference in $references) { $compilerArgs += '/reference:"' + $reference.FullName + '"' }
foreach ($sourceFile in Get-ChildItem (Join-Path $projectRoot 'Assets') -Recurse -Filter '*.cs') { $compilerArgs += '"' + $sourceFile.FullName + '"' }
$responsePath = Join-Path $logRoot 'source-check.rsp'
$compilerArgs | Set-Content -LiteralPath $responsePath -Encoding UTF8
& $runtime $compiler ('@' + $responsePath) 2>&1 | Tee-Object -FilePath (Join-Path $logRoot 'source-check.log')
if ($LASTEXITCODE -ne 0) { throw 'Source compilation failed.' }
Write-Output 'All runtime and editor C# sources compiled against the installed Unity API.'

$testArgs = @('/nologo', '/target:exe', '/nostdlib+', ('/out:"' + (Join-Path $logRoot 'StoryChecks.exe') + '"'))
foreach ($refName in @('mscorlib.dll','System.dll','System.Core.dll')) {
    $testArgs += '/reference:"' + (Join-Path $editorData ('UnityReferenceAssemblies\unity-4.8-api\' + $refName)) + '"'
}
$testArgs += '"' + (Join-Path $projectRoot 'Assets\Scripts\CaseState.cs') + '"'
$testArgs += '"' + (Join-Path $projectRoot 'Tools\StoryChecks.cs') + '"'
$testPath = Join-Path $logRoot 'story-check.rsp'
$testArgs | Set-Content -LiteralPath $testPath -Encoding UTF8
& $runtime $compiler ('@' + $testPath)
if ($LASTEXITCODE -ne 0) { throw 'Story checks failed to compile.' }
& (Join-Path $logRoot 'StoryChecks.exe') | Tee-Object -FilePath (Join-Path $logRoot 'story-check.log')
if ($LASTEXITCODE -ne 0) { throw 'Story checks failed.' }
