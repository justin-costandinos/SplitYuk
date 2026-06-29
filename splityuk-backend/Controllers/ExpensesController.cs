using Microsoft.AspNetCore.Mvc;
using SplitYuk.Data;
using SplitYuk.Models;
using Microsoft.EntityFrameworkCore;

namespace SplitYuk.Controllers
{
    // Menandakan kelas ini adalah Web API Controller dan otomatis mengaktifkan fitur validasi model [Required] dll.
    [ApiController]
    // Mengatur rute URL dasar. [controller] otomatis berubah sesuai nama kelas sebelum kata Controller, yaitu: /api/expenses
    [Route("api/[controller]")]
    public class ExpensesController : ControllerBase
    {
        // Menyediakan akses ke database lewat AppDbContext
        private readonly AppDbContext _context;

        // Konstruktor: Menyuntikkan (Inject) koneksi database ke dalam Controller ini
        public ExpensesController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. READ ALL: Mengambil semua data patungan
        // URL: GET /api/expenses
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetAllExpenses()
        {
            // Mengambil semua baris data dari tabel Expenses secara Asynchronous (anti-lag), lalu diurutkan dari yang paling baru
            var expenses = await _context.Expenses
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            // Mengembalikan status 200 OK beserta data JSON-nya ke frontend
            return Ok(expenses);
        }

        // ==========================================
        // 2. CREATE: Menambah data patungan baru
        // URL: POST /api/expenses
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] Expense newExpense)
        {
            // Menyiapkan data baru untuk dimasukkan ke memori temporary EF Core
            _context.Expenses.Add(newExpense);

            // Menembakkan dan menyimpan data tersebut secara nyata ke SQL Server
            await _context.SaveChangesAsync();

            // Mengembalikan status 201 Created dan menyertakan data yang baru saja sukses dibuat
            return CreatedAtAction(nameof(GetAllExpenses), new { id = newExpense.Id }, newExpense);
        }

        // ==========================================
        // 3. DELETE: Menghapus data patungan berdasarkan ID
        // URL: DELETE /api/expenses/{id}
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(Guid id)
        {
            // Mencari data di database berdasarkan ID yang dikirim oleh frontend
            var expense = await _context.Expenses.FindAsync(id);

            // Jika data tidak ditemukan di database, kembalikan respon 404 Not Found
            if (expense == null)
            {
                return NotFound(new { Message = $"Data patungan dengan ID {id} tidak ditemukan!" });
            }

            // Jika ketemu, tandai data tersebut untuk dihapus
            _context.Expenses.Remove(expense);

            // Eksekusi penghapusan secara nyata di SQL Server
            await _context.SaveChangesAsync();

            // Mengembalikan status 200 OK beserta pesan sukses
            return Ok(new { Message = "Data patungan berhasil dihapus!" });
        }
    }
}
