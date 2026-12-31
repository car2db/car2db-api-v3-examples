# Car2DB API v3 — Code Examples & SDK

[![API Version](https://img.shields.io/badge/API-v3-blue.svg)](https://v3.api.car2db.com)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A comprehensive collection of code examples, API clients, and integration guides for the [Car2DB API v3](https://v3.api.car2db.com). Car2DB provides detailed automotive data including vehicle specifications, equipment, options, and technical details for cars worldwide.

## Who is this for?

- **Automotive websites** — integrate car selection widgets and specification displays
- **Comparison tools** — build vehicle comparison features with detailed specs
- **Dealership platforms** — show accurate trim and equipment data
- **Mobile apps** — access structured car data via REST API
- **Data analysts** — explore automotive market data programmatically

## Quick Start

### 1. Get Your API Key

Sign up at [car2db.com](https://car2db.com) to receive your API key.

### 2. Choose Your Language

| Language | API Client | CLI Tool | Web Widget |
|----------|-----------|----------|------------|
| **Python** | [✓ car2db_client.py](python/) | [✓ CLI Search](python/) | — |
| **JavaScript/Node.js** | [✓ car2db-client.js](javascript/) | [✓ CLI Search](javascript/) | [✓ Web Widget](javascript/web-widget/) |
| **PHP** | [✓ Car2dbClient.php](php/) | [✓ CLI Search](php/) | — |
| **C#** | [✓ Car2dbClient.cs](csharp/) | [✓ CLI Search](csharp/) | — |
| **Go** | [✓ client.go](go/) | [✓ CLI Search](go/) | — |
| **cURL** | [✓ Examples](curl/) | — | — |
| **Postman** | [✓ Collection](postman/) | — | — |

### 3. Run Your First Request

**Using Python:**
```python
from car2db_client import Car2dbClient

client = Car2dbClient(
    api_key="your-api-key-here",
    referer="https://yourwebsite.com"
)

# Search for vehicles
results = client.search_vehicles("BMW X5")
for vehicle in results["member"]:
    print(f"{vehicle['make']} {vehicle['model']} — {vehicle['trim']}")
```

**Using cURL:**
```bash
curl -X GET "https://v3.api.car2db.com/search/vehicles?q=BMW+X5" \
  -H "Authorization: Bearer your-api-key-here" \
  -H "Referer: https://yourwebsite.com" \
  -H "Accept: application/ld+json"
```

## Required Headers

All API requests **must** include these headers:

| Header | Value | Description |
|--------|-------|-------------|
| `Authorization` | `Bearer <API_KEY>` | Your API authentication key |
| `Referer` | `https://yourwebsite.com` | Your website domain (required for security) |
| `Accept` | `application/ld+json` | Response format (JSON-LD) |

**Optional:**
- `Accept-Language: en` — specify language for localized content (en, de, fr, etc.)

## API Endpoints Overview

### Vehicle Hierarchy

```
Types (Car, Truck, SUV, etc.)
  └─ Makes (BMW, Toyota, etc.)
      └─ Models (X5, Camry, etc.)
          └─ Generations (E70, G05, etc.)
              └─ Series (xDrive40i, sDrive30i, etc.)
                  └─ Trims (Specific configurations)
                      └─ Equipments (Package variants)
```

### Key Endpoints

| Endpoint | Description | Example |
|----------|-------------|---------|
| `GET /search/vehicles` | **Search for vehicles** | `?q=BMW X5&yearFrom=2020` |
| `GET /trims/{id}/full` | **Get complete trim details** | Specs + equipments in one call |
| `GET /equipments/{id}/full` | **Get equipment with all options** | Complete option list |
| `GET /makes` | List all manufacturers | With type filtering |
| `GET /models` | List models | With make/type filtering |
| `GET /specifications` | List specification types | Engine, dimensions, etc. |
| `GET /options` | List option types | Safety, comfort, etc. |
| `GET /years/{year}` | Get available data for a year | Makes/models/trims for 2024 |

**All endpoints** support pagination via `?page=1&itemsPerPage=25`

### Response Structure

**Collections:**
```json
{
  "@context": "/contexts/Make",
  "@type": "Collection",
  "member": [
    { "@id": "/makes/1", "id": 1, "name": "BMW", ... }
  ],
  "totalItems": 150,
  "view": {
    "@id": "/makes?page=1",
    "first": "/makes?page=1",
    "last": "/makes?page=6",
    "next": "/makes?page=2"
  }
}
```

**Single Resource:**
```json
{
  "@context": "/contexts/Make",
  "@type": "Make",
  "@id": "/makes/1",
  "id": 1,
  "name": "BMW",
  "slug": "bmw",
  ...
}
```

**Error Response:**
```json
{
  "type": "/errors/authentication-error",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid or missing API key",
  "instance": "/makes"
}
```

## Examples & Resources

### API Clients (SDKs)

Ready-to-use client libraries with full type support:

- **[Python](python/)** — Type-hinted class using `requests`, with async support
- **[JavaScript/Node.js](javascript/)** — ES modules, native fetch
- **[PHP](php/)** — PSR-compliant client using Guzzle
- **[C#](csharp/)** — .NET 8+ with async/await and record DTOs
- **[Go](go/)** — Idiomatic Go client with proper error handling

Each client includes:
- ✓ All 26 API endpoints
- ✓ Automatic pagination helper
- ✓ Error handling with typed exceptions
- ✓ Request timeout configuration
- ✓ Header management (Authorization + Referer)

### CLI Tools

Interactive command-line tools demonstrating real-world usage:

- Search vehicles by query
- Display full specifications
- Browse equipments and options
- Pretty-printed tables and cards

Available for all 5 languages.

### Web Widget

[**JavaScript Widget**](javascript/web-widget/) — Cascading select widget for web integration:
- Year → Make → Model → Generation → Series → Trim → Equipment
- Real-time specification display
- Responsive, no-framework design
- Easy to embed in any website

### Postman Collection

[**Import ready collection**](postman/) with:
- All 26 endpoints organized by category
- Pre-configured environment variables
- Test scripts for automated validation
- "Quick Start Flow" example sequence

### cURL Examples

[**Complete cURL reference**](curl/) with copy-paste examples for:
- Every endpoint with real parameters
- Pagination and filtering examples
- Error handling demonstrations

## Full API Documentation

- **OpenAPI Spec:** [openapi.json](openapi.json)
- **Interactive Docs:** [https://v3.api.car2db.com/docs](https://v3.api.car2db.com/docs) _(coming soon)_
- **API Base URL:** `https://v3.api.car2db.com`
- **MCP server:** [car2db-api-v3-mcp](https://github.com/car2db/car2db-api-v3-mcp) for Claude, Cursor and VS Code
- **Database files:** [vehicle-database](https://github.com/car2db/vehicle-database), MySQL schema, SQL queries, sample data and current row counts

## Rate Limits

- **Default:** 100 requests per minute per API key
- **Burst:** Up to 20 requests per second
- Exceeded limits return `429 Too Many Requests` with `Retry-After` header

## Support

- **Issues:** [GitHub Issues](https://github.com/car2db/car2db-api-v3-examples/issues)
- **Email:** support@car2db.com
- **Website:** [car2db.com](https://car2db.com)

## Contributing

Contributions are welcome! If you'd like to add examples in other languages or improve existing ones:

1. Fork this repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

MIT License — see [LICENSE](LICENSE) file for details.

---

**Happy coding! 🚗💨**
