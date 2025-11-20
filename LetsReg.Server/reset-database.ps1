# Database Reset Script
# This script will help you fix the "no such table: Cities" error

Write-Host "=== Database Reset Script ===" -ForegroundColor Cyan
Write-Host ""

$dbPath = ".\weather.db"

# Check if application is running
$runningProcesses = Get-Process -Name "LetsReg.Server" -ErrorAction SilentlyContinue
if ($runningProcesses) {
    Write-Host "??  WARNING: Application is still running!" -ForegroundColor Yellow
    Write-Host "   Please stop the application first (Ctrl+C or Stop button in VS)" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "   Found processes:" -ForegroundColor Gray
    $runningProcesses | ForEach-Object { Write-Host "   - PID: $($_.Id)" -ForegroundColor Gray }
    Write-Host ""
    
    $response = Read-Host "Do you want to force stop these processes? (y/N)"
    if ($response -eq "y" -or $response -eq "Y") {
        $runningProcesses | ForEach-Object { 
            Stop-Process -Id $_.Id -Force
            Write-Host "   Stopped process PID: $($_.Id)" -ForegroundColor Green
        }
        Start-Sleep -Seconds 2
    } else {
        Write-Host ""
        Write-Host "Please stop the application manually and run this script again." -ForegroundColor Yellow
        exit
    }
}

Write-Host "? No running processes detected" -ForegroundColor Green
Write-Host ""

# Check if database exists
if (Test-Path $dbPath) {
    Write-Host "?? Found database file: $dbPath" -ForegroundColor Yellow
    
    # List database files
    $dbFiles = Get-ChildItem -Path "weather.db*"
    Write-Host "   Files to be deleted:" -ForegroundColor Gray
    $dbFiles | ForEach-Object { Write-Host "   - $($_.Name)" -ForegroundColor Gray }
    Write-Host ""
    
    $confirm = Read-Host "Delete these files? (y/N)"
    
    if ($confirm -eq "y" -or $confirm -eq "Y") {
        try {
            Remove-Item "weather.db*" -Force -ErrorAction Stop
            Write-Host ""
            Write-Host "? Database files deleted successfully!" -ForegroundColor Green
            Write-Host ""
        } catch {
            Write-Host ""
            Write-Host "? Error deleting database files:" -ForegroundColor Red
            Write-Host "   $($_.Exception.Message)" -ForegroundColor Red
            Write-Host ""
            Write-Host "?? Troubleshooting steps:" -ForegroundColor Yellow
            Write-Host "   1. Make sure Visual Studio is completely closed" -ForegroundColor Gray
            Write-Host "   2. Check Task Manager for any dotnet.exe or LetsReg.Server.exe processes" -ForegroundColor Gray
            Write-Host "   3. End those processes and try again" -ForegroundColor Gray
            Write-Host ""
            exit
        }
    } else {
        Write-Host ""
        Write-Host "Operation cancelled." -ForegroundColor Yellow
        exit
    }
} else {
    Write-Host "??  No database file found. Database will be created on next startup." -ForegroundColor Cyan
    Write-Host ""
}

# Instructions
Write-Host "=== Next Steps ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Start the application:" -ForegroundColor White
Write-Host "   dotnet run" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Wait for initialization (check logs for):" -ForegroundColor White
Write-Host "   ? Database created" -ForegroundColor Green
Write-Host "   ? Admin user seeded" -ForegroundColor Green
Write-Host "   ? City sync started" -ForegroundColor Green
Write-Host ""
Write-Host "3. City sync will take 5-15 minutes for ~200,000 cities" -ForegroundColor White
Write-Host ""
Write-Host "4. Verify everything works:" -ForegroundColor White
Write-Host "   curl https://localhost:7082/api/Cities/count" -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to open the documentation..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Open documentation
if (Test-Path "FIX_CITIES_TABLE_ERROR.md") {
    Start-Process "FIX_CITIES_TABLE_ERROR.md"
} else {
    Write-Host "Documentation file not found." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "? Database reset complete! Ready to start the application." -ForegroundColor Green
Write-Host ""
