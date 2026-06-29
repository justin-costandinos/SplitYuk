using Microsoft.EntityFrameworkCore;
using SplitYuk.Models;

namespace SplitYuk.Data
{
    // Mewarisi 'DbContext' bawaan Entity Framework agar punya fungsi sakti manipulasi database (Add, Update, Delete)
    public class AppDbContext : DbContext
    {
        // Konstruktor: Menerima pengaturan koneksi (seperti Connection String dari appsettings.json) dan mengopernya ke base (DbContext induk)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet ini yang akan berubah menjadi tabel bernama 'Expenses' di SQL Server kamu berdasarkan model 'Expense' tadi
        public DbSet<Expense> Expenses { get; set; }

        // Fungsi bawaan EF Core yang kita 'override' (modifikasi) untuk mengatur konfigurasi tingkat lanjut saat database pertama kali dibentuk
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Menjalankan fungsi dasar aslinya dulu agar konfigurasi bawaan tidak hilang
            base.OnModelCreating(modelBuilder);

            // Standar Industri: Memastikan database men-generate GUID secara otomatis di sisi SQL Server jika belum ada
            // menggunakan fungsi bawaan SQL yaitu "NEWID()" setiap kali ada baris data baru yang masuk ke kolom Id
            modelBuilder.Entity<Expense>()
                .Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");
        }
    }
}
