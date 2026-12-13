using UMS.BLL.ApiResults;
using UMS.BLLMidterm.DTOs;

namespace UMS.BLLMidterm.Services
{
    public interface IRegistrationService
    {
        Task<ApiResponse> GetAllRegistrations();
        Task<ApiResponse> GetRegistrationById(int id);
        Task<ApiResponse> AddRegistration(RegistrationRequestDto request);
        Task<ApiResponse> UpdateRegistration(int id, RegistrationRequestDto request);
        Task<ApiResponse> DeleteRegistration(int id);

        Task<ApiResponse> GetRegistrationsByStudent(int studentId);
        Task<ApiResponse> GetRegistrationsByCourse(int courseId);
        Task<ApiResponse> GetRegistrationsBySemester(int semesterId);
        Task<ApiResponse> GetRegistrationsByStudentAndCourse(int studentId, int courseId);
        Task<ApiResponse> GetRegistrationsByStudentAndSemester(int studentId, int semesterId);
        Task<ApiResponse> GetRegistrationsByCourseAndSemester(int courseId, int semesterId);
        Task<ApiResponse> CountRegistrations();
        Task<ApiResponse> CountRegistrationsByStudent(int studentId);
        Task<ApiResponse> CountRegistrationsByCourse(int courseId);
        Task<ApiResponse> CountRegistrationsBySemester(int semesterId);
        Task<ApiResponse> RegistrationExists(int studentId, int courseId, int semesterId);
        Task<ApiResponse> GetLatestRegistration();
        Task<ApiResponse> GetOldestRegistration();
        Task<ApiResponse> GetRegistrationsByDateRange(DateTime from, DateTime to);
        Task<ApiResponse> GetPaginatedRegistrations(int page, int pageSize);
    }
}
