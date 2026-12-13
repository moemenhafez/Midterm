using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UMS.DALmidterm.Data;
using UMS.DALmidterm.Models;
using UMS.DALmidterm.Repositories.RepositoryInterface;

namespace UMS.DALmidterm.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly AppDbContext _context;

    public RegistrationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Registration>> GetAllRegistrations()
    {
        return WithDetails().AsNoTracking().ToListAsync();
    }

    public Task<Registration?> GetRegistrationById(int id)
    {
        return WithDetails().SingleOrDefaultAsync(registration => registration.Id == id);
    }

    public async Task<Registration> AddRegistration(Registration registration)
    {
        _context.Registrations.Add(registration);
        await _context.SaveChangesAsync();

        return await WithDetails().AsNoTracking().SingleAsync(item => item.Id == registration.Id);
    }

    public async Task<Registration> UpdateRegistration(Registration registration)
    {
        _context.Registrations.Update(registration);
        await _context.SaveChangesAsync();

        return await WithDetails().AsNoTracking().SingleAsync(item => item.Id == registration.Id);
    }

    public async Task DeleteRegistration(Registration registration)
    {
        _context.Registrations.Remove(registration);
        await _context.SaveChangesAsync();
    }

    public Task<List<Registration>> Search(
        Expression<Func<Registration, bool>>? filter = null,
        bool descending = false,
        int skip = 0,
        int? take = null)
    {
        IQueryable<Registration> query = WithDetails().AsNoTracking();
        if (filter is not null)
        {
            query = query.Where(filter);
        }

        query = descending
            ? query.OrderByDescending(item => item.RegistrationDate).ThenByDescending(item => item.Id)
            : query.OrderBy(item => item.RegistrationDate).ThenBy(item => item.Id);

        query = query.Skip(skip);
        if (take.HasValue)
        {
            query = query.Take(take.Value);
        }

        return query.ToListAsync();
    }

    public Task<int> Count(Expression<Func<Registration, bool>>? filter = null)
    {
        return filter is null
            ? _context.Registrations.CountAsync()
            : _context.Registrations.CountAsync(filter);
    }

    public Task<bool> Exists(Expression<Func<Registration, bool>> filter)
    {
        return _context.Registrations.AnyAsync(filter);
    }

    public async Task<bool> ValidReferences(int studentId, int courseId, int semesterId)
    {
        return await _context.Students.AnyAsync(item => item.Id == studentId)
            && await _context.Courses.AnyAsync(item => item.Id == courseId)
            && await _context.Semesters.AnyAsync(item => item.Id == semesterId);
    }

    private IQueryable<Registration> WithDetails()
    {
        return _context.Registrations
            .Include(item => item.Student)
            .Include(item => item.Course)
            .Include(item => item.Semester);
    }
}
