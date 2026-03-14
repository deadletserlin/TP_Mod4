using System;
using System.Collections.Generic;
using System.Text;
using TP_MODUL4_103022400028;
namespace TP_MODUL4_103022400028
{
    class Program
    {
        static void Main(string[] args)
        {
            KodePos kode = new KodePos();

            Console.WriteLine("Kode Pos Batununggal: " + kode.getKodePos("Batununggal"));
            Console.WriteLine("Kode Pos Kujangsari: " + kode.getKodePos("Kujangsari"));
            Console.WriteLine("Kode Pos Mengger: " + kode.getKodePos("Mengger"));
            Console.WriteLine("Kode Pos Wates: " + kode.getKodePos("Wates"));
            Console.WriteLine("Kode Pos Cijaura: " + kode.getKodePos("Cijaura"));
            Console.WriteLine("Kode Pos Jatisari: " + kode.getKodePos("Jatisari"));
            Console.WriteLine("Kode Pos Margasari: " + kode.getKodePos("Margasari"));
            Console.WriteLine("Kode Pos Sekejati: " + kode.getKodePos("Sekejati"));
            Console.WriteLine("Kode Pos Kebonwaru: " + kode.getKodePos("Kebonwaru"));
            Console.WriteLine("Kode Pos Maleer: " + kode.getKodePos("Maleer"));

            DoorMachine pintu = new DoorMachine();
            pintu.BukaPintu();
            pintu.KunciPintu();
            pintu.KunciPintu();
            pintu.BukaPintu();
        }
    }
}
