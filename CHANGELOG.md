# Lịch sử phiên bản

Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/).

## 1.6 — 2026-12-24

Sửa theo kết quả chạy trên dự án thật 19.MTA-BW600 (809 file, 292 tờ).

### Sửa

- **Trang bảng kê đầu tiên mất bảng** (`Creat_Drawing_STV` v1.6): file lắp tổng có BOM *Structured* đặt *All Levels*, rule xin Parts List kiểu *First Level* nên Inventor từ chối. Nay chọn kiểu theo BOM của từng cụm (cả Balloon). Không tạo được bảng thì tính là lỗi và ghi đầu báo cáo.
  - Bản vẽ đã xuất: chạy *Cập nhật đầy đủ*, tờ bảng kê rỗng được nhận ra và làm lại.
- Bảng kê có nhiều tên dài tràn xuống khung tên: chia trang theo chiều cao thật (`BK_PL_DUOI`), tiêu đề nhóm không đứng cuối trang.
- **Linh kiện ảo** (cáp, vật tư phụ không có file) trong bảng kê: tên nằm ở *Title* nên rơi vào cột *Miền* rộng 6 mm, mỗi dòng cao gần cả trang, cột Tên gọi trống. Nay Tên gọi lấy *Comments* / *Title* / *Description*, cột Miền bỏ chữ dài (`BK_MIEN_DAI`), không ghi nhầm Khổ giấy.
- Tờ mang tên `Copy of …` khi tên gọi có ký tự Inventor không nhận (`\ / : * ? " < > | , ; =`): `2,0` thành `2.0`, còn lại thay bằng `-`; cập nhật / đồng bộ PN đặt lại tên cho tờ cũ, kể cả tờ `NO_PART`.
- **Cảnh báo trùng mã sai** (`Ma_Hieu_TT05` v1.3): PN đánh lại ngoài rule thì sổ đăng ký cũ hơn mô hình, mỗi mã bị báo là "của file khác". Nay ghép sổ theo file, chỉ báo 1 dòng tổng kết; trạng thái mới *Mã đã chuyển cho file khác*. Áp dụng không còn ghi đè mất lịch sử của file khác.
- Đường dẫn trong sổ ghi tương đối: chuyển thư mục dự án sang chỗ khác sổ vẫn đúng.
- Cụm lồng trong đơn vị lắp mang số đơn vị lắp ngang hàng cùng tổ hợp (cụm dùng chung) không còn bị cảnh báo lệch vị trí.
- Thanh khung: *Comments* chỉ dùng nguyên văn khi có `L=`; các thanh cùng tên được gộp dòng cả khi PN trong file thanh để trống.

## 1.5 — 2026-12-24

### Thêm

- **Khung Frame Generator** (*Design > Insert Frame*) ở cả hai rule, nhận theo dấu của Frame Generator trong file:
  - `Ma_Hieu_TT05` v1.2: chỉ cụm khung có PN, đánh 1 lần; thanh khung, tấm bịt không cấp PN. Khung Phantom (mặc định của Inventor) trước đây không có trong bảng duyệt, nay có.
  - Khung nằm một mình trong cụm và chưa có PN: mặc định *Theo cụm cha*, PN của cụm chính là PN khung. Khung nằm cùng chi tiết khác: có PN riêng; trong đơn vị lắp thì lấy số chi tiết.
  - Khi áp dụng, khung có PN được đổi BOM Structure từ *Phantom* sang *Normal*, nếu không bảng kê không thấy khung. `Creat_Drawing_STV` hỏi trước khi đổi; người dùng dừng giữa chừng thì trả lại Phantom.
- `Creat_Drawing_STV` v1.5, bảng kê: thanh khung ở nhóm **CHI TIẾT** (trước đây ở *SẢN PHẨM MUA* vì là chi tiết Content Center), ô Ký hiệu trống, tên theo tiêu chuẩn kỹ thuật, ví dụ `Thép hộp 60 x 30 x 2 JIS G 3466; L=1600`. Cấu hình: `KHUNG_LOAI`, `KHUNG_VAT_LIEU`, `KHUNG_SO_LE`, `KHUNG_DAU_PHAY`.
- Kiểm thử lõi cho `Creat_Drawing_STV` (tên gọi thanh khung), chạy chung bằng `test\chay_kiem_thu.ps1`.

