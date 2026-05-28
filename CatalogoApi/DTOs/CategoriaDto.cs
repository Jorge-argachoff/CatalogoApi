using System.ComponentModel.DataAnnotations;

namespace CatalogoApi.DTOs;

public record CategoriaRequestDto(
    [Required, MinLength(5)] string Nome,
    string? Descricao
);

public record CategoriaResponseDto(int Id, string Nome, string? Descricao);
