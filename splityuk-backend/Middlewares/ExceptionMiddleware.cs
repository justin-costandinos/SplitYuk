using System.Net;
using System.Text.Json;

namespace SplitYuk.Middlewares
{
    public class ExceptionMiddleware
    {
        // RequestDelegate berfungsi untuk melanjutkan request HTTP ke proses berikutnya (misal ke Controller)
        private readonly RequestDelegate _next;
        // ILogger digunakan untuk mencatat (log) pesan eror ke terminal Visual Studio agar kita bisa baca saat debugging
        private readonly ILogger<ExceptionMiddleware> _logger;
        // IHostEnvironment digunakan untuk mengecek apakah aplikasi sedang berjalan di komputer kita (Development) atau sudah online (Production)
        private readonly IHostEnvironment _env;

        // Konstruktor: Tempat menyuntikkan (Inject) semua alat bantu yang dibutuhkan oleh middleware ini
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        // Fungsi utama middleware: Setiap ada request masuk ke API, fungsi ini yang akan otomatis dipanggil pertama kali
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Melanjutkan request ke proses berikutnya (Controller/Action)
                await _next(context);
            }
            catch (Exception ex)
            {
                // 1. Catat detail erornya ke terminal warna merah biar kita sebagai developer tahu ada yang rusak
                _logger.LogError(ex, ex.Message);

                // 2. Kirim balasan format JSON yang rapi ke frontend/user agar aplikasi gak langsung crash putih polos
                await HandleExceptionAsync(context, ex);
            }
        }

        // Fungsi khusus untuk merapikan format eror menjadi JSON sebelum dikirim ke user
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Atur header respon: Beritahu frontend kalau data yang dikirim balik berformat JSON
            context.Response.ContentType = "application/json";
            // Atur status code: Set standar eror server yaitu 500 (Internal Server Error)
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Jika aplikasi berjalan di mode Development, tampilkan detail error lengkap untuk debugging. (Response Object)
            // Jika di Production, sembunyikan detail demi keamanan dan tampilkan pesan umum saja.
            // IsDevelopment() artinya: "Kalau aplikasinya masih di-run di laptop Justin"
            var response = _env.IsDevelopment()
                ? new 
                { 
                    StatusCode = context.Response.StatusCode, 
                    Message = exception.Message, 
                    StackTrace = exception.StackTrace?.ToString() // Baris kodingan sebelah mana yang bikin eror (bantu lacak)
                } 
                : new 
                { 
                    StatusCode = context.Response.StatusCode, 
                    Message = "Terjadi kesalahan internal pada server kami.", // Kalimat aman kalau aplikasi sudah rilis biar gak di-hack
                    StackTrace = (string?)null };

            // Atur agar nama properti JSON otomatis pakai huruf kecil di depan (camelCase), contoh: statusCode, message
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            // Ubah object response di atas menjadi teks string JSON biasa
            var json = JsonSerializer.Serialize(response, options);
            // Tembakkan teks JSON tersebut langsung ke layar frontend/user
            await context.Response.WriteAsync(json);
        }
    }
}
