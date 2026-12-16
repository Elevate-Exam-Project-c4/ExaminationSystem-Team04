using System.Text.Json.Serialization;
using exam_system.Features.Attempts.NavigateQuizQuestions.Enums;

namespace exam_system.Features.Attempts.NavigateQuizQuestions.DTOs;


public class NavigateQuizQuestionsRequestDto
{
    public Guid CurrentQuestionId { get; set; }

    public int NavigationRevision { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public NavigationDirection Direction { get; set; }

    public int? TargetQuestionNumber { get; set; }
}
