using Car2db;
using System.Text.Json;

/// <summary>
/// Car2DB API CLI Search Tool
/// 
/// Interactive command-line interface for searching and exploring vehicle data.
/// 
/// Usage:
///   dotnet run "BMW X5"
///   # or run without arguments for interactive mode
///   dotnet run
/// 
/// Environment variables:
///   CAR2DB_API_KEY - Your Car2DB API key (required)
///   CAR2DB_REFERER - Your website URL (required)
/// </summary>
class Program
{
    static void PrintSeparator(char c = '═', int length = 60)
    {
        Console.WriteLine(new string(c, length));
    }

    static void PrintHeader(string text)
    {
        Console.WriteLine();
        PrintSeparator();
        Console.WriteLine($"  {text}");
        PrintSeparator();
        Console.WriteLine();
    }

    static void PrintSubsection(string title)
    {
        Console.WriteLine($"\n  {title}");
        Console.WriteLine("  " + new string('─', title.Length));
    }

    static string FormatTableRow(int num, string model, string trim, string years)
    {
        return $"{num,3} | {model,-18} | {trim,-33} | {years}";
    }

    static List<JsonElement> DisplaySearchResults(JsonDocument results)
    {
        var root = results.RootElement;
        var member = root.GetProperty("member");
        
        if (member.GetArrayLength() == 0)
        {
            Console.WriteLine("\nNo results found.");
            return new List<JsonElement>();
        }
        
        var totalItems = root.GetProperty("totalItems").GetInt32();
        Console.WriteLine($"\nFound {totalItems} results:\n");
        
        // Table header
        PrintSeparator('─', 75);
        Console.WriteLine(FormatTableRow(0, "Model", "Trim", "Years").Replace("  0", " # "));
        PrintSeparator('─', 75);
        
        // Table rows
        var displayedItems = new List<JsonElement>();
        int idx = 1;
        foreach (var item in member.EnumerateArray())
        {
            var make = item.GetProperty("make").GetString() ?? "";
            var model = item.GetProperty("model").GetString() ?? "";
            var generation = item.TryGetProperty("generation", out var gen) ? gen.GetString() : null;
            
            var modelName = $"{make} {model}";
            if (!string.IsNullOrEmpty(generation))
            {
                modelName += $" ({generation})";
            }
            
            var trim = item.GetProperty("trim").GetString() ?? "";
            var yearFrom = item.GetProperty("yearFrom").GetInt32();
            var yearTo = item.GetProperty("yearTo").GetInt32();
            var years = $"{yearFrom}-{yearTo}";
            
            Console.WriteLine(FormatTableRow(idx, 
                modelName.Length > 18 ? modelName.Substring(0, 18) : modelName,
                trim.Length > 33 ? trim.Substring(0, 33) : trim,
                years));
            displayedItems.Add(item.Clone());
            idx++;
        }
        
        PrintSeparator('─', 75);
        return displayedItems;
    }

