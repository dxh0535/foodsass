using FoodSaaS.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodSaaS.Api.Data;

public sealed class FoodSaaSDbContext(DbContextOptions<FoodSaaSDbContext> options) : DbContext(options)
{
    public DbSet<PlatformUser> PlatformUsers => Set<PlatformUser>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<StoreBusinessHour> StoreBusinessHours => Set<StoreBusinessHour>();
    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<StaffUserRole> StaffUserRoles => Set<StaffUserRole>();
    public DbSet<DiningArea> DiningAreas => Set<DiningArea>();
    public DbSet<DiningTable> DiningTables => Set<DiningTable>();
    public DbSet<TableQrCode> TableQrCodes => Set<TableQrCode>();
    public DbSet<TableSession> TableSessions => Set<TableSession>();
    public DbSet<DishCategory> DishCategories => Set<DishCategory>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<DishImage> DishImages => Set<DishImage>();
    public DbSet<DishSpecGroup> DishSpecGroups => Set<DishSpecGroup>();
    public DbSet<DishSpecOption> DishSpecOptions => Set<DishSpecOption>();
    public DbSet<DishSku> DishSkus => Set<DishSku>();
    public DbSet<DishSkuSpecOption> DishSkuSpecOptions => Set<DishSkuSpecOption>();
    public DbSet<DishTasteGroup> DishTasteGroups => Set<DishTasteGroup>();
    public DbSet<DishTasteOption> DishTasteOptions => Set<DishTasteOption>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemSpec> OrderItemSpecs => Set<OrderItemSpec>();
    public DbSet<OrderItemTaste> OrderItemTastes => Set<OrderItemTaste>();
    public DbSet<OrderStatusLog> OrderStatusLogs => Set<OrderStatusLog>();
    public DbSet<KitchenTicket> KitchenTickets => Set<KitchenTicket>();
    public DbSet<KitchenTicketItem> KitchenTicketItems => Set<KitchenTicketItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CashierShift> CashierShifts => Set<CashierShift>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerMember> CustomerMembers => Set<CustomerMember>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CustomerCoupon> CustomerCoupons => Set<CustomerCoupon>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationTable> ReservationTables => Set<ReservationTable>();
    public DbSet<StoreDailyStat> StoreDailyStats => Set<StoreDailyStat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurePlatform(modelBuilder);
        ConfigureTenantBusiness(modelBuilder);
        ConfigureStores(modelBuilder);
        ConfigureStaffAndPermissions(modelBuilder);
        ConfigureTables(modelBuilder);
        ConfigureDishes(modelBuilder);
        ConfigureOrders(modelBuilder);
        ConfigureKitchenAndPayments(modelBuilder);
        ConfigureCustomersCouponsReservationsAndStats(modelBuilder);
    }

    private static void ConfigurePlatform(ModelBuilder modelBuilder)
    {
        ConfigureEntity(modelBuilder.Entity<PlatformUser>());
        modelBuilder.Entity<PlatformUser>(entity =>
        {
            entity.ToTable("PlatformUsers");
            entity.Property(x => x.UserName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.UserName).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        ConfigureEntity(modelBuilder.Entity<Tenant>());
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.ToTable("Tenants");
            entity.Property(x => x.TenantCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.TenantName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ContactName).HasMaxLength(100);
            entity.Property(x => x.ContactPhone).HasMaxLength(30);
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.Property(x => x.PlanType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ExtensionJson).HasColumnType("jsonb");
            entity.HasIndex(x => x.TenantCode).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        ConfigureEntity(modelBuilder.Entity<Permission>());
        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permissions");
            entity.Property(x => x.PermissionCode).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PermissionName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.ModuleName).HasMaxLength(80).IsRequired();
            entity.HasIndex(x => x.PermissionCode).IsUnique().HasFilter("\"IsDeleted\" = false");
        });
    }

    private static void ConfigureTenantBusiness(ModelBuilder modelBuilder)
    {
        ConfigureTenantEntity(modelBuilder.Entity<Store>());
        ConfigureTenantEntity(modelBuilder.Entity<StoreBusinessHour>());
        ConfigureTenantEntity(modelBuilder.Entity<StaffUser>());
        ConfigureTenantEntity(modelBuilder.Entity<Role>());
        ConfigureTenantEntity(modelBuilder.Entity<RolePermission>());
        ConfigureTenantEntity(modelBuilder.Entity<StaffUserRole>());
        ConfigureTenantEntity(modelBuilder.Entity<DiningArea>());
        ConfigureTenantEntity(modelBuilder.Entity<DiningTable>());
        ConfigureTenantEntity(modelBuilder.Entity<TableQrCode>());
        ConfigureTenantEntity(modelBuilder.Entity<TableSession>());
        ConfigureTenantEntity(modelBuilder.Entity<DishCategory>());
        ConfigureTenantEntity(modelBuilder.Entity<Dish>());
        ConfigureTenantEntity(modelBuilder.Entity<DishImage>());
        ConfigureTenantEntity(modelBuilder.Entity<DishSpecGroup>());
        ConfigureTenantEntity(modelBuilder.Entity<DishSpecOption>());
        ConfigureTenantEntity(modelBuilder.Entity<DishSku>());
        ConfigureTenantEntity(modelBuilder.Entity<DishSkuSpecOption>());
        ConfigureTenantEntity(modelBuilder.Entity<DishTasteGroup>());
        ConfigureTenantEntity(modelBuilder.Entity<DishTasteOption>());
        ConfigureTenantEntity(modelBuilder.Entity<Order>());
        ConfigureTenantEntity(modelBuilder.Entity<OrderItem>());
        ConfigureTenantEntity(modelBuilder.Entity<OrderItemSpec>());
        ConfigureTenantEntity(modelBuilder.Entity<OrderItemTaste>());
        ConfigureTenantEntity(modelBuilder.Entity<OrderStatusLog>());
        ConfigureTenantEntity(modelBuilder.Entity<KitchenTicket>());
        ConfigureTenantEntity(modelBuilder.Entity<KitchenTicketItem>());
        ConfigureTenantEntity(modelBuilder.Entity<Payment>());
        ConfigureTenantEntity(modelBuilder.Entity<CashierShift>());
        ConfigureTenantEntity(modelBuilder.Entity<Customer>());
        ConfigureTenantEntity(modelBuilder.Entity<CustomerMember>());
        ConfigureTenantEntity(modelBuilder.Entity<Coupon>());
        ConfigureTenantEntity(modelBuilder.Entity<CustomerCoupon>());
        ConfigureTenantEntity(modelBuilder.Entity<Reservation>());
        ConfigureTenantEntity(modelBuilder.Entity<ReservationTable>());
        ConfigureTenantEntity(modelBuilder.Entity<StoreDailyStat>());
    }

    private static void ConfigureStores(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("Stores");
            entity.Property(x => x.StoreCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.StoreName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Address).HasMaxLength(500);
            entity.Property(x => x.Latitude).HasPrecision(10, 7);
            entity.Property(x => x.Longitude).HasPrecision(10, 7);
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.Property(x => x.BusinessLicenseNo).HasMaxLength(100);
            entity.Property(x => x.FoodLicenseNo).HasMaxLength(100);
            entity.Property(x => x.ExtensionJson).HasColumnType("jsonb");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreCode }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<StoreBusinessHour>(entity =>
        {
            entity.ToTable("StoreBusinessHours");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.DayOfWeek }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });
    }

    private static void ConfigureStaffAndPermissions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffUser>(entity =>
        {
            entity.ToTable("StaffUsers");
            entity.Property(x => x.UserName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(x => x.RealName).HasMaxLength(100);
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.UserName }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.IsDeleted });
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            entity.Property(x => x.RoleName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.RoleCode).HasMaxLength(80).IsRequired();
            entity.Property(x => x.ScopeType).HasMaxLength(30).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.RoleCode }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.ToTable("RolePermissions");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Permission>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.RoleId, x.PermissionId }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<StaffUserRole>(entity =>
        {
            entity.ToTable("StaffUserRoles");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<StaffUser>().WithMany().HasForeignKey(x => x.StaffUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StaffUserId, x.RoleId }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });
    }

    private static void ConfigureTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DiningArea>(entity =>
        {
            entity.ToTable("DiningAreas");
            entity.Property(x => x.AreaName).HasMaxLength(100).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.AreaName }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<DiningTable>(entity =>
        {
            entity.ToTable("DiningTables");
            entity.Property(x => x.TableNo).HasMaxLength(50).IsRequired();
            entity.Property(x => x.TableName).HasMaxLength(100);
            entity.Property(x => x.TableType).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.Property(x => x.PrivateRoomFee).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiningArea>().WithMany().HasForeignKey(x => x.AreaId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.TableNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.Status });
        });

        modelBuilder.Entity<TableQrCode>(entity =>
        {
            entity.ToTable("TableQrCodes");
            entity.Property(x => x.QrCodeValue).HasMaxLength(120).IsRequired();
            entity.Property(x => x.QrCodeUrl).HasMaxLength(500);
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiningTable>().WithMany().HasForeignKey(x => x.TableId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.QrCodeValue).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<TableSession>(entity =>
        {
            entity.ToTable("TableSessions");
            entity.Property(x => x.SessionNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiningTable>().WithMany().HasForeignKey(x => x.TableId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.SessionNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.Status });
        });
    }

    private static void ConfigureDishes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DishCategory>(entity =>
        {
            entity.ToTable("DishCategories");
            entity.Property(x => x.CategoryName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishCategory>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.SortOrder });
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.ToTable("Dishes");
            entity.Property(x => x.DishName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.DishCode).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.BasePrice).HasPrecision(18, 2);
            entity.Property(x => x.Unit).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.Property(x => x.TherapyTags).HasColumnType("text[]");
            entity.Property(x => x.ContraindicationTags).HasColumnType("text[]");
            entity.Property(x => x.NutritionJson).HasColumnType("jsonb");
            entity.Property(x => x.ExtensionJson).HasColumnType("jsonb");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishCategory>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.DishCode }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.Status });
        });

        modelBuilder.Entity<DishImage>(entity =>
        {
            entity.ToTable("DishImages");
            entity.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dish>().WithMany().HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DishSpecGroup>(entity =>
        {
            entity.ToTable("DishSpecGroups");
            entity.Property(x => x.GroupName).HasMaxLength(100).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dish>().WithMany().HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DishSpecOption>(entity =>
        {
            entity.ToTable("DishSpecOptions");
            entity.Property(x => x.OptionName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PriceDelta).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishSpecGroup>().WithMany().HasForeignKey(x => x.SpecGroupId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DishSku>(entity =>
        {
            entity.ToTable("DishSkus");
            entity.Property(x => x.SkuName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.SkuCode).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dish>().WithMany().HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.SkuCode }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<DishSkuSpecOption>(entity =>
        {
            entity.ToTable("DishSkuSpecOptions");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishSku>().WithMany().HasForeignKey(x => x.SkuId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishSpecOption>().WithMany().HasForeignKey(x => x.SpecOptionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.SkuId, x.SpecOptionId }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<DishTasteGroup>(entity =>
        {
            entity.ToTable("DishTasteGroups");
            entity.Property(x => x.GroupName).HasMaxLength(100).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dish>().WithMany().HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DishTasteOption>(entity =>
        {
            entity.ToTable("DishTasteOptions");
            entity.Property(x => x.OptionName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PriceDelta).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishTasteGroup>().WithMany().HasForeignKey(x => x.TasteGroupId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureOrders(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.Property(x => x.OrderNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.OrderType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.OrderSource).HasMaxLength(40).IsRequired();
            entity.Property(x => x.OrderStatus).HasMaxLength(40).IsRequired();
            entity.Property(x => x.KitchenStatus).HasMaxLength(40).IsRequired();
            entity.Property(x => x.PaymentStatus).HasMaxLength(40).IsRequired();
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            entity.Property(x => x.PayableAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaidAmount).HasPrecision(18, 2);
            entity.Property(x => x.Remark).HasMaxLength(1000);
            entity.Property(x => x.DietaryAdviceSnapshotJson).HasColumnType("jsonb");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiningTable>().WithMany().HasForeignKey(x => x.TableId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<TableSession>().WithMany().HasForeignKey(x => x.TableSessionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Reservation>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CustomerMember>().WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.OrderNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.OrderStatus, x.CreatedAt });
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.PaymentStatus, x.CreatedAt });
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.Property(x => x.DishNameSnapshot).HasMaxLength(200).IsRequired();
            entity.Property(x => x.SkuNameSnapshot).HasMaxLength(200);
            entity.Property(x => x.Quantity).HasPrecision(18, 3);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.TotalPrice).HasPrecision(18, 2);
            entity.Property(x => x.KitchenStatus).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Remark).HasMaxLength(1000);
            entity.Property(x => x.TherapyTagsSnapshot).HasColumnType("text[]");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Dish>().WithMany().HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DishSku>().WithMany().HasForeignKey(x => x.SkuId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.OrderId });
        });

        modelBuilder.Entity<OrderItemSpec>(entity =>
        {
            entity.ToTable("OrderItemSpecs");
            entity.Property(x => x.SpecGroupName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SpecOptionName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PriceDelta).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrderItem>().WithMany().HasForeignKey(x => x.OrderItemId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItemTaste>(entity =>
        {
            entity.ToTable("OrderItemTastes");
            entity.Property(x => x.TasteGroupName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.TasteOptionName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PriceDelta).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrderItem>().WithMany().HasForeignKey(x => x.OrderItemId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderStatusLog>(entity =>
        {
            entity.ToTable("OrderStatusLogs");
            entity.Property(x => x.FromStatus).HasMaxLength(40);
            entity.Property(x => x.ToStatus).HasMaxLength(40).IsRequired();
            entity.Property(x => x.OperatorType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Remark).HasMaxLength(1000);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<StaffUser>().WithMany().HasForeignKey(x => x.OperatorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.OrderId, x.CreatedAt });
        });
    }

    private static void ConfigureKitchenAndPayments(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KitchenTicket>(entity =>
        {
            entity.ToTable("KitchenTickets");
            entity.Property(x => x.TicketNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.TicketStatus).HasMaxLength(40).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<StaffUser>().WithMany().HasForeignKey(x => x.AcceptedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.TicketNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.TicketStatus, x.CreatedAt });
        });

        modelBuilder.Entity<KitchenTicketItem>(entity =>
        {
            entity.ToTable("KitchenTicketItems");
            entity.Property(x => x.DishNameSnapshot).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Quantity).HasPrecision(18, 3);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<KitchenTicket>().WithMany().HasForeignKey(x => x.KitchenTicketId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrderItem>().WithMany().HasForeignKey(x => x.OrderItemId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");
            entity.Property(x => x.PaymentNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.PaymentMethod).HasMaxLength(40).IsRequired();
            entity.Property(x => x.PaymentChannel).HasMaxLength(60);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.Property(x => x.TransactionNo).HasMaxLength(120);
            entity.Property(x => x.RefundAmount).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.PaymentNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.Status, x.CreatedAt });
        });

        modelBuilder.Entity<CashierShift>(entity =>
        {
            entity.ToTable("CashierShifts");
            entity.Property(x => x.ShiftNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.OpeningCashAmount).HasPrecision(18, 2);
            entity.Property(x => x.ClosingCashAmount).HasPrecision(18, 2);
            entity.Property(x => x.TotalReceivedAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<StaffUser>().WithMany().HasForeignKey(x => x.StaffUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.ShiftNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });
    }

    private static void ConfigureCustomersCouponsReservationsAndStats(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.Property(x => x.OpenId).HasMaxLength(120);
            entity.Property(x => x.UnionId).HasMaxLength(120);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.NickName).HasMaxLength(120);
            entity.Property(x => x.AvatarUrl).HasMaxLength(500);
            entity.Property(x => x.Gender).HasMaxLength(30);
            entity.Property(x => x.AllergyTags).HasColumnType("text[]");
            entity.Property(x => x.DietaryPreferenceTags).HasColumnType("text[]");
            entity.Property(x => x.ConstitutionType).HasMaxLength(80);
            entity.Property(x => x.HealthProfileJson).HasColumnType("jsonb");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.OpenId }).HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.Phone }).HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<CustomerMember>(entity =>
        {
            entity.ToTable("CustomerMembers");
            entity.Property(x => x.MemberNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.LevelName).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Balance).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.MemberNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.ToTable("Coupons");
            entity.Property(x => x.CouponName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.CouponType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            entity.Property(x => x.DiscountRate).HasPrecision(8, 4);
            entity.Property(x => x.MinOrderAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.Status });
        });

        modelBuilder.Entity<CustomerCoupon>(entity =>
        {
            entity.ToTable("CustomerCoupons");
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Coupon>().WithMany().HasForeignKey(x => x.CouponId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Order>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.CustomerId, x.Status });
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations");
            entity.Property(x => x.ReservationNo).HasMaxLength(80).IsRequired();
            entity.Property(x => x.ContactName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.ContactPhone).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.Property(x => x.DepositAmount).HasPrecision(18, 2);
            entity.Property(x => x.Remark).HasMaxLength(1000);
            entity.Property(x => x.TherapyGoalTags).HasColumnType("text[]");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.ReservationNo }).IsUnique().HasFilter("\"IsDeleted\" = false");
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.ReservationTime, x.Status });
        });

        modelBuilder.Entity<ReservationTable>(entity =>
        {
            entity.ToTable("ReservationTables");
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Reservation>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<DiningTable>().WithMany().HasForeignKey(x => x.TableId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.ReservationId, x.TableId }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });

        modelBuilder.Entity<StoreDailyStat>(entity =>
        {
            entity.ToTable("StoreDailyStats");
            entity.Property(x => x.SalesAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaidAmount).HasPrecision(18, 2);
            entity.Property(x => x.RefundAmount).HasPrecision(18, 2);
            entity.Property(x => x.AverageOrderAmount).HasPrecision(18, 2);
            entity.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.TenantId, x.StoreId, x.StatDate }).IsUnique().HasFilter("\"IsDeleted\" = false");
        });
    }

    private static void ConfigureEntity<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : EntityBase
    {
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Id).ValueGeneratedNever();
        entity.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        entity.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
        entity.Property(x => x.IsDeleted).HasDefaultValue(false);
    }

    private static void ConfigureTenantEntity<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : TenantEntityBase
    {
        ConfigureEntity(entity);
        entity.Property(x => x.TenantId).IsRequired();
        entity.HasIndex(x => new { x.TenantId, x.IsDeleted });
    }
}
