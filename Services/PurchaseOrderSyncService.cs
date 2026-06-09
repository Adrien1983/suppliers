using Azure.Core;
using MediatR;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.PurchaseOrder;
using Suppliers.API.Repositories.User;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Suppliers.API.Services
{
    public class PurchaseOrderSyncService : IPurchaseOrderSyncService
    {
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        public PurchaseOrderSyncService(IPurchaseOrderRepository purchaseOrderRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository)
        {
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task SyncPurchaseOrderAsync(List<PurchaseOrderApi> purchaseOrderApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var purchaseOrderApi in purchaseOrderApis)
            {
                //VendorID is required
                if (purchaseOrderApi.VendorID == null || string.IsNullOrEmpty(purchaseOrderApi.VendorID.Value)) 
                    continue;

                //OrderNbr is required
                if (purchaseOrderApi.OrderNbr == null || string.IsNullOrEmpty(purchaseOrderApi.OrderNbr.Value))
                    continue;

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(purchaseOrderApi.VendorID.Value, ownerUserId);

                //the supplier data must already exist
                if (existingSupplierData == null)
                    continue;

                var existingPurchaseOrder = await _purchaseOrderRepository.GetPurchaseOrderByOrderNumber(purchaseOrderApi.OrderNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                if (existingPurchaseOrder == null)
                {
                    // Create new PurchaseOrder
                    existingPurchaseOrder = new PurchaseOrder
                    {
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,
                      
                        AcumaticaId = purchaseOrderApi.Id,
                        OrderNbr = purchaseOrderApi.OrderNbr.Value,
                        VendorID = purchaseOrderApi.VendorID.Value,

                        Type = purchaseOrderApi.Type.Value,
                        //Date = purchaseOrderApi.Date.Value,
                        //Date = DateTimeOffset.Parse(purchaseOrderApi.Date.Value).UtcDateTime,
                        Date = DateTimeOffset.TryParse(purchaseOrderApi.Date?.Value, out var dtoDate) ? (DateTime?)dtoDate.DateTime : (DateTime?)null,
                        //PromisedOn = purchaseOrderApi.PromisedOn.Value,
                        //PromisedOn = DateTimeOffset.Parse(purchaseOrderApi.PromisedOn.Value).UtcDateTime,
                        PromisedOn = DateTimeOffset.TryParse(purchaseOrderApi.PromisedOn?.Value, out var dtoPromisedOn) ? (DateTime?)dtoPromisedOn.DateTime : (DateTime?)null,
                        CurrencyID = purchaseOrderApi.CurrencyID.Value,
                        Status = purchaseOrderApi.Status.Value,
                        OrderTotal = purchaseOrderApi.OrderTotal.Value,

                        SupplierUser = existingSupplierData.SupplierUser,
                    };

                    await _purchaseOrderRepository.AddAsyncWithoutSaving(existingPurchaseOrder);
                }
                else
                {
                    existingPurchaseOrder.UpdatedAt = dateTime;

                    existingPurchaseOrder.AcumaticaId = purchaseOrderApi.Id;
                    existingPurchaseOrder.OrderNbr = purchaseOrderApi.OrderNbr.Value;
                    existingPurchaseOrder.VendorID = purchaseOrderApi.VendorID.Value;

                    existingPurchaseOrder.Type = purchaseOrderApi.Type.Value;
                    //existingPurchaseOrder.Date = purchaseOrderApi.Date.Value;
                    //existingPurchaseOrder.Date = DateTimeOffset.Parse(purchaseOrderApi.Date.Value).UtcDateTime;
                    existingPurchaseOrder.Date = DateTimeOffset.TryParse(purchaseOrderApi.Date?.Value, out var dtoDate) ? (DateTime?)dtoDate.DateTime : (DateTime?)null;
                    //existingPurchaseOrder.PromisedOn = purchaseOrderApi.PromisedOn.Value;
                    //existingPurchaseOrder.PromisedOn = DateTimeOffset.Parse(purchaseOrderApi.PromisedOn.Value).UtcDateTime;
                    existingPurchaseOrder.PromisedOn = DateTimeOffset.TryParse(purchaseOrderApi.PromisedOn?.Value, out var dtoPromisedOn) ? (DateTime?)dtoPromisedOn.DateTime : (DateTime?)null;
                    existingPurchaseOrder.CurrencyID = purchaseOrderApi.CurrencyID.Value;
                    existingPurchaseOrder.Status = purchaseOrderApi.Status.Value;
                    existingPurchaseOrder.OrderTotal = purchaseOrderApi.OrderTotal.Value;

                    existingPurchaseOrder.SupplierUser = existingSupplierData.SupplierUser;
                }
            }

            await _purchaseOrderRepository.SaveAsync();
        }

        public async Task RemoveOldPurchaseOrderGroupsAsync(string ownerUserId)
        {
            // Get all PO for the owner  
            var allPO = await _purchaseOrderRepository.GetPurchaseOrdersByOwnerRemoveLogic(ownerUserId);

            // Ensure allPO is not null before proceeding  
            if (allPO == null || !allPO.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allPO.Max(bd => bd.UpdatedAt);

            // Find all Purchase Orders where UpdatedAt is less than the maximum
            var toDelete = allPO.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var po in toDelete)
            {
                //await _purchaseOrderRepository.DeleteAsync(po.PurchaseOrderId);
                await _purchaseOrderRepository.DeleteAsyncWithoutSaving(po.PurchaseOrderId);
            }
            await _purchaseOrderRepository.SaveAsync();
        }
    }

}
