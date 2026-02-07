# Car2DB API v3 - Go Client

Go client library for the Car2DB API v3, providing comprehensive access to automotive data.

## Features

- ✅ Go 1.21+ support
- ✅ All 26 API endpoints implemented
- ✅ Standard library `net/http` (no external dependencies)
- ✅ Idiomatic Go error handling (`result, error` pattern)
- ✅ Custom `ApiError` type implementing `error` interface
- ✅ Pagination helper methods
- ✅ JSON deserialization with `encoding/json`
- ✅ Full documentation comments

## Requirements

- Go 1.21 or higher

## Installation

```bash
go get github.com/car2db/api-client-example
```

Or copy the files directly to your project.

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
# Navigate to CLI directory
cd go/cmd/cliSearch

# Search with command-line argument
go run main.go "BMW X5"

# Or build and run
go build -o cliSearch
./cliSearch "BMW X5"

# Interactive mode (prompts for query)
go run main.go
```

### Features

- 🔍 Full-text vehicle search
- 📊 Formatted results table
- 🚗 Detailed vehicle specifications
- 🔧 Equipment and options explorer
- 💡 Interactive navigation

### Example Session

```
$ go run main.go "BMW X5"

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

```go
package main

import (
	"fmt"
	"log"
	
	car2db "github.com/car2db/api-client-example"
)

func main() {
	// Initialize the client
	client := car2db.NewClient(car2db.Config{
		ApiKey:  "your-api-key-here",
		Referer: "https://yourwebsite.com",
	})
	
	// Search for vehicles
	results, err := client.SearchVehicles("BMW X5", nil, nil, nil, 1, 25)
	if err != nil {
		if apiErr, ok := err.(*car2db.ApiError); ok {
			log.Fatalf("API Error [%d]: %s - %s", apiErr.Status, apiErr.Title, apiErr.Detail)
		}
		log.Fatalf("Error: %v", err)
	}
	
	// Process results
	member := results["member"].([]interface{})
	for _, item := range member {
		vehicle := item.(map[string]interface{})
		make := vehicle["make"].(string)
		model := vehicle["model"].(string)
		trim := vehicle["trim"].(string)
		yearFrom := int(vehicle["yearFrom"].(float64))
		yearTo := int(vehicle["yearTo"].(float64))
		trimID := int(vehicle["trimId"].(float64))
		
		fmt.Printf("%s %s - %s\n", make, model, trim)
		fmt.Printf("Year: %d - %d\n", yearFrom, yearTo)
		fmt.Printf("Trim ID: %d\n\n", trimID)
	}
}
```

## Configuration

```go
client := car2db.NewClient(car2db.Config{
	ApiKey:   "your-api-key-here",          // Required: Your API key
	Referer:  "https://yourwebsite.com",    // Required: Your website URL
	BaseURL:  "https://v3.api.car2db.com",  // Optional: API base URL
	Language: "en",                         // Optional: Accept-Language header
	Timeout:  30 * time.Second,             // Optional: Request timeout
})
```

## Usage Examples

### 1. Search for Vehicles (Full-Text Search)

```go
// Basic search
results, err := client.SearchVehicles("BMW X5", nil, nil, nil, 1, 25)
if err != nil {
	log.Fatalf("Search error: %v", err)
}

// Search with filters
typeID := 1
yearFrom := 2020
yearTo := 2024

filteredResults, err := client.SearchVehicles(
	"Mercedes",
	&typeID,
	&yearFrom,
	&yearTo,
	1,  // page
	25, // itemsPerPage
)
if err != nil {
	log.Fatalf("Search error: %v", err)
}

member := filteredResults["member"].([]interface{})
for _, item := range member {
	vehicle := item.(map[string]interface{})
	fmt.Printf("%s %s %s\n", 
		vehicle["make"], 
		vehicle["model"], 
		vehicle["trim"])
}
```

### 2. Get Complete Vehicle Information (⭐ Recommended)

The `/trims/{id}/full` endpoint is the most efficient way to get all vehicle data in one request:

