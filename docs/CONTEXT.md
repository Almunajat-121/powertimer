# Konteks sesi PowerTimer

**Status** — Tampilan Stitch dan paket portable pribadi tersedia secara lokal. Catatan T01–T12 di bawah merupakan riwayat verifikasi.
## Tampilan Stitch dan portable · 26 Desember 2026

Revisi V3 tersedia di `artifacts/PowerTimer-Portable-v3-win-x64/PowerTimer.exe` dengan SHA-256 `56054A56F07401133E5D909F65B63EA8E873FE8D5BD022E70EA553B197B06327`. Kedua ekspor Stitch identik. Palet terang mengikuti spesifikasi warna yang disepakati. Tombol mulai berjarak 20 DIP dari bawah dan logo jendela memakai vektor. Debug dan Release masing-masing lulus 97 tes. Simulasi Debug dengan nama sesi terpisah membuktikan M08, pembatalan, tambah waktu, peringatan dan penyelesaian satu menit. Setelah V2 yang tidak memiliki timer aktif ditutup, EXE V3 lulus M07 dan M08 dengan `--simulate --test-profile`. Simulasi Matikan komputer satu menit selesai tanpa tindakan daya. Tema terang tetap tersimpan setelah aplikasi dibuka ulang. Tidak ada aksi daya nyata yang diuji.

Revisi terbaru tanpa bingkai luar tersedia di `artifacts/PowerTimer-Portable-v2-win-x64/PowerTimer.exe` dengan SHA-256 `2B988351DFE6968EED256F9BCA42CE143FDECAA27930C0A04E508F920057F272`. Debug dan Release masing-masing lulus 96 tes. Salinan Debug dengan nama sesi terpisah lulus simulasi satu menit, tambah waktu, batal dan pemeriksaan visual fokus Tab. EXE baru belum dijalankan karena versi lama masih aktif saat pengujian.

Debug dan Release standar masing-masing lulus 96 tes. Pemeriksaan jendela Debug pada 125% meliputi konfirmasi dan Kembali, timer dua jam, tambahan 15 menit, pembatalan, peringatan satu menit, tambahan lima menit, dan simulasi terpisah hingga selesai. Tampilan utama muat tanpa gulir setelah perbaikan.

Skrip PublishPortable dengan opsi offline menghasilkan satu EXE di `artifacts\PowerTimer-Portable-win-x64` dengan SHA-256 `4C7ADE7796F2AABD01838E1A57E7E78F12F363FD61079E24F03846434BC9A52F`. Salinan identik lulus M07 dalam simulasi. Konfigurasi Release berisi WINDOWS_POWER dan PORTABLE_POWER. Pembukaan tanpa argumen dan aksi nyata belum diuji pada paket ini. Pemeriksaan Narrator serta skala Windows langsung lainnya belum diulang pada desain baru.

## Bukti dan batas verifikasi

- Workspace aktif di D:\PowerTimer, cabang develop. Gunakan simulasi untuk semua pemeriksaan. Detail penerimaan ada di [daftar tugas](TASKS.md).
- Skill eksternal token-efficiency dan deslop dipasang lokal. Auditor UI khusus PowerTimer tersedia di proyek. Ketiganya lulus validasi struktur. Penghematan token belum diukur.
- **T01** Git 2.54.0.windows.1, tulis workspace berhasil. SDK 10.0.405 x64 lokal terverifikasi SHA512, dotnet new list menemukan wpf dan xunit. Gunakan tools/UseProjectSdk.ps1. SDK awalnya tidak ada di PATH.
- **T02** Restore berhasil. Build Debug tanpa peringatan. Dua proyek xUnit ditemukan, 2/2 uji arsitektur lulus.
- **T03** Debug 7/7 lulus termasuk I01. UI Automation menemukan SIMULASI di jendela Debug --simulate, proses keluar dengan bersih.
- **T04** Debug 25/25 lulus, termasuk U01–U03, U10, U12, U15 untuk perhitungan waktu.
- **T05** Debug 47/47 lulus termasuk U01–U15 dengan waktu dan pelaksana palsu. Belum menguji event Windows pada perangkat.

## Pemeriksaan lokal · 21 Desember 2026

