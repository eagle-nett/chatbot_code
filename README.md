# 💬 Chatbot Website

Website chatbot nội bộ giúp nhân viên tìm kiếm thông tin và hỏi đáp nhanh chóng theo dữ liệu công ty. Dựa vào phân quyền được đưa vào của công ty.

<img width="1915" height="1032" alt="image" src="https://github.com/user-attachments/assets/240a95c7-f8f0-407d-9138-463082c0ba7b" />


## 🚀 Tính năng
- Trò chuyện với AI bằng tiếng Việt và tiếng Anh.
- Tìm kiếm thông tin theo tài liệu nội bộ (RAG).
- Phân quyền người dùng (nhân viên, quản lý, admin).
- Giao diện đơn giản, dễ sử dụng.
- Xong quyền admin ( xác thực 2 bước: 2025 xóa admin)
- Quản lý nhân viên edit, xóa dc admin
- Đã xong up xem xóa file
- Xong quyền admin, và bảo mật xác thực khi xóa hoặc edit admin

Đọc và trích xuất nội dung từ tài liệu nội bộ (Word, PDF, Excel)

Phân quyền người dùng (ai được hỏi gì, xem tài liệu nào)

Giao diện admin để thêm / sửa / xóa tài liệu

Giao diện chat giống ChatGPT

Bot trả lời dựa trên dữ liệu nội bộ, không phải kiến thức chung

Triển khai nội bộ (self-host) hoặc có thể mở ra ngoài (tùy ý)

## 🛠️ Công nghệ
- **Backend**: ASP.NET Core MVC
- **Frontend**: Razor View + Bootstrap
- **CSDL**: SQL Server / PostgreSQL
- **AI**: OpenAI API / Azure OpenAI
- **Triển khai**: Docker / IIS / Linux server

## 📦 Cài đặt
1. biến môi trường (Khi tạo mới dành cho máy chưa có biến mt)
   
    dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
    
    dotnet add package Microsoft.EntityFrameworkCore.SqlServer
    
    dotnet add package Microsoft.EntityFrameworkCore.Tools
    
    dotnet tool install --global dotnet-ef
    
    dotnet ef database drop -f
    
    dotnet ef migrations add InitialCreate
    
    dotnet ef database update

3. khởi tạo csdl ( Khi cần chạy lại cập nhật)
- dotnet ef database update

3. Chạy ứng dụng song song
  - dotnet watch run
    
    <img width="1428" height="884" alt="image" src="https://github.com/user-attachments/assets/6aebcb67-8c31-489e-a6fe-07548589bbd4" />


## 🚀 Rút ra sau khi sử dụng
- Hiện tại đã hoàn thành xong
- Đang sử dụng gpt 3.5 turbo nên mỗi lần tốn:
  + Chi phí input token: khoảng $0,0015 / 1.000 tokens
  + Chi phí output token: khoảng $0,002 / 1.000 tokens
- Đã test, sử dụng gpt 4.0 nên mỗi lần tốn:
  + Chi phí input token: khoảng $0,030 / 1.000 tokens
  + Chi phí output token: khoảng $0,060 / 1.000 tokens
=> gpt 4.0 > gpt 3.5 gấp 20 lần

Cần tối ưu chi phí nếu muốn sử dụng lâu dài

> Lưu ý: cần nhập Key API ở appsettings.json
