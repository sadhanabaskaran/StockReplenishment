namespace StockReplenishment.Web.Services
{
    /// <summary>
    /// Provides centralized HTTP communication methods
    /// for interacting with the Stock Replenishment API.
    /// </summary>
    public class ApiService
    {
        // Shared HttpClient instance used to send API requests.
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes the API service with an HttpClient instance.
        /// </summary>
        /// <param name="httpClient">The HTTP client used for API communication.</param>
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Sends a GET request to retrieve data from the specified API endpoint.
        /// </summary>
        /// <typeparam name="T">The expected response data type.</typeparam>
        /// <param name="endpoint">The API endpoint to retrieve data from.</param>
        /// <returns>The deserialized response data, or null if the response has no content.</returns>
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            // Send the GET request and deserialize the JSON response.
            return await _httpClient.GetFromJsonAsync<T>(endpoint);
        }

        /// <summary>
        /// Sends a POST request to create a new resource at the specified API endpoint.
        /// </summary>
        /// <typeparam name="T">The type of data being sent in the request body.</typeparam>
        /// <param name="endpoint">The API endpoint where the resource will be created.</param>
        /// <param name="data">The data to send in the request body.</param>
        /// <returns>True if the API response indicates success; otherwise, false.</returns>
        public async Task<bool> PostAsync<T>(string endpoint, T data)
        {
            // Send the data as JSON using an HTTP POST request.
            var response = await _httpClient.PostAsJsonAsync(endpoint, data);

            // Return whether the API operation was successful.
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Sends a PUT request to update an existing resource
        /// at the specified API endpoint.
        /// </summary>
        /// <typeparam name="T">The type of data being sent in the request body.</typeparam>
        /// <param name="endpoint">The API endpoint of the resource to update.</param>
        /// <param name="data">The updated data to send in the request body.</param>
        /// <returns>True if the API response indicates success; otherwise, false.</returns>
        public async Task<bool> PutAsync<T>(string endpoint, T data)
        {
            // Send the updated data as JSON using an HTTP PUT request.
            var response = await _httpClient.PutAsJsonAsync(endpoint, data);

            // Return whether the API operation was successful.
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Sends a DELETE request to remove a resource
        /// from the specified API endpoint.
        /// </summary>
        /// <param name="endpoint">The API endpoint of the resource to delete.</param>
        /// <returns>True if the API response indicates success; otherwise, false.</returns>
        public async Task<bool> DeleteAsync(string endpoint)
        {
            // Send the HTTP DELETE request to the API.
            var response = await _httpClient.DeleteAsync(endpoint);

            // Return whether the API operation was successful.
            return response.IsSuccessStatusCode;
        }
    }
}