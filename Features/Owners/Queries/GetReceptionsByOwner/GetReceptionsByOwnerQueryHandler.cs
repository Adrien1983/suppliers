using MediatR;
using Suppliers.API.Common.Responses;
using Suppliers.API.Data;
using Suppliers.API.Exceptions;
using Suppliers.API.Features.AcumaticaSettings.Dtos;
using Suppliers.API.Features.Licenses.Dtos;
using Suppliers.API.Features.Owners.Dtos;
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

namespace Suppliers.API.Features.Owners.Queries.GetReceptionsByOwner
{
    public class GetReceptionsByOwnerQueryHandler : IRequestHandler<GetReceptionsByOwnerQuery, OperationResult<IEnumerable<GetReceptionsByOwnerResponseDto>>>
    {
        private readonly IReceptionRepository _receptionRepository;

        public GetReceptionsByOwnerQueryHandler(IAcumaticaSettingRepository acumaticaSettingRepository, IReceptionRepository receptionRepository)
        {
            _receptionRepository = receptionRepository;
        }

        public async Task<OperationResult<IEnumerable<GetReceptionsByOwnerResponseDto>>> Handle(GetReceptionsByOwnerQuery request, CancellationToken cancellationToken)
        {
            var receptions = await _receptionRepository.GetReceptionsByOwner(request.OwnerUserId);

            var getReceptionsByOwnerResponseDtos = receptions.Select(reception => new GetReceptionsByOwnerResponseDto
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

            return OperationResult<IEnumerable<GetReceptionsByOwnerResponseDto>>.SuccessResult(getReceptionsByOwnerResponseDtos);
        }
    }
}
