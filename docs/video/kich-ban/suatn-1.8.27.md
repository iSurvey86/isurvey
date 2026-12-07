# Sửa mặt cắt ngang phiên bản 1.8.27

Lệnh tắt `SUATN`. Lệnh đủ `ISURVEY_CROSSSECTION_UPDATE`. Hành vi từ iSurvey 1.8.27: chọn bản TN đã lưu → hộp Sửa (nạp options) → Cập nhật = xóa handle cũ → vẽ lại cùng điểm chèn; tùy chọn Đổi vị trí chèn. `XOATN` xóa bản TN.

## Điều kiện trước quay

- Bản vẽ đã có tuyến + cọc + TIN và đã chạy `VEMCN` ít nhất một lần.

## Cảnh

| Id | Nội dung |
|----|----------|
| 01-mo | Bản vẽ có khối TN trên Model. |
| 02-sua | Gõ `SUATN`. Chọn bản nếu có nhiều. Đổi MSS / bố trí; bấm Cập nhật. |
| 03-ket | Khối TN được vẽ lại tại chỗ; số liệu đầu bảng thưa; hoa thị giữa trục. |
