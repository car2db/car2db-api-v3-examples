# Car2DB API v3 - JavaScript/Node.js Client

JavaScript/Node.js client library and CLI tool for the Car2DB API v3, providing comprehensive access to automotive data.

## Features

- ✅ ES6+ modules (ESM)
- ✅ Node.js 18+ native `fetch` API
- ✅ All 26 API endpoints implemented
- ✅ Async/await pattern throughout
- ✅ Custom error handling (`Car2dbApiError`)
- ✅ Pagination helper methods
- ✅ Interactive CLI search tool
- ✅ Zero external dependencies

## Requirements

- Node.js 18.0.0 or higher (for native `fetch` support)

## Installation

```bash
npm install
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
node cliSearch.js "BMW X5"

# Interactive mode (prompts for query)
node cliSearch.js
```

### Features

- 🔍 Full-text vehicle search
- 📊 Formatted results table
- 🚗 Detailed vehicle specifications
- 🔧 Equipment and options explorer
- 💡 Interactive navigation

### Example Session

```
$ node cliSearch.js "BMW X5"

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

Use the client in your own JavaScript/Node.js code:

```javascript
import Car2dbClient from './car2db-client.js';

// Initialize the client
const client = new Car2dbClient({
    apiKey: 'your-api-key-here',
    referer: 'https://yourwebsite.com'
});

try {
    // Search for vehicles
    const results = await client.searchVehicles('BMW X5');
    
    for (const vehicle of results.member) {
        console.log(`${vehicle.make} ${vehicle.model} - ${vehicle.trim}`);
        console.log(`Years: ${vehicle.yearFrom} - ${vehicle.yearTo}`);
        console.log(`Trim ID: ${vehicle.trimId}\n`);
    }
    
    // Get full trim details (recommended)
    const trimId = results.member[0].trimId;
    const trimFull = await client.getTrimFull(trimId);
    
    console.log(`Specifications: ${trimFull.specifications.length}`);
    console.log(`Equipments: ${trimFull.equipments.length}`);
    
} catch (error) {
    if (error.name === 'Car2dbApiError') {
        console.error(`API Error [${error.status}]: ${error.title}`);
        console.error(`Detail: ${error.detail}`);
    } else {
        console.error(`Error: ${error.message}`);
    }
}
```

### Key Methods

All methods are async and return Promises.

#### Search
- `searchVehicles(query, typeId, yearFrom, yearTo, page, itemsPerPage)` ⭐

#### Trims (Vehicle Configurations)
- `getTrims(seriesId, modelId, typeId, page, itemsPerPage)`
- `getTrim(trimId)`
- `getTrimFull(trimId)` ⭐ **Recommended** - Complete vehicle info

#### Equipments (Equipment Packages)
- `getEquipments(trimId, page, itemsPerPage)`
- `getEquipment(equipmentId)`
- `getEquipmentFull(equipmentId)` ⭐ **Recommended** - Complete options

#### Hierarchy Navigation
- `getTypes()` - Vehicle types (sedan, SUV, etc.)
- `getMakes(typeId)` - Manufacturers
- `getModels(makeId, typeId)` - Model lines
- `getGenerations(modelId)` - Generation codes
- `getSeries(modelId, generationId)` - Series/variants

#### Specifications
- `getSpecifications()` - Specification types
- `getSpecificationValues(trimId, specificationId)` - Actual values

#### Options
- `getOptions()` - Option types
- `getOptionValues(equipmentId, optionId)` - Actual values

#### Years
- `getYear(year)` - Available makes/models/trims for a year

#### Pagination
- `getAllPages(endpoint, params)` - Fetch all pages automatically

### Complete Example

```javascript
import Car2dbClient from './car2db-client.js';

// Initialize with environment variables
const client = new Car2dbClient({
    apiKey: process.env.CAR2DB_API_KEY,
    referer: process.env.CAR2DB_REFERER
});

// 1. Search for vehicles
const results = await client.searchVehicles('Toyota Camry', null, 2020);

// 2. Get first trim's full details
const trimId = results.member[0].trimId;
const trimFull = await client.getTrimFull(trimId);

console.log(`Vehicle: ${trimFull.make} ${trimFull.model} ${trimFull.trim}`);
console.log(`Years: ${trimFull.yearFrom}-${trimFull.yearTo}`);

// 3. Display key specifications
const keySpecs = ['Engine type', 'Max power', 'Displacement'];
for (const spec of trimFull.specifications) {
    if (keySpecs.includes(spec.specification)) {
        console.log(`${spec.specification}: ${spec.value} ${spec.unit}`);
    }
}

