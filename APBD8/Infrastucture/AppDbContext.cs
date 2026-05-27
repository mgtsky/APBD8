using APBD8.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD8.Infrastucture;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pc> PCs => Set<Pc>();
    public DbSet<Component> Components => Set<Component>();
    public DbSet<ComponentType> ComponentTypes => Set<ComponentType>();
    public DbSet<ComponentManufacturer> ComponentManufacturers => Set<ComponentManufacturer>();
    public DbSet<PcComponent> PcComponents => Set<PcComponent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pc>(entity =>
        {
            entity.ToTable("PCs");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Weight).HasColumnType("float");
            entity.Property(x => x.CreatedAt).HasColumnType("datetime");
            entity.Property(x => x.Warranty).IsRequired();
            entity.Property(x => x.Stock).IsRequired();
        });

        modelBuilder.Entity<ComponentType>(entity =>
        {
            entity.ToTable("ComponentTypes");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Abbreviation).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<ComponentManufacturer>(entity =>
        {
            entity.ToTable("ComponentManufacturers");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Abbreviation).HasMaxLength(30).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(300).IsRequired();
            entity.Property(x => x.FoundationDate).HasColumnType("date");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.ToTable("Components");
            entity.HasKey(x => x.Code);

            entity.Property(x => x.Code).HasMaxLength(10);
            entity.Property(x => x.Name).HasMaxLength(300).IsRequired();
            entity.Property(x => x.Description).HasColumnType("nvarchar(max)").IsRequired();

            entity.HasOne(x => x.ComponentManufacturer)
                .WithMany(x => x.Components)
                .HasForeignKey(x => x.ComponentManufacturersId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ComponentType)
                .WithMany(x => x.Components)
                .HasForeignKey(x => x.ComponentTypesId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PcComponent>(entity =>
        {
            entity.ToTable("PCComponents");
            entity.HasKey(x => new { x.PcId, x.ComponentCode });

            entity.Property(x => x.Amount).IsRequired();

            entity.HasOne(x => x.Pc)
                .WithMany(x => x.PcComponents)
                .HasForeignKey(x => x.PcId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Component)
                .WithMany(x => x.PcComponents)
                .HasForeignKey(x => x.ComponentCode)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "NV",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "COR",
                FullName = "Corsair Gaming Inc.",
                FoundationDate = new DateTime(1994, 1, 1)
            }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5f,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
                Stock = 5
            },
            new Pc
            {
                Id = 2,
                Name = "Office Mini Pro",
                Weight = 4.2f,
                Warranty = 24,
                CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),
                Stock = 12
            },
            new Pc
            {
                Id = 3,
                Name = "Workstation Max",
                Weight = 9.8f,
                Warranty = 48,
                CreatedAt = new DateTime(2026, 3, 20, 10, 15, 0),
                Stock = 7
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU0000001",
                Name = "Ryzen 7 7800X3D",
                Description = "8-core gaming processor",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU0000001",
                Name = "RTX 4080 Super",
                Description = "High-end gaming graphics card",
                ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new Component
            {
                Code = "RAM0000001",
                Name = "Corsair Vengeance DDR5 16GB",
                Description = "DDR5 RAM module 16GB",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            },
            new Component
            {
                Code = "SSD0000001",
                Name = "Samsung 990 Pro 1TB",
                Description = "Fast NVMe SSD drive",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            },
            new Component
            {
                Code = "PSU0000001",
                Name = "Corsair RM850x",
                Description = "850W power supply",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent { PcId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "RAM0000001", Amount = 2 },

            new PcComponent { PcId = 2, ComponentCode = "SSD0000001", Amount = 1 },
            new PcComponent { PcId = 2, ComponentCode = "PSU0000001", Amount = 1 },

            new PcComponent { PcId = 3, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PcId = 3, ComponentCode = "RAM0000001", Amount = 4 },
            new PcComponent { PcId = 3, ComponentCode = "SSD0000001", Amount = 2 }
        );
    }
}