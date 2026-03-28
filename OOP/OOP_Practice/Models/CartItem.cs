namespace OOP_Practice.Models;

// Đại diện cho 1 mục trong giỏ hàng (1 sản phẩm + số lượng)
//
// Thuộc tính:
//   Product  (Product) - Sản phẩm
//   Quantity (int)     - Số lượng mua
//
// Phương thức:
//   GetSubTotal() -> decimal - Tính thành tiền = Price * Quantity

public class CartItem
{
    // TODO: Thuộc tính Product, Quantity
    private Product product;
    private int quantity;
    public Product Product
    {
        get { return product; }
        set { product = value; }
    }
    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }
    // TODO: Constructor
    public CartItem(Product product, int quantity)
    {
        this.product = product;
        this.quantity = quantity;
    }
    // TODO: GetSubTotal()
    public decimal GetSubTotal()
    {
        return product.Price * quantity;
    }
}
