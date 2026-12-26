# Panduan pengujian PowerTimer

Tujuan utama pengujian adalah membuktikan bahwa timer mengirim tepat satu permintaan yang sesuai, atau tidak mengirim apa pun ketika dibatalkan, terlewat, dan belum mencapai tenggat. Gunakan jam buatan dan pelaksana palsu. Seluruh skenario di dokumen ini dapat dilakukan tanpa mengubah status daya perangkat.

## Persiapan

1. Periksa [status implementasi](TASKS.md). Jika belum ada solusi, jangan laporkan uji aplikasi berhasil.
2. Setelah proyek tersedia, ikuti perintah Debug di [README](../README.md). Pengujian otomatis harus gagal lebih awal bila pelaksana nyata terhubung.
3. Untuk uji manual, gunakan mode simulasi dan pastikan label SIMULASI muncul di jendela serta tray. Jangan menguji timer nyata pada mesin kerja.
4. Setiap uji menggunakan koordinator baru, ID timer baru, dan penyimpanan sementara terisolasi. Simpan jumlah panggilan, aksi, dan ID di memori. Pulihkan keadaan uji setelah selesai.

## Pengujian unit dengan jam terkendali

Gunakan waktu mulai tetap, misalnya 20 Desember 2026 pukul 23.44.22 pada zona UTC+08. Majukan waktu lewat fake dan panggil evaluasi secara eksplisit. Jangan menunggu dua jam, mengubah jam sistem, atau membuat perangkat benar-benar tidur.

| ID | Langkah | Hasil yang diharapkan |
|---|---|---|
| U01 | Masukkan 00:00, 00:01, 23:59, 24:00, 24:01, 01:60, angka negatif, kosong, dan pecahan | Hanya 00:01, 23:59, dan 24:00 diterima. 24 jam tampil 24:00:00 |
| U02 | Mulai 2 jam, majukan 30 menit, tambah 15 menit | Target semula 01.44.22 esok hari. Sisa akhir 01:45:00 dan target baru 01.59.22 |
| U03 | Atur sisa 23 jam 50 menit. Coba +15, lalu +5 | +15 ditolak tanpa perubahan. +5 menghasilkan 23 jam 55 menit |
| U04 | Batalkan saat tersisa 1 milidetik, lalu majukan 1 menit | Cancelled, nol pemanggilan pelaksana |
| U05 | Datangkan Batal atau Tambah tepat pada tenggat ketika terjaga | Kedaluwarsa diproses dahulu. Permintaan perubahan ditolak dan pelaksana dipanggil satu kali |
| U06 | Kirim dua Mulai, beberapa tick identik pada tenggat, dan tick selama hasil pelaksana tertunda | Satu ID aktif dan satu pemanggilan. Status Executing sampai hasil tersedia |
| U07 | Batalkan A, mulai B, lalu kirim tick dan klik notifikasi lama milik A | B tidak berubah. Tidak ada permintaan daya untuk A |
| U08 | Simulasikan resume 10 menit sebelum target, tepat saat target, dan 2 detik sesudahnya | Kasus pertama berlanjut. Dua lainnya Missed dengan nol panggilan, juga saat tick masuk sebelum event resume dan sumber sistem menandai interupsi |
| U09 | Tanpa suspend, evaluasi 5 detik dan 5,001 detik setelah tenggat pada timer berbeda | Kasus pertama mengirim satu permintaan. Kasus kedua Missed tanpa permintaan |
| U10 | Majukan jam kalender 1 jam, ganti zona, pertahankan waktu berlalu | Sisa tetap sama. Target lokal menyesuaikan jam dan zona |
| U11 | Evaluasi pada sisa 60, 59, dan 20 detik. Tambah 5 menit lalu kembali ke 60 detik | Satu peringatan per fase, dua total. Setelah penambahan sisa 05:20. Timer baru berdurasi 1 menit langsung memberi peringatan |
| U12 | Sisakan 1.001 milidetik (sedikit di atas satu detik), 1 milidetik, lalu 0 | Angka detik 2, 1, lalu 0. Jangan mengirim lebih awal atau menampilkan nilai negatif |
| U13 | Palsukan hasil Unsupported, Denied, Failed, dan exception pada pelaksana | Failed, alasan terbaca, tidak ada aksi alternatif atau percobaan ulang |
| U14 | Ulangi untuk keempat tindakan dengan pelaksana palsu | ID dan tindakan tepat, satu panggilan per timer, hasil simulasi dibedakan dari Requested |
| U15 | Majukan jam 75 detik tanpa tick pada timer 10 menit, kemudian evaluasi sekali | Sisa 08:45. Tidak ada pergeseran akibat tick yang hilang |

