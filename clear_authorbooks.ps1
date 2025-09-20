# Script pentru a șterge datele din AuthorBooks
$dbPath = "authors_books.db"

# Șterge toate datele din AuthorBooks
$query = "DELETE FROM AuthorBooks;"
$query | Out-File -FilePath "temp_query.sql" -Encoding UTF8

# Rulează query-ul folosind dotnet ef
Write-Host "Șterg datele din AuthorBooks..."
Write-Host "Query: $query"

# Verifică dacă fișierul bazei de date există
if (Test-Path $dbPath) {
    Write-Host "Baza de date există: $dbPath"
} else {
    Write-Host "Baza de date nu există: $dbPath"
}