using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.BillDetail;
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
    public class BillDetailSyncService : IBillDetailSyncService
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IBillRepository _billRepository;
        private readonly IBillDetailRepository _billDetailRepository;
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        public BillDetailSyncService(IBillDetailRepository billDetailRepository, IBillRepository billRepository, IPurchaseOrderRepository purchaseOrderRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _billRepository = billRepository;
            _billDetailRepository = billDetailRepository;
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
        }

        public async Task SyncBillDetailAsync(List<BillApi> billApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var billApi in billApis)
            {
                //ReferenceNbr is required
                if (billApi.ReferenceNbr == null || string.IsNullOrEmpty(billApi.ReferenceNbr.Value))
                    continue;

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(billApi.Vendor.Value, ownerUserId);

                //the supplier data must already exist
                if (existingSupplierData == null)
                    continue;

                var existingBill = await _billRepository.GetBillByAcumaticaReferenceNumber(billApi.ReferenceNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                //the bill must already exist
                if (existingBill == null)
                    continue;

                if (billApi.Details != null)
                {
                    foreach (var detail in billApi.Details)
                    {
                        var purchaseOrder = (detail.POOrderNbr == null || string.IsNullOrEmpty(detail.POOrderNbr.Value)) ? null : await _purchaseOrderRepository.GetPurchaseOrderByOrderNumber(detail.POOrderNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                        var existingBillDetail = await _billDetailRepository.GetBillDetailByAcumaticaId(detail.Id, ownerUserId);

                        if (existingBillDetail == null)
                        {
                            existingBillDetail = new Models.BillDetail
                            {
                                CreatedAt = dateTime,
                                UpdatedAt = dateTime,

                                AcumaticaId = detail.Id,

                                POOrderNbr = detail.POOrderNbr?.Value,
                                InventoryID = detail.InventoryID.Value,
                                Description = detail.Description.Value,
                                Qty = detail.Qty.Value,
                                UOM = detail.UOM.Value,
                                UnitCost = detail.UnitCost.Value,
                                Amount = detail.Amount.Value,
                                POReceiptNbr = detail.POReceiptNbr.Value,

                                Bill = existingBill, 
                                PurchaseOrder = purchaseOrder
                            };
                            await _billDetailRepository.AddAsyncWithoutSaving(existingBillDetail);
                        }
                        else
                        {
                            existingBillDetail.UpdatedAt = dateTime;

                            existingBillDetail.AcumaticaId = detail.Id;

                            existingBillDetail.POOrderNbr = detail.POOrderNbr?.Value;
                            existingBillDetail.InventoryID = detail.InventoryID.Value;
                            existingBillDetail.Description = detail.Description.Value;
                            existingBillDetail.Qty = detail.Qty.Value;
                            existingBillDetail.UOM = detail.UOM.Value;
                            existingBillDetail.UnitCost = detail.UnitCost.Value;
                            existingBillDetail.Amount = detail.Amount.Value;
                            existingBillDetail.POReceiptNbr = detail.POReceiptNbr.Value;

                            existingBillDetail.Bill = existingBill;
                            existingBillDetail.PurchaseOrder = purchaseOrder;
                        }                      
                    }
                }
            }
            await _billDetailRepository.SaveAsync();
        }

        public async Task RemoveOldBillDetailGroupsAsync(string ownerUserId)
        {
            // Get all BillDetails for the owner  
            var allBillDetails = await _billDetailRepository.GetBillDetailsByOwnerRemoveLogic(ownerUserId);

            // Ensure allBillDetails is not null before proceeding  
            if (allBillDetails == null || !allBillDetails.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allBillDetails.Max(bd => bd.UpdatedAt);

            // Find all BillDetails where UpdatedAt is less than the maximum
            var toDelete = allBillDetails.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var billDetail in toDelete)
            {
                //await _billDetailRepository.DeleteAsync(billDetail.BillDetailId);
                await _billDetailRepository.DeleteAsyncWithoutSaving(billDetail.BillDetailId);
            }
            await _billDetailRepository.SaveAsync();
        }
    }
}