```go
// Get complete trim data (specifications, equipments, etc.)
trimID := 12345
trimFull, err := client.GetTrimFull(trimID)
if err != nil {
	log.Fatalf("Error: %v", err)
}

make := trimFull["make"].(string)
model := trimFull["model"].(string)
trim := trimFull["trim"].(string)
yearFrom := int(trimFull["yearFrom"].(float64))
yearTo := int(trimFull["yearTo"].(float64))

fmt.Printf("Vehicle: %s %s\n", make, model)
fmt.Printf("Trim: %s\n", trim)
fmt.Printf("Years: %d - %d\n\n", yearFrom, yearTo)

// Specifications (engine, dimensions, performance, etc.)
fmt.Println("Specifications:")
specifications := trimFull["specifications"].([]interface{})
for _, item := range specifications {
	spec := item.(map[string]interface{})
	specification := spec["specification"].(string)
	value := spec["value"].(string)
	unit := spec["unit"].(string)
	fmt.Printf("  %s: %s %s\n", specification, value, unit)
}

// Available equipment packages
fmt.Println("\nEquipment Packages:")
equipments := trimFull["equipments"].([]interface{})
for _, item := range equipments {
	equipment := item.(map[string]interface{})
	name := equipment["name"].(string)
	fmt.Printf("  - %s\n", name)
}
```

### 3. Navigation: From Make to Trim

```go
// 1. Get all makes
makes, err := client.GetMakes(nil, 1, 100)
if err != nil {
	log.Fatalf("Error: %v", err)
}

var bmwMakeID int
member := makes["member"].([]interface{})
for _, item := range member {
	make := item.(map[string]interface{})
	if make["name"].(string) == "BMW" {
		bmwMakeID = int(make["id"].(float64))
		break
	}
}

// 2. Get models for this make
models, err := client.GetModels(&bmwMakeID, nil, 1, 100)
if err != nil {
	log.Fatalf("Error: %v", err)
}

var x5ModelID int
modelsMember := models["member"].([]interface{})
for _, item := range modelsMember {
	model := item.(map[string]interface{})
	if model["name"].(string) == "X5" {
		x5ModelID = int(model["id"].(float64))
		break
	}
}

// 3. Get trims for this model
trims, err := client.GetTrims(nil, &x5ModelID, nil, 1, 100)
if err != nil {
	log.Fatalf("Error: %v", err)
}

trimsMember := trims["member"].([]interface{})
for _, item := range trimsMember {
	trim := item.(map[string]interface{})
	trimName := trim["trim"].(string)
	yearFrom := int(trim["yearFrom"].(float64))
	yearTo := int(trim["yearTo"].(float64))
	typeName := trim["type"].(string)
	
	fmt.Printf("Trim: %s\n", trimName)
	fmt.Printf("Years: %d - %d\n", yearFrom, yearTo)
	fmt.Printf("Type: %s\n\n", typeName)
}
```

### 4. Get Equipment with Options (⭐ Recommended)

The `/equipments/{id}/full` endpoint provides complete equipment details:

```go
equipmentID := 67890
equipmentFull, err := client.GetEquipmentFull(equipmentID)
if err != nil {
	log.Fatalf("Error: %v", err)
}

name := equipmentFull["name"].(string)
make := equipmentFull["make"].(string)
model := equipmentFull["model"].(string)
trim := equipmentFull["trim"].(string)

fmt.Printf("Equipment: %s\n", name)
fmt.Printf("Vehicle: %s %s %s\n\n", make, model, trim)

// All options in this equipment
fmt.Println("Options:")
options := equipmentFull["options"].([]interface{})
for _, item := range options {
	option := item.(map[string]interface{})
	optionName := option["option"].(string)
	value := option["value"].(string)
	fmt.Printf("  %s: %s\n", optionName, value)
}
```

### 5. Pagination Helpers

Fetch all pages automatically:

```go
// Get all BMW models (across all pages)
makeID := 1
allBmwModels, err := client.GetAllPages("/models", map[string]string{
	"makeId": "1",
})
if err != nil {
	log.Fatalf("Error: %v", err)
}

fmt.Printf("Total BMW models: %d\n", len(allBmwModels))

for _, item := range allBmwModels {
	model := item.(map[string]interface{})
	name := model["name"].(string)
	fmt.Printf("  - %s\n", name)
}
```

