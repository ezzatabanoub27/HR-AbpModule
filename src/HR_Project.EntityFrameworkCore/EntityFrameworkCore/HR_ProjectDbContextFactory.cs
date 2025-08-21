using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HR_Project.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class HR_ProjectDbContextFactory : IDesignTimeDbContextFactory<HR_ProjectDbContext>
{
    public HR_ProjectDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        HR_ProjectEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<HR_ProjectDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new HR_ProjectDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../HR_Project.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
