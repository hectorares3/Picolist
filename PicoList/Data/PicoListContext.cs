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
            new Cancion
            {
                Id = 1, Titulo = "Bohemian Rhapsody", DuracionSegundos = 354, ArtistaId = 1,
                PortadaUrl = "https://is1-ssl.mzstatic.com/image/thumb/Music211/v4/8b/0a/ea/8b0aea60-6f4a-195b-5958-cdf459c2333b/602527644271.jpg/300x300bb.jpg",
                AudioUrl = "https://audio-ssl.itunes.apple.com/itunes-assets/AudioPreview221/v4/4b/83/09/4b8309c3-e3b2-10bd-ea80-ec017d832503/mzaf_9752264660400108875.plus.aac.p.m4a"
            },
            new Cancion
            {
                Id = 2, Titulo = "Don't Stop Me Now", DuracionSegundos = 209, ArtistaId = 1,
                PortadaUrl = "https://is1-ssl.mzstatic.com/image/thumb/Music221/v4/9e/ae/4a/9eae4a23-130a-4ed7-d590-bfa701f9acaf/602527717685.jpg/300x300bb.jpg",
                AudioUrl = "https://audio-ssl.itunes.apple.com/itunes-assets/AudioPreview221/v4/09/8a/5a/098a5a86-64e8-c5dc-1361-69bb8bfae005/mzaf_16847470439783324197.plus.aac.p.m4a"
            },
            new Cancion
            {
                Id = 3, Titulo = "Malamente", DuracionSegundos = 150, ArtistaId = 2,
                PortadaUrl = "https://is1-ssl.mzstatic.com/image/thumb/Music124/v4/2c/55/e1/2c55e13f-15d8-1c7c-1826-c5fa55deaa8f/886447217139.jpg/300x300bb.jpg",
                AudioUrl = "https://audio-ssl.itunes.apple.com/itunes-assets/AudioPreview211/v4/2d/c0/cc/2dc0cc5a-1ef7-a752-a3bf-384ba610490d/mzaf_17911450165792052942.plus.aac.p.m4a"
            });

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { Id = 1, Nombre = "Ana", Email = "ana@example.com" },
            new Usuario { Id = 2, Nombre = "hectorares", Email = "hectorares@example.com" },
            new Usuario { Id = 3, Nombre = "raultascon", Email = "raultascon@example.com" });

        modelBuilder.Entity<Playlist>().HasData(
            new Playlist { Id = 1, Nombre = "Mis favoritas", UsuarioId = 1 });
    }
}
