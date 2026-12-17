# Mo hinh 3D — mô hình mạch

```text
Mo hinh 3D\
├── MAU V1.step                 ← xuất từ Altium (File > Export > STEP 3D)
├── MAU V1.iam                  ← Inventor import STEP (hoặc 1 file .ipt nhiều body)
├── Board.iam / Board.ipt       ← tấm mạch (Altium đặt tên "Board")
└── R1.iam, C3.iam, U1.iam…     ← linh kiện (tên theo ký hiệu)
```

## iProperties của file mạch (`MAU V1.iam`)

| iProperty | Giá trị | Ví dụ |
| :--- | :--- | :--- |
| **Part Number** | PN mạch, đuôi `.00` | `AA.TB-MP-HLCTĐK.01.02.01.00` |
| **Comments** | Bắt đầu bằng **Mạch** + mã mạch | `Mạch TBTT.01` |
| **Subject** | Tên hiện ở khung tên | `MẠCH TBTT.01` |
| **Project** | Tên cụm cha (ô trên cùng khung tên BL) | `HỘP ĐIỀU KHIỂN TRUNG GIAN` |

Tấm mạch mang PN `….01` do rule tự đặt (đổi đuôi `.00` → `.01`), **không cần** sửa iProperties của `Board`.

## Yêu cầu hình học

- Tấm mạch là linh kiện **mỏng** (dày ≤ 6 mm, `MACH_DAY_TAM_MAX`) có diện tích lớn nhất; tên `Board…` được ưu tiên.
- Mặt có nhiều linh kiện = *mặt trên* (tờ tấm mạch 1/3); mặt ngược lại = tờ 2/3; tờ 3/3 ẩn linh kiện, chỉ còn tấm mạch và lỗ.
- Linh kiện để BOM Structure **Normal** trong mô hình mạch (rule không xuất bản vẽ linh kiện, chỉ dùng BOM Altium cho tờ KM).
- Mô hình mạch được lắp vào cụm cha như một linh kiện bình thường (ví dụ `Cum\02_Hop dieu khien\…iam`).
