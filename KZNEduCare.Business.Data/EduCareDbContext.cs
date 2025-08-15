using KZNEduCare.Business.Entities;
using Microsoft.EntityFrameworkCore;

namespace KZNEduCare.Business.Data;

public class EduCareDbContext : DbContext
{
    public EduCareDbContext(DbContextOptions<EduCareDbContext> options) : base(options) { }

    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Municipality> Municipalities => Set<Municipality>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Province>()
          .HasMany(p => p.Districts)
          .WithOne(d => d.Province)
          .HasForeignKey(d => d.ProvinceId);

        mb.Entity<District>()
          .HasMany(d => d.Municipalities)
          .WithOne(m => m.District)
          .HasForeignKey(m => m.DistrictId);

        mb.Entity<Municipality>()
          .HasMany(m => m.Schools)
          .WithOne(s => s.Municipality)
          .HasForeignKey(s => s.MunicipalityId);

        mb.Entity<School>()
          .HasMany(s => s.Students)
          .WithOne(st => st.School)
          .HasForeignKey(st => st.SchoolId);
    }
}
