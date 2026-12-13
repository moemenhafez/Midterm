using UMS.DALmidterm.Models;
namespace UMS.BLLMidterm.DTOs;

public class RegistrationRequestDto
{
    public int studentId { get; set; }
    public int courseId { get; set; }
    public int semesterId { get; set; }
}
