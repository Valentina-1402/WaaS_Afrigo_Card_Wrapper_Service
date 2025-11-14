namespace API.Settings;

public class AfrigoSettings
{
    public string ClientName { get; set; }
    public string BaseUrl { get; set; }
    public string ApiVersion { get; set; }
    public int Timeout { get; set; }
    public string IssueCardEndpoint { get; set; }
    public string ActivateCardEndpoint { get; set; }
    public string ChangePinEndpoint { get; set; }
    public string ResetPinEndpoint { get; set; }
    public string CheckPinEndpoint { get; set; }
    public string BlockCardEndpoint { get; set; }
    public string UnblockCardEndpoint { get; set; }
    public string UpdateCardEndpoint { get; set; }
    public string CardRelinkEndpoint { get; set; }


    // Admin
    public string AdminIssueCardEndpoint { get; set; }
    public string AdminActivateCardEndpoint { get; set; }
    public string AdminChangePinEndpoint { get; set; }
    public string AdminResetPinEndpoint { get; set; }
    public string AdminCheckPinEndpoint { get; set; }
    public string AdminBlockCardEndpoint { get; set; }
    public string AdminUnblockCardEndpoint { get; set; }
    public string AdminUpdateCardEndpoint { get; set; }
    public string AdminDeleteBulkCardDummyDataEndpoint { get; set; }
    public string AdminUpdateAfrigoCustomerNumberDataEndpoint { get; set; }


    //Operations
    public string OperationIssueCardEndpoint { get; set; }
    public string OperationActivateCardEndpoint { get; set; }
    public string OperationChangePinEndpoint { get; set; }
    public string OperationResetPinEndpoint { get; set; }
    public string OperationCheckPinEndpoint { get; set; }
    public string OperationBlockCardEndpoint { get; set; }
    public string OperationUnblockCardEndpoint { get; set; }
    public string OperationUpdateCardEndpoint { get; set; }
    public string OperationCardRelinkEndpoint { get; set; }

    public string OperationRequestBulkCardDummyEndpoint { get; set; }
    public string OperationRequestBulkCardRealDataEndpoint { get; set; }

    public string RequestBulkCardDummyEndpoint { get; set; }
    public string RequestBulkCardRealDataEndpoint { get; set; }
    public string AdminRequestBulkCardDummyEndpoint { get; set; }
    public string AdminRequestBulkCardRealDataEndpoint { get; set; }


    //Generic
    public string GenericActivateCardEndpoint { get; set; }
    public string GenericChangePinEndpoint { get; set; }
    public string GenericBlockCardEndpoint { get; set; }
}


// "GenericActivateCardEndpoint": "WaasCore/api/v1/generic-card/cards/afrigo/activate-card",
// "GenericChangePinEndpoint": "WaasCore/api/v1/generic-card/cards/afrigo/change-card-pin",
// "GenericBlockCardEndpoint": "WaasCore/api/v1/generic-card/cards/afrigo/block-card",


