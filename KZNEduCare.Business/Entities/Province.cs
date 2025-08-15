namespace KZNEduCare.Business.Entities;

public class Province
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsEnabled { get; set; } = true;

    public ICollection<District> Districts { get; set; } = new List<District>();
}
