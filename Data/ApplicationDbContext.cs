using Suppliers.API.Enums;
using Suppliers.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Azure.Messaging;

namespace Suppliers.API.Data;

public class ApplicationDbContext : IdentityUserContext<ApplicationUser>
{

    public DbSet<AdminUser> AdminUsers { get; set; }
    public DbSet<OwnerUser> OwnerUsers { get; set; }
    public DbSet<SupplierUser> SupplierUsers { get; set; }
    public DbSet<AcumaticaSupplierData> AcumaticaSuppliersData { get; set; }
    public DbSet<AcumaticaSupplierAddressData> AcumaticaSuppliersAddressData { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
    public DbSet<Bill> Bills { get; set; }
    public DbSet<BillDetail> BillDetails { get; set; }
    public DbSet<Payment> Payments { get; set; }

    public DbSet<License> Licenses { get; set; }
    public DbSet<AcumaticaSetting> AcumaticaSettings { get; set; }
    //public DbSet<Document> Documents { get; set; }
    public DbSet<Reception> Receptions { get; set; }
    public DbSet<Setting> Settings { get; set; }
    public DbSet<AcumaticaSyncLog> AcumaticaSyncLogs { get; set; }

    public ApplicationDbContext (DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        
    }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    base.OnModelCreating(modelBuilder);
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed AspNetUsers table with default admin user
        //var hasher = new PasswordHasher<ApplicationUser>();

        //var adminEmail = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("SiteSettings")["AdminEmail"];
        //var adminPassword = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("SiteSettings")["AdminPassword"];

        //modelBuilder.Entity<ApplicationUser>().HasData(
        //    new ApplicationUser
        //    {
        //        Id = "80c8b6b1-e2b6-45e8-b044-8f2178a90111", // primary key
        //        UserName = "admin",
        //        NormalizedUserName = "ADMIN",
        //        PasswordHash = hasher.HashPassword(null, adminPassword),
        //        Email = adminEmail,
        //        NormalizedEmail = adminEmail.ToUpper(),
        //        CompanyName = "Elysian-Cloud",
        //        Address = "Mexico",
        //        Role = Role.Admin
        //    }
        //);

        modelBuilder.Entity<ApplicationUser>()
            .HasDiscriminator<string>("UserType")
            .HasValue<AdminUser>("Admin")
            .HasValue<OwnerUser>("Owner")
            .HasValue<SupplierUser>("Supplier");

        // Configure OwnerUser - License(One-to-One) relationship
        modelBuilder.Entity<OwnerUser>()
            .HasOne(ou => ou.License) 
            .WithOne(l => l.OwnerUser) 
            .HasForeignKey<License>(l => l.OwnerUserId) 
            .OnDelete(DeleteBehavior.Cascade);

        // Configure OwnerUser - AcumaticaSetting(One-to-One) relationship
        modelBuilder.Entity<OwnerUser>()
            .HasOne(ou => ou.AcumaticaSetting)
            .WithOne(acsett => acsett.OwnerUser)
            .HasForeignKey<AcumaticaSetting>(acsett => acsett.OwnerUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure SupplierUser - OwnerUser(Many-to-One) relationship
        modelBuilder.Entity<SupplierUser>()
            .HasOne(su => su.OwnerUser)
            .WithMany(ou => ou.Suppliers)
            .HasForeignKey(su => su.OwnerUserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Configure AcumaticaSyncLog - OwnerUser(Many-to-One) relationship
        modelBuilder.Entity<AcumaticaSyncLog>()
            .HasOne(asl => asl.OwnerUser)
            .WithMany(ou => ou.AcumaticaSynchronizationLogs)
            .HasForeignKey(asl => asl.OwnerUserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Configure SupplierUser - AcumaticaSupplierData(One-to-One) relationship
        modelBuilder.Entity<SupplierUser>()
            .HasOne(su => su.AcumaticaSupplierData)
            .WithOne(acsupdata => acsupdata.SupplierUser)
            .HasForeignKey<AcumaticaSupplierData>(acsupdata => acsupdata.SupplierUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure AcumaticaSupplierData - AcumaticaSupplierAddressData(One-to-One) relationship
        modelBuilder.Entity<AcumaticaSupplierData>()
            .HasOne(acsupdata => acsupdata.AcumaticaSupplierAddressData)
            .WithOne(acsupaddrdata => acsupaddrdata.AcumaticaSupplierData)
            .HasForeignKey<AcumaticaSupplierAddressData>(acsupaddrdata => acsupaddrdata.AcumaticaSupplierDataId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure PurchaseOrder - SupplierUser(Many-to-One) relationship
        modelBuilder.Entity<PurchaseOrder>()
            .HasOne(po => po.SupplierUser)
            .WithMany(su => su.PurchaseOrders)
            .HasForeignKey(po => po.SupplierUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure PurchaseOrderDetail - PurchaseOrder(Many-to-One) relationship
        modelBuilder.Entity<PurchaseOrderDetail>()
            .HasOne(pod => pod.PurchaseOrder)
            .WithMany(po => po.PurchaseOrderDetails)
            .HasForeignKey(pod => pod.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Bill - SupplierUser(Many-to-One) relationship
        modelBuilder.Entity<Bill>()
            .HasOne(b => b.SupplierUser)
            .WithMany(su => su.Bills)
            .HasForeignKey(b => b.SupplierUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure BillDetail - Bill(Many-to-One) relationship
        modelBuilder.Entity<BillDetail>()
            .HasOne(bd => bd.Bill)
            .WithMany(b => b.BillDetails)
            .HasForeignKey(bd => bd.BillId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure BillDetail - PurchaseOrder(Many-to-One) relationship
        modelBuilder.Entity<BillDetail>()
            .HasOne(bd => bd.PurchaseOrder)
            .WithMany(po => po.BillDetails)
            .HasForeignKey(bd => bd.PurchaseOrderId)
            .OnDelete(DeleteBehavior.NoAction);
            //.OnDelete(DeleteBehavior.Cascade);

        // Configure Payment - Bill(Many-to-One) relationship
        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Bill)
            .WithMany(b => b.Payments)
            .HasForeignKey(p => p.BillId)
            .OnDelete(DeleteBehavior.NoAction);
            //.OnDelete(DeleteBehavior.Cascade);

        // Configure Payment - SupplierUser(Many-to-One) relationship
        modelBuilder.Entity<Payment>()
            .HasOne(p => p.SupplierUser)
            .WithMany(su => su.Payments)
            .HasForeignKey(p => p.SupplierUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Reception - Purchase Order(Many-to-One) relationship
        modelBuilder.Entity<Reception>()
            .HasOne(r => r.PurchaseOrder)
            .WithMany(po => po.Receptions)
            .HasForeignKey(r => r.PurchaseOrderId)
            .OnDelete(DeleteBehavior.NoAction);
        //.OnDelete(DeleteBehavior.Cascade);

        // Configure Reception - SupplierUser(Many-to-One) relationship
        modelBuilder.Entity<Reception>()
            .HasOne(r => r.SupplierUser)
            .WithMany(su => su.Receptions)
            .HasForeignKey(r => r.SupplierUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure decimal precision for Amount fields
        modelBuilder.Entity<PurchaseOrder>()
            .Property(po => po.OrderTotal)
            .HasColumnType("decimal(18,2)")
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bill>()
            .Property(b => b.Amount)
            .HasColumnType("decimal(18,2)")
            .HasPrecision(18, 2);

        modelBuilder.Entity<Bill>()
            .Property(b => b.Balance)
            .HasColumnType("decimal(18,2)")
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.PaymentAmount)
            .HasColumnType("decimal(18,2)")
            .HasPrecision(18, 2);

        modelBuilder.Entity<BillDetail>()
           .Property(bd => bd.Amount)
           .HasColumnType("decimal(18,2)")
           .HasPrecision(18, 2);

        modelBuilder.Entity<BillDetail>()
           .Property(bd => bd.Qty)
           .HasColumnType("decimal(18,0)")
           .HasPrecision(18, 0);

        modelBuilder.Entity<BillDetail>()
           .Property(bd => bd.UnitCost)
           .HasColumnType("decimal(18,2)")
           .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseOrderDetail>()
          .Property(pod => pod.Amount)
          .HasColumnType("decimal(18,2)")
          .HasPrecision(18, 2);

        modelBuilder.Entity<PurchaseOrderDetail>()
          .Property(pod => pod.OrderedQty)
          .HasColumnType("decimal(18,0)")
          .HasPrecision(18, 0);

        modelBuilder.Entity<PurchaseOrderDetail>()
          .Property(pod => pod.QtyOnReceipts)
          .HasColumnType("decimal(18,0)")
          .HasPrecision(18, 0);

        modelBuilder.Entity<PurchaseOrderDetail>()
          .Property(pod => pod.UnitCost)
          .HasColumnType("decimal(18,2)")
          .HasPrecision(18, 2);

        modelBuilder.Entity<Reception>()
         .Property(r => r.UnbilledQty)
         .HasColumnType("decimal(18,0)")
         .HasPrecision(18, 0);

        modelBuilder.Entity<Reception>()
          .Property(r => r.OrderTotal)
          .HasColumnType("decimal(18,2)")
          .HasPrecision(18, 2);
    }
}