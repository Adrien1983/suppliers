using Microsoft.EntityFrameworkCore;
using Suppliers.API.Data;

namespace Suppliers.API.Repositories.AcumaticaSupplierAddressData
{
    public class AcumaticaSupplierAddressDataRepository : Repository<Models.AcumaticaSupplierAddressData>, IAcumaticaSupplierAddressDataRepository
    {
        private readonly ApplicationDbContext _context;
        public AcumaticaSupplierAddressDataRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        // Implement specific methods for AcumaticaSupplierAddressData entity if needed

        public async Task<IEnumerable<Models.AcumaticaSupplierAddressData>> GetSupplierAddressDataByOwnerRemoveLogic(string ownerUserId)
        {
            var existingSuppliersAddressData = await _context.AcumaticaSuppliersAddressData
                //.Include(b => b.SupplierUser)
                .Where(sad => sad.AcumaticaSupplierData != null && sad.AcumaticaSupplierData.SupplierUser != null && sad.AcumaticaSupplierData.SupplierUser.OwnerUserId == ownerUserId) // Added null check for SupplierUser
                .ToListAsync();

            return existingSuppliersAddressData;
        }
    }
}
