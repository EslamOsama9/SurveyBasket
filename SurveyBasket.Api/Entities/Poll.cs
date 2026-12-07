using System.ComponentModel.DataAnnotations;

namespace SurveyBasket.Api.Entities; 

public sealed class Poll : AuditableEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateOnly StartAt { get; set; }
    public DateOnly EndsAt { get; set; }
}
