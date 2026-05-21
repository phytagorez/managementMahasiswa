using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace managementMahasiswa
{
    public class Mahasiswa : Orang
    {
        public static List<Mahasiswa> mhs = new List<Mahasiswa>();

        private int _nim;
        private string _jurusan;

        public int NIM
        {
            get { return _nim; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("NIM tidak boleh 0 dan nim tidak boleh negatif!");
                }
                _nim = value;
            }
        }

        public string Jurusan
        {
            get { return _jurusan; }
            set
            {
                if (_jurusan == null)
                {
                    Console.WriteLine("Jurusan tidak boleh kosong!");
                }
                _jurusan = value;
            }
        }

        public Mahasiswa(string nama, int nim, string jurusan) : base(nama)
        {
            this._nim = nim;
            this._jurusan = jurusan;
        }

        public override void TampilkanInfo()
        {
            Console.WriteLine($"Nama: {Nama}, NIM: {NIM}, Jurusan: {Jurusan}");
        }

        public static void TambahMahasiswa()
        {
            Console.WriteLine("Tambah Mahasiswa");
            Console.WriteLine();

            Console.Write("Masukan Nama: ");
            string nama = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nama))
            {
                Console.WriteLine("Nama tidak boleh kosong");
            }

            Console.Write("Masukan NIM: ");
            if (!int.TryParse(Console.ReadLine(), out int nim) || nim <= 0)
            {
                Console.WriteLine("NIM harus angka bulat dan diatas 0");
                return;
            }

            foreach (var m in mhs)
            {
                if (m.NIM == nim)
                {
                    Console.WriteLine("Error NIM sudah ada yang pake");
                    return;
                }
            }
      
            Console.Write("Masukan Jurusan: ");
            string jurusan = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(jurusan))
            {
                Console.WriteLine("Jurusan tidak boleh kosong");
                return;
            }

            mhs.Add(new Mahasiswa(nama, nim, jurusan));
            Console.WriteLine("Mahasiswa berhasil ditambahkan");
            Console.ReadLine();
        }

        public static void LihatMahasiswa()
        {
            Console.WriteLine("Lihat Mahasiswa");
            Console.WriteLine();

            if (mhs.Count == 0)
            {
                Console.WriteLine("belum ada mahasiswa yang terdaftar!!");
                Console.ReadLine();
                return;
            }
            else
            {
                foreach (var m in mhs)
                {
                    m.TampilkanInfo();
                }
            }
            Console.ReadLine();
        }

        public static void UpdateMahasiswa()
        {
            Console.WriteLine("Update Mahasiswa\n");

            Console.Write("Masukain NIM yang ingin diubah: ");
            if (!int.TryParse(Console.ReadLine(), out int nim) || nim <= 0)
            {
                Console.WriteLine("Error, NIM tidak boleh angka 0 dan harus angka bulat");
                Console.ReadLine();
                return;
            }

            Mahasiswa mhsKetemu = null;
            foreach (var m in mhs)
            {
                if (m.NIM == nim)
                {
                    mhsKetemu = m;
                    break;
                }
            }

            if (mhsKetemu == null)
            {
                Console.WriteLine("Error tidak ditemukan NIM mhs Tersebut");
                Console.ReadLine();
                return;
            }

            Console.Write("Masukan nama baru: ");
            string namaBaru = Console.ReadLine();
            if(string.IsNullOrWhiteSpace(namaBaru))
            {
                Console.WriteLine("Nama tidak boleh kosong");
            }
            else
            {
                mhsKetemu.Nama = namaBaru;
            }


            Console.Write("Masukan jurusan baru: ");
            string jurusanBaru = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(jurusanBaru))
            {
                Console.WriteLine("Jurusan tidak boleh kosong");
                return;
            }
            else
            {
                mhsKetemu.Jurusan = jurusanBaru;
            }

            Console.WriteLine("Mahasiswa telah diupdate");
            Console.ReadLine();

        }

        public static void HapusMahasiswa()
        {
            Console.WriteLine("Hapus Data Mahasiswa");

            if (mhs.Count == 0)
            {
                Console.WriteLine("Belum ada mhs yang terdaftar!!");
            }

            Console.Write("Masukan NIM mhs yang ingin dihapus: ");
            if(!int.TryParse(Console.ReadLine(), out int nim) || nim <= 0)
            {
                Console.WriteLine("NIM Harus angka bulat dan lebih dari 0");
            }

            Mahasiswa mhsKetemu = null;
            foreach (var m in mhs)
            {
                if (m.NIM == nim)
                {
                    mhsKetemu = m;
                    break;
                }
            }

            if (mhsKetemu == null)
            {
                Console.WriteLine("Tidak dapet menumakan nim mahasiswanya");
            }

            mhs.Remove(mhsKetemu);
            Console.WriteLine("Sudah dihapus mahasiswanya dari kuliah");

        }
    }
}
