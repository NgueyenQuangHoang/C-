using OOP_Practice.Models;

namespace OOP_Practice.Services;

// Service quản lý sản phẩm
//
// Thuộc tính:
//   Products (List<Product>) - private, danh sách tất cả sản phẩm
//
// Phương thức:
//   AddProduct(Product product)              - Thêm sản phẩm (validate: giá > 0)
//   GetAllProducts()                         - Hiển thị tất cả sản phẩm
//   FindByName(string keyword) -> List<Product> - Tìm sản phẩm theo tên (chứa keyword)
//   FindById(string id) -> Product?          - Tìm sản phẩm theo mã
//   RemoveProduct(string productId)          - Xóa sản phẩm
//   UpdateStock(string productId, int newStock) - Cập nhật tồn kho

public class ProductService
{
    // TODO: private List<Product>
    private List<Product> products = new();
    public List<Product> Products
    {
        get { return products; }
        set { products = value; }
    }
    // TODO: Các phương thức trên
    public void AddProduct(Product product)
    {
        if (product.Price <= 0)
        {
            Console.WriteLine("Price must be greater than 0.");
            return;
        }
        products.Add(product);
    }
    public List<Product> GetAllProducts()
    {
        return products;
    }

    public Product? FindById(string id)
    {
        return products.FirstOrDefault(p => p.ProductId == id);
    }
    public List<Product> FindByName(string keyword)
    {
        return products.Where(p => p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
    }
    public void RemoveProduct(string productId)
    {
        products.RemoveAll(p => p.ProductId == productId);
    }
    public void UpdateStock(string productId, int newStock)
    {
        var product = FindById(productId);
        if (product != null)
        {
            product.Stock = newStock;
        }
    }

}