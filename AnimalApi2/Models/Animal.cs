namespace AnimalApi.Models;

using System.ComponentModel.DataAnnotations;

public class Animal
{
    [Required]
    public string Id { get; set; } = "";

    public string Species { get; set; } = "";

    [Required]
    public string Name { get; set; } = "";
    [Range(0, 200)]
    public int Age { get; set; }
}