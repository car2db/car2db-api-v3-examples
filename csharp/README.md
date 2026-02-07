# Car2DB API v3 - C# Client

.NET client library for the Car2DB API v3, providing comprehensive access to automotive data.

## Features

- ✅ Full .NET 8.0+ support
- ✅ All 26 API endpoints implemented
- ✅ Async/await pattern (all methods return `Task<T>`)
- ✅ Built-in `HttpClient` usage
- ✅ Custom exception handling
- ✅ Pagination helper methods
- ✅ Nullable reference types enabled
- ✅ XML documentation comments

## Requirements

- .NET 8.0 SDK or higher

## Installation

Add the project to your solution or copy the files to your project.

## Configuration

Set environment variables for API authentication:

```bash
export CAR2DB_API_KEY='your-api-key-here'
export CAR2DB_REFERER='https://yourwebsite.com'
```

## CLI Tool

Interactive command-line interface for searching and exploring vehicle data.

### Usage

```bash
# Navigate to CliSearch directory
cd csharp/CliSearch

# Search with command-line argument
dotnet run "BMW X5"

# Interactive mode (prompts for query)
dotnet run
```

### Features

- 🔍 Full-text vehicle search
- 📊 Formatted results table
- 🚗 Detailed vehicle specifications
- 🔧 Equipment and options explorer
- 💡 Interactive navigation

### Example Session

```
$ dotnet run "BMW X5"

Searching for "BMW X5"...

Found 12 results:

───────────────────────────────────────────────────────────────────────────
 #  | Model              | Trim                              | Years
───────────────────────────────────────────────────────────────────────────
  1 | BMW X5 (G05)       | xDrive40i 3.0 AT (340 hp)        | 2018-2023
  2 | BMW X5 (G05)       | xDrive30d 3.0 AT (265 hp)        | 2018-2023
  ...

Select # for details (or 'q' to quit): 1

════════════════════════════════════════════════════════════════
  BMW > X5 > G05 > xDrive40i 3.0 AT
  Years: 2018 — 2023
════════════════════════════════════════════════════════════════

  KEY SPECS
  ─────────
  Engine:        Petrol, 2,998 cm³, 340 hp
  Transmission:  8-speed AT, AWD
  0-100 km/h:    5.6 sec
  ...
```

## API Client Library - Quick Start

```csharp
using Car2db;
using System.Text.Json;

// Initialize the client
var client = new Car2dbClient(
    apiKey: "your-api-key-here",
    referer: "https://yourwebsite.com"
);

try
{
    // Search for vehicles
    using var results = await client.SearchVehiclesAsync("BMW X5");
    var member = results.RootElement.GetProperty("member");
    
    foreach (var vehicle in member.EnumerateArray())
    {
        var make = vehicle.GetProperty("make").GetString();
        var model = vehicle.GetProperty("model").GetString();
        var trim = vehicle.GetProperty("trim").GetString();
        var yearFrom = vehicle.GetProperty("yearFrom").GetInt32();
        var yearTo = vehicle.GetProperty("yearTo").GetInt32();
        var trimId = vehicle.GetProperty("trimId").GetInt32();
        
        Console.WriteLine($"{make} {model} - {trim}");
        Console.WriteLine($"Year: {yearFrom} - {yearTo}");
        Console.WriteLine($"Trim ID: {trimId}\n");
    }
}
catch (Car2dbApiException ex)
{
    Console.WriteLine($"API Error [{ex.Status}]: {ex.Title}");
    Console.WriteLine($"Detail: {ex.Detail}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    client.Dispose();
}
```

## Configuration

```csharp
var client = new Car2dbClient(
    apiKey: "your-api-key-here",          // Required: Your API key
    referer: "https://yourwebsite.com",    // Required: Your website URL
    baseUrl: "https://v3.api.car2db.com",  // Optional: API base URL
    language: "en",                        // Optional: Accept-Language header
    timeout: 30                            // Optional: Request timeout in seconds
);
```

## Usage Examples

### 1. Search for Vehicles (Full-Text Search)

```csharp
// Basic search
using var results = await client.SearchVehiclesAsync("BMW X5");

// Search with filters
using var filteredResults = await client.SearchVehiclesAsync(
    query: "Mercedes",
    typeId: 1,
    yearFrom: 2020,
    yearTo: 2024,
    page: 1,
    itemsPerPage: 25
);

var member = filteredResults.RootElement.GetProperty("member");
foreach (var vehicle in member.EnumerateArray())
{
    var make = vehicle.GetProperty("make").GetString();
    var model = vehicle.GetProperty("model").GetString();
    var trim = vehicle.GetProperty("trim").GetString();
    Console.WriteLine($"{make} {model} {trim}");
}
```

