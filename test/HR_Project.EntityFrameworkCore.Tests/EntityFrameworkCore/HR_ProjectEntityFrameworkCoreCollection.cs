using Xunit;

namespace HR_Project.EntityFrameworkCore;

[CollectionDefinition(HR_ProjectTestConsts.CollectionDefinitionName)]
public class HR_ProjectEntityFrameworkCoreCollection : ICollectionFixture<HR_ProjectEntityFrameworkCoreFixture>
{

}
