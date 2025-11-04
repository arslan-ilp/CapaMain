using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CapaMain.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class CapaMainDbContextFactory : IDesignTimeDbContextFactory<CapaMainDbContext>
{
    public CapaMainDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        CapaMainEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<CapaMainDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new CapaMainDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../CapaMain.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
