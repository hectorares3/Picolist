using System.Text.Json.Serialization;

namespace PicoList.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";

    // Relación 1:N -> un usuario tiene muchas playlists.
    [JsonIgnore]
    public List<Playlist> Playlists { get; set; } = new();
}
