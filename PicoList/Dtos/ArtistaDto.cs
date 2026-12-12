using System.ComponentModel.DataAnnotations;

namespace PicoList.Dtos;

// Datos que envía el cliente para crear o modificar un artista.
// No incluye el Id porque lo genera la base de datos.
public class ArtistaDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required, StringLength(50)]
    public string Genero { get; set; } = "";
}
