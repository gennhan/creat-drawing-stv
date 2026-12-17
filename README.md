<div align="center">

<h1>📐 Creat Drawing STV</h1>

<p>
  <strong>Tự động xuất tập bản vẽ 2D theo TCVN từ mô hình lắp Autodesk Inventor</strong><br/>
  Bảng kê · Bản vẽ lắp · Bản vẽ chi tiết — đúng phân cấp BOM, đúng khổ giấy, đúng tỷ lệ chuẩn
</p>

<p>
  <img src="https://img.shields.io/badge/Version-v1.3-2EA043?style=for-the-badge" alt="Version v1.3" />
  <img src="https://img.shields.io/badge/Autodesk_Inventor-2021%2B-EE7600?style=for-the-badge&logo=autodesk&logoColor=white" alt="Autodesk Inventor 2021+" />
  <img src="https://img.shields.io/badge/iLogic-VB.NET-8957E5?style=for-the-badge" alt="iLogic VB.NET" />
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-blue?style=for-the-badge" alt="MIT License" /></a>
</p>

<p>
  <img src="https://img.shields.io/badge/Ti%C3%AAu_chu%E1%BA%A9n-TCVN_%7C_ISO-DA251D?style=flat-square" alt="TCVN ISO" />
  <img src="https://img.shields.io/badge/G%C3%B3c_chi%E1%BA%BFu-th%E1%BB%A9_nh%E1%BA%A5t-2F81F7?style=flat-square" alt="Góc chiếu thứ nhất" />
  <img src="https://img.shields.io/badge/T%E1%BB%B7_l%E1%BB%87-TCVN_7286%3A2003-2F81F7?style=flat-square" alt="TCVN 7286" />
  <img src="https://img.shields.io/badge/Ki%E1%BB%83m_th%E1%BB%AD-Inventor_2021.2-2EA043?style=flat-square" alt="Kiểm thử Inventor 2021.2" />
</p>

<p>
  <a href="#-quy-trình-tổng-thể">Tổng quan</a> •
  <a href="#-quy-trình-làm-việc">Quy trình làm việc</a> •
  <a href="#-yêu-cầu-bắt-buộc-trước-khi-chạy-rule">Yêu cầu</a> •
  <a href="#-chuẩn-bị-mô-hình">Chuẩn bị mô hình</a> •
  <a href="#-tập-bản-vẽ-đầu-ra">Kết quả</a> •
  <a href="#-bước-2--hoàn-thiện-bằng-inventor-automation-skill">Bước 2: Skill</a> •
  <a href="#-xử-lý-sự-cố">Xử lý sự cố</a>
</p>

</div>

---

## 🎯 Giới thiệu

**Creat Drawing STV** là một rule iLogic cho Autodesk Inventor. Chỉ với **một lần chạy** trên file lắp tổng (`.iam`), rule tạo ra cả tập bản vẽ 2D dựng sẵn, theo đúng thứ tự phân cấp của BOM:

