using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public class Car
{
    public int Id { get; set; }

    // Rules from the brief: required, 5–20 characters
    [Required(ErrorMessage = "Registration number is required.")]
    [StringLength(20, MinimumLength = 5,
        ErrorMessage = "Registration number must be 5 to 20 characters.")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Make is required.")]
    [StringLength(50,
        ErrorMessage = "Make cannot exceed 50 characters.")]
    public string Make { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model is required.")]
    [StringLength(50,
        ErrorMessage = "Model cannot exceed 50 characters.")]
    public string Model { get; set; } = string.Empty;

    [Range(1990, 2035,
        ErrorMessage = "Year must be between 1990 and 2035.")]
    public int Year { get; set; }

    [Range(1, 1000,
        ErrorMessage = "Daily rate must be between €1 and €1000.")]
    public decimal DailyRate { get; set; }

    public bool Available { get; set; }

    [Required(ErrorMessage = "Fuel type is required.")]
    [StringLength(20,
        ErrorMessage = "Fuel type cannot exceed 20 characters.")]
    public string FuelType { get; set; } = string.Empty;
}