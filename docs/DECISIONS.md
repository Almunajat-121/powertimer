# Catatan keputusan PowerTimer

Catatan ini membedakan tujuan pengguna dari pilihan rancangan yang masih bisa berubah. Status **Usulan** berarti pilihan awal untuk membantu implementasi, belum menjadi keputusan final pengguna. Saat mengganti keputusan, pertahankan alasan lama dan tambahkan ID pengganti.

## D01 · Timer dikelola di dalam aplikasi

**Status** — Arah produk awal.

Pengguna ingin melihat dan menambah sisa durasi tanpa menebak jam mulai. Aplikasi memegang tenggat sendiri dan hanya mengirim permintaan daya ketika waktunya tiba. Karena itu, pembatalan tidak menyentuh timer lain di Windows. Konsekuensinya, proses PowerTimer harus tetap berjalan. Menutup proses mengakhiri timer.

## D02 · C#, .NET 10, WPF dan MVVM

**Status** — Usulan.

Fokus versi pertama adalah desktop Windows. WPF menyediakan XAML dan binding untuk memisahkan tampilan dari ViewModel. Core ditempatkan dalam pustaka terpisah agar waktu dan status dapat diuji tanpa membuka jendela. Konsekuensinya, pengujian antarmuka memerlukan Windows. Tinjau kembali bila platform lain masuk lingkup.

## D03 · Durasi memakai waktu berlalu

**Status** — Usulan.

Pengguna yang memilih dua jam mengharapkan durasi dua jam walaupun jam sistem dikoreksi. Gunakan waktu berlalu yang memperhitungkan suspend, lalu hitung target kalender untuk ditampilkan. Jika fitur jadwal berbasis jam lokal ditambahkan, buat aturan terpisah untuk jadwal tersebut.

## D04 · Jangan mengeksekusi timer yang terlewat

**Status** — Usulan konservatif.

Laptop yang dibuka kembali tidak seharusnya langsung mati karena timer lama. Jika bangun tepat pada atau sesudah target, atau evaluasi biasa terlambat lebih dari 5 detik, tandai Missed. Akibatnya, sistem yang sangat sibuk bisa melewatkan tindakan yang diinginkan. Evaluasi ambang 5 detik berdasarkan pengujian tanpa menghapus perlindungan resume.

## D05 · Simulasi sebagai mode awal

**Status** — Aturan pengembangan dan usulan pengalaman rilis.

Mengembangkan timer daya berisiko menghentikan pekerjaan yang sedang berlangsung. Debug dan pengujian selalu menggunakan simulasi atau fake. Pengguna build rilis yang mendukungnya memilih tindakan nyata secara eksplisit per sesi. Konsekuensinya, dibutuhkan satu langkah tambahan saat ingin menggunakan mode nyata. Mode harus selalu terlihat.

## D06 · Preferensi JSON tanpa pemulihan timer

**Status** — Usulan.

Versi awal hanya perlu mengingat tindakan dan durasi. JSON lokal cukup untuk kebutuhan ini. Menyimpan timer aktif berisiko memicu tindakan lama setelah reboot. Jangan memulihkan eksekusi atau mode nyata. Pertimbangkan penyimpanan lain hanya bila kebutuhan riwayat atau migrasi bertambah.

## D07 · Satu timer dan satu instans per sesi

**Status** — Usulan.

Dua jadwal daya bersamaan membuat pembatalan ambigu. Jendela dan tray berbagi satu koordinator. Membuka aplikasi kedua mengarahkan pengguna kembali ke instans pertama. Batas ini tidak menghalangi program lain atau sesi pengguna Windows lain untuk menjadwalkan tindakan.

## D08 · Lingkup rilis awal

**Status** — Usulan.

Prioritaskan alur durasi, peringatan, penambahan, pembatalan, dan tray. Batas satu menit sampai 24 jam menjaga formulir sederhana. Tema gelap dan paket portable menjadi titik awal. Jadwal jam tertentu, riwayat, tema terang, serta installer menunggu evaluasi versi pertama.

## D09 · Pisahkan kompilasi adapter dari paket simulasi

**Status** — Diterapkan untuk pengembangan, memperjelas D05.

Debug, Release standar dan ZIP lokal memakai simulasi. Referensi adapter memerlukan Release khusus dengan properti build `EnableWindowsPower`. Proyek uji menolak properti aktif. Dalam kompilasi khusus, pemilihan tindakan nyata tetap memerlukan argumen tunggal yang sesuai dan konfirmasi sesi. Setiap kombinasi dengan `--simulate` selalu memilih simulasi. Lihat [arsitektur](ARCHITECTURE.md).

## D10 · Portable untuk penggunaan pribadi

Menggantikan aturan konfirmasi sesi D09. Paket Release mandiri satu berkas dengan `PortablePower=true` dan `EnableWindowsPower=true` membuka mode nyata tanpa argumen. Release dengan adapter tetap menerima `--real` sebagai argumen tunggal. Semua kombinasi dengan `--simulate` tetap memakai simulasi. Persetujuan diminta setiap kali pengguna memulai timer. Mode dan timer aktif tidak disimpan.

## Cara mencatat perubahan

Gunakan ID berikutnya, judul, status, persoalan yang dihadapi, pilihan yang diambil, dampak dan kondisi peninjauan ulang. Hubungkan perubahan ke [persyaratan](PRD.md), [arsitektur](ARCHITECTURE.md), dan [tugas](TASKS.md) yang terdampak.
