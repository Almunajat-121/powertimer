# PowerTimer

**Lihat sisa waktu, tambah durasi, atau batalkan timer sebelum laptop mati.**

PowerTimer dirancang sebagai aplikasi desktop Windows berbahasa Indonesia. Pengguna dapat membuat satu timer untuk mematikan komputer, memulai ulang, tidur, atau hibernasi. Jendela bisa disembunyikan ke area notifikasi Windows selama timer berjalan.

> **Status proyek** — Tahap perencanaan. Paket ini berisi dokumentasi untuk memulai pengembangan. Belum ada aplikasi, berkas solusi, atau pengujian yang dapat dijalankan.

## Contoh penggunaan yang dituju

Kamu mulai menonton pukul 23.44 dan memilih **Matikan komputer · 2 jam**. Aplikasi menampilkan target **besok pukul 01.44**. Pukul 00.14, sisa waktunya 01:30:00. Pilih **+15 menit** untuk mengubahnya menjadi 01:45:00 dengan target 01.59. Pilih **Batalkan timer** jika ingin laptop tetap menyala.

PowerTimer hanya mengelola timer yang dibuat di aplikasi ini. Timer yang sudah dibuat lewat Run, CMD, atau aplikasi lain tetap terpisah. Angka di layar tidak boleh memberi kesan bahwa aplikasi telah mendeteksi atau membatalkan timer eksternal.

## Mulai di Codex

1. Ekstrak arsip ke folder induk, misalnya `D:\Projects`. Buka folder `PowerTimer` yang langsung memuat `AGENTS.md` dan `docs`.
2. Baca [petunjuk kerja](AGENTS.md), [kondisi proyek](docs/CONTEXT.md), dan [daftar tugas](docs/TASKS.md).
3. Gunakan instruksi awal berikut di Codex.

> Baca AGENTS.md, docs/CONTEXT.md dan docs/TASKS.md. Kerjakan T01 sampai T03 sesuai dependensi. Cek dulu isi folder dan SDK. Jika prasyarat belum ada, beri tahu saya kendala spesifiknya. Gunakan simulasi saja. Jalankan pengujian yang tersedia, catat hasilnya, lalu perbarui status tugas dan konteks.

## Lingkungan pengembangan

Rancangan awal menggunakan C#, .NET 10, WPF, MVVM, dan xUnit. Target awal adalah desktop Windows x64. Preferensi pengguna disimpan sebagai JSON lokal. Aplikasi dirancang untuk bekerja tanpa internet. Proses pemulihan paket pengembangan dapat membutuhkan koneksi.

Pemeriksaan awal dari PowerShell di akar proyek dapat dilakukan sebelum ada kode.

```powershell
git --version
dotnet --list-sdks
dotnet new list wpf
dotnet new list xunit
```

Pada T02, jika belum ada solusi, gunakan `dotnet new sln -n PowerTimer --format sln` agar nama solusi cocok dengan perintah di bawah. Lihat [referensi template .NET](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-new-sdk-templates#sln).

Setelah T02 membuat solusi dan T03 menyiapkan simulasi, gunakan perintah berikut dari akar proyek.

```powershell
dotnet restore .\PowerTimer.sln
dotnet build .\PowerTimer.sln -c Debug --no-restore
dotnet test .\PowerTimer.sln -c Debug --no-build
dotnet run --project .\src\PowerTimer\PowerTimer.csproj -c Debug -- --simulate
```

Pastikan label **SIMULASI** terlihat sebelum mencoba timer. Jika label hilang, tutup aplikasi dan periksa konfigurasi. Lihat [panduan pengujian](docs/TESTING.md) untuk langkah berikutnya.

## Peta dokumentasi

| Pertanyaan | Baca |
|---|---|
| Bagaimana Codex bekerja di proyek ini? | [AGENTS.md](AGENTS.md) |
| Fitur apa yang termasuk versi pertama? | [PRD.md](docs/PRD.md) |
| Bagaimana timer dan layanan Windows berinteraksi? | [ARCHITECTURE.md](docs/ARCHITECTURE.md) |
| Bagaimana tampilan dan teks antarmuka? | [UI_UX.md](docs/UI_UX.md) |
| Apa urutan pekerjaan dan syarat selesainya? | [TASKS.md](docs/TASKS.md) |
| Apa yang sudah dikerjakan pada sesi terakhir? | [CONTEXT.md](docs/CONTEXT.md) |
| Mengapa pilihan teknis ini diambil? | [DECISIONS.md](docs/DECISIONS.md) |
| Bagaimana menguji tanpa mematikan laptop? | [TESTING.md](docs/TESTING.md) |
| Perubahan apa yang sudah tersedia? | [CHANGELOG.md](CHANGELOG.md) |

## Batas penggunaan

Timer memerlukan proses PowerTimer yang tetap hidup. Menutup jendela ke tray berbeda dengan keluar dari aplikasi. Versi pertama tidak membangunkan komputer, tidak mempertahankan timer setelah proses berakhir, dan tidak memaksa aplikasi lain ditutup. Simpan pekerjaan sebelum menggunakan tindakan daya nyata.
