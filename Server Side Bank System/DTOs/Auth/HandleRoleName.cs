public static class HandleRoleName
{
    public static bool IsRoleNotAllowed(string roleName)
    {
        string[] allowedRoles = { "Admin", "Customer", "Employee", "Supporter", "Auditor" };
        return !allowedRoles.Contains(roleName, StringComparer.OrdinalIgnoreCase);
    }

    public static string GetRoleIdAsString(string roleName)
    {
        return roleName.ToLower() switch
        {
            "admin" => "1",
            "customer" => "3",
            "employee" => "2",
            "supporter" => "5",
            "auditor" => "4",
            _ => null
        };
    }
}
