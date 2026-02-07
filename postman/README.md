# Car2DB API v3 — Postman Collection

Complete Postman collection for the Car2DB API v3 with all 26 endpoints, automated tests, and variable chaining.

## 📦 What's Included

- **Collection**: `Car2DB_API_v3.postman_collection.json` — All API endpoints with tests
- **Environment**: `Car2DB_API_v3.postman_environment.json` — Base URL and authentication variables

## 🚀 Quick Start

### 1. Import the Collection

#### Option A: Via Postman App
1. Open Postman
2. Click **Import** (top left)
3. Drag and drop `Car2DB_API_v3.postman_collection.json` into the import dialog
4. Click **Import**

#### Option B: Via URL
1. Copy this repository's raw collection URL
2. In Postman, click **Import** → **Link**
3. Paste the URL and click **Continue**

### 2. Import the Environment

1. Click **Import** again
2. Import `Car2DB_API_v3.postman_environment.json`
3. Select the "Car2DB API v3" environment from the dropdown (top right)

### 3. Configure Your API Key

1. Click the environment dropdown (top right)
2. Click the **eye icon** → **Edit**
3. Set the `api_key` value to your actual API key from [car2db.com](https://car2db.com)
4. (Optional) Update `referer` to your actual domain
5. Click **Save**

### 4. Test It Out

Run the **"Quick Start Flow"** folder to see a typical API usage sequence:

1. Select "Quick Start Flow" in the collection
2. Click **Run** (or right-click → **Run Folder**)
3. Click **Run Car2DB API v3**

This will:
- Get a list of makes
- Get models for the first make
- Get trims for the first model
- Get full trim details with specifications
- Get full equipment details with options

Each request automatically saves IDs to use in subsequent requests.

## 📋 Collection Structure

### Quick Start Flow (5 requests)
Demonstrates a typical integration workflow with automatic variable chaining.

### Resource Endpoints (26 requests organized by category)

- **Types** (2 requests) — Vehicle types (Car, SUV, Truck, etc.)
- **Makes** (2 requests) — Manufacturers/brands
- **Models** (2 requests) — Vehicle models
- **Generations** (2 requests) — Production cycles
- **Series** (2 requests) — Engine/transmission variants
- **Trims** (3 requests) — Specific configurations, including `/full` endpoint
- **Equipments** (3 requests) — Equipment packages, including `/full` endpoint
- **Specifications** (2 requests) — Specification types
- **Specification Values** (2 requests) — Actual spec values for trims
- **Options** (2 requests) — Option types/categories
- **Option Values** (2 requests) — Actual option values for equipments
- **Search** (1 request) — Full-text vehicle search
- **Years** (1 request) — Year-based data availability

## 🔑 Key Features

### Automatic Headers
The collection automatically adds required headers to every request:
- `Authorization: Bearer {{api_key}}`
- `Referer: {{referer}}`
- `Accept: application/ld+json`

### Response Validation
Every request includes test scripts that check:
- HTTP status code (200, 404, etc.)
- Response structure (`member` array for collections, `id` for single resources)
- Required fields presence
- Data types

### Variable Chaining
The Quick Start Flow automatically saves IDs from responses:
- Select a make → saves `makeId`
- Select a model → saves `modelId`
- Select a trim → saves `trimId`
- Select equipment → saves `equipmentId`

These variables are then used in subsequent requests, demonstrating a real-world integration flow.

## 🎯 Recommended Endpoints

For most integrations, you'll primarily use:

1. **`GET /search/vehicles`** — Search by query string
2. **`GET /trims/{id}/full`** — Get complete trim details (specs + equipments)
3. **`GET /equipments/{id}/full`** — Get complete equipment details (all options)

These three endpoints cover 90% of use cases. The `/full` endpoints aggregate data so you don't need multiple API calls.

## 📖 Examples

### Basic Usage

1. **Search for a vehicle**: Run "Search Vehicles" with `?q=BMW X5`
2. **Get full details**: Copy a `trimId` from results → Run "Get Trim Full"
3. **View options**: Copy an `equipmentId` → Run "Get Equipment Full"

### Cascading Selects (Widget Flow)

1. Run "Get Types" → pick a type (e.g., Car = 1)
2. Run "Get Makes" with `?typeId=1` → pick a make
3. Run "Get Models" with `?makeId=X` → pick a model
4. Run "Get Trims" with `?modelId=Y` → pick a trim
5. Run "Get Trim Full" with the trim ID → display specs
6. Pick an equipment → Run "Get Equipment Full" → display options

### Pagination

All collection endpoints support pagination:
```
?page=1&itemsPerPage=25
```

Response includes `view.next` and `view.previous` links for navigation.

## 🔍 Response Examples

### Collection Response
```json
{
  "@context": "/contexts/Make",
  "@type": "Collection",
  "member": [
    { "id": 1, "name": "BMW", ... },
    { "id": 2, "name": "Toyota", ... }
  ],
  "totalItems": 150,
  "view": {
    "@id": "/makes?page=1",
    "first": "/makes?page=1",
    "last": "/makes?page=6",
    "next": "/makes?page=2",
    "previous": null
  }
}
```

### Single Resource
```json
{
  "@context": "/contexts/Make",
  "@type": "Make",
  "@id": "/makes/1",
  "id": 1,
  "name": "BMW",
  "slug": "bmw",
  "country": "Germany"
}
```

### Error Response
```json
{
  "type": "/errors/authentication-error",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid or missing API key",
  "instance": "/makes"
}
```

## 🛠 Troubleshooting

### 401 Unauthorized
- Check that your `api_key` is set correctly in the environment
- Verify the key is valid at [car2db.com](https://car2db.com)
- Make sure you've selected the "Car2DB API v3" environment

### 403 Forbidden / Referer Error
- Update the `referer` variable to match your registered domain
- The Referer header is required for all requests

### 429 Too Many Requests
- You've exceeded rate limits (100 req/min)
- Check the `Retry-After` header for wait time
- Consider adding delays between requests in Runner

### Variables Not Working
- Make sure you've run the Quick Start Flow in sequence
- Check that collection variables are being set (open Console: View → Show Postman Console)
- Manually set `makeId`, `modelId`, etc. in collection variables if needed

## 📚 Additional Resources

- **OpenAPI Spec**: See `openapi.json` in repo root
- **Code Examples**: Check language-specific folders (Python, JS, PHP, C#, Go)
- **CLI Tools**: Try the interactive CLI search apps in each language folder
- **Web Widget**: JavaScript widget in `javascript/web-widget/`

## 💬 Support

- **GitHub Issues**: [car2db/car2db-api-v3-examples](https://github.com/car2db/car2db-api-v3-examples/issues)
- **Email**: support@car2db.com
- **Website**: [car2db.com](https://car2db.com)

---

**Happy testing! 🚗💨**
