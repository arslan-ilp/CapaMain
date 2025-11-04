using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CapaMain.Data;
using Volo.Abp.DependencyInjection;

namespace CapaMain.EntityFrameworkCore;

public class EntityFrameworkCoreCapaMainDbSchemaMigrator
    : ICapaMainDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreCapaMainDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    public async Task MigrateAsync()
    {
        /* We intentionally resolving the CapaMainDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<CapaMainDbContext>()
            .Database
            .MigrateAsync();
    }
}
