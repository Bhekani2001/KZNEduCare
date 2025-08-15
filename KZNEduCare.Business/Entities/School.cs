namespace KZNEduCare.Business.Entities;

public class School
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsEnabled { get; set; } = true;

    public int MunicipalityId { get; set; }
    public Municipality Municipality { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
