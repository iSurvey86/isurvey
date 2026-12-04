# 2026-12-04 — Tuyến, cọc, MCD: đổi tên XOACOC, đồng bộ đổi tuyến, ghi nhớ việc sau

Máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Gói UPD đang là 1.8.26. Các thay đổi ghi là «sau 1.8.26».

## Đã làm

- **Đặt tên lệnh cọc:** `XOACOC` hỏi `[Chon/Tatca]`. Chon: chọn từng cọc trên bình đồ hoặc MCD. Tatca: xóa hết cọc của tuyến. Bỏ `XOACOC1` và `ISURVEY_ROUTE_CLEAR_STATIONS`. `THEMCOC` đổi tên dài thành `ISURVEY_STATION_ADD`.
- **Palette:** «Xóa một cọc...» gọi chế độ chọn từng cọc; «Xóa hết cọc» gọi Tatca, không hỏi lại.
- **Đổi tuyến (giai đoạn 1–2):** cọc thêm tay được chiếu lại lên tuyến mới; cọc lệch quá 5 m thì bỏ. Cọc bị Delete/ERASE được dọn khỏi tuyến; MCD vẽ lại.
- **Kiểm thử trên Civil 3D 2026 (bản sao test, chưa lưu):** `XOACOC` hiện hộp Chon/Tatca; Enter vào chọn cọc; Enter thoát báo «Đã hủy xóa cọc»; `Tatca` chọn tuyến rồi báo «Đã xóa 160 cọc của Tuyến 1»; `THEMCOC` vào đúng lời nhắc.
- **Tài liệu:** catalog Excel, `docs/video/CATALOG.md`, kịch bản `xoacoc-sau-1.8.26`, README gốc, CHANGELOG (mục «Chưa phát hành»), HANDOFF.
- **Tư vấn (chưa code):** trắc ngang (cần chốt 3 quyết định); vẽ đường đồng mức từ TIN (phương pháp Marching Triangles + Chaikin, 1–2 phiên).

## File chính

| Vai trò | Đường dẫn |
|---|---|
| Lệnh cọc | `src/Modules/Tuyen/RouteModule.cs`, `RouteContext.cs`, `RouteService.cs` |
| Palette | `src/UI/Palette/PaletteCommands.cs`, `PaletteViewModel.cs` |
| Đồng bộ đổi tuyến | `src/Modules/Tuyen/RouteDynamicUpdater.cs` (mới), `src/Modules/Profile/*` |
| Đăng ký lệnh | `deploy/iSurvey.bundle/PackageContents.xml` |
| Tên lệnh cho nhật ký | `src/Auth/ActivityPhrases.cs` |

## Việc tiếp

- [ ] Thử trên Civil: chọn cọc trên MCD và xóa bằng phím Delete.
- [ ] Thử trên Civil: cọc thêm tay còn sau khi kéo tuyến.
- [ ] Giai đoạn 3 MCD (đã hoãn): kéo đường đất ghi Z ngược về tuyến.
- [ ] Trắc ngang (đã ghi nhớ, chưa triển khai).
- [ ] Vẽ đường đồng mức từ TIN (đã tư vấn, chưa triển khai).
- [ ] Bump phiên bản khi được yêu cầu.
