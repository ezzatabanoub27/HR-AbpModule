using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using HR_Project.Data;
using Volo.Abp.DependencyInjection;

namespace HR_Project.EntityFrameworkCore;

public class EntityFrameworkCoreHR_ProjectDbSchemaMigrator
    : IHR_ProjectDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreHR_ProjectDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the HR_ProjectDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<HR_ProjectDbContext>()
            .Database
            .MigrateAsync();
    }
}
