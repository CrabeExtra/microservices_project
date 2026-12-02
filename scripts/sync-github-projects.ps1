param(
    [string]$BaseUrl = "http://localhost:5004",
    [string]$Path    = "/api/personal/projects/sync",
    [string]$EnvFile = "Personal/.env"
)

# Resolve .env relative to the CURRENT working directory, not the script's folder
$envPath = if ([System.IO.Path]::IsPathRooted($EnvFile)) {
    $EnvFile
} else {
    Join-Path (Get-Location).Path $EnvFile
}

if (-not (Test-Path $envPath)) {
    Write-Host "Env file '$envPath' not found." -ForegroundColor Red
    exit 1
}

# --- Load .env ---
$adminKey = $null
foreach ($line in Get-Content $envPath) {
    $trimmed = $line.Trim()
    if ($trimmed -eq "" -or $trimmed.StartsWith("#")) { continue }

    $idx = $trimmed.IndexOf("=")
    if ($idx -lt 1) { continue }

    $key = $trimmed.Substring(0, $idx).Trim()
    $val = $trimmed.Substring($idx + 1).Trim().Trim('"').Trim("'")

    if ($key -eq "ADMIN_KEY") { $adminKey = $val; break }
}

if ([string]::IsNullOrWhiteSpace($adminKey)) {
    Write-Host "ADMIN_KEY not found in '$envPath'." -ForegroundColor Red
    exit 1
}

# --- Build request body ---
$body = @{ key = $adminKey } | ConvertTo-Json -Compress
$uri  = "$BaseUrl$Path"

try {
    $response = Invoke-RestMethod -Uri $uri -Method Post `
        -ContentType "application/json" `
        -Body $body `
        -ErrorAction Stop

    Write-Host "Sync succeeded." -ForegroundColor Green
    if ($null -ne $response) { $response | ConvertTo-Json -Depth 10 | Write-Host }
}
catch {
    Write-Host "Sync failed: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.ErrorDetails.Message) { Write-Host $_.ErrorDetails.Message -ForegroundColor Red }
    exit 1
}