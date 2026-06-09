using Azure.Core;
using MediatR;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.PurchaseOrder;
using Suppliers.API.Repositories.PurchaseOrderDetail;
using Suppliers.API.Repositories.User;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Suppliers.API.Services
{
    public class PurchaseOrderDetailSyncService : IPurchaseOrderDetailSyncService
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseOrderDetailRepository _purchaseOrderDetailRepository;
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        public PurchaseOrderDetailSyncService(IPurchaseOrderDetailRepository purchaseOrderDetailRepository, IPurchaseOrderRepository purchaseOrderRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
        }

        public async Task SyncPurchaseOrderDetailAsync(List<PurchaseOrderApi> purchaseOrderApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var purchaseOrderApi in purchaseOrderApis)
            {
                //OrderNbr is required
                if (purchaseOrderApi.OrderNbr == null || string.IsNullOrEmpty(purchaseOrderApi.OrderNbr.Value))
                    continue;

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(purchaseOrderApi.VendorID.Value, ownerUserId);

                //the supplier data must already exist
                if (existingSupplierData == null)
                    continue;

                var existingPurchaseOrder = await _purchaseOrderRepository.GetPurchaseOrderByOrderNumber(purchaseOrderApi.OrderNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                //the purchase order must already exist
                if (existingPurchaseOrder == null)
                    continue;

                if (purchaseOrderApi.Details != null)
                {
                    foreach (var detail in purchaseOrderApi.Details)
                    {
                        var existingPurchaseOrderDetail = await _purchaseOrderDetailRepository.GetPurchaseOrderDetailByAcumaticaId(detail.Id, ownerUserId);

                        if (existingPurchaseOrderDetail == null)
                        {
                            existingPurchaseOrderDetail = new Models.PurchaseOrderDetail
                            {
                                CreatedAt = dateTime,
                                UpdatedAt = dateTime,

                                AcumaticaId = detail.Id,

                                InventoryId = detail.InventoryID.Value,
                                LineDescription = detail.LineDescription.Value,
                                UOM = detail.UOM.Value,
                                OrderedQty = detail.OrderQty.Value,
                                QtyOnReceipts = detail.QtyOnReceipts.Value,
                                UnitCost = detail.UnitCost.Value,
                                Amount = detail.Amount.Value,
                                //Promised = detail.Promised.Value,
                                //Promised = DateTimeOffset.Parse(detail.Promised.Value).UtcDateTime,
                                Promised = DateTimeOffset.TryParse(detail.Promised?.Value, out var dtoPromised) ? (DateTime?)dtoPromised.DateTime : (DateTime?)null,

                                PurchaseOrder = existingPurchaseOrder                             
                            };
                            await _purchaseOrderDetailRepository.AddAsyncWithoutSaving(existingPurchaseOrderDetail);
                        }
                        else
                        {
                            existingPurchaseOrderDetail.UpdatedAt = dateTime;

                            existingPurchaseOrderDetail.AcumaticaId = detail.Id;

                            existingPurchaseOrderDetail.InventoryId = detail.InventoryID.Value;
                            existingPurchaseOrderDetail.LineDescription = detail.LineDescription.Value;
                            existingPurchaseOrderDetail.UOM = detail.UOM.Value;
                            existingPurchaseOrderDetail.OrderedQty = detail.OrderQty.Value;
                            existingPurchaseOrderDetail.QtyOnReceipts = detail.QtyOnReceipts.Value;
                            existingPurchaseOrderDetail.UnitCost = detail.UnitCost.Value;
                            existingPurchaseOrderDetail.Amount = detail.Amount.Value;
                            //existingPurchaseOrderDetail.Promised = detail.Promised.Value;
                            //existingPurchaseOrderDetail.Promised = DateTimeOffset.Parse(detail.Promised.Value).UtcDateTime;
                            existingPurchaseOrderDetail.Promised = DateTimeOffset.TryParse(detail.Promised?.Value, out var dtoPromised) ? (DateTime?)dtoPromised.DateTime : (DateTime?)null;
                            existingPurchaseOrderDetail.PurchaseOrder = existingPurchaseOrder;
                        }
                    }
                }
            }
            await _purchaseOrderDetailRepository.SaveAsync();
        }

        public async Task RemoveOldPurchaseOrderDetailGroupsAsync(string ownerUserId)
        {
            // Get all PO Details for the owner  
            var allPODetails = await _purchaseOrderDetailRepository.GetPurchaseOrderDetailsByOwnerRemoveLogic(ownerUserId);

            // Ensure allPODetails is not null before proceeding  
            if (allPODetails == null || !allPODetails.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allPODetails.Max(bd => bd.UpdatedAt);

            // Find all PO details where UpdatedAt is less than the maximum
            var toDelete = allPODetails.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var pod in toDelete)
            {
                //await _purchaseOrderDetailRepository.DeleteAsync(pod.PurchaseOrderDetailId);
                await _purchaseOrderDetailRepository.DeleteAsyncWithoutSaving(pod.PurchaseOrderDetailId);
            }
            await _purchaseOrderDetailRepository.SaveAsync();
        }
    }

}