### Sửa

- Cột *S.lượng* của thanh khung ghi số thanh, không phải tổng chiều dài (`2740.000 mm`).
- Bổ sung Balloon khi cập nhật bản vẽ: nhận linh kiện nằm trong cụm Phantom, và không thêm Balloon thứ hai cho dòng gộp nhiều file giống nhau.

## 1.4 — 2026-12-21

### Thêm

- **`Ma_Hieu_TT05` v1.1 — hai phương án lấy tiền tố sản phẩm** `AA.B__B` trong một hộp thoại (thay hai hộp InputBox):
  - *Phương án 1 – đối tác / người dùng cung cấp*: dán nguyên chuỗi đối tác cấp (ví dụ `25.TB-MP-HLCTDK`; dán cả mã đầy đủ, chữ thường cũng được). Mã ngành ngoài Phụ lục III, ký hiệu lệch Điều 16 **chỉ cảnh báo**; trước đây mã ngành ngoài `01`–`19` bị chặn.
  - *Phương án 2 – công cụ đề xuất*: chọn mã ngành trong danh sách Phụ lục III, ký hiệu gợi ý từ tên gọi file lắp tổng.
  - Chọn số nhóm tổ hợp, số chữ số mỗi nhóm khi file lắp tổng chưa có mã. Xem trước mã sản phẩm và cảnh báo ngay khi gõ.
  - **Đổi tiền tố**: tiền tố mới khác tiền tố cũ của file lắp tổng thì mọi file mang tiền tố cũ được đổi tiền tố, **giữ nguyên số hiệu**. Trước đây các file đó bị coi là mã của sản phẩm khác.
- **Bảng duyệt Part Number** (thay hộp tóm tắt Yes/No chỉ hiện 20 mã đầu): cây lắp đủ mọi file với vai trò, loại bản vẽ sẽ xuất, PN hiện tại, PN áp dụng, kết quả kiểm tra và màu theo trạng thái.
  - Cột *Xử lý* từng file: *Tự động*, *Giữ PN cũ*, *Cấp số mới*, *Nhập tay*; dòng PN trống: *Sản phẩm mua* / *Cấp số mới* / *Nhập tay*. Gõ vào ô PN = nhập tay.
  - Rule tính lại cả cây sau mỗi lần sửa.
  - **Áp dụng** mới ghi Part Number (còn lỗi thì hỏi lại); **Đóng** không ghi gì.
- **Ngoại lệ**: PN đối tác / người dùng không theo cấu trúc TT05 được giữ nguyên khi chọn *Giữ PN cũ*. Khi áp dụng, rule ghi iProperty `TT05 Vai trò` theo loại file và cụm cha.
- **File Part Number trống** (BOM *Normal*) hiện trong bảng duyệt, mặc định *Sản phẩm mua*. Trước đây rule chỉ đếm và bỏ qua, nên chi tiết mới bị xóa trắng PN dễ bị sót.
- **Sổ đăng ký mã** `Ma hieu TT05.csv` cạnh `.iam` tổng (`SO_FILE`), mở bằng Excel:
  - Mỗi mã một dòng; đổi mã thì mã cũ chuyển sang cột *Mã cũ*; mã không còn trong mô hình được đánh dấu, không xóa.
  - Số trong sổ không bao giờ được cấp lại, kể cả khi file mang số lớn nhất đã bị xóa.
  - Cảnh báo khi một mã đang giữ đã được ghi trong sổ cho file khác.
- Báo cáo `Ma hieu TT05.txt` ghi cả khi chỉ xem, thêm mục ngoại lệ, file PN trống, đổi tiền tố, sổ đăng ký.
- Kiểm thử lõi thêm tách / đổi tiền tố, PN mặc định, CSV và sổ đăng ký (189 phép kiểm tra). Toàn bộ rule biên dịch được với `Autodesk.Inventor.Interop` 2021.

