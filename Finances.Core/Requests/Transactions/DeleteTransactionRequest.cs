using System.ComponentModel.DataAnnotations;
using Finances.Core.Enums;

namespace Finances.Core.Requests.Transactions;

public class DeleteTransactionRequest : Request
{
    public long Id { get; set; }
}