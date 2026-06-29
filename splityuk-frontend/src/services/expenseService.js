import axios from "axios";

// Sesuaikan port dengan backend .NET kamu
const API_URL = "https://localhost:7210/api/expenses";

export const expenseService = {
  // Ambil semua data patungan
  getAll: async () => {
    const response = await axios.get(API_URL);
    return response.data;
  },

  // Tambah data patungan baru
  create: async (payload) => {
    const response = await axios.post(API_URL, payload);
    return response.data;
  },

  delete: async (id) => {
    const response = await axios.delete(`${API_URL}/${id}`);
    return response.data;
  },
};
