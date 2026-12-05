# 2026-12-05 — VEDONGMUC, C2D UI, XOAMO/XOATUYEN/XOAMCD (sau 1.8.26, chưa bump)

Máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Gói UPD vẫn 1.8.26.

## Đã làm

### Đường đồng mức đầu ra
- Lệnh `VEDONGMUC` / `ISURVEY_CONTOUR_DRAW` / `DM` (Ribbon «Vẽ Đường Đồng Mức»).
- Marching Triangles → nối chuỗi → Chaikin; lớp cái/con; màu + độ dày nét; thay đường cũ.
- Palette: chuột phải mô hình → Vẽ đường đồng mức. `TAOMOHINH`/`TAOTUYEN` tự mở BANGIS.
- File thử: `D:\AIPoject\test\solieudo\dongmuc1.dwg` (Z ~0.4–2.9 m → bước 0.5 hợp lý).

### C2D
- Hộp xuất: phạm vi chính; Tùy chọn bổ sung thu gọn (V8/V7, Purge, ghi đè); bỏ ghi chú Seed.
- Sửa NRE khi Checked lúc InitializeComponent.

### Xóa / tự dọn
- `XOAMO`, `XOATUYEN`, `XOAMCD`; ERASE polyline tim / hình MCD tự gỡ BANGIS.

### Docs
- README, CHANGELOG (chưa phát hành), catalog Excel, kịch bản video Chưa quay.
- HDSD ksnpsc: `05-bien-tap-dia-hinh.md`, `02-ban-do.md` (C2D), `08-tai-khoan.md`, `09-tinh-nang-moi.md` + ảnh `ve-dong-muc.png`, `xuat-dgn.png`.

## File chính

| Vai trò | Đường dẫn |
|---|---|
| Vẽ đồng mức | `src/Modules/Terrain/ContourDrawService.cs`, `ContourDrawWindow.*`, `TerrainModule.cs` |
| C2D | `src/Dgn/DgnExportWindow.*` |
| Xóa / BANGIS | `TerrainService`, `RouteService`, `Profile*`, `SurveyPaletteManager` |
| HDSD | `../ksnpsc/docs/hdsd/isurvey/*`, `public/hdsd/isurvey/*` |

## Việc tiếp

- [ ] Thử VEDONGMUC trên bản đã XAYMOHINH (dongmuc1), lưu DWG.
- [ ] Bump / phát hành khi được yêu cầu.
- [ ] Quay video VEDONGMUC / C2D khi được yêu cầu.
