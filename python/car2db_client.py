"""
Car2DB API v3 Python Client

A comprehensive Python client for the Car2DB API v3.
Provides access to all automotive data endpoints with proper error handling and pagination support.

Example usage:
    from car2db_client import Car2dbClient

    client = Car2dbClient(
        api_key="your-api-key-here",
        referer="https://yourwebsite.com"
    )

    # Search for vehicles
    results = client.search_vehicles("BMW X5")
    for vehicle in results["member"]:
        print(f"{vehicle['make']} {vehicle['model']} - {vehicle['trim']}")

    # Get full trim details
    trim_full = client.get_trim_full(trim_id=1)
    print(f"Specifications: {len(trim_full['specifications'])}")
    print(f"Equipments: {len(trim_full['equipments'])}")
"""

import requests
from typing import Dict, List, Optional, Any
from urllib.parse import urljoin


class Car2dbApiError(Exception):
    """Exception raised when the API returns an error response."""

    def __init__(self, title: str, detail: str, status: int, instance: str = None):
        self.title = title
        self.detail = detail
        self.status = status
        self.instance = instance
        super().__init__(f"[{status}] {title}: {detail}")


class Car2dbClient:
    """
    Car2DB API v3 Client

    Provides methods to interact with all Car2DB API endpoints.

    Args:
        api_key: Your API authentication key (Bearer token)
        referer: Your website domain (required header)
        base_url: API base URL (default: https://v3.api.car2db.com)
        language: Accept-Language header value (optional, e.g., 'en', 'de')
        timeout: Request timeout in seconds (default: 30)
    """

    def __init__(
        self,
        api_key: str,
        referer: str,
        base_url: str = "https://v3.api.car2db.com",
        language: Optional[str] = None,
        timeout: int = 30
    ):
        self.api_key = api_key
        self.referer = referer
        self.base_url = base_url.rstrip('/')
        self.language = language
        self.timeout = timeout
        self.session = requests.Session()

    def _get_headers(self) -> Dict[str, str]:
        """Build request headers."""
        headers = {
            "Authorization": f"Bearer {self.api_key}",
            "Referer": self.referer,
            "Accept": "application/ld+json"
        }
        if self.language:
            headers["Accept-Language"] = self.language
        return headers

    def _request(self, method: str, endpoint: str, params: Optional[Dict[str, Any]] = None) -> Dict:
        """
        Make an HTTP request to the API.

        Args:
            method: HTTP method (GET, POST, etc.)
            endpoint: API endpoint path
            params: Query parameters

        Returns:
            Parsed JSON response

        Raises:
            Car2dbApiError: If the API returns an error
            requests.RequestException: If a network error occurs
        """
        url = urljoin(self.base_url, endpoint.lstrip('/'))
        headers = self._get_headers()

        try:
            response = self.session.request(
                method=method,
                url=url,
                headers=headers,
                params=params,
                timeout=self.timeout
            )

            # Check for HTTP errors
            if response.status_code >= 400:
                try:
                    error_data = response.json()
                    raise Car2dbApiError(
                        title=error_data.get("title", "Unknown Error"),
                        detail=error_data.get("detail", "No details available"),
                        status=error_data.get("status", response.status_code),
                        instance=error_data.get("instance")
                    )
                except ValueError:
                    # Response is not JSON
                    response.raise_for_status()

            return response.json()

        except requests.RequestException as e:
            raise Exception(f"Network error: {str(e)}") from e

    def get_all_pages(self, endpoint: str, params: Optional[Dict[str, Any]] = None) -> List[Dict]:
        """
        Fetch all pages of a collection endpoint.

        Args:
            endpoint: API endpoint path
            params: Query parameters

        Returns:
            List of all items from all pages

        Example:
            all_makes = client.get_all_pages('/makes', {'typeId': 1})
        """
        if params is None:
            params = {}

        params.setdefault('page', 1)
        params.setdefault('itemsPerPage', 100)

        all_items = []

        while True:
            response = self._request('GET', endpoint, params)
            items = response.get('member', [])
            all_items.extend(items)

            # Check if there's a next page
            view = response.get('view', {})
            next_url = view.get('next')

            if not next_url:
                break

            # Increment page number
            params['page'] += 1

        return all_items

    # ========== Types ==========

    def get_types(self, page: int = 1, items_per_page: int = 25) -> Dict:
        """Get paginated list of vehicle types."""
        return self._request('GET', '/types', {'page': page, 'itemsPerPage': items_per_page})

    def get_type(self, type_id: int) -> Dict:
        """Get a single vehicle type by ID."""
        return self._request('GET', f'/types/{type_id}')

    # ========== Makes ==========

    def get_makes(self, type_id: Optional[int] = None, page: int = 1, items_per_page: int = 25) -> Dict:
        """Get paginated list of vehicle makes, optionally filtered by type."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if type_id is not None:
            params['typeId'] = type_id
        return self._request('GET', '/makes', params)

    def get_make(self, make_id: int) -> Dict:
        """Get a single make by ID."""
        return self._request('GET', f'/makes/{make_id}')

    # ========== Models ==========

    def get_models(
        self,
        make_id: Optional[int] = None,
        type_id: Optional[int] = None,
        page: int = 1,
        items_per_page: int = 25
    ) -> Dict:
        """Get paginated list of vehicle models, optionally filtered by make or type."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if make_id is not None:
            params['makeId'] = make_id
        if type_id is not None:
            params['typeId'] = type_id
        return self._request('GET', '/models', params)

    def get_model(self, model_id: int) -> Dict:
        """Get a single model by ID."""
        return self._request('GET', f'/models/{model_id}')

    # ========== Generations ==========

    def get_generations(self, model_id: Optional[int] = None, page: int = 1, items_per_page: int = 25) -> Dict:
        """Get paginated list of vehicle generations, optionally filtered by model."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if model_id is not None:
            params['modelId'] = model_id
        return self._request('GET', '/generations', params)

    def get_generation(self, generation_id: int) -> Dict:
        """Get a single generation by ID."""
        return self._request('GET', f'/generations/{generation_id}')

    # ========== Series ==========

    def get_series(
        self,
        model_id: Optional[int] = None,
        generation_id: Optional[int] = None,
        page: int = 1,
        items_per_page: int = 25
    ) -> Dict:
        """Get paginated list of vehicle series, optionally filtered by model or generation."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if model_id is not None:
            params['modelId'] = model_id
        if generation_id is not None:
            params['generationId'] = generation_id
        return self._request('GET', '/series', params)

    def get_serie(self, series_id: int) -> Dict:
        """Get a single series by ID."""
        return self._request('GET', f'/series/{series_id}')

    # ========== Trims ==========

    def get_trims(
        self,
        series_id: Optional[int] = None,
        model_id: Optional[int] = None,
        type_id: Optional[int] = None,
        page: int = 1,
        items_per_page: int = 25
    ) -> Dict:
        """Get paginated list of vehicle trims, optionally filtered by series, model, or type."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if series_id is not None:
            params['seriesId'] = series_id
        if model_id is not None:
            params['modelId'] = model_id
        if type_id is not None:
            params['typeId'] = type_id
        return self._request('GET', '/trims', params)

    def get_trim(self, trim_id: int) -> Dict:
        """Get a single trim by ID."""
        return self._request('GET', f'/trims/{trim_id}')

    def get_trim_full(self, trim_id: int) -> Dict:
        """
        Get complete trim information including specifications and equipments (KEY ENDPOINT).

        This is the recommended way to get full vehicle details in a single call.
        """
        return self._request('GET', f'/trims/{trim_id}/full')

    # ========== Equipments ==========

    def get_equipments(self, trim_id: Optional[int] = None, page: int = 1, items_per_page: int = 25) -> Dict:
        """Get paginated list of equipment packages, optionally filtered by trim."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if trim_id is not None:
            params['trimId'] = trim_id
        return self._request('GET', '/equipments', params)

    def get_equipment(self, equipment_id: int) -> Dict:
        """Get a single equipment by ID."""
        return self._request('GET', f'/equipments/{equipment_id}')

    def get_equipment_full(self, equipment_id: int) -> Dict:
        """
        Get complete equipment information with all options (KEY ENDPOINT).

        This is the recommended way to get full equipment details in a single call.
        """
        return self._request('GET', f'/equipments/{equipment_id}/full')

    # ========== Specifications ==========

    def get_specifications(self, page: int = 1, items_per_page: int = 50) -> Dict:
        """Get paginated list of specification types."""
        return self._request('GET', '/specifications', {'page': page, 'itemsPerPage': items_per_page})

    def get_specification(self, specification_id: int) -> Dict:
        """Get a single specification type by ID."""
        return self._request('GET', f'/specifications/{specification_id}')

    # ========== Specification Values ==========

    def get_specification_values(
        self,
        trim_id: Optional[int] = None,
        specification_id: Optional[int] = None,
        page: int = 1,
        items_per_page: int = 50
    ) -> Dict:
        """Get specification values, optionally filtered by trim or specification type."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if trim_id is not None:
            params['trimId'] = trim_id
        if specification_id is not None:
            params['specificationId'] = specification_id
        return self._request('GET', '/specification_values', params)

    def get_specification_value(self, specification_value_id: int) -> Dict:
        """Get a single specification value by ID."""
        return self._request('GET', f'/specification_values/{specification_value_id}')

    # ========== Options ==========

    def get_options(self, page: int = 1, items_per_page: int = 50) -> Dict:
        """Get paginated list of option types."""
        return self._request('GET', '/options', {'page': page, 'itemsPerPage': items_per_page})

    def get_option(self, option_id: int) -> Dict:
        """Get a single option type by ID."""
        return self._request('GET', f'/options/{option_id}')

    # ========== Option Values ==========

    def get_option_values(
        self,
        equipment_id: Optional[int] = None,
        option_id: Optional[int] = None,
        page: int = 1,
        items_per_page: int = 50
    ) -> Dict:
        """Get option values, optionally filtered by equipment or option type."""
        params = {'page': page, 'itemsPerPage': items_per_page}
        if equipment_id is not None:
            params['equipmentId'] = equipment_id
        if option_id is not None:
            params['optionId'] = option_id
        return self._request('GET', '/option_values', params)

    def get_option_value(self, option_value_id: int) -> Dict:
        """Get a single option value by ID."""
        return self._request('GET', f'/option_values/{option_value_id}')

    # ========== Search ==========

    def search_vehicles(
        self,
        query: str,
        type_id: Optional[int] = None,
        year_from: Optional[int] = None,
        year_to: Optional[int] = None,
        page: int = 1,
        items_per_page: int = 25
    ) -> Dict:
        """
        Search for vehicles by query string (KEY ENDPOINT).

        Args:
            query: Search query (e.g., "BMW X5", "Toyota Camry")
            type_id: Filter by vehicle type ID (optional)
            year_from: Filter by minimum production year (optional)
            year_to: Filter by maximum production year (optional)
            page: Page number
            items_per_page: Items per page

        Returns:
            Collection of vehicle search results
        """
        params = {
            'q': query,
            'page': page,
            'itemsPerPage': items_per_page
        }
        if type_id is not None:
            params['typeId'] = type_id
        if year_from is not None:
            params['yearFrom'] = year_from
        if year_to is not None:
            params['yearTo'] = year_to
        return self._request('GET', '/search/vehicles', params)

    # ========== Years ==========

    def get_year(self, year: int) -> Dict:
        """
        Get available data for a specific production year.

        Returns lists of make IDs, model IDs, and trim IDs available for the given year.
        """
        return self._request('GET', f'/years/{year}')
