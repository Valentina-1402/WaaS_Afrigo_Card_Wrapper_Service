using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace API.DTOs;



public class CardUpdatePinRequestDto : IValidatableObject
{
    [Required]
    public string AccountNumber { get; set; }

    public string CardNumber { get; set; }
    public string OldPin { get; set; }
    public string NewPin { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(CardNumber))
        {
            yield return new ValidationResult("Card Number is required.", new[] { nameof(CardNumber) });
        }
        // else
        // {
        //     if (!Regex.IsMatch(CardNumber, @"^[a-zA-Z0-9*]{1,20}$"))
        //     {
        //         yield return new ValidationResult("Card number can only contain alphanumeric characters and '*'. Max length is 20!", new[] { nameof(CardNumber) });
        //     }
        // }


        if (string.IsNullOrWhiteSpace(OldPin))
        {
            yield return new ValidationResult("Old PIN is required and must be 4 digits.", new[] { nameof(OldPin) });
        }

        if (string.IsNullOrWhiteSpace(NewPin))
        {
            yield return new ValidationResult("New PIN is required and must be 4 digits.", new[] { nameof(NewPin) });
        }
    }
}

public class AdminCardUpdatePinRequestDto : CardUpdatePinRequestDto, IValidatableObject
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



public class CardUpdatePwdResponse
{
    public AfrigoGda gda { get; set; }

}
