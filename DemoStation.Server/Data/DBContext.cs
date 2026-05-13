using DemoStation.Core;
using Microsoft.EntityFrameworkCore;

namespace DemoStation.Server.Data
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<GasStations> GasStations { get; set; }
        public DbSet<Invoices> Invoices { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<PriceFule> priceFules { get; set; }

        public DbSet<Representative> Representatives { get; set; }
        public DbSet<Workshop> Workshops { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Manifest> Manifests { get; set; }
        public DbSet<DailyWorkshop> DailyWorkshops { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // تحديد الدقة لخاصية Amount في جدول Invoices
        modelBuilder.Entity<Invoices>()
            .Property(i => i.Amount)
            .HasColumnType("decimal(18, 2)"); // 18 رقم إجمالي، 2 بعد الفاصلة

        // تحديد الدقة لخاصية FuelLiters في جدول Invoices (إذا كانت decimal)
        modelBuilder.Entity<Invoices>()
            .Property(i => i.FuelLiters)
            .HasColumnType("decimal(10, 3)"); // 10 أرقام إجمالي، 3 بعد الفاصلة (للترات)

        // تحديد الدقة لخاصية PricePerLiter في جدول PriceFule
        modelBuilder.Entity<PriceFule>()
            .Property(pf => pf.PricePerLiter)
            .HasColumnType("decimal(18, 2)"); // 18 رقم إجمالي، 2 بعد الفاصلة

            modelBuilder.Entity<Manifest>()
                    .HasIndex(m => m.QrCode)
                    .IsUnique();

            // في OnModelCreating
            modelBuilder.Entity<Manifest>()
                .HasIndex(m => m.QRalbayan)
                .IsUnique()
                .HasFilter("QRalbayan <> '' AND QRalbayan IS NOT NULL");

            modelBuilder.Entity<DailyWorkshop>()
                .HasIndex(d => new { d.WorkshopId, d.WorkDate })
                .IsUnique();
        }


    }
}
