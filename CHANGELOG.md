# Lịch sử phiên bản

Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/).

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
