using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class MerchantBulkCardReqDto : IValidatableObject
{

    public int CardCount { get; set; }
    public string NameOnCard { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CardCount <= 0)
        {
            yield return new ValidationResult("Card count must be greater than zero.", new[] { nameof(CardCount) });
        }

        if (string.IsNullOrWhiteSpace(NameOnCard))
        {
            yield return new ValidationResult("Name on card is required.", new[] { nameof(NameOnCard) });
        }
        else if (NameOnCard.Length > 30)
        {
            yield return new ValidationResult("Name on card must not exceed 30 characters.", new[] { nameof(NameOnCard) });
        }
    }
}

public class AdminBulkCardReqDto : IValidatableObject
{


    public Guid OrganizationId { get; set; }
    public int CardCount { get; set; }
    public string NameOnCard { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CardCount <= 0)
        {
            yield return new ValidationResult("Card count must be greater than zero.", new[] { nameof(CardCount) });
        }

        if (string.IsNullOrWhiteSpace(NameOnCard))
        {
            yield return new ValidationResult("Name on card is required.", new[] { nameof(NameOnCard) });
        }
        else if (NameOnCard.Length > 30)
        {
            yield return new ValidationResult("Name on card must not exceed 30 characters.", new[] { nameof(NameOnCard) });
        }

        if (OrganizationId == Guid.Empty)
        {
            yield return new ValidationResult("OrganizationId is required.", new[] { nameof(OrganizationId) });
        }
    }
}

public class MerchantBulkCardRespDto
{
    public string Status { get; set; }
    public string Message { get; set; }
}

public class MerchantBulkCardResponse
{
    public int Status { get; set; }
    public string Message { get; set; }
    public MerchantBulkCardRespData Data { get; set; }
}
public class MerchantBulkCardRespData
{
    public string Status { get; set; }
    public string Message { get; set; }
}