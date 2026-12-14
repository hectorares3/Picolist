using System.Text.Json;
using PicoList.Models;

namespace PicoList.Data;

// Carga las canciones de canciones.json en una base de datos recién creada.
public static class DatosIniciales
{
    public static void Cargar(PicoListContext context, string archivo)
    {
        // 1. Lee el archivo y convierte el JSON en una lista de objetos.
        var json = File.ReadAllText(archivo);
        var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var canciones = JsonSerializer.Deserialize<List<CancionInicial>>(json, opciones)!;

        var artistas = context.Artistas.ToList();

        foreach (var datos in canciones)
        {
            // 2. Busca al artista y, si todavía no existe, lo crea.
            var artista = artistas.FirstOrDefault(a =>
                a.Nombre.Equals(datos.Artista, StringComparison.OrdinalIgnoreCase));

            if (artista == null)
            {
                artista = new Artista { Nombre = datos.Artista, Genero = datos.Genero };
                artistas.Add(artista);
            }

            // 3. Añade la canción. Si el artista es nuevo, se guarda con ella.
            context.Canciones.Add(new Cancion
            {
                Titulo = datos.Titulo,
                DuracionSegundos = datos.DuracionSegundos,
                PortadaUrl = datos.PortadaUrl,
                AudioUrl = datos.AudioUrl,
                Artista = artista
            });
        }

        // 4. Guarda todo de una vez.
        context.SaveChanges();
    }

    // La forma de cada elemento de canciones.json.
    private class CancionInicial
    {
        public string Titulo { get; set; } = "";
        public string Artista { get; set; } = "";
        public string Genero { get; set; } = "";
        public int DuracionSegundos { get; set; }
        public string? PortadaUrl { get; set; }
        public string? AudioUrl { get; set; }
    }
}
