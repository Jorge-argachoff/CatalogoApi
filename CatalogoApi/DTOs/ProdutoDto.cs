using System.ComponentModel.DataAnnotations;

namespace CatalogoApi.DTOs;

public record ProdutoRequestDto(
    [Required, MinLength(5)] string Nome,
    string? Descricao,
    [Range(0.01, double.MaxValue)] decimal Preco,
    int CategoriaId
);

public record ProdutoResponseDto(
    int Id,
    string Nome,
    string? Descricao,
    decimal Preco,
    int CategoriaId,
    CategoriaResponseDto? Categoria
);
