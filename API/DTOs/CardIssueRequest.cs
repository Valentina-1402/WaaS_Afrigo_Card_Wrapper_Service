using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using API.Helpers;

namespace API.DTOs;




public class AfrigoCardIssueResponse
{
    public AfrigoCardIssueData data { get; set; }
    public int status { get; set; }
    public string message { get; set; }
}


public class AfrigoCardIssueData
{
    public AfrigoGda gda { get; set; }  // Message code, e.g. "BFT00000"
    public string crd_no_mask { get; set; }
    public string crd_no_cipher { get; set; }
}

public class AfrigoGda
{
    public string msg_cd { get; set; }  // Message code, e.g. "BFT00000"
    public string msg_inf { get; set; } // Message info, e.g. "Transaction successful"
}


public class CardIssueRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "Account Number is required.")]
    public string AccountNumber { get; set; }
    public string PickupMethod { get; set; } // C or M ie pick up method couter or mail
    public string CardType { get; set; }
    public string IdNo { get; set; }
    public string IdType { get; set; }
    public string Email { get; set; }
    public string Address { get; set; } //delivery address (28 chars max) allowed special characters  are : “@”, ”,”, ”-“ and space

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {


        if (string.IsNullOrWhiteSpace(PickupMethod))
        {
            yield return new ValidationResult("PickupMethod is required.", new[] { nameof(PickupMethod) });
        }
        else if (PickupMethod != "C" && PickupMethod != "M")
        {
            yield return new ValidationResult("PickupMethod (Card pickup method) should be 'C'or 'M' for 'Counter' and 'Mail' respectively.", new[] { nameof(PickupMethod) });
        }

        if (!string.IsNullOrWhiteSpace(CardType) && !AfrigoValueHelper.CardType.ContainsKey(CardType))
        {
            yield return new ValidationResult($"Invalid CardType: '{CardType}'. Must be one of: " + string.Join(", ", AfrigoValueHelper.CardType.Select(kv => $"{kv.Key} ({kv.Value})")), new[] { nameof(CardType) });
        }
        if (string.IsNullOrWhiteSpace(IdNo))
        {
            yield return new ValidationResult("IdNo is required.", new[] { nameof(IdNo) });
        }
        if (!string.IsNullOrWhiteSpace(IdType) && !AfrigoValueHelper.IdType.ContainsKey(IdType))
        {
            yield return new ValidationResult($"Invalid IdTyp: '{IdType}'. Must be one of: " + string.Join(", ", AfrigoValueHelper.IdType.Select(kv => $"{kv.Key} ({kv.Value})")), new[] { nameof(IdType) });
        }

        if (!string.IsNullOrWhiteSpace(Address))
        {
            if (Address.Length > 128)
            {
                yield return new ValidationResult("Address must not exceed 128 characters.", new[] { nameof(Address) });
            }
            else if (!Regex.IsMatch(Address, @"^[a-zA-Z0-9@,\- ]+$"))
            {
                yield return new ValidationResult("Address contains invalid characters. Only letters, digits, '@', ',', '-', and space are allowed.", new[] { nameof(Address) });
            }
        }
        else
        {
            yield return new ValidationResult("Address is required.", new[] { nameof(Address) });
        }



        if (!string.IsNullOrWhiteSpace(Email))
        {
            if (Email.Length > 64)
            {
                yield return new ValidationResult("Email must not exceed 64 characters.", new[] { nameof(Email) });
            }
            else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$"))
            {
                yield return new ValidationResult("Email is not in a valid format.", new[] { nameof(Email) });
            }
        }

    }
}

public class AdminCardIssueRequestDto : CardIssueRequestDto, IValidatableObject
{
    public Guid OrganizationId { get; set; }//delivery address (28 chars max) allowed special characters  are : “@”, ”,”, ”-“ and space

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in base.Validate(validationContext))
        {
            yield return result;
        }

        if (OrganizationId == Guid.Empty)
        {
            yield return new ValidationResult("OrganizationId is required.", new[] { nameof(OrganizationId) });
        }
    }
}

public class AccountDataDto
{
    public string AcNo { get; set; }
    public string AcTyp { get; set; }
    public string Ccy { get; set; }
    public string DftFlg { get; set; }
}



