namespace FoodSaaS.Api.Domain;

public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool IsDeleted { get; set; }
}

public abstract class TenantEntityBase : EntityBase
{
    public Guid TenantId { get; set; }
}

public sealed class PlatformUser : EntityBase
{
    public string UserName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public DateTimeOffset? LastLoginAt { get; set; }
}

public sealed class Tenant : EntityBase
{
    public string TenantCode { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string Status { get; set; } = "Active";
    public string PlanType { get; set; } = "Free";
    public DateTimeOffset? ExpireAt { get; set; }
    public bool HealthServiceEnabled { get; set; }
    public string? ExtensionJson { get; set; }
}

public sealed class Store : TenantEntityBase
{
    public string StoreCode { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string Status { get; set; } = "Active";
    public string? BusinessLicenseNo { get; set; }
    public string? FoodLicenseNo { get; set; }
    public bool HealthServiceEnabled { get; set; }
    public string? ExtensionJson { get; set; }
}

public sealed class StoreBusinessHour : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public int DayOfWeek { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public bool IsClosed { get; set; }
}

public sealed class StaffUser : TenantEntityBase
{
    public Guid? StoreId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? RealName { get; set; }
    public string Status { get; set; } = "Active";
    public DateTimeOffset? LastLoginAt { get; set; }
}

public sealed class Role : TenantEntityBase
{
    public Guid? StoreId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;
    public string ScopeType { get; set; } = "Store";
}

public sealed class Permission : EntityBase
{
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
}

public sealed class RolePermission : TenantEntityBase
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public sealed class StaffUserRole : TenantEntityBase
{
    public Guid StaffUserId { get; set; }
    public Guid RoleId { get; set; }
}

public sealed class DiningArea : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class DiningTable : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public Guid? AreaId { get; set; }
    public string TableNo { get; set; } = string.Empty;
    public string? TableName { get; set; }
    public string TableType { get; set; } = "NormalTable";
    public int Capacity { get; set; }
    public int? MinCapacity { get; set; }
    public string Status { get; set; } = "Available";
    public bool IsReservable { get; set; } = true;
    public decimal PrivateRoomFee { get; set; }
}

public sealed class TableQrCode : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public Guid TableId { get; set; }
    public string QrCodeValue { get; set; } = string.Empty;
    public string? QrCodeUrl { get; set; }
    public string Status { get; set; } = "Active";
    public DateTimeOffset? ExpiredAt { get; set; }
}

public sealed class TableSession : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public Guid TableId { get; set; }
    public string SessionNo { get; set; } = string.Empty;
    public int CustomerCount { get; set; }
    public string Status { get; set; } = "Open";
    public DateTimeOffset OpenedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ClosedAt { get; set; }
}

public sealed class DishCategory : TenantEntityBase
{
    public Guid? StoreId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public int SortOrder { get; set; }
    public string Status { get; set; } = "Active";
}

