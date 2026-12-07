# iSurvey — Add-in AutoCAD / Civil 3D

Add-in cho AutoCAD / Civil 3D **2022–2027**: chèn tile Google Earth georeference **VN-2000** (TM-3 / TM-6), nhập và xuất **KML/KMZ**, cắt bình đồ theo biên (`CATBD`), quét cấu trúc bản vẽ (`AUTOSCAN`). Các lệnh nghiệp vụ khóa cho tới khi kích hoạt bằng Gmail + mã OTP.

**Phiên bản bundle:** `1.8.20` (`deploy/iSurvey.bundle/PackageContents.xml`)

**Đồng bộ phiên làm việc (Cursor / đa máy):** đọc [docs/phien-lam-viec/HANDOFF.md](docs/phien-lam-viec/HANDOFF.md). Quy tắc cuối phiên: [docs/phien-lam-viec/README.md](docs/phien-lam-viec/README.md). Changelog: [docs/changelog/CHANGELOG.md](docs/changelog/CHANGELOG.md).

## Yêu cầu

- Windows x64
- AutoCAD hoặc Civil 3D **2022, 2023, 2024, 2025, 2026 hoặc 2027** (64-bit). Một bundle chứa đúng DLL cho từng nhóm:
  - 2022–2024: .NET Framework 4.8, build từ API 2022 (2023 và 2024 nạp được plugin này)
  - 2025–2026: .NET 8, build từ API 2025 (2026 nạp được plugin 2025)
  - 2027: .NET 10, build riêng (không nạp DLL của 2025/2026)
- Máy build cần .NET SDK 8 và 10. API AutoCAD lấy từ gói `AutoCAD.NET` (không cần cài đủ các năm CAD để biên dịch).

## Lệnh chính

