# Lịch sử phiên bản

Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/).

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
