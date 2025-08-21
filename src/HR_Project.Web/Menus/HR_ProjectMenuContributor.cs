using System.Threading.Tasks;
using HR_Project.Localization;
using HR_Project.Permissions;
using HR_Project.MultiTenancy;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;

namespace HR_Project.Web.Menus;

public class HR_ProjectMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<HR_ProjectResource>();

        //Home
        context.Menu.AddItem(
            new ApplicationMenuItem(
                HR_ProjectMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );

        context.Menu.AddItem(
    new ApplicationMenuItem(
        "HR_Project",
        l["HR"],
        icon: "fa fa-Employee"
    ).AddItem(
        new ApplicationMenuItem(
            "HR_Project.Employee",
            l["Employees"],
            url: "/Employees"
        )
     )
    );
       context.Menu.AddItem(
    new ApplicationMenuItem(
        "HR_Project",
        l["Vacations"],
        icon: "fa fa-Vacations"
    ).AddItem(
        new ApplicationMenuItem(
            "HR_Project.Vacations",
            l["Vacations"],
            url: "/Vacations"
        ).RequirePermissions(HR_ProjectPermissions.Vacation.ViewMenu)
    )
);
        context.Menu.AddItem(
    new ApplicationMenuItem(
        "employeeBalances",
        l["employeeBalances"],
        icon: "fa fa-calendar-check",
        url: "/employeeBalances"
    )
);

        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 6;

        //Administration->Identity
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 1);
    
        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }
        
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 3);

        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 7);
        
        return Task.CompletedTask;
    }
}