| Lệnh | Alias | Mô tả |
|------|-------|--------|
| `ISURVEY_MAP` | **IG** | Chèn basemap Google Earth (hộp thoại tỉnh / múi / loại ảnh) |
| `ISURVEY_MAP_SAT` | **SG** | Chèn Google Satellite: 1 xem lướt (AutoRefresh) hoặc 2 ghép một ảnh HD theo đường bao |
| `ISURVEY_UPDATE_GE` | **UG** | Làm mới ảnh GE theo khung nhìn hiện tại |
| `ISURVEY_DELETE_GE` | **XG** | Xóa toàn bộ tile GE (xác nhận) |
| `ISURVEY_IMPORT_KML` | **INK** | Nhập KML/KMZ vào layer `KML_IMPORT` (VN-2000), rồi phóng vừa vùng vừa nhập |
| `ISURVEY_EXPORT_KML` | **EXK**, **EG** | Xuất CAD → KML/KMZ. Thiết lập → chọn đối tượng → lưu file → mở Google Earth nếu đã chọn |
| `ISURVEY_DGN_TO_CAD` | **D2C** | Nhập nhiều file MicroStation `.dgn` (V7/V8). **Ghép thành một file .dwg:** chèn tất cả vào Model Space bản vẽ đang mở. **Rời từng file .dwg:** mỗi file một `.dwg` cùng thư mục. Batch V7: tách reference khi stage; nếu 0 đối tượng thì chèn `*-Default*.dwg` (hoặc thử lại kèm sibling). Layer giữ Level gốc hoặc thêm tiền tố (mặc định `iSurvey_`); TCVN3 ➔ Unicode và Explode Cell theo tùy chọn. Dọn linetype/layer rác luôn chạy; Zoom Extents một lần khi ghép xong. Có hộp thoại tiến trình. `UNDO` hai lần để hoàn tác (hậu xử lý + DGNIMPORT) |
| `ISURVEY_CAD_TO_DGN` | **C2D** | Xuất CAD ➔ MicroStation DGN V8/V7: phạm vi (toàn bộ / đối tượng đang chọn); Tùy chọn bổ sung thu gọn (phiên bản, Purge, ghi đè); seed VN-2000 tự lấy từ bộ cài |
| `ISURVEY_TAB_TO_CAD` | **T2C** | Nhập MapInfo TAB: tô đặc đúng màu MapInfo, layer theo MDSD, nhãn tại điểm trong thửa |
| `CATBD` | **CBD** | Cắt bình đồ theo đường biên (giữ Z, không dùng TRIM) |
| `AUTOSCAN` | **SCN** | Quét cấu trúc bản vẽ, xuất `CAD_AutoScan_Report.txt` |
| `ISURVEY_LOGIN` | **LGI** | Đăng nhập / kích hoạt (Gmail + OTP 6 số) |
| `ISURVEY_ABOUT` | **ABT** | Thông tin tài khoản và giấy phép trên máy (hình thức trực tuyến ghi Network; không ghi chú tự xác minh 24 giờ) |
| `ISURVEY_HDSD` | **HD** | Mở hướng dẫn iSurvey trên web. Không cần đăng nhập |
| `ISURVEY_LOGOUT` | **LGO** | Đăng xuất / đổi máy (trả suất thiết bị nếu đang trực tuyến) |
| `ISURVEY_UPDATE` | **UPD** | Kiểm tra cập nhật thủ công. Từ **1.8.19**: mỗi lần mở Civil cũng tự kiểm tra nền; có bản mới thì hiện cùng hộp (đã mới nhất / mất mạng thì im lặng). Tải gói → đóng Civil như bấm nút đóng → cài → mở lại |
| `ISURVEY_GENOTP` |  | In mã kích hoạt trong ngày (chỉ máy Admin có `AdminSecret`) |
| `ISURVEY_UAV_CLIP` | **UAVCLIP** | Clip biên ảnh UAV (polyline hoặc Auto-Clip nền trắng/đen). Ảnh sơ họa cùng file được siết theo biên mới; reload ảnh không chép biên cắt |
| `ISURVEY_NUMBER_VERTICES` | **GOC** | Đánh số góc tuyến (chữ G né tim); xuất `MoTaTuyen-….txt` UTF-8 (mô tả đoạn, góc °′″, placeholder điền tay) |
| `STT` | **STT** | Đánh số thứ tự tại từng điểm click (nút «Đánh Số Thứ Tự»). Tiền tố + số + hậu tố, vòng tròn và wipeout trên layer `iSurvey_STT`. Esc hoặc chuột phải để dừng |
| `NHAPDIEM` | **ND** | Nhập điểm đo từ CSV/TXT. Bảng giữ X Bắc (7 chữ số) và Y Đông (6 chữ số). Khi vẽ, CAD nhận Đông trên trục X và Bắc trên trục Y. Dấu điểm trên `iSurvey_DiemDo`, tên trên `iSurvey_DiemDo_Ten`, cao độ trên `iSurvey_DiemDo_CaoDo`. Kiểu điểm và cỡ điểm (%) lấy từ hộp thoại. Tạo xong thì phóng vừa vùng điểm |
| `XUATDIEM` | **XD** | Xuất điểm, block hoặc chữ. CSV dùng dấu phân cách danh sách của Windows. TXT dùng tab. Thập phân luôn là dấu chấm. Chữ đọc được thành số thì thành cao độ và để trống tên. Tên xếp từ số nhỏ đến lớn, rồi A–Z |
| `ISURVEY_ROUTE_NEW` | **TAOTUYEN** | Tạo tuyến: tên, lý trình gốc, mô hình bám (mặc định mô hình vừa tạo); chọn polyline rồi chọn điểm đầu gần một đầu mút |
| `ISURVEY_ROUTE_STATIONS` | **PHATSINHCOC** | Phát sinh cọc vuông góc tuyến; Z từ TIN (`TinElevationIndex`); chữ vuông góc; luôn có cọc tại đỉnh; layer `isurvey_Coctuyen` |
| `ISURVEY_STATION_STYLE` | **THIETLAPCOC** | Thiết lập chiều dài cọc, cao chữ, khoảng cách chữ; để trống/0: cao chữ 2,5 mm giấy @ 1:1000 (không theo zoom); offset > 50 m bị bỏ; tùy chọn theo độ rộng polyline |
| `ISURVEY_STATION_ADD` | **THEMCOC** | Thêm một cọc tại điểm pick trên bình đồ gần tim, hoặc trên khung MCD |
| `ISURVEY_STATION_REMOVE` | **XOACOC** | Xóa cọc: hỏi `[Chon/Tatca]`. Chon: chọn từng cọc trên bình đồ hoặc MCD. Tatca: xóa toàn bộ cọc của một tuyến |
| `ISURVEY_STATION_LIST` | **BANGCOC** | Bảng danh sách cọc: zoom, xóa, thêm |
| `ISURVEY_ROUTE_REVERSE` | **DAODAUTUYEN** | Đảo đầu tuyến (xóa cọc cũ; phát sinh lại). Dùng được cả sau khi đã vẽ MCD |
| `ISURVEY_ROUTE_REMOVE` | **XOATUYEN** | Xóa tuyến (cọc + MCD gắn + polyline tim + bản ghi). ERASE polyline tim cũng tự gỡ mục Tuyến |
| `ISURVEY_RIBBON` | **MENUISURVEY** | Dựng lại tab Ribbon iSurvey |
| `ISURVEY_STRIP_MAP` | **DUOITUYEN** | Duỗi thẳng dải bản đồ dọc tuyến: chọn tim + điểm đầu + hành lang + điểm chèn; sau duỗi vẽ polyline nét đứt tim (ConstantWidth khoảng 0.2–0.5). Ảnh gốc đã cắt thì dải nằm trong biên đó. Bảng góc / mô tả tuyến chuyển sang **GOC** |
| `ISURVEY_KHUNG` | **KHUNG** | Chèn **khung bản đồ** chuẩn TCVN 7285:2003 (ISO 5457) khổ A0–A4, tỷ lệ 1/200…1/5000: khung tên (ô DỰ ÁN mặc định «Đường dây và TBA 110KV KCN Minh Châu», logo EVN NPC vector), lưới tọa độ theo tọa độ CAD, mũi tên Bắc, thước tỷ lệ. Xoay: không / góc / theo tuyến |
| `ISURVEY_KHUNG_BV` | **KHUNGBV** | Chèn **khung bản vẽ kỹ thuật** (cùng khung tên, không lưới tọa độ). Mẫu: `Contents\Templates\KhungBanDo_Chuan.dwg`; ghi đè bằng `%AppData%\iSurvey\KhungBanDo.dwg` |
| `ISURVEY_LOGO` | **ANLOGO** | Ẩn hoặc hiện một logo trên khung tên. Gõ `1` logo chủ đầu tư, `2` logo đơn vị thiết kế. `ANLOGO1` và `ANLOGO2` chọn thẳng, không hỏi |
| `ISURVEY_LOGO_REPLACE` | **THAYLOGO** | Thay logo EVN bằng ảnh (chủ đầu tư hoặc đơn vị thiết kế); gõ `K` để khôi phục |
| `ISURVEY_ROUTE_SHEETS` | **RAIKHUNG** | Rải khung in dọc tuyến (nút Ribbon «Rải Khung Theo Tuyến»): một layout lưới khung + viewport xoay. Chữ trong vùng tờ đọc ngang trên layout, góc và cao chữ bên Model không đổi. Hộp thoại hai cột: bố cục in bên trái, 25 ô khung tên bên phải. Cuối hộp thoại: Tải file mẫu, Xuất file, Nhập file. Excel ba cột STT, Tiêu đề, Nội dung. Không in PDF ở bước này. Logo đã chèn được nhớ trong file. Nhấp đúp khung để sửa thông tin |
| `ISURVEY_PALETTE` | **BANGIS** | Mở hoặc đóng bảng dữ liệu neo bên trái. Bốn tab: Khảo sát, Khung in, UAV, Bản đồ. Chỉ dòng đang chọn in đậm. Chuột phải trên từng mục chỉ hiện lệnh của mục đó |
| `ISURVEY_TERRAIN_NEW` | **TAOMOHINH** | Tạo mô hình địa hình: tên và lớp lưới (hộp hẹp). Chưa có tam giác. Sau tạo, BANGIS tự mở |
| `ISURVEY_TERRAIN_ADD` | **THEMMOHINH** | Gắn điểm (Point, block, chữ số; Điểm/Block + chữ cao độ cạnh; đường nối điểm nếu bật), đứt gãy, đường đồng mức hoặc đường bao vào mô hình. Đồng mức thiếu Elevation/Z → cảnh báo |
| `ISURVEY_CONTOUR_ELEV` | **GHISODM** | Ghi Số Đồng Mức: hộp thoại Chữ / Số cố định / Click tuần tự; ghi `Elevation` (DXF 38); Magenta; nhãn `iSurvey_NhanDDM` |
| `ISURVEY_CONTOUR_DRAW` | **VEDONGMUC** (`DM`) | Vẽ đường đồng mức đầu ra từ TIN: bước con/cái, màu, độ dày nét, làm trơn, thay đường đã vẽ; lớp `iSurvey_DongMuc_Con` / `_Cai` |
| `ISURVEY_TERRAIN_BUILD` | **XAYMOHINH** | Dựng lưới TIN (tiến trình thân thiện + Thành công; NOD không Mesh). Có đường bao: điểm trong bao; tam giác phải có ba đỉnh, tâm và giữa ba cạnh trong bao |
| `ISURVEY_TERRAIN_DETACH` | **GOMOHINH** | Gỡ đối tượng đã chọn khỏi mô hình. Đối tượng trên bản vẽ vẫn giữ. Lưới bị xóa, cần xây dựng lại |
| `ISURVEY_TERRAIN_CLEAR` | **XOATHANHPHAN** | Xóa toàn bộ điểm, đứt gãy, đồng mức hoặc đường bao khỏi mô hình. Có hộp xác nhận. Đối tượng CAD vẫn giữ |
| `ISURVEY_TERRAIN_REMOVE` | **XOAMO** | Xóa cả mô hình (Face TIN + bản ghi). Điểm/đứt gãy/đồng mức/bao trên bản vẽ vẫn giữ. Tuyến gắn mô hình bị gỡ gắn |
| `ISURVEY_TERRAIN_TOGGLE` | **ANTIN** | Ẩn hoặc hiện lưới của mô hình |
| `ISURVEY_TERRAIN_Z` | **TRACAOD** | Tra cao độ trên lưới: chọn nhiều vị trí, hiện Z trên dòng lệnh và chữ đỏ tạm trên bản vẽ; Enter để xong |
| `ISURVEY_PROFILE_REMOVE` | **XOAMCD** | Xóa mặt cắt dọc (hình vẽ + mục Trắc dọc). ERASE toàn bộ hình MCD cũng tự gỡ bản ghi |
| `ISURVEY_PROFILE_DRAW` | **VEMCD** | Vẽ mặt cắt dọc trên Model: hộp 2 cột Zero-Clutter — trái tỷ lệ V\|H + Cao độ Min\|Cách đầu bảng, checkbox, CTA 2×2; phải mẫu bảng (STT/Nội dung/Cao chữ/Cao hàng, không Layer trên lưới). Z luôn 20 m; chữ thước/MSS=12; luôn MSS + đầu bảng + thước trái; ByLayer. **Cách đầu bảng** = khoảng ngang thước→đất. KC 100m / khoảng néo / hướng ADS / chữ thập. Batch nhiều tuyến `Y_min−50`. Mỗi lần vẽ chỉ điểm chèn; vẽ lại xóa bản cũ. Layer `iSurvey_TD_*` từ mẫu. `RAIMCD` chỉ rải khung in. Zero-Clutter đóng gói **1.8.18** (có từ 1.8.17) |
| `ISURVEY_CROSSSECTION_DRAW` | **VEMCN** | Vẽ mặt cắt ngang tự nhiên trên Model: ± trái/phải, bước mẫu, H/V, MSS (ô lưới cố định như VEMCD); bố trí Số cột×Số hàng. Mỗi ô: hoa thị giữa trục (ADS) + cọc/Km trên; đất + thước Z; đầu bảng số liệu thưa. Lưu NOD + handle. Layer `iSurvey_TN_*`. **1.8.27** |
| `ISURVEY_CROSSSECTION_UPDATE` | **SUATN** | Sửa / cập nhật bản TN đã lưu (xóa handle cũ → vẽ lại cùng điểm chèn; tùy chọn đổi vị trí). **1.8.27** |
| `ISURVEY_CROSSSECTION_REMOVE` | **XOATN** | Xóa bản TN (hình vẽ + mục NOD). **1.8.27** |
| `ISURVEY_PROFILE_SHEETS` | **RAIMCD** | Rải khung mặt cắt dọc đã vẽ: chọn góc dưới-trái hàng cuối. Tỷ lệ `1/500; 1/5000` (hoặc `1/200; 1/2000`), không tăng khổ chỉ vì mặt cắt cao. Cửa sổ là ô bản đồ của khối khung: A3 là 340 × 277 mm, mép phải dừng đúng vạch khung tên. Đoạn cao hơn khung được thêm tờ phía trên, cùng tỷ lệ; tờ dưới ghim dòng đã chọn ở đáy ô. Layout `MatCat_Doc`. Cuối hộp thoại: Tải file mẫu, Xuất file, Nhập file. Model không bị xóa |
| `ISURVEY_ROUTE_PLOT` | **INTUYEN** | In layout `BanDo_Tuyen` hoặc `MatCat_Doc` đã rải. Hộp thoại: In màu (`acad.ctb`) hoặc In đen trắng (`monochrome.ctb`), chèn chữ ký DWG theo chức danh đã ghi trên khung, đóng mộc đỏ PNG. Chữ ký và mộc chỉ trên PDF. Rồi hỏi `1` khung đang chọn, `2` tất cả. Không dựng trang mới. In xong có nút Mở thư mục |
| `ISURVEY_FIT_TITLE` | **CODAN** | Co ô chủ đầu tư và đại diện chủ đầu tư về một dòng. Ô tên bản vẽ vẫn xuống dòng trong khung |
| `ISURVEY_AI_ASSIST` | **AIA** | Trợ lý AI điều khiển Civil/CAD bằng Command Line (**chỉ Admin**, thử nghiệm). Xem [docs/Huong_dan_Tro_ly_AI.md](docs/Huong_dan_Tro_ly_AI.md) |

