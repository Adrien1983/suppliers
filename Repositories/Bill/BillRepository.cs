using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;
using Suppliers.API.Repositories.Bill.Dtos;
using Suppliers.API.Repositories.Payment.Dtos;

namespace Suppliers.API.Repositories.Bill
{
    public class BillRepository : Repository<Models.Bill>, IBillRepository
    {
        private readonly ApplicationDbContext _context;
        public BillRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for Bill entity if needed
        public async Task<Models.Bill?> GetBillByAcumaticaReferenceNumber(string acumaticaReferenceNumber, string supplierUserId, string ownerUserId)
        {
            var existingBill = await _context.Bills
                .Include(b => b.SupplierUser) // Ensure SupplierUser is included in the query
                .FirstOrDefaultAsync(b => b.ReferenceNbr == acumaticaReferenceNumber
                && b.SupplierUser != null // Check if SupplierUser is not null
                && b.SupplierUserId == supplierUserId
                && b.SupplierUser.OwnerUserId == ownerUserId);

            return existingBill;
        }

        //public async Task<IEnumerable<Models.Bill>> GetBillsBySupplier(string supplierUserId)
        //{
        //    var bills = await _context.Bills
        //        .Include(b => b.BillDetails)
        //        .Include(b => b.Payments)
        //        .Where(b => b.SupplierUserId == supplierUserId).ToListAsync();

        //    return bills;
        //}

        public async Task<IEnumerable<BillWithDetailsOrPaymentsBySupplierDto>> GetBillsBySupplier(string supplierUserId)
        {
            return await _context.Bills
                .Where(b => b.SupplierUserId == supplierUserId)
                .Select(b => new BillWithDetailsOrPaymentsBySupplierDto
                {
                    BillId = b.BillId,
                    Vendor = b.Vendor,
                    Type = b.Type,
                    Status = b.Status,
                    CurrencyID = b.CurrencyID,
                    Terms = b.Terms,
                    ReferenceNbr = b.ReferenceNbr,
                    Date = b.Date,
                    DueDate = b.DueDate,
                    Amount = b.Amount,
                    Balance = b.Balance,
                    VendorRef = b.VendorRef,
                    HasDetails = b.BillDetails.Any(), // Check if there are any details
                    HasPayments = b.Payments.Any()   // Check if there are any payments
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<BillWithDetailsOrPaymentsByOwnerDto>> GetBillsByOwner(string ownerUserId)
        {
            return await _context.Bills
                .Where(b => b.SupplierUser != null && b.SupplierUser.OwnerUserId == ownerUserId)
                .Select(b => new BillWithDetailsOrPaymentsByOwnerDto
                {
                    BillId = b.BillId,
                    Vendor = b.Vendor,
                    Type = b.Type,
                    Status = b.Status,
                    CurrencyID = b.CurrencyID,
                    Terms = b.Terms,
                    ReferenceNbr = b.ReferenceNbr,
                    Date = b.Date,
                    DueDate = b.DueDate,
                    Amount = b.Amount,
                    Balance = b.Balance,
                    VendorRef = b.VendorRef,
                    HasDetails = b.BillDetails.Any(), // Check if there are any details
                    HasPayments = b.Payments.Any()   // Check if there are any payments
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<Models.Bill>> GetBillsForStatisticsBySupplier(string supplierUserId)
        {
            var bills = await _context.Bills
                .Where(b => b.SupplierUserId == supplierUserId).ToListAsync();

            return bills;
        }

        public async Task<IEnumerable<Models.Bill>> GetBillsForStatisticsByOwner(string ownerUserId)
        {
            var bills = await _context.Bills
                //.Include(b => b.SupplierUser)
                .Where(b => b.SupplierUser != null && b.SupplierUser.OwnerUserId == ownerUserId) // Added null check for SupplierUser
                .ToListAsync();

            return bills;
        }

        public async Task<IEnumerable<Models.Bill>> GetBillsByOwnerRemoveLogic(string ownerUserId)
        {
            var bills = await _context.Bills
                //.Include(b => b.SupplierUser)
                .Where(b => b.SupplierUser != null && b.SupplierUser.OwnerUserId == ownerUserId) // Added null check for SupplierUser
                .ToListAsync();

            return bills;
        }

        public async Task<IEnumerable<Models.BillDetail>> GetBillDetails(Guid billId)
        {
            return await _context.BillDetails
                .Where(bd => bd.BillId == billId)
                .ToListAsync();
        }

        //public async Task<IEnumerable<BillCalendarDto>> GetBillsForCalendarByOwner(string ownerUserId)
        //{
        //    var billsForCalendar = await _context.Bills
        //        .Where(b => b.SupplierUser != null && b.SupplierUser.OwnerUserId == ownerUserId) // Filter by OwnerUserId
        //        .GroupBy(b => new { Date = b.DueDate.Value.Date, b.Status }) // Handle nullable DueDate
        //        .Select(group => new BillCalendarDto
        //        {
        //            Date = group.Key.Date == DateTime.MinValue ? null : group.Key.Date, // Convert back to nullable if needed
        //            Status = group.Key.Status,
        //            Quantity = group.Count() // Count the number of bills in each group
        //        })
        //        .ToListAsync();

        //    return billsForCalendar;
        //}

        public async Task<IEnumerable<BillCalendarDto>> GetBillsForCalendarByOwner(string ownerUserId)
        {
            var currentYear = DateTime.UtcNow.Year;

            var billsForCalendar = await _context.Bills
                .Where(b => b.SupplierUser != null
                            && b.SupplierUser.OwnerUserId == ownerUserId
                            && b.DueDate.HasValue // Ensure DueDate is not null
                            && b.DueDate.Value.Year >= currentYear - 1 // Include one year before
                            && b.DueDate.Value.Year <= currentYear + 1) // Include one year after
                .GroupBy(b => new { Date = b.DueDate.Value.Date, b.Status }) // Group by Date (ignoring time) and Status
                .Select(group => new BillCalendarDto
                {
                    Date = group.Key.Date == DateTime.MinValue ? null : group.Key.Date, // Convert back to nullable if needed
                    Status = group.Key.Status,
                    Quantity = group.Count() // Count the number of bills in each group
                })
                .ToListAsync();

            return billsForCalendar;
        }

    }
}
