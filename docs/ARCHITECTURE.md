# Arsitektur PowerTimer

Rancangan ini memisahkan perhitungan waktu dari antarmuka dan akses Windows. Nama tipe di bawah merupakan usulan untuk implementasi. Kontrak perilaku mengikuti [PRD](PRD.md).

## Struktur target

| Lokasi | Isi dan tanggung jawab |
|---|---|
| `PowerTimer.sln` | Solusi untuk membangun aplikasi dan pengujian dari akar proyek |
| `src/PowerTimer.Core/` | Pustaka net10.0. Aturan timer, validasi, snapshot, kontrak waktu dan tindakan |
| `src/PowerTimer/` | Aplikasi WPF net10.0-windows. Memilih implementasi layanan saat startup |
| `src/PowerTimer/Views/` | XAML jendela, dialog, dan perilaku khusus window |
| `src/PowerTimer/ViewModels/` | Properti binding, validasi tampilan dan perintah pengguna |
| `src/PowerTimer/Services/` | Tray, preferensi, notifikasi, sesi tunggal, sumber waktu Windows, dan pelaksana simulasi |
| `src/PowerTimer/Resources/` | Warna, gaya, string, ikon, dan template bersama |
| `src/PowerTimer.Windows/` | Adaptasi daya nyata khusus Windows. Tambahkan pada T10. Jangan referensikan dari aplikasi Debug atau proyek uji otomatis |
| `tests/PowerTimer.Core.Tests/` | xUnit untuk mesin timer murni dengan jam buatan |
| `tests/PowerTimer.Tests/` | Pengujian integrasi UI dan layanan menggunakan implementasi palsu di Windows |

Core tidak mengenal WPF, Win32, JSON, atau sistem berkas. Aplikasi bergantung pada Core. Adaptasi Windows mengimplementasikan kontrak Core. Gunakan wiring konstruktor sederhana di startup aplikasi. Tambahkan container hanya bila ada kebutuhan nyata.

## Aliran satu perintah

1. ViewModel atau menu tray mengirim perintah ke satu instans `TimerCoordinator`.
2. Koordinator memproses perintah dan kejadian waktu secara berurutan. Ambil waktu baru saat memproses, lalu periksa ID, status, dan batas waktu.
3. Mesin timer mengembalikan snapshot baru dan efek yang harus dijalankan. Publikasikan snapshot yang sama ke jendela dan tray melalui dispatcher.
4. Jalankan efek di luar bagian yang mengubah status. Efek lambat tidak boleh menahan thread UI. Hasil membawa ID timer asal agar callback lama bisa diabaikan.

## Model inti

| Tipe | Isi |
|---|---|
| `PowerAction` | Shutdown, Restart, Sleep, Hibernate |
| `TimerState` | Idle, Running, Warning, Executing, Cancelled, Completed, Failed, Missed |
| `TimerSnapshot` | ID sesi timer, status, tindakan, sisa presisi penuh, target lokal jika aktif, pesan hasil dan nomor fase peringatan |
| `ITimeSource` | Waktu berlalu monoton yang mencakup suspend, waktu UTC sekarang, dan konversi ke zona lokal |
| `IPowerExecutor` | Memeriksa dukungan tindakan dan mengirim satu permintaan bertipe. Tidak menerima perintah shell bebas |
| `ExecutionResult` | Simulated, Requested, Unsupported, Denied, atau Failed beserta alasan yang aman untuk ditampilkan |
| `IUserSettingsStore` | Membaca dan menyimpan preferensi tervalidasi |
| `INotificationService` | Menampilkan peringatan dengan ID timer dan fase, serta menutup peringatan yang usang |

## Transisi

| Sebelum | Pemicu dan syarat | Sesudah | Efek |
|---|---|---|---|
| Idle atau hasil terminal | Mulai valid | Running atau Warning | Buat ID baru dan tetapkan tenggat |
| Running | Sisa dalam (0, 60 detik] | Warning | Tambah nomor fase dan kirim satu peringatan |
| Running atau Warning | Tambah valid sebelum tenggat | Running | Geser tenggat dan tutup peringatan lama |
| Running atau Warning | Batal sebelum tenggat | Cancelled | Putuskan pemicu timer dan tutup peringatan |
| Running atau Warning | Tenggat tercapai saat terjaga, terlambat paling banyak 5 detik | Executing | Klaim hak eksekusi satu kali sebelum memanggil pelaksana |
| Running atau Warning | Terlewat menurut F10 | Missed | Tidak mengirim permintaan |
| Executing | Simulated atau Requested | Completed | Tampilkan hasil sesuai mode |
| Executing | Ditolak, tidak didukung, atau gagal | Failed | Tampilkan alasan tanpa mengulang |
| Hasil terminal | Kembali ke formulir | Idle | Kosongkan hasil tanpa membuat timer |

Hasil terminal adalah Cancelled, Completed, Failed, dan Missed. Executing menolak semua perubahan timer sampai hasil tersedia. Completed berarti pekerjaan PowerTimer selesai. Keberhasilan Windows benar-benar mematikan komputer tidak bisa disimpulkan dari status itu.

## Waktu dan konkurensi

Gunakan satuan presisi penuh yang konsisten. Untuk Windows, evaluasi [GetTickCount64](https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-gettickcount64) sebagai basis waktu sejak boot dan validasi perilaku suspend pada perangkat target. Jangan memakai waktu kalender sebagai satu-satunya dasar durasi.