- **`Creat_Drawing_STV` v1.4 — chế độ Chỉ đồng bộ Part Number**: mở `.idw` đã xuất → Run Rule → **Yes** (No = cập nhật đầy đủ như trước).
  - Sửa mọi chỗ PN ghi bằng chữ: tên tờ (cả tờ tấm mạch), dòng *TÀI LIỆU* của bảng kê, cột *Ký hiệu* trong lưới bảng kê mạch.
  - Khung tên tấm mạch (ô PN ghi tĩnh): tạo khung tên theo PN mới, gắn lại cho các tờ tấm mạch, xóa khung tên cũ không còn dùng.
  - Không thêm / xóa / xếp lại tờ, không làm lại bảng kê, Balloon. Lưu bản sao trước khi sửa, không tự lưu.
  - Báo cáo liệt kê tờ đổi tên, cụm / chi tiết chưa có tờ, và nhắc khi tên file `.idw` khác PN tổng mới.
- `Creat_Drawing_STV` **nhận loại bản vẽ theo iProperty `TT05 Vai trò`** (`IPROP_VAI_TRO`) cho PN ngoại lệ: `Tổ hợp` / `Đơn vị lắp` → bảng kê + bản vẽ lắp dù PN không có đuôi `.00`; `Chi tiết` → bản vẽ chi tiết. File lắp tổng có `TT05 Vai trò` thì không bắt buộc đuôi `.00`.
- Tên tờ ghi kèm thuộc tính `PN` (AttributeSet `STV` của tờ): lần đổi tên sau thay đúng phần PN cả khi PN có khoảng trắng.
- `Ma_Hieu_TT05`: sau khi ghi PN, hộp kết quả nhắc chạy *Chỉ đồng bộ Part Number* cho bản vẽ đã xuất.

### Thay đổi

- PN cũ không theo TT05 có ghi chú trong bảng duyệt (*PN mặc định (tên file)*, *PN cũ không theo TT05*) để người dùng chọn giữ hay cấp mới.
- Kiểm tra mã hiệu trước khi xuất (`KIEM_TRA_MA_HIEU`): mã ngành ngoài Phụ lục III chỉ ghi chú trong báo cáo, không còn là cảnh báo ở hộp xác nhận; file PN ngoại lệ có `TT05 Vai trò` không bị cảnh báo, chỉ được đếm.
- Cập nhật đầy đủ cũng đổi tên tờ tấm mạch theo PN tấm mạch mới (trước đây bỏ qua).
- Tiêu đề hộp thoại: *Creat Drawing STV v1.4 by GenNhan*.

## 1.3 — 2026-12-16

### Thêm

- **Rule `Ma_Hieu_TT05.iLogicVb`** (v1.0): cấp và kiểm tra Part Number theo Thông tư 05/2026/TT-BQP (Điều 16, 17, Phụ lục III), cấu trúc `AA.B__B.XXX.YYY.ZZZ`.
  - Cấp mã theo vị trí trong Structured BOM: cụm trong sản phẩm / tổ hợp là tổ hợp tầng kế tiếp, cụm trong tổ hợp tầng cuối là đơn vị lắp, `.ipt` và cụm hàn là chi tiết (nằm thẳng trong tổ hợp thì `YYY = 00`); ép vai trò bằng iProperty Custom `TT05 Vai trò`.
  - **Không đánh lại mã đã đúng**; số mới = số lớn nhất trong nhóm + 1. Mã đúng mà lệch cụm cha chỉ cảnh báo.
  - Kiểm tra mã ngành (`01`–`19`), ký hiệu sản phẩm (chữ in hoa, số, gạch nối, tối đa 12 ký tự, không kể phần cải tiến `M`), số nhóm, số chữ số, trùng mã giữa hai file; cụm nằm trong đơn vị lắp báo lỗi.
  - File lắp tổng chưa có mã: hỏi mã ngành (liệt kê Phụ lục III) và ký hiệu sản phẩm (gợi ý từ tên gọi).
  - Không cấp mã cho sản phẩm mua, Content Center, linh kiện trong mạch điện tử; giữ chỗ mã tấm mạch `.01`. Không xét bên trong cụm mang mã chi tiết (như `Creat_Drawing_STV`) và không đọc BOM bên trong mạch, nên không phải bật Structured BOM của các file đó.
  - Chạy thử trên dự án thật (HS-19102026, 96 file có mã, khoảng 800 file trong cây lắp) ở chế độ giả lập không ghi file: dựng lại đúng cây mã sẵn có (0 mã lệch vị trí), cấp số đúng cho các trường hợp giả lập, chạy lại lần 2 không cấp thêm mã nào.
  - Ghi Part Number sau khi hỏi, không tự lưu; báo cáo cây mã hiệu vào `Ma hieu TT05.txt` cạnh `.iam` tổng.
