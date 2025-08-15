namespace KZNEduCare.Business.Entities;

public class Municipality
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsEnabled { get; set; } = true;

    public int DistrictId { get; set; }
    public District District { get; set; }

    public ICollection<School> Schools { get; set; } = new List<School>();
}
