using OnlineShop.Models;

namespace OnlineShop.Models;

public class ProductPage
{
    public List<Product> Products { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
}