- **Kiểm tra mã hiệu trước khi xuất** trong `Creat_Drawing_STV` (`KIEM_TRA_MA_HIEU`): file có bản vẽ mà mã sai cấu trúc, khác mã ngành, ký hiệu sản phẩm hoặc số nhóm của file lắp tổng được cảnh báo ở hộp xác nhận.
- Tài liệu [`docs/MA_HIEU_TT05.md`](docs/MA_HIEU_TT05.md): cấu trúc mã, các điểm Thông tư chưa rõ và cách xử lý, thuật toán.
- Kiểm thử phần lõi ngoài Inventor: `test\chay_kiem_thu.ps1` (biên dịch bằng `vbc.exe` của .NET Framework).

### Thay đổi

- Ví dụ Part Number trong tài liệu và `Mau_du_an` đổi mã ngành `25` (không có trong Phụ lục III) thành `AA`.

## 1.2 — 2026-12-16

### Thêm

- **Hộp thoại khung tên** khi chạy rule: tên người theo 6 chức danh (*C.N.N.V, Tổ trưởng, Thiết kế, Kiểm tra, K.T.T.C, Vẽ*), ngày, đơn vị (2 dòng), 3 ô *Dấu* (A, T, B, I). Giá trị ghi vào iProperty Custom của bản vẽ (`STV Thiết kế`, `STV Đơn vị 1`, `STV Dấu 1`…); các ô đó của **mọi khung tên** đổi thành trường iProperty, nên sửa iProperty là mọi tờ đổi theo. Nhớ lần nhập trước trong iProperty Custom của file `.iam` tổng (và một file nhớ trên máy cho dự án mới). Khung tên rút gọn của tờ sau (`… 2`) dùng tên viết tắt tự động (`V.T. Trung`).
- **Một template chuẩn** cho mọi dự án (`TEMPLATE_CHUAN`, mặc định `Template\STV-Inventor 2021.idw`): template không còn phải ghi tên người. Để trống thì vẫn dùng file `.idw` cạnh `.iam` như bản 1.1.
- **Bộ bản vẽ mạch điện tử** như mẫu CAD (MEVM-1): *BK* (TÀI LIỆU: BL, KM, BS; CHI TIẾT: tấm mạch vị trí 1) → *BL* (yêu cầu kỹ thuật hàn, chú dẫn 1) → *KM* bảng thống kê linh kiện → *BS* sơ đồ nguyên lý → tấm mạch PN `.01` 3 tờ (*đường mạch mặt trên*, *mặt dưới*, *vị trí lỗ khoan*; kích thước bao, yêu cầu kỹ thuật, khung tên rút gọn ở tờ 2, 3).
  - *KM* đọc thẳng file BOM Altium (`.xlsx` / `.csv`, không cần Excel): gộp ký hiệu liền nhau (`C3–C11`), tên tiếng Việt theo loại linh kiện + giá trị + vỏ (`Tụ điện 100nF 0805`), số lượng; tự sang tờ mới khi đầy. Linh kiện phải đoán tên được liệt kê trong báo cáo.
  - *BS*: mỗi ảnh sơ đồ một tờ A3 (ảnh dọc → A3 đứng), ảnh to nhất vừa phần trên khung tên. Tự tìm ảnh trong thư mục tên có *sch* và **bỏ ảnh layout PCB** (nhận theo màu).
  - Tự tìm nguồn: thư mục có tên chứa mã mạch (ví dụ `PCB\Project Outputs for 1. Mạch TBTT.01`) trong thư mục dự án và 2 cấp cha, rồi quanh file mô hình. Hộp thoại cho sửa lại file BOM / ảnh; nhớ trong `.iam` tổng.
  - Khung tên KM, BS, tấm mạch được **tạo tự động** từ khung tên có sẵn (`KTM BK`, `KTM BL`, `KTM` và bản `… 2`): ô tên tài liệu, ô Part Number (`<PN> KM`, `<PN>.01`), ô vật liệu FR4 — không cần thêm sheet mẫu vào template.
  - Khung tên và ký hiệu ảnh rule tạo ra đặt tên theo chức năng: `KTM Mạch KM - Thống kê linh kiện`, `KTM Mạch BS - Sơ đồ nguyên lý`, `KTM Mạch TM - Tấm mạch <mã mạch>`, bản `… (tờ sau)`; `Ảnh sơ đồ BS - <mã mạch> tờ k`.
  - Mạch là file `.ipt` (ví dụ TBTS) cũng được nhận.