public sealed class Dish : TenantEntityBase
{
    public Guid? StoreId { get; set; }
    public Guid? CategoryId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public string DishCode { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public string Unit { get; set; } = "份";
    public string Status { get; set; } = "Active";
    public bool IsRecommended { get; set; }
    public bool IsMedicinal { get; set; }
    public string[] TherapyTags { get; set; } = [];
    public string[] ContraindicationTags { get; set; } = [];
    public string? NutritionJson { get; set; }
    public string? ExtensionJson { get; set; }
}

public sealed class DishImage : TenantEntityBase
{
    public Guid DishId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

public sealed class DishSpecGroup : TenantEntityBase
{
    public Guid DishId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int SortOrder { get; set; }
}

public sealed class DishSpecOption : TenantEntityBase
{
    public Guid SpecGroupId { get; set; }
    public string OptionName { get; set; } = string.Empty;
    public decimal PriceDelta { get; set; }
    public int SortOrder { get; set; }
}

public sealed class DishSku : TenantEntityBase
{
    public Guid DishId { get; set; }
    public string SkuName { get; set; } = string.Empty;
    public string SkuCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? StockQuantity { get; set; }
    public string Status { get; set; } = "Active";
}

public sealed class DishSkuSpecOption : TenantEntityBase
{
    public Guid SkuId { get; set; }
    public Guid SpecOptionId { get; set; }
}

public sealed class DishTasteGroup : TenantEntityBase
{
    public Guid DishId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int MaxSelectCount { get; set; } = 1;
}

public sealed class DishTasteOption : TenantEntityBase
{
    public Guid TasteGroupId { get; set; }
    public string OptionName { get; set; } = string.Empty;
    public decimal PriceDelta { get; set; }
}

public sealed class Order : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public string OrderType { get; set; } = "DineIn";
    public string OrderSource { get; set; } = "QrCode";
    public Guid? TableId { get; set; }
    public Guid? TableSessionId { get; set; }
    public Guid? ReservationId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? MemberId { get; set; }
    public int PeopleCount { get; set; }
    public string OrderStatus { get; set; } = "Pending";
    public string KitchenStatus { get; set; } = "Pending";
    public string PaymentStatus { get; set; } = "Unpaid";
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal PayableAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string? Remark { get; set; }
    public Guid? HealthPlanId { get; set; }
    public Guid? PrescriptionPlanId { get; set; }
    public string? DietaryAdviceSnapshotJson { get; set; }
}

public sealed class OrderItem : TenantEntityBase
{
    public Guid OrderId { get; set; }
    public Guid DishId { get; set; }
    public Guid? SkuId { get; set; }
    public string DishNameSnapshot { get; set; } = string.Empty;
    public string? SkuNameSnapshot { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string KitchenStatus { get; set; } = "Pending";
    public string? Remark { get; set; }
    public string[] TherapyTagsSnapshot { get; set; } = [];
}

public sealed class OrderItemSpec : TenantEntityBase
{
    public Guid OrderItemId { get; set; }
    public string SpecGroupName { get; set; } = string.Empty;
    public string SpecOptionName { get; set; } = string.Empty;
    public decimal PriceDelta { get; set; }
}

public sealed class OrderItemTaste : TenantEntityBase
{
    public Guid OrderItemId { get; set; }
    public string TasteGroupName { get; set; } = string.Empty;
    public string TasteOptionName { get; set; } = string.Empty;
    public decimal PriceDelta { get; set; }
}

public sealed class OrderStatusLog : TenantEntityBase
{
    public Guid OrderId { get; set; }
    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = string.Empty;
    public Guid? OperatorId { get; set; }
    public string OperatorType { get; set; } = "Staff";
    public string? Remark { get; set; }
}

public sealed class KitchenTicket : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public Guid OrderId { get; set; }
    public string TicketNo { get; set; } = string.Empty;
    public string TicketStatus { get; set; } = "Pending";
    public Guid? AcceptedBy { get; set; }
    public DateTimeOffset? AcceptedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

public sealed class KitchenTicketItem : TenantEntityBase
{
    public Guid KitchenTicketId { get; set; }
    public Guid OrderItemId { get; set; }
    public string DishNameSnapshot { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Status { get; set; } = "Pending";
}

public sealed class Payment : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public Guid OrderId { get; set; }
    public string PaymentNo { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = "Cash";
    public string? PaymentChannel { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public string? TransactionNo { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public decimal RefundAmount { get; set; }
}

public sealed class CashierShift : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public Guid StaffUserId { get; set; }
    public string ShiftNo { get; set; } = string.Empty;
    public DateTimeOffset OpenedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ClosedAt { get; set; }
    public decimal OpeningCashAmount { get; set; }
    public decimal ClosingCashAmount { get; set; }
    public decimal TotalReceivedAmount { get; set; }
    public string Status { get; set; } = "Open";
}

public sealed class Customer : TenantEntityBase
{
    public string? OpenId { get; set; }
    public string? UnionId { get; set; }
    public string? Phone { get; set; }
    public string? NickName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Gender { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string[] AllergyTags { get; set; } = [];
    public string[] DietaryPreferenceTags { get; set; } = [];
    public string? ConstitutionType { get; set; }
    public string? HealthProfileJson { get; set; }
}

public sealed class CustomerMember : TenantEntityBase
{
    public Guid? StoreId { get; set; }
    public Guid CustomerId { get; set; }
    public string MemberNo { get; set; } = string.Empty;
    public string LevelName { get; set; } = "Default";
    public int Points { get; set; }
    public decimal Balance { get; set; }
    public string Status { get; set; } = "Active";
    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Coupon : TenantEntityBase
{
    public Guid? StoreId { get; set; }
    public string CouponName { get; set; } = string.Empty;
    public string CouponType { get; set; } = "Amount";
    public decimal? DiscountAmount { get; set; }
    public decimal? DiscountRate { get; set; }
    public decimal MinOrderAmount { get; set; }
    public DateTimeOffset ValidFrom { get; set; }
    public DateTimeOffset ValidTo { get; set; }
    public int TotalQuantity { get; set; }
    public int IssuedQuantity { get; set; }
    public string Status { get; set; } = "Active";
}

public sealed class CustomerCoupon : TenantEntityBase
{
    public Guid CustomerId { get; set; }
    public Guid CouponId { get; set; }
    public string Status { get; set; } = "Unused";
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UsedAt { get; set; }
    public Guid? OrderId { get; set; }
}

public sealed class Reservation : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public string ReservationNo { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public int PeopleCount { get; set; }
    public DateTimeOffset ReservationTime { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal DepositAmount { get; set; }
    public string? Remark { get; set; }
    public bool PreOrderRequired { get; set; }
    public bool HealthConsultationRequired { get; set; }
    public string[] TherapyGoalTags { get; set; } = [];
}

public sealed class ReservationTable : TenantEntityBase
{
    public Guid ReservationId { get; set; }
    public Guid TableId { get; set; }
}

public sealed class StoreDailyStat : TenantEntityBase
{
    public Guid StoreId { get; set; }
    public DateOnly StatDate { get; set; }
    public int OrderCount { get; set; }
    public int CustomerCount { get; set; }
    public decimal SalesAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RefundAmount { get; set; }
    public decimal AverageOrderAmount { get; set; }
}
