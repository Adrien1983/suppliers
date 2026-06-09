using Azure.Core;
using MediatR;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierAddressData;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.User;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.IO;

namespace Suppliers.API.Services
{
    public class SupplierSyncService : ISupplierSyncService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAcumaticaSupplierDataRepository _acumaticaSupplierDataRepository;
        private readonly IAcumaticaSupplierAddressDataRepository _acumaticaSupplierAddressDataRepository;
        public SupplierSyncService(IUserRepository userRepository, IAcumaticaSupplierDataRepository acumaticaSupplierDataRepository, IAcumaticaSupplierAddressDataRepository acumaticaSupplierAddressDataRepository)
        {
            _userRepository = userRepository;
            _acumaticaSupplierDataRepository = acumaticaSupplierDataRepository;
            _acumaticaSupplierAddressDataRepository = acumaticaSupplierAddressDataRepository;
        }

        public async Task SyncSuppliersAsync(List<VendorApi> vendorApis, string ownerUserId)
        {
            var dateTime = DateTime.UtcNow;
            foreach (var vendorApi in vendorApis)
            {
                //VendorID is required!
                if (vendorApi.VendorID == null || string.IsNullOrEmpty(vendorApi.VendorID.Value)) 
                    continue;

                // Skip if Portaldeproveedores is null or false
                //if (vendorApi.Portaldeproveedores == null || !vendorApi.Portaldeproveedores.Value)
                    //continue;

                //Get owner here to append his name to the supplier user name
                var ownerUser = await _userRepository.GetOwnerUserById(ownerUserId);
              
                if (ownerUser is null)
                    continue;

                var basePassword = vendorApi.VendorID.Value;
                var prefix = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("Acumatica")["PasswordPrefix"];
                string password = $"{prefix}{basePassword}";

                var existingSupplierData = await _acumaticaSupplierDataRepository.GetAcumaticaSupplierDataByVendorId(vendorApi.VendorID.Value, ownerUserId);

                ApplicationUser supplierUser;

                if (existingSupplierData == null)
                {
                    /*supplierUser = new SupplierUser 
                    {
                        //UserName = vendorApi.VendorID.Value,
                        UserName = $"{ownerUser.UserName}{vendorApi.VendorID.Value}",                       
                        //NormalizedUserName = vendorApi.VendorID.Value,
                        NormalizedUserName = $"{ownerUser.UserName}{vendorApi.VendorID.Value}",
                        OwnerUserId = ownerUserId,
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,
                        Email = vendorApi.Email?.Value ?? $"{vendorApi.VendorID.Value}@placeholder.com", // Use a default email if null
                        NormalizedEmail = (vendorApi.Email?.Value ?? $"{vendorApi.VendorID.Value}@placeholder.com").ToUpper(), // It must be the same as for the email
                        PhoneNumber = vendorApi.Phone1?.Value // Use the phone number from vendorApi if available
                        //Email = null, // stored in table AcumaticaSupplierData for supplier user
                        //NormalizedEmail = null, // It must be the same as for the email
                        //PhoneNumber = null // stored in table AcumaticaSupplierData for supplier user
                    };*/

                    /*string email = vendorApi.Email?.Value ?? $"{vendorApi.VendorID.Value}@placeholder.com";
                    string normalizedEmail = email.ToUpper();*/

                    string email = vendorApi.Email?.Value ?? $"{vendorApi.VendorID.Value}@placeholder.com";
                    var emailAttribute = new EmailAddressAttribute();

                    if (!emailAttribute.IsValid(email))
                    {
                        email = $"{vendorApi.VendorID.Value}@placeholder.com";
                    }
                    string normalizedEmail = email.ToUpper();

                    // Ensure the email is unique
                    while (await _userRepository.EmailExistsAsync(normalizedEmail))
                    {
                        email = $"{vendorApi.VendorID.Value}_{Guid.NewGuid()}@placeholder.com";
                        normalizedEmail = email.ToUpper();
                    }

                    supplierUser = new SupplierUser
                    {
                        UserName = $"{ownerUser.UserName}{vendorApi.VendorID.Value}",
                        NormalizedUserName = $"{ownerUser.UserName}{vendorApi.VendorID.Value}",
                        OwnerUserId = ownerUserId,
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,
                        Email = email, // Use a default email if null
                        NormalizedEmail = normalizedEmail, // It must be the same as for the email
                        PhoneNumber = vendorApi.Phone1?.Value // Use the phone number from vendorApi if available
                    };

                    var registeredUser = await _userRepository.RegisterUserAsync(supplierUser, password);

                    // Create new AcumaticaSupplierData
                    existingSupplierData = new AcumaticaSupplierData
                    {
                        CreatedAt = dateTime,
                        UpdatedAt = dateTime,

                        AcumaticaId = vendorApi.Id,
                        VendorID = vendorApi.VendorID.Value,

                        VendorName = vendorApi.VendorName?.Value,
                        Email = vendorApi.Email.Value,
                        Phone1 = vendorApi.Phone1.Value,
                        Phone1Type = vendorApi.Phone1Type.Value,
                        Phone2 = vendorApi.Phone2.Value,
                        Phone2Type = vendorApi.Phone2Type.Value,
                        CurrencyID = vendorApi.CurrencyID.Value,
                        TaxRegistrationID = vendorApi.TaxRegistrationID.Value,

                        SupplierUser = (SupplierUser)registeredUser,
                        AcumaticaSupplierAddressData = new AcumaticaSupplierAddressData
                        {
                          CreatedAt = dateTime,
                          UpdatedAt = dateTime,

                          Country = null, // vendorApi?
                          State = null, // vendorApi?
                          City = null,  // vendorApi?
                          Municipality = null,  // vendorApi?
                          Cologne = null,  // vendorApi?
                          Street = null,  // vendorApi?
                          InteriorNumber = null,  // vendorApi?
                          OuterNumber = null,  // vendorApi?
                          PostalCode = null,  // vendorApi?
                        }
                    };

                    await _acumaticaSupplierDataRepository.AddAsyncWithoutSaving(existingSupplierData);
                }
                else
                {
                    existingSupplierData.UpdatedAt = dateTime;

                    existingSupplierData.AcumaticaId = vendorApi.Id;
                    existingSupplierData.VendorID = vendorApi.VendorID.Value;

                    existingSupplierData.VendorName = vendorApi.VendorName?.Value;
                    existingSupplierData.Email = vendorApi.Email.Value;
                    existingSupplierData.Phone1 = vendorApi.Phone1.Value;
                    existingSupplierData.Phone1Type = vendorApi.Phone1Type.Value;
                    existingSupplierData.Phone2 = vendorApi.Phone2.Value;
                    existingSupplierData.Phone2Type = vendorApi.Phone2Type.Value;
                    existingSupplierData.CurrencyID = vendorApi.CurrencyID.Value;
                    existingSupplierData.TaxRegistrationID = vendorApi.TaxRegistrationID.Value;

                    //existingSupplierData.SupplierUser.UserName = vendorApi.VendorID.Value;
                    //existingSupplierData.SupplierUser.OwnerUserId = ownerUserId;
                    existingSupplierData.SupplierUser.UpdatedAt = dateTime;

                    existingSupplierData.AcumaticaSupplierAddressData.UpdatedAt = dateTime;

                    existingSupplierData.AcumaticaSupplierAddressData.Country = null; //vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.State = null; //vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.City = null; // vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.Municipality = null; // vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.Cologne = null; // vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.Street = null; // vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.InteriorNumber = null; // vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.OuterNumber = null; // vendorApi?
                    existingSupplierData.AcumaticaSupplierAddressData.PostalCode = null; //vendorApi?
                }
            }

            await _acumaticaSupplierDataRepository.SaveAsync();
        }

