# Car2DB API v3 — cURL Examples

Complete reference of all API endpoints with ready-to-copy cURL examples.

## 🔧 Setup

Set these variables in your terminal:

```bash
export API_KEY="your-api-key-here"
export BASE_URL="https://v3.api.car2db.com"
export REFERER="https://yourwebsite.com"
```

Or use them inline in each request.

---

## 📋 Table of Contents

- [Types](#types) (2 endpoints)
- [Makes](#makes) (2 endpoints)
- [Models](#models) (2 endpoints)
- [Generations](#generations) (2 endpoints)
- [Series](#series) (2 endpoints)
- [Trims](#trims) (3 endpoints)
- [Equipments](#equipments) (3 endpoints)
- [Specifications](#specifications) (2 endpoints)
- [Specification Values](#specification-values) (2 endpoints)
- [Options](#options) (2 endpoints)
- [Option Values](#option-values) (2 endpoints)
- [Search](#search) (1 endpoint)
- [Years](#years) (1 endpoint)
- [Pagination](#pagination)
- [Error Handling](#error-handling)

---

## Types

Vehicle type management (Car, SUV, Truck, Van, etc.)

### Get All Types

```bash
curl -X GET "${BASE_URL}/types?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Type",
  "@type": "Collection",
  "member": [
    {
      "@id": "/types/1",
      "id": 1,
      "name": "Car",
      "slug": "car"
    },
    {
      "@id": "/types/2",
      "id": 2,
      "name": "SUV",
      "slug": "suv"
    }
  ],
  "totalItems": 8,
  "view": {
    "@id": "/types?page=1",
    "first": "/types?page=1",
    "last": "/types?page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Type by ID

```bash
curl -X GET "${BASE_URL}/types/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Type",
  "@type": "Type",
  "@id": "/types/1",
  "id": 1,
  "name": "Car",
  "slug": "car"
}
```

---

## Makes

Vehicle manufacturer/brand management

### Get All Makes

```bash
curl -X GET "${BASE_URL}/makes?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Makes by Type

Filter makes by vehicle type (e.g., only Car manufacturers):

```bash
curl -X GET "${BASE_URL}/makes?typeId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Make",
  "@type": "Collection",
  "member": [
    {
      "@id": "/makes/1",
      "id": 1,
      "name": "BMW",
      "slug": "bmw",
      "country": "Germany",
      "logo": null
    },
    {
      "@id": "/makes/2",
      "id": 2,
      "name": "Toyota",
      "slug": "toyota",
      "country": "Japan",
      "logo": null
    }
  ],
  "totalItems": 150,
  "view": {
    "@id": "/makes?typeId=1&page=1",
    "first": "/makes?typeId=1&page=1",
    "last": "/makes?typeId=1&page=6",
    "next": "/makes?typeId=1&page=2",
    "previous": null
  }
}
```

### Get Make by ID

```bash
curl -X GET "${BASE_URL}/makes/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Make",
  "@type": "Make",
  "@id": "/makes/1",
  "id": 1,
  "name": "BMW",
  "slug": "bmw",
  "country": "Germany",
  "logo": null
}
```

---

## Models

Vehicle model management

### Get All Models

```bash
curl -X GET "${BASE_URL}/models?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Models by Make

Filter models by make (e.g., BMW models):

```bash
curl -X GET "${BASE_URL}/models?makeId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Model",
  "@type": "Collection",
  "member": [
    {
      "@id": "/models/1",
      "id": 1,
      "name": "X5",
      "slug": "x5",
      "make": {
        "@id": "/makes/1",
        "id": 1,
        "name": "BMW"
      },
      "type": {
        "@id": "/types/2",
        "id": 2,
        "name": "SUV"
      },
      "yearFrom": 1999,
      "yearTo": null
    }
  ],
  "totalItems": 42,
  "view": {
    "@id": "/models?makeId=1&page=1",
    "first": "/models?makeId=1&page=1",
    "last": "/models?makeId=1&page=2",
    "next": "/models?makeId=1&page=2",
    "previous": null
  }
}
```

### Get Model by ID

```bash
curl -X GET "${BASE_URL}/models/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Generations

Vehicle generation (production cycle) management

### Get All Generations

```bash
curl -X GET "${BASE_URL}/generations?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Generations by Model

Filter generations by model:

```bash
curl -X GET "${BASE_URL}/generations?modelId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Generation",
  "@type": "Collection",
  "member": [
    {
      "@id": "/generations/1",
      "id": 1,
      "name": "G05",
      "romanNumber": "IV",
      "yearFrom": 2018,
      "yearTo": 2023,
      "model": {
        "@id": "/models/1",
        "id": 1,
        "name": "X5"
      }
    },
    {
      "@id": "/generations/2",
      "id": 2,
      "name": "F15",
      "romanNumber": "III",
      "yearFrom": 2013,
      "yearTo": 2018,
      "model": {
        "@id": "/models/1",
        "id": 1,
        "name": "X5"
      }
    }
  ],
  "totalItems": 4,
  "view": {
    "@id": "/generations?modelId=1&page=1",
    "first": "/generations?modelId=1&page=1",
    "last": "/generations?modelId=1&page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Generation by ID

```bash
curl -X GET "${BASE_URL}/generations/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Series

Vehicle series (engine/transmission variants within a generation)

### Get All Series

```bash
curl -X GET "${BASE_URL}/series?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Series by Model

Filter series by model:

```bash
curl -X GET "${BASE_URL}/series?modelId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Series by Generation

Filter series by generation:

```bash
curl -X GET "${BASE_URL}/series?generationId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Series",
  "@type": "Collection",
  "member": [
    {
      "@id": "/series/1",
      "id": 1,
      "name": "xDrive40i 3.0 AT (340 hp)",
      "slug": "xdrive40i-3-0-at-340-hp",
      "generation": {
        "@id": "/generations/1",
        "id": 1,
        "name": "G05"
      }
    }
  ],
  "totalItems": 12,
  "view": {
    "@id": "/series?generationId=1&page=1",
    "first": "/series?generationId=1&page=1",
    "last": "/series?generationId=1&page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Series by ID

```bash
curl -X GET "${BASE_URL}/series/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Trims

Vehicle trim (specific configuration) management

### Get All Trims

```bash
curl -X GET "${BASE_URL}/trims?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Trims by Series

Filter trims by series:

```bash
curl -X GET "${BASE_URL}/trims?seriesId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Trims by Model

Filter trims by model (useful for direct model → trims selection):

```bash
curl -X GET "${BASE_URL}/trims?modelId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Trim",
  "@type": "Collection",
  "member": [
    {
      "@id": "/trims/1",
      "id": 1,
      "name": "xDrive40i 3.0 AT",
      "slug": "xdrive40i-3-0-at",
      "yearFrom": 2018,
      "yearTo": 2023,
      "series": {
        "@id": "/series/1",
        "id": 1,
        "name": "xDrive40i 3.0 AT (340 hp)"
      }
    }
  ],
  "totalItems": 8,
  "view": {
    "@id": "/trims?seriesId=1&page=1",
    "first": "/trims?seriesId=1&page=1",
    "last": "/trims?seriesId=1&page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Trim by ID

```bash
curl -X GET "${BASE_URL}/trims/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Trim Full (⭐ KEY ENDPOINT)

**This is the recommended way to get complete vehicle information.**

Get trim with all specifications and available equipments in a single call:

```bash
curl -X GET "${BASE_URL}/trims/1/full" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/TrimFull",
  "@type": "TrimFull",
  "@id": "/trims/1/full",
  "id": 1,
  "name": "xDrive40i 3.0 AT",
  "slug": "xdrive40i-3-0-at",
  "yearFrom": 2018,
  "yearTo": 2023,
  "series": {
    "id": 1,
    "name": "xDrive40i 3.0 AT (340 hp)",
    "generation": {
      "id": 1,
      "name": "G05",
      "romanNumber": "IV",
      "model": {
        "id": 1,
        "name": "X5",
        "make": {
          "id": 1,
          "name": "BMW"
        }
      }
    }
  },
  "specifications": [
    {
      "@id": "/specification_values/1",
      "id": 1,
      "value": "2998",
      "specification": {
        "id": 1,
        "name": "Engine displacement",
        "category": "Engine & Performance",
        "unit": "cm³"
      }
    },
    {
      "id": 2,
      "value": "340",
      "specification": {
        "id": 2,
        "name": "Max power",
        "category": "Engine & Performance",
        "unit": "hp"
      }
    }
  ],
  "equipments": [
    {
      "@id": "/equipments/1",
      "id": 1,
      "name": "xDrive40i xLine",
      "year": 2020
    },
    {
      "id": 2,
      "name": "xDrive40i M Sport",
      "year": 2020
    }
  ]
}
```

---

## Equipments

Equipment package management

### Get All Equipments

```bash
curl -X GET "${BASE_URL}/equipments?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Equipments by Trim

Filter equipments by trim:

```bash
curl -X GET "${BASE_URL}/equipments?trimId=1&page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Equipment",
  "@type": "Collection",
  "member": [
    {
      "@id": "/equipments/1",
      "id": 1,
      "name": "xDrive40i xLine",
      "slug": "xdrive40i-xline",
      "year": 2020,
      "trim": {
        "@id": "/trims/1",
        "id": 1,
        "name": "xDrive40i 3.0 AT"
      }
    }
  ],
  "totalItems": 3,
  "view": {
    "@id": "/equipments?trimId=1&page=1",
    "first": "/equipments?trimId=1&page=1",
    "last": "/equipments?trimId=1&page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Equipment by ID

```bash
curl -X GET "${BASE_URL}/equipments/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Equipment Full (⭐ KEY ENDPOINT)

**This is the recommended way to get complete equipment information with all options.**

```bash
curl -X GET "${BASE_URL}/equipments/1/full" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/EquipmentFull",
  "@type": "EquipmentFull",
  "@id": "/equipments/1/full",
  "id": 1,
  "name": "xDrive40i xLine",
  "slug": "xdrive40i-xline",
  "year": 2020,
  "trim": {
    "id": 1,
    "name": "xDrive40i 3.0 AT"
  },
  "optionValues": [
    {
      "@id": "/option_values/1",
      "id": 1,
      "value": "Yes",
      "option": {
        "id": 1,
        "name": "ABS",
        "category": "Safety"
      }
    },
    {
      "id": 2,
      "value": "Yes",
      "option": {
        "id": 2,
        "name": "ESP",
        "category": "Safety"
      }
    },
    {
      "id": 3,
      "value": "8",
      "option": {
        "id": 3,
        "name": "Airbags",
        "category": "Safety"
      }
    }
  ]
}
```

---

## Specifications

Specification type management (categories like "Engine displacement", "Max power", etc.)

### Get All Specifications

```bash
curl -X GET "${BASE_URL}/specifications?page=1&itemsPerPage=50" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Specification",
  "@type": "Collection",
  "member": [
    {
      "@id": "/specifications/1",
      "id": 1,
      "name": "Engine displacement",
      "slug": "engine-displacement",
      "category": "Engine & Performance",
      "unit": "cm³"
    },
    {
      "id": 2,
      "name": "Max power",
      "slug": "max-power",
      "category": "Engine & Performance",
      "unit": "hp"
    }
  ],
  "totalItems": 85,
  "view": {
    "@id": "/specifications?page=1",
    "first": "/specifications?page=1",
    "last": "/specifications?page=2",
    "next": "/specifications?page=2",
    "previous": null
  }
}
```

### Get Specification by ID

```bash
curl -X GET "${BASE_URL}/specifications/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Specification Values

Actual specification values for specific trims

### Get All Specification Values

```bash
curl -X GET "${BASE_URL}/specification_values?page=1&itemsPerPage=50" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Specification Values by Trim

Filter specification values by trim (get all specs for a specific vehicle):

```bash
curl -X GET "${BASE_URL}/specification_values?trimId=1&page=1&itemsPerPage=100" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Specification Values by Specification Type

Filter by specification type (e.g., get "Engine displacement" for all trims):

```bash
curl -X GET "${BASE_URL}/specification_values?specificationId=1&page=1&itemsPerPage=50" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/SpecificationValue",
  "@type": "Collection",
  "member": [
    {
      "@id": "/specification_values/1",
      "id": 1,
      "value": "2998",
      "specification": {
        "@id": "/specifications/1",
        "id": 1,
        "name": "Engine displacement",
        "unit": "cm³"
      },
      "trim": {
        "@id": "/trims/1",
        "id": 1,
        "name": "xDrive40i 3.0 AT"
      }
    }
  ],
  "totalItems": 54,
  "view": {
    "@id": "/specification_values?trimId=1&page=1",
    "first": "/specification_values?trimId=1&page=1",
    "last": "/specification_values?trimId=1&page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Specification Value by ID

```bash
curl -X GET "${BASE_URL}/specification_values/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Options

Option type management (categories like "ABS", "Airbags", "Climate control", etc.)

### Get All Options

```bash
curl -X GET "${BASE_URL}/options?page=1&itemsPerPage=50" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Option",
  "@type": "Collection",
  "member": [
    {
      "@id": "/options/1",
      "id": 1,
      "name": "ABS",
      "slug": "abs",
      "category": "Safety"
    },
    {
      "id": 2,
      "name": "ESP",
      "slug": "esp",
      "category": "Safety"
    },
    {
      "id": 3,
      "name": "Climate control",
      "slug": "climate-control",
      "category": "Comfort"
    }
  ],
  "totalItems": 120,
  "view": {
    "@id": "/options?page=1",
    "first": "/options?page=1",
    "last": "/options?page=3",
    "next": "/options?page=2",
    "previous": null
  }
}
```

### Get Option by ID

```bash
curl -X GET "${BASE_URL}/options/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Option Values

Actual option values for specific equipments

### Get All Option Values

```bash
curl -X GET "${BASE_URL}/option_values?page=1&itemsPerPage=50" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Option Values by Equipment

Filter option values by equipment (get all options for a specific equipment package):

```bash
curl -X GET "${BASE_URL}/option_values?equipmentId=1&page=1&itemsPerPage=100" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Get Option Values by Option Type

Filter by option type (e.g., see which equipments have "ABS"):

```bash
curl -X GET "${BASE_URL}/option_values?optionId=1&page=1&itemsPerPage=50" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/OptionValue",
  "@type": "Collection",
  "member": [
    {
      "@id": "/option_values/1",
      "id": 1,
      "value": "Yes",
      "option": {
        "@id": "/options/1",
        "id": 1,
        "name": "ABS",
        "category": "Safety"
      },
      "equipment": {
        "@id": "/equipments/1",
        "id": 1,
        "name": "xDrive40i xLine"
      }
    }
  ],
  "totalItems": 78,
  "view": {
    "@id": "/option_values?equipmentId=1&page=1",
    "first": "/option_values?equipmentId=1&page=1",
    "last": "/option_values?equipmentId=1&page=1",
    "next": null,
    "previous": null
  }
}
```

### Get Option Value by ID

```bash
curl -X GET "${BASE_URL}/option_values/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

---

## Search

Full-text vehicle search (⭐ KEY ENDPOINT)

### Search Vehicles

Search across makes, models, and trims:

```bash
curl -X GET "${BASE_URL}/search/vehicles?q=BMW+X5" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Search with Year Filter

```bash
curl -X GET "${BASE_URL}/search/vehicles?q=BMW+X5&yearFrom=2018&yearTo=2024" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### Search with Type Filter

```bash
curl -X GET "${BASE_URL}/search/vehicles?q=Toyota&typeId=2&yearFrom=2020" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/VehicleSearchResult",
  "@type": "Collection",
  "member": [
    {
      "@id": "/search/vehicles?q=BMW+X5",
      "@type": "VehicleSearchResult",
      "make": "BMW",
      "model": "X5",
      "generation": "G05 (IV)",
      "trim": "xDrive40i 3.0 AT (340 hp)",
      "trimId": 1,
      "yearFrom": 2018,
      "yearTo": 2023
    },
    {
      "make": "BMW",
      "model": "X5",
      "generation": "G05 (IV)",
      "trim": "xDrive30d 3.0 AT (265 hp)",
      "trimId": 2,
      "yearFrom": 2018,
      "yearTo": 2023
    }
  ],
  "totalItems": 12,
  "view": {
    "@id": "/search/vehicles?q=BMW+X5&page=1",
    "first": "/search/vehicles?q=BMW+X5&page=1",
    "last": "/search/vehicles?q=BMW+X5&page=1",
    "next": null,
    "previous": null
  }
}
```

**💡 Tip:** After getting search results, use `trimId` with `/trims/{id}/full` endpoint to get complete vehicle details.

---

## Years

Get available data for a specific production year

### Get Year Data

```bash
curl -X GET "${BASE_URL}/years/2024" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "@context": "/contexts/Year",
  "@type": "Year",
  "@id": "/years/2024",
  "year": 2024,
  "makeIds": [1, 2, 3, 5, 8, 10, 15, 18, 20],
  "modelIds": [1, 5, 8, 12, 15, 20, 25, 30],
  "trimIds": [10, 15, 20, 25, 30, 35, 40, 45, 50]
}
```

**Use case:** When user selects a year first, use these IDs to filter makes/models/trims in cascading selects.

---

## Pagination

All collection endpoints support pagination:

```bash
# First page with 25 items
curl -X GET "${BASE_URL}/makes?page=1&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"

# Second page
curl -X GET "${BASE_URL}/makes?page=2&itemsPerPage=25" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"

# Larger page size (max 100)
curl -X GET "${BASE_URL}/makes?page=1&itemsPerPage=100" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response navigation:**
```json
{
  "view": {
    "@id": "/makes?page=2",
    "first": "/makes?page=1",
    "last": "/makes?page=6",
    "next": "/makes?page=3",
    "previous": "/makes?page=1"
  }
}
```

Use `view.next` to iterate through all pages programmatically.

---

## Error Handling

### 401 Unauthorized

Invalid or missing API key:

```bash
curl -X GET "${BASE_URL}/makes" \
  -H "Authorization: Bearer invalid-key" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "type": "/errors/authentication-error",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid or missing API key",
  "instance": "/makes"
}
```

### 404 Not Found

Resource doesn't exist:

```bash
curl -X GET "${BASE_URL}/makes/99999" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "type": "/errors/not-found",
  "title": "Not Found",
  "status": 404,
  "detail": "Make with ID 99999 not found",
  "instance": "/makes/99999"
}
```

### 429 Too Many Requests

Rate limit exceeded:

```bash
# After making 100+ requests per minute
curl -X GET "${BASE_URL}/makes" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

**Response:**
```json
{
  "type": "/errors/rate-limit-exceeded",
  "title": "Too Many Requests",
  "status": 429,
  "detail": "Rate limit exceeded. Maximum 100 requests per minute.",
  "instance": "/makes"
}
```

**Response Header:**
```
Retry-After: 60
```

Wait for the number of seconds specified in `Retry-After` header before retrying.

---

## 💡 Tips & Best Practices

### Efficient Data Fetching

**❌ Don't do this:**
```bash
# Multiple separate calls
curl "${BASE_URL}/trims/1" ...
curl "${BASE_URL}/specification_values?trimId=1" ...
curl "${BASE_URL}/equipments?trimId=1" ...
```

**✅ Do this instead:**
```bash
# Single call with all data
curl "${BASE_URL}/trims/1/full" ...
```

### URL Encoding

Always URL-encode query parameters:

```bash
# Correct
curl "${BASE_URL}/search/vehicles?q=BMW+X5"
curl "${BASE_URL}/search/vehicles?q=BMW%20X5"

# Wrong
curl "${BASE_URL}/search/vehicles?q=BMW X5"  # Space will break the URL
```

### Adding Language

Include `Accept-Language` header for localized content:

```bash
curl -X GET "${BASE_URL}/makes/1" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json" \
  -H "Accept-Language: de"
```

Supported languages: `en`, `de`, `fr`, `es`, `it`, `ru`, and more.

### JSON Formatting

Pipe through `jq` for pretty output:

```bash
curl -X GET "${BASE_URL}/makes?page=1&itemsPerPage=5" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json" | jq '.'
```

Extract specific fields:

```bash
# Get just the names
curl -X GET "${BASE_URL}/makes?page=1&itemsPerPage=10" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json" | jq '.member[].name'
```

---

## 🚀 Common Workflows

### 1. Search-based Vehicle Selection

```bash
# User searches for "BMW X5"
curl "${BASE_URL}/search/vehicles?q=BMW+X5" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"

# Get trimId from results (e.g., trimId=1)

# Get full details
curl "${BASE_URL}/trims/1/full" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"

# Pick an equipment (e.g., equipmentId=5)

# Get options
curl "${BASE_URL}/equipments/5/full" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"
```

### 2. Cascading Select Widget

```bash
# Step 1: Get all makes
curl "${BASE_URL}/makes?typeId=1&itemsPerPage=100" ...

# Step 2: User selects BMW (id=1), get models
curl "${BASE_URL}/models?makeId=1&itemsPerPage=100" ...

# Step 3: User selects X5 (id=1), get trims
curl "${BASE_URL}/trims?modelId=1&itemsPerPage=100" ...

# Step 4: User selects a trim, get full details
curl "${BASE_URL}/trims/1/full" ...
```

### 3. Year-based Filtering

```bash
# User selects year 2024
curl "${BASE_URL}/years/2024" \
  -H "Authorization: Bearer ${API_KEY}" \
  -H "Referer: ${REFERER}" \
  -H "Accept: application/ld+json"

# Response has makeIds: [1, 2, 3, ...]

# Filter makes by those IDs (client-side filtering or pass to makes endpoint if supported)
# Then proceed with models → trims as usual
```

---

## 📚 Further Reading

- **OpenAPI Spec**: See [openapi.json](../openapi.json) in repo root
- **Postman Collection**: See [postman/](../postman/) folder for GUI-based testing
- **Code Examples**: Check [python/](../python/), [javascript/](../javascript/), [php/](../php/), [csharp/](../csharp/), [go/](../go/) for SDK implementations

## 💬 Support

- **GitHub Issues**: [car2db/car2db-api-v3-examples](https://github.com/car2db/car2db-api-v3-examples/issues)
- **Email**: support@car2db.com
- **Website**: [car2db.com](https://car2db.com)

---

**Happy curling! 🚗💨**
