# 🔧 Tra cứu cấu hình

Mọi biến nằm ở phần `' ===== CẤU HÌNH =====` đầu file [`Creat_Drawing_STV.iLogicVb`](../Creat_Drawing_STV.iLogicVb). Sửa giá trị rồi lưu file với mã hóa **UTF-8**. Không cần sửa phần code bên dưới.

Đơn vị chiều dài trong bảng là **mm** (rule tự đổi sang cm khi làm việc với Inventor).

## Chung

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `TIEU_DE` | `"Creat Drawing STV v1.3 by GenNhan"` | Tiêu đề hộp tiến trình và các hộp thoại (tên công cụ, phiên bản, tác giả) |
| `TEMPLATE_CHUAN` | `"…\Template\STV-Inventor 2021.idw"` | Template dùng cho mọi dự án. `""` hoặc file không tồn tại: dùng file `.idw` cạnh `.iam` tổng (nhiều file thì hỏi chọn) |
| `HOI_XAC_NHAN` | `True` | Hỏi xác nhận trước khi xuất (báo số tờ sẽ tạo) |
| `SHEET_BANG_KE` | `"Bang ke"` | Tên sheet mẫu bảng kê trong template |
| `SHEET_BAN_VE_LAP` | `"Ban ve lap"` | Tên sheet mẫu bản vẽ lắp |
| `SHEET_BVCT` | `"BVCT"` | Tên sheet mẫu bản vẽ chi tiết |
| `XOA_SHEET_MAU` | `True` | Xóa 3 sheet mẫu khỏi bản vẽ xuất ra sau khi tạo xong |
| `KHUNG_DU_PHONG` | `"KV"` | Khung bản vẽ dùng khi template thiếu sheet mẫu |
| `KHUNG_TEN_DU_PHONG` | `"KTM"` | Khung tên dùng khi template thiếu sheet mẫu |
| `DIEN_TO_SO_TO` | `True` | Ghi số tờ bằng chữ ngay sau nhãn *Tờ:*, *Số tờ:* của khung tên (sketch `STV So to` của từng tờ). Không dùng ô nhập Prompt nên Inventor không hỏi số tờ |
| `SO_TO_DINH_DANG` | `"00"` | Dạng số tờ: `1` → `01` |
| `SO_TO_CACH` | `1.5` | mm, số tờ cách chữ *Tờ:* |

## Khung tên

Hộp thoại hỏi khi chạy rule. Giá trị ghi vào iProperty Custom của bản vẽ (`KT_IPROP` + tên mục); các ô tương ứng của **mọi** khung tên đổi thành trường iProperty đó (template giữ nguyên). Rule nhận ô theo vị trí: ô tên và ô ngày cùng hàng, bên phải nhãn chức danh; ô đơn vị nằm dưới hàng *Tờ:*; các ô dấu là các ô của hàng ngay dưới nhãn *Dấu*.

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `HOI_KHUNG_TEN` | `True` | `False`: không hỏi, dùng giá trị lần trước (iProperty `.iam` tổng) hoặc chữ đang ghi trong template |
| `KT_CHUC_DANH` | `{"C.N.N.V", "Tổ trưởng", "Thiết kế", "Kiểm tra", "K.T.T.C", "Vẽ"}` | Nhãn chức danh trong khung tên (so khớp bỏ dấu, bỏ dấu chấm, khoảng trắng) |
| `KT_DAU` | `{"", "A", "T", "B", "I"}` | Gợi ý cho ô dấu (gõ chữ khác cũng được) |
| `KT_SO_O_DAU` | `3` | Số ô dấu |
| `KT_IPROP` | `"STV "` | Tiền tố iProperty: `STV Thiết kế`, `STV Ngày`, `STV Đơn vị 1`, `STV Dấu 1`… |
| `KT_TAT` | `" (tắt)"` | iProperty tên viết tắt (`STV Thiết kế (tắt)` = `V.T. Trung`) dùng cho khung tên rút gọn `… 2` |
| `KT_DINH_DANG_NGAY` | `"M/yyyy"` | Ngày mặc định khi dự án chưa nhập lần nào (tháng hiện tại) |

