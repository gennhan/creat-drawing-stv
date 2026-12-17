# ② Cum — cụm con và chi tiết cơ khí

Mỗi cụm cấp 1 một thư mục `<STT>_<Tên cụm>`, ví dụ `01_Cot truyen nhan`, `02_Hop dieu khien`. Cụm cấp 2 đặt trong thư mục của cụm cha (hoặc thư mục riêng cùng cấp, tùy thói quen — rule đi theo **BOM**, không theo thư mục).

```text
Cum\
└── 01_<Tên cụm>\
    ├── AA.XX.01.00.00.00 - <Tên cụm>.iam          ← cụm (đuôi .00): BK + BL
    ├── AA.XX.01.00.00.01 - <Tên chi tiết>.ipt     ← bản vẽ chi tiết
    ├── AA.XX.01.00.00.02 - <Tên chi tiết>.ipt
    ├── Vit M4x10.ipt                              ← Content Center / mua: không xuất 2D
    └── 01.01_<Tên cụm con>\
        └── AA.XX.01.01.00.00 - <Tên cụm con>.iam
```

## iProperties cần điền

| iProperty | Cụm `.iam` | Chi tiết `.ipt` | Dùng cho |
| :--- | :---: | :---: | :--- |
| **Part Number** | ✅ đuôi `.00` | ✅ | Ký hiệu, phân loại, tên tờ |
| **Comments** | ✅ | ✅ | Tên gọi trong bảng kê, tên tờ |
| **Description** | ✅ | ✅ | Tên gọi dự phòng, ô mô tả (tùy template) |
| **Subject** | ✅ | ✅ | Ô tên lớn của khung tên, dòng *TÀI LIỆU* của bảng kê |
| **Project** | ✅ | ✅ | Ô trên cùng của khung tên (tên cụm cha / sản phẩm) |
| **Material** | — | ✅ (không để *Generic*) | Ô vật liệu khung tên bản vẽ chi tiết |

Rule kiểm tra các iProperty này trước khi xuất và liệt kê file thiếu trong hộp xác nhận.

## Cấu trúc BOM

- Bật **Structured BOM** (rule tự bật nếu chưa).
- Chi tiết mua: BOM Structure = **Purchased** hoặc để trống Part Number → nhóm *SẢN PHẨM MUA*, không xuất 2D.
- Chi tiết tham khảo / phantom: **Reference** / **Phantom** → bỏ qua.
- Một file dùng ở nhiều cụm chỉ được vẽ một lần, ở cụm gặp đầu tiên.

> [!NOTE]
> Một `.iam` **không** có đuôi `.00` (ví dụ cụm hàn) được coi là chi tiết và có bản vẽ chi tiết riêng.
