using UMS.DALmidterm.Models;
namespace UMS.BLLMidterm.DTOs;

public class RegistrationResponseDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string StudentName { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public string SemesterName { get; set; } = null!;
}