### 2. Get Complete Vehicle Information (⭐ Recommended)

The `/trims/{id}/full` endpoint is the most efficient way to get all vehicle data in one request:

```csharp
// Get complete trim data (specifications, equipments, etc.)
int trimId = 12345;
using var trimFull = await client.GetTrimFullAsync(trimId);
var root = trimFull.RootElement;

var make = root.GetProperty("make").GetString();
var model = root.GetProperty("model").GetString();
var trim = root.GetProperty("trim").GetString();
var yearFrom = root.GetProperty("yearFrom").GetInt32();
var yearTo = root.GetProperty("yearTo").GetInt32();

Console.WriteLine($"Vehicle: {make} {model}");
Console.WriteLine($"Trim: {trim}");
Console.WriteLine($"Years: {yearFrom} - {yearTo}\n");

// Specifications (engine, dimensions, performance, etc.)
Console.WriteLine("Specifications:");
var specifications = root.GetProperty("specifications");
foreach (var spec in specifications.EnumerateArray())
{
    var specification = spec.GetProperty("specification").GetString();
    var value = spec.GetProperty("value").GetString();
    var unit = spec.GetProperty("unit").GetString();
    Console.WriteLine($"  {specification}: {value} {unit}");
}

// Available equipment packages
Console.WriteLine("\nEquipment Packages:");
var equipments = root.GetProperty("equipments");
foreach (var equipment in equipments.EnumerateArray())
{
    var name = equipment.GetProperty("name").GetString();
    Console.WriteLine($"  - {name}");
}
```

### 3. Navigation: From Make to Trim

```csharp
// 1. Get all makes
using var makes = await client.GetMakesAsync();
var makesMember = makes.RootElement.GetProperty("member");

JsonElement? bmwMake = null;
foreach (var make in makesMember.EnumerateArray())
{
    if (make.GetProperty("name").GetString() == "BMW")
    {
        bmwMake = make;
        break;
    }
}

if (bmwMake.HasValue)
{
    var makeId = bmwMake.Value.GetProperty("id").GetInt32();
    
    // 2. Get models for this make
    using var models = await client.GetModelsAsync(makeId: makeId);
    var modelsMember = models.RootElement.GetProperty("member");
    
    JsonElement? x5Model = null;
    foreach (var model in modelsMember.EnumerateArray())
    {
        if (model.GetProperty("name").GetString() == "X5")
        {
            x5Model = model;
            break;
        }
    }
    
    if (x5Model.HasValue)
    {
        var modelId = x5Model.Value.GetProperty("id").GetInt32();
        
        // 3. Get trims for this model
        using var trims = await client.GetTrimsAsync(modelId: modelId);
        var trimsMember = trims.RootElement.GetProperty("member");
        
        foreach (var trim in trimsMember.EnumerateArray())
        {
            var trimName = trim.GetProperty("trim").GetString();
            var yearFrom = trim.GetProperty("yearFrom").GetInt32();
            var yearTo = trim.GetProperty("yearTo").GetInt32();
            var type = trim.GetProperty("type").GetString();
            
            Console.WriteLine($"Trim: {trimName}");
            Console.WriteLine($"Years: {yearFrom} - {yearTo}");
            Console.WriteLine($"Type: {type}\n");
        }
    }
}
```

### 4. Get Equipment with Options (⭐ Recommended)

The `/equipments/{id}/full` endpoint provides complete equipment details:

```csharp
int equipmentId = 67890;
using var equipmentFull = await client.GetEquipmentFullAsync(equipmentId);
var root = equipmentFull.RootElement;

var name = root.GetProperty("name").GetString();
var make = root.GetProperty("make").GetString();
var model = root.GetProperty("model").GetString();
var trim = root.GetProperty("trim").GetString();

Console.WriteLine($"Equipment: {name}");
Console.WriteLine($"Vehicle: {make} {model} {trim}\n");

// All options in this equipment
Console.WriteLine("Options:");
var options = root.GetProperty("options");
foreach (var option in options.EnumerateArray())
{
    var optionName = option.GetProperty("option").GetString();
    var value = option.GetProperty("value").GetString();
    Console.WriteLine($"  {optionName}: {value}");
}
```

