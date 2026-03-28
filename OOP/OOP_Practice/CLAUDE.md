# OOP Practice - C# E-commerce Console App

## Project overview
Dự án thực hành OOP bằng C# với mô hình e-commerce đơn giản (console app).

## Architecture
- **Models/**: User, Product và các lớp con (Customer, Seller, Admin, PhoneProduct, ClothingProduct, FoodProduct)
- **Enums/**: Role (Customer, Seller, Admin), Kind (Electronics, Clothing, Food), OrderStatus
- **Interfaces/**: IPaymentMethod
- **Services/**: UserService, ProductService, OrderService

## Conventions
- Enum được dùng cho Role và Kind — lớp con tự gán trong constructor, không truyền qua parameter
- Property enum dùng `protected set` để chỉ lớp con gán được
- Khi property trùng tên enum (VD: `Role`, `Kind`), dùng `Enums.Role.X` / `Enums.Kind.X` để tránh conflict
- Tiếng Việt cho comment, tiếng Anh cho code
