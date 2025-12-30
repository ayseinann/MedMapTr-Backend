using MedMapTr.Entities.Models;
using MedMapTr.Repositories.Data;
using Microsoft.EntityFrameworkCore;

namespace MedMapTr.Repositories;

public abstract class BaseRepository<TEntity> where TEntity : BaseEntity
{
    protected MedMapDbContext Db { get; }
    protected DbSet<TEntity> Entities { get; }

    protected BaseRepository(MedMapDbContext db)
    {
        Db = db;
        Entities = db.Set<TEntity>();
    }

    protected int SaveChanges() => Db.SaveChanges();

    public virtual IReadOnlyList<TEntity> GetAll() =>
        Entities.AsNoTracking().OrderBy(e => e.Id).ToList();

    public virtual TEntity? GetById(int id) =>
        Entities.AsNoTracking().FirstOrDefault(e => e.Id == id);

    public virtual TEntity Add(TEntity entity)
    {
        Entities.Add(entity);
        SaveChanges();
        return entity;
    }

    public virtual bool Delete(int id)
    {
        var entity = Entities.FirstOrDefault(e => e.Id == id);
        if (entity == null) return false;

        Entities.Remove(entity);
        SaveChanges();
        return true;
    }
}
