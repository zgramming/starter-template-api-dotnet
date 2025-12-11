using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<ApplicationCategory> ApplicationCategories { get; set; }
    public DbSet<ApplicationModule> ApplicationModules { get; set; }
    public DbSet<ApplicationMenu> ApplicationMenus { get; set; }
    public DbSet<MasterCategory> MasterCategories { get; set; }
    public DbSet<MasterData> MasterData { get; set; }
    public DbSet<MasterDataParameter> MasterDataParameters { get; set; }
    public DbSet<Parameter> Parameters { get; set; }
    public DbSet<PermissionType> PermissionTypes { get; set; }
    public DbSet<AccessCategory> AccessCategories { get; set; }
    public DbSet<AccessModule> AccessModules { get; set; }
    public DbSet<AccessMenu> AccessMenus { get; set; }
    public DbSet<AccessMenuPermission> AccessMenuPermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table names to lowercase with underscores (PostgreSQL convention)
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<RefreshToken>().ToTable("refresh_tokens");
        modelBuilder.Entity<ApplicationCategory>().ToTable("application_categories");
        modelBuilder.Entity<ApplicationModule>().ToTable("application_modules");
        modelBuilder.Entity<ApplicationMenu>().ToTable("application_menus");
        modelBuilder.Entity<MasterCategory>().ToTable("master_categories");
        modelBuilder.Entity<MasterData>().ToTable("master_data");
        modelBuilder.Entity<MasterDataParameter>().ToTable("master_data_parameters");
        modelBuilder.Entity<Parameter>().ToTable("parameters");
        modelBuilder.Entity<PermissionType>().ToTable("permission_types");
        modelBuilder.Entity<AccessCategory>().ToTable("access_categories");
        modelBuilder.Entity<AccessModule>().ToTable("access_modules");
        modelBuilder.Entity<AccessMenu>().ToTable("access_menus");
        modelBuilder.Entity<AccessMenuPermission>().ToTable("access_menu_permissions");

        // Configure column names to lowercase with underscores
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }

        // Configure unique indexes
        modelBuilder.Entity<Role>()
            .HasIndex(r => r.Code)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<RefreshToken>()
            .HasIndex(rt => rt.Token)
            .IsUnique();

        modelBuilder.Entity<ApplicationCategory>()
            .HasIndex(ac => ac.Code)
            .IsUnique();

        modelBuilder.Entity<ApplicationModule>()
            .HasIndex(am => am.Code)
            .IsUnique();

        modelBuilder.Entity<ApplicationMenu>()
            .HasIndex(am => am.Code)
            .IsUnique();

        modelBuilder.Entity<MasterCategory>()
            .HasIndex(mc => mc.Code)
            .IsUnique();

        modelBuilder.Entity<MasterData>()
            .HasIndex(md => new { md.CategoryId, md.Code })
            .IsUnique();

        modelBuilder.Entity<MasterDataParameter>()
            .HasIndex(mdp => new { mdp.MasterDataId, mdp.Key })
            .IsUnique();

        modelBuilder.Entity<Parameter>()
            .HasIndex(p => p.Code)
            .IsUnique();

        modelBuilder.Entity<PermissionType>()
            .HasIndex(pt => pt.Code)
            .IsUnique();

        modelBuilder.Entity<AccessCategory>()
            .HasIndex(ac => new { ac.UserId, ac.CategoryId })
            .IsUnique();

        modelBuilder.Entity<AccessModule>()
            .HasIndex(am => new { am.UserId, am.ModuleId })
            .IsUnique();

        modelBuilder.Entity<AccessMenu>()
            .HasIndex(am => new { am.UserId, am.MenuId })
            .IsUnique();

        modelBuilder.Entity<AccessMenuPermission>()
            .HasIndex(amp => new { amp.AccessMenuId, amp.PermissionTypeId })
            .IsUnique();

        // Configure relationships
        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ApplicationModule>()
            .HasOne(am => am.Category)
            .WithMany(ac => ac.ApplicationModules)
            .HasForeignKey(am => am.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ApplicationMenu>()
            .HasOne(am => am.Category)
            .WithMany(ac => ac.ApplicationMenus)
            .HasForeignKey(am => am.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApplicationMenu>()
            .HasOne(am => am.Module)
            .WithMany(m => m.ApplicationMenus)
            .HasForeignKey(am => am.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApplicationMenu>()
            .HasOne(am => am.Parent)
            .WithMany(am => am.Submenus)
            .HasForeignKey(am => am.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MasterData>()
            .HasOne(md => md.Category)
            .WithMany(mc => mc.MasterData)
            .HasForeignKey(md => md.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MasterDataParameter>()
            .HasOne(mdp => mdp.MasterData)
            .WithMany(md => md.Parameters)
            .HasForeignKey(mdp => mdp.MasterDataId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessCategory>()
            .HasOne(ac => ac.User)
            .WithMany(u => u.AccessCategories)
            .HasForeignKey(ac => ac.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessCategory>()
            .HasOne(ac => ac.Category)
            .WithMany(c => c.AccessCategories)
            .HasForeignKey(ac => ac.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessModule>()
            .HasOne(am => am.User)
            .WithMany(u => u.AccessModules)
            .HasForeignKey(am => am.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessModule>()
            .HasOne(am => am.Module)
            .WithMany(m => m.AccessModules)
            .HasForeignKey(am => am.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessMenu>()
            .HasOne(am => am.User)
            .WithMany(u => u.AccessMenus)
            .HasForeignKey(am => am.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessMenu>()
            .HasOne(am => am.Menu)
            .WithMany(m => m.AccessMenus)
            .HasForeignKey(am => am.MenuId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessMenuPermission>()
            .HasOne(amp => amp.AccessMenu)
            .WithMany(am => am.Permissions)
            .HasForeignKey(amp => amp.AccessMenuId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AccessMenuPermission>()
            .HasOne(amp => amp.PermissionType)
            .WithMany(pt => pt.AccessMenuPermissions)
            .HasForeignKey(amp => amp.PermissionTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Global Query Filters for Soft Delete
        // Parent Entities
        modelBuilder.Entity<Role>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<User>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<ApplicationCategory>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<ApplicationModule>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<ApplicationMenu>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<MasterCategory>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<MasterData>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<Parameter>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<PermissionType>().HasQueryFilter(e => e.Status);

        // Child Entities (to match parent filters and eliminate warnings)
        modelBuilder.Entity<RefreshToken>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<AccessCategory>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<AccessModule>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<AccessMenu>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<AccessMenuPermission>().HasQueryFilter(e => e.Status);
        modelBuilder.Entity<MasterDataParameter>().HasQueryFilter(e => e.Status);

        // Configure Performance Indexes
        // Status indexes for filtered queries
        modelBuilder.Entity<Role>().HasIndex(e => e.Status);
        modelBuilder.Entity<User>().HasIndex(e => e.Status);
        modelBuilder.Entity<ApplicationCategory>().HasIndex(e => e.Status);
        modelBuilder.Entity<ApplicationModule>().HasIndex(e => e.Status);
        modelBuilder.Entity<ApplicationMenu>().HasIndex(e => e.Status);
        modelBuilder.Entity<MasterCategory>().HasIndex(e => e.Status);
        modelBuilder.Entity<MasterData>().HasIndex(e => e.Status);
        modelBuilder.Entity<Parameter>().HasIndex(e => e.Status);

        // Foreign key indexes for JOIN performance
        modelBuilder.Entity<User>().HasIndex(e => e.RoleId);
        modelBuilder.Entity<ApplicationModule>().HasIndex(e => e.CategoryId);
        modelBuilder.Entity<ApplicationMenu>().HasIndex(e => e.CategoryId);
        modelBuilder.Entity<ApplicationMenu>().HasIndex(e => e.ModuleId);
        modelBuilder.Entity<ApplicationMenu>().HasIndex(e => e.ParentId);
        modelBuilder.Entity<MasterData>().HasIndex(e => e.CategoryId);
        modelBuilder.Entity<MasterDataParameter>().HasIndex(e => e.MasterDataId);

        // Composite indexes for common queries
        modelBuilder.Entity<ApplicationCategory>().HasIndex(e => new { e.Status, e.OrderIndex });
        modelBuilder.Entity<ApplicationModule>().HasIndex(e => new { e.Status, e.CategoryId, e.OrderIndex });
        modelBuilder.Entity<ApplicationMenu>().HasIndex(e => new { e.Status, e.ModuleId, e.OrderIndex });
        modelBuilder.Entity<MasterData>().HasIndex(e => new { e.Status, e.CategoryId, e.OrderIndex });
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }

            entity.UpdatedAt = DateTime.UtcNow;
        }
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var result = new System.Text.StringBuilder();
        result.Append(char.ToLowerInvariant(input[0]));

        for (int i = 1; i < input.Length; i++)
        {
            if (char.IsUpper(input[i]))
            {
                result.Append('_');
                result.Append(char.ToLowerInvariant(input[i]));
            }
            else
            {
                result.Append(input[i]);
            }
        }

        return result.ToString();
    }
}
