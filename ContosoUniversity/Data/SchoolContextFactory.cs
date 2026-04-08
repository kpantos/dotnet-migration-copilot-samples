using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Data
{
    // Note: This factory is deprecated and no longer used.
    // SchoolContext is now injected via dependency injection in ASP.NET Core.
    // Keeping this file for reference only.
    public static class SchoolContextFactory
    {
        public static SchoolContext Create()
        {
            // This method is deprecated - use dependency injection instead
            throw new System.NotImplementedException("Use dependency injection to get SchoolContext");
        }
    }
}
