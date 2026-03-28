using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// Lớp Người bán - kế thừa từ User
//
// INHERITANCE: Seller : User
//
// Thuộc tính riêng:
//   Products (List<Product>) - Danh sách sản phẩm mà người bán đăng bán
//
// Phương thức:
//   AddProduct(Product product)    - Thêm sản phẩm vào danh sách bán
//   RemoveProduct(string productId) - Xóa sản phẩm
//   ShowProducts()                 - Hiển thị tất cả sản phẩm đang bán
//   override DisplayInfo()         - Hiển thị info người bán + số sản phẩm

public class Seller : User
{
    // TODO: Thuộc tính List<Product>
    private List<Product> products;
    public List<Product> Products
    {
        get { return products; }
        set { products = value; }
    }
    // TODO: Constructor
    public Seller(string id, string name, string email, string password) : base(id, name, email, password)
    {
        Role = Enums.Role.Seller;
        products = new List<Product>();
    }  
    // TODO: Các phương thức quản lý sản phẩm
    public void AddProduct(Product product)
    {
        products.Add(product);
    }
    public void RemoveProduct(string productId)
    {
        products.RemoveAll(p => p.ProductId == productId);
    }
    public void ShowProducts()
    {        Console.WriteLine($"Products of Seller {Name}:");
        foreach (var product in products)        {
            product.DisplayInfo();
        }
    }
    // TODO: Override DisplayInfo()
    public override void DisplayInfo()
    {
        Console.WriteLine($"[Seller] ID: {Id}, Name: {Name}, Email: {Email}, Number of Products: {products.Count}");
    }
}
