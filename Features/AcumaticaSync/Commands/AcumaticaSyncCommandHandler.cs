using MediatR;
using Suppliers.API.ApiResponses.Bill;
using Suppliers.API.ApiResponses.Check;
using Suppliers.API.ApiResponses.PurchaseOrder;
using Suppliers.API.ApiResponses.Reception;
using Suppliers.API.ApiResponses.Vendor;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.License;
using Suppliers.API.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Suppliers.API.Features.AcumaticaSync.Commands
{
    public class AcumaticaSyncCommandHandler : IRequestHandler<AcumaticaSyncCommand, OperationResult<bool>>
    {
        private readonly IAcumaticaSettingRepository _acumaticaSettingRepository;
        private readonly ISupplierSyncService _supplierSyncService;
        private readonly IPurchaseOrderSyncService _purchaseOrderSyncService;
        private readonly IPurchaseOrderDetailSyncService _purchaseOrderDetailSyncService;
        private readonly IBillSyncService _billSyncService;
        private readonly IBillDetailSyncService _billDetailSyncService;
        private readonly IPaymentSyncService _paymentSyncService;
        private readonly IReceptionSyncService _receptionSyncService;
        private readonly IConfiguration _configuration;
        private readonly ILicenseRepository _licenseRepository;
        private readonly IAcumaticaSyncLogRepository _acumaticaSyncLogRepository;


        public AcumaticaSyncCommandHandler(IAcumaticaSettingRepository acumaticaSettingRepository, ISupplierSyncService supplierSyncService,
                                            IPurchaseOrderSyncService purchaseOrderSyncService, IPurchaseOrderDetailSyncService purchaseOrderDetailSyncService,
                                            IBillSyncService billSyncService, IBillDetailSyncService billDetailSyncService, IPaymentSyncService paymentSyncService,
                                            IReceptionSyncService receptionSyncService, IConfiguration configuration, ILicenseRepository licenseRepository,
                                            IAcumaticaSyncLogRepository acumaticaSyncLogRepository)
        {
            _acumaticaSettingRepository = acumaticaSettingRepository;
            _supplierSyncService = supplierSyncService;
            _purchaseOrderSyncService = purchaseOrderSyncService;
            _billSyncService = billSyncService;
            _billDetailSyncService = billDetailSyncService;
            _paymentSyncService = paymentSyncService;
            _receptionSyncService = receptionSyncService;
            _purchaseOrderDetailSyncService = purchaseOrderDetailSyncService;
            _configuration = configuration;
            _licenseRepository = licenseRepository;
            _acumaticaSyncLogRepository = acumaticaSyncLogRepository;
        }

        public async Task<OperationResult<bool>> Handle(AcumaticaSyncCommand request, CancellationToken cancellationToken)
        {
            var settings = await _acumaticaSettingRepository.GetAllAsync();

            // Check if any setting has IsSyncing set to true to avoid concurrent sync operations
            if (settings.Any(s => s.IsSyncing))
            {
                return OperationResult<bool>.SuccessResult(false, "Another sync operation is already in progress.");
            }

            var syncIntervalMinutes = _configuration.GetValue<int>("Acumatica:SyncIntervalMinutes");


            foreach (var setting in settings)
            {
                // Validate the license
                var license = await _licenseRepository.GetLicenseByOwnerUserIdAsync(setting.OwnerUserId);

                if (license == null ||
                    license.Status.Equals("Expired", StringComparison.OrdinalIgnoreCase) ||
                    license.Status.Equals("Revoked", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!setting.ExecuteSync)
                    continue;

                var syncTime = DateTime.UtcNow;

                setting.IsSyncing = true;
                await _acumaticaSettingRepository.UpdateAsync(setting);

                setting.SyncCount++;

                if ((setting.SyncCount * syncIntervalMinutes) < (setting.SyncFrequencyMinutes))
                {
                    setting.IsSyncing = false;
                    await _acumaticaSettingRepository.UpdateAsync(setting); // Update SyncCount and IsSyncing for the next run
                    continue;
                }

                setting.SyncCount = 0;
                bool syncSuccessful = false;

                var apiClient = new ApiClient(setting.AcumaticaBaseUrl!);
                bool loginSuccess = false;
                try
                {
                    // login
                    loginSuccess = await apiClient.LoginAsync(setting.AcumaticaLoginName, setting.AcumaticaLoginPassword, setting.AcumaticaLoginEndpoint);
                }
                catch (Exception ex)
                {
                    await HandleError(setting, "Acumatica failed login", ex);
                    //await LogSyncAction(setting, $"Acumatica failed login: {ex.Message}", syncTime);
                    throw new AcumaticaLoginException($"Acumatica failed login: {ex.Message}");
                }

                if (loginSuccess)
                {
                    //await LogSyncAction(setting, "Acumatica login successful", syncTime);

                    // pull data from Acumatica
                    var (vendors, purchaseOrders, bills, checks, receptions) = await FetchAcumaticaDataAsync(setting, apiClient, syncTime);

                    // process data and save it
                    await ProcessAndSaveDataAsync(setting, vendors, purchaseOrders, bills, checks, receptions, syncTime);

                    // remove data
                    await RemoveDataAsync(setting, syncTime);
                }
                else
                {
                    await HandleError(setting, "Acumatica failed login", new Exception("Login failed"));
                    //await LogSyncAction(setting, "Acumatica failed login", syncTime);
                    throw new AcumaticaLoginException("Acumatica failed login");
                }

                syncSuccessful = true;
                setting.LastSyncSuccessful = syncSuccessful;
                setting.SyncResult = "Success";
                setting.IsSyncing = false;
                setting.LastSyncDate = DateTime.UtcNow;
                await _acumaticaSettingRepository.UpdateAsync(setting);

            }

            return OperationResult<bool>.SuccessResult(true);
        }

        private async Task HandleError(AcumaticaSetting setting, string errorMessage, Exception ex)
        {
            setting.LastSyncSuccessful = false;
            setting.SyncResult = $"{errorMessage}: {ex.Message}";
            setting.IsSyncing = false;
            setting.LastSyncDate = DateTime.UtcNow;
            await _acumaticaSettingRepository.UpdateAsync(setting);
        }

        private async Task<(List<VendorApi> Vendors, List<PurchaseOrderApi> PurchaseOrders, List<BillApi> Bills, List<CheckApi> Checks, ReceptionResponse Receptions)>
        FetchAcumaticaDataAsync(AcumaticaSetting setting, ApiClient apiClient, DateTime syncTime)
        {
            List<VendorApi> vendors;
            List<PurchaseOrderApi> purchaseOrders;
            List<BillApi> bills;
            List<CheckApi> checks;
            ReceptionResponse receptions;
            string filter;

            try
            {
                vendors = await apiClient.GetAsync<List<VendorApi>>(setting.AcumaticaVendorEndpoint);
                //await LogSyncAction(setting, "Fetched vendors successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error fetching vendors", ex);
                //await LogSyncAction(setting, $"Error fetching vendors: {ex.Message}", syncTime);
                throw new AcumaticaFetchException($"Error fetching vendors: {ex.Message}");
            }

            filter = BuildVendorIdFilter(vendors, "VendorID");

            try
            {
                purchaseOrders = await apiClient.GetAsync<List<PurchaseOrderApi>>(setting.AcumaticaPurchaseOrderEndpoint + filter);
                //await LogSyncAction(setting, $"Fetched purchase orders successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error fetching purchase orders", ex);
                //await LogSyncAction(setting, $"Error fetching purchase orders: {ex.Message}", syncTime);
                throw new AcumaticaFetchException($"Error fetching purchase orders: {ex.Message}");
            }

            filter = BuildVendorIdFilter(vendors, "Vendor");

            try
            {
                bills = await apiClient.GetAsync<List<BillApi>>(setting.AcumaticaBillEndpoint + filter);
                //await LogSyncAction(setting, $"Fetched bills successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error fetching bills", ex);
                //await LogSyncAction(setting, $"Error fetching bills: {ex.Message}", syncTime);
                throw new AcumaticaFetchException($"Error fetching bills: {ex.Message}");
            }

            try
            {
                checks = await apiClient.GetAsync<List<CheckApi>>(setting.AcumaticaCheckEndpoint + "?" + filter);
                //await LogSyncAction(setting, $"Fetched checks successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error fetching checks", ex);
                //await LogSyncAction(setting, $"Error fetching checks: {ex.Message}", syncTime);
                throw new AcumaticaFetchException($"Error fetching checks: {ex.Message}");
            }

            try
            {
                var emptyData = new { };
                receptions = await apiClient.PutAsync<object, ReceptionResponse>(setting.AcumaticaReceptionEndpoint, emptyData);
                //await LogSyncAction(setting, "Fetched receptions successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error fetching receptions", ex);
                //await LogSyncAction(setting, $"Error fetching receptions: {ex.Message}", syncTime);
                throw new AcumaticaFetchException($"Error fetching receptions: {ex.Message}");
            }

            return (vendors, purchaseOrders, bills, checks, receptions);
        }

        private async Task ProcessAndSaveDataAsync(
            AcumaticaSetting setting,
            List<VendorApi> vendors,
            List<PurchaseOrderApi> purchaseOrders,
            List<BillApi> bills,
            List<CheckApi> checks,
            ReceptionResponse receptions,
            DateTime syncTime)
        {
            try
            {
                await _supplierSyncService.SyncSuppliersAsync(vendors, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced suppliers successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing suppliers", ex);
                //await LogSyncAction(setting, $"Error syncing suppliers: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing suppliers: {ex.Message}");
            }

            try
            {
                await _purchaseOrderSyncService.SyncPurchaseOrderAsync(purchaseOrders, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced purchase orders successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing purchase orders", ex);
                //await LogSyncAction(setting, $"Error syncing purchase orders: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing purchase orders: {ex.Message}");
            }

            try
            {
                await _purchaseOrderDetailSyncService.SyncPurchaseOrderDetailAsync(purchaseOrders, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced purchase order details successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing purchase order details", ex);
                //await LogSyncAction(setting, $"Error syncing purchase order details: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing purchase order details: {ex.Message}");
            }

            try
            {
                await _billSyncService.SyncBillAsync(bills, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced bills successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing bills", ex);
                //await LogSyncAction(setting, $"Error syncing bills: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing bills: {ex.Message}");
            }

            try
            {
                await _billDetailSyncService.SyncBillDetailAsync(bills, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced bill details successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing bill details", ex);
                //await LogSyncAction(setting, $"Error syncing bill details: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing bill details: {ex.Message}");
            }

            try
            {
                await _paymentSyncService.SyncPaymentAsync(checks, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced payments successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing checks", ex);
                //await LogSyncAction(setting, $"Error syncing checks: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing checks: {ex.Message}");
            }

            try
            {
                await _receptionSyncService.SyncReceptionAsync(receptions.Result, setting.OwnerUserId);
                //await LogSyncAction(setting, "Synced receptions successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error syncing receptions", ex);
                //await LogSyncAction(setting, $"Error syncing receptions: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error syncing receptions: {ex.Message}");
            }
        }


        private async Task RemoveDataAsync(AcumaticaSetting setting, DateTime syncTime)
        {
            try
            {
                await _billDetailSyncService.RemoveOldBillDetailGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed bill details successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing bill details", ex);
                //await LogSyncAction(setting, $"Error removing bill details: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing bill details: {ex.Message}");
            }

            try
            {
                await _paymentSyncService.RemoveOldPaymentGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed checks successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing checks", ex);
                //await LogSyncAction(setting, $"Error removing checks: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing checks: {ex.Message}");
            }

            try
            {
                await _billSyncService.RemoveOldBillGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed bills successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing bills", ex);
                //await LogSyncAction(setting, $"Error removing bills: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing bills: {ex.Message}");
            }

            try
            {
                await _purchaseOrderDetailSyncService.RemoveOldPurchaseOrderDetailGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed purchase order details successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing purchase order details", ex);
                //await LogSyncAction(setting, $"Error removing purchase order details: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing purchase order details: {ex.Message}");
            }

            try
            {
                await _receptionSyncService.RemoveOldReceptionGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed receptions successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing receptions", ex);
                //await LogSyncAction(setting, $"Error removing receptions: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing receptions: {ex.Message}");
            }

            try
            {
                await _purchaseOrderSyncService.RemoveOldPurchaseOrderGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed purchase orders successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing purchase orders", ex);
                //await LogSyncAction(setting, $"Error removing purchase orders: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing purchase orders: {ex.Message}");
            }

            try
            {
                await _supplierSyncService.RemoveOldSupplierAddressDataGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed suppliers address data successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing suppliers address data", ex);
                //await LogSyncAction(setting, $"Error removing suppliers address data: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing suppliers address data: {ex.Message}");
            }

            try
            {
                await _supplierSyncService.RemoveOldSupplierDataGroupsAsync(setting.OwnerUserId);
                //await LogSyncAction(setting, "Removed suppliers data successfully", syncTime);
            }
            catch (Exception ex)
            {
                await HandleError(setting, "Error removing suppliers data", ex);
                //await LogSyncAction(setting, $"Error removing suppliers data: {ex.Message}", syncTime);
                throw new AcumaticaSyncException($"Error removing suppliers data: {ex.Message}");
            }
        }


        private string BuildVendorIdFilter(IEnumerable<VendorApi> vendors, string propertyName)
        {
            var vendorIds = vendors
                .Where(v => v.VendorID != null && !string.IsNullOrEmpty(v.VendorID.Value))
                .Select(v => v.VendorID.Value)
                .ToList();

            if (!vendorIds.Any())
                return string.Empty;

            return "&$filter=" + string.Join(" or ", vendorIds.Select(id => $"{propertyName} eq '{id}'"));
        }


        private async Task LogSyncAction(AcumaticaSetting setting, string actionDescription, DateTime syncTime)
        {
            var syncLog = new AcumaticaSyncLog
            {
                CreatedAt = syncTime,
                ActionDescription = actionDescription,
                OwnerUser = setting.OwnerUser
            };

            await _acumaticaSyncLogRepository.AddAsync(syncLog);
        }
    }

}
