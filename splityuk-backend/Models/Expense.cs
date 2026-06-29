using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SplitYuk.Models
{
    public class Expense
    {
        [Key] // Menandakan ini Primary Key

        // Menggunakan Guid (bukan int) supaya ID berupa huruf & angka acak yang mustahil ditebak user iseng lewat URL
        public Guid Id { get; set; }

        // [Required] artinya data ini Wajib Diisi, tidak boleh dikosongkan oleh frontend
        [Required(ErrorMessage = "Deskripsi pengeluaran wajib diisi!")]
        // Membatasi input teks: minimal 3 huruf (biar gak diisi asal) dan maksimal 100 huruf (biar DB gak bengkak)
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Deskripsi minimal 3 karakter dan maksimal 100 karakter.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Total nominal uang wajib diisi!")]
        // Mengamankan input angka: uang patungan harus di antara Rp 1.000 sampai Rp 100 Juta
        [Range(500, 100000000, ErrorMessage = "Nominal pengeluaran minimal Rp 1.000 dan maksimal Rp 100.000.000.")]
        // Standar Industri: Mengatur SQL Server untuk pakai tipe data decimal(18,2) agar angka setelah koma/desimal presisi (anti-tekor)
        [Column(TypeName = "decimal(18,2)")] // Mengatur tipe data di SQL Server agar presisi untuk uang
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Jumlah orang yang ikut patungan wajib diisi!")]
        // Patungan logikanya minimal 2 orang (kalau 1 orang namanya bayar sendiri) dan maksimal 50 orang.
        [Range(2, 50, ErrorMessage = "Patungan minimal untuk 2 orang dan maksimal 50 orang.")]
        public int TotalPeople { get; set; }

        // Properti Read-Only (Cuma punya 'get'): Menghitung otomatis porsi bayar per orang.
        // Tanda '=>' artinya ekspresi matematika langsung. Jika total orang lebih dari 0, maka Total Uang dibagi Jumlah Orang.
        // Properti ini pintar dan TIDAK AKAN ikut dibuat jadi kolom di SQL Server karena tipenya hasil kalkulasi instan.
        public decimal AmountPerPerson => TotalPeople > 0 ? Amount / TotalPeople : 0;

        // Standar Industri: Menyimpan waktu pembuatan data dalam format Coordinated Universal Time (UTC) biar aman dari perbedaan zona waktu server
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
