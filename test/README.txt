PROJECT QLYDOAN CLEAN FROM ZERO

File quan trọng:
- QLYDOAN_CLEAN_FROM_ZERO.csproj
- Program.cs
- KetNoiDB.cs
- FormDangNhap.cs
- FormMain.cs
- TaoDatabase_QLYDOAN.sql

Cách chạy:

1. Giải nén file zip.
2. Mở SQL Server Management Studio.
3. Chạy file TaoDatabase_QLYDOAN.sql.
4. Mở Visual Studio.
5. Chọn Open a project or solution.
6. Mở file QLYDOAN_CLEAN_FROM_ZERO.csproj.
7. Bấm Build > Rebuild Solution.
8. Bấm Start.

Tài khoản mẫu:
admin / 123
manager / 456
user1 / 111
user2 / 222
staff / 333

Nếu lỗi kết nối SQL:
- Mở KetNoiDB.cs
- Sửa Data Source cho đúng máy bạn.

Ví dụ:
Data Source=.\SQLEXPRESS
Data Source=localhost
Data Source=(localdb)\MSSQLLocalDB

Lưu ý:
Project này KHÔNG có Form1, KHÔNG có Designer, nên tránh lỗi Form1.Designer.cs.
