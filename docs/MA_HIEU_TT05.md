# 🏷️ Mã hiệu tài liệu thiết kế theo Thông tư 05/2026/TT-BQP

Rule [`Ma_Hieu_TT05.iLogicVb`](../Ma_Hieu_TT05.iLogicVb) **cấp và kiểm tra Part Number** của mọi file trong file lắp tổng theo Điều 16, Điều 17 và Phụ lục III của Thông tư 05/2026/TT-BQP *Quy định thiết kế và quản lý thiết kế sản phẩm quốc phòng*. Chạy rule này **trước** `Creat_Drawing_STV`: rule xuất bản vẽ nhận cụm theo đuôi `.00` của mã.

## 1. Cấu trúc mã hiệu (Điều 17)

```text
AA . B__B . XXX.YYY.ZZZ -T . CC -I . SSS ␣PP
```

| Thành phần | Quy định | Ví dụ |
| :--- | :--- | :--- |
| `AA` | Mã ngành 2 chữ số, Phụ lục III (`01`–`19`) | `10` Súng pháo |
| `B__B` | Ký hiệu sản phẩm (Điều 16), cách `AA` bằng dấu chấm | `SPL-30` |
| `XXX…` | Số hiệu tổ hợp, khuyến nghị không quá 5 nhóm | `01` |
| `YYY` | Số hiệu đơn vị lắp — **chỉ 1 nhóm** | `18` |
| `ZZZ` | Số hiệu chi tiết — 1 nhóm | `35` |
| `-T` | Số phương án cấu tạo (từ 2 phương án) | `-2` |
| `.CC-I` | Sản phẩm bộ `HH`, `DC`, `ĐB`, `TRC` và số thứ tự trong bộ | `.HH-2` |
| `.SSS` | Mức sửa chữa `SCL`, `SCV`, `SCN` (bản vẽ sửa chữa) | `.SCL` |
| `␣PP` | Ký hiệu tài liệu, cách một khoảng trống: `BV ĐK ĐS TM HS TH DS PM`; dạng khác theo TCVN | ` BV` |

Mỗi nhóm số hiệu dùng 2 chữ số (dưới 100) hoặc 3 chữ số. Ví dụ trong Thông tư (súng phóng lựu SPL-30):

| Tài liệu | Mã |
| :--- | :--- |
| Bản vẽ sản phẩm (cả bộ) | `10.SPL-30 BV` |
| Bản vẽ sản phẩm Thân súng (tổ hợp 01) | `10.SPL-30.01 BV` |
| Tờ bản vẽ cụm Cơ cấu cò (đơn vị lắp 18 của Thân súng) | `10.SPL-30.01.18.00` |
| Bản vẽ chi tiết Cò súng (chi tiết 35), phương án 2 | `10.SPL-30.01.18.35-2` |
| Bản vẽ sửa chữa lớn Thân súng | `10.SPL-30.01.SCL BV` |
| Bản vẽ Hòm giá súng số 2 | `10.SPL-30.02.HH-2 BV` |

Hai điều rút ra cho mô hình Inventor:

- **Mã có ` PP` là mã của cả tài liệu** (bộ bản vẽ, điều kiện kỹ thuật…), ghi ở khung tên. **Part Number của mô hình không kèm ` PP`**.
- **Tờ bản vẽ của cụm có nhóm cuối `00`** (`…01.18.00`) — trùng quy ước đuôi `.00` của `Creat_Drawing_STV`. Chi tiết đánh số từ `01` nên không bao giờ có đuôi `.00`.

## 2. Ký hiệu sản phẩm (Điều 16)

- Chữ in hoa, số, gạch nối; **không dấu chấm, không khoảng trống**; tối đa **12 ký tự**.
- Phần chữ đứng đầu: chữ cái đầu các từ của tên (`Xe chiến đấu bộ binh` → `XCB`). Phần số (thông số không kèm đơn vị, năm thiết kế, số phiên bản) đứng sau, nối bằng `-`, có thể không có.
- **Cải tiến**: thêm `M` (`ĐC-100` → `ĐC-100M`); ký hiệu cũ đã tận cùng bằng `M` thì thêm `-M` (`OND2M-M`). Phần cải tiến không tính vào 12 ký tự.
- **Khác tác dụng**: thêm `-` + chữ viết tắt tác dụng (`ĐC-100-PST`).

Thông tư lấy chữ cái đầu theo **từ**, không theo tiếng (`Súng / phóng lựu / liên thanh` → `SPL`), nên không tự sinh chắc chắn được từ tên: rule **gợi ý** theo từng tiếng (`SPLLT-30`), người dùng sửa lại, rule kiểm tra.

