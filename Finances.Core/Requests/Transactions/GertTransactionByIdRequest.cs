using System.ComponentModel.DataAnnotations;
using Finances.Core.Enums;

namespace Finances.Core.Requests.Transactions;

public class GetTransactionByIdRequest : Request
{
    public long Id { get; set; }
}