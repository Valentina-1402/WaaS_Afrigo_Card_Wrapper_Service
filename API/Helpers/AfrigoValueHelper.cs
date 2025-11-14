namespace API.Helpers;

public static class AfrigoValueHelper
{
    public static readonly Dictionary<string, string> IdType = new()
    {
        { "00", "Passport" },
        { "01", "National ID card" },
        { "02", "Foreign ID card" },
        { "03", "Diplomatic ID card" },
        { "04", "Military ID card" },
        { "05", "Driver’s license" }
    };

    public static readonly Dictionary<string, string> AccountType = new()
    {
        { "10", "Savings" },
        { "60", "Checking" }
    };

    public static readonly Dictionary<string, string> CardLevel = new()
    {
        { "01", "Normal card" },
        { "03", "Golden card" },
        { "04", "Platinum card" },
        { "05", "Diamond card" }
    };

    public static readonly Dictionary<string, string> CardType = new()
    {
        { "00", "Debit card" },
        { "02", "Prepaid card" },
        { "03", "Virtual card" }
    };

    public static readonly Dictionary<string, string> ProductType = new()
    {
        { "00", "Other card" },
        { "01", "Official card" },
        { "02", "Centralized payment account" },
        { "03", "Airline Co-branded card" },
        { "04", "Education card" },
        { "05", "Social security card" },
        { "06", "Health card" },
        { "07", "Benefit farmers card" },
        { "08", "Military social security card" },
        { "09", "Family card" },
        { "10", "Unit debit card" },
        { "40", "Tourist card" },
        { "80", "Company card" },
        { "81", "Business travel account" },
        { "82", "Purchasing card" }
    };

    public static readonly Dictionary<string, string> ResponseCode = new()
    {
        { "BFT00000", "Transaction successful" },
        { "BFT20016", "System is busy, please try again later" },
        { "BFT20019", "{} verification fail, please check again." },
        { "BFT20020", "PIN decryption failure" },
        { "BFT20022", "System is busy, please try again later" },
        { "BFT20024", "Card number not exist" },
        { "BFT20025", "Email should be different from original email" },
        { "BFT20026", "Phone number should be different from original phone number" },
        { "BFT20027", "Address should be different from original address" },
        { "BFT20028", "The card has been activated" },
        { "BFT20030", "The original card has been closed" },
        { "BFT20031", "During card renew, current card operation not allowed." },
        { "BFT20032", "Cooperative institution is disabled" },
        { "BFT20033", "Card brand is disabled" },
        { "BFT20034", "Card application is disabled" },
        { "BFT20035", "Application parameter not configured" },
        { "BFT20036", "BIN is locked" },
        { "BFT20037", "The selected BIN is out of stock, please select the other BINs" },
        { "BFT20038", "Card issuance quantity exceeds the limit" },
        { "BFT20039", "Card BIN not configured" },
        { "BFT20040", "Duplicate Journal no." },
        { "BFT20041", "Signature verification failed!" },
        { "BFT20042", "Card info. not change, please confirm again!" },
        { "BFT20043", "Key not exchanged" },
        { "BFT20044", "Institution invalid, please contact system administrator." },
        { "BFT20045", "Bank CMS service subscription status is terminated" },
        { "BFT20046", "Bank status is invalid" }
    };

    public static bool IsSuccessCode(string responseCode)
    {
        return responseCode == "BFT00000";
    }
}