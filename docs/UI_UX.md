# Desain antarmuka PowerTimer

Pengguna harus dapat menjawab tiga pertanyaan dalam sekali lihat. Apa yang akan terjadi? Berapa lama lagi? Bagaimana membatalkannya?

## Jendela utama

Gunakan satu jendela WPF dengan bingkai standar Windows. Ukuran konten awal 440 × 560 DIP dan lebar minimum 340 DIP. Sesuaikan tinggi dengan area kerja monitor. Pada ruang sempit, susun kontrol secara vertikal dan izinkan gulir. Pertahankan akses ke tombol Batalkan timer.

| Urutan | Saat siap | Saat aktif |
|---|---|---|
| 1 | Nama aplikasi dan label mode | Nama aplikasi dan label mode yang sama |
| 2 | Pemilih tindakan berbentuk daftar | Tindakan aktif dalam teks besar |
| 3 | Kolom Jam dan Menit dengan label permanen | Sisa HH:mm:ss dengan digit berlebar tetap |
| 4 | Preset 15 mnt, 30 mnt, 1 jam, 2 jam | Target lokal dan hari, misalnya Besok pukul 01.44.22 |
| 5 | Pratinjau waktu target | Tombol +5 menit, +15 menit, +30 menit |
| 6 | Tombol mulai dan penjelasan mode | Tombol Batalkan timer dan area pesan |
| 7 | Bantuan singkat tentang timer eksternal | Petunjuk bahwa X menyembunyikan ke tray jika tersedia |

Hindari grafik bergerak atau animasi per detik. Sisa waktu menjadi elemen paling menonjol. Saat memasukkan durasi manual, tandai preset terpilih hanya jika nilainya benar-benar cocok.

## Contoh tampilan dalam kata-kata

**Siap** — Label SIMULASI, tindakan Matikan komputer, input 02 jam 00 menit. Pratinjau “Jika dimulai sekarang, timer selesai besok pukul 01.44.22”. Tombol “Simulasikan mati dalam 2 jam”.

**Berjalan** — Judul “Matikan komputer”, angka **01:30:00**, target “Besok pukul 01.44.22”, tiga pilihan tambah waktu, lalu tombol “Batalkan timer”. Jangan tampilkan pemilih tindakan yang masih bisa diubah.

**Menit terakhir** — Tampilkan ikon dan teks “Komputer akan dimatikan dalam 45 detik. Simpan pekerjaanmu.” Dalam simulasi gunakan “Simulasi selesai dalam 45 detik. Komputer tetap menyala.” Jangan mencuri fokus aplikasi lain.

## Mode dan umpan balik

- **SIMULASI** menjadi mode awal. Tampilkan “Tidak ada perubahan daya pada komputer.” Di Debug, sembunyikan opsi nyata.
- **AKSI NYATA** hanya tersedia di build yang mendukungnya. Pemilihan eksplisit berlaku selama sesi. Jelaskan bahwa pekerjaan yang belum disimpan berisiko hilang. Jangan jadikan Enter pada saat aplikasi dibuka sebagai jalan pintas memulai aksi nyata.
- Contoh tombol nyata “Matikan dalam 30 menit”, “Mulai ulang dalam 1 jam”, “Tidur dalam 15 menit”, dan “Hibernasi dalam 2 jam”. Untuk nilai campuran gunakan “1 jam 15 menit”.
- Saat mengirim permintaan, nonaktifkan tombol yang sudah tidak berlaku. Tampilkan “Mengirim permintaan ke Windows…”. Hindari menampilkan sukses sebelum ada hasil.

| Kondisi | Teks yang disarankan | Langkah pengguna |
|---|---|---|
| Durasi nol atau di luar batas | Pilih durasi antara 1 menit dan 24 jam. | Perbaiki kolom yang ditandai |
| Menit melebihi 59 | Masukkan menit dari 0 sampai 59. | Kembali ke kolom Menit |
| Hibernasi tidak tersedia | Hibernasi tidak tersedia pada perangkat ini. | Pilih tindakan lain |
| Timer dibatalkan | Timer PowerTimer dibatalkan. | Buat timer baru |
| Simulasi selesai | Simulasi selesai. Tidak ada tindakan daya yang dijalankan. | Kembali ke formulir |
| Permintaan diterima | Permintaan telah dikirim ke Windows. | Periksa respons sistem |
| Windows menolak | Windows menolak permintaan. Timer sudah berhenti. | Tinjau alasan sebelum mencoba lagi |
| Tenggat terlewat | Waktu timer terlewat. Tidak ada tindakan yang dijalankan. | Buat timer baru jika perlu |
| Preferensi gagal disimpan | Timer tetap berjalan. Pilihan ini tidak tersimpan. | Lanjutkan menggunakan timer |

