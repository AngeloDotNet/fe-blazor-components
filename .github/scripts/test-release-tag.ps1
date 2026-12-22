# Prova check-release-tag.ps1 su un repository usa e getta, con tag validi e ostili.
[CmdletBinding()]
param(
    # Cartella in cui creare il repository di prova; non viene cancellata
    [string] $WorkPath = [System.IO.Path]::GetTempPath()
)

$ErrorActionPreference = 'Stop'

$check = Join-Path $PSScriptRoot 'check-release-tag.ps1'
$repository = Join-Path $WorkPath "release-tag-$([System.Guid]::NewGuid().ToString('N'))"
$null = New-Item -ItemType Directory -Path $repository

function Invoke-TestGit {
    & git -C $repository -c user.name=test -c user.email=test@example.com @args
    if ($LASTEXITCODE -ne 0) {
        Write-Error "git $args non è riuscito."
    }
}

Invoke-TestGit init --quiet --initial-branch=main
Set-Content -Path (Join-Path $repository 'Directory.Build.props') -Value '<Project><PropertyGroup><Version>1.2.3</Version></PropertyGroup></Project>'
Invoke-TestGit add Directory.Build.props
Invoke-TestGit commit --quiet --message 'chore: first'

$failures = @()

function Test-Case([string] $Name, [string] $Tag, [string] $Expected) {
    $output = & pwsh -NoProfile -File $check -Tag $Tag -MainRef main -RepositoryPath $repository 2>&1 | Out-String
    $code = $LASTEXITCODE
    # Un rifiuto vale solo con il suo motivo: un errore qualsiasi non deve far passare il caso
    $passed = if ($Expected) { $code -ne 0 -and $output -match $Expected } else { $code -eq 0 }
    if ($passed) {
        "ok   $Name"
    }
    else {
        "FAIL $Name (codice $code)"
        $output
        $script:failures += $Name
    }
}

$results = @(
    Test-Case 'tag uguale alla versione, su main' '1.2.3' ''
    Test-Case 'versione diversa' '1.2.4' 'versione dichiarata'
    Test-Case 'prefisso v' 'v1.2.3' 'formato'
    Test-Case 'suffisso' '1.2.3-beta' 'formato'
    Test-Case 'comando in coda' '1.2.3;whoami' 'formato'
    Test-Case 'sostituzione di comando' '1.2.3$(whoami)' 'formato'
    Test-Case 'a capo in coda' "1.2.3`n" 'formato'
    Test-Case 'cifre non ASCII' '١.٢.٣' 'formato'

    Invoke-TestGit switch --quiet --create side
    Invoke-TestGit commit --quiet --allow-empty --message 'chore: not on main'
    Test-Case 'commit fuori da main' '1.2.3' 'non appartiene'
)

$results
if ($results -match '^FAIL') {
    Write-Error 'Controlli sul tag non superati.'
}

# In una sessione più ampia resterebbe il codice dell'ultimo caso rifiutato
exit 0