## Integrasi

| ID | Skenario | Bukti kelulusan |
|---|---|---|
| I01 | Startup Debug, opsi simulasi, dan mode tidak dikenal | Pelaksana nyata tidak dipilih. Tidak ada izin nyata yang dibaca dari JSON |
| I02 | Mulai dari jendela, tambah dari tray, batalkan dari jendela dan ulangi dengan arah terbalik | Snapshot selaras. Nol pemanggilan setelah pembatalan |
| I03 | Jalankan dua instans simulasi pada sesi yang sama | Instans pertama dipertahankan. Instans kedua tidak membuat timer |
| I04 | Baca JSON hilang, rusak, dengan versi baru, dan lokasi tidak dapat ditulis | Aplikasi tetap berjalan. Versi baru tidak ditimpa. Tidak ada timer dipulihkan |
| I05 | Palsukan kegagalan ikon tray serta notifikasi | Jendela tetap bisa diakses dan peringatan dalam aplikasi tetap berfungsi |
| I06 | Ubah dukungan hibernasi antara Mulai dan eksekusi lewat fake | Aksi ditolak dengan alasan. Tidak beralih ke Tidur |
| I07 | Palsukan hasil Requested dan hasil Simulated | UI tidak mengklaim komputer sudah mati. Hanya simulasi menyatakan tidak ada aksi nyata |
| I08 | Keluar saat aktif lalu pilih Tetap berjalan. Ulangi dan pilih Batalkan timer dan keluar | Pilihan pertama mempertahankan ID dan tenggat. Pilihan kedua membatalkan sebelum proses berakhir |
| I09 | Konfirmasi timer dan pilihan mode portable | Uji pemilihan mode tanpa memuat adapter. Hanya paket portable khusus meminta mode nyata tanpa argumen. Periksa empat tindakan dengan pelaksana palsu. Tanpa persetujuan, timer tetap siap. |

## Pemeriksaan manual dalam simulasi

- **M01 · Alur utama.** Pilih 2 jam, mulai, tekan X, buka tray, tambah 15 menit, buka jendela dan batalkan. Pastikan target bergeser 15 menit dan selisih kedua tampilan paling banyak satu detik.
- **M02 · Keyboard dan pembaca layar.** Gunakan Tab, Shift+Tab, Enter, Space, dan Escape. Pastikan fokus terlihat, mode diumumkan, dan angka tidak dibacakan terus-menerus.
- **M03 · Tampilan.** Periksa skala 100%, 125%, 150%, 200%, dan tema kontras tinggi pada lingkungan uji. Pastikan target hari berikutnya, pesan panjang, tombol Batal, serta angka 24:00:00 tidak terpotong.
- **M04 · Menit terakhir.** Mulai simulasi 1 menit. Periksa satu peringatan, tambah 5 menit, lalu batalkan. Jalankan simulasi 1 menit terpisah hingga selesai dan periksa hasil simulasi.
- **M08 · Tema dan tata letak.** Dalam simulasi, pilih Sistem, Terang dan Gelap. Periksa ikon, jarak bawah tombol, dialog dan fokus Tab. Ganti tema saat timer berjalan dan pastikan target tetap sama. Buka ulang profil yang sama dan periksa pilihan terakhir.
- **M07 · Konfirmasi portable.** Tutup instans lama. Jalankan salinan EXE dengan `--simulate --test-profile`. Periksa label SIMULASI sebelum melanjutkan. Pilih 2 jam, buka dialog dan pilih Kembali. Pastikan timer belum berjalan. Konfirmasi simulasi, tambah 15 menit, periksa perubahan target, lalu batalkan.
- **M05 · Privasi dan pemulihan.** Pada lingkungan uji offline, mulai timer, batalkan dan keluar. Periksa JSON hanya memiliki kunci yang direncanakan. Buka ulang dan pastikan kondisi Idle.
- **M06 · Paket.** Ekstrak paket kandidat rilis pada lingkungan Windows x64 yang bersih. Jalankan dalam simulasi, ulangi M01, lalu keluar. Pastikan tidak ada ikon tray atau proses yatim.

