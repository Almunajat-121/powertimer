# Konteks sesi PowerTimer

**Pembaruan awal · 20 Desember 2026**  
**Tahap terakhir** — T00, dokumentasi awal.  
**Tugas berikutnya** — T01, pemeriksaan lingkungan kerja.

## Tujuan saat ini

Buat aplikasi desktop Windows untuk melihat countdown, menambah sisa waktu dan membatalkan timer daya yang dibuat di PowerTimer. Pengguna ingin bekerja menggunakan Codex dengan folder proyek di drive D. Lokasi yang direncanakan adalah `D:\Projects\PowerTimer`. Gunakan akar workspace sebenarnya setelah folder dibuka.

## Yang sudah tersedia

- Tiga berkas di akar dan tujuh dokumen di folder docs. Daftar lengkap ada di [README](../README.md).
- Rancangan versi pertama beserta kriteria penerimaan, skenario uji, dan aturan simulasi.
- Belum ada solusi C#, proyek WPF, pengujian yang bisa dijalankan, aplikasi terpasang, atau rilis. Jangan menganggap rencana dalam Markdown sebagai hasil implementasi.

## Kondisi lingkungan saat penyusunan

Sesi penyusunan tidak memperoleh izin tulis ke folder tujuan di D. Paket disiapkan untuk diekstrak ke folder induk. Git terdeteksi, sementara perintah dotnet tidak ditemukan di PATH sesi tersebut. Kondisi ini dapat berbeda setelah pindah workspace. Periksa ulang sebelum mengambil keputusan tentang instalasi SDK.

Belum ada build atau uji aplikasi yang dijalankan. Jangan menjalankan tindakan daya nyata saat memeriksa lingkungan.

## Urutan untuk sesi berikutnya

1. Baca [AGENTS](../AGENTS.md) dan [TASKS](TASKS.md). Periksa folder yang sedang dibuka, termasuk kemungkinan hasil ekstraksi bertingkat.
2. Kerjakan T01. Periksa alat sesuai [README](../README.md). Bila SDK tidak terdeteksi, periksa instalasi lokal dan PATH sebelum menyimpulkan bahwa SDK perlu dipasang.
3. Setelah prasyarat terpenuhi, lanjutkan T02 dan T03 dengan mengacu pada [arsitektur](ARCHITECTURE.md). Pertahankan dokumen yang sudah ada.
4. Sasaran demonstrasi pertama adalah jendela WPF dengan label SIMULASI dan uji yang membuktikan tidak ada pelaksana daya nyata di Debug.

## Aturan pemeliharaan catatan ini

Ganti informasi yang sudah usang setelah tiap sesi kerja. Simpan ringkasan singkat tentang tugas yang selesai, berkas penting yang berubah, hasil perintah aktual, hambatan tersisa, dan ID tugas selanjutnya. Pindahkan alasan perubahan desain ke [DECISIONS](DECISIONS.md). Hindari menyimpan log panjang, jalur pribadi, atau kredensial.
