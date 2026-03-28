using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// Sản phẩm Đồ ăn - kế thừa từ Product
//
// INHERITANCE: FoodProduct : Product
// POLYMORPHISM: override DisplayInfo() để hiển thị thêm ExpiredDate
//
// Thuộc tính riêng:
//   ExpiredDate (DateTime) - Ngày hết hạn
//
// Phương thức:
//   override DisplayInfo()
//   IsExpired() -> bool - Kiểm tra sản phẩm đã hết hạn chưa (so với DateTime.Now)

public class FoodProduct : Product
{
    // TODO: Thuộc tính ExpiredDate
    private DateTime expiredDate;
    public DateTime ExpiredDate
    {
        get { return expiredDate; }
        set { expiredDate = value; }
    }

    // TODO: Constructor
    public FoodProduct(string productId, string productName, decimal price, int stock, string sellerId, DateTime expiredDate)
        : base(productId, productName, price, stock, sellerId)
    {
        Kind = Enums.Kind.Food;
        this.expiredDate = expiredDate;
    }
    // TODO: Override DisplayInfo()
    public override void DisplayInfo()
    {
        Console.WriteLine($"[Food Product] ID: {ProductId}, Name: {ProductName}, Price: {Price}, Expired Date: {expiredDate.ToShortDateString()}");
    }
    // TODO: IsExpired()
    public bool IsExpired()
    {
        return DateTime.Now > expiredDate;
    }
}
