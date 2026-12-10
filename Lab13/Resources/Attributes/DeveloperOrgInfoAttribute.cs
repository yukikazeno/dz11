namespace Tumakov
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class DeveloperOrgInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string OrganizationName { get; }

        public DeveloperOrgInfoAttribute(string developerName, string organizationName)
        {
            DeveloperName = developerName;
            OrganizationName = organizationName;
        }
    }
}