- **T06–T10** Debug dan Release standar masing-masing 79/79 lulus (41 Core, 38 integrasi), tanpa peringatan build. Kompilasi khusus adapter Release terpisah berhasil. Tidak ada DLL adapter di hasil aplikasi standar dan uji. Tidak ada tindakan daya nyata atau permintaan ke Windows.
- **T11** Skenario U01–U15 dan I01–I08 diuji dengan jam terkendali, simulasi dan pengganti layanan. I03 juga diperiksa dengan dua proses paket. Hasil simulasi dan permintaan dibedakan lewat fake. Bukti Q04 mencakup batas batal dan eksekusi tunggal.
- **M01 / Q05** Uji kontrol WPF dan menu NotifyIcon dalam proses simulasi. X menyembunyikan jendela, +15 menggeser target 900 detik, kedua tampilan sama pada 02:14:59. Batal memperbarui menu. Kedua pilihan dialog keluar berhasil, ikon dinonaktifkan dan dilepas. Tidak memeriksa ikon langsung di Explorer.
- **M02 / Q01** UI Automation dan pesan keyboard terarah membuktikan urutan Tab, Space, Enter, Escape di jendela utama dan fokus setelah batal. Shift+Tab dari +15 ke +5 berhasil. Escape pada dialog mempertahankan ID dan timer aktif. Pada DLL sebelum koreksi garis batas, lima detik pengamatan UI Automation menunjukkan nol perubahan nama otomatis setelah perbaikan. Enter dan Space masing-masing mengirim satu notifikasi sisa waktu. Narrator membacakan SIMULASI, instruksi, peringatan menit terakhir, serta sisa satu kali per permintaan tanpa pembacaan tiap detik. Suara sistem memakai pelafalan Inggris. Narrator ditutup setelah uji.
- **M03 / Q02** Pemeriksaan visual Windows 125% pada lebar normal dan 340 DIP. Label terpotong dan fokus setelah pembatalan diperbaiki. Uji tata letak WPF memakai DPI buatan 100%, 125%, 150% dan 200%. Render tambahan di `.tools/ScaleCheck` menunjukkan formulir, 24 jam dan peringatan dengan pesan panjang tidak terpotong pada lebar 340 DIP di 100%, 150% dan 200%. Batas kontrol yang menyatu dengan latar diperbaiki. DLL ZIP terbaru diuji dengan dua palet kontras buatan dan empat skala (48 render, sampel 340 DIP ditinjau). Pemeriksaan Windows langsung pada tiga skala lain dan kontras tinggi masih diperlukan.
- **M04** Dua simulasi satu menit. Peringatan muncul, hilang setelah +5, lalu timer dibatalkan. Percobaan kedua selesai tanpa aksi daya. Jumlah permintaan notifikasi dan klik usang diuji dengan fake. Tampilan balon oleh Windows belum dipastikan.
- **M05 / Q03** Profil terisolasi berisi tiga kunci yang ditentukan. Peluncuran ulang memulihkan 24 jam dalam kondisi siap. Pemulihan JSON rusak, versi baru dan kegagalan tulis lulus uji. Uji regresi membuktikan tindakan tersimpan yang tidak tersedia tidak lagi diganti otomatis. Restore dari cache lokal dengan sumber kosong, build serta pengujian Debug dan Release berhasil tanpa sumber NuGet daring. Belum diverifikasi pada host offline.
- **T12 / M06** ZIP sebelum perbaikan aksesibilitas telah diekstrak dan dijalankan di host pengembangan. Pemeriksaan keyboard, instans tunggal, pemulihan dan keluar lulus. M01 diulang memakai DLL yang cocok dengan SHA256 hasil ekstraksi. Uji suara M02 menggunakan jendela WPF terisolasi sebelum koreksi garis batas. ZIP terakhir diekstrak dan DLL diperiksa melalui render kontras. Windows x64 bersih belum tersedia. Belum ada publikasi.

ZIP lokal `artifacts/PowerTimer-Simulasi-win-x64.zip` memiliki SHA256 `EF0CD28FD6592277DF70685ACBD8B016BBE110E23133508E69575731786698F3`. Ikuti [README](../README.md) untuk mereproduksi build. Skrip uji GUI sementara dan gambar di `.tools` tidak termasuk Git.

