using GreenDonut.Data;
using HotChocolate.Types.Pagination;
using Microsoft.EntityFrameworkCore;
using TestProject.Database;

namespace TestProject;

[QueryType]
public static partial class TestQuery
{
    public static async Task<PageConnection<TestEntity>> TestGlobalPagingOptions(
        QueryContext<TestEntity> query,
        PagingArguments paging,
        PostgresDbContext dbContext,
        CancellationToken ct)
    {
        var page = await dbContext.TestEntities
            .AsNoTracking()
            .With(query.Include(e => e.Id), definition => definition.IfEmpty(sortDefinition => sortDefinition.AddAscending(e => e.Id)))
            .ToPageAsync(paging, ct);
        
        return new PageConnection<TestEntity>(page, 3);
    }
    [UseConnection(MaxPageSize = 3)]
    public static async Task<PageConnection<TestEntity>> TestPerCasePagingOptions(
        QueryContext<TestEntity> query,
        PagingArguments paging,
        PostgresDbContext dbContext,
        CancellationToken ct)
    {
        var page = await dbContext.TestEntities
            .AsNoTracking()
            .With(query.Include(e => e.Id), definition => definition.IfEmpty(sortDefinition => sortDefinition.AddAscending(e => e.Id)))
            .ToPageAsync(paging, ct);
        
        return new PageConnection<TestEntity>(page, 3);
    }
}