using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StayConnect.Client.Services;
using StayConnect.Client.ViewModels;

namespace StayConnect.Client.Controllers;

public class ResourcesController : Controller
{
    private readonly StayConnectApiClient _api;
    private readonly StayConnectApiOptions _options;

    public ResourcesController(
        StayConnectApiClient api,
        IOptions<StayConnectApiOptions> options)
    {
        _api = api;
        _options = options.Value;
    }

    [HttpGet]
    public IActionResult Index(string resource = "hotels")
    {
        return View(BuildModel(resource));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Execute(
        string resource,
        string operation,
        int? id,
        string? requestBody,
        CancellationToken cancellationToken)
    {
        var model = BuildModel(resource);

        model.Operation = (operation ?? "GETALL")
            .ToUpperInvariant();

        model.Id = id;
        model.RequestBody = requestBody ?? "";

        if (!IsValidResource(model.Resource))
        {
            model.ErrorMessage =
                "Choose Hotels, Rooms or Reservations.";

            return View("Index", model);
        }

        var method = model.Operation switch
        {
            "GETALL" => HttpMethod.Get,
            "GETBYID" => HttpMethod.Get,
            "POST" => HttpMethod.Post,
            "PUT" => HttpMethod.Put,
            "PATCH" => HttpMethod.Patch,
            "DELETE" => HttpMethod.Delete,
            _ => null
        };

        if (method is null)
        {
            model.ErrorMessage = "Unsupported operation.";
            return View("Index", model);
        }

        bool needsId = model.Operation is
            "GETBYID" or "PUT" or "PATCH" or "DELETE";

        bool needsBody = model.Operation is
            "POST" or "PUT" or "PATCH";

        if (needsId && (!id.HasValue || id.Value <= 0))
        {
            model.ErrorMessage =
                "Enter a positive record ID.";

            return View("Index", model);
        }

        if (needsBody)
        {
            if (string.IsNullOrWhiteSpace(model.RequestBody))
            {
                model.ErrorMessage =
                    "Enter a JSON request body.";

                return View("Index", model);
            }

            try
            {
                using var json =
                    JsonDocument.Parse(model.RequestBody);

                if (json.RootElement.ValueKind !=
                    JsonValueKind.Object)
                {
                    throw new JsonException(
                        "The request body must be a JSON object.");
                }
            }
            catch (JsonException ex)
            {
                model.ErrorMessage =
                    "Invalid JSON: " + ex.Message;

                return View("Index", model);
            }
        }

        var path = model.Endpoint;

        if (needsId)
        {
            path += "/" + id!.Value;
        }

        try
        {
            var result = await _api.SendAsync(
                method,
                path,
                needsBody ? model.RequestBody : null,
                cancellationToken);

            model.ResponseStatus = result.StatusCode;
            model.ResponseReason = result.ReasonPhrase;
            model.ResponseContentType = result.ContentType;
            model.ResponseBody = FormatJson(result.Body);
            model.RequestSucceeded = result.IsSuccess;
        }
        catch (TaskCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            model.ErrorMessage =
                "The API request timed out. Check that the API " +
                "is running and the configured URL is reachable.";
        }
        catch (HttpRequestException ex)
        {
            model.ErrorMessage =
                "Could not reach the API: " + ex.Message;
        }

        return View("Index", model);
    }

    private ResourcePageViewModel BuildModel(string resource)
    {
        var normalized = (resource ?? "hotels")
            .Trim()
            .ToLowerInvariant();

        var (title, endpoint) = normalized switch
        {
            "rooms" => ("Rooms", "api/v1/rooms"),

            "reservations" =>
                ("Reservations", "api/v1/reservations"),

            _ => ("Hotels", "api/v1/hotels")
        };

        return new ResourcePageViewModel
        {
            Resource = normalized is
                "rooms" or "reservations"
                    ? normalized
                    : "hotels",

            ResourceTitle = title,
            Endpoint = endpoint,
            ApiBaseUrl = _options.BaseUrl,

            ApiKeyConfigured =
                !string.IsNullOrWhiteSpace(_options.ApiKey)
        };
    }

    private static bool IsValidResource(string resource)
    {
        return resource is
            "hotels" or "rooms" or "reservations";
    }

    private static string FormatJson(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return "(empty response body)";
        }

        try
        {
            using var json = JsonDocument.Parse(body);

            return JsonSerializer.Serialize(
                json,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });
        }
        catch (JsonException)
        {
            return body;
        }
    }
}