namespace KZNEduCare.Business.Entities;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public bool IsEnabled { get; set; } = true;

    public int SchoolId { get; set; }
    public School School { get; set; }
}
