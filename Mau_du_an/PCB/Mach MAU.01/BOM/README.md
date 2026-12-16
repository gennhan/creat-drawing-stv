# BOM — bảng linh kiện cho tờ KM

Xuất từ Altium: *Reports > Bill of Materials* → Excel (`.xlsx`) hoặc `.csv`. Tên file chứa **`Bill of Materials`** (mặc định của Altium). Rule đọc **trang tính đầu tiên**, không cần cài Excel.

File mẫu: [`Bill of Materials-Mach MAU.01.csv`](Bill%20of%20Materials-Mach%20MAU.01.csv).

## Cột cần có (thứ tự tùy ý, dòng tiêu đề là dòng có chữ `Designator`)

| Cột | Bắt buộc | Ví dụ | Dùng cho |
| :--- | :---: | :--- | :--- |
| `Designator` | ✅ | `C3, C4, C5, C7` | Ký hiệu; 3 số liền trở lên gộp thành `C3–C5, C7` |
| `Comment` (hoặc `Name`, `Value`) | ✅ | `100nF`, `STM32F407VET6` | Giá trị / mã trong tên gọi |
| `Quantity` (hoặc `Qty`) | Nên có | `4` | Cột S.lượng (thiếu thì đếm ký hiệu) |
| `Footprint` | Nên có | `CAP-0805` | Cỡ vỏ: `Tụ điện 100nF 0805` |
| `Description` | Tùy | | Dự phòng khi không đoán được tên |

## Tên tiếng Việt rule tự đặt (theo chữ đầu ký hiệu)

| Ký hiệu | Tên | Ký hiệu | Tên |
| :--- | :--- | :--- | :--- |
| `R` | Điện trở `<giá trị> <vỏ>` | `C` | Tụ điện (`Cap Pol` → Tụ hóa) |
| `LED` | Đèn LED | `D` | Điốt |
| `Q` | Transistor trường | `L` | Cuộn cảm |
| `F` | Cầu chì tự phục hồi | `O`, `Y`, `X` | Thạch anh |
| `BZ` | Còi | `BT` | Nút bấm |
| `E` | Mô đun LoRa | `U`, `B`, `IC` | Vi mạch |
| `H`, `T`, `USB`… | Đầu nối (`Header 4` → *Đầu nối 4 chân*) | `IR`, `AT` | Mắt thu hồng ngoại, đầu nối ăng ten |

Linh kiện phải đoán tên (tụ hóa, pin, mô đun lạ, đầu nối không rõ) được liệt kê trong báo cáo cuối để sửa tay trên tờ KM.