- **Kiểm tra trước khi xuất**: file lắp tổng phải có Part Number đầy đủ (đuôi `.00`), thiếu thì rule dừng; mọi file sẽ có bản vẽ phải có Comments, Description, Subject, Project (chi tiết thêm Material, không để *Generic*), thiếu thì liệt kê trong hộp xác nhận và báo cáo (`KIEM_TRA_IPROP`, `IPROP_CAN`). README có thêm mục *Quy trình làm việc* và *Yêu cầu bắt buộc trước khi chạy rule*.
- **Bộ thư mục dự án mẫu** `Mau_du_an/`: phân cấp cụm / chi tiết / `PCB\Mach <mã>\{Mo hinh 3D, BOM, So do nguyen ly (sch)}`, README từng cấp ghi file cần có, iProperties, quy ước tên; kèm file BOM mẫu.
- **Cập nhật** bản vẽ đã xuất bằng bản 1.1 (mạch chỉ có bản vẽ lắp): tự bổ sung BK, KM, BS, tấm mạch và chèn đúng chỗ quanh bản vẽ lắp cũ.

### Thay đổi

- **Bỏ ô nhập Tờ / Số tờ** (Prompt) mà bản 1.0–1.1 thêm vào khung tên — nguyên nhân Inventor hiện hộp thoại nhập số tờ. Số tờ nay là chữ ghi ngay sau nhãn *Tờ:*, *Số tờ:* (sketch `STV So to` của từng tờ, dạng `01`). Khi cập nhật bản vẽ cũ, rule gỡ các ô Prompt đó và ghi lại số tờ bằng chữ.

- **Thứ tự tờ theo bảng kê**: sau BK, BL của cụm là các đơn vị lắp (mỗi đơn vị lắp / mạch kèm toàn bộ bản vẽ của nó), rồi mới đến các chi tiết — trước đây chi tiết của cụm đứng trước cụm con (`CHI_TIET_TRUOC_CUM_CON`, nay mặc định `False`; chế độ xen kẽ cũ bỏ). Chạy cập nhật trên bản vẽ cũ để xếp lại.

### Sửa

- Chọn đường để gắn Balloon (cập nhật bản vẽ lắp) luôn lấy đường đầu tiên vì `DrawingCurve` không có `RangeBox`; nay lấy đúng đường dài nhất.

## 1.1 — 2026-12-15

### Thêm

- **Cập nhật bản vẽ đã xuất**: mở file `.idw` (thay vì `.iam`) rồi chạy rule. Tờ đã có **giữ nguyên** hình chiếu, kích thước, ghi chú; rule chỉ làm lại tờ bảng kê, thêm tờ cho cụm / chi tiết mới và **chèn đúng vị trí** theo BOM, xếp lại thứ tự tờ, đổi Part Number ở tên tờ theo PN mới. Ghép tờ với mô hình theo **file**, không theo tên tờ.
- Khi cập nhật: **Balloon đổi số theo bảng kê mới** (Balloon lấy số từ cột Vị trí của Parts List); bản vẽ lắp đã có Balloon được **thêm Balloon cho linh kiện mới** (đặt ngoài mép hình chiếu, cần kiểm tra vị trí).
- Khi cập nhật: giữ giá trị gõ tay ở cột *Chú thích*, *Miền* của bảng kê cũ; lưu **bản sao** `.idw` (kể cả phần chưa lưu) vào thư mục `Sao luu` trước khi sửa; không tự lưu.
- **Mạch điện tử** (Tên gọi / Description bắt đầu bằng *Mạch* hoặc *PCB*, `MACH_TU_KHOA`): chỉ xuất **bản vẽ lắp** (hình chiếu cạnh thường, không cắt), không bảng kê, không xuất bản vẽ chi tiết các linh kiện bên trong.
- Cập nhật **dừng ngay** nếu bản vẽ có file mô hình bị Inventor báo *missing* (ví dụ mở bản vẽ ngoài workspace của Project): khi đó hình chiếu mất liên kết và bảng kê làm lại sẽ rỗng. Từng cụm cũng được kiểm tra liên kết trước khi xóa bảng kê cũ.
- Bản vẽ xuất ra ghi đường dẫn template vào iProperty Custom `STV Template` để lần cập nhật dùng lại đúng template.

