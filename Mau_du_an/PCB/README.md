# ③ PCB — nguồn cho bản vẽ mạch điện tử

**Mỗi mạch một thư mục**, tên chứa **mã mạch** = phần sau chữ *Mạch* trong Comments của mô hình mạch (`Mạch TBTT.01` → mã `TBTT.01` → thư mục `Mach TBTT.01`). Rule tìm thư mục theo tên này (bỏ dấu, không phân biệt hoa thường), nên đặt tên đúng là đủ, không phải cấu hình gì.

```text
PCB\
├── Mach TBTT.01\                     ← xem README trong thư mục mẫu "Mach MAU.01"
│   ├── Mo hinh 3D\
│   ├── BOM\
│   └── So do nguyen ly (sch)\
├── Mach TBMT.01\
└── ...
```

## Bản vẽ rule tạo cho mỗi mạch

| Tờ | Nguồn |
| :--- | :--- |
| BK (bảng kê mạch) | Tự sinh: TÀI LIỆU (BL, KM, BS) + CHI TIẾT (tấm mạch `.01`) |
| BL (bản vẽ lắp) | `Mo hinh 3D\` — mô hình mạch |
| KM (thống kê linh kiện) | `BOM\` |
| BS (sơ đồ nguyên lý) | `So do nguyen ly (sch)\` |
| Tấm mạch `.01` (3 tờ: mặt trên, mặt dưới, lỗ khoan) | `Mo hinh 3D\` — tấm mạch trong mô hình |

## Lưu ý

- Hai mạch dùng chung một bộ thiết kế Altium (ví dụ TBTT và TBMT): vẫn **chép thành hai thư mục** mang đúng mã từng mạch.
- Đặt mô hình mạch (sau khi import STEP) **trong** `Mach <mã>\Mo hinh 3D\`: khi đó rule tìm được nguồn bằng cả hai cách (theo tên thư mục và theo vị trí file mô hình).
- Rule tìm `PCB\` trong thư mục chứa `.iam` tổng và tối đa 2 cấp cha (`MACH_CAP_CHA`), sâu 4 cấp thư mục.
- Lựa chọn nguồn (sau hộp thoại *Mạch điện tử*) được nhớ trong `.iam` tổng; đổi file BOM / ảnh thì chọn lại ở hộp thoại lần chạy sau.