Chuỗi khảo sát: mô hình → tuyến → cọc → **VEMCD** / **VEMCN** → RAIMCD. Báo cáo: [docs/Bao_cao_phan_tich_module_ve_mat_cat_doc_iSurvey.docx](docs/Bao_cao_phan_tich_module_ve_mat_cat_doc_iSurvey.docx).

Catalog đầy đủ: [docs/Danh_sach_lenh_iSurvey.xlsx](docs/Danh_sach_lenh_iSurvey.xlsx). Video hướng dẫn theo phiên bản: [docs/video/QUY_TRINH.md](docs/video/QUY_TRINH.md), sổ [docs/video/CATALOG.md](docs/video/CATALOG.md). Supabase: [docs/Huong_dan_Supabase.md](docs/Huong_dan_Supabase.md). Phát hành Setup/update: [docs/Huong_dan_Phat_hanh.md](docs/Huong_dan_Phat_hanh.md). Admin nhật ký (ksnpsc): [docs/Huong_dan_Admin_ksnpsc.md](docs/Huong_dan_Admin_ksnpsc.md).

## Biên dịch

```powershell
cd D:\AIProject\isurvey
dotnet build iSurvey.sln -c Release
```

Lệnh trên build cả ba bản. File đầu ra:

`bin\Release\net48\iSurvey.dll` (2022–2024), `bin\Release\net8.0-windows\iSurvey.dll` (2025–2026), `bin\Release\net10.0-windows\iSurvey.dll` (2027)

