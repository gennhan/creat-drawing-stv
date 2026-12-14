# 📄 Template bản vẽ

Thư mục này chứa các **file `.idw` mẫu** dùng cho rule [`Creat_Drawing_STV`](../Creat_Drawing_STV.iLogicVb). Các mẫu sẽ được bổ sung dần.

## Cách dùng

1. Chọn một file mẫu trong thư mục này.
2. Chép vào **cùng thư mục với file `.iam` tổng** của dự án. Có thể đổi tên tùy ý, ví dụ `BV-<tên dự án>.idw`.
3. Sửa khung tên theo dự án (tên người thiết kế, kiểm tra, đơn vị…).
4. Chạy rule. Rule làm việc trên bản sao, **không sửa** file mẫu.

> [!TIP]
> Mỗi thư mục dự án chỉ nên có **một** file `.idw` cạnh file `.iam` tổng. Nếu có nhiều file, rule sẽ hỏi chọn template.

## Danh sách mẫu

| File | Mô tả | Bảng kê | Bản vẽ lắp | Bản vẽ chi tiết | Ghi chú |
| :--- | :--- | :---: | :---: | :---: | :--- |
| *(chưa có)* | | | | | |

<!-- Khi thêm mẫu mới, bổ sung một dòng vào bảng trên. -->

## Yêu cầu bắt buộc của một template

### 1. Tiêu chuẩn bản vẽ

- *Active Standard* dùng **góc chiếu thứ nhất** (ví dụ `TCVN`). Rule đọc thiết lập này để đặt hình chiếu bằng nằm dưới hình chiếu đứng.
- Đơn vị mm, kiểu kích thước, kiểu ký hiệu mặt cắt theo tiêu chuẩn của đơn vị.

### 2. Ba sheet mẫu

| Tên sheet | Khổ | Khung tên (ví dụ) | Nội dung cần có |
| :--- | :---: | :---: | :--- |
| `Bang ke` | A4 đứng | `KTM BK` | Khung tên bảng kê. Ghi chú có sẵn trên sheet sẽ bị xóa |
| `Ban ve lap` | A3 ngang | `KTM BL` | Ghi chú *YÊU CẦU KỸ THUẬT* (nếu muốn) |
| `BVCT` | A4 đứng | `KTM` | Ghi chú *YÊU CẦU KỸ THUẬT*. Mọi ghi chú khác bị xóa khi tạo bản vẽ chi tiết |

- Tên sheet phải đúng như trên (không phân biệt hoa thường). Có thể đổi trong cấu hình rule: `SHEET_BANG_KE`, `SHEET_BAN_VE_LAP`, `SHEET_BVCT`.
- Khung bản vẽ và tên khung tên tùy template. Khi template thiếu sheet mẫu, rule dùng khung `KV` và khung tên `KTM` (đổi bằng `KHUNG_DU_PHONG`, `KHUNG_TEN_DU_PHONG`).
- Sheet `Ban ve lap` là A4 cũng được: rule tự đổi sang A3 ngang (`BVL_A3_NGANG`).
- Hình chiếu và Parts List có sẵn trên sheet mẫu sẽ bị xóa ở tờ mới, nên không ảnh hưởng.
- Các sheet khác (ví dụ *Tờ bìa*) được giữ nguyên ở đầu tập bản vẽ.

### 3. Khung tên

- Các ô **vật liệu, khối lượng, tỷ lệ, ký hiệu, tên** nên lấy từ thuộc tính mô hình (*Property*) để tự cập nhật.
- Chữ **`Tờ:`** và **`Số tờ:`** là chữ tĩnh trong khung tên: rule tự thêm ô nhập ngay sau và điền số tờ (chỉ trong bản vẽ xuất ra).
- Nếu khung tên có ô nhập (*Prompted Entry*) tên *Ký hiệu* hoặc *Tên*, rule điền ký hiệu `<PN> BK` và tên cụm cho tờ bảng kê.

### 4. Style Parts List (bảng kê)

Các cột theo thứ tự TCVN:

| Khổ giấy | Miền | Vị trí | Ký hiệu | Tên gọi | S.lượng | Chú thích |
| :---: | :---: | :---: | :---: | :---: | :---: | :---: |

- Tiêu đề cột *Vị trí*, *Ký hiệu*, *Tên gọi*, *…lượng*, *Khổ giấy* được rule nhận theo chữ (bỏ dấu). Đặt tên khác thì sửa các biến `BK_COT_*` trong rule.
- Cột *Ký hiệu* lấy **Part Number**, cột *Tên gọi* lấy **Comments**.
- Parts List đặt hàng tiêu đề cột ở **trên cùng**.

## Lưu ý trước khi đẩy lên GitHub

> [!WARNING]
> Khung tên mẫu thường ghi **tên người** (thiết kế, kiểm tra, duyệt) và **tên đơn vị**. Trước khi đẩy file `.idw` lên kho công khai, hãy xóa hoặc thay các thông tin không muốn công khai bằng chữ giữ chỗ.

File `.idw` là file nhị phân. Nếu thư mục mẫu lớn dần (vài chục MB), nên dùng [Git LFS](https://git-lfs.com/):

```bash
git lfs track "*.idw"
```