## 3. Những chỗ Thông tư chưa rõ và cách rule xử lý

| # | Vấn đề | Rule chọn |
| :---: | :--- | :--- |
| 1 | Khoản 5a chỉ cho “ký tự latin”, nhưng ví dụ dùng `Đ` (`ĐC-100`, `KNNĐ-SVĐ`, `ĐB`, `ĐK`) | Cho phép A–Z và Đ |
| 2 | Khoản 5d cho `,` và `×` trong thông số, khoản 5a không liệt kê | Cảnh báo, không chặn |
| 3 | Cải tiến lần 1: ví dụ ghi `M`, câu chữ ghi “M và số thứ tự” | Hiểu `M`, `M2`, `M3`… (chỉ dùng để tính độ dài) |
| 4 | Hậu tố tác dụng có tính vào 12 ký tự không | Có tính (chỉ phần cải tiến được miễn) |
| 5 | Chi tiết nằm thẳng trong tổ hợp, không qua đơn vị lắp | `YYY = 00`, ví dụ `…01.00.07` |
| 6 | Tờ bản vẽ của tổ hợp | Mọi nhóm sau bằng `00`, ví dụ `…01.00.00` |
| 7 | Chỉ 1 nhóm đơn vị lắp, Inventor lồng cụm nhiều cấp | Cụm cấp trên là tổ hợp (`SO_NHOM_TO_HOP` nhóm); cụm nằm trong đơn vị lắp → **báo lỗi**, không tự san phẳng |
| 8 | 2 hay 3 chữ số | Cả sản phẩm một độ rộng (lấy theo mã file lắp tổng) |
| 9 | Tài liệu bằng chữ không có số hiệu (điểm đ khoản 2) | Ngoài phạm vi rule (rule chỉ cấp mã mô hình) |
| 10 | Bảng kê, bản vẽ lắp, sơ đồ dùng ký hiệu gì | Theo TCVN như khung tên đang dùng (`BL`, `KM`, `BS`…) |
| 11 | Đối tác cấp tiền tố ngoài Phụ lục III (ví dụ `25.TB-MP-HLCTDK`) | Dùng theo đối tác, chỉ cảnh báo: tiền tố là mã đã được cấp, rule không tự đổi |
| 12 | PN đối tác / người dùng đặt không theo cấu trúc TT05 | Giữ làm **ngoại lệ** khi người dùng chọn *Giữ PN cũ*; ghi `TT05 Vai trò` để biết cụm hay chi tiết; không cấp mã TT05 cho file con của cụm ngoại lệ |

Mã sản phẩm của file lắp tổng là `AA.B__B` cộng toàn nhóm `00` (ví dụ `10.SPL-30.00.00.00.00`), theo quy ước đuôi `.00` của `Creat_Drawing_STV`.

## 4. Thuật toán

```mermaid
flowchart TD
    A["Mở .iam tổng → Run Rule"] --> B["Hộp tiền tố AA.B__B<br/>1: đối tác cấp · 2: rule đề xuất<br/>số nhóm, số chữ số"]
    B --> D["Duyệt Structured BOM<br/>mỗi file 1 lần (cả file PN trống)"]
    D --> S["Đọc sổ Ma hieu TT05.csv"]
    S --> E["Giữ chỗ mọi số đã dùng:<br/>mã trong cây, mã trong sổ, mã cũ"]
    E --> F["Từ trên xuống: giữ mã đúng, đổi tiền tố cũ,<br/>giữ ngoại lệ, cấp số cho file chưa có mã"]
    F --> G{"Bảng duyệt"}
    G -- "Sửa Xử lý / PN" --> E
    G -- "Áp dụng" --> H["Ghi Part Number, TT05 Vai trò (ngoại lệ),<br/>sổ đăng ký, báo cáo (không lưu file)"]
    G -- "Đóng" --> R["Chỉ ghi báo cáo"]
```

1. **Không đánh lại mã đã đúng.** Tài liệu đã duyệt, đã đăng ký không được đổi mã khi BOM đổi thứ tự. Mã đúng mà lệch vị trí (khác tiền tố cụm cha) chỉ bị **cảnh báo**; người dùng chọn *Cấp số mới* nếu muốn đổi.
2. **Số mới = số lớn nhất đã dùng trong cùng nhóm + 1**, tính cả số trong sổ đăng ký (mã của file đã xóa, mã cũ trước khi đổi). Không lấp số bỏ trống (số đó có thể đã nằm trong tài liệu cũ). Vượt `99` (2 chữ số) thì báo lỗi.
   - **Đổi tiền tố**: tiền tố mới khác tiền tố cũ của file lắp tổng thì mọi mã mang tiền tố cũ được đổi tiền tố, giữ nguyên số hiệu và phần sau (`-T`, `.CC-I`…). Mã mang tiền tố khác nữa là mã của sản phẩm khác.
