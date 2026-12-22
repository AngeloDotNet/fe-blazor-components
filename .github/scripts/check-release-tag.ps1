# Controlli sul tag di rilascio (docs/adr/0001-pubblicazione-pacchetti.md).
# Il tag arriva da fuori: si confronta e basta, non si esegue né si concatena in altri comandi.
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [AllowEmptyString()]
    [string] $Tag,

    # Riferimento al ramo principale, di cui il commit del tag deve far parte
    [string] $MainRef = 'origin/main',

    [string] $RepositoryPath = '.'
)

$ErrorActionPreference = 'Stop'

function Stop-Release([string] $Reason) {
    "Rilascio rifiutato: $Reason"
    exit 1
}

# [0-9] e \z: niente cifre di altri alfabeti e niente a capo in coda
if ($Tag -cnotmatch '^[0-9]+\.[0-9]+\.[0-9]+\z') {
    Stop-Release 'il tag non ha il formato X.Y.Z.'
}

[xml] $props = Get-Content -Raw -Path (Join-Path $RepositoryPath 'Directory.Build.props')
$version = "$($props.SelectSingleNode('/Project/PropertyGroup/Version').InnerText)".Trim()
if ($Tag -cne $version) {
    Stop-Release "il tag $Tag è diverso dalla versione dichiarata ($version)."
}

& git -C $RepositoryPath merge-base --is-ancestor HEAD $MainRef
if ($LASTEXITCODE -ne 0) {
    Stop-Release "il commit del tag non appartiene a $MainRef."
}

"Tag $Tag valido."
