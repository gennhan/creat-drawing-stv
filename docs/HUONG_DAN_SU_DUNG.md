# 📘 Hướng dẫn sử dụng Creat Drawing STV

> Tài liệu chi tiết cho rule [`Creat_Drawing_STV.iLogicVb`](../Creat_Drawing_STV.iLogicVb) v1.0. Tổng quan xem [README](../README.md).

## Mục lục

1. [Yêu cầu](#1-yêu-cầu)
2. [Cài đặt rule](#2-cài-đặt-rule)
3. [Chuẩn bị dự án](#3-chuẩn-bị-dự-án)
4. [Chạy rule](#4-chạy-rule)
5. [Kiểm tra kết quả](#5-kiểm-tra-kết-quả)
6. [Bước 2 — Hoàn thiện bằng Inventor Automation Skill](#6-bước-2--hoàn-thiện-bằng-inventor-automation-skill)
7. [Tùy chỉnh](#7-tùy-chỉnh)
8. [Câu hỏi thường gặp](#-câu-hỏi-thường-gặp)

---

## 1. Yêu cầu

| Thành phần | Yêu cầu |
| :--- | :--- |
| Hệ điều hành | Windows 10 / 11 |
| Autodesk Inventor | 2021 trở lên, đã nạp add-in **iLogic** (đã kiểm thử trên 2021.2) |
| Template | Một file `.idw` có 3 sheet mẫu `Bang ke`, `Ban ve lap`, `BVCT` (xem [Template/README.md](../Template/README.md)) |
| Mô hình | File lắp tổng `.iam` đã lưu, iProperties đầy đủ |
| Bước 2 (tùy chọn) | AI agent (Claude Code, Claude Desktop, Antigravity, Codex…) + [inventor-automation-skill](https://github.com/gennhan/inventor-automation-skill) |

---

## 2. Cài đặt rule

### Cách A — Thêm External Rule (nhanh nhất)

1. Mở Inventor, mở một file bất kỳ.
2. Tab **Manage** → nhóm **iLogic** → **iLogic Browser**.
3. Chọn thẻ **External Rules** → chuột phải → **Add External Rule** → chọn `Creat_Drawing_STV.iLogicVb`.

Rule nằm trong danh sách External Rules ở mọi lần mở Inventor sau đó. Thêm cả `Ma_Hieu_TT05.iLogicVb` nếu muốn rule tự cấp Part Number theo Thông tư 05 (xem [MA_HIEU_TT05.md](MA_HIEU_TT05.md)).

### Cách B — Đặt vào thư mục External Rules dùng chung

1. Chép `Creat_Drawing_STV.iLogicVb` vào một thư mục cố định, ví dụ `D:\iLogic\`.
2. Tab **Tools** → **Options** → **iLogic Configuration** → **External Rule Directories** → thêm `D:\iLogic\`.
3. Cả nhóm có thể dùng chung thư mục mạng để luôn chạy cùng một phiên bản rule.

> [!CAUTION]
> Khi sửa rule bằng trình soạn thảo ngoài (Notepad++, VS Code), luôn lưu với mã hóa **UTF-8**. Lưu dạng ANSI sẽ làm hỏng chữ tiếng Việt trong bảng kê và các hộp thoại.

---

## 3. Chuẩn bị dự án

### 3.1. Cấu trúc thư mục

> [!TIP]
> Bộ khung thư mục mẫu, có README ghi cần file nào ở từng cấp: [`Mau_du_an/`](../Mau_du_an/README.md). Chép thư mục đó làm điểm bắt đầu cho dự án mới.

```text
D:\Du_an\Coc_nhiet_luong\
├── coc_nhiet_luong.iam        ← file lắp tổng (mở file này để chạy rule)
├── PCB\                       ← (nếu có mạch điện tử) BOM, ảnh sơ đồ Altium
├── than_coc.ipt
├── num_dieu_chinh_khi.iam
├── ...
└── 2D\                        ← rule tự tạo
    └── 06.TB-CNLCT.00.00.00.idw
```

- Template lấy từ `TEMPLATE_CHUAN` (một file chuẩn cho mọi dự án, tên người nhập bằng hộp thoại). Chỉ khi để `TEMPLATE_CHUAN = ""` rule mới tìm file `.idw` cạnh file `.iam` tổng (nhiều file thì hỏi chọn).
- Đừng lưu bản vẽ xuất ra cạnh file `.iam`, vì lần chạy sau rule sẽ coi nó là một template. Vì vậy mặc định rule lưu vào thư mục con `2D`.

### 3.2. iProperties

> [!IMPORTANT]
> **Bắt buộc trước khi chạy rule**: file lắp tổng có **Part Number đầy đủ, đuôi `.00`** (thiếu thì rule dừng), và mọi file sẽ có bản vẽ điền đủ **Comments, Description, Subject, Project** (chi tiết `.ipt` thêm **Material**). Rule liệt kê file thiếu trong hộp xác nhận; nên bấm **No**, điền đủ rồi chạy lại.

| iProperty | Thẻ trong hộp iProperties | Áp dụng | Ví dụ | Hiện ở đâu |
| :--- | :--- | :--- | :--- | :--- |
| **Part Number** | Project | Mọi file có bản vẽ | `AA.TB-MP-HLCTĐK.01.02.00.00` | Ký hiệu khung tên, bảng kê, tên tờ. Cụm / mạch: đuôi `.00` |
| **Comments** | Summary | Mọi file có bản vẽ | `Hộp điều khiển trung gian` | Tên gọi trong bảng kê, tên tờ. Mạch: bắt đầu *Mạch* |
| **Description** | Project | Mọi file có bản vẽ | `Hộp điều khiển trung gian` | Tên gọi dự phòng; ô mô tả (tùy template) |
| **Subject** | Summary | Mọi file có bản vẽ | `HỘP ĐIỀU KHIỂN TRUNG GIAN` | Ô tên lớn của khung tên; dòng *TÀI LIỆU* của bảng kê |
| **Project** | Project | Mọi file có bản vẽ | `ĂNG TEN TRUYỀN NHẬN DỮ LIỆU` | Ô trên cùng của khung tên (tên cụm cha) |
| **Material** | Physical | Chi tiết `.ipt` | `Hợp kim nhôm 6061` | Ô vật liệu bản vẽ chi tiết (không để *Generic*) |

Chi tiết mua (*Purchased*, không Part Number, Content Center) không có bản vẽ nên không cần các iProperty trên.

> [!TIP]
> **Part Number theo Thông tư 05** (`AA.B__B.XX.XX.YY.ZZ`, `AA` là mã ngành Phụ lục III): mở `.iam` tổng → chạy rule `Ma_Hieu_TT05` → chọn tiền tố (dán tiền tố đối tác cấp, hoặc để rule đề xuất) → rule tính mã cho mọi cụm, chi tiết, mạch chưa có mã đúng (mã đã có giữ nguyên) → duyệt trên bảng → **Áp dụng**, rồi **Save All**. Cách đặt mã và các trường hợp đặc biệt: [MA_HIEU_TT05.md](MA_HIEU_TT05.md).

### 3.3. Cấu trúc BOM

| BOM Structure | Rule xử lý |
| :--- | :--- |
| **Normal** | Chi tiết hoặc cụm, tùy Part Number |
| **Purchased** | Sản phẩm mua: chỉ có dòng trong bảng kê, không có bản vẽ |
| **Reference**, **Phantom** | Bỏ qua |
| Thanh của **khung Frame** (*Insert Frame*) | 1 dòng nhóm *CHI TIẾT*, không PN, không bản vẽ riêng; tên dạng `Thép hộp 60 x 30 x 2 JIS G 3466; L=1600` |
| Chi tiết **Content Center** khác | Sản phẩm mua (nhóm *SẢN PHẨM MUA*, cột Ký hiệu để trống) |
| Linh kiện ảo (**Virtual**) | Sản phẩm mua |

> [!TIP]
> Rule dùng **Structured BOM**. Nếu cụm nào chưa bật, rule tự bật và ghi chú trong báo cáo; Inventor sẽ hỏi lưu file `.iam` đó khi đóng.

### 3.4. Nguồn cho bản vẽ mạch điện tử

Mỗi mạch cần 3 nguồn. Rule tự tìm, rồi hiện hộp thoại *Mạch điện tử* để xác nhận hoặc chọn lại bằng nút `...`.

| Nguồn | Dùng cho | Bắt buộc |
| :--- | :--- | :---: |
| **Mô hình 3D** của mạch (`.iam` hoặc `.ipt`, thường import từ STEP của Altium) nằm trong cụm cha | BL, 3 tờ tấm mạch, khung tên | ✅ |
| **File BOM** Altium (`.xlsx` hoặc `.csv`) | Tờ KM (bảng thống kê linh kiện) | Không có: KM để trống |
| **Ảnh sơ đồ nguyên lý** (`.jpg`, `.png`, `.bmp`) | Tờ BS, mỗi ảnh 1 tờ | Không có: không tạo BS |

#### Mô hình mạch

- **Part Number** đuôi `.00`, ví dụ `AA.TB-MP-HLCTĐK.01.02.01.00`. Tấm mạch tự mang PN `.01`.
- **Comments** (hoặc *Description*) bắt đầu bằng **Mạch** / **PCB**, ví dụ `Mạch TBTT.01`. Phần sau chữ *Mạch* (`TBTT.01`) là **mã mạch** dùng để tìm thư mục nguồn.
- **Subject**: tên hiện ở khung tên (`MẠCH TBTT.01`); **Project**: tên cụm cha ở ô trên cùng khung tên bản vẽ lắp.
- Tấm mạch = linh kiện mỏng (dày ≤ 6 mm) có diện tích lớn nhất; linh kiện tên `Board…` (Altium) được ưu tiên. Mặt có nhiều linh kiện là *mặt trên*.

#### Thư mục nên tổ chức

Mỗi mạch **một thư mục riêng**, tên chứa **mã mạch**, đặt trong thư mục dự án (thư mục chứa `.iam` tổng):

```text
D:\ST-Viet\2026\V1\HS-19102026\          ← thư mục dự án
├── BVL-3D.iam                           ← file lắp tổng (mở file này để chạy rule)
└── PCB\
    ├── Project Outputs for 1. Mạch TBTT.01\     ← tên chứa "TBTT.01"
    │   ├── BOM\
    │   │   └── Bill of Materials-1. TBTT V4.xlsx
    │   ├── Ảnh schematic\                       ← tên chứa "sch" (hoặc "sơ đồ")
    │   │   ├── TBTT_1.jpg                       ← BS tờ 1
    │   │   ├── TBTT_2.jpg                       ← BS tờ 2
    │   │   ├── TBTT_3.jpg                       ← BS tờ 3
    │   │   └── TBTT_4.jpg                       ← ảnh layout PCB: tự bỏ
    │   └── ExportSTEP\
    │       └── 1. TBTT V4.step  (+ .iam / .ipt sau khi import)
    ├── Project Outputs for 2. Mạch TBMT.01\
    └── ...
```

#### Rule tìm nguồn theo thứ tự

1. **Thư mục có tên chứa mã mạch** (bỏ dấu, không phân biệt hoa thường), sâu tối đa 4 cấp trong thư mục dự án. Không thấy thì tìm tiếp ở thư mục cha, rồi thư mục ông (`MACH_CAP_CHA = 2`), để mở cụm con ở thư mục con vẫn tìm ra `PCB\`. Bỏ qua thư mục `OldVersions`, `Sao luu`, `2D`.
2. **Quanh file mô hình mạch**: thư mục chứa file và thư mục cha của nó. Kiểu xuất của Altium `…\Project Outputs for X\ExportSTEP\X.iam` thì BOM và ảnh ở thư mục cha vẫn được tìm thấy.

Trong mỗi thư mục tìm được (và thư mục con 2 cấp):

- **BOM**: file `.xlsx` / `.csv` có tên chứa `Bill of Materials`; không có thì file tên chứa `bom` hoặc nằm trong thư mục `BOM`. Bỏ file tạm `~$…`.
- **Ảnh sơ đồ**: mọi ảnh trong thư mục có tên chứa `sch` hoặc `sơ đồ`, **xếp theo tên file** (mỗi ảnh 1 tờ BS theo thứ tự đó). Ảnh layout PCB (màu xanh lá, tím, vàng ô liu của Altium) bị loại tự động.

Lựa chọn cuối cùng (sau hộp thoại) được **nhớ** trong iProperty Custom của `.iam` tổng (`STV Mạch <PN> BOM`, `STV Mạch <PN> Ảnh`); lần sau rule dùng lại, không tìm nữa.

#### File BOM

Xuất từ Altium (*Bill of Materials*), trang tính đầu tiên, có **dòng tiêu đề** gồm các cột (thứ tự tùy ý):

| Cột | Bắt buộc | Dùng cho |
| :--- | :---: | :--- |
| `Designator` | ✅ | Ký hiệu, cách nhau bằng dấu phẩy: `C3, C4, C5` → gộp thành `C3–C5` |
| `Quantity` / `Qty` | Nên có | Số lượng (thiếu thì đếm ký hiệu) |
| `Comment` / `Name` / `Value` | ✅ | Giá trị, mã linh kiện: `100nF`, `TPS54531DDAR` |
| `Footprint` | Nên có | Cỡ vỏ trong tên: `CAP-0805` → `Tụ điện 100nF 0805` |
| `Description` | Tùy | Dự phòng khi không đoán được tên |

Tên tiếng Việt suy theo chữ đầu ký hiệu: `R` điện trở, `C` tụ điện (`Cap Pol` → tụ hóa), `LED` đèn LED, `D` điốt, `Q` transistor, `L` cuộn cảm, `F` cầu chì, `O`/`Y` thạch anh, `BZ` còi, `BT` nút bấm, `E` mô đun LoRa, `U`/`B` vi mạch, `H`/`T`/`USB` đầu nối… Linh kiện phải đoán tên được liệt kê trong báo cáo để sửa tay trên tờ KM.

#### Ảnh sơ đồ

- Mỗi trang sơ đồ **một file ảnh**, đủ nét để in A3 (ảnh xuất từ Altium khoảng 2000 × 3300 px là đủ). Ảnh dọc → tờ A3 đứng, ảnh ngang → A3 ngang.
- Đặt tên để **xếp đúng thứ tự** theo tên: `TBTT_1.jpg`, `TBTT_2.jpg`… Từ 10 trang trở lên dùng 2 chữ số (`_01`, `_02`…), vì `_10` xếp trước `_2`.
- Ảnh được nhúng vào bản vẽ (`MACH_ANH_LIEN_KET = False`), nên sau này dời hay xóa thư mục ảnh vẫn không mất.

> [!TIP]
> Hai mạch dùng chung một bộ Altium (ví dụ TBTT và TBMT) thì nên chép thành **hai thư mục riêng** mang đúng mã từng mạch. Nếu không, rule chỉ tìm thấy nguồn quanh file mô hình, hoặc bạn phải chọn tay trong hộp thoại.

---

## 4. Chạy rule

1. Mở **file lắp tổng** `.iam`, để nó là tài liệu đang hoạt động. Kiểm tra lại mục [3.2](#32-iproperties): Part Number tổng đủ đuôi `.00`, iProperties đầy đủ.
2. Trong **iLogic Browser** → **External Rules** → chuột phải `Creat_Drawing_STV` → **Run Rule**.
3. Trả lời các hộp thoại:

| Hộp thoại | Nội dung | Lựa chọn |
| :--- | :--- | :--- |
| **Chọn template** *(chỉ khi có nhiều `.idw`)* | Danh sách file `.idw` trong thư mục | Chọn file mẫu |
| **Thiếu Part Number tổng** *(nếu có)* | File lắp tổng chưa có PN hoặc không đuôi `.00` | Rule dừng: điền PN rồi chạy lại |
| **Xác nhận** | Template dùng; số cụm lắp, số bản vẽ chi tiết, số mạch; số dòng sản phẩm mua và chi tiết tiêu chuẩn không xuất 2D; nơi lưu; **cảnh báo file thiếu iProperties** và **mã hiệu chưa đúng TT05** | **Yes** chạy · **No** dừng (nên chọn khi có cảnh báo) |
| **Đã có bản xuất** *(nếu có)* | Thư mục `2D` đã có `<PN tổng>.idw` | **Yes** ghi đè · **No** lưu bản mới thêm `_yyyyMMdd_HHmm` · **Cancel** dừng |
| **Khung tên** | Tên người theo 6 chức danh, ngày, đơn vị (2 dòng), 3 ô dấu (A, T, B, I). Lần đầu điền sẵn chữ của template, lần sau điền lại giá trị đã nhập cho dự án | **OK** · **Hủy** dừng |
| **Mạch điện tử** *(nếu có mạch)* | Mỗi mạch: file BOM Altium và các ảnh sơ đồ rule tự tìm được; nút `...` để chọn lại | **OK** · **Hủy** dừng |

4. Hộp tiến trình **Creat Drawing STV v1.3 by GenNhan** hiện từng mục `(i/n) <Part Number> <tên file>`.
5. **Báo cáo** cuối gồm: thời gian chạy; số tờ bảng kê, bản vẽ lắp, bản vẽ chi tiết; số tờ A3 ngang, số tờ có hình cắt; số lỗi; file đã lưu; tối đa 25 ghi chú.

> [!NOTE]
> Rule **không sửa hình học mô hình** (chỉ bật Structured BOM nếu cần và ghi giá trị hộp thoại khung tên / nguồn mạch vào iProperty Custom của `.iam` tổng để lần sau điền lại, nên Inventor sẽ hỏi lưu `.iam`) và **không sửa template**: bản vẽ được tạo từ một bản sao tạm của template. Số vị trí trên bảng kê chỉ được đánh lại trong Parts List của bản vẽ, BOM của mô hình giữ nguyên.

---

### 4.1. Cập nhật bản vẽ đã xuất

Khi mô hình thay đổi sau khi đã ghi kích thước:

1. Mở file `.idw` đã xuất (mô hình `.iam` tổng mở kèm theo), để bản vẽ là tài liệu đang hoạt động.
2. **Run Rule** `Creat_Drawing_STV` như trên. Rule hỏi chọn chế độ:
   - **Yes – Chỉ đồng bộ Part Number**: khi chỉ đổi PN (sau rule `Ma_Hieu_TT05`). Rule sửa tên tờ (cả tờ tấm mạch), dòng *TÀI LIỆU* của bảng kê, cột *Ký hiệu* của bảng kê mạch, khung tên tấm mạch. Không thêm / xóa / xếp lại tờ, không làm lại bảng kê. Báo cáo liệt kê tờ đổi tên và nhắc nếu tên file `.idw` khác PN tổng mới.
   - **No – Cập nhật đầy đủ**: khi thêm / bớt cụm, chi tiết. Rule hỏi xác nhận số bản vẽ giữ nguyên, số bảng kê làm lại, danh sách bản vẽ mới, tờ không còn trong mô hình.
3. Rule lưu bản sao vào thư mục `Sao luu` cạnh file `.idw`, rồi sửa theo chế độ đã chọn (cập nhật đầy đủ: làm lại bảng kê, thêm Balloon và tờ mới, xếp lại thứ tự tờ).
4. Đọc **báo cáo**: tờ có Balloon mới (kiểm tra vị trí), linh kiện chưa đặt được Balloon, tờ không còn trong mô hình. Sửa tay các ghi chú có ghi số vị trí cũ.
5. Kiểm tra xong thì bấm **Save** (rule không tự lưu).

---

## 5. Kiểm tra kết quả

Trước khi sang bước 2, nên xem nhanh tập bản vẽ:

- [ ] **Bảng kê**: đủ các nhóm, vị trí chạy liên tục, cột *Khổ giấy* đã điền, sản phẩm mua để trống cột *Ký hiệu*.
- [ ] **Bản vẽ lắp**: A3 ngang, hướng hình chiếu đứng đúng tư thế làm việc.
- [ ] **Bản vẽ chi tiết**: hình chiếu đứng thể hiện nhiều hình dạng nhất, cạnh dài nằm ngang.
- [ ] **Hình cắt A-A**: có ý nghĩa với chi tiết. Với chi tiết dạng dây hoặc thanh cong, mặt cắt ở giữa có thể chỉ là một chấm nhỏ; khi đó thay bằng hình cắt khác ở bước 2.
- [ ] **Khung tên**: tên người, ngày, đơn vị, dấu (sửa sau ở *iProperties > Custom*, mục `STV …`); số tờ; ký hiệu, tên, tỷ lệ, vật liệu, khối lượng.
- [ ] **Mạch điện tử**: tên gọi linh kiện mà báo cáo yêu cầu kiểm tra (tụ hóa, đầu nối…); ảnh sơ đồ đủ và đúng thứ tự; kích thước bao tấm mạch.
- [ ] **Ghi chú** trong báo cáo: xử lý từng mục (xem [Xử lý sự cố](../README.md#-xử-lý-sự-cố)).

---

## 6. Bước 2 — Hoàn thiện bằng Inventor Automation Skill

### 6.1. Cài đặt skill (một lần)

Làm theo [hướng dẫn của inventor-automation-skill](https://github.com/gennhan/inventor-automation-skill#-installation--quick-start). Cách nhanh nhất là chạy lệnh cài một bước trong PowerShell:

```powershell
irm https://raw.githubusercontent.com/gennhan/inventor-automation-skill/main/install.ps1 | iex
```

Lệnh này tải skill kèm bộ tiêu chuẩn [STV Mechanical Standard](https://github.com/gennhan/STV-Mechanical-Standard), tạo môi trường Python và cấu hình MCP server `inventor-mcp` cho các AI agent.

### 6.2. Cho skill làm việc với thư mục dự án

Skill chỉ lưu file nằm trong **thư mục làm việc CAD**, mặc định `%USERPROFILE%\Documents\CAD-Workspace\Inventor`. Chọn một trong hai cách:

| Cách | Làm gì |
| :--- | :--- |
| **Mở rộng thư mục làm việc** *(khuyên dùng)* | Trong cấu hình MCP `inventor-mcp`, đặt `INV_WORKSPACE_DIR` (hoặc `INV_CAD_WORKSPACE`) là thư mục gốc các dự án, ví dụ `D:\Du_an` |
| **Xuất bản vẽ vào thư mục làm việc** | Sửa `THU_MUC_XUAT` trong rule thành đường dẫn đầy đủ, ví dụ `C:\Users\<tên>\Documents\CAD-Workspace\Inventor\2D` |

### 6.3. Trình tự đề nghị

```mermaid
flowchart LR
    A["Kiểm tra môi trường<br/>inv_doctor"] --> B["Bản vẽ chi tiết<br/>từng tờ"]
    B --> C["Bản vẽ lắp<br/>kích thước + chú dẫn"]
    C --> D["Kiểm tra C10<br/>inv_review_drawing"]
    D --> E["Kỹ sư duyệt<br/>xuất PDF"]
```

1. **Kiểm tra môi trường**
   > *"Dùng `inventor-mcp` chạy `inv_doctor` và `inv_capability_probe`, báo phiên bản Inventor, project `.ipj` và thư mục làm việc CAD."*

2. **Bản vẽ chi tiết**, làm lần lượt từng tờ
   > *"Dùng `inventor-automation-skill` mở `D:\Du_an\Coc_nhiet_luong\2D\06.TB-CNLCT.00.00.00.idw`, kích hoạt tờ `06.TB-CNLCT.00.00.01`. Ghi đủ kích thước định hình, định vị và kích thước bao; ghi dung sai lắp ghép và độ nhám theo STV cho các bề mặt lắp ghép; cập nhật yêu cầu kỹ thuật theo quy định STV; nếu hình cắt A-A chưa thể hiện hết kết cấu thì bổ sung hình cắt hoặc hình trích phù hợp."*

3. **Bản vẽ lắp**
   > *"Với tờ bản vẽ lắp `06.TB-CNLCT.00.00.00`: ghi kích thước bao, kích thước lắp ghép kèm kiểu lắp, kích thước lắp đặt; đặt chú dẫn với số khớp cột Vị trí của tờ bảng kê `06.TB-CNLCT.00.00.00 BK`."*

4. **Kiểm tra trước phát hành**
   > *"Chạy `inv_review_drawing` theo checklist STV C10 cho toàn bộ tập bản vẽ, liệt kê mọi mục 'Không đạt' và các mục [KN], ⚠️, 'Chưa có'."*

5. **Kỹ sư duyệt**, sửa các mục còn lại, rồi xuất PDF (bằng Inventor hoặc `inv_export_drawing_pdf`).

> [!WARNING]
> - Số vị trí trên bảng kê khác số *Item* trong BOM của mô hình (rule đánh lại theo nhóm). Khi đặt chú dẫn trên bản vẽ lắp, phải đối chiếu với cột *Vị trí* của tờ bảng kê.
> - Theo TCVN, bu lông, đai ốc, trục đặc… không cắt dọc trong hình cắt lắp. Rule v1.0 chưa xử lý việc này.
> - Mọi giá trị dung sai, nhám, kiểu lắp do skill đề xuất cần được kỹ sư kiểm tra trước khi ký.

---

## 7. Tùy chỉnh

Mở file rule bằng trình soạn thảo (lưu UTF-8) và sửa phần `CẤU HÌNH` ở đầu file. Mỗi biến được mô tả trong [CAU_HINH.md](CAU_HINH.md).

Ví dụ thường gặp:

| Muốn | Sửa |
| :--- | :--- |
| Lưu bản vẽ vào thư mục khác | `THU_MUC_XUAT = "D:\Ban_ve\2D"` |
| Không hỏi xác nhận trước khi chạy | `HOI_XAC_NHAN = False` |
| Hình chiếu cạnh thường thay cho hình cắt | `HINH_CAT_CANH = False` |
| Cho phép tỷ lệ 1:2.5 | Thêm `1 / 2.5` vào `TY_LE_CHUAN` (giữ thứ tự từ lớn đến nhỏ) |
| Cụm dùng đuôi Part Number khác | `DUOI_CUM = ".000"` |
| Xuất thêm DWG | `XUAT_DWG = True` |
| Đổi tiêu đề, phiên bản trên hộp thoại | `TIEU_DE = "Creat Drawing STV v1.3 by GenNhan"` |

---

## ❓ Câu hỏi thường gặp

**Rule có làm thay đổi mô hình không?**
Không, trừ khi một cụm chưa bật Structured BOM: rule bật lên để đọc BOM, và Inventor sẽ hỏi lưu file `.iam` đó khi đóng.

**Vì sao số vị trí trên bảng kê khác với BOM?**
Rule đánh lại vị trí theo nhóm *ĐƠN VỊ LẮP → CHI TIẾT → SẢN PHẨM MUA* để chạy liên tục 1…n. Việc này chỉ ghi đè trong Parts List của bản vẽ.

**Đã ghi kích thước rồi mà mô hình thay đổi thì làm sao?**
Mở file `.idw` rồi chạy lại rule (mục [4.1](#41-cập-nhật-bản-vẽ-đã-xuất)). Tờ đã có giữ nguyên, chỉ bảng kê được làm lại và các tờ mới được chèn vào đúng vị trí.

**Mạch điện tử có xuất bản vẽ linh kiện không?**
Không. Mạch (tên gọi bắt đầu bằng *Mạch* / *PCB*, `MACH_TU_KHOA`) có bộ BK, BL, KM (từ BOM Altium), BS (ảnh sơ đồ), tấm mạch 3 tờ; linh kiện bên trong chỉ nằm trong bảng KM.

**Sao Inventor không còn hỏi số tờ?**
Bản 1.2 bỏ ô nhập (Prompt) *Tờ / Số tờ*; số tờ là chữ trên sketch `STV So to` của từng tờ. Chạy chế độ cập nhật trên bản vẽ cũ để gỡ ô nhập đã có.

**Một chi tiết dùng ở nhiều cụm thì sao?**
Chi tiết chỉ có một bản vẽ, đặt ở cụm gặp đầu tiên khi duyệt BOM. Các bảng kê khác vẫn liệt kê nó với khổ giấy tương ứng.

**Chi tiết tròn xoay có hình chiếu bằng giống hình chiếu đứng?**
Đúng. Phiên bản v1.0 luôn vẽ đủ 3 hình (đứng, bằng, hình cắt). Hình thừa có thể xóa ở bước 2.

**Vì sao có tờ còn nhiều khoảng trống?**
Rule chỉ dùng tỷ lệ chuẩn. Ví dụ chi tiết vừa với 2:1 nhưng không vừa 5:1 thì giữ 2:1. Có thể thêm tỷ lệ vào `TY_LE_CHUAN` nếu quy định của đơn vị cho phép.

**Template có sheet *Tờ bìa* thì sao?**
Các sheet không phải sheet mẫu được giữ nguyên ở đầu tập bản vẽ. Ba sheet mẫu bị xóa sau khi tạo xong (tùy chọn `XOA_SHEET_MAU`).

**Ghi chú mẫu trên sheet `BVCT` có bị chép sang mọi bản vẽ?**
Không. Rule xóa mọi ghi chú chép theo sheet `BVCT`, trừ ghi chú bắt đầu bằng *YÊU CẦU KỸ THUẬT* (tùy chọn `XOA_GHI_CHU_MAU_BVCT`, `GIU_GHI_CHU_BVCT`).
