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
  <a href="#-mã-hiệu-theo-tt05">Mã hiệu TT05</a> •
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

Rule đi kèm [`Ma_Hieu_TT05.iLogicVb`](Ma_Hieu_TT05.iLogicVb) **cấp và kiểm tra Part Number** theo TT05 trước khi xuất — xem [Mã hiệu theo TT05](#-mã-hiệu-theo-tt05).

Mỗi bản vẽ có sẵn **3 hình chiếu** (đứng, bằng, cạnh là **hình cắt A-A**), **tỷ lệ chuẩn** và **khung tên đã điền**. Kỹ sư chỉ còn việc ghi kích thước, dung sai, độ nhám. Phần này có thể giao tiếp cho AI agent dùng [**Inventor Automation Skill**](https://github.com/gennhan/inventor-automation-skill) (xem [Bước 2](#-bước-2--hoàn-thiện-bằng-inventor-automation-skill)).

> [!NOTE]
> Rule đã được chạy thử trên **Autodesk Inventor 2021.2** với một cụm lắp thật (4 cụm, 19 chi tiết, 27 tờ, khoảng 1 phút, không lỗi). Các phiên bản Inventor mới hơn chưa được kiểm thử.

---

## 🧭 Quy trình tổng thể

```mermaid
flowchart LR
    A["🧩 Mô hình 3D<br/>.iam + .ipt<br/>iProperties đầy đủ"] --> M["🔖 BƯỚC 0<br/>Rule iLogic<br/>Ma_Hieu_TT05"]
    M --> N["🏷️ Part Number<br/>đúng TT05<br/>Save All"]
    N --> B["📄 Template .idw chuẩn<br/>+ hộp thoại khung tên"]
    B --> C["🔧 BƯỚC 1<br/>Rule iLogic<br/>Creat_Drawing_STV"]
    C -. "cảnh báo<br/>mã sai TT05" .-> M
    C --> D["📚 Tập bản vẽ dựng sẵn<br/>thư mục 2D: PN tổng.idw<br/>BK · BL · BVCT"]
    D --> E["🤖 BƯỚC 2<br/>AI agent +<br/>inventor-automation-skill"]
    E --> F["✅ Bản vẽ hoàn chỉnh<br/>kích thước · dung sai<br/>nhám · YCKT · C10"]
    F --> G["🖨️ Kiểm tra, ký duyệt<br/>xuất PDF / in"]

    style A fill:#1F6FEB,stroke:#58A6FF,color:#FFFFFF
    style M fill:#DA251D,stroke:#FF7B72,color:#FFFFFF
    style N fill:#6E7681,stroke:#8B949E,color:#FFFFFF
    style B fill:#6E7681,stroke:#8B949E,color:#FFFFFF
    style C fill:#EE7600,stroke:#FFA657,color:#FFFFFF
    style D fill:#D29922,stroke:#F2CC60,color:#FFFFFF
    style E fill:#8957E5,stroke:#BC8CFF,color:#FFFFFF
    style F fill:#2EA043,stroke:#56D364,color:#FFFFFF
    style G fill:#2EA043,stroke:#56D364,color:#FFFFFF
```

| Bước | Công cụ | Việc làm | Kết quả |
| :---: | :--- | :--- | :--- |
| **0** | Rule `Ma_Hieu_TT05.iLogicVb` | Chọn tiền tố sản phẩm (đối tác cấp hoặc rule đề xuất), tự tính dãy số theo cây lắp cho file chưa có mã đúng, kiểm tra mã ngành, ký hiệu, trùng mã, mã lệch cụm cha; **duyệt trên bảng** rồi ghi Part Number (không tự lưu) — xem [Mã hiệu theo TT05](#-mã-hiệu-theo-tt05) | Part Number đúng TT05 (sau khi **Save All**), sổ đăng ký `Ma hieu TT05.csv`, báo cáo `Ma hieu TT05.txt` |
| **1** | Rule `Creat_Drawing_STV.iLogicVb` | Kiểm tra lại mã hiệu (cảnh báo nếu còn mã sai → quay lại Bước 0), duyệt BOM, tạo tờ, đặt hình chiếu, hình cắt, tỷ lệ, khổ giấy, bảng kê, khung tên | `2D\<PN tổng>.idw` |
| **2** | AI agent + `inventor-automation-skill` | Ghi kích thước, dung sai lắp ghép, độ nhám, GD&T, yêu cầu kỹ thuật, bổ sung hình cắt/hình trích, kiểm tra theo checklist STV C10 | Bản vẽ sẵn sàng phát hành |

> [!IMPORTANT]
> **Chạy Bước 0 trước Bước 1.** Part Number là ký hiệu trên khung tên, bảng kê và tên tờ của bản vẽ, nên phải đúng và **đã lưu** trước khi xuất. Mô hình thêm cụm hoặc chi tiết mới thì chạy lại Bước 0 (mã đã có giữ nguyên, chỉ cấp mã cho file mới), rồi mới chạy Bước 1 hoặc cập nhật bản vẽ.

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
| **Mã hiệu TT05** | Rule `Ma_Hieu_TT05`: tiền tố `AA.B__B` do đối tác cấp hoặc rule đề xuất, dãy số `XX.XX.YY.ZZ` tự tính theo vị trí trong BOM (không đánh lại mã đã có), duyệt trên bảng trước khi ghi, sổ đăng ký chống cấp lại số đã dùng; kiểm tra mã ngành, ký hiệu sản phẩm, trùng mã; rule xuất bản vẽ cảnh báo mã sai trước khi xuất |

---

## 🚀 Quy trình làm việc

| Bước | Việc làm | Ai / công cụ | Kết quả |
| :---: | :--- | :--- | :--- |
| **0** | Cài rule (một lần): **Manage** → **iLogic Browser** → **External Rules** → chuột phải → **Add External Rule** → chọn `Creat_Drawing_STV.iLogicVb` (và `Ma_Hieu_TT05.iLogicVb`). Kiểm tra `TEMPLATE_CHUAN` trỏ đúng template chuẩn ([`Template/STV-Inventor 2021.idw`](Template/README.md)) | Kỹ sư | Rule có trong iLogic Browser |
| **1** | Tổ chức thư mục dự án theo [`Mau_du_an/`](Mau_du_an/README.md): `.iam` tổng ở gốc, cụm trong `Cum\`, mạch điện tử trong `PCB\Mach <mã>\` (BOM, ảnh sơ đồ, mô hình). Thư mục dự án nằm trong workspace của Project (`.ipj`) | Kỹ sư | Không có file *missing* |
| **2** | **Đánh Part Number theo TT05** cho file lắp tổng và mọi cụm, chi tiết, mạch: mở `.iam` tổng → chạy `Ma_Hieu_TT05` → hộp **tiền tố** (dán tiền tố đối tác cấp, hoặc để rule đề xuất) → **bảng duyệt** → **Áp dụng** → **Save All**. Hoặc điền tay theo [Yêu cầu mới về Part Number](#yêu-cầu-mới-về-part-number) | Kỹ sư / rule | Mã đúng phân cấp, báo cáo `Ma hieu TT05.txt` |
| **3** | **Điền iProperties**: Comments, Description, Subject, Project (mọi file có bản vẽ), Material (chi tiết `.ipt`) | Kỹ sư | Khung tên, bảng kê đầy đủ |
| **4** | Mở **file `.iam` tổng** → chuột phải `Creat_Drawing_STV` → **Run Rule** | Rule | Kiểm tra PN tổng, iProperties |
| **5** | Hộp **xác nhận**: số cụm, chi tiết, mạch, nơi lưu, **cảnh báo file thiếu iProperties** và **mã hiệu chưa đúng TT05** — có cảnh báo thì bấm **No**, sửa rồi chạy lại | Kỹ sư | |
| **6** | Hộp **khung tên**: tên người, ngày, đơn vị, dấu (lần sau tự điền lại) → hộp **mạch điện tử**: xác nhận file BOM, ảnh sơ đồ | Kỹ sư | |
| **7** | Rule tạo tập bản vẽ, đọc **báo cáo** cuối (lỗi, linh kiện cần xem tên, Balloon cần đặt tay) | Rule | `2D\<PN tổng>.idw` |
| **8** | Ghi kích thước, dung sai, nhám, YCKT — [Bước 2](#-bước-2--hoàn-thiện-bằng-inventor-automation-skill) | Kỹ sư / AI agent | Bản vẽ hoàn chỉnh |
| **9** | Mô hình thay đổi: có cụm / chi tiết mới hoặc đổi PN thì chạy lại `Ma_Hieu_TT05` trên `.iam` tổng → **Save All**; rồi mở `.idw` → **Run Rule** `Creat_Drawing_STV` → **Yes** (chỉ đồng bộ PN) hoặc **No** (cập nhật đầy đủ khi thêm / bớt cụm, chi tiết) → kiểm tra → **Save** | Kỹ sư / rule | Mã mới đúng TT05, giữ kích thước đã ghi |

Hướng dẫn chi tiết từng bước: [**docs/HUONG_DAN_SU_DUNG.md**](docs/HUONG_DAN_SU_DUNG.md).

---

## ✅ Yêu cầu bắt buộc trước khi chạy rule

> [!IMPORTANT]
> **File lắp tổng phải có Part Number đầy đủ** (đuôi `.00`, ví dụ `15.TB-MP-HLCTĐK.00.00.00.00`) trước khi chạy rule. Thiếu hoặc sai đuôi, rule **dừng ngay** và báo cần điền. Part Number tổng là ký hiệu của bảng kê, bản vẽ lắp tổng và tên file xuất `2D\<PN tổng>.idw`.
>
> **Part Number của mọi file theo TT05**: `AA.B__B.XX.XX.YY.ZZ` — mã ngành Phụ lục III, ký hiệu sản phẩm, số hiệu tổ hợp / đơn vị lắp / chi tiết; mọi file cùng mã ngành, ký hiệu, số nhóm với file lắp tổng. Đủ 13 yêu cầu ở [Yêu cầu mới về Part Number](#yêu-cầu-mới-về-part-number). Chạy rule `Ma_Hieu_TT05` để cấp và kiểm tra mã; mã sai chỉ bị cảnh báo khi xuất (không dừng).

Mọi file sẽ có bản vẽ (file lắp tổng, cụm, chi tiết, mạch) phải điền **đầy đủ** các iProperty sau. Rule kiểm tra trước khi xuất: file nào thiếu được liệt kê trong hộp xác nhận (và báo cáo cuối) — ô tương ứng trên bản vẽ sẽ để trống nếu vẫn chạy tiếp.

| iProperty | Thẻ (*iProperties*) | Lắp tổng / cụm `.iam` | Chi tiết `.ipt` | Mạch | Hiện ở đâu trên bản vẽ |
| :--- | :--- | :---: | :---: | :---: | :--- |
| **Part Number** | Project | ✅ mã TT05, đuôi `.00` | ✅ mã TT05, không đuôi `.00` | ✅ mã TT05, đuôi `.00` | Ký hiệu (khung tên, cột Ký hiệu bảng kê), tên tờ; quyết định loại bản vẽ |
| **Comments** | Summary | ✅ | ✅ | ✅ bắt đầu *Mạch* | Tên gọi (cột Tên gọi bảng kê), tên tờ; nhận diện mạch |
| **Description** | Project | ✅ | ✅ | ✅ | Tên gọi dự phòng khi Comments trống; ô mô tả của khung tên (tùy template) |
| **Subject** | Summary | ✅ | ✅ | ✅ | **Ô tên lớn của khung tên**; dòng *TÀI LIỆU* của bảng kê |
| **Project** | Project | ✅ | ✅ | ✅ | **Ô trên cùng của khung tên** (tên cụm cha / sản phẩm) |
| **Material** | Physical | — | ✅ (không để *Generic*) | — | Ô vật liệu khung tên bản vẽ chi tiết |

Ví dụ cho một cụm:

| iProperty | Giá trị |
| :--- | :--- |
| Part Number | `15.TB-MP-HLCTĐK.01.02.00.00` |
| Comments | `Hộp điều khiển trung gian` |
| Description | `Hộp điều khiển trung gian` |
| Subject | `HỘP ĐIỀU KHIỂN TRUNG GIAN` |
| Project | `ĂNG TEN TRUYỀN NHẬN DỮ LIỆU` *(cụm cha)* |

> [!TIP]
> Điền nhanh cho nhiều file: mở cụm → **Manage** → **Bill of Materials** → tab *Structured* → sửa thẳng các cột *Part Number*, *Description*… (thêm cột Comments, Subject, Project bằng *Choose Columns*), hoặc dùng *Design Assistant*.

Kiểm tra thêm:

- [ ] Project (`.ipj`) có workspace chứa thư mục dự án; mở `.iam` tổng không có file *missing*.
- [ ] Chạy `Ma_Hieu_TT05`: **0 lỗi**, không còn file chưa có mã (báo cáo `Ma hieu TT05.txt`); mã đã ghi đã **Save All**.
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
    Q1 -- "Không" --> K{"Thanh khung<br/>Frame Generator?"}
    K -- "Có" --> TK["🧱 CHI TIẾT<br/>chỉ 1 dòng bảng kê, không PN,<br/>không bản vẽ riêng"]
    K -- "Không" --> Q2{"Content Center?"}
    Q2 -- "Có" --> M["🛒 SẢN PHẨM MUA<br/>không xuất 2D<br/>cột Ký hiệu để trống"]
    Q2 -- "Không" --> Q3{"Có Part Number và<br/>BOM khác Purchased?"}
    Q3 -- "Không" --> M
    Q3 -- "Có" --> Q4{"File .iam và PN kết thúc '.00'<br/>(hoặc TT05 Vai trò = Tổ hợp /<br/>Đơn vị lắp, hoặc cụm khung Frame)?"}
    Q4 -- "Có" --> C["🧩 ĐƠN VỊ LẮP<br/>Bảng kê + Bản vẽ lắp<br/>rồi xét tiếp bên trong"]
    Q4 -- "Không" --> D["🔩 CHI TIẾT<br/>Bản vẽ chi tiết"]

    style M fill:#6E7681,color:#FFFFFF
    style C fill:#EE7600,color:#FFFFFF
    style D fill:#1F6FEB,color:#FFFFFF
    style TK fill:#1F6FEB,color:#FFFFFF
    style X fill:#DA251D,color:#FFFFFF
```

Ví dụ:

| Part Number | Loại file | Kết quả |
| :--- | :---: | :--- |
| `06.TB-CNLCT.00.00.00` | `.iam` (đang mở) | Cụm tổng: luôn có BK + BL |
| `06.TB-CNLCT.01.00.00` | `.iam` | Cụm con (nhóm *ĐƠN VỊ LẮP* của bảng kê): BK + BL, rồi xét các chi tiết bên trong |
| `06.TB-CNLCT.00.00.01` | `.ipt` | Bản vẽ chi tiết |
| *(PN bất kỳ)* | `.ipt` Content Center | Sản phẩm mua, không xuất 2D |
| *(PN Inventor tự đặt)* | thanh của khung Frame | 1 dòng nhóm *CHI TIẾT* của bảng kê, ô Ký hiệu trống, không xuất 2D — xem [Khung Frame Generator](#khung-frame-generator) |
| *(trống)* | bất kỳ | Sản phẩm mua, không xuất 2D |

> [!TIP]
> Một file `.iam` **không** có đuôi `.00` (ví dụ cụm hàn) được coi là **chi tiết** và có bản vẽ chi tiết riêng.
>
> **PN ngoại lệ** (không theo TT05, ví dụ giữ nguyên PN đối tác bằng *Giữ PN cũ* trong rule `Ma_Hieu_TT05`): loại bản vẽ lấy theo iProperty Custom **`TT05 Vai trò`** thay cho đuôi `.00`. `Tổ hợp` / `Đơn vị lắp` → bảng kê + bản vẽ lắp (file `.iam` hoặc mạch); `Chi tiết` → bản vẽ chi tiết, kể cả `.iam` có đuôi `.00`. Rule `Ma_Hieu_TT05` tự ghi iProperty này cho file ngoại lệ (đổi tên iProperty: `IPROP_VAI_TRO`, giống nhau ở hai rule).

> [!NOTE]
> **Mạch điện tử**: file `.iam` (hoặc `.ipt`) có đuôi `.00` mà *Comments* hoặc *Description* bắt đầu bằng **Mạch** / **PCB** (ví dụ `Mạch TBTT.01`) có **bộ bản vẽ mạch** (xem [Mạch điện tử](#-mạch-điện-tử)), không xuất bản vẽ chi tiết các linh kiện bên trong (Board, R1, C3…). Trong bảng kê của cụm cha, mạch nằm ở nhóm *ĐƠN VỊ LẮP*. Đổi chữ nhận diện ở `MACH_TU_KHOA`.

---

### Khung (Frame Generator)

Khung dựng bằng *Design > Insert Frame* trong môi trường Assembly: Inventor tạo cụm `Frame ….iam`, file `Skeleton` và mỗi thanh một file `.ipt` Content Center. Cả hai rule nhận khung theo dấu của Frame Generator trong file, không theo tên file.

| | Quy tắc |
| :--- | :--- |
| **Part Number** | Chỉ cụm khung có PN, đánh **1 lần** cho bản vẽ lắp khung. Thanh khung, tấm bịt không cấp PN (PN Inventor tự đặt trong file thanh giữ nguyên, vì Inventor gộp các thanh giống nhau theo PN đó) |
| **Bản vẽ** | Khung có bảng kê + bản vẽ lắp. Thanh khung không có bản vẽ chi tiết |
| **Bảng kê** | Thanh khung ở nhóm **CHI TIẾT**, sau các chi tiết có PN, theo thứ tự BOM; ô *Ký hiệu* trống; *S.lượng* là số thanh (BOM của Inventor ghi tổng chiều dài) |
| **Tên gọi** | `<loại thép> <kích thước> <tiêu chuẩn>; L=<chiều dài mm>`, ví dụ `Thép hộp 60 x 30 x 2 JIS G 3466; L=1600`, `Thép góc L40 x 40 x 3 ISO 657-1; L=570`, `Thép ống inox 304 Ø48,3 x 3,6 ISO 4200; L=2648,3` |

- **Tên gọi** lấy từ dữ liệu Content Center (*Standard*, *Size Designation*, *Family*), *Material* và tham số `G_L`. Muốn tên khác thì gõ vào *Comments* của file thanh, phải có `L=` (ví dụ `Hộp 40x40x3 mạ kẽm; L=930`): rule dùng nguyên văn. Thanh của thư viện riêng không có *Standard*: dùng PN (trống thì *Comments*) + chiều dài.
- **Gộp dòng**: các thanh cùng tên gọi thành 1 dòng, S.lượng cộng dồn, kể cả khi PN trong file thanh khác nhau hoặc để trống.
- **Khung nằm một mình trong cụm** (cụm chỉ có 1 khung, có thể kèm bu lông, sản phẩm mua, file phác thảo) và chưa có PN riêng: cụm đó chính là bản vẽ lắp khung. Khung bên trong không cần PN, các thanh nằm ở bảng kê của cụm.
- **Khung nằm cùng chi tiết khác** (ví dụ bàn = khung + mặt bàn): khung có PN riêng, là 1 dòng *ĐƠN VỊ LẮP* của cụm. Khung nằm trong đơn vị lắp thì lấy số chi tiết (TT05 chỉ có 1 nhóm đơn vị lắp), vẫn có bảng kê + bản vẽ lắp.
- **BOM Structure**: Inventor đặt khung là *Phantom*, bảng kê chỉ thấy các thanh chứ không thấy khung. Khung có PN riêng phải là *Normal*. `Ma_Hieu_TT05` đổi khi **Áp dụng** (cột *Kết quả* báo trước); `Creat_Drawing_STV` gặp khung có PN mà còn Phantom thì hỏi trước khi xuất. Không rule nào tự lưu file.

---

## 🔖 Mã hiệu theo TT05

Từ v1.3, Part Number của mọi file có bản vẽ theo **Điều 16, Điều 17 và Phụ lục III** của TT05. Part Number chính là **mã hiệu tài liệu thiết kế** in ở khung tên, cột *Ký hiệu* của bảng kê và tên tờ.

Hai rule làm việc cùng nhau:

| Rule | Việc làm | Khi nào chạy |
| :--- | :--- | :--- |
| [`Ma_Hieu_TT05.iLogicVb`](Ma_Hieu_TT05.iLogicVb) | **Cấp** mã cho file chưa có mã đúng, **kiểm tra** toàn bộ mã của sản phẩm, ghi báo cáo | Trước khi xuất bản vẽ; mỗi khi thêm cụm / chi tiết mới |
| [`Creat_Drawing_STV.iLogicVb`](Creat_Drawing_STV.iLogicVb) | **Kiểm tra rút gọn** trước khi xuất: mã sai được liệt kê trong hộp xác nhận | Mỗi lần xuất bản vẽ (`KIEM_TRA_MA_HIEU`) |

### Yêu cầu mới về Part Number

> [!IMPORTANT]
> Mọi file có bản vẽ (file lắp tổng, cụm, chi tiết, mạch) phải mang Part Number đúng cấu trúc dưới đây, **cùng mã ngành, cùng ký hiệu sản phẩm, cùng số nhóm và cùng số chữ số mỗi nhóm** với file lắp tổng.

```text
AA . B__B . XX . XX . YY . ZZ
│    │      └──┬──┘   │    └─ chi tiết (01, 02…; 00 = tờ của cụm)
│    │         │      └────── đơn vị lắp (chỉ 1 nhóm)
│    │         └───────────── tổ hợp tầng 1, tầng 2 (SO_NHOM_TO_HOP, mặc định 2 nhóm)
│    └─────────────────────── ký hiệu sản phẩm (Điều 16)
└──────────────────────────── mã ngành (Phụ lục III)
```

| # | Yêu cầu | Đúng | Sai |
| :---: | :--- | :--- | :--- |
| 1 | **Mã ngành `AA`** là 2 chữ số có trong Phụ lục III (`01`–`19`, bảng dưới). Đối tác đã cấp mã ngoài danh sách thì rule vẫn dùng, chỉ cảnh báo | `15.TB-MP-HLCTĐK…` | `25.…` (không có ngành 25) |
| 2 | **Ký hiệu sản phẩm** chỉ gồm chữ in hoa, chữ số, gạch nối `-`; chữ `Đ` được dùng; không dấu chấm, không khoảng trống, không chữ thường; bắt đầu bằng chữ; **tối đa 12 ký tự** (không kể phần cải tiến `M`) | `SPL-30`, `ĐC-100M`, `TB-MP-HLCTĐK` | `SPL.30`, `spl-30`, `SPL 30`, `30-SPL` |
| 3 | Mọi file trong sản phẩm **cùng `AA.B__B`** với file lắp tổng | | Chi tiết mang `19.HLCTDK-25…` trong sản phẩm `15.TB-MP-HLCTĐK` |
| 4 | **Cùng số nhóm số hiệu** với file lắp tổng (mặc định 4 nhóm: 2 tổ hợp + đơn vị lắp + chi tiết) | `…01.02.00.01` | `…01.02.01` (thiếu nhóm) |
| 5 | Mỗi nhóm **2 chữ số** (tối đa 99 mỗi nhóm), cả sản phẩm cùng độ rộng; cần quá 99 thì dùng 3 chữ số cho **cả sản phẩm** | `01.02.00.07` | `01.002.00.07` |
| 6 | **File lắp tổng**: mọi nhóm `00` | `15.TB-MP-HLCTĐK.00.00.00.00` | |
| 7 | **Cụm, mạch** (có bảng kê + bản vẽ lắp): nhóm cuối `00` — như trước, rule xuất bản vẽ nhận cụm theo đuôi `.00` | `…01.02.00.00`, `…01.02.03.00` | |
| 8 | **Chi tiết**: nhóm cuối khác `00` | `…01.02.03.05` | `…01.02.03.00` cho file `.ipt` |
| 9 | **Không có nhóm khác `00` đứng sau một nhóm `00`** trong phần tổ hợp | `…01.00.00.07` | `…00.01.00.00` |
| 10 | Cụm lồng nhau **tối đa** `SO_NHOM_TO_HOP` tầng tổ hợp + 1 tầng đơn vị lắp. Cụm nằm trong đơn vị lắp không có chỗ trong mã | | Cụm trong cụm `…01.02.03.00` |
| 11 | Part Number **không kèm ký hiệu tài liệu** (`BV`, `ĐK`, `TM`…): ký hiệu tài liệu ghi ở khung tên | `…01.02.00.00` | `…01.02.00.00 BV` |
| 12 | **Không đổi mã đã ban hành.** Mã đã dùng trên bản vẽ đã duyệt giữ nguyên dù BOM đổi thứ tự; số bỏ trống không cấp lại | | |
| 13 | **Sản phẩm mua** (bu lông, linh kiện, thiết bị mua): đặt BOM Structure = *Purchased* hoặc để trống Part Number. File PN trống vẫn hiện trong bảng duyệt của `Ma_Hieu_TT05` (mặc định *Sản phẩm mua*) để không bỏ sót chi tiết mới. Để Part Number mặc định (tên file) với BOM *Normal* thì rule sẽ **đề xuất mã** cho nó như một chi tiết | | Động cơ STEP mua về, BOM *Normal*, PN = tên file |

**Phụ lục III — mã ngành sản phẩm:**

| Mã | Ngành | Mã | Ngành | Mã | Ngành |
| :---: | :--- | :---: | :--- | :---: | :--- |
| `01` | Công binh | `08` | Máy bay | `15` | Thông tin |
| `02` | Công nghệ thông tin | `09` | Ra đa | `16` | Tình báo - Trinh sát |
| `03` | Cơ yếu | `10` | Súng pháo | `17` | Vũ khí dưới nước |
| `04` | Đạn dược | `11` | Tác chiến điện tử | `18` | Xe - Máy |
| `05` | Đo lường | `12` | Tàu thuyền | `19` | Các chuyên ngành khác |
| `06` | Hóa học - Phóng xạ | `13` | Tăng - Thiết giáp | | |
| `07` | Khí tài điện tử - Quang học | `14` | Tên lửa | | |

**Ký hiệu sản phẩm (Điều 16):**

- **Phần chữ** đứng đầu: chữ cái đầu các từ của tên sản phẩm (`Xe chiến đấu bộ binh` → `XCB`, `Súng phóng lựu liên thanh` → `SPL`); tên dài được dùng chữ viết tắt của nhóm từ.
- **Phần số** (không bắt buộc): thông số nhận dạng không kèm đơn vị (cỡ nòng, kích thước, tải trọng…), năm bắt đầu thiết kế hoặc số phiên bản; cách phần chữ bằng `-` (`SPL-30`, `ĐC-100`).
- **Cải tiến**: thêm `M` sau nhóm ký tự chính (`ĐC-100` → `ĐC-100M`); ký hiệu cũ đã tận cùng bằng `M` thì thêm `-M` (`OND2M` → `OND2M-M`). Phần cải tiến không tính vào 12 ký tự.
- **Cùng tên, cỡ, kiểu nhưng khác tác dụng**: thêm `-` và chữ viết tắt tác dụng ở cuối (`ĐC-100-PST`).

### Vai trò và cách đánh số

Mã của một file cho biết vị trí của nó trong cây sản phẩm. Ví dụ sản phẩm `15.TB-MP-HLCTĐK`, 2 nhóm tổ hợp:

| Part Number | Vai trò | File | Bảng kê / bản vẽ |
| :--- | :--- | :--- | :--- |
| `15.TB-MP-HLCTĐK.00.00.00.00` | Sản phẩm | `.iam` tổng | BK + BL tổng |
| `15.TB-MP-HLCTĐK.01.00.00.00` | Tổ hợp tầng 1 | cụm cấp 1 | BK + BL |
| `15.TB-MP-HLCTĐK.01.02.00.00` | Tổ hợp tầng 2 | cụm cấp 2 | BK + BL |
| `15.TB-MP-HLCTĐK.01.02.03.00` | Đơn vị lắp | cụm cấp 3, mạch điện tử | BK + BL (mạch: bộ bản vẽ mạch) |
| `15.TB-MP-HLCTĐK.01.02.03.05` | Chi tiết của đơn vị lắp | `.ipt`, cụm hàn | Bản vẽ chi tiết |
| `15.TB-MP-HLCTĐK.01.02.00.07` | Chi tiết nằm thẳng trong tổ hợp | `.ipt` | Bản vẽ chi tiết |
| `15.TB-MP-HLCTĐK.00.00.00.04` | Chi tiết nằm thẳng trong sản phẩm | `.ipt` | Bản vẽ chi tiết |
| `15.TB-MP-HLCTĐK.01.02.03.01` | Tấm mạch của mạch `…01.02.03.00` | (rule xuất bản vẽ tự đặt) | 3 tờ tấm mạch |

```mermaid
flowchart TD
    SP["15.TB-MP-HLCTĐK.00.00.00.00<br/>Sản phẩm"] --> T1["…01.00.00.00<br/>Tổ hợp tầng 1"]
    SP --> C0["…00.00.00.04<br/>Chi tiết"]
    T1 --> T2["…01.02.00.00<br/>Tổ hợp tầng 2"]
    T2 --> DVL["…01.02.03.00<br/>Đơn vị lắp / mạch"]
    T2 --> C2["…01.02.00.07<br/>Chi tiết"]
    DVL --> C3["…01.02.03.05<br/>Chi tiết"]

    style SP fill:#1F6FEB,color:#FFFFFF
    style T1 fill:#EE7600,color:#FFFFFF
    style T2 fill:#EE7600,color:#FFFFFF
    style DVL fill:#D29922,color:#FFFFFF
    style C0 fill:#2EA043,color:#FFFFFF
    style C2 fill:#2EA043,color:#FFFFFF
    style C3 fill:#2EA043,color:#FFFFFF
```

Khi cấp mã cho file **chưa có mã đúng**, rule `Ma_Hieu_TT05` chọn vai trò theo loại file và cụm cha:

| File | Nằm trong | Vai trò được cấp | Số mới |
| :--- | :--- | :--- | :--- |
| `.iam`, mạch điện tử | sản phẩm, tổ hợp chưa đủ số tầng | Tổ hợp tầng kế tiếp | `…03.00.00.00`, `…01.04.00.00` |
| `.iam`, mạch điện tử | tổ hợp tầng cuối | Đơn vị lắp | `…01.02.05.00` |
| `.iam` | đơn vị lắp | **Lỗi**: không có nhóm cho cụm này | — |
| `.ipt`, cụm hàn (*weldment*), `.iam` mang iProperty ép *Chi tiết* | sản phẩm, tổ hợp | Chi tiết, nhóm đơn vị lắp `00` | `…01.02.00.08` |
| `.ipt`, cụm hàn | đơn vị lắp | Chi tiết | `…01.02.05.06` |

- **Số mới = số lớn nhất đã dùng trong cùng nhóm + 1**, tính trên mọi mã đã có của sản phẩm (kể cả mã của file con) **và mọi mã trong sổ đăng ký** `Ma hieu TT05.csv` (mã của file đã xóa, mã cũ trước khi đổi). Rule **không lấp số bỏ trống**: số đó có thể đã nằm trên bản vẽ cũ.
- **Ép vai trò**: thêm iProperty Custom **`TT05 Vai trò`** vào file với giá trị `Tổ hợp`, `Đơn vị lắp` hoặc `Chi tiết`. Ví dụ để một cụm thành đơn vị lắp nằm thẳng trong tổ hợp tầng 1 (`…01.00.03.00`), hoặc để một cụm `.iam` có bản vẽ chi tiết.
- **Không cấp mã** cho: sản phẩm mua (*Purchased*, linh kiện ảo), chi tiết Content Center, thanh khung [Frame Generator](#khung-frame-generator), dòng *Reference* / *Phantom*, linh kiện bên trong mạch điện tử, linh kiện bên trong cụm mang mã chi tiết. File **Part Number trống** mặc định là sản phẩm mua; chọn *Cấp số mới* trong bảng duyệt nếu đó là chi tiết mới.
- **File mang mã của sản phẩm khác** (dùng chung giữa các sản phẩm) giữ nguyên mã, chỉ cảnh báo; file bên trong nó không được cấp mã.
- Mỗi file chỉ xét **một lần**, ở cụm gặp đầu tiên trong BOM (như rule xuất bản vẽ).

### Chạy rule `Ma_Hieu_TT05`

1. **Cài một lần**: **Manage** → **iLogic Browser** → **External Rules** → chuột phải → **Add External Rule** → `Ma_Hieu_TT05.iLogicVb`.
2. Mở **file lắp tổng** `.iam`, để nó là tài liệu đang hoạt động. Có thể mở riêng **một cụm đã có mã đúng** để chỉ cấp số bên trong cụm đó.
3. Chuột phải `Ma_Hieu_TT05` → **Run Rule**. File `.iam` đang mở mang mã chi tiết thì rule dừng (mở file lắp tổng hoặc một cụm).
4. Hộp **Tiền tố sản phẩm**: tiền tố `AA.KÝHIỆU` chọn ở đây, dãy số phía sau rule tự tính theo cụm cha / con.

| Phương án | Khi nào | Nhập gì |
| :--- | :--- | :--- |
| **1 – Đối tác / người dùng cung cấp** | Đối tác cấp tiền tố (ví dụ `25.TB-MP-HLCTDK`); mặc định khi file đang mở đã có tiền tố | Dán nguyên chuỗi; dán cả mã đầy đủ hay chữ thường cũng được, rule chỉ lấy mã ngành và ký hiệu. Mã ngành ngoài Phụ lục III, ký hiệu lệch Điều 16: **chỉ cảnh báo** |
| **2 – Công cụ đề xuất** | Tự đặt mã; mặc định khi file đang mở chưa có tiền tố | Chọn mã ngành trong danh sách Phụ lục III; ký hiệu gợi ý từ tên gọi file lắp tổng (chữ cái đầu mỗi tiếng + số, ví dụ `Súng phóng lựu liên thanh 30mm` → `SPLLT-30`) — **sửa lại cho đúng** |

   - Cùng hộp: **số nhóm tổ hợp** và **chữ số mỗi nhóm**. Hai ô này bị khóa khi file đang mở đã có mã đủ nhóm.
   - Dòng dưới cùng hiện mã sản phẩm sẽ dùng cùng các cảnh báo.
   - Tiền tố mới **khác tiền tố cũ** của file đang mở: ô **Đổi tiền tố cũ → mới** (bật sẵn) đổi tiền tố cho mọi file mang tiền tố cũ, **giữ nguyên số hiệu**. Tắt ô này thì các file đó được coi là mã của sản phẩm khác.

5. **Bảng duyệt**: mỗi file trong cây lắp là một dòng.

| Cột | Nội dung |
| :--- | :--- |
| Cây lắp / file, Tên gọi | Thụt lề theo cấp lắp |
| Vai trò, Bản vẽ | Sản phẩm / Tổ hợp n / Đơn vị lắp / Chi tiết / Mua; bản vẽ `Creat_Drawing_STV` sẽ xuất: *BV lắp + BK*, *BV chi tiết*, *Bộ mạch*, *Không* |
| PN hiện tại | Part Number trong file |
| **Xử lý** | *Tự động*: giữ mã đúng, cấp số cho PN trống / mặc định / sai · *Giữ PN cũ*: giữ PN không theo TT05 (**ngoại lệ**) · *Cấp số mới*: bỏ mã cũ, lấy số mới · *Nhập tay*. Dòng **PN trống**: *Sản phẩm mua* (mặc định), *Cấp số mới*, *Nhập tay*. Dòng **khung**: thêm *Theo cụm cha* (khung không có PN riêng) |
| **PN áp dụng** | Part Number sẽ ghi; gõ vào ô này = *Nhập tay* |
| Kết quả / kiểm tra | Giữ / Mới / Đổi tiền tố / Ngoại lệ, lỗi, cảnh báo của dòng |

   - Màu: xanh = mã mới / đổi, vàng = cảnh báo / ngoại lệ, đỏ = lỗi, chữ xám = sản phẩm mua. Ô *Ẩn dòng PN trống* ẩn các dòng sản phẩm mua.
   - Mỗi lần đổi một ô, rule **tính lại cả cây** (ví dụ cụm đổi mã thì chi tiết bên trong đổi theo).
   - **Áp dụng**: còn lỗi thì rule hỏi lại. **Đóng**: không ghi gì. Với `CHI_KIEM_TRA = True` bảng không có nút Áp dụng.

6. Áp dụng:
   - Ghi Part Number vào file.
   - Với dòng ngoại lệ, ghi thêm iProperty `TT05 Vai trò` (Tổ hợp / Đơn vị lắp / Chi tiết) để biết file là cụm hay chi tiết.
   - Cập nhật **sổ đăng ký** `Ma hieu TT05.csv` cạnh `.iam` tổng (mở bằng Excel). Mỗi mã một dòng: *Mã, File, Tên gọi, Vai trò, Ngày cấp, Trạng thái, Mã cũ*.
     - Sổ không xóa dòng: file đổi mã thì mã cũ chuyển sang cột *Mã cũ*; file không còn trong mô hình thì đánh dấu *Không còn trong mô hình*.
     - Số trong sổ không bao giờ bị cấp lại. Mở riêng một cụm thì rule dùng sổ ở thư mục cụm hoặc tối đa 3 cấp cha.
     - Đóng sổ trong Excel trước khi Áp dụng, nếu không rule không ghi được sổ.
7. Đọc **báo cáo đầy đủ** `Ma hieu TT05.txt` cạnh file `.iam` tổng, ghi lại mỗi lần chạy kể cả khi chỉ xem: cây mã hiệu (mã mới đánh dấu `*`, mã cũ trong ngoặc, `[ngoại lệ]`), mã mới / đổi, ngoại lệ, file PN trống, lỗi, cảnh báo.
8. Kiểm tra, rồi **Save All**. Rule **không tự lưu**; đóng file mà không lưu thì Part Number trở lại như cũ (sổ đăng ký thì đã ghi).

#### Part Number trống hoặc sai định dạng

| PN hiện tại | Mặc định trong bảng duyệt | Đổi được thành |
| :--- | :--- | :--- |
| Trống (BOM *Normal*) | *Sản phẩm mua*: không mã, không bản vẽ | *Cấp số mới* (chi tiết / cụm mới), *Nhập tay* |
| Bằng tên file (Inventor tự điền) | Cấp mã mới | *Giữ PN cũ*, *Nhập tay* |
| Chữ tự do, mã cũ không theo TT05 | Cấp mã mới, hiện *cũ → mới* | *Giữ PN cũ* (ngoại lệ, ví dụ PN đối tác cấp đủ), *Nhập tay* |
| Đúng dạng nhưng sai số nhóm, hoặc toàn `00` | Cấp mã mới, cảnh báo | *Giữ PN cũ*, *Nhập tay* |
| Đúng TT05, tiền tố cũ | Đổi tiền tố, giữ số hiệu | *Cấp số mới*, *Nhập tay* |
| Đúng TT05, lệch cụm cha | Giữ, cảnh báo | *Cấp số mới* để lấy số theo cụm cha hiện tại |
| Đúng TT05 | Giữ | *Cấp số mới*, *Nhập tay* |

Cụm trước đây PN trống được đổi sang *Cấp số mới*: bên trong cụm chưa được xét. Chạy lại rule sau khi Áp dụng để cấp mã cho file con.

Đoạn báo cáo mẫu (chạy trên một dự án thật):

```text
CÂY MÃ HIỆU  (* = mã mới, cũ ghi trong ngoặc)
  25.TB-MP-HLCTĐK.00.00.00.00   Sản phẩm   BVL-3D.iam
     25.TB-MP-HLCTĐK.04.00.00.00   Tổ hợp 1   Thiết bị trên mũ người lính.iam
        *25.TB-MP-HLCTĐK.04.02.00.00 (HopTinHieuTrenMu)   Tổ hợp 2   HopTinHieuTrenMu.iam
           *25.TB-MP-HLCTĐK.04.02.00.01 (PadDoPin)   Chi tiết   PadDoPin.ipt
     25.TB-MP-HLCTĐK.05.00.00.00   Tổ hợp 1   Cụm phát laser gắn trên súng.iam
        25.TB-MP-HLCTĐK.05.01.00.00   Tổ hợp 2   Laprap CumPhatLaser VK09 CaTi1.iam
           25.TB-MP-HLCTĐK.05.01.01.00   Đơn vị lắp (mạch)   3. TBSM V4.ipt
           *25.TB-MP-HLCTĐK.05.01.03.00 (CumTiepDiemCucDuong)   Đơn vị lắp   CumTiepDiemCucDuong.iam

LỖI: 1
  - Trùng mã 25.TB-MP-HLCTĐK.01.01.00.03: thanh 50x50x2.ipt và Trục má kẹp.ipt
CẢNH BÁO: …
  - Mã ngành 25 không có trong Phụ lục III (01–19).
  - TiepDiemCucDuong.ipt (25.TB-MP-HLCTĐK.05.01.02.03): khác tiền tố của cụm cha (05.01.03) - không tự đổi mã đã có.
```

### Lỗi và cảnh báo

**Lỗi** — file liên quan không được cấp mã, cần sửa:

| Thông báo | Nguyên nhân | Cách xử lý |
| :--- | :--- | :--- |
| *Trùng mã … : A và B* | Hai file khác nhau mang cùng Part Number (thường do chép file rồi quên đổi PN) | Đổi PN của file mới thành mã khác (hoặc xóa PN rồi chạy lại để rule cấp) |
| *cụm nằm trong đơn vị lắp …* | Cụm lồng sâu hơn số nhóm của mã | Đặt `TT05 Vai trò = Chi tiết` cho cụm đó, hoặc chuyển cụm lên cấp trên; sản phẩm mới thì tăng `SO_NHOM_TO_HOP` |
| *cụm cha … chưa có mã TT05 (lỗi / ngoại lệ)* | Cụm cha không cấp được mã, hoặc đang giữ PN ngoại lệ | Sửa lỗi của cụm cha trước; cụm cha là ngoại lệ thì chọn *Giữ PN cũ* / *Nhập tay* cho file con |
| *chưa nhập Part Number* | Dòng *Nhập tay* hoặc *Giữ PN cũ* mà ô PN trống | Gõ PN, hoặc chọn *Tự động* / *Cấp số mới* |
| *Không đọc được sổ đăng ký …* | File `Ma hieu TT05.csv` đang khóa hoặc hỏng | Đóng file trong Excel rồi chạy lại; không thì số đã cấp trước đây có thể bị cấp lại |
| *cụm cha … mang mã của sản phẩm khác* | File chưa có mã nằm trong cụm dùng chung của sản phẩm khác | Đánh mã tay theo sản phẩm kia, hoặc đổi cụm cha sang mã của sản phẩm này |
| *không đặt được … trong …* | Vai trò ép bằng `TT05 Vai trò` không hợp với cụm cha (ví dụ *Tổ hợp* trong đơn vị lắp) | Sửa hoặc xóa iProperty `TT05 Vai trò` |
| *hết số trong nhóm …* | Một nhóm đã dùng tới 99 | Sản phẩm mới: `SO_CHU_SO = 3`; sản phẩm đã có mã: chia lại cụm |
| *Không bật được Structured BOM …* | Cụm không cho bật Structured BOM (chỉ đọc) | Mở cụm, bật *Structured* trong BOM Editor rồi lưu |

**Cảnh báo** — mã được giữ nguyên, nên xem lại:

| Thông báo | Ý nghĩa |
| :--- | :--- |
| *Tiền tố …: mã ngành … không có trong Phụ lục III* | Tiền tố dùng ngành ngoài `01`–`19` (thường do đối tác cấp); rule vẫn dùng |
| *Tiền tố …: ký hiệu …: …* | Ký hiệu vi phạm Điều 16 (dài quá 12, có dấu chấm, chữ thường, dấu phẩy…) |
| *PN … không theo cấu trúc TT05 của sản phẩm - giữ nguyên* | Dòng chọn *Giữ PN cũ* / *Nhập tay* với PN không đúng cấu trúc: ngoại lệ, ghi `TT05 Vai trò` khi Áp dụng |
| *mã này từng cấp cho … (không còn trong mô hình)* | Mã đang giữ trong sổ là của file đã xóa / đổi tên. **Áp dụng** chuyển mã sang file hiện tại; mã cũ đã ban hành thì chọn *Cấp số mới* |
| *Sổ đăng ký cũ hơn mô hình: … file đã đổi mã ngoài rule* | PN được đánh lại mà không qua rule (gõ tay, công cụ khác). Không phải trùng mã; bấm **Áp dụng** để ghi lại sổ. Trùng mã thật giữa hai file luôn là **LỖI** |
| *Không ghi được sổ đăng ký …* | Sổ đang mở trong Excel; Part Number vẫn được ghi, chạy lại sau khi đóng sổ |
| *… thuộc sản phẩm khác …, giữ nguyên* | File mang mã có `AA.B__B` khác file lắp tổng |
| *… khác tiền tố của cụm cha …* | Mã đúng cấu trúc nhưng không nằm dưới cụm cha hiện tại (file đã bị dời cụm, hoặc cụm cha vừa được cấp mã mới) |
| *… là chi tiết nhưng mã … có đuôi .00* | File `.ipt` mang mã cụm |
| *mã cũ … là mã sản phẩm / có … nhóm số hiệu - cấp mã mới* | PN cũ đúng dạng nhưng sai số nhóm hoặc toàn `00`: rule đề xuất mã mới (chọn *Giữ PN cũ* trong bảng duyệt nếu muốn giữ) |
| *Part Number kèm ký hiệu tài liệu* | PN có đuôi ` BV`, ` ĐK`… |
| *các nhóm số hiệu lẫn 2 và 3 chữ số* | Độ rộng nhóm không đều |
| *Đã bật Structured BOM cho …* | Bình thường; cụm đó sẽ hỏi lưu khi đóng |

### Kiểm tra trong rule xuất bản vẽ

`Creat_Drawing_STV` (`KIEM_TRA_MA_HIEU = True`) kiểm tra rút gọn trước khi xuất, **chỉ cảnh báo, không dừng**:

- File lắp tổng: đúng dạng `AA.<ký hiệu>.XX…`, ký hiệu chỉ gồm chữ in hoa, số, gạch nối. Mã ngành ngoài `01`–`19` (đối tác cấp) chỉ ghi trong báo cáo, không cảnh báo.
- Mỗi file sẽ có bản vẽ: đúng cấu trúc, cùng `AA.B__B` và cùng số nhóm với file lắp tổng. File **PN ngoại lệ** đã có iProperty `TT05 Vai trò` không bị cảnh báo, chỉ được đếm trong báo cáo.

File sai được liệt kê trong **hộp xác nhận** (và báo cáo cuối): *“… mã hiệu chưa đúng TT05”*. Nên bấm **No**, chạy `Ma_Hieu_TT05`, rồi xuất lại.

### Cấu hình `Ma_Hieu_TT05`

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `SO_NHOM_TO_HOP` | `2` | Số nhóm tổ hợp khi file lắp tổng **chưa có mã**. Đã có mã thì đếm theo mã đó. TT05 khuyến nghị không quá 5 |
| `SO_CHU_SO` | `2` | Chữ số mỗi nhóm khi chưa có mã (`3`: tối đa 999 mỗi nhóm) |
| `MA_NGANH_MAC_DINH` | `""` | Mã ngành chọn sẵn ở phương án 2 |
| `IPROP_VAI_TRO` | `"TT05 Vai trò"` | Tên iProperty Custom ép vai trò; rule ghi vào file giữ PN ngoại lệ |
| `CHI_KIEM_TRA` | `False` | `True`: chỉ xem bảng duyệt và báo cáo, không có nút Áp dụng |
| `BAO_CAO_FILE` | `"Ma hieu TT05.txt"` | Tên file báo cáo cạnh `.iam` tổng; `""` = không ghi file |
| `SO_FILE` | `"Ma hieu TT05.csv"` | Sổ đăng ký mã cạnh `.iam` tổng; `""` = không dùng sổ (số của file đã xóa có thể bị cấp lại) |
| `DUOI_CUM`, `MACH_TU_KHOA`, `MACH_DUOI_TAM` | `".00"`, `{"mach", "pcb"}`, `".01"` | Giữ giống `Creat_Drawing_STV` |

### Chạy thử trên dự án thật

> [!TIP]
> Lần đầu trên một dự án, nên chạy theo thứ tự:
> 1. Run Rule → chọn tiền tố → xem **bảng duyệt** rồi bấm **Đóng (không ghi)**, đọc `Ma hieu TT05.txt`: cây mã có đúng phân cấp không, file nào sẽ được cấp mã, lỗi / cảnh báo nào.
> 2. Sửa những file cần là *sản phẩm mua* (BOM *Purchased*), mã trùng, cụm lồng quá sâu.
> 3. Run Rule lần nữa → chỉnh cột *Xử lý* / *PN áp dụng* nếu cần → **Áp dụng** → kiểm tra Part Number vài file trong BOM Editor → **Save All**.
> 4. Chạy lại lần nữa: bảng duyệt phải không còn dòng xanh (rule không đánh lại mã đã có).
> 5. Chạy `Creat_Drawing_STV`: hộp xác nhận không còn cảnh báo mã hiệu.

> [!NOTE]
> Phần tính mã đã chạy thử trên một dự án thật (khoảng 800 file, 96 file có mã) ở chế độ giả lập: dựng lại đúng cây mã sẵn có, cấp số đúng cho các file thiếu mã, chạy lại không cấp thêm mã. **Bước ghi Part Number vào file chưa được chạy thử trên dự án thật.**

TT05 chưa nói rõ một số điểm (chữ `Đ` trong ký hiệu, chi tiết nằm thẳng trong tổ hợp, cụm lồng nhiều cấp…); cách rule xử lý từng điểm, thuật toán và kiểm thử phần lõi: [**docs/MA_HIEU_TT05.md**](docs/MA_HIEU_TT05.md).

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

Khi mô hình thay đổi (thêm / bớt chi tiết, đổi Part Number, đổi cấu trúc cụm) sau khi đã ghi kích thước, **không xuất lại**: mở file `.idw` đã xuất (để nó là tài liệu đang hoạt động) rồi chạy **cùng rule**. Rule hỏi chọn chế độ:

| Nút | Chế độ | Khi nào |
| :---: | :--- | :--- |
| **Yes** | [**Chỉ đồng bộ Part Number**](#chỉ-đồng-bộ-part-number) | Chỉ đổi PN (sau khi chạy `Ma_Hieu_TT05`): nhanh, không thêm / xóa / xếp lại tờ, không làm lại bảng kê |
| **No** | **Cập nhật đầy đủ** (bảng dưới) | Thêm / bớt cụm, chi tiết, đổi cấu trúc |
| **Cancel** | Dừng | |

Cập nhật đầy đủ:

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

### Chỉ đồng bộ Part Number

Phần lớn PN trên bản vẽ là **trường iProperty của mô hình**, tự đổi khi PN mô hình đổi: ô ký hiệu khung tên, cột *Ký hiệu* của bảng kê (Parts List), khung tên KM, BS của mạch. Chế độ này sửa những chỗ PN là **chữ ghi sẵn**:

| Chỗ | Sửa thành |
| :--- | :--- |
| Tên tờ `<PN> BK - …`, `<PN> - …`, `<PN> KM …`, `<PN> BS …` | PN hiện tại của mô hình, phần sau giữ nguyên |
| Tên tờ tấm mạch `<PN tấm mạch> - TẤM BẢNG MẠCH …` | PN tấm mạch mới (PN mạch đổi đuôi `.00` → `.01`) |
| Dòng *TÀI LIỆU* của bảng kê (dòng tự do có ô Ký hiệu) | PN cụm |
| Bảng kê mạch: cột *Ký hiệu* của lưới (`<PN> BL`, `<PN> KM`, `<PN> BS`, PN tấm mạch) | PN mạch / tấm mạch mới |
| Khung tên tấm mạch (ô PN ghi tĩnh) | Khung tên mới theo PN tấm mạch mới (giữ bản rút gọn cho tờ sau); khung tên cũ không còn tờ nào dùng thì xóa |

- **PN cũ ở đầu tên tờ**: từ v1.4 rule ghi PN vào thuộc tính của tờ lúc đặt tên, nên đổi đúng cả PN có khoảng trắng (PN ngoại lệ). Tờ xuất bằng bản cũ: rule lấy chữ đầu tên tờ nếu trông như PN (có dấu chấm và chữ số). Tên tờ đã sửa tay mất PN ở đầu thì giữ nguyên.
- **Tên file `.idw`** (đặt theo PN tổng lúc xuất) không tự đổi: báo cáo nhắc nếu khác PN tổng hiện tại, dùng *File > Save As* nếu muốn.
- Cụm / chi tiết trong mô hình **chưa có tờ** chỉ được đếm trong báo cáo: chạy lại, chọn **No** (cập nhật đầy đủ) để thêm.
- Như cập nhật đầy đủ: bản vẽ phải không có file *missing*, rule lưu bản sao vào `Sao luu` trước khi sửa, **không tự lưu**.

Quy trình đổi PN cho bản vẽ đã xuất: chạy `Ma_Hieu_TT05` trên `.iam` tổng → **Áp dụng** → **Save All** → mở `.idw` → Run Rule `Creat_Drawing_STV` → **Yes** → kiểm tra → **Save**.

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
| `IPROP_VAI_TRO` | `"TT05 Vai trò"` | iProperty Custom quyết định cụm / chi tiết cho PN ngoại lệ (giống rule `Ma_Hieu_TT05`) |
| `KIEM_TRA_MA_HIEU` | `True` | Cảnh báo file có mã sai TT05 ở hộp xác nhận |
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
| *… mã hiệu chưa đúng TT05* | Mã sai cấu trúc, khác mã ngành / ký hiệu / số nhóm của file lắp tổng | Bấm **No**, chạy `Ma_Hieu_TT05`, đọc `Ma hieu TT05.txt` |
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
├── Ma_Hieu_TT05.iLogicVb          # Rule cấp / kiểm tra mã hiệu theo TT05 (v1.0)
├── README.md                      # Tài liệu này
├── CHANGELOG.md                   # Lịch sử phiên bản
├── LICENSE                        # Giấy phép MIT
├── docs/
│   ├── HUONG_DAN_SU_DUNG.md       # Hướng dẫn sử dụng chi tiết
│   ├── CAU_HINH.md                # Tra cứu toàn bộ biến cấu hình
│   ├── MA_HIEU_TT05.md            # Mã hiệu theo TT05: cấu trúc, thuật toán, rule Ma_Hieu_TT05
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
- [x] **v1.3** — Mã hiệu theo TT05: rule `Ma_Hieu_TT05` cấp / kiểm tra Part Number.
- [x] **v1.4** — `Ma_Hieu_TT05` v1.1: tiền tố đối tác cấp hoặc rule đề xuất, bảng duyệt Part Number, ngoại lệ, sổ đăng ký mã.
- [x] **v1.4** — `Creat_Drawing_STV`: nhận loại bản vẽ theo `TT05 Vai trò` khi PN ngoại lệ; chế độ **chỉ đồng bộ Part Number** cho bản vẽ đã xuất.
- [x] **v1.5** — Khung Frame Generator: 1 PN cho khung, thanh khung ở nhóm *CHI TIẾT* với tên theo tiêu chuẩn.
- [x] **v1.6** — Đã chạy *Cập nhật đầy đủ* trên bản chép bản vẽ thật 292 tờ (190 bản vẽ, 95 bảng kê, 18 phút, 0 lỗi): bảng kê của file tổng có BOM *All Levels*, chia trang theo chiều cao, linh kiện ảo, tên tờ; sổ đăng ký ghép theo file.
- [ ] Chạy thử chế độ chỉ đồng bộ PN và bước đổi BOM khung trong Inventor trên dự án thật.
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
