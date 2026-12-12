using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PicoList.Data;
using PicoList.Dtos;
using PicoList.Models;

namespace PicoList.Controllers;

[ApiController]
[Route("api/playlists")]
public class PlaylistsController : ControllerBase
{
    private readonly PicoListContext _context;

    public PlaylistsController(PicoListContext context)
    {
        _context = context;
    }

    // GET api/playlists/1 -> la playlist con su usuario y sus canciones
    [HttpGet("{id}")]
    public async Task<ActionResult<Playlist>> ObtenerPorId(int id)
    {
        var playlist = await _context.Playlists
            .Include(p => p.Usuario)
            .Include(p => p.Canciones)
            .ThenInclude(c => c.Artista)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (playlist == null) return NotFound();

        return playlist;
    }

    // POST api/playlists
    [HttpPost]
    public async Task<ActionResult<Playlist>> Crear(PlaylistDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId);
        if (usuario == null) return BadRequest("El usuario no existe.");

        var playlist = new Playlist { Nombre = dto.Nombre, Usuario = usuario };

        _context.Playlists.Add(playlist);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = playlist.Id }, playlist);
    }

    // DELETE api/playlists/1  (las canciones no se borran, solo la lista)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Borrar(int id)
    {
        var playlist = await _context.Playlists.FindAsync(id);
        if (playlist == null) return NotFound();

        _context.Playlists.Remove(playlist);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST api/playlists/1/canciones/3 -> añade la canción 3 a la playlist 1
    [HttpPost("{id}/canciones/{cancionId}")]
    public async Task<IActionResult> AgregarCancion(int id, int cancionId)
    {
        var playlist = await _context.Playlists
            .Include(p => p.Canciones)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (playlist == null) return NotFound("La playlist no existe.");

        var cancion = await _context.Canciones.FindAsync(cancionId);
        if (cancion == null) return NotFound("La canción no existe.");

        if (playlist.Canciones.Contains(cancion))
            return Conflict("La canción ya está en la playlist.");

        playlist.Canciones.Add(cancion);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/playlists/1/canciones/3 -> quita la canción 3 de la playlist 1
    [HttpDelete("{id}/canciones/{cancionId}")]
    public async Task<IActionResult> QuitarCancion(int id, int cancionId)
    {
        var playlist = await _context.Playlists
            .Include(p => p.Canciones)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (playlist == null) return NotFound("La playlist no existe.");

        var cancion = playlist.Canciones.FirstOrDefault(c => c.Id == cancionId);
        if (cancion == null) return NotFound("La canción no está en la playlist.");

        playlist.Canciones.Remove(cancion);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
