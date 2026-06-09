namespace Suppliers.API.Features.Settings.Dtos
{
    public class DeleteSettingRequestDto
    {
        public List<string> Ids { get; set; } = new List<string>();
    }
}
