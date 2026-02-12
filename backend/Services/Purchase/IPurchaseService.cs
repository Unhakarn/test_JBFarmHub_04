using Jbfarmhubbend.DTOs.Requests.Purchase;
using Jbfarmhubbend.DTOs.Responses.Purchase;
using Jbfarmhubbend.Models.Purchase;

namespace Jbfarmhubbend.Services.Purchase
{
    public interface IPurchaseService
    {
        Task<PurchaseRequestResponse> CreatePRAsync(CreatePurchaseRequest request, int userId);
        Task<PurchaseRequestResponse?> GetPRByIdAsync(int id);
        Task<List<PurchaseRequestResponse>> GetMyPRsAsync(int userId);
        Task<bool> SubmitPRAsync(int prId, int userId);
        Task<bool> UpdateStatusAsync(int prId, string status);
    }
}
