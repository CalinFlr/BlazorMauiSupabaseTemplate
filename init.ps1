param(
    [Parameter(Mandatory = $true)]
    [string]$ProjectName
)

$ErrorActionPreference = "Stop"

if (-not $ProjectName) {
    Write-Error "Usage: .\init.ps1 -ProjectName MyProject"
    exit 1
}

# Validate: only letters, digits, dots, hyphens (valid .NET project name)
if ($ProjectName -notmatch '^[a-zA-Z][a-zA-Z0-9._-]*$') {
    Write-Error "Invalid project name '$ProjectName'. Use only letters, digits, dots, underscores, hyphens."
    exit 1
}

$LowerName = $ProjectName.ToLower()

Write-Host "Initializing project: $ProjectName" -ForegroundColor Cyan

# Extensions to perform text replacement in
$textExtensions = @("*.cs", "*.csproj", "*.sln", "*.json", "*.md", "*.razor", "*.xaml", "*.props", "*.ts", "*.toml", "*.css", "*.html", "*.js", "*.yml", "*.yaml")

# --- Step 1: Replace text content in files ---
Write-Host "  Replacing 'AppName' -> '$ProjectName' in file contents..." -ForegroundColor Gray

$files = @()
foreach ($ext in $textExtensions) {
    $files += Get-ChildItem -Path . -Recurse -Filter $ext -File |
        Where-Object { $_.FullName -notmatch '\\.git\\' -and $_.FullName -notmatch '\\obj\\' -and $_.FullName -notmatch '\\bin\\' }
}

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    if ($null -eq $content) { continue }

    $newContent = $content `
        -replace 'AppName', $ProjectName `
        -replace 'appname', $LowerName

    if ($newContent -ne $content) {
        Set-Content $file.FullName -Value $newContent -Encoding UTF8 -NoNewline
    }
}

# --- Step 2: Rename files containing 'AppName' in filename ---
Write-Host "  Renaming files..." -ForegroundColor Gray

# Process deepest files first
$filesToRename = Get-ChildItem -Path . -Recurse -File |
    Where-Object { $_.Name -like "*AppName*" -and $_.FullName -notmatch '\\.git\\' } |
    Sort-Object { $_.FullName.Length } -Descending

foreach ($file in $filesToRename) {
    $newName = $file.Name -replace 'AppName', $ProjectName
    $newPath = Join-Path $file.DirectoryName $newName
    if ($file.FullName -ne $newPath) {
        Rename-Item -Path $file.FullName -NewName $newName
    }
}

# --- Step 3: Rename directories containing 'AppName' (deepest first) ---
Write-Host "  Renaming directories..." -ForegroundColor Gray

$dirsToRename = Get-ChildItem -Path . -Recurse -Directory |
    Where-Object { $_.Name -like "*AppName*" -and $_.FullName -notmatch '\\.git\\' } |
    Sort-Object { $_.FullName.Length } -Descending

foreach ($dir in $dirsToRename) {
    $newName = $dir.Name -replace 'AppName', $ProjectName
    $newPath = Join-Path $dir.Parent.FullName $newName
    if ($dir.FullName -ne $newPath) {
        Rename-Item -Path $dir.FullName -NewName $newName
    }
}

# --- Step 4: Rename .sln file ---
if (Test-Path "AppName.sln") {
    Write-Host "  Renaming AppName.sln -> $ProjectName.sln..." -ForegroundColor Gray
    Rename-Item -Path "AppName.sln" -NewName "$ProjectName.sln"
}

# --- Step 5: Rename .slnLaunch.user file ---
if (Test-Path "AppName.slnLaunch.user") {
    Rename-Item -Path "AppName.slnLaunch.user" -NewName "$ProjectName.slnLaunch.user"
}

# --- Step 6: Init git ---
Write-Host "  Initializing git repository..." -ForegroundColor Gray

if (Test-Path ".git") {
    Remove-Item -Recurse -Force ".git"
}

git init
git add .
git commit -m "chore: initial project structure from template"

# --- Done ---
Write-Host ""
Write-Host "Project '$ProjectName' created successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. dotnet restore"
Write-Host "  2. dotnet test --configuration Release"
Write-Host "  3. Configure Supabase: update SupabaseUrl + AnonKey in appsettings.json"
Write-Host "  4. Read docs/CONSTITUTION.md"
Write-Host "  5. Start first feature: invoke .ai/workflows/feature-planner.md"
