-- Script pentru a șterge toate datele din tabela AuthorBooks
Bu

-- Verifică că tabela este goală
SELECT COUNT(*) as TotalRecords FROM AuthorBooks;

-- Afișează structura tabelului pentru verificare
PRAGMA table_info(AuthorBooks);