3. **Vai trò** của file chưa có mã:

   | File | Nằm trong | Vai trò | Ví dụ (2 nhóm tổ hợp) |
   | :--- | :--- | :--- | :--- |
   | `.iam`, mạch điện tử | sản phẩm | tổ hợp tầng 1 | `…03.00.00.00` |
   | `.iam`, mạch điện tử | tổ hợp tầng 1 | tổ hợp tầng 2 | `…01.04.00.00` |
   | `.iam`, mạch điện tử | tổ hợp tầng cuối | đơn vị lắp | `…01.02.05.00` |
   | `.iam` | đơn vị lắp | **lỗi** | — |
   | `.ipt`, cụm hàn | sản phẩm / tổ hợp | chi tiết (`YYY = 00`) | `…01.00.00.07` |
   | `.ipt`, cụm hàn | đơn vị lắp | chi tiết | `…01.02.05.03` |

   Ép vai trò bằng iProperty Custom **`TT05 Vai trò`** = `Tổ hợp`, `Đơn vị lắp` hoặc `Chi tiết` (ví dụ đơn vị lắp nằm thẳng trong tổ hợp tầng 1: `…01.00.03.00`).
4. **Không cấp mã**: sản phẩm mua (*Purchased*, linh kiện ảo), Content Center, *Reference* / *Phantom*, linh kiện bên trong mạch điện tử. Tấm mạch (`.01` của mạch) được giữ chỗ để không cấp trùng. **Part Number trống**: mặc định là sản phẩm mua nhưng vẫn hiện trong bảng duyệt để chọn *Cấp số mới*; bên trong cụm PN trống không được xét (chạy lại rule sau khi cấp mã cho cụm đó).
5. **File mang mã của sản phẩm khác** (dùng chung) giữ nguyên, không cấp mã bên trong.
6. **Xử lý từng file** (cột *Xử lý* của bảng duyệt):

   | Xử lý | Ý nghĩa |
   | :--- | :--- |
   | *Tự động* | Giữ mã đúng (đổi tiền tố cũ); PN mặc định (tên file), chữ tự do, mã sai số nhóm → cấp số mới |
   | *Giữ PN cũ* | PN đúng → giữ; PN không theo TT05 → **ngoại lệ**: giữ nguyên, khi áp dụng ghi `TT05 Vai trò` theo loại file và cụm cha |
   | *Cấp số mới* | Bỏ mã cũ (số cũ vẫn giữ chỗ), lấy số mới theo cụm cha hiện tại |
   | *Nhập tay* | PN gõ trong bảng: đúng TT05 thì xét như mã có sẵn, không thì là ngoại lệ |
   | *Sản phẩm mua* | Chỉ cho dòng PN trống: không mã, không bản vẽ |
   | *Theo cụm cha* | Chỉ cho khung Frame Generator: khung không có PN riêng, thanh khung ghi ở bảng kê của cụm cha. Mặc định khi khung nằm một mình trong cụm và chưa có PN |

   Mỗi lần sửa, rule tính lại cả cây (mã cụm đổi thì số của file con đổi theo).
7. **Sổ đăng ký** `Ma hieu TT05.csv` (UTF-8, dấu phân cách theo Excel của máy: `;` hoặc `,`), cột *Mã, File, Tên gọi, Vai trò, Ngày cấp, Trạng thái, Mã cũ*. Ghi khi áp dụng:
   - Ghép dòng sổ với mô hình theo **file** (đường dẫn tương đối với thư mục sổ; file dời thư mục thì theo tên file), không theo mã. File đổi mã: sửa mã trên dòng của file, mã cũ sang cột *Mã cũ*, giữ ngày cấp. PN đánh lại hàng loạt nên mã cũ của file này thành mã của file kia vẫn ghi đúng.
   - Chạy trên file lắp tổng: mã không còn trong mô hình → *Không còn trong mô hình*. Không xóa dòng nào.
   - Dòng có mã nay do file khác dùng → *Mã đã chuyển cho file khác*.
   - Mã đang giữ mà trong sổ là của file khác: file đó vẫn còn trong mô hình thì sổ cũ, chỉ báo 1 dòng tổng kết; file đó không còn thì cảnh báo.
   - Sổ sửa tay bằng Excel vẫn đọc được: cột theo tên tiêu đề, bỏ dòng `sep=` và dòng trống.
