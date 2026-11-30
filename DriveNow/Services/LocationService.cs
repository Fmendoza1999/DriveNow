using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>Read-only access to the Locations API (no create, edit or delete).</summary>
public class LocationService
{
    private const string BaseUrl = "https://egolance.com/api/locations";

    private readonly HttpClient _httpClient;

    public LocationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // GET /api/locations
    public async Task<ApiResult<List<Location>>> GetLocationsAsync()
    {
        try
        {
            var locations =
                await _httpClient.GetFromJsonAsync<List<Location>>(BaseUrl);

            return ApiResult<List<Location>>.Ok(
                locations ?? new List<Location>());
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<List<Location>>.Fail(
                "Could not load locations. Please try again later.");
        }
    }

    // GET /api/locations/{id}
    public async Task<ApiResult<Location>> GetLocationAsync(int id)
    {
        try
        {
            var response =
                await _httpClient.GetAsync($"{BaseUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ApiResult<Location>.Fail(
                    "This location could not be found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<Location>.Fail(
                    ServerError(response));
            }

            var location =
                await response.Content.ReadFromJsonAsync<Location>();

            return location is null
                ? ApiResult<Location>.Fail(
                    "The server returned no location data.")
                : ApiResult<Location>.Ok(location);
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<Location>.Fail(
                "Could not reach the Locations API. Please try again later.");
        }
    }

    private static bool IsApiProblem(Exception ex) =>
        ex is HttpRequestException
        or TaskCanceledException
        or JsonException;

    private static string ServerError(
        HttpResponseMessage response) =>
        $"The server returned an error ({(int)response.StatusCode}). Please try again.";
}