(kèm `Data\isurvey_vn2000_tm3.json`, `Data\isurvey_map_sources.json` và các dependency ProjNet)

## Cài tự nạp (khuyên dùng — không cần NETLOAD)

### Bước 1: Tạo bundle

```powershell
cd D:\AIProject\isurvey
.\deploy\build-bundle.ps1
```

Kết quả: `deploy\output\iSurvey.bundle\`

> **Lưu ý:** Nếu Civil 3D đang mở và đã NETLOAD `iSurvey.dll`, build Release có thể báo lỗi copy file bị khóa. Script `build-bundle.ps1` vẫn đóng gói được từ `obj\Release` — hoặc thoát Civil 3D rồi build lại.

### Bước 2: Cài vào Civil 3D (một lần)

**Cách A — script tự cài (khuyên dùng, tự thêm Trusted Location):**

```powershell
.\deploy\build-bundle.ps1 -Install
```

Script sẽ copy bundle vào `%AppData%\Autodesk\ApplicationPlugins\` và ghi **TRUSTEDPATHS** vào registry — Civil 3D 2026 **không hỏi xác nhận DLL** nữa.

**Cách A2 — cài cho tất cả user (cần quyền Admin):**

```powershell
.\deploy\build-bundle.ps1 -Install -InstallAllUsers
```

Copy vào `C:\Program Files\Autodesk\ApplicationPlugins\` — thư mục này AutoCAD 2026 tin cậy mặc định.

**Cách B — copy tay (mang USB sang máy cơ quan):**

Copy cả thư mục `iSurvey.bundle` vào `%AppData%\Autodesk\ApplicationPlugins\`, rồi chạy thêm:

```powershell
.\deploy\Set-iSurveyTrustedPath.ps1
```

### Hộp thoại "Unsigned Executable File"

Từ **AutoCAD 2026**, `%AppData%\ApplicationPlugins` **không còn được tin cậy mặc định** (Autodesk siết bảo mật). Lần đầu bạn bấm **Always Load** vẫn chạy được, nhưng mỗi máy nên:

1. Chạy `Set-iSurveyTrustedPath.ps1` (hoặc `build-bundle.ps1 -Install`), **hoặc**
2. Vào **OPTIONS → Files → Trusted Locations** → thêm:
   `%AppData%\Autodesk\ApplicationPlugins\iSurvey.bundle\Contents\Win64\...`

Sau đó **mở lại** Civil 3D.

### Bước 3: Mở AutoCAD hoặc Civil 3D (2022–2027)

Tab **iSurvey** xuất hiện tự động. Gõ **IG** / **ISURVEY_MAP** hoặc bấm ribbon tương ứng.

### Cập nhật bản mới

1. **Thoát** Civil 3D
2. Chạy lại `.\deploy\build-bundle.ps1 -Install` (hoặc thay cả thư mục `ApplicationPlugins\iSurvey.bundle`)
3. Mở lại Civil 3D

> Bundle hỗ trợ **AutoCAD / Civil 3D 2022–2027**. CAD tự chọn DLL trong `Contents\Win64\2023` (cho 2022–2024), `2025` hoặc `2027` theo phiên bản.

Tab **iSurvey** có 6 panel: Bản đồ, Khung & Cắt Bình Đồ, Biên tập Địa hình, Tuyến & Cột Điện, Hồ sơ & QA/QC, Tài khoản & Hệ thống. Năm panel đầu chỉ bật sau khi kích hoạt. Nút chưa có lệnh in thông báo đang cập nhật trên dòng lệnh.

Kích hoạt: **LGI** → Gmail → **Gửi mã** → nhập 6 số. Giấy phép lưu tại `%AppData%\iSurvey\license.dat` và gắn với máy này; máy khác phải kích hoạt lại (tối đa 2 máy mỗi Gmail).

---

## Nạp thủ công (NETLOAD — dự phòng)

1. Mở AutoCAD / Civil 3D.
2. Gõ lệnh **NETLOAD**.
3. Chọn `iSurvey.dll` đúng năm: `bin\Release\net48\` (2022–2024), `net8.0-windows\` (2025–2026), `net10.0-windows\` (2027).
4. Tab **iSurvey** → **Nhập File KML/KMZ**, hoặc gõ **INK** / **IG**.
5. Hộp thoại: chọn **Tỉnh** → **Múi 3°/6°** → **Loại ảnh** → **Áp dụng**.

**Xóa ảnh:** **XG** / **ISURVEY_DELETE_GE** → xác nhận → xóa toàn bộ tile iSurvey.

**Nhập KML/KMZ:** **INK** → chọn file → hộp thoại **Chọn kinh tuyến trục** → vẽ layer `KML_IMPORT` → phóng vừa vùng vừa nhập. Lọc đỉnh Douglas-Peucker tắt mặc định.

**Xuất Google Earth:** **EXK** hoặc **EG** → thiết lập tỉnh / múi / phạm vi → chọn đối tượng (nếu không xuất cả bản vẽ) → lưu file → mở Google Earth nếu đã tick.

**Cắt bình đồ:** **CBD** / **CATBD** → chọn đường biên khép kín → quét vùng cần cắt. Một lần `UNDO` hoàn tác cả lần cắt.

**Quét cấu trúc:** **SCN** / **AUTOSCAN** → quét vùng → lưu `.txt` → Notepad mở file.

## Cài đặt được nhớ

- Bản vẽ đã lưu: file `.isurvey.json` cùng thư mục với bản vẽ
- Bản vẽ chưa lưu: `%AppData%\iSurvey\settings.json`
- Gồm tỉnh, kinh tuyến, **múi (3/6)**, loại basemap, clip biên.

## Lưu ý

- Chỉ hỗ trợ Model Space (`TILEMODE=1` hoặc `MSPACE=1` trong viewport Layout).
- Mỗi tile Google 256×256 = một `RasterImage`, cache tại `%LocalAppData%\iSurvey\tiles\`.
- **ChooseZoom** theo kích thước màn hình; tự hạ zoom đến ≤ **128 tile**.
- **AutoRefresh** khi pan/zoom (chế độ xem lướt).
- **Ảnh HD** (`ISURVEY_MAP_SAT` chọn 2): một JPEG ghép từ ô 512×512 (`scale=2`), zoom 18/19/20, tối đa 400 ô, clip theo đường bao. Không bị AutoRefresh thay. File nằm ở `%LocalAppData%\iSurvey\mosaic\`.
- **Clip đường bao:** popup → *Theo đường bao* → chọn Polyline đóng.
- **TM-6:** kinh tuyến trục snap **105 / 111 / 117** theo Thông tư 973/2001/TT-TCĐC (cùng TOWGS84 với TM-3).
- **Export KML:** màu CAD 1:1; không Dim / layer ẩn; block = điểm insert.
- **Layout / in ấn:** phủ đủ vùng cần in ở Model rồi mới sang Layout.
- **Xóa GE:** xác nhận Yes/No → xóa toàn bộ tile iSurvey.

## Phát triển — reload DLL không cần tắt Civil 3D

**Civil 3D / AutoCAD không có lệnh `NETUNLOAD`.** Đây là giới hạn của .NET (assembly đã nạp không thể gỡ khỏi AppDomain mặc định), không phải riêng bản 2026. Vì vậy `NETLOAD` lại cùng file `iSurvey.dll` **không** cập nhật code mới — phải thoát app hoặc dùng công cụ hot-reload.

### Cách nhanh nhất: DevReload (khuyên dùng khi dev)

[DevReload](https://github.com/shtirlitsDva/DevReload) dùng `AssemblyLoadContext` để gỡ/nạp lại plugin trong cùng phiên Civil 3D.

1. Cài DevReload vào Civil 3D (một lần):
   - Clone repo, build bundle Release, copy `DevReload.bundle` vào  
     `%APPDATA%\Autodesk\ApplicationPlugins\`
   - Hoặc `NETLOAD` → chọn `DevReload.dll`
2. Trong Civil 3D gõ **DEVRELOAD** → **+ Add Plugin** → chọn `D:\AIProject\isurvey\iSurvey.csproj`
3. Prefix gợi ý: `ISURVEY` → lệnh **ISURVEYDEV** (build + reload), **ISURVEYLOAD**, **ISURVEYUNLOAD**
4. Sửa code → `dotnet build -c Debug` hoặc gõ **ISURVEYDEV** → test ngay, **không tắt Civil 3D**

Build **Debug** của iSurvey đã bật cờ `DEVRELOAD` (dùng `NoCommands` thay vì tự đăng ký lệnh). Build **Release** giữ cách nạp thường qua `NETLOAD` / bundle.

### Nếu chưa cài DevReload

| Tình huống | Cách xử lý |
|------------|------------|
| Build báo không copy được DLL (file bị khóa) | DLL vẫn có tại `obj\Release\net8.0-windows\` hoặc `net10.0-windows\` nhưng **không reload được** trong phiên hiện tại |
| Cần test bản mới | Thoát Civil 3D → build → mở lại → `NETLOAD` |
| Sửa nhỏ, đang debug VS | Attach debugger vào `acad.exe`, bật **Edit and Continue** |

### Mẹo giảm thời gian chờ khi phải restart

- Lưu bản vẽ (`QSAVE`) trước khi thoát — mở lại nhanh hơn
- Pin shortcut Civil 3D với `/nologo` nếu không cần splash screen
- Chỉ restart khi thật sự cần test DLL mới; giữ một phiên dev riêng với DevReload