```text
deadline = elapsedNow + duration
rawRemaining = deadline - elapsedNow
remaining = max(0, rawRemaining)
displaySeconds = ceiling(remaining.TotalSeconds)
targetLocal = ToLocal(utcNow + remaining)
```

- Tambahan waktu mengubah deadline lama. Jangan mulai ulang dari durasi awal atau dari angka yang dibulatkan di layar.
- Gunakan satu pemicu evaluasi berkala selama aktif, misalnya setiap 250 milidetik. Perbarui teks hanya ketika nilainya berubah. Hentikan pemicu setelah timer berakhir.
- Setiap perintah memeriksa kedaluwarsa terlebih dahulu. Klaim Executing dan penolakan perubahan dilakukan pada antrean serial yang sama, sebelum operasi asinkron dimulai.
- Ikat callback ke ID timer. Untuk peringatan, sertakan juga nomor fase. Abaikan hasil lama, klik ganda, notifikasi terlambat, serta kejadian yang sudah pernah diproses.
- Saat suspend, cegah eksekusi hingga resume dievaluasi. Saat resume, bandingkan waktu bangun dengan tenggat sebelum memproses tick tertunda. Periksa juga riwayat waktu bangun dari sumber sistem jika urutan event tidak terjamin. Jika bukti tidak cukup untuk membedakan bangun terlambat dari tick biasa, pilih Missed ketika ada indikasi interupsi.
- Untuk memformat 24 jam, gunakan total jam utuh. Komponen jam dari durasi saja dapat kembali ke nol saat tepat satu hari.

## Siklus hidup Windows

- Satu instans per sesi pengguna melalui mutex lokal bernama. Instans kedua meminta instans pertama tampil lewat sinyal lokal terbatas pada pengguna yang sama. Jika gagal, beri pesan dan keluar tanpa membuat timer lain.
- Jendela dan tray menggunakan koordinator yang sama. Jika tray gagal dibuat, cegah jendela tersembunyi tanpa jalur untuk kembali. Lepaskan ikon, mutex, dan langganan event ketika keluar.
- Untuk perubahan status daya, gunakan adapter penanganan suspend dan resume. Uji urutan event terbalik dan wake yang berdekatan dengan tenggat.
- Jangan mendaftarkan countdown Windows saat pengguna menekan Mulai. Selama timer aktif, pembatalan cukup mengubah status lokal.

## Pemilihan pelaksana daya

| Kondisi | Pelaksana |
|---|---|
| Pengujian otomatis | Fake yang menyimpan jumlah panggilan di memori |
| Debug, opsi simulasi, atau pilihan mode tidak jelas | Simulasi |
| Release khusus dengan `--real` atau paket portable khusus tanpa argumen | Adapter Windows dengan pemeriksaan kapabilitas dan konfirmasi setiap timer |

Build Release saja tidak mengaktifkan tindakan nyata. Jangan simpan izin mode nyata lintas sesi. Kunci mode sejak timer dimulai sampai hasil terminal. Saat permintaan nyata gagal, laporkan kegagalan apa adanya. Jangan mengganti kegagalan dengan simulasi sukses.

Untuk T10, tinjau [ExitWindowsEx](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-exitwindowsex) dan [SetSuspendState](https://learn.microsoft.com/en-us/windows/win32/api/powrprof/nf-powrprof-setsuspendstate). Periksa hak akses, parameter, dukungan perangkat, dan kode kegagalan. Hindari flag paksa dan peningkatan hak otomatis. Bedakan keadaan perangkat yang tidak mendukung dari akses yang ditolak.

## Integrasi yang tersedia

Sumber waktu memakai [QueryInterruptTime](https://learn.microsoft.com/en-us/windows/win32/api/realtimeapiset/nf-realtimeapiset-queryinterrupttime) melalui API set Windows dan [LastWakeTime](https://learn.microsoft.com/en-us/windows/win32/api/powerbase/nf-powerbase-callntpowerinformation) dalam satuan 100 ns. PowerMonitor meneruskan suspend dan resume ke dispatcher. Jika waktu bangun tidak tersedia dan kedua event datang sesudah evaluasi, deteksi interupsi belum terjamin. Perilaku tidur fisik belum diverifikasi.

Proyek adapter dibangun melalui referensi kondisional aplikasi sesuai [D09](DECISIONS.md). Adapter memeriksa kapabilitas saat pemilihan serta eksekusi. Windows dapat menolak permintaan jika hak proses tidak mencukupi. Adapter mengaktifkan sementara hak yang sudah tersedia pada token proses. Pengujian otomatis hanya memakai pelaksana simulasi atau palsu.

## Penyimpanan lokal

Lokasi yang diusulkan adalah `%LocalAppData%\PowerTimer\settings.json`. Contoh data awal berikut menunjukkan seluruh data yang diperlukan.

```json
{
  "schemaVersion": 1,
  "lastAction": "Shutdown",
  "durationMinutes": 30
}
```

Simpan hanya pilihan saat Mulai berhasil. Validasi nilai ketika dibaca. Jika tindakan tersimpan tidak tersedia, minta pilihan baru tanpa mengeksekusi apa pun. Bila JSON rusak atau versinya tidak dikenal, gunakan nilai awal, beri tahu pengguna, dan jangan menimpa versi yang lebih baru. Tulis melalui berkas sementara di direktori yang sama lalu ganti secara atomik. Kegagalan menyimpan tidak membatalkan timer.

Jangan menyimpan ID sesi, tenggat aktif, izin aksi nyata, riwayat penggunaan perangkat, atau data pribadi. Log simulasi cukup di memori selama sesi. Lihat [TESTING](TESTING.md) untuk kontrak pembuktian.
