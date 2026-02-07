<?php

declare(strict_types=1);

/**
 * Car2DB API v3 PHP Client
 *
 * A comprehensive PHP client for the Car2DB API v3.
 * Provides access to all automotive data endpoints with proper error handling and pagination support.
 *
 * Example usage:
 * ```php
 * use Car2db\Car2dbClient;
 *
 * $client = new Car2dbClient(
 *     apiKey: 'your-api-key-here',
 *     referer: 'https://yourwebsite.com'
 * );
 *
 * // Search for vehicles
 * $results = $client->searchVehicles('BMW X5');
 * foreach ($results['member'] as $vehicle) {
 *     echo "{$vehicle['make']} {$vehicle['model']} - {$vehicle['trim']}\n";
 * }
 *
 * // Get full trim details
 * $trimFull = $client->getTrimFull(trimId: 1);
 * echo "Specifications: " . count($trimFull['specifications']) . "\n";
 * echo "Equipments: " . count($trimFull['equipments']) . "\n";
 * ```
 */

namespace Car2db;

use GuzzleHttp\Client;
use GuzzleHttp\Exception\RequestException;
use GuzzleHttp\Exception\GuzzleException;

/**
 * Exception raised when the API returns an error response
 */
class Car2dbApiException extends \Exception
{
    public function __construct(
        public readonly string $title,
        public readonly string $detail,
        public readonly int $status,
        public readonly ?string $instance = null
    ) {
        parent::__construct("[{$status}] {$title}: {$detail}", $status);
    }
}

/**
 * Car2DB API v3 Client
 *
 * Provides methods to interact with all Car2DB API endpoints.
 */
class Car2dbClient
{
    private Client $httpClient;

    /**
     * Creates a new Car2DB API client instance
     *
     * @param string $apiKey Your API authentication key (Bearer token)
     * @param string $referer Your website domain (required header)
     * @param string $baseUrl API base URL
     * @param string|null $language Accept-Language header value (optional, e.g., 'en', 'de')
     * @param int $timeout Request timeout in seconds
     */
    public function __construct(
        private readonly string $apiKey,
        private readonly string $referer,
        private readonly string $baseUrl = 'https://v3.api.car2db.com',
        private readonly ?string $language = null,
        private readonly int $timeout = 30
    ) {
        $this->httpClient = new Client([
            'base_uri' => rtrim($this->baseUrl, '/'),
            'timeout' => $this->timeout,
        ]);
    }

    /**
     * Build request headers
     *
     * @return array<string, string>
     */
    private function getHeaders(): array
    {
        $headers = [
            'Authorization' => "Bearer {$this->apiKey}",
            'Referer' => $this->referer,
            'Accept' => 'application/ld+json',
        ];

        if ($this->language !== null) {
            $headers['Accept-Language'] = $this->language;
        }

        return $headers;
    }

    /**
     * Make an HTTP request to the API
     *
     * @param string $method HTTP method (GET, POST, etc.)
     * @param string $endpoint API endpoint path
     * @param array<string, mixed>|null $params Query parameters
     * @return array<string, mixed> Parsed JSON response
     * @throws Car2dbApiException If the API returns an error
     * @throws \Exception If a network error occurs
     */
    private function request(string $method, string $endpoint, ?array $params = null): array
    {
        try {
            $options = [
                'headers' => $this->getHeaders(),
            ];

            if ($params !== null) {
                $options['query'] = $params;
            }

            $response = $this->httpClient->request($method, $endpoint, $options);
            $data = json_decode($response->getBody()->getContents(), true);

            if (!is_array($data)) {
                throw new \Exception('Invalid JSON response');
            }

            return $data;

        } catch (RequestException $e) {
            if ($e->hasResponse()) {
                $response = $e->getResponse();
                $body = $response?->getBody()->getContents();
                $errorData = $body ? json_decode($body, true) : null;

                if (is_array($errorData)) {
                    throw new Car2dbApiException(
                        title: $errorData['title'] ?? 'Unknown Error',
                        detail: $errorData['detail'] ?? 'No details available',
                        status: $errorData['status'] ?? $response?->getStatusCode() ?? 500,
                        instance: $errorData['instance'] ?? null
                    );
                }

                throw new \Exception("HTTP {$response?->getStatusCode()}: {$body}");
            }

            throw new \Exception("Network error: {$e->getMessage()}", 0, $e);

        } catch (GuzzleException $e) {
            throw new \Exception("HTTP client error: {$e->getMessage()}", 0, $e);
        }
    }

