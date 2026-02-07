# Car2DB API v3 - Python Client

Python client library and CLI tool for the Car2DB API v3, providing comprehensive access to automotive data.

## Features

- ✅ Full Python 3.8+ support with type hints
- ✅ All 26 API endpoints implemented
- ✅ Custom exception handling (`Car2dbApiError`)
- ✅ Pagination helper methods
- ✅ Interactive CLI search tool
- ✅ Comprehensive documentation

## Requirements

- Python 3.8 or higher
- `requests` library

## Installation

```bash
pip install -r requirements.txt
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
python3 cliSearch.py "BMW X5"

# Interactive mode (prompts for query)
python3 cliSearch.py
```

### Features

- 🔍 Full-text vehicle search
- 📊 Formatted results table
- 🚗 Detailed vehicle specifications
- 🔧 Equipment and options explorer
- 💡 Interactive navigation

### Example Session

```
$ python3 cliSearch.py "BMW X5"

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

## API Client Library

Use the client in your own Python code:

```python
from car2db_client import Car2dbClient, Car2dbApiError

# Initialize the client
client = Car2dbClient(
    api_key='your-api-key-here',
    referer='https://yourwebsite.com'
)

try:
    # Search for vehicles
    results = client.search_vehicles('BMW X5')
    
    for vehicle in results['member']:
        print(f"{vehicle['make']} {vehicle['model']} - {vehicle['trim']}")
        print(f"Years: {vehicle['yearFrom']} - {vehicle['yearTo']}")
        print(f"Trim ID: {vehicle['trimId']}\n")
    
    # Get full trim details (recommended)
    trim_id = results['member'][0]['trimId']
    trim_full = client.get_trim_full(trim_id)
    
    print(f"Specifications: {len(trim_full['specifications'])}")
    print(f"Equipments: {len(trim_full['equipments'])}")
    
except Car2dbApiError as e:
    print(f"API Error [{e.status}]: {e.title}")
    print(f"Detail: {e.detail}")
except Exception as e:
    print(f"Error: {e}")
```

### Key Methods

#### Search
- `search_vehicles(query, type_id=None, year_from=None, year_to=None, page=1, items_per_page=25)` ⭐

#### Trims (Vehicle Configurations)
- `get_trims(series_id=None, model_id=None, type_id=None, page=1, items_per_page=25)`
- `get_trim(trim_id)`
- `get_trim_full(trim_id)` ⭐ **Recommended** - Complete vehicle info

#### Equipments (Equipment Packages)
- `get_equipments(trim_id=None, page=1, items_per_page=25)`
- `get_equipment(equipment_id)`
- `get_equipment_full(equipment_id)` ⭐ **Recommended** - Complete options

#### Hierarchy Navigation
- `get_types()` - Vehicle types (sedan, SUV, etc.)
- `get_makes(type_id=None)` - Manufacturers
- `get_models(make_id=None, type_id=None)` - Model lines
- `get_generations(model_id=None)` - Generation codes
- `get_series(model_id=None, generation_id=None)` - Series/variants

#### Specifications
- `get_specifications()` - Specification types
- `get_specification_values(trim_id=None, specification_id=None)` - Actual values

#### Options
- `get_options()` - Option types
- `get_option_values(equipment_id=None, option_id=None)` - Actual values

#### Years
- `get_year(year)` - Available makes/models/trims for a year

#### Pagination
- `get_all_pages(endpoint, params={})` - Fetch all pages automatically

### Complete Example

```python
from car2db_client import Car2dbClient
import os

# Initialize with environment variables
client = Car2dbClient(
    api_key=os.getenv('CAR2DB_API_KEY'),
    referer=os.getenv('CAR2DB_REFERER')
)

# 1. Search for vehicles
results = client.search_vehicles('Toyota Camry', year_from=2020)

# 2. Get first trim's full details
trim_id = results['member'][0]['trimId']
trim_full = client.get_trim_full(trim_id)

print(f"Vehicle: {trim_full['make']} {trim_full['model']} {trim_full['trim']}")
print(f"Years: {trim_full['yearFrom']}-{trim_full['yearTo']}")

# 3. Display key specifications
for spec in trim_full['specifications']:
    if spec['specification'] in ['Engine type', 'Max power', 'Displacement']:
        print(f"{spec['specification']}: {spec['value']} {spec['unit']}")

# 4. Get equipment options
if trim_full['equipments']:
    equipment_id = trim_full['equipments'][0]['id']
    equipment_full = client.get_equipment_full(equipment_id)
    
    print(f"\nEquipment: {equipment_full['name']}")
    print(f"Options: {len(equipment_full['options'])}")

# 5. Fetch all makes (pagination handled automatically)
all_makes = client.get_all_pages('/makes', {'itemsPerPage': 100})
print(f"\nTotal makes in database: {len(all_makes)}")
```

## Error Handling

```python
from car2db_client import Car2dbClient, Car2dbApiError

client = Car2dbClient(api_key='...', referer='...')

try:
    result = client.search_vehicles('BMW')
except Car2dbApiError as e:
    # API-specific errors (401, 404, 500, etc.)
    print(f"API Error [{e.status}]: {e.title}")
    print(f"Detail: {e.detail}")
    if e.instance:
        print(f"Instance: {e.instance}")
except Exception as e:
    # Network errors, connection issues, etc.
    print(f"System Error: {e}")
```

## Response Format

All responses follow JSON-LD format:

```python
{
    '@context': '/contexts/Model',
    '@id': '/models/123',
    '@type': 'Model',
    'id': 123,
    'name': 'X5',
    'makeId': 1,
    'make': 'BMW',
    # ... other fields
}
```

Collection responses include pagination:

```python
{
    '@context': '/contexts/Model',
    '@id': '/models',
    '@type': 'Collection',
    'member': [...],  # Array of items
    'totalItems': 150,
    'view': {
        '@id': '/models?page=1',
        '@type': 'PartialCollectionView',
        'first': '/models?page=1',
        'last': '/models?page=6',
        'next': '/models?page=2'  # null if last page
    }
}
```

## Best Practices

1. ✅ **Use `get_trim_full()`** instead of multiple separate calls
2. ✅ **Use `get_equipment_full()`** for complete equipment data
3. ✅ **Use `search_vehicles()`** for user-facing search functionality
4. ✅ **Cache responses** when appropriate (specifications rarely change)
5. ✅ **Use `get_all_pages()`** for complete datasets
6. ✅ **Handle `Car2dbApiError`** for API-specific errors
7. ✅ **Set timeouts** appropriately for your use case

## Testing

```bash
# Quick connection test
python3 -c "
from car2db_client import Car2dbClient
import os

client = Car2dbClient(
    api_key=os.getenv('CAR2DB_API_KEY'),
    referer=os.getenv('CAR2DB_REFERER')
)

types = client.get_types()
print(f'✓ Connected! Found {types[\"totalItems\"]} vehicle types')

results = client.search_vehicles('BMW X5')
print(f'✓ Search works! Found {results[\"totalItems\"]} results')
"
```

## Links

- [Main Repository README](../README.md)
- [OpenAPI Specification](../openapi.json)
- [cURL Examples](../curl/README.md)
- [JavaScript Client](../javascript/)
- [PHP Client](../php/)
- [C# Client](../csharp/)
- [Go Client](../go/)

## License

This example code is provided as-is for demonstration purposes.
