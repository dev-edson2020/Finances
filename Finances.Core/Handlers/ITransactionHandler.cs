using Finances.Core.Requests.Categories;
using Finances.Core.Requests.Transactions;
using Finances.Core.Responses;
using Transaction = Finances.Core.Models.Transaction;

namespace Finances.Core;

public interface ITransactionHandler
{
    Task<Response<Transaction?>> CreateAsync(CreateCategoryRequest request);
    Task<Response<Transaction?>> UpdateAsync(UpdateCategoryRequest request);
    Task<Response<Transaction?>> DeleteAsync(DeleteCategoryRequest request);
    Task<Response<Transaction?>> GetByIdAsync(GetCategoryByIdRequest request);
    Task<PagedResponse<List<Transaction>?>> GetByPeriodAsync(GetTransactionsByPeriodRequest request);
}