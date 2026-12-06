using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CrazyZoo.Core.Storage;
public class EfWorldStorage : IWorldStorage
{
    private readonly IDbContextFactory<ZooDbContext> _factory;

    public EfWorldStorage(IDbContextFactory<ZooDbContext> factory)
    {
        _factory = factory;
    }

    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        await using var db =
            await _factory.CreateDbContextAsync(token);

        await using var transaction =
            await db.Database.BeginTransactionAsync(token);

        await db.Animals.ExecuteDeleteAsync(token);

        foreach (var animal in world.Animals)
        {
            db.Animals.Add(AnimalMapper.ToEntity(animal));
        }

        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
    }

    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        await using var db =
            await _factory.CreateDbContextAsync(token);

        var animals = await db.Animals
            .AsNoTracking()
            .ToListAsync(token);

        return new WorldDto
        {
            Animals = animals
                .Select(AnimalMapper.ToDto)
                .ToList()
        };
    }
}