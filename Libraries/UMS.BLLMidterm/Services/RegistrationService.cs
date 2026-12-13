using AutoMapper;
using System.Linq.Expressions;
using UMS.BLL.ApiResults;
using UMS.BLLMidterm.DTOs;
using UMS.DALmidterm.Models;
using UMS.DALmidterm.Repositories.RepositoryInterface;

namespace UMS.BLLMidterm.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _repository;
        private readonly IMapper _mapper;

        public RegistrationService(IRegistrationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ApiResponse> GetAllRegistrations()
        {
            var registrations = await _repository.GetAllRegistrations();
            return new ApiResponse(_mapper.Map<List<RegistrationResponseDto>>(registrations));
        }

        public async Task<ApiResponse> GetRegistrationById(int id)
        {
            var registration = await _repository.GetRegistrationById(id);
            if (registration == null)
                return new ApiResponse(null, "Registration not found.", ApiResponseCode.NotFound);

            return new ApiResponse(_mapper.Map<RegistrationResponseDto>(registration));
        }

        public async Task<ApiResponse> AddRegistration(RegistrationRequestDto request)
        {
            if (!await HasValidReferences(request))
                return new ApiResponse(null, "Enter an existing student, course and semester.", ApiResponseCode.BadRequest);

            var registration = _mapper.Map<Registration>(request);
            var now = DateTime.UtcNow;
            registration.RegistrationDate = now;
            registration.CreationDate = now;
            registration.ModificationDate = now;

            var added = await _repository.AddRegistration(registration);
            return new ApiResponse(_mapper.Map<RegistrationResponseDto>(added), null, ApiResponseCode.Created);
        }

        public async Task<ApiResponse> UpdateRegistration(int id, RegistrationRequestDto request)
        {
            if (id <= 0)
                return new ApiResponse(null, "Enter a positive registration ID.", ApiResponseCode.BadRequest);

            var registration = await _repository.GetRegistrationById(id);
            if (registration == null)
                return new ApiResponse(null, "Registration not found.", ApiResponseCode.NotFound);

            if (!await HasValidReferences(request))
                return new ApiResponse(null, "Enter an existing student, course and semester.", ApiResponseCode.BadRequest);

            _mapper.Map(request, registration);
            registration.ModificationDate = DateTime.UtcNow;

            var updated = await _repository.UpdateRegistration(registration);
            return new ApiResponse(_mapper.Map<RegistrationResponseDto>(updated));
        }

        public async Task<ApiResponse> DeleteRegistration(int id)
        {
            var registration = await _repository.GetRegistrationById(id);
            if (registration == null)
                return new ApiResponse(null, "Registration not found.", ApiResponseCode.NotFound);

            await _repository.DeleteRegistration(registration);
            return new ApiResponse(null, null, ApiResponseCode.NoContent);
        }

        public Task<ApiResponse> GetRegistrationsByStudent(int studentId)
        {
            return SearchRegistrations(studentId: studentId);
        }

        public Task<ApiResponse> GetRegistrationsByCourse(int courseId)
        {
            return SearchRegistrations(courseId: courseId);
        }

        public Task<ApiResponse> GetRegistrationsBySemester(int semesterId)
        {
            return SearchRegistrations(semesterId: semesterId);
        }

        public Task<ApiResponse> GetRegistrationsByStudentAndCourse(int studentId, int courseId)
        {
            return SearchRegistrations(studentId: studentId, courseId: courseId);
        }

        public Task<ApiResponse> GetRegistrationsByStudentAndSemester(int studentId, int semesterId)
        {
            return SearchRegistrations(studentId: studentId, semesterId: semesterId);
        }

        public Task<ApiResponse> GetRegistrationsByCourseAndSemester(int courseId, int semesterId)
        {
            return SearchRegistrations(courseId: courseId, semesterId: semesterId);
        }

        public async Task<ApiResponse> CountRegistrations()
        {
            return new ApiResponse(await _repository.Count());
        }

        public Task<ApiResponse> CountRegistrationsByStudent(int studentId)
        {
            return CountRegistrationsByReference(studentId: studentId);
        }

        public Task<ApiResponse> CountRegistrationsByCourse(int courseId)
        {
            return CountRegistrationsByReference(courseId: courseId);
        }

        public Task<ApiResponse> CountRegistrationsBySemester(int semesterId)
        {
            return CountRegistrationsByReference(semesterId: semesterId);
        }

        public async Task<ApiResponse> RegistrationExists(int studentId, int courseId, int semesterId)
        {
            if (!AreValidIds(studentId, courseId, semesterId))
                return new ApiResponse(null, "Registration filter IDs must be positive.", ApiResponseCode.BadRequest);

            var exists = await _repository.Exists(FilterByReferences(studentId, courseId, semesterId));
            return new ApiResponse(exists);
        }

        public Task<ApiResponse> GetLatestRegistration()
        {
            return GetRegistrationByOrder(descending: true);
        }

        public Task<ApiResponse> GetOldestRegistration()
        {
            return GetRegistrationByOrder(descending: false);
        }

        public async Task<ApiResponse> GetRegistrationsByDateRange(DateTime from, DateTime to)
        {
            from = AsUtc(from);
            to = AsUtc(to);
            if (from > to)
                return new ApiResponse(null, "The start date must be on or before the end date.", ApiResponseCode.BadRequest);

            var registrations = await _repository.Search(x => x.RegistrationDate >= from && x.RegistrationDate <= to);
            return new ApiResponse(_mapper.Map<List<RegistrationResponseDto>>(registrations));
        }

        public async Task<ApiResponse> GetPaginatedRegistrations(int page, int pageSize)
        {
            if (page <= 0 || pageSize is < 1 or > 100)
                return new ApiResponse(null, "Page must be positive and page size must be between 1 and 100.", ApiResponseCode.BadRequest);

            var skip = (long)(page - 1) * pageSize;
            if (skip > int.MaxValue)
                return new ApiResponse(null, "The page offset is too large.", ApiResponseCode.BadRequest);

            var registrations = await _repository.Search(skip: (int)skip, take: pageSize);
            var totalCount = await _repository.Count();
            return new ApiResponse(new
            {
                Items = _mapper.Map<List<RegistrationResponseDto>>(registrations),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        private async Task<bool> HasValidReferences(RegistrationRequestDto request)
        {
            return AreValidIds(request.studentId, request.courseId, request.semesterId)
                && await _repository.ValidReferences(request.studentId, request.courseId, request.semesterId);
        }

        private async Task<ApiResponse> SearchRegistrations(
            int? studentId = null, int? courseId = null, int? semesterId = null)
        {
            if (!AreValidIds(studentId, courseId, semesterId))
                return new ApiResponse(null, "Registration filter IDs must be positive.", ApiResponseCode.BadRequest);

            var registrations = await _repository.Search(FilterByReferences(studentId, courseId, semesterId));
            return new ApiResponse(_mapper.Map<List<RegistrationResponseDto>>(registrations));
        }

        private async Task<ApiResponse> CountRegistrationsByReference(
            int? studentId = null, int? courseId = null, int? semesterId = null)
        {
            if (!AreValidIds(studentId, courseId, semesterId))
                return new ApiResponse(null, "Registration filter IDs must be positive.", ApiResponseCode.BadRequest);

            var total = await _repository.Count(FilterByReferences(studentId, courseId, semesterId));
            return new ApiResponse(total);
        }

        private async Task<ApiResponse> GetRegistrationByOrder(bool descending)
        {
            var registrations = await _repository.Search(descending: descending, take: 1);
            var registration = registrations.FirstOrDefault();
            if (registration == null)
                return new ApiResponse(null, "Registration not found.", ApiResponseCode.NotFound);

            return new ApiResponse(_mapper.Map<RegistrationResponseDto>(registration));
        }

        private static bool AreValidIds(int? studentId, int? courseId, int? semesterId)
        {
            return studentId is not <= 0 && courseId is not <= 0 && semesterId is not <= 0;
        }

        private static Expression<Func<Registration, bool>> FilterByReferences(
            int? studentId, int? courseId, int? semesterId)
        {
            return registration =>
                (!studentId.HasValue || registration.StudentId == studentId)
                && (!courseId.HasValue || registration.CourseId == courseId)
                && (!semesterId.HasValue || registration.semesterId == semesterId);
        }

        private static DateTime AsUtc(DateTime date)
        {
            return date.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(date, DateTimeKind.Utc)
                : date.ToUniversalTime();
        }
    }
}
