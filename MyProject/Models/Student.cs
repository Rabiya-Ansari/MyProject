using System.ComponentModel.DataAnnotations;

public class Student
{
    [Required]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Range(5, 25, ErrorMessage = "Age must be between 5 and 25.")]
    public int Age { get; set; }
}