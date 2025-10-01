using beveikE_backend.Models;

namespace beveikE_backend.DTO;

public class SurveyAnswerDTO
{
    public int UserId { get; set; }
    public List<AnswerItem> Answers { get; set; } = new();
}