### 5. Pagination Helpers

Fetch all pages automatically:

```csharp
// Get all BMW models (across all pages)
var allBmwModels = await client.GetAllPagesAsync("/models", new Dictionary<string, string>
{
    ["makeId"] = "1"
});

Console.WriteLine($"Total BMW models: {allBmwModels.Count}");

foreach (var model in allBmwModels)
{
    var name = model.GetProperty("name").GetString();
    Console.WriteLine($"  - {name}");
}
```

Manual pagination:

```csharp
int page = 1;
int itemsPerPage = 50;

while (true)
{
    using var response = await client.GetMakesAsync(page: page, itemsPerPage: itemsPerPage);
    var root = response.RootElement;
    var member = root.GetProperty("member");
    
    foreach (var make in member.EnumerateArray())
    {
        var name = make.GetProperty("name").GetString();
        Console.WriteLine(name);
    }
    
    // Check if there's a next page
    if (!root.GetProperty("view").TryGetProperty("next", out var next) ||
        next.ValueKind == JsonValueKind.Null)
    {
        break;
    }
    
    page++;
}
```

### 6. Get Available Years

```csharp
// Get all makes/models/trims available for a specific year
using var yearData = await client.GetYearAsync(2023);
var root = yearData.RootElement;

var makeIds = root.GetProperty("makeIds");
var modelIds = root.GetProperty("modelIds");
var trimIds = root.GetProperty("trimIds");

Console.WriteLine("Data available for 2023:");
Console.WriteLine($"Makes: {makeIds.GetArrayLength()}");
Console.WriteLine($"Models: {modelIds.GetArrayLength()}");
Console.WriteLine($"Trims: {trimIds.GetArrayLength()}");
```

### 7. Working with Specifications

```csharp
// Get all specification types
using var specifications = await client.GetSpecificationsAsync();
var member = specifications.RootElement.GetProperty("member");

foreach (var spec in member.EnumerateArray())
{
    var name = spec.GetProperty("name").GetString();
    var unit = spec.GetProperty("unit").GetString();
    Console.WriteLine($"{name} ({unit})");
}

// Get specification values for a trim
int trimId = 12345;
using var specValues = await client.GetSpecificationValuesAsync(trimId: trimId);
var valuesMember = specValues.RootElement.GetProperty("member");

foreach (var value in valuesMember.EnumerateArray())
{
    var specification = value.GetProperty("specification").GetString();
    var val = value.GetProperty("value").GetString();
    var unit = value.GetProperty("unit").GetString();
    Console.WriteLine($"{specification}: {val} {unit}");
}
```

## Available Methods

### Types
- `GetTypesAsync(int page, int itemsPerPage): Task<JsonDocument>`
- `GetTypeAsync(int typeId): Task<JsonDocument>`

### Makes
- `GetMakesAsync(int? typeId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetMakeAsync(int makeId): Task<JsonDocument>`

### Models
- `GetModelsAsync(int? makeId, int? typeId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetModelAsync(int modelId): Task<JsonDocument>`

### Generations
- `GetGenerationsAsync(int? modelId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetGenerationAsync(int generationId): Task<JsonDocument>`

### Series
- `GetSeriesAsync(int? modelId, int? generationId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetSerieAsync(int seriesId): Task<JsonDocument>`

### Trims
- `GetTrimsAsync(int? seriesId, int? modelId, int? typeId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetTrimAsync(int trimId): Task<JsonDocument>`
- `GetTrimFullAsync(int trimId): Task<JsonDocument>` ⭐ **Recommended**

### Equipments
- `GetEquipmentsAsync(int? trimId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetEquipmentAsync(int equipmentId): Task<JsonDocument>`
- `GetEquipmentFullAsync(int equipmentId): Task<JsonDocument>` ⭐ **Recommended**

### Specifications
- `GetSpecificationsAsync(int page, int itemsPerPage): Task<JsonDocument>`
- `GetSpecificationAsync(int specificationId): Task<JsonDocument>`

### Specification Values
- `GetSpecificationValuesAsync(int? trimId, int? specificationId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetSpecificationValueAsync(int specificationValueId): Task<JsonDocument>`

### Options
- `GetOptionsAsync(int page, int itemsPerPage): Task<JsonDocument>`
- `GetOptionAsync(int optionId): Task<JsonDocument>`

