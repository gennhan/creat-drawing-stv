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

Rule nằm trong danh sách External Rules ở mọi lần mở Inventor sau đó.

### Cách B — Đặt vào thư mục External Rules dùng chung

1. Chép `Creat_Drawing_STV.iLogicVb` vào một thư mục cố định, ví dụ `D:\iLogic\`.
2. Tab **Tools** → **Options** → **iLogic Configuration** → **External Rule Directories** → thêm `D:\iLogic\`.
3. Cả nhóm có thể dùng chung thư mục mạng để luôn chạy cùng một phiên bản rule.

> [!CAUTION]
> Khi sửa rule bằng trình soạn thảo ngoài (Notepad++, VS Code), luôn lưu với mã hóa **UTF-8**. Lưu dạng ANSI sẽ làm hỏng chữ tiếng Việt trong bảng kê và các hộp thoại.

---

## 3. Chuẩn bị dự án

### 3.1. Cấu trúc thư mục

```text
D:\Du_an\Coc_nhiet_luong\
├── coc_nhiet_luong.iam        ← file lắp tổng (mở file này để chạy rule)
├── BV-Coc_nhiet_luong.idw     ← template, chép từ thư mục Template\
├── than_coc.ipt
├── num_dieu_chinh_khi.iam
├── ...
└── 2D\                        ← rule tự tạo
    └── 06.TB-CNLCT.00.00.00.idw
