using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;


namespace managementMahasiswa
{
    public class Program
    {
        public static void Main()
        {
            bool run = true;

            while(run)
            {
                Console.Clear();
                Console.WriteLine("### Management Mahasiswa ###");
                Console.WriteLine("1. Tambah Mahasiswa");
                Console.WriteLine("2. Lihat Mahasiswa");
                Console.WriteLine("3. Update Mahasiswa");
                Console.WriteLine("4. Hapus Mahasiswa");
                Console.WriteLine("5. Keluar");

                Console.Write("\nMasukan pilihan: ");
                string input = Console.ReadLine();
                Console.Clear();

                switch(input)
                {
                    case "1":
                        Mahasiswa.TambahMahasiswa();
                        break;
                    case "2":
                        Mahasiswa.LihatMahasiswa();
                        break;
                    case "3":
                        Mahasiswa.UpdateMahasiswa();
                        break;
                    case "4":
                        Mahasiswa.HapusMahasiswa();
                        break;
                    case "5":
                        run = false;
                        Console.WriteLine("Terimkasih sudah menggunakan sistem ejak");
                        break;
                    default:
                        Console.WriteLine("Pilhan tidak valid");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}