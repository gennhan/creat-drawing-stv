# 🔧 Tra cứu cấu hình

Mọi biến nằm ở phần `' ===== CẤU HÌNH =====` đầu file [`Creat_Drawing_STV.iLogicVb`](../Creat_Drawing_STV.iLogicVb). Sửa giá trị rồi lưu file với mã hóa **UTF-8**. Không cần sửa phần code bên dưới.

Đơn vị chiều dài trong bảng là **mm** (rule tự đổi sang cm khi làm việc với Inventor).

## Chung

| Biến | Mặc định | Ý nghĩa |
| :--- | :--- | :--- |
| `TIEU_DE` | `"Creat Drawing STV v1.1 by GenNhan"` | Tiêu đề hộp tiến trình và các hộp thoại (tên công cụ, phiên bản, tác giả) |
| `HOI_XAC_NHAN` | `True` | Hỏi xác nhận trước khi xuất (báo số tờ sẽ tạo) |
| `SHEET_BANG_KE` | `"Bang ke"` | Tên sheet mẫu bảng kê trong template |
| `SHEET_BAN_VE_LAP` | `"Ban ve lap"` | Tên sheet mẫu bản vẽ lắp |
| `SHEET_BVCT` | `"BVCT"` | Tên sheet mẫu bản vẽ chi tiết |
| `XOA_SHEET_MAU` | `True` | Xóa 3 sheet mẫu khỏi bản vẽ xuất ra sau khi tạo xong |
| `KHUNG_DU_PHONG` | `"KV"` | Khung bản vẽ dùng khi template thiếu sheet mẫu |
| `KHUNG_TEN_DU_PHONG` | `"KTM"` | Khung tên dùng khi template thiếu sheet mẫu |
| `DIEN_TO_SO_TO` | `True` | Thêm ô nhập sau chữ *Tờ:*, *Số tờ:* của khung tên (chỉ trong bản vẽ xuất ra) và điền số tờ |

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
| `DUOI_CUM` | `".00"` | Part Number của file `.iam` kết thúc bằng đuôi này là cụm có bảng kê + bản vẽ lắp |
| `CHI_TIET_TRUOC_CUM_CON` | `True` | `True`: BK → BL → chi tiết của cụm, rồi mới đến cụm con. `False`: cụm con xen kẽ chi tiết theo thứ tự sắp xếp |
| `SAP_XEP_THEO_PN` | `True` | `True`: trong mỗi cụm xếp theo Part Number. `False`: theo số vị trí trong BOM |
| `MACH_TU_KHOA` | `{"mach", "pcb"}` | Cụm có *Comments* hoặc *Description* bắt đầu bằng một chữ này (không dấu, không phân biệt hoa thường) là **mạch điện tử**: chỉ bản vẽ lắp, không bảng kê, không xuất bản vẽ chi tiết linh kiện bên trong |
| `MACH_HINH_CAT` | `False` | Bản vẽ lắp mạch điện tử: `False` = hình chiếu cạnh thường (không cắt) |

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
| `CN_DOI_TEN_TO` | `True` | Tờ đã có: thay Part Number ở đầu tên tờ bằng PN hiện tại |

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
| `BK_CHIA_NHOM` | `True` | Chia nhóm TÀI LIỆU / ĐƠN VỊ LẮP / CHI TIẾT / SẢN PHẨM MUA |
| `BK_TEN_NHOM` | `{"TÀI LIỆU", "ĐƠN VỊ LẮP", "CHI TIẾT", "SẢN PHẨM MUA"}` | Chữ tiêu đề các nhóm |
| `BK_TIEU_DE_GACH_CHAN` | `True` | Tiêu đề nhóm gạch chân, giữa cột Tên gọi. `False`: ghi thẳng vào ô Tên gọi |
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
