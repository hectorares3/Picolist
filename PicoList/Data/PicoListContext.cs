using Microsoft.EntityFrameworkCore;
using PicoList.Models;

namespace PicoList.Data;

// Representa la base de datos. Cada DbSet es una tabla.
public class PicoListContext : DbContext
{
    public PicoListContext(DbContextOptions<PicoListContext> options) : base(options) { }

    public DbSet<Artista> Artistas => Set<Artista>();
    public DbSet<Cancion> Canciones => Set<Cancion>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Playlist> Playlists => Set<Playlist>();

    // Datos de ejemplo que se insertan al crear la base de datos.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artista>().HasData(
            new Artista { Id = 1, Nombre = "Queen", Genero = "Rock" },
            new Artista { Id = 2, Nombre = "Rosalía", Genero = "Pop" });

        modelBuilder.Entity<Cancion>().HasData(
            new Cancion { Id = 1, Titulo = "Bohemian Rhapsody", DuracionSegundos = 354, ArtistaId = 1 },
            new Cancion { Id = 2, Titulo = "Don't Stop Me Now", DuracionSegundos = 209, ArtistaId = 1 },
            new Cancion { Id = 3, Titulo = "Malamente", DuracionSegundos = 150, ArtistaId = 2 });

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { Id = 1, Nombre = "Ana", Email = "ana@example.com" },
            new Usuario { Id = 2, Nombre = "hectorares", Email = "hectorares@example.com" },
            new Usuario { Id = 3, Nombre = "raultascon", Email = "raultascon@example.com" });

        modelBuilder.Entity<Playlist>().HasData(
            new Playlist { Id = 1, Nombre = "Mis favoritas", UsuarioId = 1 });
    }
}
