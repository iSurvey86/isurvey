# HANDOFF — Phiên làm việc (mới nhất ở trên)

> **Máy khác:** `git pull` → đọc block **đầu tiên** dưới đây → tiếp tục chat.  
> **Cuối phiên:** `làm cuối phiên đầy đủ` (= HANDOFF → file ngày → bump khi có thay đổi sản phẩm → docs → catalog lệnh → changelog → kịch bản video nếu lệnh đã đổi → commit + push). Chi tiết: [README](./README.md).

---

## 2026-12-07 — SUATN / XOATN / VEMCN hoàn thiện (1.8.27)

**Máy / ngữ cảnh:** Cursor — máy văn phòng. Cuối phiên đầy đủ. **Bump 1.8.27.**

### Đã làm

- **VEMCN**: đầu bảng số liệu thưa; hoa thị ADS (`tim.dwg`); MSS cố định ô như VEMCD (không tự viết lại MSS); UI gọn.
- **SUATN** / **XOATN**: sửa / xóa bản TN; NOD + handle; Ribbon/Menu/Palette.
- Sửa nhân đôi đầu bảng / Km khi SUATN; đất vẽ lại đúng.
- Docs: README, CHANGELOG `## 1.8.27`, catalog Excel, kịch bản video `vemcn|suatn|xoatn-1.8.27` (Chưa quay).

### Việc tiếp

- [ ] `publish-release` khi cần đẩy UPD lên máy chủ.
- [ ] Quay video VEMCN / SUATN / XOATN khi được yêu cầu «làm video».
- [ ] Thử VEDONGMUC trên dongmuc1 đã XAYMOHINH và Save.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.27: VEMCN/SUATN/XOATN (TN + NOD/handle, hoa thị ADS, MSS cố định ô). Tiếp: publish-release khi cần, hoặc làm video / thử VEDONGMUC.
```

Lưu trữ ngày: [2026-12-07-suatn-tn.md](./2026-12-07-suatn-tn.md).

---

## 2026-12-07 — VEMCN mặt cắt ngang tự nhiên (sau 1.8.26, chưa bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, AutoCAD 2023 (DWG test Temp). Cuối phiên đầy đủ. **Không bump.** Gói UPD vẫn 1.8.26.

### Đã làm

- **VEMCN** / `ISURVEY_CROSSSECTION_DRAW`: mặt cắt ngang tự nhiên trên Model. Lấy mẫu vuông góc tim từ TIN; hộp ±25 / bước / H·V 100 / MSS tự gợi ý; lưới 1×1·2×2·4×4.
- Bố cục mỗi ô: cọc/Km + hoa thị trên; đất + thước Z giữa; đầu bảng dưới (mặc định cao độ 70 / khoảng cách lẻ 50, chữ 12; thêm·bớt·cao hàng giống VEMCD). Đệm ô 50×40.
- Layer `iSurvey_TN_*`. Sửa `CommandClass` + JSON `Datum=NaN`. Đã thử hộp và vẽ trên `dongmuc3D_test_vedongmuc.dwg`.
- VEMCD: hàng Độ cao tự nhiên cao 70, Z `0.00`, chữ bảng 12.

### Việc tiếp

- [ ] Bump / phát hành khi được yêu cầu.
- [ ] Quay video VEMCN khi được yêu cầu «làm video».

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. Sau 1.8.26 chưa bump: VEMCN (mặt cắt ngang + đầu bảng/hoa thị), VEMCD cao độ 70. Tiếp: bump khi được yêu cầu, hoặc quay video / tinh chỉnh mật độ chữ bảng TN.
```

Lưu trữ ngày: [2026-12-07-vemcn.md](./2026-12-07-vemcn.md).

---

## 2026-12-05 — VEDONGMUC + C2D UI + XOAMO/XOATUYEN/XOAMCD (sau 1.8.26, chưa bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Gói UPD vẫn 1.8.26.

### Đã làm

- **VEDONGMUC** / `DM` / Ribbon: vẽ đồng mức đầu ra từ TIN (bước, màu, độ dày, làm trơn, thay đường cũ).
- **C2D**: hộp phạm vi + Tùy chọn bổ sung; sửa NRE Init; bỏ Seed trên UI.
- **XOAMO / XOATUYEN / XOAMCD** + ERASE tự dọn BANGIS (phiên sáng cùng ngày).
- **TAOMOHINH / TAOTUYEN**: tự mở BANGIS.
- Docs: README, CHANGELOG, catalog, video Chưa quay; HDSD ksnpsc + ảnh hộp.

### Việc tiếp

- [ ] Thử VEDONGMUC trên dongmuc1 đã XAYMOHINH và Save.
- [ ] Bump / phát hành khi được yêu cầu.
- [ ] Quay video khi được yêu cầu «làm video».

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. Sau 1.8.26 chưa bump: VEDONGMUC (đồng mức từ TIN), C2D UI mới, XOAMO/XOATUYEN/XOAMCD. Tiếp: thử VEDONGMUC trên Civil có TIN, hoặc bump khi được yêu cầu.
```

Lưu trữ ngày: [2026-12-05-vedongmuc-c2d-xoa.md](./2026-12-05-vedongmuc-c2d-xoa.md).

---

## 2026-12-05 — XOAMO / XOATUYEN / XOAMCD + tự dọn khi ERASE (sau 1.8.26, chưa bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. **Không bump.**

### Đã làm

- **XOAMO** (`ISURVEY_TERRAIN_REMOVE`): xóa cả mô hình (TIN Face + NOD). Điểm/đường trên bản vẽ giữ. Tuyến gắn mô hình bị gỡ gắn. Palette: Xóa mô hình...
- **XOATUYEN** (`ISURVEY_ROUTE_REMOVE`): xóa tuyến (cọc + MCD gắn + polyline tim + NOD). Palette: Xóa tuyến...
- **XOAMCD** (`ISURVEY_PROFILE_REMOVE`): xóa hình MCD + bản ghi Trắc dọc. Palette: Xóa mặt cắt...
- **Tự dọn:** ERASE polyline tim → gỡ Tuyến (+ cọc + MCD gắn). ERASE toàn bộ entity MCD → gỡ Trắc dọc. Reload BANGIS.
- Catalog, README, CHANGELOG (mục chưa phát hành), kịch bản video Chưa quay.

### Đã thử trên Civil 3D 2026 (bản sao, không lưu gốc)

- `dongmuc1_test_xoa.dwg`: Idle tự gỡ MCD; `XOAMO` xác nhận và xóa Face TIN.
- `dongmuc1_test_xoatuyen.dwg`: lần đầu `eLockViolation` khi gỡ tuyến từ Idle — đã sửa một lần `LockDocument` trong `DeleteRoute`. Mở lại: báo «Đã gỡ tuyến Tuyến 2 khỏi BANGIS (polyline tim đã bị xóa)».

### Việc tiếp

- [ ] Mở `dongmuc1.dwg` gốc sau khi nạp DLL mới: Tuyến mồ côi phải tự biến mất.
- [ ] Thử XOATUYEN / XOAMCD trên bản còn đủ dữ liệu.
- [ ] Bump khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. Sau 1.8.26 chưa bump: XOAMO / XOATUYEN / XOAMCD; ERASE polyline/MCD tự gỡ BANGIS. Tiếp: thử XOATUYEN trên Civil hoặc việc mới.
```

---

## 2026-12-04 — Tuyến/cọc: đổi tên XOACOC, đồng bộ đổi tuyến, ghi nhớ việc sau (sau 1.8.26, chưa bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Gói UPD đang 1.8.26; thay đổi ghi là «sau 1.8.26».

### Đã làm trong phiên

- **Tuyến–cọc–MCD (giai đoạn 1–2):** đổi tuyến giữ cọc thủ công, cập nhật MCD, chữ G đúng. Thêm/xóa cọc trên bình đồ và trên MCD đã có mã.
- **Đổi tên lệnh cọc:** `XOACOC` (hỏi `[Chon/Tatca]`, Tatca = xóa hết cọc của tuyến; tên dài `ISURVEY_STATION_REMOVE`). Đã bỏ `XOACOC1` và `ISURVEY_ROUTE_CLEAR_STATIONS`. `THEMCOC` giữ tên, tên dài `ISURVEY_STATION_ADD`. Palette gọi đúng chế độ Pick / ClearAll.
- **Đã thử trên Civil 3D 2026 (bản sao test, không lưu):** `XOACOC` hiện hộp Chon/Tatca; Enter vào chọn cọc; Enter thoát báo «Đã hủy xóa cọc»; `Tatca` chọn tuyến rồi báo «Đã xóa 160 cọc của Tuyến 1»; `THEMCOC` vào lời nhắc thêm cọc.

### Việc để sau (theo thứ tự)

1. **Kiểm thử thao tác thật trên Civil (giai đoạn 1–2):** chọn một cọc để xóa; thêm cọc bằng cách pick trên MCD; xóa bằng phím Delete; cọc thủ công còn sau khi kéo tuyến. Chưa làm.
2. **Vẽ đường đồng mức đầu ra từ TIN:** ADS có «Vẽ đường đồng mức» sau khi xây lưới. iSurvey chưa có; `GHISODM` chỉ gán cao độ cho đường đồng mức đầu vào. Xem `docs/nghien-cuu/ADSCivil-mat-cat-doc.md` mục 2.1 và 2.1.1.
3. **Trắc ngang (ghi nhớ, chưa triển khai):** cần chốt ba việc trước khi viết:
   - vẽ trên Model (kiểu VEMCD) hay trên tờ in (kiểu RAIKHUNG);
   - bề rộng mỗi bên tim (mét) và bước lát ngang;
   - mỗi tờ một mặt cắt hay nhiều mặt cắt.
   Ước lượng: không nhanh, khoảng 3–5 phiên, tái dùng `TinElevationIndex` và `ProfileDrawService`. Thiếu phần lấy mẫu vuông góc tim.
4. **Giai đoạn 3 MCD (đã hoãn):** kéo đường đất trên MCD để ghi Z ngược về tuyến. Chưa chốt: X khóa hay được dịch; Z ghi vào đâu khi lệch TIN; có đánh dấu cọc «Z sửa tay» không.

### Sửa tài liệu cũ

- Các dòng «VEMCD chưa có lệnh» trong các block cũ là sai: VEMCD có từ 1.8.16 (`ISURVEY_PROFILE_DRAW`, `VEMCD`).

### File chính

| Vai trò | Đường dẫn |
|---|---|
| Lệnh cọc | `src/Modules/Tuyen/RouteModule.cs`, `RouteContext.cs`, `RouteService.cs` |
| Palette | `src/UI/Palette/PaletteCommands.cs`, `PaletteViewModel.cs` |
| Đồng bộ đổi tuyến | `src/Modules/Tuyen/RouteDynamicUpdater.cs`, `src/Modules/Profile/*` |
| Đăng ký lệnh | `deploy/iSurvey.bundle/PackageContents.xml` |
| Nhật ký hoạt động | `src/Auth/ActivityPhrases.cs` |

Lưu trữ ngày: [2026-12-04-tuyen-coc-mcd.md](./2026-12-04-tuyen-coc-mcd.md).

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey đang 1.8.26, chưa bump. XOACOC hỏi Chon/Tatca, THEMCOC thêm cọc trên bình đồ hoặc MCD; đã thử hộp và Tatca trên Civil. Tiếp: thử chọn cọc MCD + Delete trên bản sao, hoặc giai đoạn 3 MCD, hoặc trắc ngang / đồng mức khi được yêu cầu.
```

---

## 2026-11-20 — Cuối phiên: UPD 1.8.22→1.8.26 + HDSD What's New / danh sách lệnh

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. Latest phát hành **1.8.26**. HDSD trên repo **ksnpsc** (đã push).

### Đã chốt / đã làm

- **1.8.22:** vá cwd relaunch sau UPD (tránh FATAL ASC).
- **1.8.23:** notes cắt theo máy `[đang cài … latest]`.
- **1.8.24:** tối đa 5 khối + link HDSD Tính năng mới.
- **1.8.25:** không tự mở lại Civil sau cài; hộp thoại VI có dấu.
- **1.8.26:** notes **mới nhất trước**. Đã `publish-release`.
- ksnpsc: tab Tính năng mới; bảng danh sách lệnh STT đậm + gạch chân hover/focus.
- Catalog UPD → 1.8.26; kịch bản video `upd-1.8.26` (Chưa quay).
- `deploy/sync-hdsd-tinh-nang-moi.ps1` + `Huong_dan_Phat_hanh.md`.

### File chính

| Vai trò | Đường dẫn |
|---|---|
| UPD UI / notes | `src/UI/Account/UpdateWindow.xaml(.cs)` |
| Apply / Install | `deploy/Apply-iSurveyUpdate.ps1`, `Install-iSurvey.ps1` |
| Sync HDSD | `deploy/sync-hdsd-tinh-nang-moi.ps1` |
| Version | `iSurvey.csproj`, `PackageContents.xml` → **1.8.26** |

### Việc tiếp

- [ ] Client: `UPD` → 1.8.26; xác nhận notes mới nhất trước + không tự relaunch.
- [ ] Ctrl+F5 HDSD Giới thiệu / Tính năng mới.
- [ ] Quay video UPD 1.8.26 khi được yêu cầu.

### Câu mở phiên sau

```text
git pull (isurvey + ksnpsc). Latest 1.8.26: UPD notes theo máy / max 5 / mới nhất trước / không tự mở Civil; HDSD Tính năng mới + bảng lệnh STT đậm. Tiếp: xác nhận UPD trên client, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-20-upd-whatsnew-hdsd-1.8.26.md](./2026-11-20-upd-whatsnew-hdsd-1.8.26.md)

---

## 2026-11-20 — What's New HDSD + UPD giới hạn + 1.8.24

**Máy / ngữ cảnh:** Chốt: UPD vài bản gần latest; HDSD tab **Tính năng mới** = đủ lịch sử.

### Đã chốt / đã làm

- `UpdateWindow`: `LimitNotesToRecentVersions(5)` + link `.../tinh-nang-moi`.
- ksnpsc: section `tinh-nang-moi`, file `09-tinh-nang-moi.md` (sync từ CHANGELOG).
- Phát hành **1.8.24**. Cần deploy ksnpsc lên Vercel để trang live.

### Câu mở phiên sau

```text
git pull (isurvey + ksnpsc). 1.8.24: UPD giới hạn 5 bản + link What's New HDSD. Tiếp: deploy ksnpsc nếu chưa, xác nhận UPD, hoặc việc mới.
```

---

## 2026-11-20 — Notes UPD cắt theo máy + 1.8.23

**Máy / ngữ cảnh:** User không đồng ý hiện cả lịch sử từ 1.8.18 khi máy đã 1.8.21.

### Đã chốt / đã làm

- `FilterNotesForClient`: chỉ khối phiên bản trong `[bản đang cài … latest]` (gồm hai đầu).
- Server `notes` vẫn đầy đủ; docs phát hành cập nhật.
- Bump + phát hành **1.8.23** (lần UPD đầu từ DLL cũ vẫn hiện đủ notes; sau khi cài 23 mới cắt).

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. 1.8.23: notes UPD theo máy (từ bản đang cài → latest). Tiếp: xác nhận UPD hoặc việc mới.
```

---

## 2026-11-20 — Sửa ASC relaunch + phát hành 1.8.22

**Máy / ngữ cảnh:** Cursor — Civil 3D 2026. Sau UPD 1.8.21: cài OK nhưng mở lại Civil → `FATAL ERROR: ASC initialization failed` (`acad.err` trong thư mục stage).

### Đã chốt / đã làm

- Không phải lỗi DLL 1.8.21: helper mở `acad.exe` kế thừa cwd = SetupDir stage.
- `Apply-iSurveyUpdate.ps1`: set `WorkingDirectory` = thư mục `acad.exe`.
- `Install-iSurvey.ps1`: mở lại đúng cwd rồi xóa `relaunch.json` (máy helper cũ 1.8.21 → 1.8.22 vẫn OK).
- `UpdateApplyService`: ưu tiên helper trong gói zip vừa tải.
- Bump + phát hành **1.8.22** (không `-Install` nếu đang thử client).

### Việc tiếp

- [ ] Máy đã 1.8.21: mở Civil từ Start Menu (nếu ASC), rồi `UPD` → 1.8.22.
- [ ] Xác nhận sau UPD Civil mở lại không ASC.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. Đã vá ASC relaunch và phát hành 1.8.22. Tiếp: xác nhận UPD, hoặc việc mới.
```

---

## 2026-11-20 — Hộp notes phân cấp + phát hành 1.8.21 (không cài máy này)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. **Bump + `publish-release` 1.8.21.** Bundle máy này **cố ý không cài** (client cũ thử UPD).

### Đã chốt / đã làm

- **UpdateWindow**: phiên bản đậm (`- 1.8.x`); tính năng chữ thường (`+ …`, thụt lề).
- `notes` trên Storage liệt kê 1.8.18 → 1.8.21; cài thẳng latest.
- Trước đó cùng ngày: phát hành 1.8.20 (VEMCD màu khung, D2C/MenuBar/GHISODM…).

### Việc tiếp

- [ ] Máy client: `UPD` lên 1.8.21; lần sau mở hộp cập nhật mới thấy phân cấp notes (lần UPD đầu vẫn UI DLL cũ).
- [ ] HDSD web / video khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.21 đã phát hành (hộp notes: phiên bản đậm -, tính năng +). Máy văn phòng có thể còn bản cũ để thử UPD. Tiếp: kiểm UPD, HDSD/video, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-20-upd-notes-hierarchy.md](./2026-11-20-upd-notes-hierarchy.md)

---

## 2026-11-20 — Phát hành 1.8.20 (không cài máy này)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. **Đã `publish-release.ps1`.** Bundle máy này **cố ý giữ 1.8.17** để thử tự báo cập nhật như máy khách.

### Đã chốt / đã làm

- **VEMCD**: thanh dọc chia cột đầu bảng | thân vẫn 2 đoạn, màu khung (ACI 7) thay vàng/đỏ.
- Upload `iSurvey-Setup-1.8.20.zip` + `version.json` (latest 1.8.20) lên Storage `isurvey-releases`. Nội dung gói gồm D2C batch V7 / MenuBar, GHISODM, TIN/cọc, VEMCD Zero-Clutter + sửa màu thanh dọc.
- CHANGELOG / HANDOFF ghi đã phát hành. Không cài `-Install` trên máy này.

### Việc tiếp

