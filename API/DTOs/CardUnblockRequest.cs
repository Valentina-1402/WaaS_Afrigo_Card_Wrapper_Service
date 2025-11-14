using System.ComponentModel.DataAnnotations;

namespace API.DTOs;


public class CardUnblockRequestDto : IValidatableObject
{
    public string AccountNumber { get; set; }

    public string CardNumber { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(CardNumber))
        {
            yield return new ValidationResult("Card number is required.", new[] { nameof(CardNumber) });
        }
    }
}

public class AdminCardUnblockRequestDto : CardUnblockRequestDto, IValidatableObject
{

    public Guid OrganizationId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in base.Validate(validationContext))
        {
            yield return result;
        }
        if (OrganizationId == Guid.Empty)
        {
            yield return new ValidationResult("Organization ID is required.", new[] { nameof(OrganizationId) });
        }
    }
}




public class CardUnblockResponse
{
    public AfrigoGda gda { get; set; }

}