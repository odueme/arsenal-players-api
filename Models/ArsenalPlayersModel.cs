namespace ArsenalPlayerApi.Model;

using System.ComponentModel.DataAnnotations;

public class ArsenalPLayer
{
    [Required]
    public string Id { get; set; } = "";
    [Required]
    public string Name { get; set; } = "";
    public string Country { get; set; } = "";

    [Range(0, 40)]
    public int Age { get; set; }
}