using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Suppliers.Dtos;
using Suppliers.API.Features.Users.Dtos;
using Suppliers.API.Models;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.Reception;
using Suppliers.API.Repositories.User;
using System.Runtime;
using System.Threading;
using System.Threading.Tasks;

namespace Suppliers.API.Features.Suppliers.Queries.GetReceptionsBySupplier
{
    public class GetReceptionsBySupplierQueryHandler : IRequestHandler<GetReceptionsBySupplierQuery, OperationResult<IEnumerable<GetReceptionsBySupplierResponseDto>>>
    {
        private readonly IReceptionRepository _receptionRepository;

        public GetReceptionsBySupplierQueryHandler(IAcumaticaSettingRepository acumaticaSettingRepository, IReceptionRepository receptionRepository)
        {
            _receptionRepository = receptionRepository;
        }

        public async Task<OperationResult<IEnumerable<GetReceptionsBySupplierResponseDto>>> Handle(GetReceptionsBySupplierQuery request, CancellationToken cancellationToken)
        {
            var receptions = await _receptionRepository.GetReceptionsBySupplier(request.SupplierUserId);

            var getReceptionsBySupplierResponseDtos = receptions.Select(reception => new GetReceptionsBySupplierResponseDto
            {
                ReceptionId = reception.ReceptionId.ToString(),
                CreatedAt = reception.CreatedAt,
                UpdatedAt = reception.UpdatedAt,
                Note = reception.Note ?? string.Empty,
                CurrencyID = reception.CurrencyID ?? string.Empty,
                OrderTotal = reception.OrderTotal,
                DocDate = reception.DocDate,
                DocType = reception.DocType ?? string.Empty,
                InvoiceNbr = reception.InvoiceNbr ?? string.Empty,
                OrderNbr = reception.OrderNbr ?? string.Empty,
                ReceiptDate = reception.ReceiptDate,
                ReceiptNbr = reception.ReceiptNbr ?? string.Empty,
                RefNbr = reception.RefNbr ?? string.Empty,
                UnbilledQty = reception.UnbilledQty,
                VendorID = reception.VendorID ?? string.Empty,
                Custom = reception.Custom ?? string.Empty,

                FileName = reception.FileName ?? string.Empty,
                //XmlContent = reception.XmlContent ?? string.Empty,
                UploadedFromPortal = reception.UploadedFromPortal,
                UploadedResult = reception.UploadedResult ?? string.Empty
            });

            return OperationResult<IEnumerable<GetReceptionsBySupplierResponseDto>>.SuccessResult(getReceptionsBySupplierResponseDtos);
        }
    }
}
