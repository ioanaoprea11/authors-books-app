# Script PowerShell pentru a rula scriptul de inițializare SQL
# Acest script rulează comenzile SQL direct în baza de date

$dbPath = "authors_books.db"
$sqlScript = "InitializeDatabase.sql"

Write-Host "Inițializare baza de date cu date de test..." -ForegroundColor Green

# Verifică dacă fișierul SQL există
if (-not (Test-Path $sqlScript)) {
    Write-Host "Eroare: Fișierul $sqlScript nu a fost găsit!" -ForegroundColor Red
    exit 1
}

# Verifică dacă baza de date există
if (-not (Test-Path $dbPath)) {
    Write-Host "Eroare: Baza de date $dbPath nu a fost găsită!" -ForegroundColor Red
    exit 1
}

Write-Host "Se rulează scriptul SQL..." -ForegroundColor Yellow

# Rulează scriptul SQL folosind .NET SQLite
try {
    Add-Type -Path "System.Data.SQLite.dll" -ErrorAction SilentlyContinue
    
    $connectionString = "Data Source=$dbPath;Version=3;"
    $connection = New-Object System.Data.SQLite.SQLiteConnection($connectionString)
    $connection.Open()
    
    $command = $connection.CreateCommand()
    $sqlContent = Get-Content $sqlScript -Raw
    $command.CommandText = $sqlContent
    $command.ExecuteNonQuery()
    
    $connection.Close()
    
    Write-Host "Scriptul SQL a fost rulat cu succes!" -ForegroundColor Green
    Write-Host "Baza de date a fost inițializată cu date de test." -ForegroundColor Green
}
catch {
    Write-Host "Eroare la rularea scriptului SQL: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Încearcă să rulezi manual scriptul SQL folosind un client SQLite." -ForegroundColor Yellow
}

Write-Host "`nPentru a verifica datele, poți folosi:" -ForegroundColor Cyan
Write-Host "1. Un client SQLite (DB Browser for SQLite, SQLiteStudio, etc.)" -ForegroundColor Cyan
Write-Host "2. Sau rulează aplicația și verifică în interfață" -ForegroundColor Cyan
