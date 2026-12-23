using System.Linq.Expressions;
using GymSystem.Data;
using GymSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly GymDbContext _context;

    public GenericRepository(GymDbContext context) => _context = context;

    public async Task<IReadOnlyList<T>> GetAllAsync() =>
        await _context.Set<T>().AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id) => await _context.Set<T>().FindAsync(id);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) =>
        _context.Set<T>().AnyAsync(predicate);

    public void Add(T entity) => _context.Set<T>().Add(entity);

    public void Update(T entity) => _context.Set<T>().Update(entity);

    public void Delete(T entity) => _context.Set<T>().Remove(entity);

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