// 4. Get equipment options
if (trimFull.equipments.length > 0) {
    const equipmentId = trimFull.equipments[0].id;
    const equipmentFull = await client.getEquipmentFull(equipmentId);
    
    console.log(`\nEquipment: ${equipmentFull.name}`);
    console.log(`Options: ${equipmentFull.options.length}`);
}

// 5. Fetch all makes (pagination handled automatically)
const allMakes = await client.getAllPages('/makes', { itemsPerPage: 100 });
console.log(`\nTotal makes in database: ${allMakes.length}`);
```

## Error Handling

```javascript
import Car2dbClient from './car2db-client.js';

const client = new Car2dbClient({
    apiKey: '...',
    referer: '...'
});

try {
    const result = await client.searchVehicles('BMW');
} catch (error) {
    if (error.name === 'Car2dbApiError') {
        // API-specific errors (401, 404, 500, etc.)
        console.error(`API Error [${error.status}]: ${error.title}`);
        console.error(`Detail: ${error.detail}`);
        if (error.instance) {
            console.error(`Instance: ${error.instance}`);
        }
    } else {
        // Network errors, connection issues, etc.
        console.error(`System Error: ${error.message}`);
    }
}
```

## Response Format

All responses follow JSON-LD format:

```javascript
{
    '@context': '/contexts/Model',
    '@id': '/models/123',
    '@type': 'Model',
    id: 123,
    name: 'X5',
    makeId: 1,
    make: 'BMW',
    // ... other fields
}
```

Collection responses include pagination:

```javascript
{
    '@context': '/contexts/Model',
    '@id': '/models',
    '@type': 'Collection',
    member: [...],  // Array of items
    totalItems: 150,
    view: {
        '@id': '/models?page=1',
        '@type': 'PartialCollectionView',
        first: '/models?page=1',
        last: '/models?page=6',
        next: '/models?page=2'  // null if last page
    }
}
```

## Best Practices

1. ✅ **Use `getTrimFull()`** instead of multiple separate calls
2. ✅ **Use `getEquipmentFull()`** for complete equipment data
3. ✅ **Use `searchVehicles()`** for user-facing search functionality
4. ✅ **Cache responses** when appropriate (specifications rarely change)
5. ✅ **Use `getAllPages()`** for complete datasets
6. ✅ **Handle errors** with try/catch and check `error.name`
7. ✅ **Set timeouts** appropriately for your use case

## Testing

```bash
# Quick connection test
node -e "
import Car2dbClient from './car2db-client.js';

const client = new Car2dbClient({
    apiKey: process.env.CAR2DB_API_KEY,
    referer: process.env.CAR2DB_REFERER
});

