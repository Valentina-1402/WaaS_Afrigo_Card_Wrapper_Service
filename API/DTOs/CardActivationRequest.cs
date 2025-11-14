using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace API.DTOs;


public class CardActivationRequestDto : IValidatableObject
{

    [Required(ErrorMessage = "Account Number is required.")]
    public string AccountNumber { get; set; }

    public string CardNumber { get; set; }
    public string Pin { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {

        if (string.IsNullOrWhiteSpace(CardNumber))
        {
            yield return new ValidationResult("Card Number is required.", new[] { nameof(CardNumber) });
        }
        else
        {
            if (!Regex.IsMatch(CardNumber, @"^[a-zA-Z0-9*]{1,20}$"))
            {
                yield return new ValidationResult("Card number can only contain alphanumeric characters and '*'. Max length is 20!", new[] { nameof(CardNumber) });
            }
        }
        if (string.IsNullOrWhiteSpace(Pin))
        {
            yield return new ValidationResult("Pin is required.", new[] { nameof(Pin) });
        }

    }
}

public class AdminCardActivationRequestDto : CardActivationRequestDto, IValidatableObject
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



public class CardActivationResponse
{
    public CardActivationData data { get; set; }
    public int status { get; set; }
    public string message { get; set; }

}

public class CardActivationData
{
    public string activation_time { get; set; }
    public AfrigoGda gda { get; set; }

}
