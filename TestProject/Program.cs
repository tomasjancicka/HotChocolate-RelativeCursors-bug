using Microsoft.EntityFrameworkCore;
using TestProject.Database;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContextFactory<PostgresDbContext>(options =>
{
    var isDevelopment = builder.Environment.IsDevelopment();
    options.EnableSensitiveDataLogging(isDevelopment);
    options.EnableDetailedErrors(isDevelopment);
    options.UseNpgsql(builder.Configuration.GetConnectionString("postgres"), npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(3), null);
    });
});

builder.AddGraphQL()
    .AddTestProjectTypes()
    .AddQueryContext()
    .AddPagingArguments()
    .AddFiltering()
    .AddSorting()
    .ModifyPagingOptions(options =>
    {
        options.RequirePagingBoundaries = true;
        options.DefaultPageSize = 5;
        options.MaxPageSize = 5;
        options.IncludeTotalCount = true;
        options.AllowBackwardPagination = true;
        options.EnableRelativeCursors = true;
    })
    .AddQueryConventions()
    .AddMutationConventions(applyToAllMutations: true)
    .AddMaxAllowedFieldCycleDepthRule(2)
    .RegisterDbContextFactory<PostgresDbContext>()
    .InitializeOnStartup();



var app = builder.Build();

app.MapGraphQL();

app.Run();