Untuk M05 dan M06, [konfigurasi uji offline](TESTING.md#uji-offline-pada-windows-sandbox) berhasil dibuat. XML, sintaks perintah, hash dan satu-satunya pemetaan baca-saja sudah diperiksa. Host Windows 11 Home Single Language tidak mendukung [Windows Sandbox](https://learn.microsoft.com/en-us/windows/security/application-security/application-isolation/windows-sandbox/). Gunakan PC atau VM uji Windows x64 bersih untuk M05 dan M06.

## VirtualBox untuk M05 dan M06

VM lokal `PowerTimer-Test` memakai Windows 11 Home x64, 2 CPU virtual, RAM 4 GiB, VDI dinamis 64 GiB, EFI, Secure Boot dan TPM 2.0. Jaringan, clipboard bersama dan seret-lepas dinonaktifkan. ISO instalasi sudah dilepas. Snapshot `Windows11-Offline-Sebelum-Uji` dibuat setelah VM macet dan dimatikan paksa. Pemulihan snapshot dapat menampilkan ulang pilihan privasi.

Hasil terbaru di VM offline:

- Debug dan Release masing-masing lulus 79 dari 79 tes. Paket perbaikan diekstrak dari DVD baca-saja, SHA-256 cocok dengan hasil build lokal, dan aplikasi berjalan tanpa adapter daya.
- Pengujian fungsi terarah memeriksa Matikan komputer, Mulai ulang, Tidur, dan Hibernasi lewat ViewModel dan pelaksana simulasi dengan jam terkendali. Delapan skenario lulus di VM. Setiap tindakan memicu satu simulasi pada tenggat, tidak memicu simulasi sebelum tenggat, dan menghasilkan nol permintaan jika dibatalkan. Kedua DLL yang dipakai cocok dengan DLL paket hasil ekstraksi.
- M01 mengonfirmasi target bergeser 15 menit lewat tray. Uji tambahan dengan DLL paket perbaikan menunjukkan hitung mundur jendela dan tray sama pada 02:14:59. Escape di dialog mempertahankan timer, pilihan keluar membatalkannya, dan ikon dilepas.
- Pada M02, Tab, Shift+Tab, Enter, Space, dan Escape diperiksa. Bingkai fokus hitung mundur diperjelas dan terlihat pada tema normal dan kontras tinggi. Narrator mengikuti fokus di VM. Rekaman suara VM tidak dapat ditinjau, sehingga hasil audio sebelumnya dari komputer pengembangan tetap menjadi bukti terpisah.
- M03 mencakup 100%, 125% dan tema kontras tinggi Windows. Angka 24 jam, target besok, pesan peringatan dan tombol batal diperiksa. Render WPF pada empat skala dan dua palet kontras melengkapi uji tersebut.
- M04 menampilkan notifikasi Windows saat peringatan pertama. Tambahan 5 menit menghapus peringatan, lalu timer dapat dibatalkan. Percobaan satu menit berikutnya mencapai hasil Simulasi selesai.
- M05 menunjukkan preferensi masih terbaca setelah aplikasi dibuka ulang dalam kondisi siap. JSON hanya berisi `schemaVersion`, `lastAction`, dan `durationMinutes`. Pemeriksaan setelah keluar menemukan nol proses PowerTimer.

## Uji matikan VM dengan aksi nyata

Pada uji pertama, timer Matikan komputer selama satu menit di VM offline mencapai tenggat dalam mode AKSI NYATA. Windows menolak akses dan VM tetap berjalan. Build awal memanggil `ExitWindowsEx` tanpa mengaktifkan `SeShutdownPrivilege` pada token proses. Lihat [persyaratan ExitWindowsEx](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-exitwindowsex).

Adapter kini mengaktifkan hak yang sudah tersedia selama pemanggilan API daya dan mengembalikan keadaan token setelah permintaan. Build Release dengan adapter berhasil. Debug dan Release standar masing-masing lulus 79 dari 79 tes. Pada pengulangan timer satu menit, VirtualBox mempertahankan status Running sebelum tenggat lalu beralih ke Powered Off. Lihat [langkah reproduksi dan regresi](TESTING.md#regresi-matikan-vm-dengan-aksi-nyata). Uji mulai ulang, tidur dan hibernasi nyata belum dijalankan. Pada VM ini aplikasi menandai Tidur dan Hibernasi tidak didukung.

Setelah VM dinyalakan kembali, log System Windows mencatat Event ID 1074 pada waktu tenggat. Proses `dotnet.exe` yang menjalankan PowerTimer meminta power off terencana dengan kode `0x80000000`.

## Ikon PowerTimer

Gambar dari pengguna dikemas menjadi satu ICO untuk berkas aplikasi, jendela utama dan tray. Debug dan Release standar masing-masing lulus 79 tes, dan build Release dengan adapter berhasil. Paket simulasi baru memiliki SHA-256 `48253FCF79A7C739B44EBCA8976374E61F5195E6D68A0393D78C40AA6EFCC96C`. Hash cocok setelah dipindahkan ke VM offline. Jendela, taskbar dan tray menampilkan ikon baru saat aplikasi berada dalam mode SIMULASI.

Revisi ikon mengisolasi simbol daya dengan latar transparan. Pada bingkai 32 piksel, lebar bagian toska bertambah dari 12 menjadi 26 piksel. Ikon pada EXE paket simulasi terverifikasi transparan. Build Release dengan adapter berhasil dan tes standar lulus 79 dari 79 pada masing-masing Debug dan Release. SHA-256 paket simulasi lokal terbaru adalah `F5DE95B9AC96FC758D3442A6963ED179FE80E13C4C06D53D7C677FCBE0DE8977`.
