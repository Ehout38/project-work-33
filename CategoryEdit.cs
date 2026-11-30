using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Models;

public class CategoryEdit
{
    public int Id { get; set; }
    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;
}
