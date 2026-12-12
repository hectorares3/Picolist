using System.ComponentModel.DataAnnotations;

namespace PicoList.Dtos;

public class PlaylistDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";

    public int UsuarioId { get; set; }
}
