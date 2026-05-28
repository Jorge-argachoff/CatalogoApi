using CatalogoApi.Data;
using CatalogoApi.DTOs;
using CatalogoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController(CatalogoDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categorias = await db.Categorias
            .Select(c => new CategoriaResponseDto(c.Id, c.Nome, c.Descricao))
            .ToListAsync();

        return Ok(categorias);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoriaRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = new Categoria { Nome = dto.Nome, Descricao = dto.Descricao };
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = categoria.Id },
            new CategoriaResponseDto(categoria.Id, categoria.Nome, categoria.Descricao));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoriaRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var categoria = await db.Categorias.FindAsync(id);
        if (categoria is null)
            return NotFound();

        categoria.Nome = dto.Nome;
        categoria.Descricao = dto.Descricao;
        await db.SaveChangesAsync();

        return Ok(new CategoriaResponseDto(categoria.Id, categoria.Nome, categoria.Descricao));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await db.Categorias.FindAsync(id);
        if (categoria is null)
            return NotFound();

        bool temProdutos = await db.Produtos.AnyAsync(p => p.CategoriaId == id);
        if (temProdutos)
            return Conflict(new { message = "Não é possível excluir uma categoria que possua produtos vinculados." });

        db.Categorias.Remove(categoria);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
