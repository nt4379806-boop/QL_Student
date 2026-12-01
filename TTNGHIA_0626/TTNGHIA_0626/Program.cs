using System;
using System.Collections.Generic;
using System.Text;

namespace TTNGHIA_0626
{
    internal class Program
    {
        static void Main(String[] args)
        {
            NhanVien nv = new NhanVien();
            NhanVienSale nvs = new NhanVienSale();

            nv.TinhLuong();
            nvs.TinhLuong();

            nv = new NhanVienSale();
            nv.TinhLuong();

            Console.ReadKey();
        }
    }
}
