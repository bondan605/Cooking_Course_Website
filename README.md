# 🚀 Panduan Menjalankan Project .NET 9 dengan Docker & SQL Server

## 🧩 Prasyarat

Sebelum menjalankan project ini, pastikan kamu sudah memiliki dan menyiapkan:

1. **.NET 9 SDK**  
   👉 [Download .NET 9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

2. **Docker Desktop**  
   Dibutuhkan untuk menjalankan container aplikasi dan database.  
   👉 [Download Docker Desktop](https://www.docker.com/products/docker-desktop/)

3. **SQL Server**  
   Bisa menggunakan instance lokal atau container SQL Server dari Docker.

4. **Editor Kode (pilih salah satu)**  
   - [Visual Studio Code](https://code.visualstudio.com/)  
   - [Visual Studio 2022](https://visualstudio.microsoft.com/vs/)


---

## 📧 Konfigurasi Mailtrap

Project ini menggunakan **Mailtrap** untuk menguji pengiriman email tanpa benar-benar mengirim email ke pengguna nyata.

### Langkah-langkah:

1. Daftar atau login ke [Mailtrap.io](https://mailtrap.io)
2. Buka menu **Inbox → SMTP Settings**
3. Salin **Username** dan **Password SMTP**
4. Buka file konfigurasi berikut:
   - `src\06.WebAPI\appsettings.json`
   - `src\06.WebAPI\appsettings.Docker.json`
   - `docker-compose.custom-domain.yml`
5. Ubah bagian pada appsettinigs.json dan appsettings.Docker.json sesuai dengan kredensial Mailtrap kamu:

   ```json
      "EmailSettings": {
      "From": "noreply@soupapp.com",
      "SmtpServer": "sandbox.smtp.mailtrap.io",
      "Port": 2525,
      "Username": "your_mailtrap_username",
      "Password": "your_mailtrap_password"
      }
 6. Ubah bagian pada docker-compose.custom-domain.yml sesuai dengan kredensial Mailtrap kamu:
    ```# Email settings
      - EmailSettings__From=noreply@soupapp.com
      - EmailSettings__SmtpServer=sandbox.smtp.mailtrap.io
      - EmailSettings__Port=2525
      - EmailSettings__Username=your_mailtrap_username
      - EmailSettings__Password=your_mailtrap_password
  
---   

## Setelah semua konfigurasi selesai, jalankan perintah berikut:
- ``` ./scripts/setup-custom-domain-windows.bat```
- ```./scripts/start-custom-domain.sh```
## Jika perintah di atas tidak bisa dijalankan, gunakan alternatif berikut:
```./start.sh```
## Setelah menjalankan script di atas, pastikan seluruh container berjalan dengan baik.
### Jalankan perintah berikut untuk memeriksa status container:
``` docker ps ```
### atau bisa cek lewat docker dekstop pada tab container pastikan sudah running semua
![docker-dekstop](https://github.com/user-attachments/assets/79e93562-713d-4f10-a49a-0d64f62e13dd)
## 🌐 Mengakses Aplikasi
### Setelah semua container berjalan, buka browser dan akses:
``` http://soup.com ```
## Menghentikan container
``` ./stop.sh ```

# Demo Video
[![Demo Video](https://github.com/user-attachments/assets/e6279627-6b6c-45b2-b09f-c9a886ade493)](https://drive.google.com/file/d/1vkHZRY8wfSdujXuD5qaYK4aPbfwNCVuM/view?usp=drive_link)