- [x] Đã phát hành tiếp 1.8.21 (block trên).
- [ ] Quay video D2C / GHISODM / XAYMOHINH khi được yêu cầu.
- [ ] Cập nhật HDSD web (ksnpsc) theo bản mới khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.20 đã phát hành UPD. Máy văn phòng cố ý còn 1.8.17 để thử tự báo cập nhật. Tiếp: kiểm hộp cập nhật khi mở Civil, hoặc HDSD/video, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-20-phat-hanh-1.8.20.md](./2026-11-20-phat-hanh-1.8.20.md)

---

## 2026-11-19 — D2C batch V7 Phú Cường + MenuBar (1.8.20, không bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng (AutoCAD 2023). Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.20** (chưa `publish-release.ps1`).

### Đã chốt / đã làm

- **D2C** batch V7: stage mặc định **tách reference**; fallback `*-Default*.dwg`; retry kèm sibling khi cần. Prompt `Default` / `_Master` / `Standard`. Nghiệm thu bộ Phú Cường **30/30 OK** (~68 164 đối tượng; DC09=268; DC24/25 qua DWG tạm).
- Menu cổ điển **iSurvey** trên MenuBar khi Ribbon tắt (`MenuBuilder`); `MENUISURVEY` nạp lại Ribbon + menu.
- Catalog Excel D2C → 1.8.20; README; changelog; kịch bản `d2c-1.8.20` (Chưa quay). Không quay, không đăng. Không bump.

### File chính

| Vai trò | Đường dẫn |
|---|---|
| Import DGN | `src/Dgn/DgnImportService.cs` |
| Batch / seed | `src/Dgn/DgnModule.cs`, `src/Dgn/DgnBatchService.cs` |
| MenuBar | `src/UI/MenuBuilder.cs` |
| Build net48 | `iSurvey.csproj` (ReferenceAssemblies.net48) |

### Việc tiếp

- [ ] Phát hành UPD 1.8.20 (`publish-release.ps1`) khi được yêu cầu.
- [ ] Quay video D2C 1.8.20 / GHISODM / XAYMOHINH khi được yêu cầu.
- [ ] Cập nhật HDSD web (ksnpsc) theo 1.8.20 sau phát hành.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey vẫn 1.8.20 (không bump). D2C batch V7 Phú Cường 30/30 OK (tách ref + fallback DWG); MenuBar iSurvey khi tắt Ribbon. Chưa phát hành UPD. Tiếp: publish-release khi được yêu cầu, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-19-d2c-batch-v7-menubar.md](./2026-11-19-d2c-batch-v7-menubar.md)

---

## 2026-11-11 — Bump 1.8.20 (GHISODM + TIN/cọc)

**Máy / ngữ cảnh:** Cursor — máy văn phòng (Civil 3D 2026 Metric). Cuối phiên đầy đủ. **Bump → 1.8.20.** Chưa `publish-release.ps1`.

### Đã chốt / đã làm

- **GHISODM**: hộp thoại WPF «Ghi Số Đồng Mức» (Chữ / Số cố định / Click tuần tự); Elevation DXF 38; Magenta; nhãn `iSurvey_NhanDDM`; Z gốc và Bước nhảy cùng hàng. Đã nhìn trên Civil.
- **XAYMOHINH**: TIN nhanh + tiến trình thân thiện + Thành công; NOD không Mesh; cảnh báo đồng mức thiếu Z / Z phẳng.
- **THEMMOHINH**: cảnh báo thiếu cao độ khi thêm đồng mức.
- **PHATSINHCOC**: `TinElevationIndex` + hộp thoại gọn.
- **TAOMOHINH**: bỏ ghi chú; thu hẹp ngang.
- Bump csproj + PackageContents → **1.8.20**; changelog; catalog Excel; kịch bản video `*-1.8.20` (Chưa quay).

### Việc tiếp

- [ ] Phát hành UPD 1.8.20 (`publish-release.ps1`) khi được yêu cầu.
- [ ] Quay video GHISODM / XAYMOHINH / PHATSINHCOC / THEMMOHINH 1.8.20 khi được yêu cầu.
- [ ] Cập nhật HDSD web (ksnpsc) theo 1.8.20 sau phát hành.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey đã bump 1.8.20 (GHISODM form, TIN/cọc). Chưa phát hành UPD. Tiếp: publish-release khi được yêu cầu, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-11-bump-1820-ghisodm-tin.md](./2026-11-11-bump-1820-ghisodm-tin.md)

---

## 2026-11-10 — Phát hành 1.8.19 (tự hỏi cập nhật khi mở Civil)

**Máy / ngữ cảnh:** Cursor — máy văn phòng. **Đã bump và phát hành 1.8.19.**

### Đã chốt / đã làm

- Bump `1.8.19` (csproj + PackageContents). Nội dung: tự kiểm tra cập nhật khi mở Civil (`UpdateStartupChecker` / `UpdateFlow`).
- Upload Setup zip + `version.json`. Máy cũ: mở Civil sẽ được hỏi (sau khi đã có 1.8.19 trên máy qua UPD/cài lần đầu vẫn cần UPD thủ công từ 1.8.18).
- Catalog video `upd-1.8.19` (Chưa quay). HDSD fallback 1.8.19.

### Việc tiếp

- [ ] Quay video UPD 1.8.19 / VEMCD 1.8.18 khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.19 đã phát hành (tự hỏi cập nhật khi mở Civil). Tiếp: quay video khi được yêu cầu, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-10-bump-1818-audit-vf.md](./2026-11-10-bump-1818-audit-vf.md)

---

## 2026-11-10 — Cập nhật HDSD web (ksnpsc) theo 1.8.18

**Máy / ngữ cảnh:** Cursor — máy văn phòng. **iSurvey 1.8.18 đã phát hành.** HDSD web trên repo **ksnpsc**.

### Đã chốt / đã làm

- Đồng bộ `/huong-dan/isurvey`: mô hình/TIN, tuyến–cọc, **VEMCD** Zero-Clutter, RAIMCD/UAVCLIP/BANGIS, mục lục I–VIII.

### Việc tiếp

- [x] Tự thông báo cập nhật khi mở Civil (xem block trên).
- [ ] Quay video / bump khi được yêu cầu.

**Lưu trữ ngày:** [2026-11-10-bump-1818-audit-vf.md](./2026-11-10-bump-1818-audit-vf.md)

---

## 2026-11-10 — Phát hành 1.8.18

**Máy / ngữ cảnh:** Cursor — máy văn phòng. Đã chạy `publish-release.ps1`. **Đã phát hành 1.8.18.**

### Đã chốt / đã làm

- Upload `iSurvey-Setup-1.8.18.zip` (~41 MB) + `version.json` lên Storage `isurvey-releases` (trước đó server 1.8.17).
- Nội dung chính đóng gói: **VEMCD Zero-Clutter** và các mục sau 1.8.17 đã ghi trong changelog 1.8.18.
- Máy cũ: chạy **ISURVEY_UPDATE** / **UPD** để nhận bản mới.

### Việc tiếp

- [x] Cập nhật HDSD web (ksnpsc) theo 1.8.18.
- [ ] Quay video VEMCD 1.8.18 khi được yêu cầu.
- [ ] Video Factory: chỉ khi Chủ dự án duyệt audit và ra lệnh riêng.

**Lưu trữ ngày:** [2026-11-10-bump-1818-audit-vf.md](./2026-11-10-bump-1818-audit-vf.md)

---

## 2026-11-10 — Bump 1.8.18 + kiểm toán Video Factory Phase 01

**Máy / ngữ cảnh:** Cursor — máy văn phòng. Cuối phiên đầy đủ. **Bump → 1.8.18** (sau đó đã phát hành — xem block trên).

### Đã chốt / đã làm

- Bump `iSurvey.csproj` + `PackageContents.xml` → **1.8.18**; changelog; catalog; kịch bản `vemcd-1.8.18`.
- Kiểm toán tĩnh VF Phase 01 → `docs/audits/2026-11-10_ISURVEY_VIDEO_FACTORY_SOURCE_AUDIT/`. Chưa triển khai Video Factory trong đợt audit.

### Việc tiếp

- [x] Phát hành UPD 1.8.18.
- [ ] Quay video / Video Factory khi được yêu cầu riêng.

**Lưu trữ ngày:** [2026-11-10-bump-1818-audit-vf.md](./2026-11-10-bump-1818-audit-vf.md)

---

## 2026-11-06 — VEMCD UI Zero-Clutter (1.8.17, không bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026 Metric. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.17** (đã phát hành 2026-11-03).

### Đã chốt / đã làm

- **VEMCD** Zero-Clutter (đã nhìn hộp trên `_test_vemcd_ui.dwg`, không ghi đè bản vẽ công trình):
  - Bỏ ô cao chữ thước/MSS (`ProfileTextHeight = 12`) và rộng thước (vạch `textH × 0.55`).
  - Cột trái: 2×2 tỷ lệ/cao độ; checkbox; CTA 2×2 dưới «Vẽ nhiều tuyến».
  - Cột phải: bỏ Layer trên lưới; toolbar tiêu đề + Nhập/Xuất/+/− rồi Rộng đầu bảng | Mẫu.
  - Footer chỉ Hủy/Lưu. Giữ Z=20, MSS/đầu bảng/thước trái, ByLayer, batch `Y_min − 50`.
- Catalog Excel, README, CHANGELOG, kịch bản `vemcd-1.8.17` (Chưa quay). Không quay, không đăng. Không phát hành lại.

### File chính

| Khu vực | File |
|---------|------|
| UI | `DrawProfileWindow.xaml`, `DrawProfileViewModel.cs`, `DrawProfileWindow.xaml.cs` |
| Engine | `ProfileDrawService`, `ProfileDrawOptions`, `ProfileBandRow`, `ProfileModule`, `ProfileSettingsStore` |
| Docs / video | `README.md`, `CHANGELOG.md`, `CATALOG.md`, `kich-ban/vemcd-1.8.17.*`, catalog Excel |

### Việc tiếp

- [ ] Video VEMCD 1.8.17 chưa quay. YouTube vẫn thiếu `client_secret.json`.
- [ ] Thử batch nhiều tuyến trên bản vẽ có ≥2 tuyến có cọc khi cần.
- [ ] Bump / phát hành bản sau 1.8.17 khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.17 đã phát hành; phiên 06/11 tối Zero-Clutter VEMCD (không bump): chữ thước=12; CTA 2×2; lưới không Layer; footer Hủy/Lưu. Tiếp: quay video khi được yêu cầu, bump/phát hành khi được bảo, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-06-vemcd-ui-zero-clutter.md](./2026-11-06-vemcd-ui-zero-clutter.md)

---

## 2026-11-06 — VEMCD KC 100m / néo / chữ thập + kiểu cọc (1.8.17, không bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026 Metric. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.17** (đã phát hành 2026-11-03).

### Đã chốt / đã làm

- **VEMCD**: **Cách đầu bảng** = khoảng ngang thước→đất (đứng luôn 0). Hàng **Khoảng cách 100m**: picket 0/100/200… chữ ngang, vạch đứng cắt rỗng qua chiều cao chữ. **Khoảng néo**: theo điểm G (đầu/cuối + đỉnh có góc), số khoảng chữ ngang giữa hai vạch. Checkbox **Chữ thập** (đỏ tại đầu mặt cắt × giữa hàng sơ họa). Đã nhìn trên Civil (bản sao `_test_vemcd_kc100`, không ghi đè bản vẽ công trình).
- **THIETLAPCOC** / phát sinh cọc: cao chữ mặc định 2,5 mm giấy @ 1:1000 (không theo zoom); bỏ giá trị cao chữ/offset lệch quá lớn đã lưu nhầm.
- **ABT**: hình thức trực tuyến ghi Network; bỏ ghi chú tự xác minh 24 giờ.
- Catalog Excel, README, CHANGELOG (mục sau phát hành), cập nhật kịch bản `vemcd-1.8.17` (Chưa quay). Không quay, không đăng. Không phát hành lại.

### File chính

| Khu vực | File |
|---------|------|
| VEMCD | `ProfileDrawService`, `ProfileDrawOptions`, `DrawProfileWindow/ViewModel`, `ProfileRecord` / Store |
| Kiểu cọc | `RouteService`, `StationStyleWindow.xaml` |
| About | `AuthModule.cs` |
| Docs / video | `README.md`, `CHANGELOG.md`, `CATALOG.md`, `kich-ban/vemcd-1.8.17.*`, catalog Excel |

### Việc tiếp

- [ ] Video VEMCD / GOC / DUOITUYEN / D2C 1.8.17 chưa quay. YouTube vẫn thiếu `client_secret.json`.
- [ ] Bản vẽ công trình: chạy lại VEMCD (và UAVCLIP/RAIMCD nếu layout cũ còn lệch) khi cần hình mới.
- [ ] Bump / phát hành bản sau 1.8.17 khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.17 đã phát hành; phiên 06/11 không bump. VEMCD: Cách đầu bảng ngang; KC 100m chữ ngang + vạch cắt rỗng; khoảng néo chữ ngang; chữ thập tùy chọn. THIETLAPCOC cao chữ theo tỷ lệ giấy, không theo zoom. Tiếp: quay video khi được yêu cầu, bump/phát hành khi được bảo, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-06-vemcd-kc100-neo.md](./2026-11-06-vemcd-kc100-neo.md)

---

## 2026-11-05 — VEMCD Pha 3 + GOC/DUOITUYEN (1.8.17, không bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026 Metric. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.17** (đã phát hành 2026-11-03).

### Đã chốt / đã làm

