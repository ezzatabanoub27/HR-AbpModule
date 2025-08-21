namespace HR_Project.Permissions;

public static class HR_ProjectPermissions
{
    public const string GroupName = "HR_Project";



   
       

    public static class Employees
    {

        public const string Default = GroupName + ".Employees";
        public const string Delete = Default + ".Delete";
        public const string Update = Default + ".Update";
        public const string Create = Default + ".Create";

    }

    public static class Vacation
    {
        public const string Default = GroupName + ".Vacation";
        public const string ViewMenu = Default + ".ViewMenu";

    }




    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
