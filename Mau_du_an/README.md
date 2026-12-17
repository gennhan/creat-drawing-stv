# 📁 Thư mục dự án mẫu

Bộ khung thư mục chuẩn cho một dự án dùng rule [`Creat_Drawing_STV`](../Creat_Drawing_STV.iLogicVb). Chép cả thư mục này, đổi tên thành mã dự án (ví dụ `HS-19102026`), rồi đặt mô hình vào đúng chỗ. Mỗi thư mục con có một `README.md` ghi rõ cần những file nào.

```text
<Mã dự án>\                                   ← thư mục dự án, nằm trong workspace của Project (.ipj)
├── <PN tổng> - <Tên sản phẩm>.iam            ← ① file lắp tổng: MỞ FILE NÀY ĐỂ CHẠY RULE
├── Cum\                                      ← ② cụm con và chi tiết cơ khí
│   ├── 01_<Tên cụm>\
│   │   ├── <PN cụm .00> - <Tên cụm>.iam
│   │   ├── <PN chi tiết> - <Tên chi tiết>.ipt
│   │   └── ...
│   └── 02_<Tên cụm>\ ...
├── PCB\                                      ← ③ mạch điện tử: mỗi mạch 1 thư mục, tên chứa MÃ MẠCH
│   └── Mach <MÃ>.01\                         ←    ví dụ "Mach TBTT.01"
│       ├── Mo hinh 3D\                       ←    STEP Altium + mô hình mạch .iam/.ipt (PN .00)
│       ├── BOM\                              ←    Bill of Materials-*.xlsx / .csv → tờ KM
│       └── So do nguyen ly (sch)\            ←    ảnh sơ đồ 01.jpg, 02.jpg… → tờ BS
├── 2D\                                       ← (rule tự tạo) <PN tổng>.idw
└── Sao luu\                                  ← (rule tự tạo khi cập nhật bản vẽ)
```

## Ánh xạ thư mục → bản vẽ

| Nguồn | Rule dùng để làm | Bắt buộc |
| :--- | :--- | :---: |
| ① `.iam` tổng (PN `….00.00.00.00`) | BK, BL tổng; điểm bắt đầu duyệt BOM; nơi lưu `2D\` | ✅ |
| ② `.iam` cụm (PN đuôi `.00`) | BK + BL của cụm, rồi xét tiếp bên trong | ✅ |
| ② `.ipt` chi tiết (PN khác `.00`) | Bản vẽ chi tiết (3 hình chiếu, hình cắt A-A) | ✅ |
| ② chi tiết mua / tiêu chuẩn (không PN, *Purchased*, Content Center) | Chỉ một dòng *SẢN PHẨM MUA* trong bảng kê | — |
| ③ mô hình mạch (`.iam`/`.ipt`, PN `.00`, Comments *Mạch …*) | BK, BL, 3 tờ tấm mạch PN `.01` | ✅ nếu có mạch |
| ③ `BOM\*.xlsx` / `*.csv` | Tờ KM (thống kê linh kiện) | Không có: KM trống |
| ③ `So do nguyen ly (sch)\*.jpg` | Tờ BS (mỗi ảnh 1 tờ) | Không có: không có BS |
| Template chuẩn (`TEMPLATE_CHUAN` trong rule) | Khung, khung tên, style Parts List | ✅ (không đặt trong dự án) |

## Quy ước đặt tên

| Đối tượng | Quy ước | Ví dụ |
| :--- | :--- | :--- |
| Thư mục dự án | Mã dự án, không dấu | `HS-19102026` |
| Thư mục cụm | `<STT>_<Tên cụm không dấu>` theo thứ tự trong cụm tổng | `01_Hop dieu khien` |
| Thư mục mạch | `Mach <mã mạch>`, mã = phần sau chữ *Mạch* trong Comments | `Mach TBTT.01` |
| File mô hình | `<Part Number> - <Tên gọi>` (rule không bắt buộc, nhưng dễ tra) | `AA.TB-MP-HLCTĐK.01.02.00.01 - Than hop.ipt` |
| Ảnh sơ đồ | Số trang 2 chữ số, xếp theo tên = thứ tự tờ BS | `01.jpg`, `02.jpg` |

Tên thư mục nên **không dấu**: rule so khớp bỏ dấu nên có dấu vẫn chạy, nhưng tránh lỗi khi chép qua máy / phần mềm khác.

## Part Number (phân cấp 4 bậc, theo Thông tư 05)

`AA` là **mã ngành** theo Phụ lục III Thông tư 05/2026/TT-BQP (`01`–`19`, ví dụ `10` Súng pháo, `15` Thông tin); `TB-MP-HLCTĐK` là ký hiệu sản phẩm (tối đa 12 ký tự). Bốn nhóm số = tổ hợp tầng 1, tổ hợp tầng 2, đơn vị lắp, chi tiết.

```text
AA.TB-MP-HLCTĐK.00.00.00.00   sản phẩm (.iam tổng)              → BK + BL
AA.TB-MP-HLCTĐK.01.00.00.00   cụm cấp 1 = tổ hợp tầng 1         → BK + BL
AA.TB-MP-HLCTĐK.01.02.00.00   cụm cấp 2 = tổ hợp tầng 2         → BK + BL
AA.TB-MP-HLCTĐK.01.02.00.01   chi tiết (.ipt)                   → bản vẽ chi tiết
AA.TB-MP-HLCTĐK.01.02.01.00   mạch điện tử = đơn vị lắp (.00)   → BK, BL, KM, BS
AA.TB-MP-HLCTĐK.01.02.01.01   tấm mạch (rule tự đặt)            → 3 tờ tấm mạch
```

Không cần đánh tay: chạy rule [`Ma_Hieu_TT05`](../Ma_Hieu_TT05.iLogicVb) trên `.iam` tổng để cấp mã cho mọi file chưa có mã đúng — xem [docs/MA_HIEU_TT05.md](../docs/MA_HIEU_TT05.md).

## Kiểm tra trước khi chạy rule

- [ ] Project (`.ipj`) đang dùng có **workspace chứa thư mục dự án** (không có file *missing* khi mở `.iam` tổng).
- [ ] `TEMPLATE_CHUAN` trong rule trỏ đúng file template (mặc định `Template\STV-Inventor 2021.idw` của repo).
- [ ] **File lắp tổng có Part Number đầy đủ, đuôi `.00`** — thiếu thì rule dừng.
- [ ] Mọi `.iam` / `.ipt` / mạch cần bản vẽ điền đủ **Part Number, Comments, Description, Subject, Project**; cụm và mạch có đuôi `.00`.
- [ ] Chi tiết `.ipt` có **Material** (không để *Generic*).
- [ ] Chi tiết mua đặt BOM Structure = **Purchased** hoặc để trống Part Number.
- [ ] Mỗi mạch: Comments bắt đầu bằng **Mạch** (ví dụ `Mạch TBTT.01`); có thư mục `PCB\Mach TBTT.01\` với `BOM\` và `So do nguyen ly (sch)\`.
- [ ] Không có file `.idw` nào khác cạnh `.iam` tổng (chỉ quan trọng khi `TEMPLATE_CHUAN = ""`).
- [ ] Mở `.iam` tổng → chạy rule → nhập khung tên → kiểm tra nguồn mạch trong hộp thoại → đọc báo cáo.
