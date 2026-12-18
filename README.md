# de03 - ShoppingWeb (ASP.NET MVC + EF Core)

Ung dung web hien thi danh sach san pham theo danh muc.

## Chay local
1. Cai .NET 8 SDK va SQL Server
2. Sua ConnectionStrings trong appsettings.json
3. dotnet run

## Chay bang Docker
docker compose up --build
Mo http://localhost:8080/SanPham

## Deploy
Push hoac merge vao nhanh main -> GitHub Actions build va goi Deploy Hook -> Render.
## Docker
docker compose up --build   (mo http://localhost:8080/SanPham)