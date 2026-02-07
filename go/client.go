package car2db

import (
	"encoding/json"
	"fmt"
	"io"
	"net/http"
	"net/url"
	"strconv"
	"time"
)

// ApiError represents an error response from the Car2DB API
type ApiError struct {
	Title    string `json:"title"`
	Detail   string `json:"detail"`
	Status   int    `json:"status"`
	Instance string `json:"instance,omitempty"`
}

// Error implements the error interface
func (e *ApiError) Error() string {
	return fmt.Sprintf("[%d] %s: %s", e.Status, e.Title, e.Detail)
}

// Client represents a Car2DB API v3 client
type Client struct {
	apiKey     string
	referer    string
	baseURL    string
	language   string
	timeout    time.Duration
	httpClient *http.Client
}

// Config holds the configuration for creating a new Client
type Config struct {
	ApiKey   string        // Required: Your API authentication key (Bearer token)
	Referer  string        // Required: Your website domain
	BaseURL  string        // Optional: API base URL (default: "https://v3.api.car2db.com")
	Language string        // Optional: Accept-Language header value (e.g., "en", "de")
	Timeout  time.Duration // Optional: Request timeout (default: 30 seconds)
}

// NewClient creates a new Car2DB API client
func NewClient(config Config) *Client {
	if config.BaseURL == "" {
		config.BaseURL = "https://v3.api.car2db.com"
	}
	if config.Timeout == 0 {
		config.Timeout = 30 * time.Second
	}

	return &Client{
		apiKey:   config.ApiKey,
		referer:  config.Referer,
		baseURL:  config.BaseURL,
		language: config.Language,
		timeout:  config.Timeout,
		httpClient: &http.Client{
			Timeout: config.Timeout,
		},
	}
}

// setHeaders adds required headers to the HTTP request
func (c *Client) setHeaders(req *http.Request) {
	req.Header.Set("Authorization", "Bearer "+c.apiKey)
	req.Header.Set("Referer", c.referer)
	req.Header.Set("Accept", "application/ld+json")

	if c.language != "" {
		req.Header.Set("Accept-Language", c.language)
	}
}

// request makes an HTTP request to the API
func (c *Client) request(method, endpoint string, params map[string]string) (map[string]interface{}, error) {
	fullURL := c.baseURL + endpoint

	// Add query parameters
	if len(params) > 0 {
		u, err := url.Parse(fullURL)
		if err != nil {
			return nil, fmt.Errorf("invalid URL: %w", err)
		}

		q := u.Query()
		for key, value := range params {
			q.Set(key, value)
		}
		u.RawQuery = q.Encode()
		fullURL = u.String()
	}

	// Create request
	req, err := http.NewRequest(method, fullURL, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create request: %w", err)
	}

	c.setHeaders(req)

	// Execute request
	resp, err := c.httpClient.Do(req)
	if err != nil {
		return nil, fmt.Errorf("request failed: %w", err)
	}
	defer resp.Body.Close()

	// Read response body
	body, err := io.ReadAll(resp.Body)
	if err != nil {
		return nil, fmt.Errorf("failed to read response: %w", err)
	}

	// Handle error responses
	if resp.StatusCode >= 400 {
		var apiErr ApiError
		if err := json.Unmarshal(body, &apiErr); err == nil {
			// API returned a structured error
			if apiErr.Status == 0 {
				apiErr.Status = resp.StatusCode
			}
			return nil, &apiErr
		}
		// Non-structured error
		return nil, fmt.Errorf("HTTP %d: %s", resp.StatusCode, string(body))
	}

	// Parse JSON response
	var result map[string]interface{}
	if err := json.Unmarshal(body, &result); err != nil {
		return nil, fmt.Errorf("failed to parse JSON: %w", err)
	}

	return result, nil
}

// GetAllPages fetches all pages of a collection endpoint
func (c *Client) GetAllPages(endpoint string, params map[string]string) ([]interface{}, error) {
	if params == nil {
		params = make(map[string]string)
	}

	// Set defaults
	if _, exists := params["page"]; !exists {
		params["page"] = "1"
	}
	if _, exists := params["itemsPerPage"]; !exists {
		params["itemsPerPage"] = "100"
	}

	var allItems []interface{}
	page := 1

	for {
		params["page"] = strconv.Itoa(page)
		response, err := c.request("GET", endpoint, params)
		if err != nil {
			return nil, err
		}

		// Extract members
		if member, ok := response["member"].([]interface{}); ok {
			allItems = append(allItems, member...)
		}

		// Check for next page
		if view, ok := response["view"].(map[string]interface{}); ok {
			if next, exists := view["next"]; !exists || next == nil {
				break
			}
		} else {
			break
		}

		page++
	}

	return allItems, nil
}

// ========== Types ==========

// GetTypes gets a paginated list of vehicle types
func (c *Client) GetTypes(page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	return c.request("GET", "/types", params)
}

// GetType gets a single vehicle type by ID
func (c *Client) GetType(typeID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/types/%d", typeID), nil)
}

// ========== Makes ==========

// GetMakes gets a paginated list of vehicle makes, optionally filtered by type
func (c *Client) GetMakes(typeID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if typeID != nil {
		params["typeId"] = strconv.Itoa(*typeID)
	}
	return c.request("GET", "/makes", params)
}

// GetMake gets a single make by ID
func (c *Client) GetMake(makeID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/makes/%d", makeID), nil)
}

// ========== Models ==========

// GetModels gets a paginated list of vehicle models, optionally filtered by make or type
func (c *Client) GetModels(makeID, typeID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if makeID != nil {
		params["makeId"] = strconv.Itoa(*makeID)
	}
	if typeID != nil {
		params["typeId"] = strconv.Itoa(*typeID)
	}
	return c.request("GET", "/models", params)
}

