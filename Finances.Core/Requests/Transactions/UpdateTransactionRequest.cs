using System.ComponentModel.DataAnnotations;
using Finances.Core.Enums;

namespace Finances.Core.Requests.Transactions;

public class UpdateTransactionRequest : Request
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Título inválido ")]
    [MaxLength(100, ErrorMessage = "O título deve conter até 100 caracteres")]
    public string Title { get; set; } =  string.Empty;

    [Required(ErrorMessage = "Típo inválido ")]
    public ETransactionType Type { get; set; } = ETransactionType.Deposit;
    
    [Required(ErrorMessage = "Valor inválido")]
    public decimal Amount { get; set; } 
    
    [Required(ErrorMessage = "Categoria inválida")]
    public long CategoryId { get; set; }
    
    [Required(ErrorMessage = "Data inválida")]
    public DateTime? PaidOrReceivedAt { get; set; }
}