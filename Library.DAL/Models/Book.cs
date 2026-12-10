using System.ComponentModel.DataAnnotations;

namespace Library.DAL.Models;

public class Book : BaseEntity
{
    [Required(ErrorMessage = "Title is Required!")]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string ISBN { get; set; } = null!;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 10000)]
    public int Quantity { get; set; }

    [MaxLength(100)]
    public string? Publisher { get; set; }
}