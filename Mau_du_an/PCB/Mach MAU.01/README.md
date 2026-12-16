# Mach MAU.01 — thư mục mẫu của một mạch

Đổi `MAU.01` thành mã mạch thật (ví dụ `Mach TBTT.01`). Ba thư mục con:

| Thư mục | Cần có | Rule dùng làm |
| :--- | :--- | :--- |
| [`Mo hinh 3D\`](Mo%20hinh%203D/README.md) | File STEP Altium + mô hình mạch `.iam` / `.ipt` đã import | BL, tấm mạch 3 tờ |
| [`BOM\`](BOM/README.md) | `Bill of Materials-<tên>.xlsx` hoặc `.csv` | Tờ KM |
| [`So do nguyen ly (sch)\`](So%20do%20nguyen%20ly%20(sch)/README.md) | Ảnh sơ đồ `01.jpg`, `02.jpg`… | Tờ BS |

Rule nhận thư mục này nhờ tên chứa `MAU.01`, nhận BOM nhờ tên file chứa `Bill of Materials` (hoặc nằm trong thư mục `BOM`), nhận ảnh nhờ tên thư mục chứa `sch` (hoặc `so do`).