    static List<JsonElement> DisplayTrimDetails(JsonDocument trimFull)
    {
        var root = trimFull.RootElement;
        
        // Header
        var make = root.GetProperty("make").GetString();
        var model = root.GetProperty("model").GetString();
        var generation = root.TryGetProperty("generation", out var gen) ? gen.GetString() : "N/A";
        var trim = root.GetProperty("trim").GetString();
        var yearFrom = root.GetProperty("yearFrom").GetInt32();
        var yearTo = root.GetProperty("yearTo").GetInt32();
        
        var headerText = $"{make} > {model} > {generation} > {trim}";
        var yearsText = $"Years: {yearFrom} — {yearTo}";
        
        PrintHeader($"{headerText}\n  {yearsText}");
        
        // Create specs dictionary
        var specs = new Dictionary<string, JsonElement>();
        if (root.TryGetProperty("specifications", out var specifications))
        {
            foreach (var spec in specifications.EnumerateArray())
            {
                var specName = spec.GetProperty("specification").GetString() ?? "";
                specs[specName] = spec;
            }
        }
        
        PrintSubsection("KEY SPECS");
        
        // Engine
        var engineParts = new List<string>();
        if (specs.TryGetValue("Engine type", out var engineType))
        {
            engineParts.Add(engineType.GetProperty("value").GetString() ?? "");
        }
        if (specs.TryGetValue("Displacement", out var displacement))
        {
            var value = displacement.GetProperty("value").GetString();
            var unit = displacement.GetProperty("unit").GetString();
            engineParts.Add($"{value} {unit}");
        }
        if (specs.TryGetValue("Max power", out var maxPower))
        {
            var value = maxPower.GetProperty("value").GetString();
            var unit = maxPower.GetProperty("unit").GetString();
            engineParts.Add($"{value} {unit}");
        }
        
        if (engineParts.Count > 0)
        {
            Console.WriteLine($"  Engine:        {string.Join(", ", engineParts)}");
        }
        
        // Transmission
        if (specs.TryGetValue("Transmission", out var transmission) &&
            specs.TryGetValue("Drive type", out var driveType))
        {
            var trans = transmission.GetProperty("value").GetString();
            var drive = driveType.GetProperty("value").GetString();
            Console.WriteLine($"  Transmission:  {trans}, {drive}");
        }
        
        // Acceleration
        if (specs.TryGetValue("Acceleration 0-100 km/h", out var accel))
        {
            var value = accel.GetProperty("value").GetString();
            var unit = accel.GetProperty("unit").GetString();
            Console.WriteLine($"  0-100 km/h:    {value} {unit}");
        }
        
        // Fuel
        if (specs.TryGetValue("Fuel consumption (combined)", out var fuelCons))
        {
            var fuelType = specs.TryGetValue("Engine type", out var ft) ? ft.GetProperty("value").GetString() : "";
            var value = fuelCons.GetProperty("value").GetString();
            var unit = fuelCons.GetProperty("unit").GetString();
            Console.WriteLine($"  Fuel:          {fuelType}, {value} {unit}");
        }
        
        // All specifications grouped
        PrintSubsection("ALL SPECIFICATIONS");
        
        var engineSpecs = new List<string>();
        var dimensionSpecs = new List<string>();
        
        if (root.TryGetProperty("specifications", out var allSpecifications))
        {
            foreach (var spec in allSpecifications.EnumerateArray())
            {
                var name = spec.GetProperty("specification").GetString() ?? "";
                var value = spec.GetProperty("value").GetString() ?? "";
                var unit = spec.GetProperty("unit").GetString() ?? "";
                
                var specLine = $"    • {name,-25} {value} {unit}";
                
                var lowerName = name.ToLower();
                if (lowerName.Contains("engine") || lowerName.Contains("power") || 
                    lowerName.Contains("torque") || lowerName.Contains("fuel") ||
                    lowerName.Contains("transmission") || lowerName.Contains("acceleration"))
                {
                    engineSpecs.Add(specLine);
                }
                else if (lowerName.Contains("length") || lowerName.Contains("width") ||
                         lowerName.Contains("height") || lowerName.Contains("weight") ||
                         lowerName.Contains("wheelbase") || lowerName.Contains("capacity"))
                {
                    dimensionSpecs.Add(specLine);
                }
            }
        }
        
        if (engineSpecs.Count > 0)
        {
            Console.WriteLine("\n  Engine & Performance");
            foreach (var line in engineSpecs.Take(10))
            {
                Console.WriteLine(line);
            }
        }
        
        if (dimensionSpecs.Count > 0)
        {
            Console.WriteLine("\n  Dimensions & Weight");
            foreach (var line in dimensionSpecs.Take(10))
            {
                Console.WriteLine(line);
            }
        }
        
        // Equipments
        var equipments = new List<JsonElement>();
        if (root.TryGetProperty("equipments", out var equipmentsProp) && equipmentsProp.ValueKind == JsonValueKind.Array)
        {
            PrintSubsection("EQUIPMENTS");
            int idx = 1;
            foreach (var equipment in equipmentsProp.EnumerateArray())
            {
                var name = equipment.GetProperty("name").GetString();
                var year = equipment.TryGetProperty("year", out var y) ? y.GetInt32().ToString() : "N/A";
                Console.WriteLine($"  {idx}. {name} ({year})");
                equipments.Add(equipment.Clone());
                idx++;
            }
        }
        
        return equipments;
    }

