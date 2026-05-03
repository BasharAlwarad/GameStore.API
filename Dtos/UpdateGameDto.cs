using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record UpdateGameDto(
    [property: Required]
    [property: StringLength(100, MinimumLength = 2)]
    string Name,

    [property: Required]
    [property: StringLength(50, MinimumLength = 2)]
    string Genre,

    [property: Range(typeof(decimal), "0.01", "999999.99")]
    decimal Price,

    DateOnly ReleaseDate
);