namespace Self.Api.Middleware.Db;
/// <summary>
/// 
/// </summary>
internal static class DbAccessConfiguration
{
    public static void ConfigureDbAccessOptions<TBuilder>(
        this IServiceCollection services, 
        Action<DbAccessOptions> setup)
        where TBuilder : DbBuilder, new()
    {
        DbAccessOptions settings = new();
        setup.Invoke(settings);

        TBuilder builder = new();

        services.AddDbContext<DbContextPrimary>(options => 
        {
            builder.Primary(options, settings.PrimaryDbConnection);
        }); 

        services.AddDbContext<DbContextReplica>(options => 
        {
            builder.Replica(options, settings.ReplicaDbConnection);
        }); 
    }
}