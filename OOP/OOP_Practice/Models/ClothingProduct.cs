using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// Sản phẩm Quần áo - kế thừa từ Product
//
// INHERITANCE: ClothingProduct : Product
// POLYMORPHISM: override DisplayInfo() để hiển thị thêm Size, Color
//
// Thuộc tính riêng:
//   Size  (string) - Kích cỡ (S, M, L, XL...)
//   Color (string) - Màu sắc
//
// Phương thức:
//   override DisplayInfo() - gọi base.DisplayInfo() rồi in thêm Size, Color

public class ClothingProduct : Product
{
    // TODO: Thuộc tính Size, Color
    private string size;
    private string color;
    public string Size
    {
        get { return size; }
        set { size = value; }
    }
    public string Color
    {
        get { return color; }
        set { color = value; }
    }
    // TODO: Constructor (gọi base constructor)
    public ClothingProduct(string productId, string productName, decimal price, int stock, string sellerId, string size, string color)
        : base(productId, productName, price, stock, sellerId)
    {
        Kind = Enums.Kind.Clothing;
        this.size = size;
        this.color = color;
    }

    // TODO: Override DisplayInfo()
    public override void DisplayInfo()
    {
        Console.WriteLine($"[Clothing Product] ID: {ProductId}, Name: {ProductName}, Price: {Price}, Size: {size}, Color: {color}");
    }
}
