using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// Sản phẩm Điện thoại - kế thừa từ Product
//
// INHERITANCE: PhoneProduct : Product
// POLYMORPHISM: override DisplayInfo() để hiển thị thêm Brand, WarrantyMonths
//
// Thuộc tính riêng:
//   Brand          (string) - Thương hiệu (Apple, Samsung...)
//   WarrantyMonths (int)    - Số tháng bảo hành
//
// Phương thức:
//   override DisplayInfo()

public class PhoneProduct : Product
{
    // TODO: Thuộc tính Brand, WarrantyMonths
    private string brand;
    private int warrantyMonths;
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }
    public int WarrantyMonths
    {
        get { return warrantyMonths; }
        set { warrantyMonths = value; }
    }
    // TODO: Constructor
    public PhoneProduct(string productId, string productName, decimal price, int stock, string sellerId, string brand, int warrantyMonths)
        : base(productId, productName, price, stock, sellerId)
    {
        Kind = Enums.Kind.Electronics;
        this.brand = brand;
        this.warrantyMonths = warrantyMonths;
    }
    // TODO: Override DisplayInfo()
    public override void DisplayInfo()
    {
        Console.WriteLine($"[Phone Product] ID: {ProductId}, Name: {ProductName}, Kind: {Kind}, Price: {Price}, Brand: {brand}, Warranty Months: {warrantyMonths}");
    }
}
