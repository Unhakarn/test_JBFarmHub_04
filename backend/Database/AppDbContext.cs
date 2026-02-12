using Jbfarmhubbend.Models.Common;
using Jbfarmhubbend.Services.Common;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Reflection;

namespace Jbfarmhubbend.Database;

public class AppDbContext : DbContext
{
    private readonly IIdentityService? _identityService;
    private static readonly string[] SensitiveProperties = { "PasswordHash", "RefreshToken", "Secret", "SecretKey" };

    public AppDbContext(DbContextOptions<AppDbContext> options, IIdentityService? identityService = null) : base(options)
    {
        _identityService = identityService;
    }

    // Auth
    public DbSet<Models.Auth.User> Users { get; set; }
    public DbSet<Models.Auth.Role> Roles { get; set; }
    public DbSet<Models.Auth.Permission> Permissions { get; set; }
    public DbSet<Models.Auth.UserRole> UserRoles { get; set; }
    public DbSet<Models.Auth.RolePermission> RolePermissions { get; set; }
    public DbSet<Models.Auth.UserScope> UserScopes { get; set; }
    public DbSet<Models.Auth.Session> Sessions { get; set; }

    // Workflow
    public DbSet<Models.Workflow.ApprovalWorkflow> ApprovalWorkflows { get; set; }
    public DbSet<Models.Workflow.ApprovalWorkflowStep> ApprovalWorkflowSteps { get; set; }
    public DbSet<Models.Workflow.ApprovalRequest> ApprovalRequests { get; set; }
    public DbSet<Models.Workflow.ApprovalAction> ApprovalActions { get; set; }

    // Purchase
    public DbSet<Models.Purchase.PurchaseRequest> PurchaseRequests { get; set; }
    public DbSet<Models.Purchase.PurchaseRequestLine> PurchaseRequestLines { get; set; }

    // Warehouse
    public DbSet<Models.Warehouse.Warehouse> Warehouses { get; set; }
    public DbSet<Models.Warehouse.StockLot> StockLots { get; set; }
    public DbSet<Models.Warehouse.StockBalance> StockBalances { get; set; }
    public DbSet<Models.Warehouse.StockTransaction> StockTransactions { get; set; }
    public DbSet<Models.Warehouse.StockTransactionLine> StockTransactionLines { get; set; }

    // Facility
    public DbSet<Models.Facility.FacilityNode> FacilityNodes { get; set; }

    // MasterData
    public DbSet<Models.MasterData.MortalityType> MortalityTypes { get; set; }
    public DbSet<Models.MasterData.MortalityCause> MortalityCauses { get; set; }
    public DbSet<Models.MasterData.BusinessPartner> BusinessPartners { get; set; }
    public DbSet<Models.MasterData.Disease> Diseases { get; set; }
    public DbSet<Models.MasterData.TreatmentType> TreatmentTypes { get; set; }
    public DbSet<Models.MasterData.PigType> PigTypes { get; set; }
    public DbSet<Models.MasterData.Breed> Breeds { get; set; }
    public DbSet<Models.MasterData.UOM> UOMs { get; set; }
    public DbSet<Models.MasterData.ItemCategory> ItemCategories { get; set; }
    public DbSet<Models.MasterData.Item> Items { get; set; }
    public DbSet<Models.MasterData.ItemUOM> ItemUOMs { get; set; }
    public DbSet<Models.MasterData.ItemLotPolicy> ItemLotPolicies { get; set; }
    public DbSet<Models.MasterData.NotificationRule> NotificationRules { get; set; }
    public DbSet<Models.MasterData.Notification> Notifications { get; set; }

    // Common
    public DbSet<AuditLog> AuditLogs { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditEntries = OnBeforeSaveChanges();
        var result = await base.SaveChangesAsync(cancellationToken);
        await OnAfterSaveChanges(auditEntries);
        return result;
    }

    private List<AuditEntry> OnBeforeSaveChanges()
    {
        ChangeTracker.DetectChanges();
        var auditEntries = new List<AuditEntry>();
        var userId = _identityService?.GetUserId() ?? "System";

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged)
                continue;

