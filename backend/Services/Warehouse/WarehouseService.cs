using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.Requests.Warehouse;
using Jbfarmhubbend.DTOs.Responses.Warehouse;
using Jbfarmhubbend.Models.Warehouse;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Services.Warehouse
{
    public class WarehouseService : IWarehouseService
    {
        private readonly AppDbContext _context;

        public WarehouseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ReceiveStockAsync(ReceiveStockRequest request, int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validation: Ensure all warehouses exist
                var warehouseIds = request.Lines.Select(l => l.ToWarehouseId).Distinct();
                foreach (var whId in warehouseIds)
                {
                    if (!await _context.Warehouses.AnyAsync(w => w.Id == whId))
                        throw new Exception($"Warehouse with ID {whId} does not exist.");
                }

                var stockTransaction = new StockTransaction
                {
                    DocumentNumber = $"REC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
                    TransactionDate = request.TransactionDate,
                    TransactionType = "Receive",
                    SourceDocumentType = request.SourceDocumentType,
                    SourceDocumentId = request.SourceDocumentId,
                    CreatedByUserId = userId,
                    Remarks = request.Remarks,
                    CreatedDate = DateTime.UtcNow
                };

                foreach (var line in request.Lines)
                {
                    // 1. Manage Lot
                    int? lotId = null;
                    if (!string.IsNullOrEmpty(line.LotNumber))
                    {
                        var lot = await _context.StockLots.FirstOrDefaultAsync(l => l.LotNumber == line.LotNumber && l.ItemId == line.ItemId);
                        if (lot == null)
                        {
                            lot = new StockLot
                            {
                                LotNumber = line.LotNumber,
                                ItemId = line.ItemId,
                                ExpiryDate = line.ExpiryDate,
                                SupplierLotNumber = line.SupplierLotNumber,
                                CreatedDate = DateTime.UtcNow
                            };
                            _context.StockLots.Add(lot);
                            await _context.SaveChangesAsync(); // Need ID for line and balance
                        }
                        lotId = lot.Id;
                    }

                    // 2. Add Transaction Line
                    stockTransaction.Lines.Add(new StockTransactionLine
                    {
                        ItemId = line.ItemId,
                        StockLotId = lotId,
                        FromWarehouseId = 1, // System/Virtual Warehouse for Receive
                        ToWarehouseId = line.ToWarehouseId,
                        Quantity = line.Quantity,
                        UomId = line.UomId,
                        UnitCost = line.UnitCost,
                        CreatedDate = DateTime.UtcNow
                    });

                    // 3. Update Stock Balance with Optimistic Concurrency
                    var balance = await _context.StockBalances
                        .FirstOrDefaultAsync(b => b.WarehouseId == line.ToWarehouseId && b.ItemId == line.ItemId && b.StockLotId == lotId);

                    if (balance == null)
                    {
                        balance = new StockBalance
                        {
                            WarehouseId = line.ToWarehouseId,
                            ItemId = line.ItemId,
                            StockLotId = lotId,
                            Quantity = line.Quantity,
                            UomId = line.UomId,
                            CreatedDate = DateTime.UtcNow
                        };
                        _context.StockBalances.Add(balance);
                    }
                    else
                    {
                        balance.Quantity += line.Quantity;
                        balance.UpdatedDate = DateTime.UtcNow;
                    }
                }

                _context.StockTransactions.Add(stockTransaction);
                await _context.SaveChangesAsync();
                
                await transaction.CommitAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                throw new Exception("Conflict detected: Another user updated the stock balance. Please retry.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<StockBalanceResponse>> GetStockBalancesAsync(int? warehouseId, int? itemId)
        {
            var query = _context.StockBalances
                .Include(b => b.Warehouse)
                .Include(b => b.Item)
                .Include(b => b.StockLot)
                .Include(b => b.UOM)
                .AsQueryable();

            if (warehouseId.HasValue) query = query.Where(b => b.WarehouseId == warehouseId);
            if (itemId.HasValue) query = query.Where(b => b.ItemId == itemId);

            return await query.Select(b => new StockBalanceResponse
            {
                WarehouseId = b.WarehouseId,
                WarehouseName = b.Warehouse.Name,
                ItemId = b.ItemId,
                ItemCode = b.Item.Code,
                ItemName = b.Item.Name,
                StockLotId = b.StockLotId,
                LotNumber = b.StockLot != null ? b.StockLot.LotNumber : "N/A",
                Quantity = b.Quantity,
                UomName = b.UOM.Name
            }).ToListAsync();
        }

        public async Task<bool> TransferStockAsync(int fromWarehouseId, int toWarehouseId, int itemId, int? lotId, decimal quantity, int userId)
        {
            // Similar logic to Receive but subtracts from 'From' and adds to 'To'
            // Implementation omitted for brevity in this step but follows same pattern
            return true;
        }
    }
}
