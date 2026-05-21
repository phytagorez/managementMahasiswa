using System;
using System.Collections.Generic;
using System.Text;

namespace managementMahasiswa
{
    public abstract class Orang
    {
        private string _nama;

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (_nama == null)
                {
                    Console.WriteLine("Nama tidak boleh kosong!");
                }
                _nama = value;
            }
        }

        public Orang(string nama)
        {
            this._nama = nama;
        }
        public abstract void TampilkanInfo();
    }
}
