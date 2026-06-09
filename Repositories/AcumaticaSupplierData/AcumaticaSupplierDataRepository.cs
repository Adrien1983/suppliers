using Microsoft.EntityFrameworkCore;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSupplierData.Dtos;
using System.Numerics;

namespace Suppliers.API.Repositories.AcumaticaSupplierData
{
    public class AcumaticaSupplierDataRepository : Repository<Models.AcumaticaSupplierData>, IAcumaticaSupplierDataRepository
    {
        private readonly ApplicationDbContext _context;
        public AcumaticaSupplierDataRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for AcumaticaSupplierData entity if needed
        public async Task<Models.AcumaticaSupplierData?> GetAcumaticaSupplierDataByVendorId(string vendorId, string ownerUserId)
        {
            var existingSupplierData = await _context.AcumaticaSuppliersData
                .Include(acsupdata => acsupdata.AcumaticaSupplierAddressData)
                .Include(acsupdata => acsupdata.SupplierUser)
                .FirstOrDefaultAsync(acsupdata => acsupdata.VendorID == vendorId && acsupdata.SupplierUser.OwnerUserId == ownerUserId);

            return existingSupplierData;
        }

        public async Task<Models.AcumaticaSupplierData?> GetAcumaticaSupplierDataBySupplierUserId(string supplierUserId)
        {
            var supplierData = await _context.AcumaticaSuppliersData
                .FirstOrDefaultAsync(acsupdata => acsupdata.SupplierUserId == supplierUserId);

            return supplierData;
        }

        public async Task<IEnumerable<Models.AcumaticaSupplierData>> GetVendorsByOwnerRemoveLogic(string ownerUserId)
        {
            var vendors = await _context.AcumaticaSuppliersData
                .Where(acsupdata => acsupdata.SupplierUser != null && acsupdata.SupplierUser.OwnerUserId == ownerUserId) // Added null check for SupplierUser
                .ToListAsync();

            return vendors;
        }

        public async Task<IEnumerable<AccSuppDataWithPOOrBillsOrPaymentsOrReceptionsByOwnerDto>> GetVendorsByOwner(string ownerUserId)
        {
            return await _context.AcumaticaSuppliersData
                .Where(acsupdata => acsupdata.SupplierUser != null && acsupdata.SupplierUser.OwnerUserId == ownerUserId)
                .Select(acsupdata => new AccSuppDataWithPOOrBillsOrPaymentsOrReceptionsByOwnerDto
                {
                    AcumaticaSupplierDataId = acsupdata!.AcumaticaSupplierDataId.ToString(),
                    VendorID = acsupdata.VendorID!,
                    VendorName = acsupdata.VendorName!,
                    Email = acsupdata.Email!,
                    Phone1 = acsupdata.Phone1!,
                    Phone1Type = acsupdata.Phone1Type!,
                    Phone2 = acsupdata.Phone2!,
                    Phone2Type = acsupdata.Phone2Type!,
                    CurrencyID = acsupdata.CurrencyID!,
                    TaxRegistrationID = acsupdata.TaxRegistrationID!,
                    HasPurchaseOrders = acsupdata.SupplierUser.PurchaseOrders.Any(),// != null && acsupdata.SupplierUser.PurchaseOrders.Count > 0,
                    HasBills = acsupdata.SupplierUser.Bills.Any(), //!= null && acsupdata.SupplierUser.Bills.Count > 0,
                    HasPayments = acsupdata.SupplierUser.Payments.Any(), //!= null && acsupdata.SupplierUser.Payments.Count > 0,
                    HasReceptions = acsupdata.SupplierUser.Receptions.Any() //!= null && acsupdata.SupplierUser.Receptions.Count > 0,

                    //AcumaticaSupplierDataId = acsupdata.AcumaticaSupplierDataId,
                    //HasPurchaseOrders = acsupdata.SupplierUser.PurchaseOrders.Any(),
                    //HasBills = acsupdata.SupplierUser.Bills.Any(),
                    //HasPayments = acsupdata.SupplierUser.Payments.Any(),
                    //HasReceptions = acsupdata.SupplierUser.Receptions.Any()
                })
                .ToListAsync();
        }

        /*public async Task<IEnumerable<Models.AcumaticaSupplierData>> GetVendorsByOwner(string ownerUserId)
        {
            var vendors = await _context.AcumaticaSuppliersData
                .Include(acsupdata => acsupdata.SupplierUser)
                    .ThenInclude(su => su.PurchaseOrders)
                .Include(acsupdata => acsupdata.SupplierUser)
                    .ThenInclude(su => su.Bills)
                .Include(acsupdata => acsupdata.SupplierUser)
                    .ThenInclude(su => su.Payments)
                .Include(acsupdata => acsupdata.SupplierUser)
                    .ThenInclude(su => su.Receptions)
                .Where(acsupdata => acsupdata.SupplierUser != null && acsupdata.SupplierUser.OwnerUserId == ownerUserId)
                .ToListAsync();

            return vendors;
        }*/
    }
}
