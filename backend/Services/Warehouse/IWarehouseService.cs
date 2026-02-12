using Jbfarmhubbend.DTOs.Requests.Warehouse;
using Jbfarmhubbend.DTOs.Responses.Warehouse;

namespace Jbfarmhubbend.Services.Warehouse
{
    public interface IWarehouseService
    {
        Task<bool> ReceiveStockAsync(ReceiveStockRequest request, int userId);
        Task<List<StockBalanceResponse>> GetStockBalancesAsync(int? warehouseId, int? itemId);
        Task<bool> TransferStockAsync(int fromWarehouseId, int toWarehouseId, int itemId, int? lotId, decimal quantity, int userId);
    }
}
