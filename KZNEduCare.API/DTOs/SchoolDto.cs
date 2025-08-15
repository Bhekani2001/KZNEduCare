namespace KZNEduCare.API.DTOs
{
    public class SchoolDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public bool IsEnabled { get; set; }
        public int MunicipalityId { get; set; }
        public string MunicipalityName { get; set; } 
    }

}
