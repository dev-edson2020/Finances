using System.ComponentModel.DataAnnotations;
using Finances.Core.Enums;
using Finances.Core.Models;
using Microsoft.VisualBasic.CompilerServices;

namespace Finances.Core.Requests.Transactions;

public class Transaction : Request
{
    public long Id { get; set; } 
    public string Title { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; } =  DateTime.Now;
    public DateTime? PaidOrReceivedAt { get; set; }
    public ETransactionType Type { get; set; } = ETransactionType.Deposit;
    public decimal Amount { get; set; } 
    public long CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}