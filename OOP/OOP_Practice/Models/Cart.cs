namespace OOP_Practice.Models;

// Giỏ hàng của khách hàng
//
// ENCAPSULATION: List<CartItem> để private, thao tác qua method
//
// Thuộc tính:
//   Items (List<CartItem>) - private, danh sách các mục trong giỏ
//
// Phương thức:
//   AddItem(Product product, int quantity)    - Thêm sản phẩm vào giỏ
//     + Validate: quantity > 0, quantity <= product.Stock
//     + Nếu sản phẩm đã có trong giỏ -> cộng thêm số lượng
//   RemoveItem(string productId)              - Xóa sản phẩm khỏi giỏ
//   ShowCart()                                - Hiển thị giỏ hàng
//   GetTotal() -> decimal                    - Tính tổng tiền toàn bộ giỏ
//   GetItems() -> List<CartItem>             - Trả về danh sách items (để tạo đơn hàng)
//   Clear()                                  - Xóa toàn bộ giỏ (sau khi tạo đơn hàng)

public class Cart
{
    // TODO: private List<CartItem>
    private List<CartItem> items;
    public List<CartItem> Items
    {
        get { return items; }
        set { items = value; }
    }
    // TODO: Các phương thức trên
    public Cart()
    {
        items = new List<CartItem>();
    }
    public void AddItem(Product product, int quantity)
    {
        // Implementation for adding item to cart
        if (quantity <= 0 || quantity > product.Stock)
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }
        var existingItem = items.Find(i => i.Product.ProductId == product.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            items.Add(new CartItem(product, quantity));
        }
    }
    public void RemoveItem(string productId)
    {
        items.RemoveAll(i => i.Product.ProductId == productId);
    }
    public void ShowCart()
    {
        Console.WriteLine("Cart Items:");
        foreach (var item in items)
        {
            Console.WriteLine($"Product: {item.Product.ProductName}, Quantity: {item.Quantity}, Subtotal: {item.GetSubTotal()}");
        }
    }
    public decimal GetTotal()
    {
        decimal total = 0;
        foreach (var item in items)
        {
            total += item.GetSubTotal();
        }
        return total;
    }
    public List<CartItem> GetItems()
    {
        return items;
    }
    public void Clear()
    {
        items.Clear();
    }
}
