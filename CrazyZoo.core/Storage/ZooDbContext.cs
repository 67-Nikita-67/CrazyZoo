using Microsoft.EntityFrameworkCore;

namespace CrazyZoo.Core.Storage;

public class ZooDbContext : DbContext
{
    public ZooDbContext(DbContextOptions<ZooDbContext> options)
        : base(options)
    {
    }
    public DbSet<AnimalEntity> Animals => Set<AnimalEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var animal = modelBuilder.Entity<AnimalEntity>();

        animal.ToTable("Animals");

        animal.HasKey(a => a.Id);

        animal.Property(a => a.Name)
            .HasMaxLength(100)
            .IsRequired();

        animal.Property(a => a.Group)
            .HasMaxLength(50)
            .IsRequired();

        animal.HasDiscriminator<string>("Type")
        .HasValue<MonkeyEntity>("Monkey")
        .HasValue<PenguinEntity>("Penguin")
        .HasValue<LionEntity>("Lion")
        .HasValue<ParrotEntity>("Parrot")
        .HasValue<ElephantEntity>("Elephant")
        .HasValue<GiraffeEntity>("Giraffe")
        .HasValue<CrocodileEntity>("Crocodile")
        .HasValue<KangarooEntity>("Kangaroo");
    }
}