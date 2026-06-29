import { useState, useEffect } from 'react'
import { expenseService } from './services/expenseService'

function App() {
  // State untuk menyimpan daftar pengeluaran
  const [expenses, setExpenses] = useState([])
  // State untuk form input
  const [title, setTitle] = useState('')
  const [totalAmount, setTotalAmount] = useState('')
  const [members, setMembers] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const loadExpenses = async () => {
      try {
        const data = await expenseService.getAll()
        const formattedData = data.map(item => ({
          id: item.id,
          title: item.description,
          totalAmount: item.amount,
          members: `${item.totalPeople} Orang`,
          perPerson: item.amountPerPerson
        }))
        setExpenses(formattedData)
      } catch (error) {
        console.error('Gagal mengambil data:', error)
      } finally {
        setLoading(false)
      }
    }
    loadExpenses()
  }, [])
  // Fungsi saat tombol "Tambah Patungan" diklik
  const handleSubmit = async (e) => {
    e.preventDefault()
    
    if (!title || !totalAmount || !members) {
      alert('Isi semua kolom dulu ya!')
      return
    }

    // Pecah string nama anggota menjadi array dan hitung jumlah orangnya
    const memberArray = members.split(',').map(name => name.trim()).filter(name => name !== '')
    const totalPeopleCalc = memberArray.length

    if (totalPeopleCalc < 2) {
      alert('Anggota patungan minimal harus 2 orang!')
      return
    }

    const amountCalc = parseFloat(totalAmount)

    // Buat objek data pengeluaran baru
    const payload = {
      description: title,
      amount: amountCalc,
      totalPeople: totalPeopleCalc,
    }

    try {
      // Panggil fungsi create dari Service
      const newData = await expenseService.create(payload)
      const mappedData = {
        id: newData.id,
        title: newData.description,
        totalAmount: newData.amount,
        members: `${totalPeopleCalc} Orang`,
        perPerson: newData.amountPerPerson
      }
      setExpenses([mappedData, ...expenses])

      // Reset form
      setTitle('')
      setTotalAmount('')
      setMembers('')
    } catch (error) {
      console.error('Gagal menyimpan data:', error)
      alert('Gagal menyimpan data ke backend!')
    }
  }

  const handleDelete = async (id) => {
    if (window.confirm('Kamu yakin ingin menghapus data patungan ini?')) {
      try {
        await expenseService.delete(id)
        // Filter state untuk membuang data yang dihapus dari UI secara instan
        setExpenses(expenses.filter(item => item.id !== id))
      } catch (error) {
        console.error('Gagal menghapus data:', error)
        alert('Gagal menghapus data dari database backend!')
      }
    }
  }

  return (
    <div className="min-h-screen bg-stone-100 text-stone-800 font-sans antialiased pb-12">
      {/* NAVBAR */}
      <nav className="bg-amber-700 text-amber-50 py-4 px-6 shadow-md mb-8">
        <div className="max-w-5xl mx-auto flex justify-between items-center">
          <h1 className="text-2xl font-black tracking-wide">
            Split<span className="text-amber-400">Yuk!</span> 💸
          </h1>
        </div>
      </nav>

      {/* MAIN CONTAINER */}
      <main className="max-w-5xl mx-auto px-4 grid grid-cols-1 md:grid-cols-3 gap-8">
        
        {/* KIRI: FORM INPUT (Warna Krem Cantik) */}
        <section className="bg-amber-50/80 p-6 rounded-2xl border border-amber-200/60 shadow-sm h-fit">
          <h2 className="text-xl font-bold text-amber-700 mb-4 flex items-center gap-2">
            <span>📝</span> Tambah Pengeluaran
          </h2>
          
          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label className="block text-xs font-bold uppercase tracking-wider text-amber-900 mb-1">
                Nama Pengeluaran
              </label>
              <input 
                type="text" 
                placeholder="Contoh: Kopi / Patungan Makan"
                value={title}
                onChange={(e) => setTitle(e.target.value)}
                className="w-full bg-white border border-amber-200 rounded-xl px-4 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-amber-700 text-stone-900"
              />
            </div>

            <div>
              <label className="block text-xs font-bold uppercase tracking-wider text-amber-900 mb-1">
                Total Biaya (Rp)
              </label>
              <input 
                type="number" 
                placeholder="Contoh: 75000"
                value={totalAmount}
                onChange={(e) => setTotalAmount(e.target.value)}
                className="w-full bg-white border border-amber-200 rounded-xl px-4 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-amber-700 text-stone-900"
              />
            </div>

            <div>
              <label className="block text-xs font-bold uppercase tracking-wider text-amber-900 mb-1">
                Anggota Patungan
              </label>
              <input 
                type="text" 
                placeholder="Pisahkan dengan koma (Justin, Arya, Budi)"
                value={members}
                onChange={(e) => setMembers(e.target.value)}
                className="w-full bg-white border border-amber-200 rounded-xl px-4 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-amber-700 text-stone-900"
              />
              <span className="text-[11px] text-amber-800/70 mt-1 block">
                *Sistem otomatis membagi rata sesuai jumlah nama.
              </span>
            </div>

            <button 
              type="submit"
              className="w-full bg-amber-700 hover:bg-amber-900 text-amber-50 font-bold py-3 px-4 rounded-xl shadow-md shadow-amber-900/10 transition duration-200 cursor-pointer text-sm"
            >
              Hitung & Tambah Patungan
            </button>
          </form>
        </section>

        {/* KANAN: TABEL RIWAYAT PATUNGAN */}
        <section className="md:col-span-2 bg-white p-6 rounded-2xl border border-stone-200 shadow-sm">
          <h2 className="text-xl font-bold text-amber-950 mb-4 flex items-center gap-2">
            <span>📊</span> Riwayat Patungan
          </h2>

          <div className="overflow-x-auto rounded-xl border border-stone-100">
            <table className="w-full text-left border-collapse text-sm">
              <thead>
                <tr className="bg-amber-700 text-amber-50 font-semibold">
                  <th className="p-4">Pengeluaran</th>
                  <th className="p-4">Total Biaya</th>
                  <th className="p-4">Siapa Saja?</th>
                  <th className="p-4 text-right">Per Orang</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-stone-100">
                {loading ? (
                  <tr>
                    <td colSpan="4" className="p-8 text-center text-stone-500 font-medium">
                      🔄 Sedang mengambil data dari database...
                    </td>
                  </tr>
                ) : expenses.length === 0 ? (
                  <tr>
                    <td colSpan="4" className="p-8 text-center text-stone-400 italic">
                      Belum ada riwayat patungan.
                    </td>
                  </tr>
                ) : (
                  expenses.map((item) => (
                    <tr key={item.id} className="hover:bg-amber-50/40 transition">
                      <td className="p-4 font-semibold text-stone-900">{item.title}</td>
                      <td className="p-4 text-stone-600">
                        Rp {item.totalAmount?.toLocaleString('id-ID')}
                      </td>
                      <td className="p-4">
                        <span className="bg-stone-100 text-stone-700 text-xs px-2.5 py-1 rounded-md border border-stone-200 font-medium max-w-50 inline-block truncate">
                          {item.members}
                        </span>
                      </td>
                      <td className="p-4 text-right font-bold text-emerald-700 bg-emerald-50/30">
                        Rp {Math.round(item.perPerson).toLocaleString('id-ID')}
                      </td>
                      {/* KOLOM TOMBOL HAPUS */}
                      <td className="p-4 text-center">
                        <button 
                          onClick={() => handleDelete(item.id)}
                          className="text-red-500 hover:text-red-700 hover:bg-red-50 p-2 rounded-lg transition cursor-pointer"
                          title="Hapus Patungan"
                        >
                          🗑️
                        </button>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </section>

      </main>
    </div>
  )
}

export default App