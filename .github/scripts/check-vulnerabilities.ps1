# Controlla i pacchetti vulnerabili, transitivi compresi.
# Serve perché `dotnet list package --vulnerable` termina con successo anche quando ne trova.
[CmdletBinding()]
param(
    # Progetto o soluzione da controllare; se assente vale quello della cartella corrente
    [string] $Path
)

$ErrorActionPreference = 'Stop'

$arguments = @('list')
if ($Path) {
    $arguments += $Path
}
$arguments += @('package', '--vulnerable', '--include-transitive', '--format', 'json')

$output = & dotnet @arguments
if ($LASTEXITCODE -ne 0) {
    $output
    Write-Error "Il controllo non è riuscito (codice $LASTEXITCODE)."
}

$report = $output | Out-String | ConvertFrom-Json
if (-not $report.projects) {
    Write-Error 'Il rapporto non contiene progetti: il controllo non ha dato un esito.'
}

# Un problema segnalato dallo strumento (per esempio una fonte non raggiungibile) non vale come esito positivo
if ($report.problems) {
    $report.problems | ForEach-Object { "$($_.level): $($_.text)" }
    Write-Error 'Il controllo segnala problemi.'
}

$findings = @(
    foreach ($project in $report.projects) {
        foreach ($framework in $project.frameworks) {
            foreach ($package in @($framework.topLevelPackages) + @($framework.transitivePackages)) {
                foreach ($vulnerability in $package.vulnerabilities) {
                    "$($package.id) $($package.resolvedVersion) ($($vulnerability.severity)) $($vulnerability.advisoryurl)"
                }
            }
        }
    }
) | Sort-Object -Unique

if ($findings) {
    $findings
    Write-Error 'Trovati pacchetti vulnerabili.'
}

"Nessun pacchetto vulnerabile in $(@($report.projects).Count) progetti."
