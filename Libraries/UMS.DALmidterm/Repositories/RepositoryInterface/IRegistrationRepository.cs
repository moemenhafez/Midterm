using System.Linq.Expressions;
using UMS.DALmidterm.Models;

namespace UMS.DALmidterm.Repositories.RepositoryInterface;

public interface IRegistrationRepository
{
    Task<List<Registration>> GetAllRegistrations();
    Task<Registration?> GetRegistrationById(int id);
    Task<Registration> AddRegistration(Registration registration);
    Task<Registration> UpdateRegistration(Registration registration);
    Task DeleteRegistration(Registration registration);

    Task<List<Registration>> Search(
        Expression<Func<Registration, bool>>? filter = null,
        bool descending = false,
        int skip = 0,
        int? take = null);

    Task<int> Count(Expression<Func<Registration, bool>>? filter = null);
    Task<bool> Exists(Expression<Func<Registration, bool>> filter);
    Task<bool> ValidReferences(int studentId, int courseId, int semesterId);
}
