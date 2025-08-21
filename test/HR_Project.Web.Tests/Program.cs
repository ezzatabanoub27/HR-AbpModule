using Microsoft.AspNetCore.Builder;
using HR_Project;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("HR_Project.Web.csproj"); 
await builder.RunAbpModuleAsync<HR_ProjectWebTestModule>(applicationName: "HR_Project.Web");

public partial class Program
{
}
