using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualBasic;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.PurchaseOrder;
using Suppliers.API.Repositories.User;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Suppliers.API.Services
{
    public class BillSyncService : IBillSyncService
    {
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IBillRepository _billRepository;
        public BillSyncService(IBillRepository billRepository, IPurchaseOrderRepository purchaseOrderRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository)
        {
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _billRepository = billRepository;
        }

        public async Task SyncBillAsync(List<BillApi> billApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var billApi in billApis)
            {
                //VendorID is required
                if (billApi.Vendor == null || string.IsNullOrEmpty(billApi.Vendor.Value)) 
                    continue;

                //ReferenceNbr is required
                if (billApi.ReferenceNbr == null || string.IsNullOrEmpty(billApi.ReferenceNbr.Value))
                    continue;

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(billApi.Vendor.Value, ownerUserId);

                //the supplier data must already exist
                if (existingSupplierData == null)
                    continue;

                var existingBill = await _billRepository.GetBillByAcumaticaReferenceNumber(billApi.ReferenceNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                if (existingBill == null)
                {
                    // Create new Bill
                    existingBill = new Bill
                    {
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,

                        AcumaticaId = billApi.Id,
                        ReferenceNbr = billApi.ReferenceNbr.Value,
                        Vendor = billApi.Vendor.Value,

                        Type = billApi.Type.Value,
                        Status = billApi.Status.Value,
                        //Date = billApi.Date.Value,
                        Date = DateTimeOffset.TryParse(billApi.Date?.Value, out var dtoDate) ? (DateTime?)dtoDate.DateTime : (DateTime?)null,
                        //Date = DateTimeOffset.Parse(billApi.Date.Value).UtcDateTime,
                        VendorRef = billApi.VendorRef.Value,
                        CurrencyID = billApi.CurrencyID.Value,
                        Terms = billApi.Terms.Value,
                        //DueDate = billApi.DueDate.Value,
                        DueDate = DateTimeOffset.TryParse(billApi.DueDate?.Value, out var dtoDueDate) ? (DateTime?)dtoDueDate.DateTime : (DateTime?)null,
                        //DueDate = DateTimeOffset.Parse(billApi.DueDate.Value).UtcDateTime,
                        Amount = billApi.Amount.Value,
                        Balance = billApi.Balance.Value,

                        SupplierUser = existingSupplierData.SupplierUser,
                    };

                    await _billRepository.AddAsyncWithoutSaving(existingBill);
                }
                else
                {
                    existingBill.UpdatedAt = dateTime;

                    existingBill.AcumaticaId = billApi.Id;
                    existingBill.ReferenceNbr = billApi.ReferenceNbr.Value;
                    existingBill.Vendor = billApi.Vendor.Value;

                    existingBill.Type = billApi.Type.Value;
                    existingBill.Status = billApi.Status.Value;
                    //existingBill.Date = billApi.Date.Value;
                    existingBill.Date = DateTimeOffset.TryParse(billApi.Date?.Value, out var dtoDate) ? (DateTime?)dtoDate.DateTime : (DateTime?)null;
                    //existingBill.Date = DateTimeOffset.Parse(billApi.Date.Value).UtcDateTime;
                    existingBill.VendorRef = billApi.VendorRef.Value;
                    existingBill.CurrencyID = billApi.CurrencyID.Value;
                    existingBill.Terms = billApi.Terms.Value;
                    //existingBill.DueDate = billApi.DueDate.Value;
                    existingBill.DueDate = DateTimeOffset.TryParse(billApi.DueDate?.Value, out var dtoDueDate) ? (DateTime?)dtoDueDate.DateTime : (DateTime?)null;
                    //existingBill.DueDate = DateTimeOffset.Parse(billApi.DueDate.Value).UtcDateTime;
                    existingBill.Amount = billApi.Amount.Value;
                    existingBill.Balance = billApi.Balance.Value;

                    existingBill.SupplierUser = existingSupplierData.SupplierUser;
                }
            }

            await _billRepository.SaveAsync();
        }

        public async Task RemoveOldBillGroupsAsync(string ownerUserId)
        {
            // Get all Bills for the owner  
            var allBills = await _billRepository.GetBillsByOwnerRemoveLogic(ownerUserId);

            // Ensure allBills is not null before proceeding  
            if (allBills == null || !allBills.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allBills.Max(bd => bd.UpdatedAt);

            // Find all Bills where UpdatedAt is less than the maximum
            var toDelete = allBills.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var bill in toDelete)
            {
                //await _billRepository.DeleteAsync(bill.BillId);
                await _billRepository.DeleteAsyncWithoutSaving(bill.BillId);
            }

            await _billRepository.SaveAsync();
        }
    }

}
