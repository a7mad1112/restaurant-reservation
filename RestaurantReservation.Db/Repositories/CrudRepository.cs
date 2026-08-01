using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Data;

namespace RestaurantReservation.Db.Repositories;

public abstract class CrudRepository<TEntity>
    where TEntity : class
{
    private readonly RestaurantReservationDbContext _context;
    private readonly DbSet<TEntity> _entities;

    protected CrudRepository(
        RestaurantReservationDbContext context)
    {
        _context = context;
        _entities = context.Set<TEntity>();
    }

    protected abstract int GetPrimaryKey(TEntity entity);

    public async Task<TEntity> CreateAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await _entities.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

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

        _context.Entry(existingEntity)
            .CurrentValues
            .SetValues(entity);

        await _context.SaveChangesAsync(cancellationToken);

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

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}