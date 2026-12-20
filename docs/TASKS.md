# Daftar pekerjaan PowerTimer

Centang tugas sesudah hasilnya dapat diperiksa. Tanda centang menandakan pekerjaan selesai, bukan rencana yang sudah ditulis. Untuk sesi pertama, mulai dari T01. Kriteria produk ada di [PRD](PRD.md) dan daftar uji di [TESTING](TESTING.md).

## Tahap 0 · Persiapan

- [x] **T00 — Susun dokumentasi awal.** Sepuluh dokumen saling terhubung dan dapat digunakan dari akar proyek. Tidak mencakup pembuatan aplikasi.
- [x] **T01 — Verifikasi workspace dan alat.** Buka folder yang langsung memuat AGENTS.md. Periksa berkas yang ada, status Git, izin tulis, SDK .NET 10, serta template WPF dan xUnit. Catat versi dan hambatan. Jika SDK tidak tersedia, jangan menyatakan lingkungan siap.

## Tahap 1 · Fondasi yang aman

- [x] **T02 — Buat solusi dan proyek.** Setelah T01, buat PowerTimer.sln, pustaka Core, aplikasi WPF dan dua proyek uji sesuai [arsitektur](ARCHITECTURE.md). Gunakan target framework yang direncanakan, aktifkan nullable dan tambahkan .gitignore untuk bin, obj, hasil uji serta pengaturan IDE lokal. Lulus jika restore dan build Debug berhasil dan kedua proyek uji ditemukan.
- [x] **T03 — Siapkan mode simulasi.** Setelah T02, buat kontrak tindakan, pelaksana palsu, pemilihan mode, dan jendela minimal dengan label SIMULASI. Buktikan I01 untuk jalur yang tersedia. Kode aksi Windows nyata belum diperlukan.

## Tahap 2 · Mesin timer

- [x] **T04 — Durasi dan waktu.** Setelah T03, implementasikan F02, F04 dan F05 di Core. Sediakan jam buatan serta hitungan target lintas hari. Lulus U01–U03, U10, U12, U15 untuk perhitungan waktu.
- [x] **T05 — Status dan batas eksekusi.** Setelah T04, implementasikan koordinator, fase peringatan, pembatalan, perlindungan eksekusi ganda, hasil pelaksana dan interupsi. Gunakan event buatan untuk suspend dan resume. Lulus U01–U15 menggunakan fake.

## Tahap 3 · Pengalaman pengguna

Implementasi T06–T12 tersedia di cabang develop dan sedang diverifikasi. Lihat [bukti dan pemeriksaan tersisa](CONTEXT.md). Tanda centang menunggu seluruh syarat penerimaan, termasuk dependensi yang relevan.

- [ ] **T06 — Bangun jendela utama.** Setelah T05, hubungkan form, validasi, preset, status aktif, hasil dan peringatan ke ViewModel sesuai [UI_UX](UI_UX.md). Lulus I07 dan M02–M04 untuk jendela.
- [ ] **T07 — Tray, notifikasi dan instans tunggal.** Setelah T06, implementasikan F03, F07 dan F08 pada tingkat aplikasi. Lulus I02, I03, I05, I08 serta M01. Pastikan aplikasi dapat ditutup bersih.
- [ ] **T08 — Preferensi dan pemulihan.** Setelah T06, simpan preferensi lokal sesuai F11. Lulus I04 dan M05. Periksa bahwa mode nyata dan timer aktif tidak disimpan.

## Tahap 4 · Integrasi Windows

- [ ] **T09 — Waktu sistem dan resume.** Setelah T07, integrasikan sumber waktu dan event daya Windows. Uji urutan event dengan adapter palsu, termasuk resume terlambat. Catat keterbatasan observasi perangkat yang belum diuji. Lulus U08–U10 dan U15, termasuk uji integrasi pemetaan event.
- [ ] **T10 — Adapter daya nyata.** Setelah T08 dan T09, tambahkan proyek Windows dengan pemeriksaan kapabilitas dan hasil kegagalan terstruktur. Hubungkan hanya pada konfigurasi rilis yang mendukung pilihan nyata. Periksa pemetaan melalui fake dan tinjauan kode. Build Debug serta Release harus berhasil. Ulangi I01, I06, I07. Jangan memicu tindakan nyata untuk mencentang tugas ini.

## Tahap 5 · Verifikasi dan distribusi

- [ ] **T11 — Regresi versi pertama.** Setelah T10, jalankan U01–U15, I01–I08 dan M01–M05 dalam simulasi. Catat bukti untuk Q01–Q05. Tuntaskan kegagalan yang dapat membuat aksi keliru atau timer tidak dapat dibatalkan.
- [ ] **T12 — Kandidat rilis lokal.** Setelah T11, siapkan paket portable Windows x64 dan petunjuk pemakaian yang sudah diverifikasi. Jalankan M06. Perbarui README dan CHANGELOG dengan keterbatasan yang masih ada. Publikasi dan penandaan versi dilakukan hanya bila diminta.

## Kandidat pengembangan berikutnya

| Ide | Pertanyaan sebelum dikerjakan |
|---|---|
| Jadwal berdasarkan jam lokal | Bagaimana menangani jam yang sudah lewat dan perpindahan zona? |
| Tema terang | Apakah mengikuti sistem atau disimpan sebagai preferensi? |
| Riwayat | Data apa yang diperlukan dan kapan dihapus? |
| Installer | Apakah perlu instalasi per pengguna, tanda tangan, dan mekanisme pembaruan? |

## Saat menyerahkan pekerjaan

Perbarui [CONTEXT](CONTEXT.md) dengan tugas terakhir, pemeriksaan aktual, hambatan, dan tugas berikutnya. Jika tugas hanya selesai sebagian, pertahankan kotak kosong dan catat bagian yang masih kurang. Simpan alasan perubahan besar di [DECISIONS](DECISIONS.md).
