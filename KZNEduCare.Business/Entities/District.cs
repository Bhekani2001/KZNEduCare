namespace KZNEduCare.Business.Entities;

public class District
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsEnabled { get; set; } = true;

    public int ProvinceId { get; set; }
    public Province Province { get; set; }

    public ICollection<Municipality> Municipalities { get; set; } = new List<Municipality>();
}
