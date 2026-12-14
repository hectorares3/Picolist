using System.Text.Json.Serialization;

namespace PicoList.Models;

public class Cancion
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public int DuracionSegundos { get; set; }
    public int Reproducciones { get; set; }

    // Dirección de la imagen. Guardamos el enlace, no la imagen. Puede estar vacía (null).
    public string? PortadaUrl { get; set; }

    // Dirección del audio. Igual que la portada: guardamos el enlace, no el sonido.
    public string? AudioUrl { get; set; }

    // Clave foránea: cada canción pertenece a un artista.
    public int ArtistaId { get; set; }
    public Artista? Artista { get; set; }

    // Relación N:M -> una canción puede estar en muchas playlists.
    [JsonIgnore]
    public List<Playlist> Playlists { get; set; } = new();
}