## Xuất file

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `THU_MUC_XUAT` | `"2D"` | Thư mục con cạnh `.iam` tổng, hoặc đường dẫn đầy đủ. Không để `""`: bản vẽ nằm cạnh `.iam` sẽ bị coi là template ở lần chạy sau |
| `LUU_IDW` | `True` | Lưu `<PN tổng>.idw` |
| `XUAT_DWG` | `False` | Xuất thêm `<PN tổng>.dwg` (Inventor tách mỗi tờ một file) |
| `DWG_INI` | `""` | File cấu hình xuất DWG (`.ini`); `""` là mặc định của Inventor |

## Phân loại và thứ tự

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `KIEM_TRA_IPROP` | `True` | Kiểm tra trước khi xuất: file lắp tổng thiếu Part Number / không đuôi `DUOI_CUM` thì dừng; file thiếu iProperty (`IPROP_CAN`, Material với chi tiết) thì cảnh báo ở hộp xác nhận và báo cáo |
| `IPROP_CAN` | Part Number, Comments, Description, Subject, Project | Các iProperty bắt buộc với mọi file có bản vẽ (`{PropertySet, tên}`) |
| `KIEM_TRA_MA_HIEU` | `True` | Kiểm tra rút gọn mã hiệu theo Thông tư 05: file lắp tổng `AA.B__B.XX…` (mã ngành ngoài `01`–`19` chỉ ghi chú); file có bản vẽ sai cấu trúc, khác mã ngành / ký hiệu sản phẩm / số nhóm của file lắp tổng → cảnh báo ở hộp xác nhận và báo cáo (không dừng). File PN ngoại lệ có `IPROP_VAI_TRO` không bị cảnh báo. Cấp mã và kiểm tra đầy đủ: rule `Ma_Hieu_TT05`, cấu hình xem [MA_HIEU_TT05.md](MA_HIEU_TT05.md#6-cấu-hình) |
| `DUOI_CUM` | `".00"` | Part Number của file `.iam` kết thúc bằng đuôi này là cụm có bảng kê + bản vẽ lắp |
| `IPROP_VAI_TRO` | `"TT05 Vai trò"` | iProperty Custom ép loại bản vẽ, dùng cho PN ngoại lệ không theo TT05 (rule `Ma_Hieu_TT05` tự ghi): `Tổ hợp` / `Đơn vị lắp` → bảng kê + bản vẽ lắp (file `.iam` hoặc mạch), `Chi tiết` → bản vẽ chi tiết, bất kể đuôi `DUOI_CUM`. Đặt giống rule `Ma_Hieu_TT05`; `""` = không đọc |
| `CHI_TIET_TRUOC_CUM_CON` | `False` | `False`: theo thứ tự bảng kê: BK → BL của cụm → các đơn vị lắp (mỗi cái kèm toàn bộ bản vẽ của nó, kể cả mạch điện tử) → các chi tiết. `True`: chi tiết của cụm trước, cụm con sau (bản 1.0–1.2) |
| `SAP_XEP_THEO_PN` | `True` | `True`: trong mỗi cụm xếp theo Part Number. `False`: theo số vị trí trong BOM |
| `MACH_TU_KHOA` | `{"mach", "pcb"}` | File (`.iam` hoặc `.ipt`, PN đuôi `DUOI_CUM`) có *Comments* hoặc *Description* bắt đầu bằng một chữ này (không dấu, không phân biệt hoa thường) là **mạch điện tử**: bộ bản vẽ mạch, không xuất bản vẽ chi tiết linh kiện bên trong |
| `MACH_HINH_CAT` | `False` | Bản vẽ lắp mạch điện tử: `False` = hình chiếu cạnh thường (không cắt) |

## Mạch điện tử

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `MACH_TAO_BO` | `True` | Bộ bản vẽ BK, BL, KM, BS, tấm mạch. `False`: chỉ bản vẽ lắp (như bản 1.1) |
| `HOI_NGUON_MACH` | `True` | Hộp thoại xác nhận file BOM / ảnh sơ đồ của các mạch |
| `MACH_DUOI_TAM` | `".01"` | PN tấm mạch = PN mạch đổi đuôi `DUOI_CUM` thành đuôi này |
| `MACH_TEN_TAM` | `"Tấm bảng mạch"` | Tên tấm mạch trong bảng kê |
| `MACH_VAT_LIEU` / `MACH_VAT_LIEU_KT` | `"Chế tạo từ FR4/DIN 7735 HGW 2372.1/BS 3953 EP-4"` | Vật liệu tấm mạch: dòng trong bảng kê / ô vật liệu khung tên (`<Br/>` = xuống dòng) |
| `MACH_TL_KM`, `MACH_TL_BS` | `"Bảng thống kê linh kiện"`, `"Sơ đồ nguyên lý"` | Tên tài liệu trong nhóm TÀI LIỆU của bảng kê mạch |
| `MACH_TIEU_DE_KM`, `_BS`, `_TM` | `"BẢNG THỐNG KÊ<Br/>LINH KIỆN"`, `"SƠ ĐỒ NGUYÊN LÝ"`, `"TẤM BẢNG MẠCH"` | Ô tên tài liệu của khung tên |
| `MACH_KT_KM`, `MACH_KT_BS`, `MACH_KT_TM` | `"KTM BK"`, `"KTM BL"`, `"KTM"` | Khung tên gốc để tạo khung tên KM, BS, tấm mạch (tờ sau: tên gốc + `KHUNG_TEN_TO_SAU`) |
| `KHUNG_TEN_TO_SAU` | `" 2"` | Hậu tố khung tên rút gọn **trong template** của tờ thứ 2 trở đi (`KTM BK 2`…) |
| `TEN_KT_KM`, `TEN_KT_BS` | `"KTM Mạch KM - Thống kê linh kiện"`, `"KTM Mạch BS - Sơ đồ nguyên lý"` | Tên khung tên rule tạo cho tờ KM, BS (dùng chung mọi mạch) |
| `TEN_KT_TM` | `"KTM Mạch TM - Tấm mạch "` | Tên khung tên tấm mạch, nối mã mạch (`… Tấm mạch TBTT.01`); mỗi mạch một khung tên vì ô PN `.01` ghi tĩnh |
| `TEN_KT_TO_SAU` | `" (tờ sau)"` | Hậu tố tên khung tên rút gọn rule tạo cho tờ thứ 2 trở đi |
| `TEN_KH_ANH` | `"Ảnh sơ đồ BS - "` | Tên ký hiệu (Sketched Symbol) chứa ảnh sơ đồ: `Ảnh sơ đồ BS - TBTT.01 tờ 1` |
| `MACH_CO_PN` | `"0.3"` | cm, cỡ chữ ô `<PN> KM`, `<PN> BS` của khung tên |
| `MACH_NHAN_TM` | `{"ĐƯỜNG MẠCH MẶT TRÊN", "ĐƯỜNG MẠCH MẶT DƯỚI", "VỊ TRÍ LỖ KHOAN"}` | Nhãn hình chiếu của 3 tờ tấm mạch |
| `MACH_YCKT_BL`, `MACH_YCKT_TM`, `MACH_YCKT_LO` | *(theo bộ CAD)* | Yêu cầu kỹ thuật: bản vẽ lắp mạch, tờ tấm mạch 1–2, tờ lỗ khoan (`vbLf` = xuống dòng) |
| `MACH_DAY_TAM_MAX` | `6` | mm, chiều dày tối đa để nhận một linh kiện / body là tấm mạch |
| `MACH_CHO_KICH_THUOC` | `12` | mm, chừa quanh hình tấm mạch cho kích thước bao và nhãn |
| `MACH_NHAN_CACH`, `MACH_KT_CACH` | `8`, `10` | mm, nhãn cách mép trên hình; đường kích thước bao cách mép hình |
| `MACH_KICH_THUOC_BAO` | `True` | Ghi kích thước bao tấm mạch (tấm tròn: đường kính) |
| `MACH_DAU_TAM_LO` | `2.5` | mm, tờ lỗ khoan: lỗ đường kính từ mức này có dấu tâm |
| `MACH_ANH_LIEN_KET` | `False` | `False`: nhúng ảnh sơ đồ vào bản vẽ. `True`: liên kết file ảnh |
| `MACH_ANH_LAYOUT` | `0.01` | Tỷ lệ điểm ảnh xanh lá + tím + ô liu từ mức này coi là ảnh layout PCB (bỏ khỏi BS) |
| `MACH_CAP_CHA` | `2` | Tìm thư mục nguồn của mạch cả ở thư mục cha của `.iam` tổng (số cấp) |
| `BK_LE_CHU` | `1.5` | mm, chữ canh trái cách mép ô (bảng kê, KM của mạch) |

## Cập nhật bản vẽ đã xuất

Dùng khi chạy rule lúc đang mở file `.idw` (xem [README](../README.md#-cập-nhật-bản-vẽ-đã-xuất)).

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `TEN_IPROP_TEMPLATE` | `"STV Template"` | iProperty Custom ghi đường dẫn template lúc xuất; lần cập nhật dùng lại (không có thì tìm `.idw` cạnh `.iam`, bỏ qua chính bản vẽ đang cập nhật) |
| `SAO_LUU_TRUOC_CAP_NHAT` | `True` | Lưu bản sao `.idw` (kể cả phần chưa lưu) trước khi sửa |
| `THU_MUC_SAO_LUU` | `"Sao luu"` | Thư mục con cạnh file `.idw` chứa bản sao |
| `CN_LAM_LAI_BANG_KE` | `True` | Làm lại tờ bảng kê theo BOM mới; Balloon trên bản vẽ lắp đổi số theo |
| `CN_GIU_COT_BK` | `{"chu thich", "mien"}` | Cột bảng kê gõ tay được chép từ bảng kê cũ sang bảng kê mới (ghép theo file của dòng) |
| `CN_THEM_BALLOON` | `True` | Bản vẽ lắp đã có Balloon: thêm Balloon cho linh kiện chưa có |
| `CN_BALLOON_CACH` | `10` | mm, Balloon mới đặt cách mép hình chiếu |
| `CN_BALLOON_KHE` | `9` | mm, khoảng cách tối thiểu giữa hai Balloon |
| `CN_SAP_XEP_TO` | `True` | Xếp lại thứ tự tờ theo BOM (tờ mới chèn đúng chỗ) |
| `CN_DOI_TEN_TO` | `True` | Tờ đã có: thay Part Number ở đầu tên tờ bằng PN hiện tại (tờ tấm mạch: PN tấm mạch). PN cũ lấy từ thuộc tính `PN` của tờ (ghi lúc đặt tên, từ v1.4), tờ cũ hơn thì chữ đầu tên tờ. Chế độ *Chỉ đồng bộ Part Number* luôn đổi tên tờ |

## Ghi chú mẫu

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `XOA_GHI_CHU_BANG_KE` | `True` | Xóa mọi ghi chú có sẵn trên sheet mẫu `Bang ke` (vì đè lên Parts List) |
| `XOA_GHI_CHU_MAU_BVCT` | `True` | Xóa ghi chú chép theo sheet `BVCT` (ghi chú riêng của chi tiết làm mẫu) |
| `GIU_GHI_CHU_BVCT` | `"yeu cau ky thuat"` | Giữ ghi chú bắt đầu bằng chuỗi này (so khớp không dấu, không phân biệt hoa thường) |

## Tỷ lệ, khổ giấy, bố trí

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `TY_LE_CHUAN` | `{10, 5, 2, 1, 1/2, 1/5, 1/10, 1/20, 1/50, 1/100, 1/200}` | Dãy tỷ lệ được phép (TCVN 7286:2003), **xếp từ lớn đến nhỏ** |
| `TY_LE_MIN_A4` | `1 / 2` | Bản vẽ chi tiết: trên A4 phải nhỏ hơn tỷ lệ này thì đổi sang A3 ngang |
| `BVL_A3_NGANG` | `True` | Bản vẽ lắp luôn dùng A3 ngang (kể cả khi sheet mẫu là A4) |
| `KHE_HINH_CHIEU` | `20` mm | Khoảng hở giữa các hình chiếu, chừa chỗ ghi kích thước |
| `LE_VUNG_VE` | `10` mm | Khoảng cách tối thiểu từ hình chiếu tới khung bản vẽ, khung tên, ghi chú |
| `CAO_KHUNG_TEN` | `55` mm | Chiều cao khung tên, chỉ dùng khi không đọc được từ template |

## Hình chiếu

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `KIEU_HINH_CHIEU` | `kHiddenLineRemovedDrawingViewStyle` | Kiểu hiển thị hình chiếu (ẩn nét khuất) |
| `HUONG_TU_DONG` | `True` | Bản vẽ chi tiết: tự chọn Front/Top/Right để hình chiếu đứng là mặt lớn nhất. Bản vẽ lắp luôn dùng Front |
| `TRUC_DAI_NAM_NGANG` | `True` | Bản vẽ chi tiết: xoay để cạnh dài (hoặc đường tâm chi tiết tròn xoay) nằm ngang |
| `TY_LE_TRON_XOAY` | `0.85` | Ngưỡng tỷ lệ diện tích mặt tròn xoay đồng trục để coi là chi tiết tròn xoay |

## Hình cắt

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `HINH_CAT_CANH` | `True` | Hình chiếu cạnh là hình cắt qua giữa hình chiếu đứng, dóng ngang. `False`: hình chiếu cạnh thường |
| `NHAN_HINH_CAT` | `"A"` | Chữ ký hiệu mặt cắt (`A-A`) |
| `DUONG_CAT_THO_RA` | `5` mm | Đường cắt thò ra ngoài hình chiếu đứng |
| `NHAN_CAT_CACH` | `8` mm | Khoảng từ mép trên hình cắt tới tâm chữ `A-A` |
| `CHO_NHAN_CAT` | `10` mm | Chừa thêm phía trên vùng vẽ cho chữ `A-A` và ký hiệu mặt cắt |

## Bảng kê

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `BK_PL_TRAI` | `20` mm | Mép trái Parts List (gốc là góc dưới-trái tờ A4) |
| `BK_PL_TREN` | `277` mm | Mép trên Parts List |
| `BK_SO_DONG` | `29` | Số dòng tối đa trên một tờ bảng kê; nhiều hơn thì thêm tờ |
| `BK_PL_DUOI` | `45` | Mép dưới thấp nhất của bảng (mm). Tên dài xuống nhiều dòng làm bảng cao hơn thì dòng thừa sang tờ sau, không đè khung tên |
| `BK_MIEN_DAI` | `4` | Cột *Miền* của template lấy theo iProperty *Title*: chữ dài hơn số ký tự này bị bỏ |
| `BK_CHIA_NHOM` | `True` | Chia nhóm TÀI LIỆU / ĐƠN VỊ LẮP / CHI TIẾT / SẢN PHẨM MUA |
| `BK_TEN_NHOM` | `{"TÀI LIỆU", "ĐƠN VỊ LẮP", "CHI TIẾT", "SẢN PHẨM MUA"}` | Chữ tiêu đề các nhóm |
| `BK_TIEU_DE_GACH_CHAN` | `True` | Tiêu đề nhóm gạch chân, giữa cột Tên gọi. `False`: ghi thẳng vào ô Tên gọi |
| `KHUNG_LOAI` | bảng | Loại thép của thanh khung Frame: {biểu thức tìm trong *Family* + *Description* (chữ thường, không dấu), tên loại, chữ đứng trước kích thước}; lấy dòng khớp đầu tiên |
| `KHUNG_VAT_LIEU` | bảng | {biểu thức tìm trong *Material*, mẫu tên với `{0}` = loại thanh, `"x"` = bỏ tiêu chuẩn}; không khớp: `Thép {0}` |
| `KHUNG_SO_LE` | `1` | Số lẻ tối đa của chiều dài thanh (mm) |
| `KHUNG_DAU_PHAY` | `","` | Dấu thập phân trong kích thước, chiều dài thanh |
| `BK_MUA_BO_KY_HIEU` | `True` | Sản phẩm mua, chi tiết tiêu chuẩn: để trống cột Ký hiệu |
| `BK_DIEN_KHO_GIAY` | `True` | Cột Khổ giấy lấy khổ thật của bản vẽ đã xuất |
| `BK_CO_CHU` | `3.5` mm | Cỡ chữ tiêu đề nhóm khi không đọc được từ style Parts List |

### Nhận cột Parts List

Rule tìm cột theo **tiêu đề cột** (bỏ dấu, không phân biệt hoa thường, chứa chuỗi dưới đây). Nếu style Parts List của template đặt tên cột khác, sửa các biến này.

| Biến | Mặc định | Cột |
| :--- | :--- | :--- |
| `BK_COT_VI_TRI` | `"vi tri"` | Vị trí |
| `BK_COT_KY_HIEU` | `"ky hieu"` | Ký hiệu |
| `BK_COT_TEN` | `"ten goi"` | Tên gọi |
| `BK_COT_SO_LUONG` | `"luong"` | Số lượng |
| `BK_COT_KHO` | `"kho giay"` | Khổ giấy |
