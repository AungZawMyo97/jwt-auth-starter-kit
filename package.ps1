# JWT Auth Starter Kit - Packaging Script
# This script helps you create both the GitHub and Commercial packages

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "JWT Auth Starter Kit - Packaging Tool" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$projectRoot = Get-Location
$githubPackagePath = Join-Path $projectRoot "dist\github"
$commercialPackagePath = Join-Path $projectRoot "dist\commercial"

Write-Host "Project Root: $projectRoot" -ForegroundColor Yellow
Write-Host ""

# Step 1: Create distribution folders
Write-Host "Step 1: Creating distribution folders..." -ForegroundColor Green
if (Test-Path "$projectRoot\dist") {
    Remove-Item "$projectRoot\dist" -Recurse -Force
}
New-Item -ItemType Directory -Path "$githubPackagePath" | Out-Null
New-Item -ItemType Directory -Path "$commercialPackagePath" | Out-Null
Write-Host "Distribution folders created" -ForegroundColor Green
Write-Host ""

# Step 2: Copy source code to both packages
Write-Host "Step 2: Copying source code..." -ForegroundColor Green
$sourceFolders = @(
    "jwt-auth-starter-kit.Domain",
    "jwt-auth-starter-kit.Application",
    "jwt-auth-starter-kit.Infrastructure",
    "jwt-auth-starter-kit.API"
)

foreach ($folder in $sourceFolders) {
    Copy-Item -Path "$projectRoot\$folder" -Destination "$githubPackagePath\$folder" -Recurse
    Copy-Item -Path "$projectRoot\$folder" -Destination "$commercialPackagePath\$folder" -Recurse
}

# Copy solution file
Copy-Item -Path "$projectRoot\jwt-auth-starter-kit.slnx" -Destination "$githubPackagePath\jwt-auth-starter-kit.slnx"
Copy-Item -Path "$projectRoot\jwt-auth-starter-kit.slnx" -Destination "$commercialPackagePath\jwt-auth-starter-kit.slnx"
Write-Host "✓ Source code copied" -ForegroundColor Green
Write-Host ""

# Step 3: Copy documentation to GitHub package
Write-Host "Step 3: Creating GitHub package (FREE version)..." -ForegroundColor Green
$githubDocs = @(
    "README.md",
    "QUICK_START.md",
    "ARCHITECTURE.md",
    "CHANGELOG.md",
    "CODE_OF_CONDUCT.md",
    "SECURITY.md",
    "CONTRIBUTING.md"
)

foreach ($doc in $githubDocs) {
    if (Test-Path "$projectRoot\$doc") {
        Copy-Item -Path "$projectRoot\$doc" -Destination "$githubPackagePath\$doc"
        Write-Host "  Copied $doc" -ForegroundColor Gray
    }
}

# Copy .github folder
if (Test-Path "$projectRoot\.github") {
    Copy-Item -Path "$projectRoot\.github" -Destination "$githubPackagePath\.github" -Recurse
    Write-Host "  Copied .github folder" -ForegroundColor Gray
}

# Copy .gitignore
if (Test-Path "$projectRoot\.gitignore") {
    Copy-Item -Path "$projectRoot\.gitignore" -Destination "$githubPackagePath\.gitignore"
    Write-Host "  Copied .gitignore" -ForegroundColor Gray
}
Write-Host "GitHub package created" -ForegroundColor Green
Write-Host ""

# Step 4: Copy documentation to Commercial package
Write-Host "Step 4: Creating Commercial package (PAID version)..." -ForegroundColor Green
$commercialDocs = @(
    "README.md",
    "QUICK_START.md",
    "SETUP_GUIDE.md",
    "TESTING_GUIDE.md",
    "ARCHITECTURE.md",
    "PROJECT_SUMMARY.md",
    "CHANGELOG.md",
    "LICENSE.md",
    "SUPPORT.md"
)

