---
name: powertimer-ui-audit
description: Audit desain, aksesibilitas dan alur WPF PowerTimer saat meninjau spesifikasi UI, tangkapan layar atau perubahan tampilan.
---

# Audit antarmuka PowerTimer

Gunakan bagian terkait dari [desain](../../../docs/UI_UX.md), [PRD](../../../docs/PRD.md) dan [uji manual](../../../docs/TESTING.md). Batasi pemeriksaan pada alur terdampak.

- Bila hanya ada dokumen atau XAML, catat ketidakjelasan dan risiko desain. Tandai tampilan dan interaksi yang belum diamati.
- Untuk aplikasi yang tersedia, gunakan simulasi saja. Periksa jendela PowerTimer pada ukuran awal dan lebar minimum sesuai M03. Batasi bukti visual pada jendela aplikasi tanpa data pribadi.
- Saat siap, periksa apakah memilih preset jelas berbeda dari memulai timer. Saat aktif, pastikan tindakan, mode, sisa dan tombol batal langsung terlihat. Tandai ornamen, panel berulang, teks pengisi atau animasi jika mengaburkan urutan itu. Jelaskan dampak konkret.
- Periksa target besok, 24:00:00, pesan panjang dan peringatan menit terakhir. Bandingkan jendela dengan tray. Pastikan penambahan waktu mengakhiri peringatan lama dan notifikasi statis tidak menjanjikan hitung mundur yang sudah usang.
- Uji fokus dan pembaca layar lewat M02. Gambar saja tidak membuktikan navigasi keyboard, pengumuman status atau pembatalan. Bedakan simulasi, permintaan terkirim dan hasil nyata.

Urutkan temuan berdasarkan risiko salah tindakan atau gagal membatalkan, hambatan akses, lalu kosmetik. Untuk tiap masalah sebutkan keadaan, bukti, dampak, perbaikan terkecil dan cara menguji ulang. Laporkan bagian yang belum diuji tanpa skor spekulatif.