Manual pagination:

```go
page := 1
itemsPerPage := 50

for {
	response, err := client.GetMakes(nil, page, itemsPerPage)
	if err != nil {
		log.Fatalf("Error: %v", err)
	}
	
	member := response["member"].([]interface{})
	for _, item := range member {
		make := item.(map[string]interface{})
		name := make["name"].(string)
		fmt.Println(name)
	}
	
	// Check if there's a next page
	view := response["view"].(map[string]interface{})
	if next, exists := view["next"]; !exists || next == nil {
		break
	}
	
	page++
}
```

### 6. Get Available Years

```go
// Get all makes/models/trims available for a specific year
yearData, err := client.GetYear(2023)
if err != nil {
	log.Fatalf("Error: %v", err)
}

makeIDs := yearData["makeIds"].([]interface{})
modelIDs := yearData["modelIds"].([]interface{})
trimIDs := yearData["trimIds"].([]interface{})

fmt.Println("Data available for 2023:")
fmt.Printf("Makes: %d\n", len(makeIDs))
fmt.Printf("Models: %d\n", len(modelIDs))
fmt.Printf("Trims: %d\n", len(trimIDs))
```

### 7. Working with Specifications

```go
// Get all specification types
specifications, err := client.GetSpecifications(1, 50)
if err != nil {
	log.Fatalf("Error: %v", err)
}

member := specifications["member"].([]interface{})
for _, item := range member {
	spec := item.(map[string]interface{})
	name := spec["name"].(string)
	unit := spec["unit"].(string)
	fmt.Printf("%s (%s)\n", name, unit)
}

// Get specification values for a trim
trimID := 12345
specValues, err := client.GetSpecificationValues(&trimID, nil, 1, 50)
if err != nil {
	log.Fatalf("Error: %v", err)
}

valuesMember := specValues["member"].([]interface{})
for _, item := range valuesMember {
	value := item.(map[string]interface{})
	specification := value["specification"].(string)
	val := value["value"].(string)
	unit := value["unit"].(string)
	fmt.Printf("%s: %s %s\n", specification, val, unit)
}
```

## Available Methods

### Types
- `GetTypes(page, itemsPerPage int) (map[string]interface{}, error)`
- `GetType(typeID int) (map[string]interface{}, error)`

### Makes
- `GetMakes(typeID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetMake(makeID int) (map[string]interface{}, error)`

### Models
- `GetModels(makeID, typeID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetModel(modelID int) (map[string]interface{}, error)`

### Generations
- `GetGenerations(modelID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetGeneration(generationID int) (map[string]interface{}, error)`

### Series
- `GetSeries(modelID, generationID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetSerie(seriesID int) (map[string]interface{}, error)`

### Trims
- `GetTrims(seriesID, modelID, typeID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetTrim(trimID int) (map[string]interface{}, error)`
- `GetTrimFull(trimID int) (map[string]interface{}, error)` ⭐ **Recommended**

### Equipments
- `GetEquipments(trimID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetEquipment(equipmentID int) (map[string]interface{}, error)`
- `GetEquipmentFull(equipmentID int) (map[string]interface{}, error)` ⭐ **Recommended**

### Specifications
- `GetSpecifications(page, itemsPerPage int) (map[string]interface{}, error)`
- `GetSpecification(specificationID int) (map[string]interface{}, error)`

### Specification Values
- `GetSpecificationValues(trimID, specificationID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetSpecificationValue(specificationValueID int) (map[string]interface{}, error)`

### Options
- `GetOptions(page, itemsPerPage int) (map[string]interface{}, error)`
- `GetOption(optionID int) (map[string]interface{}, error)`

### Option Values
- `GetOptionValues(equipmentID, optionID *int, page, itemsPerPage int) (map[string]interface{}, error)`
- `GetOptionValue(optionValueID int) (map[string]interface{}, error)`

### Search
- `SearchVehicles(query string, typeID, yearFrom, yearTo *int, page, itemsPerPage int) (map[string]interface{}, error)` ⭐ **Recommended**

### Years
- `GetYear(year int) (map[string]interface{}, error)`

### Utility
- `GetAllPages(endpoint string, params map[string]string) ([]interface{}, error)` - Fetch all pages