## Tray dan penutupan

- Klik ikon untuk menampilkan dan memfokuskan jendela. Tooltip ringkas berisi mode, tindakan dan sisa waktu, misalnya “SIMULASI · Tidur · 00:18:42”.
- Urutan menu adalah Buka PowerTimer, status dan target, Tambah waktu, Batalkan timer, Keluar. Nonaktifkan tindakan yang tidak berlaku.
- Saat aktif dan tray tersedia, X menyembunyikan jendela. Beri petunjuk pada pemakaian pertama. Saat siap atau terminal, X keluar. Saat Executing, tunggu hasil sebelum keluar.
- Jika tray tidak tersedia saat aktif, X membuka dialog yang sama dengan Keluar. Judul “Keluar dan batalkan timer?” dengan tombol **Tetap berjalan** sebagai pilihan aman dan **Batalkan timer dan keluar** sebagai tindakan eksplisit. Escape mempertahankan timer.
- Jika notifikasi sistem diblokir, peringatan di jendela tetap muncul. Klik notifikasi hanya membuka aplikasi. Abaikan notifikasi lama.
- Gunakan hitung mundur detik di jendela. Untuk notifikasi statis, sebutkan mode dan target tetap, misalnya “Simulasi mati dijadwalkan pukul 01.44.22”. Hindari angka sisa detik yang akan usang.
- Setelah dialog keluar ditutup dengan Escape atau Tetap berjalan, kembalikan fokus ke pemicu bila tersedia. Jika menu tray sudah tertutup, pertahankan akses keyboard melalui ikon tray tanpa membuka jendela secara paksa.

## Gaya visual awal

| Token | Nilai | Pemakaian |
|---|---|---|
| Background | `#10151D` | Latar jendela |
| Surface | `#1B2533` | Area input dan panel |
| TextPrimary | `#F5F7FA` | Judul dan angka |
| TextSecondary | `#BAC7D8` | Label dan bantuan |
| Accent | `#75DCC8` | Tombol utama dengan teks gelap |
| Warning | `#FFD089` | Ikon dan pesan peringatan |
| Danger | `#FFAAAA` | Teks kesalahan dan aksi keluar yang membatalkan |
| Focus | `#9DCBFF` | Garis fokus keyboard |

Gunakan Segoe UI untuk teks dan Consolas atau angka tabular untuk countdown. Ukuran awal 14 DIP untuk isi, 20 DIP untuk judul, dan 56 DIP untuk timer. Gunakan grid jarak 8 DIP, margin luar 24 DIP, serta tinggi tombol minimal 40 DIP. Pastikan tombol Batalkan mudah ditemukan dalam kondisi peringatan.

## Aksesibilitas

- Urutan Tab mengikuti urutan tampilan. Setiap tombol dapat diaktifkan lewat keyboard. Escape di jendela utama tidak membatalkan timer.
- Beri nama aksesibel untuk setiap kontrol. Pembaca layar mengumumkan pergantian status dan peringatan satu kali. Sediakan pembacaan sisa waktu saat diminta tanpa pengumuman otomatis setiap detik.
- Saat angka memiliki fokus, Enter atau Space meminta pembacaan sisa waktu terbaru. Nama aksesibel angka tetap sama selama hitung mundur. Menahan tombol tidak mengulang permintaan.
- Jangan hanya mengandalkan warna untuk membedakan mode atau kegagalan. Pada tema kontras tinggi Windows, gunakan warna teks sistem untuk garis batas tombol sekunder dan pilihan tindakan agar terlihat di atas latar jendela. Targetkan kontras 4,5 banding 1 untuk teks biasa.
- Jalankan [M01 sampai M04](TESTING.md) pada skala layar yang berbeda. Periksa juga teks panjang, tanggal esok hari, dan 24:00:00.