### Option Values
- `GetOptionValuesAsync(int? equipmentId, int? optionId, int page, int itemsPerPage): Task<JsonDocument>`
- `GetOptionValueAsync(int optionValueId): Task<JsonDocument>`

### Search
- `SearchVehiclesAsync(string query, int? typeId, int? yearFrom, int? yearTo, int page, int itemsPerPage): Task<JsonDocument>` ⭐ **Recommended**

### Years
- `GetYearAsync(int year): Task<JsonDocument>`

### Utility
- `GetAllPagesAsync(string endpoint, Dictionary<string, string>? parameters): Task<List<JsonElement>>` - Fetch all pages

## Error Handling

```csharp
using Car2db;

try
{
    var client = new Car2dbClient(
        apiKey: "your-api-key",
        referer: "https://yourwebsite.com"
    );
    
    using var result = await client.SearchVehiclesAsync("BMW");
    // Process result...
    
    client.Dispose();
}
catch (Car2dbApiException ex)
{
    // API-specific errors (4xx, 5xx)
    Console.WriteLine("API Error:");
    Console.WriteLine($"  Status: {ex.Status}");
    Console.WriteLine($"  Title: {ex.Title}");
    Console.WriteLine($"  Detail: {ex.Detail}");
    if (ex.Instance != null)
    {
        Console.WriteLine($"  Instance: {ex.Instance}");
    }
}
catch (Exception ex)
{
    // Network errors, JSON parsing errors, etc.
    Console.WriteLine($"System Error: {ex.Message}");
}
```

## Response Format

All responses are returned as `JsonDocument`. Use the `RootElement` property to access the data:

```csharp
using var response = await client.GetModelAsync(123);
var root = response.RootElement;

var context = root.GetProperty("@context").GetString();
var id = root.GetProperty("@id").GetString();
var type = root.GetProperty("@type").GetString();
var modelId = root.GetProperty("id").GetInt32();
var name = root.GetProperty("name").GetString();
var makeId = root.GetProperty("makeId").GetInt32();
var make = root.GetProperty("make").GetString();
```

Collection responses:

```csharp
using var response = await client.GetModelsAsync();
var root = response.RootElement;

var member = root.GetProperty("member");
var totalItems = root.GetProperty("totalItems").GetInt32();
var view = root.GetProperty("view");

foreach (var item in member.EnumerateArray())
{
    var id = item.GetProperty("id").GetInt32();
    var name = item.GetProperty("name").GetString();
    // ...
}
```

## Authentication

Both headers are **required** for all requests:

```
Authorization: Bearer your-api-key-here
Referer: https://yourwebsite.com
```

These are set automatically by the client.

## Best Practices

1. **Use `GetTrimFullAsync()`** instead of multiple separate calls
2. **Use `GetEquipmentFullAsync()`** for complete equipment data
3. **Use `SearchVehiclesAsync()`** for user-facing search functionality
4. **Dispose of `JsonDocument` objects** using `using` statements
5. **Cache responses** when appropriate (specifications, options rarely change)
6. **Use `GetAllPagesAsync()`** for complete datasets
7. **Handle pagination** for large result sets
8. **Catch `Car2dbApiException`** for API-specific errors
9. **Dispose the client** when done (`client.Dispose()`)

## Testing

```csharp
using Car2db;
using System;

// Test API connection
var apiKey = Environment.GetEnvironmentVariable("CAR2DB_API_KEY");
var referer = Environment.GetEnvironmentVariable("CAR2DB_REFERER");

var client = new Car2dbClient(apiKey, referer);

try
{
    // Quick test
    using var types = await client.GetTypesAsync();
    var totalItems = types.RootElement.GetProperty("totalItems").GetInt32();
    Console.WriteLine($"✓ Connected! Found {totalItems} vehicle types");
    
    // Search test
    using var results = await client.SearchVehiclesAsync("Toyota Camry");
    var searchTotalItems = results.RootElement.GetProperty("totalItems").GetInt32();
    Console.WriteLine($"✓ Search works! Found {searchTotalItems} results");
}
finally
{
    client.Dispose();
}
```

## Links

- [Main Repository README](../README.md)
- [OpenAPI Specification](../openapi.json)
- [cURL Examples](../curl/README.md)
- [Python Client](../python/)
- [JavaScript Client](../javascript/)
- [PHP Client](../php/)

## License

This example code is provided as-is for demonstration purposes.