foreach ($doc in $commercialDocs) {
    if (Test-Path "$projectRoot\$doc") {
        Copy-Item -Path "$projectRoot\$doc" -Destination "$commercialPackagePath\$doc"
        Write-Host "  Copied $doc" -ForegroundColor Gray
    }
}

# Copy .gitignore
if (Test-Path "$projectRoot\.gitignore") {
    Copy-Item -Path "$projectRoot\.gitignore" -Destination "$commercialPackagePath\.gitignore"
    Write-Host "  Copied .gitignore" -ForegroundColor Gray
}
Write-Host "Commercial package created" -ForegroundColor Green
Write-Host ""

# Step 5: Create ZIP files
Write-Host "Step 5: Creating ZIP files..." -ForegroundColor Green

# GitHub ZIP
$githubZipName = "jwt-auth-starter-kit-github-v1.0.0.zip"
$githubZipPath = Join-Path $projectRoot "dist\$githubZipName"
Compress-Archive -Path "$githubPackagePath\*" -DestinationPath $githubZipPath -Force
Write-Host "  Created: $githubZipName" -ForegroundColor Gray

# Commercial ZIP
$commercialZipName = "jwt-auth-starter-kit-commercial-v1.0.0.zip"
$commercialZipPath = Join-Path $projectRoot "dist\$commercialZipName"
Compress-Archive -Path "$commercialPackagePath\*" -DestinationPath $commercialZipPath -Force
Write-Host "  Created: $commercialZipName" -ForegroundColor Gray

Write-Host "ZIP files created" -ForegroundColor Green
Write-Host ""

# Step 6: Display summary
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Packaging Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "GitHub Package (FREE):" -ForegroundColor Yellow
Write-Host "  Location: $githubZipPath" -ForegroundColor Gray
Write-Host "  Size: $([math]::Round((Get-Item $githubZipPath).Length / 1KB, 2)) KB" -ForegroundColor Gray
Write-Host ""
Write-Host "Commercial Package (PAID):" -ForegroundColor Yellow
Write-Host "  Location: $commercialZipPath" -ForegroundColor Gray
Write-Host "  Size: $([math]::Round((Get-Item $commercialZipPath).Length / 1KB, 2)) KB" -ForegroundColor Gray
Write-Host ""

# Step 7: Next steps
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "For GitHub Repository:" -ForegroundColor Green
Write-Host "  1. Extract $githubZipName to a temp folder" -ForegroundColor Gray
Write-Host "  2. Replace LICENSE.md with MIT License" -ForegroundColor Gray
Write-Host "  3. Update README.md with premium upgrade link" -ForegroundColor Gray
Write-Host "  4. Initialize git and push to GitHub" -ForegroundColor Gray
Write-Host ""
Write-Host "For Commercial Sales:" -ForegroundColor Green
Write-Host "  1. Use $commercialZipName as-is" -ForegroundColor Gray
Write-Host "  2. Upload to Gumroad/Lemon Squeezy" -ForegroundColor Gray
Write-Host "  3. Update LICENSE.md with your contact info" -ForegroundColor Gray
Write-Host "  4. Test the purchase flow" -ForegroundColor Gray
Write-Host ""
Write-Host "IMPORTANT:" -ForegroundColor Red
Write-Host "  - DO NOT include SALES_GUIDE.md in either package" -ForegroundColor Yellow
Write-Host "  - Update all youremail.com placeholders" -ForegroundColor Yellow
Write-Host "  - Test both packages before launching" -ForegroundColor Yellow
Write-Host ""
Write-Host "For detailed instructions, see:" -ForegroundColor Cyan
Write-Host "  - LAUNCH_SUMMARY.md" -ForegroundColor Gray
Write-Host "  - PACKAGE_DISTRIBUTION.md" -ForegroundColor Gray
Write-Host "  - SALES_GUIDE.md (keep private)" -ForegroundColor Gray
Write-Host ""
Write-Host "Good luck with your launch!" -ForegroundColor Green
Write-Host ""