            var auditEntry = new AuditEntry(entry)
            {
                TableName = entry.Entity.GetType().Name,
                UserId = userId,
                UserDisplayName = _identityService.GetUserDisplayName()
            };
            auditEntries.Add(auditEntry);

            foreach (var property in entry.Properties)
            {
                string propertyName = property.Metadata.Name;
                
                // Security: Filter out sensitive properties (Attribute or Keyword)
                var isNotAudited = property.Metadata.PropertyInfo?.GetCustomAttribute<NotAuditedAttribute>() != null;
                if (isNotAudited || SensitiveProperties.Contains(propertyName))
                    continue;

                if (property.Metadata.IsPrimaryKey())
                {
                    auditEntry.KeyValues[propertyName] = property.CurrentValue!;
                    continue;
                }

                switch (entry.State)
                {
                    case EntityState.Added:
                        auditEntry.AuditType = "Create";
                        auditEntry.NewValues[propertyName] = property.CurrentValue!;
                        break;

                    case EntityState.Deleted:
                        auditEntry.AuditType = "Delete";
                        auditEntry.OldValues[propertyName] = property.OriginalValue!;
                        break;

                    case EntityState.Modified:
                        if (property.IsModified)
                        {
                            auditEntry.ChangedColumns.Add(propertyName);
                            auditEntry.AuditType = "Update";
                            auditEntry.OldValues[propertyName] = property.OriginalValue!;
                            auditEntry.NewValues[propertyName] = property.CurrentValue!;
                        }
                        break;
                }
            }
        }

        foreach (var auditEntry in auditEntries.Where(_ => !_.HasTemporaryProperties))
        {
            AuditLogs.Add(auditEntry.ToAudit());
        }

        return auditEntries.Where(_ => _.HasTemporaryProperties).ToList();
    }

    private Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
    {
        if (auditEntries == null || auditEntries.Count == 0)
            return Task.CompletedTask;

        foreach (var auditEntry in auditEntries)
        {
            foreach (var prop in auditEntry.TemporaryProperties)
            {
                var isNotAudited = prop.Metadata.PropertyInfo?.GetCustomAttribute<NotAuditedAttribute>() != null;
                if (isNotAudited || SensitiveProperties.Contains(prop.Metadata.Name))
                    continue;

                if (prop.Metadata.IsPrimaryKey())
                {
                    auditEntry.KeyValues[prop.Metadata.Name] = prop.CurrentValue!;
                }
                else
                {
                    auditEntry.NewValues[prop.Metadata.Name] = prop.CurrentValue!;
                }
            }
            AuditLogs.Add(auditEntry.ToAudit());
        }

        return SaveChangesAsync();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Many-to-Many: UserRole
        modelBuilder.Entity<Models.Auth.UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<Models.Auth.UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);
        modelBuilder.Entity<Models.Auth.UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        // Many-to-Many: RolePermission
        modelBuilder.Entity<Models.Auth.RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });
        modelBuilder.Entity<Models.Auth.RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId);
        modelBuilder.Entity<Models.Auth.RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId);
            
        // Hierarchy: FacilityNode
        modelBuilder.Entity<Models.Facility.FacilityNode>()
            .HasOne(f => f.Parent)
            .WithMany(f => f.Children)
            .HasForeignKey(f => f.ParentId)
            .OnDelete(DeleteBehavior.Restrict); 
            
        // Precision
        modelBuilder.Entity<Models.MasterData.Item>().Property(i => i.Cost).HasPrecision(18, 2);
        modelBuilder.Entity<Models.MasterData.Item>().Property(i => i.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Models.MasterData.ItemUOM>().Property(i => i.ConversionFactor).HasPrecision(18, 4);
        modelBuilder.Entity<Models.Purchase.PurchaseRequestLine>().Property(p => p.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<Models.Purchase.PurchaseRequestLine>().Property(p => p.EstimatedPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Models.Warehouse.StockBalance>().Property(s => s.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<Models.Warehouse.StockTransactionLine>().Property(s => s.Quantity).HasPrecision(18, 4);
        modelBuilder.Entity<Models.Warehouse.StockTransactionLine>().Property(s => s.UnitCost).HasPrecision(18, 2);

        // Concurrency
        modelBuilder.Entity<Models.Warehouse.StockBalance>().Property(s => s.RowVersion).IsRowVersion();

        // Relationships: PR -> Lines
        modelBuilder.Entity<Models.Purchase.PurchaseRequestLine>()
            .HasOne(l => l.PurchaseRequest)
            .WithMany(r => r.Lines)
            .HasForeignKey(l => l.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Multiple Foreign Keys to same table: Warehouse
        modelBuilder.Entity<Models.Warehouse.StockTransactionLine>()
            .HasOne(l => l.FromWarehouse).WithMany().HasForeignKey(l => l.FromWarehouseId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Models.Warehouse.StockTransactionLine>()
            .HasOne(l => l.ToWarehouse).WithMany().HasForeignKey(l => l.ToWarehouseId).OnDelete(DeleteBehavior.Restrict);

        // --- EXPLICIT INDEXES (Optimization & Integrity) ---
        
        // Auth
        modelBuilder.Entity<Models.Auth.User>().HasIndex(u => u.Username).IsUnique();

        // Audit Logs (Frequent lookup by table or time)
        modelBuilder.Entity<Models.Common.AuditLog>().HasIndex(a => a.TableName);
        modelBuilder.Entity<Models.Common.AuditLog>().HasIndex(a => a.DateTime);

        // Master Data (Unique Codes for integrity and fast search)
        modelBuilder.Entity<Models.MasterData.Item>().HasIndex(i => i.Code).IsUnique();
        modelBuilder.Entity<Models.MasterData.UOM>().HasIndex(u => u.Code).IsUnique();
        modelBuilder.Entity<Models.MasterData.ItemCategory>().HasIndex(c => c.Code).IsUnique();
        modelBuilder.Entity<Models.MasterData.BusinessPartner>().HasIndex(b => b.Code).IsUnique();

        // Documents (Unique Numbers and date sorting)
        modelBuilder.Entity<Models.Purchase.PurchaseRequest>().HasIndex(p => p.DocumentNumber).IsUnique();
        modelBuilder.Entity<Models.Purchase.PurchaseRequest>().HasIndex(p => p.RequestDate);

        modelBuilder.Entity<Models.Warehouse.StockTransaction>().HasIndex(s => s.DocumentNumber).IsUnique();
        modelBuilder.Entity<Models.Warehouse.StockTransaction>().HasIndex(s => s.TransactionDate);
    }
}

internal class AuditEntry
{
    public AuditEntry(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        Entry = entry;
    }

    public Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry Entry { get; }
    public string UserId { get; set; } = string.Empty;
    public string UserDisplayName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public Dictionary<string, object> KeyValues { get; } = new();
    public Dictionary<string, object> OldValues { get; } = new();
    public Dictionary<string, object> NewValues { get; } = new();
    public List<Microsoft.EntityFrameworkCore.ChangeTracking.PropertyEntry> TemporaryProperties { get; } = new();
    public string AuditType { get; set; } = string.Empty;
    public List<string> ChangedColumns { get; } = new();
    public bool HasTemporaryProperties => TemporaryProperties.Any();

    public AuditLog ToAudit()
    {
        var audit = new AuditLog();
        audit.UserId = UserId;
        audit.UserDisplayName = UserDisplayName;
        audit.Type = AuditType;
        audit.TableName = TableName;
        audit.DateTime = DateTime.UtcNow;
        audit.PrimaryKey = JsonSerializer.Serialize(KeyValues);
        audit.OldValues = OldValues.Count == 0 ? null : JsonSerializer.Serialize(OldValues);
        audit.NewValues = NewValues.Count == 0 ? null : JsonSerializer.Serialize(NewValues);
        audit.AffectedColumns = ChangedColumns.Count == 0 ? null : JsonSerializer.Serialize(ChangedColumns);
        return audit;
    }
}