const types = await client.getTypes();
console.log(\`✓ Connected! Found \${types.totalItems} vehicle types\`);

const results = await client.searchVehicles('BMW X5');
console.log(\`✓ Search works! Found \${results.totalItems} results\`);
"
```

## Browser Usage

The client can also be used in modern browsers:

```html
<script type="module">
    import Car2dbClient from './car2db-client.js';
    
    const client = new Car2dbClient({
        apiKey: 'your-api-key',
        referer: window.location.origin
    });
    
    const results = await client.searchVehicles('BMW X5');
    console.log(results);
</script>
```

**Note:** For browser usage, ensure CORS is properly configured on the API server.

## Web Widget

Interactive browser-based vehicle explorer demonstrating the full API capabilities with a cascading selection interface.

### Location

```
javascript/web-widget/
├── index.html   # Main HTML structure
├── app.js       # Application logic (uses car2db-client.js)
└── style.css    # Modern clean styling
```

### Features

- 🚀 Zero-dependency browser application
- 🔑 API key configuration in the interface
- 🔀 Cascading dropdown selectors (Year → Make → Model → Generation → Series → Trim)
- 📊 Detailed specifications display (grouped by category)
- 🔧 Equipment options explorer
- 💫 Loading indicators and error handling
- 📱 Fully responsive design

### How to Use

#### 1. Open in Browser

```bash
cd javascript/web-widget
open index.html
# Or use a local server for better experience:
python3 -m http.server 8000
# Then visit http://localhost:8000
```

#### 2. Configure API Access

- Enter your API key in the "API Key" field
- Enter your website URL in the "Referer" field (e.g., `https://yourwebsite.com`)
- Click "Save Configuration"

#### 3. Explore Vehicles

1. **Select Year** - Choose from 2000-2025
2. **Select Make** - Choose manufacturer (e.g., BMW, Toyota)
3. **Select Model** - Choose model line (e.g., X5, Camry)
4. **Select Generation** - Choose generation code
5. **Select Series** - Choose series/variant
6. **Select Trim** - Choose specific trim level

The widget will automatically:
- Load next dropdown options when previous selection changes
- Display complete vehicle specifications grouped by category
- Show available equipment packages
- Allow exploring detailed equipment options

#### 4. View Details

**Specifications Section:**
- Key specs displayed in cards (Engine, Power, Transmission, etc.)
- Complete specifications grouped by categories:
  - Engine & Performance
  - Dimensions & Weight  
  - Fuel Consumption
  - Technical Data
  - Other specifications

**Equipment Options:**
- Select equipment package from dropdown
- View all options grouped by category:
  - Safety & Security
  - Comfort & Convenience
  - Interior
  - Exterior
  - Technology
  - Other options

### Embedding in Your Site

To integrate the widget into your own website:

1. **Copy the files:**
```bash
cp -r javascript/web-widget your-project/
cp javascript/car2db-client.js your-project/web-widget/
```

2. **Include in your HTML:**
```html
<!DOCTYPE html>
<html>
<head>
    <link rel="stylesheet" href="web-widget/style.css">
</head>
<body>
    <div id="widget-container">
        <!-- Widget content -->
    </div>
    <script type="module" src="web-widget/app.js"></script>
</body>
</html>
```

3. **Customize styling:**
Edit `style.css` to match your site's theme. The widget uses CSS custom properties (variables) for easy theming:
```css
:root {
    --primary-color: #2563eb;
    --primary-hover: #1d4ed8;
    --text-color: #1f2937;
    /* Customize colors here */
}
```

### CORS Requirements

Since the widget makes API requests from the browser:

1. **Production:** The Car2DB API should be configured to allow requests from your domain
2. **Development:** You may need to run a local proxy server or use browser extensions to bypass CORS during testing
3. **Testing:** Use the provided test API key which has less restrictive CORS settings

### Customization Options

**Modify year range** in `app.js`:
```javascript
// Change the available year range
for (let year = 1990; year <= 2025; year++) {
    // ...
}
```

**Change default selections:**
```javascript
// Pre-select specific values on load
elements.apiKey.value = 'your-test-key';
elements.referer.value = window.location.origin;
```

**Add custom filters:**
```javascript
// Filter makes by specific criteria
const filteredMakes = makes.member.filter(make => {
    return make.name.startsWith('B'); // Only show makes starting with B
});
```

**Customize display format:**
Modify the `displaySpecs()` and `displayOptions()` functions in `app.js` to change how data is presented.

### Example Screenshot Flow

```
┌──────────────────────────────────────────────┐
│ Car2DB API v3 - Web Explorer                 │
├──────────────────────────────────────────────┤
│ API Configuration                            │
│ [API Key: ••••••••••]  [Referer: example.com]│
│                                     [Save]   │
├──────────────────────────────────────────────┤
│ Select Vehicle                               │
│ [Year: 2023 ▼] [Make: BMW ▼] [Model: X5 ▼] │
│ [Generation: G05 ▼] [Series: ▼] [Trim: ▼]   │
├──────────────────────────────────────────────┤
│ BMW X5 (G05) xDrive40i 3.0 AT               │
│ Years: 2018 — 2023                           │
│                                              │
│ ┌─────────────┐ ┌─────────────┐            │
│ │ Engine Type │ │ Max Power   │            │
│ │ Petrol      │ │ 340 hp      │            │
│ └─────────────┘ └─────────────┘            │
│                                              │
│ All Specifications                           │
│ ▸ Engine & Performance (12 specs)           │
│ ▸ Dimensions & Weight (8 specs)             │
│                                              │
│ Equipment: [Standard Equipment ▼]           │
│ ✓ ABS                                        │
│ ✓ Airbags (8)                               │
│ ✓ Leather seats                             │
└──────────────────────────────────────────────┘
```

### Technical Details

**Architecture:**
- `index.html` - Semantic HTML5 structure
- `app.js` - ES6 modules, async/await, imports `Car2dbClient`
- `style.css` - Modern CSS3 with flexbox/grid, custom properties

**Browser Compatibility:**
- Chrome 90+
- Firefox 88+  
- Safari 15+
- Edge 90+

Requires ES6 modules, async/await, and fetch API support.

**Performance:**
- API responses are cached in memory during session
- Subsequent selections reuse cached data where possible
- Loading indicators prevent duplicate requests

## Links

- [Main Repository README](../README.md)
- [OpenAPI Specification](../openapi.json)
- [cURL Examples](../curl/README.md)
- [Python Client](../python/)
- [PHP Client](../php/)
- [C# Client](../csharp/)
- [Go Client](../go/)

## License

This example code is provided as-is for demonstration purposes.
