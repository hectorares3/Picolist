using System.ComponentModel.DataAnnotations;

namespace PicoList.Dtos;

public class UsuarioDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";
}
