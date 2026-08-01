using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Data;

namespace RestaurantReservation.Db.Repositories;

public abstract class CrudRepository<TEntity>
    where TEntity : class
{
    private readonly DbSet<TEntity> _entities;

    protected CrudRepository(
        RestaurantReservationDbContext context)
    {
        Context = context ??
                  throw new ArgumentNullException(nameof(context));

        _entities = context.Set<TEntity>();
    }

    protected RestaurantReservationDbContext Context { get; }

    protected abstract int GetPrimaryKey(TEntity entity);

    public async Task<TEntity> CreateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await _entities.AddAsync(entity, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<bool> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        int id = GetPrimaryKey(entity);

        TEntity? existingEntity = await _entities.FindAsync(
            new object?[] { id },
            cancellationToken);

        if (existingEntity is null)
        {
            return false;
        }

        Context.Entry(existingEntity)
            .CurrentValues
            .SetValues(entity);

        await Context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        TEntity? existingEntity = await _entities.FindAsync(
            new object?[] { id },
            cancellationToken);

        if (existingEntity is null)
        {
            return false;
        }

        _entities.Remove(existingEntity);

        await Context.SaveChangesAsync(cancellationToken);

        return true;
    }
}