    static void DisplayEquipmentOptions(JsonDocument equipmentFull)
    {
        var root = equipmentFull.RootElement;
        var name = root.GetProperty("name").GetString();
        
        PrintHeader($"OPTIONS — {name}");
        
        // Group options by category
        var optionsByCategory = new Dictionary<string, List<string>>();
        
        if (root.TryGetProperty("options", out var options))
        {
            foreach (var option in options.EnumerateArray())
            {
                var category = option.TryGetProperty("optionCategory", out var cat) ? cat.GetString() : "Other";
                var optionName = option.GetProperty("option").GetString();
                var value = option.GetProperty("value").GetString();
                var optionLine = $"    ✓ {optionName}: {value}";
                
                if (category != null)
                {
                    if (!optionsByCategory.ContainsKey(category))
                    {
                        optionsByCategory[category] = new List<string>();
                    }
                    optionsByCategory[category].Add(optionLine);
                }
            }
        }
        
        // Display grouped options
        foreach (var category in optionsByCategory.Keys.OrderBy(k => k))
        {
            var opts = optionsByCategory[category];
            Console.WriteLine($"\n  {category}");
            foreach (var optionLine in opts.Take(15))
            {
                Console.WriteLine(optionLine);
            }
            if (opts.Count > 15)
            {
                Console.WriteLine($"    ... and {opts.Count - 15} more");
            }
        }
    }

    static string GetUserInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }

    static async Task Main(string[] args)
    {
        // Get API credentials from environment
        var apiKey = Environment.GetEnvironmentVariable("CAR2DB_API_KEY");
        var referer = Environment.GetEnvironmentVariable("CAR2DB_REFERER");
        
        if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(referer))
        {
            Console.Error.WriteLine("Error: Environment variables CAR2DB_API_KEY and CAR2DB_REFERER must be set.");
            Console.Error.WriteLine("\nExample:");
            Console.Error.WriteLine("  export CAR2DB_API_KEY='your-api-key-here'");
            Console.Error.WriteLine("  export CAR2DB_REFERER='https://yourwebsite.com'");
            Environment.Exit(1);
        }
        
        // Initialize client
        var client = new Car2dbClient(apiKey, referer);
        
        try
        {
            // Get search query
            string query;
            if (args.Length > 0)
            {
                query = string.Join(" ", args);
            }
            else
            {
                query = GetUserInput("\nEnter search query (e.g., 'BMW X5'): ");
            }
            
            if (string.IsNullOrWhiteSpace(query))
            {
                Console.WriteLine("No query provided. Exiting.");
                return;
            }
            
            // Search phase
            Console.WriteLine($"\nSearching for \"{query}\"...");
            using var results = await client.SearchVehiclesAsync(query);
            var items = DisplaySearchResults(results);
            
            if (items.Count == 0)
            {
                return;
            }
            
            while (true)
            {
                // Get trim selection
                var selection = GetUserInput("\nSelect # for details (or 'q' to quit): ");
                
                if (selection.ToLower() is "q" or "quit" or "exit" or "")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                
                if (!int.TryParse(selection, out var selectedIdx) || selectedIdx < 1 || selectedIdx > items.Count)
                {
                    Console.WriteLine($"Invalid selection. Please enter a number between 1 and {items.Count}.");
                    continue;
                }
                
                var selectedItem = items[selectedIdx - 1];
                var trimId = selectedItem.GetProperty("trimId").GetInt32();
                
                // Get full trim details
                Console.WriteLine("\nLoading details...");
                using var trimFull = await client.GetTrimFullAsync(trimId);
                var equipments = DisplayTrimDetails(trimFull);
                
                if (equipments.Count == 0)
                {
                    Console.WriteLine("\n(No equipment packages available)");
                    continue;
                }
                
                // Get equipment selection
                while (true)
                {
                    var equipmentSelection = GetUserInput("\nSelect equipment # for options (or 'q' to go back): ");
                    
                    if (equipmentSelection.ToLower() is "q" or "quit" or "back" or "")
                    {
                        break;
                    }
                    
                    if (!int.TryParse(equipmentSelection, out var equipmentIdx) || equipmentIdx < 1 || equipmentIdx > equipments.Count)
                    {
                        Console.WriteLine($"Invalid selection. Please enter a number between 1 and {equipments.Count}.");
                        continue;
                    }
                    
                    var selectedEquipment = equipments[equipmentIdx - 1];
                    var equipmentId = selectedEquipment.GetProperty("id").GetInt32();
                    
                    // Get full equipment details
                    Console.WriteLine("\nLoading options...");
                    using var equipmentFull = await client.GetEquipmentFullAsync(equipmentId);
                    DisplayEquipmentOptions(equipmentFull);
                }
            }
        }
        catch (Car2dbApiException ex)
        {
            Console.Error.WriteLine($"\nAPI Error [{ex.Status}]: {ex.Title}");
            Console.Error.WriteLine($"Detail: {ex.Detail}");
            Environment.Exit(1);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"\nError: {ex.Message}");
            Environment.Exit(1);
        }
        finally
        {
            client.Dispose();
        }
    }
}
