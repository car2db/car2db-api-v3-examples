# Car2DB API v3 - PHP Client

PHP client library for the Car2DB API v3, providing comprehensive access to automotive data.

## Features

- ✅ Full PHP 8.1+ support with typed properties
- ✅ All 26 API endpoints implemented
- ✅ Guzzle HTTP client integration
- ✅ Custom exception handling
- ✅ Pagination helper methods
- ✅ PSR-4 autoloading
- ✅ Comprehensive PHPDoc comments

## Requirements

- PHP 8.1 or higher
- Composer

## Installation

```bash
composer require guzzlehttp/guzzle
```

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
# Search with command-line argument
php cliSearch.php "BMW X5"

# Interactive mode (prompts for query)
php cliSearch.php
```

### Features

- 🔍 Full-text vehicle search
- 📊 Formatted results table
- 🚗 Detailed vehicle specifications
- 🔧 Equipment and options explorer
- 💡 Interactive navigation

### Example Session

```
$ php cliSearch.php "BMW X5"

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

```php
<?php

require 'vendor/autoload.php';

use Car2db\Car2dbClient;
use Car2db\Car2dbApiException;

// Initialize the client
$client = new Car2dbClient(
    apiKey: 'your-api-key-here',
    referer: 'https://yourwebsite.com'
);

try {
    // Search for vehicles
    $results = $client->searchVehicles('BMW X5');
    
    foreach ($results['member'] as $vehicle) {
        echo "{$vehicle['make']} {$vehicle['model']} - {$vehicle['trim']}\n";
        echo "Year: {$vehicle['yearFrom']} - {$vehicle['yearTo']}\n";
        echo "Trim ID: {$vehicle['trimId']}\n\n";
    }
    
} catch (Car2dbApiException $e) {
    echo "API Error [{$e->status}]: {$e->title}\n";
    echo "Detail: {$e->detail}\n";
} catch (Exception $e) {
    echo "Error: {$e->getMessage()}\n";
}
```

## Configuration

```php
$client = new Car2dbClient(
    apiKey: 'your-api-key-here',       // Required: Your API key
    referer: 'https://yourwebsite.com', // Required: Your website URL
    baseUrl: 'https://v3.api.car2db.com', // Optional: API base URL
    language: 'en',                     // Optional: Accept-Language header
    timeout: 30                         // Optional: Request timeout in seconds
);
```

## Usage Examples

### 1. Search for Vehicles (Full-Text Search)

```php
// Basic search
$results = $client->searchVehicles('BMW X5');

// Search with filters
$results = $client->searchVehicles(
    query: 'Mercedes',
    typeId: 1,
    yearFrom: 2020,
    yearTo: 2024,
    page: 1,
    itemsPerPage: 25
);

foreach ($results['member'] as $vehicle) {
    echo "{$vehicle['make']} {$vehicle['model']} {$vehicle['trim']}\n";
}
```

### 2. Get Complete Vehicle Information (⭐ Recommended)

The `/trims/{id}/full` endpoint is the most efficient way to get all vehicle data in one request:

```php
// Get complete trim data (specifications, equipments, etc.)
$trimId = 12345;
$trimFull = $client->getTrimFull($trimId);

echo "Vehicle: {$trimFull['make']} {$trimFull['model']}\n";
echo "Trim: {$trimFull['trim']}\n";
echo "Years: {$trimFull['yearFrom']} - {$trimFull['yearTo']}\n\n";

// Specifications (engine, dimensions, performance, etc.)
echo "Specifications:\n";
foreach ($trimFull['specifications'] as $spec) {
    echo "  {$spec['specification']}: {$spec['value']} {$spec['unit']}\n";
}

// Available equipment packages
echo "\nEquipment Packages:\n";
foreach ($trimFull['equipments'] as $equipment) {
    echo "  - {$equipment['name']}\n";
}
```

### 3. Navigation: From Make to Trim

