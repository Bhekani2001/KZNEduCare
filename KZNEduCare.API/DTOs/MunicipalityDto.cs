namespace KZNEduCare.API.DTOs
{
    public class MunicipalityDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
    }
}
