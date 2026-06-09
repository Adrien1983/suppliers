namespace Suppliers.API.Features.Licenses.Dtos
{
    public class DeleteLicenseRequestDto
    {
        public List<string> Ids { get; set; } = new List<string>();
    }
}
