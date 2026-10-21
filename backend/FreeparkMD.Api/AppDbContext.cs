using Microsoft.EntityFrameworkCore;

// Die Verbindung zwischen API und Datenbank.
// Erbt von DbContext, dadurch bekommt sie alle Fähigkeiten von EF Core geschenkt.
class AppDbContext : DbContext
{
    // Die Verbindungseinstellungen (z.B. "SQLite, Datei reports.db")
    // kommen von außen aus Program.cs und werden hier nur durchgereicht.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Eine DbSet-Eigenschaft = eine Tabelle.
    // Hier: Tabelle "Reports", jede Zeile ist ein Report-Objekt.
    public DbSet<Report> Reports => Set<Report>();
}