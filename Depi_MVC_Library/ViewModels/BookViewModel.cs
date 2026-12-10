using System.ComponentModel.DataAnnotations;

namespace Library.PL.ViewModels;

public class BookViewModel
{
    public int Id { get; set; }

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
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Range(0, 10000)]
    public int Quantity { get; set; }

    [MaxLength(100)]
    public string? Publisher { get; set; }

    public IFormFile? Image { get; set; }
    public string? ImageName { get; set; }
}