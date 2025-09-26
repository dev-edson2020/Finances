using System.ComponentModel.DataAnnotations;

namespace Finances.Core.Requests.Categories;

public class CreateCategoryRequest : Request
{
    [Required(ErrorMessage = "Título inválido ")]
    [MaxLength(100, ErrorMessage = "O título deve conter até 100 caracteres")]
    public string Title { get; set; } =  string.Empty;
    
    [Required(ErrorMessage = "Descrição inválida")]
    public string Description { get; set; } = string.Empty;
}