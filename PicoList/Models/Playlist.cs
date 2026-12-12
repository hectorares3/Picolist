namespace PicoList.Models;

public class Playlist
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";

    // Clave foránea: cada playlist pertenece a un usuario.
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    // Relación N:M -> una playlist contiene muchas canciones.
    public List<Cancion> Canciones { get; set; } = new();
}
