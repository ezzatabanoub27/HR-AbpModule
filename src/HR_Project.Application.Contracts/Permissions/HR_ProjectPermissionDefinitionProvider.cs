using HR_Project.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace HR_Project.Permissions;

public class HR_ProjectPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(HR_ProjectPermissions.GroupName);

       



        var vacationPermission = myGroup.AddPermission(HR_ProjectPermissions.Vacation.Default,L( "Permission:Vacation"));
        vacationPermission.AddChild(HR_ProjectPermissions.Vacation.ViewMenu, L("Permission:Vacation.ViewMenu"));



        var employeePermission = myGroup.AddPermission(HR_ProjectPermissions.Employees.Default, L("Permission:Employees"));
        employeePermission.AddChild(HR_ProjectPermissions.Employees.Delete, L("Permission:Employees.Delete"));
        employeePermission.AddChild(HR_ProjectPermissions.Employees.Update, L("Permission:Employees.Update"));
        employeePermission.AddChild(HR_ProjectPermissions.Employees.Create, L("Permission:Employees.Create"));







        //Define your own permissions here. Example:
        //myGroup.AddPermission(HR_ProjectPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<HR_ProjectResource>(name);
    }
}
