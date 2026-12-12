using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PicoList.Data;
using PicoList.Dtos;
using PicoList.Models;

namespace PicoList.Controllers;

[ApiController]
[Route("api/artistas")]
public class ArtistasController : ControllerBase
{
    private readonly PicoListContext _context;

    // .NET nos pasa el contexto automáticamente (inyección de dependencias).
    public ArtistasController(PicoListContext context)
    {
        _context = context;
    }

    // GET api/artistas
    [HttpGet]
    public async Task<ActionResult<List<Artista>>> ObtenerTodos()
    {
        return await _context.Artistas.ToListAsync();
    }

    // GET api/artistas/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Artista>> ObtenerPorId(int id)
    {
        var artista = await _context.Artistas.FindAsync(id);
        if (artista == null) return NotFound();

        return artista;
    }

    // POST api/artistas
    [HttpPost]
    public async Task<ActionResult<Artista>> Crear(ArtistaDto dto)
    {
        var artista = new Artista { Nombre = dto.Nombre, Genero = dto.Genero };

        _context.Artistas.Add(artista);
        await _context.SaveChangesAsync();

        // 201 Created, con la dirección del nuevo artista en la cabecera Location.
        return CreatedAtAction(nameof(ObtenerPorId), new { id = artista.Id }, artista);
    }

    // PUT api/artistas/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Modificar(int id, ArtistaDto dto)
    {
        var artista = await _context.Artistas.FindAsync(id);
        if (artista == null) return NotFound();

        artista.Nombre = dto.Nombre;
        artista.Genero = dto.Genero;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/artistas/1  (también borra sus canciones, en cascada)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Borrar(int id)
    {
        var artista = await _context.Artistas.FindAsync(id);
        if (artista == null) return NotFound();

        _context.Artistas.Remove(artista);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
