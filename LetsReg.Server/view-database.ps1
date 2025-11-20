# Quick SQLite Database Viewer
# Run this script from PowerShell to view your database

$dbPath = "C:\Users\Rehan\source\repos\LetsReg\LetsReg.Server\weather.db"

Write-Host "=== Weather Database Viewer ===" -ForegroundColor Cyan
Write-Host ""

# Check if database exists
if (-not (Test-Path $dbPath)) {
    Write-Host "? Database not found at: $dbPath" -ForegroundColor Red
    exit
}

Write-Host "? Database found!" -ForegroundColor Green
Write-Host "Database: $dbPath" -ForegroundColor Gray
Write-Host ""

# Download sqlite3.exe if not exists
$sqlitePath = ".\sqlite3.exe"
if (-not (Test-Path $sqlitePath)) {
    Write-Host "Downloading SQLite tools..." -ForegroundColor Yellow
    $url = "https://www.sqlite.org/2024/sqlite-tools-win-x64-3450000.zip"
    $zipPath = ".\sqlite-tools.zip"
    
    try {
        Invoke-WebRequest -Uri $url -OutFile $zipPath
        Expand-Archive -Path $zipPath -DestinationPath "." -Force
        Move-Item ".\sqlite-tools-win-x64-3450000\sqlite3.exe" "." -Force
        Remove-Item $zipPath
        Remove-Item ".\sqlite-tools-win-x64-3450000" -Recurse
        Write-Host "? SQLite tools downloaded!" -ForegroundColor Green
    }
    catch {
        Write-Host "? Failed to download SQLite tools" -ForegroundColor Red
        Write-Host "Please download manually from: https://www.sqlite.org/download.html" -ForegroundColor Yellow
        exit
    }
}

# Function to execute query
function Execute-Query {
    param($query)
    & $sqlitePath $dbPath $query
}

# Show menu
while ($true) {
    Write-Host ""
    Write-Host "Select an option:" -ForegroundColor Cyan
    Write-Host "1. List all tables"
    Write-Host "2. Count records"
    Write-Host "3. View recent weather data"
    Write-Host "4. View cities (20 records)"
    Write-Host "5. View users"
    Write-Host "6. Run custom SQL query"
    Write-Host "7. Open in SQLite CLI"
    Write-Host "0. Exit"
    Write-Host ""
    
    $choice = Read-Host "Choice"
    
    switch ($choice) {
        "1" {
            Write-Host "`n?? Tables:" -ForegroundColor Yellow
            Execute-Query ".tables"
        }
        "2" {
            Write-Host "`n?? Record counts:" -ForegroundColor Yellow
            Execute-Query "SELECT 'WeatherData: ' || COUNT(*) FROM WeatherData UNION ALL SELECT 'Cities: ' || COUNT(*) FROM Cities UNION ALL SELECT 'Users: ' || COUNT(*) FROM AspNetUsers;"
        }
        "3" {
            Write-Host "`n??? Recent weather data:" -ForegroundColor Yellow
            Execute-Query "SELECT CityName, Temperature, WeatherDescription, LastUpdated FROM WeatherData ORDER BY LastUpdated DESC LIMIT 10;"
        }
        "4" {
            Write-Host "`n?? Cities:" -ForegroundColor Yellow
            Execute-Query "SELECT Name, Country, Latitude, Longitude FROM Cities WHERE IsActive = 1 ORDER BY Name LIMIT 20;"
        }
        "5" {
            Write-Host "`n?? Users:" -ForegroundColor Yellow
            Execute-Query "SELECT u.Email, r.Name as Role FROM AspNetUsers u LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id;"
        }
        "6" {
            $query = Read-Host "`nEnter SQL query"
            if ($query) {
                Execute-Query $query
            }
        }
        "7" {
            Write-Host "`nOpening SQLite CLI..." -ForegroundColor Yellow
            Write-Host "Type '.exit' to return to this menu" -ForegroundColor Gray
            & $sqlitePath $dbPath
        }
        "0" {
            Write-Host "`nGoodbye!" -ForegroundColor Cyan
            return
        }
        default {
            Write-Host "Invalid choice!" -ForegroundColor Red
        }
    }
}
