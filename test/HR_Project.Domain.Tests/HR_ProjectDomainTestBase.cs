using Volo.Abp.Modularity;

namespace HR_Project;

/* Inherit from this class for your domain layer tests. */
public abstract class HR_ProjectDomainTestBase<TStartupModule> : HR_ProjectTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
