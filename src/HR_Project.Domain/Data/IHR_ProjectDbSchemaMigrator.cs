using System.Threading.Tasks;

namespace HR_Project.Data;

public interface IHR_ProjectDbSchemaMigrator
{
    Task MigrateAsync();
}
