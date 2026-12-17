# 01_Ten cum — thư mục mẫu của một cụm

Đổi tên thành `<STT>_<Tên cụm không dấu>`, ví dụ `02_Hop dieu khien`. Đặt vào đây:

| File | Part Number | Comments | Rule tạo |
| :--- | :--- | :--- | :--- |
| `<PN cụm> - <Tên cụm>.iam` | đuôi `.00`, ví dụ `AA.XX.01.02.00.00` | `Hộp điều khiển trung gian` | BK + BL |
| `<PN> - <Tên chi tiết>.ipt` (mỗi chi tiết gia công) | `AA.XX.01.02.00.01`, `.02`… | `Thân hộp` | Bản vẽ chi tiết |
| Chi tiết mua, vít, Content Center | để trống / BOM *Purchased* | `Vít M4x10` | Dòng *SẢN PHẨM MUA* |
| Mô hình mạch (nếu cụm có mạch) | đặt ở `PCB\Mach <mã>\Mo hinh 3D\`, chỉ **lắp** vào cụm này | | Bộ bản vẽ mạch |

Thứ tự tờ trong tập bản vẽ theo bảng kê của cụm: BK, BL → các đơn vị lắp (kể cả mạch, mỗi cái kèm toàn bộ bản vẽ của nó) → các chi tiết; trong mỗi nhóm xếp theo Part Number.
