using System.Text.Json.Serialization;

namespace PicoList.Models;

public class Artista
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Genero { get; set; } = "";

    // Relación 1:N -> un artista tiene muchas canciones.
    // JsonIgnore evita un bucle infinito: artista -> canciones -> artista -> ...
    [JsonIgnore]
    public List<Cancion> Canciones { get; set; } = new();
}
