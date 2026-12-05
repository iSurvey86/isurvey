# Vẽ đường đồng mức đầu ra từ TIN

**Ngày:** 2026-12-05  
**File thử:** `D:\AIPoject\test\solieudo\dongmuc1.dwg` (bản sao inspect)  
**Trạng thái:** đã có lệnh `VEDONGMUC` / `ISURVEY_CONTOUR_DRAW` / `DM` (2026-12-05).

## 1. Số liệu `dongmuc1`

| Thành phần | Số lượng (Model Space) |
|---|---|
| Text cao độ | ~7 962 |
| Block (điểm) | ~7 946 |
| Polyline | 1 (đường bao đỏ, dạng chữ L) |
| 3D Face / TIN iSurvey | 0 (chưa xây mô hình) |

Mẫu 2 000 chữ số: **Z ≈ 0.41 … 2.9 m** (trung bình ~1.4 m) — địa hình **rất bằng**.  
→ Với khoảng cao 1 m chỉ còn vài mức (1 m, 2 m); muốn «dày» như bản đồ đồi phải hạ bước (0.5 m / 0.25 m) hoặc chấp nhận đường thưa + điểm ghi chú.

Người dùng xác nhận lần này: **cả khu trong bao đều vẽ đồng mức** (không khoanh ẩn nhà/vật cản ở phiên 1).

## 2. Nguyên tắc (đã thống nhất với nghiệp vụ)

1. Đồng mức **đầu ra** cắt từ **TIN mặt đất**, không nối thẳng đám điểm / không Grid-IDW.
2. Phạm vi vẽ = phạm vi TIN (có đường bao thì cắt theo bao).  
3. «Xuyên nhà» trên bản đồ quốc gia = đường mức **ground** chồng ký hiệu nhà — khác LiDAR DSM bám mái.
4. Phiên 1: không làm vùng Hide; giả định số liệu đã là mặt đất.

## 2b. Đối chiếu Civil 3D & ADS (học tư duy)

| Phần mềm | Cách làm | Tham số chính |
|---|---|---|
| **Civil 3D** | Đồng mức là **hiển thị** của Surface Style (không phải lệnh vẽ polyline độc lập mặc định). Tab Contours: Minor/Major interval, Base elevation, Smooth Contours. Tab Display: màu / layer / lineweight riêng Major vs Minor. | Interval + màu cái/con + smooth |
| **ADS Civil** | Sau xây DTM: lệnh **Vẽ đường đồng mức**; tùy chọn `TuCapNhatDuongDongMuc` vẽ lại khi rebuild. Tách đồng mức đầu vào / đầu ra. | Vẽ từ TIN đã build |
| **iSurvey** | Lệnh `VEDONGMUC`: cắt TIN → polyline thật trên layer cái/con; tùy chọn thay đường cũ; chọn màu cái/con; làm trơn Chaikin. | Giống Civil về interval/màu/smooth, giống ADS về «vẽ ra entity» |

## 3. Phương pháp iSurvey (tái sử dụng TIN hiện có)

```
Text/Block (+ bao) → THEMMOHINH / hoặc dựng TIN tạm
        → XAYMOHINH (Face + NOD)
        → VEDONGMUC (Marching Triangles → nối chuỗi → Chaikin tùy chọn)
        → LWPOLYLINE Elevation = Z mức, layer Cái / Con
```

- **Marching Triangles** trên từng `TinTriangle` (đọc Face theo modelId hoặc Mesh).
- **Stitch** đoạn cùng mức bằng hash tọa độ đầu mút.
- **Đồng mức cái / con:** mặc định 5 bước con = 1 cái (chuẩn VN).
- **Chaikin** 1–2 vòng, clamp lệch; tắt làm trơn tại đỉnh breakline (khi có).
- **Không** dùng Spline.

## 4. Lệnh & UI đề xuất

| Mục | Đề xuất |
|---|---|
| Alias | `VEDONGMUC` (+ gắn lại `DM` / nút Ribbon «Vẽ Đường Đồng Mức» đang trỏ stub `ISURVEY_UAV_CONTOUR`) |
| Tên dài | `ISURVEY_CONTOUR_DRAW` |
| Nguồn | (A) mô hình đã build — khuyến nghị với `dongmuc1`; (B) chọn Text/điểm (+ bao) dựng TIN tạm — luồng nhanh |
| Tham số hộp | Bước con (m); bội số cái (mặc định 5); làm trơn; ghi số trên cái (phiên 2); lớp cái/con |
| Mặc định thử `dongmuc1` | Bước con **0.5 m** (hoặc 0.25 nếu muốn dày hơn); cái mỗi **5** bước; làm trơn bật |

## 5. Luồng thử trên `dongmuc1`

1. Bản sao DWG (không ghi đè file gốc).  
2. `TAOMOHINH` → `THEMMOHINH` điểm (Text/Block) + đường bao đỏ → `XAYMOHINH`.  
3. `VEDONGMUC` chọn mô hình, bước 0.5 → kiểm tra đường trong bao, Elevation đúng mức.  
4. So với kỳ vọng: vùng Z 0.4–2.9 chỉ có vài mức; không kỳ vọng dày như đồi 90 m.

## 6. Phạm vi phiên

- **Phiên 1:** hộp thoại + cắt TIN + nối + Chaikin + layer cái/con; gắn Ribbon/`DM`.  
- **Phiên 2:** ghi số trên đường cái; xóa/vẽ lại đồng mức cũ của mô hình; (sau) vùng ẩn nếu cần.

## 7. Việc chưa làm trong phiên 1

- Lọc LiDAR / Hide nhà tự động.  
- Tự chọn khoảng cao theo tỷ lệ bản đồ.  
- Đồng mức dưới mặt nước.