    /**
     * Fetch all pages of a collection endpoint
     *
     * @param string $endpoint API endpoint path
     * @param array<string, mixed> $params Query parameters
     * @return array<int, array<string, mixed>> List of all items from all pages
     * @throws Car2dbApiException
     */
    public function getAllPages(string $endpoint, array $params = []): array
    {
        $params['page'] = $params['page'] ?? 1;
        $params['itemsPerPage'] = $params['itemsPerPage'] ?? 100;

        $allItems = [];

        while (true) {
            $response = $this->request('GET', $endpoint, $params);
            $items = $response['member'] ?? [];
            $allItems = array_merge($allItems, $items);

            // Check if there's a next page
            $nextUrl = $response['view']['next'] ?? null;
            if ($nextUrl === null) {
                break;
            }

            $params['page']++;
        }

        return $allItems;
    }

    // ========== Types ==========

    /**
     * Get paginated list of vehicle types
     *
     * @return array<string, mixed>
     */
    public function getTypes(int $page = 1, int $itemsPerPage = 25): array
    {
        return $this->request('GET', '/types', ['page' => $page, 'itemsPerPage' => $itemsPerPage]);
    }

    /**
     * Get a single vehicle type by ID
     *
     * @return array<string, mixed>
     */
    public function getType(int $typeId): array
    {
        return $this->request('GET', "/types/{$typeId}");
    }

    // ========== Makes ==========

