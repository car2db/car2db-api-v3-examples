/**
 * Car2DB API v3 JavaScript/Node.js Client
 * 
 * A comprehensive JavaScript client for the Car2DB API v3.
 * Works in both Node.js (18+) and modern browsers.
 * 
 * @example
 * import Car2dbClient from './car2db-client.js';
 * 
 * const client = new Car2dbClient({
 *   apiKey: 'your-api-key-here',
 *   referer: 'https://yourwebsite.com'
 * });
 * 
 * // Search for vehicles
 * const results = await client.searchVehicles('BMW X5');
 * results.member.forEach(vehicle => {
 *   console.log(`${vehicle.make} ${vehicle.model} - ${vehicle.trim}`);
 * });
 * 
 * // Get full trim details
 * const trimFull = await client.getTrimFull(1);
 * console.log(`Specifications: ${trimFull.specifications.length}`);
 * console.log(`Equipments: ${trimFull.equipments.length}`);
 */

/**
 * Custom error class for Car2DB API errors
 */
export class Car2dbApiError extends Error {
  constructor(title, detail, status, instance = null) {
    super(`[${status}] ${title}: ${detail}`);
    this.name = 'Car2dbApiError';
    this.title = title;
    this.detail = detail;
    this.status = status;
    this.instance = instance;
  }
}

/**
 * Car2DB API v3 Client
 */
export default class Car2dbClient {
  /**
   * Creates a new Car2DB API client instance
   * 
   * @param {Object} config - Configuration options
   * @param {string} config.apiKey - Your API authentication key (Bearer token)
   * @param {string} config.referer - Your website domain (required header)
   * @param {string} [config.baseUrl='https://v3.api.car2db.com'] - API base URL
   * @param {string} [config.language] - Accept-Language header value (optional, e.g., 'en', 'de')
   * @param {number} [config.timeout=30000] - Request timeout in milliseconds
   */
  constructor({ apiKey, referer, baseUrl = 'https://v3.api.car2db.com', language = null, timeout = 30000 }) {
    this.apiKey = apiKey;
    this.referer = referer;
    this.baseUrl = baseUrl.replace(/\/$/, '');
    this.language = language;
    this.timeout = timeout;
  }

  /**
   * Build request headers
   * @private
   */
  _getHeaders() {
    const headers = {
      'Authorization': `Bearer ${this.apiKey}`,
      'Referer': this.referer,
      'Accept': 'application/ld+json'
    };
    
    if (this.language) {
      headers['Accept-Language'] = this.language;
    }
    
    return headers;
  }

