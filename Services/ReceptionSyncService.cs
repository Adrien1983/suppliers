using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualBasic;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Reception;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using Suppliers.API.Repositories.PurchaseOrder;
using Suppliers.API.Repositories.Reception;
using Suppliers.API.Repositories.User;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO;

namespace Suppliers.API.Services
{
    public class ReceptionSyncService : IReceptionSyncService
    {
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IReceptionRepository _receptionRepository;
        public ReceptionSyncService(IPurchaseOrderRepository purchaseOrderRepository, IReceptionRepository receptionRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository)
        {
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
            _receptionRepository = receptionRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        public async Task SyncReceptionAsync(List<ReceptionResult> receptionApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var receptionApi in receptionApis)
            {
                //VendorID is required
                if (receptionApi.VendorID == null || string.IsNullOrEmpty(receptionApi.VendorID.Value)) 
                    continue;

                //OrderNbr is required
                //if (receptionApi.OrderNbr == null || string.IsNullOrEmpty(receptionApi.OrderNbr.Value))
                    //continue;

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(receptionApi.VendorID.Value, ownerUserId);

                //the supplier data must already exist
                if (existingSupplierData == null)
                    continue;               

                var existingPurchaseOrder = await _purchaseOrderRepository.GetPurchaseOrderByOrderNumber(receptionApi.OrderNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                //purchase order must already exist
                //if (existingPurchaseOrder == null)
                    //continue;

                var existingReception = await _receptionRepository.GetReceptionByRowNumber(receptionApi.RowNumber, existingSupplierData.SupplierUserId, ownerUserId);

                //public string? AcumaticaId { get; set; } // Id of the record that comes from Acumatica
                //public string? Note { get; set; }
                //public string? CurrencyID { get; set; }
                //public decimal? OrderTotal { get; set; }
                //public DateTime? DocDate { get; set; }
                //public string? DocType { get; set; }
                //public string? InvoiceNbr { get; set; } // "Primary key" in the Acumatica Purchase Order entity
                //public string? OrderNbr { get; set; } // "Primary key" in the Acumatica Purchase Order entity
                //public DateTime? ReceiptDate { get; set; }
                //public string? ReceiptNbr { get; set; }
                //public string? RefNbr { get; set; }
                //public decimal? UnbilledQty { get; set; }
                //public string? VendorID { get; set; } // Relationship field with the Vendor entity          
                //public string? Custom { get; set; }

                //public string? FileName { get; set; } = default!;
                //public string? XmlContent { get; set; }
                //public bool? UploadedFromPortal { get; set; }
                //public string? UploadedResult { get; set; }
                
                
                if (existingReception == null)
                {
                    // Create new Reception
                    existingReception = new Reception
                    {
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,

                        AcumaticaId = receptionApi.Id,
                        RowNumber = receptionApi.RowNumber,
                        //Note = receptionApi.Note,
                        CurrencyID = receptionApi.CuryID.Value,
                        OrderTotal = receptionApi.CuryOrderTotal.Value,
                        //DocDate = receptionApi.DocDate.Value,
                        //DocDate = DateTimeOffset.Parse(receptionApi.DocDate.Value).UtcDateTime,
                        DocDate = DateTimeOffset.TryParse(receptionApi.DocDate?.Value, out var dtoDocDate) ? (DateTime?)dtoDocDate.DateTime : (DateTime?)null,
                        DocType = receptionApi.DocType.Value,
                        InvoiceNbr = receptionApi.InvoiceNbr.Value,
                        OrderNbr = receptionApi.OrderNbr.Value,
                        //ReceiptDate = receptionApi.ReceiptDate.Value,
                        ReceiptDate = DateTimeOffset.TryParse(receptionApi.ReceiptDate?.Value, out var dtoReceiptDate) ? (DateTime?)dtoReceiptDate.DateTime : (DateTime?)null,
                        ReceiptNbr = receptionApi.ReceiptNbr.Value,
                        RefNbr = receptionApi.RefNbr.Value,
                        UnbilledQty = receptionApi.UnbilledQty.Value,
                        VendorID = receptionApi.VendorID.Value,
                        Custom = receptionApi.Custom.Value,

                        UploadedFromPortal = false,//string.IsNullOrEmpty(receptionApi.RefNbr.Value) ? (bool?)null : false,

                        SupplierUser = existingSupplierData.SupplierUser,
                        PurchaseOrder = existingPurchaseOrder,
                    };

                    await _receptionRepository.AddAsyncWithoutSaving(existingReception);
                }
                else
                {
                    existingReception.UpdatedAt = dateTime;

                    existingReception.AcumaticaId = receptionApi.Id;
                    existingReception.RowNumber = receptionApi.RowNumber;
                    //existingReception.Note = receptionApi.Note;
                    existingReception.CurrencyID = receptionApi.CuryID.Value;
                    existingReception.OrderTotal = receptionApi.CuryOrderTotal.Value;
                    //existingReception.DocDate = receptionApi.DocDate.Value;
                    //existingReception.DocDate = DateTimeOffset.Parse(receptionApi.DocDate.Value).UtcDateTime;
                    existingReception.DocDate = DateTimeOffset.TryParse(receptionApi.DocDate?.Value, out var dtoDocDate) ? (DateTime?)dtoDocDate.DateTime : (DateTime?)null;
                    existingReception.DocType = receptionApi.DocType.Value;
                    existingReception.InvoiceNbr = receptionApi.InvoiceNbr.Value;
                    existingReception.OrderNbr = receptionApi.OrderNbr.Value;
                    //existingReception.ReceiptDate = receptionApi.ReceiptDate.Value;
                    existingReception.ReceiptDate = DateTimeOffset.TryParse(receptionApi.ReceiptDate?.Value, out var dtoReceiptDate) ? (DateTime?)dtoReceiptDate.DateTime : (DateTime?)null;
                    existingReception.ReceiptNbr = receptionApi.ReceiptNbr.Value;
                    existingReception.RefNbr = receptionApi.RefNbr.Value;
                    existingReception.UnbilledQty = receptionApi.UnbilledQty.Value;
                    existingReception.VendorID = receptionApi.VendorID.Value;
                    existingReception.Custom = receptionApi.Custom.Value;

                    existingReception.SupplierUser = existingSupplierData.SupplierUser;
                    existingReception.PurchaseOrder = existingPurchaseOrder;
                }
            }

            await _receptionRepository.SaveAsync();
        }

        public async Task RemoveOldReceptionGroupsAsync(string ownerUserId)
        {
            // Get all Reception for the owner  
            var allReceptions = await _receptionRepository.GetReceptionsByOwnerRemoveLogic(ownerUserId);

            // Ensure allReception is not null before proceeding  
            if (allReceptions == null || !allReceptions.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allReceptions.Max(bd => bd.UpdatedAt);

            // Find all Receptions where UpdatedAt is less than the maximum
            var toDelete = allReceptions.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var reception in toDelete)
            {
                //await _receptionRepository.DeleteAsync(reception.ReceptionId);
                await _receptionRepository.DeleteAsyncWithoutSaving(reception.ReceptionId);
            }
            await _receptionRepository.SaveAsync();
        }
    }

}
