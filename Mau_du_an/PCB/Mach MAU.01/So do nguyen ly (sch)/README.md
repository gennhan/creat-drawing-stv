# So do nguyen ly (sch) — ảnh sơ đồ cho tờ BS

Tên thư mục phải chứa **`sch`** hoặc **`so do`** (có dấu cũng được). Mỗi trang sơ đồ **một file ảnh** → một tờ BS.

```text
So do nguyen ly (sch)\
├── 01.jpg      ← BS tờ 1
├── 02.jpg      ← BS tờ 2
└── 03.jpg      ← BS tờ 3
```

| Yêu cầu | Chi tiết |
| :--- | :--- |
| Định dạng | `.jpg`, `.jpeg`, `.png`, `.bmp` |
| Độ phân giải | Khoảng 2000 × 3300 px / trang (ảnh xuất từ Altium là đủ để in A3) |
| Thứ tự | Xếp theo **tên file**: đặt `01`, `02`… (2 chữ số, vì `10` xếp trước `2`) |
| Hướng | Ảnh dọc → tờ A3 đứng; ảnh ngang → A3 ngang |
| Ảnh khác | Ảnh layout PCB (màu xanh lá, tím, vàng ô liu của Altium) để chung cũng được: rule tự bỏ. Nên để riêng ra thư mục khác cho gọn |

Xuất ảnh từ Altium: *File > Smart PDF* rồi chuyển từng trang PDF sang ảnh, hoặc *File > Export > Save As image*. Ảnh được **nhúng** vào bản vẽ, nên sau đó dời / xóa thư mục ảnh không ảnh hưởng.