## Error Handling

```go
import (
	car2db "github.com/car2db/api-client-example"
	"log"
)

client := car2db.NewClient(car2db.Config{
	ApiKey:  "your-api-key",
	Referer: "https://yourwebsite.com",
})

result, err := client.SearchVehicles("BMW", nil, nil, nil, 1, 25)
if err != nil {
	// Check if it's an API-specific error
	if apiErr, ok := err.(*car2db.ApiError); ok {
		log.Printf("API Error:\n")
		log.Printf("  Status: %d\n", apiErr.Status)
		log.Printf("  Title: %s\n", apiErr.Title)
		log.Printf("  Detail: %s\n", apiErr.Detail)
		if apiErr.Instance != "" {
			log.Printf("  Instance: %s\n", apiErr.Instance)
		}
	} else {
		// Network errors, JSON parsing errors, etc.
		log.Printf("System Error: %v\n", err)
	}
	return
}

// Process result...
```

## Response Format

All responses are returned as `map[string]interface{}` with JSON-LD structure:

```go
result, err := client.GetModel(123)
if err != nil {
	log.Fatalf("Error: %v", err)
}

context := result["@context"].(string)
id := result["@id"].(string)
typeName := result["@type"].(string)
modelID := int(result["id"].(float64))
name := result["name"].(string)
makeID := int(result["makeId"].(float64))
make := result["make"].(string)
```

Collection responses:

```go
result, err := client.GetModels(nil, nil, 1, 25)
if err != nil {
	log.Fatalf("Error: %v", err)
}

member := result["member"].([]interface{})
totalItems := int(result["totalItems"].(float64))
view := result["view"].(map[string]interface{})

for _, item := range member {
	model := item.(map[string]interface{})
	id := int(model["id"].(float64))
	name := model["name"].(string)
	// ...
}
```

## Type Assertions

Go requires explicit type assertions when working with `interface{}`:

```go
// String value
str := result["name"].(string)

// Integer value (JSON numbers are float64)
id := int(result["id"].(float64))

// Array
items := result["member"].([]interface{})

// Map
obj := result["view"].(map[string]interface{})

// Safe type assertion with check
if name, ok := result["name"].(string); ok {
	fmt.Println(name)
} else {
	log.Println("name is not a string")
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

1. **Use `GetTrimFull()`** instead of multiple separate calls
2. **Use `GetEquipmentFull()`** for complete equipment data
3. **Use `SearchVehicles()`** for user-facing search functionality
4. **Check errors** using type assertion for `*ApiError`
5. **Cache responses** when appropriate (specifications, options rarely change)
6. **Use `GetAllPages()`** for complete datasets
7. **Handle pagination** for large result sets
8. **Use safe type assertions** with `value, ok := ...` pattern

## Testing

```go
package main

import (
	"fmt"
	"log"
	"os"
	
	car2db "github.com/car2db/api-client-example"
)

func main() {
	// Test API connection
	apiKey := os.Getenv("CAR2DB_API_KEY")
	referer := os.Getenv("CAR2DB_REFERER")
	
	client := car2db.NewClient(car2db.Config{
		ApiKey:  apiKey,
		Referer: referer,
	})
	
	// Quick test
	types, err := client.GetTypes(1, 25)
	if err != nil {
		log.Fatalf("Error: %v", err)
	}
	
	totalItems := int(types["totalItems"].(float64))
	fmt.Printf("✓ Connected! Found %d vehicle types\n", totalItems)
	
	// Search test
	results, err := client.SearchVehicles("Toyota Camry", nil, nil, nil, 1, 25)
	if err != nil {
		log.Fatalf("Error: %v", err)
	}
	
	searchTotalItems := int(results["totalItems"].(float64))
	fmt.Printf("✓ Search works! Found %d results\n", searchTotalItems)
}
```

## Links

- [Main Repository README](../README.md)
- [OpenAPI Specification](../openapi.json)
- [cURL Examples](../curl/README.md)
- [Python Client](../python/)
- [JavaScript Client](../javascript/)
- [PHP Client](../php/)
- [C# Client](../csharp/)

## License

This example code is provided as-is for demonstration purposes.
