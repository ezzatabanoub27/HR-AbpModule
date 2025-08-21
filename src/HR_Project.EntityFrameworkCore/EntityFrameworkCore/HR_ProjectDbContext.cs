using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using HR_Project.Employees;
using HR_Project.Vacations;
using HR_Project.EmployeeVacation;
using HR_Project.Balances;
using HR_Project.EmployeeBalances;

namespace HR_Project.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class HR_ProjectDbContext :
    AbpDbContext<HR_ProjectDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Vacation> Vacations { get; set; }

    public DbSet<VacationTypes> EmployeeVacations { get; set; }
    public DbSet<Balance> Balances { get; set; }
    public DbSet<EmployeeBalance> EmployeeBalances { get; set; }


    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public HR_ProjectDbContext(DbContextOptions<HR_ProjectDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(HR_ProjectConsts.DbTablePrefix + "YourEntities", HR_ProjectConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        builder.Entity<Employee>(a =>
        {
            a.ToTable(HR_ProjectConsts.DbTablePrefix + "Employees",
                HR_ProjectConsts.DbSchema);
            a.ConfigureByConvention();
            a.Property(x => x.firstName).HasMaxLength(EmployeeConsts.MaxFistNameLength).IsRequired();
            a.Property(x => x.secondName).HasMaxLength(EmployeeConsts.MaxSecondNameLength).IsRequired();
        });

        builder.Entity<Vacation>(b =>
        {
            b.ToTable(HR_ProjectConsts.DbTablePrefix + "Vacations",
                HR_ProjectConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Status)
         .HasDefaultValue(VacationStatus.Pending)
         .HasConversion<string>()
         .HasMaxLength(20);
        });

        builder.Entity<VacationTypes>(b =>
        {
            b.ToTable(HR_ProjectConsts.DbTablePrefix + "EmployeeVacations",
                HR_ProjectConsts.DbSchema);
            b.HasKey(x => new { x.EmployeeId, x.VacationId });
            b.ConfigureByConvention();
         
            

        });
        builder.Entity<EmployeeBalance>(b =>
        {
            b.ToTable(HR_ProjectConsts.DbTablePrefix + "EmployeeBalances",
                HR_ProjectConsts.DbSchema);
            b.HasKey(x => new { x.EmployeeId, x.BalanceId });
            b.ConfigureByConvention();



        });
        builder.Entity<Balance>(b =>
        {
            b.ToTable(HR_ProjectConsts.DbTablePrefix + "Balances",
                HR_ProjectConsts.DbSchema);
            b.ConfigureByConvention();



        });
    }
}