```php
// 1. Get all makes
$makes = $client->getMakes();
$bmwMake = null;

foreach ($makes['member'] as $make) {
    if ($make['name'] === 'BMW') {
        $bmwMake = $make;
        break;
    }
}

// 2. Get models for this make
$models = $client->getModels(makeId: $bmwMake['id']);
$x5Model = null;

foreach ($models['member'] as $model) {
    if ($model['name'] === 'X5') {
        $x5Model = $model;
        break;
    }
}

// 3. Get trims for this model
$trims = $client->getTrims(modelId: $x5Model['id']);

foreach ($trims['member'] as $trim) {
    echo "Trim: {$trim['trim']}\n";
    echo "Years: {$trim['yearFrom']} - {$trim['yearTo']}\n";
    echo "Type: {$trim['type']}\n\n";
}
```

### 4. Get Equipment with Options (⭐ Recommended)

The `/equipments/{id}/full` endpoint provides complete equipment details:

```php
$equipmentId = 67890;
$equipmentFull = $client->getEquipmentFull($equipmentId);

echo "Equipment: {$equipmentFull['name']}\n";
echo "Vehicle: {$equipmentFull['make']} {$equipmentFull['model']} {$equipmentFull['trim']}\n\n";

// All options in this equipment
echo "Options:\n";
foreach ($equipmentFull['options'] as $option) {
    echo "  {$option['option']}: {$option['value']}\n";
}
```

### 5. Pagination Helpers

Fetch all pages automatically:

```php
// Get all BMW makes (across all pages)
$allBmwModels = $client->getAllPages('/models', ['makeId' => 1]);

echo "Total BMW models: " . count($allBmwModels) . "\n";

foreach ($allBmwModels as $model) {
    echo "  - {$model['name']}\n";
}
```

Manual pagination:

```php
$page = 1;
$itemsPerPage = 50;

while (true) {
    $response = $client->getMakes(page: $page, itemsPerPage: $itemsPerPage);
    
    foreach ($response['member'] as $make) {
        echo "{$make['name']}\n";
    }
    
    // Check if there's a next page
    if (!isset($response['view']['next'])) {
        break;
    }
    
    $page++;
}
```

### 6. Get Available Years

```php
// Get all makes/models/trims available for a specific year
$yearData = $client->getYear(2023);

echo "Data available for 2023:\n";
echo "Makes: " . count($yearData['makeIds']) . "\n";
echo "Models: " . count($yearData['modelIds']) . "\n";
echo "Trims: " . count($yearData['trimIds']) . "\n";
```

### 7. Working with Specifications

```php
// Get all specification types
$specifications = $client->getSpecifications();

foreach ($specifications['member'] as $spec) {
    echo "{$spec['name']} ({$spec['unit']})\n";
}

// Get specification values for a trim
$trimId = 12345;
$specValues = $client->getSpecificationValues(trimId: $trimId);

foreach ($specValues['member'] as $value) {
    echo "{$value['specification']}: {$value['value']} {$value['unit']}\n";
}
```

## Available Methods

### Types
- `getTypes(int $page, int $itemsPerPage): array`
- `getType(int $typeId): array`

### Makes
- `getMakes(?int $typeId, int $page, int $itemsPerPage): array`
- `getMake(int $makeId): array`

### Models
- `getModels(?int $makeId, ?int $typeId, int $page, int $itemsPerPage): array`
- `getModel(int $modelId): array`

### Generations
- `getGenerations(?int $modelId, int $page, int $itemsPerPage): array`
- `getGeneration(int $generationId): array`

### Series
- `getSeries(?int $modelId, ?int $generationId, int $page, int $itemsPerPage): array`
- `getSerie(int $seriesId): array`

### Trims
- `getTrims(?int $seriesId, ?int $modelId, ?int $typeId, int $page, int $itemsPerPage): array`
- `getTrim(int $trimId): array`
- `getTrimFull(int $trimId): array` ⭐ **Recommended**

### Equipments
- `getEquipments(?int $trimId, int $page, int $itemsPerPage): array`
- `getEquipment(int $equipmentId): array`
- `getEquipmentFull(int $equipmentId): array` ⭐ **Recommended**

