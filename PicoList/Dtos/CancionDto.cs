using System.ComponentModel.DataAnnotations;

namespace PicoList.Dtos;

// No incluye Reproducciones: así el cliente no puede inventarse el contador.
public class CancionDto
{
    [Required, StringLength(100)]
    public string Titulo { get; set; } = "";

    [Range(1, 3600)]
    public int DuracionSegundos { get; set; }

    public int ArtistaId { get; set; }

    // Opcional: el ? indica que puede no enviarse.
    [Url]
    public string? PortadaUrl { get; set; }

    [Url]
    public string? AudioUrl { get; set; }
}
