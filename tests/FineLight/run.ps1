[CmdletBinding()]
param([Parameter(Mandatory = $true)][string]$AssemblyDirectory)
$ErrorActionPreference = 'Stop'
$sourceDirectory = (Resolve-Path -LiteralPath $AssemblyDirectory).Path
$applicationPath = Join-Path $sourceDirectory 'SLD_ALIGN_SW.exe'
if (-not (Test-Path -LiteralPath $applicationPath -PathType Leaf)) { throw "Build output missing: $applicationPath" }
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler -PathType Leaf)) { throw '.NET Framework C# compiler is required.' }
$temporaryRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$testDirectory = Join-Path $temporaryRoot ('qd-fine-light-tests-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $testDirectory | Out-Null
try {
    # 바이너리만 복사한다. 설정·모델·운영 데이터는 임시 테스트에 가져오지 않는다.
    Copy-Item -LiteralPath $applicationPath -Destination $testDirectory
    Get-ChildItem -LiteralPath $sourceDirectory -Filter '*.dll' -File | Copy-Item -Destination $testDirectory
    $references = @('SLD_ALIGN_SW.exe', 'Obj_Enum.dll', 'Obj_Thread.dll') | ForEach-Object { '/reference:"' + (Join-Path $testDirectory $_) + '"' }
    $testExecutable = Join-Path $testDirectory 'FineLightProtocolTests.exe'
    $arguments = @('/nologo', '/target:exe', '/platform:x64', '/reference:System.Windows.Forms.dll', ('/out:"' + $testExecutable + '"')) + $references + @('"' + (Join-Path $PSScriptRoot 'ProtocolTests.cs') + '"')
    $responseFile = Join-Path $testDirectory 'compile.rsp'
    [IO.File]::WriteAllLines($responseFile, $arguments)
    & $compiler ('@' + $responseFile)
    if ($LASTEXITCODE -ne 0) { throw "Test harness compilation failed ($LASTEXITCODE)." }
    Push-Location -LiteralPath $testDirectory
    try {
        & $testExecutable
        if ($LASTEXITCODE -ne 0) { throw "Fine Light regression failed ($LASTEXITCODE)." }
    } finally { Pop-Location }
} finally {
    $resolvedTestDirectory = [IO.Path]::GetFullPath($testDirectory)
    if ($resolvedTestDirectory.StartsWith($temporaryRoot, [StringComparison]::OrdinalIgnoreCase) -and
        [IO.Path]::GetFileName($resolvedTestDirectory).StartsWith('qd-fine-light-tests-')) {
        Remove-Item -LiteralPath $resolvedTestDirectory -Recurse -Force
    } else { throw 'Unexpected temporary cleanup path.' }
}