8. **Khung Frame Generator** (nhận theo DocumentInterest `FrameDoc` / `FrameMemberDoc`): khung là cụm, chỉ cấp 1 PN; thanh khung không cấp. Khung Phantom không có trong Structured BOM nên rule tìm theo occurrence. Khung nằm trong đơn vị lắp lấy số chi tiết, kèm cảnh báo. Áp dụng: khung có PN → BOM *Normal*, theo cụm cha → *Phantom*. Chi tiết tự thêm vào cụm khung (tấm mã…) vẫn được cấp PN.

## 5. Chạy rule

1. Cài như rule chính: **iLogic Browser** → **External Rules** → **Add External Rule** → `Ma_Hieu_TT05.iLogicVb`.
2. Mở **file lắp tổng** (hoặc một cụm đã có mã để cấp số bên trong cụm đó) → chuột phải `Ma_Hieu_TT05` → **Run Rule**.
3. **Hộp tiền tố**:
   - *Phương án 1*: dán tiền tố đối tác cấp, ví dụ `25.TB-MP-HLCTDK`.
   - *Phương án 2*: chọn mã ngành trong Phụ lục III, sửa ký hiệu gợi ý từ tên gọi.
   - Số nhóm tổ hợp, số chữ số (khóa khi file đang mở đã có mã). Khác tiền tố cũ: ô đổi tiền tố cho mọi file mang tiền tố cũ.
4. **Bảng duyệt**: chỉnh *Xử lý* / *PN áp dụng* → **Áp dụng** ghi Part Number và sổ đăng ký; **Đóng** không ghi gì.
5. Báo cáo đầy đủ (cây mã hiệu, mã mới / đổi, ngoại lệ, PN trống, lỗi, cảnh báo) ghi vào `Ma hieu TT05.txt` cạnh file `.iam` tổng.
6. Kiểm tra rồi **Save All** — rule không tự lưu.

`Creat_Drawing_STV` cũng kiểm tra rút gọn (`KIEM_TRA_MA_HIEU`): file có bản vẽ mà mã sai cấu trúc, khác mã sản phẩm hoặc khác số nhóm với file lắp tổng được liệt kê trong hộp xác nhận.

## 6. Cấu hình

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `SO_NHOM_TO_HOP` | `2` | Số nhóm tổ hợp khi file lắp tổng chưa có mã (có mã thì đếm theo mã). `2` → `AA.B__B.XX.XX.YY.ZZ` như [`Mau_du_an`](../Mau_du_an/README.md) |
| `SO_CHU_SO` | `2` | Chữ số mỗi nhóm khi chưa có mã (`3` khi một nhóm cần quá 99 số) |
| `MA_NGANH_MAC_DINH` | `""` | Mã ngành chọn sẵn ở phương án 2 |
| `IPROP_VAI_TRO` | `"TT05 Vai trò"` | iProperty Custom ép vai trò; rule ghi vào file ngoại lệ |
| `CHI_KIEM_TRA` | `False` | `True`: bảng duyệt không có nút Áp dụng |
| `BAO_CAO_FILE` | `"Ma hieu TT05.txt"` | Báo cáo cạnh `.iam` tổng; `""` = không ghi |
| `SO_FILE` | `"Ma hieu TT05.csv"` | Sổ đăng ký mã cạnh `.iam` tổng; `""` = không dùng sổ |
| `DUOI_CUM`, `MACH_TU_KHOA`, `MACH_DUOI_TAM` | như rule chính | Giữ giống `Creat_Drawing_STV` |

## 7. Kiểm thử

Phần **LÕI** cuối rule (phân tích mã, kiểm tra ký hiệu, vai trò theo mã, cấp số, tách / đổi tiền tố, đọc ghi sổ đăng ký) không dùng Inventor API. Kiểm thử ngoài Inventor bằng .NET Framework có sẵn trên Windows:

```powershell
.\test\chay_kiem_thu.ps1
```

Script ghép mục `CẤU HÌNH` + `LÕI` của rule với [`test/Ma_Hieu_TT05_test.vb`](../test/Ma_Hieu_TT05_test.vb), biên dịch bằng `vbc.exe` rồi chạy (200 phép kiểm tra): 12 ví dụ mã của Thông tư, các ký hiệu mẫu của Điều 16, vai trò theo mã, cấp số, kiểm tra vị trí, tiền tố đối tác (`25.TB-MP-HLCTDK`, chữ thường, dán cả mã đầy đủ), đổi tiền tố giữ số hiệu, PN mặc định, CSV và sổ đăng ký (đổi mã, mã không còn, đọc sổ sửa tay).