- **Bảng kê (BK)** cho mỗi cụm, chia nhóm *TÀI LIỆU – ĐƠN VỊ LẮP – CHI TIẾT – SẢN PHẨM MUA*.
- **Bản vẽ lắp (BL)** cho mỗi cụm, khổ A3 ngang.
- **Bản vẽ chi tiết (BVCT)** cho mỗi chi tiết cần gia công, khổ A4 đứng (tự đổi A3 ngang khi cần).
- **Bộ bản vẽ mạch điện tử** cho mỗi mạch: BK, BL, bảng thống kê linh kiện (KM, từ BOM Altium), sơ đồ nguyên lý (BS), tấm mạch 3 tờ — xem [Mạch điện tử](#-mạch-điện-tử).

Rule đi kèm [`Ma_Hieu_TT05.iLogicVb`](Ma_Hieu_TT05.iLogicVb) **cấp và kiểm tra Part Number** theo Thông tư 05/2026/TT-BQP trước khi xuất — xem [Mã hiệu theo Thông tư 05](#-mã-hiệu-theo-thông-tư-05).

Mỗi bản vẽ có sẵn **3 hình chiếu** (đứng, bằng, cạnh là **hình cắt A-A**), **tỷ lệ chuẩn** và **khung tên đã điền**. Kỹ sư chỉ còn việc ghi kích thước, dung sai, độ nhám. Phần này có thể giao tiếp cho AI agent dùng [**Inventor Automation Skill**](https://github.com/gennhan/inventor-automation-skill) (xem [Bước 2](#-bước-2--hoàn-thiện-bằng-inventor-automation-skill)).

> [!NOTE]
> Rule đã được chạy thử trên **Autodesk Inventor 2021.2** với một cụm lắp thật (4 cụm, 19 chi tiết, 27 tờ, khoảng 1 phút, không lỗi). Các phiên bản Inventor mới hơn chưa được kiểm thử.

---

## 🧭 Quy trình tổng thể

```mermaid
flowchart LR
    A["🧩 Mô hình 3D<br/>.iam + .ipt<br/>iProperties đầy đủ"] --> B["📄 Template .idw chuẩn<br/>+ hộp thoại khung tên"]
    B --> C["🔧 BƯỚC 1<br/>Rule iLogic<br/>Creat_Drawing_STV"]
    C --> D["📚 Tập bản vẽ dựng sẵn<br/>thư mục 2D: PN tổng.idw<br/>BK · BL · BVCT"]
    D --> E["🤖 BƯỚC 2<br/>AI agent +<br/>inventor-automation-skill"]
    E --> F["✅ Bản vẽ hoàn chỉnh<br/>kích thước · dung sai<br/>nhám · YCKT · C10"]
    F --> G["🖨️ Kiểm tra, ký duyệt<br/>xuất PDF / in"]

    style A fill:#1F6FEB,stroke:#58A6FF,color:#FFFFFF
    style B fill:#6E7681,stroke:#8B949E,color:#FFFFFF
    style C fill:#EE7600,stroke:#FFA657,color:#FFFFFF
    style D fill:#D29922,stroke:#F2CC60,color:#FFFFFF
    style E fill:#8957E5,stroke:#BC8CFF,color:#FFFFFF
    style F fill:#2EA043,stroke:#56D364,color:#FFFFFF
    style G fill:#2EA043,stroke:#56D364,color:#FFFFFF
```

| Bước | Công cụ | Việc làm | Kết quả |
| :---: | :--- | :--- | :--- |
| **1** | Rule `Creat_Drawing_STV.iLogicVb` | Duyệt BOM, tạo tờ, đặt hình chiếu, hình cắt, tỷ lệ, khổ giấy, bảng kê, khung tên | `2D\<PN tổng>.idw` |
| **2** | AI agent + `inventor-automation-skill` | Ghi kích thước, dung sai lắp ghép, độ nhám, GD&T, yêu cầu kỹ thuật, bổ sung hình cắt/hình trích, kiểm tra theo checklist STV C10 | Bản vẽ sẵn sàng phát hành |

---

## ✨ Tính năng chính

| Nhóm | Tính năng |
| :--- | :--- |
| **Phân cấp** | Duyệt Structured BOM từng cụm; cụm con có bảng kê + bản vẽ lắp riêng; mỗi file chỉ vẽ một lần dù dùng ở nhiều cụm |
| **Bảng kê** | Parts List theo style của template; tự chèn dòng nhóm *TÀI LIỆU / ĐƠN VỊ LẮP / CHI TIẾT / SẢN PHẨM MUA*; đánh lại vị trí 1…n liên tục; điền cột *Khổ giấy* theo khổ thật; tự sang tờ mới khi quá 29 dòng |
| **Hình chiếu** | Đứng + bằng + **hình cắt A-A** qua chính giữa, dóng ngang; góc chiếu thứ nhất (TCVN); chi tiết tự chọn mặt lớn nhất làm hình chiếu đứng, cạnh dài/đường tâm nằm ngang |
| **Tỷ lệ** | Chỉ dùng tỷ lệ chuẩn TCVN 7286:2003 (10:1, 5:1, 2:1, 1:1, 1:2, 1:5, 1:10…), chọn tỷ lệ lớn nhất còn đặt vừa |
| **Khổ giấy** | Bản vẽ lắp: **A3 ngang**. Bản vẽ chi tiết: A4 đứng, tự chuyển A3 ngang nếu phải thu nhỏ hơn 1:2 |
| **Bố trí** | Tránh khung tên và ghi chú; tận dụng khoảng trống cạnh khung tên trên khổ A3 |
| **Khung tên** | Hộp thoại nhập tên người, ngày, đơn vị, dấu (A, T, B, I) → iProperty của bản vẽ, mọi khung tên đổi theo; **1 template chuẩn** cho mọi dự án; số tờ ghi bằng chữ (không ô nhập, Inventor không hỏi số tờ); vật liệu, khối lượng, tỷ lệ lấy từ mô hình |
| **Xuất file** | Lưu `<PN tổng>.idw` vào thư mục `2D` cạnh file `.iam`; hỏi ghi đè hoặc lưu bản mới; tùy chọn xuất DWG |
| **Mạch điện tử** | Tên gọi bắt đầu bằng *Mạch* / *PCB*: bộ BK · BL · KM · BS · tấm mạch (3 tờ) như mẫu CAD; KM đọc BOM Altium, BS chèn ảnh sơ đồ; không xuất bản vẽ linh kiện |
| **Cập nhật** | Chạy rule khi đang mở file `.idw`: giữ nguyên tờ đã ghi kích thước, làm lại bảng kê (Balloon đổi số theo), thêm Balloon và tờ mới đúng vị trí — xem [Cập nhật bản vẽ](#-cập-nhật-bản-vẽ-đã-xuất) |
| **Mã hiệu TT05** | Rule `Ma_Hieu_TT05`: cấp Part Number `AA.B__B.XX.XX.YY.ZZ` theo vị trí trong BOM (không đánh lại mã đã có), kiểm tra mã ngành, ký hiệu sản phẩm, trùng mã; rule xuất bản vẽ cảnh báo mã sai trước khi xuất |

---

## 🚀 Quy trình làm việc

| Bước | Việc làm | Ai / công cụ | Kết quả |
| :---: | :--- | :--- | :--- |
| **0** | Cài rule (một lần): **Manage** → **iLogic Browser** → **External Rules** → chuột phải → **Add External Rule** → chọn `Creat_Drawing_STV.iLogicVb` (và `Ma_Hieu_TT05.iLogicVb`). Kiểm tra `TEMPLATE_CHUAN` trỏ đúng template chuẩn ([`Template/STV-Inventor 2021.idw`](Template/README.md)) | Kỹ sư | Rule có trong iLogic Browser |
| **1** | Tổ chức thư mục dự án theo [`Mau_du_an/`](Mau_du_an/README.md): `.iam` tổng ở gốc, cụm trong `Cum\`, mạch điện tử trong `PCB\Mach <mã>\` (BOM, ảnh sơ đồ, mô hình). Thư mục dự án nằm trong workspace của Project (`.ipj`) | Kỹ sư | Không có file *missing* |
| **2** | **Đánh Part Number đầy đủ** cho file lắp tổng và mọi cụm, chi tiết, mạch: chạy rule `Ma_Hieu_TT05` để cấp mã theo Thông tư 05, hoặc điền tay — xem [Mã hiệu theo Thông tư 05](#-mã-hiệu-theo-thông-tư-05) | Kỹ sư / rule | BOM đúng phân cấp |
| **3** | **Điền iProperties**: Comments, Description, Subject, Project (mọi file có bản vẽ), Material (chi tiết `.ipt`) | Kỹ sư | Khung tên, bảng kê đầy đủ |
| **4** | Mở **file `.iam` tổng** → chuột phải `Creat_Drawing_STV` → **Run Rule** | Rule | Kiểm tra PN tổng, iProperties |
| **5** | Hộp **xác nhận**: số cụm, chi tiết, mạch, nơi lưu và **cảnh báo file thiếu iProperties** — thiếu thì bấm **No**, điền đủ rồi chạy lại | Kỹ sư | |
| **6** | Hộp **khung tên**: tên người, ngày, đơn vị, dấu (lần sau tự điền lại) → hộp **mạch điện tử**: xác nhận file BOM, ảnh sơ đồ | Kỹ sư | |
| **7** | Rule tạo tập bản vẽ, đọc **báo cáo** cuối (lỗi, linh kiện cần xem tên, Balloon cần đặt tay) | Rule | `2D\<PN tổng>.idw` |
| **8** | Ghi kích thước, dung sai, nhám, YCKT — [Bước 2](#-bước-2--hoàn-thiện-bằng-inventor-automation-skill) | Kỹ sư / AI agent | Bản vẽ hoàn chỉnh |
| **9** | Mô hình thay đổi: mở `.idw` → **Run Rule** (chế độ cập nhật) → kiểm tra → **Save** | Rule | Giữ kích thước đã ghi |

Hướng dẫn chi tiết từng bước: [**docs/HUONG_DAN_SU_DUNG.md**](docs/HUONG_DAN_SU_DUNG.md).

---

## ✅ Yêu cầu bắt buộc trước khi chạy rule

> [!IMPORTANT]
> **File lắp tổng phải có Part Number đầy đủ** (đuôi `.00`, ví dụ `AA.TB-MP-HLCTĐK.00.00.00.00`, `AA` là mã ngành theo Phụ lục III Thông tư 05) trước khi chạy rule. Thiếu hoặc sai đuôi, rule **dừng ngay** và báo cần điền. Part Number tổng là ký hiệu của bảng kê, bản vẽ lắp tổng và tên file xuất `2D\<PN tổng>.idw`.

Mọi file sẽ có bản vẽ (file lắp tổng, cụm, chi tiết, mạch) phải điền **đầy đủ** các iProperty sau. Rule kiểm tra trước khi xuất: file nào thiếu được liệt kê trong hộp xác nhận (và báo cáo cuối) — ô tương ứng trên bản vẽ sẽ để trống nếu vẫn chạy tiếp.

| iProperty | Thẻ (*iProperties*) | Lắp tổng / cụm `.iam` | Chi tiết `.ipt` | Mạch | Hiện ở đâu trên bản vẽ |
| :--- | :--- | :---: | :---: | :---: | :--- |
| **Part Number** | Project | ✅ đuôi `.00` | ✅ | ✅ đuôi `.00` | Ký hiệu (khung tên, cột Ký hiệu bảng kê), tên tờ; quyết định loại bản vẽ |
| **Comments** | Summary | ✅ | ✅ | ✅ bắt đầu *Mạch* | Tên gọi (cột Tên gọi bảng kê), tên tờ; nhận diện mạch |
| **Description** | Project | ✅ | ✅ | ✅ | Tên gọi dự phòng khi Comments trống; ô mô tả của khung tên (tùy template) |
| **Subject** | Summary | ✅ | ✅ | ✅ | **Ô tên lớn của khung tên**; dòng *TÀI LIỆU* của bảng kê |
| **Project** | Project | ✅ | ✅ | ✅ | **Ô trên cùng của khung tên** (tên cụm cha / sản phẩm) |
| **Material** | Physical | — | ✅ (không để *Generic*) | — | Ô vật liệu khung tên bản vẽ chi tiết |

Ví dụ cho một cụm:

| iProperty | Giá trị |
| :--- | :--- |
| Part Number | `AA.TB-MP-HLCTĐK.01.02.00.00` |
| Comments | `Hộp điều khiển trung gian` |
| Description | `Hộp điều khiển trung gian` |
| Subject | `HỘP ĐIỀU KHIỂN TRUNG GIAN` |
| Project | `ĂNG TEN TRUYỀN NHẬN DỮ LIỆU` *(cụm cha)* |

> [!TIP]
> Điền nhanh cho nhiều file: mở cụm → **Manage** → **Bill of Materials** → tab *Structured* → sửa thẳng các cột *Part Number*, *Description*… (thêm cột Comments, Subject, Project bằng *Choose Columns*), hoặc dùng *Design Assistant*.

Kiểm tra thêm:

- [ ] Project (`.ipj`) có workspace chứa thư mục dự án; mở `.iam` tổng không có file *missing*.
- [ ] Chi tiết mua: BOM Structure = **Purchased** hoặc để trống Part Number (không cần các iProperty khác).
- [ ] Mỗi mạch có thư mục `PCB\Mach <mã>\` (BOM, ảnh sơ đồ) — xem [Mạch điện tử](#-mạch-điện-tử).
- [ ] `TEMPLATE_CHUAN` trỏ tới file template có thật.

---

## 🧩 Chuẩn bị mô hình

### Quy ước Part Number và phân loại

Rule xét **Structured BOM cấp 1** của từng cụm (tự bật Structured BOM nếu đang tắt):

```mermaid
flowchart TD
    R["Dòng BOM"] --> Q1{"Virtual / Reference /<br/>Phantom?"}
    Q1 -- "Reference, Phantom" --> X["⛔ Bỏ qua"]
    Q1 -- "Virtual" --> M
    Q1 -- "Không" --> Q2{"Content Center?"}
    Q2 -- "Có" --> M["🛒 SẢN PHẨM MUA<br/>không xuất 2D<br/>cột Ký hiệu để trống"]
    Q2 -- "Không" --> Q3{"Có Part Number và<br/>BOM khác Purchased?"}
    Q3 -- "Không" --> M
    Q3 -- "Có" --> Q4{"File .iam và PN<br/>kết thúc '.00'?"}
    Q4 -- "Có" --> C["🧩 ĐƠN VỊ LẮP<br/>Bảng kê + Bản vẽ lắp<br/>rồi xét tiếp bên trong"]
    Q4 -- "Không" --> D["🔩 CHI TIẾT<br/>Bản vẽ chi tiết"]

    style M fill:#6E7681,color:#FFFFFF
    style C fill:#EE7600,color:#FFFFFF
    style D fill:#1F6FEB,color:#FFFFFF
    style X fill:#DA251D,color:#FFFFFF
```

Ví dụ:

| Part Number | Loại file | Kết quả |
| :--- | :---: | :--- |
| `06.TB-CNLCT.00.00.00` | `.iam` (đang mở) | Cụm tổng: luôn có BK + BL |
| `06.TB-CNLCT.01.00.00` | `.iam` | Đơn vị lắp: BK + BL, rồi xét các chi tiết bên trong |
| `06.TB-CNLCT.00.00.01` | `.ipt` | Bản vẽ chi tiết |
| `06.TB-CNLCT.00.00.13` | `.ipt` Content Center | Sản phẩm mua, không xuất 2D |
| *(trống)* | bất kỳ | Sản phẩm mua, không xuất 2D |

> [!TIP]
> Một file `.iam` **không** có đuôi `.00` (ví dụ cụm hàn) được coi là **chi tiết** và có bản vẽ chi tiết riêng.

> [!NOTE]
> **Mạch điện tử**: file `.iam` (hoặc `.ipt`) có đuôi `.00` mà *Comments* hoặc *Description* bắt đầu bằng **Mạch** / **PCB** (ví dụ `Mạch TBTT.01`) có **bộ bản vẽ mạch** (xem [Mạch điện tử](#-mạch-điện-tử)), không xuất bản vẽ chi tiết các linh kiện bên trong (Board, R1, C3…). Trong bảng kê của cụm cha, mạch nằm ở nhóm *ĐƠN VỊ LẮP*. Đổi chữ nhận diện ở `MACH_TU_KHOA`.

### 🏷️ Mã hiệu theo Thông tư 05

Part Number theo Điều 16, 17 Thông tư 05/2026/TT-BQP: `AA.B__B.XXX.YYY.ZZZ` — mã ngành (Phụ lục III, `01`–`19`), ký hiệu sản phẩm (chữ in hoa, số, gạch nối, tối đa 12 ký tự), các nhóm số hiệu tổ hợp, đơn vị lắp (1 nhóm), chi tiết. Tờ bản vẽ của cụm có nhóm cuối `00`, khớp đuôi `.00` của rule.

| Part Number (2 nhóm tổ hợp) | Vai trò |
| :--- | :--- |
| `10.SPL-30.00.00.00.00` | Sản phẩm (`.iam` tổng) |
| `10.SPL-30.01.00.00.00` / `10.SPL-30.01.02.00.00` | Tổ hợp tầng 1 / tầng 2 |
| `10.SPL-30.01.02.05.00` | Đơn vị lắp (cụm, mạch điện tử) |
| `10.SPL-30.01.02.05.03` | Chi tiết của đơn vị lắp |
| `10.SPL-30.01.00.00.07` | Chi tiết nằm thẳng trong tổ hợp |

Rule **`Ma_Hieu_TT05`** (mở `.iam` tổng → Run Rule) cấp mã cho file chưa có mã đúng theo vị trí trong BOM — **không đánh lại mã đã có**, số mới là số lớn nhất trong nhóm + 1 — và kiểm tra mã ngành, ký hiệu sản phẩm, trùng mã, mã lệch cụm cha. Rule ghi Part Number nhưng không lưu; báo cáo đầy đủ ở `Ma hieu TT05.txt` cạnh `.iam` tổng. Chi tiết, các điểm Thông tư chưa rõ và cách xử lý: [**docs/MA_HIEU_TT05.md**](docs/MA_HIEU_TT05.md).

---

## ⚡ Mạch điện tử

Mỗi mạch (ví dụ `Mạch TBTT.01`, PN `….01.02.01.00`) có bộ bản vẽ giống bộ làm tay trên AutoCAD theo mẫu MEVM-1:

| Tờ | Khổ | Nội dung | Nguồn |
| :--- | :---: | :--- | :--- |
| **BK** | A4 | *TÀI LIỆU*: BL, KM, BS (khổ thật) · *CHI TIẾT*: vật liệu FR4, tấm mạch `….01` vị trí 1 | Ghi chữ vào lưới của khung tên `KTM BK` |
| **BL** | A3 | 3 hình chiếu, yêu cầu kỹ thuật hàn, chú dẫn **1** chỉ tấm mạch | Mô hình mạch |
| **KM** | A4 | *Bảng thống kê linh kiện*: ký hiệu gộp (`C3–C11, C14–C20`), tên tiếng Việt (`Tụ điện 10uF 1210`, `Vi mạch STM32F407VET6`), số lượng; dài thì sang tờ sau | File BOM Altium `.xlsx` / `.csv` |
| **BS** | A3 | *Sơ đồ nguyên lý*: mỗi ảnh một tờ, ảnh dọc → A3 đứng | Ảnh sơ đồ (`.jpg`, `.png`) |
| **Tấm mạch** 1/3 · 2/3 · 3/3 | A3 | *Đường mạch mặt trên* · *mặt dưới* · *vị trí lỗ khoan* (ẩn linh kiện, dấu tâm lỗ lớn); kích thước bao; yêu cầu kỹ thuật; tỷ lệ chuẩn chung cho 3 tờ | Mô hình mạch (tấm mạch = vật mỏng lớn nhất, tên `Board…` được ưu tiên) |

- **Cách tổ chức thư mục nguồn** (BOM, ảnh sơ đồ, mô hình): [docs/HUONG_DAN_SU_DUNG.md – 3.4](docs/HUONG_DAN_SU_DUNG.md#34-nguồn-cho-bản-vẽ-mạch-điện-tử).
- **Nguồn BOM / ảnh** được tự tìm: thư mục có tên chứa mã mạch (ví dụ `PCB\Project Outputs for 1. Mạch TBTT.01\BOM\…xlsx` và `…\Ảnh schemtic\*.jpg`) trong thư mục dự án, rồi quanh file mô hình (`…\ExportSTEP\<mạch>.step`). Ảnh layout PCB trong cùng thư mục bị loại theo màu. Hộp thoại cho sửa lại trước khi tạo; lựa chọn được nhớ trong `.iam` tổng.
- **Khung tên** KM, BS, tấm mạch được tạo tự động từ khung tên có sẵn của template (`KTM Mạch KM - Thống kê linh kiện`, `KTM Mạch BS - Sơ đồ nguyên lý`, `KTM Mạch TM - Tấm mạch TBTT.01` — mỗi mạch một khung tên tấm mạch — và bản `… (tờ sau)` cho tờ thứ 2 trở đi; ảnh sơ đồ nằm trong ký hiệu `Ảnh sơ đồ BS - TBTT.01 tờ 1`…): ô tên tài liệu (*BẢNG THỐNG KÊ LINH KIỆN*, *SƠ ĐỒ NGUYÊN LÝ*, *TẤM BẢNG MẠCH*), ô PN (`<PN> KM`, `<PN> BS`, `<PN>.01`), ô vật liệu FR4. Không cần thêm sheet mẫu.
- Không có BOM: tờ KM để trống (ghi tay). Không có ảnh: không tạo tờ BS. Báo cáo liệt kê linh kiện phải đoán tên (ví dụ tụ hóa) để kiểm tra lại.
- `MACH_TAO_BO = False` trở về cách của bản 1.1 (chỉ bản vẽ lắp).

---

## 🔄 Cập nhật bản vẽ đã xuất

Khi mô hình thay đổi (thêm / bớt chi tiết, đổi Part Number, đổi cấu trúc cụm) sau khi đã ghi kích thước, **không xuất lại**: mở file `.idw` đã xuất (để nó là tài liệu đang hoạt động) rồi chạy **cùng rule**. Rule tự nhận chế độ *Cập nhật*:

| Đối tượng | Cách xử lý |
| :--- | :--- |
| Tờ bản vẽ lắp / chi tiết đã có | **Giữ nguyên** hình chiếu, kích thước, ghi chú (hình chiếu tự cập nhật theo mô hình); đổi Part Number ở đầu tên tờ theo PN mới |
| Tờ bảng kê | Làm lại theo BOM mới (chia nhóm, đánh lại vị trí); giữ giá trị gõ tay ở cột *Chú thích*, *Miền* |
| Balloon trên bản vẽ lắp | **Tự đổi số** theo bảng kê mới; tờ đã có Balloon được thêm Balloon cho linh kiện mới (kiểm tra vị trí) |
| Cụm / chi tiết mới | Tạo tờ như khi xuất mới, **chèn đúng vị trí** theo BOM |
| Mạch chỉ có bản vẽ lắp (xuất bằng bản 1.1) | Thêm BK trước, KM, BS, tấm mạch sau bản vẽ lắp cũ |
| Ô nhập *Tờ / Số tờ* (bản 1.0–1.1) | Gỡ khỏi khung tên; số tờ ghi lại bằng chữ |
| Tờ không còn trong mô hình | Giữ nguyên, dời xuống cuối, liệt kê trong báo cáo để xóa tay |

Tờ được ghép với mô hình theo **file** mà hình chiếu / Parts List tham chiếu, nên đổi Part Number hay tên tờ không làm mất liên kết. Bản vẽ phải nằm trong workspace của Project đang dùng (không có file mô hình *missing*), nếu không rule dừng và không sửa gì. Trước khi sửa, rule lưu bản sao vào thư mục `Sao luu` cạnh file `.idw`; sau khi chạy, bản vẽ **chưa được lưu**: kiểm tra rồi bấm *Save*.

> [!WARNING]
> Ghi chú có ghi số vị trí (ví dụ *"vị trí 1 ÷ 7"* trong *YÊU CẦU KỸ THUẬT*) là chữ tĩnh: phải sửa tay nếu số vị trí đã đổi.

---

## 📄 Template bản vẽ

Mọi dự án dùng **một template chuẩn** (`TEMPLATE_CHUAN`). Tên người, ngày, đơn vị, dấu **không ghi trong template** mà nhập ở hộp thoại khi chạy rule: rule đổi các ô đó của mọi khung tên thành trường iProperty Custom của bản vẽ (`STV Thiết kế`, `STV Đơn vị 1`, `STV Dấu 1`…), nên sau này sửa ở *iProperties > Custom* là mọi tờ đổi theo. Giá trị nhập được nhớ trong file `.iam` tổng. Để `TEMPLATE_CHUAN = ""` thì rule dùng file `.idw` cạnh `.iam` tổng như bản 1.1.

| Sheet mẫu | Khổ | Khung tên | Dùng cho |
| :--- | :---: | :---: | :--- |
| `Bang ke` | A4 đứng | `KTM BK` | Bảng kê (Parts List theo style TCVN của template) |
| `Ban ve lap` | A3 ngang | `KTM BL` | Bản vẽ lắp |
| `BVCT` | A4 đứng | `KTM` | Bản vẽ chi tiết |

- Tiêu chuẩn bản vẽ (*Active Standard*) phải là **góc chiếu thứ nhất** (ví dụ `TCVN`).
- Các sheet khác trong template (ví dụ *Tờ bìa*) được giữ nguyên ở đầu tập bản vẽ.
- Template gốc không bị sửa: rule làm việc trên bản sao.

Yêu cầu đầy đủ và quy ước đặt tên file mẫu: [**Template/README.md**](Template/README.md).

---

## 📚 Tập bản vẽ đầu ra

### Thứ tự các tờ

```mermaid
flowchart TD
    T["📕 Tờ bìa (nếu template có)"] --> BK0["BK tổng · 06…00.00.00 BK"]
    BK0 --> BL0["BL tổng · 06…00.00.00 BL"]
    BL0 --> BK1["ĐƠN VỊ LẮP 1 · 06…01.00.00<br/>BK → BL → đơn vị lắp con → BVCT của nó"]
    BK1 --> BK2["ĐƠN VỊ LẮP 2 / mạch điện tử<br/>BK → BL → KM → BS → tấm mạch"]
    BK2 --> CT0["CHI TIẾT của cụm tổng<br/>06…00.00.01 → 06…00.00.12"]

    style BK0 fill:#D29922,color:#FFFFFF
    style BK1 fill:#D29922,color:#FFFFFF
    style BK2 fill:#D29922,color:#FFFFFF
    style BL0 fill:#EE7600,color:#FFFFFF
    style CT0 fill:#1F6FEB,color:#FFFFFF
```

Thứ tự tờ **theo bảng kê của cụm**: sau BK, BL của cụm là các *ĐƠN VỊ LẮP* (mỗi đơn vị lắp / mạch kèm toàn bộ bản vẽ của nó), rồi đến các *CHI TIẾT*; trong mỗi nhóm xếp theo Part Number (`CHI_TIET_TRUOC_CUM_CON = True`: chi tiết trước như bản 1.0–1.2). Tên tờ có dạng `<PN> BK - <Tên>` hoặc `<PN> - <Tên>`.

### Bảng kê

| Khổ giấy | Vị trí | Ký hiệu | Tên gọi | S.lượng |
| :---: | :---: | :--- | :--- | :---: |
| | | | <ins>TÀI LIỆU</ins> | |
| A3 | | `<PN cụm>` | `<Subject cụm>` | 1 |
| | | | | |
| | | | <ins>ĐƠN VỊ LẮP</ins> | |
| A3 | 1 | `<PN cụm con>` | `<Tên cụm con>` | 1 |
| | | | | |
| | | | <ins>CHI TIẾT</ins> | |
| A4 | 2 | `<PN chi tiết>` | `<Tên chi tiết>` | 2 |
| | | | | |
| | | | <ins>SẢN PHẨM MUA</ins> | |
| | 3 | | `Bu lông M6x20 …` | 4 |

- Nhóm không có dòng nào thì bỏ cả tiêu đề lẫn dòng trống phía trên.
- Dòng tiêu đề và dòng trống **không có** vị trí, số lượng; chỉ dòng tài liệu có số lượng 1.
- **Vị trí** chạy liên tục 1…n qua các nhóm. Số này chỉ được đánh lại trong Parts List của bản vẽ, **BOM của mô hình giữ nguyên**.
- **Khổ giấy** là khổ thật của bản vẽ lắp hoặc chi tiết sau khi xuất.

### Hình chiếu và bố trí

```text
 Bản vẽ lắp — A3 ngang (góc chiếu thứ nhất)
┌──────────────────────────────────────────────────────────────┐
│    A ┃                          A-A                          │
│  ┌───╋──────────────┐      ┌──────────────┐                  │
│  │   ┃ HÌNH CHIẾU   │ ───▶ │  HÌNH CẮT    │                  │
│  │   ┃   ĐỨNG       │      │   A-A        │                  │
│  └───╋──────────────┘      └──────────────┘                  │
│    A ┃                                                       │
│  ┌──────────────────┐                                        │
│  │ HÌNH CHIẾU BẰNG  │                                        │
│  └──────────────────┘          ┌─────────────────────────────┤
│  YÊU CẦU KỸ THUẬT:             │          KHUNG TÊN          │
└────────────────────────────────┴─────────────────────────────┘
```

- **Hình cắt A-A**: đường cắt thẳng đứng qua chính giữa hình chiếu đứng; mũi tên nhìn từ trái sang (đúng hình chiếu cạnh của góc chiếu thứ nhất); hình cắt dóng ngang với hình chiếu đứng.
- **Bản vẽ chi tiết**: hình chiếu đứng là mặt lớn nhất; cạnh dài nằm ngang; chi tiết tròn xoay thể hiện đường sinh với đường tâm nằm ngang.
- **Bản vẽ lắp**: giữ hướng *Front* của mô hình (tư thế làm việc).

### Tỷ lệ và khổ giấy

| Loại bản vẽ | Khổ mặc định | Đổi khổ khi | Dãy tỷ lệ dùng |
| :--- | :---: | :--- | :--- |
| Bản vẽ lắp | A3 ngang | — | `10:1 · 5:1 · 2:1 · 1:1 · 1:2 · 1:5 · 1:10 · 1:20 · 1:50 · 1:100 · 1:200` |
| Bản vẽ chi tiết | A4 đứng | Trên A4 phải nhỏ hơn 1:2 → **A3 ngang** | như trên |

Rule thử từng tỷ lệ từ lớn đến nhỏ và đặt nhóm hình chiếu ở nhiều vị trí (giữa vùng trên khung tên, sát trái, sát trên). Tỷ lệ được chọn là tỷ lệ lớn nhất mà cả 3 hình chiếu không chạm khung tên, ghi chú, và chừa khoảng hở 20 mm giữa các hình để ghi kích thước.

---

## 🤖 Bước 2 — Hoàn thiện bằng Inventor Automation Skill

Sau khi rule chạy xong, tập bản vẽ đã có hình chiếu nhưng **chưa có kích thước**. Bước 2 dùng AI agent (Claude Code, Claude Desktop, Antigravity, Codex…) với [**inventor-automation-skill**](https://github.com/gennhan/inventor-automation-skill) và bộ tiêu chuẩn [**STV Mechanical Standard**](https://github.com/gennhan/STV-Mechanical-Standard) để hoàn thiện theo TCVN/ISO và quy định STV.

```mermaid
sequenceDiagram
    autonumber
    actor KS as Kỹ sư
    participant INV as Autodesk Inventor
    participant AG as AI agent + Skill
    participant STV as STV Mechanical Standard

    KS->>INV: Chạy rule Creat_Drawing_STV
    INV-->>KS: Tập bản vẽ PN tổng.idw trong thư mục 2D
    KS->>AG: Yêu cầu hoàn thiện từng tờ
    AG->>INV: inv_doctor · inv_capability_probe
    AG->>STV: Tra dung sai lắp ghép, nhám, YCKT
    AG->>INV: Ghi kích thước, dung sai, nhám, GD&T, YCKT
    AG->>INV: Bổ sung hình cắt / hình trích nếu cần
    AG->>INV: inv_review_drawing (checklist C10)
    AG-->>KS: Báo cáo + các mục [KN] / ⚠️ / "Chưa có"
    KS->>INV: Kiểm tra, ký duyệt, xuất PDF
```

### Việc skill đảm nhận

| Hạng mục | Nội dung |
| :--- | :--- |
| **Kích thước** | Kích thước định hình, định vị, kích thước bao; lỗ, rãnh có đủ kích thước và số lượng |
| **Dung sai** | Lắp ghép hệ lỗ tra theo STV; dung sai chung `ISO 2768-mK` |
| **Nhám, GD&T** | Ký hiệu nhám bề mặt, khung dung sai hình học, chuẩn |
| **Hình biểu diễn** | Bổ sung hình cắt, hình trích, hình chiếu riêng khi hình cắt A-A chưa thể hiện hết |
| **Yêu cầu kỹ thuật** | Cập nhật khối *YÊU CẦU KỸ THUẬT* theo quy định STV |
| **Kiểm tra** | Checklist STV `C10` trước khi phát hành; báo các mục `[KN]`, `⚠️`, `"Chưa có"` để kỹ sư quyết định |

### Câu lệnh mẫu cho AI agent

> *"Dùng `inventor-mcp` chạy `inv_doctor` và `inv_capability_probe`, báo phiên bản Inventor và thư mục làm việc CAD."*

> *"Dùng `inventor-automation-skill` mở `<thư mục dự án>\2D\06.TB-CNLCT.00.00.00.idw`. Với tờ bản vẽ chi tiết `06.TB-CNLCT.00.00.01`: ghi đủ kích thước, dung sai lắp ghép và độ nhám theo STV cho các bề mặt lắp ghép, cập nhật yêu cầu kỹ thuật, bổ sung hình cắt nếu cần, sau đó chạy `inv_review_drawing` theo checklist C10."*

> *"Với tờ bản vẽ lắp `06.TB-CNLCT.00.00.00`: ghi kích thước bao, kích thước lắp ghép kèm kiểu lắp, kích thước lắp đặt; đánh số chú dẫn khớp cột Vị trí của tờ bảng kê."*

> [!IMPORTANT]
> **Thư mục làm việc của skill.** Skill chỉ cho phép lưu file nằm trong thư mục làm việc CAD (mặc định `%USERPROFILE%\Documents\CAD-Workspace\Inventor`). Bản vẽ do rule xuất ra nằm trong `<thư mục dự án>\2D`. Hãy chọn **một** trong hai cách:
> - đặt biến `INV_WORKSPACE_DIR` (hoặc `INV_CAD_WORKSPACE`) trong cấu hình MCP `inventor-mcp` trỏ tới thư mục gốc các dự án, ví dụ `D:\ST-Viet`;
> - hoặc sửa `THU_MUC_XUAT` trong rule thành một đường dẫn đầy đủ nằm trong `CAD-Workspace\Inventor`.

> [!WARNING]
> - **Số chú dẫn trên bản vẽ lắp**: số vị trí trên bảng kê đã được rule đánh lại theo nhóm, khác số *Item* trong BOM của mô hình. Balloon đặt trên bản vẽ lắp tự lấy số theo cột *Vị trí* của tờ bảng kê (và đổi theo khi cập nhật).
> - **Dung sai chung**: yêu cầu kỹ thuật trong template mẫu ghi `TCVN 2263-1:2007-mk`; skill sẽ thay bằng `ISO 2768-mK` theo quy định STV.
> - **Chi tiết tiêu chuẩn trong hình cắt lắp**: theo TCVN, bu lông, đai ốc, trục đặc… không cắt dọc. Rule chưa xử lý riêng việc này, cần kiểm tra khi hoàn thiện bản vẽ lắp.

---

## 🔧 Cấu hình

Mọi tùy chọn nằm ở phần `CẤU HÌNH` đầu file rule, mỗi dòng có chú thích tiếng Việt. Một số tùy chọn hay dùng:

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `TEMPLATE_CHUAN` | `"…\Template\STV-Inventor 2021.idw"` | Template chuẩn cho mọi dự án (`""`: dùng `.idw` cạnh `.iam`) |
| `HOI_KHUNG_TEN` | `True` | Hộp thoại khung tên (tên người, ngày, đơn vị, dấu) |
| `KT_CHUC_DANH` | `{"C.N.N.V", "Tổ trưởng", …, "Vẽ"}` | Nhãn chức danh trong khung tên |
| `THU_MUC_XUAT` | `"2D"` | Thư mục con cạnh `.iam` hoặc đường dẫn đầy đủ |
| `DUOI_CUM` | `".00"` | Đuôi Part Number của cụm có bảng kê + bản vẽ lắp |
| `KIEM_TRA_MA_HIEU` | `True` | Cảnh báo file có mã sai Thông tư 05 ở hộp xác nhận |
| `TY_LE_CHUAN` | `{10, 5, 2, 1, 1/2, 1/5 …}` | Dãy tỷ lệ được phép dùng |
| `BVL_A3_NGANG` | `True` | Bản vẽ lắp luôn A3 ngang |
| `HINH_CAT_CANH` | `True` | Hình chiếu cạnh là hình cắt A-A |
| `BK_CHIA_NHOM` | `True` | Chia nhóm bảng kê |
| `XUAT_DWG` | `False` | Xuất thêm DWG |
| `MACH_TU_KHOA` | `{"mach", "pcb"}` | Chữ đầu Tên gọi / Description nhận diện mạch điện tử |
| `MACH_TAO_BO` | `True` | Mạch: bộ BK, BL, KM, BS, tấm mạch (`False`: chỉ bản vẽ lắp) |
| `CN_LAM_LAI_BANG_KE` | `True` | Khi cập nhật: làm lại tờ bảng kê |
| `CN_THEM_BALLOON` | `True` | Khi cập nhật: thêm Balloon cho linh kiện mới |

Danh sách đầy đủ: [**docs/CAU_HINH.md**](docs/CAU_HINH.md).

---

## 🧯 Xử lý sự cố

Cuối mỗi lần chạy, rule hiện **báo cáo** gồm số tờ, số lỗi và các **ghi chú**. Một số ghi chú thường gặp:

| Ghi chú / hiện tượng | Nguyên nhân | Cách xử lý |
| :--- | :--- | :--- |
| *Hãy mở file lắp tổng (.iam)…* | Tài liệu đang mở không phải `.iam` / `.idw` | Mở file lắp tổng (xuất mới) hoặc file `.idw` đã xuất (cập nhật) rồi chạy lại |
| *Chưa đặt được Balloon…* | Linh kiện bị che khuất trên mọi hình chiếu của bản vẽ lắp | Đặt Balloon tay (hoặc thêm hình chiếu / hình cắt thấy linh kiện) |
| *Bản vẽ có … file mô hình không tìm thấy* | Bản vẽ mở ngoài workspace của Project (`.ipj`) hoặc mô hình bị dời | Mở bằng đúng Project, hoặc *Manage › Replace / Resolve Link* rồi chạy lại |
| *Tờ không còn trong mô hình* | Chi tiết / cụm đã bị xóa hoặc thay file khỏi mô hình | Kiểm tra rồi xóa tờ nếu không cần |
| *Không có file template .idw trong thư mục…* | Chưa chép template cạnh `.iam` | Chép file mẫu từ [`Template/`](Template/README.md) |
| *Template thiếu sheet "…"* | Tên sheet mẫu sai | Đổi tên sheet thành `Bang ke`, `Ban ve lap`, `BVCT` |
| *… có đuôi .00 nhưng là chi tiết (.ipt)* | Part Number của chi tiết đặt nhầm đuôi cụm | Sửa Part Number |
| *… mã hiệu chưa đúng Thông tư 05* | Mã sai cấu trúc, khác mã ngành / ký hiệu / số nhóm của file lắp tổng | Bấm **No**, chạy `Ma_Hieu_TT05`, đọc `Ma hieu TT05.txt` |
| *Đã bật Structured BOM cho …* | Cụm chưa bật Structured BOM | Bình thường; Inventor sẽ hỏi lưu file `.iam` khi đóng |
| *Parts List không có cột "vi tri"* | Style Parts List đặt tên cột khác | Sửa các biến `BK_COT_*` |
| *không tạo được hình cắt …, dùng hình chiếu cạnh* | Đường cắt giữa không cắt qua vật liệu | Tự thêm hình cắt phù hợp ở Bước 2 |
| *quá lớn so với khổ giấy* | Mô hình quá lớn ngay cả ở 1:200 | Thêm tỷ lệ nhỏ hơn vào `TY_LE_CHUAN` hoặc dùng khổ lớn hơn |
| *…idw đang mở trong Inventor nên không ghi đè được* | File cũ đang mở | Rule tự lưu bản mới có ngày giờ; đóng file cũ nếu muốn ghi đè |

Thêm câu hỏi thường gặp: [**docs/HUONG_DAN_SU_DUNG.md**](docs/HUONG_DAN_SU_DUNG.md#-câu-hỏi-thường-gặp).

---

## 📂 Cấu trúc thư mục

```text
creat-drawing-stv/
├── Creat_Drawing_STV.iLogicVb     # Rule iLogic chính (v1.3)
├── Ma_Hieu_TT05.iLogicVb          # Rule cấp / kiểm tra mã hiệu theo Thông tư 05 (v1.0)
├── README.md                      # Tài liệu này
├── CHANGELOG.md                   # Lịch sử phiên bản
├── LICENSE                        # Giấy phép MIT
├── docs/
│   ├── HUONG_DAN_SU_DUNG.md       # Hướng dẫn sử dụng chi tiết
│   ├── CAU_HINH.md                # Tra cứu toàn bộ biến cấu hình
│   ├── MA_HIEU_TT05.md            # Mã hiệu theo Thông tư 05: cấu trúc, thuật toán, rule Ma_Hieu_TT05
│   └── images/                    # Ảnh minh họa cho tài liệu
├── test/
│   ├── chay_kiem_thu.ps1          # Kiểm thử phần lõi Ma_Hieu_TT05 ngoài Inventor (vbc.exe)
│   └── Ma_Hieu_TT05_test.vb
├── Template/
│   └── README.md                  # Yêu cầu template; nơi đặt các bản vẽ mẫu .idw
├── Mau_du_an/                     # Bộ thư mục dự án mẫu: cần file gì, đặt ở đâu (README từng cấp)
└── archive/
    └── Creat_Drawing_BangKe_ban_cu.iLogicVb   # Bản cũ (bảng kê vẽ bằng sketch)
```

---

## 📌 Lộ trình

- [x] **v1.0** — Bảng kê chia nhóm bằng Parts List, 3 hình chiếu với hình cắt A-A, tỷ lệ chuẩn TCVN 7286, bản vẽ lắp A3 ngang, bố trí tránh khung tên và ghi chú.
- [x] **v1.3** — Mã hiệu theo Thông tư 05/2026/TT-BQP: rule `Ma_Hieu_TT05` cấp / kiểm tra Part Number.
- [ ] Chạy thử bước **ghi** Part Number của `Ma_Hieu_TT05` trên dự án thật (phần tính mã đã chạy thử ở chế độ giả lập).
- [ ] Bộ template mẫu trong thư mục [`Template/`](Template/README.md).
- [ ] Ảnh minh họa kết quả trong `docs/images/`.
- [ ] Không cắt dọc chi tiết tiêu chuẩn (bu lông, đai ốc, trục đặc) trong hình cắt bản vẽ lắp.
- [ ] Kiểm thử trên Inventor 2022 trở lên.

---

## 📄 Giấy phép

Phát hành theo giấy phép **MIT** — xem [LICENSE](LICENSE).

---

<div align="center">
  <p>
    Phát triển cho kỹ sư cơ khí Việt Nam bởi
    <a href="https://github.com/gennhan"><strong>@gennhan</strong></a>
  </p>
  <p>
    <sub>Dùng cùng <a href="https://github.com/gennhan/inventor-automation-skill">inventor-automation-skill</a> và <a href="https://github.com/gennhan/STV-Mechanical-Standard">STV Mechanical Standard</a></sub>
  </p>
</div>
