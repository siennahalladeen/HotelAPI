namespace StayConnect.Client.ViewModels;

public sealed class ResourcePageViewModel
{
    public string Resource { get; set; } = "hotels";

    public string ResourceTitle { get; set; } = "Hotels";

    public string Endpoint { get; set; } =
        "api/v1/hotels";

    public string Operation { get; set; } = "GETALL";

    public int? Id { get; set; }

    public string RequestBody { get; set; } = "";

    public string ApiBaseUrl { get; set; } = "";

    public bool ApiKeyConfigured { get; set; }

    public int? ResponseStatus { get; set; }

    public string ResponseReason { get; set; } = "";

    public string ResponseBody { get; set; } = "";

    public string ResponseContentType { get; set; } = "";

    public bool? RequestSucceeded { get; set; }

    public string? ErrorMessage { get; set; }
}