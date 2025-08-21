using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace HR_Project.Data;

/* This is used if database provider does't define
 * IHR_ProjectDbSchemaMigrator implementation.
 */
public class NullHR_ProjectDbSchemaMigrator : IHR_ProjectDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