### Specifications
- `getSpecifications(int $page, int $itemsPerPage): array`
- `getSpecification(int $specificationId): array`

### Specification Values
- `getSpecificationValues(?int $trimId, ?int $specificationId, int $page, int $itemsPerPage): array`
- `getSpecificationValue(int $specificationValueId): array`

### Options
- `getOptions(int $page, int $itemsPerPage): array`
- `getOption(int $optionId): array`

### Option Values
- `getOptionValues(?int $equipmentId, ?int $optionId, int $page, int $itemsPerPage): array`
- `getOptionValue(int $optionValueId): array`

### Search
- `searchVehicles(string $query, ?int $typeId, ?int $yearFrom, ?int $yearTo, int $page, int $itemsPerPage): array` ⭐ **Recommended**

### Years
- `getYear(int $year): array`

### Utility
- `getAllPages(string $endpoint, array $params): array` - Fetch all pages

## Error Handling

```php
use Car2db\Car2dbClient;
use Car2db\Car2dbApiException;

try {
    $client = new Car2dbClient(
        apiKey: 'your-api-key',
        referer: 'https://yourwebsite.com'
    );
    
    $result = $client->searchVehicles('BMW');
    
} catch (Car2dbApiException $e) {
    // API-specific errors (4xx, 5xx)
    echo "API Error:\n";
    echo "  Status: {$e->status}\n";
    echo "  Title: {$e->title}\n";
    echo "  Detail: {$e->detail}\n";
    if ($e->instance) {
        echo "  Instance: {$e->instance}\n";
    }
    
} catch (Exception $e) {
    // Network errors, JSON parsing errors, etc.
    echo "System Error: {$e->getMessage()}\n";
}
```

## Response Format

All responses follow the JSON-LD format with `application/ld+json` content type:

```php
[
    '@context' => '/contexts/Model',
    '@id' => '/models/123',
    '@type' => 'Model',
    'id' => 123,
    'name' => 'X5',
    'makeId' => 1,
    'make' => 'BMW',
    // ... other fields
]
```

Collection responses:

```php
[
    '@context' => '/contexts/Model',
    '@id' => '/models',
    '@type' => 'Collection',
    'member' => [
        ['id' => 1, 'name' => 'X5', ...],
        ['id' => 2, 'name' => 'X3', ...],
        // ...
    ],
    'totalItems' => 150,
    'view' => [
        '@id' => '/models?page=1',
        '@type' => 'PartialCollectionView',
        'first' => '/models?page=1',
        'last' => '/models?page=6',
        'next' => '/models?page=2'
    ]
]
```

## Authentication

Both headers are **required** for all requests:

```php
// These are set automatically by the client
Authorization: Bearer your-api-key-here
Referer: https://yourwebsite.com
```

## Best Practices

1. **Use `/trims/{id}/full`** instead of multiple separate calls
2. **Use `/equipments/{id}/full`** for complete equipment data
3. **Use `searchVehicles()`** for user-facing search functionality
4. **Cache responses** when appropriate (specifications, options rarely change)
5. **Use `getAllPages()`** for complete datasets
6. **Handle pagination** for large result sets
7. **Catch `Car2dbApiException`** for API-specific errors

## Testing

```php
<?php

require 'vendor/autoload.php';

use Car2db\Car2dbClient;

// Test API connection
$client = new Car2dbClient(
    apiKey: getenv('CAR2DB_API_KEY'),
    referer: getenv('CAR2DB_REFERER')
);

// Quick test
$types = $client->getTypes();
echo "✓ Connected! Found {$types['totalItems']} vehicle types\n";

// Search test
$results = $client->searchVehicles('Toyota Camry');
echo "✓ Search works! Found {$results['totalItems']} results\n";
```

## Links

- [Main Repository README](../README.md)
- [OpenAPI Specification](../openapi.json)
- [cURL Examples](../curl/README.md)
- [Python Client](../python/)
- [JavaScript Client](../javascript/)

## License

This example code is provided as-is for demonstration purposes.
