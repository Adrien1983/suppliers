using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Payment.Dtos;
using Suppliers.API.Repositories.PurchaseOrder.Dtos;

namespace Suppliers.API.Repositories.PurchaseOrder
{
    public class PurchaseOrderRepository : Repository<Models.PurchaseOrder>, IPurchaseOrderRepository
    {
        private readonly ApplicationDbContext _context;
        public PurchaseOrderRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for PurchaseOrder entity if needed
        public async Task<Models.PurchaseOrder?> GetPurchaseOrderByOrderNumber(string orderNumber, string supplierUserId, string ownerUserId)
        {
            var existingPurchaseOrder = await _context.PurchaseOrders
                .Include(po => po.SupplierUser)
                .FirstOrDefaultAsync(po => po.OrderNbr == orderNumber
                && po.SupplierUser != null
                && po.SupplierUserId == supplierUserId
                && po.SupplierUser.OwnerUserId == ownerUserId);

            return existingPurchaseOrder;
        }

        //public async Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersBySupplier(string supplierUserId)
        //{
        //    var purchaseOrders = await _context.PurchaseOrders
        //        .Include(po => po.PurchaseOrderDetails)
        //        .Include(po => po.Receptions)
        //        .Where(po => po.SupplierUserId == supplierUserId).ToListAsync();

        //    return purchaseOrders;
        //}

        public async Task<IEnumerable<PurchaseOrderWithDetailsOrReceptionsBySupplierDto>> GetPurchaseOrdersBySupplier(string supplierUserId)
        {
            return await _context.PurchaseOrders
                .Where(po => po.SupplierUserId == supplierUserId)
                .Select(po => new PurchaseOrderWithDetailsOrReceptionsBySupplierDto
                {
                    PurchaseOrderId = po.PurchaseOrderId,
                    OrderNbr = po.OrderNbr!,
                    VendorID = po.VendorID!,
                    Type = po.Type!,
                    Date = po.Date,
                    PromisedOn = po.PromisedOn,
                    CurrencyID = po.CurrencyID!,
                    Status = po.Status!,
                    OrderTotal = po.OrderTotal,
                    HasDetails = po.PurchaseOrderDetails.Any(), // Ensure collection is not null
                    HasReceptions = po.Receptions.Any() // Ensure collection is not null
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PurchaseOrderWithDetailsOrReceptionsByOwnerDto>> GetPurchaseOrdersByOwner(string ownerUserId)
        {
            return await _context.PurchaseOrders
                .Where(po => po.SupplierUser != null && po.SupplierUser.OwnerUserId == ownerUserId) // Filter by OwnerUserId
                .Select(po => new PurchaseOrderWithDetailsOrReceptionsByOwnerDto
                {
                    PurchaseOrderId = po.PurchaseOrderId,
                    OrderNbr = po.OrderNbr!,
                    VendorID = po.VendorID!,
                    Type = po.Type!,
                    Date = po.Date,
                    PromisedOn = po.PromisedOn,
                    CurrencyID = po.CurrencyID!,
                    Status = po.Status!,
                    OrderTotal = po.OrderTotal,
                    HasDetails = po.PurchaseOrderDetails.Any(), // Ensure collection is not null
                    HasReceptions = po.Receptions.Any() // Ensure collection is not null
                })
                .ToListAsync();
        }


        public async Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersForStatisticsBySupplier(string supplierUserId)
        {
            var purchaseOrders = await _context.PurchaseOrders
                .Where(po => po.SupplierUserId == supplierUserId).ToListAsync();

            return purchaseOrders;
        }

        public async Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersForStatisticsByOwner(string ownerUserId)
        {
            var purchaseOrders = await _context.PurchaseOrders
                .Include(po => po.SupplierUser)
                .Where(po => po.SupplierUser != null && po.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return purchaseOrders;
        }

        public async Task<IEnumerable<Models.PurchaseOrder>> GetPurchaseOrdersByOwnerRemoveLogic(string ownerUserId)
        {
            var purchaseOrders = await _context.PurchaseOrders
                .Include(po => po.SupplierUser)
                .Where(po => po.SupplierUser != null && po.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return purchaseOrders;
        }


        public async Task<IEnumerable<Models.PurchaseOrderDetail>> GetPurchaseOrderDetails(Guid purchaseOrderId)
        {
            return await _context.PurchaseOrderDetails
                .Where(pod => pod.PurchaseOrderId == purchaseOrderId)
                .ToListAsync();
        }

        //public async Task<IEnumerable<PurchaseOrderCalendarDto>> GetPurchaseOrdersForCalendarByOwner(string ownerUserId)
        //{
        //    var purchaseOrdersForCalendar = await _context.PurchaseOrders
        //        .Where(po => po.SupplierUser != null && po.SupplierUser.OwnerUserId == ownerUserId) // Filter by OwnerUserId
        //        .GroupBy(po => new { Date = po.PromisedOn.Value.Date, po.Status }) // Group by Date (ignoring time) and Status
        //        .Select(group => new PurchaseOrderCalendarDto
        //        {
        //            Date = group.Key.Date, // Use the grouped date
        //            Status = group.Key.Status,
        //            Quantity = group.Count() // Count the number of purchase orders in each group
        //        })
        //        .ToListAsync();

        //    return purchaseOrdersForCalendar;
        //}

        public async Task<IEnumerable<PurchaseOrderCalendarDto>> GetPurchaseOrdersForCalendarByOwner(string ownerUserId)
        {
            var currentYear = DateTime.UtcNow.Year;

            var purchaseOrdersForCalendar = await _context.PurchaseOrders
                .Where(po => po.SupplierUser != null
                             && po.SupplierUser.OwnerUserId == ownerUserId
                             && po.PromisedOn.HasValue // Ensure PromisedOn is not null
                             && po.PromisedOn.Value.Year >= currentYear - 1 // Include one year before
                             && po.PromisedOn.Value.Year <= currentYear + 1) // Include one year after
                .GroupBy(po => new { Date = po.PromisedOn.Value.Date, po.Status }) // Group by Date (ignoring time) and Status
                .Select(group => new PurchaseOrderCalendarDto
                {
                    Date = group.Key.Date, // Use the grouped date
                    Status = group.Key.Status,
                    Quantity = group.Count() // Count the number of purchase orders in each group
                })
                .ToListAsync();

            return purchaseOrdersForCalendar;
        }

    }
}
