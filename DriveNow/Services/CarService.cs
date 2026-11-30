using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;


public class CarService
{
    private const string BaseUrl = "https://egolance.com/api/cars";
    private readonly HttpClient _httpClient;

    public CarService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // GET /api/cars
    public async Task<ApiResult<List<Car>>> GetCarsAsync()
    {
        try
        {
            var cars = await _httpClient.GetFromJsonAsync<List<Car>>(BaseUrl);
            return ApiResult<List<Car>>.Ok(cars ?? new List<Car>());
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<List<Car>>.Fail("Could not load cars. Please try again later.");
        }
    }

    // GET /api/cars/{id}
    public async Task<ApiResult<Car>> GetCarAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return ApiResult<Car>.Fail("This car could not be found.");

            if (!response.IsSuccessStatusCode)
                return ApiResult<Car>.Fail(ServerError(response));

            var car = await response.Content.ReadFromJsonAsync<Car>();
            return car is null
                ? ApiResult<Car>.Fail("The server returned no car data.")
                : ApiResult<Car>.Ok(car);
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<Car>.Fail("Could not reach the Cars API. Please try again later.");
        }
    }

    // POST /api/cars
    public async Task<ApiResult<bool>> CreateCarAsync(Car car)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, car);

            if (response.IsSuccessStatusCode)
                return ApiResult<bool>.Ok(true);

            // Business rule: registration number must be unique.
            if (response.StatusCode == HttpStatusCode.Conflict)
                return ApiResult<bool>.Fail("A car with this registration number already exists.");

            if (response.StatusCode == HttpStatusCode.BadRequest)
                return ApiResult<bool>.Fail("The car details are not valid. Please check the form.");

            return ApiResult<bool>.Fail(ServerError(response));
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<bool>.Fail("Could not reach the Cars API. Please try again later.");
        }
    }

    // PUT /api/cars/{id}
    public async Task<ApiResult<bool>> UpdateCarAsync(Car car)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{car.Id}", car);

            if (response.IsSuccessStatusCode)
                return ApiResult<bool>.Ok(true);

            if (response.StatusCode == HttpStatusCode.Conflict)
                return ApiResult<bool>.Fail("Another car already uses this registration number.");

            if (response.StatusCode == HttpStatusCode.BadRequest)
                return ApiResult<bool>.Fail("The car details are not valid. Please check the form.");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return ApiResult<bool>.Fail("This car no longer exists.");

            return ApiResult<bool>.Fail(ServerError(response));
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<bool>.Fail("Could not reach the Cars API. Please try again later.");
        }
    }

    // DELETE /api/cars/{id}
    public async Task<ApiResult<bool>> DeleteCarAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
                return ApiResult<bool>.Ok(true);

            // Business rule: a car with active bookings cannot be deleted.
            if (response.StatusCode == HttpStatusCode.Conflict)
                return ApiResult<bool>.Fail("This car has active bookings and cannot be deleted.");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return ApiResult<bool>.Fail("This car no longer exists.");

            return ApiResult<bool>.Fail(ServerError(response));
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<bool>.Fail("Could not reach the Cars API. Please try again later.");
        }
    }

    // --- Helpers (private: only this class uses them) ---

    // Network down, timeout, SSL problem, or JSON in an unexpected shape.
    private static bool IsApiProblem(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or JsonException;

    private static string ServerError(HttpResponseMessage response) =>
        $"The server returned an error ({(int)response.StatusCode}). Please try again.";
}