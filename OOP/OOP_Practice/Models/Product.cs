using OOP_Practice.Enums;

namespace OOP_Practice.Models;

// LỚP CHA - Đại diện cho sản phẩm
//
// ENCAPSULATION: thuộc tính private, truy cập qua property
// INHERITANCE: ClothingProduct, PhoneProduct, FoodProduct kế thừa từ đây
//
// Thuộc tính:
//   ProductId   (string)  - Mã sản phẩm
//   ProductName (string)  - Tên sản phẩm
//   Price       (decimal) - Giá (dùng decimal cho tiền tệ, chính xác hơn double)
//   Stock       (int)     - Số lượng tồn kho
//   SellerId    (string)  - Mã người bán
//
// Phương thức:
//   DisplayInfo()          - virtual, hiển thị thông tin sản phẩm
//   UpdateStock(int quantity) - Cập nhật tồn kho (kiểm tra không cho âm)

public class Product
{
    // TODO: Khai báo thuộc tính private + property
    private string productId;
    private string productName;
    private Kind kind;
    private decimal price;
    private int stock;
    private string sellerId;
    public string ProductId
    {
        get { return productId; }
        set { productId = value; }
    }
    public string ProductName
    {
        get { return productName; }
        set { productName = value; }
    }
    public Kind Kind
    {
        get { return kind; }
        protected set { kind = value; }
    }
    public decimal Price
    {
        get { return price; }
        set { price = value; }
    }
    public int Stock
    {
        get { return stock; }
        set { stock = value; }
    }
    public string SellerId
    {
        get { return sellerId; }
        set { sellerId = value; }
    }
    // TODO: Constructor
    public Product(string productId, string productName, decimal price, int stock, string sellerId)
    {
        this.productId = productId;
        this.productName = productName;
        this.price = price;
        this.stock = stock;
        this.sellerId = sellerId;
    }
    // TODO: virtual DisplayInfo()
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Product ID: {productId}, Name: {productName}, Kind: {kind}, Price: {price}, Stock: {stock}, Seller ID: {sellerId}");
    }
    // TODO: UpdateStock() - validate: không cho stock < 0
    public void UpdateStock(int quantity)
    {
        if (stock + quantity < 0)
        {
            Console.WriteLine("Error: Stock cannot be negative.");
        }
        else
        {
            stock += quantity;
            Console.WriteLine($"Stock updated. New stock: {stock}");
        }
    }
}