        public async Task RemoveOldSupplierAddressDataGroupsAsync(string ownerUserId)
        {
            // Get all Supplier address data for the owner  
            var allSAD = await _acumaticaSupplierAddressDataRepository.GetSupplierAddressDataByOwnerRemoveLogic(ownerUserId);

            // Ensure allSAD is not null before proceeding  
            if (allSAD == null || !allSAD.Any())
            {
                return;
            }

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allSAD.Max(bd => bd.UpdatedAt);

            // Find all Supplier address data where UpdatedAt is less than the maximum
            var toDelete = allSAD.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var sad in toDelete)
            {
                //await _acumaticaSupplierAddressDataRepository.DeleteAsync(sad.AcumaticaSupplierAddressDataId);
                await _acumaticaSupplierAddressDataRepository.DeleteAsyncWithoutSaving(sad.AcumaticaSupplierAddressDataId);
            }
            await _acumaticaSupplierAddressDataRepository.SaveAsync();
        }

        public async Task RemoveOldSupplierDataGroupsAsync(string ownerUserId)
        {
            // Get all Supplier data for the owner  
            var allSD = await _acumaticaSupplierDataRepository.GetVendorsByOwnerRemoveLogic(ownerUserId);

            // Find the maximum UpdatedAt value
            var maxUpdatedAt = allSD.Max(bd => bd.UpdatedAt);

            // Find all Supplier data where UpdatedAt is less than the maximum
            var toDelete = allSD.Where(bd => bd.UpdatedAt < maxUpdatedAt).ToList();

            // Delete them  
            foreach (var sd in toDelete)
            {
                //await _acumaticaSupplierDataRepository.DeleteAsync(sd.AcumaticaSupplierDataId);
                await _acumaticaSupplierDataRepository.DeleteAsyncWithoutSaving(sd.AcumaticaSupplierDataId);
            }
            await _acumaticaSupplierDataRepository.SaveAsync();
        }
    }

}