// GetModel gets a single model by ID
func (c *Client) GetModel(modelID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/models/%d", modelID), nil)
}

// ========== Generations ==========

// GetGenerations gets a paginated list of vehicle generations, optionally filtered by model
func (c *Client) GetGenerations(modelID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if modelID != nil {
		params["modelId"] = strconv.Itoa(*modelID)
	}
	return c.request("GET", "/generations", params)
}

// GetGeneration gets a single generation by ID
func (c *Client) GetGeneration(generationID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/generations/%d", generationID), nil)
}

// ========== Series ==========

// GetSeries gets a paginated list of vehicle series, optionally filtered by model or generation
func (c *Client) GetSeries(modelID, generationID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if modelID != nil {
		params["modelId"] = strconv.Itoa(*modelID)
	}
	if generationID != nil {
		params["generationId"] = strconv.Itoa(*generationID)
	}
	return c.request("GET", "/series", params)
}

// GetSerie gets a single series by ID
func (c *Client) GetSerie(seriesID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/series/%d", seriesID), nil)
}

// ========== Trims ==========

// GetTrims gets a paginated list of vehicle trims, optionally filtered by series, model, or type
func (c *Client) GetTrims(seriesID, modelID, typeID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if seriesID != nil {
		params["seriesId"] = strconv.Itoa(*seriesID)
	}
	if modelID != nil {
		params["modelId"] = strconv.Itoa(*modelID)
	}
	if typeID != nil {
		params["typeId"] = strconv.Itoa(*typeID)
	}
	return c.request("GET", "/trims", params)
}

// GetTrim gets a single trim by ID
func (c *Client) GetTrim(trimID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/trims/%d", trimID), nil)
}

// GetTrimFull gets complete trim information including specifications and equipments (KEY ENDPOINT)
//
// This is the recommended way to get full vehicle details in a single call.
func (c *Client) GetTrimFull(trimID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/trims/%d/full", trimID), nil)
}

// ========== Equipments ==========

// GetEquipments gets a paginated list of equipment packages, optionally filtered by trim
func (c *Client) GetEquipments(trimID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if trimID != nil {
		params["trimId"] = strconv.Itoa(*trimID)
	}
	return c.request("GET", "/equipments", params)
}

// GetEquipment gets a single equipment by ID
func (c *Client) GetEquipment(equipmentID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/equipments/%d", equipmentID), nil)
}

// GetEquipmentFull gets complete equipment information with all options (KEY ENDPOINT)
//
// This is the recommended way to get full equipment details in a single call.
func (c *Client) GetEquipmentFull(equipmentID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/equipments/%d/full", equipmentID), nil)
}

// ========== Specifications ==========

// GetSpecifications gets a paginated list of specification types
func (c *Client) GetSpecifications(page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	return c.request("GET", "/specifications", params)
}

// GetSpecification gets a single specification type by ID
func (c *Client) GetSpecification(specificationID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/specifications/%d", specificationID), nil)
}

// ========== Specification Values ==========

// GetSpecificationValues gets specification values, optionally filtered by trim or specification type
func (c *Client) GetSpecificationValues(trimID, specificationID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if trimID != nil {
		params["trimId"] = strconv.Itoa(*trimID)
	}
	if specificationID != nil {
		params["specificationId"] = strconv.Itoa(*specificationID)
	}
	return c.request("GET", "/specification_values", params)
}

// GetSpecificationValue gets a single specification value by ID
func (c *Client) GetSpecificationValue(specificationValueID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/specification_values/%d", specificationValueID), nil)
}

// ========== Options ==========

// GetOptions gets a paginated list of option types
func (c *Client) GetOptions(page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	return c.request("GET", "/options", params)
}

// GetOption gets a single option type by ID
func (c *Client) GetOption(optionID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/options/%d", optionID), nil)
}

// ========== Option Values ==========

// GetOptionValues gets option values, optionally filtered by equipment or option type
func (c *Client) GetOptionValues(equipmentID, optionID *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if equipmentID != nil {
		params["equipmentId"] = strconv.Itoa(*equipmentID)
	}
	if optionID != nil {
		params["optionId"] = strconv.Itoa(*optionID)
	}
	return c.request("GET", "/option_values", params)
}

// GetOptionValue gets a single option value by ID
func (c *Client) GetOptionValue(optionValueID int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/option_values/%d", optionValueID), nil)
}

// ========== Search ==========

// SearchVehicles searches for vehicles by query string (KEY ENDPOINT)
func (c *Client) SearchVehicles(query string, typeID, yearFrom, yearTo *int, page, itemsPerPage int) (map[string]interface{}, error) {
	params := map[string]string{
		"q":            query,
		"page":         strconv.Itoa(page),
		"itemsPerPage": strconv.Itoa(itemsPerPage),
	}
	if typeID != nil {
		params["typeId"] = strconv.Itoa(*typeID)
	}
	if yearFrom != nil {
		params["yearFrom"] = strconv.Itoa(*yearFrom)
	}
	if yearTo != nil {
		params["yearTo"] = strconv.Itoa(*yearTo)
	}
	return c.request("GET", "/search/vehicles", params)
}

// ========== Years ==========

// GetYear gets available data for a specific production year
//
// Returns lists of make IDs, model IDs, and trim IDs available for the given year.
func (c *Client) GetYear(year int) (map[string]interface{}, error) {
	return c.request("GET", fmt.Sprintf("/years/%d", year), nil)
}
