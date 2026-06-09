using Suppliers.API.Enums;

namespace Suppliers.API.Features.Suppliers.Dtos
{
    public class GetXmlByReceptionBySupplierResponseDto
    {

        public string ReceptionId { get; set; } = default!;

        public string? FileName { get; set; } = default!;
        public string? XmlContent { get; set; }
    }
}
