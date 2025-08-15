namespace KZNEduCare.API.DTOs
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public bool IsEnabled { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; }
    }

}
