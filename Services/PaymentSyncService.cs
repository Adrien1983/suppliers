using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Enums;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using Suppliers.API.Repositories.PurchaseOrder;
using Suppliers.API.Repositories.User;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO;

namespace Suppliers.API.Services
{
    public class PaymentSyncService : IPaymentSyncService
    {
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        private readonly IBillRepository _billRepository;
        private readonly IPaymentRepository _paymentRepository;
        public PaymentSyncService(IPaymentRepository paymentRepository, IBillRepository billRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository)
        {
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
            _billRepository = billRepository;
            _paymentRepository = paymentRepository;
        }

        public async Task SyncPaymentAsync(List<CheckApi> checkApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var checkApi in checkApis)
            {
                //VendorID is required
                if (checkApi.Vendor == null || string.IsNullOrEmpty(checkApi.Vendor.Value)) 
                    continue;

                //ReferenceNbr is required
                if (checkApi.ReferenceNbr == null || string.IsNullOrEmpty(checkApi.ReferenceNbr.Value))
                    continue;

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(checkApi.Vendor.Value, ownerUserId);

                //the supplier data must already exist
                if (existingSupplierData == null)
                    continue;

                var existingBill = await _billRepository.GetBillByAcumaticaReferenceNumber(checkApi.ReferenceNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                var existingPayment = await _paymentRepository.GetPaymentByAcumaticaReferenceNumber(checkApi.ReferenceNbr.Value, existingSupplierData.SupplierUserId, ownerUserId);

                if (existingPayment == null)
                {
                    // Create new Payment
                    existingPayment = new Payment
                    {
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,
                       
                        AcumaticaId = checkApi.Id,
                        ReferenceNbr = checkApi.ReferenceNbr.Value,
                        Vendor = checkApi.Vendor.Value,
                    
                        Type = checkApi.Type.Value,
                        Status = checkApi.Status.Value,
                        //ApplicationDate = checkApi.ApplicationDate.Value,
                        //ApplicationDate = DateTimeOffset.Parse(checkApi.ApplicationDate.Value).UtcDateTime,
                        ApplicationDate = DateTimeOffset.TryParse(checkApi.ApplicationDate?.Value, out var dtoApplicationDate) ? (DateTime?)dtoApplicationDate.DateTime : (DateTime?)null,
                        PaymentRef = checkApi.PaymentRef.Value,
                        PaymentMethod = checkApi.PaymentMethod.Value,
                        CurrencyID = checkApi.CurrencyID.Value,
                        Description = checkApi.Description.Value,
                        PaymentAmount = checkApi.PaymentAmount.Value,

                        SupplierUser = existingSupplierData.SupplierUser,
                        Bill = existingBill,
                    };

                    await _paymentRepository.AddAsyncWithoutSaving(existingPayment);
                }
                else
                {
                    existingPayment.UpdatedAt = dateTime;
                  
                    existingPayment.AcumaticaId = checkApi.Id;
                    existingPayment.ReferenceNbr = checkApi.ReferenceNbr.Value;
                    existingPayment.Vendor = checkApi.Vendor.Value;

                    existingPayment.Type = checkApi.Type.Value;
                    existingPayment.Status = checkApi.Status.Value;
                    //existingPayment.ApplicationDate = checkApi.ApplicationDate.Value;
                    //existingPayment.ApplicationDate = DateTimeOffset.Parse(checkApi.ApplicationDate.Value).UtcDateTime;
                    existingPayment.ApplicationDate = DateTimeOffset.TryParse(checkApi.ApplicationDate?.Value, out var dtoApplicationDate) ? (DateTime?)dtoApplicationDate.DateTime : (DateTime?)null;
                    existingPayment.PaymentRef = checkApi.PaymentRef.Value;
                    existingPayment.PaymentMethod = checkApi.PaymentMethod.Value;
                    existingPayment.CurrencyID = checkApi.CurrencyID.Value;
                    existingPayment.Description = checkApi.Description.Value;
                    existingPayment.PaymentAmount = checkApi.PaymentAmount.Value;
                    
                    existingPayment.SupplierUser = existingSupplierData.SupplierUser;
                    existingPayment.Bill = existingBill;
                }
            }

            await _paymentRepository.SaveAsync();
        }

        public async Task RemoveOldPaymentGroupsAsync(string ownerUserId)
        {
            // Get all Payments for the owner  
            var allPayments = await _paymentRepository.GetPaymentsByOwnerRemoveLogic(ownerUserId);

            // Ensure allPayments is not null before proceeding  
            if (allPayments == null || !allPayments.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allPayments.Max(bd => bd.UpdatedAt);

            // Find all Payments where UpdatedAt is less than the maximum
            var toDelete = allPayments.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var payment in toDelete)
            {
                //await _paymentRepository.DeleteAsync(payment.PaymentId);
                await _paymentRepository.DeleteAsyncWithoutSaving(payment.PaymentId);
            }
            await _paymentRepository.SaveAsync();
        }
    }

}
