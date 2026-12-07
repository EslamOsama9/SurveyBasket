namespace SurveyBasket.Api.Entities;

public class AuditableEntity
{
    // عباره عن FK رابطني مع ال table الخاص بال user 
    public string CreatedById { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public string? UpdatedById { get; set; }
    public DateTime? UpdatedOn { get; set; }

    // Navigated property 
    public ApplicationUser CreatedBy { get; set; } = default!; // هو هيفهم ان ده تبع ال created by id
    public ApplicationUser? UpdatedBy { get; set; }
}
