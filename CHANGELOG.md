# Riwayat perubahan PowerTimer

Catat perubahan yang sudah tersedia dan berdampak pada pengguna atau pengembang. Gunakan urutan terbaru terlebih dahulu. Saat membuat rilis, pindahkan isi bagian belum dirilis ke judul versi dan tanggal rilis yang sebenarnya.

## Belum dirilis

- Tema Sistem, Terang, dan Gelap dapat diganti selama timer berjalan. Ikon bilah judul dan konfirmasi menggunakan vektor. Tombol mulai tetap di bawah formulir.

- Hilangkan garis terputus di tepi jendela dan batasi indikator fokus pada navigasi keyboard.

- Tampilan ringkas dengan pilihan tindakan 2 × 2, hitung mundur, dan peringatan menit terakhir.
- Dialog konfirmasi menampilkan tindakan, durasi, dan perkiraan waktu selesai sebelum timer berjalan.
- Paket portable Windows x64 satu EXE membuka mode aksi nyata tanpa argumen. Paket simulasi tetap tersedia terpisah.

### Diperbaiki

- Simbol daya memenuhi lebih banyak ruang pada ikon PowerTimer agar terbaca di desktop dan tray. Latar gelap dihilangkan.

- Mode aksi nyata memakai hak daya yang tersedia pada token proses saat meminta tindakan ke Windows. Penolakan izin tetap ditampilkan jika hak itu tidak tersedia.

- Angka hitung mundur kini memiliki bingkai fokus yang mengikuti warna tema saat menerima fokus keyboard.

- Garis batas tombol sekunder dan pilihan tindakan tetap terlihat saat warna panel sama dengan latar dalam mode kontras tinggi.

- Angka hitung mundur memakai nama aksesibel yang tetap. Enter atau Space pada angka meminta pembacaan waktu terbaru.

- Jika tindakan tersimpan tidak didukung, PowerTimer mempertahankan durasi dan meminta pilihan baru sebelum timer dapat dimulai.

### Ditambahkan

- Logo PowerTimer pada berkas aplikasi, jendela utama, dan ikon area notifikasi.
- Pratinjau simulasi WPF dengan preset, tambah waktu, peringatan, pembatalan dan menu area notifikasi.
- Preferensi JSON, satu instans per sesi, penanganan interupsi dan pengujian dengan waktu buatan.
- Pembuatan ZIP simulasi mandiri untuk Windows x64. Validasi manual pada mesin bersih belum selesai.
- Adapter Windows terpisah untuk kompilasi Release khusus. Tindakan nyata belum diuji.
- Koordinasikan satu timer, peringatan, pembatalan dan interupsi
- Validasi durasi dan hitung sisa serta target lintas hari
- Tambahkan pelaksana simulasi dan label mode di jendela
- Buat solusi WPF, Core dan dua proyek pengujian
- Siapkan lingkungan SDK lokal dan pedoman mutu PowerTimer

- Paket dokumentasi awal untuk mengembangkan PowerTimer menggunakan Codex.
- Spesifikasi timer, rancangan antarmuka, pemisahan simulasi dari tindakan daya, serta skenario pengujian dengan waktu terkendali.
- [Daftar tugas](docs/TASKS.md) dan [catatan sesi](docs/CONTEXT.md) untuk melanjutkan pekerjaan di workspace baru.

Belum ada rilis aplikasi. Rencana fitur tersedia di [PRD](docs/PRD.md).
