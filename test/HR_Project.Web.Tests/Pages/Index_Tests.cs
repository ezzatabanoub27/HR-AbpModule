using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace HR_Project.Pages;

[Collection(HR_ProjectTestConsts.CollectionDefinitionName)]
public class Index_Tests : HR_ProjectWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
