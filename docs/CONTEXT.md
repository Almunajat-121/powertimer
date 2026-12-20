# Konteks sesi PowerTimer

**Tahap terakhir yang diterima** — T05 di GitHub (`521e253`).
**Tugas berikutnya** — Lengkapi pemeriksaan manual T06. Implementasi lanjutan dan paket simulasi tersedia lokal. Tugas yang masih menunggu penerimaan atau dependensinya tetap terbuka.

## Bukti dan batas verifikasi

- Workspace aktif di D:\PowerTimer, cabang main. Gunakan simulasi untuk semua pemeriksaan. Detail penerimaan ada di [daftar tugas](TASKS.md).
- Skill eksternal token-efficiency dan deslop dipasang lokal. Auditor UI khusus PowerTimer tersedia di proyek. Ketiganya lulus validasi struktur. Penghematan token belum diukur.
- **T01** Git 2.54.0.windows.1, tulis workspace berhasil. SDK 10.0.405 x64 lokal terverifikasi SHA512, dotnet new list menemukan wpf dan xunit. Gunakan tools/UseProjectSdk.ps1. SDK awalnya tidak ada di PATH.
- **T02** Restore berhasil. Build Debug tanpa peringatan. Dua proyek xUnit ditemukan, 2/2 uji arsitektur lulus.
- **T03** Debug 7/7 lulus termasuk I01. UI Automation menemukan SIMULASI di jendela Debug --simulate, proses keluar dengan bersih.
- **T04** Debug 25/25 lulus, termasuk U01–U03, U10, U12, U15 untuk perhitungan waktu.
- **T05** Debug 47/47 lulus termasuk U01–U15 dengan waktu dan pelaksana palsu. Belum menguji event Windows pada perangkat.

## Pemeriksaan lokal · 21 Desember 2026

- **T06–T10** Debug dan Release standar masing-masing 79/79 lulus (41 Core, 38 integrasi), tanpa peringatan build. Kompilasi khusus adapter Release terpisah berhasil. Tidak ada DLL adapter di hasil aplikasi standar dan uji. Tidak ada tindakan daya nyata atau permintaan ke Windows.
- **T11** Skenario U01–U15 dan I01–I08 diuji dengan jam terkendali, simulasi dan pengganti layanan. I03 juga diperiksa dengan dua proses paket. Hasil simulasi dan permintaan dibedakan lewat fake. Bukti Q04 mencakup batas batal dan eksekusi tunggal.
- **M01 / Q05** Uji kontrol WPF dan menu NotifyIcon dalam proses simulasi. X menyembunyikan jendela, +15 menggeser target 900 detik, kedua tampilan sama pada 02:14:59. Batal memperbarui menu. Kedua pilihan dialog keluar berhasil, ikon dinonaktifkan dan dilepas. Tidak memeriksa ikon langsung di Explorer.
- **M02 / Q01** UI Automation dan pesan keyboard terarah membuktikan urutan Tab, Space, Enter, Escape di jendela utama dan fokus setelah batal. Shift+Tab dari +15 ke +5 berhasil. Escape pada dialog mempertahankan ID dan timer aktif. Pada DLL dari ZIP terbaru, lima detik pengamatan UI Automation menunjukkan nol perubahan nama otomatis setelah perbaikan. Enter dan Space masing-masing mengirim satu notifikasi sisa waktu. Keluaran suara pembaca layar belum diverifikasi.
- **M03 / Q02** Pemeriksaan visual Windows 125% pada lebar normal dan 340 DIP. Label terpotong dan fokus setelah pembatalan diperbaiki. Uji tata letak WPF memakai DPI buatan 100%, 125%, 150% dan 200%. Render tambahan di `.tools/ScaleCheck` menunjukkan formulir, 24 jam dan peringatan dengan pesan panjang tidak terpotong pada lebar 340 DIP di 100%, 150% dan 200%. Pemeriksaan Windows langsung pada tiga skala lain dan kontras tinggi masih diperlukan.
- **M04** Dua simulasi satu menit. Peringatan muncul, hilang setelah +5, lalu timer dibatalkan. Percobaan kedua selesai tanpa aksi daya. Jumlah permintaan notifikasi dan klik usang diuji dengan fake. Tampilan balon oleh Windows belum dipastikan.
- **M05 / Q03** Profil terisolasi berisi tiga kunci yang ditentukan. Peluncuran ulang memulihkan 24 jam dalam kondisi siap. Pemulihan JSON rusak, versi baru dan kegagalan tulis lulus uji. Uji regresi membuktikan tindakan tersimpan yang tidak tersedia tidak lagi diganti otomatis. Belum diverifikasi pada host offline.
- **T12 / M06** ZIP sebelum perbaikan aksesibilitas telah diekstrak dan dijalankan di host pengembangan. Pemeriksaan keyboard, instans tunggal, pemulihan dan keluar lulus. M01 diulang memakai DLL yang cocok dengan SHA256 hasil ekstraksi. ZIP terbaru sudah diekstrak dan diuji untuk M02 melalui jendela WPF terisolasi agar sesi aplikasi yang ada tidak terganggu. Windows x64 bersih belum tersedia. Belum ada publikasi.

ZIP lokal `artifacts/PowerTimer-Simulasi-win-x64.zip` memiliki SHA256 `8B76519D6C3C6773E29270E44D01E0290761CDED037B749E239472B4CD6BDCD5`. Ikuti [README](../README.md) untuk mereproduksi build. Skrip uji GUI sementara dan gambar di `.tools` tidak termasuk Git.

Untuk M05 dan M06, [konfigurasi uji offline](TESTING.md#uji-offline-pada-windows-sandbox) berhasil dibuat. XML, sintaks perintah, hash dan satu-satunya pemetaan baca-saja sudah diperiksa. Windows Sandbox tidak tersedia di host ini sehingga sesi offline belum dijalankan.
