using Suppliers.API.Enums;

namespace Suppliers.API.Features.Owners.Dtos
{
    public class GetXmlByReceptionByOwnerResponseDto
    {

        public string ReceptionId { get; set; } = default!;

        public string? FileName { get; set; } = default!;
        public string? XmlContent { get; set; }
    }
}