- **VEMCD** Pha 3: hộp 2 cột + footer; mẫu 8 hàng; chữ dọc cao độ/KC; hướng ADS `/\` `\/` (`A=` căn giữa V); dóng dọc chỉ hàng khoảng cách lẻ; không Z trên đường đất; luôn chỉ điểm chèn; vẽ lại = xóa bản cũ; mức so sánh tự do (bỏ cắt A3). Chữ đầu bảng mặc định 12, lệch mép 40; **Cách đầu bảng** + đường dóng nét đứt trên/dưới vùng đất. Đã nhìn hộp thoại và bản vẽ thử Drawing1 (không lưu).
- **GOC**: chữ G né tim; xuất `MoTaTuyen-….txt`. **DUOITUYEN**: polyline tim nét đứt; bảng góc chuyển sang GOC.
- **TAOTUYEN**: mặc định mô hình vừa tạo. **THEMMOHINH**: Bỏ chọn tất cả + mặc định Điểm/Block+chữ. **PHATSINHCOC**: bỏ gợi ý thừa.
- Catalog, README, CHANGELOG (mục sau phát hành), kịch bản video VEMCD/GOC/DUOITUYEN (Chưa quay). Không quay, không đăng. Không phát hành lại.

### File chính

| Khu vực | File |
|---------|------|
| VEMCD | `src/Modules/Profile/*`, `src/UI/Profile/*` |
| GOC / DUOITUYEN | `VertexNumberingService`, `AngleTableExport`, `StripMapService` |
| Tuyến / điểm | `CreateRouteWindow`, `CreateStationsWindow`, `AddPointSourcesWindow` |
| Docs / video | `README.md`, `CHANGELOG.md`, `CATALOG.md`, `kich-ban/vemcd|goc|duoituyen-1.8.17.*`, catalog Excel |

### Việc tiếp

- [ ] Video VEMCD / GOC / DUOITUYEN / D2C 1.8.17 chưa quay. YouTube vẫn thiếu `client_secret.json`.
- [ ] Bản vẽ công trình: chạy lại UAVCLIP/RAIMCD nếu layout cũ còn lệch (phiên trước).
- [ ] Bump / phát hành bản sau 1.8.17 khi được yêu cầu.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.17 đã phát hành; phiên 05/11 không bump. VEMCD Pha 3: Cách đầu bảng, chữ 12/lệch 40, hướng ADS, không cắt A3. GOC xuất MoTaTuyen.txt; DUOITUYEN tim nét đứt. Tiếp: quay video khi được yêu cầu, bump/phát hành khi được bảo, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-05-vemcd-pha3-goc-duoituyen.md](./2026-11-05-vemcd-pha3-goc-duoituyen.md)

---

## 2026-11-03 — Phát hành 1.8.17

**Máy / ngữ cảnh:** Cursor — máy văn phòng. Đã chạy `publish-release.ps1`. **Đã phát hành 1.8.17.**

### Đã chốt / đã làm

- Upload `iSurvey-Setup-1.8.17.zip` + `version.json` lên Storage `isurvey-releases` (trước đó server là 1.8.14).
- Nội dung chính: **VEMCD**, hộp tiến trình các lệnh dài, tuyến/cọc/TIN đã gộp từ 1.8.16 chưa phát hành.

### Việc tiếp

- [ ] Video VEMCD / D2C 1.8.17 và tuyến-cọc chưa quay. YouTube vẫn thiếu `client_secret.json`.
- [ ] Bản vẽ công trình: chạy lại UAVCLIP/RAIMCD nếu layout cũ còn lệch (phiên trước).
- [ ] Máy đang dùng bản cũ: `UPD` hoặc cài zip Setup mới.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.17 đã phát hành. VEMCD vẽ mặt cắt trên Model; RAIMCD chỉ rải khung. Nhiều lệnh dài có hộp tiến trình. Tiếp: quay video khi được yêu cầu, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-03-vemcd-tien-trinh.md](./2026-11-03-vemcd-tien-trinh.md)

---

## 2026-11-03 — VEMCD + hộp tiến trình, bump 1.8.17 (trước phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Bump 1.8.16 → 1.8.17.** Sau đó đã phát hành (xem block trên).

### Đã chốt / đã làm

- **VEMCD** (`ISURVEY_PROFILE_DRAW`): vẽ trên Model đầu bảng năm hàng (hàng dưới Khoảng cách cộng dồn), đường đất theo Z cọc, thước cao độ; gợi ý/tách mức so sánh theo A3. Ribbon, BANGIS. Đã nhìn bản vẽ trắng Civil 2026.
- **TaskProgressWindow**: Nhập/Xuất DGN (và batch), UAV tự cắt, phát sinh cọc, duỗi tuyến, TAB, CATBD, rải khung tuyến, tile bản đồ, KML (≥20). TIN / PDF giữ hộp riêng.
- Bump version `1.8.17` (csproj + PackageContents). Catalog, README, CHANGELOG, kịch bản `vemcd-1.8.17` và `d2c-1.8.17` (Chưa quay).

### File chính

| Khu vực | File |
|---------|------|
| VEMCD | `src/Modules/Profile/*`, `src/UI/Profile/*` |
| Tiến trình | `src/UI/TaskProgressWindow.cs`, `src/Dgn/*`, UAV/Tuyến/Import/Map/Plan/Frame |
| Version | `iSurvey.csproj`, `deploy/iSurvey.bundle/PackageContents.xml` |
| Video | `docs/video/CATALOG.md`, `kich-ban/vemcd-1.8.17.*`, `kich-ban/d2c-1.8.17.*` |

### Việc tiếp

- [x] Đã phát hành 1.8.17 (block trên).
- [ ] Video VEMCD / D2C 1.8.17 và các lệnh tuyến-cọc chưa quay. YouTube vẫn thiếu `client_secret.json`.
- [ ] Bản vẽ công trình: chạy lại UAVCLIP/RAIMCD nếu layout cũ còn lệch (phiên trước).

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.17 đã phát hành. VEMCD vẽ mặt cắt trên Model; RAIMCD chỉ rải khung. Nhiều lệnh dài có hộp tiến trình. Tiếp: quay video khi được yêu cầu, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-11-03-vemcd-tien-trinh.md](./2026-11-03-vemcd-tien-trinh.md)

---

## 2026-11-02 — Tuyến/cọc, TIN lõm, THEMMOHINH chọn 2, MENUISURVEY (1.8.16, chưa phát hành, không bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.16**, chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- **THEMMOHINH**: thêm mục «Điểm/Block + chữ cao độ cạnh» (XY từ Point/Block, Z từ chữ số gần).
- **XAYMOHINH**: có đường bao thì tam giác phải có ba đỉnh, tâm và giữa ba cạnh trong bao (không bắc cầu chỗ lõm).
- **PHATSINHCOC**: chữ vuông góc tuyến; luôn cọc tại đỉnh; layer `isurvey_Coctuyen`.
- **THIETLAPCOC** / **THEMCOC** / **XOACOC** / **BANGCOC**: kiểu cọc, thêm một cọc, xóa cọc (Chon/Tatca), bảng danh sách. Đã bỏ XOACOC1 và ISURVEY_ROUTE_CLEAR_STATIONS; quy tắc đặt tên: không số/hậu tố, khác biệt bằng keyword.
- **BANGIS**: căn icon/chữ; icon tuyến `/\/`.
- **MENUISURVEY**: nạp lại Ribbon. Không đổi `ModuleName` khi Civil khóa DLL (cần deps/runtimeconfig cùng tên).
- Catalog Excel, README, changelog 1.8.16, kịch bản video (Chưa quay). Không quay, không đăng.

### File chính

| Khu vực | File |
|---------|------|
| Điểm + Z chữ | `src/Modules/Terrain/TerrainService.cs`, `AddPointSourcesWindow` |
| TIN bao lõm | `src/Modules/Terrain/TinBuilder.cs` |
| Cọc / kiểu | `src/Modules/Route/RouteService.cs`, `StationStyle*` , `StationListWindow` |
| Ribbon | `src/Modules/Ui/RibbonBuilder.cs`, `RouteModule` |
| Video | `docs/video/CATALOG.md`, `docs/video/kich-ban/*coc*-1.8.16.*` |

### Việc tiếp

- [ ] Chưa phát hành 1.8.16. Gói UPD trên máy chủ vẫn là 1.8.14.
- [ ] `VEMCD` chưa có lệnh. RAIMCD không đổi mức so sánh.
- [ ] Video các lệnh tuyến/cọc/TIN 1.8.16 chưa quay. YouTube vẫn thiếu `client_secret.json`.
- [ ] Bản vẽ công trình: chạy lại UAVCLIP/RAIMCD nếu layout cũ còn lệch (phiên trước).

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.16, chưa phát hành, không bump. THEMMOHINH có chọn 2 Point/Block + chữ cao độ cạnh. XAYMOHINH clip TIN theo đỉnh+tâm+giữa cạnh trong bao. PHATSINHCOC chữ vuông góc, cọc tại đỉnh, layer isurvey_Coctuyen. THIETLAPCOC / THEMCOC / XOACOC1 / BANGCOC đã có. MENUISURVEY nạp lại Ribbon; không đổi ModuleName khi Civil khóa DLL. VEMCD chưa có. Tiếp: phát hành 1.8.16 khi được yêu cầu, hoặc VEMCD / quay video.
```

**Lưu trữ ngày:** [2026-11-02-tuyen-coc-tin-menu.md](./2026-11-02-tuyen-coc-tin-menu.md)

---

## 2026-11-02 — Ô khung RAIMCD và sơ họa UAV (1.8.16, chưa phát hành, không bump)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.16**, chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- **RAIMCD**: cửa sổ là ô bản đồ của khối khung, gốc là điểm chèn. A3 là 340 × 277 mm, mép phải dừng đúng vạch khung tên. Tờ dưới ghim dòng đã chọn ở đáy ô. Đo trên bản vẽ trắng: mép phải 340 mm, chữ khung tên bắt đầu khoảng 341 mm. Layout cũ không tự dịch.
- **RAIKHUNG** và **RAIMCD**: cuối hộp thoại một hàng. Trái: Tải file mẫu, Xuất file, Nhập file. Phải: Hủy bỏ, Tạo Layout.
- **UAVCLIP**: gõ `1` hoặc `2`. Reload ảnh không chép biên cắt. Cắt xong thì ảnh sơ họa cùng file, nếu biên còn là hình chữ nhật, được siết theo biên mới. **DUOITUYEN** sau khi ảnh đã cắt thì dải mới cũng nằm trong biên đó.
- Đã nhìn trên Civil 3D 2026, bản vẽ trắng Drawing1: cắt ảnh gốc thì ảnh thứ hai cùng file mất nền trắng. Hai bản vẽ thử đã đóng, không lưu. Civil để mở, không còn bản vẽ.
- Kịch bản video **RAIMCD** và **UAVCLIP** phiên bản 1.8.16, trạng thái Chưa quay. Không quay, không đăng.

### File chính

| Khu vực | File |
|---------|------|
| Rải mặt cắt | `src/Modules/Frame/FrameService.ProfileLayout.cs` |
| Cắt ảnh | `src/Modules/Uav/UavImageService.cs`, `src/Modules/Map/RasterClipService.cs` |
| Sơ họa | `src/Modules/Tuyen/StripMapService.cs` |
| Kịch bản | `docs/video/kich-ban/raimcd-1.8.16.md`, `docs/video/kich-ban/uavclip-1.8.16.md` |

### Việc tiếp

- [ ] Chưa phát hành 1.8.16. Gói UPD trên máy chủ vẫn là 1.8.14.
- [ ] Trên bản vẽ công trình: chạy lại **UAVCLIP**, gõ `2`, để sơ họa nhận biên. Reload không làm việc này.
- [ ] Layout `MatCat_Doc` cũ vẫn lệch cho đến khi chạy lại **RAIMCD**.
- [ ] `VEMCD` chưa có lệnh. RAIMCD không đổi mức so sánh.
- [ ] Video RAIMCD và UAVCLIP chưa quay. YouTube vẫn thiếu `client_secret.json`.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.16, chưa phát hành, không bump. RAIMCD vẽ trong ô bản đồ của khối khung: A3 là 340 × 277 mm, mép phải đúng vạch khung tên. UAVCLIP gõ 1 hoặc 2; cắt xong thì ảnh sơ họa cùng file được siết theo biên mới. Reload ảnh không chép biên. Đã nhìn trên bản vẽ trắng. Bản vẽ công trình cần chạy lại UAVCLIP (gõ 2) và RAIMCD nếu layout cũ còn lệch. VEMCD chưa có lệnh. Tiếp: phát hành 1.8.16 khi được yêu cầu, hoặc pha 2 tuyến và cọc.
```

**Lưu trữ ngày:** [2026-11-02-raimcd-uavclip.md](./2026-11-02-raimcd-uavclip.md)

---

## 2026-11-01 — Video Nhập DGN (1.8.16, chưa phát hành, không bump)

**Máy / ngữ cảnh:** Cursor — máy chỉ có AutoCAD 2023, không có Civil 3D. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.16**, chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- Đường ống video hướng dẫn: kịch bản trong repo, quay cửa sổ CAD bằng ffmpeg, giọng `vi-VN-HoaiMyNeural`, ghép, đăng YouTube khi có khóa OAuth ngoài repo.
- Video mẫu **Nhập file DGN phiên bản 1.8.15** đã ghép, khoảng 1 phút 52 giây. Hành vi có từ 1.8.15. Quay trên AutoCAD 2023, bản vẽ mới, file DGN mẫu tự tạo. Không ghi đè bản vẽ người dùng.
- Chưa đăng YouTube. Thiếu `client_secret.json` tại `%AppData%\iSurvey\youtube\`.
- Không thêm lệnh, không đổi hành vi CAD. Catalog lệnh Excel không sửa.

### File chính

| Khu vực | File |
|---------|------|
| Quy trình | `docs/video/QUY_TRINH.md`, `docs/video/YOUTUBE.md`, `docs/video/CATALOG.md` |
| Kịch bản | `docs/video/kich-ban/d2c-1.8.15.md` |
| Script | `tools/video/` |
| Rule | `.cursor/rules/video-huong-dan.mdc` |

### Việc tiếp

- [ ] Đặt `client_secret.json` theo `docs/video/YOUTUBE.md`, rồi đăng video D2C ở chế độ không công khai.
- [ ] Chưa phát hành 1.8.16. Gói UPD trên máy chủ vẫn là 1.8.14.
- [ ] Civil đang mở từ trước còn DLL cũ. Đóng và mở lại trước khi thử THEMMOHINH hoặc RAIMCD.
- [ ] Nhìn đỉnh RAIMCD trên layout sau khi nạp DLL mới. Nhìn lại cây BANGIS trên Civil.
- [ ] Pha 2: tuyến và cọc. `VEMCD` chưa có lệnh. Khi vẽ, đoạn vượt khung thì đặt lại mức so sánh và gợi ý mức mới. RAIMCD không đổi mức so sánh.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.16, chưa phát hành, không bump. Video Nhập file DGN phiên bản 1.8.15 đã ghép, chưa đăng YouTube (thiếu client_secret.json), quay trên AutoCAD 2023. THEMMOHINH thêm điểm mở hộp: điểm, block, chữ số bật sẵn; đường nối điểm tắt sẵn. RAIMCD thêm tờ phía trên khi đoạn cao hơn khung, cùng tỷ lệ; lề trong 10 mm, số liệu dừng trước khung tên 3 mm. VEMCD chưa có lệnh. Civil đang mở từ trước cần đóng và mở lại để nạp DLL mới. Tiếp: đăng video khi đã có khóa Google, hoặc nhìn đỉnh RAIMCD và cây BANGIS sau khi mở lại Civil, hoặc pha 2 tuyến và cọc, hoặc phát hành 1.8.16 khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-11-01-video-d2c.md](./2026-11-01-video-d2c.md)

---

## 2026-11-01 — Thêm điểm và mức so sánh (1.8.16, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.16**, chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- **THEMMOHINH** khi thêm điểm mở hộp chọn loại. Điểm, block và chữ số bật sẵn. Đường nối điểm tắt sẵn, chỉ lấy đỉnh, không thành đứt gãy. Chữ không phải số thì bỏ. Đứt gãy, đồng mức và đường bao vẫn chọn đường. Đã nhìn hộp trên Civil 3D 2026 Metric, bản vẽ trắng Drawing1, rồi hủy.
- Khi vẽ mặt cắt (`VEMCD`, chưa có lệnh), đoạn vượt khung thì đặt lại mức so sánh và gợi ý mức mới theo khoảng lý trình. **RAIMCD** không đổi mức so sánh.
- **RAIMCD** thêm tờ phía trên khi đoạn cao hơn một tờ, cùng tỷ lệ. Tờ dưới ghim dòng chọn cách lề trong 10 mm. Số liệu dừng trước khung tên 3 mm. Lần chạy nền trên bản sao dài khoảng 18 km ra 63 tờ A3. Chưa nhìn đỉnh trên layout của Civil đang mở từ trước.
- **INTUYEN** tờ `MatCat_Doc`: lớp viewport in được, cửa sổ in lấy góc khung. Chưa in lại PDF trong lần này.

### File chính

| Khu vực | File |
|---------|------|
| Thêm điểm | `src/Modules/Terrain/TerrainService.cs`, `src/UI/Terrain/AddPointSourcesWindow.xaml` |
| Rải mặt cắt | `src/Modules/Frame/FrameService.ProfileLayout.cs` |
| In mặt cắt | `src/Modules/Frame/RoutePdfPlot.cs`, `FrameService.RouteLayout.cs` |
| Mức so sánh | `docs/nghien-cuu/ADSCivil-mat-cat-doc.md` |

### Việc tiếp

- [ ] Chưa phát hành 1.8.16. Máy khác kéo mã vẫn thấy gói UPD là 1.8.14 cho đến khi đóng gói.
- [ ] Civil đang mở từ trước còn DLL cũ. Đóng và mở lại trước khi thử THEMMOHINH hoặc RAIMCD. Cửa sổ thử Drawing1: đóng và không lưu nếu còn mở.
- [ ] Nhìn đỉnh RAIMCD trên layout sau khi nạp DLL mới. Nhìn lại cây BANGIS trên Civil.
- [ ] Pha 2: tuyến và cọc. `VEMCD` chưa có lệnh. Khi vẽ, đoạn vượt khung thì đặt lại mức so sánh và gợi ý mức mới.
- [ ] SQL `schema_last_seen.sql` và `schema_force_logout.sql` vẫn phải chạy trên Supabase nếu chưa chạy.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.16, chưa phát hành, không bump thêm. THEMMOHINH thêm điểm mở hộp: điểm, block, chữ số bật sẵn; đường nối điểm tắt sẵn. Đã nhìn hộp trên bản vẽ trắng. VEMCD chưa có lệnh; khi vẽ, đoạn vượt khung thì đặt lại mức so sánh và gợi ý mức mới. RAIMCD không đổi mức, đoạn cao thêm tờ phía trên cùng tỷ lệ. Civil mở từ trước cần đóng và mở lại mới nạp DLL mới. Tiếp: nhìn đỉnh trên layout sau khi mở lại Civil, hoặc pha 2 tuyến và cọc, hoặc phát hành 1.8.16 khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-11-01-them-diem.md](./2026-11-01-them-diem.md)

---

## 2026-11-01 — Lề RAIMCD và nhiều đường bao (1.8.16, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. **Không bump.** Vẫn **1.8.16**, chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- **THEMMOHINH** khi thêm điểm mở hộp chọn loại. Điểm, block và chữ số bật sẵn. Đường nối điểm tắt sẵn, chỉ lấy đỉnh, không thành đứt gãy. Chữ không phải số thì bỏ. Đứt gãy, đồng mức và đường bao vẫn chọn đường. Không thêm mục đối tượng khác.
- **RAIMCD** không ép khổ lớn khi mặt cắt cao. Tờ dưới ghim dòng chọn cách lề trong **10 mm**. Đoạn cao hơn khung được xếp thêm tờ phía trên, cùng tỷ lệ. Số liệu dừng trước khung tên **3 mm**. Trên bản sao dài 18 km, khổ A3 ra nhiều tờ vì có đoạn cao hơn một tờ.
- **INTUYEN** tờ mặt cắt bị trắng vì lớp viewport không in và cửa sổ in lệch góc khung. Đã cho lớp đó in được, và cửa sổ in của `MatCat_Doc` lấy đúng góc khối khung.
- Mô hình giữ **nhiều đường bao**. Tam giác được giữ khi tâm nằm trong một đường bao bất kỳ. Không có bao thì lưới vẫn là bao lồi. Đường bao cũ một chuỗi vẫn được đọc.
- **BANGIS** liệt kê dưới mỗi mô hình: điểm, đứt gãy, đồng mức, đường bao, có nét đứt nối. Chưa mở lại bảng này trên Civil trong phiên.

### File chính

| Khu vực | File |
|---------|------|
| Rải mặt cắt | `src/Modules/Frame/FrameService.ProfileLayout.cs` |
| Nhiều đường bao | `src/Modules/Terrain/` |
| Cây bảng | `src/UI/Palette/` |

### Việc tiếp

- [ ] Chưa phát hành 1.8.16. Máy khác kéo mã vẫn thấy gói UPD là 1.8.14 cho đến khi đóng gói.
- [ ] Nhìn lại cây BANGIS trên Civil: bốn mục con và nét đứt.
- [ ] Pha 2: tuyến và cọc. `VEMCD` chưa có lệnh. Khi vẽ, đoạn nào vượt khung thì đặt lại mức so sánh và gợi ý mức mới theo khoảng lý trình. `RAIMCD` không đổi mức so sánh.
- [ ] SQL `schema_last_seen.sql` và `schema_force_logout.sql` vẫn phải chạy trên Supabase nếu chưa chạy.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.16, chưa phát hành, không bump thêm. RAIMCD: dòng chọn cách lề trong dưới 10 mm, số liệu dừng trước khung tên 3 mm, đã xem trên bản sao MCD so bo. Mô hình nhận nhiều đường bao. BANGIS có mục con điểm, đứt gãy, đồng mức, đường bao. VEMCD chưa có lệnh. Khi vẽ mặt cắt, đoạn vượt khung thì đặt lại mức so sánh và gợi ý mức mới; RAIMCD không đổi mức. Tiếp: nhìn cây BANGIS trên Civil khi được yêu cầu, hoặc pha 2 tuyến và cọc, hoặc phát hành 1.8.16 khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-11-01-raimcd-le.md](./2026-11-01-raimcd-le.md)

---

## 2026-10-31 — Nhập điểm và mô hình địa hình (1.8.16, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. Bump **1.8.16**. Chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- **NHAPDIEM**: bảng sửa được, thêm và xóa dòng. Cao chữ, kiểu điểm (chấm / trống / tròn gạch chéo), cỡ điểm theo phần trăm màn hình. Cột trên bảng vẫn là trắc địa. Khi vẽ, CAD nhận Đông trên trục X và Bắc trên trục Y. Giữ cả chữ tên và chữ cao độ.
- **TAOMOHINH** tạo mô hình đặt tên, chỉ có tên và lớp. Không có cạnh dài nhất. Đã nhìn hộp thoại trên Civil 3D 2026, bản vẽ trắng Drawing1.
- **THEMMOHINH** gắn điểm, đứt gãy, đường đồng mức hoặc đường bao. **XAYMOHINH** dựng lưới: đứt gãy và đồng mức là cạnh bắt buộc; đường bao là chỗ cắt duy nhất. Không có bao thì lưới là bao lồi và dòng lệnh nói rõ. **ANTIN** ẩn hoặc hiện lưới của mô hình. **TRACAOD** lấy cao độ trên lưới.
- Kiểm tra tính toán: cạnh chéo bắt buộc cho đúng cao độ tại giữa cạnh; điểm ngoài đường bao không còn cao độ. Chưa vẽ lưới lên một bản vẽ có điểm thật.
- **BANGIS** đọc mô hình đã lưu trong bản vẽ. Chuột phải: thêm, xây dựng, ẩn/hiện, tra cao độ. Tuyến và trắc dọc vẫn chưa có đối tượng. `VEMCD` chưa có lệnh. `RAIMCD` chỉ rải khung.
- Lỗ địa hình và đám mây điểm chưa làm.

### File chính

| Khu vực | File |
|---------|------|
| Nhập điểm | `src/UI/DiemDo/`, `src/Modules/DiemDo/PointDrawService.cs` |
| Mô hình | `src/Modules/Terrain/`, `src/UI/Terrain/` |
| Bảng | `src/UI/Palette/PaletteViewModel.cs` |
| Đề cương | `docs/nghien-cuu/ADSCivil-mat-cat-doc.md` |

### Việc tiếp

- [ ] Chưa phát hành 1.8.16. Máy khác kéo mã vẫn thấy gói UPD là 1.8.14 cho đến khi đóng gói.
- [ ] Pha 2: tuyến và cọc, cao độ lấy từ lưới. Chưa vẽ mặt cắt khi chưa có Z từ lưới.
- [ ] SQL `schema_last_seen.sql` và `schema_force_logout.sql` vẫn phải chạy trên Supabase nếu chưa chạy.
- [ ] HDSD PDF và nhật ký phân trang nằm repo ksnpsc.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.16, chưa phát hành. NHAPDIEM đổi trục lúc vẽ. Mô hình địa hình không lọc cạnh dài; đứt gãy và đồng mức là cạnh bắt buộc; đường bao là chỗ cắt. BANGIS đọc mô hình trong bản vẽ. RAIMCD chỉ rải khung. VEMCD chưa có lệnh. Tiếp: pha 2 tuyến và cọc khi được yêu cầu, hoặc phát hành 1.8.16 khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-31-mo-hinh-dia-hinh.md](./2026-10-31-mo-hinh-dia-hinh.md)

---

## 2026-10-30 — Vỏ bảng BANGIS, nền xám và icon (1.8.15, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. Bump **1.8.15**. Chưa phát hành. Gói UPD trên máy chủ vẫn là 1.8.14.

### Đã chốt / đã làm

- Lệnh **BANGIS** (`ISURVEY_PALETTE`): bảng neo trái. Bốn tab Khảo sát, Khung in, UAV, Bản đồ. Cây: Điểm đo → Mô hình địa hình → Tuyến → Trắc dọc.
- Nền xám, bỏ thẻ trắng. Mỗi mục một icon nhỏ (chấm xanh, lớp xanh lá, nét cam, tờ tím). Ô dưới nhãn THUỘC TÍNH, viền đứt.
- Cây chưa đọc bản vẽ. Chuột phải: nhập/xuất điểm gọi lệnh thật. Tạo mô hình, tạo tuyến, vẽ mặt cắt chỉ báo dòng lệnh.
- Đã nhìn trên Civil 3D 2026, bản vẽ trắng Drawing1. Không mở bản vẽ người dùng.
- `RAIMCD` vẫn chỉ rải khung. `VEMCD` vẫn là tên catalog, chưa có lệnh.
- Số **1.8.15** gồm luôn phần chưa đóng gói sau bản đã phát hành 1.8.14: đăng xuất từ xa, rải khung chỉ layout, INTUYEN chọn kiểu in, bỏ DGNCFG, icon ribbon riêng, last seen.

### File chính

| Khu vực | File |
|---------|------|
| Bảng | `src/UI/Palette/` |
| Đặc tả | `docs/nghien-cuu/dac-ta-bangis-palette.md` |
| Ribbon | `src/UI/RibbonBuilder.cs` |

### Việc tiếp

- [ ] Chưa phát hành 1.8.15. Máy khác kéo mã vẫn thấy gói UPD là 1.8.14 cho đến khi đóng gói.
- [ ] Pha 1: tạo mô hình, thêm điểm/đồng mức/bao, xây dựng TIN. Cây BANGIS đọc mô hình khi pha đó xong.
- [ ] SQL `schema_last_seen.sql` và `schema_force_logout.sql` vẫn phải chạy trên Supabase nếu chưa chạy.
- [ ] HDSD PDF và nhật ký phân trang nằm repo ksnpsc.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu. iSurvey 1.8.15, chưa phát hành. BANGIS là vỏ bảng: nền xám, icon từng mục, cây chưa đọc bản vẽ. RAIMCD chỉ rải khung. VEMCD chưa có lệnh. Tiếp: pha 1 mô hình khi được yêu cầu, hoặc phát hành 1.8.15 khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-30-bangis-palette.md](./2026-10-30-bangis-palette.md)

---

## 2026-10-30 — Nghiên cứu module vẽ mặt cắt dọc (chưa code, 1.8.14)

**Máy / ngữ cảnh:** Cursor — máy văn phòng. ADS Civil NW 2026 cài tại `C:\Program Files\BZS\ADSCivil NW 2026 For Autocad` (bản quyền người dùng). Cuối phiên đầy đủ, **không bump**. Số iSurvey vẫn **1.8.14**, chưa phát hành.

### Đã chốt / đã làm

- Chỉ **học ý tưởng**. Không copy mã, icon, CUIX, mẫu `.td`, lớp `KS-TUY-*` / `KS-DHI-*`.
- Báo cáo Word đầy đủ (theo dõi triển khai): `docs/Bao_cao_phan_tich_module_ve_mat_cat_doc_iSurvey.docx`. Bản ngắn: `docs/nghien-cuu/ADSCivil-mat-cat-doc.md`. Rule: `.cursor/rules/mat-cat-doc.mdc`.
- **Thứ tự đúng (đã đối chiếu nguồn, không nhảy vẽ TD trước):** Tạo mô hình → thêm điểm/đồng mức/bao → **Xây dựng** = TIN → thêm tuyến (bám bề mặt) → phát sinh cọc (Z từ TIN) → vẽ cắt dọc → hiệu chỉnh trắc dọc.
- Tạo ≠ Xây dựng. “Vẽ lưới tam giác” chỉ hiện TIN đã build. Đồng mức vừa là **đầu vào** (breakline) vừa là **đầu ra** sau TIN.
- ADS tách Survey (điểm/DTM) và Road (tuyến/cọc/TD/TN). iSurvey có điểm + `ANTIN` ẩn/hiện lưới có sẵn; **chưa** có mô hình đặt tên / build TIN / tuyến / cọc / vẽ TD. `RAIMCD` chỉ rải khung.
- Pha khi được lệnh code: **UI bảng tab dọc** → **1 mô hình** → **2 tuyến+cọc** → **3 `VEMCD`**. Không vẽ TD khi chưa lấy Z từ lưới.
- **`RAIMCD` giữ nguyên: chỉ rải khung in.** Lệnh vẽ mặt cắt dọc là lệnh khác: **`VEMCD`**. Không dùng `RAIMCD` để vẽ.
- **Giao diện chốt:** palette neo tab dọc iSurvey (học cây trên / thuộc tính dưới / tab phải). Bốn tab của mình: **Khảo sát, Khung in, UAV, Bản đồ**. Cây Khảo sát: Điểm đo → Mô hình địa hình → Tuyến → Trắc dọc. Không copy tab Nút giao / Thoát nước / San nền / Quản lý dự án. Ribbon = lệnh một phát + nút mở bảng.

### File chính

| Khu vực | File |
|---------|------|
| Báo cáo Word (theo dõi) | `docs/Bao_cao_phan_tich_module_ve_mat_cat_doc_iSurvey.docx` |
| Báo cáo ngắn | `docs/nghien-cuu/ADSCivil-mat-cat-doc.md` |
| Rule | `.cursor/rules/mat-cat-doc.mdc` |
| Rải khung sẵn có | `src/Modules/Frame/FrameService.ProfileLayout.cs` |

### Việc tiếp

- [ ] Chưa viết lệnh. Khi code: vỏ palette (`BANGIS`) trước hoặc cùng pha 1 mô hình.
- [ ] Máy khác: `git pull`, đọc báo cáo trên; **không** cần ADS Civil để đọc ý tưởng. Cài ADS chỉ nếu muốn đối chiếu UI trên máy có bản quyền.
- [ ] Catalog: **không có CommandMethod VEMCD**. Dòng catalog trạng thái Đang làm, để khỏi nhầm với `RAIMCD`. `DGNCFG` đã ghi Bỏ.
- [ ] Cùng commit (vẫn 1.8.14, chưa đóng gói): bỏ `DGNCFG`, icon ribbon riêng, heartbeat / last seen. SQL `schema_last_seen.sql` và `schema_force_logout.sql` vẫn phải chạy trên Supabase nếu chưa chạy.
- [ ] HDSD PDF và nhật ký phân trang nằm repo **ksnpsc**, không có trong commit iSurvey này.

### Câu mở phiên sau

```text
git pull, đọc handoff đầu, docs/nghien-cuu/ADSCivil-mat-cat-doc.md và Word trong docs. Vẫn 1.8.14, không bump. RAIMCD chỉ rải khung. VEMCD là tên lệnh vẽ, chưa code. Chuỗi: mô hình → tuyến → cọc → VEMCD. UI: palette tab dọc iSurvey. Tiếp: vỏ palette rồi pha 1 mô hình khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-30-nghien-cuu-mat-cat-doc.md](./2026-10-30-nghien-cuu-mat-cat-doc.md)

---

## 2026-10-30 — Rải khung chỉ layout, in lúc INTUYEN (1.8.14, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Số phiên bản giữ **1.8.14**. Chưa phát hành. Gói trên Supabase vẫn là bản đã phát hành sáng nay. Máy này đã nạp DLL mới vào bundle cục bộ.

### Đã chốt / đã làm

- **RAIKHUNG** và **RAIMCD** chỉ dựng layout. Hộp thoại không còn kiểu in và không in PDF ngay.
- **INTUYEN** hỏi in màu hoặc in đen trắng, chèn chữ ký, đóng mộc đỏ. Chữ ký và mộc chỉ trên PDF, rồi được gỡ khỏi bản vẽ.
- Dòng chữ ký hiện chức danh đã ghi trên khung. Đã thử trên bản vẽ trắng: Tổng giám đốc, C.N.D.A, C.N.K.S, Kiểm soát, Khảo sát.
- Bỏ dòng ghi chú đầu hộp thoại in.
- Hộp thoại còn nền tối chuyển nền sáng: cập nhật, đăng nhập, xuất DGN, hệ tọa độ, trợ lý AI.
- Hướng dẫn trên ksnpsc đã có ảnh hộp thoại rải khung và hộp thoại in. Đã đẩy trang đó.

### File chính

| Khu vực | File |
|---------|------|
| Rải khung | `src/UI/Frame/RouteLayoutWindow.xaml`, `src/Modules/Frame/FrameService.RouteLayout.cs` |
| In | `src/UI/Frame/PlotPrintWindow.cs`, `src/Modules/Frame/RoutePdfPlot.cs` |
| Hộp thoại sáng | `src/UI/Account/DarkDialog.xaml`, `src/UI/Account/LoginWindow.xaml`, `src/Dgn/DgnExportWindow.xaml` |

### Việc tiếp

- [ ] Chưa phát hành. Máy khác vẫn chạy 1.8.14 đã đóng gói: hộp thoại tối và rải khung vẫn có thể in ngay.
- [ ] Các máy đang 1.8.10 trở xuống cài một lần khi AutoCAD hoặc Civil đã tắt.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Chưa nhìn lại PDF thật để đo vòng mộc 36 mm.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Vẫn 1.8.14, chưa phát hành. RAIKHUNG và RAIMCD chỉ dựng layout. INTUYEN mới hỏi in màu hoặc đen trắng, chữ ký theo chức danh trên khung, và mộc đỏ. Hướng dẫn web đã cập nhật. Tiếp: phát hành khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-30-rai-khung-in-tuyen.md](./2026-10-30-rai-khung-in-tuyen.md)

---

## 2026-10-30 — Hướng dẫn web, xuất điểm, mộc PDF (1.8.14, đã phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Gói UPD là **1.8.14**. Trang hướng dẫn nằm trên ksnpsc, đã đẩy trước bản này.

### Đã chốt / đã làm

- **HD** mở https://ksnpsc.vercel.app/huong-dan/isurvey. Không cần đăng nhập. Trang có danh sách lệnh hai cột, số La Mã, và ghi AutoCAD lẫn Civil 3D từ 2022 đến 2026.
- **XUATDIEM** chọn Point, Block, Text, MText. CSV theo dấu phân cách của máy. TXT là tab. Thập phân là dấu chấm.
- In PDF xong có nút Mở thư mục. Mộc đỏ PNG chỉ đóng lên PDF, đường kính 36 mm, rồi gỡ khỏi bản vẽ.
- Nhắp đúp khung giữ chặn EATTEDIT thêm 700 ms.
- Hộp thoại dùng nút bo tròn nền sáng.

### File chính

| Khu vực | File |
|---------|------|
| Hướng dẫn | `src/Auth/AuthModule.cs`, `src/UI/RibbonBuilder.cs` |
| Xuất điểm | `src/Modules/DiemDo/PointSelection.cs`, `src/UI/DiemDo/ExportPointsWindow.xaml` |
| Mộc và in | `src/Modules/Frame/FrameService.Stamp.cs`, `src/Modules/Frame/PdfResultDialog.cs` |
| Nút hộp thoại | `src/UI/CtaStyles.xaml` |

### Việc tiếp

- [ ] Các máy đang 1.8.10 trở xuống cài một lần khi AutoCAD hoặc Civil đã tắt. Bản đó gọi Quit() bên trong lệnh nên không tự đóng được.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu.
- [ ] Chưa nhìn lại PDF thật để đo vòng mộc 36 mm và hộp EATTEDIT sau 700 ms.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Đã phát hành 1.8.14: HD mở hướng dẫn trên web, XUATDIEM nhận chữ và block, in PDF có nút Mở thư mục và mộc đỏ chỉ trên file in. Máy đang 1.8.10 trở xuống cần cài một lần khi CAD đã tắt. Tiếp: Alignment cho RAIKHUNG khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-30-hdsd-xuat-diem-moc.md](./2026-10-30-hdsd-xuat-diem-moc.md)

---

## 2026-10-29 — Hỏi lưu ngay sau khi giải nén (1.8.13, đã phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Gói UPD là **1.8.13**.

### Đã chốt / đã làm

- 1.8.12 đã cài được sau khi bấm No, nhưng hộp hỏi lưu xuất hiện khoảng 8 giây sau khi giải nén vì helper bỏ lỡ tín hiệu lệnh đã kết thúc.
- 1.8.13 ghi một mã riêng cho lần đóng đó. Helper thấy mã là đóng ngay.

### File chính

| Khu vực | File |
|---------|------|
| Tín hiệu đóng | `src/Auth/UpdateApplyService.cs`, `deploy/Apply-iSurveyUpdate.ps1` |

### Việc tiếp

- [ ] Các máy đang 1.8.10 trở xuống cài 1.8.13 khi Civil đã tắt. Bản đó gọi Quit() bên trong lệnh nên không tự đóng được.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Đã phát hành 1.8.13: UPD đóng Civil ngay sau khi giải nén, như bấm nút đóng, chọn không lưu vẫn cài. Máy đang 1.8.10 trở xuống cần cài một lần khi Civil đã tắt. Tiếp: Alignment cho RAIKHUNG khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-29-nhap-xuat-diem.md](./2026-10-29-nhap-xuat-diem.md)

---

## 2026-10-29 — Cài tiếp sau khi không lưu (1.8.12, đã phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Gói UPD là **1.8.12**.

### Đã chốt / đã làm

- UPD 1.8.11 đã đóng Civil và hiện «Save changes to Drawing1.dwg?». Bấm No thì Civil còn khoảng 3 giây mới tắt. Helper tưởng là hủy nên không cài.
- 1.8.12 đợi Civil tắt hẳn sau câu trả lời đó rồi cài ngay. Bấm Cancel (Civil vẫn dùng được) thì không cài.
- Đã chạy UPD trên bản vẽ mới, bấm không lưu, không ghi file Drawing1.

### File chính

| Khu vực | File |
|---------|------|
| Helper đóng và cài | `deploy/Apply-iSurveyUpdate.ps1` |

### Việc tiếp

- [ ] Các máy đang bản cũ cài 1.8.12 khi Civil đã tắt. Bản 1.8.10 trở xuống tự kẹt ở bước đóng, không tự vượt qua được.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Đã phát hành 1.8.12: UPD đóng Civil như bấm nút đóng, chọn không lưu vẫn cài. Máy đang bản cũ cần cài một lần khi Civil đã tắt. Tiếp: Alignment cho RAIKHUNG khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-29-nhap-xuat-diem.md](./2026-10-29-nhap-xuat-diem.md)

---

## 2026-10-29 — Đóng Civil khi cập nhật (1.8.11, đã phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Sửa lỗi UPD vừa gặp trên bản 1.8.10. Gói UPD là **1.8.11**.

### Đã chốt / đã làm

- Tải và giải nén 1.8.10 đã xong. `Application.Quit()` gọi bên trong lệnh UPD không thoát Civil: giao diện hết phản hồi, helper chờ đúng 4 phút rồi báo PID còn mở.
- Bản 1.8.11 không gọi `Quit()` trong lệnh. Khi lệnh kết thúc, helper gửi cùng thông điệp nút đóng. Đã thử trên bản vẽ mới: hộp thoại hiện «Save changes to Drawing1.dwg?» với Yes / No / Cancel trong khoảng một giây. Chọn No thì Civil tắt. Không lưu bản vẽ đó.
- Máy đang cài bản cũ không tự vượt qua bước đóng. Cài 1.8.11 một lần khi Civil đã tắt, các lần UPD sau mới đóng đúng.

### File chính

| Khu vực | File |
|---------|------|
| Lệnh UPD | `src/Auth/AuthModule.cs` |
| Helper đóng và cài | `deploy/Apply-iSurveyUpdate.ps1` |

### Việc tiếp

- [ ] Các máy khác cài 1.8.11 khi Civil đã tắt, rồi các lần sau dùng UPD.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Đã phát hành 1.8.11: UPD đóng Civil như bấm nút đóng, bản vẽ chưa lưu thì hỏi lưu, tắt xong thì cài ngay. Tiếp: Alignment cho RAIKHUNG khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-29-nhap-xuat-diem.md](./2026-10-29-nhap-xuat-diem.md)

---

## 2026-10-29 — Nhập xuất điểm đo, STT (1.8.10, đã phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ và phát hành. Gói UPD là **1.8.10**.

### Đã chốt / đã làm

- **NHAPDIEM** (`ND`): đọc CSV/TXT, nhận X khi có 7 chữ số và Y khi có 6. Dấu điểm, tên và cao độ mỗi cái một layer (`iSurvey_DiemDo`, `iSurvey_DiemDo_Ten`, `iSurvey_DiemDo_CaoDo`). Tạo xong thì zoom extents. Đã xem 5 điểm trên bản vẽ mới, rồi đóng không lưu.
- **XUATDIEM** (`XD`): cột cách nhau bằng chấm phẩy, thập phân là dấu chấm, mặc định 3 số lẻ. Tên xếp số nhỏ đến lớn rồi A–Z. Đã mở lại bằng Excel: tọa độ giữ phần thập phân, không bị dính thành số nguyên.
- **STT**: chữ và vòng tròn trên layer `iSurvey_STT`. Đối tượng cũ trên `KS-STT` không đổi.
- Lệnh tắt thêm cho lệnh đã có: `UG`, `AK`, `AD`, `SK`, `AIC`, `ND`, `XD`. Hai lệnh rải khung dùng để kiểm thử đã bỏ.
- Danh sách lệnh đã có đủ ba dòng. Không cần ghi chú thêm. Số phiên bản trên ba dòng đó là 1.8.10, vì 1.8.9 đã phát hành trước khi có các lệnh này.

### File chính

| Khu vực | File |
|---------|------|
| Nhập / xuất điểm | `src/Modules/DiemDo/`, `src/UI/DiemDo/` |
| Layer | `src/Core/iSurveyLayers.cs` |
| STT | `src/Modules/Tuyen/SequenceNumberService.cs` |
| Lệnh tắt | `src/CommandAliases.cs`, `src/UI/RibbonBuilder.cs` |
| Catalog | `docs/Danh_sach_lenh_iSurvey.xlsx` |

### Việc tiếp

- [ ] Các máy khác chạy **UPD** để lấy 1.8.10.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Đã phát hành 1.8.10: nhập điểm đo, xuất điểm đo, và STT trên layer iSurvey_STT. UPD lấy bản này. Tiếp: Alignment cho RAIKHUNG khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-29-nhap-xuat-diem.md](./2026-10-29-nhap-xuat-diem.md)

---

## 2026-10-28 — Kiểu in, Excel, lề mặt cắt (1.8.9, đã phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ và phát hành. Gói UPD là **1.8.9**.

### Đã chốt / đã làm

- **Kiểu in:** hộp thoại có In màu (`acad.ctb`) và In đen trắng (`monochrome.ctb`). Không sửa hai file `.ctb` của máy. RAIKHUNG và RAIMCD nhớ lựa chọn. INTUYEN in lại đúng bảng nét đang gắn trên layout.
- **Nhập Excel/CSV:** cột STT là mã, cột Nội dung là giá trị. Ngày `10/2026` đọc đúng, không thành số serial. Đã thử cả `.xlsx` và `.xls` trên hộp thoại rồi hủy, không tạo layout.
- **RAIMCD:** trục đứng lùi 2,5 m so với điểm chọn. Layout che phần trái và phần dưới điểm chọn bằng mặt nạ, không xóa Model. Đã xem trên bản sao MCD2: thước cao độ và nét đứng hiện lại. File gốc trong `docs\MCD` không đổi và không đưa vào git.
- **Hộp thoại:** hai cột, cao vừa nội dung, 25 ô hiện hết, không cuộn. Ô dài có dấu `...`, rê chuột thì thấy đủ câu.
- Bản 1.8.8 (nét PDF 0,05 mm, chữ đọc ngang, nhớ logo và chữ ký) chưa từng lên Supabase. Gói 1.8.9 mang theo các phần đó.

### File chính

| Khu vực | File |
|---------|------|
| Kiểu in | `src/Modules/Frame/ThinPlotStyle.cs`, `RoutePdfPlot.cs`, `FrameService.RouteLayout.cs`, `FrameService.ProfileLayout.cs` |
| Nhập Excel | `src/Modules/Frame/FrameSheetImport.cs`, `RouteLayoutWindow.xaml.cs` |
| Hộp thoại | `src/UI/Frame/RouteLayoutWindow.xaml` |
| Mặt cắt | `src/Modules/Frame/FrameService.ProfileLayout.cs` |

### Việc tiếp

- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu.
- [ ] Các máy khác chạy **UPD** để lấy 1.8.9.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Đã phát hành 1.8.9: kiểu in màu hoặc đen trắng, nhập Excel khung tên, lề mặt cắt dọc. UPD lấy bản này. Tiếp: Alignment cho RAIKHUNG khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-28-kieu-in-excel.md](./2026-10-28-kieu-in-excel.md)

---

## Đã chốt — không hỏi lại

- Chuẩn hóa DGN theo TT 26/2024 và QCVN 72: user bỏ ngày 2026-10-23. Không làm bảng Level, màu, font theo quy chuẩn.
- Ô DỰ ÁN mặc định (thuộc tính `DU_AN`): `Đường dây và TBA 110KV KCN Minh Châu`.

---

## 2026-10-28 — Nét PDF, chữ layout, nhớ chữ ký (1.8.8, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ. Nguồn đánh số **1.8.8**. Chưa phát hành. UPD các máy vẫn là 1.8.7.

### Đã chốt / đã làm

- **Nét PDF:** RAIKHUNG, RAIMCD và INTUYEN gắn bảng `iSurvey_005.ctb`. Cả 255 màu in nét 0.05 mm. Màu và kiểu nét theo đối tượng. Không sửa `acad.ctb` và không sửa file pc3. Đã in thử năm đường nét gốc 0.18–0.70 mm, PDF còn khoảng 0.05 mm.
- **Chữ trên layout:** TEXT, MTEXT và thuộc tính trong vùng tờ RAIKHUNG đọc ngang khi xem layout. Góc và chiều cao trong Model không đổi. Sửa bên Model thì tờ in theo. Nhãn mảnh và chữ ngoài tờ không annotative.
- **Logo và chữ ký:** nhớ trong từng file. Lần rải sau dùng lại cho đến khi đổi ảnh, đổi file chữ ký, hoặc bấm Xóa chữ ký. File mới không kéo theo. Đã rải hai lần trong một bản vẽ thử (mỗi layout một chữ ký, logo đã thay) và một file mới thì trống. Đóng không lưu.
- Phần RAIKHUNG, INTUYEN và RAIMCD đã có trong nguồn từ 2026-10-27 nay nằm trong 1.8.8.

### File chính

| Khu vực | File |
|---------|------|
| Nét in | `src/Modules/Frame/ThinPlotStyle.cs`, `src/PlotStyles/iSurvey_005.ctb`, `RoutePdfPlot.cs` |
| Chữ layout, nhớ logo và chữ ký | `FrameService.RouteLayout.cs`, `FrameMemory.cs`, `LogoReplaceService.cs`, `FrameService.FrameEdit.cs`, `FrameService.ProfileLayout.cs` |
| Hộp thoại | `src/UI/Frame/RouteLayoutWindow.xaml.cs` |

### Việc tiếp

- [ ] Phát hành 1.8.8 khi được yêu cầu, rồi các máy **UPD**.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Nét polyline có độ rộng hình học không đổi theo bảng màu. Nếu tờ in vẫn dày ở một số nét, kiểm tra độ rộng polyline.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Nguồn 1.8.8 có nét PDF 0.05 mm, chữ đọc ngang trên layout, và nhớ logo cùng chữ ký trong từng file. Chưa phát hành, UPD vẫn 1.8.7. Tiếp: phát hành khi được yêu cầu.
```

**Lưu trữ ngày:** [2026-10-28-net-chu-ky.md](./2026-10-28-net-chu-ky.md)

---

## 2026-10-27 — RAIKHUNG, RAIMCD (vẫn 1.8.7, chưa phát hành)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ, **không bump phiên bản, không phát hành**. Gói UPD vẫn là 1.8.7. DLL trên máy này đã là bản mới (bundle 2025).

### Đã chốt / đã làm

- **RAIKHUNG** thay **DANTRANG**. Alias `CATTUYEN` bỏ. Hộp thoại: một hàng khổ giấy và lưới; tiêu đề «2. THÔNG TIN KHUNG TÊN»; cột STT và tiêu đề bảng căn giữa; đầu cột «Nội dung» không có dấu hai chấm; không thanh cuộn. Tick «Tự động gộp, xuất pdf sau khi tạo» màu xanh, bật sẵn khi tạo mới. Lệnh nhanh không tự in PDF. Đã chọn file chữ ký thì nút thành **Xóa chữ ký**. Nhấp đúp khung mở hộp sửa thông tin.
- **INTUYEN** hỏi `1` khung đang chọn, `2` tất cả. Có cửa sổ tiến trình. In được cả layout `MatCat_Doc`.
- **RAIMCD**: một điểm, góc dưới-trái hàng cuối cần in (thường là Khoảng cách cộng dồn). Tỷ lệ ghi trên khung là `1/500; 1/5000` (viewport khóa 1:5000), hoặc `1/200; 1/2000`. Không ghi `1/100; 1/1000`. Cao quá khổ thì lên A3 → A2 → A1 → A0, giữ tỷ lệ. Layout `MatCat_Doc`. Mặt đất ở khoảng trên-giữa khung. Góc trái sát mép trong khung (cách khoảng 2 mm). Ô tỷ lệ rộng đủ chữ. Đã xem trên bản sao MCD1 (A2) và MCD2 (A3), đóng không lưu. File gốc trong `docs\MCD` không đổi và không đưa vào git.

### File chính

| Khu vực | File |
|---------|------|
| Rải khung tuyến | `src/UI/Frame/RouteLayoutWindow.*`, `src/Modules/Frame/FrameService.RouteLayout.cs`, `RoutePdfPlot.cs`, `PlotProgressWindow.cs` |
| Sửa khung, nhấp đúp | `FrameDoubleClick.cs`, `FrameService.FrameEdit.cs` |
| Mặt cắt dọc | `src/Modules/Frame/FrameService.ProfileLayout.cs` |
| Lệnh, ribbon | `CommandAliases.cs`, `RibbonBuilder.cs`, `ActivityPhrases.cs` |

### Việc tiếp

- [ ] Phát hành khi được yêu cầu (khi đó mới bump phiên bản), rồi các máy **UPD**.
- [ ] Alignment Civil làm đầu vào RAIKHUNG: chưa thử.
- [ ] Mẫu mặt cắt `docs\MCD` chỉ có trên máy này.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. Nguồn đã có RAIKHUNG, INTUYEN chọn khung, và RAIMCD, nhưng gói cài vẫn 1.8.7, chưa phát hành. Tiếp: phát hành khi được yêu cầu, hoặc thử Alignment cho RAIKHUNG.
```

**Lưu trữ ngày:** [2026-10-27-raikhung-raimcd.md](./2026-10-27-raikhung-raimcd.md)

---

## 2026-10-27 — DANTRANG hộp thoại + đăng xuất từ xa (1.8.7)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; phát hành **1.8.7**. SQL đăng xuất từ xa đã chạy trên Supabase (lần đầu lỗi view, chạy lại thì Success).

### Đã chốt / đã làm

- **DANTRANG:** hai cột khổ giấy và lưới. Nhập TXT/CSV (`MÃ;nội dung`). Nút **Chèn chữ ký** trên Họ tên 1–5, đặt nét vào ô trống bên phải tên. Hộp “Dàn trang in đã xong”. Tên PDF `tên bản vẽ-yyyyMMdd-HHmm`. Tick in PDF tắt sẵn. Đã xem trên bản vẽ trắng `Drawing1`, đóng không lưu. Không mở bản vẽ tuyến.
- **INTUYEN:** in lại layout `BanDo_Tuyen` đã có. Hộp lưu PDF hiện tên đúng; đã Cancel, không ghi file. Nhiều layout thì chọn bằng số `1`, `2`. Ghi đè layout cũng bằng `1` / `2`.
- **Đăng xuất từ xa:** khác với Khóa. Cờ `force_logout` trên `isurvey_licenses`. Plugin 1.8.7 hỏi khoảng mỗi 2 phút, xóa giấy phép cục bộ, không trả suất máy. Đăng nhập lại thì xóa cờ. Nút **Đăng xuất** nằm ở ksnpsc (commit riêng repo đó). Bản 1.8.6 không nghe cờ.
- Quy tắc Cursor: tự mở Civil kiểm tra trước khi xong (`.cursor/rules/kiem-tra-civil.mdc`).

### File chính

| Khu vực | File |
|---------|------|
| Dàn trang | `src/UI/Frame/RouteLayoutWindow.*`, `src/Modules/Frame/FrameService.RouteLayout.cs`, `RouteLayoutOptions.cs` |
| Đăng xuất từ xa | `src/Auth/AuthManager.cs`, `LicenseRechecker.cs`, `SupabaseAuthClient.cs`, `deploy/supabase/schema_force_logout.sql` |
| Trang quản trị | repo `ksnpsc`: `IsurveyAdminPanel.js`, `api/isurvey/licenses/route.js` |

### Việc tiếp

- [ ] Máy này và máy khác: **UPD** lên 1.8.7. Máy còn helper cũ: cài tay zip một lần.
- [ ] Trang quản trị: sau khi ksnpsc lên Vercel, tab Thiết bị có nút Đăng xuất. Thử trên một máy đã UPD, không thử trên bản vẽ đang làm.
- [ ] Alignment Civil làm đầu vào DANTRANG: chưa thử.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. iSurvey 1.8.7 đã phát hành: DANTRANG nhập khung tên và chữ ký, INTUYEN in lại layout, đăng xuất từ xa. SQL đã chạy. Tiếp: UPD các máy, hoặc thử nút Đăng xuất trên trang quản trị.
```

**Lưu trữ ngày:** [2026-10-27-dantrang-dang-xuat.md](./2026-10-27-dantrang-dang-xuat.md)

---

## 2026-10-27 — DANTRANG + sửa UPD (1.8.6)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; phát hành **1.8.6**.

### Đã chốt / đã làm

- **DANTRANG** (`ISURVEY_ROUTE_SHEETS`): một layout `BanDo_Tuyen` lưới khung + viewport xoay; thuật toán cắt mảnh giữ nguyên. `CATTUYEN` vẫn nhận. Hộp thoại: khổ, tỷ lệ (có 1/10000), chồng gối, Hàng/Cột/Cách, kích đúp sửa ô, Ẩn/Thay logo STT 1 và 5, in PDF gộp. User đã xem bản vẽ và hài lòng.
- **UPD:** đóng hộp thoại rồi mới `Quit` (tránh treo). Helper đợi nhả DLL, cài, ghi `update_result` + `update.log`, mở lại Civil. Hộp thoại: phiên bản hiện tại → mới, tính năng mới, Chi tiết, Cập nhật ngay / Đóng.
- Không gộp với `DUOITUYEN` (cắt dải 100 m mỗi bên trên Model để dựng mặt cắt dọc).

### File chính

| Khu vực | File |
|---------|------|
| Dàn trang | `src/Modules/Frame/FrameService.RouteLayout.cs`, `RouteGeometry.cs`, `RouteLayoutOptions.cs`, `RoutePdfPlot.cs`, `src/UI/Frame/RouteLayoutWindow.*` |
| Logo | `LogoReplaceService.cs`, `TitleBlockFit.cs` |
| Cập nhật | `UpdateWindow.*`, `UpdateApplyService.cs`, `AuthModule.cs`, `deploy/Apply-iSurveyUpdate.ps1` |

### Việc tiếp

- [ ] Máy khác: **UPD** lên 1.8.6. Máy còn helper cũ (treo): cài tay zip Setup một lần.
- [ ] Mở Civil, gõ `UPD`: máy này (đã 1.8.6) báo đã mới nhất.
- [ ] Alignment Civil làm đầu vào DANTRANG: chưa thử.
- [ ] Lệnh in PDF riêng khi layout đã có: chưa làm.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. iSurvey 1.8.6 đã phát hành: DANTRANG dàn trang in, UPD không treo và ghi kết quả cài. Tiếp: máy khác UPD, hoặc thử Alignment / in PDF riêng.
```

**Lưu trữ ngày:** [2026-10-27-dantrang-upd.md](./2026-10-27-dantrang-upd.md)

---

## 2026-10-26 — Ẩn riêng logo khung tên (1.8.5)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; bản **1.8.5** đã lên git, chưa phát hành gói cài.

### Đã chốt / đã làm

- **ANLOGO** hỏi bằng số: `1` logo chủ đầu tư, `2` logo đơn vị thiết kế. `ANLOGO1` / `ANLOGO2` không hỏi. Hộp F12 không nhận chữ có dấu cách, nên không đưa «Chủ đầu tư» vào mục chọn.
- Nét logo nằm trong khối `KB_LOGO_EVN` trên lớp `KB_LOGO_VE`. Lệnh chuyển nét về lớp 0 rồi tách hai hình chèn sang `KB_LOGO_CDT` và `KB_LOGO_TK`. Tắt một lớp không mất logo kia.
- Đã thử `ANLOGO2` trên bản sao `KhungBanDo_Chuan.dwg` (file tạm, không phải bản vẽ Tuyên Quang): logo EVN ở ô chủ đầu tư còn, logo ở ô đơn vị thiết kế mất.
- **CODAN** co `CHU_DAU_TU` và `DAI_DIEN_CDT` về một dòng. Chưa nhìn trên bản vẽ Tuyên Quang.
- DLL 2025 trên máy này là bản có lệnh mới. Máy khác chưa nhận vì chưa phát hành.

### File chính

| Khu vực | File |
|---------|------|
| Ẩn logo, co chữ | `src/Modules/Frame/TitleBlockFit.cs`, `FrameService.cs`, `CommandAliases.cs` |
| Nhật ký | `src/Auth/ActivityPhrases.cs` |

### Việc tiếp

- [ ] Mở bản vẽ Tuyên Quang, gõ `ANLOGO2`. Logo đơn vị thiết kế mất, logo EVN ở chủ đầu tư còn.
- [ ] Gõ `CODAN` nếu tên đại diện chủ đầu tư vẫn hai dòng.
- [ ] Phát hành 1.8.5 khi được yêu cầu, rồi máy khác dùng **UPD**.
- [ ] Mở Civil, chạy `ISURVEY_MAP_SAT`, nhấn F12: thấy Xem lướt và Ghép ảnh HD.
- [ ] Thử D2C trên bản sao file `.dgn`.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. iSurvey 1.8.5 đã trên git, chưa phát hành. ANLOGO2 ẩn logo đơn vị thiết kế, logo EVN chủ đầu tư giữ nguyên. Tiếp: mở bản vẽ Tuyên Quang chạy ANLOGO2, hoặc phát hành 1.8.5.
```

**Lưu trữ ngày:** [2026-10-26-an-logo-khung-ten.md](./2026-10-26-an-logo-khung-ten.md)

---

## 2026-10-23 — Hộp F12 và nhật ký chi tiết (1.8.4)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; phát hành **1.8.4**. DLL 2025 đã chép vào bundle máy này lúc Civil đóng, trước khi bump số phiên bản trong file; bản phát hành là 1.8.4.

### Đã chốt / đã làm

- **F12:** CAD 2025/2026 biến `[chữ]` thành mục chọn, nên `ISURVEY_MAP_SAT` chỉ hiện «1» và «iSurvey». Câu nhắc bỏ ngoặc vuông. Hộp F12 hiện **Xem lướt** / **Ghép ảnh HD** (gõ 1 hoặc 2 vẫn được), zoom 18/19/20, cắt UAV, xoay khung, lưới. CAD 2022 vốn in cả câu nên không lộ lỗi này. Chưa mở lại Civil sau khi chép DLL để nhìn hộp F12.
- **Nhật ký:** ghi một dòng khi lệnh xong, kèm tên file, bản vẽ, zoom, số tile hoặc số đối tượng. Xem lướt không có một file ảnh; ghép HD ghi tên `.jpg`. Trang quản trị (ksnpsc `4ce8b6f`) hiện phần `note`. Dòng cũ không có số liệu vì lúc đó chưa lưu.
- Máy này đã nhận DLL mới trong `%AppData%\Autodesk\ApplicationPlugins\iSurvey.bundle\Contents\Win64\2025` trước lúc đóng gói 1.8.4. Máy khác dùng **UPD**.

### File chính

| Khu vực | File |
|---------|------|
| Hộp F12 | `src/Modules/Map/MapModule.cs`, `HdMosaicWorkflow.cs`, `FrameService.cs`, `UavImageService.cs` |
| Nhật ký | `src/Auth/ActivityLogger.cs`, `ActivityPhrases.cs`, `AuthManager.cs` |
| Trang quản trị | repo `ksnpsc`, `src/lib/isurvey/activityLabels.js` (commit `4ce8b6f`) |

### Việc tiếp

- [ ] Mở Civil 2026, chạy `ISURVEY_MAP_SAT`, nhấn F12: thấy Xem lướt và Ghép ảnh HD. Chạy xong một lần rồi xem nhật ký có tên bản vẽ và số tile.
- [ ] Máy khác: **UPD** để nhận 1.8.4.
- [ ] Thử D2C trên bản sao file `.dgn`: ghép vào bản vẽ đang mở, rồi chế độ rời.
- [ ] Bản vẽ đã chèn khung cũ: `PURGE` block `KB_A*` rồi chèn lại để thấy tên dự án mới.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. iSurvey 1.8.4 — hộp F12 hiện đúng lựa chọn, nhật ký ghi tên file và số liệu khi lệnh xong. Tiếp: mở Civil kiểm tra F12 và một dòng nhật ký, hoặc thử nhập DGN thật trên bản sao.
```

**Lưu trữ ngày:** [2026-10-23-f12-nhat-ky.md](./2026-10-23-f12-nhat-ky.md)

---

## 2026-10-23 — CAD 2022, seed V8, khung tên, hộp thoại Nhập DGN (1.8.3)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; phát hành **1.8.3**. Không có AutoCAD 2022 trên máy này.

### Đã chốt / đã làm

- **CAD 2022–2024** dùng một DLL `Contents/Win64/2023` build từ API 2022 (R24.1–R24.3). 2025–2027 giữ DLL riêng.
- **C2D:** bốn seed trong `src/Seeds` (V7 2D/3D và V8 2D/3D) đi theo bộ cài. Seed V8 là seed mét, không phải seed theo từng kinh tuyến.
- **D2C:** nhãn «Ghép thành một file .dwg» / «Rời từng file .dwg», tiền tố mặc định `iSurvey_`, bảng tệp có lưới mờ. Đã xem hộp thoại trên Civil 2026. Chưa nhập một file DGN thật.
- **KHUNG / KHUNGBV:** ô DỰ ÁN mặc định «Đường dây và TBA 110KV KCN Minh Châu». Bản vẽ đã có block `KB_A*` cũ cần `PURGE` rồi chèn lại.
- `CAI_DAT.txt`: thêm năm 2022; bỏ dòng admin giấy phép Supabase.

### File chính

| Khu vực | File |
|---------|------|
| CAD 2022 | `iSurvey.csproj`, `deploy/iSurvey.bundle/PackageContents.xml` |
| Seed V8 | `src/Seeds/VN2000_Seed2D_V8.dgn`, `VN2000_Seed3D_V8.dgn` |
| Nhập DGN | `src/Dgn/DgnImportWindow.xaml`, `DgnImportWindow.xaml.cs`, `DgnImportOptions.cs` |
| Khung tên | `src/Templates/KhungBanDo_Chuan.dwg`, `src/Modules/Frame/FrameService.cs` |
| Cài đặt | `deploy/CAI_DAT.txt` |

### Việc tiếp

- [ ] Máy khác: **UPD / Kiểm Tra Cập Nhật** để nhận 1.8.3 (đợi cache khoảng 60 giây). Máy AutoCAD 2022 cài bản này rồi mở CAD để xác nhận tab iSurvey.
- [ ] Thử D2C trên bản sao file `.dgn`: ghép vào bản vẽ đang mở, rồi chế độ rời.
- [ ] Bản vẽ đã chèn khung cũ: `PURGE` block `KB_A*` rồi chèn lại để thấy tên dự án mới.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. iSurvey 1.8.3 — CAD 2022, seed V8 đi kèm, ô DỰ ÁN mặc định, hộp thoại Nhập DGN (iSurvey_). Tiếp: thử nhập DGN thật trên bản sao, hoặc xác nhận tab iSurvey trên AutoCAD 2022.
```

**Lưu trữ ngày:** [2026-10-23-cad2022-seed-khung.md](./2026-10-23-cad2022-seed-khung.md)

---

## 2026-10-22 — Nhập TAB, GDAL dùng chung, hộp thoại Nhập DGN (1.8.2)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; phát hành **1.8.2**. Bản **1.8.1** (TAB + GDAL dùng chung) đã có trên Supabase từ sớm hơn trong ngày; mã nguồn của phần đó vào git cùng commit 1.8.2.

### Đã chốt / đã làm

**1.8.1 (đã phát hành trước, mã nguồn commit cùng 1.8.2):**
- **T2C** nhập MapInfo TAB: hatch đặc theo màu MapInfo, layer `TAB_[MDSD]`, nhãn trên `TAB_LABELS`. Đổi TM ➔ TM bằng ProjNET khi kinh tuyến khác bản vẽ.
- Native GDAL một bản: `Contents/SharedDependencies/GdalNative`. Setup khoảng 40 MB. `TabGdal` nạp từ thư mục dùng chung.

**1.8.2 — Nhập DGN (D2C):**
- Hộp thoại nền sáng: bảng nhiều tệp (Thêm / Lên / Xuống / Xóa, cột STT, Tên tệp, Đường dẫn, Kích thước).
- Mặc định **ghép tọa độ** vào Model Space bản vẽ đang mở (không tạo bản vẽ mới). **Rời:** mỗi tệp một `.dwg` cùng thư mục.
- Layer: giữ Level gốc hoặc tiền tố `DGN_`. Bỏ mục ánh xạ JSON trên UI. TCVN3 bật, Explode Cell tắt. Dọn rác luôn chạy. Zoom Extents một lần ở tệp cuối khi ghép.
- Đã mở hộp thoại trên Civil 3D 2026 (`Drawing1.dwg` trống) và đối chiếu bố cục. Chưa chạy nhập một file DGN thật trong phiên này.

### File chính

| Khu vực | File |
|---------|------|
| Hộp thoại DGN | `src/Dgn/DgnImportWindow.xaml`, `DgnImportWindow.xaml.cs` |
| Ghép vào bản vẽ hiện hành | `src/Dgn/DgnBatchService.cs`, `DgnModule.cs`, `DgnImportOptions.cs` |
| TAB / GDAL | `src/Modules/Import/TabGdal.cs`, `deploy/build-bundle.ps1` |
| Phiên bản | `iSurvey.csproj`, `PackageContents.xml` |

### Việc tiếp

- [ ] Thử D2C trên bản sao file `.dgn`: ghép nhiều tệp vào một bản vẽ, rồi chế độ rời.
- [ ] Máy khác: **UPD / Kiểm Tra Cập Nhật** để nhận 1.8.2 (đợi cache khoảng 60 giây).
- [ ] Chuẩn hóa DGN theo quy chuẩn (khối NHẮC USER) vẫn hoãn. Bảng JSON không còn trên hộp thoại nhập.

### Câu mở phiên sau

```text
git pull, đọc handoff và tiếp tục. iSurvey 1.8.2 — hộp thoại Nhập DGN (ghép vào bản vẽ hiện hành hoặc tách .dwg). Tiếp: thử D2C trên bản sao file DGN thật.
```

**Lưu trữ ngày:** [2026-10-22-nhap-dgn.md](./2026-10-22-nhap-dgn.md)

---

## 2026-10-21 — Khung bản đồ / bản vẽ kỹ thuật, DUOITUYEN, trợ lý AI (1.8.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; bump **1.8.0**. Mọi tính năng đã test thật trong Civil 3D 2026 (trên bản sao / bản vẽ mới).

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.8.0):**
- **`KHUNG` (`ISURVEY_KHUNG`)** khung bản đồ và **`KHUNGBV` (`ISURVEY_KHUNG_BV`)** khung bản vẽ kỹ thuật: A0–A4, 1/200…1/5000, TCVN 7285:2003; khung tên điền sẵn từ `INFOR.txt` + **logo EVN NPC vector** (chữ từ đường viền font Helvetica Black VU, không phụ thuộc font máy khác); KHUNG vẽ thêm lưới tọa độ CAD / mũi tên Bắc / thước tỷ lệ. 2 nút mới ở panel "Khung & Cắt Bình Đồ".
- **`DUOITUYEN`:** chọn tim tuyến bất kỳ + điểm đầu bắt buộc (DD, G1…Gn, DC), dải chữ nhật liền mạch, bảng góc `.txt` `P 43 34 53`.
- **Trợ lý AI (Admin-only):** `AIA` / `execute_cad` (đã code từ trước, nay đưa vào commit này).
- **FILEDIA/CMDDIA = 0** tự đặt lại 1 khi nạp add-in (lỗi do script test cũ của AI để lại).
- Đã `build-bundle.ps1 -Install` (3 target, 0 lỗi) và test trên Civil; **chưa** build Setup / upload Storage 1.8.0.

### File chính

| Khu vực | File |
|---------|------|
| Khung | `src/Modules/Frame/FrameService.cs`, `src/Templates/KhungBanDo_Chuan.dwg`, `docs/KhungBD/` (INFOR.txt, LogoEVN.png, mẫu) |
| Duỗi tuyến | `src/Modules/Tuyen/StripMapService.cs` |
| Trợ lý AI | `src/Modules/Ai/*`, `src/UI/Ai/*`, `docs/Huong_dan_Tro_ly_AI.md` |
| UI / đăng ký | `src/UI/RibbonBuilder.cs`, `RibbonIcons.cs`, `src/CommandAliases.cs`, `src/Main.cs`, `PackageContents.xml`, `iSurvey.csproj`, `build-bundle.ps1` |
| Chi tiết phiên | [2026-10-21-khung-ban-do-duoi-tuyen.md](./2026-10-21-khung-ban-do-duoi-tuyen.md) |

### Việc tiếp

- [ ] User mở lại Civil → kiểm 2 nút ribbon **Khung Bản Đồ** / **Khung Bản Vẽ Kỹ Thuật** (chưa nhìn thấy bằng mắt); thử `KHUNG` / `KHUNGBV` trên bản vẽ thật. Bản vẽ đã có block `KB_A*` cũ: `PURGE` trước.
- [x] Ô "DỰ ÁN" mặc định: `Đường dây và TBA 110KV KCN Minh Châu` (2026-10-23).
- [ ] Ý tưởng: lệnh nhập logo khác (ảnh/DWG → vector); form nhỏ chọn khổ/tỷ lệ/xoay cho KHUNG (user hiện chọn chỉ bật F12).
- [ ] Phát hành 1.8.0: `.\deploy\publish-release.ps1 -Notes "..."` (cần `ISURVEY_SERVICE_ROLE_KEY`); cập nhật `docs/Danh_sach_lenh_iSurvey.xlsx` (chưa thêm KHUNG, KHUNGBV, DUOITUYEN, AIA).
- [ ] **Nhắc user (đầu phiên):** chuẩn hóa DGN theo quy chuẩn (khối NHẮC USER) — vẫn hoãn. Từ nay mọi script test phải trả `FILEDIA`/`CMDDIA` về giá trị cũ.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu và khối NHẮC USER). iSurvey 1.8.0 — KHUNG/KHUNGBV (khung chuẩn + logo vector), DUOITUYEN, trợ lý AI. Tiếp: kiểm nút ribbon khung trên Civil, chốt ô DỰ ÁN, hoặc phát hành 1.8.0 / nhắc chuẩn hóa DGN.
```

**Lưu trữ ngày:** [2026-10-21-khung-ban-do-duoi-tuyen.md](./2026-10-21-khung-ban-do-duoi-tuyen.md)

---

## 2026-10-19 (đêm) — Cập nhật tự tải + thoát CAD + tự cài (1.7.2)

**Máy / ngữ cảnh:** Cursor — máy có AutoCAD 2023. Cuối phiên đầy đủ; bump **1.7.2**. User đã cài thử build cục bộ (luồng UPD mới).

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.7.2):**
- **UPD / `ISURVEY_UPDATE`:** có bản mới → tải zip Setup → bắt buộc thoát AutoCAD/Civil → helper `Apply-iSurveyUpdate.ps1` chạy `Install-iSurvey.ps1` khi CAD đã đóng → báo hoàn tất. Không cài đè khi DLL còn khóa.
- Lỗi tải: vẫn mở link thủ công nếu cần. Nhật ký `update_download` / `update_apply` (gửi trước khi Quit).
- Đã build Setup `deploy/output/iSurvey-Setup-1.7.2.zip` + `release/version.json`; đã cài bundle local. **Chưa upload Storage** (máy này thiếu `ISURVEY_SERVICE_ROLE_KEY`).

### File chính

| Khu vực | File |
|---------|------|
| Update | `src/Auth/UpdateApplyService.cs`, `AuthModule.cs` (`ISURVEY_UPDATE`) |
| Helper | `deploy/Apply-iSurveyUpdate.ps1`, `build-release.ps1`, `CAI_DAT.txt` |
| Docs | `docs/Huong_dan_Phat_hanh.md` |

### Việc tiếp

- [ ] Upload 1.7.2: `.\deploy\publish-release.ps1 -SkipBuild -Notes "UPD tu tai + thoat CAD + tu cai"` (cần `ISURVEY_SERVICE_ROLE_KEY`).
- [ ] **Nhắc user (đầu phiên):** chuẩn hóa DGN theo quy chuẩn (khối NHẮC USER) — vẫn hoãn.
- [ ] Thử UPD end-to-end trên máy có bản cũ hơn 1.7.2 (sau khi upload Storage).
- [ ] Seed V8 VN-2000; các mục test cũ (khóa thiết bị, CBD/SCN, EG Lào Cai…).

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu và khối NHẮC USER). iSurvey 1.7.2 — UPD tự tải zip, thoát CAD, tự cài. Tiếp: nhắc chuẩn hóa DGN, hoặc thử UPD từ máy bản cũ, hoặc việc mới theo Mẫu_Tư_Vấn / Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-19-cap-nhat-tu-cai.md](./2026-10-19-cap-nhat-tu-cai.md)

---

## 2026-10-19 (tối) — Bản vá 1.7.1: refresh token / nhật ký + rà soát

> Đã commit/push `691fc4b`; Storage latest 1.7.1. Ghi chú “CHƯA commit” dưới đây là lịch sử phiên trước khi đóng.

- **Lỗi nghiêm trọng đã sửa:** `ActivityLogger` refresh token mỗi sự kiện mà không lưu token mới ➔ license hết hiệu lực sớm. Nay `AuthManager.AcquireAccessToken` + `TokenGate` chung với recheck, lưu token mới ngay; `logout` được gửi thật (cùng bước trả suất thiết bị); `TrackError` được gọi từ các lệnh. Chi tiết: CHANGELOG 1.7.1.
- Sửa thêm: GOC (đỉnh trùng, tuyến khép kín, Z≠0), UAVCLIP (layer khóa, biên suy biến, DrawOrder theo block), `version.json` (`min_version`, BOM), `build-release.ps1 -Notes`, `schema_activity.sql` (giới hạn `detail` — **chạy lại trên Supabase**).
- Đã build 3 target + `build-release.ps1` ➔ `deploy/output/iSurvey-Setup-1.7.1.zip` + `release/version.json`. **Chưa** upload Storage, chưa cài thử, chưa test trên Civil.
- Việc tiếp: user đóng Civil ➔ cài 1.7.1 ➔ đăng nhập, chạy vài lệnh, kiểm tab Nhật ký ksnpsc (thấy `command`, `heartbeat`, rồi `logout`); upload zip + `version.json` lên bucket `isurvey-releases`; chạy lại `schema_activity.sql`; commit + push.
- **Phát hành một lệnh:** `deploy/publish-release.ps1` (khóa `ISURVEY_SERVICE_ROLE_KEY` trong biến môi trường user, không vào repo). Đã `-DryRun` OK; 1.7.1 đã upload thủ công (server báo latest 1.7.1). Lần sau chỉ cần: bump version ➔ `.\deploy\publish-release.ps1 -Notes "..."`.
- Giới hạn còn lại: tên lệnh trong nhật ký là tên hàm C# (vd `ClipCommand`), chưa phải tên lệnh CAD; `ISURVEY_UPDATE` gọi mạng đồng bộ trên luồng UI (tối đa 12 giây).

---

## 2026-10-19 — Phát hành Setup / update / activity + UAVCLIP + GOC (1.7.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; bump **1.7.0**. Repo ksnpsc đã push tab Admin iSurvey riêng (`e264362`).

### Đã chốt / đã làm

**UAVCLIP (user: Auto-Clip mỹ mãn):**
- Panel Ribbon **UAV & LiDAR**; `ISURVEY_UAV_CLIP` / `UAVCLIP`: chọn ảnh → (1) polyline + Smart Filter / auto-pair hoặc (2) Auto-Clip nền trắng/đen (downsample ≤2048, contour, Douglas-Peucker, `TryApplyClipPolygonPixels`).

**GOC (user: rất tốt):**
- `ISURVEY_NUMBER_VERTICES` / `GOC`: đánh số góc tuyến, layer `ISURVEY_GOC_TUYEN` ACI 1, cỡ theo tỷ lệ bản đồ (mặc định 1:1000).

**Phát hành / update / nhật ký:**
- `deploy/build-release.ps1` → `iSurvey-Setup-1.7.0.zip` (Install/Uninstall + bundle). Đã upload Storage bucket public `isurvey-releases` (`version.json` + zip) — kiểm tra HTTP 200 OK.
- `ISURVEY_UPDATE` đọc manifest công khai, so semver, mở link tải.
- `schema_activity.sql` + `ActivityLogger` (login/logout/command/update_check/heartbeat); `schema_admin.sql` (views tổng hợp).
- **Admin UI:** tab **iSurvey** trong ksnpsc → Quản lý hệ thống (API service role). Docs: `Huong_dan_Phat_hanh.md`, `Huong_dan_Admin_ksnpsc.md`.

### File chính

| Khu vực | File |
|---------|------|
| Setup | `deploy/Install-iSurvey.*`, `Uninstall-iSurvey.*`, `build-release.ps1`, `CAI_DAT.txt` |
| Update | `src/Auth/UpdateCheckService.cs`, `AuthModule` (`ISURVEY_UPDATE`) |
| Activity | `src/Auth/ActivityLogger.cs`, `deploy/supabase/schema_activity.sql`, `schema_admin.sql` |
| UAV | `src/Modules/Uav/*`, `RasterClipService.cs`, `RibbonIconsUav.cs` |
| GOC | `src/Modules/Tuyen/VertexNumberingService.cs` |
| Admin ksnpsc | `ksnpsc/.../IsurveyAdminPanel.js`, `api/isurvey/*` (repo riêng) |

### Việc tiếp

- [ ] **Nhắc user (đầu phiên):** chuẩn hóa DGN theo quy chuẩn (khối NHẮC USER ở đầu file) — vẫn hoãn.
- [ ] **Vercel ksnpsc:** thêm `ISURVEY_SUPABASE_URL` + `ISURVEY_SERVICE_ROLE_KEY` nếu chưa → tab iSurvey mới tải được dữ liệu.
- [ ] Chạy `schema_admin.sql` trên Supabase iSurvey nếu chưa.
- [ ] Cài bản Setup 1.7.0 trên máy dùng thật; thử `ISURVEY_UPDATE` trên máy bản cũ hơn.
- [ ] Seed V8 VN-2000; kiểm DGN xuất trong MicroStation (tồn từ 1.6.0).
- [ ] (Tuỳ) CI auto build+upload release khi push — chưa làm.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu và khối NHẮC USER). iSurvey 1.7.0 — Setup zip + update online (Storage OK) + activity/heartbeat; UAVCLIP + GOC đã OK trên Civil 2026; tab Admin iSurvey trên ksnpsc (cần env Vercel). Tiếp: nhắc chuẩn hóa DGN theo quy chuẩn, seed V8, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-10-19-phat-hanh-uav-goc-admin.md](./2026-10-19-phat-hanh-uav-goc-admin.md)

---

## 2026-10-15 — DGN ➔ CAD (V7/V8, Batch) và CAD ➔ DGN (1.6.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; **1.6.0** (HEAD trước đó là 1.5.2, nên 1.6.0 là bản phát hành duy nhất gồm D2C + Batch + C2D).

### Đã chốt / đã làm

**D2C (đã user kiểm chứng "rất tốt, đúng ý"):**
- Nhập V7/V8 bằng `-DGNIMPORT` + `DGNIMPORTMODE=2`; hoàn tất bất đồng bộ nên chờ `Handseed` ngừng đổi. `UNDO` 2 lần.
- V8: layer `<file> - Model$0$Level N` ➔ `Level N`; text V8 giải mã `N/64`, `∅`, `±` rồi TCVN3. Chữ hoa `.VnTimeH` ra chữ thường (giới hạn đã biết).
- **Batch**: Ghép (một bản vẽ mới chưa lưu, các mảnh liền nhau theo tọa độ) / Không ghép (mỗi file một `.dwg` cùng thư mục; trùng tên: đánh số / bỏ qua / ghi đè).
- Chế độ `DGNIMPORTMODE=0` lệch tọa độ +5×10⁸ / +10⁹ ➔ không dùng.

**C2D (`ISURVEY_CAD_TO_DGN`) — user đã xuất thành công trên DWG thật (Hải Dương, 1182 đối tượng, 3D):**
- Trình tự prompt `-DGNEXPORT`: `[V7/V8]` ➔ tên file ➔ `[Master/Sub]` ➔ mapping setup ➔ seed. Prompt seed chỉ nhận keyword hoặc `~` (hộp thoại modal) ➔ `SeedDialogDriver` luồng nền tự điền đường dẫn seed và bấm Open (ComboBox 13006 + IDOK).
- Seed: `Contents\Seeds\VN2000_Seed{2D|3D}_{V7|V8}.dgn` ➔ fallback seed metric của Civil. Bản vẽ có Z ≠ 0 bắt buộc seed 3D (`Detect3D`). Kẹt ở bước seed > 90 s ➔ tự hủy.
- Seed V7 2D tạo từ 5 element đầu của `DC2.dgn`; seed V7 3D = bản 2D vá byte TCB theo khác biệt 2D/3D của Civil. **Chưa có seed V8** chuẩn VN-2000 (V8 là OLE nén, không tạo được nếu không có MicroStation).
- `DgnExportService`: xuất từ bản sao tạm (Wblock) khi chọn "đối tượng đang chọn" hoặc bật Purge ➔ bản vẽ gốc không đổi. Có hộp thoại báo kết quả (nút mở thư mục).
- Headless test (Civil 2026): V7/V8 × chọn/toàn bộ × 2D/3D, nhập lại giữ đúng X/Y/Z.

**Build/cài:** `deploy\build-bundle.ps1 -Install` (Civil phải đóng). Bản 1.6.0 đã cài, kèm hộp thoại báo kết quả (user chưa xác nhận hộp thoại này).

### File chính

| Khu vực | File |
|---------|------|
| Lệnh | `src/Dgn/DgnModule.cs` |
| D2C | `DgnImportService.cs`, `DgnBatchService.cs`, `DgnImportWindow.xaml(.cs)`, `Tcvn3Converter.cs` |
| C2D | `DgnExportService.cs`, `DgnExportWindow.xaml(.cs)`, `DgnExportDialog.cs`, `DgnExportOptions.cs`, `DgnSeedLocator.cs`, `SeedDialogDriver.cs` |
| Seed | `src/Seeds/VN2000_Seed2D_V7.dgn`, `VN2000_Seed3D_V7.dgn` (+ build-bundle.ps1 copy vào `Contents\Seeds`) |
| Log | `%LocalAppData%\iSurvey\logs\dgn_*.log`, `c2d_*.log` |

### Việc tiếp

- [ ] **Nhắc user (đầu phiên):** chuẩn hóa theo quy chuẩn (xem khối nhắc ở đầu file) + user gửi thêm QCVN địa hình/địa chính.
- [ ] Seed V8 chuẩn VN-2000: user lưu từ MicroStation (`DC1.dgn` xóa hết đối tượng ➔ Save As `VN2000_Seed2D_V8.dgn`; thêm bản 3D) vào `src\Seeds\`, rồi build lại.
- [ ] User mở file DGN xuất trong MicroStation: kiểm Level (layer `0` ➔ level 63 theo mapping `Standard`), đơn vị, text tiếng Việt (font khi xuất chưa kiểm), view 3D của seed V7 3D (nếu ẩn đối tượng: Fit View).
- [ ] User xác nhận hộp thoại báo kết quả C2D hiện đúng.
- [ ] Batch xuất nhiều bản vẽ ➔ DGN (chưa có).
- [ ] Các mục test cũ: INK/EXK, lọc đỉnh, CAD 2024/2025/2027, khóa thiết bị Supabase, CBD/SCN, EG Lào Cai TM-3, MSI (khi được yêu cầu).

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu và khối NHẮC USER). iSurvey 1.6.0 — D2C (V7/V8, Batch) và C2D (xuất DGN V7/V8, seed tự động 2D/3D) đã chạy trên Civil 2026. Tiếp: nhắc user về chuẩn hóa theo quy chuẩn (Phụ lục 21/22, QCVN), seed V8 VN-2000, kiểm file DGN trong MicroStation, hoặc việc mới.
```

**Lưu trữ ngày:** [2026-10-15-dgn-d2c-c2d.md](./2026-10-15-dgn-d2c-c2d.md)

---

## 2026-10-13 — Ảnh HD ghép một raster (1.5.2)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; bump **1.5.2**. User muốn hết rãnh ô vuông và ảnh mờ khi in, mà vẫn giữ xem lướt AutoRefresh.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.5.2):**
- `ISURVEY_MAP_SAT` hỏi `[1. Xem luot (AutoRefresh) / 2. Ghep anh HD (Chon duong bao)]`. Enter = 1, luồng cũ.
- Chế độ 2: chọn Polyline đóng / Region / Circle. In số ô zoom 18, 19 (khuyên dùng), 20. Chặn mức nào vượt 400 ô hoặc cạnh ảnh vượt 32768 px.
- Tải `google-satellite` thêm `scale=2` (512×512), cache riêng `google-satellite-x2`. Ghép một JPEG chất lượng 93 vào `%LocalAppData%\iSurvey\mosaic\`.
- Gắn một `RasterImage` (`ISURVEY_HD_`), clip đường bao, DrawOrder xuống dưới cùng. Không bật AutoRefresh cho ảnh này.
- Refresh xem lướt không xóa ảnh HD. `ISURVEY_DELETE_GE` xóa cả tile xem lướt và ảnh HD.

**Đã kiểm:** build ba target. Bundle đã cài vào AppData sau khi user tắt Civil.

**Chưa test trên Civil:** user chưa chạy chế độ 2 trên đường bao thật.

### File chính

| Khu vực | File |
|---------|------|
| Lệnh | `src/Modules/Map/MapModule.cs` |
| Ghép ảnh | `src/Modules/Map/HdMosaicWorkflow.cs` |
| Tải scale=2 | `src/Modules/Map/TileDownloader.cs`, `TileCacheService.cs` |
| Giữ ảnh HD khi refresh | `src/Modules/Map/RasterClearService.cs`, `SurveyRasterHelper.cs` |

### Việc tiếp

- [ ] User test chế độ 2 trên Civil 2026: đường bao vừa, zoom 19, hết rãnh ô, nét hơn xem lướt, pan/zoom không đổi ảnh HD.
- [ ] User test: đóng Civil, mở lại, `INK` — hộp thoại hiện, danh sách là tên tỉnh.
- [ ] Test lọc đỉnh trên file địa giới dày (bật Douglas-Peucker, đối chiếu với lần tắt).
- [ ] Test `EXK`: chọn đối tượng rồi mới hộp lưu file; hủy chọn thì không hỏi lưu.
- [ ] Mở thử AutoCAD/Civil 2024, 2025, 2027 khi có bản cài.
- [ ] Test khóa thiết bị, hết suất 2 máy, và `LGO` trả suất trên Supabase.
- [ ] Test `CBD`, `SCN`, EG Lào Cai TM-3 trên DWG thật.
- [ ] MSI phát hành nội bộ — làm khi được yêu cầu.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.5.2 — ISURVEY_MAP_SAT có chế độ xem lướt và ghép ảnh HD (một raster, scale=2, clip đường bao). Bundle đã cài. Tiếp: test ảnh HD trên Civil 2026, hoặc INK / EXK, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-13-anh-hd-ghep-raster.md](./2026-10-13-anh-hd-ghep-raster.md)

---

## 2026-10-13 — Vá hộp thoại kinh tuyến trục (1.5.1)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; bump **1.5.1**. User mở `INK` sau 1.5.0 và hộp thoại không hiện.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.5.1):**
- Ô chọn tỉnh chỉ còn `DisplayMemberPath="ProvinceName"`. Đã bỏ `ItemTemplate`. WPF không cho đặt cả hai, nên `InitializeComponent` ném `Set property 'ItemTemplate'` và lệnh in `Không mở được hộp thoại`.
- Nhãn vẫn **Chọn kinh tuyến trục**. Tên tỉnh vẫn hiện trong danh sách. `INK`, `EXK` và lần chèn ảnh đầu tiên dùng chung cửa sổ này.

**Đã kiểm:** build ba target và cài bundle. Chưa mở lại Civil để bấm `INK`.

**Chưa test:** user sẽ đóng Civil, mở lại, chạy `INK`. Các mục test của 1.5.0 vẫn mở.

### File chính

| Khu vực | File |
|---------|------|
| Hộp thoại | `src/UI/Vn2000/Vn2000SetupWindow.xaml` |
| Phiên bản | `iSurvey.csproj`, `deploy/iSurvey.bundle/PackageContents.xml` |

### Việc tiếp

- [ ] User test: đóng Civil, mở lại, `INK` — hộp thoại hiện, danh sách là tên tỉnh.
- [ ] Test lọc đỉnh trên file địa giới dày (bật Douglas-Peucker, đối chiếu với lần tắt).
- [ ] Test `EXK`: chọn đối tượng rồi mới hộp lưu file; hủy chọn thì không hỏi lưu.
- [ ] Mở thử AutoCAD/Civil 2024, 2025, 2027 khi có bản cài.
- [ ] Test khóa thiết bị, hết suất 2 máy, và `LGO` trả suất trên Supabase.
- [ ] Test `CBD`, `SCN`, EG Lào Cai TM-3 trên DWG thật.
- [ ] MSI phát hành nội bộ — làm khi được yêu cầu.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.5.1 — vá hộp thoại Chọn kinh tuyến trục (bỏ ItemTemplate trùng DisplayMemberPath). User sắp test INK trên Civil 2026. Tiếp theo kết quả test đó, hoặc lọc đỉnh / EXK, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-13-sua-hop-thoai-tinh.md](./2026-10-13-sua-hop-thoai-tinh.md)

---

## 2026-10-13 — Nhập KML/KMZ + hộp thoại VN-2000 (1.5.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng, Civil 3D 2026. Cuối phiên đầy đủ; bump **1.5.0**. User đã nhập KML địa giới trên Civil và chốt luồng xuất.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.5.0):**
- **Panel Bản đồ:** hai nút lớn Nhập (`INK`) và Xuất (`EXK`, giữ `EG`). Ba nút nhỏ: Chèn ảnh vệ tinh, Cập nhật ảnh (`ISURVEY_UPDATE_GE`), Xóa ảnh. Lệnh `IG` vẫn còn, không còn nút trên ribbon.
- **`Vn2000SetupWindow`:** chọn kinh tuyến trục (63 tỉnh, Độ/Phút), múi 3°/6°. Tùy chọn nhập hoặc xuất hiện theo lệnh. Nền tối. Ghi vào `UserSettingsStore`.
- **Nhập:** chọn file trước. KMZ lấy file `.kml` đầu tiên. Chiếu bằng `CoordinateService.ToVn2000`. Layer `KML_IMPORT`. Xong thì phóng vừa vùng vừa nhập.
- **Douglas-Peucker** tắt mặc định. Bật mới lọc đỉnh đường/vùng, sai số mét trên mặt phẳng. Điểm không lọc. Dưới 3 đỉnh thì giữ nguyên vòng.
- **Xuất:** thiết lập → chọn đối tượng (hoặc cả bản vẽ) → hỏi tên file → ghi → mở Google Earth nếu đã tick. Hủy chọn hoặc không có hình thì không hỏi lưu.

**Đã kiểm:** build ba target. Trên Civil 3D 2026: nhập KML chạy, user xác nhận. Ô tỉnh đã hiện tên tỉnh, không còn tên lớp C#.

**Chưa test:** lọc đỉnh trên file địa giới dày; xuất theo thứ tự mới trên bản vẽ thật; CAD 2024, 2025, 2027.

### File chính

| Khu vực | File |
|---------|------|
| Nhập | `src/Modules/Import/`, `src/Core/GeoMath.cs` |
| Hộp thoại | `src/UI/Vn2000/Vn2000SetupWindow.xaml` |
| Xuất | `src/Modules/Export/ExportModule.cs`, `KmlExportService.cs` |
| Ribbon | `src/UI/RibbonBuilder.cs`, `RibbonIcons.cs`, `CommandAliases.cs`, `PackageContents.xml` |

### Việc tiếp

- [ ] Test lọc đỉnh trên file địa giới dày (bật Douglas-Peucker, đối chiếu với lần tắt).
- [ ] Test `EXK`: chọn đối tượng rồi mới hộp lưu file; hủy chọn thì không hỏi lưu.
- [ ] Mở thử AutoCAD/Civil 2024, 2025, 2027 khi có bản cài.
- [ ] Test khóa thiết bị, hết suất 2 máy, và `LGO` trả suất trên Supabase.
- [ ] Test `CBD`, `SCN`, EG Lào Cai TM-3 trên DWG thật.
- [ ] MSI phát hành nội bộ — làm khi được yêu cầu.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.5.0 — nhập KML/KMZ (INK), xuất EXK theo thứ tự thiết lập → chọn đối tượng → lưu file, hộp thoại Chọn kinh tuyến trục. Đã nhập thử trên Civil 2026. Tiếp: test lọc đỉnh và EXK, hoặc CAD 2024–2027, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-13-nhap-kml-vn2000.md](./2026-10-13-nhap-kml-vn2000.md)

---

## 2026-10-12 — Hỗ trợ CAD/Civil 2023–2027 (1.4.0)

**Máy / ngữ cảnh:** Cursor — máy có AutoCAD 2023 (R24.2, .NET Framework 4.8). Cuối phiên đầy đủ; bump **1.4.0**. Không đóng MSI (user hoãn).

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.4.0):**
- **Một bundle, ba DLL.** AutoCAD/Civil tự chọn theo series:
  - 2023–2024 (R24.2–R24.3): `Contents/Win64/2023`, .NET Framework 4.8, API 2023. 2024 tương thích nhị phân với plugin 2023.
  - 2025–2026 (R25.0–R25.1): `Contents/Win64/2025`, .NET 8, API 2025. 2026 nạp được plugin build cho 2025.
  - 2027 (R26.0): `Contents/Win64/2027`, .NET 10, build riêng. Không dùng DLL của 2025/2026.
- Cùng mã nguồn build được cả ba target. API lấy từ NuGet `AutoCAD.NET`, không copy DLL AutoCAD vào bundle.
- Bản 2023 nạp ProjNET và System.Text.Json từ thư mục plugin (`AssemblyResolve`). Trusted Location trỏ `Contents\Win64\...`.
- Catalog Excel bổ sung `CATBD`/`CBD`, `AUTOSCAN`/`SCN`, `LGI`/`UPD`/`ABT`/`LGO`, `ISURVEY_GENOTP`.

**Đã kiểm:** build Release cả `net48`, `net8.0-windows`, `net10.0-windows`. Trên AutoCAD 2023 máy này: bundle tự nạp, `ISURVEY_GENOTP` chạy (máy không có AdminSecret).

**Chưa chạy thử:** AutoCAD/Civil 2024, 2025, 2026, 2027 (không cài trên máy này).

### File chính

| Khu vực | File |
|---------|------|
| Target / API | `iSurvey.csproj` |
| Bundle | `deploy/iSurvey.bundle/PackageContents.xml`, `deploy/build-bundle.ps1`, `deploy/Set-iSurveyTrustedPath.ps1` |
| .NET Framework | `src/FrameworkAssemblyResolve.cs`, `src/Compat/FrameworkString.cs`, `src/Core/Digest.cs` |
| Catalog | `docs/Danh_sach_lenh_iSurvey.xlsx` |

### Việc tiếp

- [ ] Mở thử AutoCAD/Civil 2024, 2025, 2026, 2027 khi có bản cài (xác nhận tab iSurvey và một lệnh).
- [ ] Test khóa thiết bị, hết suất 2 máy, và `LGO` trả suất trên Supabase.
- [ ] Test `CBD` trên bản sao DWG có TIN và đồng mức Z>0.
- [ ] Test `SCN` trên vùng nhỏ, đọc file `.txt`.
- [ ] Xác nhận EG Lào Cai TM-3 xuất KMZ được.
- [ ] MSI phát hành nội bộ — user hoãn, làm khi được yêu cầu.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.4.0 — một bundle cho AutoCAD/Civil 2023–2027 (net48 / net8 / net10). Đã tự nạp trên AutoCAD 2023 máy này. Tiếp: chạy thử 2024–2027 khi có CAD, hoặc test thu hồi/hết suất/LGO, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-12-ho-tro-cad-2023-2027.md](./2026-10-12-ho-tro-cad-2023-2027.md)

---

## 2026-10-12 — Đăng nhập OTP Supabase (1.3.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng (Civil 3D 2026 host .NET 10); cuối phiên đầy đủ; bump **1.3.0**. Project Supabase đã chạy; user nhận mail OTP và Ribbon hiện **Đã kích hoạt**.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.3.0):**
- **Panel 6 Tài khoản & Hệ thống.** Panel 1–5 khóa khi chưa kích hoạt. Nút tài khoản: "Đăng Nhập / Kích Hoạt" hoặc email + "Đã kích hoạt".
- **Đăng nhập Gmail + OTP 6 số**, tự xác thực khi đủ 6 số. Sai: "Mã không đúng hoặc đã hết hạn. Còn N lần thử." Sai 5 lần thì khóa 5 phút.
- **Supabase** (HttpClient, không NuGet): gửi OTP, verify, RPC `isurvey_activate` / `isurvey_check` / `isurvey_release_device`. Tối đa **2 thiết bị / Gmail**.
- **Giấy phép cục bộ** `license.dat` (DPAPI + MachineGuid). Trực tuyến: kiểm tra ngầm mỗi 24 giờ (timeout 5 giây, không chặn lúc mở Civil); mất mạng vẫn dùng tới 7 ngày. Mã Admin / Debug: giấy phép ngoại tuyến 7 ngày.
- **Đăng xuất / Đổi máy** trả suất thiết bị (dòng đang active). Dòng Admin đã khóa không tự xóa được.
- Alias: **LGI**, **UPD**, **ABT**, **LGO**. Lệnh admin `ISURVEY_GENOTP` (cần `AdminSecret` trên máy đó, không nằm trong repo).
- URL + publishable key nằm trong `AuthConfig.cs` để máy khác pull về là kích hoạt được. SMTP App Password chỉ nằm trên Supabase.

**Đã kiểm:** test lõi offline (Debug 114, Release 118) và harness cửa sổ đăng nhập. Trên Civil thật: gửi mã, nhận mail, kích hoạt, Ribbon mở khóa.

**Chưa test trên Civil:** thu hồi (`is_active = false`), đủ 2 thiết bị, đăng xuất trả suất, kiểm tra lại sau 24 giờ.

### File chính

| Khu vực | File |
|---------|------|
| Auth | `src/Auth/` (`AuthManager`, `OtpAuthService`, `SupabaseAuthClient`, `LicenseStorage`, `LicenseRechecker`) |
| UI | `src/UI/Account/LoginWindow`, `DarkDialog`, `src/UI/RibbonBuilder.cs` |
| Supabase | `deploy/supabase/schema.sql`, `docs/Huong_dan_Supabase.md` |
| Lệnh / deploy | `src/Auth/AuthModule.cs`, `CommandAliases.cs`, `PackageContents.xml`, `iSurvey.csproj` |

### Việc tiếp

- [ ] Test khóa thiết bị, hết suất 2 máy, và `LGO` trả suất trên Supabase.
- [x] Bổ sung lệnh Auth, `CATBD`/`CBD` và `AUTOSCAN`/`SCN` vào `docs/Danh_sach_lenh_iSurvey.xlsx` (catalog trước đó dừng ở 1.1.0).
- [ ] Test `CBD` trên bản sao DWG có TIN và đồng mức Z>0.
- [ ] Test `SCN` trên vùng nhỏ, đọc file `.txt`.
- [ ] Xác nhận EG Lào Cai TM-3 xuất KMZ được.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.3.0 — đăng nhập Gmail OTP qua Supabase, tối đa 2 thiết bị, Ribbon panel Tài khoản. Đã kích hoạt thành công trên Civil máy văn phòng. Tiếp: test thu hồi / hết suất / đăng xuất, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-12-dang-nhap-otp-supabase.md](./2026-10-12-dang-nhap-otp-supabase.md)

---

## 2026-10-12 — Ribbon 5 panel + CATBD + AUTOSCAN (1.2.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng (Civil 3D 2026 host .NET 10); cuối phiên đầy đủ; bump **1.2.0**.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.2.0):**
- **Ribbon 5 panel:** Bản đồ, Khung & Cắt Bình Đồ, Biên tập Địa hình, Tuyến & Cột Điện, Hồ sơ & QA/QC. Icon vector (gradient, nét trắng). Nhãn đã chỉnh: **Chèn GE**, **Cắt Bình Đồ**. User đã xem trên Civil.
- **`CATBD` / alias `CBD`:** cắt bình đồ theo biên khép kín. Whitelist layer khung; CIRCLE ngoài whitelist xóa; TEXT dùng AlignmentPoint khi căn lề; INSERT dùng tâm GeometricExtents; LINE/polyline cắt từng đoạn, nội suy Z; cung LWPOLYLINE tách bulge; Polyline3d spline-fit bỏ ControlVertex rồi tạo SimplePoly. Không dùng TRIM. Một transaction — `UNDO` một lần.
- **`AUTOSCAN` / alias `SCN`:** quét vùng, xuất `CAD_AutoScan_Report.txt` (3 phần), mở Notepad. Mã DXF mô phỏng từ thuộc tính .NET (không EntGet). Alias không dùng `ASC` (Telex ra "ác").
- **Nút chưa có lệnh:** `RibbonPlaceholderHandler` in ASCII, không đăng ký lệnh giả.
- **Target tự chọn:** `iSurvey.csproj` và `build-bundle.ps1` đọc `acdbmgd.runtimeconfig.json` → net8 hoặc net10. Máy này host net10; máy host net8 vẫn build net8.

**Đã kiểm:** lõi cắt hình học 18 ca (dự án thử tạm, không nằm trong repo). Ribbon đã cài và user xác nhận giao diện.

**Chưa test trên DWG thật:** `CBD` với TIN/đồng mức; `SCN` file báo cáo; EG Lào Cai xuất KMZ sau bundle mới.

### File chính

| Khu vực | File |
|---------|------|
| Ribbon | `src/UI/RibbonBuilder.cs`, `RibbonIcons.cs`, `RibbonPlaceholderHandler.cs` |
| Cắt bình đồ | `src/Modules/Plan/PlanModule.cs`, `PlanGeometry.cs`, `PlanPaths.cs` |
| Quét cấu trúc | `src/Modules/Scan/ScanModule.cs`, `ScanReport.cs` |
| Lệnh / deploy | `src/Main.cs`, `CommandAliases.cs`, `PackageContents.xml`, `iSurvey.csproj`, `deploy/build-bundle.ps1` |

### Việc tiếp

- [ ] Test `CBD` trên bản sao DWG có TIN và đồng mức Z>0.
- [ ] Test `SCN` trên vùng nhỏ, đọc file `.txt`.
- [ ] Xác nhận EG Lào Cai TM-3 xuất KMZ được (bundle đã cài lại trong phiên).
- [ ] (Tuỳ) Mosaic lớn phục vụ Layout / in.
- [ ] (Tuỳ) Lưu settings trong DWG; toggle AutoRefresh trên UI.
- [ ] Bổ sung HDSD / workflow.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.2.0 — ribbon 5 panel, CATBD/CBD, AUTOSCAN/SCN, target net8 hoặc net10 theo host. Tiếp: test CBD và SCN trên DWG thật, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-10-12-ribbon-catbd-autoscan.md](./2026-10-12-ribbon-catbd-autoscan.md)

---

## 2026-09-03 — net8 autoload + vá KML TM-3 + TM-6 TT973 (1.1.1)

**Máy / ngữ cảnh:** Cursor — máy văn phòng (Civil 3D 2026 / .NET 8); cuối phiên đầy đủ; bump **1.1.1**.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.1.1):**
- **Retarget `net8.0-windows`:** plugin autoload trên Civil 3D 2026 (tab **iSurvey** trên Ribbon); `build-bundle.ps1` path net8.
- **TM-6 kinh tuyến chuẩn TT 973:** 105 / 111 / 117 — `CoordinateService`, Map + Export UI.
- **63 tỉnh/thành:** `isurvey_province_crs_map.json`; `FindSavedGroup` tương thích settings nhóm tỉnh cũ.
- **Vá Export KML TM-3:** `IsValidCentralMeridian(cm, zone)` — TM-3 102°–117° (vd Lào Cai 104.75°); TM-6 chỉ 105/111/117. Map Insert dùng chung.

**Debug phiên:** NETLOAD im lặng (evtx không có lỗi .NET) → xác định mismatch net10 vs host net8. Video + Event Viewer đã phân tích.

**Hoãn:** test EG Lào Cai sau cài lại bundle (Civil 3D phải thoát khi `-Install`).

### File chính

| Khu vực | File |
|---------|------|
| Deploy / runtime | `iSurvey.csproj`, `deploy/build-bundle.ps1`, `PackageContents.xml` |
| CRS / validation | `CoordinateService.cs` (`Tm6CentralMeridians`, `IsValidCentralMeridian`) |
| UI Map + Export | `MapInsertWindow.*`, `KmlExportWindow.xaml.cs` |
| Dữ liệu tỉnh | `src/Data/isurvey_province_crs_map.json` |
| Docs | `README.md`, `docs/changelog/CHANGELOG.md` |

### Việc tiếp

- [ ] Cài bundle 1.1.1 (`build-bundle.ps1 -Install`) và xác nhận EG Lào Cai TM-3 xuất được.
- [ ] (Tuỳ) Mosaic lớn phục vụ Layout / in.
- [ ] (Tuỳ) Palette dọc khi có thêm module.
- [ ] (Tuỳ) Lưu settings trong DWG; toggle AutoRefresh trên UI.
- [ ] Bổ sung HDSD / workflow Map + Export.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.1.1 — net8 autoload Civil 3D 2026, TM-6 105/111/117, 63 tỉnh, vá EG TM-3. Tiếp: test EG sau cài bundle, hoặc tính năng mới theo Mẫu_Tư_Vấn / vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-09-03-net8-load-va-kml-tm3.md](./2026-09-03-net8-load-va-kml-tm3.md)

---

## 2026-09-03 — Export KML/KMZ + TM-6 + .NET 8 (1.1.0)

**Máy / ngữ cảnh:** Cursor — máy văn phòng (Civil 3D 2026 / .NET 8); cuối phiên đầy đủ; bump **1.1.0**.

### Đã chốt / đã làm

**Sản phẩm (AppVersion 1.1.0):**
- **Xuất Google Earth:** lệnh `ISURVEY_EXPORT_KML` (alias **EG**); module `src/Modules/Export/*` + UI `src/UI/KmlExport/*`.
  - Mặc định KMZ; phạm vi toàn bản vẽ / selection; group-by-layer; Use Z tắt mặc định; mở file sau xuất.
  - Không Dim / layer ẩn-đóng băng; block = điểm insert (không explode).
  - Style: màu CAD **1:1 RGB** → KML `aabbggrr` (không remap đen→trắng); outline không fill; strip MText; ẩn pin vàng; LineWeight → width.
- **Múi chiếu TM-3 / TM-6** (Map + Export): radio UI; mặc định TM-3; TM-6 snap kinh tuyến **105 / 111 / 117** theo Thông tư 973/2001/TT-TCĐC; cùng TOWGS84; `ZoneWidthDegrees` trong settings / session / pipeline CRS.
- **Alias lệnh:** `IG`=MAP, `SG`=MAP_SAT, `XG`=DELETE_GE, `EG`=EXPORT_KML (`CommandAliases.cs` + PackageContents).
- **Ribbon:** nút xuất KML/KMZ.
- **Target:** `net8.0-windows` (Civil R25.1 .NET 8); `deploy/build-bundle.ps1` path net8; `System.Drawing.Common` optional/framework.
- **Catalog lệnh:** `docs/Danh_sach_lenh_iSurvey.xlsx` (shortcut 2 ký tự ưu tiên, tránh xung đột acad.pgp / Telex).

**Nghiên cứu (không copy code):** HHMaps `C:\Hhmaps2019` — style KMZ tách loại, province/zone ini.

**Hoãn:** palette UI dọc (chờ thêm module).

### File chính

| Khu vực | File |
|---------|------|
| Export KML | `src/Modules/Export/*`, `src/UI/KmlExport/*`, `src/Models/KmlExportSettings.cs` |
| CRS / múi | `CoordinateService.cs`, `BasemapSession.cs`, Map + Export UI |
| Alias / ribbon | `src/CommandAliases.cs`, `RibbonBuilder.cs`, `PackageContents.xml` |
| Deploy | `iSurvey.csproj` (net8), `deploy/build-bundle.ps1` |
| Catalog | `docs/Danh_sach_lenh_iSurvey.xlsx` |

### Việc tiếp

- [ ] (Tuỳ) Mosaic lớn phục vụ Layout / in.
- [ ] (Tuỳ) Palette dọc khi có thêm module.
- [ ] (Tuỳ) Lưu settings trong DWG; toggle AutoRefresh trên UI.
- [ ] Bổ sung HDSD / workflow Map + Export.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.1.0 — Export KML/KMZ (EG), TM-3/TM-6 Map+Export, alias IG/SG/XG/EG. Tiếp: tính năng mới theo Mẫu_Tư_Vấn hoặc vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-09-03-export-kml-tm6.md](./2026-09-03-export-kml-tm6.md)

---

## 2026-09-02 — Nền tảng Map tile GE + VN-2000 + handoff (1.0.0)

**Máy / ngữ cảnh:** Cursor — cuối phiên đầy đủ; dọn HANDOFF ksnpsc; khởi tạo handoff riêng repo **iSurvey**.

### Đã chốt / đã làm

**Sản phẩm (giữ AppVersion 1.0.0 — không bump, phiên chỉ docs):**
- Add-in **.NET 8 x64** cho AutoCAD / Civil 3D **2026**: chèn tile Google Earth (satellite / hybrid) georeference **VN-2000 TM-3**.
- Pipeline **per-tile 256×256**, disk cache, `ChooseZoom` / `FitZoom` (≤128 tiles), **AutoRefresh** theo pan/zoom, ẩn `IMAGEFRAME`.
- Lệnh: `ISURVEY_MAP`, `ISURVEY_MAP_SAT`, `ISURVEY_DELETE_GE`.
- Bundle autoload: `deploy/build-bundle.ps1` → `%AppData%\Autodesk\ApplicationPlugins\iSurvey.bundle` + TRUSTEDPATHS.
- **Clip theo biên** khi chèn (CAD clip, không mosaic/resize).
- **Xóa GE:** xác nhận Yes/No → xóa **toàn bộ** tile GE (không xóa theo trong/ngoài biên; không dùng Wipeout).

**Quy trình / docs:**
- `docs/phien-lam-viec/` — HANDOFF + README (cụm「làm cuối phiên đầy đủ」); mẫu tư vấn / vá lỗi.
- `docs/changelog/CHANGELOG.md` — khởi tạo.
- Root `README.md` — trỏ tới handoff.

### File chính

| Khu vực | File |
|---------|------|
| Lệnh / module | `src/Modules/Map/MapModule.cs`, `GeDeleteWorkflow.cs` |
| Tile / refresh | `TileAttachService.cs`, `BasemapRefreshService.cs`, `AutoRefreshController.cs`, `TileCacheService.cs` |
| Clip / xóa | `RasterClipService.cs`, `RasterDeleteService.cs`, `PolygonClipHelper.cs` |
| Deploy | `deploy/build-bundle.ps1`, `deploy/iSurvey.bundle/PackageContents.xml` |
| Docs quy trình | `docs/Mẫu_Tư_Vấn.md`, `docs/Mẫu_Vá_Lỗi.md`, `docs/phien-lam-viec/*`, `docs/changelog/CHANGELOG.md` |

### Việc tiếp

- [ ] (Tuỳ) Xuất một mosaic lớn phục vụ Layout / in (đã thảo luận, chưa làm).
- [ ] (Tuỳ) Lưu settings trong DWG; toggle AutoRefresh trên UI.
- [ ] Bổ sung HDSD / workflow module Map khi cần user cuối.

### Câu mở phiên sau

```text
Đọc docs/phien-lam-viec/HANDOFF.md (block đầu). iSurvey 1.0.0 — Map tile GE + VN-2000 + clip biên + xóa toàn bộ GE. Tiếp: tính năng mới theo Mẫu_Tư_Vấn hoặc vá lỗi theo Mẫu_Vá_Lỗi.
```

**Lưu trữ ngày:** [2026-09-02-nen-tang-map-tile.md](./2026-09-02-nen-tang-map-tile.md)

---
