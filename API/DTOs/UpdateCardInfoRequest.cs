using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace API.DTOs;



public class UpdateCardInfoRequestDto : IValidatableObject
{
    [Required]
    public string AccountNumber { get; set; }
    public string CardNumber { get; set; }         // PAN
    public string OldMobile { get; set; }          // Mobile on record (AES)
    public string NewMobile { get; set; }          // Optional (AES)
    public string Email { get; set; }              // Optional (AES)
    public string Address { get; set; }            // Optional (AES)

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(CardNumber))
        {
            yield return new ValidationResult("Card number is required.", new[] { nameof(CardNumber) });
        }

        if (string.IsNullOrWhiteSpace(OldMobile))
        {
            yield return new ValidationResult("Old mobile number is required.", new[] { nameof(OldMobile) });
        }

        if (string.IsNullOrWhiteSpace(NewMobile) && string.IsNullOrWhiteSpace(Email) && string.IsNullOrWhiteSpace(Address))
        {
            yield return new ValidationResult("At least one of newMobile, email, or address must be provided.");
        }

        if (!string.IsNullOrWhiteSpace(NewMobile) && !Regex.IsMatch(NewMobile, @"^234\d{8,11}$"))
        {
            yield return new ValidationResult("New mobile must start with 234 and contain 11–14 digits.", new[] { nameof(NewMobile) });
        }

        if (!string.IsNullOrWhiteSpace(Email) && (Email.Length > 64 || !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$")))
        {
            yield return new ValidationResult("Invalid email format or length.", new[] { nameof(Email) });
        }

        if (!string.IsNullOrWhiteSpace(Address) && Address.Length > 128)
        {
            yield return new ValidationResult("Address cannot exceed 128 characters.", new[] { nameof(Address) });
        }
    }
}

public class AdminUpdateCardInfoRequestDto : UpdateCardInfoRequestDto, IValidatableObject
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




public class UpdateCardInfoResponse
{
    public AfrigoGda gda { get; set; }

}