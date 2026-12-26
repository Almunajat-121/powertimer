# PowerTimer

PowerTimer adalah aplikasi Windows untuk mematikan komputer, memulai ulang, mengaktifkan mode tidur, atau melakukan hibernasi setelah waktu yang kamu tentukan. Antarmukanya berbahasa Indonesia dan bisa digunakan tanpa koneksi internet.

> **Paket portable membuka mode AKSI NYATA dengan klik dua kali.** Timer baru berjalan setelah kamu mengonfirmasi tindakan dan durasi. Build standar dan paket simulasi tidak menjalankan tindakan daya.

## Menggunakan timer

Klik ikon di sebelah kiri tombol minimalkan untuk memilih tema **Sistem**, **Terang**, atau **Gelap**. PowerTimer menyimpan pilihan di `%LocalAppData%\PowerTimer\theme.txt`. Mengganti tema tidak mengubah waktu selesai.

1. Pilih tindakan, misalnya **Matikan komputer**, lalu tentukan durasi.
2. Periksa mode dan waktu selesai. Memilih durasi seperti **1 jam** hanya mengisi formulir. Tekan tombol mulai di bawahnya untuk menjalankan timer.
3. Saat timer berjalan, klik **×** untuk menyembunyikan jendela. Klik ikon PowerTimer di area notifikasi Windows untuk membukanya kembali.
4. Jika perlu waktu tambahan, pilih **+5 menit**, **+15 menit**, atau **+30 menit**. Pilih **Batalkan timer** jika rencana berubah.

Saat fokus keyboard berada pada angka hitung mundur, tekan **Enter** atau **Spasi** agar pembaca layar membacakan sisa waktu.

PowerTimer mengelola satu timer dan hanya mengontrol timer yang dibuat di aplikasi ini. Jika kamu keluar dari aplikasi, timer berhenti. PowerTimer tidak membangunkan komputer yang sedang tidur.

## Menjalankan dari kode sumber

Siapkan Windows x64 dan .NET 10 SDK. Buka PowerShell di folder yang berisi `PowerTimer.sln`. Jalankan perintah berikut untuk mencoba aplikasi dalam mode simulasi dengan profil pengujian terpisah.

```powershell
. .\tools\UseProjectSdk.ps1
dotnet restore .\PowerTimer.sln
dotnet run --project .\src\PowerTimer\PowerTimer.csproj -c Debug -- --simulate --test-profile
```

### Paket simulasi

Untuk membuat paket yang bisa dijalankan tanpa memasang .NET di komputer tujuan, jalankan perintah berikut dari folder utama proyek.

```powershell
.\tools\PublishSimulation.ps1
```

Ekstrak seluruh isi `artifacts\PowerTimer-Simulasi-win-x64.zip`, lalu buka `PowerTimer.exe`. Paket ini hanya mendukung simulasi, termasuk saat dijalankan dengan `--real`.

### Aksi nyata

Jalankan perintah berikut dari folder utama proyek untuk membuat satu berkas EXE Windows x64 yang sudah menyertakan runtime .NET.

```powershell
.\tools\PublishPortable.ps1
```

Salin `artifacts\PowerTimer-Portable-win-x64\PowerTimer.exe` ke folder pilihanmu. Jika masih ada PowerTimer yang berjalan, pilih **Keluar** dari menu ikon di area notifikasi terlebih dahulu.

1. Klik dua kali **PowerTimer.exe**. Pastikan label **AKSI NYATA** terlihat.
2. Pilih tindakan dan durasi, lalu tekan **Mulai timer**.
3. Periksa tindakan, durasi, dan perkiraan waktu selesai. Tekan **Kembali** untuk mengubah pilihan atau **Mulai timer** untuk mengonfirmasi. Hitung mundur dimulai saat kamu mengonfirmasi.

Simpan pekerjaan sebelum waktu habis. Dukungan tidur dan hibernasi bergantung pada perangkat dan konfigurasi Windows. Untuk berlatih tanpa menjalankan tindakan daya, gunakan paket simulasi atau jalankan EXE portable dengan argumen `--simulate`.

## Pengembangan

| Lokasi | Isi |
| --- | --- |
| [src/PowerTimer](src/PowerTimer) | Antarmuka WPF, ViewModel, simulasi, dan ikon area notifikasi |
| [src/PowerTimer.Core](src/PowerTimer.Core) | Logika hitung mundur dan pengelolaan timer |
| [src/PowerTimer.Windows](src/PowerTimer.Windows) | Integrasi dengan API daya Windows |
| [tests](tests) | Pengujian otomatis |
| `artifacts\` | Hasil publikasi lokal dan paket ZIP |

Untuk memeriksa perubahan, jalankan pengujian standar dari folder utama proyek. Pengujian ini menggunakan simulasi.

```powershell
dotnet test .\PowerTimer.sln -m:1 -c Debug
dotnet test .\PowerTimer.sln -m:1 -c Release
```

PowerTimer menyimpan tindakan dan durasi terakhir di `%LocalAppData%\PowerTimer\settings.json`. Opsi `--test-profile` menyimpan preferensi di `TestResults\PowerTimer\settings.json` di samping aplikasi.

## Status pengujian

Uji timer satu menit berhasil mematikan mesin virtual Windows 11 di VirtualBox. Mesin virtual tersebut tidak mendukung tidur dan hibernasi. Pengujian itu belum memverifikasi mulai ulang, tidur, atau hibernasi pada perangkat fisik.

[Panduan pengujian](docs/TESTING.md) · [Catatan verifikasi](docs/CONTEXT.md) · [Arsitektur](docs/ARCHITECTURE.md) · [Riwayat perubahan](CHANGELOG.md)