    /**
     * Get paginated list of vehicle makes, optionally filtered by type
     *
     * @return array<string, mixed>
     */
    public function getMakes(?int $typeId = null, int $page = 1, int $itemsPerPage = 25): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($typeId !== null) {
            $params['typeId'] = $typeId;
        }
        return $this->request('GET', '/makes', $params);
    }

    /**
     * Get a single make by ID
     *
     * @return array<string, mixed>
     */
    public function getMake(int $makeId): array
    {
        return $this->request('GET', "/makes/{$makeId}");
    }

    // ========== Models ==========

    /**
     * Get paginated list of vehicle models, optionally filtered by make or type
     *
     * @return array<string, mixed>
     */
    public function getModels(?int $makeId = null, ?int $typeId = null, int $page = 1, int $itemsPerPage = 25): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($makeId !== null) {
            $params['makeId'] = $makeId;
        }
        if ($typeId !== null) {
            $params['typeId'] = $typeId;
        }
        return $this->request('GET', '/models', $params);
    }

    /**
     * Get a single model by ID
     *
     * @return array<string, mixed>
     */
    public function getModel(int $modelId): array
    {
        return $this->request('GET', "/models/{$modelId}");
    }

    // ========== Generations ==========

    /**
     * Get paginated list of vehicle generations, optionally filtered by model
     *
     * @return array<string, mixed>
     */
    public function getGenerations(?int $modelId = null, int $page = 1, int $itemsPerPage = 25): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($modelId !== null) {
            $params['modelId'] = $modelId;
        }
        return $this->request('GET', '/generations', $params);
    }

    /**
     * Get a single generation by ID
     *
     * @return array<string, mixed>
     */
    public function getGeneration(int $generationId): array
    {
        return $this->request('GET', "/generations/{$generationId}");
    }

    // ========== Series ==========

    /**
     * Get paginated list of vehicle series, optionally filtered by model or generation
     *
     * @return array<string, mixed>
     */
    public function getSeries(?int $modelId = null, ?int $generationId = null, int $page = 1, int $itemsPerPage = 25): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($modelId !== null) {
            $params['modelId'] = $modelId;
        }
        if ($generationId !== null) {
            $params['generationId'] = $generationId;
        }
        return $this->request('GET', '/series', $params);
    }

    /**
     * Get a single series by ID
     *
     * @return array<string, mixed>
     */
    public function getSerie(int $seriesId): array
    {
        return $this->request('GET', "/series/{$seriesId}");
    }

    // ========== Trims ==========

    /**
     * Get paginated list of vehicle trims, optionally filtered by series, model, or type
     *
     * @return array<string, mixed>
     */
    public function getTrims(?int $seriesId = null, ?int $modelId = null, ?int $typeId = null, int $page = 1, int $itemsPerPage = 25): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($seriesId !== null) {
            $params['seriesId'] = $seriesId;
        }
        if ($modelId !== null) {
            $params['modelId'] = $modelId;
        }
        if ($typeId !== null) {
            $params['typeId'] = $typeId;
        }
        return $this->request('GET', '/trims', $params);
    }

    /**
     * Get a single trim by ID
     *
     * @return array<string, mixed>
     */
    public function getTrim(int $trimId): array
    {
        return $this->request('GET', "/trims/{$trimId}");
    }

    /**
     * Get complete trim information including specifications and equipments (KEY ENDPOINT)
     *
     * This is the recommended way to get full vehicle details in a single call.
     *
     * @return array<string, mixed>
     */
    public function getTrimFull(int $trimId): array
    {
        return $this->request('GET', "/trims/{$trimId}/full");
    }

    // ========== Equipments ==========

    /**
     * Get paginated list of equipment packages, optionally filtered by trim
     *
     * @return array<string, mixed>
     */
    public function getEquipments(?int $trimId = null, int $page = 1, int $itemsPerPage = 25): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($trimId !== null) {
            $params['trimId'] = $trimId;
        }
        return $this->request('GET', '/equipments', $params);
    }

    /**
     * Get a single equipment by ID
     *
     * @return array<string, mixed>
     */
    public function getEquipment(int $equipmentId): array
    {
        return $this->request('GET', "/equipments/{$equipmentId}");
    }

    /**
     * Get complete equipment information with all options (KEY ENDPOINT)
     *
     * This is the recommended way to get full equipment details in a single call.
     *
     * @return array<string, mixed>
     */
    public function getEquipmentFull(int $equipmentId): array
    {
        return $this->request('GET', "/equipments/{$equipmentId}/full");
    }

    // ========== Specifications ==========

    /**
     * Get paginated list of specification types
     *
     * @return array<string, mixed>
     */
    public function getSpecifications(int $page = 1, int $itemsPerPage = 50): array
    {
        return $this->request('GET', '/specifications', ['page' => $page, 'itemsPerPage' => $itemsPerPage]);
    }

    /**
     * Get a single specification type by ID
     *
     * @return array<string, mixed>
     */
    public function getSpecification(int $specificationId): array
    {
        return $this->request('GET', "/specifications/{$specificationId}");
    }

    // ========== Specification Values ==========

    /**
     * Get specification values, optionally filtered by trim or specification type
     *
     * @return array<string, mixed>
     */
    public function getSpecificationValues(?int $trimId = null, ?int $specificationId = null, int $page = 1, int $itemsPerPage = 50): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($trimId !== null) {
            $params['trimId'] = $trimId;
        }
        if ($specificationId !== null) {
            $params['specificationId'] = $specificationId;
        }
        return $this->request('GET', '/specification_values', $params);
    }

    /**
     * Get a single specification value by ID
     *
     * @return array<string, mixed>
     */
    public function getSpecificationValue(int $specificationValueId): array
    {
        return $this->request('GET', "/specification_values/{$specificationValueId}");
    }

    // ========== Options ==========

    /**
     * Get paginated list of option types
     *
     * @return array<string, mixed>
     */
    public function getOptions(int $page = 1, int $itemsPerPage = 50): array
    {
        return $this->request('GET', '/options', ['page' => $page, 'itemsPerPage' => $itemsPerPage]);
    }

    /**
     * Get a single option type by ID
     *
     * @return array<string, mixed>
     */
    public function getOption(int $optionId): array
    {
        return $this->request('GET', "/options/{$optionId}");
    }

    // ========== Option Values ==========

    /**
     * Get option values, optionally filtered by equipment or option type
     *
     * @return array<string, mixed>
     */
    public function getOptionValues(?int $equipmentId = null, ?int $optionId = null, int $page = 1, int $itemsPerPage = 50): array
    {
        $params = ['page' => $page, 'itemsPerPage' => $itemsPerPage];
        if ($equipmentId !== null) {
            $params['equipmentId'] = $equipmentId;
        }
        if ($optionId !== null) {
            $params['optionId'] = $optionId;
        }
        return $this->request('GET', '/option_values', $params);
    }

    /**
     * Get a single option value by ID
     *
     * @return array<string, mixed>
     */
    public function getOptionValue(int $optionValueId): array
    {
        return $this->request('GET', "/option_values/{$optionValueId}");
    }

    // ========== Search ==========

    /**
     * Search for vehicles by query string (KEY ENDPOINT)
     *
     * @param string $query Search query (e.g., "BMW X5", "Toyota Camry")
     * @param int|null $typeId Filter by vehicle type ID (optional)
     * @param int|null $yearFrom Filter by minimum production year (optional)
     * @param int|null $yearTo Filter by maximum production year (optional)
     * @param int $page Page number
     * @param int $itemsPerPage Items per page
     * @return array<string, mixed> Collection of vehicle search results
     */
    public function searchVehicles(
        string $query,
        ?int $typeId = null,
        ?int $yearFrom = null,
        ?int $yearTo = null,
        int $page = 1,
        int $itemsPerPage = 25
    ): array {
        $params = [
            'q' => $query,
            'page' => $page,
            'itemsPerPage' => $itemsPerPage,
        ];
        if ($typeId !== null) {
            $params['typeId'] = $typeId;
        }
        if ($yearFrom !== null) {
            $params['yearFrom'] = $yearFrom;
        }
        if ($yearTo !== null) {
            $params['yearTo'] = $yearTo;
        }
        return $this->request('GET', '/search/vehicles', $params);
    }

    // ========== Years ==========

    /**
     * Get available data for a specific production year
     *
     * Returns lists of make IDs, model IDs, and trim IDs available for the given year.
     *
     * @return array<string, mixed>
     */
    public function getYear(int $year): array
    {
        return $this->request('GET', "/years/{$year}");
    }
}