  /**
   * Make an HTTP request to the API
   * @private
   */
  async _request(method, endpoint, params = null) {
    const url = new URL(endpoint.replace(/^\//, ''), this.baseUrl);
    
    if (params) {
      Object.keys(params).forEach(key => {
        if (params[key] !== null && params[key] !== undefined) {
          url.searchParams.append(key, params[key]);
        }
      });
    }

    const controller = new AbortController();
    const timeoutId = setTimeout(() => controller.abort(), this.timeout);

    try {
      const response = await fetch(url.toString(), {
        method,
        headers: this._getHeaders(),
        signal: controller.signal
      });

      clearTimeout(timeoutId);

      const data = await response.json();

      if (!response.ok) {
        throw new Car2dbApiError(
          data.title || 'Unknown Error',
          data.detail || 'No details available',
          data.status || response.status,
          data.instance
        );
      }

      return data;

    } catch (error) {
      clearTimeout(timeoutId);
      
      if (error.name === 'AbortError') {
        throw new Error('Request timeout');
      }
      
      if (error instanceof Car2dbApiError) {
        throw error;
      }
      
      throw new Error(`Network error: ${error.message}`);
    }
  }

  /**
   * Fetch all pages of a collection endpoint
   * 
   * @param {string} endpoint - API endpoint path
   * @param {Object} params - Query parameters
   * @returns {Promise<Array>} - List of all items from all pages
   * 
   * @example
   * const allMakes = await client.getAllPages('/makes', { typeId: 1 });
   */
  async getAllPages(endpoint, params = {}) {
    params = { ...params, page: 1, itemsPerPage: 100 };
    const allItems = [];

    while (true) {
      const response = await this._request('GET', endpoint, params);
      const items = response.member || [];
      allItems.push(...items);

      // Check if there's a next page
      const nextUrl = response.view?.next;
      if (!nextUrl) {
        break;
      }

      params.page += 1;
    }

    return allItems;
  }

  // ========== Types ==========

  /**
   * Get paginated list of vehicle types
   */
  async getTypes(page = 1, itemsPerPage = 25) {
    return this._request('GET', '/types', { page, itemsPerPage });
  }

  /**
   * Get a single vehicle type by ID
   */
  async getType(typeId) {
    return this._request('GET', `/types/${typeId}`);
  }

  // ========== Makes ==========

  /**
   * Get paginated list of vehicle makes, optionally filtered by type
   */
  async getMakes(typeId = null, page = 1, itemsPerPage = 25) {
    const params = { page, itemsPerPage };
    if (typeId !== null) params.typeId = typeId;
    return this._request('GET', '/makes', params);
  }

  /**
   * Get a single make by ID
   */
  async getMake(makeId) {
    return this._request('GET', `/makes/${makeId}`);
  }

  // ========== Models ==========

  /**
   * Get paginated list of vehicle models, optionally filtered by make or type
   */
  async getModels(makeId = null, typeId = null, page = 1, itemsPerPage = 25) {
    const params = { page, itemsPerPage };
    if (makeId !== null) params.makeId = makeId;
    if (typeId !== null) params.typeId = typeId;
    return this._request('GET', '/models', params);
  }

  /**
   * Get a single model by ID
   */
  async getModel(modelId) {
    return this._request('GET', `/models/${modelId}`);
  }

  // ========== Generations ==========

  /**
   * Get paginated list of vehicle generations, optionally filtered by model
   */
  async getGenerations(modelId = null, page = 1, itemsPerPage = 25) {
    const params = { page, itemsPerPage };
    if (modelId !== null) params.modelId = modelId;
    return this._request('GET', '/generations', params);
  }

  /**
   * Get a single generation by ID
   */
  async getGeneration(generationId) {
    return this._request('GET', `/generations/${generationId}`);
  }

  // ========== Series ==========

  /**
   * Get paginated list of vehicle series, optionally filtered by model or generation
   */
  async getSeries(modelId = null, generationId = null, page = 1, itemsPerPage = 25) {
    const params = { page, itemsPerPage };
    if (modelId !== null) params.modelId = modelId;
    if (generationId !== null) params.generationId = generationId;
    return this._request('GET', '/series', params);
  }

  /**
   * Get a single series by ID
   */
  async getSerie(seriesId) {
    return this._request('GET', `/series/${seriesId}`);
  }

  // ========== Trims ==========

  /**
   * Get paginated list of vehicle trims, optionally filtered by series, model, or type
   */
  async getTrims(seriesId = null, modelId = null, typeId = null, page = 1, itemsPerPage = 25) {
    const params = { page, itemsPerPage };
    if (seriesId !== null) params.seriesId = seriesId;
    if (modelId !== null) params.modelId = modelId;
    if (typeId !== null) params.typeId = typeId;
    return this._request('GET', '/trims', params);
  }

  /**
   * Get a single trim by ID
   */
  async getTrim(trimId) {
    return this._request('GET', `/trims/${trimId}`);
  }

  /**
   * Get complete trim information including specifications and equipments (KEY ENDPOINT)
   * 
   * This is the recommended way to get full vehicle details in a single call.
   */
  async getTrimFull(trimId) {
    return this._request('GET', `/trims/${trimId}/full`);
  }

  // ========== Equipments ==========

  /**
   * Get paginated list of equipment packages, optionally filtered by trim
   */
  async getEquipments(trimId = null, page = 1, itemsPerPage = 25) {
    const params = { page, itemsPerPage };
    if (trimId !== null) params.trimId = trimId;
    return this._request('GET', '/equipments', params);
  }

  /**
   * Get a single equipment by ID
   */
  async getEquipment(equipmentId) {
    return this._request('GET', `/equipments/${equipmentId}`);
  }

  /**
   * Get complete equipment information with all options (KEY ENDPOINT)
   * 
   * This is the recommended way to get full equipment details in a single call.
   */
  async getEquipmentFull(equipmentId) {
    return this._request('GET', `/equipments/${equipmentId}/full`);
  }

  // ========== Specifications ==========

  /**
   * Get paginated list of specification types
   */
  async getSpecifications(page = 1, itemsPerPage = 50) {
    return this._request('GET', '/specifications', { page, itemsPerPage });
  }

  /**
   * Get a single specification type by ID
   */
  async getSpecification(specificationId) {
    return this._request('GET', `/specifications/${specificationId}`);
  }

  // ========== Specification Values ==========

  /**
   * Get specification values, optionally filtered by trim or specification type
   */
  async getSpecificationValues(trimId = null, specificationId = null, page = 1, itemsPerPage = 50) {
    const params = { page, itemsPerPage };
    if (trimId !== null) params.trimId = trimId;
    if (specificationId !== null) params.specificationId = specificationId;
    return this._request('GET', '/specification_values', params);
  }

  /**
   * Get a single specification value by ID
   */
  async getSpecificationValue(specificationValueId) {
    return this._request('GET', `/specification_values/${specificationValueId}`);
  }

  // ========== Options ==========

  /**
   * Get paginated list of option types
   */
  async getOptions(page = 1, itemsPerPage = 50) {
    return this._request('GET', '/options', { page, itemsPerPage });
  }

  /**
   * Get a single option type by ID
   */
  async getOption(optionId) {
    return this._request('GET', `/options/${optionId}`);
  }

  // ========== Option Values ==========

  /**
   * Get option values, optionally filtered by equipment or option type
   */
  async getOptionValues(equipmentId = null, optionId = null, page = 1, itemsPerPage = 50) {
    const params = { page, itemsPerPage };
    if (equipmentId !== null) params.equipmentId = equipmentId;
    if (optionId !== null) params.optionId = optionId;
    return this._request('GET', '/option_values', params);
  }

  /**
   * Get a single option value by ID
   */
  async getOptionValue(optionValueId) {
    return this._request('GET', `/option_values/${optionValueId}`);
  }

  // ========== Search ==========

  /**
   * Search for vehicles by query string (KEY ENDPOINT)
   * 
   * @param {string} query - Search query (e.g., "BMW X5", "Toyota Camry")
   * @param {number} [typeId] - Filter by vehicle type ID (optional)
   * @param {number} [yearFrom] - Filter by minimum production year (optional)
   * @param {number} [yearTo] - Filter by maximum production year (optional)
   * @param {number} [page=1] - Page number
   * @param {number} [itemsPerPage=25] - Items per page
   * @returns {Promise<Object>} - Collection of vehicle search results
   */
  async searchVehicles(query, typeId = null, yearFrom = null, yearTo = null, page = 1, itemsPerPage = 25) {
    const params = { q: query, page, itemsPerPage };
    if (typeId !== null) params.typeId = typeId;
    if (yearFrom !== null) params.yearFrom = yearFrom;
    if (yearTo !== null) params.yearTo = yearTo;
    return this._request('GET', '/search/vehicles', params);
  }

  // ========== Years ==========

  /**
   * Get available data for a specific production year
   * 
   * Returns lists of make IDs, model IDs, and trim IDs available for the given year.
   */
  async getYear(year) {
    return this._request('GET', `/years/${year}`);
  }
}
