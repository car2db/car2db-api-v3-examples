using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Car2db;

/// <summary>
/// Exception raised when the API returns an error response
/// </summary>
public class Car2dbApiException : Exception
{
    public string Title { get; }
    public string Detail { get; }
    public int Status { get; }
    public string? Instance { get; }

    public Car2dbApiException(string title, string detail, int status, string? instance = null)
        : base($"[{status}] {title}: {detail}")
    {
        Title = title;
        Detail = detail;
        Status = status;
        Instance = instance;
    }
}

/// <summary>
/// Car2DB API v3 Client
/// 
/// Provides async methods to interact with all Car2DB API endpoints.
/// All methods return Task&lt;T&gt; and should be awaited.
/// 
/// Example:
/// <code>
/// var client = new Car2dbClient(
///     apiKey: "your-api-key-here",
///     referer: "https://yourwebsite.com"
/// );
/// 
/// var results = await client.SearchVehiclesAsync("BMW X5");
/// foreach (var vehicle in results.Member)
/// {
///     Console.WriteLine($"{vehicle["make"]} {vehicle["model"]} - {vehicle["trim"]}");
/// }
/// </code>
/// </summary>
public class Car2dbClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _referer;
    private readonly string? _language;

    /// <summary>
    /// Creates a new Car2DB API client instance
    /// </summary>
    /// <param name="apiKey">Your API authentication key (Bearer token)</param>
    /// <param name="referer">Your website domain (required header)</param>
    /// <param name="baseUrl">API base URL</param>
    /// <param name="language">Accept-Language header value (optional, e.g., 'en', 'de')</param>
    /// <param name="timeout">Request timeout in seconds</param>
    public Car2dbClient(
        string apiKey,
        string referer,
        string baseUrl = "https://v3.api.car2db.com",
        string? language = null,
        int timeout = 30)
    {
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _referer = referer ?? throw new ArgumentNullException(nameof(referer));
        _language = language;

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(timeout)
        };
    }

    /// <summary>
    /// Build request headers
    /// </summary>
    private void SetHeaders(HttpRequestMessage request)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.Add("Referer", _referer);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/ld+json"));

        if (_language != null)
        {
            request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue(_language));
        }
    }

    /// <summary>
    /// Make an HTTP request to the API
    /// </summary>
    private async Task<JsonDocument> RequestAsync(string method, string endpoint, Dictionary<string, string>? parameters = null)
    {
        var uriBuilder = new UriBuilder($"{_httpClient.BaseAddress}{endpoint}");

        if (parameters != null && parameters.Count > 0)
        {
            var query = string.Join("&", parameters.Select(kvp => 
                $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
            uriBuilder.Query = query;
        }

        var request = new HttpRequestMessage(new HttpMethod(method), uriBuilder.Uri);
        SetHeaders(request);

        try
        {
            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                JsonDocument? errorData = null;
                try
                {
                    errorData = JsonDocument.Parse(content);
                }
                catch { }

                if (errorData != null && errorData.RootElement.TryGetProperty("title", out var titleProp))
                {
                    var title = titleProp.GetString() ?? "Unknown Error";
                    var detail = errorData.RootElement.TryGetProperty("detail", out var detailProp) 
                        ? detailProp.GetString() ?? "No details available"
                        : "No details available";
                    var status = errorData.RootElement.TryGetProperty("status", out var statusProp)
                        ? statusProp.GetInt32()
                        : (int)response.StatusCode;
                    var instance = errorData.RootElement.TryGetProperty("instance", out var instanceProp)
                        ? instanceProp.GetString()
                        : null;

                    throw new Car2dbApiException(title, detail, status, instance);
                }

                throw new HttpRequestException($"HTTP {(int)response.StatusCode}: {content}");
            }

            return JsonDocument.Parse(content);
        }
        catch (Car2dbApiException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Network error: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Request error: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Fetch all pages of a collection endpoint
    /// </summary>
    public async Task<List<JsonElement>> GetAllPagesAsync(string endpoint, Dictionary<string, string>? parameters = null)
    {
        parameters ??= new Dictionary<string, string>();
        parameters["page"] = parameters.TryGetValue("page", out var page) ? page : "1";
        parameters["itemsPerPage"] = parameters.TryGetValue("itemsPerPage", out var itemsPerPage) ? itemsPerPage : "100";

        var allItems = new List<JsonElement>();
        var currentPage = int.Parse(parameters["page"]);

        while (true)
        {
            parameters["page"] = currentPage.ToString();
            using var response = await RequestAsync("GET", endpoint, parameters);

            if (response.RootElement.TryGetProperty("member", out var member) && member.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in member.EnumerateArray())
                {
                    allItems.Add(item.Clone());
                }
            }

            // Check if there's a next page
            if (!response.RootElement.TryGetProperty("view", out var view) ||
                !view.TryGetProperty("next", out var next) ||
                next.ValueKind == JsonValueKind.Null)
            {
                break;
            }

            currentPage++;
        }

        return allItems;
    }

    // ========== Types ==========

    /// <summary>
    /// Get paginated list of vehicle types
    /// </summary>
    public async Task<JsonDocument> GetTypesAsync(int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        return await RequestAsync("GET", "/types", parameters);
    }

    /// <summary>
    /// Get a single vehicle type by ID
    /// </summary>
    public async Task<JsonDocument> GetTypeAsync(int typeId)
    {
        return await RequestAsync("GET", $"/types/{typeId}");
    }

    // ========== Makes ==========

    /// <summary>
    /// Get paginated list of vehicle makes, optionally filtered by type
    /// </summary>
    public async Task<JsonDocument> GetMakesAsync(int? typeId = null, int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (typeId.HasValue)
        {
            parameters["typeId"] = typeId.Value.ToString();
        }
        return await RequestAsync("GET", "/makes", parameters);
    }

    /// <summary>
    /// Get a single make by ID
    /// </summary>
    public async Task<JsonDocument> GetMakeAsync(int makeId)
    {
        return await RequestAsync("GET", $"/makes/{makeId}");
    }

    // ========== Models ==========

    /// <summary>
    /// Get paginated list of vehicle models, optionally filtered by make or type
    /// </summary>
    public async Task<JsonDocument> GetModelsAsync(int? makeId = null, int? typeId = null, int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (makeId.HasValue)
        {
            parameters["makeId"] = makeId.Value.ToString();
        }
        if (typeId.HasValue)
        {
            parameters["typeId"] = typeId.Value.ToString();
        }
        return await RequestAsync("GET", "/models", parameters);
    }

    /// <summary>
    /// Get a single model by ID
    /// </summary>
    public async Task<JsonDocument> GetModelAsync(int modelId)
    {
        return await RequestAsync("GET", $"/models/{modelId}");
    }

    // ========== Generations ==========

    /// <summary>
    /// Get paginated list of vehicle generations, optionally filtered by model
    /// </summary>
    public async Task<JsonDocument> GetGenerationsAsync(int? modelId = null, int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (modelId.HasValue)
        {
            parameters["modelId"] = modelId.Value.ToString();
        }
        return await RequestAsync("GET", "/generations", parameters);
    }

    /// <summary>
    /// Get a single generation by ID
    /// </summary>
    public async Task<JsonDocument> GetGenerationAsync(int generationId)
    {
        return await RequestAsync("GET", $"/generations/{generationId}");
    }

    // ========== Series ==========

    /// <summary>
    /// Get paginated list of vehicle series, optionally filtered by model or generation
    /// </summary>
    public async Task<JsonDocument> GetSeriesAsync(int? modelId = null, int? generationId = null, int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (modelId.HasValue)
        {
            parameters["modelId"] = modelId.Value.ToString();
        }
        if (generationId.HasValue)
        {
            parameters["generationId"] = generationId.Value.ToString();
        }
        return await RequestAsync("GET", "/series", parameters);
    }

    /// <summary>
    /// Get a single series by ID
    /// </summary>
    public async Task<JsonDocument> GetSerieAsync(int seriesId)
    {
        return await RequestAsync("GET", $"/series/{seriesId}");
    }

    // ========== Trims ==========

    /// <summary>
    /// Get paginated list of vehicle trims, optionally filtered by series, model, or type
    /// </summary>
    public async Task<JsonDocument> GetTrimsAsync(int? seriesId = null, int? modelId = null, int? typeId = null, int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (seriesId.HasValue)
        {
            parameters["seriesId"] = seriesId.Value.ToString();
        }
        if (modelId.HasValue)
        {
            parameters["modelId"] = modelId.Value.ToString();
        }
        if (typeId.HasValue)
        {
            parameters["typeId"] = typeId.Value.ToString();
        }
        return await RequestAsync("GET", "/trims", parameters);
    }

    /// <summary>
    /// Get a single trim by ID
    /// </summary>
    public async Task<JsonDocument> GetTrimAsync(int trimId)
    {
        return await RequestAsync("GET", $"/trims/{trimId}");
    }

    /// <summary>
    /// Get complete trim information including specifications and equipments (KEY ENDPOINT)
    /// 
    /// This is the recommended way to get full vehicle details in a single call.
    /// </summary>
    public async Task<JsonDocument> GetTrimFullAsync(int trimId)
    {
        return await RequestAsync("GET", $"/trims/{trimId}/full");
    }

    // ========== Equipments ==========

    /// <summary>
    /// Get paginated list of equipment packages, optionally filtered by trim
    /// </summary>
    public async Task<JsonDocument> GetEquipmentsAsync(int? trimId = null, int page = 1, int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (trimId.HasValue)
        {
            parameters["trimId"] = trimId.Value.ToString();
        }
        return await RequestAsync("GET", "/equipments", parameters);
    }

    /// <summary>
    /// Get a single equipment by ID
    /// </summary>
    public async Task<JsonDocument> GetEquipmentAsync(int equipmentId)
    {
        return await RequestAsync("GET", $"/equipments/{equipmentId}");
    }

    /// <summary>
    /// Get complete equipment information with all options (KEY ENDPOINT)
    /// 
    /// This is the recommended way to get full equipment details in a single call.
    /// </summary>
    public async Task<JsonDocument> GetEquipmentFullAsync(int equipmentId)
    {
        return await RequestAsync("GET", $"/equipments/{equipmentId}/full");
    }

    // ========== Specifications ==========

    /// <summary>
    /// Get paginated list of specification types
    /// </summary>
    public async Task<JsonDocument> GetSpecificationsAsync(int page = 1, int itemsPerPage = 50)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        return await RequestAsync("GET", "/specifications", parameters);
    }

    /// <summary>
    /// Get a single specification type by ID
    /// </summary>
    public async Task<JsonDocument> GetSpecificationAsync(int specificationId)
    {
        return await RequestAsync("GET", $"/specifications/{specificationId}");
    }

    // ========== Specification Values ==========

    /// <summary>
    /// Get specification values, optionally filtered by trim or specification type
    /// </summary>
    public async Task<JsonDocument> GetSpecificationValuesAsync(int? trimId = null, int? specificationId = null, int page = 1, int itemsPerPage = 50)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (trimId.HasValue)
        {
            parameters["trimId"] = trimId.Value.ToString();
        }
        if (specificationId.HasValue)
        {
            parameters["specificationId"] = specificationId.Value.ToString();
        }
        return await RequestAsync("GET", "/specification_values", parameters);
    }

    /// <summary>
    /// Get a single specification value by ID
    /// </summary>
    public async Task<JsonDocument> GetSpecificationValueAsync(int specificationValueId)
    {
        return await RequestAsync("GET", $"/specification_values/{specificationValueId}");
    }

    // ========== Options ==========

    /// <summary>
    /// Get paginated list of option types
    /// </summary>
    public async Task<JsonDocument> GetOptionsAsync(int page = 1, int itemsPerPage = 50)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        return await RequestAsync("GET", "/options", parameters);
    }

    /// <summary>
    /// Get a single option type by ID
    /// </summary>
    public async Task<JsonDocument> GetOptionAsync(int optionId)
    {
        return await RequestAsync("GET", $"/options/{optionId}");
    }

    // ========== Option Values ==========

    /// <summary>
    /// Get option values, optionally filtered by equipment or option type
    /// </summary>
    public async Task<JsonDocument> GetOptionValuesAsync(int? equipmentId = null, int? optionId = null, int page = 1, int itemsPerPage = 50)
    {
        var parameters = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (equipmentId.HasValue)
        {
            parameters["equipmentId"] = equipmentId.Value.ToString();
        }
        if (optionId.HasValue)
        {
            parameters["optionId"] = optionId.Value.ToString();
        }
        return await RequestAsync("GET", "/option_values", parameters);
    }

    /// <summary>
    /// Get a single option value by ID
    /// </summary>
    public async Task<JsonDocument> GetOptionValueAsync(int optionValueId)
    {
        return await RequestAsync("GET", $"/option_values/{optionValueId}");
    }

    // ========== Search ==========

    /// <summary>
    /// Search for vehicles by query string (KEY ENDPOINT)
    /// </summary>
    /// <param name="query">Search query (e.g., "BMW X5", "Toyota Camry")</param>
    /// <param name="typeId">Filter by vehicle type ID (optional)</param>
    /// <param name="yearFrom">Filter by minimum production year (optional)</param>
    /// <param name="yearTo">Filter by maximum production year (optional)</param>
    /// <param name="page">Page number</param>
    /// <param name="itemsPerPage">Items per page</param>
    /// <returns>Collection of vehicle search results</returns>
    public async Task<JsonDocument> SearchVehiclesAsync(
        string query,
        int? typeId = null,
        int? yearFrom = null,
        int? yearTo = null,
        int page = 1,
        int itemsPerPage = 25)
    {
        var parameters = new Dictionary<string, string>
        {
            ["q"] = query,
            ["page"] = page.ToString(),
            ["itemsPerPage"] = itemsPerPage.ToString()
        };
        if (typeId.HasValue)
        {
            parameters["typeId"] = typeId.Value.ToString();
        }
        if (yearFrom.HasValue)
        {
            parameters["yearFrom"] = yearFrom.Value.ToString();
        }
        if (yearTo.HasValue)
        {
            parameters["yearTo"] = yearTo.Value.ToString();
        }
        return await RequestAsync("GET", "/search/vehicles", parameters);
    }

    // ========== Years ==========

    /// <summary>
    /// Get available data for a specific production year
    /// 
    /// Returns lists of make IDs, model IDs, and trim IDs available for the given year.
    /// </summary>
    public async Task<JsonDocument> GetYearAsync(int year)
    {
        return await RequestAsync("GET", $"/years/{year}");
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}