Pada I04, pulihkan preferensi hibernasi 90 menit memakai pelaksana palsu tanpa dukungan hibernasi. Pastikan durasi tetap 90 menit dan Mulai nonaktif tanpa pilihan tindakan. Pilih Tidur lalu periksa tindakan timer.

Saat menjalankan M02, biarkan fokus pada hitung mundur selama lima detik. Periksa bahwa angka tetap berubah tanpa dibacakan tiap detik. Tekan Enter, tunggu sebentar lalu tekan Space. Masing-masing harus meminta pembacaan sisa terbaru satu kali. Buka dialog keluar dari tray. Coba Escape dan Tetap berjalan secara terpisah. Periksa akses keyboard setelah dialog tertutup dan pastikan timer tetap sama.

Pada M04, jika notifikasi sistem muncul, periksa mode dan target terhadap jendela saat peringatan dimulai. Pastikan teks statis tidak mencantumkan sisa detik. Setelah menambah waktu, pastikan klik notifikasi lama tidak mengubah timer. Catat jika notifikasi diblokir atau sudah ditarik sehingga klik tidak dapat diuji.

## Uji offline pada Windows Sandbox

Jika [Windows Sandbox](https://learn.microsoft.com/en-us/windows/security/application-security/application-isolation/windows-sandbox/windows-sandbox-configure-using-wsb-file) sudah tersedia di host uji x64, siapkan ZIP sesuai [README](../README.md). Jalankan `.\tools\NewOfflineSandbox.ps1` di akar proyek pada host itu. Skrip membuat konfigurasi lokal dengan jalur absolut serta salinan ZIP. Jalankan lagi setiap kali paket berubah atau pindah host.

1. Buka `artifacts\PowerTimer-Offline.wsb` di host uji. Jaringan dan pengalihan clipboard dinonaktifkan di dalam sandbox. Hanya direktori berisi salinan ZIP yang dipetakan baca-saja.
2. Pastikan aplikasi muncul dengan label SIMULASI. Jika verifikasi hash, ekstraksi, atau pemeriksaan adapter gagal, catat kegagalan. Jangan menganggap pembuatan konfigurasi sebagai kelulusan M05 atau M06.
3. Jalankan M01 di dalam sandbox. Setelah batal dan keluar, periksa ikon dan proses PowerTimer sudah hilang. Periksa `C:\PowerTimer\TestResults\PowerTimer\settings.json` untuk M05. Hanya `schemaVersion`, `lastAction`, dan `durationMinutes` yang boleh tersimpan.
4. Di dalam sandbox yang sama, jalankan `C:\PowerTimer\PowerTimer.exe --simulate --test-profile`. Pastikan formulir menampilkan pilihan awal timer terakhir, tanpa hitung mundur aktif. Keluar dan catat hasil di host sebelum menutup sandbox.

## Regresi matikan VM dengan aksi nyata

Jalankan pemeriksaan ini di VM uji setelah pengguna menyetujui tindakan dan durasinya. Gunakan build Release dengan `EnableWindowsPower=true`. Buka aplikasi dengan `--real` dan konfirmasi label **AKSI NYATA**.

Untuk mereproduksi penolakan akses pada build sebelum perbaikan, pilih **Matikan komputer**, atur satu menit dan tunggu sampai tenggat. PowerTimer menampilkan **Permintaan gagal** dan VM tetap berjalan meski akun tamu memiliki hak mematikan sistem. Pada build perbaikan, ulangi langkah yang sama dan periksa status VM dari host. Uji lulus jika VM tetap berjalan sebelum tenggat, lalu beralih ke **Powered Off** setelah timer selesai. Catat status VirtualBox beserta hasil yang sempat terlihat di aplikasi.

## Format bukti

Gunakan satu baris per kelompok pengujian dalam catatan sesi. Contoh format berikut belum berisi hasil aktual.

| Tanggal | Build dan mode | ID atau perintah | Hasil | Bukti atau kendala |
|---|---|---|---|---|
| YYYY-MM-DD | Debug, simulasi | U01–U03 | Belum dijalankan | Isi setelah eksekusi |

Pisahkan lulus, gagal, terblokir, dan belum dijalankan. Jika regresi ditemukan, catat cara reproduksi, perilaku aktual, hasil yang diharapkan, dan ID tugas terkait. Pengujian simulasi tidak membuktikan keberhasilan aksi nyata.
