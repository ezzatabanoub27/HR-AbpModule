using HR_Project.Samples;
using Xunit;

namespace HR_Project.EntityFrameworkCore.Applications;

[Collection(HR_ProjectTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<HR_ProjectEntityFrameworkCoreTestModule>
{

}
