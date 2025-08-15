namespace KZNEduCare.API.DTOs
{
    public class DistrictDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; }
    }
}
