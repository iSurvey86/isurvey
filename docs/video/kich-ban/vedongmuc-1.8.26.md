# VEDONGMUC — Vẽ đường đồng mức từ TIN (1.8.26)

## Mục tiêu
Vẽ đường đồng mức đầu ra từ mô hình địa hình đã xây lưới TIN.

## Điều kiện
- Bản vẽ có mô hình (`TAOMOHINH`) đã gắn điểm (+ đường bao nếu có) và đã `XAYMOHINH`.
- Không dùng nhầm với `GHISODM` (gán cao độ cho đường đồng mức đầu vào).

## Các bước quay
1. Mở bản vẽ có TIN (hoặc dựng nhanh trên bản sao).
2. Gõ `VEDONGMUC` (hoặc `DM` / nút Ribbon Vẽ Đường Đồng Mức).
3. Hộp thoại: bước con (vd. 0.5), bội số cái 5, màu/độ dày cái–con, làm trơn, thay đường đã vẽ → Vẽ đồng mức.
4. Zoom thấy polyline trên lớp `iSurvey_DongMuc_Con` / `iSurvey_DongMuc_Cai`.
5. Chạy lại với bước khác; giữ «Thay đường đã vẽ» để không chồng.

## Ghi chú
Số «Đường đồng mức» trên BANGIS là đường **đầu vào** (ràng buộc TIN), không đếm đường vừa vẽ.
