using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace API.DTOs;





public class PasswordCheckResponse
{
    public AfrigoGda gda { get; set; }

}

public class PasswordCheckRequestDto : IValidatableObject
{
    [Required]
    public string AccountNumber { get; set; }

    public string CardNumber { get; set; }
    public string Pin { get; set; }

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

        if (string.IsNullOrWhiteSpace(Pin))
        {
            yield return new ValidationResult("PIN is required and must be 4 digits.", new[] { nameof(Pin) });
        }
    }
}

