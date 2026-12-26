# Kebutuhan produk PowerTimer

Dokumen ini menjadi acuan perilaku versi pertama. Status implementasi tersedia di [TASKS](TASKS.md). Angka batas durasi, ambang peringatan, dan pilihan desain merupakan usulan awal yang dapat direvisi.

## Masalah dan sasaran

Pengguna yang menyalakan timer sebelum tidur ingin mengetahui kapan komputer akan mati dan bisa menunda tanpa menghitung detik atau memasukkan ulang perintah. Target utamanya pengguna laptop dan PC Windows yang menonton video, mengunduh berkas, atau bekerja hingga malam.

Versi pertama berhasil bila pengguna bisa memulai timer dua jam dari preset, melihat sisa waktu setelah jendela disembunyikan, menambah 15 menit tanpa kehilangan waktu tersisa, dan membatalkan sebelum batas eksekusi. Semua alur ini harus dapat dibuktikan dalam simulasi.

## Alur utama

1. Buka aplikasi. Pilih tindakan dan durasi. Pratinjau menunjukkan tanggal serta jam target.
2. Pilih Mulai timer atau Simulasikan timer. Dialog menampilkan tindakan, durasi, dan perkiraan waktu selesai. Timer hanya dimulai setelah pengguna mengonfirmasi. Kembali dan Escape tidak memulai timer.
3. Minimalkan ke tray bila perlu. Lihat sisa waktu dan target dari jendela atau tray.
4. Tambah waktu, batalkan, atau biarkan timer selesai. Selama 60 detik terakhir, tampilkan peringatan dengan akses langsung ke pembatalan.
5. Setelah batas waktu, tampilkan hasil simulasi, status permintaan ke Windows, atau pesan kegagalan. Jangan mengirim tindakan kedua untuk timer yang sama.

## Persyaratan versi pertama

| ID | Kebutuhan | Kriteria penerimaan |
|---|---|---|
| F01 | Pilihan daya | Tersedia Matikan komputer, Mulai ulang, Tidur, dan Hibernasi. Tindakan yang tidak didukung terlihat nonaktif dengan alasan. Tidak ada penggantian otomatis. |
| F02 | Durasi | Preset 15, 30, 60, dan 120 menit serta input jam dan menit. Total 1 hingga 1.440 menit. Nilai awal 30 menit dan Matikan komputer. |
| F03 | Mulai | Tombol menyebut tindakan dan durasi. Hanya satu timer aktif per sesi pengguna. Klik ganda atau peluncuran kedua tidak menghasilkan timer tambahan. |
| F04 | Sisa dan target | Tampilkan HH:mm:ss, tindakan, dan waktu lokal hingga detik. Tandai hari berikutnya. Gunakan 24:00:00 untuk 24 jam penuh. |
| F05 | Tambah durasi | +5, +15, atau +30 menit menambah sisa aktual. Nonaktifkan pilihan yang membuat sisa melebihi 24 jam. Jangan memotong tambahan diam-diam. |
| F06 | Batalkan | Satu tindakan dari jendela atau tray sebelum batas waktu menghentikan timer. Timer yang dibatalkan tidak pernah mengeksekusi tindakan. |
| F07 | Tray dan keluar | Tombol X menyembunyikan jendela selama timer aktif jika tray tersedia. Keluar saat aktif memerlukan pilihan eksplisit untuk membatalkan timer. |
| F08 | Peringatan | Masuk ke fase peringatan saat sisa lebih dari nol dan paling banyak 60 detik. Minta satu notifikasi per fase. Pembatalan dan penambahan tetap tersedia. |
| F09 | Penyelesaian | Kirim paling banyak satu permintaan per timer. Laporkan simulasi, permintaan terkirim, atau kegagalan secara berbeda. Jangan mencoba ulang sendiri. |
| F10 | Interupsi | Jika sistem tidur melewati target atau proses terlambat lebih dari 5 detik, tandai Terlewat. Jangan mematikan perangkat mendadak saat pengguna kembali. |
| F11 | Preferensi | Ingat tindakan dan durasi valid dari timer terakhir jika memungkinkan. Saat aplikasi dibuka lagi, selalu mulai dalam keadaan siap tanpa timer aktif. |
| F12 | Mode simulasi | Label SIMULASI terlihat di jendela dan tray. Semua tindakan menghasilkan catatan lokal untuk pemeriksaan tanpa memengaruhi daya Windows. |

## Aturan waktu dan kasus batas

- Jam dapat bernilai 0 sampai 24 dan menit 0 sampai 59. Nilai 24 jam hanya valid dengan 0 menit. Tolak nilai kosong, pecahan, tanda negatif, dan 00 jam 00 menit. Angka nol di depan sah.
- Countdown dihitung dari waktu berlalu, termasuk masa perangkat tidur. Perubahan jam kalender atau zona waktu hanya menggeser jam target yang ditampilkan. Pembulatan ke atas berlaku untuk tampilan detik saja.
- Saat sisa 20 detik lalu ditambah 5 menit, sisa menjadi 05:20. Peringatan berakhir dan boleh muncul kembali pada menit terakhir yang baru. Notifikasi lama tidak dapat mengendalikan timer pengganti.
- Waktu internal menentukan batas. Jika sisa sudah nol, permintaan tambah atau batal tidak boleh dilaporkan berhasil. Tampilkan status terbaru segera.
- Jika perangkat bangun sebelum target, lanjutkan sesuai sisa aktual. Jika bangun tepat pada atau setelah target, tandai Terlewat meski selisih kurang dari 5 detik. Toleransi 5 detik hanya untuk keterlambatan biasa saat sistem terjaga.
- Contoh keterlambatan biasa selama 3 detik masih boleh menghasilkan satu permintaan. Keterlambatan 6 detik menghasilkan nol permintaan dan status Terlewat.
- Jika tindakan tersimpan sudah tidak didukung, pulihkan durasi saja. Kosongkan pilihan tindakan dan nonaktifkan Mulai sampai pengguna memilih tindakan yang didukung.
- Proses yang berakhir, termasuk karena crash atau logout, tidak melanjutkan timer saat dibuka ulang. Tidak ada tindakan susulan.

## Kebutuhan kualitas

| ID | Sasaran | Cara memeriksa |
|---|---|---|
| Q01 | Semua alur inti dapat digunakan dengan keyboard dan pembaca layar | Jalankan M02 dalam [TESTING](TESTING.md) |
| Q02 | Teks dan tombol tetap terbaca pada skala layar 100%, 125%, 150%, dan 200% | Periksa jendela dan dialog pada M03 |
| Q03 | Timer mandiri dan privat | Jalankan tanpa jaringan. Periksa data lokal sesuai M05 |
| Q04 | Tidak ada aksi ganda atau eksekusi setelah pembatalan | Jalankan U04 sampai U08 dan I02 |
| Q05 | Jendela dan tray tetap selaras | Jalankan M01. Perbedaan tampilan maksimal satu detik saat UI responsif |

## Di luar versi pertama

- Impor atau pembatalan timer dari CMD, Run, Task Scheduler, atau aplikasi lain.
- Penjadwalan berdasarkan jam tertentu, pengulangan, beberapa timer paralel, dan membangunkan perangkat.
- Riwayat permanen, tema terang, mulai bersama Windows, akun, sinkronisasi, serta pembaruan otomatis.
- Menahan sleep otomatis Windows, memaksa aplikasi lain tutup, atau menjamin Windows menyelesaikan permintaan daya.

Lihat [rancangan antarmuka](UI_UX.md) dan [alasan keputusan](DECISIONS.md) sebelum memperluas cakupan.
