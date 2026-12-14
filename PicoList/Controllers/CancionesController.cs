using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PicoList.Data;
using PicoList.Dtos;
using PicoList.Models;

namespace PicoList.Controllers;

[ApiController]
[Route("api/canciones")]
public class CancionesController : ControllerBase
{
    private readonly PicoListContext _context;

    public CancionesController(PicoListContext context)
    {
        _context = context;
    }

    // GET api/canciones            -> todas
    // GET api/canciones?titulo=don -> solo las que contienen "don" en el título
    [HttpGet]
    public async Task<ActionResult<List<Cancion>>> ObtenerTodas(string? titulo)
    {
        // Include carga también los datos del artista (equivale a un JOIN).
        IQueryable<Cancion> consulta = _context.Canciones.Include(c => c.Artista);

        if (!string.IsNullOrWhiteSpace(titulo))
        {
            consulta = consulta.Where(c => c.Titulo.ToLower().Contains(titulo.ToLower()));
        }

        // La consulta SQL se ejecuta aquí, no antes.
        return await consulta.ToListAsync();
    }

    // GET api/canciones/top -> las 5 más escuchadas
    [HttpGet("top")]
    public async Task<ActionResult<List<Cancion>>> ObtenerTop()
    {
        return await _context.Canciones
            .Include(c => c.Artista)
            .OrderByDescending(c => c.Reproducciones)
            .Take(5)
            .ToListAsync();
    }

    // GET api/canciones/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Cancion>> ObtenerPorId(int id)
    {
        var cancion = await _context.Canciones
            .Include(c => c.Artista)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (cancion == null) return NotFound();

        return cancion;
    }

    // POST api/canciones
    [HttpPost]
    public async Task<ActionResult<Cancion>> Crear(CancionDto dto)
    {
        var artista = await _context.Artistas.FindAsync(dto.ArtistaId);
        if (artista == null) return BadRequest("El artista no existe.");

        var cancion = new Cancion
        {
            Titulo = dto.Titulo,
            DuracionSegundos = dto.DuracionSegundos,
            PortadaUrl = dto.PortadaUrl,
            AudioUrl = dto.AudioUrl,
            Artista = artista
        };

        _context.Canciones.Add(cancion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = cancion.Id }, cancion);
    }

    // PUT api/canciones/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Modificar(int id, CancionDto dto)
    {
        var cancion = await _context.Canciones.FindAsync(id);
        if (cancion == null) return NotFound();

        var artista = await _context.Artistas.FindAsync(dto.ArtistaId);
        if (artista == null) return BadRequest("El artista no existe.");

        cancion.Titulo = dto.Titulo;
        cancion.DuracionSegundos = dto.DuracionSegundos;
        cancion.ArtistaId = dto.ArtistaId;
        cancion.PortadaUrl = dto.PortadaUrl;
        cancion.AudioUrl = dto.AudioUrl;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/canciones/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Borrar(int id)
    {
        var cancion = await _context.Canciones.FindAsync(id);
        if (cancion == null) return NotFound();

        _context.Canciones.Remove(cancion);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST api/canciones/1/reproducir
    // Simula escuchar la canción: suma 1 al contador (no envía audio).
    [HttpPost("{id}/reproducir")]
    public async Task<ActionResult<Cancion>> Reproducir(int id)
    {
        var cancion = await _context.Canciones
            .Include(c => c.Artista)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (cancion == null) return NotFound();

        cancion.Reproducciones++;
        await _context.SaveChangesAsync();

        return cancion;
    }
}
