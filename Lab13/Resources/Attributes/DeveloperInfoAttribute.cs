namespace Tumakov
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string? DevelopmentTime { get; set; }

        public DeveloperInfoAttribute(string developerName)
        {
            DeveloperName = developerName;
        }
    }
}