### Sửa

- Bảng kê dài hơn 1 tờ: dòng tự do của Parts List nằm trong DrawingBOM, dùng chung cho mọi Parts List của cùng cụm (kể cả Parts List đã xóa), nên tờ 2 trở đi bị lặp dòng tự do. Nay tờ 1 xóa sạch dòng tự do cũ (`PartsListRow.Remove`) rồi mới chia nhóm, tờ sau chỉ xếp lại dòng giống tờ 1.

## 1.0 — 2026-12-15

Bản phát hành đầu tiên với tên **Creat Drawing STV** (file `Creat_Drawing_STV.iLogicVb`, trước đây là `Creat_Drawing_BangKe.iLogicVb`).

### Thêm

- **Bảng kê chia nhóm tự động** bằng dòng tự do của Parts List: *TÀI LIỆU → ĐƠN VỊ LẮP → CHI TIẾT → SẢN PHẨM MUA*, dòng trống giữa các nhóm, bỏ nhóm rỗng, tiêu đề nhóm gạch chân giữa cột Tên gọi.
- Đánh lại **vị trí 1…n** liên tục qua các nhóm (chỉ trong Parts List, BOM mô hình giữ nguyên); dòng tiêu đề và dòng trống không có vị trí, số lượng.
- Cột **Khổ giấy** của bảng kê lấy khổ thật của bản vẽ đã xuất.
- **3 hình chiếu**: đứng, bằng và **hình cắt A-A** qua chính giữa hình chiếu đứng, dóng ngang; đảo hướng nhìn đúng góc chiếu thứ nhất và đặt chữ `A-A` phía trên hình cắt.
- **Bố trí theo vật cản**: khung tên và ghi chú được tránh; thử nhiều vị trí đặt để lấy tỷ lệ lớn nhất, tận dụng khoảng trống cạnh khung tên trên A3.
- **Bản vẽ lắp luôn A3 ngang** (`BVL_A3_NGANG`).
- Tự **thêm và điền ô Tờ / Số tờ** vào khung tên của bản vẽ xuất ra.
- Lưu `<PN tổng>.idw` vào thư mục `2D` cạnh `.iam`; hỏi ghi đè hoặc lưu bản mới có ngày giờ; tùy chọn xuất DWG.
- Xóa ghi chú mẫu chép theo sheet `BVCT`, chỉ giữ *YÊU CẦU KỸ THUẬT*.
- Bản vẽ chi tiết: hình chiếu đứng là mặt lớn nhất; cạnh dài, đường tâm chi tiết tròn xoay nằm ngang.
- Tiêu đề hộp tiến trình và hộp thoại: *Creat Drawing STV v1.0 by GenNhan*.

### Thay đổi

- Dãy tỷ lệ chỉ còn tỷ lệ chuẩn TCVN 7286:2003: `10:1, 5:1, 2:1, 1:1, 1:2, 1:5, 1:10, 1:20, 1:50, 1:100, 1:200`.

### Gỡ bỏ

- Xuất PDF (bản vẽ còn phải ghi kích thước ở bước 2 trước khi xuất).
- Hình chiếu trục đo.
- Chế độ 2 hình chiếu cho chi tiết tròn xoay và tấm phẳng.
- Các tỷ lệ lẻ `1:2.5, 1:4, 1:15, 1:25, 1:40, 1:75` và `4:1, 3:1, 2.5:1`.

## Trước v1.0

- **2026-12-12** — Viết lại rule: bảng kê dùng Parts List thay cho bảng vẽ bằng sketch; template đặt cạnh file `.iam`; phân loại cụm/chi tiết theo đuôi Part Number `.00`.
- **Bản đầu** — Bảng kê vẽ bằng sketch, lưu tại [`archive/Creat_Drawing_BangKe_ban_cu.iLogicVb`](archive/Creat_Drawing_BangKe_ban_cu.iLogicVb).
