using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PicoList.Data;
using PicoList.Dtos;
using PicoList.Models;

namespace PicoList.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly PicoListContext _context;

    public UsuariosController(PicoListContext context)
    {
        _context = context;
    }

    // GET api/usuarios
    [HttpGet]
    public async Task<ActionResult<List<Usuario>>> ObtenerTodos()
    {
        return await _context.Usuarios.ToListAsync();
    }

    // GET api/usuarios/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> ObtenerPorId(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null) return NotFound();

        return usuario;
    }

    // GET api/usuarios/1/playlists -> las playlists de ese usuario
    [HttpGet("{id}/playlists")]
    public async Task<ActionResult<List<Playlist>>> ObtenerPlaylists(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null) return NotFound();

        return await _context.Playlists
            .Include(p => p.Canciones)
            .ThenInclude(c => c.Artista)
            .Where(p => p.UsuarioId == id)
            .ToListAsync();
    }

    // POST api/usuarios
    [HttpPost]
    public async Task<ActionResult<Usuario>> Crear(UsuarioDto dto)
    {
        var emailRepetido = await _context.Usuarios.AnyAsync(u => u.Email == dto.Email);
        if (emailRepetido) return Conflict("Ya existe un usuario con ese email.");

        var usuario = new Usuario { Nombre = dto.Nombre, Email = dto.Email };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.Id }, usuario);
    }

    // DELETE api/usuarios/1  (también borra sus playlists, en cascada)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Borrar(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null) return NotFound();

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
