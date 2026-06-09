using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;
using Suppliers.API.Models;
using Suppliers.API.Repositories.Payment.Dtos;

namespace Suppliers.API.Repositories.Payment
{
    public class PaymentRepository : Repository<Models.Payment>, IPaymentRepository
    {
        private readonly ApplicationDbContext _context;
        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for Payment entity if needed
        public async Task<Models.Payment?> GetPaymentByAcumaticaReferenceNumber(string acumaticaReferenceNumber, string supplierUserId, string ownerUserId)
        {
            var existingPayment = await _context.Payments
                .Include(p => p.SupplierUser)
                .FirstOrDefaultAsync(p => p.ReferenceNbr == acumaticaReferenceNumber
                && p.SupplierUser != null
                && p.SupplierUserId == supplierUserId
                && p.SupplierUser.OwnerUserId == ownerUserId);

            return existingPayment;
        }

        public async Task<IEnumerable<Models.Payment>> GetPaymentsBySupplier(string supplierUserId)
        {
            var payments = await _context.Payments
                .Where(p => p.SupplierUserId == supplierUserId).ToListAsync();

            return payments;
        }

        public async Task<IEnumerable<Models.Payment>> GetPaymentsByOwner(string ownerUserId)
        {
            var payments = await _context.Payments
                .Where(p => p.SupplierUser != null && p.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return payments;
        }

        public async Task<IEnumerable<Models.Payment>> GetPaymentsByOwnerRemoveLogic(string ownerUserId)
        {
            var payments = await _context.Payments
                .Where(p => p.SupplierUser != null && p.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return payments;
        }

        public async Task<IEnumerable<Models.Payment>> GetPaymentsForStatisticsBySupplier(string supplierUserId)
        {
            var payments = await _context.Payments
                .Where(p => p.SupplierUserId == supplierUserId).ToListAsync();

            return payments;
        }

        public async Task<IEnumerable<Models.Payment>> GetPaymentsForStatisticsByOwner(string ownerUserId)
        {
            var payments = await _context.Payments
                //.Include(p => p.SupplierUser)
                .Where(p => p.SupplierUser != null && p.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return payments;
        }

        //public async Task<IEnumerable<PaymentCalendarDto>> GetPaymentsForCalendarByOwner(string ownerUserId)
        //{
        //    var paymentsForCalendar = await _context.Payments
        //        .Where(p => p.SupplierUser != null && p.SupplierUser.OwnerUserId == ownerUserId) // Filter by OwnerUserId
        //        .GroupBy(p => new { Date = p.ApplicationDate.Value.Date, p.Status }) // Group by Date (ignoring time) and Status
        //        .Select(group => new PaymentCalendarDto
        //        {
        //            Date = group.Key.Date, // Use the grouped date
        //            Status = group.Key.Status,
        //            Quantity = group.Count() // Count the number of payments in each group
        //        })
        //        .ToListAsync();

        //    return paymentsForCalendar;
        //}

        public async Task<IEnumerable<PaymentCalendarDto>> GetPaymentsForCalendarByOwner(string ownerUserId)
        {
            var currentYear = DateTime.UtcNow.Year;

            var paymentsForCalendar = await _context.Payments
                .Where(p => p.SupplierUser != null
                            && p.SupplierUser.OwnerUserId == ownerUserId
                            && p.ApplicationDate.HasValue // Ensure ApplicationDate is not null
                            && p.ApplicationDate.Value.Year >= currentYear - 1 // Include one year before
                            && p.ApplicationDate.Value.Year <= currentYear + 1) // Include one year after
                .GroupBy(p => new { Date = p.ApplicationDate.Value.Date, p.Status }) // Group by Date (ignoring time) and Status
                .Select(group => new PaymentCalendarDto
                {
                    Date = group.Key.Date, // Use the grouped date
                    Status = group.Key.Status,
                    Quantity = group.Count() // Count the number of payments in each group
                })
                .ToListAsync();

            return paymentsForCalendar;
        }

    }
}
