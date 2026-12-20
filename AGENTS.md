# Petunjuk kerja Codex untuk PowerTimer

Berlaku di seluruh folder proyek. Gunakan bahasa Indonesia untuk penjelasan, dokumentasi, dan antarmuka. Gunakan bahasa Inggris untuk nama tipe, anggota, berkas kode, dan nama pengujian. Ikuti tujuan terbaru pengguna dan pertahankan perubahan lokal yang tidak terkait.

## Saat memulai sesi

1. Baca [CONTEXT](docs/CONTEXT.md) dan [TASKS](docs/TASKS.md). Periksa isi folder dan status Git jika repositori sudah ada. Pastikan akar repositori sesuai dengan proyek ini.
2. Identifikasi permintaan pengguna. Jika diminta melanjutkan, ambil tugas pertama yang belum selesai dan seluruh dependensinya sudah terpenuhi. Jangan mengulang inisialisasi proyek yang sudah ada.
3. Baca hanya bagian terkait dari [PRD](docs/PRD.md), [arsitektur](docs/ARCHITECTURE.md), [desain](docs/UI_UX.md), [keputusan](docs/DECISIONS.md), dan [pengujian](docs/TESTING.md). Untuk pertanyaan atau perubahan dokumentasi, tidak perlu membuat proyek C#.
4. Nyatakan hasil yang akan diperiksa. Saat dokumentasi berbeda dari kode, periksa bukti dan jelaskan perbedaannya. Jangan menandai rencana sebagai fitur yang sudah bekerja.

## Efisiensi dan mutu

Muat skill sesuai kebutuhan. Jika skill eksternal belum terpasang, ikuti aturan ringkas berikut.

- [token-efficiency](https://github.com/prangishviliAbe/agent-skills/tree/72580c2903bd8e9c769a398cb3c12c00353cc91d/token-efficiency) untuk sesi panjang. Cari bagian terkait, batasi keluaran log dan hindari membaca ulang materi yang sama. Pertahankan bukti, kegagalan dan batas verifikasi.
- [deslop](https://github.com/cursor/plugins/tree/6e5454d3122958dd6a90e7299668a37cf2440ec3/cursor-team-kit/skills/deslop) saat meninjau perubahan kode. Periksa juga perubahan lokal terhadap HEAD saat bekerja di main. Singkirkan duplikasi, komentar kosong dan abstraksi tanpa kebutuhan. Pertahankan validasi, perlindungan daya dan pengujian.
- [powertimer-ui-audit](.agents/skills/powertimer-ui-audit/SKILL.md) saat meninjau UI. Periksa alur yang terdampak dalam simulasi dan bedakan tinjauan spesifikasi dari bukti penggunaan.

## Batas tindakan daya

- Selama pengembangan dan demonstrasi, pilih pelaksana simulasi. Debug dan pengujian otomatis tidak boleh memuat pelaksana daya nyata. Argumen `--simulate` selalu mengalahkan konfigurasi lain.
- Jangan menjalankan shutdown, restart, sleep, hibernate, membatalkan timer milik Windows, atau menjadwalkan tindakan tersebut untuk menguji kode. Pengujian nyata memerlukan permintaan eksplisit pengguna untuk tindakan dan waktu yang dimaksud.
- Jangan mengubah rencana daya, izin sistem, startup, registry, atau Task Scheduler sebagai efek samping pengembangan. Jangan menambahkan penutupan paksa, percobaan ulang otomatis, atau penggantian aksi diam-diam.
- Jangan menyentuh data di luar proyek untuk mencari timer. Jangan memindai riwayat Run, berkas pribadi, atau log pengguna untuk menebak sisa waktu.
- Jangan commit, push, menerbitkan rilis, atau mengunggah log tanpa permintaan pengguna. Jaga berkas konfigurasi pribadi dan artefak build di luar Git.

## Konvensi implementasi

- Pertahankan pemisahan WPF, logika timer, dan adaptasi Windows. ViewModel menerima layanan lewat konstruktor. Code-behind hanya untuk perilaku tampilan dan siklus jendela.
- Gunakan tipe durasi dan waktu yang jelas, nullable aktif, dan hasil terstruktur untuk kegagalan yang diperkirakan. Hindari pemanggilan blokir pada thread UI.
- Gunakan sumber waktu yang dapat diganti. Seluruh tampilan, termasuk tray, membaca satu snapshot timer. Jangan membuat hitung mundur kedua.
- Untuk perbaikan bug, tulis uji reproduksi sebelum atau bersama perbaikan. Utamakan pengujian deterministik. Hindari menambah dependensi bila fasilitas yang sudah ada cukup.
- Pertahankan lingkup perubahan. Saat mengubah perilaku, perbarui persyaratan dan uji terkait pada pekerjaan yang sama.

## Sebelum menyelesaikan tugas

1. Jalankan build dan pengujian yang relevan menurut [README](README.md). Untuk perubahan Markdown saja, periksa tautan relatif, nama berkas, dan konsistensi ID. Catat hambatan secara spesifik jika alat tidak tersedia.
2. Tinjau perubahan dan pastikan tidak ada data pribadi, hasil build, atau berkas di luar lingkup. Jangan menghapus perubahan pengguna untuk membersihkan hasil pemeriksaan.
3. Centang tugas di [TASKS](docs/TASKS.md) hanya jika kriteria penerimaan terpenuhi. Ringkas keadaan terbaru di [CONTEXT](docs/CONTEXT.md). Catat keputusan penting di [DECISIONS](docs/DECISIONS.md) dan perubahan yang sudah tersedia di [CHANGELOG](CHANGELOG.md) bila relevan.
4. Laporkan apa yang berubah, bukti verifikasi, apa yang belum teruji, dan langkah berikutnya. Bedakan hasil simulasi, permintaan yang diterima Windows, dan tindakan yang benar-benar teramati.

## Sumber acuan

PRD menentukan perilaku produk. Desain menentukan presentasinya. Arsitektur menentukan pembagian tanggung jawab. TASKS mencatat kemajuan dan CONTEXT menyimpan ringkasan sesi. Jika keputusan baru mengganti keputusan lama, beri rujukan ke penggantinya dan sinkronkan dokumen yang terdampak.
