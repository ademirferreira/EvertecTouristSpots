using System.ComponentModel.DataAnnotations;

namespace EvertecTouristSpots.Shared.Request;

public class CreateTouristSpotRequest
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória")]
    [StringLength(100, ErrorMessage = "A descrição deve ter no máximo 100 caracteres")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "A localização é obrigatória")]
    [StringLength(200, ErrorMessage = "A localização deve ter no máximo 200 caracteres")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "A cidade é obrigatória")]
    [StringLength(100, ErrorMessage = "A cidade deve ter no máximo 100 caracteres")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "O estado é obrigatório")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "O estado deve ter 2 caracteres (UF)")]
    [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "O estado deve ser uma UF válida (ex: SP, RJ)")]
    public string State { get; set; } = string.Empty;
}
