using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace API.DTOs;

public class CardRelinkRequest
{

    public string jrn_no { get; set; } //guid
    public string inst_id { get; set; } //from config
    public string br_no { get; set; }
    public string apply_opr { get; set; }
    public string crd_no { get; set; }
    public string acc_data_list { get; set; }
    public string iss_cnl_cd { get; set; }
    // public string crd_bin { get; set; } //from client



}

public class CardLinkAccountData
{
    public string ac_typ { get; set; }
    public string ccy { get; set; }
    public string dft_flg { get; set; }
    public string ac_no { get; set; }  // Encrypted
}






public class CardRelinkRequestDto : IValidatableObject
{
    public string AccountNumber { get; set; } = string.Empty; // e.g 9710003789
    public string CardNumber { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(AccountNumber))
        {
            yield return new ValidationResult("AccountNumber is required.", new[] { nameof(AccountNumber) });
        }
        if (!Regex.IsMatch(AccountNumber, @"^\d{10,12}$"))
        {
            yield return new ValidationResult("AccountNumber must be between 10 and 12 digits.", new[] { nameof(AccountNumber) });
        }
        if (string.IsNullOrWhiteSpace(CardNumber))
        {
            yield return new ValidationResult("CardNumber is required.", new[] { nameof(CardNumber) });
        }

    }
}

public class AdminCardRelinkRequestDto : CardRelinkRequestDto, IValidatableObject
{
    public Guid OrganizationId { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (OrganizationId == Guid.Empty)
        {
            yield return new ValidationResult("OrganizationId is required.", new[] { nameof(OrganizationId) });
        }

        foreach (var result in base.Validate(validationContext))
        {
            yield return result;
        }
    }

}

public class CardRelinkPayload
{
    public CardRelinkRequest body { get; set; }
    public string sign { get; set; }
}
