using HR_Project.Samples;
using Xunit;

namespace HR_Project.EntityFrameworkCore.Domains;

[Collection(HR_ProjectTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<HR_ProjectEntityFrameworkCoreTestModule>
{

}
