using CatalogoApi.Data;
using CatalogoApi.DTOs;
using CatalogoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController(CatalogoDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var produtos = await db.Produtos
            .Include(p => p.Categoria)
            .Select(p => new ProdutoResponseDto(
                p.Id,
                p.Nome,
                p.Descricao,
                p.Preco,
                p.CategoriaId,
                new CategoriaResponseDto(p.Categoria.Id, p.Categoria.Nome, p.Categoria.Descricao)
            ))
            .ToListAsync();

        return Ok(produtos);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProdutoRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        bool categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId);
        if (!categoriaExiste)
            return BadRequest(new { message = "Categoria não encontrada." });

        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            CategoriaId = dto.CategoriaId
        };
        db.Produtos.Add(produto);
        await db.SaveChangesAsync();

        await db.Entry(produto).Reference(p => p.Categoria).LoadAsync();

        return CreatedAtAction(nameof(GetAll), new { id = produto.Id },
            new ProdutoResponseDto(
                produto.Id, produto.Nome, produto.Descricao, produto.Preco, produto.CategoriaId,
                new CategoriaResponseDto(produto.Categoria.Id, produto.Categoria.Nome, produto.Categoria.Descricao)
            ));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProdutoRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var produto = await db.Produtos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null)
            return NotFound();

        bool categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId);
        if (!categoriaExiste)
            return BadRequest(new { message = "Categoria não encontrada." });

        produto.Nome = dto.Nome;
        produto.Descricao = dto.Descricao;
        produto.Preco = dto.Preco;
        produto.CategoriaId = dto.CategoriaId;
        await db.SaveChangesAsync();

        await db.Entry(produto).Reference(p => p.Categoria).LoadAsync();

        return Ok(new ProdutoResponseDto(
            produto.Id, produto.Nome, produto.Descricao, produto.Preco, produto.CategoriaId,
            new CategoriaResponseDto(produto.Categoria.Id, produto.Categoria.Nome, produto.Categoria.Descricao)
        ));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var produto = await db.Produtos.FindAsync(id);
        if (produto is null)
            return NotFound();

        db.Produtos.Remove(produto);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
