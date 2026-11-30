using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public class BookingService
{
    private const string BaseUrl = "https://egolance.com/api/bookings";

    private readonly HttpClient _httpClient;

    public BookingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // GET /api/bookings
    public async Task<ApiResult<List<Booking>>> GetBookingsAsync()
    {
        try
        {
            var bookings =
                await _httpClient.GetFromJsonAsync<List<Booking>>(BaseUrl);

            return ApiResult<List<Booking>>.Ok(
                bookings ?? new List<Booking>());
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<List<Booking>>.Fail(
                "Could not load bookings. Please try again later.");
        }
    }

    // GET /api/bookings/{id}
    public async Task<ApiResult<Booking>> GetBookingAsync(int id)
    {
        try
        {
            var response =
                await _httpClient.GetAsync($"{BaseUrl}/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ApiResult<Booking>.Fail(
                    "This booking could not be found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<Booking>.Fail(
                    ServerError(response));
            }

            var booking =
                await response.Content.ReadFromJsonAsync<Booking>();

            return booking is null
                ? ApiResult<Booking>.Fail(
                    "The server returned no booking data.")
                : ApiResult<Booking>.Ok(booking);
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<Booking>.Fail(
                "Could not reach the Bookings API. Please try again later.");
        }
    }

    // POST /api/bookings
    public async Task<ApiResult<bool>> CreateBookingAsync(
        Booking booking)
    {
        try
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    BaseUrl,
                    booking);

            if (response.IsSuccessStatusCode)
            {
                return ApiResult<bool>.Ok(true);
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                return ApiResult<bool>.Fail(
                    "This car is already booked for the selected dates.");
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return ApiResult<bool>.Fail(
                    "The booking details are not valid.");
            }

            return ApiResult<bool>.Fail(
                ServerError(response));
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<bool>.Fail(
                "Could not reach the Bookings API. Please try again later.");
        }
    }

    // DELETE /api/bookings/{id}
    public async Task<ApiResult<bool>> DeleteBookingAsync(
        int id)
    {
        try
        {
            var response =
                await _httpClient.DeleteAsync(
                    $"{BaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return ApiResult<bool>.Ok(true);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ApiResult<bool>.Fail(
                    "This booking no longer exists.");
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                return ApiResult<bool>.Fail(
                    "This booking cannot be deleted.");
            }

            return ApiResult<bool>.Fail(
                ServerError(response));
        }
        catch (Exception ex) when (IsApiProblem(ex))
        {
            return ApiResult<bool>.Fail(
                "Could not reach the Bookings API. Please try again later.");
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