```

- Chỉ nên có **một** file `.idw` cạnh file `.iam` tổng. Nếu có nhiều file, rule hỏi chọn template.
- Đừng lưu bản vẽ xuất ra cạnh file `.iam`, vì lần chạy sau rule sẽ coi nó là một template. Vì vậy mặc định rule lưu vào thư mục con `2D`.

### 3.2. iProperties

| iProperty | Thẻ trong hộp iProperties | Ví dụ | Ghi chú |
| :--- | :--- | :--- | :--- |
| **Part Number** | Project | `06.TB-CNLCT.01.00.00` | Cụm có bảng kê + bản vẽ lắp: đuôi `.00` và là file `.iam` |
| **Comments** | Summary | `Núm điều chỉnh khí` | Tên gọi; trống thì dùng *Description* |
| **Subject** | Summary | `CỐC NHIỆT LƯỢNG CỠ TO` | Tên tài liệu ở dòng *TÀI LIỆU* của bảng kê cụm |
| **Material** | Physical | `Thép C45` | Ô vật liệu của khung tên (tùy template) |
| **Project**, **Description** | Project | | Tùy template |

### 3.3. Cấu trúc BOM

| BOM Structure | Rule xử lý |
| :--- | :--- |
| **Normal** | Chi tiết hoặc cụm, tùy Part Number |
| **Purchased** | Sản phẩm mua: chỉ có dòng trong bảng kê, không có bản vẽ |
| **Reference**, **Phantom** | Bỏ qua |
| Chi tiết **Content Center** | Sản phẩm mua (nhóm *SẢN PHẨM MUA*, cột Ký hiệu để trống) |
| Linh kiện ảo (**Virtual**) | Sản phẩm mua |

> [!TIP]
> Rule dùng **Structured BOM**. Nếu cụm nào chưa bật, rule tự bật và ghi chú trong báo cáo; Inventor sẽ hỏi lưu file `.iam` đó khi đóng.

---

## 4. Chạy rule

1. Mở **file lắp tổng** `.iam`, để nó là tài liệu đang hoạt động.
2. Trong **iLogic Browser** → **External Rules** → chuột phải `Creat_Drawing_STV` → **Run Rule**.
3. Trả lời các hộp thoại:

| Hộp thoại | Nội dung | Lựa chọn |
| :--- | :--- | :--- |
| **Chọn template** *(chỉ khi có nhiều `.idw`)* | Danh sách file `.idw` trong thư mục | Chọn file mẫu |
| **Xác nhận** | Template dùng; số cụm lắp, số bản vẽ chi tiết; số dòng sản phẩm mua và chi tiết tiêu chuẩn không xuất 2D; nơi lưu | **Yes** chạy · **No** dừng |
| **Đã có bản xuất** *(nếu có)* | Thư mục `2D` đã có `<PN tổng>.idw` | **Yes** ghi đè · **No** lưu bản mới thêm `_yyyyMMdd_HHmm` · **Cancel** dừng |

4. Hộp tiến trình **Creat Drawing STV v1.1 by GenNhan** hiện từng mục `(i/n) <Part Number> <tên file>`.
5. **Báo cáo** cuối gồm: thời gian chạy; số tờ bảng kê, bản vẽ lắp, bản vẽ chi tiết; số tờ A3 ngang, số tờ có hình cắt; số lỗi; file đã lưu; tối đa 25 ghi chú.

> [!NOTE]
> Rule **không sửa mô hình** (ngoại trừ việc bật Structured BOM nếu cần) và **không sửa template**: bản vẽ được tạo từ một bản sao tạm của template. Số vị trí trên bảng kê chỉ được đánh lại trong Parts List của bản vẽ, BOM của mô hình giữ nguyên.

---

### 4.1. Cập nhật bản vẽ đã xuất

Khi mô hình thay đổi sau khi đã ghi kích thước:

1. Mở file `.idw` đã xuất (mô hình `.iam` tổng mở kèm theo), để bản vẽ là tài liệu đang hoạt động.
2. **Run Rule** `Creat_Drawing_STV` như trên. Rule nhận chế độ *Cập nhật* và hỏi xác nhận: số bản vẽ giữ nguyên, số bảng kê làm lại, danh sách bản vẽ mới, tờ không còn trong mô hình.
3. Rule lưu bản sao vào thư mục `Sao luu` cạnh file `.idw`, rồi làm lại bảng kê, thêm Balloon và tờ mới, xếp lại thứ tự tờ.
4. Đọc **báo cáo**: tờ có Balloon mới (kiểm tra vị trí), linh kiện chưa đặt được Balloon, tờ không còn trong mô hình. Sửa tay các ghi chú có ghi số vị trí cũ.
5. Kiểm tra xong thì bấm **Save** (rule không tự lưu).

---

## 5. Kiểm tra kết quả

Trước khi sang bước 2, nên xem nhanh tập bản vẽ:

- [ ] **Bảng kê**: đủ các nhóm, vị trí chạy liên tục, cột *Khổ giấy* đã điền, sản phẩm mua để trống cột *Ký hiệu*.
- [ ] **Bản vẽ lắp**: A3 ngang, hướng hình chiếu đứng đúng tư thế làm việc.
- [ ] **Bản vẽ chi tiết**: hình chiếu đứng thể hiện nhiều hình dạng nhất, cạnh dài nằm ngang.
- [ ] **Hình cắt A-A**: có ý nghĩa với chi tiết. Với chi tiết dạng dây hoặc thanh cong, mặt cắt ở giữa có thể chỉ là một chấm nhỏ; khi đó thay bằng hình cắt khác ở bước 2.
- [ ] **Khung tên**: ô *Tờ / Số tờ*, ký hiệu, tên, tỷ lệ, vật liệu, khối lượng.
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
| Đổi tiêu đề, phiên bản trên hộp thoại | `TIEU_DE = "Creat Drawing STV v1.1 by GenNhan"` |

---

## ❓ Câu hỏi thường gặp

**Rule có làm thay đổi mô hình không?**
Không, trừ khi một cụm chưa bật Structured BOM: rule bật lên để đọc BOM, và Inventor sẽ hỏi lưu file `.iam` đó khi đóng.

**Vì sao số vị trí trên bảng kê khác với BOM?**
Rule đánh lại vị trí theo nhóm *ĐƠN VỊ LẮP → CHI TIẾT → SẢN PHẨM MUA* để chạy liên tục 1…n. Việc này chỉ ghi đè trong Parts List của bản vẽ.

**Đã ghi kích thước rồi mà mô hình thay đổi thì làm sao?**
Mở file `.idw` rồi chạy lại rule (mục [4.1](#41-cập-nhật-bản-vẽ-đã-xuất)). Tờ đã có giữ nguyên, chỉ bảng kê được làm lại và các tờ mới được chèn vào đúng vị trí.

**Mạch điện tử có xuất bản vẽ linh kiện không?**
Không. Cụm có tên gọi bắt đầu bằng *Mạch* / *PCB* chỉ có bản vẽ lắp (`MACH_TU_KHOA`).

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
